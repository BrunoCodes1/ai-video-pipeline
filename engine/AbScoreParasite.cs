using System;
using System.Collections.Generic;

// Ep6 score. The music follows the story's mood line by line: warm water, unease, creeping clicks and heartbeat,
// rising dread, horror hits, a drum chase, hollow aftermath, sorrow, and hard silence before the worst moments.
public static class AbScoreParasite
{
    static int[] C(params int[] n) { return n; }

    static void Chords(AabeMix m, double s0, double s1, double len, double amp, double bright, double fade, params int[][] chords)
    {
        int i = 0;
        for (double t = s0; t < s1 - 0.2; t += len, i++) m.Pad(Math.Max(0, t - fade * 0.5), Math.Min(s1 + fade * 0.6, t + len + fade * 0.5), chords[i % chords.Length], amp, bright, fade, fade);
    }

    static void Mood(AabeMix m, string mood, double s0, double s1, int seed)
    {
        var r = new Random(900 + seed);
        double d = s1 - s0;
        switch (mood)
        {
            case "calm":
                Chords(m, s0, s1, 6.5, 0.19, 0.34, 1.8, C(50, 57, 62, 66, 69), C(47, 54, 59, 62, 66), C(43, 50, 55, 59, 62));
                m.Shimmer(s0, s1, C(62, 66, 69, 73, 76), 0.012, 1.0); m.Drone(s0, s1, 38, 0.07, 2, 1.5);
                for (double a = s0 + 1.5; a < s1 - 1; a += 3.5 + 3 * r.NextDouble()) m.Bubbles(a, 0.8, 6, 0.03);
                break;
            case "wonder":
                Chords(m, s0, s1, 6, 0.18, 0.42, 1.6, C(48, 55, 64, 66, 71), C(50, 57, 62, 66, 73), C(45, 52, 61, 64, 68));
                m.Shimmer(s0, s1, C(64, 66, 71, 73, 78), 0.016, 1.6); m.Sparkles(s0 + 0.5, s1, C(52, 55, 59, 62, 66), 0.012, 0.7); m.Drone(s0, s1, 36, 0.06, 1.5, 1.5);
                break;
            case "unease":
                Chords(m, s0, s1, 7, 0.16, 0.18, 2.0, C(45, 52, 53, 59, 60), C(44, 51, 52, 58, 59));
                m.Drone(s0, s1, 33, 0.11, 1.5, 1.2); m.Drone(s0, s1, 34, 0.03, 3, 1.2);
                for (double a = s0 + 1.8; a < s1 - 1.5; a += 4 + 3 * r.NextDouble()) m.Creak(a, 0.7);
                break;
            case "creeping":
                Chords(m, s0, s1, 8, 0.13, 0.08, 2.0, C(40, 41, 47, 52), C(39, 40, 46, 51));
                m.Drone(s0, s1, 28, 0.15, 1.5, 1.2); m.Pulse(s0 + 0.4, s1 - 0.2, 56, 0.20, 1.5);
                for (double a = s0 + 0.8; a < s1 - 0.5; a += 0.9 + 2.2 * r.NextDouble()) { if (r.NextDouble() < 0.7) m.Click(a, 0.045, r.NextDouble() * 1.6 - 0.8); else m.Skitter(a, 0.5, 0.05); }
                break;
            case "dread":
                Chords(m, s0, s1, 6, 0.17, 0.12, 1.6, C(38, 44, 45, 50), C(37, 43, 44, 49));
                m.Rumble(s0, s1, 0.05, 0.20); m.Drone(s0, s1, 26, 0.14, 1.2, 1.0); m.Drone(s0, s1, 27, 0.05, 2.5, 1.0);
                m.Tension(s0 + 0.5, s1, 74, 0.030);
                for (double a = s0 + 0.5, step = 1.15; a < s1 - 0.3; a += step, step = Math.Max(0.55, step * 0.93)) m.Heart(a, 0.20);
                break;
            case "horror":
                m.Boom(s0 + 0.02, 0.34);
                Chords(m, s0, s1, 4.5, 0.20, 0.55, 0.5, C(38, 39, 44, 45, 51), C(36, 37, 42, 43, 49));
                m.Tension(s0, s1, 80, 0.045); m.Drone(s0, s1, 25, 0.17, 0.2, 0.8);
                m.Drums(s0 + 0.6, s1 - 0.4, 72, 0.15, 1.5); m.Growl(s0 + 1.2, Math.Min(4.5, Math.Max(1.5, d - 2)), 0.10, -0.7, 0.7);
                break;
            case "chase":
                Chords(m, s0, s1, 1.8, 0.18, 0.5, 0.25, C(45, 52, 57, 60), C(46, 53, 58, 62), C(48, 55, 60, 63), C(46, 53, 58, 62));
                m.Drums(s0, s1, 134, 0.24, 1.0); m.Pulse(s0, s1, 134, 0.14, 0.8); m.Drone(s0, s1, 33, 0.10, 0.5, 0.6); m.Tension(s0 + d * 0.45, s1, 76, 0.035);
                break;
            case "hollow":
                m.Drone(s0, s1, 31, 0.12, 2.0, 1.5);
                Chords(m, s0, s1, 9, 0.10, 0.05, 3.0, C(43, 50, 55), C(41, 48, 53));
                for (double a = s0 + 1.0; a < s1 - 2.5; a += 6.5 + 3 * r.NextDouble()) m.Moan(a, 0.045, 230 - 40 * r.NextDouble(), 120, 3.4);
                break;
            case "sorrow":
                Chords(m, s0, s1, 4.6, 0.19, 0.24, 1.4, C(57, 60, 64, 69), C(55, 59, 62, 67), C(53, 57, 60, 65), C(52, 56, 59, 64));
                m.Drone(s0, s1, 33, 0.08, 1.5, 1.5);
                {
                    int[] mel = { 81, 79, 76, 77, 74, 72, 76, 71 }; int k = 0;
                    for (double a = s0 + 0.9; a < s1 - 1; a += 2.3, k++) m.Bell(a, mel[k % mel.Length], 0.022, 1.8, -0.4 + 0.1 * (k % 8), false);
                }
                break;
            default:   // silence: only a far drone and a slow heart
                m.Drone(s0, s1, 24, 0.035, 0.4, 0.4);
                for (double a = s0 + 0.35; a < s1 - 0.5; a += 1.25) m.Heart(a, 0.17);
                break;
        }
    }

    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, string[] moods,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        int N = ls.Length;
        // ---- one musical block per run of the same mood
        var starts = new List<double>(); var names = new List<string>();
        for (int i = 0; i < N; i++) if (i == 0 || moods[i] != moods[i - 1]) { starts.Add(i == 0 ? 0 : Math.Max(0, voFiles[i] == null ? le[i - 1] + 0.15 : ls[i] - 0.35)); names.Add(moods[i]); }
        for (int k = 0; k < starts.Count; k++)
        {
            double s0 = starts[k], s1 = k + 1 < starts.Count ? starts[k + 1] : dur;
            bool nextCut = k + 1 < names.Count && (names[k + 1] == "silence" || names[k + 1] == "horror");
            Mood(m, names[k], s0, s1 + (nextCut ? 0 : 0.8), k);
            if (names[k] == "horror" && s0 > 3) m.Riser(s0, 2.2, 0.10);
            if (names[k] == "silence" && s0 > 0.5) m.Boom(s0, 0.16);
        }
        // ---- held breaths: a riser into whatever follows each mid-story pause
        for (int i = 1; i < N - 1; i++) if (voFiles[i] == null && moods[i] != "silence") { m.BedDip(ls[i] - 0.1, ls[i] + 0.3, le[i], 0.5, 0.35); m.Riser(le[i] + 0.35, Math.Min(2.0, le[i] - ls[i] + 0.3), 0.09); }
        // ---- scene sounds
        for (int i = 0; i < N; i++)
        {
            if (i > 0 && scn[i - 1] == scn[i]) continue;
            double T = shotT[i]; string s = scn[i];
            int j = i; while (j + 1 < N && scn[j + 1] == s) j++;
            double end = j + 1 < N ? shotT[j + 1] : dur;
            if (i > 0)
            {
                if (s == "p6_crab" || s == "p6_deep" || s == "p6_arctic" || s == "p6_abyss" || s == "p7_hunt" || s == "p7_drift") { m.Whoosh(T, 1.8, 0.16); m.Bubbles(T - 0.7, 1.9, 60, 0.05); m.SubDrop(T - 0.2, 0.18); }
                else m.Whoosh(T, 0.9, 0.055);
            }
            switch (s)
            {
                case "p7_open": m.Heart(0.2, 0.26); m.Heart(1.4, 0.28); m.Squelch(0.6, 0.18); m.Skitter(1.6, 1.4, 0.1); break;
                case "p7_hunt": m.Rumble(T, end, 0.02, 0.05); for (double q = T + 1; q < end - 1; q += 3.2) m.Sonar(q, 0.014); break;
                case "p7_reef": m.Waves(T, end, 0.028); m.Bubbles(T + 1, 5, 24, 0.035); break;
                case "p7_dusk": m.Waves(T, end, 0.018); m.Breath(T, end, 0.03, 3.4); break;
                case "p7_gills": m.Breath(T, end, 0.035, 2.2); break;
                case "p7_inside": m.Breath(T, end, 0.06, 2.6); for (double q = T + 1; q < end - 1; q += 1.3) m.Heart(q, 0.14); break;
                case "p7_change": for (double q = T + 1, step = 1.0; q < end - 0.5; q += step, step = Math.Max(0.4, step * 0.9)) m.Heart(q, 0.19); break;
                case "p7_crawl": for (double q = T + 0.6; q < end - 1; q += 1.1) m.Skitter(q, 0.45, 0.075); m.Breath(T, end, 0.035, 2.2); break;
                case "p7_clamp": m.Breath(T, end, 0.045, 1.7); for (double q = Cue(cueT, cueN, cueL, i, j, "squelch", T + 4) + 0.6; q < end - 0.6; q += 0.85) m.Heart(q, 0.2); break;
                case "p7_wither": for (double q = T + 0.4, step = 1.0; q < end - 1.2; q += step, step += 0.14) m.Heart(q, 0.2); break;
                case "p7_replace": m.Breath(T, end, 0.03, 3.0); break;
                case "p7_eat": m.Waves(T, end, 0.02); m.Click(Cue(cueT, cueN, cueL, i, j, "squelch", T + 5) + 0.35, 0.09, 0.1); break;
                case "p7_nights": m.Waves(T, end, 0.03); for (double q = T + 1.6; q < end - 1; q += 3.2) { m.Bell(q, 69, 0.02, 2.2, -0.3, false); m.Bell(q + 1.6, 64, 0.02, 2.2, 0.3, false); } break;
                case "p7_brood": for (double q = T + 1, step = 1.2; q < end - 0.5; q += step, step = Math.Max(0.45, step * 0.9)) { m.Heart(q, 0.17); m.Skitter(q + 0.3, 0.25, 0.045); } break;
                case "p7_release": { double ts = Cue(cueT, cueN, cueL, i, j, "sonar", T + 1.6); m.Bubbles(ts, Math.Max(1, end - ts - 0.5), 150, 0.055); m.Skitter(ts, Math.Max(1, end - ts - 1), 0.09); break; }
                case "p7_drift": m.Rumble(T, end, 0.02, 0.05); for (double q = T + 1.5; q < end - 1; q += 2.6) m.Sonar(q, 0.016); break;
                case "p7_end": m.Waves(T, end, 0.02); break;
                case "p6_open": m.Heart(0.5, 0.24); m.Heart(1.7, 0.27); m.Skitter(ls[i + 2] - 0.3, 1.6, 0.12); break;
                case "p6_reef": m.Waves(T, end, 0.025); break;
                case "p6_gill": m.Breath(T, end, 0.03, 2.2); break;
                case "p6_clamp": m.Breath(T, end, 0.04, 1.8); break;
                case "p6_marsh": m.Waves(T, end, 0.032); m.Bubbles(T + 2, 3, 12, 0.03); break;
                case "p6_brain": for (double q = T + 1, step = 0.95; q < end - 0.4; q += step, step = Math.Max(0.32, step * 0.87)) m.Heart(q, 0.18); break;
                case "p6_flash": for (double q = T + 0.5; q < end - 0.4; q += 0.55) m.Whoosh(q, 0.25, 0.06); break;
                case "p6_strike": { double tb = Cue(cueT, cueN, cueL, i, j, "boom", T + 3); m.Splash(tb + 0.04, 0.55); m.Wings(tb + 0.4, 1.6, 0.18); break; }
                case "p6_land": m.Skitter(T + 3.0, 2.4, 0.07); break;
                case "p6_roots": for (double q = T + 1; q < end - 1; q += 0.9) m.Squelch(q, 0.07); break;
                case "p6_care": for (double q = ls[i + 1] + 0.5; q < ls[j] - 0.6; q += 0.7) m.Click(q, 0.06, Math.Sin(q * 3) * 0.6); break;
                case "p6_release": m.Bubbles(T + 3.2, Math.Max(1, end - T - 3.2), 90, 0.05); break;
                case "p6_hollow": for (double q = T + 2; q < end - 0.4; q += 0.55) { m.Squelch(q, 0.09); m.Click(q + 0.25, 0.05, -0.4); } break;
                case "p6_arctic": m.Rumble(T, end, 0.03, 0.08); for (double q = T + 1.2; q < end - 2; q += 4.3) m.Creak(q, 1.1); m.Moan(T + 3.0, 0.06, 150, 85, 4.5); break;
                case "p6_latch": m.Breath(T, end, 0.025, 3.2); break;
                case "p6_blind": m.Moan(T + 2.0, 0.055, 200, 100, 4.0); m.BedDip(end - 3.0, end - 1.0, end, 0.6, 0.12); break;
                case "p6_abyss": for (double q = T + 3.5; q < end - 1.5; q += 3.4) m.Sonar(q, 0.022); break;
                case "p6_lure": { int k2 = 0; for (double q = T + 1.0; q < end - 2.5; q += 0.75, k2++) m.Bell(q, 84 + (k2 % 4) * 2, 0.007 + 0.0016 * k2, 1.2, Math.Sin(k2) * 0.6, true); break; }
                case "p6_bite": m.BedDip(T, T + 0.15, T + 1.6, 0.8, 0.08); break;
                case "p6_fuse":
                {
                    // two hearts, out of step at first, slowly becoming one
                    double join = ls[Math.Min(j, i + 2)];
                    for (double q = T + 1.0; q < end - 1.0; q += 1.15) { double off = 0.56 * Math.Max(0, 1 - (q - T) / Math.Max(1, join - T)); m.Heart(q, 0.22); if (off > 0.03) m.Heart(q + off, 0.12); }
                    break;
                }
                case "p6_end": m.Waves(T, end, 0.02); break;
            }
        }
        // ---- action sounds, one per shot, from the same table that drives the pictures
        for (int i = 0; i < N; i++)
        {
            if ((i > 0 && scn[i - 1] == scn[i]) || !scn[i].StartsWith("p7_")) continue;
            int j = i; while (j + 1 < N && scn[j + 1] == scn[i]) j++;
            double T = shotT[i], end = j + 1 < N ? shotT[j + 1] : dur;
            int first = i, last = j;
            var list = Ab.ShotList(scn[i], k => ls[Math.Min(last, first + k)] - T, (n, f) => Cue(cueT, cueN, cueL, first, last, n, T + f) - T, end - T);
            foreach (var sh in list)
            {
                double at = T + Math.Max(0, sh.at);
                if (sh.at > 0.3 && sh.kind != "x") m.Whoosh(at, 0.28, 0.035);   // every cut has a little air
                switch (sh.sfx)
                {
                    case "chomp": m.Hit(at + 0.05, 0.2); m.Squelch(at + 0.12, 0.2); m.Bubbles(at + 0.1, 0.7, 14, 0.05); break;
                    case "gasp": m.Whoosh(at + 0.02, 0.35, 0.12); m.Bubbles(at + 0.05, 0.6, 18, 0.045); break;
                    case "sting": m.Bell(at, 85, 0.03, 0.9, -0.2, true); m.Bell(at + 0.01, 86, 0.026, 0.9, 0.2, true); break;
                    case "boom": m.Boom(at, 0.26); break;
                    case "thud": m.Tom(at, 0.26, 55); break;
                    case "pop": m.Pop(at, 0.09); break;
                    case "whoosh": m.Whoosh(at + 0.1, 0.6, 0.11); break;
                    case "shake": for (int q = 0; q < 6; q++) { m.Whoosh(at + 0.1 + q * 0.28, 0.2, 0.09); } m.Bubbles(at + 0.1, 1.6, 30, 0.05); break;
                }
            }
        }
        // ---- word cues
        for (int k = 0; k < cueT.Length; k++)
        {
            double t = cueT[k];
            switch (cueN[k])
            {
                case "slam": m.Whoosh(t - 0.12, 0.35, 0.09); m.Hit(t, 0.28); m.Tom(t, 0.18, 55); break;
                case "boom": m.Riser(t, 0.9, 0.08); m.Boom(t, 0.42); m.Tom(t, 0.3, 42); break;
                case "hit": m.Hit(t, 0.28); m.Tom(t, 0.22, 65); break;
                case "drop": m.BedDip(t - 0.1, t + 0.15, t + 1.8, 1.2, 0.15); m.SubDrop(t, 0.32); break;
                case "shimmer": { int q = 0; foreach (var n in new[] { 73, 76, 79, 82, 88 }) { m.Bell(t + 0.08 * q, n, 0.018, 1.4, -0.6 + 0.3 * q, true); q++; } } break;
                case "sonar": m.Sonar(t, 0.05); break;
                case "creak": m.Creak(t, 1.0); break;
                case "squelch": m.Squelch(t, 0.24); break;
                case "skitter": m.Skitter(t, 1.2, 0.12); break;
                case "pop": m.Pop(t, 0.08); break;
            }
        }
        m.BedDip(dur - 4.0, dur - 0.3, dur, 0.01, 0.0);
        // ---- the voice: closer and quieter when creeping, bigger in horror, more room in the empty places
        for (int i = 0; i < N; i++)
        {
            if (string.IsNullOrEmpty(voFiles[i])) continue;
            string md = moods[i];
            double gain = md == "creeping" ? 0.92 : md == "horror" || md == "chase" ? 1.08 : md == "sorrow" ? 0.94 : 1.0;
            double rev = md == "hollow" || md == "sorrow" ? 0.15 : md == "dread" || md == "horror" ? 0.11 : 0.05;
            m.AddVoice(voFiles[i], ls[i], gain, rev);
        }
        m.Render(outPath, 9.0);
    }

    static double Cue(double[] t, string[] n, int[] l, int a, int b, string name, double fallback)
    {
        for (int i = 0; i < t.Length; i++) if (l[i] >= a && l[i] <= b && n[i] == name) return t[i];
        return fallback;
    }
}
