using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

public static partial class Ab
{
    static bool ParasiteScene(Graphics g, Ctx c, string s)
    {
        if (!(s.StartsWith("p6_") || s.StartsWith("s6_") || s.StartsWith("p7_"))) return false;
        var st0 = g.Save();
        camBase = g.Transform;
        {
            double tt = c.t, push = 1.07 + 0.035 * Math.Sin(tt * 0.13) + 0.05 * Sm(c.K);
            g.TranslateTransform(F(W / 2.0 + 8 * Math.Sin(tt * 0.31)), F(H / 2.0 + 10 * Math.Sin(tt * 0.47)));
            g.RotateTransform(F(0.6 * Math.Sin(tt * 0.23))); g.ScaleTransform(F(push), F(push)); g.TranslateTransform(-W / 2f, -H / 2f);
        }
        bool ok = TongueScene(g, c, s) || ParasiteDeepScene(g, c, s) || ParasiteInner(g, c, s);
        g.Restore(st0); camBase = null;
        return ok;
    }

    static void ReefBg(Graphics g, double t, double a)
    {
        Dive(g, t, new DView { d = 9, pitch = 0.1, sink = 0.05 });
        for (int i = 0; i < 7; i++) Blurred(g, 5, 0.75, g2 => Coral(g2, 120 + i * 300, H + 20, 260 + 60 * (i % 3), Color.FromArgb(30, 70, 96), 40 + i, t, 1));
        Coral(g, W * 0.07, H + 10, 430, Color.FromArgb(214, 96, 96), 2, t, 1);
        Coral(g, W * 0.22, H + 40, 300, Color.FromArgb(232, 160, 70), 5, t, 1);
        Coral(g, W * 0.83, H + 20, 380, Color.FromArgb(170, 96, 176), 9, t, 1);
        Coral(g, W * 0.95, H + 30, 460, Color.FromArgb(226, 110, 120), 11, t, 1);
        FishSchool(g, t, (W * 1.3 - t * 40) % (W * 1.6), H * 0.24, 300, 22, 44, -1, Color.FromArgb(40, 80, 110), 0.75, 6);
    }
    // salt marsh seen at the waterline: sky and reeds above wy, murky green water below
    static void MarshBg(Graphics g, double t, double wy)
    {
        using (var br = new LinearGradientBrush(new RectangleF(-200, -201, W + 400, F(wy + 202)), Color.FromArgb(92, 104, 128), Color.FromArgb(214, 184, 146), 90f)) g.FillRectangle(br, -200, -200, W + 400, F(wy + 200));
        using (var br = new LinearGradientBrush(new RectangleF(-200, F(wy - 1), W + 400, F(H - wy + 260)), Color.FromArgb(86, 126, 100), Color.FromArgb(10, 28, 26), 90f)) g.FillRectangle(br, -200, F(wy), W + 400, F(H - wy + 250));
        var r = new Random(19);
        for (int i = 0; i < 70; i++)
        {
            double x = r.NextDouble() * W, h = 70 + 230 * r.NextDouble(), sw = 14 * Math.Sin(t * 0.9 + i);
            using (var pen = new Pen(Color.FromArgb(220, 62, 74, 40), F(3 + 5 * r.NextDouble()))) g.DrawBezier(pen, F(x), F(wy), F(x), F(wy - h * 0.4), F(x + sw), F(wy - h * 0.7), F(x + sw * 2.4), F(wy - h));
        }
        for (int i = 0; i < 90; i++) { double x = (r.NextDouble() * W + t * 9) % W, y = wy + r.NextDouble() * (H - wy); Disc(g, x, y, 1 + 3 * r.NextDouble(), Color.FromArgb(196, 214, 170), 0.35); }
        for (int i = 0; i < 18; i++) Coral(g, r.NextDouble() * W, H + 30, 120 + 100 * r.NextDouble(), Color.FromArgb(24, 52, 36), 100 + i, t, 0.8);
        var line = new PointF[100]; for (int i = 0; i < 100; i++) line[i] = P(-100 + i * 22, wy + 6 * Math.Sin(i * 0.7 + t * 2) + 3 * Math.Sin(i * 1.9 - t * 3));
        using (var pen = new Pen(Color.FromArgb(200, 224, 240, 220), 5)) g.DrawLines(pen, line);
    }
    static void SandBg(Graphics g, double t)
    {
        Dive(g, t, new DView { d = 14, pitch = -0.1, sink = 0.02, rays = 1 });
        using (var br = new LinearGradientBrush(new RectangleF(-200, F(H * 0.6 - 1), W + 400, F(H * 0.4 + 260)), Color.FromArgb(150, 140, 106), Color.FromArgb(70, 60, 44), 90f)) g.FillRectangle(br, -200, F(H * 0.6), W + 400, F(H * 0.4 + 250));
        var r = new Random(23);
        for (int i = 0; i < 500; i++) { double x = r.NextDouble() * (W + 200) - 100, z = r.NextDouble(), y = H * 0.61 + z * z * H * 0.44; Disc(g, x, y, 1 + 7 * z * r.NextDouble(), r.NextDouble() < 0.5 ? Color.FromArgb(196, 184, 146) : Color.FromArgb(76, 66, 48), 0.55); }
        for (int i = 0; i < 5; i++) Rock(g, 100 + i * 440 + 90 * r.NextDouble(), H * (0.66 + 0.06 * (i % 3)), 50 + 50 * r.NextDouble(), 0.7, Color.FromArgb(16, 60, 70), 1, 200 + i);
        using (var br = new SolidBrush(Color.FromArgb(115, 2, 14, 24))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        SoftEllipse(g, W * 0.5, H * 0.6, 760, 480, Color.FromArgb(120, 190, 180), 0.22);
        for (int i = 0; i < 6; i++) Blurred(g, 6, 0.9, g2 => Coral(g2, i % 2 == 0 ? 60 + i * 50 : W - 60 - i * 40, H + 30, 360 + 40 * i, Color.FromArgb(3, 18, 24), 300 + i, t, 1));
    }
    static void DeepSalpBg(Graphics g, double t) { Dive(g, t, new DView { d = 420, pitch = 0.15, sink = 0.15, bio = 0.5 }); SoftEllipse(g, W * 0.5, -80, 900, 520, Color.FromArgb(40, 110, 170), 0.55); }

    // cercaria: a speck with a forked whip tail
    static void Larva(Graphics g, double x, double y, double s, double ang, double t, Color c, double a)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(ang)); g.ScaleTransform(F(s), F(s));
        var pts = new PointF[9]; for (int i = 0; i < 9; i++) pts[i] = P(-12 - i * 13, 14 * Math.Sin(t * 16 - i * 0.9) * i / 8.0);
        using (var pen = new Pen(A(c, a * 0.9), 6) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawCurve(pen, pts);
        using (var br = new SolidBrush(A(c, a))) g.FillEllipse(br, -16, -13, 46, 26);
        Disc(g, 14, -4, 3, Color.Black, a);
        g.Restore(st);
    }
    static void Label(Graphics g, string s, double size, double x, double y, Color c, double a)
    {
        if (a <= 0.01) return; var nc = NoCam(g); Txt(g, s, size, x, y, c, a, 0, Head, FontStyle.Bold, 7, Ink, 3); g.Restore(nc);
    }

    static bool ParasiteInner(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        Color yel = Color.FromArgb(255, 215, 40), red = Color.FromArgb(255, 82, 60);
        switch (s)
        {
            case "s6_dive": ShortParasite(g, c); return true;
            case "s6_sleep": ShortSleep(g, c); return true;
            case "p6_open":
            {
                double tc = c.Cue("creak", c.L(2) + 1.5), tb = c.Cue("boom", c.Dur - 1);
                using (var br = new SolidBrush(Color.FromArgb(2, 4, 6))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double z = Mix(0.82, 1.14, EInOut(C01(lt / c.Dur))), reveal = Lin(lt, 0.3, c.L(1) + 1.2);
                Mouth(g, t, W / 2.0, H * 0.54, z, -1, 0, reveal);
                // far down the throat, a promise: one small cold light
                double lure = Lin(lt, c.L(4) + 1.0, tb + 0.3);
                if (lure > 0) { Glow(g, W / 2.0 + 14 * Math.Sin(t * 1.2), H * 0.37, 70 * lure, Color.FromArgb(140, 220, 255), lure); Disc(g, W / 2.0 + 14 * Math.Sin(t * 1.2), H * 0.37, 7 * lure, Color.White, lure); }
                Louse(g, W / 2.0, H * 0.54 + 150 * z, z * 1.12, 0, t, Lin(lt, c.L(1) + 0.2, c.L(1) + 1.8), Lin(lt, tc - 0.3, tc + 0.2));
                Creep(g, Mix(1, 0.75, reveal));
                return true;
            }
            case "p6_reef":
            {
                ReefBg(g, t, 1);
                Snapper(g, Mix(W * 0.24, W * 0.54, EOut(C01(lt / c.Dur))), H * 0.52 + 20 * Math.Sin(t * 1.4), 640, 1, t, 1);
                Label(g, "YOU", 40, Mix(W * 0.24, W * 0.54, EOut(C01(lt / c.Dur))), H * 0.52 - 240, yel, Fade(lt, 1.0, c.Dur, 0.4, 0.5));
                return true;
            }
            case "p6_gill":
            {
                double ts1 = c.Cue("skitter", 2), ts2 = c.Cue("skitter", c.Dur - 4, 1);
                ReefBg(g, t, 1);
                Blurred(g, 2, 1, g2 => { });
                using (var br = new SolidBrush(Color.FromArgb(110, 2, 14, 24))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double gx = W * 0.5, gy = H * 0.55;      // the gill slit of a very close snapper
                double open = Math.Max(0, Math.Sin(t * 2.4)) * 0.6 + Lin(lt, ts2 - 0.3, ts2 + 0.2) * (1 - Lin(lt, ts2 + 2.2, ts2 + 3.0));
                double len = 2500, sx = gx - 0.215 * len, sy = gy;
                Snapper(g, sx, sy, len, 1, t * 0.25, 1, C01(open));
                // the louse: swims in, lands, then squeezes under the gill cover
                double land = EOut(Lin(lt, 0.4, ts1 + 0.2)), squeeze = EInOut(Lin(lt, ts2, ts2 + 2.8));
                double lx = Mix(-200, gx - 300, land) + 360 * squeeze, ly = Mix(H * 0.1, gy - 40, land) + 40 * squeeze + 8 * Math.Sin(t * 9) * (1 - squeeze);
                Louse(g, lx, ly, Mix(0.8, 0.45, squeeze), Mix(120, 90, land), t * (1 + squeeze), 1 - Lin(squeeze, 0.65, 1));
                Creep(g, 0.55);
                Label(g, "YOUR GILLS", 38, gx + 190, gy + 260, yel, Fade(lt, ts1, ts2 + 0.5, 0.3, 0.4));
                return true;
            }
            case "p6_clamp":
            {
                double tq = c.Cue("squelch", c.E(0) - 1), th = c.Cue("hit", c.Dur - 1.2);
                using (var br = new SolidBrush(Color.FromArgb(3, 8, 12))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double drain = Lin(lt, c.L(1), th - 0.2), fall = EIn(Lin(lt, th, th + 1.4));
                Mouth(g, t, W / 2.0, H * 0.52, 1.08, 1 - drain, fall, 1);
                double come = EOut(Lin(lt, 0.3, tq + 0.2));
                double ly = Mix(H * 0.4, H * 0.52 + 262, come), ls = Mix(0.2, 0.52, come);
                Louse(g, W / 2.0, ly, ls, 180, t, Lin(lt, 0.3, 1.2));
                Creep(g, 0.8);
                Label(g, "IT CUTS OFF THE BLOOD", 54, W / 2.0, H * 0.9, red, Fade(lt, c.L(1) + 0.2, th, 0.4, 0.3));
                return true;
            }
            case "p6_replace":
            {
                double tq = c.Cue("squelch", c.L(0) + 4), tm = c.Cue("skitter", c.Dur - 1.5);
                using (var br = new SolidBrush(Color.FromArgb(3, 8, 12))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Mouth(g, t, W / 2.0, H * 0.52, 1.08, -1, 0, 1);
                double settle = EOut(Lin(lt, 0.3, tq + 0.3));
                Louse(g, W / 2.0, Mix(H * 0.52 + 262, H * 0.52 + 150, settle), Mix(0.55, 1.2, settle), Mix(180, 0, settle), t, 1, Lin(lt, tq + 0.5, tq + 1));
                // food drifts in and the "tongue" holds it
                double food = Lin(lt, c.L(1) + 1.0, c.L(1) + 3.0);
                if (food > 0) { double fx = Mix(W * 0.05, W / 2.0, EOut(food)), fy = Mix(H * 0.2, H * 0.49, EOut(food)); SoftEllipse(g, fx, fy, 80, 66, Color.FromArgb(255, 150, 90), 0.8); Blob(g, new[] { P(fx - 40, fy), P(fx - 6, fy - 30), P(fx + 38, fy - 6), P(fx + 14, fy + 28) }, Color.FromArgb(255, 176, 120), Color.FromArgb(170, 80, 60), 1); }
                // the mate, waiting on the gills
                double ma = Lin(lt, tm - 0.9, tm - 0.4);
                if (ma > 0)
                {
                    var nc = NoCam(g); double mx = W * 0.83, my = H * 0.4;
                    Disc(g, mx, my, 190, Color.FromArgb(10, 16, 22), ma); Ring(g, mx, my, 190, red, 6, ma);
                    for (int k = -3; k <= 3; k++) using (var pen = new Pen(Color.FromArgb(B(200 * ma), 186, 60, 70), 16)) g.DrawBezier(pen, F(mx - 160), F(my + k * 40), F(mx - 40), F(my + k * 40 - 40), F(mx + 60), F(my + k * 40 + 40), F(mx + 160), F(my + k * 40));
                    Louse(g, mx, my + 20, 0.5, 24, t * 0.7, ma);
                    g.Restore(nc);
                    Label(g, "ITS MATE, ON YOUR GILLS", 32, mx, my + 236, yel, ma);
                }
                Creep(g, 0.75);
                return true;
            }
            case "p6_marsh":
            {
                MarshBg(g, t, H * 0.38);
                double tc = c.Cue("creak", c.Dur - 1.5);
                Heron(g, W * 0.7, H * 0.31, 0.6, 0, W * 0.6, H * 0.5, 1);
                Killifish(g, Mix(W * 0.15, W * 0.4, C01(lt / c.Dur)), H * 0.68 + 18 * Math.Sin(t * 2), 340, 1, 0, t, 0, 1);
                for (int i = 0; i < 5; i++) Killifish(g, (W * 0.1 + i * 360 + t * 36) % (W + 300) - 100, H * (0.55 + 0.08 * (i % 4)), 130, 1, 0, t + i, 0, 0.7);
                Label(g, "YOU", 40, Mix(W * 0.15, W * 0.4, C01(lt / c.Dur)), H * 0.68 - 110, yel, Fade(lt, 1.2, c.Dur, 0.4, 0.5));
                return true;
            }
            case "p6_enter":
            {
                double tsh = c.Cue("shimmer", c.Dur - 1);
                MarshBg(g, t, -140);
                Killifish(g, W * 0.5, H * 0.62 + 10 * Math.Sin(t * 1.4), 1500, 1, 0, t * 0.3, 0, 1);
                double sw = EInOut(Lin(lt, 0.3, tsh - 0.8)), bore = Lin(lt, tsh - 0.8, tsh + 0.8);
                double lx = Mix(W * 0.02, W * 0.4, sw), ly = Mix(H * 0.16, H * 0.5, sw) + 30 * Math.Sin(t * 5) * (1 - sw);
                if (bore < 1) Larva(g, lx + 40 * bore, ly + 30 * bore, 1.5 * (1 - 0.7 * bore), Math.Atan2(H * 0.34, W * 0.38) * 180 / Math.PI + 6 * Math.Sin(t * 20), t, Color.FromArgb(244, 238, 214), 1 - bore);
                if (bore > 0) for (int k = 0; k < 3; k++) { double u = (lt * 1.6 + k / 3.0) % 1.0; Ring(g, W * 0.42, H * 0.515, 10 + 90 * u, yel, 4, (1 - u) * bore * (1 - Lin(lt, tsh + 1.2, tsh + 2))); }
                Creep(g, 0.5);
                return true;
            }
            case "p6_brain":
            {
                double th = c.Cue("hit", c.E(0) - 1);
                using (var br = new SolidBrush(Color.FromArgb(3, 12, 20))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                // x-ray head
                var head = new[] { P(200, 560), P(520, 280), P(1000, 200), P(1420, 330), P(1700, 560), P(1380, 780), P(900, 880), P(500, 780) };
                SoftEllipse(g, 960, 540, 900, 560, Color.FromArgb(50, 140, 190), 0.35);
                using (var path = new GraphicsPath()) { path.AddClosedCurve(head, 0.5f); using (var br = new SolidBrush(Color.FromArgb(40, 150, 220, 255))) g.FillPath(br, path); using (var pen = new Pen(Color.FromArgb(180, 170, 230, 255), 5)) g.DrawPath(pen, path); }
                Ring(g, 1420, 470, 100, Color.FromArgb(180, 230, 255), 5, 0.8); Disc(g, 1420, 470, 46, Color.FromArgb(180, 230, 255), 0.25);
                double pulse = 1 + 0.03 * Math.Sin(t * 3);
                var brain = new[] { P(600, 520), P(700, 380), P(860, 410), P(960, 340), P(1110, 400), P(1230, 500), P(1130, 620), P(940, 640), P(760, 610) };
                SoftEllipse(g, 920, 500, 460 * pulse, 260 * pulse, Color.FromArgb(255, 110, 130), 0.5);
                Blob(g, brain, Color.FromArgb(240, 150, 166), Color.FromArgb(150, 70, 100), 0.92, 0.55f, Color.FromArgb(255, 200, 210), 4);
                for (int k = 0; k < 9; k++) using (var pen = new Pen(Color.FromArgb(120, 120, 40, 70), 7)) g.DrawArc(pen, 650 + k * 56, 420 + 30 * (k % 3), 110, 110, 200 + k * 30, 150);
                Seg(g, 640, 540, 300, 590, Color.FromArgb(220, 140, 160), 36, 0.8);
                var r = new Random(31);
                double more = Lin(lt, th + 0.6, c.Dur - 0.5);
                for (int i = 0; i < 220; i++)
                {
                    double tx = 660 + 520 * r.NextDouble(), ty = 390 + 240 * r.NextDouble(), start = i == 0 ? 0.2 : i < 8 ? th + i * 0.12 : th + 0.8 + (c.Dur - th - 1.4) * i / 220.0;
                    double u = EOut(Lin(lt, start, start + (i == 0 ? th - 0.4 : 1.1)));
                    if (u <= 0) continue;
                    double px = Mix(220, tx, u), py = Mix(600 + 60 * Math.Sin(i), ty, u);
                    if (u < 0.98) Larva(g, px, py, i == 0 ? 1.1 : 0.35, 0, t + i, Color.FromArgb(255, 240, 200), 1);
                    else { Disc(g, tx, ty, i == 0 ? 16 : 7, Color.FromArgb(255, 236, 170), 1); Disc(g, tx, ty, i == 0 ? 7 : 3, Color.FromArgb(150, 100, 40), 1); }
                }
                Label(g, "YOUR BRAIN", 40, 920, 760, Color.White, Fade(lt, th - 0.4, c.Dur + 1, 0.3, 0.3));
                Label(g, "HUNDREDS OF THEM", 62, W / 2.0, H * 0.9, red, Lin(more, 0.35, 0.55));
                return true;
            }
            case "p6_flash":
            {
                double td = c.Cue("drop", c.E(0) - 1);
                MarshBg(g, t, H * 0.34);
                int step = (int)(lt / 0.55);
                var r = new Random(60 + step);
                double jx = (r.NextDouble() - 0.5) * 520, jy = (r.NextDouble() - 0.5) * 220, k = EOut(C01((lt % 0.55) / 0.22));
                var r0 = new Random(60 + Math.Max(0, step - 1)); double px = (r0.NextDouble() - 0.5) * 520, py = (r0.NextDouble() - 0.5) * 220;
                double fx = W * 0.46 + Mix(px, jx, k), fy = H * 0.52 + Mix(py, jy, k);
                double flash = step % 2 == 1 ? Math.Sin(Math.PI * C01((lt % 0.55) / 0.55)) : 0;
                Killifish(g, fx, fy, 420, r.NextDouble() < 0.5 ? 1 : -1, (r.NextDouble() - 0.5) * 60 + 160 * flash * (step % 4 == 1 ? 1 : 0), t, flash, 1);
                for (int i = 0; i < 4; i++) Killifish(g, (W * 0.2 + i * 440 + t * 30) % (W + 300) - 100, H * (0.78 + 0.05 * (i % 3)), 130, 1, 0, t + i, 0, 0.6);
                double look = Lin(lt, c.L(1) - 0.4, c.L(1) + 1.2);
                Heron(g, W * 0.74, H * 0.29, 0.6, 0.28 * look, fx, fy, 1);
                if (look > 0) { var nc = NoCam(g); Line(g, W * 0.74 + 150, H * 0.13, fx, fy - 60, red, 4, 0.6 * look, DashStyle.Dash); g.Restore(nc); }
                return true;
            }
            case "p6_strike":
            {
                double tb = c.Cue("boom", 0.8);
                MarshBg(g, t, H * 0.34);
                double st = EIn(Lin(lt, tb - 0.22, tb)), back = EOut(Lin(lt, tb + 0.25, tb + 1.4));
                double fx = W * 0.5, fy = H * 0.56;
                if (lt < tb) Killifish(g, fx + 10 * Math.Sin(t * 30), fy, 420, 1, 0, t * 2, Math.Abs(Math.Sin(t * 9)), 1);
                double sk = st * (1 - back);
                double shade = Lin(lt, c.L(1) - 0.2, c.L(1) + 1.4) * (1 - Lin(lt, tb + 0.1, tb + 0.6));
                SoftEllipse(g, Mix(W * 1.1, fx + 80, shade), H * 0.55, 760, 420, Color.Black, 0.75 * shade);
                Heron(g, W * 0.7, H * 0.31, 0.72, sk, fx + 130, fy - 90, 1);
                if (back > 0.05) Killifish(g, Mix(fx, W * 0.7 + 400, back), Mix(fy, H * 0.02, back), 260, 1, 25, t * 3, 0.5, 1 - Lin(back, 0.85, 1));
                double e = lt - tb;
                if (e > 0 && e < 1.4)
                {
                    var r = new Random(9);
                    for (int i = 0; i < 90; i++) { double an = -Math.PI * r.NextDouble(), sp = 300 + 700 * r.NextDouble(); double x = fx + Math.Cos(an) * sp * e * 0.8, y = H * 0.34 + Math.Sin(an) * sp * e + 900 * e * e; Disc(g, x, y, 3 + 9 * r.NextDouble(), Color.FromArgb(220, 240, 230), 1 - e / 1.4); }
                }
                if (e > 0 && e < 0.18) using (var br = new SolidBrush(Color.FromArgb(B(230 * (1 - e / 0.18)), 255, 255, 255))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Creep(g, 0.6 * Lin(lt, tb, tb + 0.5));
                return true;
            }
            case "p6_cycle":
            {
                double ts = c.Cue("sonar", c.Dur - 1);
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H + 1), Color.FromArgb(18, 40, 42), Color.FromArgb(4, 10, 14), 90f)) g.FillRectangle(br, -100, -100, W + 200, H + 200);
                double cx = W / 2.0, cy = H * 0.53, rx = 560, ry = 275;
                double[] ang = { -90, 0, 90, 180 };
                double[] show = { 0.3, c.L(0) + 2.8, c.L(1) + 0.4, c.L(1) + 3.2 };
                for (int i = 0; i < 4; i++)
                {
                    double a0 = Lin(lt, show[(i + 1) % 4 == 0 ? 3 : (i + 1) % 4] - 0.4, show[(i + 1) % 4 == 0 ? 3 : (i + 1) % 4] + 0.6);
                    if (i == 3) a0 = Lin(lt, ts - 0.5, ts + 0.5);
                    double from = ang[i] + 24, to = ang[i] + 66, tip = Mix(from, to, a0);
                    if (a0 > 0) using (var pen = new Pen(A(red, 0.9), 12) { StartCap = LineCap.Round, CustomEndCap = new AdjustableArrowCap(4, 4) }) g.DrawArc(pen, F(cx - rx), F(cy - ry), F(2 * rx), F(2 * ry), F(from), F(Math.Max(2, tip - from)));
                }
                string[] names = { "1. BIRD: IT GROWS UP", "2. DROPPINGS: ITS EGGS", "3. SNAIL: IT MULTIPLIES", "4. FISH: IT WAITS" };
                for (int i = 0; i < 4; i++)
                {
                    double a = Lin(lt, show[i], show[i] + 0.5), an = ang[i] * Math.PI / 180, x = cx + rx * Math.Cos(an), y = cy + ry * Math.Sin(an);
                    if (a <= 0) continue;
                    Disc(g, x, y, 135, Color.FromArgb(8, 18, 22), a); Ring(g, x, y, 135, Color.FromArgb(180, 220, 210), 4, a * 0.7);
                    if (i == 0) Heron(g, x - 20, y + 40, 0.24, 0, x, y, a, false);
                    else if (i == 1) { var r = new Random(4); for (int k = 0; k < 14; k++) { double yy = (lt * 90 + k * 37) % 150 - 80; Disc(g, x - 60 + 120 * r.NextDouble(), y + yy, 9, Color.FromArgb(232, 230, 214), a); Disc(g, x - 60 + 120 * r.NextDouble(), y + yy, 4, Color.FromArgb(170, 150, 80), a); } }
                    else if (i == 2) Snail(g, x - 6, y, 1.05, a);
                    else Killifish(g, x, y, 220, 1, 0, t, 0, a);
                    Txt(g, names[i], 34, x, y + (i == 0 ? -170 : 172), Color.White, a, 0, Head, FontStyle.Bold, 6, Ink, 2);
                }
                return true;
            }
            case "p6_crab":
            {
                SandBg(g, t);
                double x = Mix(W * 0.2, W * 0.5, EInOut(C01(lt / c.Dur)));
                Crab(g, x, H * 0.66, 0.95, t, 1, 0, 0, 0, 1);
                Label(g, "YOU", 40, x, H * 0.34, yel, Fade(lt, 1.2, c.Dur, 0.4, 0.5));
                return true;
            }
            case "p6_land":
            {
                double tsk = c.Cue("skitter", c.Dur - 2);
                SandBg(g, t);
                Crab(g, W * 0.4, H * 0.64, 1.15, t * 0.4, 0.15, 0, 0, 0, 1);
                double land = EOut(Lin(lt, 0.3, 3.2)), crawl = EInOut(Lin(lt, 3.4, tsk - 0.2));
                double px = Mix(Mix(W * 0.9, W * 0.5, land), W * 0.43, crawl), py = Mix(Mix(H * 0.05, H * 0.55, land), H * 0.66, crawl);
                double gone = Lin(lt, c.L(1) + 0.4, c.L(1) + 1.4);
                if (gone < 1) { Disc(g, px, py, 6 * (1 - gone), Color.FromArgb(255, 240, 190), 1); Glow(g, px, py, 30, yel, 0.5 * (1 - gone)); }
                // magnifier
                var nc = NoCam(g); double ma = Lin(lt, 1.2, 1.8), mx = W * 0.8, my = H * 0.46;
                Line(g, px + 14, py - 8, mx - 230, my, yel, 4, ma * 0.8);
                Disc(g, mx, my, 240, Color.FromArgb(36, 44, 26), ma); Ring(g, mx, my, 240, yel, 8, ma);
                using (var br = new SolidBrush(Color.FromArgb(B(255 * ma), 108, 122, 70))) g.FillPie(br, F(mx - 240), F(my - 240), 480, 480, 25, 130);
                using (var pen = new Pen(Color.FromArgb(B(255 * ma), 168, 180, 120), 20) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, F(mx), F(my + 110), F(mx - 6), F(my + 20), F(mx + 20), F(my - 60), F(mx + 6 + 8 * Math.Sin(t * 3)), F(my - 150));
                Disc(g, mx, my + 112, 24, Color.FromArgb(30, 34, 18), ma);
                double u = EInOut(Lin(lt, 2.0, c.L(1))), dive = Lin(lt, c.L(1), c.L(1) + 1.3);
                double lx = Mix(mx - 170, mx - 6, u), ly = Mix(my - 90, my + 78, u) + 34 * dive;
                if (dive < 1) { double ss = 1 - 0.85 * dive; Blob(g, new[] { P(lx - 36 * ss, ly), P(lx - 8, ly - 24 * ss), P(lx + 34 * ss, ly - 8), P(lx + 20 * ss, ly + 20 * ss) }, Color.FromArgb(255, 236, 190), Color.FromArgb(190, 150, 90), ma * (1 - dive)); for (int k = 0; k < 4; k++) Seg(g, lx - 20 + k * 14, ly + 14 * ss, lx - 30 + k * 18, ly + 42 * ss + 8 * Math.Sin(t * 14 + k), Color.FromArgb(240, 214, 160), 5 * ss, ma * (1 - dive)); }
                g.Restore(nc);
                Label(g, "ONE HAIR. ONE WAY IN.", 40, mx, my + 300, Color.White, Fade(lt, tsk - 1.5, c.Dur + 1, 0.4, 0.3));
                return true;
            }
            case "p6_roots":
            {
                double tq = c.Cue("squelch", 3), tsl = c.Cue("slam", c.Dur - 1.5);
                using (var br = new SolidBrush(Color.FromArgb(3, 10, 14))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                SoftEllipse(g, W * 0.5, H * 0.55, 1100, 700, Color.FromArgb(40, 120, 100), 0.35);
                double ghost = Lin(lt, 0.2, 1.4);
                Crab(g, W * 0.5, H * 0.56, 1.5, t * 0.3, 0.1, ghost, 0, 0, 1);
                Roots(g, W * 0.5, H * 0.56, 1.5, EInOut(Lin(lt, 0.8, c.L(1) + 1)), t, 1);
                Creep(g, 0.6);
                return true;
            }
            case "p6_sac":
            {
                double td = c.Cue("drop", c.E(0) - 1), th = c.Cue("hit", c.Dur - 1);
                SandBg(g, t);
                double grow = EOut(Lin(lt, 1.0, td));
                Crab(g, W * 0.5, H * 0.52, 1.5, t * 0.4, 0.1, 0, grow, 0, 1);
                var nc = NoCam(g); double a = Lin(lt, td - 0.6, td);
                Ring(g, W * 0.5, H * 0.52 + 300, 290, yel, 6, a * (0.5 + 0.5 * Math.Sin(t * 5)));
                g.Restore(nc);
                Label(g, "WHERE HER EGGS SHOULD BE", 44, W / 2.0, H * 0.93, yel, a * (1 - Lin(lt, th - 0.5, th)));
                Label(g, "NO MORE YOUNG OF YOUR OWN", 52, W / 2.0, H * 0.93, red, Lin(lt, th - 0.3, th));
                Creep(g, 0.5);
                return true;
            }
            case "p6_care":
            {
                double tsl = c.Cue("slam", c.E(0) - 1);
                SandBg(g, t);
                using (var br = new SolidBrush(Color.FromArgb(70, 2, 12, 18))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Crab(g, W * 0.5, H * 0.52, 1.5, t, 0.05, 0, 1, EInOut(Lin(lt, c.L(1) - 0.5, c.L(1) + 1.0)), 1);
                SoftEllipse(g, W * 0.5, H * 0.52 + 267, 330, 220, Color.FromArgb(255, 200, 90), 0.35 + 0.15 * Math.Sin(t * 3));
                Label(g, "YOU GUARD IT", 60, W / 2.0, H * 0.93, red, Lin(lt, c.L(1) + 1.2, c.L(1) + 1.6));
                Creep(g, 0.7);
                return true;
            }
            case "p6_release":
            {
                double ts = c.Cue("sonar", c.Dur - 1.2);
                SandBg(g, t);
                Rock(g, W * 0.42, H * 0.98, 420, 0.75, Color.FromArgb(16, 60, 70), 1, 77);
                Rock(g, W * 0.4, H * 0.86, 270, 0.7, Color.FromArgb(16, 60, 70), 1, 78);
                Rock(g, W * 0.43, H * 0.76, 190, 0.65, Color.FromArgb(16, 60, 70), 1, 79);
                double up = EInOut(Lin(lt, 0, 3));
                double cx = W * 0.42, cy = Mix(H * 0.72, H * 0.5, up);
                Crab(g, cx, cy, 0.85, t, 1 - up, 0, 1, 0, 1, EInOut(Lin(lt, 2.6, 3.8)));
                double rel = Lin(lt, 3.2, ts + 0.5);
                var r = new Random(44);
                for (int i = 0; i < 700 * rel; i++)
                {
                    double born = 3.2 + (c.Dur - 3.2) * i / 760.0, age = lt - born; if (age < 0) continue;
                    double an = -0.5 + (r.NextDouble() - 0.5) * 1.3, sp = 90 + 220 * r.NextDouble();
                    double x = cx + Math.Cos(an) * sp * age + 24 * Math.Sin(t * 3 + i), y = cy + 170 + Math.Sin(an) * sp * age * 0.7 - 46 * age * age * 0.5;
                    Disc(g, x, y, 2.5 + 3 * r.NextDouble(), Color.FromArgb(255, 232, 160), 0.85);
                }
                Label(g, "THOUSANDS MORE", 60, W / 2.0, H * 0.93, red, Lin(lt, ts - 0.5, ts));
                Creep(g, 0.5);
                return true;
            }
            case "p6_deep":
            {
                DeepSalpBg(g, t);
                double x = Mix(W * 0.3, W * 0.54, C01(lt / c.Dur)), y = H * 0.5 + 26 * Math.Sin(t * 0.9);
                Blurred(g, 5, 0.6, g2 => { Salp(g2, W * 0.14, H * 0.26, 260, 150, 8, t + 3, 0, 1); Salp(g2, W * 0.85, H * 0.74, 300, 170, -12, t + 5, 0, 1); });
                Salp(g, x, y, 660, 380, -4 + 3 * Math.Sin(t * 0.5), t, 0, EOut(Lin(lt, 0, 1.5)));
                Label(g, "YOU", 40, x, y - 250, yel, Fade(lt, c.Dur - 4, c.Dur, 0.4, 0.5));
                return true;
            }
            case "p6_approach":
            {
                double tc = c.Cue("creak", c.Dur - 1);
                DeepSalpBg(g, t);
                double up = EInOut(C01(lt / c.Dur));
                Salp(g, W * 0.52, H * 0.34, 660, 380, -4, t, 0, 1);
                using (var br = new SolidBrush(Color.FromArgb(B(120 * Lin(lt, 0, 2)), 0, 2, 8))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double x = W * 0.5, y = Mix(H * 1.35, H * 0.78, up);
                Phronima(g, x, y, Mix(1.0, 1.35, up), -62, t, Lin(lt, 0.2, 1.5), Lin(lt, 0.5, 2.5));
                Creep(g, 0.7);
                return true;
            }
            case "p6_hollow":
            {
                double tq = c.Cue("squelch", c.Dur - 1.5);
                DeepSalpBg(g, t);
                double enter = EInOut(Lin(lt, 0.1, 2.0)), eaten = Lin(lt, 2.0, c.Dur - 0.3);
                double x = W * 0.5, y = H * 0.54;
                Phronima(g, Mix(x - 760, x - 60 + 60 * eaten * Math.Sin(t * 3), enter), Mix(y + 220, y + 20 * Math.Sin(t * 5), enter), 0.72, Mix(-30, 6 * Math.Sin(t * 4), enter), t * 1.6, 1);
                Salp(g, x, y, 940, 540, -3, t * 2, eaten, 1);
                var r = new Random(7);
                for (int i = 0; i < 70; i++) { double u = (lt * 0.5 + r.NextDouble()) % 1.0; if (eaten <= 0) break; Disc(g, x - 170 + (r.NextDouble() - 0.5) * 320 - u * 240, y + 70 + (r.NextDouble() - 0.5) * 200 + u * 90, 3 + 6 * r.NextDouble(), Color.FromArgb(255, 160, 90), (1 - u) * 0.8 * (1 - Lin(eaten, 0.85, 1))); }
                Creep(g, 0.6);
                return true;
            }
            case "p6_home":
            {
                double tp = c.Cue("pop", c.Dur - 1);
                DeepSalpBg(g, t * 2.5);
                for (int i = 0; i < 36; i++) { var r = new Random(80 + i); double x2 = (r.NextDouble() * (W + 400) - t * (200 + 200 * r.NextDouble())) % (W + 400); if (x2 < 0) x2 += W + 400; x2 -= 200; double y2 = r.NextDouble() * H; Line(g, x2, y2, x2 + 60, y2, Color.FromArgb(150, 200, 230), 2, 0.35); }
                double x = Mix(W * 0.36, W * 0.58, C01(lt / c.Dur)), y = H * 0.54 + 24 * Math.Sin(t * 2.2);
                Phronima(g, x - 70 + 14 * Math.Sin(t * 4.4), y + 6, 0.8, 4 * Math.Sin(t * 4), t * 1.4, 1);
                Salp(g, x, y, 860, 480, 2 * Math.Sin(t * 2.2), t, 1, 1);
                Creep(g, 0.55);
                return true;
            }
            case "p6_nursery":
            {
                double tsl = c.Cue("slam", c.E(0) - 1);
                DeepSalpBg(g, t);
                double x = W * 0.5, y = H * 0.54;
                Phronima(g, x - 40, y + 30 * Math.Sin(t * 1.5), 1.0, 3 * Math.Sin(t * 2), t * 0.8, 1);
                Salp(g, x, y, 1500, 860, -2, t, 1, 1);
                var r = new Random(52);
                for (int i = 0; i < 70; i++)
                {
                    double an = r.NextDouble() * 6.283, born = 0.4 + 3.5 * r.NextDouble(), a = Lin(lt, born, born + 0.6);
                    double px = x + Math.Cos(an) * 640 * (0.94 + 0.06 * r.NextDouble()), py = y + Math.Sin(an) * 350 * (0.9 + 0.1 * r.NextDouble());
                    if (a > 0) Phronima(g, px, py + 4 * Math.Sin(t * 5 + i), 0.12 + 0.04 * r.NextDouble(), an * 180 / Math.PI + 180 + 12 * Math.Sin(t * 3 + i), t + i, a, 0);
                }
                double down = Lin(lt, c.L(1) + 0.3, c.Dur);
                using (var br = new SolidBrush(Color.FromArgb(B(150 * down), 0, 1, 6))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Creep(g, 0.55);
                return true;
            }
        }
        return false;
    }
}
