using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Ocean Short v3 (house style): one object falls, a new shot every few seconds, every creature's face reacts,
// and what the object is stays hidden until the last line.
public static partial class Ab
{
    // the thing, before we know what it is: pale, soft, tumbling
    static void BagShape(Graphics g, double x, double y, double s, double rot, double t, double a)
    {
        if (a <= 0.01) return;
        SoftEllipse(g, x, y, 260 * s, 200 * s, Color.FromArgb(215, 235, 240), 0.28 * a);
        Blurred(g, 5, a, g2 =>
        {
            var st = g2.Save(); g2.TranslateTransform(F(x), F(y)); g2.RotateTransform(F(rot)); g2.ScaleTransform(F(s), F(s)); g2.TranslateTransform(F(-x), F(-y));
            Unknown(g2, x, y, t * 2.2);
            g2.Restore(st);
        });
    }

    // your boat seen from underneath, against the bright surface
    static void Hull(Graphics g, double x, double y, double s, double t)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y + 10 * Math.Sin(t * 1.4))); g.ScaleTransform(F(s), F(s)); g.RotateTransform(F(2 * Math.Sin(t)));
        SoftEllipse(g, 0, -40, 760, 260, Color.FromArgb(215, 245, 255), 0.8);
        using (var br = new SolidBrush(Color.FromArgb(14, 34, 50))) g.FillClosedCurve(br, new[] { P(-440, -40), P(-200, -85), P(220, -80), P(520, -45), P(300, 45), P(0, 75), P(-300, 50) }, FillMode.Winding, 0.4f);
        Seg(g, -380, -10, 450, -20, Color.FromArgb(60, 100, 120), 8, 0.9);
        Seg(g, -420, -30, -470, 60, Color.FromArgb(14, 34, 50), 22, 1);
        g.Restore(st);
    }

    // an acting eye placed in a creature's own 1000-unit space (same pose as the creature)
    static void EyeOn(Graphics g, double x, double y, double len, int dir, double rot, double ex, double ey, double r, string face, double t, double lookX, double lookY, Color skin)
    {
        var st = Pose(g, x, y, len / 1000.0, rot, dir);
        ActEye(g, face, ex, ey, r, t, lookX * dir, lookY, skin, Color.FromArgb(10, 8, 12), 1, -1);
        g.Restore(st);
    }

    static void BagWater(Graphics g, double t, double d, double sink, double lamp)
    {
        Dive(g, t, new DView { d = d, sink = sink, lamp = lamp, lampY = 0.46, lampR = 620 });
    }

    static void ShortBag(Graphics g, Ctx c)
    {
        double t = c.t, lt = c.lt, u, p;
        double L1 = c.L(1), L2 = c.L(2), L3 = c.L(3), L4 = c.L(4), L5 = c.L(5), L6 = c.L(6), L7 = c.L(7), L8 = c.L(8);
        double[] cut = { 0, 1.5, L1 - 0.2, L2 - 0.2, L2 + 1.5, L3 - 0.2, L3 + 1.9, L3 + 3.3, L4 - 0.2, L4 + 1.7,
                         L5 - 0.2, L5 + 2.0, L6 - 0.2, L7 - 0.2, L7 + 2.2, L8 - 0.2 };
        int k = ShotAt(lt, c.Dur, cut, out u, out p);
        double cx = W / 2.0, cy = H / 2.0;
        double depth = 2;
        Color yel = Color.FromArgb(255, 215, 40), red = Color.FromArgb(255, 62, 48);
        var st = g.Save();
        ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09, 0.5, 0.46);
        switch (k)
        {
            case 0:   // it slips off the boat
            {
                BagWater(g, t, 3, 0.05, 0);
                Hull(g, cx, H * 0.17, 1.0, t);
                double fall = EIn(Lin(u, 0, 1.5));
                BagShape(g, cx + 90 * Math.Sin(u * 3), Mix(H * 0.2, H * 0.62, fall), Mix(0.55, 1.25, fall), u * 60, t, 1);
                depth = Mix(0, 4, p);
                break;
            }
            case 1:   // right past the lens
                BagWater(g, t, 6, 0.4, 0);
                BagShape(g, Mix(cx - 120, cx + 140, p), Mix(H * 0.34, H * 0.6, p), 2.7, -30 + u * 45, t, 1);
                depth = Mix(4, 12, p);
                break;
            case 2:   // nobody watched
                BagWater(g, t, 25, 1.4, 0);
                SoftEllipse(g, cx, -60, 760, 700, Color.FromArgb(150, 220, 245), 0.7 * (1 - 0.5 * p));
                Hull(g, cx + 40, Mix(H * 0.2, H * 0.06, p), Mix(0.7, 0.3, p), t);
                BagShape(g, cx + 60 * Math.Sin(u * 2), Mix(H * 0.46, H * 0.7, p), Mix(1.1, 0.6, p), u * 40, t, 1);
                depth = Mix(12, 90, p);
                break;
            case 3:   // a fish comes to say hello
                BagWater(g, t, 40, 0.15, 0);
                BagShape(g, W * 0.76, H * 0.46 + 30 * Math.Sin(t * 2), 1.15, 20 * Math.Sin(t), t, 1);
                FishSchool(g, t, W * 0.3, H * 0.74, 260, 18, 56, 1, Color.FromArgb(26, 72, 104), 0.8, 4);
                Snapper(g, Mix(-W * 0.35, W * 0.3, EOut(p)), H * 0.47, 700, 1, t * 1.5, 1, 0, "happy", 0.8, 0);
                depth = Mix(90, 130, p);
                break;
            case 4:   // too close
                BagWater(g, t, 60, 0.1, 0);
                SnapperAt(g, W * 0.46, cy, 340, -54, 4200, 1, t * 0.3, u < 0.75 ? "curious" : "alarm", 0.9, 0.1);
                BagShape(g, Mix(W * 1.1, W * 0.78, EOut(Lin(u, 0, 1.0))), H * 0.44, 1.5, u * 30, t, 1);
                depth = Mix(130, 180, p);
                break;
            case 5:   // the light is gone
                BagWater(g, t, 1000, 1.0, 0);
                BagShape(g, cx + 70 * Math.Sin(u * 1.6), Mix(H * 0.28, H * 0.52, p), 1.3, u * 35, t, 0.75);
                if (u > 0.8) { double a = Lin(u, 0.8, 1.2); Glow(g, W * 0.16, H * 0.6, 190, Color.FromArgb(140, 220, 255), a * 0.8); Glow(g, W * 0.16, H * 0.6, 50, Color.White, a); }
                depth = Mix(700, 1000, p);
                break;
            case 6:   // something thinks it is food
            {
                BagWater(g, t, 1100, 0.2, 0);
                double lunge = EIn(Lin(u, 0.6, 1.2));
                double ax = Mix(W * 0.08, W * 0.36, lunge), ay = H * 0.56;
                Angler(g, ax, ay, 920, 1, t, lunge, 0.85, WaterCol(1100), 1);
                EyeOn(g, ax, ay, 920, 1, 3 * Math.Sin(t * 0.8), 150, -170, 62, lunge > 0.2 ? "alarm" : "angry", t, 1, 0.2, Color.FromArgb(58, 48, 46));
                BagShape(g, Mix(W * 0.9, W * 0.72, lunge), H * 0.55, 1.0, u * 30, t, 1);
                depth = Mix(1000, 1100, p);
                break;
            }
            case 7:   // not food
            {
                BagWater(g, t, 1150, 0.2, 0);
                double ax = Mix(W * 0.5, W * 0.18, EOut(p)), ay = H * 0.56;
                Angler(g, ax, ay, 1050, 1, t, 0.25 + 0.2 * Math.Abs(Math.Sin(t * 11)) * (1 - p), 0.85, WaterCol(1150), 1);
                EyeOn(g, ax, ay, 1050, 1, 3 * Math.Sin(t * 0.8), 150, -170, 70, u < 0.6 ? "pain" : "suspicious", t, 1, 0.4, Color.FromArgb(58, 48, 46));
                BagShape(g, W * 0.76, Mix(H * 0.55, H * 0.76, p), 1.0, 40 + u * 50, t, 1);
                depth = Mix(1100, 1200, p);
                break;
            }
            case 8:   // a giant turns to look
            {
                BagWater(g, t, 1900, 0.4, 1);
                double x = Mix(-W * 1.5, -W * 0.45, EOut(p)), y = H * 0.5;
                SpermWhale(g, x, y, 2300, 1, t, 0.8, WaterCol(1900), 1);
                EyeOn(g, x, y, 2300, 1, 1.5 * Math.Sin(t * 0.25), 330, 10, 28, "curious", t, 1, 0, Color.FromArgb(78, 74, 72));
                BagShape(g, W * 0.78, H * 0.46 + 30 * Math.Sin(t * 2), 0.8, u * 25, t, 1);
                depth = Mix(1800, 2000, p);
                break;
            }
            case 9:   // one eye, as big as the screen
            {
                BagWater(g, t, 2000, 0.1, 0);
                double len = 9000, x = cx - 0.33 * len, y = cy - 0.01 * len;
                SpermWhale(g, x, y, len, 1, t * 0.4, 0.75, WaterCol(2000), 1);
                EyeOn(g, x, y, len, 1, 1.5 * Math.Sin(t * 0.1), 330, 10, 42, u < 0.8 ? "curious" : "suspicious", t, Mix(0.9, -0.6, p), 0.2, Color.FromArgb(86, 82, 80));
                BagShape(g, Mix(W * 0.9, W * 0.2, p), H * 0.7, 0.55, u * 40, t, 0.85);
                depth = Mix(2000, 2100, p);
                break;
            }
            case 10:   // the deepest fish on Earth
            {
                BagWater(g, t, 8300, 0.2, 1);
                TrenchWalls(g, t, new DView { d = 8300, lamp = 1 }, 8300 * 2.5, 520, 1);
                double x = Mix(-W * 0.2, W * 0.34, EOut(p)), y = H * 0.54;
                Snailfish(g, x, y, 640, 1, t, 0.95, WaterCol(8300), 1);
                EyeOn(g, x, y, 640, 1, 3 * Math.Sin(t * 0.6), 300, -50, 36, "happy", t, 1, -0.2, Color.FromArgb(246, 212, 218));
                BagShape(g, W * 0.7, Mix(H * 0.24, H * 0.46, p), 1.0, u * 28, t, 1);
                depth = Mix(8200, 8336, p);
                break;
            }
            case 11:   // and it backs away
            {
                BagWater(g, t, 8336, 0.1, 1);
                double back = EOut(Lin(u, 0.35, 1.4));
                double len = Mix(2100, 1500, back), x = Mix(W * 0.62, W * 0.34, back) - 0.3 * len, y = H * 0.5;
                Snailfish(g, x, y, len, 1, t * (1 + 2 * back), 0.95, WaterCol(8336), 1);
                EyeOn(g, x, y, len, 1, 3 * Math.Sin(t * (1 + 2 * back) * 0.6), 300, -50, 34, u < 0.35 ? "curious" : "panic", t, 1, -0.1, Color.FromArgb(246, 212, 218));
                BagShape(g, W * 0.86, H * 0.58, 1.4, 20 + u * 20, t, 1);
                depth = 8336;
                break;
            }
            case 12:   // past where any fish has been seen
                BagWater(g, t, 9800, 1.6, 1);
                TrenchWalls(g, t, new DView { d = 9800, lamp = 1 }, (8400 + 2000 * p) * 2.5, Mix(520, 300, p), 1);
                BagShape(g, cx + 80 * Math.Sin(u * 2.4), Mix(H * 0.24, H * 0.62, p), Mix(1.5, 0.7, p), u * 45, t, 1);
                depth = Mix(8400, 10400, p);
                break;
            case 13:   // the floor comes up
            {
                var v = new DView { d = 10900, lamp = 1, pitch = -0.4, lampY = 0.6, lampR = 560 };
                Dive(g, t, v);
                Seafloor(g, t, v, HorizonY(v) - 40, 0.05, 0.75, 11);
                BagShape(g, cx + 50 * Math.Sin(u * 2) * (1 - p), Mix(H * 0.16, H * 0.64, EOut(p)), 1.25, Mix(70, 0, p), t, 1);
                depth = Mix(10500, 10898, EOut(p));
                break;
            }
            case 14:   // it lands; the scavengers come
            {
                var v = new DView { d = 10900, lamp = 1, pitch = -0.4, lampY = 0.6, lampR = 560 };
                Dive(g, t, v);
                Seafloor(g, t, v, HorizonY(v) - 40, 0.05, 0.75, 11);
                BagShape(g, cx, H * 0.64, 1.7, 0, t * 0.3, 1);
                var r = new Random(5);
                for (int i = 0; i < 18; i++) { double an = r.NextDouble() * 6.28, d = 150 + 520 * EOut(Lin(u, 0, 1.2)) * r.NextDouble(); SoftEllipse(g, cx + Math.Cos(an) * d, H * 0.66 + Math.Sin(an) * d * 0.28, 130, 80, Color.FromArgb(150, 140, 120), 0.5 * (1 - Lin(u, 0.4, 2.2))); }
                for (int i = 0; i < 8; i++) { double an = i * 0.8, d = Mix(900, 270 + 40 * (i % 3), EOut(Lin(u, 0.3, 2.0))); Amphipod(g, cx + Math.Cos(an) * d, H * 0.65 + Math.Sin(an) * d * 0.45, 120, an * 57.3 + 180, t + i, 0.9, WaterCol(10900), 1); }
                depth = 10898;
                break;
            }
            default:   // the reveal
            {
                var v = new DView { d = 10900, lamp = 1, pitch = -0.4, lampY = 0.55, lampR = 640 };
                Dive(g, t, v);
                Seafloor(g, t, v, HorizonY(v) - 160, 0.05, 0.75, 11);
                SoftEllipse(g, cx, H * 0.55, 620, 420, Color.FromArgb(190, 220, 230), 0.35);
                double shown = Lin(u, 0.55, 0.75);
                if (shown < 1) BagShape(g, cx, H * 0.56, 2.4, 0, t * 0.3, 1 - shown);
                PlasticBag(g, cx, H * 0.56, 560, t, 1, WaterCol(10900), shown);
                depth = 10898;
                break;
            }
        }
        NearBokeh(g, t, depth > 500 ? 1 : 0.5, 0.4);
        g.Restore(st);

        // a quick dip at every cut
        double next = k + 1 < cut.Length ? cut[k + 1] : c.Dur + 9;
        double near = Math.Min(k == 0 ? 9 : u, next - lt);
        if (near < 0.1) Dim(g, 0.8 * (1 - near / 0.1), Color.FromArgb(0, 2, 6));

        var nc = NoCam(g);
        Txt(g, "DEPTH", 34, cx, H * 0.235, Color.FromArgb(170, 195, 215), 0.9, 0, Head, FontStyle.Bold, 4, Ink, 8);
        Txt(g, Math.Round(depth).ToString("N0", Inv) + " M", 108, cx, H * 0.278, depth > 6000 ? Color.FromArgb(255, 110, 90) : Color.White, 1, 0, Head, FontStyle.Bold, 9, Ink, 2);
        g.Restore(nc);
        TopHook(g, "WHAT DID YOU", "JUST DROP?", 0.05, lt, 1 - Lin(lt, L1 - 0.3, L1 - 0.2), yel);
        TopHook(g, "IT THINKS", "IT'S FOOD", L3 + 2.0, lt, Lin(lt, L3 + 2.0, L3 + 2.1) * (1 - Lin(lt, L4 - 0.3, L4 - 0.2)), yel);
        TopHook(g, "EVEN IT", "BACKS AWAY", L5 + 2.1, lt, Lin(lt, L5 + 2.1, L5 + 2.2) * (1 - Lin(lt, L6 - 0.3, L6 - 0.2)), red);
        TopHook(g, "A PLASTIC", "BAG", L8 + 0.6, lt, Lin(lt, L8 + 0.6, L8 + 0.7), red);
        CtaFull(g, Lin(lt, c.E(8) + 0.4, c.E(8) + 0.7));
    }
}

public static class AbScoreBagShort
{
    static int[] C(params int[] n) { return n; }

    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        double land = ls[7], reveal = ls[8] + 0.6;
        // light and curious near the surface, then everything drops away in the dark
        m.Pad(0, ls[3], C(50, 57, 62, 65), 0.15, 0.2, 1.0, 1.5);
        m.Bubbles(0.05, 2.2, 30, 0.06);
        m.Whoosh(0.9, 1.2, 0.14);
        for (double q = ls[2] + 0.2; q < ls[2] + 1.8; q += 0.4) m.Bell(q, 84, 0.02, 0.9, 0.4, true);
        m.Hit(ls[2] + 1.5, 0.2);
        m.Drone(ls[3] - 0.5, reveal - 0.4, 26, 0.17, 1.0, 0.8);
        m.Drone(ls[5], reveal - 0.4, 27, 0.06, 3.0, 0.8);
        m.Pad(ls[3], land, C(37, 44, 49, 52), 0.16, 0.1, 2.0, 2.0);
        m.Rumble(ls[3], reveal - 0.4, 0.05, 0.15);
        for (double q = ls[3]; q < reveal - 0.8; ) { double k = (q - ls[3]) / Math.Max(1, reveal - ls[3]); m.Heart(q, 0.14 + 0.2 * k); q += 1.15 - 0.55 * k; }
        m.Riser(ls[3] + 1.2, 1.3, 0.12);
        m.Hit(ls[3] + 3.0, 0.4); m.Tom(ls[3] + 3.0, 0.35, 45); m.Growl(ls[3] + 2.4, 1.6, 0.14, -0.6, 0.2);
        m.Moan(ls[4] + 0.1, 0.13, 150, 70, 3.2);
        for (double q = ls[4] + 0.3, step = 0.4; q < le[4] + 0.2; q += step, step = Math.Max(0.1, step * 0.86)) m.Click(q, 0.13, -0.5);
        m.Sonar(ls[5], 0.07); m.Creak(ls[5] + 0.8, 1.4); m.Whoosh(ls[5] + 2.4, 0.7, 0.16);
        m.Creak(ls[6] + 0.2, 1.6); m.SubDrop(ls[6] + 0.4, 0.35);
        m.Boom(land + 2.2, 0.35); m.SubDrop(land + 2.2, 0.3);
        m.Riser(reveal - 2.2, 2.2, 0.17);
        double[] cuts = { 1.5, ls[1] - 0.2, ls[2] - 0.2, ls[3] - 0.2, ls[4] - 0.2, ls[5] - 0.2, ls[6] - 0.2, ls[7] - 0.2, ls[8] - 0.2 };
        foreach (var T in cuts) { m.Hit(T, 0.1); m.Whoosh(T, 0.35, 0.07); }
        m.Boom(reveal, 0.55); m.Tom(reveal, 0.35, 40);
        m.Heart(le[8] + 0.9, 0.3); m.Heart(le[8] + 1.9, 0.22);
        m.BedDip(dur - 0.5, dur - 0.05, dur, 0.01, 0.0);
        for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 9.0);
    }
}
