using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Parasite Short 2: "Don't fall asleep". Vertical version of the approved dusk shots.
public static partial class Ab
{
    static void NightReef(Graphics g, double t, double dim)
    {
        ReefBg(g, t * 0.4, 1); Dim(g, dim, Color.FromArgb(4, 12, 30)); if (dim > 0.42) Dim(g, 0.5, Color.FromArgb(6, 4, 24));
    }

    static void ShortSleep(Graphics g, Ctx c)
    {
        double t = c.t, lt = c.lt, u, p;
        double L1 = c.L(1), L2 = c.L(2), L3 = c.L(3), L4 = c.L(4), L5 = c.L(5), L6 = c.L(6);
        double[] cut = { 0, 1.7, L1 - 0.2, L2 - 0.2, L2 + 1.8, L3 - 0.2, L3 + 2.2, L4 - 0.2, L4 + 0.9, L4 + 2.1, L5 - 0.2, L5 + 1.6, L6 - 0.2 };
        int k = ShotAt(lt, c.Dur, cut, out u, out p);
        double cx = W / 2.0, cy = H / 2.0;
        Color yel = Color.FromArgb(255, 215, 40), red = Color.FromArgb(255, 62, 48);
        var st = g.Save();
        ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09, 0.5, 0.45);
        switch (k)
        {
            case 0:   // already hunting you while you smile
                NightReef(g, t, 0.2); Snapper(g, W * 0.52, H * 0.48, 820, 1, t, 1, 0, "happy", 0.3, 0);
                Manca(g, Mix(W * 1.1, W * 0.82, EOut(p)), H * 0.3, 2.4, 180, t, 1); break;
            case 1:
                NightReef(g, t, 0.4); SnapperAt(g, cx, H * 0.46, 340, -54, 3600, 1, t * 0.25, "sleepy", 0.1, 0.3); break;
            case 2:   // you drift off by the coral
                NightReef(g, t, 0.55); Shelf(g, cx, H * 0.82, 1.1, t);
                Snapper(g, cx, H * 0.55 + 12 * Math.Sin(t), 640, -1, t * 0.35, 1, 0, "sleepy", 0, 0.2); break;
            case 3:   // something in the dark
                Dive(g, t, new DView { d = 60, sink = 0.02 }); Dim(g, 0.5, Color.FromArgb(1, 6, 14));
                SoftEllipse(g, cx, H * 0.45, 600, 600, Color.FromArgb(80, 140, 180), 0.5);
                Manca(g, cx + 30 * Math.Sin(t * 2.2), H * 0.45 + 140 * (1 - p), 3.4 + 1.4 * p, -90 + 4 * Math.Sin(t), t, 1); Creep(g, 0.85); break;
            case 4:   // what it sees
                NightReef(g, t, 0.55); SnapperAt(g, W * 0.7, H * 0.4, 340, -30, 1500, -1, t * 0.3, "sleepy", 0, 0);
                Manca(g, W * 0.25 + 30 * Math.Sin(t * 2), H * 0.64 + 18 * Math.Sin(t * 3), 2.8, -35, t, 1); Creep(g, 0.7); break;
            case 5:   // it crosses your eye
                NightReef(g, t, 0.5); SnapperAt(g, cx, H * 0.46, 340, -54, 4400, 1, t * 0.2, "sleepy", Mix(0.4, -0.2, p), 0.1);
                Manca(g, Mix(W * 1.15, -W * 0.15, p), H * 0.44 + 60 * Math.Sin(p * 6), 1.3, 180 + 8 * Math.Sin(t * 4), t, 1); break;
            case 6:   // touchdown
                NightReef(g, t, 0.55); SnapperAt(g, W * 0.7, H * 0.5, 230, 0, 1900, 1, t * 0.2, "sleepy", 0, 0.1, Math.Max(0, Math.Sin(t * 2.4)) * 0.5);
                Manca(g, Mix(W * 0.02, W * 0.52, EOut(p)), Mix(H * 0.18, H * 0.5, EOut(p)), 1.0, Mix(30, 0, p), t * 2, 1); break;
            case 7:   // your eye snaps open
                NightReef(g, t, 0.45); SnapperAt(g, cx, H * 0.46, 340, -54, 4200, 1, t * 0.2, u < 0.25 ? "sleepy" : "alarm", -0.9, 0.2); break;
            case 8:   // thrash
                NightReef(g, t, 0.45);
                Snapper(g, cx + 120 * Math.Sin(t * 13), H * 0.48 + 70 * Math.Sin(t * 17), 860, Math.Sin(t * 5) > 0 ? 1 : -1, t * 4, 1, 1, "panic", 0, 0);
                for (int i = 0; i < 16; i++) { double q = (u * 1.3 + i / 16.0) % 1.0; Ring(g, cx + 420 * Math.Sin(i * 2.4), H * 0.62 - 700 * q, 8 + 18 * q, Color.FromArgb(205, 232, 250), 3, 1 - q); } break;
            case 9:   // too late: it slides under the gill cover
                NightReef(g, t, 0.5); SnapperAt(g, cx, H * 0.46, 215, 0, 3000, 1, t * 0.3, "pain", 0, 0, 0.6 + 0.4 * Math.Sin(t * 3));
                if (p < 0.9) Manca(g, Mix(W * 0.1, cx, EOut(p)), H * 0.5, Mix(1.8, 0.8, p), 0, t * 2, 1 - Lin(p, 0.6, 0.9)); break;
            case 10:  // calm again
                NightReef(g, t, 0); Snapper(g, cx, H * 0.5, 800, 1, t * 0.5, 1, Math.Max(0, Math.Sin(t * 2)) * 0.5, "calm", 0.2, 0); break;
            case 11:  // inside
                Dim(g, 1, Color.FromArgb(20, 4, 8)); SoftEllipse(g, cx, H * 0.48, 720, 760, Color.FromArgb(190, 70, 70), 0.5 + 0.1 * Math.Sin(t * 4));
                LouseSide(g, cx - 50, H * 0.53, 1.7 + 0.3 * p, t, 1, 0.2 + 0.2 * p, 0.05); Creep(g, 0.8); break;
            default:  // you wake up smiling
                NightReef(g, t, 0.15); SnapperAt(g, cx, H * 0.46, 340, -54, 3000, 1, t * 0.4, u < 1.2 ? "happy" : "suspicious", u < 1.2 ? 0.2 : -0.9, 0.5); break;
        }
        g.Restore(st);
        double next = k + 1 < cut.Length ? cut[k + 1] : c.Dur + 9;
        if (Math.Min(k == 0 ? 9 : u, next - lt) < 0.09) Dim(g, 0.7, Color.Black);
        TopHook(g, "DON'T FALL", "ASLEEP", 0, lt, 1 - Lin(lt, L1 - 0.3, L1 - 0.2), red);
        TopHook(g, "IT'S PICKING", "YOU", L2, lt, Lin(lt, L2, L2 + 0.1) * (1 - Lin(lt, L3 - 0.3, L3 - 0.2)), yel);
        TopHook(g, "TOO", "LATE", L4 + 1.5, lt, Lin(lt, L4 + 1.5, L4 + 1.6) * (1 - Lin(lt, L5 - 0.3, L5 - 0.2)), red);
        TopHook(g, "AND IT NEVER", "LEAVES", L6 + 0.6, lt, Lin(lt, L6 + 0.6, L6 + 0.7), red);
        double b = Lin(lt, c.E(6) + 0.3, c.E(6) + 0.6);
        if (b > 0.01) { var nc = NoCam(g); using (var path = RoundRect(cx - 410, H * 0.64 - 70, 820, 140, 70)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, path); Txt(g, "▶  WATCH THE FULL STORY", 54, cx, H * 0.64, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 2); g.Restore(nc); }
    }
}

public static class AbScoreSleepShort
{
    static int[] C(params int[] n) { return n; }
    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        double snap = ls[4] - 0.2;
        m.Drone(0, snap, 24, 0.15, 0.4, 0.1); m.Pad(0, snap, C(43, 50, 53, 54), 0.15, 0.12, 1.0, 0.1);
        m.Breath(0.3, snap - 0.5, 0.045, 3.0);
        m.Skitter(0.2, 1.2, 0.12); m.Skitter(ls[2] + 0.2, 1.6, 0.14); m.Skitter(ls[3] + 0.4, 1.2, 0.16);
        for (double q = ls[1]; q < snap - 0.2; ) { double k = (q - ls[1]) / Math.Max(1, snap - ls[1]); m.Heart(q, 0.14 + 0.2 * k); q += 1.2 - 0.6 * k; }
        m.Riser(snap - 2.2, 2.2, 0.17);
        m.Hit(snap, 0.5); m.Boom(snap, 0.45);
        m.Pad(snap, ls[5], C(40, 41, 47, 52), 0.18, 0.2, 0.1, 0.5);
        m.Squelch(ls[4] + 1.8, 0.3); m.Whoosh(ls[4] + 0.3, 0.6, 0.16);
        m.Drone(ls[5], dur - 0.4, 26, 0.13, 1.0, 0.5); m.Pad(ls[5], dur - 0.4, C(41, 48, 51, 52), 0.14, 0.1, 1.5, 1.0);
        for (double q = ls[5] + 1.2; q < dur - 1; q += 0.8) m.Squelch(q, 0.08);
        double[] cuts = { 1.7, ls[1] - 0.2, ls[1] + 1.6, ls[2] - 0.2, ls[2] + 1.7, ls[3] - 0.2, ls[3] + 1.7, ls[5] - 0.2, ls[6] - 0.2 };
        foreach (var T in cuts) { m.Hit(T, 0.09); m.Whoosh(T, 0.3, 0.07); }
        m.Boom(le[6] + 0.1, 0.5);
        m.BedDip(dur - 0.4, dur - 0.05, dur, 0.01, 0.0);
        for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 9.0);
    }
}