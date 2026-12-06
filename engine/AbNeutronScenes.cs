using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 3 scenes ("n_" + neutron chapter cards). Every shot moves; bright subjects on near-black; depth via 3D projection.
public static partial class Ab
{
    static readonly Color NBlue = Color.FromArgb(150, 205, 255), NGold = Color.FromArgb(255, 205, 70), NRed = Color.FromArgb(255, 95, 80), NPurple = Color.FromArgb(210, 120, 255);

    static bool NeutronScene(Graphics g, Ctx c, string s)
    {
        if (!(s.StartsWith("n_") || s.StartsWith("n2_") || s == "ch_card")) return false;
        hudOn = s == "n_fall" || s == "n_stretch" || s == "n_lens" || s == "n_clock" || s == "n_gravity" || s == "n_mountain" || s == "n_impact";
        var st = g.Save();
        camBase = g.Transform;
        // the camera never stops: a clear push-in through every shot, a slow drift, and a subtle handheld float
        double z = 1.05 + 0.13 * Sm(c.K);
        double dx = 26 * Math.Sin(c.t * 0.21) + 5 * Math.Sin(c.t * 1.3), dy = 14 * Math.Sin(c.t * 0.17 + 1) + 4 * Math.Sin(c.t * 1.7 + 2);
        double rot = 0.9 * Math.Sin(c.t * 0.11) + 0.25 * Math.Sin(c.t * 0.63);
        g.TranslateTransform(F(W / 2.0 + dx), F(H / 2.0 + dy)); g.ScaleTransform(F(z), F(z)); g.RotateTransform(F(rot)); g.TranslateTransform(-W / 2f, -H / 2f);
        bool ok = s.StartsWith("n2_") ? NScene2(g, c, s) : NScene(g, c, s);
        if (ok && ReplayScenes.Contains(s)) ReplayFrame(g, 1, c.t);
        g.Restore(st);
        camBase = null;
        return ok;
    }

    static readonly System.Collections.Generic.HashSet<string> ReplayScenes = new System.Collections.Generic.HashSet<string> { "n_city", "n_spoon", "n_crush" };

    static void Cockpit(Graphics g, double a)
    {
        if (a <= 0.01) return;
        var nc = NoCam(g); try { CockpitDraw(g, a); } finally { g.Restore(nc); }
    }
    static void CockpitDraw(Graphics g, double a)
    {
        using (var br = new SolidBrush(Color.FromArgb(B(240 * a), 7, 9, 15)))
        using (var rim = new Pen(Color.FromArgb(B(160 * a), 110, 170, 255), 3f))
        {
            using (var p = new GraphicsPath())
            {
                p.AddLine(0, 0, W, 0); p.AddLine(W, 0, W, 120);
                p.AddBezier(W, 120, W * 0.7f, 175, W * 0.3f, 175, 0, 120); p.CloseFigure(); g.FillPath(br, p);
            }
            g.DrawBezier(rim, W, 120, W * 0.7f, 175, W * 0.3f, 175, 0, 120);
            using (var p = new GraphicsPath())
            {
                p.AddLine(0, H, W, H); p.AddLine(W, H, W, H - 150);
                p.AddBezier(W, H - 150, W * 0.7f, H - 215, W * 0.3f, H - 215, 0, H - 150); p.CloseFigure(); g.FillPath(br, p);
            }
            g.DrawBezier(rim, W, H - 150, W * 0.7f, H - 215, W * 0.3f, H - 215, 0, H - 150);
            foreach (var sx in new[] { -1, 1 })
            {
                float x0 = sx < 0 ? 0 : W, x1 = sx < 0 ? 330 : W - 330;
                g.FillPolygon(br, new[] { new PointF(x0, 120), new PointF(x1, 150), new PointF(x1 + 40 * sx, H - 190), new PointF(x0, H - 150) });
                g.DrawLine(rim, x1, 150, x1 + 40 * sx, H - 190);
            }
        }
    }

    static bool NScene(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        switch (s)
        {
            // ======================= COLD OPEN =======================
            case "n_open":
            {
                double tw = c.Cue("whoosh", 0.6), tb = c.Cue("boom", 3.0), tr = c.L(1);
                if (lt < tb - 0.05)
                {
                    Space(g, t, lt * 8, 0, 1, "teal", 0.2, 0.7);
                    double yaw = 0.35 + lt * 0.05, pitch = 0.62, dist = 95 - lt * 5, cx = W / 2.0, cy = H * 0.6;
                    City(g, t, cx, cy, yaw, pitch, dist, 950, Lin(lt, 0, 0.5), Lin(lt, tw, tw + 0.5));
                    double desc = EOut(Lin(lt, 0, tw + 0.4));
                    PointF q; double zc; P3(0, Mix(34, 16, desc), 0, yaw, pitch, dist, 950, cx, cy, out q, out zc);
                    double rr = 10 * 950 / zc * (0.45 + 0.55 * EOut(Lin(lt, tw - 0.3, tw + 0.6)));
                    Sprite(g, GlowBmp(), q.X, q.Y + rr * 3, rr * 14, rr * 5, 0, NBlue, 0.25 + 0.2 * Lin(lt, tw, tw + 0.6));   // its light on the city
                    NStar(g, q.X, q.Y, rr, t, 0.12, 0.6, 0.5, 1);
                    if (lt < 0.25) using (var fb = new SolidBrush(Color.FromArgb(B(230 * (1 - lt / 0.25)), 225, 240, 255))) g.FillRectangle(fb, -50, -50, W + 100, H + 100);
                    Pop(g, "THE SIZE OF A CITY", 110, W / 2.0, 150, Color.White, lt, tw);
                }
                else if (lt < tr - 0.15)
                {
                    // the balance: the city-sized star outweighs the Sun
                    Space(g, t, lt * 15, 0, 1.1, "warm", 0.35, 0.9);
                    double k = Back(Lin(lt, tb, tb + 0.7)), tilt = -16 * k;
                    Balance(g, W / 2.0, 330, 600, tilt, 1,
                        (x, y) => NStar(g, x, y - 34, 30, t, 0.2, 0.3, 0.35),
                        (x, y) => Sun(g, x, y - 160, 160, 1, t));
                    Pop(g, "HEAVIER THAN THE SUN", 110, W / 2.0, 150, NGold, lt, tb + 0.15);
                }
                else
                {
                    // dive toward it
                    double k = Lin(lt, tr - 0.15, c.Dur);
                    Space(g, t, 0, 0, 1 + k, "violet", 0.4, 1);
                    StarTunnel(g, t, 120 + 2600 * k * k, 1, W / 2.0, H / 2.0, 2.4);
                    NStar(g, W / 2.0, H / 2.0, 12 + 160 * k * k, t, 0.3, 0.7, 0.5, 1);
                    Pop(g, "LET'S FALL IN", 120, W / 2.0, 170, NBlue, lt, tr + 0.3);
                }
                return true;
            }
            case "n_teaser":
            {
                double tg = c.Cue("glitch", 1.5), ts = c.Cue("shimmer", 4), tl = c.Cue("slam", 8);
                if (lt < ts - 0.25)
                {
                    Space(g, t, lt * 10, 0, 1, "violet", 0.3, 0.8);
                    NStar(g, W * 0.72, H * 0.55, 140, t, 0.25, 0.5, 0.6, 0.7);
                    double rate = lt < tg ? 1 : Math.Max(0.15, 1 - (lt - tg) * 0.5), secs = lt < tg ? lt * 8 : tg * 8 + (lt - tg) * 8 * rate * 0.6;
                    var st = g.Save(); g.TranslateTransform(F(W * 0.34), F(H * 0.5)); g.RotateTransform(F(-6 + 3 * Math.Sin(t))); g.TranslateTransform(F(-W * 0.34), F(-H * 0.5));
                    Clock(g, W * 0.34, H * 0.46, 230, secs, Color.FromArgb(255, 120, 100), Lin(lt, 0, 0.25), "YOUR WATCH");
                    g.Restore(st);
                    Pop(g, "TIME SLOWS", 110, W * 0.34, 120, NRed, lt, tg);
                }
                else if (lt < tl - 0.1)
                {
                    double k = Lin(lt, ts - 0.25, tl);
                    Space(g, t, lt * 12, 0, 1, "teal", 0.3, 0.9);
                    LensView(g, W / 2.0, H * 0.53, 250, t, k, 1);
                    Pop(g, "YOU SEE ITS BACK", 100, W / 2.0, 120, NGold, lt, ts);
                }
                else
                {
                    Space(g, t, 0, lt * 30, 1.3, "red", 0.4, 1);
                    StarTunnel(g, t, 2400, 1, W / 2.0, H / 2.0, 3);
                    Glow(g, W / 2.0, H * 1.25, 1100, NBlue, 0.8);
                    FallHud(g, 1, t, 1);
                }
                return true;
            }
            case "n_title":
            {
                double tb = c.Cue("boom", c.Dur - 1.2);
                Space(g, t, lt * 12, 0, 1.15, "violet", 0.45, 1);
                StarTunnel(g, t, 60, 0.5, W / 2.0, H / 2.0, 1);
                NStar(g, W / 2.0, H * 0.56, 120 + 20 * lt / c.Dur, t, 0.28, 1, 0.8, 1, 50, 14);
                Pop(g, "WHAT HAPPENS IF YOU FALL", 90, W / 2.0, 140, Color.White, lt, 0.4);
                Pop(g, "INTO A NEUTRON STAR?", 130, W / 2.0, H - 150, NBlue, lt, tb);
                return true;
            }
            case "ch_card":
            {
                string[] nebs = { "teal", "red", "violet", "teal", "violet", "red", "warm" };
                int ch = chap[c.cur];
                Space(g, t, lt * 40, 0, 1.15, nebs[Math.Min(6, ch)], 0.45, 0.9);
                StarTunnel(g, t, 1500 * Math.Exp(-lt * 2.2) + 50, 1, W / 2.0, H / 2.0, 2.5);
                double a = Fade(lt, 0, c.Dur + 0.3, 0.12, 0.35);
                double k = EOut(Lin(lt, 0, 0.7));
                Txt(g, string.Format("{0:D2}", ch), Mix(900, 560, k), W / 2.0, H / 2.0, Color.White, a * 0.09, 0, Head, FontStyle.Bold);
                Txt(g, string.Format("CHAPTER {0}", ch), 40, W / 2.0, H / 2.0 - 140, NGold, a, 0, Head, FontStyle.Bold, 0, null, 10);
                Line(g, W / 2.0 - 320 * k, H / 2.0 - 95, W / 2.0 + 320 * k, H / 2.0 - 95, NGold, 3, a);
                Pop(g, caps[c.cur], 124, W / 2.0, H / 2.0 + 20, Color.White, lt, 0.08, a);
                return true;
            }

            // ======================= 1. BORN IN LESS THAN A SECOND =======================
            case "n_collapse":
            {
                double th = c.Cue("hit", c.L(1) + 3), ts = c.Cue("slam", c.L(2) + 0.6), th2 = c.Cue("hit", c.L(2) + 3, 1);
                Space(g, t, lt * 10, lt * 3, 1, "red", 0.35 + 0.2 * Lin(lt, 0, th), 0.9);
                double dim = SmT(lt, c.L(1), th);
                double imp = EInOut(Lin(lt, ts - 0.35, ts + 0.5));
                double R = Mix(390, 30, imp) * (1 + 0.03 * Math.Sin(lt * 5) * (1 - imp));
                if (imp < 0.98)
                    LiveStar(g, W / 2.0, H / 2.0, R, Lerp(Color.FromArgb(255, 220, 160), Color.FromArgb(200, 90, 60), dim), Lerp(Color.FromArgb(230, 80, 40), Color.FromArgb(120, 30, 20), dim), 1 - 0.3 * imp, t, 9);
                // the iron core showing through as the fire dies
                double coreR = Mix(130, 10, EInOut(Lin(lt, ts - 0.1, th2)));
                double coreA = Lin(lt, c.L(1) + 1, th);
                Glow(g, W / 2.0, H / 2.0, coreR * 2.2, Color.FromArgb(255, 170, 90), coreA * 0.6);
                Disc(g, W / 2.0, H / 2.0, coreR, Color.FromArgb(B(255 * coreA), 120, 110, 105), 1);
                // infall streaks
                if (lt > ts - 0.4 && lt < th2 + 0.5)
                {
                    var r = new Random(4);
                    double ia = Fade(lt, ts - 0.4, th2 + 0.5, 0.15, 0.4);
                    for (int i = 0; i < 160; i++)
                    {
                        double an = r.NextDouble() * 6.283, ph = r.NextDouble(), u = ((lt * 1.8 + ph) % 1.0);
                        double r0 = 700 * (1 - u) + coreR, r1 = r0 - 90;
                        Line(g, W / 2.0 + Math.Cos(an) * r0, H / 2.0 + Math.Sin(an) * r0, W / 2.0 + Math.Cos(an) * Math.Max(coreR, r1), H / 2.0 + Math.Sin(an) * Math.Max(coreR, r1), Color.FromArgb(255, 200, 150), 3, ia * 0.7);
                    }
                }
                if (lt > th2) NStar(g, W / 2.0, H / 2.0, 14, t, 0.3, 0.3, 0.2, Lin(lt, th2, th2 + 0.3));
                Pop(g, "A GIANT STAR", 100, W / 2.0, 130, NGold, lt, 0.5, 1 - Lin(lt, c.L(1) - 0.2, c.L(1)));
                Pop(g, "THE FIRE GOES OUT", 100, W / 2.0, 130, NRed, lt, c.L(1) + 1.5, 1 - Lin(lt, ts - 0.4, ts - 0.2));
                Pop(g, "EARTH-SIZED CORE", 84, W / 2.0, 140, Color.White, lt, ts - 0.2, 1 - Lin(lt, th2 - 0.4, th2 - 0.2));
                Pop(g, "CRUSHED TO THE SIZE OF A CITY", 84, W / 2.0, 140, NBlue, lt, th2);
                return true;
            }
            case "n_supernova":
            {
                double tb = c.Cue("boom", 0.8), td = c.Cue("ding", c.L(1) + 1);
                Space(g, t, lt * 14, 0, 1.1, "red", 0.4 + 0.3 * Lin(lt, tb, tb + 3), 0.9);
                Blast(g, W / 2.0, H / 2.0, lt - tb, 1000, 3, Color.FromArgb(255, 120, 60), Color.FromArgb(90, 210, 230), 1);
                if (lt < tb)
                {
                    // the bounce: the outer layers rain in, hit the core, and a shockwave starts back out
                    double k = Lin(lt, 0, tb);
                    LiveStar(g, W / 2.0, H / 2.0, 360, Color.FromArgb(220, 110, 70), Color.FromArgb(140, 40, 25), 0.75, t, 9);
                    Glow(g, W / 2.0, H / 2.0, 140, Color.White, 0.9);
                    for (int q = 0; q < 3; q++) Ring(g, W / 2.0, H / 2.0, 30 + 330 * EOut(C01(k * 1.1 - q * 0.12)), Color.FromArgb(255, 240, 210), 14 - q * 4, 0.9 * (1 - q * 0.25));
                    Glow(g, W / 2.0, H / 2.0, 60 + 600 * Lin(lt, tb - 0.4, tb), Color.White, Lin(lt, tb - 0.5, tb));
                }
                double na = Lin(lt, c.L(1) - 0.5, c.L(1) + 0.5);
                double zoom = 1 + 1.6 * EInOut(Lin(lt, c.L(1), c.Dur));
                NStar(g, W / 2.0, H / 2.0, 34 * zoom, t, 0.3, 0.8, 0.6, na);
                Pop(g, "SUPERNOVA", 130, W / 2.0, 140, NGold, lt, tb + 0.1, 1 - Lin(lt, c.L(1) - 0.3, c.L(1)));
                Pop(g, "~20 KM ACROSS", 100, W / 2.0, 140, NBlue, lt, td, 1 - Lin(lt, c.L(1) + 3.2, c.L(1) + 3.4));
                Pop(g, "HEAVIER THAN THE SUN", 100, W / 2.0, 140, NGold, lt, c.L(1) + 3.4);
                return true;
            }
            case "n_city":
            {
                double tp = c.Cue("pop", 2.5), tb = c.Cue("boom", c.L(1) + 1.5);
                if (lt < c.L(1) - 0.2)
                {
                    Space(g, t, lt * 6, 0, 1, "teal", 0.2, 0.7);
                    double yaw = -0.2 + lt * 0.07, pitch = 0.95 - lt * 0.03, dist = 120 - lt * 4, cx = W / 2.0, cy = H * 0.55;
                    City(g, t, cx, cy, yaw, pitch, dist, 950, 1, Lin(lt, tp, tp + 0.4));
                    PointF q; double zc; P3(0, 11, 0, yaw, pitch, dist, 950, cx, cy, out q, out zc);
                    double rr = 10 * 950 / zc;
                    Sprite(g, GlowBmp(), q.X, q.Y + rr * 1.5, rr * 10, rr * 4, 0, NBlue, 0.3);
                    NStar(g, q.X, q.Y, rr, t, 0.15, 0.3, 0.4, 1);
                    double m = Lin(lt, 0.6, 1.2);
                    Line(g, q.X - rr, q.Y + rr + 30, q.X + rr, q.Y + rr + 30, Color.White, 4, m);
                    Txt(g, "20 KM", 54, q.X, q.Y + rr + 75, Color.White, m, 0, Head, FontStyle.Bold, 5, Ink, 2);
                    Pop(g, "LONDON'S RING ROAD", 96, W / 2.0, 130, NGold, lt, tp);
                }
                else
                {
                    Space(g, t, lt * 14, 0, 1.1, "teal", 0.35, 0.9);
                    double fill = EOut(Lin(lt, c.L(1) + 0.1, tb + 0.4)), tilt = -18 * Back(Lin(lt, tb, tb + 0.6));
                    Balance(g, W / 2.0, 330, 600, tilt, 1,
                        (x, y) => NStar(g, x, y - 36, 32, t, 0.2, 0.3, 0.35),
                        (x, y) =>
                        {
                            var r = new Random(8); int n = (int)(60 * fill);
                            for (int i = 0; i < n; i++)
                            {
                                double ex = x + (r.NextDouble() - 0.5) * 220, ey = y - 26 - r.NextDouble() * 210 * fill * (1 - Math.Abs(ex - x) / 200), drop = (1 - Lin(lt, c.L(1) + 0.1 + i * 0.015, c.L(1) + 0.5 + i * 0.015)) * 600;
                                Earth(g, ex, ey - drop, 26, 1);
                            }
                        });
                    Pop(g, "300,000+ EARTHS", 120, W / 2.0, 140, NGold, lt, tb);
                }
                return true;
            }

            // ======================= 2. THE HEAVIEST TEASPOON =======================
            case "n_spoon":
            {
                double ts = c.Cue("slam", c.L(1) + 0.5);
                Space(g, t, lt * 10, 0, 1, "teal", 0.25, 0.8);
                if (lt < ts - 0.1)
                {
                    double k = EOut(Lin(lt, 0, 1));
                    Spoon(g, W / 2.0 - 260, H * 0.55, 2.5 + 0.4 * lt / c.Dur, -12 + 4 * Math.Sin(t * 0.7), k, 1);
                    var rs = new Random(14);
                    for (int i = 0; i < 40; i++) { double u = ((lt * 0.3 + rs.NextDouble()) % 1.0); Glow(g, W / 2.0 - 260 + (rs.NextDouble() - 0.5) * 260, H * 0.55 - 40 - u * 360, 6 + 8 * rs.NextDouble(), NBlue, k * (1 - u) * 0.8); }
                    Pop(g, "ONE TEASPOON", 110, W / 2.0, 150, NBlue, lt, 0.8);
                }
                else
                {
                    double tilt = -18 * Back(Lin(lt, ts, ts + 0.6));
                    Balance(g, W / 2.0, 330, 600, tilt, 1,
                        (x, y) => Spoon(g, x - 40, y - 30, 0.55, -8, 1, 1),
                        (x, y) =>
                        {
                            var r = new Random(5);
                            for (int i = 0; i < 520; i++)
                            {
                                double px = x + (r.NextDouble() - 0.5) * 230, py = y - 10 - Math.Pow(r.NextDouble(), 1.5) * 150 * (1 - Math.Abs(px - x) / 160);
                                Person(g, px, py, 16, i % 5 == 0 ? NGold : Color.FromArgb(220, 230, 250), Lin(lt, ts + 1.2 + i * 0.002, ts + 1.5 + i * 0.002));
                            }
                        });
                    Pop(g, "VS EVERY PERSON ON EARTH", 90, W / 2.0, 120, Color.White, lt, ts + 1.4);
                }
                return true;
            }
            case "n_crush":
            {
                double ts = c.Cue("slam", c.L(1) + 3), L1 = c.L(1);
                Space(g, t, lt * 8, 0, 1, "violet", 0.3, 0.8);
                double k = EInOut(Lin(lt, L1 + 0.6, ts));     // crush progress
                double yaw = lt * 0.05, pitch = 0.32, dist = 60, cx = W / 2.0, cy = H * 0.45;
                Glow(g, W / 2.0, H * 0.48, 900, Color.FromArgb(70, 110, 200), 0.25);
                var r = new Random(12);
                for (int i = 0; i < 1500; i++)
                {
                    double X = (r.NextDouble() - 0.5) * 90, Z = r.NextDouble() * 120 - 20; PointF q; double zc;
                    if (!P3(X, 0, Z, yaw, pitch, dist, 900, cx, cy, out q, out zc)) continue;
                    double h = 1.7 * 900 / zc;
                    // swirl into the cube
                    double an = Math.Atan2(q.Y - H * 0.55, q.X - W / 2.0) + k * 4, d = Math.Sqrt(Math.Pow(q.X - W / 2.0, 2) + Math.Pow(q.Y - H * 0.55, 2)) * (1 - k);
                    double x = W / 2.0 + Math.Cos(an) * d, y = H * 0.55 + Math.Sin(an) * d;
                    if (k < 0.05) Person(g, q.X, q.Y, h, i % 7 == 0 ? NGold : Color.FromArgb(215, 225, 245), Lin(lt, 0, 0.6) * C01(1.2 - zc / 200));
                    else Glow(g, x, y, Math.Max(2, h * 0.3 * (1 - k) + 3), i % 7 == 0 ? NGold : Color.White, 0.6 * (1 - k * 0.6));
                }
                if (k > 0.6)
                {
                    double ca = Lin(k, 0.6, 1), cs = 90 * Back(Lin(lt, ts - 0.1, ts + 0.3));
                    Glow(g, W / 2.0, H * 0.55, 240 * ca, Color.White, 0.7 * ca);
                    DrawCube(g, W / 2.0, H * 0.55, cs, ca);
                }
                Pop(g, "8 BILLION PEOPLE", 110, W / 2.0, 120, Color.White, lt, 1.0, 1 - Lin(lt, L1 + 0.4, L1 + 0.6));
                return true;
            }
            case "n_earth":
            {
                double tb = c.Cue("boom", 4), td = c.Cue("drop", c.L(1) + 4), L1 = c.L(1);
                if (lt < L1 - 0.2)
                {
                    Space(g, t, lt * 10, 0, 1, "teal", 0.25, 0.9);
                    double k = EInOut(Lin(lt, 0.8, tb));
                    double er = 380 * Math.Pow(0.03, k);
                    for (int q = 0; q < 4; q++) { double u = ((lt * 0.9 + q / 4.0) % 1.0); Ring(g, W * 0.5, H * 0.5, er + 500 * (1 - u), NBlue, 3, 0.4 * u * Lin(lt, 0.8, 1.4) * (1 - Lin(lt, tb, tb + 0.3))); }
                    if (lt < tb) Earth(g, W * 0.5, H * 0.5, er, 1);
                    else
                    {
                        // the squeezed Earth sitting in a football stadium
                        double sa = Lin(lt, tb, tb + 0.4);
                        StadiumTop(g, W / 2.0, H * 0.56, 1.7 + 0.12 * (lt - tb), sa);
                        Glow(g, W / 2.0, H * 0.54, 300, NBlue, 0.6 * sa);
                        Disc(g, W / 2.0, H * 0.54, 120, Color.FromArgb(220, 235, 255), sa);
                        Pop(g, "ALL OF EARTH", 80, W / 2.0, H * 0.54, Ink, lt, tb + 0.2);
                    }
                    Pop(g, "THE WHOLE PLANET", 100, W / 2.0, 130, NBlue, lt, 0.5, 1 - Lin(lt, tb - 0.2, tb));
                    Pop(g, "A STADIUM", 120, W / 2.0, 130, NGold, lt, tb);
                }
                else
                {
                    Space(g, t, lt * 6, 0, 1.2, "violet", 0.25, 0.7);
                    double col = EInOut(Lin(lt, td - 0.6, td + 0.4));
                    Atom(g, W / 2.0, H * 0.52, 360, t, col, 0, 1);
                    Pop(g, "ATOMS ARE ALMOST ALL EMPTY", 84, W / 2.0, 120, Color.White, lt, L1 + 0.4, 1 - Lin(lt, td - 0.3, td - 0.1));
                    Pop(g, "SQUEEZE THE EMPTY OUT", 100, W / 2.0, 120, NBlue, lt, td);
                }
                return true;
            }

            // ======================= 3. THE APPROACH =======================
            case "n_approach":
            {
                Space(g, t, lt * 25, lt * 4, 1.1, "teal", 0.35, 1);
                StarTunnel(g, t, 70, 0.7, W / 2.0, H / 2.0, 1);
                double pulse = 0.6 + 0.4 * Math.Pow(Math.Abs(Math.Sin(t * 5)), 8);
                double dx = W / 2.0 + 30 * Math.Sin(lt * 0.3);
                Glow(g, dx, H * 0.5, 260 + 30 * pulse, NBlue, 0.35 * pulse);
                StarPoint(g, dx, H * 0.5, 9 + lt * 1.2, NBlue, pulse);
                Cockpit(g, 1);
                Pop(g, "2,000,000 KM OUT", 90, W / 2.0, 250, NBlue, lt, 0.6);
                return true;
            }
            case "n_spin":
            {
                double ts = c.Cue("slam", c.L(1) + 0.5), th = c.Cue("hit", c.L(1) + 3);
                Space(g, t, lt * 18, 0, 1.15, "violet", 0.35, 0.9);
                double vt = 18 + 25 * Math.Sin(lt * 0.25);
                double R = Mix(140, 230, EInOut(Lin(lt, 0, c.Dur)));
                NStar(g, W / 2.0, H * 0.53, R, t, lt < ts ? 0.7 : 1.6, 0.25, 0.4, 1, 35, vt);
                if (lt > th - 0.2)
                {
                    double ea = Lin(lt, th - 0.2, th + 0.3);
                    using (var p = new Pen(A(NGold, ea * 0.8), 5f) { DashStyle = DashStyle.Dash }) g.DrawEllipse(p, F(W / 2.0 - R * 1.12), F(H * 0.53 - R * 0.3), F(R * 2.24), F(R * 0.6));
                    for (int q = 0; q < 6; q++) { double an = t * 9 + q * 1.047; if (Math.Sin(an) > 0) Glow(g, W / 2.0 + Math.Cos(an) * R * 1.12, H * 0.53 + Math.Sin(an) * R * 0.3, 18, NGold, ea); }
                    Pop(g, "1/4 LIGHT SPEED", 96, W / 2.0, H - 230, NGold, lt, th);
                }
                Pop(g, "HUNDREDS OF SPINS / SECOND", 80, W / 2.0, 130, Color.White, lt, 2.2, 1 - Lin(lt, ts - 0.3, ts - 0.1));
                return true;
            }
            case "n_beams":
            {
                double tsh = c.Cue("shimmer", 3), tp = c.Cue("pop", c.Dur - 2);
                Space(g, t, lt * 10, 0, 1.15, "teal", 0.3, 0.8);
                double R = 90 + 10 * lt / c.Dur;
                NStar(g, W / 2.0, H * 0.42, R, t, 0.32, 1, 0.6, 1, 62, 10);
                double ca = Lin(lt, c.L(0) + 4.5, c.L(0) + 5.2);
                if (ca > 0)
                {
                    // 1967 chart recorder: the regular pulse
                    double y0 = H * 0.73, h = 190;
                    using (var br = new SolidBrush(A(Color.FromArgb(238, 232, 214), ca))) g.FillRectangle(br, 120, F(y0), W - 240, F(h));
                    using (var p = new Pen(A(Color.FromArgb(200, 120, 160, 200), ca), 1f)) for (double x = 120 - (lt * 160 % 40); x < W - 120; x += 40) if (x > 120) g.DrawLine(p, F(x), F(y0), F(x), F(y0 + h));
                    var pts = new List<PointF>(); var r = new Random(3);
                    for (double x = 120; x < W - 120; x += 4)
                    {
                        double u = (x + lt * 160) / 210.0, ph = u - Math.Floor(u);
                        double v = (r.NextDouble() - 0.5) * 10 + (ph < 0.06 ? -120 * Math.Sin(ph / 0.06 * Math.PI) : 0);
                        pts.Add(new PointF(F(x), F(y0 + h * 0.62 + v)));
                    }
                    using (var p = new Pen(A(Color.FromArgb(30, 30, 60), ca), 3f)) g.DrawLines(p, pts.ToArray());
                    Txt(g, "1967", 46, 150, y0 - 34, NGold, ca, -1, Head, FontStyle.Bold, 4, Ink, 2);
                    double la = Lin(lt, tp, tp + 0.2);
                    if (la > 0)
                    {
                        var st = g.Save(); g.TranslateTransform(F(W - 420), F(y0 + 70)); g.RotateTransform(-6); double sc = Back(Lin(lt, tp, tp + 0.3)); g.ScaleTransform(F(sc), F(sc));
                        Txt(g, "LGM-1", 90, 0, 0, Color.FromArgb(40, 160, 70), la, 0, Serif, FontStyle.Bold);
                        g.Restore(st);
                        Pop(g, "\"LITTLE GREEN MEN\"", 100, W / 2.0, 120, Color.FromArgb(110, 255, 140), lt, tp);
                    }
                }
                Pop(g, "A COSMIC LIGHTHOUSE", 100, W / 2.0, 120, NBlue, lt, tsh, 1 - Lin(lt, c.L(0) + 4.3, c.L(0) + 4.5));
                return true;
            }
            case "n_field":
            {
                double tg = c.Cue("glitch", 1.5), th = c.Cue("hit", c.L(1) + 3), tdr = c.Cue("drop", c.L(2) + 3), tb = c.Cue("boom", c.L(2) + 4);
                Space(g, t, lt * 10, 0, 1.1, "violet", 0.35, 0.8);
                if (lt < c.L(1) - 0.2)
                {
                    double R = 110 + 30 * lt / Math.Max(1, c.L(1));
                    NStar(g, W / 2.0, H * 0.53, R, t, 0.12, 0.2, 1, 1, 30, 20, true);
                    Pop(g, "MAGNETISM", 130, W / 2.0, 130, NPurple, lt, tg);
                }
                else if (lt < c.L(2) - 0.2)
                {
                    double l1 = c.L(1), y = H * 0.55;
                    double ex = 300, mx = W - 300, hx = (ex + mx) / 2;
                    Earth(g, ex, y, 110, 1); if (!TexSphere(g, "2k_moon", null, null, mx, y, 40, 0.3, 0, -0.8, 0.3, 0.5, 1, Color.FromArgb(120, 120, 130))) Disc(g, mx, y, 40, Color.FromArgb(200, 200, 210), 1); Txt(g, "MOON", 44, mx, y + 90, Soft, 1, 0, Head, FontStyle.Bold);
                    Line(g, ex + 120, y, mx - 50, y, Soft, 3, 0.6, DashStyle.Dash);
                    NStar(g, hx, y, 36, t, 0.15, 0.2, 1.4 * Lin(lt, l1, l1 + 1), 1, 30, 10, true);
                    Txt(g, "HALFWAY", 44, hx, y + 95, NPurple, Lin(lt, th, th + 0.3), 0, Head, FontStyle.Bold, 4, Ink, 2);
                    // a credit card at Earth, its stripe scrambling
                    double ca = Lin(lt, l1 + 0.8, l1 + 1.2), wipe = Lin(lt, th, th + 0.8);
                    double cx = ex + 40, cy = y - 260;
                    using (var p = RoundRect(cx - 160, cy - 100, 320, 200, 18)) using (var br = new LinearGradientBrush(new RectangleF(F(cx - 160), F(cy - 100), 320, 200), A(Color.FromArgb(40, 90, 200), ca), A(Color.FromArgb(120, 60, 200), ca), 30f)) g.FillPath(br, p);
                    var rr = new Random((int)(t * 12));
                    for (int k = 0; k < 40; k++) { double sx = cx - 160 + k * 8; using (var br = new SolidBrush(A(Color.FromArgb(15, 15, 20), ca))) g.FillRectangle(br, F(sx + (rr.NextDouble() - 0.5) * 30 * wipe), F(cy - 60 + (rr.NextDouble() - 0.5) * 40 * wipe), 8, 36); }
                    Disc(g, cx - 100, cy + 20, 18, Color.FromArgb(B(255 * ca), 230, 190, 90), 1);
                    if (wipe > 0.5) Txt(g, "WIPED", 64, cx, cy + 135, NRed, wipe, 0, Head, FontStyle.Bold, 5, Ink, 2);
                    Pop(g, "MAGNETAR", 110, W / 2.0, 120, NPurple, lt, l1 + 0.2);
                }
                else
                {
                    NStar(g, W * 0.82, H * 0.5, 120, t, 0.12, 0.2, 1, 1, 30, 20, true);
                    double str = EOut(Lin(lt, c.L(2) + 1.5, tdr));
                    double dis = Lin(lt, tb - 0.1, tb + 1.2);
                    if (dis < 1) Atom(g, W * 0.3, H * 0.5, 200, t, 0, str * 2.5, 1 - dis);
                    if (dis > 0)
                    {
                        var r = new Random(2);
                        for (int i = 0; i < 260; i++)
                        {
                            double ox = (r.NextDouble() - 0.5) * 300, oy = (r.NextDouble() - 0.5) * 300, u = EOut(dis) * (0.5 + r.NextDouble());
                            Glow(g, W * 0.3 + ox + u * (W * 0.5 - ox) * 0.9, H * 0.5 + oy * (1 - u * 0.8) + Math.Sin(u * 6 + i) * 40 * u, 6, i % 3 == 0 ? NPurple : NBlue, (1 - dis * 0.7) * 0.8);
                        }
                    }
                    Pop(g, "1,000 KM", 110, W / 2.0, 120, Color.White, lt, c.L(2) + 0.3, 1 - Lin(lt, tdr - 0.2, tdr));
                    Pop(g, "ATOMS PULLED OUT OF SHAPE", 84, W / 2.0, 120, NPurple, lt, tdr);
                }
                return true;
            }
            case "n_flare":
            {
                double tb = c.Cue("boom", 5), L1 = c.L(1);
                Space(g, t, lt * 8, 0, 1.1, "deep", 0.35, 0.8);
                if (lt < L1 - 0.2)
                {
                    double rot = lt * 2, cx = W / 2.0, cy = H * 0.55;
                    Sprite(g, SpiralBmp(), cx, cy, 1250, 700, rot, Color.White, 0.95);
                    double mxp = cx + 340, myp = cy - 130, exx = cx - 330, eyy = cy + 120;
                    StarPoint(g, mxp, myp, 6 + 10 * Lin(lt, tb - 0.05, tb), NPurple, 1);
                    Txt(g, "MAGNETAR", 40, mxp, myp - 60, NPurple, 1, 0, Head, FontStyle.Bold, 4, Ink, 2);
                    Disc(g, exx, eyy, 9, Color.FromArgb(120, 200, 255), 1); Ring(g, exx, eyy, 22, Color.White, 3, 0.9);
                    Txt(g, "US", 40, exx, eyy + 55, Color.White, 1, 0, Head, FontStyle.Bold, 4, Ink, 2);
                    if (lt > tb)
                    {
                        double e = (lt - tb) / 1.6, rr = e * 820;
                        Glow(g, mxp, myp, 600 * Math.Exp(-(lt - tb) * 3), Color.White, Math.Exp(-(lt - tb) * 2));
                        Ring(g, mxp, myp, rr, NPurple, 10, C01(1 - e * 0.6));
                        Ring(g, mxp, myp, rr * 0.92, Color.White, 3, C01(1 - e * 0.6));
                        if (e > 0.85) Glow(g, exx, eyy, 120 * C01(e - 0.85) * 5, Color.FromArgb(120, 255, 200), C01(1.6 - e));
                    }
                }
                else
                {
                    StarTunnel(g, t, 40, 0.5, W / 2.0, H / 2.0, 1);
                    NStar(g, W / 2.0, H * 0.52, 70 + 20 * (lt - L1) / Math.Max(1, c.Dur - L1), t, 0.2, 0.4, 0.3, Lin(lt, L1 - 0.2, L1 + 0.3));
                    Pop(g, "A QUIETER ONE", 110, W / 2.0, 140, NBlue, lt, L1 + 0.3);
                }
                return true;
            }

            // ======================= 4. THE FALL =======================
            case "n_fall":
            {
                double tw = c.Cue("whoosh", 1.2), k = Lin(lt, tw, c.Dur);
                Space(g, t, 0, 0, 1 + k, "teal", 0.3, 1);
                StarTunnel(g, t, 60 + 1400 * k, 1, W / 2.0, H / 2.0, 2);
                NStar(g, W / 2.0, H / 2.0, 30 + 90 * k * k, t, 0.15, 0.4, 0.6, 1);
                Cockpit(g, 1 - Lin(lt, tw - 0.1, tw + 0.5));
                FallHud(g, FallP(t), t, Lin(lt, tw, tw + 0.4));
                Pop(g, "ENGINES OFF", 110, W / 2.0, H - 170, NRed, lt, 0.6, 1 - Lin(lt, tw + 0.3, tw + 0.6));
                return true;
            }
            case "n_stretch":
            {
                double tp = c.Cue("pop", 4), tdr = c.Cue("drop", c.L(1) + 2), L1 = c.L(1);
                Space(g, t, 0, -lt * 30, 1.2, "teal", 0.3, 0.9);
                // the star below, huge
                NStar(g, W / 2.0, H + 430, 600, t, 0.08, 0.3, 0.35, 1, 30, 30);
                double st = 1 + 4 * EInOut(Lin(lt, 0.8, L1 + 0.4));
                double dis = Lin(lt, tdr - 0.3, tdr + 1.2);
                if (dis < 1)
                {
                    var gs = g.Save(); g.TranslateTransform(W / 2f, H * 0.42f); g.ScaleTransform(F(1 / Math.Sqrt(st)), F(st));
                    Person(g, 0, 80, 170, Color.FromArgb(230, 235, 250), 1 - dis);
                    g.Restore(gs);
                }
                if (dis > 0)
                {
                    var r = new Random(6);
                    for (int i = 0; i < 300; i++)
                    {
                        double u = ((lt * 0.6 + r.NextDouble()) % 1.0), x = W / 2.0 + (r.NextDouble() - 0.5) * 30 * (1 - u), y = H * 0.1 + u * H * 0.8;
                        Glow(g, x, y, 5 + 4 * r.NextDouble(), i % 4 == 0 ? NGold : NBlue, dis * 0.9);
                    }
                }
                // arrows showing the pull difference
                double aa = Lin(lt, 0.4, 0.8) * (1 - dis);
                Arrow(g, W / 2.0 + 260, H * 0.42 - 40, W / 2.0 + 260, H * 0.42 + 90, Soft, 6, aa);
                Arrow(g, W / 2.0 + 330, H * 0.42 - 40, W / 2.0 + 330, H * 0.42 + 280, NRed, 10, aa);
                FallHud(g, FallP(t), t, 1);
                Pop(g, "SPAGHETTIFICATION", 120, W / 2.0, 150, NGold, lt, tp);
                return true;
            }
            case "n_lens":
            {
                double ts = c.Cue("shimmer", 2), tl = c.Cue("slam", c.L(1) + 3), L1 = c.L(1);
                Space(g, t, lt * 10, 0, 1.1, "teal", 0.3, 0.9);
                if (lt < L1 - 0.2)
                {
                    // side view: light leaving the back of the star curves around it to your eye
                    double cx = W * 0.58, cy = H * 0.52, R = 150;
                    NStar(g, cx, cy, R, t, 0.1, 0.15, 0.15, 1);
                    double ex = 230; Disc(g, ex, cy, 46, Color.White, 1); Disc(g, ex + 12, cy, 22, Color.FromArgb(60, 130, 230), 1); Disc(g, ex + 16, cy, 10, Ink, 1);
                    for (int k = 0; k < 6; k++)
                    {
                        double sgn = k % 2 == 0 ? 1 : -1, off = 0.5 + 0.12 * (k / 2);
                        var pts = new List<PointF>();
                        for (double u = 0; u <= 1.0001; u += 0.02)
                        {
                            double an = Mix(-0.15 * sgn, Math.PI * off * sgn, 1 - u);   // start behind (right), sweep round the limb
                            double rr = R * (1.12 + 0.25 * k / 6.0);
                            double px = u < 0.55 ? cx + Math.Cos(an) * rr : Mix(cx + Math.Cos(Mix(-0.15 * sgn, Math.PI * off * sgn, 0.45)) * rr, ex + 50, (u - 0.55) / 0.45);
                            double py = u < 0.55 ? cy + Math.Sin(an) * rr : Mix(cy + Math.Sin(Mix(-0.15 * sgn, Math.PI * off * sgn, 0.45)) * rr, cy, (u - 0.55) / 0.45);
                            pts.Add(new PointF(F(px), F(py)));
                        }
                        double ra = Lin(lt, ts - 0.2, ts + 0.6);
                        using (var p = new Pen(A(NGold, ra * 0.5), 4f)) g.DrawCurve(p, pts.ToArray());
                        int idx = (int)(((t * 0.5 + k / 6.0) % 1.0) * (pts.Count - 1));
                        Glow(g, pts[idx].X, pts[idx].Y, 22, NGold, ra);
                    }
                    Pop(g, "GRAVITY BENDS LIGHT", 100, W / 2.0, 130, NGold, lt, ts);
                }
                else
                {
                    LensView(g, W / 2.0, H * 0.54, 270, t, Lin(lt, L1, tl + 0.5), 1);
                }
                FallHud(g, FallP(t), t, 0.85);
                return true;
            }
            case "n_clock":
            {
                double tg = c.Cue("glitch", 3);
                Space(g, t, lt * 8, 0, 1.1, "violet", 0.3, 0.8);
                Glow(g, W * 0.72, H * 0.5, 520, NBlue, 0.5);
                double rate = 0.8;
                Clock(g, W * 0.28, H * 0.47, 210, lt * 10, Color.FromArgb(140, 230, 255), Lin(lt, 0, 0.3), "FAR AWAY");
                var st = g.Save(); double wob = Lin(lt, tg, tg + 0.5) * 0.04 * Math.Sin(t * 3);
                g.TranslateTransform(F(W * 0.72), F(H * 0.47)); g.ScaleTransform(F(1 + wob), F(1 - wob)); g.TranslateTransform(F(-W * 0.72), F(-H * 0.47));
                Clock(g, W * 0.72, H * 0.47, 210, lt * 10 * rate, Color.FromArgb(255, 120, 100), Lin(lt, 0.2, 0.5), "ON THE SURFACE");
                g.Restore(st);
                Pop(g, "20% SLOWER", 120, W / 2.0, 120, NRed, lt, tg + 0.3);
                FallHud(g, FallP(t), t, 0.6);
                return true;
            }
            case "n_gravity":
            {
                double ts = c.Cue("slam", 1);
                using (var br = new SolidBrush(Color.FromArgb(4, 6, 14))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                Space(g, t, lt * 6, 0, 1, "teal", 0.15, 0.6);
                double yaw = lt * 0.18, depth = Mix(4, 26, EOut(Lin(lt, 0, ts + 0.6)));
                GridWell(g, t, W / 2.0, H * 0.42, depth, 4, yaw, 0.5, 70, 900, 0, 0, 0, 1, Color.FromArgb(110, 180, 255));
                PointF q; double zc; P3(0, -depth + 1.5, 0, yaw, 0.5, 70, 900, W / 2.0, H * 0.42, out q, out zc);
                NStar(g, q.X, q.Y, 26, t, 0.2, 0.3, 0.2, 1);
                var r = new Random(7);
                for (int i = 0; i < 40; i++)
                {
                    double u = (t * 0.25 + r.NextDouble()) % 1.0, rr = 28 * (1 - u), an = u * 12 + i;
                    double y = -depth * 4 / Math.Sqrt(rr * rr + 16);
                    if (P3(Math.Cos(an) * rr, y + 0.3, Math.Sin(an) * rr, yaw, 0.5, 70, 900, W / 2.0, H * 0.42, out q, out zc)) Glow(g, q.X, q.Y, 8, NGold, 0.8 * u);
                }
                FallHud(g, FallP(t), t, 0.6);
                return true;
            }
            case "n_mountain":
            {
                double th = c.Cue("hit", 4);
                using (var br = new SolidBrush(Color.FromArgb(3, 4, 10))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                Space(g, t, lt * 30, 0, 1, "teal", 0.2, 0.8);
                // the surface: a vast, perfectly smooth horizon
                double Rr = 5200, cx = W / 2.0, cy = H * 0.62 + Rr;
                Glow(g, cx, H * 0.62, 1400, NBlue, 0.5);
                using (var p = new GraphicsPath())
                {
                    p.AddEllipse(F(cx - Rr), F(cy - Rr), F(2 * Rr), F(2 * Rr));
                    using (var br = new PathGradientBrush(p) { CenterColor = Color.FromArgb(60, 110, 220), SurroundColors = new[] { Color.FromArgb(235, 245, 255) }, FocusScales = new PointF(0.985f, 0.985f) }) g.FillPath(br, p);
                }
                var r = new Random(4);
                for (int i = 0; i < 60; i++)
                {
                    double x = ((r.NextDouble() * (W + 400) - lt * 260) % (W + 400) + W + 400) % (W + 400) - 200, d = r.NextDouble();
                    double y = cy - Math.Sqrt(Math.Max(0, Rr * Rr - (x - cx) * (x - cx))) + 30 + d * 300;
                    Glow(g, x, y, 30 + 60 * d, Color.White, 0.18);
                }
                // Everest for scale, shrinking to nothing
                double ev = 1 - EInOut(Lin(lt, th - 1.2, th + 0.4));
                if (ev > 0.01)
                {
                    double ex = W * 0.25, ey = H * 0.62 - 10, h = 330 * ev;
                    using (var br = new SolidBrush(A(Color.FromArgb(70, 80, 100), 0.9))) g.FillPolygon(br, new[] { new PointF(F(ex - h * 1.1), F(ey)), new PointF(F(ex - h * 0.2), F(ey - h * 0.8)), new PointF(F(ex), F(ey - h)), new PointF(F(ex + h * 0.4), F(ey - h * 0.6)), new PointF(F(ex + h * 1.2), F(ey)) });
                    Txt(g, "EVEREST", 44, ex, ey - h - 40, Soft, ev, 0, Head, FontStyle.Bold, 4, Ink, 2);
                }
                // magnifier on the tallest bump
                double ma = Lin(lt, th - 0.2, th + 0.3);
                if (ma > 0)
                {
                    double mx = W * 0.68, my = H * 0.42, mr = 190;
                    Line(g, mx, my + mr, W * 0.6, H * 0.6, Color.FromArgb(255, 220, 40), 6, ma);
                    Disc(g, mx, my, mr, Color.FromArgb(B(235 * ma), 8, 12, 30), 1);
                    using (var p = new GraphicsPath()) { p.AddEllipse(F(mx - mr), F(my - mr), F(2 * mr), F(2 * mr)); using (var br = new SolidBrush(A(Color.FromArgb(225, 238, 255), ma))) { var st = g.Save(); g.SetClip(p, CombineMode.Intersect); g.FillRectangle(br, F(mx - mr), F(my + 20), F(2 * mr), F(mr)); g.FillEllipse(br, F(mx - 30), F(my + 4), 60, 32); g.Restore(st); } }
                    for (int k = -4; k <= 4; k++) Line(g, mx + k * 36, my + 60, mx + k * 36, my + (k % 2 == 0 ? 90 : 76), Ink, 3, ma);
                    Ring(g, mx, my, mr, Color.FromArgb(255, 220, 40), 12, ma);
                    Txt(g, "< 1 MM", 70, mx, my - 90, NGold, ma, 0, Head, FontStyle.Bold, 5, Ink, 2);
                }
                Pop(g, "THE SMOOTHEST BALL IN THE UNIVERSE", 76, W / 2.0, 120, Color.White, lt, th + 1.6);
                FallHud(g, FallP(t), t, 0.7);
                return true;
            }

            // ======================= 5. THE IMPACT =======================
            case "n_impact":
            {
                double k = EInOut(Lin(lt, 0, c.Dur));
                Space(g, t, 0, -lt * 80, 1.4, "red", 0.35, 1);
                StarTunnel(g, t, 1800 + 1600 * k, 1, W / 2.0, H * 0.3, 3);
                double Rr = Mix(700, 3600, k * k);
                Glow(g, W / 2.0, H + Rr * 0.75, Rr * 1.4, NBlue, 0.6);
                Disc(g, W / 2.0, H + Rr * 0.82, Rr, Color.FromArgb(225, 238, 255), 1);
                FallHud(g, FallP(t), t, 1);
                Pop(g, "50%+ LIGHT SPEED", 120, W / 2.0, H * 0.33, NRed, lt, c.Cue("riser", 1.5));
                using (var br = new SolidBrush(Color.FromArgb(B(255 * Lin(lt, c.Dur - 0.4, c.Dur)), 255, 255, 255))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                return true;
            }
            case "n_marsh":
            {
                double tp = c.Cue("pop", 1.5), tb = c.Cue("boom", c.Dur - 1.2);
                using (var br = new SolidBrush(Color.FromArgb(3, 4, 10))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                Space(g, t, 0, -lt * 40, 1.2, "teal", 0.2, 0.8);
                double sy = H * 0.86;
                Glow(g, W / 2.0, sy, 1300, NBlue, 0.5);
                using (var br = new LinearGradientBrush(new RectangleF(-50, F(sy), W + 100, H - F(sy) + 50), Color.FromArgb(235, 245, 255), Color.FromArgb(90, 150, 250), 90f)) g.FillRectangle(br, -50, F(sy), W + 100, H - F(sy) + 50);
                double fall = EInOut(Lin(lt, tp - 0.3, tb));
                if (lt < tb)
                {
                    double my = Mix(-120, sy - 60, Math.Pow(fall, 2.2)), rot = lt * 40;
                    var st = g.Save(); g.TranslateTransform(W / 2f, F(my)); g.RotateTransform(F(rot));
                    using (var p = RoundRect(-70, -55, 140, 110, 40)) using (var brr = new LinearGradientBrush(new RectangleF(-70, -55, 140, 110), Color.FromArgb(255, 252, 250), Color.FromArgb(225, 215, 220), 60f)) g.FillPath(brr, p);
                    g.Restore(st);
                    for (int q = 1; q < 8; q++) Glow(g, W / 2.0, my - q * 40 * fall, 40 - q * 4, Color.White, 0.15 * fall);
                }
                Blast(g, W / 2.0, sy, lt - tb, 900, 11, Color.FromArgb(255, 240, 200), NBlue, 1);
                Pop(g, "ONE MARSHMALLOW", 110, W / 2.0, 130, Color.White, lt, tp, 1 - Lin(lt, tb - 0.2, tb));
                return true;
            }
            case "n_flash":
            {
                double tb = c.Cue("boom", 1.5), td = c.Cue("drop", c.Dur - 1.2);
                using (var br = new SolidBrush(Color.FromArgb(3, 4, 10))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                double sy = H * 0.7;
                using (var br = new LinearGradientBrush(new RectangleF(-50, F(sy), W + 100, H - F(sy) + 50), Color.FromArgb(225, 238, 255), Color.FromArgb(70, 120, 230), 90f)) g.FillRectangle(br, -50, F(sy), W + 100, H - F(sy) + 50);
                double e = lt - tb;
                Glow(g, W / 2.0, sy, 900, NBlue, 0.45);
                if (e < 0)
                {
                    // you, a streak of light, the instant before contact
                    double u = Lin(lt, 0, tb);
                    Sprite(g, GlowBmp(), W / 2.0, Mix(-200, sy - 60, u), 40, 400, 0, Color.White, 0.9);
                    Glow(g, W / 2.0, sy, 120 * u, Color.White, u);
                }
                if (e > -0.2)
                {
                    var r = new Random(13);
                    double a = Math.Exp(-Math.Max(0, e) * 0.7);
                    for (int i = 0; i < 90; i++)
                    {
                        double an = -Math.PI * r.NextDouble(), len = (400 + 900 * r.NextDouble()) * EOut(C01((e + 0.2) / 0.8));
                        Line(g, W / 2.0, sy, W / 2.0 + Math.Cos(an) * len, sy + Math.Sin(an) * len, i % 2 == 0 ? Color.FromArgb(170, 140, 255) : Color.FromArgb(120, 240, 255), 3 + 5 * r.NextDouble(), a * 0.7);
                    }
                    Glow(g, W / 2.0, sy, 500 * a + 60, Color.White, a);
                }
                // the smear spreading across the surface
                double sm = EOut(Lin(lt, td - 0.6, td + 1.2));
                Sprite(g, GlowBmp(), W / 2.0, sy + 4, 200 + 1700 * sm, 30 * (1 - sm) + 4, 0, NGold, Lin(lt, tb + 0.6, tb + 1) * 0.9);
                Pop(g, "X-RAYS", 140, W / 2.0, 140, Color.FromArgb(180, 150, 255), lt, tb + 0.1, 1 - Lin(lt, td - 0.4, td - 0.2));
                Pop(g, "THINNER THAN A HAIR", 110, W / 2.0, 140, NGold, lt, td);
                return true;
            }
            case "n_inside":
            {
                double th = c.Cue("hit", c.Dur - 1.5);
                Space(g, t, lt * 8, 0, 1, "teal", 0.2, 0.7);
                double k = EInOut(Lin(lt, 0, c.Dur)), R = Mix(300, 430, k), cx = W / 2.0 + Mix(-180, -330, k), cy = H * 0.56;
                Cutaway(g, cx, cy, R, t, 1, 0);
                Pop(g, "10 BILLION x STRONGER THAN STEEL", 76, W / 2.0, 120, NGold, lt, th);
                return true;
            }
            case "n_pasta":
            {
                double ts = c.Cue("slam", c.Dur - 1.2);
                using (var br = new SolidBrush(Color.FromArgb(4, 5, 14))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                Glow(g, W / 2.0, H / 2.0, 900, Color.FromArgb(120, 70, 200), 0.35);
                double t1 = ts - 2.6, t2 = ts - 1.7, t3 = ts - 0.8;
                double m1 = EInOut(Lin(lt, t2 - 0.3, t2 + 0.3)), m2 = EInOut(Lin(lt, t3 - 0.3, t3 + 0.3));
                double spinY = Math.Cos(lt * 0.4);
                for (int iz = 0; iz < 4; iz++)
                    for (int iy = 0; iy < 4; iy++)
                        for (int ix = 0; ix < 6; ix++)
                        {
                            double X = (ix - 2.5) * 170, Y = (iy - 1.5) * 150, Z = (iz - 1.5) * 160;
                            double xr = X * spinY - Z * Math.Sin(lt * 0.4), zr = X * Math.Sin(lt * 0.4) + Z * spinY;
                            double f = 900 / (900 + zr), px = W / 2.0 + xr * f, py = H * 0.55 + Y * f;
                            double depthA = 0.45 + 0.55 * (1 - (zr + 400) / 800);
                            double w = Mix(Mix(60, 160, m1), 170, m2) * f, h = Mix(Mix(60, 26, m1), 110, m2) * f * (m2 > 0.5 ? 0.18 : 1);
                            Color col = Lerp(Lerp(Color.FromArgb(255, 200, 120), Color.FromArgb(255, 150, 90), m1), Color.FromArgb(150, 210, 255), m2);
                            Glow(g, px, py, Math.Max(w, h) * 0.8, col, 0.25 * depthA);
                            using (var p = RoundRect(px - w / 2, py - h / 2, w, Math.Max(4, h), Math.Min(w, Math.Max(4, h)) / 2))
                            using (var br = new LinearGradientBrush(new RectangleF(F(px - w / 2), F(py - h / 2 - 1), F(w), F(Math.Max(4, h) + 2)), A(Color.White, depthA), A(col, depthA), 90f)) g.FillPath(br, p);
                        }
                Pop(g, "GNOCCHI", 84, W * 0.2, 140, NGold, lt, t1, 1 - Lin(lt, ts - 0.2, ts));
                Pop(g, "SPAGHETTI", 84, W * 0.5, 140, NGold, lt, t2, 1 - Lin(lt, ts - 0.2, ts));
                Pop(g, "LASAGNE", 84, W * 0.8, 140, NGold, lt, t3, 1 - Lin(lt, ts - 0.2, ts));
                Pop(g, "MATTER CRUSHED INTO SHAPES", 84, W / 2.0, 140, Color.White, lt, 0.4, 1 - Lin(lt, t1 - 0.3, t1 - 0.1));
                return true;
            }
            case "n_core":
            {
                double td = c.Cue("drop", 1.5);
                using (var br = new SolidBrush(Color.FromArgb(3, 4, 12))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                double zoom = Mix(1, 1.4, EInOut(Lin(lt, 0, c.Dur)));
                Glow(g, W / 2.0, H / 2.0, 620 * zoom, Color.FromArgb(160, 90, 255), 0.6);
                Glow(g, W / 2.0, H / 2.0, 300 * zoom, Color.FromArgb(240, 220, 255), 0.7);
                var r = new Random(21);
                Color[] qc = { Color.FromArgb(255, 80, 80), Color.FromArgb(80, 255, 120), Color.FromArgb(90, 140, 255) };
                for (int i = 0; i < 260; i++)
                {
                    double an = r.NextDouble() * 6.283 + t * (0.5 + r.NextDouble()), rr = 330 * zoom * Math.Sqrt(r.NextDouble());
                    double x = W / 2.0 + Math.Cos(an) * rr + Math.Sin(t * 13 + i) * 6, y = H / 2.0 + Math.Sin(an) * rr * 0.9 + Math.Cos(t * 11 + i) * 6;
                    Glow(g, x, y, 12, qc[i % 3], 0.9);
                    Disc(g, x, y, 4, Color.White, 0.8);
                }
                double qa = Lin(lt, td, td + 0.2) * (0.8 + 0.2 * Math.Sin(t * 4));
                Txt(g, "?", 420 * Back(Lin(lt, td, td + 0.4)) + 1, W / 2.0, H / 2.0, Color.White, qa, 0, Head, FontStyle.Bold, 14, Ink, 0, 1);
                return true;
            }

            // ======================= 6. YOU'RE WEARING ONE =======================
            case "n_merge":
            {
                double tb = c.Cue("boom", c.L(1) + 0.5), L1 = c.L(1);
                using (var br = new SolidBrush(Color.FromArgb(4, 5, 14))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                Space(g, t, lt * 6, 0, 1, "violet", 0.2, 0.7);
                double k = C01(lt / tb), sep = Mix(14, 1.2, Math.Pow(k, 1.6)), ph = 8 * Math.PI * Math.Pow(k, 2.2) + lt * 0.8;
                GridWell(g, t, W / 2.0, H * 0.5, 6, 3, lt * 0.1, 0.55, 60, 900, lt < tb ? 0.6 + 2 * k : 3 * Math.Exp(-(lt - tb) * 0.5), 0.9, lt < tb ? 4 + 12 * k : 8, 0.8, Color.FromArgb(110, 160, 255), 28, 28);
                if (lt < tb)
                {
                    for (int sgn = -1; sgn <= 1; sgn += 2)
                    {
                        PointF q; double zc;
                        P3(Math.Cos(ph) * sep * sgn, 1.2, Math.Sin(ph) * sep * sgn, lt * 0.1, 0.55, 60, 900, W / 2.0, H * 0.5, out q, out zc);
                        for (int tr = 1; tr < 14; tr++)
                        {
                            double kk = C01((lt - tr * 0.03) / tb), sp2 = Mix(14, 1.2, Math.Pow(kk, 1.6)), p2 = 8 * Math.PI * Math.Pow(kk, 2.2) + (lt - tr * 0.03) * 0.8; PointF q2; double z2;
                            if (P3(Math.Cos(p2) * sp2 * sgn, 1.2, Math.Sin(p2) * sp2 * sgn, lt * 0.1, 0.55, 60, 900, W / 2.0, H * 0.5, out q2, out z2)) Glow(g, q2.X, q2.Y, 18 - tr, NBlue, 0.5 * (1 - tr / 14.0));
                        }
                        NStar(g, q.X, q.Y, 26 * 60 / zc, t, 0.3, 0.3, 0.2, 1, 35, 18, false, sgn);
                    }
                }
                Blast(g, W / 2.0, H * 0.48, lt - tb, 1100, 17, Color.FromArgb(255, 160, 60), NGold, 1);
                Pop(g, "COLLISION", 130, W / 2.0, 130, NGold, lt, tb + 0.1);
                return true;
            }
            case "n_gw":
            {
                double tsh = c.Cue("shimmer", c.Dur - 1.5);
                using (var br = new SolidBrush(Color.FromArgb(3, 5, 12))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                Space(g, t, lt * 10, 0, 1, "teal", 0.25, 0.8);
                double ex = W * 0.62, ey = H * 0.55, er = 230;
                for (int q = 0; q < 6; q++)
                {
                    double u = ((lt * 0.35 + q / 6.0) % 1.0);
                    Ring(g, -600, ey, 600 + u * 2400, NBlue, 5, 0.5 * Math.Sin(Math.PI * u));
                }
                double sq = 0.05 * Math.Sin(t * 5) * Lin(lt, 0.5, 1.5);
                var st = g.Save(); g.TranslateTransform(F(ex), F(ey)); g.ScaleTransform(F(1 + sq), F(1 - sq)); g.TranslateTransform(F(-ex), F(-ey));
                Earth(g, ex, ey, er, 1);
                g.Restore(st);
                double ta = Lin(lt, tsh - 0.3, tsh + 0.4);
                for (int k = 0; k < 9; k++)
                {
                    double an = -Math.PI * 0.95 + k * 0.42;
                    double tx = ex + Math.Cos(an) * er, ty = ey + Math.Sin(an) * er;
                    Line(g, tx, ty, tx + Math.Cos(an) * 700, ty + Math.Sin(an) * 700, Color.FromArgb(150, 220, 255), 3, ta * 0.4);
                    Glow(g, tx, ty, 20, Color.White, ta);
                }
                Pop(g, "130 MILLION LIGHT-YEARS AWAY", 76, W / 2.0, 130, Color.White, lt, 3.2);
                return true;
            }
            case "n_gold":
            {
                double ts = c.Cue("slam", c.Dur - 1.5);
                using (var br = new SolidBrush(Color.FromArgb(4, 4, 10))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                Blast(g, W / 2.0, H * 0.5, 2 + lt * 0.5, 620, 17, Color.FromArgb(255, 120, 60), NGold, 1);
                var r = new Random(31);
                for (int i = 0; i < 160; i++)
                {
                    double an = r.NextDouble() * 6.283, rr = 200 + 600 * r.NextDouble() + lt * 25;
                    StarPoint(g, W / 2.0 + Math.Cos(an) * rr, H * 0.5 + Math.Sin(an) * rr * 0.8, 2 + 2 * r.NextDouble(), NGold, (0.5 + 0.5 * Math.Sin(t * 3 + i)) * 0.9, false);
                }
                double k = Lin(lt, ts + 0.2, ts + 0.5);
                if (k > 0)
                {
                    double sc = Back(k), x = W / 2.0, y = H * 0.46;
                    var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(sc), F(sc));
                    using (var p = RoundRect(-150, -170, 300, 340, 24)) { using (var br = new SolidBrush(Color.FromArgb(230, 20, 16, 6))) g.FillPath(br, p); using (var pen = new Pen(NGold, 10f)) g.DrawPath(pen, p); }
                    Txt(g, "79", 54, -95, -120, NGold, 1, 0, Head, FontStyle.Bold);
                    Txt(g, "Au", 190, 0, 0, NGold, 1, 0, Head, FontStyle.Bold, 0, null, 0, 1);
                    g.Restore(st);
                }
                return true;
            }
            case "n_ring":
            {
                double L1 = c.L(1), tb = c.Cue("boom", 3), tsh = c.Cue("shimmer", c.Dur - 1);
                using (var br = new SolidBrush(Color.FromArgb(4, 4, 10))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                Space(g, t, lt * 10, 0, 1, "warm", 0.25, 0.8);
                if (lt < L1 - 0.2)
                {
                    // gold drifting across space into the cloud that will become the Solar System
                    var r = new Random(9);
                    for (int i = 0; i < 400; i++)
                    {
                        double u = ((lt * 0.12 + r.NextDouble()) % 1.0), y = H * 0.5 + (r.NextDouble() - 0.5) * 500 * (1 - u * 0.7);
                        Glow(g, Mix(-100, W * 0.78, u), y, 4 + 4 * r.NextDouble(), NGold, 0.7);
                    }
                    var rc = new Random(41);   // the gas cloud that will become the Solar System
                    for (int i = 0; i < 45; i++) { double an = rc.NextDouble() * 6.283 + lt * 0.05, rr = 260 * Math.Sqrt(rc.NextDouble()); Glow(g, W * 0.8 + Math.Cos(an) * rr, H * 0.5 + Math.Sin(an) * rr * 0.6, 90 + 80 * rc.NextDouble(), i % 2 == 0 ? Color.FromArgb(200, 110, 60) : Color.FromArgb(240, 170, 90), 0.22); }
                    if (lt > tb + 0.05) Sun(g, W * 0.8, H * 0.5, 30 * Lin(lt, tb, tb + 1.5), Lin(lt, tb, tb + 1), t);
                    Pop(g, "BEFORE EARTH EXISTED", 96, W / 2.0, 130, NGold, lt, tb);
                }
                else
                {
                    double k = EOut(Lin(lt, L1 - 0.2, L1 + 0.8));
                    NStar(g, W * 0.8, H * 0.3, 40, t, 0.2, 0.4, 0.3, 0.6 * k);
                    GoldRing(g, W * 0.45, H * 0.55, 270 * k + 1, t, k);
                    Pop(g, "A PIECE OF A NEUTRON STAR", 84, W / 2.0, 120, NGold, lt, tsh);
                }
                return true;
            }
            case "n_end":
            {
                using (var br = new SolidBrush(Color.FromArgb(4, 4, 12))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                Space(g, t, lt * 8, 0, 1, "violet", 0.3, 0.9);
                NStar(g, W * 0.27, H * 0.5, 120, t, 0.3, 0.9, 0.6, Lin(lt, 0, 0.4));
                GoldRing(g, W * 0.73, H * 0.52, 180, t, Lin(lt, 0.3, 0.7));
                Txt(g, "=", 160, W / 2.0, H * 0.5, Color.White, Lin(lt, 0.6, 0.9), 0, Head, FontStyle.Bold);
                Pop(g, "WHAT WOULD YOU WANT TO SEE UP CLOSE?", 70, W / 2.0, 130, Color.White, lt, c.Cue("ding", 2) + 1.0);
                double b = Lin(lt, c.Dur - 3.2, c.Dur - 2.9) * (0.85 + 0.15 * Math.Sin(t * 6));
                using (var p = RoundRect(W / 2.0 - 230, H - 190, 460, 100, 50)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, p);
                Txt(g, "SUBSCRIBE", 54, W / 2.0, H - 140, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 3);
                return true;
            }
        }
        return false;
    }

    static double FallP(double t)
    {
        double a = SceneStart("n_fall"), b = SceneEnd("n_impact");
        return C01((t - a) / Math.Max(1, b - a));
    }
    static void DrawCube(Graphics g, double x, double y, double s, double a)
    {
        var top = new[] { new PointF(F(x), F(y - s)), new PointF(F(x + s * 0.87), F(y - s * 0.5)), new PointF(F(x), F(y)), new PointF(F(x - s * 0.87), F(y - s * 0.5)) };
        var left = new[] { new PointF(F(x - s * 0.87), F(y - s * 0.5)), new PointF(F(x), F(y)), new PointF(F(x), F(y + s)), new PointF(F(x - s * 0.87), F(y + s * 0.5)) };
        var right = new[] { new PointF(F(x + s * 0.87), F(y - s * 0.5)), new PointF(F(x), F(y)), new PointF(F(x), F(y + s)), new PointF(F(x + s * 0.87), F(y + s * 0.5)) };
        using (var b1 = new SolidBrush(A(Color.White, a))) g.FillPolygon(b1, top);
        using (var b2 = new SolidBrush(A(Color.FromArgb(205, 215, 235), a))) g.FillPolygon(b2, left);
        using (var b3 = new SolidBrush(A(Color.FromArgb(170, 185, 215), a))) g.FillPolygon(b3, right);
    }
    static void StadiumTop(Graphics g, double x, double y, double s, double a)
    {
        if (a <= 0.01) return;
        double w = 760 * s, h = 380 * s;
        using (var br = new SolidBrush(A(Color.FromArgb(60, 66, 84), a))) g.FillEllipse(br, F(x - w / 2), F(y - h / 2), F(w), F(h));
        using (var br = new SolidBrush(A(Color.FromArgb(40, 140, 70), a))) g.FillRectangle(br, F(x - w * 0.3), F(y - h * 0.28), F(w * 0.6), F(h * 0.56));
        using (var p = new Pen(A(Color.White, a * 0.8), 3f)) { g.DrawRectangle(p, F(x - w * 0.3), F(y - h * 0.28), F(w * 0.6), F(h * 0.56)); g.DrawLine(p, F(x), F(y - h * 0.28), F(x), F(y + h * 0.28)); }
        for (int k = 0; k < 4; k++) { double an = k * Math.PI / 2 + Math.PI / 4; Glow(g, x + Math.Cos(an) * w * 0.47, y + Math.Sin(an) * h * 0.47, 60, Color.FromArgb(255, 245, 220), a); }
    }
    // front view: you see the front AND part of the back (gravitational light bending)
    static void LensView(Graphics g, double x, double y, double R, double t, double k, double a)
    {
        // Einstein ring of background light
        for (int i = 0; i < 48; i++)
        {
            double an = i * 6.283 / 48 + t * 0.05;
            Sprite(g, GlowBmp(), x + Math.Cos(an) * R * 1.45, y + Math.Sin(an) * R * 1.45, 70, 14, an * 57.3 + 90, Color.FromArgb(200, 225, 255), 0.5 * k * a);
        }
        Ring(g, x, y, R * 1.45, Color.FromArgb(170, 210, 255), 3, 0.5 * k * a);
        NStar(g, x, y, R, t, 0.06, 0.1, 0.12, a, 25, 10);
        // the wrapped-around back side: a band at the limb carrying the far hot spot
        double band = 0.12 * k;
        if (band > 0.005)
        {
            Ring(g, x, y, R * (1 + band / 2), Color.FromArgb(120, 170, 255), R * band, a * 0.9);
            double an = -0.55 + 0.15 * Math.Sin(t * 0.5);
            Glow(g, x + Math.Cos(an) * R * (1 + band / 2), y + Math.Sin(an) * R * (1 + band / 2), R * 0.18, Color.FromArgb(255, 210, 120), a * k);
            Arrow(g, x + Math.Cos(an) * R * 1.9, y + Math.Sin(an) * R * 1.9, x + Math.Cos(an) * R * 1.25, y + Math.Sin(an) * R * 1.25, NGold, 7, a * k);
            Txt(g, "THE BACK", 56, Math.Max(260, Math.Min(W - 260, x + Math.Cos(an) * R * 2.2)), y + Math.Sin(an) * R * 2.2, NGold, a * k, 0, Head, FontStyle.Bold, 5, Ink, 2);
        }
    }
    // cutaway: outer crust, inner crust (pasta), outer core, inner core (?)
    static void Cutaway(Graphics g, double x, double y, double R, double t, double a, double focus)
    {
        Glow(g, x, y, R * 2.4, NBlue, 0.35 * a);
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(F(x - R), F(y - R), F(2 * R), F(2 * R));
            using (var br = new PathGradientBrush(p) { CenterColor = A(Color.FromArgb(225, 240, 255), a), SurroundColors = new[] { A(Color.FromArgb(90, 150, 255), a) }, FocusScales = new PointF(0.5f, 0.5f) }) g.FillPath(br, p);
        }
        double[] rr = { 1.0, 0.93, 0.8, 0.45 };
        Color[] cc = { Color.FromArgb(150, 160, 185), Color.FromArgb(255, 170, 90), Color.FromArgb(160, 90, 255), Color.FromArgb(255, 255, 255) };
        string[] lbl = { "CRUST", "NUCLEAR PASTA", "NEUTRON FLUID", "???" };
        for (int i = 0; i < 4; i++)
        {
            double r = R * rr[i];
            using (var br = new SolidBrush(A(cc[i], a))) g.FillPie(br, F(x - r), F(y - r), F(2 * r), F(2 * r), -95, 100);
        }
        Glow(g, x + R * 0.1, y - R * 0.12, R * 0.4, Color.White, 0.6 * a * (0.8 + 0.2 * Math.Sin(t * 3)));
        for (int i = 0; i < 4; i++)
        {
            double r = R * (i < 3 ? (rr[i] + rr[i + 1]) / 2 : rr[3] * 0.5), an = -45 * Math.PI / 180;
            double px = x + Math.Cos(an) * r, py = y + Math.Sin(an) * r;
            Line(g, px, py, x + R * 1.25, py - 120 + i * 80, Color.White, 2, a * 0.8);
            Txt(g, lbl[i], 56, x + R * 1.28, py - 120 + i * 80, i == 3 ? NGold : Color.White, a, -1, Head, FontStyle.Bold, 4, Ink, 2);
        }
    }
}
