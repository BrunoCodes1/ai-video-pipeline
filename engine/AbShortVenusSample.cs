using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Venus house-style sample: the cold open, with a face behind the visor and a new shot every few seconds.
public static partial class Ab
{
    // helmet and face, centred (x,y), radius r
    static void VisorFace(Graphics g, double x, double y, double r, double t, string face, double lookX, double lookY, double glow)
    {
        using (var br = new SolidBrush(Color.FromArgb(196, 190, 186))) g.FillEllipse(br, F(x - r), F(y - r), F(2 * r), F(2 * r));
        Color skin = Color.FromArgb(226, 170, 130), line = Color.FromArgb(40, 20, 14);
        Disc(g, x, y + r * 0.04, r * 0.82, Color.FromArgb(18, 12, 14), 1);
        Disc(g, x, y + r * 0.1, r * 0.66, skin, 1);
        t += 0.6;
        ActEye(g, face, x - r * 0.25, y + r * 0.02, r * 0.14, t, lookX, lookY, skin, line, 1, -1);
        ActEye(g, face, x + r * 0.25, y + r * 0.02, r * 0.14, t, lookX, lookY, skin, line, 1, 1);
        using (var pen = new Pen(line, F(r * 0.035)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        using (var br = new SolidBrush(Color.FromArgb(90, 30, 36)))
        {
            double my = y + r * 0.4;
            if (face == "alarm" || face == "panic") g.FillEllipse(br, F(x - r * 0.1), F(my - r * 0.07), F(r * 0.2), F(r * 0.18));
            else if (face == "curious") g.DrawEllipse(pen, F(x - r * 0.04), F(my - r * 0.02), F(r * 0.08), F(r * 0.08));
            else g.DrawBezier(pen, F(x - r * 0.15), F(my + r * 0.04), F(x - r * 0.05), F(my - r * 0.02), F(x + r * 0.05), F(my - r * 0.02), F(x + r * 0.15), F(my + r * 0.04));
        }
        // sweat beads, reflection and the orange sky caught in the glass
        for (int i = 0; i < 5; i++) { double q = (t * 0.35 + i * 0.21) % 1.0; Disc(g, x + r * (i % 2 == 0 ? -0.46 : 0.46) + 8 * i, y - r * 0.25 + r * 0.6 * q, r * 0.028, Color.FromArgb(200, 235, 255), glow * (1 - q)); }
        SoftEllipse(g, x, y + r * 0.7, r * 0.9, r * 0.45, Color.FromArgb(255, 130, 40), 0.55 * glow);
        using (var pen = new Pen(Color.FromArgb(150, 255, 245, 230), F(r * 0.05)) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(pen, F(x - r * 0.68), F(y - r * 0.64), F(r * 1.36), F(r * 1.36), 200, 60);
        Ring(g, x, y, r * 0.92, Color.FromArgb(120, 112, 112), r * 0.1, 1);
    }

    static void VBackdrop(Graphics g, double t, double hy, double scroll)
    {
        var v = new VView { h = 0, sink = 0.05, wind = 0.15, droplets = 0 };
        VenusSky(g, t, v); VenusGround(g, t, hy, scroll, 0.9);
    }

    static void VenusSample(Graphics g, Ctx c)
    {
        double t = c.t, lt = c.lt, u, p;
        double L1 = c.L(1), L2 = c.L(2), L3 = c.L(3), L4 = c.L(4), L5 = c.L(5);
        double[] cut = { 0, 2.0, L1 - 0.2, L1 + 2.2, L2 - 0.2, L2 + 2.4, L3 - 0.2, L3 + 2.0, L4 - 0.2, L4 + 2.2, L5 - 0.2 };
        int k = ShotAt(lt, c.Dur, cut, out u, out p);
        double cx = W / 2.0, cy = H / 2.0;
        var st = g.Save();
        ShotCam(g, u, p, k % 2 == 0 ? 0.08 : -0.08);
        switch (k)
        {
            case 0:   // you, tiny, in a furnace
                VBackdrop(g, t, H * 0.64, t * 0.01); Volcano(g, W * 0.74, H * 0.64, 0.9, t, 1);
                Astronaut(g, W * 0.36 + 60 * p, H * 0.88, 460, Color.White, Color.White); Boulders(g, 40 * p, 1); break;
            case 1:   // your face, still calm
                VBackdrop(g, t, H * 0.7, 0.1); VisorFace(g, cx, cy, 520, t, u < 1.2 ? "curious" : "suspicious", Math.Sin(u * 2.4), 0, 0.7); break;
            case 2:   // boots on glowing rock
            {
                VBackdrop(g, t, H * 0.3, 0.2);
                for (int side = -1; side <= 1; side += 2)
                {
                    double bx = cx + side * 260, by = H * 0.72 - 60 * Math.Max(0, Math.Sin(u * 3.2 + (side > 0 ? 3.14 : 0)));
                    SoftEllipse(g, bx, H * 0.82, 300, 90, Color.FromArgb(255, 120, 30), 0.8);
                    using (var pa = RoundRect(bx - 105, by - 1200, 210, 1160, 80)) { using (var br = new LinearGradientBrush(new RectangleF(F(bx - 106), 0, 212, 10), Color.FromArgb(226, 218, 208), Color.FromArgb(134, 112, 104), 0f)) g.FillPath(br, pa); using (var pen = new Pen(Color.FromArgb(74, 52, 46), 7)) g.DrawPath(pen, pa); }
                    for (int j = 0; j < 4; j++) using (var pen = new Pen(Color.FromArgb(150, 90, 70, 64), 9)) g.DrawBezier(pen, F(bx - 100), F(by - 330 + j * 42), F(bx - 40), F(by - 305 + j * 42), F(bx + 30), F(by - 350 + j * 42), F(bx + 100), F(by - 318 + j * 42));
                    using (var br = new SolidBrush(Color.FromArgb(190, 90, 60))) g.FillRectangle(br, F(bx - 104), F(by - 470), 208f, 46f);
                    SoftEllipse(g, bx, by + 40, 150, 70, Color.FromArgb(255, 140, 40), 0.5);
                    using (var pa = RoundRect(bx - 130, by - 90, 280, 150, 60)) using (var br = new SolidBrush(Color.FromArgb(96, 86, 84))) { g.FillPath(br, pa); for (int j = 0; j < 6; j++) Disc(g, bx - 105 + j * 45, by + 52, 11, Color.FromArgb(40, 30, 28), 1); }
                }
                Boulders(g, 60 * p, 1); break;
            }
            case 3:   // the air pushes like water
                VBackdrop(g, t, H * 0.68, 0.3);
                Astronaut(g, cx - 120 * EOut(p), H * 0.9, 620, Color.White, Color.White);
                for (int i = 0; i < 60; i++) { double q = (i * 0.137 + u * 0.35) % 1.0, y = (i * 173) % H; using (var pen = new Pen(Color.FromArgb(B(120 * (1 - q)), 255, 200, 130), 5)) g.DrawBezier(pen, F(W * (1 - q) + 260), F(y), F(W * (1 - q) + 170), F(y - 30), F(W * (1 - q) + 90), F(y + 30), F(W * (1 - q)), F(y)); }
                break;
            case 4:   // lead block on a rock
            case 5:   // it melts
            {
                VBackdrop(g, t, H * 0.45, 0.4);
                Rock(g, cx, H * 0.86, 520, 0.8, Color.FromArgb(70, 30, 10), 1, 7);
                double melt = k == 4 ? 0.12 * p : 0.12 + 0.88 * EInOut(p);
                double h = 300 * (1 - 0.82 * melt), w = 320 + 460 * melt, by = H * 0.68;
                SoftEllipse(g, cx, by, 520, 160, Color.FromArgb(255, 150, 60), 0.7);
                using (var pa = RoundRect(cx - w / 2, by - h, w, h, Math.Min(h / 2 - 1, 20 + 110 * melt))) using (var br = new LinearGradientBrush(new RectangleF(F(cx - w / 2), F(by - h - 1), F(w), F(h + 2)), Color.FromArgb(214, 220, 232), Color.FromArgb(120, 126, 146), 90f)) g.FillPath(br, pa);
                for (int i = 0; i < 4; i++) { double q = (u * 0.5 + i * 0.25) % 1.0; Disc(g, cx - w / 2 + 40 + i * w / 4, by + 130 * q * melt, 22 * melt, Color.FromArgb(190, 196, 212), 1 - q); }
                Txt(g, "LEAD", 90, cx, by - h - 80, Color.White, 1, 0, Head, FontStyle.Bold, 8, Ink, 8);
                Txt(g, ((k == 4 ? Mix(40, 330, p) : Mix(330, 465, p)) * 1.8 + 32).ToString("0", Inv) + " °F", 130, cx, H * 0.16, Color.FromArgb(255, 220, 120), 1, 0, Head, FontStyle.Bold, 9, Ink, 4);
                break;
            }
            case 6:   // sweating
                VBackdrop(g, t, H * 0.7, 0.5); VisorFace(g, cx + 14 * Math.Sin(t * 21), cy, 640, t, "sad", 0, 0.2, 1); break;
            case 7:   // the lamp finds a straight edge
                VBackdrop(g, t, H * 0.55, 0.6 + 0.1 * p); Dim(g, 0.55, Color.FromArgb(20, 6, 2));
                Venera(g, W * 0.68, H * 0.74, 1.5, 0.15 + 0.25 * p, 1);
                SoftEllipse(g, Mix(W * 0.15, W * 0.66, EInOut(p)), H * 0.66, 360, 220, Color.FromArgb(255, 235, 190), 0.55); break;
            case 8:   // eyes wide
                VBackdrop(g, t, H * 0.7, 0.6); Dim(g, 0.35, Color.FromArgb(20, 6, 2)); VisorFace(g, cx, cy, 700 + 90 * EOut(p), t, u < 0.4 ? "curious" : "alarm", 0.9, 0.2, 1); break;
            case 9:   // something from Earth
                VBackdrop(g, t, H * 0.55, 0.7); SoftEllipse(g, cx, H * 0.6, 700, 420, Color.FromArgb(255, 220, 160), 0.45);
                Venera(g, cx, H * 0.78, Mix(2.2, 2.9, EOut(p)), 0.9, 1); break;
            default:  // let go... go back
            {
                double back = EIn(Lin(u, 1.0, c.Dur - cut[10]));
                var v = new VView { h = 70 * back, sink = -2 * back, wind = back, droplets = back };
                VenusSky(g, t, v); VenusGround(g, t, Mix(H * 0.62, H * 1.4, back), 0.8, 0.9);
                AstronautPanic(g, cx, Mix(H * 0.86, H * 0.45, back), 480, 200 * back); break;
            }
        }
        g.Restore(st);
        double next = k + 1 < cut.Length ? cut[k + 1] : c.Dur + 9;
        if (k != 5 && Math.Min(k == 0 ? 9 : u, next - lt) < 0.09) Dim(g, 0.65, Color.FromArgb(14, 4, 0));
    }
}

public static class AbScoreVenusSample
{
    static int[] C(params int[] n) { return n; }
    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        m.Drone(0, dur - 0.3, 27, 0.17, 1.0, 0.8); m.Pad(0, ls[3], C(38, 45, 50, 53), 0.15, 0.1, 1.5, 1.0);
        m.Rumble(0, dur - 0.3, 0.05, 0.12); m.Breath(0.3, ls[5], 0.04, 3.0);
        m.Creak(ls[1] + 2.4, 1.4); m.Hit(ls[2] + 2.4, 0.35); m.Moan(ls[2] + 2.6, 0.08, 160, 80, 2.0);
        for (double q = ls[2]; q < ls[5]; ) { double k = (q - ls[2]) / Math.Max(1, ls[5] - ls[2]); m.Heart(q, 0.14 + 0.2 * k); q += 1.1 - 0.55 * k; }
        m.Pad(ls[3], ls[5], C(37, 44, 49, 52), 0.17, 0.1, 1.5, 0.4); m.Sonar(ls[3] + 2.0, 0.07); m.Riser(ls[4] - 1.6, 1.8, 0.18);
        m.Boom(ls[4] + 2.2, 0.5); m.Tom(ls[4] + 2.2, 0.35, 42);
        m.Riser(ls[5] + 0.8, dur - ls[5] - 1.0, 0.2); m.Whoosh(ls[5] + 1.2, 2.0, 0.18);
        for (int i = 1; i < 6; i++) { m.Hit(ls[i] - 0.2, 0.09); m.Whoosh(ls[i] - 0.2, 0.3, 0.06); }
        for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 9.0);
    }
}