using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 4 "ominous" layer: more deep-sea predators, depth of field (blurred far/near layers), a lamp that only
// lights what it points at, eyes in the dark, scanner ID tags and seafloor detail. Hooked into Dive() (behind the
// scene's subjects) and Helmet() (in front of them, under the visor and HUD).
public static partial class Ab
{
    [ThreadStatic] static string fearS;
    [ThreadStatic] static Ctx fearC;
    [ThreadStatic] static DView fearV;

    // ======================= depth of field =======================
    [ThreadStatic] static Dictionary<int, Bitmap> blurBufs;
    // draw `art` into a small off-screen buffer and scale it back up: a cheap, soft out-of-focus layer
    static void Blurred(Graphics g, int factor, double alpha, Action<Graphics> art)
    {
        if (alpha <= 0.02) return;
        if (blurBufs == null) blurBufs = new Dictionary<int, Bitmap>();
        Bitmap b; if (!blurBufs.TryGetValue(factor, out b)) blurBufs[factor] = b = new Bitmap(W / factor, H / factor, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        using (var g2 = Graphics.FromImage(b))
        {
            Setup(g2); g2.Clear(Color.Transparent); g2.ScaleTransform(1f / factor, 1f / factor);
            art(g2);
        }
        var cm = new System.Drawing.Imaging.ColorMatrix { Matrix33 = F(C01(alpha)) };
        using (var ia = new System.Drawing.Imaging.ImageAttributes())
        {
            ia.SetColorMatrix(cm); ia.SetWrapMode(WrapMode.TileFlipXY);
            var im = g.InterpolationMode; g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            g.DrawImage(b, new Rectangle(0, 0, W, H), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel, ia);
            g.InterpolationMode = im;
        }
    }

    // ======================= the lamp only lights what it points at =======================
    [ThreadStatic] static Bitmap darkBmp;
    static Bitmap DarkBmp()
    {
        if (darkBmp != null) return darkBmp;
        int w = 2880, h = 1760; var b = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        var data = b.LockBits(new Rectangle(0, 0, w, h), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        var px = new int[w * h]; var r = new Random(23);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                double dx = (x - w / 2) / 1.4, dy = y - h / 2, d = Math.Sqrt(dx * dx + dy * dy);
                double k = Sm(C01((d - 150) / 520.0));
                int a = (int)Math.Round(238 * k + (r.NextDouble() + r.NextDouble() - 1) * 2.0);
                px[y * w + x] = (Math.Max(0, Math.Min(255, a)) << 24) | 0x000103;
            }
        System.Runtime.InteropServices.Marshal.Copy(px, 0, data.Scan0, px.Length);
        b.UnlockBits(data);
        return darkBmp = b;
    }
    static void DarkAround(Graphics g, double cx, double cy)
    {
        var b = DarkBmp();
        var im = g.InterpolationMode; g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.DrawImage(b, new Rectangle((int)(cx - b.Width / 2), (int)(cy - b.Height / 2), b.Width, b.Height), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel);
        g.InterpolationMode = im;
    }

    // ======================= small parts =======================
    // a pair of eyes that open in the dark, blink once, and close
    static void GlowEyes(Graphics g, double x, double y, double gap, double r, Color c, double lt, double t0, double life)
    {
        double u = lt - t0; if (u < 0 || u > life) return;
        double a = Lin(u, 0, 0.45) * (1 - Lin(u, life - 0.25, life));
        double blink = (u > life * 0.55 && u < life * 0.55 + 0.16) ? 0.1 : 1;
        for (int s = -1; s <= 1; s += 2)
        {
            double ex = x + s * gap / 2;
            SoftEllipse(g, ex, y, r * 5, r * 4, c, 0.55 * a * blink);
            using (var br = new SolidBrush(A(Lerp(c, Color.White, 0.55), a))) g.FillEllipse(br, F(ex - r), F(y - r * 0.6 * blink), F(2 * r), F(1.2 * r * blink + 0.5));
            Disc(g, ex, y, r * 0.22 * blink, Color.Black, a);
        }
    }
    // scanner bracket + species label, like the helmet computer identifying it
    static void IdTag(Graphics g, double x, double y, double w, double h, string name, string note, double a)
    {
        if (a <= 0.01) return;
        Color c = Color.FromArgb(255, 110, 90);
        double l = 28, x0 = x - w / 2, x1 = x + w / 2, y0 = y - h / 2, y1 = y + h / 2;
        Line(g, x0, y0, x0 + l, y0, c, 3, a); Line(g, x0, y0, x0, y0 + l, c, 3, a);
        Line(g, x1, y0, x1 - l, y0, c, 3, a); Line(g, x1, y0, x1, y0 + l, c, 3, a);
        Line(g, x0, y1, x0 + l, y1, c, 3, a); Line(g, x0, y1, x0, y1 - l, c, 3, a);
        Line(g, x1, y1, x1 - l, y1, c, 3, a); Line(g, x1, y1, x1, y1 - l, c, 3, a);
        Txt(g, name, 32, x0, y1 + 28, Color.White, a, -1, Head, FontStyle.Bold, 5, Ink, 3);
        Txt(g, note, 20, x0, y1 + 58, c, a, -1, Head, FontStyle.Bold, 4, Ink, 3);
    }
    static void Needles(Graphics g, PointF a, PointF b, int n, double len, int dirY, Color c, double al, int seed)
    {
        var r = new Random(seed);
        for (int i = 0; i < n; i++)
        {
            double u = (i + 0.5) / n, x = Mix(a.X, b.X, u), y = Mix(a.Y, b.Y, u), l = len * (i % 3 == 0 ? 1 : 0.5 + 0.3 * r.NextDouble()), w = Math.Max(2, l * 0.13);
            using (var br = new SolidBrush(A(c, al))) g.FillPolygon(br, new[] { new PointF(F(x - w), F(y)), new PointF(F(x + w), F(y)), new PointF(F(x + w * 0.6), F(y + dirY * l)) });
        }
    }

    // ======================= predators (side view, head to +x, drawn in a ~1000 unit box) =======================
    // viperfish: long thin silver-dark body, fangs too big to close the mouth, belly lights
    static void Viperfish(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 3 * Math.Sin(t * 1.1), dir);
        Color body = Sh(Color.FromArgb(70, 92, 112), Math.Max(0.12, lit), water), dk = Sh(Color.FromArgb(26, 34, 46), Math.Max(0.1, lit), water), tooth = Sh(Color.FromArgb(235, 240, 232), Math.Max(0.3, lit), water);
        var top = new List<PointF>(); var bot = new List<PointF>();
        for (int i = 0; i <= 30; i++)
        {
            double u = i / 30.0, xx = -520 + 800 * u, sw = 26 * Math.Sin(t * 5 - u * 7) * (1 - u), hh = 18 + 66 * Math.Pow(u, 1.4);
            top.Add(new PointF(F(xx), F(sw - hh))); bot.Add(new PointF(F(xx), F(sw + hh * 0.8)));
        }
        top.Add(new PointF(390, -60)); top.Add(new PointF(430, -30));
        bot.Reverse(); top.AddRange(bot);
        using (var br = new LinearGradientBrush(new RectangleF(-540, -100, 1000, 200), A(body, a), A(dk, a), 90f)) g.FillClosedCurve(br, top.ToArray(), FillMode.Winding, 0.2f);
        using (var br = new SolidBrush(A(dk, a))) g.FillPolygon(br, new[] { new PointF(-505, 0), new PointF(-610, -70), new PointF(-575, 0), new PointF(-610, 70) });
        // long dorsal ray with a light on its tip
        using (var pen = new Pen(A(body, a), 7f)) g.DrawBezier(pen, 120, -70, 150, -260, 300, -280, 400, F(-190 + 16 * Math.Sin(t * 2)));
        SoftEllipse(g, 400, -190 + 16 * Math.Sin(t * 2), 60, 60, BioC, a);
        // gaping lower jaw + fangs
        using (var br = new SolidBrush(A(Color.FromArgb(5, 3, 6), a))) g.FillPolygon(br, new[] { new PointF(200, -5), new PointF(440, -28), new PointF(455, 110), new PointF(250, 60) });
        using (var br = new SolidBrush(A(dk, a))) g.FillPolygon(br, new[] { new PointF(190, 40), new PointF(480, 118), new PointF(470, 150), new PointF(200, 95) });
        Needles(g, new PointF(270, -12), new PointF(430, -26), 6, 120, 1, tooth, a, 3);
        Needles(g, new PointF(290, 78), new PointF(478, 120), 6, 150, -1, tooth, a, 4);
        // eye + photophores
        SoftEllipse(g, 300, -48, 80, 70, Color.FromArgb(120, 255, 190), 0.7 * a);
        Disc(g, 300, -48, 26, Color.FromArgb(190, 255, 215), a); Disc(g, 306, -48, 12, Color.Black, a);
        for (int k = 0; k < 16; k++) Disc(g, 180 - k * 40, 46 - k * 2.4, 6, BioC, a * (0.5 + 0.5 * Math.Max(0, Math.Sin(t * 2 - k * 0.5))));
        g.Restore(st);
    }
    // fangtooth: a small fish that is almost all head and teeth
    static void Fangtooth(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 6 * Math.Sin(t * 1.7), dir);
        Color body = Sh(Color.FromArgb(104, 66, 52), Math.Max(0.12, lit), water), dk = Sh(Color.FromArgb(40, 24, 22), Math.Max(0.1, lit), water), tooth = Sh(Color.FromArgb(238, 232, 215), Math.Max(0.3, lit), water);
        double wag = Math.Sin(t * 7) * 50;
        using (var br = new SolidBrush(A(dk, a))) g.FillPolygon(br, new[] { new PointF(-300, -30), new PointF(-500, F(-190 + wag)), new PointF(-440, F(wag * 0.4)), new PointF(-500, F(180 + wag)), new PointF(-300, 40) });
        using (var p = new GraphicsPath())
        {
            p.AddClosedCurve(new[] { new PointF(-340, -20), new PointF(-120, -260), new PointF(200, -300), new PointF(400, -170), new PointF(430, -20), new PointF(200, 20), new PointF(430, 150), new PointF(300, 280), new PointF(-80, 240) }, 0.35f);
            using (var br = new LinearGradientBrush(new RectangleF(-350, -300, 800, 600), A(body, a), A(dk, a), 90f)) g.FillPath(br, p);
            using (var pen = new Pen(A(Color.FromArgb(180, 150, 135), a * 0.35 * lit), 8f)) g.DrawPath(pen, p);
        }
        var r = new Random(6);
        for (int i = 0; i < 70; i++) Disc(g, -280 + r.NextDouble() * 580, -220 + r.NextDouble() * 430, 5 + r.NextDouble() * 12, dk, a * 0.6);
        using (var br = new SolidBrush(A(Color.FromArgb(10, 3, 4), a))) g.FillPolygon(br, new[] { new PointF(60, 10), new PointF(430, -60), new PointF(450, 180) });
        Needles(g, new PointF(140, -2), new PointF(420, -56), 6, 140, 1, tooth, a, 7);
        Needles(g, new PointF(140, 40), new PointF(436, 170), 6, 165, -1, tooth, a, 8);
        Disc(g, 220, -150, 48, Color.FromArgb(20, 14, 12), a); Disc(g, 226, -154, 27, Color.FromArgb(225, 235, 215), a); Disc(g, 232, -154, 12, Color.Black, a);
        g.Restore(st);
    }
    // gulper (pelican) eel: an enormous black pouch of a mouth on a whip-thin body with a glowing tail tip
    static void GulperEel(Graphics g, double x, double y, double len, int dir, double t, double gape, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 4 * Math.Sin(t * 0.6), dir);
        Color skin = Sh(Color.FromArgb(52, 46, 62), Math.Max(0.14, lit), water), rim = Sh(Color.FromArgb(150, 140, 170), Math.Max(0.15, lit), water);
        // tail whip
        var tail = new PointF[26];
        for (int i = 0; i < 26; i++) { double u = i / 25.0; tail[i] = new PointF(F(60 - 760 * u), F(20 + Math.Sin(t * 2.2 - u * 8) * 90 * u)); }
        for (int i = 0; i < 25; i++) Line(g, tail[i].X, tail[i].Y, tail[i + 1].X, tail[i + 1].Y, skin, 56 * (1 - i / 26.0) + 5, a);
        SoftEllipse(g, tail[25].X, tail[25].Y, 70, 70, Color.FromArgb(255, 90, 140), a);
        double o = 70 + 230 * gape;
        using (var p = new GraphicsPath())
        {
            p.AddBezier(40, -30, 200, -120, 380, F(-60 - o), 540, F(-30 - o * 0.65));
            p.AddBezier(540, F(-30 - o * 0.65), 400, -10, 420, 20, 520, F(40 + o));
            p.AddBezier(520, F(40 + o), 330, F(120 + o * 1.1), 120, 130, 30, 40);
            p.CloseFigure();
            using (var br = new LinearGradientBrush(new RectangleF(0, -400, 600, 800), A(skin, a), A(Lerp(skin, Color.Black, 0.55), a), 90f)) g.FillPath(br, p);
            using (var pen = new Pen(A(rim, a * 0.55), 5f)) g.DrawPath(pen, p);
        }
        using (var p = new GraphicsPath()) { p.AddClosedCurve(new[] { new PointF(150, -20), new PointF(520, F(-20 - o * 0.55)), new PointF(440, 10), new PointF(505, F(30 + o * 0.85)), new PointF(240, F(40 + o * 0.5)) }, 0.35f); using (var br = new SolidBrush(A(Color.FromArgb(4, 1, 5), a))) g.FillPath(br, p); }
        for (int k = 0; k < 7; k++) Line(g, 90 + k * 30, 55 + k * 4, 150 + k * 40, 70 + o * 0.55, rim, 3, a * 0.2);
        Disc(g, 480, F(-45 - o * 0.5), 14, Color.FromArgb(210, 235, 255), a);
        g.Restore(st);
    }
    // black dragonfish: invisible body, needle teeth, and a red "searchlight" most animals cannot see
    static void Dragonfish(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 3 * Math.Sin(t * 1.3), dir);
        Color body = Sh(Color.FromArgb(40, 36, 40), Math.Max(0.1, lit), water), rim = Color.FromArgb(120, 150, 165), tooth = Color.FromArgb(215, 225, 230);
        var top = new List<PointF>(); var bot = new List<PointF>();
        for (int i = 0; i <= 28; i++) { double u = i / 28.0, xx = -540 + 880 * u, sw = 34 * Math.Sin(t * 4.5 - u * 8) * (1 - u), hh = 14 + 62 * Math.Sin(Math.PI * Math.Min(0.9, u * 0.85)); top.Add(new PointF(F(xx), F(sw - hh))); bot.Add(new PointF(F(xx), F(sw + hh * 0.85))); }
        bot.Reverse(); top.AddRange(bot);
        using (var p = new GraphicsPath()) { p.AddClosedCurve(top.ToArray(), 0.25f); using (var br = new SolidBrush(A(body, a))) g.FillPath(br, p); using (var pen = new Pen(A(rim, a * 0.35), 4f)) g.DrawPath(pen, p); }
        using (var br = new SolidBrush(A(Color.FromArgb(5, 2, 3), a))) g.FillPolygon(br, new[] { new PointF(170, 5), new PointF(380, -22), new PointF(390, 60) });
        Needles(g, new PointF(210, 0), new PointF(370, -20), 7, 52, 1, tooth, a, 9);
        Needles(g, new PointF(210, 18), new PointF(385, 58), 7, 60, -1, tooth, a, 10);
        // chin barbel with a lure
        using (var pen = new Pen(A(rim, a * 0.7), 4f)) g.DrawBezier(pen, 300, 40, 330, 190, 440, 200, 470, F(250 + 20 * Math.Sin(t * 2.5)));
        SoftEllipse(g, 470, 250 + 20 * Math.Sin(t * 2.5), 55, 55, BioG, a);
        // red searchlight under the eye + the beam it throws
        Disc(g, 270, -32, 17, Color.FromArgb(205, 225, 255), a); Disc(g, 274, -32, 7, Color.Black, a);
        SoftEllipse(g, 245, 2, 110, 80, Color.FromArgb(255, 40, 30), a);
        using (var br = new LinearGradientBrush(new RectangleF(240, -150, 700, 300), Color.FromArgb(B(70 * a), 255, 30, 20), Color.FromArgb(0, 255, 30, 20), 0f)) g.FillPolygon(br, new[] { new PointF(250, 2), new PointF(920, -130), new PointF(920, 140) });
        for (int k = 0; k < 14; k++) Disc(g, 140 - k * 44, 48 - k * 2, 5, BioB, a * 0.8);
        g.Restore(st);
    }
    // frilled shark: eel-like "living fossil" with frilly gills and rows of trident teeth
    static void FrilledShark(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 2 * Math.Sin(t * 0.8), dir);
        Color skin = Sh(Color.FromArgb(106, 92, 84), Math.Max(0.1, lit), water), dk = Sh(Color.FromArgb(52, 44, 42), Math.Max(0.08, lit), water);
        var top = new List<PointF>(); var bot = new List<PointF>();
        for (int i = 0; i <= 36; i++) { double u = i / 36.0, xx = -520 + 940 * u, sw = 66 * Math.Sin(t * 2.6 - u * 7.5) * (1 - u * 0.85), hh = 10 + 62 * Math.Pow(Math.Sin(Math.PI * Math.Min(0.86, u * 0.82 + 0.04)), 0.8); top.Add(new PointF(F(xx), F(sw - hh))); bot.Add(new PointF(F(xx), F(sw + hh * 0.9))); }
        bot.Reverse(); top.AddRange(bot);
        using (var br = new LinearGradientBrush(new RectangleF(-540, -140, 1000, 280), A(skin, a), A(dk, a), 90f)) g.FillClosedCurve(br, top.ToArray(), FillMode.Winding, 0.25f);
        using (var br = new SolidBrush(A(dk, a))) { g.FillPolygon(br, new[] { new PointF(-250, 46), new PointF(-380, 130), new PointF(-180, 66) }); g.FillPolygon(br, new[] { new PointF(-300, -50), new PointF(-420, -118), new PointF(-220, -62) }); }
        for (int k = 0; k < 6; k++) using (var pen = new Pen(A(Color.FromArgb(150, 62, 60), a * Math.Max(0.35, lit)), 6f)) g.DrawBezier(pen, 250 - k * 24, -52, 232 - k * 24, -16, 262 - k * 24, 20, 240 - k * 24, 56);
        using (var br = new SolidBrush(A(Color.FromArgb(14, 6, 7), a))) g.FillPolygon(br, new[] { new PointF(300, 18), new PointF(446, 6), new PointF(430, 62), new PointF(320, 60) });
        var tc = Sh(Color.FromArgb(238, 238, 230), Math.Max(0.3, lit), water);
        Needles(g, new PointF(310, 18), new PointF(440, 8), 10, 24, 1, tc, a, 12); Needles(g, new PointF(318, 58), new PointF(428, 60), 9, 22, -1, tc, a, 13);
        Disc(g, 370, -24, 19, Color.FromArgb(150, 255, 200), a); Disc(g, 374, -24, 9, Color.Black, a);
        g.Restore(st);
    }
    // giant squid: long mantle, arms trailing, huge eye
    static void GiantSquid(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 4 * Math.Sin(t * 0.7), dir);
        Color skin = Sh(Color.FromArgb(176, 62, 48), Math.Max(0.12, lit), water), dk = Sh(Color.FromArgb(104, 30, 28), Math.Max(0.1, lit), water);
        // mantle points to -x, arms stream to +x
        using (var br = new SolidBrush(A(dk, a))) { g.FillClosedCurve(br, new[] { new PointF(-490, 0), new PointF(-380, -135), new PointF(-300, -40) }, FillMode.Winding, 0.4f); g.FillClosedCurve(br, new[] { new PointF(-490, 0), new PointF(-380, 135), new PointF(-300, 40) }, FillMode.Winding, 0.4f); }
        for (int arm = 0; arm < 10; arm++)
        {
            double spread = (arm - 4.5) / 4.5; bool longArm = arm == 2 || arm == 7;
            double reach = longArm ? 760 : 430 + 40 * Math.Sin(arm * 2.1);
            var pts = new PointF[12];
            for (int i = 0; i < 12; i++) { double u = i / 11.0; pts[i] = new PointF(F(60 + reach * u), F(spread * (45 + 150 * Math.Sin(u * Math.PI * 0.8)) + Math.Sin(t * 2.4 + arm * 1.3 - u * 6) * 60 * u)); }
            for (int i = 0; i < 11; i++) Line(g, pts[i].X, pts[i].Y, pts[i + 1].X, pts[i + 1].Y, arm % 2 == 0 ? skin : dk, (longArm ? 20 : 44) * (1 - i / 12.5) + 5, a);
            if (longArm) using (var br = new SolidBrush(A(skin, a))) g.FillEllipse(br, pts[11].X - 34, pts[11].Y - 20, 68, 40);
            for (int i = 2; i < 10; i += 2) Disc(g, pts[i].X, pts[i].Y, 6 - i * 0.3, Color.FromArgb(235, 190, 170), a * 0.6 * lit);
        }
        using (var p = new GraphicsPath()) { p.AddClosedCurve(new[] { new PointF(-500, 0), new PointF(-300, -86), new PointF(-40, -100), new PointF(90, -66), new PointF(90, 66), new PointF(-40, 100), new PointF(-300, 86) }, 0.35f); using (var br = new LinearGradientBrush(new RectangleF(-520, -110, 640, 220), A(skin, a), A(dk, a), 90f)) g.FillPath(br, p); }
        Disc(g, 55, -30, 46, Color.FromArgb(20, 8, 8), a); Disc(g, 58, -32, 34, Color.FromArgb(235, 215, 140), a); Disc(g, 66, -32, 17, Color.Black, a); Disc(g, 54, -42, 7, Color.White, a);
        g.Restore(st);
    }
    // bigfin squid: two huge ribbon fins, then arms that bend at "elbows" and hang for metres. Seen below 4,000 m.
    static void BigfinSquid(Graphics g, double x, double y, double s, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, s, 2 * Math.Sin(t * 0.35), 1);
        Color skin = Sh(Color.FromArgb(190, 150, 140), Math.Max(0.2, lit), water);
        double f = Math.Sin(t * 1.4) * 14;
        using (var br = new SolidBrush(A(skin, a * 0.55)))
        {
            g.FillClosedCurve(br, new[] { new PointF(0, -150), new PointF(-86, F(-196 - f)), new PointF(-110, F(-128 + f)), new PointF(-20, -90) }, FillMode.Winding, 0.5f);
            g.FillClosedCurve(br, new[] { new PointF(0, -150), new PointF(86, F(-196 + f)), new PointF(110, F(-128 - f)), new PointF(20, -90) }, FillMode.Winding, 0.5f);
        }
        using (var br = new SolidBrush(A(skin, a * 0.9))) { g.FillEllipse(br, -30, -170, 60, 110); g.FillEllipse(br, -22, -76, 44, 46); }
        Disc(g, -15, -54, 8, Color.FromArgb(10, 6, 8), a); Disc(g, 15, -54, 8, Color.FromArgb(10, 6, 8), a);
        var r = new Random(14);
        for (int arm = 0; arm < 8; arm++)
        {
            int side = arm < 4 ? -1 : 1; double k = arm % 4;
            double ex = side * (62 + k * 34), ey = 6 + k * 10 + Math.Sin(t * 0.8 + arm) * 6;     // the elbow
            using (var pen = new Pen(A(skin, a * 0.85), 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, side * 8, -34, F(side * (24 + k * 8)), F(-20 + k * 6), F(ex * 0.7), F(ey - 18), F(ex), F(ey));
            var pts = new PointF[10];
            double drop = 320 + r.NextDouble() * 190;
            for (int i = 0; i < 10; i++) { double u = i / 9.0; pts[i] = new PointF(F(ex + side * 14 * u + Math.Sin(t * 0.9 + arm + u * 3) * 18 * u), F(ey + drop * u)); }
            using (var pen = new Pen(A(skin, a * 0.62), 2.6f)) g.DrawCurve(pen, pts);
        }
        SoftEllipse(g, 0, -90, 150, 140, Color.FromArgb(255, 200, 190), 0.12 * a);
        g.Restore(st);
    }
    // a distant shark shape, no detail: something large out there
    static void FarShark(Graphics g, double x, double y, double len, int dir, double t, Color c, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 0, dir);
        var top = new List<PointF>(); var bot = new List<PointF>();
        for (int i = 0; i <= 24; i++) { double u = i / 24.0, xx = -440 + 940 * u, sw = 40 * Math.Sin(t * 1.8 - u * 4) * (1 - u), hh = 8 + 108 * Math.Pow(Math.Sin(Math.PI * Math.Min(0.96, u * 0.9 + 0.05)), 1.1); top.Add(new PointF(F(xx), F(sw - hh))); bot.Add(new PointF(F(xx), F(sw + hh * 0.75))); }
        bot.Reverse(); top.AddRange(bot);
        double wag = Math.Sin(t * 1.8) * 40;
        using (var br = new SolidBrush(A(c, a)))
        {
            g.FillClosedCurve(br, top.ToArray(), FillMode.Winding, 0.25f);
            g.FillPolygon(br, new[] { new PointF(-420, F(wag * 0.5)), new PointF(-590, F(-190 + wag)), new PointF(-505, F(wag)), new PointF(-560, F(110 + wag)) });
            g.FillPolygon(br, new[] { new PointF(-20, -100), new PointF(-70, -215), new PointF(110, -96) });
            g.FillPolygon(br, new[] { new PointF(110, 60), new PointF(-30, 200), new PointF(180, 74) });
        }
        g.Restore(st);
    }
    // abyssal grenadier (rattail): big head and eyes, tail tapering to a thread
    static void Grenadier(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, Math.Sin(t) * 2, dir);
        Color skin = Sh(Color.FromArgb(150, 138, 128), Math.Max(0.12, lit), water);
        var top = new List<PointF>(); var bot = new List<PointF>();
        for (int i = 0; i <= 24; i++) { double u = i / 24.0, xx = -520 + 940 * u, sw = 36 * Math.Sin(t * 3 - u * 6) * (1 - u), hh = 4 + 96 * Math.Pow(u, 1.7); top.Add(new PointF(F(xx), F(sw - hh))); bot.Add(new PointF(F(xx), F(sw + hh * 0.7))); }
        top.Add(new PointF(480, -30)); bot.Reverse(); top.AddRange(bot);
        using (var br = new SolidBrush(A(skin, a))) { g.FillClosedCurve(br, top.ToArray(), FillMode.Winding, 0.25f); g.FillPolygon(br, new[] { new PointF(190, -80), new PointF(140, -200), new PointF(270, -92) }); }
        Disc(g, 350, -28, 38, Color.FromArgb(14, 12, 14), a); Disc(g, 356, -34, 11, Color.FromArgb(170, 255, 220), a);
        g.Restore(st);
    }
    static void Cucumber(Graphics g, double x, double y, double s, double lit, Color water, double a)
    {
        if (a * lit <= 0.02) return;
        Color c = Sh(Color.FromArgb(196, 150, 168), lit, water);
        using (var br = new SolidBrush(A(Color.Black, a * 0.35))) g.FillEllipse(br, F(x - s), F(y + s * 0.18), F(s * 2), F(s * 0.3));
        using (var br = new SolidBrush(A(c, a * 0.85))) g.FillEllipse(br, F(x - s), F(y - s * 0.3), F(s * 2), F(s * 0.6));
        for (int k = 0; k < 6; k++) Line(g, x - s * 0.8 + k * s * 0.3, y - s * 0.22, x - s * 0.85 + k * s * 0.31, y - s * 0.5, c, Math.Max(1.5, s * 0.07), a * 0.8);
    }
    static void Rock(Graphics g, double x, double y, double s, double lit, Color water, double a, int seed)
    {
        if (a * lit <= 0.02) return;
        var r = new Random(seed);
        var pts = new PointF[9];
        for (int i = 0; i < 9; i++) { double an = i / 9.0 * 6.283, rr = s * (0.65 + 0.5 * r.NextDouble()); pts[i] = new PointF(F(x + Math.Cos(an) * rr), F(y + Math.Sin(an) * rr * 0.5)); }
        using (var br = new SolidBrush(A(Color.Black, a * 0.45))) g.FillEllipse(br, F(x - s * 1.2), F(y + s * 0.2), F(s * 2.4), F(s * 0.45));
        using (var br = new LinearGradientBrush(new RectangleF(F(x - s * 1.3), F(y - s), F(s * 2.6), F(s * 2)), A(Sh(Color.FromArgb(120, 112, 100), lit, water), a), A(Sh(Color.FromArgb(34, 30, 28), lit, water), a), 90f)) g.FillPolygon(br, pts);
    }
    // big soft particles rushing past close to the visor
    static void NearBokeh(Graphics g, double t, double a, double sink)
    {
        if (a <= 0.01) return;
        var r = new Random(501);
        for (int i = 0; i < 11; i++)
        {
            double x = r.NextDouble() * W, sz = 14 + 30 * r.NextDouble(), sp = (260 + 380 * r.NextDouble()) * Math.Max(0.06, Math.Abs(sink));
            double y = (r.NextDouble() * (H + 300) - t * sp) % (H + 300); if (y < 0) y += H + 300; y -= 150;
            SoftEllipse(g, x + 20 * Math.Sin(t * 0.7 + i), y, sz, sz, Color.FromArgb(200, 215, 220), 0.14 * a);
        }
    }

    // a distant row of trench wall: just a ragged shape in the murk
    static void FarWalls(Graphics g, double off, double gap, Color c)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            var pts = new List<PointF>();
            double edge = W / 2.0 + side * gap;
            for (double y = -100; y <= H + 100; y += 24)
            {
                double yy = y + off, n = 90 * Math.Sin(yy * 0.007 + side * 2) + 55 * Math.Sin(yy * 0.019 + side) + 25 * Math.Sin(yy * 0.053);
                pts.Add(new PointF(F(edge - side * n), F(y)));
            }
            double outer = side < 0 ? -300 : W + 300;
            pts.Add(new PointF(F(outer), H + 100)); pts.Add(new PointF(F(outer), -100));
            using (var br = new SolidBrush(c)) g.FillPolygon(br, pts.ToArray());
        }
    }

    // supergiant amphipod: armoured segments, hooked legs, feelers, a flat dark eye
    static void BigAmphipod(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 5 * Math.Sin(t * 0.9), dir);
        Color shell = Sh(Color.FromArgb(232, 214, 192), Math.Max(0.2, lit), water), dk = Sh(Color.FromArgb(140, 104, 88), Math.Max(0.15, lit), water);
        // legs: two-jointed, rowing, tipped with hooks
        for (int k = 0; k < 9; k++)
        {
            double bx = 250 - k * 68, by = 60 + 50 * Math.Sin(Math.PI * (k + 1) / 11.0), sw = 40 * Math.Sin(t * 6 + k * 0.9);
            var pts = new[] { new PointF(F(bx), F(by)), new PointF(F(bx - 30 + sw), F(by + 120)), new PointF(F(bx + 10 + sw * 1.4), F(by + 215)), new PointF(F(bx + 48 + sw * 1.4), F(by + 204)) };
            using (var pen = new Pen(A(k % 2 == 0 ? shell : dk, a * 0.95), k < 2 ? 24f : 16f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawLines(pen, pts);
        }
        // overlapping armour plates along a curled back
        for (int k = 10; k >= 0; k--)
        {
            double u = k / 10.0, cx = 300 - 720 * u, cy = -70 * Math.Sin(Math.PI * Math.Min(1, u * 1.05)) + 130 * u * u * u, rx = 78 - 26 * u, ry = 135 - 80 * u * u;
            using (var p = new GraphicsPath())
            {
                p.AddEllipse(F(cx - rx), F(cy - ry), F(2 * rx), F(2 * ry));
                using (var br = new LinearGradientBrush(new RectangleF(F(cx - rx), F(cy - ry - 2), F(2 * rx), F(2 * ry + 4)), A(shell, a), A(dk, a), 90f)) g.FillPath(br, p);
                using (var pen = new Pen(A(Lerp(dk, Color.Black, 0.4), a * 0.85), 6f)) g.DrawPath(pen, p);
            }
            Line(g, cx - rx * 0.3, cy - ry * 0.72, cx + rx * 0.25, cy - ry * 0.8, Color.White, 5, a * 0.3 * lit);
        }
        // head, eye, feelers
        using (var br = new SolidBrush(A(shell, a))) g.FillEllipse(br, 300, -90, 160, 170);
        using (var br = new SolidBrush(A(Color.FromArgb(40, 12, 10), a))) g.FillEllipse(br, 382, -52, 40, 76);
        Disc(g, 396, -32, 7, Color.FromArgb(255, 190, 170), a);
        using (var pen = new Pen(A(shell, a * 0.9), 11f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawBezier(pen, 440, -50, 560, -170, 700, F(-150 + 30 * Math.Sin(t * 3)), 780, F(-40 + 40 * Math.Sin(t * 2.2)));
            g.DrawBezier(pen, 448, 10, 560, 20, 620, F(120 + 24 * Math.Sin(t * 2.7)), 720, F(150 + 30 * Math.Sin(t * 3.1)));
        }
        g.Restore(st);
    }

    // ======================= behind the scene's own subjects =======================
    static void FearBack(Graphics g, double t, DView v)
    {
        var c = fearC; string s = fearS; if (c == null || s == null) return;
        double lt = c.lt;
        Color w = WaterCol(v.d), shade = Lerp(w, Color.Black, 0.65);
        switch (s)
        {
            case "a4_twilight":   // two big shapes crossing far off
                Blurred(g, 5, 0.85, g2 => FarShark(g2, Mix(W * 1.25, W * 0.15, lt / c.Dur), H * 0.42, 620, -1, t, shade, 1));
                Blurred(g, 9, 0.55, g2 => FarShark(g2, Mix(-W * 0.2, W * 0.45, lt / c.Dur), H * 0.7, 900, 1, t + 3, shade, 1));
                break;
            case "a4_migrate":    // something hunting the column of animals
                Blurred(g, 6, 0.8 * Lin(lt, 6, 8), g2 => FarShark(g2, Mix(-W * 0.25, W * 1.3, Lin(lt, 6, c.Dur)), H * 0.5 + 70 * Math.Sin(lt * 0.5), 980, 1, t, shade, 1));
                break;
            case "a4_lastlight":
                Blurred(g, 7, 0.6 * (1 - Lin(lt, c.Dur - 3, c.Dur - 1)), g2 => FarShark(g2, Mix(W * 1.3, -W * 0.3, lt / c.Dur), H * 0.3, 1250, -1, t, Color.FromArgb(0, 4, 10), 1));
                break;
            case "a4_hadal": case "a4_dumbo": case "a4_snail": case "a4_crack": case "a4_plane":
                // two farther rows of trench wall give the drop a sense of distance
                Blurred(g, 8, 0.8, g2 => FarWalls(g2, v.d * 0.9 + 400, 430, Color.FromArgb(14, 26, 32)));
                Blurred(g, 4, 0.9, g2 => FarWalls(g2, v.d * 1.6 + 900, 600, Color.FromArgb(5, 9, 13)));
                break;
        }
    }

    // ======================= in front, under the visor and HUD =======================
    static void FearFront(Graphics g, DView v)
    {
        var c = fearC; string s = fearS; if (c == null || s == null || v == null) return;
        double t = c.t, lt = c.lt;
        Color w = WaterCol(v.d);
        bool lampScene = v.lamp > 0.01 && s != "a4_people" && s != "a4_end";
        double sway = lampScene ? 1 : 0, lx = W * v.lampX + sway * (120 * Math.Sin(t * 0.43) + 40 * Math.Sin(t * 1.31)), ly = H * v.lampY + sway * (46 * Math.Sin(t * 0.57 + 1));

        // creatures that need the lamp's shadowing are drawn before the darkness
        switch (s)
        {
            case "a4_lamp":
            {
                double th = c.Cue("hit", 0.5);
                if (lt > th)
                {
                    double a = Lin(lt, th, th + 0.25), k = lt - th;
                    Fangtooth(g, W * 0.24 + 30 * k, H * 0.4, 300, 1, t, 0.85, w, a);
                    Viperfish(g, W * 0.36 - 20 * k, H * 0.74, 520, 1, t, 0.8, w, a);
                    Fangtooth(g, W * 0.46 + 14 * k, H * 0.22, 170, -1, t + 2, 0.7, w, a);
                }
                break;
            }
            case "a4_glow":
                Dragonfish(g, Mix(-420, W * 0.46, EOut(Lin(lt, 2.2, c.Dur))), H * 0.42, 560, 1, t, 0.35, w, Lin(lt, 2.2, 3.0));
                break;
            case "a4_whale":
            {
                double tb = c.Cue("boom", c.E(0) - 0.5);
                double k = Lin(lt, tb - 1.4, tb + 4.5);
                if (k > 0 && k < 1) GiantSquid(g, Mix(-W * 0.35, W * 0.56, EOut(k)), H * 0.72 - 40 * k, 760, -1, t, 0.85, w, Fade(lt, tb - 1.4, tb + 4.5, 0.6, 0.8));
                Viperfish(g, Mix(W * 1.15, W * 0.4, Lin(lt, 0, 6)), H * 0.2, 330, -1, t, 0.7, w, Fade(lt, 0.2, 6, 0.8, 0.8));
                break;
            }
            case "a4_titanic":
            {
                double k = Lin(lt, 0.2, 5.2);
                if (k > 0 && k < 1) GulperEel(g, Mix(-300, W * 1.2, k), H * 0.42, 640, 1, t, 0.5 + 0.5 * Math.Sin(k * Math.PI * 3), 0.9, w, Fade(lt, 0.2, 5.2, 0.6, 0.6));
                Fangtooth(g, Mix(W * 1.1, W * 0.55, EOut(Lin(lt, c.Dur - 4.5, c.Dur))), H * 0.3, 230, -1, t, 0.8, w, Lin(lt, c.Dur - 4.5, c.Dur - 3.8));
                break;
            }
            case "a4_hadal":
            {
                double k = Lin(lt, 1.0, c.Dur + 1.5);
                if (k > 0) BigAmphipod(g, Mix(W * 1.15, W * 0.4, EOut(k)), H * 0.6 + 24 * Math.Sin(t * 1.2), 430, -1, t, 0.85, w, 1);
                break;
            }
            case "a4_abyss":
            {
                double a = Lin(lt, 0.8, 2.6);
                BigfinSquid(g, Mix(W * 0.68, W * 0.55, lt / c.Dur), H * 0.42 + 12 * Math.Sin(t * 0.5), Mix(0.85, 1.15, lt / c.Dur), t, 0.9, w, a);
                break;
            }
            case "a4_floor": case "a4_edge":
            {
                double fa = s == "a4_floor" ? Lin(lt, 2.2, 3.4) : 1 - Lin(lt, 2.5, 4);
                var spots = new[] { new[] { 0.12, 0.86, 62.0 }, new[] { 0.84, 0.9, 78.0 }, new[] { 0.66, 0.66, 26.0 }, new[] { 0.3, 0.62, 20.0 }, new[] { 0.9, 0.7, 36.0 } };
                for (int i = 0; i < spots.Length; i++)
                {
                    double x = W * spots[i][0], y = H * spots[i][1], lit = LitAt(v, x, y);
                    if (i % 2 == 0) Rock(g, x, y, spots[i][2], lit, w, fa, 30 + i); else Cucumber(g, x, y, spots[i][2] * 0.7, lit, w, fa);
                }
                if (s == "a4_floor") Grenadier(g, Mix(W * 1.2, W * 0.35, Lin(lt, 5, c.Dur)), H * 0.55 + 14 * Math.Sin(t), 460, -1, t, 0.85, w, Lin(lt, 5, 6));
                break;
            }
            case "a4_floorlife": case "a4_bottom": case "a4_amphipods": case "a4_bag":
            {
                var spots = new[] { new[] { 0.09, 0.8, 54.0 }, new[] { 0.88, 0.76, 40.0 }, new[] { 0.75, 0.64, 20.0 }, new[] { 0.22, 0.66, 24.0 }, new[] { 0.94, 0.93, 90.0 } };
                for (int i = 0; i < spots.Length; i++)
                {
                    double x = W * spots[i][0], y = H * spots[i][1], lit = LitAt(v, x, y);
                    if (i % 2 == 0) Rock(g, x, y, spots[i][2], lit, w, 1, 50 + i); else Cucumber(g, x, y, spots[i][2] * 0.8, lit, w, 1);
                }
                break;
            }
        }
        // out-of-focus rock sliding past your shoulder in the trench
        if (s == "a4_hadal" || s == "a4_snail" || s == "a4_plane")
        {
            double yy = H * 1.3 - (lt * 330 % (H * 2.2));
            Blurred(g, 12, 0.96, g2 => { Rock(g2, -40, yy, 330, 0.18, w, 1, 71); Rock(g2, W + 60, yy + H * 0.8, 300, 0.16, w, 1, 72); });
        }
        NearBokeh(g, t, lampScene ? 1 : 0.35 * C01(v.d / 200), v.sink);

        if (lampScene)
        {
            double flick = 1;
            if (s == "a4_crack") { double th = c.Cue("hit", c.E(0) - 0.4); if (lt > th && lt < th + 0.7) flick = Math.Sin((lt - th) * 55) > 0.2 ? 0 : 1; }
            if (s == "a4_bottom") { double tm = c.Cue("moan", c.Dur - 1.5); if (lt > tm - 0.9 && lt < tm - 0.25) flick = Math.Sin(lt * 61) > 0 ? 0 : 1; }
            var nc = g.Save(); DarkAround(g, lx, ly); g.Restore(nc);
            if (flick < 0.5) using (var br = new SolidBrush(Color.FromArgb(225, 0, 1, 3))) g.FillRectangle(br, -80, -80, W + 160, H + 160);
        }

        // things that make their own light, drawn on top of the dark
        switch (s)
        {
            case "a4_lastlight":
                GlowEyes(g, W * 0.72, H * 0.62, 74, 9, Color.FromArgb(120, 255, 200), lt, c.Dur - 3.6, 3.2);
                break;
            case "a4_dark":
                GlowEyes(g, W * 0.3, H * 0.58, 90, 11, Color.FromArgb(120, 255, 200), lt, 1.0, 3.4);
                GlowEyes(g, W * 0.74, H * 0.34, 54, 7, Color.FromArgb(255, 190, 90), lt, 2.8, 2.8);
                GlowEyes(g, W * 0.52, H * 0.7, 170, 19, Color.FromArgb(255, 80, 60), lt, c.Dur - 3.0, 2.7);
                break;
            case "a4_glow":
            {
                double a = Lin(lt, 3.4, 3.8) * (1 - Lin(lt, c.Dur - 0.5, c.Dur));
                IdTag(g, Mix(-420, W * 0.46, EOut(Lin(lt, 2.2, c.Dur))), H * 0.42, 640, 250, "STOPLIGHT LOOSEJAW", "HUNTS WITH RED LIGHT MOST PREY CAN'T SEE", a);
                break;
            }
            case "a4_angler":
                GlowEyes(g, W * 0.2, H * 0.7, 46, 6, Color.FromArgb(120, 255, 200), lt, 0.4, 2.2);
                break;
            case "a4_lamp":
            {
                double th = c.Cue("hit", 0.5);
                IdTag(g, W * 0.36 - 20 * (lt - th), H * 0.74, 560, 210, "VIPERFISH", "FANGS TOO BIG TO FIT IN ITS MOUTH", Lin(lt, th + 0.5, th + 0.8));
                break;
            }
            case "a4_whale":
            {
                double tb = c.Cue("boom", c.E(0) - 0.5), k = Lin(lt, tb - 1.4, tb + 4.5);
                IdTag(g, Mix(-W * 0.35, W * 0.56, EOut(k)) - 60, H * 0.72 - 40 * k, 720, 250, "GIANT SQUID", "EYES AS BIG AS DINNER PLATES", Fade(lt, tb + 0.4, tb + 4.0, 0.3, 0.5));
                break;
            }
            case "a4_titanic":
            {
                double k = Lin(lt, 0.2, 5.2);
                IdTag(g, Mix(-300, W * 1.2, k) + 60, H * 0.42, 520, 330, "GULPER EEL", "A MOUTH THAT BALLOONS WIDE OPEN", Fade(lt, 1.4, 4.4, 0.3, 0.4));
                break;
            }
            case "a4_abyss":
                IdTag(g, Mix(W * 0.68, W * 0.55, lt / c.Dur), H * 0.44, 460, 640, "BIGFIN SQUID", "RARELY SEEN. SEVERAL METRES LONG", Fade(lt, 3.0, c.Dur - 0.3, 0.4, 0.4));
                break;
            case "a4_hadal":
                IdTag(g, Mix(W * 1.15, W * 0.4, EOut(Lin(lt, 1.0, c.Dur + 1.5))), H * 0.6, 460, 240, "SUPERGIANT AMPHIPOD", "A SHRIMP-LIKE SCAVENGER UP TO 34 CM", Fade(lt, 2.6, c.Dur - 0.2, 0.4, 0.4));
                GlowEyes(g, W * 0.4, H * 0.76, 34, 4, Color.FromArgb(150, 220, 255), lt, 2.0, 2.6);
                break;
        }
        // a frilled shark glides out of the midnight water while your eyes adjust
        if (s == "a4_dark")
        {
            double k = Lin(lt, c.Dur - 5.2, c.Dur);
            if (k > 0) FrilledShark(g, Mix(W * 1.3, W * 0.45, k), H * 0.3, 760, -1, t, 0.16, w, Fade(lt, c.Dur - 5.2, c.Dur + 1, 1.2, 0.2));
        }
    }
}
