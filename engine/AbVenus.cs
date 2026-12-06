using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 5: "What Happens If You Fall Into Venus?" (Theme "venus", scenes "v5_*"). First-person fall with an
// altitude-driven sky, parallax cloud decks, acid droplets, mountains with metal frost, the surface and Venera 13.
public static partial class Ab
{
    // ======================= atmosphere profile (altitude km) =======================
    static readonly double[] VnH = { 0, 10, 20, 30, 40, 45, 50, 55, 60, 65, 70, 100 };
    static readonly double[] VnT = { 464, 385, 308, 222, 143, 110, 75, 27, -10, -30, -43, -70 };
    static readonly double[] VnP = { 92, 47.4, 22.5, 9.85, 3.5, 1.98, 1.07, 0.53, 0.24, 0.097, 0.037, 0.0001 };
    static readonly double[] VnW = { 4, 25, 80, 110, 160, 190, 250, 280, 330, 360, 360, 120 };
    static double VnAt(double[] v, double h)
    {
        if (h <= VnH[0]) return v[0];
        for (int i = 0; i < VnH.Length - 1; i++) if (h <= VnH[i + 1]) return Mix(v[i], v[i + 1], (h - VnH[i]) / (VnH[i + 1] - VnH[i]));
        return v[v.Length - 1];
    }
    static readonly double[] SkH = { 0, 12, 30, 45, 55, 65, 75, 100 };
    static readonly Color[] SkTop = { Color.FromArgb(120, 58, 20), Color.FromArgb(150, 76, 24), Color.FromArgb(190, 112, 36), Color.FromArgb(214, 160, 70), Color.FromArgb(246, 218, 140), Color.FromArgb(150, 160, 190), Color.FromArgb(24, 30, 62), Color.FromArgb(0, 1, 6) };
    static readonly Color[] SkMid = { Color.FromArgb(160, 80, 26), Color.FromArgb(188, 96, 28), Color.FromArgb(222, 132, 40), Color.FromArgb(236, 180, 76), Color.FromArgb(250, 224, 150), Color.FromArgb(248, 232, 188), Color.FromArgb(150, 130, 130), Color.FromArgb(4, 5, 14) };
    static readonly Color[] SkBot = { Color.FromArgb(58, 24, 8), Color.FromArgb(70, 30, 10), Color.FromArgb(118, 56, 18), Color.FromArgb(176, 112, 44), Color.FromArgb(226, 184, 100), Color.FromArgb(240, 216, 156), Color.FromArgb(238, 214, 164), Color.FromArgb(40, 30, 30) };
    static Color SkyAt(Color[] c, double h)
    {
        for (int i = 0; i < SkH.Length - 1; i++) if (h <= SkH[i + 1]) return Lerp(c[i], c[i + 1], (h - SkH[i]) / (SkH[i + 1] - SkH[i]));
        return c[c.Length - 1];
    }
    // cloud density: the main deck is about 48 to 68 km
    static double Deck(double h) { return Sm(C01((h - 40) / 10)) * (1 - Sm(C01((h - 66) / 8))); }

    public class VView { public double h, sink = 1, wind = 1, pitch, flash, droplets = 1, clouds = 1; }

    static void VenusSky(Graphics g, double t, VView v)
    {
        double h = v.h, hy = H * 0.52 + v.pitch * H * 0.8;
        Color top = SkyAt(SkTop, h), mid = SkyAt(SkMid, h), bot = SkyAt(SkBot, h);
        using (var br = new LinearGradientBrush(new RectangleF(-200, F(hy - H), W + 400, F(H * 2)), top, bot, 90f))
        {
            br.InterpolationColors = new ColorBlend(3) { Colors = new[] { top, mid, bot }, Positions = new[] { 0f, 0.5f, 1f } };
            g.FillRectangle(br, -200, -200, W + 400, H + 400);
        }
        if (h > 62) { var r = new Random(4); double sa = C01((h - 68) / 14); for (int i = 0; i < 220 && sa > 0; i++) Disc(g, r.NextDouble() * W, r.NextDouble() * H * 0.55, 0.6 + 1.6 * r.NextDouble(), Color.White, sa * r.NextDouble()); }
        // the sun: a hard disc above the clouds, a smear below, gone in the depths
        double sun = C01((h - 38) / 30);
        if (sun > 0.01)
        {
            SoftEllipse(g, W * 0.7, hy - H * 0.36, 520, 380, Color.FromArgb(255, 244, 205), 0.75 * sun);
            if (h > 56) SoftEllipse(g, W * 0.7, hy - H * 0.36, 90, 90, Color.White, C01((h - 56) / 14));
        }
        if (v.clouds > 0) CloudDeck(g, t, v, hy);
        // droplets of acid streaming up past the visor
        double da = Deck(h) * v.droplets;
        if (da > 0.02)
        {
            var r = new Random(9);
            for (int i = 0; i < 170; i++)
            {
                double sp = (420 + 700 * r.NextDouble()) * Math.Max(0.15, v.sink), x = r.NextDouble() * (W + 600) - 300, y = (r.NextDouble() * (H + 200) - t * sp) % (H + 200);
                if (y < 0) y += H + 200; y -= 100;
                double slant = v.wind * 26;
                Line(g, x, y, x + slant, y + 14 + 26 * r.NextDouble(), Color.FromArgb(255, 250, 220), 1.6, da * (0.2 + 0.35 * r.NextDouble()));
            }
        }
        // dust and embers in the furnace layers
        double fa = C01((34 - h) / 20);
        if (fa > 0.01)
        {
            var r = new Random(12);
            for (int i = 0; i < 90; i++)
            {
                double ph = r.NextDouble() * 6.28, sp = (30 + 80 * r.NextDouble()) * v.sink, x = (r.NextDouble() * W + Math.Sin(t * 0.5 + ph) * 40 + t * 12 * v.wind) % W, y = (r.NextDouble() * H - t * sp) % H; if (y < 0) y += H;
                Disc(g, x, y, 1 + 2.6 * r.NextDouble(), Color.FromArgb(255, 176, 90), fa * (0.15 + 0.3 * r.NextDouble()));
            }
        }
    }

    // three parallax layers of soft cloud banks, racing sideways with the super-rotating wind
    static void CloudDeck(Graphics g, double t, VView v, double hy)
    {
        double h = v.h, amount = Math.Max(Deck(h), 0.25 * C01((h - 28) / 14) * (1 - Deck(h)));
        if (h > 70) amount = 0.3 * (1 - C01((h - 74) / 12));
        if (amount * v.clouds < 0.02) return;
        Color lit = Lerp(SkyAt(SkMid, h), Color.White, 0.55), dim = Lerp(SkyAt(SkMid, h), Color.Black, 0.28);
        for (int layer = 0; layer < 3; layer++)
        {
            var r = new Random(60 + layer);
            int n = layer == 0 ? 16 : layer == 1 ? 12 : 7;
            double sz = layer == 0 ? 190 : layer == 1 ? 340 : 600, sp = (layer + 1) * 38 * v.sink, drift = v.wind * (layer + 1) * 70, span = H + sz * 2;
            for (int i = 0; i < n; i++)
            {
                double x = (r.NextDouble() * (W + sz * 3) + t * drift) % (W + sz * 3) - sz * 1.5;
                double y = (r.NextDouble() * span - t * sp * 3) % span; if (y < 0) y += span; y -= sz;
                double s = sz * (0.6 + 0.8 * r.NextDouble());
                double a = amount * v.clouds * (layer == 2 ? 0.42 : 0.6);
                SoftEllipse(g, x, y + s * 0.16, s * 1.5, s * 0.55, dim, a * 0.7);
                SoftEllipse(g, x - s * 0.1, y - s * 0.08, s * 1.15, s * 0.42, lit, a);
            }
        }
    }

    // jagged mountain ridge; "frost" paints a bright metallic cap on the peaks
    static void Ridge(Graphics g, double baseY, double height, double rough, int seed, double scroll, Color c, double a, double frost)
    {
        if (a <= 0.01) return;
        var r = new Random(seed);
        double p1 = r.NextDouble() * 6, p2 = r.NextDouble() * 6, p3 = r.NextDouble() * 6;
        var pts = new List<PointF>();
        for (double x = -200; x <= W + 200; x += 16)
        {
            double u = (x + scroll) * 0.0021;
            double n = Math.Abs(Math.Sin(u * 1.3 + p1)) * 0.62 + Math.Abs(Math.Sin(u * 3.1 + p2)) * 0.26 + Math.Abs(Math.Sin(u * 9.7 + p3)) * 0.12 * rough;
            pts.Add(new PointF(F(x), F(baseY - height * n)));
        }
        var poly = new List<PointF>(pts); poly.Add(new PointF(W + 200, H + 300)); poly.Add(new PointF(-200, H + 300));
        using (var br = new SolidBrush(A(c, a))) g.FillPolygon(br, poly.ToArray());
        if (frost > 0)
            for (int i = 1; i < pts.Count; i++)
            {
                double high = C01((baseY - height * 0.62 - pts[i].Y) / (height * 0.2));
                if (high <= 0) continue;
                Line(g, pts[i - 1].X, pts[i - 1].Y, pts[i].X, pts[i].Y, Color.FromArgb(236, 232, 224), 3 + 16 * high, a * frost * high);
                if (i % 7 == 0) SoftEllipse(g, pts[i].X, pts[i].Y, 26, 20, Color.White, 0.8 * frost * high * (0.4 + 0.6 * Math.Max(0, Math.Sin(i * 1.7 + scroll * 0.03))));
            }
    }

    // surface: broken flat slabs in perspective under a thick orange murk
    static void VenusGround(Graphics g, double t, double hy, double scroll, double murk)
    {
        using (var br = new LinearGradientBrush(new RectangleF(-200, F(hy - 2), W + 400, F(H - hy + 260)), Color.FromArgb(150, 78, 28), Color.FromArgb(40, 16, 6), 90f)) g.FillRectangle(br, -200, F(hy), W + 400, F(H - hy + 250));
        var rows = 11;
        for (int row = rows; row >= 0; row--)
        {
            double z = ((row + (1 - (scroll % 1.0))) / (rows + 1.0)); z = 1 - z;     // 0 far .. 1 near
            double zz = Math.Pow(C01(z), 2.1), y = hy + (H + 120 - hy) * zz, sc = 0.12 + 1.5 * zz;
            var r = new Random(700 + (int)Math.Floor(scroll) + row);
            for (int k = -8; k <= 8; k++)
            {
                double x = W / 2.0 + (k + r.NextDouble() - 0.5) * 340 * sc, wd = (120 + 170 * r.NextDouble()) * sc, ht = (26 + 40 * r.NextDouble()) * sc;
                if (x < -300 || x > W + 300 || r.NextDouble() < 0.18) continue;
                var p = new PointF[6];
                for (int q = 0; q < 6; q++) { double an = q / 6.0 * 6.283 + r.NextDouble() * 0.6; p[q] = new PointF(F(x + Math.Cos(an) * wd * (0.6 + 0.5 * r.NextDouble())), F(y + Math.Sin(an) * ht * (0.6 + 0.5 * r.NextDouble()))); }
                Color face = Lerp(Color.FromArgb(150, 80, 30), Color.FromArgb(96, 56, 32), zz), side = Color.FromArgb(34, 14, 6);
                var under = new PointF[6]; for (int q = 0; q < 6; q++) under[q] = new PointF(p[q].X, F(p[q].Y + 12 * sc));
                using (var br = new SolidBrush(A(side, 0.9))) g.FillPolygon(br, under);
                using (var br = new SolidBrush(Lerp(face, Color.FromArgb(196, 108, 40), r.NextDouble() * 0.4))) g.FillPolygon(br, p);
                if (zz > 0.25) for (int q = 0; q < 4; q++) Disc(g, x + (r.NextDouble() - 0.5) * wd, y + (r.NextDouble() - 0.5) * ht, 2 * sc * r.NextDouble() + 1, side, 0.6);
            }
        }
        Color haze = Color.FromArgb(172, 90, 30);
        using (var br = new LinearGradientBrush(new RectangleF(-200, F(hy - 90), W + 400, 280), A(haze, 0), A(haze, 0), 90f))
        {
            br.InterpolationColors = new ColorBlend(3) { Colors = new[] { A(haze, 0), A(haze, murk), A(haze, 0) }, Positions = new[] { 0f, 0.33f, 1f } };
            g.FillRectangle(br, -200, F(hy - 89), W + 400, 278);
        }
    }

    // Venera 13 descent module: crushable landing ring, pressure sphere, drag disc, antenna drum
    static void Venera(Graphics g, double x, double y, double s, double lit, double a)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(s), F(s));
        Func<int, int, int, Color> C = (r, gg, b) => Color.FromArgb(B(255 * a), B(r * (0.3 + 0.7 * lit)), B(gg * (0.3 + 0.7 * lit)), B(b * (0.3 + 0.7 * lit)));
        Color metal = C(196, 160, 118), dark = C(84, 58, 40), edge = C(40, 26, 18), shine = C(255, 232, 190);
        using (var br = new SolidBrush(Color.FromArgb(B(120 * a), 10, 4, 0))) g.FillEllipse(br, -240, 118, 480, 66);
        // landing ring (torus) with its teeth
        using (var pen = new Pen(dark, 46)) g.DrawEllipse(pen, -190, 80, 380, 78);
        using (var pen = new Pen(metal, 16)) g.DrawArc(pen, -190, 74, 380, 78, 0, 180);
        for (int k = 0; k < 11; k++) { float tx = -180 + k * 36; float ty = (float)(119 + 39 * Math.Sin(Math.Acos(Math.Max(-1, Math.Min(1, tx / 190.0))))); using (var br = new SolidBrush(edge)) g.FillRectangle(br, tx - 7, ty - 6, 14, 30); }
        // struts
        using (var pen = new Pen(dark, 13)) { g.DrawLine(pen, -84, 30, -160, 110); g.DrawLine(pen, 84, 30, 160, 110); g.DrawLine(pen, -36, 60, -60, 138); g.DrawLine(pen, 36, 60, 60, 138); }
        // pressure sphere
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(-112, -122, 224, 214);
            using (var pg = new PathGradientBrush(p) { CenterPoint = new PointF(-40, -66), CenterColor = shine, SurroundColors = new[] { dark } }) g.FillPath(pg, p);
            using (var pen = new Pen(edge, 5)) g.DrawPath(pen, p);
        }
        using (var pen = new Pen(edge, 5)) { g.DrawArc(pen, -112, -66, 224, 80, 8, 164); g.DrawArc(pen, -112, -34, 224, 90, 12, 156); }
        for (int k = 0; k < 9; k++) Disc(g, -90 + k * 22.5, -17 + 20 * Math.Sin(Math.PI * k / 8.0), 4.5, edge, a);
        // camera windows
        foreach (var cx in new[] { -50.0, 52.0 }) { Disc(g, cx, 20, 19, edge, a); Disc(g, cx, 20, 11, C(60, 90, 100), a); Disc(g, cx - 4, 16, 3.5, shine, a); }
        // drag disc and antenna drum
        using (var br = new SolidBrush(dark)) g.FillEllipse(br, -176, -150, 352, 66);
        using (var br = new SolidBrush(metal)) g.FillEllipse(br, -176, -162, 352, 62);
        using (var pen = new Pen(edge, 4)) g.DrawEllipse(pen, -176, -162, 352, 62);
        using (var br = new LinearGradientBrush(new Rectangle(-62, -262, 124, 124), metal, dark, 0f)) g.FillRectangle(br, -60, -250, 120, 118);
        using (var br = new SolidBrush(shine)) g.FillEllipse(br, -60, -266, 120, 30);
        using (var pen = new Pen(edge, 4)) { for (int k = 0; k < 5; k++) g.DrawLine(pen, -60, -232 + k * 22, 60, -232 + k * 22); g.DrawEllipse(pen, -60, -266, 120, 30); }
        // stains and pitting from decades of heat
        var rr = new Random(31);
        for (int i = 0; i < 90; i++) Disc(g, -100 + rr.NextDouble() * 200, -105 + rr.NextDouble() * 180, 2 + 7 * rr.NextDouble(), edge, a * 0.22);
        g.Restore(st);
    }

    // Vega balloon: silver envelope, long tether, small instrument gondola
    static void VegaBalloon(Graphics g, double x, double y, double s, double t, double a)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(s), F(s)); g.RotateTransform(F(3 * Math.Sin(t * 0.8)));
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(-110, -130, 220, 236);
            using (var pg = new PathGradientBrush(p) { CenterPoint = new PointF(-40, -70), CenterColor = Color.FromArgb(B(255 * a), 255, 255, 250), SurroundColors = new[] { Color.FromArgb(B(255 * a), 142, 134, 118) } }) g.FillPath(pg, p);
        }
        using (var pen = new Pen(Color.FromArgb(B(90 * a), 70, 60, 50), 2)) for (int k = -2; k <= 2; k++) g.DrawBezier(pen, 0, -130, k * 62, -80, k * 56, 60, 0, 106);
        Line(g, 0, 106, 0, 330, Color.FromArgb(80, 60, 44), 3, a);
        using (var br = new SolidBrush(Color.FromArgb(B(255 * a), 96, 78, 60))) { g.FillRectangle(br, -22, 330, 44, 52); g.FillRectangle(br, -5, 382, 10, 36); }
        g.Restore(st);
    }

    // ======================= HUD =======================
    static readonly double[] VLm = { 70, 65, 55, 50, 48, 31.5, 18, 11, 2.6, 0 };
    static readonly string[] VLmS = { "CLOUD TOPS", "220 MPH WINDS", "EARTH-LIKE AIR", "1x EARTH PRESSURE", "BOTTOM OF THE CLOUDS", "AIR CLEARS: ORANGE LIGHT", "LEAD MELTS (621 °F)", "HIGHEST PEAK (MAXWELL)", "METAL FROST BEGINS", "SURFACE" };
    static void FallHud(Graphics g, double h, double a, double t, double speedKmh, double jitter = 0)
    {
        if (a <= 0.01) return;
        if (VenusDirected)
        {
            double m = t % 9.0, show = a * Lin(m, 0, 0.25) * (1 - Lin(m, 2.0, 2.4));
            if (h > 0.3 && show > 0.01 && !(h > 53.4 && h < 57.2 && speedKmh < 60) && !(h >= 15.5 && h <= 32 && speedKmh == 110)) { var n0 = NoCam(g); Txt(g, (h * 0.621371).ToString("0", Inv) + " MILES UP", 96, W * 0.5, H * 0.13, Color.White, show, 0, Head, FontStyle.Bold, 10, Ink, 3); g.Restore(n0); }
            return;
        }
        var nc = NoCam(g);
        try
        {
            Color lab = Color.FromArgb(255, 232, 200), val = Color.White, hot = Color.FromArgb(255, 96, 70), cool = Color.FromArgb(150, 255, 190);
            var rj = new Random((int)(t * 30)); Func<double> J = () => jitter > 0 ? (rj.NextDouble() - 0.5) * 30 * jitter : 0;
            using (var br = new SolidBrush(Color.FromArgb(B(185 * a), 14, 6, 0))) using (var p = RoundRect(160, 62, 520, 280, 22)) g.FillPath(br, p);
            double x0 = 190, y0 = 120, T = VnAt(VnT, h), P = VnAt(VnP, h), wind = VnAt(VnW, h);
            Txt(g, "ALTITUDE", 24, x0 + J(), y0 - 34, lab, a, -1, Head, FontStyle.Bold, 3, Ink, 6);
            Txt(g, (h * 0.621371 >= 10 ? (h * 0.621371).ToString("0.0", Inv) : (h * 0.621371).ToString("0.00", Inv)) + " MI", 66, x0 + J(), y0 + 12, val, a, -1, Head, FontStyle.Bold, 5, Ink, 2);
            string[] L = { "TEMPERATURE", "PRESSURE", "WIND", "YOUR SPEED" };
            string[] V = { (T * 1.8 + 32).ToString("0", Inv) + " °F", (P < 0.095 ? P.ToString("0.00", Inv) : P < 10 ? P.ToString("0.0", Inv) : P.ToString("0", Inv)) + "x EARTH", (wind * 0.621371).ToString("0", Inv) + " MPH", (speedKmh * 0.621371).ToString("0", Inv) + " MPH" };
            for (int i = 0; i < 4; i++)
            {
                double yy = y0 + 80 + i * 42;
                Txt(g, L[i], 21, x0 + J(), yy, lab, a, -1, Head, FontStyle.Bold, 3, Ink, 5);
                Color vc = i == 0 ? (T > 80 ? hot : T > -5 && T < 40 ? cool : val) : i == 1 ? (P > 5 ? hot : P > 0.4 && P < 1.4 ? cool : val) : val;
                Txt(g, V[i], 31, x0 + 215 + J(), yy, vc, a, -1, Head, FontStyle.Bold, 5, Ink, 2);
            }
            // altitude tape
            double tx = W - 230, cy = H * 0.5, K = 17;
            using (var br = new SolidBrush(Color.FromArgb(B(165 * a), 14, 6, 0))) g.FillRectangle(br, F(tx - 330), 60, 480, H - 120);
            Line(g, tx, Math.Max(80, cy - (100 - h) * K), tx, Math.Min(H - 80, cy + h * K), Color.FromArgb(255, 210, 150), 8, a * 0.6);
            for (int k = 0; k <= 100; k += 5)
            {
                double yy = cy + (h - k) * K; if (yy < 80 || yy > H - 80) continue;
                double fa = a * C01(1 - Math.Abs(yy - cy) / 470);
                Line(g, tx - 14, yy, tx + 14, yy, val, 2, fa);
                if (k % 10 == 0) Txt(g, (k * 0.621371).ToString("0", Inv) + " MI", 18, tx + 26, yy, lab, fa, -1, Head, FontStyle.Bold, 3, Ink, 2);
            }
            for (int i = 0; i < VLm.Length; i++)
            {
                double yy = cy + (h - VLm[i]) * K; if (yy < 84 || yy > H - 84) continue;
                double fa = a * C01(1 - Math.Abs(yy - cy) / 440); bool near = Math.Abs(yy - cy) < 30;
                Line(g, tx - 34, yy, tx, yy, near ? NGoldA : val, 3, fa);
                Txt(g, VLmS[i], near ? 23 : 18, tx - 44, yy + (i == 3 ? -9 : i == 4 ? 9 : 0), near ? NGoldA : val, fa, 1, Head, FontStyle.Bold, 5, Ink, 2);
            }
            using (var pth = new GraphicsPath()) { pth.AddPolygon(new[] { new PointF(F(tx + 8), F(cy)), new PointF(F(tx + 30), F(cy - 13)), new PointF(F(tx + 30), F(cy + 13)) }); using (var br = new SolidBrush(A(Color.White, a))) g.FillPath(br, pth); }
            Txt(g, "YOU", 20, tx + 92, cy, Color.White, a, -1, Head, FontStyle.Bold, 5, Ink, 4);
        }
        finally { g.Restore(nc); }
    }
}
