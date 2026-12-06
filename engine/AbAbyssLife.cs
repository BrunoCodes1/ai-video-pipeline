using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 4 creatures and props. All side views, head to the right when dir = +1. "lit" = 0..1 light on the animal.
public static partial class Ab
{
    static Color Sh(Color c, double lit, Color water) { return Lerp(water, c, C01(lit)); }

    static GraphicsState Pose(Graphics g, double x, double y, double s, double rotDeg, int dir)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rotDeg)); g.ScaleTransform(F(s * dir), F(s)); return st;
    }

    // ---------- plain fish (schools) ----------
    static void Fish(Graphics g, double x, double y, double len, int dir, double t, Color c, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 100.0, 0, dir);
        double wag = Math.Sin(t * 9) * 10;
        using (var br = new SolidBrush(A(c, a)))
        {
            g.FillEllipse(br, -40, -13, 80, 26);
            g.FillPolygon(br, new[] { new PointF(-34, 0), new PointF(-58, F(-16 + wag)), new PointF(-58, F(16 + wag)) });
        }
        Disc(g, 26, -3, 3, Color.FromArgb(20, 20, 25), a * 0.8);
        g.Restore(st);
    }
    static void FishSchool(Graphics g, double t, double cx, double cy, double spread, int n, double len, int dir, Color c, double a, int seed = 1)
    {
        var r = new Random(seed);
        for (int i = 0; i < n; i++)
        {
            double ox = (r.NextDouble() - 0.5) * spread * 2, oy = (r.NextDouble() - 0.5) * spread * 0.8, ph = r.NextDouble() * 6.28;
            double x = cx + ox + 30 * Math.Sin(t * 0.6 + ph), y = cy + oy + 18 * Math.Sin(t * 0.8 + ph * 1.3);
            Fish(g, x, y, len * (0.8 + 0.4 * r.NextDouble()), dir, t + ph, c, a * (0.6 + 0.4 * r.NextDouble()));
        }
    }

    // ---------- lanternfish: small dark fish with rows of blue photophores ----------
    static void Lanternfish(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 100.0, 0, dir);
        double wag = Math.Sin(t * 10) * 8;
        Color body = Sh(Color.FromArgb(120, 130, 150), lit, water);
        using (var br = new SolidBrush(A(body, a)))
        {
            g.FillEllipse(br, -42, -14, 90, 28);
            g.FillPolygon(br, new[] { new PointF(-36, 0), new PointF(-60, F(-15 + wag)), new PointF(-60, F(15 + wag)) });
        }
        Disc(g, 30, -4, 6, Color.FromArgb(10, 10, 14), a);
        Disc(g, 31, -5, 2, Color.FromArgb(200, 220, 255), a * 0.8);
        for (int k = 0; k < 7; k++) { double px = 28 - k * 11, py = 9 - Math.Abs(k - 3) * 0.6; Disc(g, px, py, 2.6, Color.FromArgb(150, 220, 255), a); }
        g.Restore(st);
        Glow(g, x, y + len * 0.08, len * 0.45, BioB, a * 0.35);
    }

    // ---------- jellyfish ----------
    static void Jelly(Graphics g, double x, double y, double r, double t, Color c, double a, double glow = 1)
    {
        if (a <= 0.01) return;
        double pulse = 1 + 0.12 * Math.Sin(t * 2.4);
        double rw = r * pulse, rh = r * 0.75 / pulse;
        if (glow > 0) Glow(g, x, y, r * 2.2, c, a * 0.25 * glow);
        using (var p = new GraphicsPath())
        {
            p.AddArc(F(x - rw), F(y - rh), F(2 * rw), F(2 * rh), 180, 180);
            p.AddBezier(F(x + rw), F(y), F(x + rw * 0.6), F(y + rh * 0.25), F(x - rw * 0.6), F(y + rh * 0.25), F(x - rw), F(y));
            using (var pg = new PathGradientBrush(p) { CenterPoint = new PointF(F(x), F(y - rh * 0.3)), CenterColor = A(c, a * 0.75), SurroundColors = new[] { A(c, a * 0.18) } }) g.FillPath(pg, p);
            using (var pen = new Pen(A(Lerp(c, Color.White, 0.5), a * 0.8), 2f)) g.DrawPath(pen, p);
        }
        for (int k = 0; k < 9; k++)
        {
            double tx = x + (k - 4) * rw * 0.2, len = r * (1.6 + 0.8 * Math.Sin(k * 1.7));
            var pts = new PointF[8];
            for (int q = 0; q < 8; q++) { double u = q / 7.0; pts[q] = new PointF(F(tx + Math.Sin(t * 1.6 + k + u * 4) * 14 * u), F(y + rh * 0.2 + u * len)); }
            using (var pen = new Pen(A(c, a * 0.45), 1.6f)) g.DrawCurve(pen, pts);
        }
    }
    // comb jelly: oval with eight rainbow-shimmering comb rows
    static void CombJelly(Graphics g, double x, double y, double len, double t, double a)
    {
        if (a <= 0.01) return;
        double w = len * 0.55;
        using (var br = new SolidBrush(Color.FromArgb(B(40 * a), 200, 230, 255))) g.FillEllipse(br, F(x - w / 2), F(y - len / 2), F(w), F(len));
        using (var pen = new Pen(Color.FromArgb(B(90 * a), 210, 235, 255), 1.5f)) g.DrawEllipse(pen, F(x - w / 2), F(y - len / 2), F(w), F(len));
        for (int row = 0; row < 6; row++)
        {
            double ox = (row - 2.5) / 2.5 * w * 0.42;
            for (int q = 0; q < 12; q++)
            {
                double u = q / 11.0, py = y - len * 0.42 + u * len * 0.84, px = x + ox * Math.Sqrt(Math.Max(0.05, 1 - Math.Pow(2 * u - 1, 2)));
                double hue = (t * 160 + q * 30 + row * 40) % 360;
                Disc(g, px, py, 2.6, Hue(hue), a * 0.9);
            }
        }
        Glow(g, x, y, len * 0.7, Color.FromArgb(150, 200, 255), a * 0.12);
    }
    static Color Hue(double h)
    {
        h = (h % 360 + 360) % 360; double c = 1, xx = 1 - Math.Abs((h / 60) % 2 - 1);
        double r = 0, gg = 0, b = 0;
        if (h < 60) { r = c; gg = xx; } else if (h < 120) { r = xx; gg = c; } else if (h < 180) { gg = c; b = xx; } else if (h < 240) { gg = xx; b = c; } else if (h < 300) { r = xx; b = c; } else { r = c; b = xx; }
        return Color.FromArgb(B(255 * (0.4 + 0.6 * r)), B(255 * (0.4 + 0.6 * gg)), B(255 * (0.4 + 0.6 * b)));
    }
    // siphonophore: a long glowing string of beads, gently spiralling
    static void Siphonophore(Graphics g, double x, double y, double len, double rot, double t, double a)
    {
        if (a <= 0.01) return;
        int n = 60;
        double ca = Math.Cos(rot), sa = Math.Sin(rot);
        for (int i = 0; i < n; i++)
        {
            double u = i / (double)n, s = u * len, off = Math.Sin(u * 14 + t * 1.3) * 22 * (0.3 + u);
            double px = x + ca * s - sa * off, py = y + sa * s + ca * off;
            double fl = Math.Pow(Math.Max(0, Math.Sin(t * 3 - u * 18)), 4);
            Disc(g, px, py, 3.5 * (1 - u * 0.5), Color.FromArgb(150, 210, 255), a * (0.4 + 0.6 * fl));
            if (i % 3 == 0) Glow(g, px, py, 12, BioC, a * (0.15 + 0.5 * fl));
        }
    }

    // ---------- barreleye: transparent dome head, tubular green eyes that rotate to look up ----------
    static void Barreleye(Graphics g, double x, double y, double len, int dir, double t, double eyeUp, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 2 * Math.Sin(t * 0.7), dir);
        Color body = Sh(Color.FromArgb(70, 56, 48), Math.Max(0.35, lit), water), fin = Sh(Color.FromArgb(110, 95, 85), Math.Max(0.3, lit), water);
        double wag = Math.Sin(t * 3.2) * 18;
        // fins (big, fan-like)
        using (var br = new SolidBrush(A(fin, a * 0.75)))
        {
            g.FillClosedCurve(br, new[] { new PointF(-60, 60), new PointF(-210, F(250 + wag)), new PointF(-40, 160), new PointF(60, 100) }, FillMode.Winding, 0.5f);
            g.FillClosedCurve(br, new[] { new PointF(-480, -20), new PointF(-640, F(-120 + wag)), new PointF(-600, 0), new PointF(-640, F(120 + wag)), new PointF(-480, 20) }, FillMode.Winding, 0.4f);
            g.FillClosedCurve(br, new[] { new PointF(-260, -90), new PointF(-340, -200), new PointF(-170, -110) }, FillMode.Winding, 0.4f);
        }
        // body
        using (var p = new GraphicsPath())
        {
            p.AddClosedCurve(new[] { new PointF(250, -70), new PointF(80, -110), new PointF(-200, -95), new PointF(-470, -30), new PointF(-470, 30), new PointF(-200, 105), new PointF(80, 120), new PointF(250, 80), new PointF(300, 10) }, 0.5f);
            using (var br = new LinearGradientBrush(new RectangleF(-480, -130, 800, 260), A(Lerp(body, Color.White, 0.15), a), A(Lerp(body, Color.Black, 0.4), a), 90f)) g.FillPath(br, p);
        }
        // scales sheen
        for (int k = 0; k < 14; k++) Line(g, -420 + k * 45, -60, -400 + k * 45, 60, Lerp(body, Color.White, 0.3), 2, a * 0.25 * Math.Max(0.3, lit));
        // mouth + "nostrils" (the things that look like eyes)
        Disc(g, 300, 40, 9, Color.FromArgb(30, 22, 18), a);
        Disc(g, 285, -10, 13, Color.FromArgb(25, 20, 18), a); Disc(g, 283, -12, 4, Color.FromArgb(120, 110, 100), a * 0.6);
        // transparent dome head
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(-30, -330, 320, 300);
            using (var pg = new PathGradientBrush(p) { CenterColor = Color.FromArgb(B(30 * a), 200, 240, 255), SurroundColors = new[] { Color.FromArgb(B(120 * a), 170, 225, 255) } }) g.FillPath(pg, p);
            using (var pen = new Pen(Color.FromArgb(B(200 * a), 200, 240, 255), 4f)) g.DrawPath(pen, p);
        }
        Sprite(g, GlowBmp(), 70, -260, 150, 50, -30, Color.White, a * 0.35);
        // tubular eyes: pivot near the bottom of the dome; rotate from forward (0) to straight up (1)
        double ang = Mix(-10, -88, eyeUp);
        for (int e = 0; e < 2; e++)
        {
            var es = g.Save(); g.TranslateTransform(e == 0 ? 120 : 150, -90); g.RotateTransform(F(ang));
            using (var br = new SolidBrush(Color.FromArgb(B(230 * a), 90, 220, 120))) g.FillEllipse(br, -30, -38, 140, 76);
            using (var br = new SolidBrush(Color.FromArgb(B(255 * a), 200, 255, 160))) g.FillEllipse(br, 70, -28, 50, 56);
            g.Restore(es);
        }
        g.Restore(st);
        Glow(g, x + dir * len * 0.14, y - len * 0.2, len * 0.12, BioG, a * 0.4);
    }

    // ---------- anglerfish ----------
    static void Angler(Graphics g, double x, double y, double size, int dir, double t, double mouth, double lit, Color water, double a, double lureA = 1)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, size / 1000.0, 3 * Math.Sin(t * 0.8), dir);
        Color body = Sh(Color.FromArgb(48, 40, 38), Math.Max(0.12, lit), water), rim = Color.FromArgb(150, 200, 230);
        // body: round, slightly lumpy
        using (var p = new GraphicsPath())
        {
            p.AddClosedCurve(new[] { new PointF(-380, -40), new PointF(-250, -300), new PointF(80, -360), new PointF(330, -230), new PointF(380, -40), new PointF(300, 160), new PointF(60, 300), new PointF(-250, 250) }, 0.6f);
            using (var br = new SolidBrush(A(body, a))) g.FillPath(br, p);
            using (var pen = new Pen(A(rim, a * 0.35 * lureA), 6f)) g.DrawPath(pen, p);   // rim light from the lure
        }
        // tail + fins
        using (var br = new SolidBrush(A(Lerp(body, Color.Black, 0.2), a)))
        {
            g.FillPolygon(br, new[] { new PointF(-360, -30), new PointF(-560, F(-180 + 20 * Math.Sin(t * 3))), new PointF(-520, 0), new PointF(-560, F(170 + 20 * Math.Sin(t * 3))), new PointF(-360, 60) });
            g.FillPolygon(br, new[] { new PointF(-40, 120), new PointF(-180, F(280 + 15 * Math.Sin(t * 2.5))), new PointF(40, 200) });
        }
        // jaws: dark mouth cavity + needle teeth
        double open = 60 + 160 * mouth;
        using (var br = new SolidBrush(A(Color.FromArgb(8, 4, 6), a))) g.FillEllipse(br, 120, F(-20 - open * 0.3), 300, F(60 + open));
        using (var br = new SolidBrush(A(Sh(Color.FromArgb(235, 232, 220), Math.Max(0.35, lit), water), a)))
        {
            for (int k = 0; k < 9; k++) { double tx = 160 + k * 28, ty = -10 - open * 0.3; g.FillPolygon(br, new[] { new PointF(F(tx - 7), F(ty)), new PointF(F(tx + 7), F(ty)), new PointF(F(tx + 2 * Math.Sin(k)), F(ty + 50 + 30 * ((k * 7) % 3))) }); }
            for (int k = 0; k < 9; k++) { double tx = 150 + k * 30, ty = 40 + open * 0.7; g.FillPolygon(br, new[] { new PointF(F(tx - 8), F(ty)), new PointF(F(tx + 8), F(ty)), new PointF(F(tx + 3 * Math.Cos(k)), F(ty - 55 - 30 * ((k * 5) % 3))) }); }
        }
        // small eye
        Disc(g, 150, -170, 22, Color.FromArgb(10, 10, 12), a); Disc(g, 156, -176, 7, Color.FromArgb(200, 220, 240), a * 0.7);
        // illicium (rod) + esca (lure)
        double lx = 520 + 30 * Math.Sin(t * 1.1), ly = -470 + 20 * Math.Cos(t * 1.4);
        using (var pen = new Pen(A(Lerp(body, rim, 0.3), a), 9f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, 120, -330, 200, -620, 450, -620, F(lx), F(ly));
        g.Restore(st);
        // lure glow in screen space (so it keeps its size)
        double s = size / 1000.0;
        double gx = x + dir * (520 + 30 * Math.Sin(t * 1.1)) * s, gy = y + (-470 + 20 * Math.Cos(t * 1.4)) * s;
        double fl = lureA * (0.85 + 0.15 * Math.Sin(t * 7));
        Glow(g, gx, gy, 260 * s + 40, Color.FromArgb(140, 220, 255), a * fl * 0.6);
        Glow(g, gx, gy, 80 * s + 14, Color.White, a * fl);
    }
    static PointF AnglerLure(double x, double y, double size, int dir, double t)
    {
        double s = size / 1000.0;
        return new PointF(F(x + dir * (520 + 30 * Math.Sin(t * 1.1)) * s), F(y + (-470 + 20 * Math.Cos(t * 1.4)) * s));
    }

    // ---------- sperm whale (huge, partly lit by the lamp) ----------
    static void SpermWhale(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 1.5 * Math.Sin(t * 0.25), dir);
        Color skin = Sh(Color.FromArgb(92, 88, 86), lit, water), dark = Sh(Color.FromArgb(52, 50, 50), lit, water);
        double fl = Math.Sin(t * 0.9) * 30;
        // flukes
        using (var br = new SolidBrush(A(dark, a)))
            g.FillClosedCurve(br, new[] { new PointF(-440, 0), new PointF(-560, F(-130 + fl)), new PointF(-610, F(-120 + fl)), new PointF(-520, F(0 + fl * 0.5)), new PointF(-610, F(120 + fl)), new PointF(-560, F(130 + fl)) }, FillMode.Winding, 0.3f);
        // body: square head (front third), tapering back
        using (var p = new GraphicsPath())
        {
            p.AddClosedCurve(new[] { new PointF(470, -70), new PointF(440, -105), new PointF(150, -110), new PointF(-120, -85), new PointF(-450, -20), new PointF(-450, 22), new PointF(-120, 80), new PointF(150, 95), new PointF(380, 80), new PointF(470, 50) }, 0.45f);
            using (var br = new LinearGradientBrush(new RectangleF(-460, -120, 940, 230), A(Lerp(skin, Color.White, 0.12), a), A(dark, a), 90f)) g.FillPath(br, p);
        }
        // wrinkles + squid-sucker scars
        for (int k = 0; k < 18; k++) Line(g, -300 + k * 34, -60 + 10 * Math.Sin(k), -290 + k * 34, 50, Lerp(dark, Color.Black, 0.3), 3, a * 0.35);
        var r = new Random(12);
        for (int k = 0; k < 7; k++) { double sx = 200 + r.NextDouble() * 220, sy = -70 + r.NextDouble() * 100; using (var pen = new Pen(A(Lerp(skin, Color.White, 0.35), a * 0.3), 2f)) g.DrawArc(pen, F(sx), F(sy), 8, 8, F(r.NextDouble() * 360), 220); }
        // narrow lower jaw + eye + flipper
        using (var br = new SolidBrush(A(Lerp(skin, Color.White, 0.25), a))) g.FillPolygon(br, new[] { new PointF(150, 85), new PointF(430, 70), new PointF(150, 100) });
        Disc(g, 165, 30, 9, Color.FromArgb(8, 8, 10), a);
        using (var br = new SolidBrush(A(dark, a))) g.FillClosedCurve(br, new[] { new PointF(110, 60), new PointF(40, F(150 + 10 * Math.Sin(t))), new PointF(70, 70) }, FillMode.Winding, 0.4f);
        g.Restore(st);
    }

    // ---------- Titanic as a cyan "hologram" outline: lies in two pieces ----------
    static void TitanicGhost(Graphics g, double x, double y, double len, double a, double t)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 0, 1);
        Color c = Color.FromArgb(120, 230, 255);
        float lw = F(3.2 * 1000.0 / len);
        using (var pen = new Pen(A(c, a), lw) { LineJoin = LineJoin.Round })
        using (var fill = new SolidBrush(A(c, a * 0.08)))
        {
            // bow section
            var bow = new[] { new PointF(40, -40), new PointF(500, -55), new PointF(520, -40), new PointF(470, 70), new PointF(40, 70) };
            g.FillPolygon(fill, bow); g.DrawPolygon(pen, bow);
            // stern section, tilted and broken
            var ss = g.Save(); g.TranslateTransform(-80, 30); g.RotateTransform(-7);
            var stern = new[] { new PointF(-480, -45), new PointF(-60, -40), new PointF(-40, 70), new PointF(-440, 70), new PointF(-500, 10) };
            g.FillPolygon(fill, stern); g.DrawPolygon(pen, stern);
            g.Restore(ss);
            // superstructure + 4 funnels (bow piece keeps 2)
            g.DrawRectangle(pen, 80, -80, 360, 40);
            for (int k = 0; k < 2; k++) { g.DrawPolygon(pen, new[] { new PointF(140 + k * 140, -80), new PointF(158 + k * 140, -170), new PointF(205 + k * 140, -170), new PointF(195 + k * 140, -80) }); }
            for (int k = 0; k < 12; k++) g.DrawEllipse(pen, 70 + k * 36, -12, 8, 8);
            // seabed line + debris
            using (var dp = new Pen(A(c, a * 0.5), lw) { DashStyle = DashStyle.Dash }) g.DrawLine(dp, -600, 75, 620, 75);
        }
        g.Restore(st);
        // scanline shimmer
        for (int k = 0; k < 6; k++) { double yy = y - len * 0.2 + ((t * 60 + k * 40) % (len * 0.35)); Line(g, x - len * 0.55, yy, x + len * 0.55, yy, Color.FromArgb(120, 230, 255), 1, a * 0.15); }
    }

    // ---------- seafloor dwellers ----------
    static void TripodFish(Graphics g, double x, double y, double size, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, size / 100.0, 0, 1);
        Color body = Sh(Color.FromArgb(170, 160, 150), lit, water), leg = Sh(Color.FromArgb(200, 190, 175), lit, water);
        using (var pen = new Pen(A(leg, a), 2.2f)) { g.DrawLine(pen, 10, 0, 30, 90); g.DrawLine(pen, 0, 0, -12, 92); g.DrawLine(pen, -55, -2, -90, 92); }
        using (var br = new SolidBrush(A(body, a))) { g.FillEllipse(br, -60, -16, 110, 28); g.FillPolygon(br, new[] { new PointF(-55, -4), new PointF(-75, -14), new PointF(-70, 4) }); }
        using (var pen = new Pen(A(leg, a * 0.8), 1.5f)) { g.DrawBezier(pen, 30, -10, 60, -60, 80, -50, 70, F(-90 + 6 * Math.Sin(t))); g.DrawBezier(pen, 28, -8, 60, -40, 100, -30, 110, F(-60 + 6 * Math.Cos(t))); }
        Disc(g, 38, -4, 3, Color.FromArgb(20, 20, 20), a);
        g.Restore(st);
    }
    static void SeaPig(Graphics g, double x, double y, double size, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, size / 100.0, 0, 1);
        Color c = Sh(Color.FromArgb(235, 180, 190), lit, water);
        using (var br = new SolidBrush(A(c, a * 0.85))) g.FillEllipse(br, -50, -22, 100, 40);
        using (var pen = new Pen(A(c, a * 0.85), 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            for (int k = 0; k < 5; k++) g.DrawLine(pen, -36 + k * 18, 14, F(-38 + k * 18 + 4 * Math.Sin(t * 2 + k)), 28);
            g.DrawBezier(pen, 20, -18, 24, F(-40 + 3 * Math.Sin(t)), 34, -48, 40, -44); g.DrawBezier(pen, 30, -16, 40, -36, 52, -40, 58, F(-32 + 3 * Math.Cos(t)));
        }
        g.Restore(st);
    }
    static void Xeno(Graphics g, double x, double y, double size, double lit, Color water, double a, int seed)
    {
        if (a <= 0.01) return;
        var r = new Random(seed);
        Color c = Sh(Color.FromArgb(215, 205, 180), lit, water), sh = Sh(Color.FromArgb(120, 110, 95), lit, water);
        // lumpy, folded, fragile ball
        var pts = new PointF[14];
        for (int i = 0; i < 14; i++) { double an = i / 14.0 * 6.283, rr = size * (0.8 + 0.25 * r.NextDouble()); pts[i] = new PointF(F(x + Math.Cos(an) * rr), F(y + Math.Sin(an) * rr * 0.62)); }
        using (var p = new GraphicsPath()) { p.AddClosedCurve(pts, 0.5f); using (var pg = new PathGradientBrush(p) { CenterPoint = new PointF(F(x - size * 0.2), F(y - size * 0.25)), CenterColor = A(c, a), SurroundColors = new[] { A(sh, a) } }) g.FillPath(pg, p); }
        for (int k = 0; k < 9; k++) { double an = r.NextDouble() * 6.28, rr = size * 0.6 * r.NextDouble(); using (var pen = new Pen(A(sh, a * 0.7), 2f)) g.DrawArc(pen, F(x + Math.Cos(an) * rr - size * 0.2), F(y + Math.Sin(an) * rr * 0.5 - size * 0.1), F(size * 0.4), F(size * 0.2), F(r.NextDouble() * 180), 160); }
        using (var br = new SolidBrush(A(Color.Black, a * 0.35))) g.FillEllipse(br, F(x - size), F(y + size * 0.45), F(2 * size), F(size * 0.3));
    }

    // ---------- dumbo octopus ----------
    static void Dumbo(Graphics g, double x, double y, double size, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, size / 100.0, 6 * Math.Sin(t * 0.7), 1);
        Color c = Sh(Color.FromArgb(240, 170, 140), Math.Max(0.25, lit), water), c2 = Sh(Color.FromArgb(255, 205, 180), Math.Max(0.25, lit), water);
        double flap = Math.Sin(t * 3.2);
        // ear fins
        using (var br = new SolidBrush(A(c, a * 0.9)))
        {
            g.FillEllipse(br, F(-78), F(-62 - 14 * flap), 40, 30);
            g.FillEllipse(br, F(38), F(-62 - 14 * flap), 40, 30);
        }
        // webbed arm skirt
        using (var p = new GraphicsPath())
        {
            double sp = 1 + 0.15 * Math.Sin(t * 1.6);
            p.AddBezier(-38, -10, F(-70 * sp), 20, F(-60 * sp), 60, 0, 52);
            p.AddBezier(0, 52, F(60 * sp), 60, F(70 * sp), 20, 38, -10);
            p.CloseFigure();
            using (var br = new SolidBrush(A(c, a * 0.8))) g.FillPath(br, p);
        }
        // mantle (bell)
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(-42, -82, 84, 96);
            using (var pg = new PathGradientBrush(p) { CenterPoint = new PointF(-10, -55), CenterColor = A(c2, a), SurroundColors = new[] { A(c, a) } }) g.FillPath(pg, p);
        }
        Disc(g, -18, -18, 8, Color.FromArgb(20, 14, 14), a); Disc(g, 18, -18, 8, Color.FromArgb(20, 14, 14), a);
        Disc(g, -16, -20, 2.5, Color.White, a * 0.8); Disc(g, 20, -20, 2.5, Color.White, a * 0.8);
        g.Restore(st);
    }

    // ---------- hadal snailfish: translucent, pink-white, tadpole shape with wing-like fins ----------
    static void Snailfish(Graphics g, double x, double y, double len, int dir, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 3 * Math.Sin(t * 0.6), dir);
        Color c = Sh(Color.FromArgb(250, 215, 220), Math.Max(0.3, lit), water);
        double wv = Math.Sin(t * 2.4);
        var top = new List<PointF>(); var bot = new List<PointF>();
        for (int i = 0; i <= 40; i++)
        {
            double u = i / 40.0, xx = -600 + 1000 * u;   // u=1 head
            double h = 150 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, 0.08 + u * 0.97)), 0.7) * (0.35 + 0.65 * u);
            double sw = 40 * wv * Math.Pow(1 - u, 2) * Math.Sin(u * 6 - t * 3);
            top.Add(new PointF(F(xx), F(sw - h))); bot.Add(new PointF(F(xx), F(sw + h * 0.85)));
        }
        bot.Reverse(); top.AddRange(bot);
        using (var p = new GraphicsPath())
        {
            p.AddClosedCurve(top.ToArray(), 0.3f);
            using (var br = new LinearGradientBrush(new RectangleF(-600, -160, 1000, 320), A(c, a * 0.85), A(Lerp(c, Color.FromArgb(200, 140, 160), 0.5), a * 0.6), 0f)) g.FillPath(br, p);
            using (var pen = new Pen(A(Color.White, a * 0.35), 4f)) g.DrawPath(pen, p);
        }
        // organs faintly visible through the skin
        using (var br = new SolidBrush(A(Color.FromArgb(200, 110, 120), a * 0.35))) g.FillEllipse(br, 90, -40, 130, 80);
        // wing-like pectoral fins (lower)
        using (var br = new SolidBrush(A(c, a * 0.45)))
        {
            g.FillClosedCurve(br, new[] { new PointF(250, 60), new PointF(F(80 + 30 * wv), 260), new PointF(F(200 + 20 * wv), 300), new PointF(320, 100) }, FillMode.Winding, 0.5f);
        }
        Disc(g, 330, -50, 18, Color.FromArgb(40, 30, 35), a); Disc(g, 334, -54, 6, Color.White, a * 0.6);
        g.Restore(st);
        Glow(g, x, y, len * 0.5, Color.FromArgb(255, 220, 230), a * 0.1);
    }

    // ---------- amphipod (small shrimp-like scavenger) ----------
    static void Amphipod(Graphics g, double x, double y, double len, double rot, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 100.0, rot, 1);
        Color c = Sh(Color.FromArgb(240, 225, 205), Math.Max(0.15, lit), water);
        for (int k = 0; k < 7; k++)
        {
            double an = Math.PI * (0.1 + k * 0.11);
            double px = -Math.Cos(an) * 40, py = -Math.Sin(an) * 22;
            using (var br = new SolidBrush(A(c, a * (0.75 + 0.03 * k)))) g.FillEllipse(br, F(px - 10), F(py - 8), 20, 16);
        }
        using (var pen = new Pen(A(c, a * 0.8), 1.4f))
        {
            for (int k = 0; k < 6; k++) { double lx = -30 + k * 11; g.DrawLine(pen, F(lx), 0, F(lx + 4 * Math.Sin(t * 12 + k)), 16); }
            g.DrawBezier(pen, 38, -6, 60, -26, 70, -30, F(84), F(-22 + 4 * Math.Sin(t * 5)));
        }
        Disc(g, 36, -8, 3, Color.FromArgb(30, 20, 20), a);
        g.Restore(st);
    }

    // ---------- plastic bag lying in the mud: thin, translucent, two loop handles, crumpled ----------
    static void PlasticBag(Graphics g, double x, double y, double size, double t, double lit, Color water, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, size / 100.0, -12 + 2 * Math.Sin(t * 0.5), 1);
        Color c = Sh(Color.FromArgb(235, 240, 238), Math.Max(0.2, lit), water);
        double fl = Math.Sin(t * 0.8) * 3;
        // body: a squashed rectangle lying almost flat (seen at an angle)
        using (var p = new GraphicsPath())
        {
            p.AddClosedCurve(new[] { new PointF(-62, 10), new PointF(-58, -14), new PointF(-30, F(-22 + fl)), new PointF(10, -18), new PointF(52, F(-24 - fl)), new PointF(66, -6), new PointF(60, 18), new PointF(20, 26), new PointF(-30, 24) }, 0.4f);
            using (var br = new SolidBrush(A(c, a * 0.4))) g.FillPath(br, p);
            using (var pen = new Pen(A(Color.White, a * 0.6), 1.6f)) g.DrawPath(pen, p);
        }
        // the two handles, lifted a little by the current
        using (var pen = new Pen(A(c, a * 0.75), 3.5f))
        {
            g.DrawBezier(pen, -40, -18, -46, F(-52 + fl * 2), -14, F(-56 + fl * 2), -12, -20);
            g.DrawBezier(pen, 22, -20, 18, F(-58 - fl * 2), 52, F(-54 - fl * 2), 50, -22);
        }
        // crumple creases + a sheen
        using (var pen = new Pen(A(Color.White, a * 0.3), 1.2f)) { g.DrawLine(pen, -40, -6, -10, 12); g.DrawLine(pen, 0, -12, 26, 14); g.DrawLine(pen, 30, -14, 50, 8); g.DrawLine(pen, -20, 18, 30, 4); }
        Sprite(g, GlowBmp(), -10, -6, 70, 14, -10, Color.White, a * 0.25);
        // it is half sunk into the ooze
        using (var br = new SolidBrush(A(Sh(Color.FromArgb(150, 142, 128), Math.Max(0.2, lit), water), a * 0.8))) g.FillEllipse(br, -80, 16, 170, 18);
        g.Restore(st);
    }
    // ---------- Trieste bathyscaphe (1960) ----------
    static void Trieste(Graphics g, double x, double y, double len, double a, double crack)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 0, 1);
        Color hull = Color.FromArgb(225, 225, 215), dk = Color.FromArgb(150, 150, 145);
        using (var br = new LinearGradientBrush(new RectangleF(-500, -160, 1000, 260), A(hull, a), A(dk, a), 90f))
        {
            using (var p = RoundRect(-500, -150, 1000, 230, 115)) g.FillPath(br, p);
        }
        using (var br = new SolidBrush(A(Color.FromArgb(200, 60, 50), a))) g.FillRectangle(br, -120, -190, 180, 50);   // conning tower
        using (var br = new SolidBrush(A(dk, a))) g.FillRectangle(br, -30, 80, 60, 60);
        using (var p = new GraphicsPath()) { p.AddEllipse(-110, 120, 220, 220); using (var pg = new PathGradientBrush(p) { CenterPoint = new PointF(-40, 180), CenterColor = A(Color.White, a), SurroundColors = new[] { A(Color.FromArgb(120, 120, 120), a) } }) g.FillPath(pg, p); }
        Disc(g, 0, 230, 20, Color.FromArgb(40, 60, 70), a);
        // the window that cracked (entrance tube) + crack lines
        Disc(g, -60, -40, 24, Color.FromArgb(60, 90, 110), a);
        if (crack > 0)
        {
            var r = new Random(4);
            for (int k = 0; k < 7; k++)
            {
                double an = r.NextDouble() * 6.28, l = 20 + 50 * r.NextDouble() * crack;
                Line(g, -60, -40, -60 + Math.Cos(an) * l, -40 + Math.Sin(an) * l, Color.White, 2.5, a * crack);
            }
        }
        g.Restore(st);
    }

    // ---------- airliner silhouette ----------
    static void Airliner(Graphics g, double x, double y, double len, Color c, double a)
    {
        if (a <= 0.01) return;
        var st = Pose(g, x, y, len / 1000.0, 0, 1);
        using (var br = new SolidBrush(A(c, a)))
        {
            using (var p = RoundRect(-500, -40, 1000, 80, 40)) g.FillPath(br, p);
            g.FillPolygon(br, new[] { new PointF(-60, 0), new PointF(-200, 0), new PointF(-320, 40), new PointF(-80, 30) });
            g.FillPolygon(br, new[] { new PointF(-420, -30), new PointF(-500, -170), new PointF(-440, -170), new PointF(-340, -30) });
        }
        g.Restore(st);
    }

    // ---------- the glove with five colour stripes (sunlit zone) ----------
    static readonly Color[] GloveC = { Color.FromArgb(230, 40, 40), Color.FromArgb(255, 140, 20), Color.FromArgb(250, 220, 30), Color.FromArgb(40, 200, 70), Color.FromArgb(40, 110, 245) };
    static readonly double[] GloveDc = { 5, 14, 30, 75, 600 };
    static readonly string[] GloveN = { "RED", "ORANGE", "YELLOW", "GREEN", "BLUE" };
    // returns how much of each colour is left (0..1)
    static double ColorLeft(int i, double d) { return Math.Exp(-Math.Max(0, d) / GloveDc[i]); }
    static void Glove(Graphics g, double x, double y, double s, double d, double t, double a, bool labels)
    {
        if (a <= 0.01) return;
        double amb = Math.Max(0.25, Amb(d));
        Color w = WaterCol(d);
        var st = Pose(g, x, y, s, -8 + 2 * Math.Sin(t * 0.6), 1);
        Color suit = Lerp(w, Color.FromArgb(225, 228, 230), Math.Min(1, amb * 1.1));
        // forearm + hand (white suit glove), fingers curled slightly
        using (var br = new LinearGradientBrush(new RectangleF(-300, -150, 600, 380), A(suit, a), A(Lerp(suit, Color.Black, 0.45), a), 90f))
        {
            using (var p = RoundRect(-120, 60, 460, 260, 90)) g.FillPath(br, p);       // cuff/forearm going off-screen
            using (var p = RoundRect(-260, -110, 360, 230, 90)) g.FillPath(br, p);     // back of the hand
            for (int k = 0; k < 4; k++) using (var p = RoundRect(-330 - (k == 0 ? 10 : 0), -100 + k * 52, 120, 48, 24)) g.FillPath(br, p);
            using (var p = RoundRect(-160, 80, 120, 60, 30)) g.FillPath(br, p);       // thumb
        }
        // the five stripes across the back of the hand
        for (int i = 0; i < 5; i++)
        {
            double left = ColorLeft(i, d);
            Color c = GloveC[i];
            double lum = (c.R * 0.3 + c.G * 0.59 + c.B * 0.11) / 255.0;
            Color grey = Color.FromArgb(B(70 * lum + 20), B(80 * lum + 28), B(95 * lum + 40));
            // what's left of the colour, under blue-green water light
            Color seen = Lerp(Lerp(grey, w, 0.25), Lerp(c, Color.FromArgb(c.R / 2, Math.Min(255, c.G + 20), Math.Min(255, c.B + 40)), 0.25), left);
            seen = Lerp(Color.Black, seen, Math.Min(1, 0.5 + amb * 0.8));
            using (var p = RoundRect(-230 + i * 62, -80, 46, 170, 18)) using (var br = new SolidBrush(A(seen, a))) g.FillPath(br, p);
        }
        g.Restore(st);
        if (labels)
            for (int i = 0; i < 5; i++)
            {
                double left = ColorLeft(i, d), lx = x + (-207 + i * 62) * s, ly = y - 160 * s;
                double gone = 1 - C01((left - 0.08) / 0.2);
                Txt(g, GloveN[i], 22, lx, ly - (i % 2) * 30, gone > 0.5 ? Color.FromArgb(150, 160, 175) : Color.White, a, 0, Head, FontStyle.Bold, 4, Ink, 3);
                if (gone > 0.01) Line(g, lx - 40, ly - (i % 2) * 30, lx - 40 + 80 * gone, ly - (i % 2) * 30, NRed, 4, a);
            }
    }

    // ---------- rising bubbles from the helmet ----------
    static void Bubbles(Graphics g, double t, double a, double x0, double y0, double spread, int seed = 2)
    {
        if (a <= 0.01) return;
        var r = new Random(seed);
        for (int i = 0; i < 40; i++)
        {
            double ph = r.NextDouble(), sp = 0.5 + r.NextDouble() * 0.8, sz = 3 + 14 * Math.Pow(r.NextDouble(), 2);
            double u = (t * sp * 0.35 + ph) % 1.0;
            double x = x0 + (r.NextDouble() - 0.5) * spread + Math.Sin(t * 3 + i) * 10 * u, y = y0 - u * (H + 200);
            using (var pen = new Pen(A(Color.FromArgb(220, 240, 255), a * (1 - u) * 0.8), 2f)) g.DrawEllipse(pen, F(x - sz), F(y - sz), F(2 * sz), F(2 * sz));
            Disc(g, x - sz * 0.35, y - sz * 0.35, sz * 0.25, Color.White, a * (1 - u) * 0.7);
        }
    }
}
