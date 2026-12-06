using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 4 scenes: "What Happens If You Sink to the Bottom of the Ocean?"
public static partial class Ab
{
    // log-depth interpolation through (time, depth) keys
    static double DKeys(double lt, params double[] k)
    {
        if (lt <= k[0]) return k[1];
        for (int i = 0; i + 3 < k.Length; i += 2)
            if (lt <= k[i + 2])
            {
                double u = (lt - k[i]) / Math.Max(1e-6, k[i + 2] - k[i]);
                return Math.Exp(Mix(Math.Log(k[i + 1] + 20), Math.Log(k[i + 3] + 20), u)) - 20;
            }
        return k[k.Length - 1];
    }
    static double DLin(Ctx c, double d0, double d1) { return Math.Exp(Mix(Math.Log(d0 + 20), Math.Log(d1 + 20), C01(c.lt / c.Dur))) - 20; }

    static readonly string[] ChRange = { "", "0 – 200 M", "200 – 1,000 M", "1,000 – 4,000 M", "4,000 – 6,000 M", "6,000 – 10,935 M", "10,935 M" };
    static readonly double[] ChDepth = { 0, 0, 200, 1000, 4000, 6000, 10935 };

    static bool AbyssScene(Graphics g, Ctx c, string s)
    {
        if (!(s.StartsWith("a4_") || s.StartsWith("s4_") || s == "ch_card")) return false;
        var st0 = g.Save();
        bool cam = (s.StartsWith("a4_") && s != "a4_everest") || s.StartsWith("s4_");
        if (cam)
        {
            camBase = g.Transform;
            double tt = c.t, roll = 0.8 * Math.Sin(tt * 0.37) + 0.35 * Math.Sin(tt * 0.91), bob = 10 * Math.Sin(tt * 0.53);
            g.TranslateTransform(W / 2f, F(H / 2.0 + bob)); g.RotateTransform(F(roll)); g.ScaleTransform(1.05f, 1.05f); g.TranslateTransform(-W / 2f, -H / 2f);
        }
        fearS = s.StartsWith("a4_") ? s : null; fearC = c; fearV = null;
        bool ok = AbyssInner(g, c, s);
        fearS = null;
        g.Restore(st0); camBase = null;
        return ok;
    }
    static bool AbyssInner(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        Color yel = Color.FromArgb(255, 215, 40);
        switch (s)
        {
            case "ch_card":
            {
                int ch = chap[c.cur];
                double d = ChDepth[Math.Min(6, ch)];
                var v = new DView { d = d + 30 * lt, pitch = 0.15, sink = 0.6, lamp = d >= 1000 ? 0.6 : 0, bio = d >= 1000 && d < 6000 ? 0.4 : 0 };
                Dive(g, t, v);
                double a = Fade(lt, 0.05, c.Dur + 0.3, 0.25, 0.4), k = EOut(Lin(lt, 0.05, 0.9));
                using (var br = new SolidBrush(Color.FromArgb(B(110 * a), 0, 0, 0))) g.FillRectangle(br, 0, 0, W, H);
                Txt(g, ch <= 5 ? string.Format("ZONE {0} OF 5", ch) : "JOURNEY'S END", 30, W / 2.0, 380, Color.FromArgb(170, 200, 225), a, 0, Head, FontStyle.Bold, 0, null, 10);
                Line(g, W / 2.0 - 280 * k, 425, W / 2.0 + 280 * k, 425, ZnC[Math.Min(4, Math.Max(0, ch - 1))], 3, a);
                var st = g.Save(); g.TranslateTransform(W / 2f, 520f); double sc = Mix(1.08, 1, k); g.ScaleTransform(F(sc), F(sc));
                Txt(g, caps[c.cur], 104, 0, 0, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 4, 0.8);
                g.Restore(st);
                Txt(g, ChRange[Math.Min(6, ch)], 40, W / 2.0, 625, ZnC[Math.Min(4, Math.Max(0, ch - 1))], a * Lin(lt, 0.3, 0.7), 0, Head, FontStyle.Bold, 0, null, 8);
                // zone strip: where you are in the whole column
                for (int z = 0; z < 5; z++)
                {
                    double x0 = W / 2.0 - 400 + z * 160;
                    bool on = z == ch - 1 || (ch == 6 && z == 4);
                    using (var br = new SolidBrush(A(ZnC[z], a * (on ? 0.95 : 0.25)))) g.FillRectangle(br, F(x0), 720, 150, F(on ? 14 : 8));
                    Txt(g, ZnS[z], 18, x0 + 75, 755, on ? Color.White : Color.FromArgb(130, 145, 160), a, 0, Head, FontStyle.Bold, 0, null, 4);
                }
                Helmet(g, 0.6);
                return true;
            }

            // ================= COLD OPEN: on the bottom =================
            case "a4_bottom":
            {
                double tm = c.Cue("moan", c.Dur - 1.5);
                double lampOn = lt < 0.8 ? 0 : C01((lt - 0.8) / 0.25) * (lt < 1.3 ? (Math.Sin(lt * 60) > 0 ? 1 : 0.4) : 1);
                var v = new DView { d = 10935, pitch = -0.32 + 0.05 * Math.Sin(t * 0.2), lamp = lampOn, sink = 0.04, yaw = 0.25 * Math.Sin(t * 0.12), lampY = 0.6 };
                Dive(g, t, v);
                double hy = HorizonY(v) - 40;
                Seafloor(g, t, v, hy, lt * 0.15, 0.7, 11);
                Color wc = WaterCol(v.d);
                Xeno(g, W * 0.3, H * 0.83, 70, LitAt(v, W * 0.3, H * 0.83), wc, 1, 1);
                Xeno(g, W * 0.62, H * 0.74, 44, LitAt(v, W * 0.62, H * 0.74), wc, 1, 2);
                Xeno(g, W * 0.8, H * 0.9, 90, LitAt(v, W * 0.8, H * 0.9), wc, 1, 3);
                // amphipods swarm into the light after "not alone"
                double sw = Lin(lt, tm - 0.2, tm + 1.6);
                if (sw > 0) AmphiSwarm(g, t, v, 34, sw, 7);
                Helmet(g, 1);
                DiveHud(g, v.d, Lin(lt, 0.6, 1.4), t);
                WhiteFlash(g, 0, null);
                if (lt < 0.8) using (var br = new SolidBrush(Color.FromArgb(B(255 * (1 - lt / 0.8)), 0, 0, 0))) g.FillRectangle(br, 0, 0, W, H);
                return true;
            }
            case "a4_rewind":
            {
                double tb = c.Cue("boom", c.Dur - 0.5);
                double u = EInOut(Lin(lt, 0.4, tb));
                double d = Math.Exp(Mix(Math.Log(10936), Math.Log(1.5), u)) - 1;
                var v = new DView { d = d, pitch = 0.25, sink = -14 * Math.Sin(Math.PI * C01(u)) - 0.3, lamp = d > 1000 ? 1 : 0, bio = d > 1000 && d < 4000 ? 0.6 : 0 };
                Dive(g, t, v);
                Helmet(g, 1);
                DiveHud(g, d, 1, t, 0.6 * Math.Sin(Math.PI * C01(u)));
                double ra = Lin(lt, 0.3, 0.6) * (1 - Lin(lt, tb - 0.2, tb));
                Txt(g, "◀◀  REWIND  3 HOURS", 46, W / 2.0, 200, Color.White, ra * (Math.Sin(t * 8) > -0.3 ? 1 : 0.4), 0, Head, FontStyle.Bold, 5, Ink, 6);
                for (int y = 0; y < H; y += 6) using (var br = new SolidBrush(Color.FromArgb(B(20 * ra), 0, 0, 0))) g.FillRectangle(br, 0, y, W, 2);
                WhiteFlash(g, Lin(lt, tb - 0.15, tb) * 0.9, Color.FromArgb(220, 245, 255));
                return true;
            }

            // ================= SUNLIT ZONE =================
            case "a4_surface":
            {
                double tw = c.Cue("whoosh", c.Dur - 1.2);
                double go = EIn(Lin(lt, tw - 0.1, tw + 1.3));
                double wy = Mix(H * 0.56, -320, go);                   // waterline height on screen
                double d = 0.4 + 3 * go;
                var v = new DView { d = d, pitch = 0.05, sink = 0.2 + 1.5 * go, roll = 2.5 * Math.Sin(t * 0.9) * (1 - go) };
                Dive(g, t, v);
                Bubbles(g, t, go * (1 - Lin(lt, tw + 1.5, tw + 3)), W * 0.5, H + 60, W * 0.8, 3);
                if (wy > -300) AboveWater(g, t, wy, v.roll);
                Helmet(g, 1);
                DiveHud(g, d < 1 ? 0 : d, Lin(lt, 0.4, 1.2), t);
                // "3 hours earlier" title
                double ta = Fade(lt, 0.2, c.E(0) - 0.4, 0.4, 0.5);
                Txt(g, "3 HOURS EARLIER", 44, W / 2.0, H * 0.72, Color.White, ta, 0, Head, FontStyle.Bold, 6, Ink, 10);
                Txt(g, "PACIFIC OCEAN  ·  ABOVE THE MARIANA TRENCH", 28, W / 2.0, H * 0.72 + 52, Color.FromArgb(220, 235, 250), ta, 0, Head, FontStyle.Bold, 5, Ink, 6);
                if (lt < 0.5) WhiteFlash(g, 0.9 * (1 - lt / 0.5), Color.FromArgb(220, 245, 255));
                return true;
            }
            case "a4_sink":
            {
                double d = DLin(c, 3.4, 11);
                var v = new DView { d = d, pitch = Mix(0.75, 0.3, EInOut(lt / c.Dur)), sink = 1.4, roll = 1.2 * Math.Sin(t * 0.7) };
                Dive(g, t, v);
                BoatFromBelow(g, t, v);
                Bubbles(g, t, 1 - Lin(lt, 1.5, c.Dur), W * 0.5, H + 60, W * 0.6, 5);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_colors":
            {
                double d = DKeys(lt, 0, 11, c.E(0), 19, c.E(1), 46, c.Dur, 150);
                var v = new DView { d = d, pitch = Mix(0.2, -0.05, lt / c.Dur), sink = 1.1 };
                Dive(g, t, v);
                FishSchool(g, t, Mix(W * 1.2, -W * 0.3, lt / c.Dur), H * 0.3, 260, 26, 46, -1, Lerp(WaterCol(d), Color.FromArgb(20, 40, 60), 0.6), 0.85 * (1 - Lin(d, 60, 120)), 4);
                Glove(g, W * 0.64, H * 0.86, 1.05, d, t, EOut(Lin(lt, 0.1, 0.8)), true);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_blue":
            {
                double d = DLin(c, 150, 232);
                var v = new DView { d = d, pitch = Mix(0, 0.55, EInOut(Lin(lt, 0, 2.5))), sink = 1 };
                Dive(g, t, v);
                FishSchool(g, t, Mix(-W * 0.2, W * 1.2, lt / c.Dur), HorizonY(v) - H * 0.75, 380, 40, 40, 1, Color.FromArgb(6, 18, 36), 0.8, 8);
                Glove(g, W * 0.64, Mix(H * 0.86, H * 1.5, EIn(Lin(lt, 0, 1.6))), 1.05, d, t, 1 - Lin(lt, 1.0, 1.6), false);
                Jelly(g, W * 0.3 + 40 * Math.Sin(t * 0.3), H * 0.55 - lt * 12, 60, t, Color.FromArgb(150, 200, 255), 0.5, 0.4);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }

            // ================= TWILIGHT ZONE =================
            case "a4_twilight":
            {
                double d = DLin(c, 232, 380);
                var v = new DView { d = d, pitch = Mix(0.85, 0.6, lt / c.Dur), sink = 0.9 };
                Dive(g, t, v);
                Jelly(g, W * 0.68 + 30 * Math.Sin(t * 0.4), H * 0.6 - lt * 10, 80, t, Color.FromArgb(120, 170, 255), 0.55, 0.6);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_migrate":
            {
                double d = DLin(c, 380, 600);
                var v = new DView { d = d, pitch = 0.05, sink = 1 };
                Dive(g, t, v);
                Color wc = WaterCol(d);
                // the nightly migration: a column of small animals streaming up past you
                var r = new Random(21);
                double dens = Lin(lt, 0.3, 2.5);
                for (int i = 0; i < 240; i++)
                {
                    double layer = r.NextDouble(), sz = 26 + 110 * layer * layer, sp = 80 + 300 * layer;
                    double x0 = r.NextDouble() * (W + 300) - 150, y0 = r.NextDouble() * (H + 400);
                    double y = (y0 - t * sp) % (H + 400); if (y < 0) y += H + 400; y -= 200;
                    double x = x0 + Math.Sin(t * 0.8 + i) * 30;
                    double a = dens * (0.45 + 0.55 * layer) * (i < 240 * dens ? 1 : 0);
                    if (r.NextDouble() < 0.7) Lanternfish(g, x, y, sz, i % 2 == 0 ? 1 : -1, t + i, 0.45 + 0.4 * layer, wc, a);
                    else Disc(g, x, y, 2 + 3 * layer, Color.FromArgb(200, 225, 240), a * 0.6);
                }
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_barreleye":
            {
                double tp = c.Cue("pop", c.Dur - 1.5);
                double d = DLin(c, 600, 700);
                var v = new DView { d = d, pitch = 0, sink = 0.5 };
                Dive(g, t, v);
                double eye = EInOut(Lin(lt, tp - 1.2, tp + 0.3));
                double bx = Mix(W * 0.3, W * 0.5, lt / c.Dur), by = H * 0.56 + 14 * Math.Sin(t * 0.5);
                Barreleye(g, bx, by, 700, 1, t, eye, 0.8, WaterCol(d), EOut(Lin(lt, 0, 1.2)));
                // a faint shadow drifting overhead: what it is looking for
                Fish(g, Mix(W * 1.1, W * 0.2, lt / c.Dur), H * 0.12, 140, -1, t, Color.FromArgb(2, 6, 14), 0.6 * eye);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_lastlight":
            {
                double td = c.Cue("drop", c.E(0) - 0.4);
                double d = DKeys(lt, 0, 700, td, 1000, c.Dur, 1040);
                var v = new DView { d = d, pitch = 0.65, sink = 0.6 };
                Dive(g, t, v);
                // the very last glimmer above, gone at 1,000 m
                double gl = C01(1 - (d - 700) / 300);
                Glow(g, W / 2.0, HorizonY(v) - H * 1.05 + 160, 420, Color.FromArgb(60, 110, 170), 0.35 * gl * gl);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }

            // ================= MIDNIGHT ZONE =================
            case "a4_dark":
            {
                double ts = c.Cue("shimmer", c.Dur - 0.8);
                double d = DLin(c, 1040, 1120);
                var v = new DView { d = d, pitch = 0, sink = 0.5, bio = Lin(lt, ts - 0.2, ts + 1.5) * 0.5 };
                Dive(g, t, v);
                if (lt > ts - 0.1) { Glow(g, W * 0.62, H * 0.42, 40, BioC, 0.9 * Math.Pow(Math.Max(0, Math.Sin((lt - ts) * 3)), 2)); }
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_glow":
            {
                double d = DLin(c, 1120, 1300);
                var v = new DView { d = d, pitch = 0, sink = 0.5, bio = 1.3 };
                Dive(g, t, v);
                CombJelly(g, W * 0.3 + 20 * Math.Sin(t * 0.5), H * 0.45 - lt * 15, 150, t, 0.9);
                Siphonophore(g, W * 0.55, H * 0.25, 900, 0.5, t, 0.8);
                Jelly(g, W * 0.72, H * 0.62 - lt * 8, 70, t, BioB, 0.8, 1.2);
                Jelly(g, W * 0.15, H * 0.75 - lt * 10, 40, t + 2, BioC, 0.7, 1.2);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_angler":
            {
                double tg = c.Cue("glitch", c.Dur * 0.5);
                double d = DLin(c, 1300, 1340);
                var v = new DView { d = d, pitch = 0, sink = 0.3, bio = 0.4 };
                Dive(g, t, v);
                double lunge = EOut(Lin(lt, tg - 0.1, tg + 0.35));
                double ax = Mix(W * 0.8, W * 0.52, EOut(Lin(lt, 0, tg))), ay = H * 0.55, sz = Mix(380, 900, lunge);
                Angler(g, ax, ay, sz, -1, t, lunge, 0.12 + 0.2 * lunge, WaterCol(d), 1, 1);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_lamp":
            {
                double th = c.Cue("hit", 0.5);
                double d = DLin(c, 1340, 1380);
                double on = lt < th ? 0 : C01((lt - th) / 0.12) * (lt - th < 0.35 ? (Math.Sin((lt - th) * 70) > 0 ? 1 : 0.5) : 1);
                var v = new DView { d = d, pitch = 0, sink = 0.4, lamp = on, bio = 0.4 };
                Dive(g, t, v);
                double away = EIn(Lin(lt, th + 0.6, c.Dur + 0.5));
                double ax = Mix(W * 0.52, W * 0.95, away), sz = Mix(900, 500, away);
                Angler(g, ax, H * 0.55 + 40 * away, sz, -1 + 2 * (away > 0.15 ? 1 : 0), t, Mix(0.9, 0.2, away), Math.Max(0.12, LitAt(v, ax, H * 0.55)), WaterCol(d), 1, 1 - 0.6 * on);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                if (on > 0 && lt - th < 0.25) WhiteFlash(g, 0.25 * (1 - (lt - th) / 0.25), Color.FromArgb(255, 250, 235));
                return true;
            }
            case "a4_whale":
            {
                double tb = c.Cue("boom", c.E(0) - 0.5), tso = c.Cue("sonar", c.Dur - 2);
                double d = DLin(c, 1380, 2500);
                var v = new DView { d = d, pitch = 0, sink = 0.5, lamp = 1, bio = 0.25 };
                Dive(g, t, v);
                double k = Lin(lt, 0.3, c.Dur + 1.5);
                double wx = Mix(W * 1.9, -W * 0.9, k), wy = H * 0.52 + 50 * Math.Sin(t * 0.2);
                SpermWhale(g, wx, wy, 2700, -1, t, 0.9, WaterCol(d), 1);
                // clicks: rings travelling out from the head
                double hx = wx - 2700 * 0.45;
                for (int q = 0; q < 6; q++)
                {
                    double ck = ((lt - tso + 4) * 1.4 - q * 0.33);
                    if (lt < tso - 0.3 || ck < 0) continue;
                    double age = ck % 1.4;
                    Ring(g, hx, wy, 40 + age * 700, Color.FromArgb(170, 230, 255), 4 * (1 - age / 1.4), 0.6 * (1 - age / 1.4));
                }
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_titanic":
            {
                double tp = c.Cue("pop", c.E(0) - 0.4), tc = c.Cue("creak", c.E(1) - 0.4), td = c.Cue("drop", c.Dur - 1.2);
                double d = DKeys(lt, 0, 3560, tp, 3690, tc, 3800, c.Dur, 3880);
                var v = new DView { d = d, pitch = -0.1, sink = 0.5, lamp = 1, bio = 0.2 };
                Dive(g, t, v);
                double ga = Lin(lt, tc - 0.8, tc) * (1 - Lin(lt, td - 0.3, td + 0.3) * 0.6);
                TitanicGhost(g, W * 0.46, H * 0.62 - (lt - tc) * 14, 1150, ga, t);
                if (ga > 0) Txt(g, "TITANIC  ·  3,800 M  (NORTH ATLANTIC)", 28, W * 0.46, H * 0.36, Color.FromArgb(130, 230, 255), ga, 0, Head, FontStyle.Bold, 4, Ink, 6);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                // "a third of the way down": point at the whole-ocean bar
                double pa = Lin(lt, td - 0.2, td + 0.2);
                if (pa > 0)
                {
                    var nc = NoCam(g);
                    double by = 150 + (H - 300) * (d / 10935.0);
                    Arrow(g, W - 300, by, W - 90, by, yel, 6, pa);
                    Txt(g, "ONLY 35% OF THE WAY", 40, W - 320, by, yel, pa, 1, Head, FontStyle.Bold, 6, Ink, 3);
                    g.Restore(nc);
                }
                return true;
            }

            // ================= ABYSS =================
            case "a4_abyss":
            {
                double d = DLin(c, 4000, 4700);
                var v = new DView { d = d, pitch = 0, sink = 0.5, lamp = 1, bio = 0.1 };
                Dive(g, t, v);
                Jelly(g, W * 0.35, H * 0.4 - lt * 6, 50, t, Color.FromArgb(200, 120, 110), 0.5, 0.3);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_floor":
            {
                double ts = c.Cue("shimmer", 1.2);
                double d = DLin(c, 5620, 5680);
                var v = new DView { d = d, pitch = -0.28, sink = 0.15, lamp = 1, lampY = 0.68 };
                Dive(g, t, v);
                double fa = Lin(lt, ts - 0.6, ts + 0.8);
                if (fa > 0)
                {
                    var st = g.Save();
                    double hy = HorizonY(v) - 60 + 260 * (1 - fa);
                    Seafloor(g, t, v, hy, lt * 0.6, 0.6, 5);
                    Color wc = WaterCol(d);
                    double sp = lt * 0.6 * 0.08;
                    // dwellers scrolling toward you along the floor
                    for (int i = 0; i < 6; i++)
                    {
                        double z = ((i * 0.17 + 0.05 + sp) % 1.0), zz = Math.Pow(z, 2.2);
                        double y = hy + (H + 80 - hy) * zz, x = W / 2.0 + (((i * 0.37) % 1.0) - 0.5) * (300 + 3200 * zz);
                        double sc = 0.6 + 3.6 * zz, lit = LitAt(v, x, y);
                        if (i % 2 == 0) TripodFish(g, x, y - 90 * sc, 100 * sc, t + i, lit, wc, fa * C01(z * 4));
                        else SeaPig(g, x, y - 18 * sc, 60 * sc, t + i, lit, wc, fa * C01(z * 4));
                    }
                    g.Restore(st);
                }
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_edge":
            {
                double tdrop = c.Cue("drop", c.E(0) - 0.4);
                double over = EInOut(Lin(lt, tdrop - 0.3, tdrop + 1.6));
                double d = DKeys(lt, 0, 5680, tdrop, 5700, c.Dur, 6250);
                var v = new DView { d = d, pitch = Mix(-0.28, -0.6, over), sink = Mix(0.15, 1.2, over), lamp = 1, lampY = 0.68 };
                Dive(g, t, v);
                // the plain slides toward you, its far edge arrives, then it falls away above as you sink past
                double hy = HorizonY(v) - 60;
                double edgeZ = Mix(0.0, 1.25, EInOut(Lin(lt, 0, tdrop + 0.6)));        // where the cliff edge is (0 far, 1 at camera)
                double ey = hy + (H + 80 - hy) * Math.Pow(Math.Min(1.2, edgeZ), 2.2);
                var st = g.Save();
                g.SetClip(new RectangleF(-200, F(ey), W + 400, H + 400));
                Seafloor(g, t, v, hy, lt * 0.6, 0.6, 5);
                g.ResetClip();
                g.Restore(st);
                // the lip of the trench
                if (ey < H + 20 && ey > -20) { Line(g, -200, ey, W + 200, ey + 6 * Math.Sin(t), Color.FromArgb(200, 192, 175), 3, 0.7 * (1 - over)); Glow(g, W * 0.5, ey, 300, Color.FromArgb(200, 192, 175), 0.12 * (1 - over)); }                TrenchWalls(g, t, v, d * 2.5, Mix(1400, 700, over), over);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }

            // ================= HADAL ZONE =================
            case "a4_hadal":
            {
                double d = DLin(c, 6250, 6800);
                var v = new DView { d = d, pitch = -0.05, sink = 0.9, lamp = 1 };
                Dive(g, t, v);
                TrenchWalls(g, t, v, d * 2.5, 680 - 60 * lt / c.Dur, 1);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_dumbo":
            {
                double d = DLin(c, 6850, 6960);
                var v = new DView { d = d, pitch = 0, sink = 0.4, lamp = 1 };
                Dive(g, t, v);
                TrenchWalls(g, t, v, d * 2.5, 640, 0.9);
                double dx = W * 0.52 + 60 * Math.Sin(t * 0.4), dy = H * 0.5 - lt * 18;
                Dumbo(g, dx, dy, Mix(180, 260, lt / c.Dur), t, LitAt(v, dx, dy), WaterCol(d), EOut(Lin(lt, 0.2, 1.6)));
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                return true;
            }
            case "a4_snail":
            {
                double tdr = c.Cue("drop", c.E(0) + 1);
                double d = DKeys(lt, 0, 8250, c.E(0), 8336, tdr, 8405, c.Dur, 8480);
                var v = new DView { d = d, pitch = 0, sink = 0.5, lamp = 1 };
                Dive(g, t, v);
                TrenchWalls(g, t, v, d * 2.5, 620, 0.9);
                double up = EIn(Lin(lt, tdr - 0.2, tdr + 2.5));
                double fx = Mix(W * 0.62, W * 0.48, lt / c.Dur), fy = Mix(H * 0.5, -H * 0.4, up);
                Snailfish(g, fx, fy, 420, -1, t, LitAt(v, fx, Math.Max(0, fy)), WaterCol(d), EOut(Lin(lt, 0.2, 1.5)));
                Helmet(g, 1);
                DiveHud(g, d, 1, t, 0, 1 + 0.6 * Lin(lt, tdr - 0.3, tdr));
                return true;
            }
            case "a4_crack":
            {
                double th = c.Cue("hit", c.E(0) - 0.4);
                double d = DLin(c, 8950, 9200);
                var v = new DView { d = d, pitch = 0, sink = 0.5, lamp = 1 };
                Dive(g, t, v);
                TrenchWalls(g, t, v, d * 2.5, 620, 0.9);
                Helmet(g, 1);
                DiveHud(g, d, 1, t, lt > th && lt < th + 0.4 ? 1 - (lt - th) / 0.4 : 0);
                // replay panel: Trieste, January 1960
                double pa = Fade(lt, 0.4, c.Dur, 0.5, 0.6);
                if (pa > 0)
                {
                    var nc = NoCam(g);
                    double px = W * 0.5, py = H * 0.5, pw = 760, ph = 460;
                    using (var p = RoundRect(px - pw / 2, py - ph / 2, pw, ph, 24)) using (var br = new SolidBrush(Color.FromArgb(B(215 * pa), 8, 14, 22))) g.FillPath(br, p);
                    using (var p = RoundRect(px - pw / 2, py - ph / 2, pw, ph, 24)) using (var pen = new Pen(Color.FromArgb(B(200 * pa), 140, 200, 240), 2f)) g.DrawPath(pen, p);
                    Disc(g, px - pw / 2 + 34, py - ph / 2 + 34, 8, Color.FromArgb(255, 80, 70), pa * (Math.Sin(t * 6) > 0 ? 1 : 0.35));
                    Txt(g, "REPLAY  ·  23 JANUARY 1960  ·  BATHYSCAPHE TRIESTE", 22, px - pw / 2 + 54, py - ph / 2 + 34, Color.FromArgb(160, 210, 240), pa, -1, Head, FontStyle.Bold, 0, null, 4);
                    double crack = Lin(lt, th, th + 0.15);
                    double shake = lt > th && lt < th + 0.5 ? 10 * Math.Sin(lt * 90) * (1 - (lt - th) / 0.5) : 0;
                    Trieste(g, px + shake, py - 20, 520, pa, crack);
                    Txt(g, "DON WALSH  &  JACQUES PICCARD", 24, px, py + ph / 2 - 40, Color.White, pa, 0, Head, FontStyle.Bold, 0, null, 4);
                    if (crack > 0) Txt(g, "BANG!", 64, px - 230, py - 150, yel, pa * Lin(lt, th, th + 0.1) * (1 - Lin(lt, th + 1.2, th + 1.6)), 0, Head, FontStyle.Bold, 6, Ink, 2);
                    g.Restore(nc);
                }
                return true;
            }
            case "a4_plane":
            {
                double tw = c.Cue("whoosh", c.Dur - 1);
                double d = DLin(c, 10380, 10520);
                var v = new DView { d = d, pitch = 0, sink = 0.5, lamp = 1 };
                Dive(g, t, v);
                TrenchWalls(g, t, v, d * 2.5, 600, 0.9);
                Helmet(g, 1);
                DiveHud(g, d, 1, t);
                // mirror diagram: an airliner 10.5 km up, you 10.5 km down
                double pa = Fade(lt, 0.3, c.Dur + 0.3, 0.5, 0.4);
                if (pa > 0)
                {
                    var nc = NoCam(g);
                    double cx = W * 0.5, cy = H * 0.46, half = 300;
                    using (var p = RoundRect(cx - 360, cy - half - 50, 720, 2 * half + 100, 24)) using (var br = new SolidBrush(Color.FromArgb(B(200 * pa), 8, 14, 22))) g.FillPath(br, p);
                    using (var br = new LinearGradientBrush(new RectangleF(F(cx - 340), F(cy - half - 30), 680, F(half + 30)), Color.FromArgb(B(255 * pa), 30, 70, 130), Color.FromArgb(B(255 * pa), 120, 180, 230), 90f)) g.FillRectangle(br, F(cx - 340), F(cy - half - 30), 680, F(half + 30));
                    using (var br = new LinearGradientBrush(new RectangleF(F(cx - 340), F(cy), 680, F(half + 30)), Color.FromArgb(B(255 * pa), 20, 90, 150), Color.FromArgb(B(255 * pa), 0, 4, 12), 90f)) g.FillRectangle(br, F(cx - 340), F(cy), 680, F(half + 30));
                    Line(g, cx - 340, cy, cx + 340, cy, Color.White, 3, pa);
                    Txt(g, "SEA LEVEL", 20, cx + 330, cy - 16, Color.White, pa, 1, Head, FontStyle.Bold, 0, null, 4);
                    double k = EOut(Lin(lt, 0.6, 1.6));
                    Airliner(g, cx - 120 + 40 * Math.Sin(t * 0.5), cy - half * k, 150, Color.White, pa);
                    Line(g, cx - 120, cy, cx - 120, cy - half * k + 20, Color.White, 2, pa * 0.6, DashStyle.Dash);
                    Txt(g, "AIRLINERS  ~10.5 KM UP", 22, cx - 30, cy - half * k, Color.White, pa * k, -1, Head, FontStyle.Bold, 3, Ink, 3);
                    Disc(g, cx + 120, cy + half * k, 12, yel, pa); Glow(g, cx + 120, cy + half * k, 40, yel, pa * 0.5);
                    Line(g, cx + 120, cy, cx + 120, cy + half * k - 14, yel, 2, pa * 0.8, DashStyle.Dash);
                    Txt(g, "YOU  10.5 KM DOWN", 22, cx + 145, cy + half * k, yel, pa * k, -1, Head, FontStyle.Bold, 3, Ink, 3);
                    g.Restore(nc);
                }
                return true;
            }
            case "a4_land":
            {
                double tb = c.Cue("boom", c.Dur - 1.5);
                double d = DKeys(lt, 0, 10560, tb, 10935, c.Dur, 10935);
                var v = new DView { d = d, pitch = Mix(-0.55, -0.32, Lin(lt, tb, tb + 1)), sink = lt < tb ? 0.8 : 0.02, lamp = 1, lampY = 0.62 };
                Dive(g, t, v);
                double k = EIn(Lin(lt, 0, tb));
                double hy = Mix(H * 1.3, HorizonY(v) - 40, k);
                Seafloor(g, t, v, hy, 0, 0.75, 11);
                // touchdown: a soft cloud of pale sediment
                double e = lt - tb;
                if (e > 0)
                {
                    var r = new Random(8);
                    for (int i = 0; i < 40; i++)
                    {
                        double an = Math.PI * (1 + r.NextDouble()), sp = 200 + 500 * r.NextDouble();
                        double x = W / 2.0 + Math.Cos(an) * sp * EOut(C01(e / 2.5)) * 1.6, y = H * 0.95 + Math.Sin(an) * sp * 0.4 * EOut(C01(e / 2.5));
                        Glow(g, x, y, 60 + 140 * C01(e / 2), Color.FromArgb(200, 192, 175), 0.35 * Math.Exp(-e * 0.6));
                    }
                }
                Helmet(g, 1);
                DiveHud(g, d, 1, t, e > 0 && e < 0.5 ? 1 - e / 0.5 : 0);
                return true;
            }

            // ================= THE BOTTOM =================
            case "a4_floorlife":
            case "a4_amphipods":
            case "a4_bag":
            case "a4_people":
            case "a4_end":
            {
                var v = new DView { d = 10935, pitch = -0.3 + 0.04 * Math.Sin(t * 0.2), sink = 0.03, lamp = 1, lampY = 0.64, yaw = 0.2 * Math.Sin(t * 0.1) };
                if (s == "a4_people" || s == "a4_end") v.pitch = Mix(-0.3, 0.45, EInOut(Lin(lt, 0, 3)));
                Dive(g, t, v);
                Color wc = WaterCol(v.d);
                double hy = HorizonY(v) - 40;
                if (hy < H + 50)
                {
                    double scroll = s == "a4_floorlife" ? lt * 0.12 : s == "a4_bag" ? 0.4 + lt * 0.18 : lt * 0.05;
                    Seafloor(g, t, v, hy, scroll, 0.75, 11);
                }
                if (s == "a4_floorlife")
                {
                    double k = EOut(Lin(lt, 0, c.Dur));
                    Xeno(g, Mix(W * 0.4, W * 0.36, k), Mix(H * 0.8, H * 0.86, k), Mix(90, 150, k), LitAt(v, W * 0.4, H * 0.8), wc, 1, 4);
                    Xeno(g, W * 0.68, H * 0.74, 60, LitAt(v, W * 0.68, H * 0.74), wc, 1, 5);
                    Xeno(g, W * 0.15, H * 0.92, 110, LitAt(v, W * 0.15, H * 0.92), wc, 0.9, 6);
                    double fa = Fade(lt, c.E(0) - 2.2, c.Dur + 0.4, 0.4, 0.4);
                    if (fa > 0)
                    {
                        var nc = NoCam(g);
                        // a fist outline for scale
                        double fx = Mix(W * 0.4, W * 0.36, k) + 190, fy = H * 0.73;
                        using (var pen = new Pen(Color.FromArgb(B(230 * fa), 255, 215, 40), 4f) { DashStyle = DashStyle.Dash }) { using (var p = RoundRect(fx - 55, fy - 45, 110, 90, 34)) g.DrawPath(pen, p); }
                        Txt(g, "YOUR FIST", 24, fx, fy + 70, yel, fa, 0, Head, FontStyle.Bold, 4, Ink, 4);
                        Txt(g, "XENOPHYOPHORES: ONE CELL EACH", 42, W * 0.4, H * 0.5, Color.White, fa, 0, Head, FontStyle.Bold, 5, Ink, 4);
                        g.Restore(nc);
                    }
                }
                if (s == "a4_amphipods") AmphiSwarm(g, t, v, 46, 1, 9);
                if (s == "a4_bag")
                {
                    double k = EInOut(Lin(lt, 0.3, c.Dur));
                    double bx = W * 0.52, by = Mix(H * 0.7, H * 0.78, k);
                    PlasticBag(g, bx, by, Mix(150, 260, k), t, LitAt(v, bx, by) * Lin(lt, 0.3, 1.5), wc, 1);
                    AmphiSwarm(g, t, v, 8, 0.6, 3);
                }
                if (s == "a4_people")
                {
                    double pa = Lin(lt, 0.8, 1.4);
                    var nc = NoCam(g);
                    PeopleCompare(g, W / 2.0, H * 0.34, pa, lt);
                    g.Restore(nc);
                }
                if (s == "a4_end")
                {
                    Bubbles(g, t, 0.5, W * 0.5, H + 60, W * 0.5, 9);
                    double ea = Lin(lt, c.E(0) - 0.2, c.E(0) + 0.5);
                    var nc = NoCam(g);
                    using (var br = new SolidBrush(Color.FromArgb(B(140 * ea), 0, 0, 0))) g.FillRectangle(br, 0, 0, W, H);
                    Txt(g, "WHAT SHOULD WE FALL INTO NEXT?", 60, W / 2.0, H * 0.16, Color.White, ea, 0, Head, FontStyle.Bold, 6, Ink, 4);
                    Txt(g, "TELL ME IN THE COMMENTS", 30, W / 2.0, H * 0.24, yel, ea, 0, Head, FontStyle.Bold, 4, Ink, 8);
                    g.Restore(nc);
                }
                Helmet(g, 1);
                DiveHud(g, 10935, s == "a4_end" ? 1 - Lin(lt, c.E(0) - 0.2, c.E(0) + 0.5) : s == "a4_people" ? 1 - Lin(lt, 0.5, 1.0) : 1, t);
                return true;
            }
            // ================= vertical Short: the whole sink in 30 seconds =================
            case "s4_dive":
            {
                double th = c.Cue("hit", c.E(1)), tdr = c.Cue("drop", c.E(2)), tcr = c.Cue("creak", c.E(3)), tsh = c.Cue("shimmer", c.E(4)), tb = c.Cue("boom", c.Dur - 1.5);
                double tBottom = c.L(5) + (c.E(5) - c.L(5)) * 0.52;
                double d = DKeys(lt, 0, 0, 0.9, 6, c.L(1), 22, th, 40, c.L(2), 400, tdr, 1000, c.L(3), 2600, tcr, 3800, c.L(4), 7200, tsh, 8336, c.L(5), 9400, tBottom, 10935, c.Dur, 10935);
                bool atBottom = lt >= tBottom - 0.6;
                var v = new DView { d = d, pitch = atBottom ? Mix(0.1, -0.3, EInOut(Lin(lt, tBottom - 0.6, tBottom + 0.4))) : 0.1, sink = atBottom ? 0.1 : 1.6 + 2.5 * Math.Sin(Math.PI * C01(lt / c.Dur)), lamp = C01((d - 700) / 300), bio = d > 1000 && d < 6000 ? 0.7 : 0, lampY = 0.55, lampR = 520 };
                Dive(g, t, v);
                Color wc = WaterCol(d);
                // dropping in from the surface
                double wy = Mix(H * 0.42, -500, EIn(Lin(lt, 0.1, 1.0)));
                if (wy > -480) AboveWater(g, t, wy, 0);
                // 40 m: a scuba diver hangs above you, stopping
                double sa = Lin(lt, c.L(1) - 0.3, c.L(1) + 0.3) * (1 - Lin(lt, c.L(2) - 0.6, c.L(2)));
                if (sa > 0)
                {
                    double sy = Mix(H * 0.5, H * 0.18, C01((lt - c.L(1)) / (c.L(2) - c.L(1))));
                    Person(g, W * 0.36, sy + 140, 160, Color.FromArgb(4, 24, 48), sa);
                    Bubbles(g, t, sa * 0.7, W * 0.36, sy - 20, 40, 11);
                }
                // 3,800 m: the Titanic
                double ta = Lin(lt, c.L(3) + 0.3, c.L(3) + 0.9) * (1 - Lin(lt, c.L(4) - 0.4, c.L(4)));
                TitanicGhost(g, W * 0.45, H * 0.44 - (lt - c.L(3)) * 26, 760, ta, t);
                // 8,336 m: the deepest fish
                double fa = Lin(lt, c.L(4) + 0.4, c.L(4) + 1.2) * (1 - Lin(lt, c.L(5) - 0.3, c.L(5) + 0.2));
                Snailfish(g, W * 0.45, H * 0.44 - (lt - c.L(4)) * 22, 420, -1, t, LitAt(v, W * 0.45, H * 0.44), wc, fa);
                // the bottom, and what is waiting on it
                if (atBottom)
                {
                    double k = EOut(Lin(lt, tBottom - 0.6, tBottom + 0.4));
                    double hy = Mix(H * 1.2, HorizonY(v) - 40, k);
                    Seafloor(g, t, v, hy, 0, 0.75, 11);
                    double ba = Lin(lt, tb - 1.4, tb - 0.4);
                    PlasticBag(g, W * 0.48, H * 0.66, 230, t, LitAt(v, W * 0.48, H * 0.66) * ba, wc, ba);
                }
                Helmet(g, 1);
                DiveHud(g, d, 1, t, 0, 1, true);
                // big depth counter
                {
                    var nc = NoCam(g);
                    Txt(g, Math.Round(d).ToString("N0", Inv) + " M", 120, W * 0.44, H * 0.62, Color.White, 1, 0, Head, FontStyle.Bold, 9, Ink, 2);
                    g.Restore(nc);
                }
                // hooks
                double[] hs = { 0, c.L(1), c.L(2), c.L(3), c.L(4), c.L(5), tb };
                string[] h1 = { "HOW DEEP IS", "40 M", "1,000 M", "3,800 M", "8,336 M", "10,935 M", "AND WAITING THERE:" };
                string[] h2 = { "THE OCEAN?", "SCUBA DIVERS STOP", "NO MORE SUNLIGHT", "THE TITANIC", "DEEPEST FISH EVER", "THE BOTTOM", "A PLASTIC BAG" };
                for (int i = 0; i < 7; i++)
                {
                    double a0 = hs[i] - 0.25, a1 = i < 6 ? hs[i + 1] - 0.25 : 1e9;
                    if (lt < a0 - 0.01 || lt > a1) continue;
                    TopHook(g, h1[i], h2[i], Math.Max(0, a0), lt, 1 - Lin(lt, a1 - 0.15, a1), i == 6 ? Color.FromArgb(255, 110, 90) : yel);
                }
                if (lt < 0.25) WhiteFlash(g, 0.9 * (1 - lt / 0.25), Color.FromArgb(225, 240, 255));
                WhiteFlash(g, 0.9 * Lin(lt, c.Dur - 0.35, c.Dur), Color.FromArgb(225, 240, 255));
                return true;
            }
            case "s4_dark_dive": ShortDark(g, c); return true;
            case "s4_bag": ShortBag(g, c); return true;
            case "a4_everest":
            {
                EverestCut(g, t, lt, c);
                return true;
            }
        }
        return false;
    }

    // amphipods swirling in the lamp light
    static void AmphiSwarm(Graphics g, double t, DView v, int n, double a, int seed)
    {
        var r = new Random(seed);
        Color wc = WaterCol(v.d);
        for (int i = 0; i < n; i++)
        {
            double ph = r.NextDouble() * 6.28, rad = 120 + 520 * r.NextDouble(), sp = 0.25 + 0.6 * r.NextDouble(), sz = 26 + 46 * r.NextDouble();
            double ang = t * sp + ph;
            double x = W * 0.5 + Math.Cos(ang) * rad * 1.5 + (1 - a) * (r.NextDouble() < 0.5 ? -1 : 1) * 1300;
            double y = H * 0.6 + Math.Sin(ang * 1.3) * rad * 0.45;
            double rot = Math.Atan2(Math.Cos(ang * 1.3) * 1.3 * 0.45, -Math.Sin(ang) * 1.5) * 180 / Math.PI;
            Amphipod(g, x, y, sz, rot, t + i, LitAt(v, x, y), wc, C01(a * 1.5));
        }
    }

    // split-level view at the waterline: sky + distant sea above, underwater below
    static void AboveWater(Graphics g, double t, double wy, double roll)
    {
        var st = g.Save();
        g.TranslateTransform(W / 2f, H / 2f); g.RotateTransform(F(roll)); g.TranslateTransform(-W / 2f, -H / 2f);
        var wl = new List<PointF>();
        for (double x = -300; x <= W + 300; x += 20) wl.Add(new PointF(F(x), F(wy + 14 * Math.Sin(x * 0.006 + t * 1.6) + 7 * Math.Sin(x * 0.019 - t * 2.3))));
        var poly = new List<PointF>(wl); poly.Add(new PointF(W + 300, -600)); poly.Add(new PointF(-300, -600));
        using (var clip = new GraphicsPath()) { clip.AddPolygon(poly.ToArray()); g.SetClip(clip); }
        double hz = wy - 150;
        // sky
        using (var br = new LinearGradientBrush(new RectangleF(-300, F(hz - 900), W + 600, 900), Color.FromArgb(40, 110, 200), Color.FromArgb(190, 225, 245), 90f)) g.FillRectangle(br, -300, F(hz - 900), W + 600, 901);
        Glow(g, W * 0.74, hz - 330, 260, Color.FromArgb(255, 245, 210), 0.9); Disc(g, W * 0.74, hz - 330, 48, Color.FromArgb(255, 252, 235), 1);
        var r = new Random(3);
        for (int i = 0; i < 7; i++) Sprite(g, GlowBmp(), (r.NextDouble() * W + t * 8) % (W + 400) - 200, hz - 120 - r.NextDouble() * 400, 380 + 300 * r.NextDouble(), 70 + 40 * r.NextDouble(), 0, Color.White, 0.55);
        // distant sea surface with glints
        using (var br = new LinearGradientBrush(new RectangleF(-300, F(hz), W + 600, F(wy - hz + 40)), Color.FromArgb(40, 95, 140), Color.FromArgb(16, 70, 115), 90f)) g.FillRectangle(br, -300, F(hz), W + 600, F(wy - hz + 40));
        for (int i = 0; i < 60; i++) { double x = r.NextDouble() * W, y = hz + Math.Pow(r.NextDouble(), 1.5) * (wy - hz); double p = Math.Pow(Math.Max(0, Math.Sin(t * 2 + i)), 8); Line(g, x - 14, y, x + 14, y, Color.White, 2, p * 0.8); }
        // support boat on the left
        double bx = W * 0.18, by = hz + 22 + 4 * Math.Sin(t * 1.2);
        using (var br = new SolidBrush(Color.FromArgb(240, 240, 235))) g.FillPolygon(br, new[] { new PointF(F(bx - 220), F(by - 20)), new PointF(F(bx + 200), F(by - 20)), new PointF(F(bx + 160), F(by + 22)), new PointF(F(bx - 190), F(by + 22)) });
        using (var br = new SolidBrush(Color.FromArgb(200, 60, 50))) g.FillRectangle(br, F(bx - 190), F(by + 6), 350, 10);
        using (var br = new SolidBrush(Color.FromArgb(225, 228, 230))) g.FillRectangle(br, F(bx - 90), F(by - 70), 130, 50);
        g.ResetClip();
        // meniscus line
        using (var pen = new Pen(Color.FromArgb(200, 230, 245, 255), 4f)) g.DrawLines(pen, wl.ToArray());
        g.Restore(st);
    }
    // the support boat's hull seen from below, shrinking above you
    static void BoatFromBelow(Graphics g, double t, DView v)
    {
        double sy = HorizonY(v) - H * 1.05;
        double sc = 6.0 / (v.d + 2);
        double bx = W * 0.38 + 20 * Math.Sin(t * 0.4), by = sy + 30;
        using (var br = new SolidBrush(Color.FromArgb(B(200 * C01(sc)), 4, 18, 30))) g.FillEllipse(br, F(bx - 520 * sc), F(by - 70 * sc), F(1040 * sc), F(140 * sc));
        Line(g, bx + 200 * sc, by, W * 0.5, H * 0.95, Color.FromArgb(20, 40, 50), 3, 0.6 * C01(sc));
    }

    // "only a few dozen people" vs "hundreds in space"
    static void PeopleCompare(Graphics g, double cx, double cy, double a, double lt)
    {
        if (a <= 0.01) return;
        using (var p = RoundRect(cx - 640, cy - 190, 1280, 380, 26)) using (var br = new SolidBrush(Color.FromArgb(B(200 * a), 6, 10, 18))) g.FillPath(br, p);
        Txt(g, "DEEPEST POINT IN THE OCEAN", 26, cx - 330, cy - 150, Color.FromArgb(255, 215, 40), a, 0, Head, FontStyle.Bold, 0, null, 4);
        Txt(g, "SPACE", 26, cx + 330, cy - 150, Color.FromArgb(150, 210, 255), a, 0, Head, FontStyle.Bold, 0, null, 6);
        int nA = (int)(30 * EOut(Lin(lt, 0.9, 2.0))), nB = (int)(700 * EOut(Lin(lt, 1.6, 3.2)));
        for (int i = 0; i < nA; i++) { double x = cx - 330 + (i % 10 - 4.5) * 34, y = cy - 70 + (i / 10) * 60; Person(g, x, y + 22, 44, Color.FromArgb(255, 215, 40), a); }
        for (int i = 0; i < nB; i++) { double x = cx + 330 + (i % 35 - 17) * 14, y = cy - 95 + (i / 35) * 13; Disc(g, x, y, 4.5, Color.FromArgb(150, 210, 255), a); }
        Txt(g, "~30 PEOPLE", 40, cx - 330, cy + 150, Color.White, a * Lin(lt, 1.6, 2.0), 0, Head, FontStyle.Bold, 4, Ink, 3);
        Txt(g, "700+ PEOPLE", 40, cx + 330, cy + 150, Color.White, a * Lin(lt, 3.0, 3.4), 0, Head, FontStyle.Bold, 4, Ink, 3);
    }

    // cutaway: Everest dropped into the Challenger Deep
    static void EverestCut(Graphics g, double t, double lt, Ctx c)
    {
        double ts = c.Cue("slam", c.Dur - 1.5);
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(6, 14, 26), Color.FromArgb(2, 4, 10), 90f)) g.FillRectangle(br, 0, 0, W, H);
        double y0 = 150, y1 = 1000, pxm = (y1 - y0) / 10935.0;   // px per metre
        Func<double, double> Y = m => y0 + m * pxm;
        // sky strip
        using (var br = new LinearGradientBrush(new RectangleF(0, 0, W, F(y0)), Color.FromArgb(40, 90, 160), Color.FromArgb(150, 200, 235), 90f)) g.FillRectangle(br, 0, 0, W, F(y0));
        // ocean water column with depth shading
        for (int z = 0; z < 40; z++)
        {
            double m0 = z / 40.0 * 10935, m1 = (z + 1) / 40.0 * 10935;
            using (var br = new SolidBrush(WaterCol(m0 * 0.6))) g.FillRectangle(br, 0, F(Y(m0)), W, F(Y(m1) - Y(m0) + 1));
        }
        // trench profile (seafloor around 6 km, plunging to 10.9 km)
        var floor = new List<PointF>();
        for (double x = 0; x <= W; x += 10)
        {
            double u = (x - W * 0.5) / (W * 0.5);
            double dep = 5800 + 5135 * Math.Exp(-Math.Pow(u / 0.42, 4)) + 150 * Math.Sin(x * 0.013);
            floor.Add(new PointF(F(x), F(Y(Math.Min(10935, dep)))));
        }
        floor.Add(new PointF(W, H)); floor.Add(new PointF(0, H));
        using (var br = new SolidBrush(Color.FromArgb(48, 42, 38))) g.FillPolygon(br, floor.ToArray());
        Line(g, 0, y0, W, y0, Color.White, 3, 0.9);
        Txt(g, "SEA LEVEL", 22, 40, y0 - 18, Color.White, 1, -1, Head, FontStyle.Bold, 0, null, 4);
        // Everest rising out of the trench floor
        double ek = EOut(Lin(lt, 0.4, 2.2));
        double bse = Y(10935), peak = Y(10935 - 8849 * ek), ex = W * 0.5;
        using (var p = new GraphicsPath())
        {
            p.AddPolygon(new[] { new PointF(F(ex - 330), F(bse)), new PointF(F(ex - 120), F(Mix(bse, peak, 0.62))), new PointF(F(ex - 25), F(peak)), new PointF(F(ex + 25), F(Mix(bse, peak, 0.93))), new PointF(F(ex + 140), F(Mix(bse, peak, 0.55))), new PointF(F(ex + 350), F(bse)) });
            using (var br = new LinearGradientBrush(new RectangleF(F(ex - 360), F(peak), 720, F(bse - peak + 1)), Color.FromArgb(B(200 * ek), 235, 240, 250), Color.FromArgb(B(90 * ek), 120, 140, 160), 90f))
            { br.InterpolationColors = new ColorBlend(3) { Colors = new[] { Color.FromArgb(B(220 * ek), 240, 245, 250), Color.FromArgb(B(120 * ek), 150, 165, 180), Color.FromArgb(B(70 * ek), 110, 125, 140) }, Positions = new[] { 0f, 0.22f, 1f } }; g.FillPath(br, p); }
            using (var pen = new Pen(Color.FromArgb(B(220 * ek), 220, 235, 250), 3f)) g.DrawPath(pen, p);
        }        Txt(g, "MOUNT EVEREST  8,849 M", 32, ex + 200, Mix(bse, peak, 0.45), Color.White, ek, -1, Head, FontStyle.Bold, 5, Ink, 3);
        // the 2 km of water above the peak
        double ba = Lin(lt, ts - 0.4, ts);
        if (ba > 0)
        {
            Line(g, ex - 40, peak - 6, ex - 40, y0 + 6, Color.FromArgb(255, 215, 40), 5, ba);
            Line(g, ex - 70, y0 + 6, ex - 10, y0 + 6, Color.FromArgb(255, 215, 40), 5, ba); Line(g, ex - 70, peak - 6, ex - 10, peak - 6, Color.FromArgb(255, 215, 40), 5, ba);
            Txt(g, "2,086 M OF WATER STILL ABOVE", 34, ex - 90, (peak + y0) / 2, Color.FromArgb(255, 215, 40), ba, 1, Head, FontStyle.Bold, 5, Ink, 3);
        }
        // you, at the bottom
        Disc(g, ex - 200, Y(10935) - 10, 10, Color.FromArgb(255, 215, 40), 1); Glow(g, ex - 200, Y(10935) - 10, 40, Color.FromArgb(255, 215, 40), 0.6);
        Txt(g, "YOU  10,935 M", 24, ex - 220, Y(10935) - 40, Color.FromArgb(255, 215, 40), 1, 1, Head, FontStyle.Bold, 4, Ink, 4);
        // depth labels
        foreach (var m in new double[] { 2000, 4000, 6000, 8000, 10000 }) { Line(g, W - 70, Y(m), W - 40, Y(m), Color.FromArgb(160, 180, 200), 2, 0.8); Txt(g, (m / 1000) + " KM", 18, W - 80, Y(m), Color.FromArgb(160, 180, 200), 0.9, 1, Head, FontStyle.Bold, 0, null, 2); }
    }
}
