using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 06: vertical Short (1080x1920) ending on a cliffhanger, plus the thumbnails.
public static partial class Ab
{
    static void ShortParasite(Graphics g, Ctx c)
    {
        Menace = true;
        double t = c.t, lt = c.lt;
        int seg = 0; var start = new double[9];
        for (int k = 0; k < 8; k++) start[k] = c.L(k) - (k == 0 ? c.L(0) : 0.28);
        for (int k = 0; k < 8; k++) if (lt >= start[k]) seg = k;
        double s0 = start[seg], s1 = seg < 7 ? start[seg + 1] : c.Dur, u = lt - s0, p = C01(u / Math.Max(0.1, s1 - s0));
        Color yel = Color.FromArgb(255, 215, 40), red = Color.FromArgb(255, 62, 48);

        using (var br = new SolidBrush(Color.FromArgb(2, 6, 10))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        double my = H * 0.43, ms = 0.62;
        // reaction cuts: what it feels like, from outside
        string react = null; bool closeEye = false;
        if (seg == 0 && u > 1.25) { react = "panic"; closeEye = true; }
        else if (seg == 2 && u > 1.7) react = "pain";
        else if (seg == 3 && u > 2.0) { react = "sad"; closeEye = true; }
        else if (seg == 4 && u > 1.9) { react = "alarm"; closeEye = true; }
        else if (seg == 5 && u > 1.3) react = "chew";
        else if (seg == 6 && u > 2.4) { react = "alarm"; closeEye = true; }
        else if (seg == 7 && u > 1.4 && u < 3.1) react = "gape";
        if (react != null)
        {
            var sv = g.Save();
            double z = 1 + 0.09 * (1 - EOut(C01((u - (seg == 0 ? 1.25 : seg == 2 ? 1.7 : seg == 3 ? 2.0 : seg == 4 ? 1.9 : seg == 6 ? 2.4 : seg == 7 ? 1.4 : 1.3)) / 0.3))) + 0.02 * p;
            g.TranslateTransform(W / 2f, H * 0.45f); g.ScaleTransform(F(z), F(z)); g.TranslateTransform(-W / 2f, -H * 0.45f);
            Backdrop(g, react == "chew" ? "reef" : "dusk", t);
            if (closeEye) SnapperAt(g, W * 0.52, H * 0.44, 340, -54, 4200, 1, t * 0.2, react, 0.2 * Math.Sin(t * 3), 0.7);
            else SnapperAt(g, W * 0.7, H * 0.45, 340, -30, 2300, 1, t * 0.6, react, 0, 0, 0.4);
            g.Restore(sv);
        }
        else switch (seg)
        {
            case 0:   // it is already in there
                Mouth(g, t, W / 2.0, my, ms + 0.1 * p, -1, 0, 1);
                Louse(g, W / 2.0, my + 150 * (ms + 0.1 * p), (ms + 0.1 * p) * 2.1, 0, t, 1, 1);
                break;
            case 1:
            {
                Dive(g, t, new DView { d = 9, sink = 0.05 });
                double len = 2100, gx = W * 0.52, gy = H * 0.45;
                Snapper(g, gx - 0.215 * len, gy, len, 1, t * 0.25, 1, Math.Max(0, Math.Sin(t * 3)));
                double sq = EInOut(Lin(u, 1.2, s1 - s0));
                Louse(g, Mix(Mix(-200, gx - 280, EOut(Lin(u, 0, 1.2))), gx + 60, sq), Mix(H * 0.2, gy - 20, EOut(Lin(u, 0, 1.2))), Mix(0.75, 0.45, sq), Mix(120, 90, p), t * 1.6, 1 - Lin(sq, 0.65, 1));
                break;
            }
            case 2:
                Mouth(g, t, W / 2.0, my, 0.72, 1 - Lin(u, 0.8, s1 - s0), 0, 1);
                Louse(g, W / 2.0, Mix(my - 80, my + 190, EOut(Lin(u, 0, 1.2))), Mix(0.2, 0.42, EOut(Lin(u, 0, 1.2))), 180, t, 1);
                break;
            case 3:
                Mouth(g, t, W / 2.0, my, 0.72, 0, EIn(Lin(u, 0.2, 1.5)), 1);
                break;
            case 4:
            {
                Mouth(g, t, W / 2.0, my, 0.72, -1, 0, 1);
                double k = EOut(Lin(u, 0, 1.0));
                Louse(g, W / 2.0, Mix(my + 190, my + 108, k), Mix(0.42, 0.9, k), Mix(180, 0, k), t, 1, Lin(u, 1.0, 1.6));
                break;
            }
            case 5:
                Mouth(g, t, W / 2.0, my, 0.72 + 0.25 * p, -1, 0, 1);
                Louse(g, W / 2.0, my + 150 * (0.72 + 0.25 * p), (0.72 + 0.25 * p) * 1.2, 0, t, 1, 1);
                break;
            case 6:
            case 7:   // something is growing under her
            {
                double near = seg == 6 ? p : 1, grow = seg == 6 ? 0.15 + 0.55 * EInOut(p) : 0.7 + 0.3 * EInOut(Lin(u, 0, 2.2));
                double z = 1.55 + 0.3 * (seg == 6 ? p * 0.6 : 0.6 + 0.4 * near);
                SoftEllipse(g, W * 0.5, H * 0.5, 720, 760, Color.FromArgb(190, 70, 70), 0.45 + 0.1 * Math.Sin(t * 4));
                if (seg == 6 && u > 1.2) z *= 1.7; if (seg == 7 && u >= 3.1) z *= 1.35;
                LouseSide(g, W * 0.5 - (seg == 6 && u > 1.2 ? 0 : 43 * z), H * (seg == 6 && u > 1.2 ? 0.56 : 0.53), z, t, 1, grow, 0.05);
                break;
            }
        }
        Creep(g, seg >= 6 ? 0.9 : 0.6);
        double dead = c.Cue("hit", c.E(6 + 1) - 0.6, 1) + 0.8;
        double cut = Math.Min(Math.Abs(lt - s0), seg < 7 ? Math.Abs(s1 - lt) : 9);
        if (seg > 0 && cut < 0.12) using (var br = new SolidBrush(Color.FromArgb(B(255 * (1 - cut / 0.12)), 0, 0, 0))) g.FillRectangle(br, -200, -200, W + 400, H + 400);

        TopHook(g, "SOMETHING IS IN", "YOUR MOUTH", -1.0, lt, 1 - Lin(lt, start[1] - 0.2, start[1]), red);
        TopHook(g, "IT GOES IN", "THROUGH THE GILLS", start[1] + 0.1, lt, Lin(lt, start[1] + 0.1, start[1] + 0.2) * (1 - Lin(lt, start[2] - 0.2, start[2])), yel);
        TopHook(g, "THEN IT BECOMES", "YOUR TONGUE", start[4] + 0.2, lt, Lin(lt, start[4] + 0.2, start[4] + 0.3) * (1 - Lin(lt, start[6] - 0.2, start[6])), yel);
        if (lt >= dead)
        {
            double e = lt - dead;
            using (var br = new SolidBrush(Color.FromArgb(B(235 * Lin(e, 0, 0.2)), 0, 0, 0))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
            TopHook(g, "AND THAT'S NOT", "THE WORST PART", dead + 0.1, lt, Lin(e, 0.1, 0.3), red);
            double b = Lin(e, 0.5, 0.8) * (0.85 + 0.15 * Math.Sin(t * 7));
            if (b > 0.01)
            {
                var n2 = NoCam(g);
                using (var path = RoundRect(W / 2.0 - 410, H * 0.52 - 70, 820, 140, 70)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, path);
                Txt(g, "▶  SEE WHAT COMES OUT", 54, W / 2.0, H * 0.52, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 2);
                g.Restore(n2);
            }
        }
        
    }

    // v1/v2: 1280x720 thumbnails; v3: vertical Short thumbnail
    public static void ThumbParasite(string path, int v)
    {
        if (v == 3) { W = 1080; H = 1920; } else { W = 1920; H = 1080; }
        Graphics g; using (var bmp = Canvas(out g))
        {
            Color yel = Color.FromArgb(255, 215, 40), red = Color.FromArgb(255, 52, 40);
            using (var br = new SolidBrush(Color.FromArgb(2, 5, 8))) g.FillRectangle(br, 0, 0, W, H);
            if (v == 3)
            {
                Mouth(g, 0.4, 540, 1060, 0.78, -1, 0, 1);
                SoftEllipse(g, 540, 1130, 330, 360, Color.FromArgb(255, 220, 170), 0.35);
                Louse(g, 540, 1180, 1.25, 0, 0.3, 1, 1);
                AngryEye(g, 502, 1030, 16, -1); AngryEye(g, 578, 1030, 16, 1);
                Creep(g, 0.7);
                ThumbText(g, "THAT'S NOT", 175, 540, 330, Color.White, -3, 960);
                ThumbText(g, "A TONGUE", 200, 540, 540, red, -3, 980);
            }
            else
            {
                g.ScaleTransform(F(W / 1280.0), F(W / 1280.0));
                if (v == 4)
                {   // A/B challenger: the victim's point of view, terrified, with the louse looking out of its mouth
                    Menace = true;
                    SoftEllipse(g, 900, 330, 800, 560, Color.FromArgb(30, 110, 150), 0.8);
                    Snapper(g, 130, 390, 2150, 1, 0.1, 1, 0, "panic", 0.8, 0.6);
                    Louse(g, 1082, 478, 0.55, -24, 0.3, 1, 0);
                    SoftEllipse(g, 120, 140, 700, 340, Color.Black, 1);
                    ThumbText(g, "SOMETHING'S", 130, 400, 100, Color.White, -3, 720);
                    ThumbText(g, "INSIDE", 200, 330, 265, yel, -3, 600);
                }
                else if (v == 5)
                {   // A/B challenger: the louse side-on, evil, with the brood
                    Menace = true;
                    SoftEllipse(g, 800, 430, 720, 520, Color.FromArgb(190, 50, 50), 0.75);
                    LouseSide(g, 650, 600, 2.15, 0.4, 1, 1, 0);
                    SoftEllipse(g, 60, 90, 660, 330, Color.Black, 1);
                    ThumbText(g, "IT TOOK ITS", 130, 380, 105, Color.White, -3, 660);
                    ThumbText(g, "TONGUE", 190, 360, 275, red, -3, 640);
                }
                else if (v == 1)
                {
                    Mouth(g, 0.4, 790, 400, 0.68, -1, 0, 1);
                    SoftEllipse(g, 790, 470, 260, 260, Color.FromArgb(255, 220, 170), 0.4);
                    Louse(g, 790, 496, 1.05, 0, 0.3, 1, 1);
                    AngryEye(g, 758, 370, 12, -1); AngryEye(g, 822, 370, 12, 1);
                    SoftEllipse(g, 40, 360, 560, 620, Color.Black, 1);
                    ThumbText(g, "THAT'S", 150, 285, 150, Color.White, -3, 520);
                    ThumbText(g, "NOT A", 150, 285, 315, Color.White, -3, 520);
                    ThumbText(g, "TONGUE", 190, 285, 515, red, -3, 540);
                }
                else
                {
                    SoftEllipse(g, 800, 430, 720, 520, Color.FromArgb(190, 60, 60), 0.6);
                    LouseSide(g, 730, 650, 2.0, 0.4, 1, 1, 0);
                    SoftEllipse(g, 40, 100, 660, 340, Color.Black, 1);
                    ThumbText(g, "IT NEVER", 150, 360, 120, Color.White, -3, 640);
                    ThumbText(g, "LEAVES", 190, 360, 305, yel, -3, 640);
                }
            }
            g.Dispose();
            SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), v == 3 ? 1080 : 1280, v == 3 ? 1920 : 720, path, false);
        }
    }
}

public static class AbScoreParasiteShort
{
    static int[] C(params int[] n) { return n; }

    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        double cliff = ls[7];
        m.Drone(0, cliff - 0.6, 24, 0.16, 0.6, 0.8);
        m.Drone(0, cliff - 0.6, 25, 0.05, 3.0, 0.8);
        int[][] chords = { C(43, 50, 53, 54), C(41, 48, 51, 52), C(39, 46, 49, 50), C(38, 45, 48, 49) };
        for (int i = 0; i * 8.5 < cliff - 2; i++) m.Pad(Math.Max(0, i * 8.5 - 0.5), Math.Min(cliff - 0.6, i * 8.5 + 9.1), chords[i % 4], 0.16, 0.12, 1.5, 2.0);
        m.Rumble(0, cliff - 0.5, 0.04, 0.12);
        m.Breath(ls[1], cliff - 0.5, 0.035, 2.4);
        for (double q = ls[2]; q < cliff - 0.7; ) { double k = (q - ls[2]) / Math.Max(1, cliff - ls[2]); m.Heart(q, 0.16 + 0.18 * k); q += 1.05 - 0.5 * k; }
        m.Skitter(0.15, 1.5, 0.15); m.Squelch(0.9, 0.2);
        m.Skitter(ls[1] + 0.3, 2.0, 0.12);
        m.Squelch(ls[2] + 1.2, 0.24); m.Squelch(ls[4] + 0.6, 0.24); m.Click(ls[5] + 1.0, 0.1, -0.4); m.Click(ls[5] + 1.5, 0.1, 0.3);
        for (double q = ls[6] + 0.5; q < cliff - 0.6; q += 0.7) m.Squelch(q, 0.08);
        m.Riser(cliff - 0.55, 3.0, 0.17);
        for (int i = 1; i < 8; i++) { double T = ls[i] - 0.28; m.Hit(T, 0.14); m.Whoosh(T, 0.35, 0.07); }
        for (int k = 0; k < cueT.Length; k++)
        {
            double t = cueT[k];
            switch (cueN[k])
            {
                case "boom": m.Boom(t, 0.5); m.Tom(t, 0.35, 40); break;
                case "hit": m.Hit(t, 0.34); m.Tom(t, 0.25, 55); break;
                case "drop": m.SubDrop(t, 0.4); break;
                case "creak": m.Creak(t, 1.2); break;
                case "squelch": m.Squelch(t, 0.26); break;
                case "skitter": m.Skitter(t, 1.0, 0.13); break;
            }
        }
        double end = le[7] + 0.1;
        m.Boom(end, 0.55); m.SubDrop(end, 0.45); m.Skitter(end + 0.6, 1.4, 0.16);
        m.Heart(end + 0.9, 0.3); m.Heart(end + 1.9, 0.22);
        m.BedDip(dur - 0.4, dur - 0.05, dur, 0.01, 0.0);
        for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 9.0);
    }
}
