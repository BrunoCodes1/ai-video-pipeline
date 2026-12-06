using System;

// Ep4 score: the music darkens with depth. Bright and airy in the sunlit zone, cold in the twilight, a heartbeat
// pulse and sonar in the midnight zone, almost nothing in the abyss, sub drones and groaning pressure in the trench.
public static class AbScoreAbyss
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

        int[][][] chords = {
            new[] { C(31, 38, 43, 46, 50), C(29, 36, 41, 44, 48), C(31, 38, 43, 46, 51), C(26, 33, 38, 41, 45) },   // 0 bottom: G minor, very low
            new[] { C(50, 57, 62, 66, 69), C(47, 54, 59, 62, 66), C(43, 50, 55, 59, 64), C(45, 52, 57, 61, 64) },   // 1 sunlit: D major, open
            new[] { C(45, 52, 57, 60, 64), C(41, 48, 53, 57, 60), C(43, 50, 55, 58, 62), C(40, 47, 52, 55, 59) },   // 2 twilight: A minor
            new[] { C(38, 45, 50, 53, 57), C(34, 41, 46, 50, 53), C(36, 43, 48, 51, 55), C(33, 40, 45, 49, 52) },   // 3 midnight: D minor
            new[] { C(36, 43, 48, 51, 55), C(32, 39, 44, 48, 51), C(34, 41, 46, 49, 53), C(31, 38, 43, 47, 50) },   // 4 abyss: C minor
            new[] { C(33, 40, 45, 48, 52), C(29, 36, 41, 45, 48), C(31, 38, 43, 46, 50), C(28, 35, 40, 44, 47) },   // 5 hadal: A minor, lowest
            new[] { C(31, 38, 43, 46, 50), C(34, 41, 46, 50, 53), C(36, 43, 48, 52, 55), C(38, 45, 50, 54, 57) } }; // 6 bottom: G minor -> lifts
        double[] len = { 10, 7, 9, 8, 11, 9, 9 };
        double[] padAmp = { 0.16, 0.22, 0.2, 0.2, 0.14, 0.18, 0.2 };
        double[] bright = { 0.12, 0.38, 0.22, 0.18, 0.1, 0.12, 0.2 };
        double[] pulse = { 0, 0, 0, 58, 0, 52, 0 };
        int[] drone = { 19, 38, 33, 26, 24, 21, 19 };
        int[] scale = { 62, 64, 66, 69, 71, 74 };

        for (int c = 0; c <= 6; c++)
        {
            double s0 = chStart[c], s1 = c < 6 ? chStart[c + 1] + 1.0 : dur;
            m.Drone(s0, s1, drone[c], c == 5 ? 0.17 : 0.13, c == 0 ? 3 : 1.5, 1.5);
            m.Drone(s0, s1, drone[c] + 7, 0.04, 3, 2);
            double tt = s0 + (c == 0 ? 2.0 : 0.6); int ci = 0;
            while (tt < s1) { double e = Math.Min(s1, tt + len[c] + 0.8); m.Pad(tt - 0.8, e, chords[c][ci % 4], padAmp[c], bright[c] + 0.05 * (ci % 2), 2.0, 2.0); tt += len[c]; ci++; }
            if (c == 1) { m.Shimmer(s0 + 0.5, s1 - 1, scale, 0.016, 0.7); m.Sparkles(s0 + 1, s1 - 1, scale, 0.02, 0.6); }
            else if (c == 2) m.Shimmer(s0 + 1, s1 - 1, scale, 0.010, 0.35);
            else if (c == 3) m.Sparkles(s0 + 2, s1 - 1, new[] { 74, 76, 78, 81, 83 }, 0.022, 0.5);   // bioluminescent glints
            if (pulse[c] > 0) m.Pulse(s0 + 4, s1 - 1.5, pulse[c], 0.13, 5);
            // deep-sea ambience, deeper chapters get more groans
            var r = new Random(300 + c);
            double gapBase = c >= 4 || c == 0 ? 8 : 16;
            for (double a = s0 + 3 + r.NextDouble() * 4; a < s1 - 3; a += gapBase + r.NextDouble() * 8)
            {
                double pick = r.NextDouble();
                if (c == 1) { m.Bubbles(a, 1.2, 6, 0.03); continue; }
                if (pick < 0.45) m.Moan(a, 0.045, 170 + r.NextDouble() * 70, 90 + r.NextDouble() * 40, 3 + r.NextDouble() * 2);
                else if (pick < 0.8 && c >= 3) m.Creak(a, 0.45 + 0.1 * c);
                else m.Sonar(a, 0.02);
            }
        }

        // scene-driven sound design
        for (int i = 0; i < N; i++)
        {
            bool first = i == 0 || scn[i - 1] != scn[i];
            double T = shotT[i]; string s = scn[i];
            double tEnd = i + 1 < N ? shotT[i + 1] : dur;
            if (s == "ch_card") { if (first) { m.Riser(T + 0.3, 0.8, 0.10); m.Whoosh(T + 0.1, 0.8, 0.2); m.Boom(T + 0.32, 0.28); m.Tom(T + 0.32, 0.26, 50); m.Sonar(T + 0.4, 0.03); } continue; }
            if (!first) continue;
            int j = i; while (j + 1 < N && scn[j + 1] == s) j++;
            double sEnd = j + 1 < N ? shotT[j + 1] : dur;
            if (i > 0 && scn[i - 1] != "ch_card" && s != "a4_surface") m.Whoosh(T + 0.12, 0.8, 0.10);
            if (s.StartsWith("a4_") && s != "a4_everest") m.Breath(T, sEnd + 0.4, 0.018, 3.6);
            switch (s)
            {
                case "a4_bottom": m.BedDip(0, 0.01, 1.6, 2.0, 0.25); m.Hit(0.8, 0.12); m.Pulse(10, sEnd, 54, 0.16, 6); break;   // lamp clicks on
                case "a4_rewind": m.Riser(sEnd - 0.2, sEnd - T - 0.4, 0.14); m.Glitch(T + 0.3, 0.03); break;
                case "a4_surface": m.Waves(T, sEnd, 0.06); break;
                case "a4_sink": m.Bubbles(T, 2.5, 40, 0.06); break;
                // something large out there
                case "a4_twilight": m.Moan(T + 1.5, 0.09, 120, 62, 4.5); m.SubDrop(T + 2.0, 0.14); break;
                case "a4_migrate": m.Moan(T + 6.2, 0.09, 105, 55, 5.0); m.SubDrop(T + 6.4, 0.2); break;
                case "a4_lastlight": m.Pulse(T + 1, sEnd, 62, 0.2, 5); m.Hit(sEnd - 3.5, 0.12); m.Creak(T + 3, 0.8); break;
                // eyes opening in the dark
                case "a4_dark": m.Pulse(T, sEnd, 68, 0.24, 1.5); m.Tom(T + 1.0, 0.22, 48); m.Tom(T + 2.8, 0.2, 55); m.Riser(sEnd - 3.0, 1.2, 0.09); m.Hit(sEnd - 2.95, 0.24); m.SubDrop(sEnd - 2.95, 0.25); break;
                case "a4_glow": m.Hit(T + 2.4, 0.09); m.Moan(T + 2.3, 0.06, 150, 90, 3); break;
                case "a4_angler": m.Pulse(T, sEnd, 92, 0.24, 0.5); break;
                case "a4_lamp": m.Riser(T + 0.5, 0.5, 0.1); m.SubDrop(T + 0.55, 0.3); m.Creak(T + 1.0, 1.1); break;
                case "a4_whale": for (double q = T + 2; q < sEnd - 0.5; q += 0.7) m.Tick(q, 0.06); m.Moan(T + 0.5, 0.08, 90, 60, 4); break;   // sperm whale clicks
                case "a4_titanic": m.Hit(T + 0.9, 0.12); m.Moan(T + 0.4, 0.09, 130, 70, 4.5); break;
                case "a4_abyss": m.Riser(T + 1.6, 1.4, 0.1); m.SubDrop(T + 1.6, 0.3); m.Creak(T + 3.5, 1.1); m.Pulse(T + 2, sEnd, 50, 0.18, 2); break;
                case "a4_floor": m.Moan(T + 5.2, 0.05, 160, 100, 3); break;
                case "a4_edge": m.Pulse(T, sEnd + 0.5, 70, 0.2, 2); break;
                case "a4_hadal": m.Hit(T + 2.0, 0.14); m.Creak(T + 1.2, 1.2); m.Creak(T + 4.6, 1.0); break;
                case "a4_snail": m.Creak(T + 9.0, 1.1); break;
                case "a4_crack": m.Pulse(T, sEnd, 76, 0.2, 3); m.Creak(T + 1.0, 1.3); m.Creak(T + 4.0, 1.3); break;
                case "a4_amphipods": m.Hit(T + 1.2, 0.1); for (double q = T + 1.5; q < sEnd - 0.5; q += 0.23) m.Tick(q, 0.025); break;   // skittering
                case "a4_everest": m.BedDip(T, T + 0.3, sEnd - 0.4, 0.6, 0.6); break;
                case "a4_end": m.Bubbles(T + 1, 6, 30, 0.04); break;
            }
        }
        m.BedDip(dur - 5.0, dur - 0.3, dur, 0.01, 0.0);

        for (int k = 0; k < cueT.Length; k++)
        {
            double t = cueT[k];
            switch (cueN[k])
            {
                case "slam": m.Whoosh(t - 0.12, 0.35, 0.09); m.Hit(t, 0.28); m.Tom(t, 0.18, 55); break;
                case "boom": m.Riser(t, 0.9, 0.08); m.Boom(t, 0.42); m.Tom(t, 0.3, 42); break;
                case "hit": m.Hit(t, 0.26); m.Tom(t, 0.2, 65); break;
                case "whoosh": m.Whoosh(t + 0.1, 0.9, 0.2); m.Bubbles(t, 1.5, 24, 0.06); break;
                case "pop": m.Pop(t, 0.08); break;
                case "glitch": m.Glitch(t, 0.04); m.Hit(t, 0.2); m.SubDrop(t, 0.25); break;
                case "drop": m.BedDip(t - 0.1, t + 0.15, t + 1.8, 1.2, 0.12); m.SubDrop(t, 0.35); break;
                case "shimmer": { int q = 0; foreach (var n in new[] { 74, 77, 81, 84, 89 }) { m.Bell(t + 0.08 * q, n, 0.02, 1.4, -0.6 + 0.3 * q, true); q++; } } break;
                case "sonar": m.Sonar(t, 0.06); break;
                case "creak": m.Creak(t, 1.0); break;
                case "moan": m.Moan(t - 0.3, 0.09, 200, 100, 3.5); break;
            }
        }
        for (int i = 0; i < N; i++)
            if (caps[i].StartsWith("#"))
            {
                double ct = AbScore.SlamTime(i, ls, cueT, cueN, cueL);
                for (int k = 0; k < 9; k++) m.Tick(ct + 0.05 + k * 0.075 * (1 + k * 0.08), 0.07);
                m.Ding(ct + 0.78, 0.04);
            }
        for (int i = 0; i < N; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 10.0);
    }
}
