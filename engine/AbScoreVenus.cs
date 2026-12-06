using System;

// Ep5 score: serene above the clouds, uneasy in the acid deck, calm in the sweet spot, then heat, pressure and dread.
public static class AbScoreVenus
{
    static int[] C(params int[] n) { return n; }

    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        int N = ls.Length;
        var ch0 = new double[8]; for (int c = 0; c < 8; c++) ch0[c] = -1;
        for (int i = 0; i < N; i++) if (ch0[chap[i]] < 0) ch0[chap[i]] = shotT[i];
        ch0[0] = 0; ch0[7] = dur;
        for (int c = 6; c >= 0; c--) if (ch0[c] < 0) ch0[c] = ch0[c + 1];
        int[][][] chords = {
            new[] { C(31, 38, 43, 46, 50), C(32, 39, 44, 47, 51), C(31, 38, 43, 46, 49), C(29, 36, 41, 44, 48) },
            new[] { C(50, 57, 62, 66, 69), C(48, 55, 60, 64, 67), C(45, 52, 57, 61, 64), C(47, 54, 59, 62, 66) },
            new[] { C(40, 47, 52, 55, 58), C(39, 46, 51, 54, 57), C(41, 48, 53, 56, 59), C(38, 45, 50, 53, 56) },
            new[] { C(48, 55, 60, 64, 67), C(45, 52, 57, 60, 64), C(43, 50, 55, 59, 62), C(41, 48, 53, 57, 60) },
            new[] { C(36, 43, 48, 49, 55), C(34, 41, 46, 47, 53), C(33, 40, 45, 46, 52), C(31, 38, 43, 44, 50) },
            new[] { C(33, 40, 45, 48, 52), C(29, 36, 41, 45, 48), C(31, 38, 43, 46, 50), C(28, 35, 40, 43, 47) },
            new[] { C(38, 45, 50, 53, 57), C(34, 41, 46, 50, 53), C(36, 43, 48, 52, 55), C(38, 45, 50, 54, 57) } };
        double[] len = { 9, 8, 7, 8, 9, 10, 9 };
        double[] pad = { 0.17, 0.22, 0.2, 0.22, 0.18, 0.16, 0.2 };
        double[] bright = { 0.12, 0.34, 0.18, 0.3, 0.14, 0.1, 0.2 };
        int[] drone = { 19, 38, 28, 36, 24, 21, 26 };
        for (int c = 0; c <= 6; c++)
        {
            double s0 = ch0[c], s1 = c < 6 ? ch0[c + 1] + 1.0 : dur;
            m.Drone(s0, s1, drone[c], c >= 4 ? 0.17 : 0.12, c == 0 ? 3 : 1.5, 1.5);
            double tt = s0 + (c == 0 ? 2.0 : 0.6); int ci = 0;
            while (tt < s1) { double e = Math.Min(s1, tt + len[c] + 0.8); m.Pad(tt - 0.8, e, chords[c][ci % 4], pad[c], bright[c] + 0.05 * (ci % 2), 2.0, 2.0); tt += len[c]; ci++; }
            if (c == 1 || c == 3) { m.Shimmer(s0 + 0.5, s1 - 1, new[] { 62, 64, 66, 69, 71, 74 }, 0.015, 0.6); m.Sparkles(s0 + 1, s1 - 1, new[] { 74, 76, 78, 81 }, 0.018, 0.5); }
            if (c >= 4 || c == 0) { var r = new Random(500 + c); for (double a = s0 + 3 + r.NextDouble() * 3; a < s1 - 3; a += 7 + r.NextDouble() * 7) { if (r.NextDouble() < 0.5) m.Creak(a, 0.9); else m.Growl(a, 3.0, 0.05, -0.8, 0.8); } }
        }
        for (int i = 0; i < N; i++)
        {
            bool first = i == 0 || scn[i - 1] != scn[i];
            if (!first) continue;
            double T = shotT[i]; string s = scn[i];
            int j = i; while (j + 1 < N && scn[j + 1] == s) j++;
            double end = j + 1 < N ? shotT[j + 1] : dur;
            if (s == "ch_card") { m.Riser(T + 0.3, 0.8, 0.10); m.Whoosh(T + 0.1, 0.8, 0.2); m.Boom(T + 0.32, 0.28); m.Tom(T + 0.32, 0.26, 50); continue; }
            if (i > 0 && scn[i - 1] != "ch_card") m.Whoosh(T + 0.12, 0.8, 0.10);
            if (s != "v5_space") m.Breath(T, end + 0.4, s == "v5_find" ? 0.04 : 0.018, s == "v5_find" ? 2.2 : 3.6);
            switch (s)
            {
                case "v5_ground": m.BedDip(0, 0.01, 1.6, 2.0, 0.25); m.Rumble(0, end, 0.04, 0.1); m.Heart(end - 3.2, 0.2); m.Heart(end - 2.2, 0.24); m.Heart(end - 1.2, 0.28); break;
                case "v5_rewind": m.Riser(end - 0.2, end - T - 0.4, 0.14); m.Glitch(T + 0.3, 0.03); break;
                case "v5_entry": m.Rumble(T + 3, end, 0.02, 0.18); break;
                case "v5_clouds": m.Rumble(T, end, 0.14, 0.08); m.Whoosh(T + 0.5, 1.4, 0.2); break;
                case "v5_wind": m.Rumble(T, end, 0.1, 0.2); for (double q = T + 0.8; q < end - 1; q += 1.7) m.Whoosh(q, 1.5, 0.13); break;
                case "v5_lightning": m.Boom(T + 1.4, 0.14); m.Boom(T + 3.1, 0.18); m.Boom(T + 4.8, 0.12); break;
                case "v5_under": m.Rumble(T, end, 0.05, 0.12); break;
                case "v5_heat": m.Rumble(T, end, 0.08, 0.16); m.Pulse(T, end, 62, 0.16, 3); break;
                case "v5_thick": m.Rumble(T, end, 0.14, 0.06); break;
                case "v5_mount": m.Moan(T + 0.8, 0.07, 120, 70, 4); break;
                case "v5_surface": m.Rumble(T, end, 0.07, 0.07); break;
                case "v5_find": for (double q = T + 0.6, step = 1.1; q < end + 0.3; q += step, step = Math.Max(0.5, step * 0.86)) m.Heart(q, 0.26); m.Riser(end + 0.1, 2.4, 0.12); break;
                case "v5_venera": m.Boom(T, 0.3); m.Bell(T + 0.5, 62, 0.07, 3.0, 0, true); break;
            }
        }
        for (int k = 0; k < cueT.Length; k++)
        {
            double t = cueT[k];
            switch (cueN[k])
            {
                case "slam": m.Whoosh(t - 0.12, 0.35, 0.09); m.Hit(t, 0.28); m.Tom(t, 0.18, 55); break;
                case "boom": m.Riser(t, 0.9, 0.08); m.Boom(t, 0.42); m.Tom(t, 0.3, 42); break;
                case "hit": m.Hit(t, 0.26); m.Tom(t, 0.2, 65); break;
                case "whoosh": m.Whoosh(t + 0.1, 0.9, 0.22); break;
                case "pop": m.Pop(t, 0.08); break;
                case "drop": m.BedDip(t - 0.1, t + 0.15, t + 1.8, 1.2, 0.12); m.SubDrop(t, 0.35); break;
                case "shimmer": { int q = 0; foreach (var n in new[] { 74, 77, 81, 84, 89 }) { m.Bell(t + 0.08 * q, n, 0.02, 1.4, -0.6 + 0.3 * q, true); q++; } } break;
                case "sonar": m.Sonar(t, 0.06); break;
                case "creak": m.Creak(t, 1.1); break;
                case "moan": m.Moan(t - 0.3, 0.09, 190, 90, 3.5); break;
            }
        }
        for (int i = 0; i < N; i++)
            if (caps[i].StartsWith("#"))
            {
                double ct = AbScore.SlamTime(i, ls, cueT, cueN, cueL);
                for (int k = 0; k < 9; k++) m.Tick(ct + 0.05 + k * 0.075 * (1 + k * 0.08), 0.07);
            }
        m.BedDip(dur - 5.0, dur - 0.3, dur, 0.01, 0.0);
        for (int i = 0; i < N; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 10.0);
    }
}
