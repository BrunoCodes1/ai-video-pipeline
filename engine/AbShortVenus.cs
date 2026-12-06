using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 05 Short (1080x1920): ominous fall that ends on a cliffhanger. The thing on the ground is never named.
public static partial class Ab
{
    static void ShortVenus(Graphics g, Ctx c)
    {
        double t = c.t, lt = c.lt;
        int seg = 0; var start = new double[10];
        for (int k = 0; k < 9; k++) start[k] = c.L(k) - (k == 0 ? c.L(0) : 0.28);
        for (int k = 0; k < 9; k++) if (lt >= start[k]) seg = k;
        double s0 = start[seg], s1 = seg < 8 ? start[seg + 1] : c.Dur, u = lt - s0, p = C01(u / Math.Max(0.1, s1 - s0));
        double[] h0 = { 92, 400, 68, 62, 32, 12, 0.4, 0, 0 };
        double[] h1 = { 76, 300, 62, 57, 17, 3, 0, 0, 0 };
        double h = Mix(h0[seg], h1[seg], p);
        double speed = seg == 0 ? 1300 : seg == 2 ? 260 : seg == 3 ? 240 : seg == 4 ? 110 : seg == 5 ? Mix(40, 24, p) : 0;

        if (seg == 1)
        {
            StarsBg(g, t);
            VenusBall(g, W * 0.5, H * 0.43, Mix(300, 470, p), t);
        }
        else
        {
            var v = new VView { h = h, sink = seg == 0 ? 2.8 : seg == 5 ? Mix(1.2, 0.15, p) : seg >= 6 ? 0.02 : 1.2, wind = seg == 3 ? 7 : 0.8, flash = 0 };
            VenusSky(g, t, v);
        }
        switch (seg)
        {
            case 0: VenusBall(g, W * 0.5, H * 0.62 + 2300 - 500 * p, 2200, t); VisorHeat(g, 0.9, t); StarTunnel(g, t, 2200, 0.8, W / 2.0, H * 0.85, 3); break;
            case 2: SoftEllipse(g, W * 0.5, Mix(H * 1.25, H * 0.1, p), W * 1.3, H * 0.5, Color.FromArgb(255, 238, 196), 1); break;
            case 3:
            {
                var r = new Random(77);
                for (int i = 0; i < 80; i++) { double x = (r.NextDouble() * (W + 900) + t * (2400 + 1400 * r.NextDouble())) % (W + 900) - 450, y = r.NextDouble() * H; Line(g, x, y, x + 120 + 260 * r.NextDouble(), y + 8, Color.FromArgb(255, 246, 214), 2 + 3 * r.NextDouble(), 0.45 * r.NextDouble()); }
                double b = u > 0.6 ? Math.Exp(-(u - 0.6) * 4) : 0;
                if (b > 0.02) { SoftEllipse(g, W * 0.6, H * 0.35, 700, 800, Color.FromArgb(255, 240, 205), b); Bolt(g, W * 0.6, H * 0.05, H * 0.6, 3 + (int)(lt * 14), b); }
                break;
            }
            case 4:
                Volcano(g, W * 0.55, H * 0.86 - 260 * p, 1.5, t, 1);
                Ridge(g, H * 1.02 - 200 * p, 330, 1, 9, t * 8, Color.FromArgb(54, 22, 6), 1, 0);
                VisorHeat(g, 0.5, t);
                break;
            case 5:
                Blurred(g, 6, 0.8, g2 => Ridge(g2, H * 0.78 - 60 * p, 380, 1, 21, 200, Color.FromArgb(112, 52, 20), 1, 0.6));
                Ridge(g, H * 1.02 - 260 * p, 620, 1, 17, t * 9, Color.FromArgb(52, 22, 8), 1, 1);
                break;
            case 6:
            case 7:
            case 8:
            {
                Ridge(g, H * 0.52, 170, 1, 5, 40, Color.FromArgb(70, 30, 12), 1, 0);
                VenusGround(g, t, H * 0.5, 0.3 + (seg == 6 ? u * 0.12 : 0.6), 0.9);
                double near = seg == 6 ? 0.35 * EOut(p) : seg == 7 ? 0.35 + 0.65 * EInOut(p) : 1;
                double vy = Mix(H * 0.52, H * 0.5, near), vs = Mix(0.45, 1.75, near);
                Blurred(g, seg == 6 ? 14 : 11, 0.95, g2 => Venera(g2, W * 0.52, vy, vs, 0.12, 1));
                double lx = seg == 6 ? Mix(W * 0.3, W * 0.42, EInOut(p)) : seg == 7 ? Mix(W * 0.42, W * 0.52, p) : W * 0.52;
                double ly = seg == 6 ? H * 0.58 : Mix(H * 0.62, H * 0.52, near);
                DarkAroundTall(g, lx, ly);
                using (var br = new SolidBrush(Color.FromArgb(110, 4, 1, 0))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                // two small points of light looking back
                if (seg >= 7)
                {
                    double s = Mix(0.45, 1.75, near), a = seg == 7 ? Lin(p, 0.55, 0.9) : 1;
                    foreach (var cx in new[] { -50.0, 52.0 }) { SoftEllipse(g, W * 0.52 + cx * s, Mix(H * 0.52, H * 0.5, near) + 20 * s, 80, 70, Color.FromArgb(255, 80, 40), a); Disc(g, W * 0.52 + cx * s, Mix(H * 0.52, H * 0.5, near) + 20 * s, 9, Color.FromArgb(255, 230, 150), a); }
                }
                break;
            }
        }
        double dead = c.Cue("hit", c.E(8) - 0.6, 1) + 0.9;
        if (seg == 8 && lt > dead - 0.45) using (var br = new SolidBrush(Color.FromArgb(252, 3, 0, 0))) if (lt > dead || Math.Sin(u * 70) > 0.1) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        double cut = Math.Min(Math.Abs(lt - s0), seg < 8 ? Math.Abs(s1 - lt) : 9);
        if (seg > 0 && cut < 0.14) using (var br = new SolidBrush(Color.FromArgb(B(255 * (1 - cut / 0.14)), 4, 1, 0))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        Helmet(g, 1);

        var nc = NoCam(g);
        if (lt < dead && seg != 1)
        {
            Txt(g, "ALTITUDE", 34, W / 2.0, H * 0.585, Color.FromArgb(255, 228, 196), 0.95, 0, Head, FontStyle.Bold, 5, Ink, 8);
            Txt(g, (h >= 10 ? h.ToString("0", Inv) : h.ToString("0.0", Inv)) + " KM", 108, W / 2.0, H * 0.635, Color.White, 1, 0, Head, FontStyle.Bold, 9, Ink, 2);
        }
        g.Restore(nc);
        TopHook(g, "YOU FELL INTO", "VENUS", 0.05, lt, 1 - Lin(lt, start[1] - 0.2, start[1]), Color.FromArgb(255, 215, 40));
        TopHook(g, "THESE CLOUDS", "ARE ACID", c.Cue("slam", c.E(2) - 0.8), lt, Lin(lt, c.Cue("slam", c.E(2) - 0.8), c.Cue("slam", c.E(2) - 0.8) + 0.1) * (1 - Lin(lt, start[3] - 0.2, start[3])), Color.FromArgb(255, 215, 40));
        TopHook(g, "HOT ENOUGH", "TO MELT LEAD", c.L(4) + 0.8, lt, Lin(lt, c.L(4) + 0.8, c.L(4) + 0.9) * (1 - Lin(lt, start[5] - 0.2, start[5])), Color.FromArgb(255, 62, 48));
        if (lt >= dead)
        {
            double e = lt - dead;
            TopHook(g, "WHAT IS", "STILL THERE?", dead + 0.1, lt, Lin(e, 0.1, 0.3), Color.FromArgb(255, 62, 48));
            double b = Lin(e, 0.5, 0.8) * (0.85 + 0.15 * Math.Sin(t * 7));
            if (b > 0.01)
            {
                var n2 = NoCam(g);
                using (var path = RoundRect(W / 2.0 - 410, H * 0.52 - 70, 820, 140, 70)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, path);
                Txt(g, "▶  WATCH THE FULL FALL", 56, W / 2.0, H * 0.52, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 2);
                g.Restore(n2);
            }
        }
        if (lt < 0.3) using (var br = new SolidBrush(Color.FromArgb(B(255 * (1 - lt / 0.3)), 0, 0, 0))) g.FillRectangle(br, 0, 0, W, H);
    }
}

public static class AbScoreVenusShort
{
    static int[] C(params int[] n) { return n; }

    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        double cliff = ls[8];
        m.Drone(0, cliff - 0.6, 24, 0.17, 1.0, 0.8);
        m.Drone(ls[4], cliff - 0.6, 25, 0.07, 3.0, 0.8);
        int[][] chords = { C(50, 57, 62, 66), C(40, 47, 52, 55), C(36, 43, 48, 49), C(33, 40, 45, 46) };
        for (int i = 0; i * 8.5 < cliff - 2; i++) m.Pad(Math.Max(0, i * 8.5 - 0.5), Math.Min(cliff - 0.6, i * 8.5 + 9.1), chords[i % 4], 0.18, 0.14, 2.0, 2.0);
        m.Rumble(0, ls[1], 0.2, 0.05); m.Rumble(ls[2], cliff - 0.5, 0.06, 0.18);
        m.Breath(ls[2], ls[6], 0.032, 3.0); m.Breath(ls[6], cliff - 0.4, 0.05, 1.9);
        for (double q = ls[4]; q < cliff - 0.7; ) { double k = (q - ls[4]) / Math.Max(1, cliff - ls[4]); m.Heart(q, 0.15 + 0.2 * k); q += 1.15 - 0.6 * k; }
        m.Riser(0.9, 0.9, 0.15); m.Whoosh(0.4, 1.4, 0.24);
        m.Shimmer(ls[1], le[1], new[] { 62, 66, 69, 74 }, 0.025, 0.8);
        for (double q = ls[3]; q < le[3]; q += 0.9) m.Whoosh(q, 1.0, 0.18);
        m.Boom(ls[3] + 0.6, 0.35);
        m.Growl(ls[4] + 0.5, 3.0, 0.13, -0.8, 0.8);
        m.Creak(ls[5] + 0.4, 1.5); m.Creak(ls[5] + 2.2, 1.2);
        m.Sonar(ls[6] + 0.3, 0.05);
        m.Moan(ls[7] + 0.8, 0.11, 160, 70, 3.5);
        m.Riser(cliff - 0.55, 3.4, 0.17);
        for (int i = 1; i < 9; i++) { double T = ls[i] - 0.28; m.Hit(T, 0.14); m.Whoosh(T, 0.35, 0.07); }
        for (int k = 0; k < cueT.Length; k++)
        {
            double t = cueT[k];
            switch (cueN[k])
            {
                case "boom": m.Boom(t, 0.5); m.Tom(t, 0.35, 40); m.SubDrop(t, 0.3); break;
                case "slam": m.Hit(t, 0.34); m.Tom(t, 0.22, 55); break;
                case "hit": m.Hit(t, 0.34); m.Tom(t, 0.25, 55); break;
                case "drop": m.SubDrop(t, 0.4); break;
                case "creak": m.Creak(t, 1.3); break;
                case "moan": m.Moan(t - 0.3, 0.11, 170, 80, 3.2); break;
                case "whoosh": m.Whoosh(t + 0.1, 0.9, 0.25); break;
                case "shimmer": m.Bell(t, 81, 0.03, 1.6, 0.2, true); break;
            }
        }
        double end = le[8] + 0.15;
        m.Boom(end, 0.55); m.SubDrop(end, 0.45); m.Growl(end + 0.2, 2.2, 0.13, 0.7, -0.4);
        m.Heart(end + 0.9, 0.3); m.Heart(end + 1.9, 0.22);
        m.BedDip(dur - 0.5, dur - 0.05, dur, 0.01, 0.0);
        for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 9.0);
    }
}
