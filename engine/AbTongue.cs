using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 6, final form: one snapper, one tongue louse, start to finish.
public static partial class Ab
{
    // the newborn: see-through, hardly a speck, with very large eyes and fluttering legs. head to +x
    static void Manca(Graphics g, double x, double y, double s, double rot, double t, double a)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot)); g.ScaleTransform(F(s), F(s));
        Color shell = Color.FromArgb(232, 226, 208), dk = Color.FromArgb(150, 130, 116);
        for (int k = 0; k < 6; k++)
            for (int side = -1; side <= 1; side += 2)
            {
                double bx = 40 - k * 26, sw = 20 * Math.Sin(t * 13 + k * 0.9 + side);
                Seg(g, bx, side * 22, bx - 18 + sw, side * 62, dk, 7, a * 0.85); Seg(g, bx - 18 + sw, side * 62, bx - 40 + sw * 1.4, side * 74, shell, 4, a * 0.7);
            }
        for (int k = -2; k <= 2; k++) Seg(g, -118, 0, -176, k * 20 + 12 * Math.Sin(t * 9 + k), shell, 3, a * 0.7);
        for (int k = 6; k >= 0; k--)
        {
            double cx = 56 - k * 28, ry = 40 - Math.Abs(k - 2) * 4.2;
            Blob(g, new[] { P(cx - 24, 0), P(cx, -ry), P(cx + 24, 0), P(cx, ry) }, shell, dk, a * 0.82, 0.7f, Color.FromArgb(250, 248, 236), 2.5f);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            Disc(g, 76, side * 22, 23, Color.FromArgb(12, 10, 12), a); Disc(g, 78, side * 22, 15, Color.FromArgb(90, 40, 36), a); Disc(g, 70, side * 22 - 8, 6, Color.White, a);
            using (var pen = new Pen(A(shell, a), 4) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, 90, side * 12, 130, F(side * 34 + 8 * Math.Sin(t * 5)), 150, F(side * 60), 138, F(side * 82 + 10 * Math.Sin(t * 6 + side)));
        }
        g.Restore(st);
    }

    // side view of the louse, head to +x; (x,y) = where her feet grip. pouch 0..1 swells under her with young
    static void LouseSide(Graphics g, double x, double y, double s, double t, double a, double pouch = 0, double step = 0)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(s), F(s));
        Color shell = Color.FromArgb(238, 226, 200), mid = Color.FromArgb(188, 160, 130), dk = Color.FromArgb(104, 80, 66);
        for (int pass = 0; pass < 2; pass++)
        {
            for (int k = 0; k < 7; k++)
            {
                double bx = -126 + k * 42 + pass * 14, ph = step * Math.Sin(t * 9 + k * 1.2 + pass * 3);
                Color c = pass == 0 ? dk : mid;
                Seg(g, bx, -52, bx + 30 + 10 * ph, -30 - 8 * Math.Max(0, ph), c, 14, a); Seg(g, bx + 30 + 10 * ph, -30 - 8 * Math.Max(0, ph), bx + 14 + 16 * ph, 0 - 10 * Math.Max(0, ph), c, 9, a); Seg(g, bx + 14 + 16 * ph, 0 - 10 * Math.Max(0, ph), bx - 6 + 16 * ph, 5 - 10 * Math.Max(0, ph), dk, 5, a);
            }
            if (pass == 0)
            {
                double br = 1 + 0.025 * Math.Sin(t * 2.6);
                for (int k = 0; k < 9; k++)
                {
                    double u = k / 8.0, cx = -190 + k * 44, ry = (30 + 52 * Math.Sin(Math.PI * (0.12 + 0.82 * u))) * br, cy = -66 - 40 * Math.Sin(Math.PI * u);
                    Blob(g, new[] { P(cx - 38, cy + 8), P(cx - 10, cy - ry), P(cx + 32, cy - ry * 0.8), P(cx + 40, cy + 14), P(cx, cy + 30) }, shell, mid, a, 0.45f, dk, 3);
                    Seg(g, cx - 12, cy - ry * 0.7, cx + 14, cy - ry * 0.74, Color.White, 4, a * 0.4);
                }
            }
        }
        Blob(g, new[] { P(160, -108), P(206, -112), P(236, -80), P(214, -48), P(166, -50) }, shell, mid, a, 0.5f, dk, 3);
        if (Menace) EvilEye(g, 204, -88, 15, 1, t, a); else Eye2(g, 206, -90, 15, Color.FromArgb(60, 30, 24), a);
        for (int k = 0; k < 2; k++) using (var pen = new Pen(A(mid, a), 6) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, 228, -78 + k * 16, 272, F(-110 + k * 40 + 10 * Math.Sin(t * 4 + k)), 300, -70 + k * 30, 316, F(-92 + k * 56 + 16 * Math.Sin(t * 5 + k)));
        if (pouch > 0)
        {
            double w = 70 + 90 * pouch, h = 18 + 74 * pouch;
            Blob(g, new[] { P(-w, -50), P(-w * 0.6, -50 + h), P(0, -50 + h * 1.18), P(w * 0.7, -50 + h * 0.9), P(w, -52), P(0, -66) }, Color.FromArgb(190, 255, 236, 196), Color.FromArgb(190, 214, 170, 130), a * pouch, 0.5f, Color.FromArgb(255, 240, 210), 3);
            var r = new Random(23);
            for (int i = 0; i < (int)(150 * pouch); i++)
            {
                double an = r.NextDouble() * 6.283, d = Math.Sqrt(r.NextDouble()), px = Math.Cos(an) * w * 0.78 * d + 3 * Math.Sin(t * 5 + i), py = -50 + h * 0.52 + Math.Sin(an) * h * 0.52 * d + 2 * Math.Cos(t * 6 + i);
                Disc(g, px, py, 6.5, Color.FromArgb(252, 244, 224), a * 0.92); Disc(g, px + 2.5, py - 1.5, 2.6, Color.FromArgb(30, 16, 14), a);
            }
        }
        g.Restore(st);
    }

    // inside the gill chamber: arches of red feathery filaments breathing in the half dark
    static void GillRoom(Graphics g, double t)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, -200, W, H + 401), Color.FromArgb(70, 14, 22), Color.FromArgb(14, 3, 8), 0f)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        SoftEllipse(g, W * 1.02, H * 0.45, 760, 760, Color.FromArgb(120, 170, 200), 0.35);
        for (int k = 0; k < 4; k++)
        {
            double bx = 190 + k * 430 + 20 * Math.Sin(t * 1.9 + k * 0.6), depth = 1 - 0.14 * (k % 2);
            Color arch = Lerp(Color.FromArgb(60, 12, 20), Color.FromArgb(196, 104, 108), depth), fil = Lerp(Color.FromArgb(80, 8, 20), Color.FromArgb(232, 56, 70), depth);
            for (int i = 0; i < 54; i++)
            {
                double u = i / 53.0, ax = bx + 170 * Math.Sin(Math.PI * u), ay = -90 + u * (H + 180), len = 150 + 60 * Math.Sin(i * 1.7), sw = 16 * Math.Sin(t * 2.2 + i * 0.25 + k);
                for (int side = 0; side < 2; side++)
                    using (var pen = new Pen(A(fil, side == 0 ? 0.85 : 0.55), side == 0 ? 11 : 7) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawBezier(pen, F(ax), F(ay), F(ax - len * 0.4), F(ay + 8 + sw * 0.4 + side * 18), F(ax - len * 0.75), F(ay + 26 + sw + side * 22), F(ax - len), F(ay + 40 + sw * 1.6 + side * 24));
            }
            var spine = new PointF[9]; for (int i = 0; i < 9; i++) { double u = i / 8.0; spine[i] = P(bx + 170 * Math.Sin(Math.PI * u), -90 + u * (H + 180)); }
            using (var pen = new Pen(arch, 46) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawCurve(pen, spine);
            using (var pen = new Pen(Color.FromArgb(120, 255, 190, 180), 9)) g.DrawCurve(pen, spine);
        }
    }

    static void Shrimp(Graphics g, double x, double y, double s, double t, double a)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(s), F(s));
        Color hi = Color.FromArgb(255, 178, 140), lo = Color.FromArgb(180, 84, 70);
        for (int k = 5; k >= 0; k--) { double cx = 40 - k * 28, cy = k * k * 2.6, r = 30 - k * 3.4; Blob(g, new[] { P(cx - r, cy), P(cx, cy - r), P(cx + r, cy), P(cx, cy + r * 0.8) }, hi, lo, a, 0.8f, Color.FromArgb(140, 60, 50), 2); Seg(g, cx, cy + r * 0.6, cx + 8 * Math.Sin(t * 14 + k), cy + r + 20, lo, 4, a); }
        for (int k = -1; k <= 1; k++) Seg(g, -100, 66, -134, 70 + k * 22, hi, 7, a);
        Eye2(g, 56, -14, 9, Color.FromArgb(40, 20, 20), a);
        for (int k = 0; k < 2; k++) using (var pen = new Pen(A(hi, a), 3)) g.DrawBezier(pen, 62, -16, 110, -50 - k * 22, 60, -90 - k * 10, F(-20 + 10 * Math.Sin(t * 3 + k)), -96 - k * 12);
        g.Restore(st);
    }

    // the snapper's head cut open from the side: gill chamber on the left, mouth opening to the right.
    // tongue: 1 healthy .. 0 withered (negative = gone); fallen: how far the dead tongue has dropped away
    static void SideCut(Graphics g, double t, double tongue, double fallen, double jaw)
    {
        Dive(g, t, new DView { d = 14, pitch = 0.05, sink = 0.03, rays = 1 });
        using (var br = new SolidBrush(Color.FromArgb(110, 2, 14, 24))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        double open = jaw * 40 + 8 * Math.Sin(t * 1.8);
        Blob(g, new[] { P(-300, 250), P(200, 70), P(760, 20), P(1280, 100), P(1640, 290), P(1860, 500 - open), P(1840, 640 + open), P(1560, 850 + open), P(900, 1010), P(200, 1000), P(-300, 860) }, Color.FromArgb(226, 112, 88), Color.FromArgb(120, 40, 48), 1, 0.35f, Color.FromArgb(84, 26, 32), 8);
        var r = new Random(41);
        for (int i = 0; i < 260; i++) { double x = r.NextDouble() * 1650, y = 60 + r.NextDouble() * 330; using (var pen = new Pen(Color.FromArgb(46, 255, 200, 170), 3)) g.DrawArc(pen, F(x), F(y), 44, 52, 300, 120); }
        Eye2(g, 1380, 262, 82, Color.FromArgb(240, 190, 70), 1);
        // the opened cavity: mouth + gill chamber
        var cav = new[] { P(240, 520), P(560, 430), P(980, 450), P(1440, 470), P(1880, 530 - open), P(1880, 610 + open), P(1500, 760 + open * 0.6), P(940, 790), P(520, 810), P(260, 700) };
        Blob(g, cav, Color.FromArgb(110, 22, 34), Color.FromArgb(50, 6, 16), 1, 0.4f, Color.FromArgb(232, 150, 134), 16);
        SoftEllipse(g, 1840, 570, 420, 200, Color.FromArgb(120, 180, 205), 0.4);
        for (int k = 0; k < 3; k++)   // gill arches
        {
            double bx = 380 + k * 118 + 10 * Math.Sin(t * 1.8 + k);
            for (int i = 0; i < 15; i++) { double u = i / 14.0, ax = bx + 60 * Math.Sin(Math.PI * u), ay = 520 + u * 230; using (var pen = new Pen(Color.FromArgb(220, 226, 60, 76), 8) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, F(ax), F(ay), F(ax - 30), F(ay + 6), F(ax - 56), F(ay + 16), F(ax - 76), F(ay + 26 + 6 * Math.Sin(t * 2.4 + i))); }
            using (var pen = new Pen(Color.FromArgb(255, 188, 100, 104), 22) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, F(bx), 515, F(bx + 74), 580, F(bx + 74), 690, F(bx + 6), 755);
        }
        for (int i = 0; i < 11; i++)   // teeth along the opening
        {
            double u = i / 10.0, x = 1420 + u * 430, ty = 466 + u * u * (66 - open), by = 766 + open * 0.6 - u * u * (160 - open * 0.4);
            using (var br = new SolidBrush(Color.FromArgb(242, 234, 216))) { g.FillPolygon(br, new[] { P(x - 13, ty), P(x + 13, ty), P(x + 6, ty + 42) }); g.FillPolygon(br, new[] { P(x - 12, by), P(x + 12, by), P(x + 6, by - 34) }); }
        }
        if (tongue > -0.5)
        {
            double k = 0.5 + 0.5 * C01(tongue);
            Color l = Lerp(Color.FromArgb(150, 146, 140), Color.FromArgb(246, 146, 152), C01(tongue)), d = Lerp(Color.FromArgb(86, 82, 80), Color.FromArgb(170, 62, 82), C01(tongue));
            var st = g.Save(); g.TranslateTransform(F(1180 + fallen * 560), F(782 + fallen * 360)); g.RotateTransform(F(fallen * 40));
            Blob(g, new[] { P(-250, 8), P(-120, -70 * k), P(90, -96 * k), P(270 * k, -50 * k), P(300 * k, -4), P(60, 16) }, l, d, 1 - C01((fallen - 0.7) / 0.3), 0.5f);
            g.Restore(st);
        }
    }

    // pouring cloud of newborns; origin (x,y), amount 0..1
    static void Brood(Graphics g, double x, double y, double t, double lt, double start, double amount, double spread, double ang)
    {
        var r = new Random(61);
        for (int i = 0; i < (int)(150 * amount); i++)
        {
            double born = start + i * 0.045, age = lt - born; if (age < 0) continue;
            double an = ang + (r.NextDouble() - 0.5) * spread, sp = 90 + 260 * r.NextDouble(), grow = Math.Min(1.0, 0.25 + age * 0.28);
            double px = x + Math.Cos(an) * sp * age + 26 * Math.Sin(t * 4 + i), py = y + Math.Sin(an) * sp * age + 20 * Math.Cos(t * 5 + i * 1.7);
            if (px < -120 || px > W + 120 || py < -120 || py > H + 120) continue;
            Manca(g, px, py, (0.12 + 0.2 * r.NextDouble()) * grow, an * 180 / Math.PI + 10 * Math.Sin(t * 7 + i), t + i, 0.95);
        }
    }

    static bool TongueBase(Graphics g, Ctx c, string s)
    {
        if (!s.StartsWith("p7_")) return false;
        double t = c.t, lt = c.lt;
        Color yel = Color.FromArgb(255, 215, 40), red = Color.FromArgb(255, 82, 60);
        double cx = W / 2.0, cy = H * 0.52;
        switch (s)
        {
            case "p7_open":
            {
                double tb = c.Cue("boom", c.Dur - 1.2);
                using (var br = new SolidBrush(Color.FromArgb(2, 4, 6))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double z = Mix(1.04, 1.2, EInOut(C01(lt / c.Dur)));
                Mouth(g, t, cx, H * 0.54, z, -1, 0, 1);
                Louse(g, cx, H * 0.54 + 150 * z, z * 1.28, 3 * Math.Sin(t * 1.4), t, 1, 0.55 + 0.45 * Lin(lt, c.L(1), c.L(1) + 0.6));
                Brood(g, cx, H * 0.54, t, lt, tb - 0.1, 0.55 * Lin(lt, tb - 0.2, tb + 0.8), 6.283, 0);
                Creep(g, 0.75);
                return true;
            }
            case "p7_hunt":
            {
                ArcticBg(g, t);
                using (var br = new SolidBrush(Color.FromArgb(120, 1, 6, 14))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double k = C01(lt / c.Dur), see = Lin(lt, c.L(5) - 0.4, c.L(5) + 2.2);
                Blurred(g, 4, 0.9, g2 => { for (int i = 0; i < 7; i++) { double rx = ((i * 380 - lt * 46) % (W + 760) + W + 760) % (W + 760) - 380; Coral(g2, rx, H + 50, 250 + 70 * (i % 3), Color.FromArgb(6, 30, 44), 70 + i, t, 1); Rock(g2, rx + 190, H * 1.02, 150 + 30 * (i % 2), 0.6, Color.FromArgb(8, 34, 48), 1, 400 + i); } });
                Blurred(g, 5, 0.65, g2 => SharkSil(g2, W * 1.35 - lt * 62, H * 0.2, 620, Color.FromArgb(2, 12, 20), 1));
                FishSchool(g, t, W * 1.25 - ((lt + 14) % 21) * 130, H * 0.34, 260, 16, 46, -1, Color.FromArgb(70, 120, 140), 0.7, 8);
                double fx = Mix(W * 1.15, W * 0.78, see);
                Blurred(g, 5, 0.85 * see, g2 => Snapper(g2, fx, H * 0.36, 470, -1, t, 1));
                double x = Mix(W * 0.2, W * 0.46, EInOut(k)) + 60 * Math.Sin(t * 1.7), y = H * 0.58 + 90 * Math.Sin(t * 1.2) - 90 * see * k;
                double born = 1 - Lin(lt, c.L(2), c.L(2) + 3); var rs = new Random(9); for (int i = 0; i < 16; i++) { double an = rs.NextDouble() * 6.283, d = 90 + 62 * lt * (0.5 + rs.NextDouble()); if (born > 0) Manca(g, x + Math.Cos(an) * d, y + Math.Sin(an) * d * 0.6, 0.2 + 0.12 * rs.NextDouble(), an * 180 / Math.PI, t + i, 0.75 * born); }
                SoftEllipse(g, x, y, 330, 240, Color.FromArgb(110, 170, 200), 0.45);
                Manca(g, x, y, Mix(0.95, 1.3, k), Mix(18 * Math.Cos(t * 1.2), -16, see), t, 1);
                Creep(g, 0.7);
                return true;
            }
            case "p7_reef":
            {
                ReefBg(g, t, 1);
                double x = Mix(W * 0.22, W * 0.54, EOut(C01(lt / c.Dur))), y = H * 0.5 + 24 * Math.Sin(t * 1.3);
                Snapper(g, x, y, 700, 1, t, 1);
                Label(g, "YOU", 46, x, y - 250, yel, Fade(lt, 1.0, 6.0, 0.4, 0.6));
                for (int i = 0; i < 3; i++) Snapper(g, (W * 0.1 + i * 620 + t * 26) % (W + 400) - 200, H * (0.18 + 0.07 * i), 150, 1, t + i * 2, 0.55);
                return true;
            }
            case "p7_dusk":
            {
                double k = C01(lt / c.Dur);
                ReefBg(g, t, 1);
                using (var br = new SolidBrush(Color.FromArgb(B(Mix(40, 170, Sm(k))), 2, 8, 28))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Snapper(g, W * 0.54, H * 0.56 + 12 * Math.Sin(t * 0.9), Mix(820, 1000, k), 1, t * 0.35, 1, 0.15 * Math.Max(0, Math.Sin(t * 1.6)));
                double come = EInOut(Lin(lt, 0.8, c.Dur - 0.3));
                double mx = Mix(W * 0.02, W * 0.44, come) + 50 * Math.Sin(t * 2.3) * (1 - come), my = Mix(H * 0.14, H * 0.46, come) + 40 * Math.Sin(t * 3.1) * (1 - come);
                Glow(g, mx, my, 70, Color.FromArgb(190, 230, 255), 0.35);
                Manca(g, mx, my, Mix(0.16, 0.42, come), 16 + 10 * Math.Sin(t * 3), t, 1);
                Creep(g, 0.4 + 0.4 * k);
                return true;
            }
            case "p7_gills":
            {
                double ts = c.Cue("skitter", c.Dur * 0.55);
                ReefBg(g, t, 1);
                using (var br = new SolidBrush(Color.FromArgb(150, 2, 10, 26))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double gx = W * 0.5, gy = H * 0.55, len = 2500, open = Math.Max(0, Math.Sin(t * 2.4)) * 0.6 + Lin(lt, ts - 0.3, ts + 0.2) * (1 - Lin(lt, ts + 2.4, ts + 3.2));
                Snapper(g, gx - 0.215 * len, gy, len, 1, t * 0.25, 1, C01(open));
                double land = EOut(Lin(lt, 0.2, ts - 0.2)), squeeze = EInOut(Lin(lt, ts, ts + 3.0));
                double mx = Mix(-200, gx - 190, land) + 260 * squeeze, my = Mix(H * 0.12, gy - 20, land) + 40 * squeeze + 8 * Math.Sin(t * 9) * (1 - squeeze);
                Manca(g, mx, my, Mix(0.8, 0.5, squeeze), Mix(18, 4, land), t * (1 + squeeze), 1 - Lin(squeeze, 0.6, 1));
                Label(g, "YOUR GILLS", 40, gx + 200, gy + 290, yel, Fade(lt, ts - 1.5, ts + 1.5, 0.4, 0.5));
                Creep(g, 0.6);
                return true;
            }
            case "p7_inside":
            {
                GillRoom(g, t);
                double k = C01(lt / c.Dur), settle = EOut(Lin(lt, 0.2, 3.0));
                double x = Mix(W * 0.96, W * 0.53, settle), y = H * 0.52 + 60 * Math.Sin(t * 2.2) * (1 - settle) + 8 * Math.Sin(t * 1.9);
                SoftEllipse(g, x, y, 340, 260, Color.FromArgb(255, 200, 170), 0.3);
                Manca(g, x, y, Mix(0.8, 1.45, Sm(k)), Mix(186, 160, settle) + 4 * Math.Sin(t * 0.8), t * Mix(1, 0.25, settle), 1);
                Creep(g, 0.75);
                return true;
            }
            case "p7_change":
            {
                GillRoom(g, t * 0.6);
                using (var br = new SolidBrush(Color.FromArgb(150, 12, 2, 8))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double morph = EInOut(Lin(lt, c.Dur * 0.2, c.Dur * 0.75));
                double pulse = 0.5 + 0.5 * Math.Sin(t * 5.5);
                SoftEllipse(g, cx, cy, 460 + 80 * pulse, 400 + 70 * pulse, Color.FromArgb(255, 180, 110), 0.2 + 0.4 * Math.Sin(Math.PI * morph));
                if (morph < 1) Manca(g, cx, cy, 2.1 + 0.5 * morph, -90 + 3 * Math.Sin(t * 2), t * 0.4, 1 - Lin(morph, 0.45, 0.8));
                Louse(g, cx, cy + 20, Mix(1.2, 2.05, morph), 2 * Math.Sin(t * 1.5), t * 0.4, Lin(morph, 0.25, 0.65), 0.2);
                if (morph > 0.05 && morph < 0.95) for (int k = 0; k < 3; k++) { double u = (lt * 0.7 + k / 3.0) % 1.0; Ring(g, cx, cy, 200 + 380 * u, Color.FromArgb(255, 200, 140), 4, (1 - u) * 0.5); }
                Creep(g, 0.85);
                return true;
            }
            case "p7_crawl":
            {
                using (var br = new SolidBrush(Color.FromArgb(3, 8, 12))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Mouth(g, t, cx, cy, Mix(1.02, 1.14, C01(lt / c.Dur)), 1, 0, 1);
                double come = EInOut(C01(lt / (c.Dur * 0.92)));
                double x = cx + 70 * Math.Sin(t * 1.6) * (1 - come), y = Mix(H * 0.36, H * 0.52 + 190, come) - 14 * Math.Abs(Math.Sin(t * 6)) * (1 - come);
                Louse(g, x, y, Mix(0.14, 0.52, come), 180 + 8 * Math.Sin(t * 6), t * 1.3, Lin(lt, 0.2, 1.2));
                Creep(g, 0.85);
                return true;
            }
            case "p7_clamp":
            {
                double tq = c.Cue("squelch", c.Dur * 0.45);
                SideCut(g, t, 1 - 0.35 * Lin(lt, tq + 0.8, c.Dur), 0, 0.2);
                double go = EInOut(Lin(lt, 0.2, tq));
                LouseSide(g, Mix(520, 1010, go), Mix(790, 712, go) + (lt > tq ? 7 * Math.Sin(t * 30) * Math.Exp(-(lt - tq) * 2.5) : 0), 0.82, t, 1, 0, 1 - go);
                if (lt > tq) { double e = lt - tq; Ring(g, 1100, 712, 30 + 220 * EOut(C01(e / 0.9)), Color.FromArgb(255, 210, 200), 5, 1 - C01(e / 0.9)); }
                Label(g, "YOUR TONGUE", 46, 1380, 652, yel, Fade(lt, 0.8, tq, 0.4, 0.4));
                Creep(g, 0.55);
                return true;
            }
            case "p7_wither":
            {
                double th = c.Cue("hit", c.Dur - 1.6);
                using (var br = new SolidBrush(Color.FromArgb(3, 8, 12))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double drain = Lin(lt, 0.3, th - 0.4), fall = EIn(Lin(lt, th, th + 1.5));
                Mouth(g, t, cx, cy, Mix(1.1, 1.24, C01(lt / c.Dur)), 1 - drain, fall, 1);
                Louse(g, cx, H * 0.52 + 280 - 20 * fall, 0.56, 180, t * 0.6, 1);
                // days slipping past: the light pulses darker and lighter
                using (var br = new SolidBrush(Color.FromArgb(B(95 * Math.Max(0, Math.Sin(lt * 3.2)) * (1 - Lin(lt, th - 0.5, th))), 0, 2, 10))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Creep(g, 0.85);
                return true;
            }
            case "p7_replace":
            {
                double tq = c.Cue("squelch", 2.2);
                using (var br = new SolidBrush(Color.FromArgb(3, 8, 12))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Mouth(g, t, cx, cy, Mix(1.2, 1.06, EOut(Lin(lt, 0, 4))), -1, 0, 1);
                double settle = EInOut(Lin(lt, 0.4, tq + 0.4));
                Louse(g, cx, Mix(H * 0.52 + 262, H * 0.52 + 150, settle), Mix(0.58, 1.22, settle), Mix(180, 0, settle), t, 1, Lin(lt, tq + 1.2, tq + 2));
                Creep(g, 0.75);
                return true;
            }
            case "p7_eat":
            {
                double tq = c.Cue("squelch", c.Dur * 0.55);
                double catchK = EInOut(Lin(lt, 0.6, tq)), press = Lin(lt, tq, tq + 0.4), swallow = EIn(Lin(lt, c.Dur - 2.6, c.Dur - 0.6));
                SideCut(g, t, -1, 0, 1 - press);
                double lift = 34 * press * (0.8 + 0.2 * Math.Sin(t * 5));
                LouseSide(g, 1120, 775 - lift, 1.05, t, 1, 0, 0.1 + 0.4 * press);
                double sx = Mix(Mix(2150, 1230, catchK), 520, swallow), sy = Mix(560, 545, catchK) - lift * 0.8;
                Shrimp(g, sx, sy, 1.15 * (1 - 0.45 * swallow), t * (1 - 0.7 * press), 1 - Lin(swallow, 0.8, 1));
                Label(g, "SHE HOLDS YOUR FOOD", 48, W / 2.0, H * 0.93, yel, Fade(lt, tq + 0.5, c.Dur - 1.5, 0.4, 0.5));
                Creep(g, 0.5);
                return true;
            }
            case "p7_nights":
            {
                ReefBg(g, t, 1);
                double cyc = lt / 3.2, night = 0.5 - 0.5 * Math.Cos(cyc * 6.283);
                using (var br = new SolidBrush(Color.FromArgb(B(185 * night), 2, 6, 30))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                SoftEllipse(g, (W * 0.1 + (cyc % 1.0) * W * 0.8), -20, 520, 380, night < 0.5 ? Color.FromArgb(255, 230, 170) : Color.FromArgb(150, 180, 255), 0.35);
                double x = W * 0.5 + 330 * Math.Sin(lt * 0.42), dir = Math.Cos(lt * 0.42) >= 0 ? 1 : -1;
                Snapper(g, x, H * 0.52 + 26 * Math.Sin(t), 760, (int)dir, t, 1);
                // the little window into your mouth, where nothing has changed
                var nc = NoCam(g); double wa = Lin(lt, 1.5, 2.3), mx = W * 0.82, my = H * 0.73;
                if (wa > 0) { Disc(g, mx, my, 172, Color.FromArgb(52, 8, 18), wa); Louse(g, mx, my + 18, 0.62, 0, t, wa, 0.4); Ring(g, mx, my, 172, red, 6, wa); }
                g.Restore(nc);
                Label(g, "STILL THERE", 40, mx, my + 214, red, wa);
                return true;
            }
            case "p7_mate":
            {
                double ts = c.Cue("skitter", 2.5);
                SideCut(g, t, -1, 0, 0.2);
                LouseSide(g, 1140, 775, 1.05, t, 1, 0, 0.08);
                double come = EOut(Lin(lt, 0.3, ts + 0.6)), a = Lin(lt, 0.3, 1.2);
                LouseSide(g, Mix(330, 640, come), Mix(700, 735, come), 0.5, t + 2, a, 0, 1 - come);
                var nc = NoCam(g); g.Restore(nc);
                double ring = Lin(lt, ts, ts + 0.6);
                Ring(g, 660, 690, 150 + 8 * Math.Sin(t * 4), yel, 6, ring);
                Label(g, "HER MATE", 42, 560, 895, yel, ring);
                Creep(g, 0.6);
                return true;
            }
            case "p7_brood":
            {
                using (var br = new SolidBrush(Color.FromArgb(34, 6, 14))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                SoftEllipse(g, cx, H * 0.9, 1200, 520, Color.FromArgb(160, 50, 60), 0.55);
                Blob(g, new[] { P(-300, 880), P(400, 840), P(960, 860), P(1500, 830), P(2220, 890), P(2220, 1400), P(-300, 1400) }, Color.FromArgb(176, 62, 76), Color.FromArgb(60, 12, 24), 1, 0.4f);
                double swell = EInOut(Lin(lt, 0.5, c.Dur - 1.5)), z = Mix(2.1, 2.5, C01(lt / c.Dur));
                SoftEllipse(g, cx, 700, 560, 330, Color.FromArgb(255, 214, 150), 0.2 + 0.3 * swell);
                LouseSide(g, cx - 40, 870, z, t, 1, Math.Max(0.02, swell), 0.05);
                Creep(g, 0.8);
                return true;
            }
            case "p7_release":
            {
                double ts = c.Cue("sonar", 1.6);
                using (var br = new SolidBrush(Color.FromArgb(3, 8, 12))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double z = Mix(1.12, 0.86, EInOut(C01(lt / c.Dur)));
                Mouth(g, t, cx, cy, z, -1, 0, 1);
                Louse(g, cx, cy + 150 * z, z * 1.15, 3 * Math.Sin(t * 8) * Lin(lt, ts - 0.3, ts), t, 1, 1);
                Brood(g, cx, cy + 190 * z, t, lt, ts, 1, 6.283, 0);
                Brood(g, cx, cy, t + 3, lt, ts + 2.2, 0.8, 6.283, 1.3);
                Creep(g, 0.55);
                return true;
            }
            case "p7_drift":
            {
                ArcticBg(g, t);
                using (var br = new SolidBrush(Color.FromArgb(80, 1, 6, 14))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double k = C01(lt / c.Dur), see = Lin(lt, c.Dur * 0.3, c.Dur * 0.7);
                for (int i = 0; i < 9; i++) Manca(g, (i * 263 + t * (30 + i * 5)) % (W + 200) - 100, H * (0.12 + 0.09 * i) + 20 * Math.Sin(t + i), 0.14, -8, t + i, 0.45);
                double fx = Mix(W * 1.2, W * 0.76, see);
                Snapper(g, fx, H * 0.4, 560, -1, t * 0.6, see);
                double x = Mix(W * 0.14, W * 0.5, EInOut(k)) + 30 * Math.Sin(t * 1.8), y = Mix(H * 0.72, H * 0.43, EInOut(k)) + 40 * Math.Sin(t * 1.3);
                SoftEllipse(g, x, y, 300, 220, Color.FromArgb(110, 170, 200), 0.4);
                Manca(g, x, y, Mix(1.05, 0.55, k), -18 + 10 * Math.Sin(t * 1.3), t, 1);
                Creep(g, 0.65);
                return true;
            }
            case "p7_end":
            {
                using (var br = new SolidBrush(Color.FromArgb(2, 6, 10))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double ask = Lin(lt, c.L(2) - 0.2, c.L(2) + 0.8);
                double z = Mix(1.0, 0.72, ask), y = Mix(cy, H * 0.66, ask);
                Mouth(g, t, cx, y, z, -1, 0, 1);
                Louse(g, cx, y + 150 * z, z * 1.2, 3 * Math.Sin(t * 1.2), t, 1, 1);
                Creep(g, 0.8);
                var nc = NoCam(g);
                Txt(g, "COULD YOU LIVE WITH IT?", 76, W / 2.0, H * 0.08, Color.White, ask, 0, Head, FontStyle.Bold, 8, Ink, 3);
                Txt(g, "TELL ME IN THE COMMENTS", 32, W / 2.0, H * 0.155, yel, ask, 0, Head, FontStyle.Bold, 6, Ink, 8);
                g.Restore(nc);
                return true;
            }
        }
        return false;
    }
}
