using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 6 creatures: tongue-eating louse, fish mouth, snapper, killifish, heron, snail, crab (with Sacculina),
// salp and the barrel amphipod Phronima. All procedural; nothing graphic or bloody.
public static partial class Ab
{
    static void Blob(Graphics g, PointF[] p, Color light, Color dark, double a, float tension = 0.5f, Color? edge = null, float ew = 4)
    {
        using (var path = new GraphicsPath())
        {
            path.AddClosedCurve(p, tension);
            var b = path.GetBounds(); if (b.Width < 1 || b.Height < 1) return;
            using (var br = new LinearGradientBrush(new RectangleF(b.X - 2, b.Y - 2, b.Width + 4, b.Height + 4), A(light, a), A(dark, a), 90f)) g.FillPath(br, path);
            if (edge.HasValue) using (var pen = new Pen(A(edge.Value, a), ew) { LineJoin = LineJoin.Round }) g.DrawPath(pen, path);
        }
    }
    static PointF P(double x, double y) { return new PointF(F(x), F(y)); }
    // swimming: a wave that runs from the head (still) to the tail (swinging)
    static double Sway(double x, double t, double amp) { double u = C01((470 - x) / 970.0); return amp * u * u * Math.Sin(t - (470 - x) * 0.0062) + amp * 0.07 * Math.Sin(t * 0.37); }
    static PointF[] Swim(double t, double amp, params PointF[] p) { for (int i = 0; i < p.Length; i++) p[i].Y += F(Sway(p[i].X, t, amp)); return p; }
    static void Seg(Graphics g, double x0, double y0, double x1, double y1, Color c, double w, double a)
    {
        using (var pen = new Pen(A(c, a), F(w)) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(pen, F(x0), F(y0), F(x1), F(y1));
    }
    static void Eye2(Graphics g, double x, double y, double r, Color iris, double a)
    {
        Disc(g, x, y, r, Color.FromArgb(10, 10, 14), a); Disc(g, x, y, r * 0.78, iris, a); Disc(g, x + r * 0.08, y, r * 0.42, Color.FromArgb(6, 6, 8), a); Disc(g, x - r * 0.3, y - r * 0.3, r * 0.16, Color.White, a);
    }

    public static bool Menace = false;
    // hooded, glowing, slit-pupilled eye under a heavy brow; side = which way the brow slants
    static void EvilEye(Graphics g, double x, double y, double r, int side, double t, double a)
    {
        Glow(g, x, y, r * 3.2, Color.FromArgb(255, 70, 30), a * (0.55 + 0.15 * Math.Sin(t * 3)));
        Disc(g, x, y, r * 1.15, Color.FromArgb(14, 4, 4), a); Disc(g, x, y, r * 0.88, Color.FromArgb(255, 96, 28), a); Disc(g, x, y, r * 0.48, Color.FromArgb(255, 178, 50), a);
        Seg(g, x, y - r * 0.62, x, y + r * 0.62, Color.FromArgb(12, 2, 2), r * 0.3, a);
        Seg(g, x + side * r * 1.5, y - r * 1.55, x - side * r * 1.25, y - r * 0.3, Color.FromArgb(34, 18, 14), r * 0.7, a);
    }

    // isopod seen from above/front: head up, curled segmented body, seven pairs of hooked legs. s=1 is about 300 px long.
    static void Louse(Graphics g, double x, double y, double s, double rot, double t, double a, double wave = 0)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot)); g.ScaleTransform(F(s), F(s));
        Color shell = Color.FromArgb(238, 226, 200), mid = Color.FromArgb(188, 160, 130), dk = Color.FromArgb(104, 80, 66);
        for (int k = 0; k < 7; k++)
        {
            double yy = -80 + k * 32, wd = 78 - Math.Abs(k - 2.5) * 7, sw = 9 * Math.Sin(t * 7 + k);
            for (int side = -1; side <= 1; side += 2)
            {
                Seg(g, side * wd * 0.8, yy, side * (wd + 40), yy + 10 + sw, mid, 13, a);
                Seg(g, side * (wd + 40), yy + 10 + sw, side * (wd + 34), yy + 40 + sw, mid, 9, a);
                Seg(g, side * (wd + 34), yy + 40 + sw, side * (wd + 14), yy + 46 + sw, dk, 5, a);
            }
        }
        for (int k = 7; k >= 0; k--)
        {
            double yy = -78 + k * 34, wd = (84 - Math.Abs(k - 2.5) * 9) * (1 + 0.035 * Math.Sin(t * 3.1 - k * 0.7)), ht = 30;
            Blob(g, new[] { P(-wd, yy), P(-wd * 0.6, yy - ht), P(wd * 0.6, yy - ht), P(wd, yy), P(wd * 0.55, yy + ht), P(-wd * 0.55, yy + ht) }, shell, mid, a, 0.45f, dk, 3);
            Seg(g, -wd * 0.4, yy - ht * 0.5, wd * 0.1, yy - ht * 0.6, Color.White, 4, a * 0.45);
        }
        Blob(g, new[] { P(-54, -108), P(-30, -148), P(30, -148), P(54, -108), P(0, -84) }, shell, mid, a, 0.55f, dk, 3);
        if (Menace)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                EvilEye(g, side * 24, -118, 14, side, t, a);
                double bite = 5 * Math.Max(0, Math.Sin(t * 5));
                Seg(g, side * 22, -96, side * (16 - bite), -80, Color.FromArgb(60, 34, 24), 8, a); Seg(g, side * (16 - bite), -80, side * (3 + bite), -78, Color.FromArgb(40, 20, 14), 5, a);
            }
        }
        else { Eye2(g, -24, -120, 13, Color.FromArgb(60, 30, 24), a); Eye2(g, 24, -120, 13, Color.FromArgb(60, 30, 24), a); }
        for (int side = -1; side <= 1; side += 2)
        {
            double w = wave * 46 * Math.Sin(t * 5 + side);
            using (var pen = new Pen(A(mid, a), 7) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, side * 20, -142, side * 56, F(-196 - w), side * 100, F(-180 - w * 1.4), side * 126, F(-204 - w * 1.8));
        }
        g.Restore(st);
    }

    // looking straight into a fish's mouth. tongue: 1 healthy .. 0 withered; fallen: how far the dead tongue has dropped; louse: 0..1
    static void Mouth(Graphics g, double t, double cx, double cy, double s, double tongue, double fallen, double a)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(cx), F(cy)); g.ScaleTransform(F(s), F(s));
        double br = 1 + 0.025 * Math.Sin(t * 2.2);
        // head
        Blob(g, new[] { P(-900, -60), P(-640, -520), P(0, -640), P(640, -520), P(900, -60), P(660, 470), P(0, 620), P(-660, 470) }, Color.FromArgb(196, 78, 66), Color.FromArgb(96, 34, 40), a);
        var r = new Random(3);
        for (int i = 0; i < 260; i++) { double x = (r.NextDouble() - 0.5) * 1600, y = (r.NextDouble() - 0.5) * 1100; if (Math.Abs(x) < 560 && Math.Abs(y) < 380) continue; Disc(g, x, y, 5 + 12 * r.NextDouble(), Color.FromArgb(232, 150, 120), a * 0.22); }
        for (int side = -1; side <= 1; side += 2)
        {
            double gx = 15 * Math.Sin(t * 0.7) + 5 * Math.Sin(t * 2.3), gy = 11 * Math.Cos(t * 0.53);
            Disc(g, side * 640, -300, 112, Color.FromArgb(10, 10, 14), a); Disc(g, side * 640, -300, 87, Color.FromArgb(226, 176, 60), a);
            Disc(g, side * 640 + gx, -300 + gy, 47, Color.FromArgb(6, 6, 8), a); Disc(g, side * 640 - 34, -334, 18, Color.White, a);
        }
        // lips and cavity
        Blob(g, new[] { P(-560, -20), P(-380, -340 * br), P(0, -400 * br), P(380, -340 * br), P(560, -20), P(400, 340 * br), P(0, 420 * br), P(-400, 340 * br) }, Color.FromArgb(232, 150, 134), Color.FromArgb(150, 70, 70), a, 0.55f, Color.FromArgb(70, 24, 30), 8);
        Blob(g, new[] { P(-478, -16), P(-322, -282 * br), P(0, -334 * br), P(322, -282 * br), P(478, -16), P(338, 280 * br), P(0, 350 * br), P(-338, 280 * br) }, Color.FromArgb(104, 26, 34), Color.FromArgb(52, 8, 16), a);
        SoftEllipse(g, 0, -40, 330, 240, Color.Black, a);
        for (int k = 1; k <= 4; k++) using (var pen = new Pen(A(Color.FromArgb(150, 60, 66), a * 0.35 * (1 - k / 6.0)), 10)) g.DrawArc(pen, -130 - k * 52, -150 - k * 34, 260 + k * 104, 220 + k * 70, 200, 140);
        // small sharp teeth
        for (int i = 0; i <= 24; i++)
        {
            double u = i / 24.0, an = Math.PI * (1.08 + 0.84 * u), x = Math.Cos(an) * 440, y = Math.Sin(an) * 300 * br - 8, h = 34 + 26 * (i % 3 == 0 ? 1 : 0);
            using (var b = new SolidBrush(A(Color.FromArgb(240, 232, 214), a))) g.FillPolygon(b, new[] { P(x - 13, y), P(x + 13, y), P(x * 0.96, y + h) });
            an = Math.PI * (0.1 + 0.8 * u); x = Math.Cos(an) * 440; y = Math.Sin(an) * 300 * br + 6;
            using (var b = new SolidBrush(A(Color.FromArgb(226, 216, 198), a))) g.FillPolygon(b, new[] { P(x - 12, y), P(x + 12, y), P(x * 0.96, y - h * 0.8) });
        }
        // the tongue
        if (tongue > -0.5)
        {
            var st2 = g.Save();
            g.TranslateTransform(F(fallen * 90), F(130 + fallen * 620)); g.RotateTransform(F(fallen * 52));
            double k = 0.45 + 0.55 * C01(tongue);
            Color l = Lerp(Color.FromArgb(150, 146, 140), Color.FromArgb(246, 146, 152), C01(tongue)), d = Lerp(Color.FromArgb(86, 82, 80), Color.FromArgb(176, 66, 86), C01(tongue));
            Blob(g, new[] { P(-170 * k, 150), P(-130 * k, -40 * k), P(0, -92 * k), P(130 * k, -40 * k), P(170 * k, 150), P(0, 190) }, l, d, a * (1 - C01((fallen - 0.7) / 0.3)), 0.55f);
            Seg(g, 0, -60 * k, 0, 120, d, 9 * k, a * (1 - fallen));
            g.Restore(st2);
        }
        g.Restore(st);
    }

    // reef snapper, side view, head to +x when dir=1
    static void Snapper(Graphics g, double x, double y, double len, int dir, double t, double a, double gillOpen = 0, string face = null, double lookX = 0, double lookY = 0)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(len / 1000.0 * dir), F(len / 1000.0));
        double ph = t * 5.2, amp = 62;
        Color hi = Color.FromArgb(240, 128, 96), lo = Color.FromArgb(150, 52, 56);
        // tail with fin rays
        Blob(g, Swim(ph, amp, P(-330, -20), P(-500, -180), P(-450, 0), P(-500, 180), P(-330, 30)), hi, lo, a, 0.2f);
        for (int k = -4; k <= 4; k++) Seg(g, -350, k * 5 + Sway(-350, ph, amp), -478, k * 36 + Sway(-478, ph, amp), Color.FromArgb(255, 190, 160), 3, a * 0.45);
        // spiny back fin
        Blob(g, Swim(ph, amp, P(-160, -150), P(0, -290), P(200, -200), P(180, -130)), lo, hi, a, 0.35f);
        for (int k = 0; k < 8; k++) Seg(g, -110 + k * 38, -168 + Sway(-110 + k * 38, ph, amp), -60 + k * 34, -255 + k * 8 + Sway(-60 + k * 34, ph, amp), Color.FromArgb(255, 200, 170), 4, a * 0.5);
        Blob(g, Swim(ph, amp, P(-360, 0), P(-270, -90), P(-180, -160), P(-50, -196), P(80, -210), P(330, -140), P(480, 0), P(440, 60), P(300, 140), P(180, 164), P(60, 180), P(-60, 164), P(-180, 130), P(-280, 74)), hi, lo, a, 0.45f, Color.FromArgb(96, 30, 36), 6);
        for (int row = 0; row < 5; row++) for (int col = 0; col < 12; col++) { double sx = -280 + col * 40 + (row % 2) * 20; using (var pen = new Pen(Color.FromArgb(B(70 * a), 255, 200, 170), 3)) g.DrawArc(pen, F(sx), F(-110 + row * 46 + Sway(sx + 18, ph, amp)), 36f, 44f, 300, 120); }
        // lit back, pale belly and the lateral line
        var spine = new PointF[8]; var gleam = new PointF[8];
        for (int k = 0; k < 8; k++) { double sx = -300 + k * 76; spine[k] = P(sx, -34 + Sway(sx, ph, amp) + 10 * Math.Sin(k * 0.5)); gleam[k] = P(sx, -128 + 40 * Math.Pow((k - 4) / 4.0, 2) + Sway(sx, ph, amp)); }
        using (var pen = new Pen(Color.FromArgb(B(120 * a), 120, 40, 44), 5)) g.DrawCurve(pen, spine);
        using (var pen = new Pen(Color.FromArgb(B(80 * a), 255, 236, 220), 20) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawCurve(pen, gleam);
        // gill cover
        var gs = g.Save(); g.TranslateTransform(240, -90); g.RotateTransform(F(-14 * gillOpen)); g.TranslateTransform(-240, 90);
        using (var pen = new Pen(Color.FromArgb(B(235 * a), 84, 22, 30), F(10 + 16 * gillOpen))) g.DrawBezier(pen, 250, -120, 180, -60, 170, 50, 260, 120);
        g.Restore(gs);
        if (face == null) { Eye2(g, 340, -54, 42, Color.FromArgb(240, 190, 70), a); using (var pen = new Pen(Color.FromArgb(B(255 * a), 70, 18, 24), 10)) g.DrawBezier(pen, 478, 8, 430, 36, 390, 40, 350, 26); }
        else SnapperFace(g, face, t, lookX, lookY, a);
        double flap = 34 * Math.Sin(t * 6.4);
        Blob(g, new[] { P(100, 70), P(-30, 178 + flap), P(40, 190 + flap * 0.6), P(150, 140) }, hi, lo, a * 0.85, 0.4f);
        for (int k = 0; k < 4; k++) Seg(g, 108, 92 + k * 9, -4 + k * 18, 176 + flap - k * 6, Color.FromArgb(255, 196, 166), 3, a * 0.45);
        g.Restore(st);
    }

    // an eye that acts: lids, brow and pupil follow the mood. Drawn at (x,y) with radius r.
    static void ActEye(Graphics g, string face, double x, double y, double r, double t, double lookX, double lookY, Color skin, Color line, double a, int side)
    {
        double size = face == "alarm" ? 1.3 : face == "panic" ? 1.45 : face == "curious" ? 1.15 : 1;
        double R = r * size;
        if (face == "pain")
        {
            Disc(g, x, y, R * 1.05, skin, a);
            using (var pen = new Pen(A(line, a), F(r * 0.28)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            { g.DrawLines(pen, new[] { P(x - R * 0.8 * side, y - R * 0.55), P(x + R * 0.35 * side, y), P(x - R * 0.8 * side, y + R * 0.55) }); }
            return;
        }
        double pupil = face == "alarm" ? 0.24 : face == "panic" ? 0.18 : face == "curious" ? 0.58 : face == "happy" ? 0.5 : 0.42;
        double shake = face == "panic" ? r * 0.09 : 0;
        Disc(g, x, y, R, Color.FromArgb(10, 10, 14), a);
        Disc(g, x, y, R * 0.8, face == "alarm" || face == "panic" ? Color.FromArgb(252, 240, 200) : Color.FromArgb(240, 190, 70), a);
        double px = x + lookX * R * 0.34 + shake * Math.Sin(t * 47), py = y + lookY * R * 0.3 + shake * Math.Cos(t * 53);
        for (int i = 0; i < 44; i++) { double an = i * 0.1428 + (i % 3) * 0.03, r1 = R * (pupil + 0.03), r2 = R * (0.68 + 0.09 * (i % 4) / 3.0); Seg(g, px + Math.Cos(an) * r1, py + Math.Sin(an) * r1, x + Math.Cos(an) * r2, y + Math.Sin(an) * r2, i % 2 == 0 ? Color.FromArgb(196, 120, 30) : Color.FromArgb(255, 232, 140), r * 0.028, a * 0.7); }
        Ring(g, x, y, R * 0.76, Color.FromArgb(150, 80, 20), r * 0.07, a * 0.6);
        Disc(g, px, py, R * pupil, Color.FromArgb(6, 6, 8), a);
        Disc(g, px - R * 0.16, py - R * 0.18, R * 0.15, Color.White, a); Disc(g, px + R * 0.18, py + R * 0.14, R * 0.07, Color.White, a * 0.8);
        // upper lid: how far it covers, and its tilt
        double lid = face == "sleepy" ? 0.5 + 0.2 * Math.Sin(t * 1.4) : face == "suspicious" ? 0.45 : face == "sad" ? 0.38 : face == "angry" ? 0.36 : 0;
        double tilt = face == "angry" ? 0.5 * side : face == "sad" ? -0.4 * side : 0;
        if ((t * 0.31) % 1.0 < 0.022 && face != "panic" && face != "alarm")
        {   // a blink: the closed lid, with its crease
            Disc(g, x, y, R * 1.02, skin, a);
            using (var pen = new Pen(A(line, a), F(r * 0.2)) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, F(x - R), F(y), F(x - R * 0.4), F(y + R * 0.45), F(x + R * 0.4), F(y + R * 0.45), F(x + R), F(y));
            return;
        }
        if (lid > 0)
        {
            var st = g.Save(); using (var clip = new GraphicsPath()) { clip.AddEllipse(F(x - R - 2), F(y - R - 2), F(2 * R + 4), F(2 * R + 4)); g.SetClip(clip, CombineMode.Intersect); }
            double edge = y - R + 2 * R * lid;
            using (var br = new SolidBrush(A(skin, a))) g.FillPolygon(br, new[] { P(x - R * 1.3, y - R * 1.4), P(x + R * 1.3, y - R * 1.4), P(x + R * 1.3, edge - tilt * R), P(x - R * 1.3, edge + tilt * R) });
            using (var pen = new Pen(A(line, a), F(r * 0.18))) g.DrawLine(pen, F(x - R * 1.2), F(edge + tilt * R * 0.92), F(x + R * 1.2), F(edge - tilt * R * 0.92));
            g.Restore(st);
        }
        // brow
        double by = y - R - r * (face == "alarm" || face == "panic" ? 0.55 : face == "curious" || face == "happy" ? 0.4 : 0.22);
        double bt = face == "angry" || face == "suspicious" ? 0.45 * side : face == "sad" || face == "panic" ? -0.4 * side : face == "curious" ? -0.18 : 0;
        if (face != "sleepy")
            using (var pen = new Pen(A(line, a), F(r * 0.24)) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, F(x - R * 0.85), F(by + bt * R), F(x - R * 0.3), F(by - R * 0.28 + bt * R * 0.35), F(x + R * 0.3), F(by - R * 0.28 - bt * R * 0.35), F(x + R * 0.85), F(by - bt * R));
    }

    // snapper face in its own 1000-unit space (head to +x)
    static void SnapperFace(Graphics g, string face, double t, double lookX, double lookY, double a)
    {
        Color skin = Color.FromArgb(214, 100, 80), line = Color.FromArgb(70, 18, 24), dark = Color.FromArgb(60, 8, 18);
        double chew = face == "chew" ? Math.Abs(Math.Sin(t * 9)) : 0;
        ActEye(g, face == "chew" ? "happy" : face, 340, -54, 44, t, lookX, lookY, skin, line, a, -1);
        double open = face == "alarm" ? 46 : face == "panic" ? 74 + 8 * Math.Sin(t * 22) : face == "gape" ? 96 : face == "curious" ? 18 : face == "chew" ? 26 * chew : 0;
        if (open > 4)
        {
            Blob(g, new[] { P(492, 6 - open * 0.35), P(430, 14), P(364, 30), P(424, 34 + open * 0.55), P(482, 16 + open) }, dark, dark, a, 0.35f, Color.FromArgb(240, 156, 134), 9);
            Blob(g, new[] { P(404, 38 + open * 0.28), P(440, 28 + open * 0.4), P(466, 22 + open * 0.72), P(430, 36 + open * 0.55) }, Color.FromArgb(246, 146, 152), Color.FromArgb(170, 62, 82), a, 0.5f);
        }
        else
        {
            using (var pen = new Pen(A(line, a), 11) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                if (face == "happy") g.DrawBezier(pen, 478, 2, 446, 50, 392, 52, 352, 16);
                else if (face == "sleepy") g.DrawBezier(pen, 478, 8, 442, 26, 398, 30, 358, 22);
                else if (face == "sad") g.DrawBezier(pen, 476, 22, 440, 14, 396, 22, 356, 46);
                else if (face == "pain" || face == "angry") g.DrawLines(pen, new[] { P(478, 14), P(452, 34), P(428, 14), P(402, 36), P(378, 16), P(354, 34) });
                else g.DrawBezier(pen, 478, 10, 440, 24, 396, 26, 352, 24);
            }
        }
        if (face == "panic" || face == "pain")
            for (int k = 0; k < 4; k++) { double u = (t * 1.6 + k * 0.27) % 1.0; Ring(g, 330 - 60 * k - 70 * u, -150 - 170 * u, 12 + 7 * k % 3, Color.White, 5, (1 - u) * a); }
    }

    static void Coral(Graphics g, double x, double y, double h, Color c, int seed, double t, double a)
    {
        var r = new Random(seed);
        Action<double, double, double, double, int> branch = null;
        branch = (bx, by, ang, len, depth) =>
        {
            double sway = 0.03 * Math.Sin(t * 1.2 + seed + depth), ex = bx + Math.Cos(ang + sway) * len, ey = by + Math.Sin(ang + sway) * len;
            Seg(g, bx, by, ex, ey, c, 4 + depth * 5, a);
            if (depth > 0) { branch(ex, ey, ang - 0.35 - 0.3 * r.NextDouble(), len * 0.74, depth - 1); branch(ex, ey, ang + 0.35 + 0.3 * r.NextDouble(), len * 0.74, depth - 1); }
            else Disc(g, ex, ey, 7, Lerp(c, Color.White, 0.35), a);
        };
        branch(x, y, -Math.PI / 2, h * 0.36, 4);
    }

    // killifish: small, olive back, silver belly; flash = rolled onto its side showing the belly
    static void Killifish(Graphics g, double x, double y, double len, int dir, double rot, double t, double flash, double a)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot)); g.ScaleTransform(F(len / 1000.0 * dir), F(len / 1000.0));
        double ph = t * 8.5, amp = 74;
        Color back = Lerp(Color.FromArgb(130, 140, 80), Color.FromArgb(220, 232, 236), flash), belly = Lerp(Color.FromArgb(196, 202, 190), Color.White, flash);
        Blob(g, Swim(ph, amp, P(-330, -30), P(-500, -140), P(-470, 0), P(-500, 140), P(-330, 40)), back, belly, a * 0.85, 0.3f);
        for (int k = -3; k <= 3; k++) Seg(g, -345, k * 7 + Sway(-345, ph, amp), -482, k * 34 + Sway(-482, ph, amp), Color.FromArgb(90, 100, 60), 4, a * 0.45);
        Blob(g, Swim(ph, amp, P(-90, -128), P(-10, -215), P(110, -168)), back, back, a * 0.8, 0.3f);
        Blob(g, Swim(ph, amp, P(-360, 0), P(-250, -90), P(-140, -130), P(10, -156), P(160, -160), P(420, -90), P(500, 10), P(400, 90), P(140, 160), P(0, 150), P(-150, 110), P(-260, 66)), back, belly, a, 0.5f, Color.FromArgb(60, 70, 50), 7);
        for (int k = 0; k < 9; k++) { double sx = -250 + k * 55; Seg(g, sx, -90 + Sway(sx, ph, amp), sx + 10, 60 + Sway(sx + 10, ph, amp), Color.FromArgb(70, 80, 50), 14, a * 0.35 * (1 - flash)); }
        Seg(g, -260, -78 + Sway(-260, ph, amp), 250, -112 + Sway(250, ph, amp), Color.White, 12, a * 0.2);
        double fl = 26 * Math.Sin(t * 7);
        Blob(g, new[] { P(150, 40), P(40, 132 + fl), P(110, 140 + fl * 0.5), P(210, 80) }, back, belly, a * 0.75, 0.4f);
        Eye2(g, 350, -48, 46, Color.FromArgb(200, 190, 120), a);
        Seg(g, 495, 12, 440, 26, Color.FromArgb(50, 56, 40), 10, a);
        g.Restore(st);
        if (flash > 0.2) SoftEllipse(g, x, y, len * 0.7, len * 0.4, Color.FromArgb(235, 250, 255), 0.75 * flash * a);
    }

    // heron: neck and spear beak; strike 0..1 drives the head down to (tx,ty)
    static void Heron(Graphics g, double x, double y, double s, double strike, double tx, double ty, double a, bool legs = true)
    {
        if (a <= 0.01) return;
        Color body = Color.FromArgb(118, 132, 150), dk = Color.FromArgb(52, 62, 76);
        if (legs) { Seg(g, x - 40 * s, y, x - 55 * s, y + 560 * s, dk, 15 * s, a); Seg(g, x + 50 * s, y, x + 74 * s, y + 560 * s, dk, 15 * s, a); }
        Blob(g, new[] { P(x - 230 * s, y + 40 * s), P(x - 80 * s, y - 100 * s), P(x + 130 * s, y - 70 * s), P(x + 150 * s, y + 30 * s), P(x - 40 * s, y + 80 * s) }, body, dk, a);
        double idle = (1 - strike) * s, hx = Mix(x + 300 * s, tx, strike) + 14 * idle * Math.Sin(curT * 0.9), hy = Mix(y - 330 * s, ty, strike) + 9 * idle * Math.Sin(curT * 1.3 + 1);
        using (var pen = new Pen(A(body, a), F(42 * s)) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, F(x + 110 * s), F(y - 40 * s), F(x + 330 * s), F(y - 40 * s), F(Mix(x + 80 * s, hx - 90 * s, strike)), F(Mix(y - 330 * s, hy - 230 * s, strike)), F(hx), F(hy));
        double an = Mix(0.25, Math.Atan2(ty - (y - 100 * s), tx - (x + 200 * s)), strike);
        var tip = P(hx + Math.Cos(an) * 240 * s, hy + Math.Sin(an) * 240 * s);
        double nx = -Math.Sin(an), ny = Math.Cos(an);
        using (var b = new SolidBrush(A(Color.FromArgb(232, 180, 60), a))) g.FillPolygon(b, new[] { P(hx + nx * 30 * s, hy + ny * 30 * s), tip, P(hx - nx * 30 * s, hy - ny * 30 * s) });
        Disc(g, hx, hy, 40 * s, body, a); Eye2(g, hx + Math.Cos(an) * 12 * s - nx * 10 * s, hy + Math.Sin(an) * 12 * s - ny * 10 * s, 14 * s, Color.FromArgb(255, 200, 40), a);
        Seg(g, hx - Math.Cos(an) * 20 * s, hy - Math.Sin(an) * 20 * s - 28 * s, hx - Math.Cos(an) * 130 * s, hy - Math.Sin(an) * 130 * s - 48 * s, dk, 8 * s, a);
    }

    static void Snail(Graphics g, double x, double y, double s, double a)
    {
        Blob(g, new[] { P(x - 90 * s, y + 36 * s), P(x - 20 * s, y + 20 * s), P(x + 90 * s, y + 30 * s), P(x + 70 * s, y + 55 * s), P(x - 80 * s, y + 55 * s) }, Color.FromArgb(190, 180, 150), Color.FromArgb(110, 100, 80), a);
        Blob(g, new[] { P(x - 70 * s, y + 30 * s), P(x - 50 * s, y - 50 * s), P(x + 20 * s, y - 100 * s), P(x + 40 * s, y - 20 * s), P(x + 20 * s, y + 34 * s) }, Color.FromArgb(168, 128, 86), Color.FromArgb(82, 56, 40), a, 0.4f, Color.FromArgb(60, 40, 26), 3);
        for (int k = 0; k < 4; k++) Seg(g, x - 58 * s + k * 16 * s, y + 14 * s - k * 22 * s, x + 26 * s, y - 2 * s - k * 22 * s, Color.FromArgb(70, 46, 30), 3 * s, a * 0.7);
        Seg(g, x + 66 * s, y + 30 * s, x + 90 * s, y - 14 * s, Color.FromArgb(150, 140, 110), 6 * s, a); Disc(g, x + 90 * s, y - 16 * s, 6 * s, Color.Black, a);
    }

    // shore crab, front view. ghost = see-through shell (for the root view); sac = size of the Sacculina externa; groom 0..1
    static void Crab(Graphics g, double x, double y, double s, double t, double walk, double ghost, double sac, double groom, double a, double raise = 0)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y + 7 * s * Math.Sin(t * 2.1))); g.ScaleTransform(F(s), F(s * (1 + 0.012 * Math.Sin(t * 2.1 + 1))));
        Color hi = Color.FromArgb(136, 150, 86), lo = Color.FromArgb(58, 66, 38);
        double sh = a * (1 - 0.72 * ghost);
        using (var b = new SolidBrush(Color.FromArgb(B(90 * a), 0, 0, 0))) g.FillEllipse(b, -430, 170, 860, 90);
        for (int side = -1; side <= 1; side += 2)
            for (int k = 0; k < 4; k++)
            {
                double ph = walk * Math.Sin(t * 8 + k * 1.7 + side), bx = side * (190 + k * 14), by = 10 + k * 34;
                double mx = side * (360 + k * 24), my = -40 + k * 44 - 26 * ph, ex = side * (430 + k * 8), ey = 130 + k * 34;
                Seg(g, bx, by, mx, my, lo, 34 - k * 3, sh); Seg(g, mx, my, ex, ey, hi, 24 - k * 2, sh); Seg(g, ex, ey, ex + side * 16, ey + 46, lo, 10, sh);
            }
        for (int side = -1; side <= 1; side += 2)
        {
            double cx = Mix(side * 310, side * 100, groom) + side * 14 * Math.Sin(t * 5 + side) * groom, cy = Mix(70, 190, groom) + 18 * Math.Sin(t * 7 + side * 2) * groom - raise * (230 + 40 * Math.Sin(t * 6 + side));
            Seg(g, side * 190, -20, side * 330, -60 - raise * 90, lo, 62, sh); Seg(g, side * 330, -60 - raise * 90, cx, cy, hi, 56, sh);
            double open = 0.5 + 0.5 * Math.Sin(t * 2.5 + side);
            Blob(g, new[] { P(cx - 70, cy - 30), P(cx, cy - 72), P(cx + 70, cy - 30), P(cx + 20, cy + 10), P(cx - 40, cy + 20) }, hi, lo, sh, 0.5f, Color.FromArgb(40, 46, 24), 5);
            Seg(g, cx - side * 40, cy, cx - side * (80 + 20 * open), cy + 70, lo, 26, sh); Seg(g, cx - side * 4, cy + 14, cx - side * (30 - 20 * open), cy + 82, hi, 22, sh);
        }
        Blob(g, new[] { P(-250, -30), P(-170, -140), P(-60, -112), P(0, -128), P(60, -112), P(170, -140), P(250, -30), P(180, 110), P(0, 160), P(-180, 110) }, hi, lo, sh, 0.35f, ghost > 0.3 ? Color.FromArgb(180, 220, 190) : Color.FromArgb(38, 44, 22), 7);
        var r = new Random(14);
        for (int i = 0; i < 80; i++) Disc(g, -210 + 420 * r.NextDouble(), -90 + 200 * r.NextDouble(), 4 + 7 * r.NextDouble(), Color.FromArgb(176, 188, 120), sh * 0.4);
        for (int side = -1; side <= 1; side += 2) { Seg(g, side * 76, -112, side * 96, -182, hi, 22, a); Eye2(g, side * 98, -192, 26, Color.FromArgb(40, 40, 34), a); }
        for (int k = 0; k < 4; k++) Seg(g, -70 + k * 12, 66 + k * 24, 70 - k * 12, 66 + k * 24, lo, 5, sh);
        if (sac > 0)
        {
            double w = 175 * sac, h = 112 * sac, yy = 178 + 3 * Math.Sin(t * 2);
            Blob(g, new[] { P(-w, yy), P(-w * 0.7, yy - h * 0.7), P(0, yy - h * 0.45), P(w * 0.7, yy - h * 0.7), P(w, yy), P(w * 0.6, yy + h * 0.8), P(0, yy + h), P(-w * 0.6, yy + h * 0.8) }, Color.FromArgb(252, 214, 100), Color.FromArgb(180, 126, 34), a, 0.5f, Color.FromArgb(120, 80, 20), 5);
            Disc(g, -w * 0.4, yy - h * 0.2, 16 * sac, Color.FromArgb(255, 246, 200), a * 0.8);
        }
        g.Restore(st);
    }

    // Sacculina's root threads, grown from the entry point to fraction k. Coordinates in crab space.
    static void Roots(Graphics g, double x, double y, double s, double k, double t, double a)
    {
        if (a <= 0.01 || k <= 0) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(s), F(s));
        var targets = new[] { P(-420, 140), P(-440, 250), P(-300, -90), P(-100, -190), P(100, -190), P(300, -90), P(440, 250), P(420, 140), P(-150, 90), P(160, 80), P(0, 150), P(-330, 40), P(330, 40) };
        var r = new Random(8);
        SoftEllipse(g, 0, 60, 120, 90, Color.FromArgb(255, 220, 130), a * 0.8);
        foreach (var e in targets)
        {
            double sx = 0, sy = 60, c1x = sx + (e.X - sx) * 0.3 + (r.NextDouble() - 0.5) * 150, c1y = sy + (e.Y - sy) * 0.3 + (r.NextDouble() - 0.5) * 150, c2x = sx + (e.X - sx) * 0.7 + (r.NextDouble() - 0.5) * 120, c2y = sy + (e.Y - sy) * 0.7 + (r.NextDouble() - 0.5) * 120;
            double px = sx, py = sy; int n = 40;
            for (int i = 1; i <= n * C01(k * (0.85 + 0.3 * r.NextDouble())); i++)
            {
                double u = i / (double)n, v = 1 - u;
                double qx = v * v * v * sx + 3 * v * v * u * c1x + 3 * v * u * u * c2x + u * u * u * e.X, qy = v * v * v * sy + 3 * v * v * u * c1y + 3 * v * u * u * c2y + u * u * u * e.Y;
                Seg(g, px, py, qx, qy, Color.FromArgb(255, 226, 150), 13 * (1 - u) + 3, a * 0.9);
                if (i % 7 == 3) { double an = r.NextDouble() * 6.28; Seg(g, qx, qy, qx + Math.Cos(an) * 46, qy + Math.Sin(an) * 46, Color.FromArgb(255, 214, 130), 3, a * 0.7); }
                if (i % 9 == 5) Disc(g, qx, qy, 4 + 3 * Math.Sin(t * 4 - i * 0.6), Color.White, a * 0.7);
                px = qx; py = qy;
            }
        }
        g.Restore(st);
    }

    // salp: a clear barrel with muscle bands and an orange gut; eaten 0..1 empties it
    static void Salp(Graphics g, double x, double y, double w, double h, double rot, double t, double eaten, double a)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot));
        double p = 1 + 0.03 * Math.Sin(t * 2.4);
        var pts = new[] { P(-w / 2, -h * 0.36 * p), P(-w * 0.2, -h / 2 * p), P(w * 0.2, -h / 2 * p), P(w / 2, -h * 0.36 * p), P(w * 0.53, 0), P(w / 2, h * 0.36 * p), P(w * 0.2, h / 2 * p), P(-w * 0.2, h / 2 * p), P(-w / 2, h * 0.36 * p), P(-w * 0.53, 0) };
        using (var path = new GraphicsPath())
        {
            path.AddClosedCurve(pts, 0.5f);
            using (var br = new SolidBrush(Color.FromArgb(B(34 * a), 170, 215, 255))) g.FillPath(br, path);
            using (var pen = new Pen(Color.FromArgb(B(60 * a), 170, 220, 255), 22)) g.DrawPath(pen, path);
            using (var pen = new Pen(Color.FromArgb(B(215 * a), 200, 235, 255), 4)) g.DrawPath(pen, path);
        }
        for (int k = -2; k <= 2; k++) using (var pen = new Pen(Color.FromArgb(B(90 * a), 190, 225, 255), 5)) g.DrawArc(pen, F(k * w * 0.17 - w * 0.06), F(-h * 0.47), F(w * 0.12), F(h * 0.94), 270, 180);
        using (var pen = new Pen(Color.FromArgb(B(170 * a), 210, 240, 255), 4)) { g.DrawEllipse(pen, F(-w * 0.55), F(-h * 0.2), F(w * 0.07), F(h * 0.4)); g.DrawEllipse(pen, F(w * 0.48), F(-h * 0.2), F(w * 0.07), F(h * 0.4)); }
        double gut = 1 - C01(eaten);
        if (gut > 0.02) { SoftEllipse(g, -w * 0.18, h * 0.14, w * 0.26 * gut, h * 0.3 * gut, Color.FromArgb(255, 150, 60), a); Disc(g, -w * 0.18, h * 0.14, h * 0.13 * gut, Color.FromArgb(230, 130, 60), a * 0.9); }
        g.Restore(st);
    }

    // Phronima: glassy amphipod with a huge upward pair of eyes, hooked claws and curled tail; head to +x
    static void Phronima(Graphics g, double x, double y, double s, double rot, double t, double a, double glow = 1)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot)); g.ScaleTransform(F(s), F(s));
        Color shell = Color.FromArgb(214, 232, 240), dk = Color.FromArgb(104, 140, 168);
        for (int k = 0; k < 5; k++)
        {
            double bx = 60 - k * 52, sw = 26 * Math.Sin(t * 6 + k * 1.3);
            Seg(g, bx, 30, bx + 20 + sw, 124, dk, 14, a * 0.9); Seg(g, bx + 20 + sw, 124, bx + 66 + sw, 160, shell, 10, a * 0.9);
            Seg(g, bx + 66 + sw, 160, bx + 92 + sw, 138, shell, 6, a); Seg(g, bx + 66 + sw, 160, bx + 96 + sw, 172, shell, 6, a);
        }
        for (int k = 6; k >= 0; k--)
        {
            double cx = 70 - k * 50, cy = 34 * Math.Pow(k / 6.0, 2) * 2, rx = 44 - k * 2.5, ry = 56 - k * 4.5;
            Blob(g, new[] { P(cx - rx, cy), P(cx, cy - ry), P(cx + rx, cy), P(cx, cy + ry * 0.8) }, shell, dk, a * 0.78, 0.7f, Color.FromArgb(235, 248, 255), 3);
        }
        Blob(g, new[] { P(80, -60), P(130, -130), P(220, -120), P(262, -40), P(220, 42), P(110, 40) }, shell, dk, a * 0.85, 0.5f, Color.FromArgb(235, 248, 255), 4);
        // the huge eyes: dense dark red retinas under a clear dome
        if (glow > 0) SoftEllipse(g, 180, -80, 150, 130, Color.FromArgb(255, 90, 70), 0.45 * glow * a);
        Disc(g, 178, -80, 56, Color.FromArgb(235, 245, 255), a * 0.55); Disc(g, 182, -78, 36, Color.FromArgb(150, 30, 36), a); Disc(g, 186, -80, 15, Color.FromArgb(24, 4, 8), a); Disc(g, 160, -100, 10, Color.White, a);
        Disc(g, 232, 0, 20, Color.FromArgb(150, 30, 36), a); Disc(g, 226, -7, 5, Color.White, a);
        for (int side = 0; side < 2; side++) { double sw = 12 * Math.Sin(t * 3 + side * 2); Seg(g, 180, 20, 290, 80 + side * 40 + sw, shell, 17, a); Seg(g, 290, 80 + side * 40 + sw, 350, 56 + side * 52 + sw, shell, 11, a); Seg(g, 350, 56 + side * 52 + sw, 340, 100 + side * 40 + sw, dk, 8, a); }
        Seg(g, -230, 70, -300, 126, shell, 12, a); Seg(g, -300, 126, -346, 104, shell, 7, a); Seg(g, -300, 126, -330, 158, shell, 7, a);
        g.Restore(st);
    }

    // ominous edge shading, drawn as soft dark pools in the corners (no banding)
    static void Creep(Graphics g, double a)
    {
        if (a <= 0.01) return;
        var nc = NoCam(g);
        foreach (var x in new[] { 0.0, (double)W }) foreach (var y in new[] { 0.0, (double)H }) SoftEllipse(g, x, y, W * 0.5, H * 0.55, Color.Black, a);
        g.Restore(nc);
    }
}
