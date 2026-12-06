using System;
using System.Collections.Generic;

// "BELOW" score: dark drones, slow minor pads, distant moans, ice creaks and sonar, cue-timed SFX.
public static class AbScoreDeep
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

        // key centres per chapter (all dark/minor), chord length, pulse, drums
        int[][][] chords = {
            new[] { C(38, 45, 50, 53, 57), C(34, 41, 46, 50, 53), C(36, 43, 48, 51, 55), C(33, 40, 45, 49, 52) },   // D minor
            new[] { C(40, 47, 52, 55, 59), C(36, 43, 48, 52, 55), C(38, 45, 50, 53, 57), C(35, 42, 47, 50, 54) },   // E minor
            new[] { C(37, 44, 49, 52, 56), C(33, 40, 45, 49, 52), C(35, 42, 47, 50, 54), C(32, 39, 44, 47, 51) },   // C# minor
            new[] { C(39, 46, 51, 54, 58), C(35, 42, 47, 51, 54), C(37, 44, 49, 52, 56), C(34, 41, 46, 49, 53) },   // D# minor
            new[] { C(36, 43, 48, 51, 55), C(32, 39, 44, 48, 51), C(34, 41, 46, 49, 53), C(31, 38, 43, 47, 50) },   // C minor
            new[] { C(41, 48, 53, 56, 60), C(37, 44, 49, 53, 56), C(39, 46, 51, 54, 58), C(36, 43, 48, 52, 55) },   // F minor
            new[] { C(38, 45, 50, 53, 57), C(41, 48, 53, 57, 60), C(36, 43, 48, 52, 55), C(33, 40, 45, 49, 52) } }; // D minor -> warmer
        double[] len = { 9, 8, 9, 8, 9, 8, 9 };
        double[] bright = { 0.18, 0.22, 0.2, 0.24, 0.18, 0.2, 0.28 };
        double[] pulse = { 0, 58, 0, 0, 62, 0, 56 };
        double[] drums = { 0, 0.10, 0, 0, 0.12, 0, 0 };
        int[] drone = { 26, 28, 25, 27, 24, 29, 26 };
        int[] scale = { 62, 65, 67, 69, 72 };

        for (int c = 0; c <= 6; c++)
        {
            double s0 = chStart[c], s1 = c < 6 ? chStart[c + 1] + 1.0 : dur;
            m.Drone(s0, s1, drone[c], 0.13, c == 0 ? 2.5 : 1.5, 1.5);
            m.Drone(s0, s1, drone[c] + 7, 0.045, 3, 2);
            double tt = s0 + (c == 0 ? 1.5 : 0.6); int ci = 0;
            while (tt < s1) { double e = Math.Min(s1, tt + len[c] + 0.8); m.Pad(tt - 0.8, e, chords[c][ci % 4], 0.22, bright[c] + 0.05 * (ci % 2), 2.0, 2.0); tt += len[c]; ci++; }
            m.Shimmer(s0 + 1, s1 - 1, scale, 0.010, 0.35);
            if (pulse[c] > 0) m.Pulse(s0 + 5, s1 - 1.5, pulse[c], 0.14, 5);
            if (drums[c] > 0) m.Drums(s0 + 6, s1 - 2, 66, drums[c], 6);
            // ambient deep-sea events (deterministic)
            var r = new Random(100 + c);
            for (double a = s0 + 4 + r.NextDouble() * 6; a < s1 - 4; a += 14 + r.NextDouble() * 10)
            {
                double pick = r.NextDouble();
                if (pick < 0.45) m.Moan(a, 0.05, 180 + r.NextDouble() * 80, 100 + r.NextDouble() * 40, 3 + r.NextDouble() * 2);
                else if (pick < 0.75) m.Creak(a, 0.5);
                else m.Sonar(a, 0.025);
            }
        }

        // structure
        for (int i = 0; i < N; i++)
        {
            bool first = i == 0 || scn[i - 1] != scn[i];
            double T = shotT[i]; string s = scn[i];
            if (s == "ch_card") { m.Riser(T + 0.3, 0.8, 0.10); m.Whoosh(T + 0.1, 0.8, 0.22); m.Boom(T + 0.32, 0.30); m.Tom(T + 0.32, 0.28, 55); continue; }
            if (first && i > 0 && scn[i - 1] != "ch_card" && s != "title_card" && s != "endscreen" && s != "age392") m.Whoosh(T + 0.12, 0.8, 0.12);
            if (s == "title_card" && first) { m.Boom(T, 0.4); m.Moan(T + 0.2, 0.07, 160, 90, 4); }
            if (s == "age392" && first) { m.BedDip(T - 0.6, T - 0.1, T + 0.2, 0.3, 0.1); m.Riser(T + 0.1, 0.8, 0.12); }
            if (s == "endscreen") m.BedDip(dur - 4.0, dur - 0.2, dur, 0.01, 0.0);
            if (caps[i].StartsWith("#"))
            {
                double ct = AbScore.SlamTime(i, ls, cueT, cueN, cueL);
                for (int k = 0; k < 9; k++) m.Tick(ct + 0.05 + k * 0.075 * (1 + k * 0.08), 0.07);
                m.Ding(ct + 0.78, 0.04);
            }
        }
        // the eye opens: start almost silent
        m.BedDip(0, 0.01, 1.2, 2.0, 0.3);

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
                case "glitch": m.Glitch(t, 0.04); m.Hit(t, 0.12); break;   // was 0.18: harsh noise drowned the narration
                case "riser": m.Riser(t + 1.4, 1.4, 0.12); m.Hit(t + 1.4, 0.16); break;
                case "drop": m.BedDip(t - 0.1, t + 0.15, t + 1.8, 1.2, 0.12); m.SubDrop(t, 0.35); break;
                case "bell": m.Bell(t, 69, 0.06, 2.6, 0, true); m.Bell(t + 0.14, 76, 0.035, 2.2, 0.3, true); break;
                case "shimmer": { int q = 0; foreach (var n in new[] { 74, 77, 81, 84, 89 }) { m.Bell(t + 0.08 * q, n, 0.02, 1.4, -0.6 + 0.3 * q, true); q++; } } break;
                case "sonar": m.Sonar(t, 0.06); break;
                case "creak": m.Creak(t, 0.9); break;
                case "moan": m.Moan(t - 0.3, 0.09, 220, 110, 3.5); break;
            }
        }
        for (int i = 0; i < N; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 10.0);
    }
}
