using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 6, the last two descents: the Greenland shark's eye and the anglerfish that gives itself away.
public static partial class Ab
{
    static readonly Color Black6 = Color.FromArgb(2, 4, 9);

    static void ArcticBg(Graphics g, double t)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, -200, W, H + 401), Color.FromArgb(16, 44, 62), Color.FromArgb(1, 3, 8), 90f)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        SoftEllipse(g, W * 0.42, -140, 1150, 560, Color.FromArgb(90, 160, 190), 0.45);
        var r = new Random(61);
        for (int i = 0; i < 12; i++)   // the underside of the ice, far overhead
        {
            double x = (r.NextDouble() * (W + 600) + t * 6) % (W + 600) - 300, w = 130 + 260 * r.NextDouble(), d = 40 + 90 * r.NextDouble();
            using (var br = new SolidBrush(Color.FromArgb(46, 150, 205, 225))) g.FillPolygon(br, new[] { P(x - w, -40), P(x + w, -40), P(x + w * 0.4, d * 0.7), P(x + w * 0.05, d), P(x - w * 0.5, d * 0.5) });
        }
    }

    // the copepod: a plug sunk into the eye, a pale soft body and two long egg strings. (x,y) = anchor point
    static void Copepod(Graphics g, double x, double y, double s, double hang, double t, double a)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(hang)); g.ScaleTransform(F(s), F(s));
        Color body = Color.FromArgb(240, 224, 204), shade = Color.FromArgb(176, 138, 118);
        double w1 = 16 * Math.Sin(t * 1.7), w2 = 26 * Math.Sin(t * 1.3 + 1.1), w3 = 34 * Math.Sin(t * 1.1 + 2.3);
        using (var pen = new Pen(A(shade, a), 26) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, 0, 0, F(w1), 40, F(-w1), 70, F(w2 * 0.3), 104);
        using (var pen = new Pen(A(body, a), 18) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, 0, 0, F(w1), 40, F(-w1), 70, F(w2 * 0.3), 104);
        Blob(g, new[] { P(w2 * 0.3 - 34, 112), P(w2 * 0.3, 88), P(w2 * 0.3 + 34, 112), P(w2 * 0.45 + 28, 180), P(w2 * 0.5, 204), P(w2 * 0.45 - 28, 180) }, body, shade, a, 0.6f, Color.FromArgb(140, 104, 90), 3);
        for (int k = 0; k < 4; k++) Seg(g, w2 * 0.35 - 22, 122 + k * 19, w2 * 0.35 + 24, 124 + k * 19, shade, 4, a * 0.7);
        for (int side = -1; side <= 1; side += 2)
        {
            using (var pen = new Pen(A(body, a), 12) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawBezier(pen, F(w2 * 0.5 + side * 14), 194, F(side * 46 + w2), 290, F(side * 12 + w3), 370, F(side * 38 + w3 * 1.4), 460);
            for (int k = 1; k < 14; k++)
            {
                double u = k / 14.0, v = 1 - u;
                double qx = v * v * v * (w2 * 0.5 + side * 14) + 3 * v * v * u * (side * 46 + w2) + 3 * v * u * u * (side * 12 + w3) + u * u * u * (side * 38 + w3 * 1.4);
                double qy = v * v * v * 194 + 3 * v * v * u * 290 + 3 * v * u * u * 370 + u * u * u * 460;
                Disc(g, qx, qy, 5, shade, a * 0.8);
            }
        }
        Disc(g, 0, 0, 24, shade, a); Disc(g, 0, 0, 16, body, a); Disc(g, -5, -6, 5, Color.White, a * 0.7);
        g.Restore(st);
    }

    // extreme close-up of the shark's eye. scar 0..1 clouds the surface where the anchor sits
    static void BigEye(Graphics g, double cx, double cy, double r, double t, double scar, double a)
    {
        if (a <= 0.01) return;
        var rnd = new Random(33);
        for (int i = 0; i < (r > 200 ? 420 : 0); i++)   // rough skin around the eye (close-ups only)
        {
            double an = rnd.NextDouble() * 6.283, d = r * (1.12 + 1.9 * rnd.NextDouble());
            Disc(g, cx + Math.Cos(an) * d * 1.25, cy + Math.Sin(an) * d * 0.85, 4 + 20 * rnd.NextDouble(), rnd.NextDouble() < 0.5 ? Color.FromArgb(78, 86, 90) : Color.FromArgb(14, 18, 24), a * 0.45);
        }
        for (int k = 0; k < 4; k++)
        {
            double rr = r * (1.06 + 0.11 * k);
            using (var pen = new Pen(Color.FromArgb(B((190 - 40 * k) * a), 12, 16, 22), F(16 - 3 * k))) g.DrawEllipse(pen, F(cx - rr * 1.12), F(cy - rr * 0.98), F(rr * 2.24), F(rr * 1.96));
        }
        Disc(g, cx, cy, r, Color.FromArgb(40, 58, 66), a);
        using (var path = new GraphicsPath())
        {
            path.AddEllipse(F(cx - r * 0.96), F(cy - r * 0.96), F(r * 1.92), F(r * 1.92));
            using (var br = new PathGradientBrush(path) { CenterPoint = P(cx - r * 0.2, cy - r * 0.25), CenterColor = A(Color.FromArgb(150, 190, 190), a), SurroundColors = new[] { A(Color.FromArgb(30, 62, 74), a) } }) g.FillPath(br, path);
        }
        for (int i = 0; i < 110; i++)   // iris fibres
        {
            double an = i / 110.0 * 6.283 + rnd.NextDouble() * 0.04;
            Seg(g, cx + Math.Cos(an) * r * 0.3, cy + Math.Sin(an) * r * 0.3, cx + Math.Cos(an) * r * (0.55 + 0.2 * rnd.NextDouble()), cy + Math.Sin(an) * r * (0.55 + 0.2 * rnd.NextDouble()), Color.FromArgb(176, 208, 200), 3, a * 0.35);
        }
        double look = 0.035 * r * Math.Sin(t * 0.6);
        Disc(g, cx + look, cy, r * 0.31, Color.FromArgb(4, 8, 12), a);
        SoftEllipse(g, cx + r * 0.2, cy + r * 0.05, r * 0.75 * (0.3 + scar), r * 0.7 * (0.3 + scar), Color.FromArgb(226, 232, 226), scar * a);
        for (int i = 0; i < 9; i++)
        {
            double an = i * 0.7 + 0.3, len = r * (0.2 + 0.35 * rnd.NextDouble()) * scar;
            if (len > 4) Seg(g, cx + r * 0.2, cy + r * 0.05, cx + r * 0.2 + Math.Cos(an) * len, cy + r * 0.05 + Math.Sin(an) * len, Color.FromArgb(244, 246, 240), 3, a * 0.55);
        }
        SoftEllipse(g, cx - r * 0.38, cy - r * 0.42, r * 0.34, r * 0.24, Color.White, 0.8 * a);
        Disc(g, cx - r * 0.42, cy - r * 0.46, r * 0.05, Color.White, a);
        using (var pen = new Pen(Color.FromArgb(B(120 * a), 200, 235, 240), 4)) g.DrawArc(pen, F(cx - r * 0.94), F(cy - r * 0.94), F(r * 1.88), F(r * 1.88), 195, 80);
    }

    // the tiny male: round dark body, very large eye, small teeth, fluttering tail. (x,y) = centre, head toward dir
    static void MaleAngler(Graphics g, double x, double y, double len, int dir, double rot, double t, double a)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot)); g.ScaleTransform(F(len / 600.0 * dir), F(len / 600.0));
        Color hi = Color.FromArgb(112, 96, 100), lo = Color.FromArgb(40, 32, 40);
        double w = 46 * Math.Sin(t * 8);
        Blob(g, new[] { P(-190, -14), P(-330, -96 + w), P(-296, w * 0.6), P(-330, 96 + w), P(-190, 22) }, hi, lo, a * 0.9, 0.3f);
        Blob(g, new[] { P(-230, 4), P(-90, -108), P(90, -138), P(230, -76), P(270, 10), P(190, 92), P(0, 126), P(-130, 76) }, hi, lo, a, 0.55f, Color.FromArgb(150, 190, 220), 5);
        double flap = 30 * Math.Sin(t * 11);
        Blob(g, new[] { P(-10, 34), P(-110, 92 + flap), P(-40, 120 + flap * 0.6), P(30, 60) }, hi, lo, a * 0.8, 0.4f);
        Disc(g, 128, -50, 52, Color.FromArgb(8, 10, 16), a); Disc(g, 128, -50, 38, Color.FromArgb(90, 170, 190), a); Disc(g, 134, -50, 21, Color.FromArgb(4, 8, 12), a); Disc(g, 116, -64, 9, Color.White, a);
        Seg(g, 268, 18, 170, 46, Color.FromArgb(16, 8, 12), 14, a);
        using (var br = new SolidBrush(A(Color.FromArgb(235, 232, 220), a)))
            for (int k = 0; k < 5; k++) g.FillPolygon(br, new[] { P(256 - k * 20, 14 + k * 6), P(244 - k * 20, 20 + k * 6), P(252 - k * 20, 34 + k * 4) });
        g.Restore(st);
    }

    // the female's flank filling the lower frame: warty dark skin with a cold rim of lure light
    static void Flank(Graphics g, double top, double t, double lit, double a)
    {
        double br = 8 * Math.Sin(t * 1.3);
        var edge = new[] { P(-300, top + 320), P(120, top + 130 + br), P(520, top + 30 + br), P(960, top + br), P(1420, top + 40 + br), P(1860, top + 190 + br), P(2240, top + 420), P(2240, H + 500), P(-300, H + 500) };
        Blob(g, edge, Color.FromArgb(94, 74, 76), Color.FromArgb(14, 9, 13), a, 0.28f);
        using (var pen = new Pen(Color.FromArgb(B(150 * lit * a), 150, 205, 235), 7)) g.DrawCurve(pen, new[] { edge[0], edge[1], edge[2], edge[3], edge[4], edge[5], edge[6] }, 0.35f);
        var r = new Random(47);
        for (int i = 0; i < 520; i++)
        {
            double x = r.NextDouble() * (W + 300) - 150, dx = (x - 960) / 960.0, y0 = top + 190 * dx * dx + 26, y = y0 + r.NextDouble() * r.NextDouble() * 620, rad = 3 + 13 * r.NextDouble();
            Disc(g, x, y + br, rad, Color.FromArgb(18, 10, 14), a * 0.5); Disc(g, x - rad * 0.25, y + br - rad * 0.3, rad * 0.5, Color.FromArgb(150, 120, 122), a * 0.30 * (0.4 + 0.6 * lit));
        }
    }

    // blood vessels creeping from her (root) into him; k = how far they have grown
    static void Vessels(Graphics g, double x0, double y0, double x1, double y1, double k, double t, double a)
    {
        if (k <= 0 || a <= 0.01) return;
        var r = new Random(12);
        for (int v = 0; v < 11; v++)
        {
            double sx = x0 + (r.NextDouble() - 0.5) * 520, sy = y0 + 40 + 130 * r.NextDouble(), ex = x1 + (r.NextDouble() - 0.5) * 190, ey = y1 + (r.NextDouble() - 0.5) * 120;
            double mx = (sx + ex) / 2 + (r.NextDouble() - 0.5) * 220, my = (sy + ey) / 2 + (r.NextDouble() - 0.5) * 140, px = sx, py = sy;
            int n = 30, upto = (int)(n * C01(k * (0.9 + 0.3 * r.NextDouble())));
            for (int i = 1; i <= upto; i++)
            {
                double u = i / (double)n, w = 1 - u, qx = w * w * sx + 2 * w * u * mx + u * u * ex, qy = w * w * sy + 2 * w * u * my + u * u * ey;
                Seg(g, px, py, qx, qy, Color.FromArgb(150, 44, 62), 6.5 * (1 - u) + 1.6, a * 0.62);
                double beat = (t * 1.1 + v * 0.13) % 1.0;
                if (Math.Abs(u - beat) < 0.02) Glow(g, qx, qy, 22, Color.FromArgb(255, 130, 130), a * 0.9);
                px = qx; py = qy;
            }
        }
    }

    // extra detail laid over the female (same pose as Angler, facing left): lure-lit brow, warts, back spines, wet eye
    static void FemaleSkin(Graphics g, double x, double y, double size, double t, double a)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(-3 * Math.Sin(t * 0.8))); g.ScaleTransform(F(-size / 1000.0), F(size / 1000.0));
        SoftEllipse(g, 150, -190, 300, 230, Color.FromArgb(120, 170, 190), 0.45 * a);
        SoftEllipse(g, 230, 150, 240, 150, Color.FromArgb(120, 90, 90), 0.4 * a);
        var r = new Random(88);
        for (int i = 0; i < 430; i++)
        {
            double an = r.NextDouble() * 6.283, d = Math.Sqrt(r.NextDouble()), px = -20 + Math.Cos(an) * 345 * d, py = -35 + Math.Sin(an) * 295 * d;
            if (px > 100 && py > -60 && py < 190) continue;   // keep the jaws clean
            double rad = 3 + 9 * r.NextDouble() * r.NextDouble(), near = C01(1 - Math.Sqrt((px - 240) * (px - 240) + (py + 300) * (py + 300)) / 640);
            Disc(g, px, py, rad, Color.FromArgb(14, 8, 10), a * 0.55); Disc(g, px + rad * 0.3, py - rad * 0.35, rad * 0.5, Color.FromArgb(160, 190, 200), a * (0.08 + 0.5 * near));
        }
        for (int k = 0; k < 9; k++) { double bx = -270 + k * 52, by = -295 - 62 * Math.Sin(Math.PI * (k + 1) / 11.0); Seg(g, bx, by + 24, bx - 26 + 8 * Math.Sin(t * 2 + k), by - 46, Color.FromArgb(92, 80, 82), 7, a * 0.85); }
        for (int k = 0; k < 5; k++) using (var pen = new Pen(Color.FromArgb(B(80 * a), 10, 6, 8), 7)) g.DrawArc(pen, -230 + k * 40, -110 - k * 8, 220, 300, 110, 90);
        Disc(g, 150, -170, 34, Color.FromArgb(6, 8, 10), a); Disc(g, 150, -170, 24, Color.FromArgb(120, 190, 190), a * 0.85); Disc(g, 154, -170, 12, Color.FromArgb(4, 6, 8), a); Disc(g, 143, -179, 6, Color.White, a);
        g.Restore(st);
    }

    static bool ParasiteDeepScene(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        Color yel = Color.FromArgb(255, 215, 40);
        switch (s)
        {
            case "p6_arctic":
            {
                ArcticBg(g, t);
                double k = C01(lt / c.Dur), len = Mix(1250, 1620, Sm(k));
                double x = Mix(-420, W * 0.52, EOut(C01(lt / (c.Dur * 0.92)))), y = H * 0.56 + 22 * Math.Sin(t * 0.5);
                Blurred(g, 5, 0.55, g2 => SharkSil(g2, Mix(W * 1.15, W * 0.55, k), H * 0.22, 520, Color.FromArgb(3, 14, 24), 1));
                SoftEllipse(g, x, y, len * 0.62, len * 0.26, Color.FromArgb(60, 120, 150), 0.3);
                Shark(g, x, y, len, 2 * Math.Sin(t * 0.35), t, new SharkOpt { pale = 0.42, parasite = 0, eye = 0.9, alpha = Lin(lt, 0, 1.4) });
                Label(g, "YOU", 40, x, y - len * 0.2, yel, Fade(lt, c.L(1) + 0.6, c.L(1) + 4.6, 0.5, 0.6));
                Creep(g, 0.8);
                return true;
            }
            case "p6_latch":
            {
                double tsk = c.Cue("skitter", 3), tq = c.Cue("squelch", c.E(1) - 3);
                using (var br = new SolidBrush(Color.FromArgb(24, 32, 40))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                SoftEllipse(g, W * 0.5, H * 0.42, 1100, 700, Color.FromArgb(70, 130, 150), 0.35);
                double ex = W * 0.5, ey = H * 0.45, r = 330 * Mix(0.94, 1.08, Sm(lt / c.Dur));
                BigEye(g, ex, ey, r, t, 0.3 * Lin(lt, tq + 0.3, c.Dur), 1);
                double come = EInOut(Lin(lt, tsk - 1.8, tq)), ax = ex + r * 0.2, ay = ey + r * 0.05;
                double px = Mix(W * 1.02, ax, come) + 40 * Math.Sin(t * 3) * (1 - come), py = Mix(H * 0.02, ay, come) + 30 * Math.Cos(t * 2.4) * (1 - come);
                if (lt > tq) { double e = lt - tq; Ring(g, ax, ay, 26 + 150 * EOut(C01(e / 0.9)), Color.FromArgb(235, 245, 240), 4, 1 - C01(e / 0.9)); }
                Copepod(g, px, py, 1.15, Mix(62, 4 + 5 * Math.Sin(t * 0.9), come), t, Lin(lt, 0.4, 1.4));
                Creep(g, 0.85);
                return true;
            }
            case "p6_blind":
            {
                double td = c.Cue("drop", c.E(1) - 0.5);
                double fog = Lin(lt, 0.4, td), dark = Lin(lt, td - 0.4, c.Dur - 0.6);
                Action<Graphics> view = g2 =>
                {
                    ArcticBg(g2, t);
                    SharkSil(g2, Mix(W * 0.78, W * 0.6, c.K), H * 0.4, 560, Color.FromArgb(3, 16, 26), 1);
                    FishSchool(g2, t, Mix(W * 0.42, W * 0.2, c.K), H * 0.62, 260, 18, 62, -1, Color.FromArgb(150, 190, 205), 0.9, 5);
                    for (int i = 0; i < 5; i++) Rock(g2, 140 + i * 420, H * 0.98, 190 + 40 * (i % 2), 0.55, Color.FromArgb(10, 34, 48), 1, 300 + i);
                };
                view(g);
                Blurred(g, 4 + (int)(10 * fog), C01(fog * 1.6), view);
                var rn = new Random(5);
                for (int i = 0; i < 16; i++)   // the cloud spreading across your own eye
                {
                    double born = 0.1 + 0.8 * i / 16.0, k = Lin(fog, born - 0.1, born + 0.25); if (k <= 0) continue;
                    double x = W * (0.72 - 0.62 * i / 16.0) + 260 * (rn.NextDouble() - 0.5), y = H * rn.NextDouble();
                    SoftEllipse(g, x, y, 150 + 420 * k, 110 + 300 * k, Color.FromArgb(186, 196, 192), 0.55 * k);
                }
                Blurred(g, 6, 0.92, g2 => Copepod(g2, W * 0.73, -60, 2.5, 14 + 7 * Math.Sin(t * 1.2), t, 1));
                for (int side = 0; side < 2; side++) SoftEllipse(g, side * W, H * 0.5, W * (0.36 + 0.5 * dark), H * (0.8 + 0.6 * dark), Color.Black, 0.9);
                SoftEllipse(g, W * 0.5, -60, W * 0.7, H * (0.25 + 0.6 * dark), Color.Black, 0.85); SoftEllipse(g, W * 0.5, H + 60, W * 0.7, H * (0.25 + 0.6 * dark), Color.Black, 0.85);
                using (var br = new SolidBrush(Color.FromArgb(B(238 * EIn(dark)), 1, 3, 6))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                return true;
            }
            case "p6_abyss":
            {
                double ts = c.Cue("sonar", c.E(1) - 1);
                using (var br = new SolidBrush(Black6)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double k = Sm(c.K), x = Mix(W * 0.3, W * 0.5, k) + 30 * Math.Sin(t * 0.9), y = H * 0.54 + 40 * Math.Sin(t * 0.7);
                var r = new Random(71);
                for (int i = 0; i < 60; i++)
                {
                    double p = Math.Pow(Math.Max(0, Math.Sin(t * (0.5 + r.NextDouble()) + r.NextDouble() * 6.28)), 8), sx = (r.NextDouble() * W - t * 14 * r.NextDouble() + W) % W, sy = r.NextDouble() * H;
                    if (p > 0.03) Glow(g, sx, sy, 7 + 9 * r.NextDouble(), Color.FromArgb(90, 210, 230), p * 0.8);
                }
                SoftEllipse(g, x, y, 420, 300, Color.FromArgb(60, 100, 140), 0.45);
                for (int q = 0; q < 3; q++) { double e = lt - ts - q * 0.55; if (e > 0 && e < 2.2) Ring(g, x, y, 60 + 460 * e, Color.FromArgb(110, 190, 220), 3, 0.5 * (1 - e / 2.2)); }
                MaleAngler(g, x, y, Mix(210, 280, k), 1, 5 * Math.Sin(t * 1.1), t, Lin(lt, 0.8, 2.6));
                Label(g, "YOU", 40, x, y - 150, yel, Fade(lt, c.L(1) + 0.4, c.L(1) + 4.4, 0.5, 0.6));
                Creep(g, 0.9);
                return true;
            }
            case "p6_lure":
            {
                double ts = c.Cue("shimmer", 1.0), tb = c.Cue("boom", c.E(1) - 0.6);
                using (var br = new SolidBrush(Black6)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double near = EInOut(Lin(lt, ts, tb + 2.5)), size = Mix(380, 1120, near), reveal = EOut(Lin(lt, tb - 0.15, tb + 0.7));
                double fx = Mix(W * 1.02, W * 0.7, near), fy = Mix(H * 0.52, H * 0.62, near);
                var lure = AnglerLure(fx, fy, size, -1, t);
                if (reveal > 0) { Angler(g, fx, fy, size, -1, t, 0.35 + 0.2 * Math.Sin(t * 1.4), 0.9 * reveal, Black6, reveal, 1); FemaleSkin(g, fx, fy, size, t, reveal); }
                double on = Lin(lt, ts - 0.1, ts + 0.6);
                if (reveal < 1)
                {
                    double fl = on * (1 - reveal) * (0.85 + 0.15 * Math.Sin(t * 7));
                    Glow(g, lure.X, lure.Y, Mix(30, 260, near), Color.FromArgb(140, 220, 255), fl * 0.8);
                    Disc(g, lure.X, lure.Y, Mix(4, 20, near), Color.White, fl);
                }
                SoftEllipse(g, lure.X, lure.Y, 460, 380, Color.FromArgb(70, 160, 200), 0.3 * on);
                MaleAngler(g, Mix(W * 0.12, W * 0.24, near) + 14 * Math.Sin(t * 2), Mix(H * 0.7, H * 0.58, near), Mix(250, 170, near), 1, -8 * near, t, 1);
                Creep(g, 0.8);
                return true;
            }
            case "p6_bite":
            {
                double th = c.Cue("hit", c.E(0) - 0.4);
                using (var br = new SolidBrush(Black6)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                SoftEllipse(g, W * 0.78, -40, 900, 640, Color.FromArgb(80, 170, 210), 0.45 + 0.05 * Math.Sin(t * 6));
                Flank(g, H * 0.64, t, 1, 1);
                double go = EIn(Lin(lt, 0.2, th)), x = Mix(W * 0.3, W * 0.49, go), y = Mix(H * 0.24, H * 0.6, go);
                if (lt > th) { x += 5 * Math.Sin(t * 31) * Math.Exp(-(lt - th) * 2.5); }
                MaleAngler(g, x, y, 430, 1, Mix(8, 38, go) + 3 * Math.Sin(t * 5), lt < th ? t : t * 0.35, 1);
                if (lt > th) { double e = lt - th; Ring(g, W * 0.555, H * 0.65, 20 + 220 * EOut(C01(e / 0.8)), Color.FromArgb(200, 235, 250), 5, 1 - C01(e / 0.8)); }
                Creep(g, 0.85);
                return true;
            }
            case "p6_fuse":
            {
                double tq = c.Cue("squelch", 4), td = c.Cue("drop", c.E(1) - 1), tb = c.Cue("boom", c.Dur - 1.5);
                using (var br = new SolidBrush(Black6)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double pull = EInOut(Lin(lt, c.L(2) - 0.5, c.L(2) + 3.5));
                SoftEllipse(g, W * 0.78, -40, 900, 640, Color.FromArgb(80, 170, 210), 0.42);
                var st = g.Save();
                double z = Mix(1.12, 0.74, pull); g.TranslateTransform(F(W * 0.5), F(H * 0.64)); g.ScaleTransform(F(z), F(z)); g.TranslateTransform(F(-W * 0.5), F(-H * 0.64));
                Flank(g, H * 0.6, t, 1, 1);
                double merge = EInOut(Lin(lt, 0.4, td)), waste = EInOut(Lin(lt, td - 0.5, td + 4));
                double mx = W * 0.5, my = Mix(H * 0.5, H * 0.585, waste);
                MaleAngler(g, mx - 20 * (1 - waste), my, Mix(430, 190, waste), 1, 38 - 20 * waste + 2 * Math.Sin(t * 2) * (1 - merge), t * (1 - merge), 1);
                // her skin closing over his mouth, then over most of him
                double w = Mix(40, 190, merge), h = Mix(20, 120, merge);
                Blob(g, new[] { P(mx + 90 - w * 1.5, H * 0.66), P(mx + 90 - w * 0.5, H * 0.66 - h), P(mx + 90 + w * 0.45, H * 0.66 - h * 0.8), P(mx + 90 + w * 1.3, H * 0.66), P(mx + 90, H * 0.66 + 70) }, Color.FromArgb(102, 78, 80), Color.FromArgb(44, 30, 36), Lin(lt, 0.2, 1.5), 0.55f);
                Vessels(g, mx + 40, H * 0.72, mx, my + 10, EInOut(Lin(lt, tq - 0.4, tq + 3.5)), t, 1);
                for (int i = 0; i < 2; i++)   // others she already carries
                {
                    double a = Lin(lt, c.L(2) + 0.6 + i * 0.9, c.L(2) + 1.8 + i * 0.9), ox = i == 0 ? 330 : 1560, oy = i == 0 ? H * 0.69 : H * 0.72;
                    MaleAngler(g, ox, oy, 180, i == 0 ? 1 : -1, 30, 0, a);
                    Vessels(g, ox, oy + 90, ox, oy + 6, a, t + i, a * 0.6);
                }
                g.Restore(st);
                double end = Lin(lt, tb, c.Dur - 0.2);
                using (var br = new SolidBrush(Color.FromArgb(B(200 * end), 0, 1, 4))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                Creep(g, 0.85);
                return true;
            }
            case "p6_end":
            {
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H + 1), Color.FromArgb(8, 30, 40), Color.FromArgb(1, 4, 8), 90f)) g.FillRectangle(br, -100, -100, W + 200, H + 200);
                Dive(g, t, new DView { d = 900, bio = 0.4, sink = 0.08, rays = 0 });
                double qs = c.L(2), qe = c.E(2), span = Math.Max(1, qe - qs);
                double[] at = { 0.24, 0.35, 0.45, 0.55, 0.65, 0.75 };
                string[] nm = { "TONGUE", "MIND", "BODY", "HOME", "SIGHT", "SELF" };
                for (int i = 0; i < 6; i++)
                {
                    double a = Lin(lt, 0.3 + i * 0.35, 1.1 + i * 0.35), x = W * (0.135 + 0.146 * i), y = H * 0.6 + 12 * Math.Sin(t * 1.3 + i);
                    double on = Fade(lt, qs + at[i] * span - 0.1, qs + at[i] * span + 1.0, 0.2, 0.5), sc = 1 + 0.18 * on;
                    var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(sc), F(sc)); g.TranslateTransform(F(-x), F(-y));
                    SoftEllipse(g, x, y, 190, 190, Color.FromArgb(80, 160, 190), (0.3 + 0.6 * on) * a);
                    if (i == 0) Louse(g, x, y, 0.5, 0, t, a, 1);
                    else if (i == 1) Killifish(g, x, y, 250, 1, 0, t, 0.35 + 0.35 * Math.Sin(t * 3), a);
                    else if (i == 2) Crab(g, x, y, 0.3, t, 0.3, 0, 1, 1, a);
                    else if (i == 3) Phronima(g, x, y, 0.42, -8, t, a);
                    else if (i == 4) { BigEye(g, x, y, 78, t, 0.5, a); Copepod(g, x + 16, y + 4, 0.28, 6, t, a); }
                    else MaleAngler(g, x, y, 240, 1, 4 * Math.Sin(t * 2), t, a);
                    g.Restore(st);
                    Label(g, nm[i], 30 + 8 * on, x, H * 0.8, Lerp(Color.White, yel, on), a);
                }
                // "you might want to check your tongue": something peeks up from the edge of the screen
                double peek = Fade(lt, c.L(1) + 0.9, c.L(2) - 0.2, 0.9, 0.6);
                if (peek > 0) Louse(g, W * 0.5, H + 330 - 330 * EOut(peek), 2.1, 4 * Math.Sin(t * 3), t, 1, 1);
                var nc = NoCam(g);
                double qa = Lin(lt, qs - 0.1, qs + 0.5);
                Txt(g, "WHICH LOSS WOULD BE THE WORST?", 68, W / 2.0, H * 0.15, Color.White, qa, 0, Head, FontStyle.Bold, 7, Ink, 3);
                Txt(g, "TELL ME IN THE COMMENTS", 32, W / 2.0, H * 0.23, yel, qa, 0, Head, FontStyle.Bold, 5, Ink, 8);
                g.Restore(nc);
                return true;
            }
        }
        return false;
    }
}
