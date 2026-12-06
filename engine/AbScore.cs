using System;
using System.Collections.Generic;

// Full-episode score + SFX. Most SFX come from word-timed cues in the script ({boom}, {slam}, ...).
public static class AbScore
{
    class Mood { public int[][] Chords; public double Len, PadAmp, Bright, Pulse, PulseAmp, Shimmer, Sparkle, Drums; public int Drone; public int[] Scale; }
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

        var moods = new Mood[7];
        moods[0] = new Mood { Chords = new[] { C(50, 57, 62, 64, 69), C(47, 54, 59, 62, 66), C(43, 50, 55, 59, 64), C(45, 52, 57, 61, 64) }, Len = 7, PadAmp = 0.26, Bright = 0.45, Pulse = 62, PulseAmp = 0.15, Shimmer = 0.02, Sparkle = 0.6, Drone = 38, Scale = C(62, 64, 66, 69, 71) };
        moods[1] = new Mood { Chords = new[] { C(45, 52, 59, 60, 64), C(41, 48, 57, 60, 64), C(48, 55, 59, 62, 64), C(43, 50, 57, 59, 62) }, Len = 8, PadAmp = 0.22, Bright = 0.4, Pulse = 0, Shimmer = 0.022, Sparkle = 0.5, Drone = 33, Drums = 0.10, Scale = C(57, 60, 62, 64, 67) };
        moods[2] = new Mood { Chords = new[] { C(40, 47, 56, 59, 63), C(37, 44, 52, 56, 59), C(45, 52, 56, 61, 64), C(47, 54, 59, 63, 66) }, Len = 7, PadAmp = 0.24, Bright = 0.55, Pulse = 64, PulseAmp = 0.12, Shimmer = 0.02, Sparkle = 0.9, Drone = 40, Scale = C(64, 66, 68, 71, 73) };
        moods[3] = new Mood { Chords = new[] { C(38, 50, 53, 57, 62), C(46, 50, 53, 58, 62), C(43, 50, 55, 58, 62), C(45, 49, 52, 57, 61) }, Len = 7, PadAmp = 0.25, Bright = 0.38, Pulse = 0, Shimmer = 0.016, Sparkle = 0.35, Drone = 38, Drums = 0.13, Scale = C(62, 65, 67, 69, 72) };
        moods[4] = new Mood { Chords = new[] { C(42, 49, 54, 57, 61), C(38, 45, 50, 54, 57), C(45, 52, 57, 61, 64), C(40, 47, 52, 56, 59) }, Len = 10, PadAmp = 0.24, Bright = 0.32, Pulse = 0, Shimmer = 0.025, Sparkle = 0.3, Drone = 30, Scale = C(66, 69, 71, 73, 76) };
        moods[5] = new Mood { Chords = new[] { C(36, 48, 51, 55, 60), C(44, 48, 51, 56, 60), C(41, 48, 53, 56, 60), C(43, 47, 50, 55, 62) }, Len = 6, PadAmp = 0.25, Bright = 0.42, Pulse = 84, PulseAmp = 0.12, Shimmer = 0.014, Sparkle = 0.25, Drone = 36, Drums = 0.15, Scale = C(60, 63, 65, 67, 70) };
        moods[6] = new Mood { Chords = new[] { C(38, 50, 54, 57, 62), C(45, 52, 57, 61, 64), C(47, 54, 59, 62, 66), C(43, 50, 55, 59, 62) }, Len = 7, PadAmp = 0.28, Bright = 0.5, Pulse = 66, PulseAmp = 0.12, Shimmer = 0.022, Sparkle = 0.6, Drone = 38, Drums = 0.09, Scale = C(62, 64, 66, 69, 71) };

        Func<string, double> First = name => { for (int i = 0; i < N; i++) if (scn[i] == name) return shotT[i]; return -1; };
        Func<string, int> FirstIdx = name => { for (int i = 0; i < N; i++) if (scn[i] == name) return i; return -1; };

        // ---- cold open ----
        double reveal = First("reveal"), silence = First("dot_doubt"), sting = First("sting");
        var m0 = moods[0]; double c0end = chStart[1];
        m.Drone(0, c0end + 1.5, m0.Drone, 0.10, 3.0, 2.0);
        m.Shimmer(0.3, c0end, m0.Scale, 0.020, 0.7);
        m.Sparkles(0.5, silence, m0.Scale, 0.035, 0.35);
        m.Pad(0.0, reveal + 1.5, C(50, 57, 64), 0.10, 0.05, 3.0, 1.5);
        m.BedDip(silence, silence + 0.25, reveal - 0.2, 0.2, 0.04);
        m.Riser(reveal, 1.7, 0.22); m.Boom(reveal, 0.5); m.Whoosh(reveal - 0.05, 1.2, 0.30); m.Tom(reveal, 0.35, 55);
        ChordRun(m, reveal, sting + 0.5, m0);
        m.Sparkles(reveal + 0.5, sting, m0.Scale, 0.03, 0.6);
        m.Drums(reveal + 2.0, sting, 76, 0.12, 3.0);
        m.BedDip(sting - 0.3, sting + 0.5, c0end, 0.3, 0.5);
        m.Whoosh(sting - 0.1, 0.9, 0.2);
        int b = 0; foreach (var n in new[] { 62, 69, 74, 78, 81 }) { m.Bell(sting + 0.2 + 0.16 * b, n, 0.06, 2.2, -0.5 + 0.25 * b, true); b++; }

        // ---- chapters ----
        for (int c = 1; c <= 6; c++)
        {
            var md = moods[c];
            double s0 = chStart[c], s1 = c < 6 ? chStart[c + 1] + 1.0 : dur;
            m.Drone(s0, s1, md.Drone, 0.09, 2.0, 1.5);
            ChordRun(m, s0 + 0.6, s1, md);
            m.Shimmer(s0 + 0.5, s1 - 0.5, md.Scale, md.Shimmer, 0.6);
            m.Sparkles(s0 + 1.0, s1 - 1.0, md.Scale, 0.026, md.Sparkle);
            if (md.Pulse > 0) m.Pulse(s0 + 6, s1 - 1, md.Pulse, md.PulseAmp, 5);
            if (md.Drums > 0) m.Drums(s0 + 8, s1 - 1.5, c == 5 ? 88 : 72, md.Drums, 6);
        }

        // ---- structure: chapter cards and scene changes ----
        for (int i = 0; i < N; i++)
        {
            bool first = i == 0 || scn[i - 1] != scn[i];
            double T = shotT[i];
            string s = scn[i];
            if (s == "ch_card") { m.Riser(T + 0.3, 0.9, 0.12); m.Whoosh(T + 0.1, 0.9, 0.26); m.Boom(T + 0.32, 0.32); m.Tom(T + 0.32, 0.3, 60); m.Bell(T + 0.4, 74 + 2 * chap[i] % 5, 0.05, 2.0, 0, true); continue; }
            if (first && i > 0 && scn[i - 1] != "ch_card" && s != "reveal" && s != "dot_doubt" && s != "sting" && s != "endscreen") m.Whoosh(T + 0.12, 0.7, 0.14);
            if (s == "twist" && first) { m.BedDip(T - 1.0, T - 0.05, T + 0.4, 0.4, 0.1); m.Riser(T, 1.0, 0.16); m.Boom(T, 0.45); m.Glitch(T + 0.02, 0.25); }
            if (s == "mass" && first) { m.Whoosh(ls[i] + 2.7, 1.6, 0.18); m.Hit(ls[i] + 3.6, 0.3); }
            if (s == "outro" && first) m.Whoosh(ls[i] + 2.4, 2.5, 0.25);
            if (s == "endscreen") m.BedDip(dur - 4.0, dur - 0.2, dur, 0.01, 0.0);
            // count-up captions: ticks + ding
            if (caps[i].StartsWith("#"))
            {
                double ct = SlamTime(i, ls, cueT, cueN, cueL);
                for (int k = 0; k < 9; k++) m.Tick(ct + 0.05 + k * 0.075 * (1 + k * 0.08), 0.08);
                m.Ding(ct + 0.78, 0.05);
            }
        }

        // ---- word-timed cues ----
        for (int k = 0; k < cueT.Length; k++)
        {
            double t = cueT[k];
            switch (cueN[k])
            {
                case "slam": m.Whoosh(t - 0.12, 0.35, 0.10); m.Hit(t, 0.32); break;
                case "boom": m.Riser(t, 0.9, 0.08); m.Boom(t, 0.42); m.Tom(t, 0.3, 50); break;
                case "hit": m.Hit(t, 0.28); m.Tom(t, 0.2, 80); break;
                case "whoosh": m.Whoosh(t + 0.1, 0.9, 0.22); break;
                case "ding": m.Ding(t, 0.05); break;
                case "pop": m.Pop(t, 0.10); break;
                case "glitch": m.Glitch(t, 0.05); m.Hit(t, 0.12); break;
                case "riser": m.Riser(t + 1.4, 1.4, 0.13); m.Hit(t + 1.4, 0.18); break;
                case "drop": m.BedDip(t - 0.1, t + 0.15, t + 1.8, 1.2, 0.15); m.SubDrop(t, 0.35); break;
                case "bell": m.Bell(t, 74, 0.07, 2.2, 0, true); m.Bell(t + 0.12, 81, 0.04, 2.0, 0.3, true); break;
                case "shimmer": { int q = 0; foreach (var n in new[] { 74, 78, 81, 86, 90 }) { m.Bell(t + 0.07 * q, n, 0.025, 1.2, -0.6 + 0.3 * q, true); q++; } } break;
            }
        }

        for (int i = 0; i < N; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 10.0);
    }

    public static double SlamTime(int i, double[] ls, double[] cueT, string[] cueN, int[] cueL)
    {
        for (int k = 0; k < cueT.Length; k++) if (cueL[k] == i && cueN[k] == "slam") return cueT[k];
        return ls[i] + 0.15;
    }

    static void ChordRun(AabeMix m, double s0, double s1, Mood md)
    {
        double t = s0; int ci = 0;
        while (t < s1)
        {
            double e = Math.Min(s1, t + md.Len + 0.8);
            m.Pad(t - 0.8, e, md.Chords[ci % md.Chords.Length], md.PadAmp, md.Bright + 0.08 * (ci % 2), 1.6, 1.6);
            t += md.Len; ci++;
        }
    }
}
