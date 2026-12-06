using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 4 toolkit: first-person sink to the bottom of the ocean (Theme "abyss", scenes "a4_*").
// Water colour + sunlight by depth, parallax marine snow, bioluminescence, helmet lamp, dive HUD with a depth tape,
// seafloor / trench walls, and the creatures met on the way down.
public static partial class Ab
{
    // ======================= depth model =======================
    static readonly double[] WcD = { 0, 6, 25, 70, 160, 320, 600, 1000, 11000 };
    static readonly Color[] WcC = {
        Color.FromArgb(55, 165, 205), Color.FromArgb(30, 135, 195), Color.FromArgb(18, 100, 172), Color.FromArgb(10, 66, 140),
        Color.FromArgb(6, 40, 98), Color.FromArgb(3, 20, 58), Color.FromArgb(1, 8, 26), Color.FromArgb(0, 2, 8), Color.FromArgb(0, 1, 5) };
    static Color WaterCol(double d)
    {
        d = Math.Max(0, d);
        for (int i = 0; i < WcD.Length - 1; i++)
            if (d <= WcD[i + 1])
            {
                double k = (Math.Log(d + 8) - Math.Log(WcD[i] + 8)) / (Math.Log(WcD[i + 1] + 8) - Math.Log(WcD[i] + 8));
                return Lerp(WcC[i], WcC[i + 1], k);
            }
        return WcC[WcC.Length - 1];
    }
    // perceived sunlight 1 (surface) .. 0 (1000 m), log-shaped so the twilight zone stays readable
    static double EIn(double x) { x = C01(x); return x * x * x; }
    static double Amb(double d) { return Math.Pow(C01(1 - Math.Log10(1 + Math.Max(0, d)) / 3.0), 1.25); }
    static double PressAtm(double d) { return (1.01325 + 0.0992 * Math.Max(0, d)) / 1.01325; }
    static readonly double[] TmD = { 0, 50, 100, 200, 400, 700, 1000, 2000, 4000, 6000, 8000, 11000 };
    static readonly double[] TmV = { 28.5, 27.5, 25, 18, 10, 6, 4.5, 2.4, 1.6, 1.5, 1.8, 2.5 };
    static double TempC(double d)
    {
        for (int i = 0; i < TmD.Length - 1; i++) if (d <= TmD[i + 1]) return Mix(TmV[i], TmV[i + 1], (d - TmD[i]) / (TmD[i + 1] - TmD[i]));
        return TmV[TmV.Length - 1];
    }
    static string LightStr(double d)
    {
        double p = 100 * Math.Exp(-Math.Max(0, d) / 30.0);
        if (d >= 1000) return "NONE";
        if (p >= 10) return p.ToString("0") + "%";
        if (p >= 0.1) return p.ToString("0.0", Inv) + "%";
        if (p >= 0.001) return p.ToString("0.000", Inv) + "%";
        return "~0%";
    }
    static readonly System.Globalization.CultureInfo Inv = System.Globalization.CultureInfo.InvariantCulture;

    // ======================= view =======================
    public class DView
    {
        public double d, pitch, lamp, sink = 1, bio, snow = 1, rays = 1, roll, yaw;
        public double lampX = 0.5, lampY = 0.55, lampR = 560;
    }
    // light falling on a point (sunlight from above + helmet lamp)
    static double LitAt(DView v, double x, double y)
    {
        double s = Amb(v.d);
        if (v.lamp > 0)
        {
            double dx = x - W * v.lampX, dy = y - H * v.lampY;
            s += v.lamp * Math.Exp(-(dx * dx + dy * dy) / (2 * v.lampR * v.lampR));
        }
        return C01(s);
    }
    static double HorizonY(DView v) { return H * 0.5 + v.pitch * H * 0.9; }

    // Smooth, dithered radial glow. GDI+ path gradients (and alpha scaling at draw time) band into visible rings in dark
    // water, so the strength is baked into cached bitmaps (5% steps) together with +-2 LSB of dither noise.
    [ThreadStatic] static Dictionary<int, Bitmap> softCache;
    static Bitmap SoftBmp(int q)
    {
        if (softCache == null) softCache = new Dictionary<int, Bitmap>();
        Bitmap hit; if (softCache.TryGetValue(q, out hit)) return hit;
        int n = 1024; var b = new Bitmap(n, n, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        var data = b.LockBits(new Rectangle(0, 0, n, n), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        var px = new int[n * n]; var r = new Random(17 + q); double top = q / 20.0 * 255;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                double dx = (x + 0.5) / n * 2 - 1, dy = (y + 0.5) / n * 2 - 1, rr = dx * dx + dy * dy;
                double v = rr >= 1 ? 0 : Math.Exp(-3.2 * rr) * (1 - rr * rr);
                int a = v <= 0 ? 0 : Math.Max(0, Math.Min(255, (int)Math.Round(v * top + (r.NextDouble() + r.NextDouble() - 1) * 2.0)));
                px[y * n + x] = (a << 24) | 0xFFFFFF;
            }
        System.Runtime.InteropServices.Marshal.Copy(px, 0, data.Scan0, px.Length);
        b.UnlockBits(data);
        softCache[q] = b; return b;
    }
    static void SoftEllipse(Graphics g, double cx, double cy, double rx, double ry, Color c, double alpha)
    {
        int q = (int)Math.Round(C01(alpha) * 20); if (q <= 0) return;
        var cm = new System.Drawing.Imaging.ColorMatrix(new float[][] {
            new float[] { c.R / 255f, 0, 0, 0, 0 }, new float[] { 0, c.G / 255f, 0, 0, 0 }, new float[] { 0, 0, c.B / 255f, 0, 0 },
            new float[] { 0, 0, 0, 1, 0 }, new float[] { 0, 0, 0, 0, 1 } });
        using (var ia = new System.Drawing.Imaging.ImageAttributes())
        {
            ia.SetColorMatrix(cm);
            var bmp = SoftBmp(q);
            var im = g.InterpolationMode; g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.DrawImage(bmp, new Rectangle((int)(cx - rx), (int)(cy - ry), (int)(2 * rx), (int)(2 * ry)), 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, ia);
            g.InterpolationMode = im;
        }
    }
    static void Dive(Graphics g, double t, DView v)
    {
        double d = v.d, amb = Amb(d), hy = HorizonY(v);
        Color w = WaterCol(d);
        Color up = Lerp(w, Color.FromArgb(150, 215, 240), 0.55 * amb), dn = Lerp(w, Color.Black, 0.55 + 0.2 * (1 - amb));
        var st = g.Save();
        double roll = v.roll;
        if (Math.Abs(roll) > 0.01) { g.TranslateTransform(W / 2f, H / 2f); g.RotateTransform(F(roll)); g.TranslateTransform(-W / 2f, -H / 2f); }
        // water gradient: bright "up", dark "down"
        using (var br = new LinearGradientBrush(new RectangleF(-200, F(hy - H * 1.1), W + 400, F(H * 2.0)), up, dn, 90f))
        {
            br.InterpolationColors = new ColorBlend(3) { Colors = new[] { up, w, dn }, Positions = new[] { 0f, 0.55f, 1f } };
            g.FillRectangle(br, -200, -200, W + 400, H + 400);
        }
        // Snell's window: the sky seen from below, squeezed into a bright disc overhead
        double sy = hy - H * 1.05, sa = Math.Pow(amb, 1.6);
        if (sa > 0.01 && sy > -H * 0.9)
        {
            double sx = W * 0.5 + 120 * Math.Sin(v.yaw), rw = 900 - 300 * Math.Min(1, d / 200);
            Sprite(g, GlowBmp(), sx, sy, rw * 2.2, rw * 1.1, 0, Color.FromArgb(200, 240, 255), sa * 0.7);
            Sprite(g, GlowBmp(), sx, sy, rw * 0.9, rw * 0.45, 0, Color.White, sa * 0.8);
            if (d < 40)   // rippling surface
            {
                var r = new Random(5);
                for (int i = 0; i < 26; i++)
                {
                    double px = sx + (r.NextDouble() - 0.5) * rw * 2.2, py = sy + (r.NextDouble() - 0.5) * rw * 0.7;
                    double wob = Math.Sin(t * (1.2 + r.NextDouble()) + i) * 30;
                    Sprite(g, GlowBmp(), px + wob, py, 160 + 120 * r.NextDouble(), 26, 8 * Math.Sin(t + i), Color.White, sa * (1 - d / 40) * 0.35);
                }
            }
        }
        // god rays
        double ra = Math.Pow(amb, 1.5) * v.rays * C01(1 - d / 180);
        if (ra > 0.01)
            for (int i = 0; i < 9; i++)
            {
                double x0 = W * 0.5 + (i - 4) * 120 + 60 * Math.Sin(t * 0.21 + i * 1.9), spread = (i - 4) * 260 + 90 * Math.Sin(t * 0.17 + i);
                double top = Math.Max(-400, sy), wv = 26 + 18 * Math.Sin(i * 2.7 + t * 0.3);
                var poly = new[] { new PointF(F(x0 - wv), F(top)), new PointF(F(x0 + wv), F(top)), new PointF(F(x0 + spread + wv * 4), F(top + H * 1.6)), new PointF(F(x0 + spread - wv * 3), F(top + H * 1.6)) };
                double fl = 0.75 + 0.25 * Math.Sin(t * 0.9 + i * 2.1);
                using (var br = new LinearGradientBrush(new RectangleF(0, F(top), W, F(H * 1.6)), Color.FromArgb(B(46 * ra * fl), 190, 235, 255), Color.FromArgb(0, 190, 235, 255), 90f)) g.FillPolygon(br, poly);
            }
        // lamp volume (soft light scattered by the water in front of you)
        if (v.lamp > 0.01) SoftEllipse(g, W * v.lampX, H * v.lampY, v.lampR * 1.5, v.lampR * 1.15, Color.FromArgb(105, 185, 200), 0.16 * v.lamp);
        fearV = v; if (fearS != null) FearBack(g, t, v);
        Snow(g, t, v);
        if (v.bio > 0) BioFlashes(g, t, v.bio, d);
        g.Restore(st);
    }

    // marine snow in 3 parallax layers; everything drifts UP because you are sinking
    static void Snow(Graphics g, double t, DView v)
    {
        if (v.snow <= 0) return;
        double amb = Amb(v.d);
        for (int layer = 0; layer < 3; layer++)
        {
            var r = new Random(300 + layer);
            int n = layer == 0 ? 150 : layer == 1 ? 90 : 34;
            double sp = (layer == 0 ? 30 : layer == 1 ? 75 : 190) * v.sink, sz0 = layer == 0 ? 1.2 : layer == 1 ? 2.2 : 4.5;
            double par = layer == 0 ? 0.3 : layer == 1 ? 0.6 : 1.2;
            for (int i = 0; i < n; i++)
            {
                double x0 = r.NextDouble() * (W + 200), y0 = r.NextDouble() * (H + 200), ph = r.NextDouble() * 6.28, sz = sz0 * (0.6 + 0.8 * r.NextDouble());
                double y = (y0 - t * sp) % (H + 200); if (y < 0) y += H + 200; y -= 100;
                double x = (x0 + Math.Sin(t * 0.3 + ph) * 18 * par - v.yaw * 400 * par) % (W + 200); if (x < 0) x += W + 200; x -= 100;
                y += v.pitch * 120 * par;
                double lit = Math.Min(1, amb * 0.75 + (v.lamp > 0 ? LitAt(v, x, y) - amb : 0) * (0.6 + 0.4 * layer));
                double a = v.snow * lit * (0.35 + 0.45 * r.NextDouble());
                if (a < 0.02) continue;
                Color c = Lerp(Color.FromArgb(170, 210, 230), Color.FromArgb(235, 232, 220), v.lamp);
                double streak = Math.Min(60, sp * 0.035 * (layer + 1));
                if (streak > 4) Line(g, x, y, x, y + streak, c, sz * 0.9, a * 0.7);
                if (layer == 2) Glow(g, x, y, sz * 2.4, c, a * 0.55);
                else Disc(g, x, y, sz * 0.55, c, a);
            }
        }
    }

    static readonly Color BioC = Color.FromArgb(80, 235, 255), BioG = Color.FromArgb(120, 255, 170), BioB = Color.FromArgb(90, 140, 255);
    static void BioFlashes(Graphics g, double t, double amt, double d)
    {
        var r = new Random(41);
        int n = (int)(70 * amt);
        for (int i = 0; i < n; i++)
        {
            double x = r.NextDouble() * W, y = r.NextDouble() * H, ph = r.NextDouble() * 6.28, f = 0.25 + r.NextDouble() * 0.6;
            double kind = r.NextDouble();
            Color c = kind < 0.5 ? BioC : kind < 0.8 ? BioB : BioG;
            double p = Math.Pow(Math.Max(0, Math.Sin(t * f + ph)), 10);
            if (p < 0.02) continue;
            x += Math.Sin(t * 0.2 + ph) * 40; y -= (t * 20 * (0.5 + r.NextDouble())) % 80;
            if (kind > 0.9)   // a swimmer leaving a glowing trail
                for (int q = 0; q < 6; q++) Glow(g, x - q * 14, y + q * 5, 7 - q * 0.8, c, amt * p * (1 - q / 6.0) * 0.8);
            else { Glow(g, x, y, 8 + 14 * r.NextDouble(), c, amt * p * 0.9); Disc(g, x, y, 2.2, Color.White, amt * p); }
        }
    }

    // helmet: dark soft rim + faint glass reflection
    static void Helmet(Graphics g, double a, double fog = 0)
    {
        if (fearS != null) FearFront(g, fearV);
        var nc = NoCam(g);
        using (var p = new GraphicsPath(FillMode.Alternate))
        {
            p.AddRectangle(new RectangleF(-60, -60, W + 120, H + 120));
            p.AddEllipse(F(-W * 0.08), F(-H * 0.22), F(W * 1.16), F(H * 1.44));
            using (var br = new SolidBrush(Color.FromArgb(B(235 * a), 3, 6, 10))) g.FillPath(br, p);
        }
        using (var ep = new GraphicsPath())
        {
            ep.AddEllipse(F(-W * 0.08), F(-H * 0.22), F(W * 1.16), F(H * 1.44));
            using (var pg = new PathGradientBrush(ep) { CenterColor = Color.FromArgb(0, 3, 6, 10), SurroundColors = new[] { Color.FromArgb(B(220 * a), 3, 6, 10) } })
            { pg.Blend = new Blend { Positions = new[] { 0f, 0.13f, 1f }, Factors = new[] { 0f, 1f, 1f } }; g.FillPath(pg, ep); }
        }
        Sprite(g, GlowBmp(), W * 0.2, H * 0.12, 700, 90, -18, Color.FromArgb(200, 230, 255), 0.05 * a);
        if (fog > 0) using (var br = new SolidBrush(Color.FromArgb(B(60 * fog), 200, 215, 225))) g.FillRectangle(br, 0, 0, W, H);
        g.Restore(nc);
    }

    // ======================= dive HUD =======================
    static readonly double[] LmD = { 40, 214, 332, 1000, 2000, 2992, 3688, 3800, 6957, 8336, 9000, 10935 };
    static readonly string[] LmS = { "MOST SCUBA DIVERS STOP", "FREEDIVE RECORD", "DEEPEST SCUBA DIVE", "LAST SUNLIGHT", "SPERM WHALES HUNT", "DEEPEST MAMMAL DIVE",
        "AVERAGE OCEAN DEPTH", "TITANIC WRECK", "DEEPEST OCTOPUS", "DEEPEST FISH", "TRIESTE WINDOW CRACK (1960)", "CHALLENGER DEEP" };
    static readonly double[] ZnD = { 0, 200, 1000, 4000, 6000, 11000 };
    static readonly string[] ZnS = { "SUNLIT", "TWILIGHT", "MIDNIGHT", "ABYSS", "HADAL" };
    static readonly Color[] ZnC = { Color.FromArgb(255, 210, 90), Color.FromArgb(90, 170, 255), Color.FromArgb(120, 110, 255), Color.FromArgb(190, 110, 255), Color.FromArgb(255, 90, 90) };
    static double TapeL(double d) { d = Math.Max(0, d); return Math.Log(1 + d / 25.0) + d / 2200.0; }

    // a = overall alpha; "secs" = elapsed sink time shown on the clock (1 m/s)
    static void DiveHud(Graphics g, double d, double a, double t, double jitter = 0, double noFishLine = 1, bool vert = false)
    {
        if (a <= 0.01) return;
        var nc = NoCam(g);
        try
        {
            Color lab = Color.FromArgb(185, 205, 225), val = Color.FromArgb(150, 230, 255), hot = Color.FromArgb(255, 130, 100);
            var rj = new Random((int)(t * 30)); Func<double> J = () => jitter > 0 ? (rj.NextDouble() - 0.5) * 30 * jitter : 0;
            // ---- readouts, top-left ----
            double x0 = vert ? -5000 : 190, y0 = 120;
            Txt(g, "DEPTH", 24, x0 + J(), y0 - 40, lab, a * 0.9, -1, Head, FontStyle.Bold, 3, Ink, 6);
            Txt(g, Math.Round(d).ToString("N0", Inv) + " M", 66, x0 + J(), y0 + 6, Color.White, a, -1, Head, FontStyle.Bold, 5, Ink, 2);
            double p = PressAtm(d), tc = TempC(d);
            string[] L = { "PRESSURE", "WATER", "SUNLIGHT", "TIME FALLING" };
            string[] V = { (p < 1.05 ? "1" : p < 10 ? p.ToString("0.0", Inv) : p.ToString("N0", Inv)) + "x SURFACE", tc.ToString("0.0", Inv) + " °C", LightStr(d),
                string.Format("{0}:{1:D2}:{2:D2}", (int)(d / 3600), (int)(d / 60) % 60, (int)d % 60) };
            for (int i = 0; i < 4; i++)
            {
                double yy = y0 + 76 + i * 44;
                Txt(g, L[i], 21, x0 + J(), yy, lab, a * 0.85, -1, Head, FontStyle.Bold, 3, Ink, 5);
                Color vc = i == 0 && p > 100 ? hot : i == 2 && d >= 1000 ? hot : val;
                Txt(g, V[i], 30, x0 + 190 + J(), yy, vc, a, -1, Head, FontStyle.Bold, 4, Ink, 2);
            }
            // ---- depth tape, right ----
            double tx = vert ? W - 150 : W - 230, cy = vert ? H * 0.44 : H * 0.5, K = vert ? 300 : 280, top = vert ? cy - 560 : 80, bot = vert ? cy + 560 : H - 80;
            double L0 = TapeL(d);
            // zone strip
            for (int z = 0; z < 5; z++)
            {
                double ya = cy + (TapeL(ZnD[z]) - L0) * K, yb = cy + (TapeL(ZnD[z + 1]) - L0) * K;
                ya = Math.Max(ya, top - 10); yb = Math.Min(yb, bot + 10); if (yb <= ya) continue;
                using (var br = new SolidBrush(A(ZnC[z], a * 0.55))) g.FillRectangle(br, F(tx - 5), F(ya), 10, F(yb - ya));
                double ym = (Math.Max(ya, cy - 400) + Math.Min(yb, cy + 400)) / 2;
                if (yb - ya > 90) Txt(g, ZnS[z], 18, tx + 22, Math.Max(ya + 30, Math.Min(yb - 30, ym)), A(ZnC[z], 1), a * 0.8, -1, Head, FontStyle.Bold, 3, Ink, 6);
            }
            // ticks
            foreach (double tk in new double[] { 0, 10, 20, 50, 100, 200, 500, 1000, 2000, 3000, 4000, 5000, 6000, 7000, 8000, 9000, 10000, 11000 })
            {
                double yy = cy + (TapeL(tk) - L0) * K; if (yy < top || yy > bot) continue;
                double fa = a * C01(1 - Math.Abs(yy - cy) / 470);
                Line(g, tx - 16, yy, tx + 16, yy, Color.FromArgb(170, 190, 210), 2, fa);
                Txt(g, tk.ToString("N0", Inv), 17, tx + 22, yy, Color.FromArgb(150, 170, 190), fa * 0.9, -1, Head, FontStyle.Bold, 3, Ink, 2);
            }
            // landmarks
            for (int i = 0; i < LmD.Length; i++)
            {
                double yy = cy + (TapeL(LmD[i]) - L0) * K; if (yy < top || yy > bot) continue;
                double fa = a * C01(1 - Math.Abs(yy - cy) / 430);
                bool near = Math.Abs(yy - cy) < 26;
                Color lc = near ? NGoldA : Color.FromArgb(225, 230, 240);
                Line(g, tx - 30, yy, tx, yy, lc, 3, fa);
                Txt(g, LmS[i] + "  " + LmD[i].ToString("N0", Inv) + " M", near ? 22 : 18, tx - 40, yy - (i == 6 ? 9 : i == 7 ? -9 : 0), lc, fa, 1, Head, FontStyle.Bold, 4, Ink, 2);
            }
            if (noFishLine > 0)
            {
                double yy = cy + (TapeL(8400) - L0) * K;
                if (yy > top && yy < bot) { double fa = a * noFishLine * C01(1 - Math.Abs(yy - cy) / 430); Line(g, tx - 330, yy, tx + 10, yy, NRed, 2, fa, DashStyle.Dash); Txt(g, "NO FISH BELOW ~8,400 M", 17, tx - 40, yy + 16, NRed, fa, 1, Head, FontStyle.Bold, 3, Ink, 2); }
            }
            // YOU marker
            using (var pth = new GraphicsPath())
            {
                pth.AddPolygon(new[] { new PointF(F(tx + 8), F(cy)), new PointF(F(tx + 30), F(cy - 13)), new PointF(F(tx + 30), F(cy + 13)) });
                using (var br = new SolidBrush(A(Color.White, a))) g.FillPath(br, pth);
            }
            Txt(g, "YOU", 20, tx + 38, cy, Color.White, a, -1, Head, FontStyle.Bold, 4, Ink, 4);
            // whole-ocean bar (linear): how far down you really are
            double bx = W - 40, b0 = vert ? top : 150, b1 = vert ? bot : H - 150, f = C01(d / 10935.0);
            using (var br = new SolidBrush(Color.FromArgb(B(120 * a), 30, 45, 60))) g.FillRectangle(br, F(bx - 4), F(b0), 8, F(b1 - b0));
            using (var br = new SolidBrush(A(Color.FromArgb(120, 200, 255), a * 0.9))) g.FillRectangle(br, F(bx - 4), F(b0), 8, F((b1 - b0) * f));
            Disc(g, bx, b0 + (b1 - b0) * f, 9, Color.White, a);
            Txt(g, "0", 15, bx, b0 - 18, lab, a * 0.8, 0, Head, FontStyle.Bold, 3, Ink, 2);
            Txt(g, "11 KM", 15, bx, b1 + 18, lab, a * 0.8, 0, Head, FontStyle.Bold, 3, Ink, 2);
            Txt(g, (100 * f).ToString("0") + "%", 17, bx - 16, b0 + (b1 - b0) * f, Color.White, a * 0.9, 1, Head, FontStyle.Bold, 3, Ink, 2);
        }
        finally { g.Restore(nc); }
    }
    static readonly Color NGoldA = Color.FromArgb(255, 210, 90);

    // ======================= seafloor & trench =======================
    // perspective plain: horizon at hy, the camera glides forward (scroll) over sediment
    static void Seafloor(Graphics g, double t, DView v, double hy, double scroll, double pale = 0.5, int seed = 3)
    {
        Color far = Lerp(WaterCol(v.d), Color.Black, 0.2), near = Lerp(Color.FromArgb(70, 66, 58), Color.FromArgb(150, 142, 128), pale);
        using (var br = new SolidBrush(Lerp(far, Color.Black, 0.3))) g.FillRectangle(br, -200, F(hy), W + 400, F(H - hy + 300));
        // lamp pool on the floor
        double lx = W * v.lampX, ly = Math.Max(hy + 40, H * 0.84);
        SoftEllipse(g, lx, ly, 900 * Math.Max(0.15, v.lamp), Math.Max(160, (H - hy) * 0.85), near, 0.75 * Math.Max(v.lamp, Amb(v.d)));        // sediment specks & ripples with perspective (rows scroll toward camera)
        var r = new Random(seed);
        for (int i = 0; i < 260; i++)
        {
            double u = r.NextDouble(), z = ((r.NextDouble() + scroll * 0.08) % 1.0);   // 0 = far, 1 = near
            double zz = Math.Pow(z, 2.2), y = hy + (H + 80 - hy) * zz, x = W / 2.0 + (u - 0.5) * (300 + 3200 * zz);
            double lit = LitAt(v, x, y) * C01(z * 3);
            double sz = (1 + 7 * zz) * (0.5 + r.NextDouble());
            if (lit < 0.03) continue;
            Color c = r.NextDouble() < 0.7 ? Color.FromArgb(200, 192, 175) : Color.FromArgb(90, 84, 76);
            using (var br = new SolidBrush(A(c, lit * 0.6))) g.FillEllipse(br, F(x - sz), F(y - sz * 0.35), F(sz * 2), F(sz * 0.7));
        }
        // horizon haze
        using (var br = new LinearGradientBrush(new RectangleF(-200, F(hy - 60), W + 400, 200), A(WaterCol(v.d), 1), A(WaterCol(v.d), 0), 90f)) g.FillRectangle(br, -200, F(hy - 59), W + 400, 198);
    }
    // craggy rock walls left and right; offset scrolls upward as you sink
    static void TrenchWalls(Graphics g, double t, DView v, double off, double gap, double a)
    {
        if (a <= 0.01) return;
        for (int side = -1; side <= 1; side += 2)
        {
            var pts = new List<PointF>();
            double edge = W / 2.0 + side * gap;
            for (double y = -100; y <= H + 100; y += 12)
            {
                double yy = y + off;
                double n = 60 * Math.Sin(yy * 0.011 + side) + 34 * Math.Sin(yy * 0.031 + 2 * side) + 14 * Math.Sin(yy * 0.093 + side * 3) + 6 * Math.Sin(yy * 0.27);
                pts.Add(new PointF(F(edge + side * (-n)), F(y)));
            }
            double outer = side < 0 ? -300 : W + 300;
            pts.Add(new PointF(F(outer), H + 100)); pts.Add(new PointF(F(outer), -100));
            double lit = LitAt(v, edge, H * 0.5);
            Color rock = Lerp(Color.FromArgb(10, 12, 16), Color.FromArgb(78, 74, 70), lit * 0.8);
            using (var br = new SolidBrush(A(rock, a))) g.FillPolygon(br, pts.ToArray());
            // rim light along the edge + strata
            using (var pen = new Pen(A(Lerp(rock, Color.FromArgb(190, 185, 175), 0.5), a * lit), 3f)) g.DrawLines(pen, pts.GetRange(0, pts.Count - 2).ToArray());
            var r = new Random(side + 9);
            for (int k = 0; k < 40; k++)
            {
                double yy = ((r.NextDouble() * (H + 400) - off * 1.0) % (H + 400)); if (yy < 0) yy += H + 400; yy -= 200;
                double ex = edge + side * (40 + r.NextDouble() * 500), w2 = 40 + r.NextDouble() * 160;
                double la = a * LitAt(v, ex, yy) * 0.35;
                if (la > 0.02) Line(g, ex, yy, ex + side * w2, yy + 10 * (r.NextDouble() - 0.5), Color.FromArgb(120, 115, 108), 2, la);
            }
        }
    }
}
