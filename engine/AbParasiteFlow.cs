using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

// Episode 6 "one fluid dive": no cards and no cuts. Each scene stays alive while the next one grows out of it
// (push into a point, sink to the depth below, pull back, or melt), over one continuous layer of drifting water.
public static partial class Ab
{
    enum Move { Melt, Push, Sink, Pull }
    class Tr { public Move m; public double fx, fy, pre, post; public Tr(Move m, double fx = 0.5, double fy = 0.5, double pre = 0.6, double post = 0.8) { this.m = m; this.fx = fx; this.fy = fy; this.pre = pre; this.post = post; } }

    // keyed by the scene being entered
    static readonly Dictionary<string, Tr> flow = new Dictionary<string, Tr> {
        { "p6_reef", new Tr(Move.Push, 0.5, 0.48, 0.9, 0.9) }, { "p6_gill", new Tr(Move.Push, 0.56, 0.5) }, { "p6_clamp", new Tr(Move.Push, 0.52, 0.56, 0.8, 0.8) }, { "p6_replace", new Tr(Move.Melt) },
        { "p6_marsh", new Tr(Move.Push, 0.5, 0.46, 1.0, 1.0) }, { "p6_enter", new Tr(Move.Push, 0.4, 0.68) }, { "p6_brain", new Tr(Move.Push, 0.42, 0.52, 0.8, 0.8) }, { "p6_flash", new Tr(Move.Pull) },
        { "p6_strike", new Tr(Move.Melt) }, { "p6_cycle", new Tr(Move.Pull, 0.5, 0.5, 0.7, 0.9) },
        { "p6_crab", new Tr(Move.Sink, 0.5, 0.5, 1.0, 1.0) }, { "p6_land", new Tr(Move.Melt) }, { "p6_roots", new Tr(Move.Push, 0.43, 0.66) }, { "p6_sac", new Tr(Move.Pull) }, { "p6_care", new Tr(Move.Melt) }, { "p6_release", new Tr(Move.Pull) },
        { "p6_deep", new Tr(Move.Sink, 0.5, 0.5, 1.1, 1.1) }, { "p6_approach", new Tr(Move.Melt) }, { "p6_hollow", new Tr(Move.Push, 0.52, 0.4) }, { "p6_home", new Tr(Move.Melt) }, { "p6_nursery", new Tr(Move.Push, 0.5, 0.54) },
        { "p6_arctic", new Tr(Move.Sink, 0.5, 0.5, 1.2, 1.2) }, { "p6_latch", new Tr(Move.Push, 0.66, 0.5, 1.0, 0.9) }, { "p6_blind", new Tr(Move.Push, 0.5, 0.45, 0.8, 0.9) },
        { "p6_abyss", new Tr(Move.Sink, 0.5, 0.5, 1.3, 1.3) }, { "p6_lure", new Tr(Move.Melt, 0.5, 0.5, 0.9, 0.9) }, { "p6_bite", new Tr(Move.Push, 0.55, 0.62) }, { "p6_fuse", new Tr(Move.Push, 0.5, 0.55, 0.9, 0.9) },
        { "p6_end", new Tr(Move.Pull, 0.5, 0.5, 1.1, 1.2) },
        // the one-parasite cut
        { "p7_hunt", new Tr(Move.Pull, 0.5, 0.5, 0.7, 0.9) }, { "p7_reef", new Tr(Move.Melt, 0.5, 0.5, 0.9, 0.9) }, { "p7_dusk", new Tr(Move.Melt) }, { "p7_gills", new Tr(Move.Push, 0.5, 0.52) }, { "p7_inside", new Tr(Move.Push, 0.52, 0.56, 0.9, 0.9) },
        { "p7_change", new Tr(Move.Push, 0.53, 0.52) }, { "p7_crawl", new Tr(Move.Melt, 0.5, 0.5, 0.8, 0.8) }, { "p7_clamp", new Tr(Move.Push, 0.5, 0.65, 0.8, 0.8) }, { "p7_wither", new Tr(Move.Push, 0.58, 0.66, 0.8, 0.8) }, { "p7_replace", new Tr(Move.Melt) },
        { "p7_eat", new Tr(Move.Pull) }, { "p7_nights", new Tr(Move.Pull, 0.5, 0.5, 0.8, 0.9) }, { "p7_mate", new Tr(Move.Push, 0.82, 0.73, 0.9, 0.9) }, { "p7_brood", new Tr(Move.Push, 0.58, 0.68, 0.9, 0.9) },
        { "p7_release", new Tr(Move.Pull) }, { "p7_drift", new Tr(Move.Pull, 0.5, 0.5, 0.9, 1.0) }, { "p7_end", new Tr(Move.Melt, 0.5, 0.5, 1.0, 1.0) } };

    [ThreadStatic] static Bitmap flowA, flowB;

    static Bitmap FlowBuffer(ref Bitmap b)
    {
        if (b == null || b.Width != devW || b.Height != devH) { if (b != null) b.Dispose(); b = new Bitmap(devW, devH, PixelFormat.Format32bppPArgb); }
        return b;
    }
    static void FlowRender(Bitmap b, int line, double t)
    {
        using (var g2 = Graphics.FromImage(b))
        {
            Setup(g2); g2.ScaleTransform(F(devW / (double)W), F(devH / (double)H)); g2.SetClip(new RectangleF(0, 0, W, H));
            DrawScene(g2, line, t);
        }
    }
    // draw a rendered scene scaled by z about (fx,fy), shifted by dy, with opacity a
    static void FlowBlit(Graphics g, Bitmap b, double z, double fx, double fy, double dy, double a)
    {
        if (a <= 0.004) return;
        float x0 = F(fx - fx * z), y0 = F(fy - fy * z + dy), w = F(W * z), h = F(H * z);
        using (var ia = new ImageAttributes())
        {
            if (a < 0.996) ia.SetColorMatrix(new ColorMatrix { Matrix33 = F(a) });
            ia.SetWrapMode(WrapMode.TileFlipXY);
            g.DrawImage(b, new[] { new PointF(x0, y0), new PointF(x0 + w, y0), new PointF(x0, y0 + h) }, new RectangleF(0, 0, b.Width, b.Height), GraphicsUnit.Pixel, ia);
        }
    }

    static void FlowScenes(Graphics g, int i, double t)
    {
        int first = gFirst[i], last = gLast[i];
        int outLine = -1, inLine = -1; double bound = 0; Tr tr = null; Tr x;
        if (first > 0 && flow.TryGetValue(scn[first], out x) && t - shotT[first] < x.post) { tr = x; outLine = first - 1; inLine = first; bound = shotT[first]; }
        else if (last + 1 < N && flow.TryGetValue(scn[last + 1], out x) && shotT[last + 1] - t < x.pre) { tr = x; outLine = i; inLine = last + 1; bound = shotT[last + 1]; }

        double bubbles = 0;
        if (tr == null) DrawScene(g, i, t);
        else
        {
            double k = C01((t - (bound - tr.pre)) / (tr.pre + tr.post)), e = EInOut(k);
            var a = FlowBuffer(ref flowA); var b = FlowBuffer(ref flowB);
            FlowRender(a, outLine, t); FlowRender(b, inLine, t);
            double fx = W * tr.fx, fy = H * tr.fy, show = 1 - Sm((k - 0.28) / 0.5);
            switch (tr.m)
            {
                case Move.Push:
                    FlowBlit(g, b, 1 + 0.16 * (1 - e), W / 2.0, H / 2.0, 0, 1);
                    FlowBlit(g, a, 1 + 2.4 * e * e, fx, fy, 0, show);
                    break;
                case Move.Pull:
                    FlowBlit(g, b, 1 + 0.55 * Math.Pow(1 - e, 2), W / 2.0, H / 2.0, 0, 1);
                    FlowBlit(g, a, 1 + 0.001 - 0.0 * e, W / 2.0, H / 2.0, 0, 1 - Sm(k / 0.75));
                    break;
                case Move.Sink:   // the camera drops: the old world slides up and away, the next one rises into view
                    FlowBlit(g, b, 1 + 0.34 * (1 - e), W / 2.0, H / 2.0, 0.17 * H * (1 - e), 1);
                    FlowBlit(g, a, 1 + 0.34 * e, W / 2.0, H / 2.0, -0.17 * H * e, 1 - Sm((k - 0.2) / 0.6));
                    SoftEllipse(g, W / 2.0, H * Mix(1.25, -0.25, e), W * 0.95, H * 0.55, Color.FromArgb(0, 6, 12), 0.85 * Math.Sin(Math.PI * k));
                    bubbles = Math.Sin(Math.PI * k);
                    break;
                default:
                    FlowBlit(g, b, 1 + 0.05 * (1 - e), W / 2.0, H / 2.0, 0, 1);
                    FlowBlit(g, a, 1 + 0.05 * e, W / 2.0, H / 2.0, 0, 1 - Sm(k));
                    break;
            }
            if (bubbles > 0) RisingBubbles(g, t, bubbles);
        }
        FlowWater(g, t);
        if (t < 1.2 && scn[0] != "p7_open") using (var br = new SolidBrush(Color.FromArgb(B(255 * (1 - t / 1.2)), 0, 0, 0))) g.FillRectangle(br, -10, -10, W + 20, H + 20);
    }

    // one water layer over everything, so the eye never loses the thread between worlds
    static void FlowWater(Graphics g, double t)
    {
        var r = new Random(808);
        for (int i = 0; i < 70; i++)
        {
            double depth = r.NextDouble(), sp = 8 + 34 * depth, sz = 0.8 + 3.2 * depth * depth, ph = r.NextDouble() * 6.28;
            double x = (r.NextDouble() * (W + 200) + Math.Sin(t * 0.35 + ph) * 26 + t * 5 * depth) % (W + 200) - 100;
            double y = (r.NextDouble() * (H + 200) - t * sp) % (H + 200); if (y < 0) y += H + 200; y -= 100;
            Disc(g, x, y, sz, Color.FromArgb(200, 226, 236), 0.10 + 0.20 * depth);
        }
    }
    static void RisingBubbles(Graphics g, double t, double a)
    {
        var r = new Random(515);
        for (int i = 0; i < 46; i++)
        {
            double sp = 520 + 900 * r.NextDouble(), rad = 3 + 15 * r.NextDouble() * r.NextDouble();
            double y = (r.NextDouble() * (H + 200) - t * sp) % (H + 200); if (y < 0) y += H + 200; y -= 100;
            double x = r.NextDouble() * W + 18 * Math.Sin(t * 6 + i);
            Ring(g, x, y, rad, Color.FromArgb(205, 238, 250), 2, 0.55 * a);
            Disc(g, x - rad * 0.35, y - rad * 0.35, rad * 0.22, Color.White, 0.7 * a);
        }
    }
}
