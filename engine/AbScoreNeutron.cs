using System;
using System.Collections.Generic;

// Ep3 score: cinematic and tense. Low drones and wide pads, a pulsar "tick" that speeds up with the fall,
// building drums through the approach and fall, near-silence before impact, warm resolution for the gold twist.
public static class AbScoreNeutron
{
    static int[] C(params int[] n) { return n; }

    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        int N = ls.Length;
        var chStart = new double[8]; for (int c = 0; c < 8; c++) chStart[c] = -1;
        for (int i = 0; i < N; i++) if (chStart[chap[i]] < 0) chStart[chap[i]] = shotT[i];
        chStart[0] = 0; chStart[7] = dur;
        for (int c = 6; c >= 0; c--) if (chStart[c] < 0) chStart[c] = chStart[c + 1];
        Func<string, double> start = name => { for (int i = 0; i < N; i++) if (scn[i] == name) return shotT[i]; return -1; };
        Func<string, double> end = name => { double e = -1; for (int i = 0; i < N; i++) if (scn[i] == name) e = i + 1 < N ? shotT[i + 1] : dur; return e; };

        int[][][] chords = {
            new[] { C(38, 45, 50, 57, 64), C(34, 41, 46, 53, 62), C(36, 43, 48, 55, 64), C(33, 40, 45, 52, 61) },   // D minor, wide
            new[] { C(40, 47, 52, 55, 62), C(36, 43, 48, 52, 59), C(38, 45, 50, 53, 60), C(35, 42, 47, 50, 57) },   // E minor
            new[] { C(41, 48, 53, 57, 64), C(38, 45, 50, 53, 62), C(36, 43, 48, 52, 60), C(43, 50, 55, 59, 62) },   // F major / lydian-ish
            new[] { C(37, 44, 49, 52, 59), C(33, 40, 45, 49, 56), C(35, 42, 47, 50, 57), C(32, 39, 44, 47, 54) },   // C# minor
            new[] { C(36, 43, 48, 51, 58), C(32, 39, 44, 48, 55), C(34, 41, 46, 49, 56), C(31, 38, 43, 47, 54) },   // C minor (the fall)
            new[] { C(38, 45, 50, 53, 60), C(34, 41, 46, 50, 57), C(39, 46, 51, 55, 58), C(37, 44, 49, 52, 61) },   // D minor (impact)
            new[] { C(43, 50, 55, 59, 66), C(40, 47, 52, 55, 64), C(36, 43, 48, 52, 59), C(38, 45, 50, 54, 62) } }; // G major (gold)
        double[] bright = { 0.25, 0.22, 0.32, 0.24, 0.2, 0.22, 0.4 };
        double[] drums = { 0.06, 0.08, 0.06, 0.10, 0.13, 0, 0.07 };
        double[] bpm = { 84, 88, 80, 92, 100, 0, 76 };
        int[] drone = { 26, 28, 29, 25, 24, 26, 31 };
        int[] scale = { 62, 64, 67, 69, 74 };

        // v2 chapters: 0 cold open, 1 approach, 2 teaspoon, 3 the fall, 4 the surface (awe, no drums), 5 gold
        int[] mood = { 0, 1, 2, 4, 5, 6 };
        for (int c = 0; c <= 5; c++)
        {
            int md = mood[c];
            double s0 = chStart[c], s1 = c < 5 ? chStart[c + 1] + 1.0 : dur;
            if (s1 <= s0 + 0.5) continue;
            m.Drone(s0, s1, drone[md], 0.12, c == 0 ? 1.5 : 1.2, 1.5);
            m.Drone(s0, s1, drone[md] + 12, 0.035, 2.5, 2);
            double tt = s0 + (c == 0 ? 0.8 : 0.5); int ci = 0;
            while (tt < s1) { double e = Math.Min(s1, tt + 8.8); m.Pad(tt - 0.8, e, chords[md][ci % 4], 0.2, bright[md] + 0.05 * (ci % 2), 1.8, 1.8); tt += 8; ci++; }
            m.Shimmer(s0 + 1, s1 - 1, scale, md == 6 || md == 5 ? 0.018 : 0.011, 0.45);
            if (md == 6) m.Sparkles(s0 + 4, s1 - 3, new[] { 67, 71, 74, 79, 83 }, 0.022, 0.8);
            if (drums[md] > 0) m.Drums(s0 + 3, s1 - 1.5, bpm[md], drums[md], 4);
        }
        // pulsar ticks: locked to the beam flashes (every 0.5 s), then accelerating through the whole fall
        { double a = start("n2_beam"), b = end("n2_beam"); if (a >= 0) for (double x = a + 0.3; x < b - 0.2; x += 0.5) { m.Tick(x, 0.06); m.Hit(x, 0.05); } }
        { double a = start("n2_step"), b = end("n2_fall2"); if (a > 0 && b > a) { double x = a + 0.5; while (x < b - 1.8) { double k = (x - a) / (b - a); m.Tick(x, 0.03 + 0.035 * k); x += Math.Max(0.1, 0.7 - 0.6 * k); } } }
        // the impact: a long riser, near-silence, then the hit as the screen goes white
        { double a = start("n2_fall2"), b = end("n2_fall2"); if (a > 0) { m.Riser(b, Math.Min(6, b - a), 0.18); m.BedDip(b - 1.6, b - 1.2, b + 1.5, 0.7, 0.04); m.Boom(b, 0.55); m.SubDrop(b + 0.05, 0.45); m.Hit(b, 0.3); } }

        for (int i = 0; i < N; i++)
        {
            bool first = i == 0 || scn[i - 1] != scn[i];
            double T = shotT[i]; string s = scn[i];
            if (s == "ch_card") { m.Riser(T + 0.3, 0.8, 0.10); m.Whoosh(T + 0.05, 0.9, 0.24); m.Boom(T + 0.32, 0.30); m.Tom(T + 0.32, 0.26, 55); continue; }
            if (first && i > 0 && scn[i - 1] != "ch_card" && s != "n_end" && s != "n_flash" && s != "n2_land") m.Whoosh(T + 0.12, 0.8, 0.12);
            if (s == "n_end" && first) m.BedDip(dur - 3.5, dur - 0.2, dur, 0.01, 0.0);
            if (caps[i].StartsWith("#"))
            {
                double ct = AbScore.SlamTime(i, ls, cueT, cueN, cueL);
                for (int k = 0; k < 9; k++) m.Tick(ct + 0.05 + k * 0.075 * (1 + k * 0.08), 0.07);
                m.Ding(ct + 0.78, 0.04);
            }
        }
        m.BedDip(0, 0.01, 0.8, 1.5, 0.35);

        for (int k = 0; k < cueT.Length; k++)
        {
            double t = cueT[k];
            switch (cueN[k])
            {
                case "slam": m.Whoosh(t - 0.12, 0.35, 0.09); m.Hit(t, 0.30); m.Tom(t, 0.18, 60); break;
                case "boom": m.Riser(t, 0.9, 0.08); m.Boom(t, 0.42); m.Tom(t, 0.3, 45); break;
                case "hit": m.Hit(t, 0.26); m.Tom(t, 0.2, 70); break;
                case "whoosh": m.Whoosh(t + 0.1, 0.9, 0.2); break;
                case "ding": m.Ding(t, 0.04); break;
                case "pop": m.Pop(t, 0.08); break;
                case "glitch": m.Glitch(t, 0.04); m.Hit(t, 0.12); break;
                case "riser": m.Riser(t + 1.4, 1.4, 0.12); m.Hit(t + 1.4, 0.16); break;
                case "drop": m.BedDip(t - 0.1, t + 0.15, t + 1.8, 1.2, 0.12); m.SubDrop(t, 0.35); break;
                case "shimmer": { int q = 0; foreach (var n in new[] { 74, 78, 81, 86, 90 }) { m.Bell(t + 0.07 * q, n, 0.022, 1.3, -0.6 + 0.3 * q, true); q++; } } break;
                case "sonar": m.Sonar(t, 0.05); break;
                case "creak": m.Creak(t, 0.7); break;
            }
        }
        for (int i = 0; i < N; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 10.0);
    }
}
