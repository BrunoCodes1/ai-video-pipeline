using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

public static partial class Ab
{
    static readonly string[] VnRange = { "", "43 MILES AND UP", "43 – 34 MILES", "34 – 30 MILES", "30 – 0 MILES", "0 MILES", "STILL THERE" };
    static readonly double[] VnChH = { 0, 74, 63, 53, 30, 0, 0 };

    static bool VenusScene(Graphics g, Ctx c, string s)
    {
        if (!(s.StartsWith("v5_") || s.StartsWith("s5_") || s == "ch_card")) return false;
        var st0 = g.Save();
        camBase = g.Transform;
        if (s != "ch_card" && s != "v5_space")
        {
            double tt = c.t, shake = s == "v5_wind" ? 7 : s == "v5_entry" || s == "v5_clouds" ? 3 : 0.6;
            double roll = 0.9 * Math.Sin(tt * 0.37) + 0.35 * Math.Sin(tt * 0.91) + 0.12 * shake * Math.Sin(tt * 13);
            g.TranslateTransform(F(W / 2.0 + shake * Math.Sin(tt * 23)), F(H / 2.0 + 10 * Math.Sin(tt * 0.53) + shake * Math.Cos(tt * 29)));
            g.RotateTransform(F(roll)); g.ScaleTransform(1.06f, 1.06f); g.TranslateTransform(-W / 2f, -H / 2f);
        }
        bool ok = VenusCut(g, c, s);
        g.Restore(st0); camBase = null;
        return ok;
    }

    static double AltKeys(double lt, params double[] k)
    {
        if (lt <= k[0]) return k[1];
        for (int i = 0; i + 3 < k.Length; i += 2) if (lt <= k[i + 2]) return Mix(k[i + 1], k[i + 3], (lt - k[i]) / Math.Max(1e-6, k[i + 2] - k[i]));
        return k[k.Length - 1];
    }
    static void StarsBg(Graphics g, double t)
    {
        using (var br = new SolidBrush(Color.FromArgb(1, 2, 8))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        var r = new Random(15);
        for (int i = 0; i < 520; i++) Disc(g, (r.NextDouble() * (W + 200) + t * 1.5) % (W + 200) - 100, r.NextDouble() * H, 0.5 + 1.5 * Math.Pow(r.NextDouble(), 3), Color.FromArgb(220, 228, 255), 0.2 + 0.7 * r.NextDouble());
    }
    static void VenusBall(Graphics g, double x, double y, double r, double t)
    {
        SoftEllipse(g, x, y, r * 1.55, r * 1.55, Color.FromArgb(255, 214, 140), 0.5);
        if (!TexSphere(g, "2k_venus_atmosphere", null, null, x, y, r, t * 0.03, 8, -0.7, 0.25, 0.65, 1, Color.FromArgb(255, 230, 180))) Disc(g, x, y, r, Color.FromArgb(222, 184, 120), 1);
    }
    static void Bolt(Graphics g, double x, double y, double len, int seed, double a)
    {
        if (a <= 0.02) return;
        var r = new Random(seed);
        var pts = new List<PointF> { new PointF(F(x), F(y)) };
        for (int i = 1; i <= 12; i++) pts.Add(new PointF(F(x + (r.NextDouble() - 0.5) * 130), F(y + len * i / 12.0)));
        using (var p = new Pen(A(Color.FromArgb(255, 236, 190), a * 0.35), 22) { LineJoin = LineJoin.Round }) g.DrawLines(p, pts.ToArray());
        using (var p = new Pen(A(Color.White, a), 4) { LineJoin = LineJoin.Round }) g.DrawLines(p, pts.ToArray());
        for (int i = 3; i < 12; i += 4) Line(g, pts[i].X, pts[i].Y, pts[i].X + (r.NextDouble() - 0.5) * 260, pts[i].Y + 110, Color.White, 2, a * 0.7);
    }
    static void VisorHeat(Graphics g, double a, double t)
    {
        if (a <= 0.02) return;
        var nc = NoCam(g);
        for (int i = 0; i < 14; i++)
        {
            double x = W * i / 13.0 + 30 * Math.Sin(t * 7 + i), fl = 0.65 + 0.35 * Math.Sin(t * 17 + i * 2.3);
            SoftEllipse(g, x, H + 30, 200, 300 * fl, Color.FromArgb(255, 120, 30), a * 0.8);
            SoftEllipse(g, x, H + 20, 90, 150 * fl, Color.FromArgb(255, 230, 150), a);
        }
        g.Restore(nc);
    }

    // a shield volcano on the horizon with a lava glow, lava threads and a slow ash plume
    static void Volcano(Graphics g, double x, double y, double s, double t, double a)
    {
        for (int i = 0; i < 9; i++) { double u = (t * 0.05 + i / 9.0) % 1.0; SoftEllipse(g, x + 40 * Math.Sin(i + t * 0.3) + 160 * u, y - 170 * s - u * 330 * s, (50 + 130 * u) * s, (40 + 90 * u) * s, Color.FromArgb(60, 26, 12), a * 0.7 * (1 - u)); }
        SoftEllipse(g, x, y - 165 * s, 230 * s, 130 * s, Color.FromArgb(255, 110, 30), a * (0.8 + 0.2 * Math.Sin(t * 3)));
        using (var br = new SolidBrush(A(Color.FromArgb(62, 26, 10), a))) g.FillPolygon(br, new[] { new PointF(F(x - 430 * s), F(y + 20)), new PointF(F(x - 120 * s), F(y - 120 * s)), new PointF(F(x - 46 * s), F(y - 175 * s)), new PointF(F(x + 40 * s), F(y - 168 * s)), new PointF(F(x + 140 * s), F(y - 108 * s)), new PointF(F(x + 450 * s), F(y + 20)) });
        for (int i = 0; i < 4; i++)
        {
            double ex = x - 36 * s + i * 24 * s;
            using (var p = new Pen(A(Color.FromArgb(255, 150, 40), a * (0.7 + 0.3 * Math.Sin(t * 4 + i))), 4)) g.DrawBezier(p, F(ex), F(y - 170 * s), F(ex + (i - 1.5) * 20), F(y - 110 * s), F(ex + (i - 1.5) * 80 * s), F(y - 70 * s), F(ex + (i - 1.5) * 130 * s), F(y - 8));
        }
        SoftEllipse(g, x, y - 172 * s, 60 * s, 30 * s, Color.FromArgb(255, 220, 130), a);
    }
    static void Boulders(Graphics g, double drift, double a)
    {
        var spots = new[] { new[] { 0.08, 0.86, 96.0 }, new[] { 0.9, 0.92, 130.0 }, new[] { 0.8, 0.7, 46.0 }, new[] { 0.2, 0.66, 34.0 }, new[] { 0.6, 0.97, 70.0 } };
        for (int i = 0; i < spots.Length; i++) Rock(g, W * spots[i][0] - drift * (spots[i][1] - 0.55) * 2, H * spots[i][1], spots[i][2], 0.75, Color.FromArgb(70, 30, 10), a, 130 + i);
    }

    static bool VenusInner(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        Color yel = Color.FromArgb(255, 215, 40);
        switch (s)
        {
            case "s5_dive": ShortVenus(g, c); return true;
            case "v5_sample": VenusSample(g, c); return true;
            case "s5_w1": case "s5_w2": case "s5_w3": case "s5_w4": case "s5_w5": case "s5_w6": case "s5_w7": case "s5_w8": return WeekShort(g, c, s);
            case "ch_card":
            {
                int ch = chap[c.cur];
                var v = new VView { h = VnChH[Math.Min(6, ch)], sink = 0.6, wind = 0.6, droplets = 0.4 };
                if (ch == 1) { StarsBg(g, t); VenusBall(g, W * 0.5, H * 1.55, 900, t); }
                else if (ch >= 5) { v.h = 0; VenusSky(g, t, v); VenusGround(g, t, H * 0.62, lt * 0.1, 0.9); }
                else VenusSky(g, t, v);
                double a = Fade(lt, 0.05, c.Dur + 0.3, 0.25, 0.4), k = EOut(Lin(lt, 0.05, 0.9));
                using (var br = new SolidBrush(Color.FromArgb(B(120 * a), 10, 4, 0))) g.FillRectangle(br, -100, -100, W + 200, H + 200);
                Line(g, W / 2.0 - 300 * k, 425, W / 2.0 + 300 * k, 425, Color.FromArgb(255, 170, 60), 3, a);
                var st = g.Save(); g.TranslateTransform(W / 2f, 520f); double sc = Mix(1.08, 1, k); g.ScaleTransform(F(sc), F(sc));
                Txt(g, caps[c.cur], 104, 0, 0, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 4, 0.8);
                g.Restore(st);
                Txt(g, VnRange[Math.Min(6, ch)], 40, W / 2.0, 625, Color.FromArgb(255, 190, 100), a * Lin(lt, 0.3, 0.7), 0, Head, FontStyle.Bold, 0, null, 8);
                Helmet(g, 0.6);
                return true;
            }
            case "v5_ground":
            {
                double tm = c.Cue("moan", c.Dur - 1.5);
                var v = new VView { h = 0, sink = 0.02, wind = 0.15 };
                VenusSky(g, t, v);
                Ridge(g, H * 0.56, 190, 1, 5, 40 + 6 * lt, Color.FromArgb(120, 58, 22), 1, 0);
                VenusGround(g, t, H * 0.55, 0.3 + lt * 0.05, 0.95);
                // something metallic far off in the murk
                double hint = Lin(lt, tm - 0.4, tm + 1.2);
                if (hint > 0) Blurred(g, 6, hint * 0.85, g2 => Venera(g2, W * 0.74, H * 0.585, 0.34, 0.35, 1));
                Helmet(g, 1);
                FallHud(g, 0, Lin(lt, 0.6, 1.4), t, 0);
                if (lt < 0.9) using (var br = new SolidBrush(Color.FromArgb(B(255 * (1 - lt / 0.9)), 0, 0, 0))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                return true;
            }
            case "v5_rewind":
            {
                double tb = c.Cue("boom", c.Dur - 0.5), u = EInOut(Lin(lt, 0.4, tb)), h = Mix(0, 90, u);
                var v = new VView { h = h, sink = -16 * Math.Sin(Math.PI * u) - 0.1, wind = 1 };
                VenusSky(g, t, v);
                if (h < 14) VenusGround(g, t, Mix(H * 0.55, H * 1.3, h / 14), 0.3, 0.9);
                Helmet(g, 1);
                FallHud(g, h, 1, t, 0, 0.6 * Math.Sin(Math.PI * u));
                var nc = NoCam(g);
                double ra = Lin(lt, 0.3, 0.6) * (1 - Lin(lt, tb - 0.2, tb));
                Txt(g, "◀◀  REWIND", 54, W / 2.0, 200, Color.White, ra * (Math.Sin(t * 8) > -0.3 ? 1 : 0.4), 0, Head, FontStyle.Bold, 6, Ink, 6);
                for (int y = 0; y < H; y += 6) using (var br = new SolidBrush(Color.FromArgb(B(22 * ra), 0, 0, 0))) g.FillRectangle(br, 0, y, W, 2);
                g.Restore(nc);
                WhiteFlash(g, Lin(lt, tb - 0.15, tb) * 0.9, Color.FromArgb(255, 244, 214));
                return true;
            }
            case "v5_space":
            {
                double td = c.Cue("drop", c.E(1) - 1);
                StarsBg(g, t);
                double k = C01(lt / c.Dur), r = Mix(200, 520, EInOut(k)), x = Mix(W * 0.58, W * 0.5, k), y = Mix(H * 0.5, H * 0.6, k);
                // Earth for scale, drifting by early on
                double ea = Fade(lt, 0.4, c.E(0) + 0.6, 0.6, 0.8);
                if (ea > 0)
                {
                    TexSphere(g, "2k_earth_daymap", "2k_earth_nightmap", "2k_earth_clouds", W * 0.2, H * 0.5, 210, t * 0.1, 18, -0.7, 0.25, 0.65, ea, Color.FromArgb(120, 190, 255));
                    Txt(g, "EARTH  7,918 MI", 30, W * 0.2, H * 0.5 + 260, Color.White, ea, 0, Head, FontStyle.Bold, 5, Ink, 4);
                    Txt(g, "VENUS  7,521 MI", 30, x, y + r + 50, Color.FromArgb(255, 220, 160), ea, 0, Head, FontStyle.Bold, 5, Ink, 4);
                }
                VenusBall(g, x, y, r, t);
                double pa = Lin(lt, c.L(2) + 0.4, c.L(2) + 1.0);
                if (pa > 0)
                {
                    Txt(g, "ONE DAY:  243 EARTH DAYS", 44, W * 0.5, 150, Color.White, pa, 0, Head, FontStyle.Bold, 7, Ink, 4);
                    Txt(g, "ONE YEAR:  225 EARTH DAYS", 44, W * 0.5, 215, Color.FromArgb(255, 200, 120), pa, 0, Head, FontStyle.Bold, 7, Ink, 4);
                }
                if (lt > td - 0.2 && lt < td + 1.6) SoftEllipse(g, x, y, r * 1.05, r * 1.05, Color.Black, 0.45 * Math.Sin(Math.PI * C01((lt - td + 0.2) / 1.8)));
                return true;
            }
            case "v5_entry":
            {
                double tw = c.Cue("whoosh", c.E(0) - 1), tc = c.Cue("creak", c.Dur - 1.6);
                double h = AltKeys(lt, 0, 98, tw, 92, c.Dur, 72);
                var v = new VView { h = h, sink = Mix(0.4, 2.6, Lin(lt, tw - 0.2, tw + 1.2)), wind = 0.5 };
                VenusSky(g, t, v);
                // the curved cloud tops swelling beneath you
                double k = Lin(lt, 0, c.Dur);
                double rr = Mix(1700, 5200, k * k), topY = Mix(H * 0.62, H * 0.5, k);
                VenusBall(g, W * 0.5, topY + rr, rr > 2600 ? 2600 : rr, t);
                double heat = Lin(lt, tc - 1.2, tc + 0.3) * (1 - Lin(lt, c.Dur - 0.3, c.Dur + 0.4));
                VisorHeat(g, heat, t);
                if (heat > 0.1) StarTunnel(g, t, 1600, heat * 0.7, W / 2.0, H * 0.9, 2.5);
                Helmet(g, 1);
                FallHud(g, h, 1, t, Mix(0, 1300, Lin(lt, tw, tc)) * (1 - 0.6 * Lin(lt, tc, c.Dur)), heat);
                return true;
            }
            case "v5_clouds":
            {
                double h = AltKeys(lt, 0, 70, c.Dur, 66);
                VenusSky(g, t, new VView { h = h, sink = 1.4, wind = 1.2 });
                CloudLayers(g, t, 1, 900);
                SoftEllipse(g, W * 0.5, Mix(H * 1.4, -H * 0.4, C01(lt / 1.8)), W, H * 0.8, Color.FromArgb(255, 238, 196), 1);
                AstronautPanic(g, W * 0.5 + 200 * Math.Sin(t * 1.9), H * 0.52 + 60 * Math.Sin(t * 3.1), 520, 40 * Math.Sin(t * 2.3));
                AcidSplats(g, lt - 1.5, t);
                Helmet(g, 1, 0.18 * Lin(lt, 0.5, 1.5));
                FallHud(g, h, 1, t, 260);
                return true;
            }
            case "v5_wind":
            {
                double tw = c.Cue("whoosh", c.E(0) - 1), th = c.Cue("hit", c.Dur - 1);
                double h = AltKeys(lt, 0, 66, c.Dur, 61);
                double gust = Lin(lt, tw - 0.4, tw + 0.4);
                VenusSky(g, t, new VView { h = h, sink = 0.8, wind = 1 + 7 * gust });
                var r = new Random(77);
                for (int i = 0; i < 70; i++) { double x = (r.NextDouble() * (W + 900) + t * (2200 + 1400 * r.NextDouble())) % (W + 900) - 450, y = r.NextDouble() * H; Line(g, x, y, x + 120 + 260 * r.NextDouble(), y + 6, Color.FromArgb(255, 246, 214), 1.5 + 3 * r.NextDouble(), gust * 0.4 * r.NextDouble()); }
                AstronautPanic(g, W * Mix(0.18, 0.7, C01(lt / c.Dur)) + 40 * Math.Sin(t * 6), H * 0.52 + 110 * Math.Sin(t * 2.7), 500, t * 150 % 360);
                Helmet(g, 1, 0.1);
                FallHud(g, h, 1, t, 250, 0.5 * gust);
                var nc = NoCam(g);
                if (lt > th - 1.6) { double q = C01((lt - th + 1.6) / 1.5); RaceCar(g, Mix(-500, W + 500, q), H * 0.68, 1.5, t); }
                Txt(g, "220 MPH", 170, W / 2.0, H * 0.18, Color.White, Lin(lt, tw + 0.2, tw + 0.6), 0, Head, FontStyle.Bold, 14, Ink, 4);
                g.Restore(nc);
                return true;
            }
            case "v5_lightning":
            {
                double tb = c.Cue("boom", c.Dur - 1);
                double h = AltKeys(lt, 0, 61, c.Dur, 57);
                VenusSky(g, t, new VView { h = h, sink = 0.9, wind = 2 });
                using (var br = new SolidBrush(Color.FromArgb(B(120 * Lin(lt, 0.2, 2)), 60, 30, 10))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                // far flickers inside the haze, then the big one
                foreach (var f in new[] { new[] { 1.2, 0.2, 0.32 }, new[] { 2.9, 0.78, 0.5 }, new[] { 4.6, 0.4, 0.26 } })
                {
                    double a = Math.Exp(-Math.Max(0, lt - f[0]) * 7) * (lt >= f[0] ? 1 : 0);
                    if (a > 0.02) SoftEllipse(g, W * f[1], H * f[2], 420, 300, Color.FromArgb(255, 240, 200), a);
                }
                double big = lt >= tb ? Math.Exp(-(lt - tb) * 3) : 0;
                if (big > 0.02) { SoftEllipse(g, W * 0.64, H * 0.4, 800, 600, Color.FromArgb(255, 242, 210), big); Bolt(g, W * 0.64, H * 0.08, H * 0.7, 3 + (int)(lt * 14), big); }
                if (big > 0.3) { WhiteFlash(g, (big - 0.3) * 0.9, Color.FromArgb(255, 248, 230)); var sil = g.Save(); g.TranslateTransform(F(W * 0.34), F(H * 0.62)); g.RotateTransform(F(18 * Math.Sin(t * 3))); using (var br = new SolidBrush(Color.FromArgb(24, 12, 6))) using (var pen = new Pen(Color.FromArgb(24, 12, 6), 46) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { g.FillEllipse(br, -62, -200, 124, 124); g.FillEllipse(br, -72, -96, 144, 190); g.DrawLine(pen, -50, -60, -170, -150); g.DrawLine(pen, 50, -60, 180, -10); g.DrawLine(pen, -30, 70, -90, 220); g.DrawLine(pen, 30, 70, 120, 200); } g.Restore(sil); }
                Helmet(g, 1);
                FallHud(g, h, 1, t, 230, big);
                return true;
            }
            case "v5_sweet":
            {
                double h = AltKeys(lt, 0, 57, c.L(1), 55, c.Dur, 53.5);
                VenusSky(g, t, new VView { h = h, sink = 0.35, wind = 0.6, droplets = 0.15, clouds = 0.9 });
                Helmet(g, 1);
                FallHud(g, h, 1, t, 40);
                CloudLayers(g, t, 0.8, 260);
                double pa = Lin(lt, c.L(1) + 0.3, c.L(1) + 0.9);
                if (pa > 0) { var nc = NoCam(g); AstronautPanic(g, W * 0.5 + 120 * Math.Sin(t * 0.7), H * 0.56 + 30 * Math.Sin(t * 1.4), 560, 14 * Math.Sin(t * 0.9)); Txt(g, "ALMOST LIKE EARTH", 110, W / 2.0, H * 0.14, Color.FromArgb(150, 255, 190), pa, 0, Head, FontStyle.Bold, 11, Ink, 3); g.Restore(nc); }
                return true;
            }
            case "v5_balloon":
            {
                double h = AltKeys(lt, 0, 53.5, c.Dur, 52.5);
                VenusSky(g, t, new VView { h = h, sink = 0.15, wind = 1.2, droplets = 0.1 });
                double k = Lin(lt, 0, c.Dur);
                CloudLayers(g, t, 0.7, 340);
                VegaBalloon(g, Mix(W * 0.12, W * 0.3, k), H * 0.34 + 18 * Math.Sin(t), 1.05, t + 2, 1);
                double bx = Mix(W * 0.82, W * 0.6, k), by = H * 0.34 - 30 * k + 22 * Math.Sin(t * 1.3);
                VegaBalloon(g, bx, by, Mix(1.4, 1.8, k), t, EOut(Lin(lt, 0.1, 0.8)));
                AstronautPanic(g, bx, by + H * 0.42, 280, 10 * Math.Sin(t * 1.7));
                var nc = NoCam(g);
                Txt(g, "VEGA 1 & VEGA 2 BALLOONS  ·  1985  ·  ~2 DAYS ALOFT", 30, W / 2.0, H * 0.87, Color.White, Lin(lt, 1.4, 2.0), 0, Head, FontStyle.Bold, 6, Ink, 4);
                g.Restore(nc);
                Helmet(g, 1);
                FallHud(g, h, 1, t, 25);
                return true;
            }
            case "v5_sweet2":
            {
                double td = c.Cue("drop", c.Dur - 1.5);
                double fall = EIn(Lin(lt, td, c.Dur + 0.4));
                double h = AltKeys(lt, 0, 52.5, td, 51.5, c.Dur, 48);
                VenusSky(g, t, new VView { h = h, sink = 0.2 + 2.2 * fall, wind = 0.7 });
                // an imagined floating city, drawn as a faint concept sketch, left behind above you
                double ca = Fade(lt, 0.3, c.Dur, 1.2, 1.2) * 0.9, cy = H * 0.42 - fall * H;
                var col = Color.FromArgb(90, 52, 20);
                for (int i = 0; i < 4; i++)
                {
                    double x = W * (0.3 + i * 0.14), r = 70 + 34 * ((i * 7) % 3), y = cy + 40 * ((i * 5) % 3) + 8 * Math.Sin(t * 0.8 + i);
                    using (var br = new SolidBrush(A(col, ca * 0.35))) g.FillPie(br, F(x - r), F(y - r), F(2 * r), F(2 * r), 180, 180);
                    using (var pen = new Pen(A(col, ca), 3)) { g.DrawArc(pen, F(x - r), F(y - r), F(2 * r), F(2 * r), 180, 180); g.DrawLine(pen, F(x - r * 1.3), F(y), F(x + r * 1.3), F(y)); g.DrawLine(pen, F(x), F(y), F(x), F(y + 70)); }
                    if (i < 3) Line(g, x + r, y - 4, x + W * 0.14 - 60, y + 20, col, 2, ca * 0.7);
                }
                var nc = NoCam(g); Txt(g, "CONCEPT: A FLOATING CITY", 28, W / 2.0, H * 0.87, Color.White, ca, 0, Head, FontStyle.Bold, 6, Ink, 4); g.Restore(nc);
                using (var br = new SolidBrush(Color.FromArgb(B(130 * fall), 50, 22, 6))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Helmet(g, 1);
                FallHud(g, h, 1, t, 25 + 200 * fall);
                return true;
            }
            case "v5_under":
            {
                double tm = c.Cue("moan", c.Dur - 1);
                double h = AltKeys(lt, 0, 48, c.Dur, 32);
                VenusSky(g, t, new VView { h = h, sink = 1.8, wind = 0.8 });
                // the cloud floor lifting away above, the land appearing as a vague shape far below
                SoftEllipse(g, W * 0.5, Mix(H * 0.5, -H * 0.5, Lin(lt, 0, 2.4)), W * 1.1, H * 0.55, Color.FromArgb(255, 226, 160), 1);
                double la = Lin(lt, tm - 0.6, tm + 1.0);
                if (la > 0) { Blurred(g, 10, la * 0.7, g2 => Ridge(g2, H * 1.04, 260, 1, 9, t * 8, Color.FromArgb(60, 26, 8), 1, 0)); }
                AstronautPanic(g, W * 0.36 + 90 * Math.Sin(t * 1.1), H * Mix(0.28, 0.62, C01(lt / c.Dur)), 480, 24 * Math.Sin(t * 1.9));
                Helmet(g, 1);
                FallHud(g, h, 1, t, 190);
                return true;
            }
            case "v5_heat":
            {
                double th = c.Cue("hit", c.E(0) - 0.5), ts = c.Cue("slam", c.Dur - 0.8);
                double h = AltKeys(lt, 0, 32, th, 24, ts, 18, c.Dur, 16);
                VenusSky(g, t, new VView { h = h, sink = 1.2, wind = 0.4 });
                Blurred(g, 9, 0.6, g2 => Ridge(g2, H * 1.06 - (32 - h) * 6, 300, 1, 9, t * 8, Color.FromArgb(54, 22, 6), 1, 0));
                var nc = NoCam(g);
                double melt = Lin(lt, th - 1.0, ts + 1.4);
                if (lt < ts - 1.2) AstronautPanic(g, W * 0.5 + 160 * Math.Sin(t * 2.1), H * 0.56, 540, 30 * Math.Sin(t * 2.6));
                else LeadMelt(g, W * 0.5, H * 0.74, 1.5, melt, t);
                double T = VnAt(VnT, h);
                Txt(g, (T * 1.8 + 32).ToString("0", Inv) + " °F", 170, W / 2.0, H * 0.16, yel, Lin(lt, 0.3, 0.8), 0, Head, FontStyle.Bold, 14, Ink, 3);
                g.Restore(nc);
                VisorHeat(g, 0.25 * Lin(lt, th, c.Dur), t);
                Helmet(g, 1);
                FallHud(g, h, 1, t, 110, lt > ts && lt < ts + 0.4 ? 0.8 : 0);
                return true;
            }
            case "v5_thick":
            {
                double td = c.Cue("drop", c.E(0) - 1);
                double h = AltKeys(lt, 0, 16, td, 12, c.Dur, 8);
                double slow = Lin(lt, td - 0.5, td + 2);
                VenusSky(g, t, new VView { h = h, sink = Mix(1.5, 0.2, slow), wind = 0.2 });
                Blurred(g, 7, 0.8, g2 => Ridge(g2, H * 0.98 - (16 - h) * 14, 320, 1, 9, t * 6, Color.FromArgb(52, 20, 6), 1, 0));
                // the thick air: slow rippling bands
                for (int i = 0; i < 9; i++) SoftEllipse(g, W * 0.5 + 300 * Math.Sin(t * 0.4 + i), (i * 150 - t * 40) % H + (((i * 150 - t * 40) % H) < 0 ? H : 0), W * 0.7, 40, Color.FromArgb(255, 170, 80), 0.11 * slow);
                AstronautPanic(g, W * 0.64 + 60 * Math.Sin(t * 0.6), H * 0.46 + 40 * Math.Sin(t * 0.9), 520, 10 * Math.Sin(t * 0.7));
                Helmet(g, 1, 0.05 * slow);
                FallHud(g, h, 1, t, Mix(90, 26, slow));
                return true;
            }
            case "v5_mount":
            {
                double tsh = c.Cue("shimmer", c.E(0) - 1);
                double h = AltKeys(lt, 0, 8, c.Dur, 3);
                VenusSky(g, t, new VView { h = h, sink = 0.35, wind = 0.15 });
                double rise = EOut(Lin(lt, 0, 3.5)), fr = Lin(lt, tsh - 0.6, tsh + 0.6);
                Blurred(g, 6, 0.75, g2 => Ridge(g2, H * 0.86 + (1 - rise) * 300, 330, 1, 21, 200 + t * 4, Color.FromArgb(112, 52, 20), 1, fr * 0.6));
                Ridge(g, H * 1.0 + (1 - rise) * 500, 560, 1, 17, t * 9, Color.FromArgb(52, 22, 8), 1, fr);
                AstronautPanic(g, W * 0.3 + 80 * Math.Sin(t * 0.8), H * Mix(0.24, 0.5, C01(lt / c.Dur)), 400, 16 * Math.Sin(t * 1.3));
                Helmet(g, 1);
                FallHud(g, h, 1, t, 24);
                return true;
            }
            case "v5_land":
            {
                double tb = c.Cue("boom", c.Dur - 1);
                double h = AltKeys(lt, 0, 2.4, tb, 0, c.Dur, 0);
                VenusSky(g, t, new VView { h = h, sink = lt < tb ? 0.35 : 0.02, wind = 0.15 });
                double k = EIn(Lin(lt, 0, tb));
                Ridge(g, Mix(H * 1.1, H * 0.56, k), 190, 1, 5, 40, Color.FromArgb(120, 58, 22), 1, 0);
                VenusGround(g, t, Mix(H * 1.35, H * 0.55, k), 0.3, 0.9);
                double e = lt - tb;
                if (e > 0)
                {
                    var r = new Random(8);
                    for (int i = 0; i < 36; i++) { double an = Math.PI * (1 + r.NextDouble()), sp = 200 + 500 * r.NextDouble(); SoftEllipse(g, W / 2.0 + Math.Cos(an) * sp * EOut(C01(e / 2.5)) * 1.6, H * 0.96 + Math.Sin(an) * sp * 0.4 * EOut(C01(e / 2.5)), 80 + 160 * C01(e / 2), 60 + 100 * C01(e / 2), Color.FromArgb(200, 120, 60), 0.5 * Math.Exp(-e * 0.6)); }
                }
                Helmet(g, 1);
                FallHud(g, h, 1, t, lt < tb ? 24 : 0, e > 0 && e < 0.5 ? 1 - e / 0.5 : 0);
                return true;
            }
            case "v5_surface":
            {
                var v = new VView { h = 0, sink = 0.02, wind = 0.12 };
                VenusSky(g, t, v);
                Blurred(g, 6, 0.9, g2 => Ridge(g2, H * 0.54, 150, 1, 33, 300 + t * 3, Color.FromArgb(124, 60, 22), 1, 0));
                double va = Lin(lt, c.L(2) - 0.6, c.L(2) + 1.2);
                if (va > 0) Volcano(g, W * 0.38, H * 0.56, 1, t, va);
                Ridge(g, H * 0.57, 120, 1, 5, 40 + t * 7, Color.FromArgb(96, 44, 16), 1, 0);
                VenusGround(g, t, H * 0.55, 0.3 + (t * 0.09) % 40, 0.95);
                Boulders(g, lt * 4, 1);
                if (va > 0)
                {
                    var n2 = NoCam(g);
                    Txt(g, "VENUS HAS THOUSANDS OF VOLCANOES. SOME MAY STILL BE ACTIVE.", 28, W / 2.0, H * 0.87, Color.White, Fade(lt, c.L(2) + 1.0, c.Dur + 1, 0.6, 0.4), 0, Head, FontStyle.Bold, 6, Ink, 3);
                    g.Restore(n2);
                }
                Helmet(g, 1);
                FallHud(g, 0, 1, t, 0);
                for (int i = 0; i < 9; i++) { double q = i / 9.0; if (lt < i * 0.5) break; SoftEllipse(g, W * (0.5 + (i % 2 == 0 ? -0.05 : 0.05) * (1 - q)), H * (0.97 - 0.34 * q), 70 * (1 - 0.75 * q), 24 * (1 - 0.7 * q), Color.FromArgb(14, 5, 0), 0.85); }
                double wk = Lin(lt, 0.3, c.Dur);
                Astronaut(g, W * Mix(0.74, 0.62, wk), H * Mix(0.95, 0.8, wk) - 14 * Math.Abs(Math.Sin(t * 3.2)), Mix(620, 380, wk), Color.White, Color.White);
                return true;
            }
            case "v5_sun":
            {
                double tp = c.Cue("pop", c.Dur - 1);
                VenusSky(g, t, new VView { h = 0, sink = 0.02, wind = 0.12 });
                double k = Lin(lt, 0.3, c.Dur);
                // a dim smear climbing from the western horizon
                double sx = W * 0.3, sy = H * 0.55 - H * 0.2 * k;
                SoftEllipse(g, sx, sy, 260, 190, Color.FromArgb(255, 186, 90), 0.75);
                SoftEllipse(g, sx, sy, 70, 62, Color.FromArgb(255, 232, 170), 0.8);
                Ridge(g, H * 0.57, 120, 1, 5, 40, Color.FromArgb(96, 44, 16), 1, 0);
                VenusGround(g, t, H * 0.55, 0.7, 0.9);
                Boulders(g, lt * 3, 1);
                var nc = NoCam(g);
                double a = Lin(lt, tp - 0.8, tp);
                Txt(g, "W", 80, sx, H * 0.63, Color.White, a, 0, Head, FontStyle.Bold, 8, Ink, 4);
                Arrow(g, sx + 150, H * 0.52, sx + 150, H * 0.33, yel, 7, a);
                g.Restore(nc);
                Helmet(g, 1);
                FallHud(g, 0, 1, t, 0);
                return true;
            }
            case "v5_find":
            case "v5_venera":
            {
                bool full = s == "v5_venera";
                double t2 = c.t - SceneStart("v5_find");
                VenusSky(g, t, new VView { h = 0, sink = 0.02, wind = 0.12 });
                Ridge(g, H * 0.57, 120, 1, 5, 40, Color.FromArgb(70, 30, 12), 1, 0);
                VenusGround(g, t, H * 0.55, 0.3 + Math.Min(t2, 9) * 0.09, 0.9);
                double near = EInOut(C01(t2 / 11));
                double vx = W * 0.5, vy = Mix(H * 0.58, H * 0.62, near), vs = Mix(0.35, 1.45, near);
                if (full) { vx = W * 0.5 + 24 * Math.Sin(lt * 0.2); vs = 1.45 + 0.12 * Lin(lt, 0, c.Dur); }
                Venera(g, vx, vy, vs, 0.9, 1);
                // your lamp: darkness everywhere else until the reveal
                double dark = full ? 1 - Lin(lt, 0, 0.25) : 1;
                if (dark > 0.02)
                {
                    double lx = full ? vx : Mix(W * 0.32, W * 0.5, EInOut(Lin(lt, 0.2, c.Dur * 0.8))) + 60 * Math.Sin(t * 1.6);
                    double ly = Mix(H * 0.8, vy - 150 * vs, EInOut(Lin(t2, 2, 9)));
                    DarkAround(g, lx, ly); using (var br = new SolidBrush(Color.FromArgb(B(90 * dark), 4, 1, 0))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                }
                Helmet(g, 1);
                FallHud(g, 0, full ? 1 - Lin(lt, 0, 0.8) : 1, t, 0);
                var nc = NoCam(g);
                if (full)
                {
                    double a = Lin(lt, 0.6, 1.2);
                    Txt(g, "VENERA 13", 86, W * 0.2, 150, Color.White, a, 0, Head, FontStyle.Bold, 9, Ink, 4);
                    Txt(g, "SOVIET LANDER  ·  1 MARCH 1982", 28, W * 0.2, 215, Color.FromArgb(255, 200, 130), a, 0, Head, FontStyle.Bold, 5, Ink, 3);
                    // survival counter
                    double ca = Lin(lt, c.L(1) + 0.3, c.L(1) + 0.9);
                    if (ca > 0)
                    {
                        double mins = Mix(32, 127, EInOut(Lin(lt, c.L(1) + 1.4, c.E(1) - 0.2)));
                        Txt(g, "DESIGNED FOR", 28, W * 0.82, 130, Color.White, ca, 0, Head, FontStyle.Bold, 5, Ink, 4);
                        Txt(g, "32 MIN", 60, W * 0.82, 185, Color.White, ca, 0, Head, FontStyle.Bold, 8, Ink, 3);
                        Txt(g, "SURVIVED", 28, W * 0.82, 270, yel, ca, 0, Head, FontStyle.Bold, 5, Ink, 4);
                        Txt(g, mins.ToString("0") + " MIN", 90, W * 0.82, 345, yel, ca, 0, Head, FontStyle.Bold, 9, Ink, 3);
                    }
                }
                g.Restore(nc);
                return true;
            }
            case "v5_end":
            {
                double up = EInOut(Lin(lt, 0, 4));
                VenusSky(g, t, new VView { h = 0, sink = 0.02, wind = 0.12 });
                Ridge(g, H * 0.57 + 130 * up, 120, 1, 5, 40, Color.FromArgb(70, 30, 12), 1, 0);
                VenusGround(g, t, H * 0.55 + 130 * up, 1.1, 0.9);
                Venera(g, W * 0.5, Mix(H * 0.62, H * 0.83, up), Mix(1.55, 0.55, up), 0.75, 1);
                double ea = Lin(lt, c.E(0) - 0.2, c.E(0) + 0.5);
                var nc = NoCam(g);
                using (var br = new SolidBrush(Color.FromArgb(B(120 * ea), 0, 0, 0))) g.FillRectangle(br, 0, 0, W, H);
                Txt(g, "WHAT SHOULD WE FALL INTO NEXT?", 60, W / 2.0, H * 0.16, Color.White, ea, 0, Head, FontStyle.Bold, 6, Ink, 4);
                Txt(g, "TELL ME IN THE COMMENTS", 30, W / 2.0, H * 0.24, yel, ea, 0, Head, FontStyle.Bold, 4, Ink, 8);
                g.Restore(nc);
                Helmet(g, 1);
                FallHud(g, 0, 1 - Lin(lt, c.E(0) - 0.2, c.E(0) + 0.5), t, 0);
                return true;
            }
        }
        return false;
    }
}
