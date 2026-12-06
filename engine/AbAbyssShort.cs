using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 04 Short v2 (1080x1920): ominous first-person sink that ends on a cliffhanger. One scene, "s4_dark_dive",
// cut into segments by narration line. The thing in the mud is never shown clearly.
public static partial class Ab
{
    // lamp darkness for a portrait frame (the landscape mask turned 90 degrees)
    static void DarkAroundTall(Graphics g, double cx, double cy)
    {
        var st = g.Save();
        g.TranslateTransform(F(cx), F(cy)); g.RotateTransform(90); g.TranslateTransform(F(-cx), F(-cy));
        DarkAround(g, cx, cy);
        g.Restore(st);
    }

    static void ShortDark(Graphics g, Ctx c)
    {
        double t = c.t, lt = c.lt;
        int seg = 0; var start = new double[10];
        for (int k = 0; k < 9; k++) start[k] = c.L(k) - (k == 0 ? c.L(0) : 0.28);
        for (int k = 0; k < 9; k++) if (lt >= start[k]) seg = k;
        double s0 = start[seg], s1 = seg < 8 ? start[seg + 1] : c.Dur, u = lt - s0, p = C01(u / Math.Max(0.1, s1 - s0));

        double[] d0 = { 150, 260, 960, 1700, 1950, 3950, 8150, 10780, 10935 };
        double[] d1 = { 240, 900, 1080, 1950, 2200, 4200, 8420, 10935, 10935 };
        double d = Mix(d0[seg], d1[seg], p);
        bool lamp = seg >= 3;
        var v = new DView { d = d, pitch = seg == 0 ? -0.05 : seg == 7 || seg == 8 ? -0.4 : 0.05, sink = seg >= 7 ? 0.08 : seg == 1 ? 2.2 : 0.7, lamp = lamp ? 1 : 0, lampY = seg >= 7 ? 0.62 : 0.46, lampR = 520, bio = seg == 2 ? 0.25 : 0 };
        Dive(g, t, v);
        Color w = WaterCol(d), shade = Lerp(w, Color.Black, 0.75);
        double lx = W * 0.5 + 90 * Math.Sin(t * 0.7) + 30 * Math.Sin(t * 1.9), ly = H * v.lampY + 60 * Math.Sin(t * 0.53);

        switch (seg)
        {
            case 0:   // something vast turning far below
                Blurred(g, 10, 0.95 * Lin(u, 0, 0.6), g2 => FarShark(g2, Mix(W * 1.5, W * 0.1, p), H * 0.66, 1900, -1, t, Color.FromArgb(0, 3, 10), 1));
                SoftEllipse(g, W * 0.5, H * 1.02, 900, 700, Color.Black, 1);
                break;
            case 1:   // the light goes, shapes follow you down
                SoftEllipse(g, W * 0.55, H * 0.3, 820, 720, Color.FromArgb(45, 135, 205), 0.75 * (1 - 0.65 * p));
                Blurred(g, 6, 0.9, g2 => FarShark(g2, Mix(-W * 0.4, W * 1.2, p), H * 0.34 - 200 * p, 760, 1, t, shade, 1));
                Blurred(g, 9, 0.7, g2 => FarShark(g2, Mix(W * 1.4, -W * 0.2, p), H * 0.74 - 500 * p, 1100, -1, t + 2, shade, 1));
                break;
            case 2:
            {
                double th = c.Cue("hit", c.E(2) - 0.8) - s0;
                GlowEyes(g, W * 0.7, H * 0.3, 70, 8, Color.FromArgb(120, 255, 200), u, th - 1.4, 9);
                GlowEyes(g, W * 0.24, H * 0.52, 96, 11, Color.FromArgb(255, 190, 90), u, th - 0.5, 9);
                GlowEyes(g, W * 0.76, H * 0.62, 60, 7, Color.FromArgb(150, 220, 255), u, th + 0.1, 9);
                GlowEyes(g, W * 0.46, H * 0.42, 280, 34, Color.FromArgb(255, 70, 45), u, th + 0.7, 9);
                break;
            }
            case 3:   // the clicking has a head attached to it
            {
                double x = Mix(W * 2.1, W * 1.15, EOut(p)), y = H * 0.46 + 40 * Math.Sin(t * 0.6);
                SpermWhale(g, x, y, 2300, -1, t, 0.75, w, 1);
                double hx = x - 2300 * 0.45;
                for (int q = 0; q < 5; q++) { double age = (u * 1.5 - q * 0.3) % 1.5; if (u * 1.5 - q * 0.3 < 0) continue; Ring(g, hx, y, 30 + age * 520, Color.FromArgb(170, 230, 255), 5 * (1 - age / 1.5), 0.55 * (1 - age / 1.5)); }
                break;
            }
            case 4:   // the eye fills the frame
            {
                double k = Lin(u, 0, (s1 - s0));
                GiantSquid(g, Mix(-W * 1.0, W * 1.25, k), H * 0.46 + 50 * Math.Sin(t), 2300, 1, t, 0.9, w, 1);
                break;
            }
            case 5:
                BigfinSquid(g, W * 0.54 - 40 * p, H * 0.31, Mix(1.35, 2.05, p), t, 0.9, w, Lin(u, 0.2, 1.6));
                break;
            case 6:   // the trench closes in; the last fish turns back
                Blurred(g, 8, 0.85, g2 => FarWalls(g2, d * 0.9 + 400, 250, Color.FromArgb(12, 24, 30)));
                TrenchWalls(g, t, v, d * 2.5, Mix(560, 430, p), 1);
                Snailfish(g, W * 0.5 + 40 * Math.Sin(t), Mix(H * 0.5, -H * 0.1, EIn(Lin(u, 1.6, s1 - s0))), 460, -1, t, 0.9, w, Lin(u, 0.2, 1.0));
                break;
            case 7:
            case 8:
            {
                double k = seg == 7 ? EOut(Lin(u, 0, 1.4)) : 1;
                double hy = Mix(H * 1.15, HorizonY(v) - 40, k);
                Seafloor(g, t, v, hy, seg == 7 ? u * 0.1 : 0.45, 0.75, 11);
                var r = new Random(6);
                for (int i = 0; i < 4; i++) { double x = W * (i % 2 == 0 ? 0.16 : 0.86) + 40 * r.NextDouble(), y = H * (0.6 + 0.07 * i); Rock(g, x, y, 40 + 30 * r.NextDouble(), LitAt(v, x, y), w, k, 90 + i); }
                for (int i = 0; i < 10; i++) { double ph = r.NextDouble() * 6.28, x = W * 0.5 + Math.Cos(t * 0.4 + ph) * (200 + 280 * r.NextDouble()), y = H * 0.66 + Math.Sin(t * 0.5 + ph) * 190; Amphipod(g, x, y, 40 + 30 * r.NextDouble(), 20 * Math.Sin(t + i), t + i, LitAt(v, x, y), w, k * 0.9); }
                // the thing at the edge of the light: pale, out of focus, never identified
                double crawl = seg == 7 ? Lin(u, 1.6, s1 - s0) : 1;
                double bx = W * 0.64 - 70 * crawl, by = H * 0.48;
                Blurred(g, 18, 0.85 * Lin(u + (seg == 8 ? 10 : 0), 1.6, 3.0), g2 => Unknown(g2, bx, by, t));
                lx = Mix(W * 0.2, W * 0.46, seg == 7 ? EInOut(Lin(u, 0.6, s1 - s0)) : 1); ly = H * 0.52;
                break;
            }
        }
        NearBokeh(g, t, lamp ? 1 : 0.5, v.sink);

        if (lamp)
        {
            double flick = 1;
            if (seg == 8) { double tb = c.Cue("hit", c.E(8) - 0.8, 1) - s0; if (u > tb - 0.1 && u < tb + 0.45) flick = Math.Sin(u * 70) > 0.1 ? 0 : 1; if (u > tb + 0.9) flick = 0; }
            DarkAroundTall(g, lx, ly);
            if (flick < 0.5) using (var br = new SolidBrush(Color.FromArgb(252, 0, 1, 3))) g.FillRectangle(br, -90, -90, W + 180, H + 180);
        }

        // lamp stutter at every cut
        double cut = Math.Min(Math.Abs(lt - s0), seg < 8 ? Math.Abs(s1 - lt) : 9);
        if (seg > 0 && cut < 0.16) using (var br = new SolidBrush(Color.FromArgb(B(255 * (1 - cut / 0.16)), 0, 0, 2))) g.FillRectangle(br, -90, -90, W + 180, H + 180);
        Helmet(g, 1);

        // ---- overlays: depth, hooks, the final question ----
        var nc = NoCam(g);
        double dead = c.Cue("hit", c.E(8) - 0.8, 1) + 0.9;
        if (lt < dead)
        {
            Txt(g, "DEPTH", 34, W / 2.0, H * 0.585, Color.FromArgb(170, 195, 215), 0.9, 0, Head, FontStyle.Bold, 4, Ink, 8);
            Txt(g, Math.Round(d).ToString("N0", Inv) + " M", 108, W / 2.0, H * 0.635, d > 6000 ? Color.FromArgb(255, 110, 90) : Color.White, 1, 0, Head, FontStyle.Bold, 9, Ink, 2);
        }
        g.Restore(nc);
        TopHook(g, "DON'T", "LOOK DOWN", 0.05, lt, 1 - Lin(lt, start[1] - 0.2, start[1]), Color.FromArgb(255, 62, 48));
        TopHook(g, "WHY ARE THERE", "EYES?", c.Cue("hit", c.E(2) - 0.8), lt, Lin(lt, c.Cue("hit", c.E(2) - 0.8), c.Cue("hit", c.E(2) - 0.8) + 0.1) * (1 - Lin(lt, start[3] - 0.2, start[3])), Color.FromArgb(255, 215, 40));
        TopHook(g, "NO FISH", "BELOW HERE", c.Cue("drop", c.E(6) - 0.8, 1), lt, Lin(lt, c.L(6) + 1.2, c.L(6) + 1.3) * (1 - Lin(lt, start[7] - 0.2, start[7])), Color.FromArgb(255, 215, 40));
        if (lt >= dead)
        {
            double e = lt - dead;
            TopHook(g, "WHAT IS", "DOWN THERE?", dead + 0.1, lt, Lin(e, 0.1, 0.3), Color.FromArgb(255, 62, 48));
            CtaFull(g, Lin(e, 0.5, 0.8) * (0.85 + 0.15 * Math.Sin(t * 7)));
        }
        if (lt < 0.35) using (var br = new SolidBrush(Color.FromArgb(B(255 * (1 - lt / 0.35)), 0, 0, 0))) g.FillRectangle(br, 0, 0, W, H);
    }

    // a pale, crumpled something half in the shadow: deliberately unreadable
    static void Unknown(Graphics g, double x, double y, double t)
    {
        var pts = new PointF[11];
        var r = new Random(8);
        for (int i = 0; i < 11; i++)
        {
            double an = i / 11.0 * 6.283, rr = 120 * (0.55 + 0.75 * r.NextDouble()) + 9 * Math.Sin(t * 1.3 + i);
            pts[i] = new PointF(F(x + Math.Cos(an) * rr * 1.35), F(y + Math.Sin(an) * rr * 0.62));
        }
        using (var br = new SolidBrush(Color.FromArgb(235, 226, 232, 228))) g.FillClosedCurve(br, pts, FillMode.Winding, 0.4f);
        using (var br = new SolidBrush(Color.FromArgb(150, 30, 34, 36))) { g.FillEllipse(br, F(x - 40), F(y - 30), 90, 50); g.FillEllipse(br, F(x + 55), F(y + 5), 60, 34); }
    }

    static void CtaFull(Graphics g, double b)
    {
        if (b <= 0.01) return;
        var nc = NoCam(g);
        using (var path = RoundRect(W / 2.0 - 410, H * 0.52 - 70, 820, 140, 70)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, path);
        Txt(g, "▶  WATCH THE FULL DIVE", 56, W / 2.0, H * 0.52, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 2);
        g.Restore(nc);
    }
}

// Ominous, layered score for the Short: sub drone and pressure rumble far back, heartbeat that speeds up,
// panned creature sounds that move across the stereo field, silence before the last line.
public static class AbScoreAbyssShort
{
    static int[] C(params int[] n) { return n; }

    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        double cliff = ls[8];
        // far layer
        m.Drone(0, cliff - 0.6, 26, 0.17, 1.0, 0.8);
        m.Drone(0, cliff - 0.6, 33, 0.07, 3.0, 0.8);
        m.Drone(ls[5], cliff - 0.6, 27, 0.06, 4.0, 0.8);       // a half step against the root: unease
        int[][] chords = { C(38, 45, 50, 53), C(37, 44, 49, 52), C(36, 43, 48, 51), C(35, 41, 46, 50) };
        for (int i = 0; i * 8.0 < cliff - 2; i++) m.Pad(Math.Max(0, i * 8.0 - 0.5), Math.Min(cliff - 0.6, i * 8.0 + 8.6), chords[i % 4], 0.17, 0.1, 2.0, 2.0);
        m.Rumble(0, cliff - 0.5, 0.05, 0.16);
        m.Breath(0.2, ls[7], 0.034, 3.2);
        m.Breath(ls[7], cliff - 0.4, 0.05, 1.9);                // breathing faster near the end
        // heartbeat accelerates with depth
        for (double q = ls[2]; q < cliff - 0.7; )
        {
            double k = (q - ls[2]) / Math.Max(1, cliff - ls[2]);
            m.Heart(q, 0.16 + 0.2 * k);
            q += 1.15 - 0.62 * k;
        }
        // moments
        m.Bubbles(0.1, 2.0, 26, 0.05);
        m.Growl(0.4, 3.0, 0.09, -0.8, 0.6);
        m.Whoosh(ls[1] + 0.4, 1.6, 0.14);
        for (double q = ls[2] + 2.0; q < le[2]; q += 0.62) m.Bell(q, 86, 0.012, 1.1, Math.Sin(q * 7) * 0.8, true);
        // whale click trains, speeding up and moving closer
        for (double q = ls[3] - 0.2, step = 0.55; q < le[3] + 0.4; q += step, step = Math.Max(0.09, step * 0.88))
            m.Click(q, 0.10 + 0.14 * Ab.C01((q - ls[3]) / 4), -0.7 + 1.4 * Ab.C01((q - ls[3]) / 5));
        m.Growl(ls[4], 3.6, 0.16, 0.9, -0.9);
        for (int i = 0; i < 6; i++) m.Click(ls[4] + 1.2 + i * 0.11, 0.07, -0.5);
        m.Moan(ls[5] + 0.5, 0.11, 130, 60, 4.0);
        m.Creak(ls[5] + 1.5, 1.4);
        m.Creak(ls[6] + 0.3, 1.6); m.Creak(ls[6] + 2.2, 1.4);
        m.Sonar(ls[7] + 0.2, 0.07);
        m.Growl(ls[7] + 1.6, 3.0, 0.10, -0.9, 0.9);
        m.Riser(cliff - 0.55, 3.4, 0.17);
        // the drop into silence, then the cliffhanger
        for (int i = 1; i < 9; i++) { double T = ls[i] - 0.28; m.Hit(T, 0.14); m.Whoosh(T, 0.35, 0.07); }
        for (int k = 0; k < cueT.Length; k++)
        {
            double t = cueT[k];
            switch (cueN[k])
            {
                case "boom": m.Boom(t, 0.5); m.Tom(t, 0.35, 40); m.SubDrop(t, 0.3); break;
                case "hit": m.Hit(t, 0.35); m.Tom(t, 0.25, 55); m.Glitch(t, 0.03); break;
                case "drop": m.SubDrop(t, 0.4); break;
                case "creak": m.Creak(t, 1.2); break;
                case "moan": m.Moan(t - 0.3, 0.11, 170, 80, 3.2); break;
                case "sonar": m.Sonar(t, 0.07); break;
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
