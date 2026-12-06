using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Ep6 shot lists: a new angle every few seconds, with a face that reacts. Cuts are tied to the narration.
public static partial class Ab
{
    // which shot are we in? u = seconds into it, p = 0..1 through it
    static int ShotAt(double lt, double dur, double[] starts, out double u, out double p)
    {
        int k = 0; while (k + 1 < starts.Length && lt >= starts[k + 1]) k++;
        double end = k + 1 < starts.Length ? starts[k + 1] : dur;
        u = lt - starts[k]; p = C01(u / Math.Max(0.1, end - starts[k]));
        return k;
    }
    // every cut lands with a small punch and then keeps creeping in (or out)
    static void ShotCam(Graphics g, double u, double p, double push = 0.07, double fx = 0.5, double fy = 0.5)
    {
        double z = 1 + 0.09 * (1 - EOut(C01(u / 0.3))) + (push >= 0 ? push * p : -push * (1 - p));
        g.TranslateTransform(F(W * fx), F(H * fy)); g.ScaleTransform(F(z), F(z)); g.TranslateTransform(F(-W * fx), F(-H * fy));
    }
    // place the snapper so that the point (lx,ly) of its own space sits at screen (sx,sy)
    static void SnapperAt(Graphics g, double sx, double sy, double lx, double ly, double len, int dir, double t, string face, double lookX = 0, double lookY = 0, double gill = 0)
    {
        Snapper(g, sx - lx * len / 1000.0 * dir, sy - ly * len / 1000.0, len, dir, t, 1, gill, face, lookX, lookY);
    }
    static void Dim(Graphics g, double a, Color c)
    {
        if (a <= 0.004) return;
        using (var br = new SolidBrush(Color.FromArgb(B(255 * a), c.R, c.G, c.B))) g.FillRectangle(br, -300, -300, W + 600, H + 600);
    }
    static void Shelf(Graphics g, double x, double y, double s, double t)
    {
        Color w = Color.FromArgb(14, 52, 72);
        Rock(g, x - 200 * s, y + 60 * s, 300 * s, 0.75, w, 1, 11); Rock(g, x + 140 * s, y + 20 * s, 380 * s, 0.7, w, 1, 12); Rock(g, x + 420 * s, y + 100 * s, 260 * s, 0.65, w, 1, 13);
        Coral(g, x - 260 * s, y - 20 * s, 220 * s, Color.FromArgb(160, 80, 100), 21, t, 1); Coral(g, x + 330 * s, y - 40 * s, 300 * s, Color.FromArgb(120, 76, 150), 22, t, 1);
    }

    static bool TongueShots(Graphics g, Ctx c, string s)
    {
        if (s != "p7_reef" && s != "p7_dusk") return false;
        double t = c.t, lt = c.lt, u, p;
        Color yel = Color.FromArgb(255, 215, 40);
        double cx = W / 2.0, cy = H / 2.0;
        var st = g.Save();
        if (s == "p7_reef")
        {
            double L1 = c.L(1), L2 = c.L(2);
            int k = ShotAt(lt, c.Dur, new[] { 0, c.L(0) + 2.3, L1 - 0.25, L1 + 2.1, L1 + 3.9, L1 + 6.2, L2 - 0.2 }, out u, out p);
            switch (k)
            {
                case 0:   // you, quick and happy through the reef
                {
                    ShotCam(g, u, p, 0.05);
                    ReefBg(g, t, 1);
                    double x = Mix(W * 0.06, W * 0.62, EOut(p)), y = H * 0.5 - 90 * Math.Sin(p * 3.14);
                    FishSchool(g, t, W * 0.9 - 520 * p, H * 0.26, 320, 24, 52, -1, Color.FromArgb(30, 66, 100), 0.8, 6);
                    Snapper(g, x, y, 760, 1, t * 1.7, 1, 0, "happy", 0.4, 0);
                    Label(g, "YOU", 52, x, y - 270, yel, Fade(u, 0.3, 4, 0.2, 0.3));
                    break;
                }
                case 1:   // one big curious eye
                {
                    ShotCam(g, u, p, 0.1);
                    ReefBg(g, t, 1);
                    double look = Math.Sin(u * 2.9);
                    SnapperAt(g, cx, cy, 340, -54, 5200, 1, t * 0.3, "curious", look, 0.5 * Math.Sin(u * 1.7));
                    break;
                }
                case 2:   // low angle: the reef slides by
                {
                    ShotCam(g, u, p, 0.04);
                    ReefBg(g, t, 1);
                    Snapper(g, W * 0.52 + 120 * p, H * 0.34, 520, -1, t * 1.2, 1, 0, "happy", 0.2, 0.7);
                    for (int i = 0; i < 4; i++) Coral(g, ((i * 640 - u * 520) % (W + 700) + W + 700) % (W + 700) - 350, H + 120, 760 + 80 * (i % 2), i % 2 == 0 ? Color.FromArgb(224, 104, 110) : Color.FromArgb(230, 164, 66), 31 + i, t, 1);
                    break;
                }
                case 3:   // something to eat
                {
                    ShotCam(g, u, p, 0.06, 0.62, 0.5);
                    Dive(g, t, new DView { d = 9, sink = 0.04 });
                    double lunge = EIn(Lin(u, 1.0, 1.75));
                    double mouthX = Mix(W * 0.4, W * 0.72, lunge);
                    SnapperAt(g, mouthX, H * 0.55, 470, 10, 2500, 1, t * (1 + 2 * lunge), lunge > 0.05 ? "gape" : "curious", 0.9, lunge > 0.05 ? 0 : -0.15);
                    Shrimp(g, W * 0.78 + 26 * Math.Sin(t * 7), H * 0.55 + 18 * Math.Sin(t * 5), 1.5, t, 1);
                    break;
                }
                case 4:   // got it
                {
                    ShotCam(g, u, p, 0.05);
                    ReefBg(g, t, 1);
                    SnapperAt(g, W * 0.62, H * 0.5, 340, -20, 2100, 1, t * 0.8, "chew", -0.3, 0);
                    var r = new Random(4);
                    for (int i = 0; i < 26; i++) { double an = r.NextDouble() * 6.28, d = 40 + 260 * r.NextDouble() * u; Disc(g, W * 0.7 + Math.Cos(an) * d, H * 0.52 + Math.Sin(an) * d * 0.7 + 40 * u * u, 4 + 7 * r.NextDouble(), Color.FromArgb(255, 180, 140), C01(1 - u / 2.0)); }
                    break;
                }
                case 5:   // belly full, drifting
                {
                    ShotCam(g, u, p, -0.1);
                    ReefBg(g, t * 0.6, 1);
                    Snapper(g, W * 0.46 + 60 * p, H * 0.52 + 20 * Math.Sin(t), 1060, 1, t * 0.5, 1, 0, "sleepy", 0.1, 0.2);
                    for (int i = 0; i < 9; i++) { double q = (u * 0.45 + i / 9.0) % 1.0; Ring(g, W * 0.7 + 30 * Math.Sin(i * 2 + t), H * 0.5 - 500 * q, 8 + 14 * q, Color.FromArgb(220, 240, 250), 3, (1 - q) * 0.8); }
                    break;
                }
                default:   // "nothing is wrong" -- and something slips past the lens
                {
                    ShotCam(g, u, p, 0.12, 0.6, 0.45);
                    ReefBg(g, t, 1);
                    Dim(g, 0.16 * p, Color.FromArgb(2, 10, 26));
                    double pass = Lin(u, 0.35, 1.25);
                    SnapperAt(g, W * 0.6, H * 0.46, 340, -54, 2400, 1, t * 0.4, pass > 0.45 ? "suspicious" : "happy", Mix(0.6, -0.9, pass), -0.2);
                    if (pass > 0 && pass < 1) Blurred(g, 6, 0.95, g2 => Manca(g2, Mix(W * 1.15, -W * 0.15, pass), H * 0.28 + 120 * pass, 3.4, 180, t, 1));
                    break;
                }
            }
        }
        else
        {
            double L1 = c.L(1), L2 = c.L(2), L3 = c.L(3), L4 = c.L(4), sh = c.Cue("shimmer", L2 + 3);
            double[] cut = { 0, c.L(0) + 2.2, L1 - 0.25, L1 + 2.2, L2 - 0.25, sh - 0.3, sh + 2.0, L3 - 0.2, L3 + 2.3, L4 - 0.1, L4 + 1.9 };
            int k = ShotAt(lt, c.Dur, cut, out u, out p); k = k == 3 ? 10 : k > 3 ? k - 1 : k;
            switch (k)
            {
                case 0:   // sunset: you sink toward your shelf
                {
                    ShotCam(g, u, p, 0.05);
                    Dive(g, t, new DView { d = 6, sink = -0.03 });
                    using (var br = new LinearGradientBrush(new Rectangle(0, -300, W, H + 601), Color.FromArgb(190, 255, 130, 60), Color.FromArgb(170, 40, 10, 60), 90f)) g.FillRectangle(br, -300, -300, W + 600, H + 600);
                    SoftEllipse(g, W * 0.2, -40, 760, 420, Color.FromArgb(255, 200, 110), 0.8);
                    Shelf(g, W * 0.66, H * 0.92, 1.0, t);
                    Snapper(g, Mix(W * 0.18, W * 0.52, EOut(p)), Mix(H * 0.18, H * 0.58, EInOut(p)), 600, 1, t, 1, 0, "calm", 0.5, 0.5);
                    break;
                }
                case 1:   // eyes getting heavy
                {
                    ShotCam(g, u, p, 0.1, 0.6, 0.45);
                    ReefBg(g, t * 0.5, 1); Dim(g, 0.4, Color.FromArgb(20, 8, 40));
                    SnapperAt(g, W * 0.58, H * 0.47, 340, -54, 3000, 1, t * 0.25, "sleepy", 0.1, 0.3);
                    break;
                }
                case 2:   // wide and grey: you hang by the coral, the others tuck in
                {
                    ShotCam(g, u, p, -0.12);
                    ReefBg(g, t * 0.4, 1); Dim(g, 0.55, Color.FromArgb(4, 14, 30));
                    Shelf(g, W * 0.5, H * 0.9, 1.15, t);
                    Snapper(g, W * 0.47, H * 0.56 + 10 * Math.Sin(t * 0.9), 470, -1, t * 0.35, 1, 0, "sleepy", 0, 0.2);
                    Snapper(g, W * 0.82 + 60 * p, H * 0.66 + 70 * p, 170, 1, t * 0.4, 0.7);
                    Snapper(g, W * 0.18 - 60 * p, H * 0.62 + 90 * p, 150, -1, t * 0.4, 0.6);
                    for (int i = 0; i < 6; i++) { double q = (u * 0.35 + i / 6.0) % 1.0; Ring(g, W * 0.4, H * 0.5 - 340 * q, 5 + 8 * q, Color.FromArgb(200, 225, 245), 2, (1 - q) * 0.7); }
                    break;
                }
                case 3:   // what the speck sees: you, enormous, unaware
                {
                    ShotCam(g, u, p, 0.14, 0.6, 0.45);
                    ReefBg(g, t * 0.4, 1); Dim(g, 0.55, Color.FromArgb(4, 12, 30));
                    SnapperAt(g, W * 0.64, H * 0.43, 380, -30, 1500, -1, t * 0.3, "sleepy", 0, 0);
                    Manca(g, W * 0.23 + 30 * Math.Sin(t * 2), H * 0.8 + 18 * Math.Sin(t * 3), 3.2, -24, t, 1);
                    Creep(g, 0.7);
                    break;
                }
                case 4:   // its face, huge
                {
                    ShotCam(g, u, p, 0.2);
                    Dive(g, t, new DView { d = 60, sink = 0.02 }); Dim(g, 0.5, Color.FromArgb(1, 6, 14));
                    SoftEllipse(g, cx, cy, 800, 560, Color.FromArgb(80, 140, 180), 0.5);
                    Manca(g, cx + 30 * Math.Sin(t * 2.2), cy + 120 * (1 - p) + 20 * Math.Sin(t * 3.1), 4.6 + 1.6 * p, -90 + 4 * Math.Sin(t), t, 1);
                    Creep(g, 0.85);
                    break;
                }
                case 5:   // it crosses right in front of your eye
                {
                    ShotCam(g, u, p, 0.06);
                    ReefBg(g, t * 0.4, 1); Dim(g, 0.5, Color.FromArgb(4, 12, 30));
                    double go = C01(u / 2.2);
                    SnapperAt(g, cx, cy, 340, -54, 4600, 1, t * 0.2, "sleepy", Mix(0.4, -0.2, go), 0.1);
                    Manca(g, Mix(W * 1.05, W * 0.12, go), cy - 40 + 60 * Math.Sin(go * 5), 1.05, 180 + 8 * Math.Sin(t * 4), t, 1);
                    break;
                }
                case 6:   // why would you?
                {
                    ShotCam(g, u, p, 0.05);
                    ReefBg(g, t * 0.4, 1); Dim(g, 0.5, Color.FromArgb(4, 12, 30));
                    Shelf(g, W * 0.6, H * 1.02, 0.9, t);
                    SnapperAt(g, W * 0.55, H * 0.52, 340, -54, 1500, 1, t * 0.35, u > 1.1 ? "sleepy" : "happy", 0.3, 0.6);
                    Manca(g, W * 0.45 + 150 * Math.Cos(t * 2.4), H * 0.18 + 40 * Math.Sin(t * 4.8), 0.34, 180 * Math.Sin(t * 2.4) > 0 ? 180 : 0, t, 1);
                    break;
                }
                case 7:   // now THAT is something you fear
                {
                    ShotCam(g, u, p, 0.1, 0.3, 0.6);
                    ReefBg(g, t * 0.4, 1); Dim(g, 0.55, Color.FromArgb(2, 10, 24));
                    double bx = Mix(W * 1.5, -W * 0.25, C01(u / 3.4));
                    SoftEllipse(g, bx, H * 0.26, 900, 380, Color.Black, 0.55);
                    Blurred(g, 4, 0.9, g2 => { Shark(g2, W * 1.0, H * 0.24, 10, 0, t, new SharkOpt { alpha = 0 }); SharkSil(g2, bx, H * 0.24, 1500, Color.FromArgb(3, 14, 26), 1); });
                    Disc(g, bx + 600, H * 0.2, 13, Color.FromArgb(255, 214, 120), 0.9); Glow(g, bx + 600, H * 0.2, 60, Color.FromArgb(255, 190, 90), 0.5);
                    double sx = Mix(W * 0.82, W * 0.1, C01(u / 3.0));
                    SnapperAt(g, W * 0.3, H * 0.72, 340, -54, 1150, 1, t * 0.1, "alarm", C01((sx - W * 0.3) / 500) - C01((W * 0.3 - sx) / 500), -0.9);
                    Manca(g, Mix(W * 0.62, W * 0.34, p), H * 0.5 + 30 * Math.Sin(t * 4), 0.4, 150, t, 1);
                    Creep(g, 0.6);
                    break;
                }
                case 10:   // breathing, slower and slower
                {
                    ShotCam(g, u, p, -0.1, 0.45, 0.55);
                    ReefBg(g, t * 0.35, 1); Dim(g, 0.5, Color.FromArgb(4, 12, 32));
                    SnapperAt(g, W * 0.46, H * 0.52, 215, 0, 2700, -1, t * 0.2, "sleepy", 0, 0.2, Math.Max(0, Math.Sin(t * 2.0)) * 0.9);
                    for (int i = 0; i < 10; i++) { double q = (u * 0.5 + i / 10.0) % 1.0; Ring(g, W * 0.2 - 90 * q + 14 * Math.Sin(i * 3 + t), H * 0.56 - 460 * q, 9 + 18 * q, Color.FromArgb(205, 232, 250), 3, (1 - q) * 0.85); }
                    break;
                }
                case 8:   // it has passed. relief. and a speck touches down
                {
                    ShotCam(g, u, p, 0.08, 0.4, 0.5);
                    ReefBg(g, t * 0.4, 1); Dim(g, 0.55, Color.FromArgb(4, 12, 30));
                    SnapperAt(g, W * 0.62, H * 0.5, 230, 0, 2000, 1, t * 0.2, "sleepy", 0, 0.1, Math.Max(0, Math.Sin(t * 2.4)) * 0.5);
                    double land = EOut(C01(u / 1.7));
                    Manca(g, Mix(W * 0.02, W * 0.52, land), Mix(H * 0.08, H * 0.5, land), 0.75, Mix(30, 0, land), t * (1 + 1.5 * (1 - land)), 1);
                    break;
                }
                default:   // your eye snaps open
                {
                    ShotCam(g, u, p, 0.14);
                    ReefBg(g, t * 0.4, 1); Dim(g, 0.5, Color.FromArgb(4, 12, 30));
                    SnapperAt(g, cx, cy, 340, -54, 4200, 1, t * 0.2, u < 0.18 ? "sleepy" : "alarm", -0.9, 0.2);
                    break;
                }
            }
        }
        g.Restore(st);
        return true;
    }
}
