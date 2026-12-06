using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Vertical "ABOVE" Shorts (1080x1920): layered, deep-parallax space scenes. Scene names start with "v_".
public static partial class Ab
{
    // ---------- depth tools ----------
    // 3D star field flying toward the camera. speed in depth-units/s; streak = motion-blur length factor.
    static void StarTunnel(Graphics g, double t, double speed, double a, double cx, double cy, double streak = 1)
    {
        if (a <= 0.01) return;
        var r = new Random(808);
        double travel = t * speed;
        for (int i = 0; i < 700; i++)
        {
            double sx = (r.NextDouble() - 0.5) * 2600, sy = (r.NextDouble() - 0.5) * 3400, z0 = r.NextDouble() * 1000;
            double z = 1000 - ((z0 + travel) % 1000); if (z < 8) continue;
            double f = 600.0 / z, x = cx + sx * f, y = cy + sy * f;
            if (x < -50 || x > W + 50 || y < -50 || y > H + 50) continue;
            double zPrev = z + speed / 30.0 * streak, fp = 600.0 / zPrev, xp = cx + sx * fp, yp = cy + sy * fp;
            double br = Math.Sqrt(C01(1 - z / 1000)) * a, w = Math.Max(1.4, 5.0 * (1 - z / 1000));
            Color c = i % 7 == 0 ? Color.FromArgb(255, 210, 160) : i % 3 == 0 ? Color.FromArgb(180, 210, 255) : Color.White;
            if (Math.Abs(x - xp) + Math.Abs(y - yp) > 2) Line(g, xp, yp, x, y, c, w, br);
            else Disc(g, x, y, w * 0.7, c, br);
        }
    }
    // backdrop that covers a tall frame: gradient, nebula, tiled star layers with parallax (px,py)
    static void VSpace(Graphics g, double t, double px, double py, string neb, double nebA, double starA)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(3, 5, 14), Color.FromArgb(12, 8, 30), 90f)) g.FillRectangle(br, 0, 0, W, H);
        Bitmap nb = neb == "warm" ? Nebula("warm", Color.FromArgb(200, 90, 60), Color.FromArgb(240, 170, 90), 31, 0.45)
                  : neb == "red" ? Nebula("red", Color.FromArgb(170, 30, 40), Color.FromArgb(240, 110, 60), 77, 0.5)
                  : neb == "violet" ? Nebula("violet", Color.FromArgb(110, 70, 200), Color.FromArgb(220, 90, 160), 57, 0.5)
                  : Nebula("teal", Color.FromArgb(40, 120, 170), Color.FromArgb(150, 80, 190), 11, 0.5);
        if (!RealBackdrop(g, neb, px, py, 1, Math.Min(1, nebA * 1.1)))
            Sprite(g, nb, W / 2.0 - px * 0.1, H / 2.0 - py * 0.1, H * 1.9, H * 1.07, 90, Color.White, nebA);   // rotated to fill the tall frame
        if (starsA == null) { starsA = StarLayer(3, 2600, 0.5, 1.3, 0.75); starsB = StarLayer(9, 260, 0.9, 2.4, 1.0); }
        TileLayer(g, starsA, px * 0.25, py * 0.25, starA);
        TileLayer(g, starsB, px * 0.55, py * 0.55, starA);
    }
    static void TileLayer(Graphics g, Bitmap b, double ox, double oy, double a)
    {
        double w = b.Width, h = b.Height;
        double x0 = -((ox % w) + w) % w, y0 = -((oy % h) + h) % h;
        for (double x = x0; x < W; x += w) for (double y = y0; y < H; y += h) Sprite(g, b, x + w / 2, y + h / 2, w, h, 0, Color.White, a);
    }
    static void BigStar(Graphics g, double x, double y, double size, Color c, double a, double t)
    {
        double tw = 1 + 0.06 * Math.Sin(t * 3);
        Glow(g, x, y, size * 9 * tw, c, a * 0.35);
        Glow(g, x, y, size * 3.5, c, a * 0.8);
        Glow(g, x, y, size * 1.3, Color.White, a);
        for (int k = 0; k < 3; k++) Sprite(g, SpikeBmp(), x, y, size * 30, size * 1.4, 30 + 60 * k, c, a * 0.9);
        Sprite(g, SpikeBmp(), x, y, size * 14, size * 0.9, 90, Color.White, a * 0.6);
    }
    // a living star: corona, limb-darkened body, boiling granulation, prominences
    static void LiveStar(Graphics g, double x, double y, double r, Color hot, Color limb, double a, double t, int seed)
    {
        Glow(g, x, y, r * 3.2, limb, a * 0.45);
        Glow(g, x, y, r * 1.7, hot, a * 0.6);
        var rnd = new Random(seed);
        for (int i = 0; i < 9; i++)   // prominences: arcs lifting off the limb
        {
            double an = rnd.NextDouble() * 6.283 + t * 0.05, h = r * (0.12 + 0.2 * rnd.NextDouble()) * (0.7 + 0.3 * Math.Sin(t * 1.3 + i));
            double cx = x + (r + h * 0.3) * Math.Cos(an), cy = y + (r + h * 0.3) * Math.Sin(an);
            Sprite(g, GlowBmp(), cx, cy, h * 2.2, h * 0.9, an * 57.3 + 90, limb, a * 0.7);
        }
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(F(x - r), F(y - r), F(2 * r), F(2 * r));
            using (var br = new PathGradientBrush(p) { CenterColor = A(hot, a), SurroundColors = new[] { A(limb, a) }, FocusScales = new PointF(0.45f, 0.45f) }) g.FillPath(br, p);
        }
        for (int i = 0; i < 160; i++)   // granulation cells drifting and flickering
        {
            double rr = r * 0.92 * Math.Sqrt(rnd.NextDouble()), an = rnd.NextDouble() * 6.283 + t * 0.04;
            double px = x + rr * Math.Cos(an), py = y + rr * Math.Sin(an), sz = r * (0.05 + 0.07 * rnd.NextDouble());
            double fl = 0.5 + 0.5 * Math.Sin(t * (1.5 + rnd.NextDouble() * 2) + i);
            Glow(g, px, py, sz, i % 3 == 0 ? limb : Color.White, a * 0.25 * fl * (1 - rr / r * 0.6));
        }
    }
    static void ClusterBall(Graphics g, double x, double y, double r, double a, int seed)
    {
        var rnd = new Random(seed);
        Glow(g, x, y, r * 1.5, Color.FromArgb(255, 200, 130), a * 0.5);
        for (int i = 0; i < 900; i++)
        {
            double rr = r * Math.Pow(rnd.NextDouble(), 1.6), an = rnd.NextDouble() * 6.283, sz = 1.4 + 5 * Math.Pow(rnd.NextDouble(), 3) * r / 300;
            double px = x + rr * Math.Cos(an), py = y + rr * Math.Sin(an);
            Color c = rnd.NextDouble() < 0.35 ? Color.FromArgb(170, 205, 255) : Color.FromArgb(255, 228, 170);
            if (sz > 3.5) Glow(g, px, py, sz * 3, c, a * 0.5);
            Disc(g, px, py, sz, c, a * 0.95);
        }
    }
    static void TopHook(Graphics g, string l1, string l2, double t0, double lt, double a, Color c2)
    {
        if (a <= 0.01) return;
        double sc = Back(Lin(lt, t0, t0 + 0.3));
        var st = NoCam(g); g.TranslateTransform(W / 2f, F(H * 0.13)); g.ScaleTransform(F(Math.Max(0.01, sc)), F(Math.Max(0.01, sc)));
        if (!string.IsNullOrEmpty(l1)) ThumbText(g, l1, 96, 0, -62, Color.White, 0, 900);
        ThumbText(g, l2, 120, 0, string.IsNullOrEmpty(l1) ? 0 : 70, c2, 0, 900);
        g.Restore(st);
    }

    static bool SpaceShort(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        switch (s)
        {
            case "v_hook":
            {
                double tb = c.Cue("boom", c.Dur * 0.75);
                double slow = Math.Exp(-lt * 1.1);                       // rush in, then settle
                VSpace(g, t, 0, lt * 40, "teal", 0.55, 1);
                StarTunnel(g, t, 60 + 1400 * slow, 1, W / 2.0, H * 0.48, 1.6);
                double grow = EOut(Lin(lt, 0, 2.4));
                Glow(g, W / 2.0, H * 0.48, 900 * slow, Color.FromArgb(120, 170, 255), 0.25 * slow);    // warp glow at the vanishing point
                Sprite(g, GlowBmp(), W / 2.0, H * 0.48 + 120, 1500 * grow, 260 * grow, -8, Color.FromArgb(255, 150, 70), 0.35 * grow);   // the Sunrise Arc behind
                BigStar(g, W / 2.0, H * 0.48, 10 + 14 * grow, StarBlue, 1, t);
                if (lt < 0.25) using (var br = new SolidBrush(Color.FromArgb(B(255 * (1 - lt / 0.25) * 0.8), 220, 235, 255))) g.FillRectangle(br, 0, 0, W, H);   // flash-in
                double rk = Back(Lin(lt, tb, tb + 0.3));
                if (lt > tb) using (var p = new Pen(Color.FromArgb(255, 240, 40, 40), 14f)) { double rr = 230 * rk; g.DrawEllipse(p, F(W / 2.0 - rr), F(H * 0.48 - rr), F(2 * rr), F(2 * rr)); }
                TopHook(g, "THE FARTHEST STAR", "EVER SEEN", 0, lt, 1 - Lin(lt, tb - 0.15, tb), Color.FromArgb(255, 215, 40));
                TopHook(g, "", "NOT A STAR?", tb, lt, Lin(lt, tb, tb + 0.1), Color.FromArgb(255, 70, 60));
                return true;
            }
            case "v_light":
            {
                // camera rides the photon down from Earendel (top) past the Sun and Earth forming
                double k = EInOut(Lin(lt, 0.2, c.Dur));
                double cam = Mix(0, 2600, k);
                VSpace(g, t, 0, cam, "violet", 0.45, 1);
                double sy = H * 0.12 - cam * 0.35;
                BigStar(g, W / 2.0, sy, 10, StarBlue, 1, t);
                // the beam
                double py = H * 0.5;
                Line(g, W / 2.0, sy, W / 2.0, py, StarBlue, 6, 0.6);
                for (int q = 0; q < 10; q++) Glow(g, W / 2.0, py - q * 30, 40 - q * 3, StarBlue, (1 - q / 10.0));
                Glow(g, W / 2.0, py, 120, StarBlue, 0.6);
                // the Sun and Earth appear far below and rise past
                double sunY = H * 1.6 - cam * 0.9, earthY = H * 2.1 - cam * 0.9;
                Sun(g, W * 0.27, sunY, 130, 1, t); Txt(g, "OUR SUN FORMS", 84, W * 0.27, sunY + 210, Gold, 1, 0, Head, FontStyle.Bold, 3, Ink, 3);
                Earth(g, W * 0.73, earthY, 110, 1); Txt(g, "EARTH FORMS", 84, W * 0.73, earthY + 185, Color.FromArgb(150, 210, 255), 1, 0, Head, FontStyle.Bold, 3, Ink, 3);
                // count-up number
                double tn = c.Cue("slam", 0.8), kc = EOut(Lin(lt, tn, tn + 0.9));
                if (lt > tn - 0.05)
                {
                    var st = g.Save(); g.TranslateTransform(W / 2f, F(H * 0.13)); double sc = Back(Lin(lt, tn, tn + 0.3)); g.ScaleTransform(F(sc), F(sc));
                    ThumbText(g, (12.9 * kc).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), 220, 0, -40, Color.FromArgb(255, 215, 40), 0, 1000);
                    ThumbText(g, "BILLION YEARS", 90, 0, 110, Color.White, 0, 1000);
                    g.Restore(st);
                }
                return true;
            }
            case "v_lens":
            {
                VSpace(g, t, lt * 20, lt * 30, "teal", 0.5, 1);
                double rot = lt * 2.5, zoom = 1 + 0.12 * lt / c.Dur;
                var st = g.Save(); g.TranslateTransform(W / 2f, H * 0.5f); g.RotateTransform(F(rot)); g.ScaleTransform(F(zoom), F(zoom)); g.TranslateTransform(-W / 2f, -H * 0.5f);
                // galaxy cluster at three depths (parallax drift)
                var r = new Random(77);
                for (int layer = 0; layer < 3; layer++)
                    for (int i = 0; i < 26; i++)
                    {
                        double gx = W / 2.0 + (r.NextDouble() - 0.5) * 760 + lt * (layer - 1) * 25, gy = H * 0.5 + (r.NextDouble() - 0.5) * 760;
                        double sz = (12 + 36 * Math.Pow(r.NextDouble(), 2)) * (0.6 + 0.4 * layer);
                        Sprite(g, GlowBmp(), gx, gy, sz * 3, sz * 2.4, r.NextDouble() * 180, Color.FromArgb(255, 230, 190), 0.15 + 0.1 * layer);
                        Sprite(g, EllBmp(), gx, gy, sz * 1.6, sz * 1.2, r.NextDouble() * 180, Color.FromArgb(255, 235, 200), 0.6 + 0.2 * layer);
                    }
                Glow(g, W / 2.0, H * 0.5, 420, Color.FromArgb(255, 220, 170), 0.25);
                g.Restore(st);
                // light paths: star (top) bends round the cluster to us (bottom)
                double ra = Lin(lt, 0.6, 1.6);
                BigStar(g, W / 2.0, H * 0.08, 8, StarBlue, 1, t);
                for (int sgn = -1; sgn <= 1; sgn += 2)
                {
                    var pts = new List<PointF>();
                    for (double u = 0; u <= 1.0001; u += 0.02) pts.Add(new PointF(F(W / 2.0 + sgn * 430 * Math.Sin(Math.PI * u) * (0.8 + 0.2 * Math.Sin(Math.PI * u))), F(Mix(H * 0.08, H * 0.92, u))));
                    using (var p = new Pen(A(StarBlue, ra * 0.3), 16f)) g.DrawLines(p, pts.ToArray());
                    using (var p = new Pen(A(Color.White, ra), 4f)) g.DrawLines(p, pts.ToArray());
                    for (int q = 0; q < 3; q++) { int idx = (int)(((t * 0.4 + q / 3.0) % 1) * (pts.Count - 1)); Glow(g, pts[idx].X, pts[idx].Y, 30, StarBlue, ra); }
                }
                Earth(g, W / 2.0, H * 0.92, 60, 1);
                double ma = Lin(lt, c.Cue("shimmer", 4), c.Cue("shimmer", 4) + 0.3);
                TopHook(g, "A GALAXY CLUSTER", "BENT ITS LIGHT", c.Cue("whoosh", 1), lt, Lin(lt, c.Cue("whoosh", 1), c.Cue("whoosh", 1) + 0.1) * (1 - ma), Cold);
                TopHook(g, "NATURE'S", "MAGNIFYING GLASS", c.Cue("shimmer", 4), lt, ma, Color.FromArgb(255, 215, 40));
                return true;
            }
            case "v_ghost":
            {
                double tb = c.Cue("boom", c.Dur * 0.5), td = c.Cue("drop", c.Dur * 0.8);
                VSpace(g, t, 0, lt * 20, "red", 0.4 + 0.3 * Lin(lt, tb, tb + 2), 1);
                StarTunnel(g, t, 25, 0.6, W / 2.0, H * 0.5, 1);
                bool alive = lt < tb;
                double cy0 = H * 0.47;
                if (alive)
                {
                    // the star swells and reddens, pulsing unstably as it nears the end
                    double sw = SmT(lt, 0, tb), pulse = 1 + 0.04 * sw * Math.Sin(lt * (6 + 14 * sw));
                    double rr = (200 + 230 * sw) * pulse;
                    LiveStar(g, W / 2.0, cy0, rr, Lerp(Color.FromArgb(235, 245, 255), Color.FromArgb(255, 220, 160), sw), Lerp(Color.FromArgb(110, 160, 255), Color.FromArgb(230, 70, 40), sw), 1, t, 31);
                    double sk = Lin(lt, tb - 0.35, tb);   // implosion: snap inward just before the boom
                    if (sk > 0) Glow(g, W / 2.0, cy0, rr * (1 - sk) + 40, Color.White, sk);
                }
                else
                {
                    double e = EOut(Lin(lt, tb, tb + 1.4)), e2 = EOut(Lin(lt, tb, tb + 6));
                    // supernova remnant: a glowing shell of gas knots that keeps expanding
                    var rnd = new Random(5);
                    for (int i = 0; i < 260; i++)
                    {
                        double an = rnd.NextDouble() * 6.283, rr = (160 + 520 * e2) * (0.85 + 0.25 * rnd.NextDouble());
                        double px = W / 2.0 + rr * Math.Cos(an), py = cy0 + rr * Math.Sin(an) * 0.95, sz = 18 + 40 * rnd.NextDouble();
                        Color cc = i % 3 == 0 ? Color.FromArgb(90, 220, 230) : i % 3 == 1 ? Color.FromArgb(240, 80, 70) : Color.FromArgb(255, 170, 90);
                        Glow(g, px, py, sz, cc, 0.35 * Lin(lt, tb, tb + 0.4));
                    }
                    Ring(g, W / 2.0, cy0, 200 + 1000 * e, Color.FromArgb(255, 230, 200), 26 * (1 - e) + 2, 1 - e);
                    Ring(g, W / 2.0, cy0, 120 + 600 * e, Color.FromArgb(255, 160, 120), 14 * (1 - e) + 2, 1 - e);
                    Glow(g, W / 2.0, cy0, 700 * (1 - e) + 50, Color.White, 1 - e);
                    // what's left: a faint ghost image where the star was
                    double gh = Lin(lt, td - 0.2, td + 0.6);
                    Ring(g, W / 2.0, cy0, 200, Color.FromArgb(200, 215, 245), 4, 0.6 * gh, DashStyle.Dash);
                    Glow(g, W / 2.0, cy0, 200, Color.FromArgb(160, 190, 255), 0.18 * gh * (0.7 + 0.3 * Math.Sin(t * 3)));
                    BigStar(g, W / 2.0, cy0, 6, StarBlue, 0.5 + 0.3 * Math.Sin(t * 5), t);
                }
                TopHook(g, "IT'S ALMOST", "CERTAINLY DEAD", tb, lt, Lin(lt, tb, tb + 0.1) * (1 - Lin(lt, td - 0.1, td)), Color.FromArgb(255, 110, 90));
                TopHook(g, "WE'RE LOOKING AT", "A GHOST", td, lt, Lin(lt, td, td + 0.1), Cold);
                return true;
            }
            case "v_twist":
            {
                VSpace(g, t, 0, lt * 25, "violet", 0.5, 1);
                double tg = c.Cue("glitch", c.Dur * 0.45);
                double zk = EInOut(Lin(lt, tg - 0.6, tg + 1.2));
                double sx = W / 2.0, sy = H * 0.3, ix = W / 2.0, iy = Mix(H * 0.56, H * 0.47, zk), ir = Mix(270, 440, zk);
                BigStar(g, sx, sy, Mix(14, 6, zk), StarBlue, 1 - 0.6 * zk, t);
                using (var p = new Pen(Color.FromArgb(B(255 * (1 - zk)), 255, 220, 40), 8f)) g.DrawEllipse(p, F(sx - 70), F(sy - 70), 140, 140);
                using (var cone = new GraphicsPath())
                {
                    cone.AddPolygon(new[] { new PointF(F(sx - 70), F(sy)), new PointF(F(sx + 70), F(sy)), new PointF(F(ix + ir), F(iy)), new PointF(F(ix - ir), F(iy)) });
                    using (var br = new SolidBrush(Color.FromArgb(B(50 * (1 - zk)), 255, 230, 80))) g.FillPath(br, cone);
                }
                using (var clip = new GraphicsPath())
                {
                    clip.AddEllipse(F(ix - ir), F(iy - ir), F(2 * ir), F(2 * ir));
                    using (var br = new SolidBrush(Color.FromArgb(255, 4, 6, 18))) g.FillPath(br, clip);
                }
                double reveal = Lin(lt, 0.4, tg + 0.6);
                if (reveal > 0) ClusterBall(g, ix, iy, ir * 0.82, reveal, 12);
                else BigStar(g, ix, iy, 16, StarBlue, 1, t);
                using (var p = new Pen(Color.Black, 26f)) g.DrawEllipse(p, F(ix - ir), F(iy - ir), F(2 * ir), F(2 * ir));
                using (var p = new Pen(Color.FromArgb(255, 255, 220, 40), 14f)) g.DrawEllipse(p, F(ix - ir), F(iy - ir), F(2 * ir), F(2 * ir));
                TopHook(g, "2025:", "OR A CLUSTER?", tg, lt, Lin(lt, tg, tg + 0.1), Color.FromArgb(255, 215, 40));
                return true;
            }
            case "v_end":
            {
                VSpace(g, t, 0, lt * 15, "teal", 0.5, 1);
                StarTunnel(g, t, 40, 0.5, W / 2.0, H * 0.5, 1);
                double a = Lin(lt, 0, 0.3);
                double s1 = Back(Lin(lt, 0, 0.35)), s2 = Back(Lin(lt, 0.5, 0.85));
                BigStar(g, W / 2.0, H * 0.15, 14 * s1, StarBlue, a, t);
                ThumbText(g, "STAR", 120, W / 2.0, H * 0.25, StarBlue, 0, 1000);
                var bolt = new[] { new PointF(F(W * 0.6), F(H * 0.29)), new PointF(F(W * 0.44), F(H * 0.325)), new PointF(F(W * 0.54), F(H * 0.33)), new PointF(F(W * 0.39), F(H * 0.375)), new PointF(F(W * 0.58), F(H * 0.335)), new PointF(F(W * 0.48), F(H * 0.33)) };
                using (var br = new SolidBrush(Color.FromArgb(B(255 * Lin(lt, 0.4, 0.5)), 255, 220, 40))) g.FillPolygon(br, bolt);
                if (s2 > 0.01) ClusterBall(g, W / 2.0, H * 0.48, 170 * s2, 1, 5);
                if (s2 > 0.01) ThumbText(g, "CLUSTER?", 120, W / 2.0, H * 0.595, Color.FromArgb(255, 215, 40), 0, 1000);
                double b = Lin(lt, c.L(0) + 1.8, c.L(0) + 2.1) * (0.85 + 0.15 * Math.Sin(t * 6));
                using (var path = RoundRect(W / 2.0 - 420, H * 0.685 - 60, 840, 120, 60)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, path);
                Txt(g, "FULL STORY ON THE CHANNEL", 52, W / 2.0, H * 0.685, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 2);
                return true;
            }
        }
        return false;
    }
}

// Short score: bright lydian bed for "ABOVE", rising energy, cue-timed hits.
public static class AbScoreShort
{
    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        int[] scale = { 62, 64, 66, 69, 71 };
        int[][] ch = { new[] { 50, 57, 62, 64, 69 }, new[] { 47, 54, 59, 62, 66 }, new[] { 43, 50, 55, 59, 64 }, new[] { 45, 52, 57, 61, 64 } };
        m.Drone(0, dur, 38, 0.11, 0.3, 1.5);
        for (int i = 0; i * 5.0 < dur; i++) m.Pad(i * 5.0 - 0.5, Math.Min(dur, i * 5.0 + 5.6), ch[i % 4], 0.24, 0.45 + 0.05 * (i % 2), 0.8, 1.0);
        m.Shimmer(0.1, dur - 0.5, scale, 0.02, 0.9);
        m.Sparkles(0.2, dur - 1, scale, 0.03, 0.8);
        m.Drums(2.0, dur - 1.0, 84, 0.12, 2.0);
        m.Riser(0.6, 0.6, 0.14); m.Whoosh(0.15, 0.8, 0.3); m.Boom(0.05, 0.3);   // the warp rush at frame 1
        for (int i = 1; i < shotT.Length; i++) if (scn[i] != scn[i - 1]) { m.Whoosh(shotT[i] + 0.1, 0.6, 0.16); m.Hit(shotT[i] + 0.1, 0.12); }
        for (int k = 0; k < cueT.Length; k++)
        {
            double t = cueT[k];
            switch (cueN[k])
            {
                case "slam": for (int q = 0; q < 9; q++) m.Tick(t + 0.05 + q * 0.08, 0.07); m.Ding(t + 0.9, 0.05); m.Hit(t, 0.3); break;
                case "boom": m.Riser(t, 0.9, 0.1); m.Boom(t, 0.45); m.Tom(t, 0.3, 50); break;
                case "hit": m.Hit(t, 0.28); break;
                case "whoosh": m.Whoosh(t + 0.1, 0.8, 0.22); break;
                case "pop": m.Pop(t, 0.1); break;
                case "glitch": m.Glitch(t, 0.04); m.Hit(t, 0.2); break;
                case "drop": m.BedDip(t - 0.1, t + 0.1, t + 1.6, 1.0, 0.15); m.SubDrop(t, 0.35); break;
                case "shimmer": { int q = 0; foreach (var n in new[] { 74, 78, 81, 86, 90 }) { m.Bell(t + 0.07 * q, n, 0.03, 1.2, -0.6 + 0.3 * q, true); q++; } } break;
            }
        }
        m.BedDip(dur - 1.5, dur - 0.1, dur, 0.01, 0.0);
        for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 10.0);
    }
}
