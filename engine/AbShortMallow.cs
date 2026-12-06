using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Marshmallow Short v2 (house style): you are the marshmallow. A new shot every few seconds, a face that acts.
public static partial class Ab
{
    static void Mallow(Graphics g, double x, double y, double s, double rot, double t, string face, double lookX, double lookY, double stretch)
    {
        var st = g.Save();
        g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot)); g.ScaleTransform(F(1 / Math.Sqrt(stretch)), F(stretch));
        Marshmallow(g, 0, 0, s, 0, 1);
        t += 0.5; Color skin = Color.FromArgb(250, 244, 234), line = Color.FromArgb(80, 55, 50);
        ActEye(g, face, -s * 0.19, -s * 0.03, s * 0.1, t, lookX, lookY, skin, line, 1, -1);
        ActEye(g, face, s * 0.19, -s * 0.03, s * 0.1, t, lookX, lookY, skin, line, 1, 1);
        double my = s * 0.22;
        using (var pen = new Pen(line, F(s * 0.028)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        using (var br = new SolidBrush(Color.FromArgb(90, 30, 40)))
        {
            if (face == "happy") g.DrawArc(pen, F(-s * 0.13), F(my - s * 0.13), F(s * 0.26), F(s * 0.18), 20, 140);
            else if (face == "panic" || face == "alarm") g.FillEllipse(br, F(-s * 0.09), F(my - s * 0.05), F(s * 0.18), F(s * (face == "panic" ? 0.2 + 0.03 * Math.Sin(t * 30) : 0.14)));
            else if (face == "sad" || face == "pain") g.DrawArc(pen, F(-s * 0.12), F(my), F(s * 0.24), F(s * 0.14), 200, 140);
            else g.DrawEllipse(pen, F(-s * 0.035), F(my - s * 0.02), F(s * 0.07), F(s * 0.07));
        }
        g.Restore(st);
    }

    static void MmSky(Graphics g, double t, double rr, double fov)
    {
        var LC = NewLens(rr, t); LC.fovDeg = fov; LC.starSpin = 0.25 * t; LC.posPhi = 0.04 * t; LensDraw(g, LC);
    }
    static void MmGround(Graphics g, double t, double pitch)
    {
        var LC = NewLens(2.903, t); LC.stand = true; LC.fovDeg = 88; LC.pitch = pitch; LC.yaw = 0.82 + 0.03 * t; LC.skySpin = 0.05 * t; LensDraw(g, LC);
    }

    static void ShortMallow(Graphics g, Ctx c)
    {
        double t = c.t, lt = c.lt, u, p;
        double L1 = c.L(1), L2 = c.L(2), L3 = c.L(3), L4 = c.L(4), L5 = c.L(5), L6 = c.L(6), L7 = c.L(7);
        double[] cut = { 0, 1.6, L1 - 0.2, L2 - 0.2, L2 + 1.8, L3 - 0.2, L3 + 1.6, L4 - 0.2, L4 + 1.8, L5 - 0.2, L5 + 1.3, L6 - 0.2, L6 + 1.8, L7 - 0.2 };
        int k = ShotAt(lt, c.Dur, cut, out u, out p);
        double cx = W / 2.0, cy = H / 2.0;
        Color yel = Color.FromArgb(255, 215, 40), red = Color.FromArgb(255, 80, 60);
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        double speed = -1;
        var st = g.Save();
        ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09, 0.5, 0.45);
        double jx = Math.Sin(t * 47), jy = Math.Cos(t * 41);
        switch (k)
        {
            case 0:  // floating, content
                MmSky(g, t, 40, 70); Mallow(g, cx, H * 0.46 + 25 * Math.Sin(t * 2), 460, 8 * Math.Sin(t), t, "happy", 0, 0, 1); break;
            case 1:  // looks down
                MmSky(g, t, 30, 70); Mallow(g, cx, H * 0.46, 1150, -4, t, u < 0.5 ? "happy" : "curious", 0, 0.9, 1); break;
            case 2:  // it sees the star
                MmSky(g, t, Mix(22, 14, p), 72); Mallow(g, W * 0.28, H * 0.3 + 60 * p, 230, -20 + 15 * p, t, "alarm", 0.8, 0.8, 1); break;
            case 3:  // falling, faster
                MmSky(g, t, Mix(14, 8, p), 78); StarTunnel(g, t, 700 + 900 * p, 0.7, cx, cy, 2);
                Mallow(g, cx + 14 * jx, H * 0.42 + 10 * jy, 330, 40 * Math.Sin(t * 3), t, "panic", 0, 0.5, 1); speed = Mix(26, 34, p); break;
            case 4:  // face fills the frame
                MmSky(g, t, 8, 80); StarTunnel(g, t, 1800, 0.7, cx, cy, 3);
                Mallow(g, cx + 20 * jx, H * 0.46 + 16 * jy, 1100, 5 * Math.Sin(t * 5), t, "panic", 0, 0.4, 1); speed = Mix(34, 38, p); break;
            case 5:  // pulled like taffy
                MmSky(g, t, Mix(8, 5, p), 85); StarTunnel(g, t, 2200, 0.7, cx, cy, 3);
                Mallow(g, cx + 6 * jx, H * 0.44, 300, 3 * jx, t, "pain", 0, 0, Mix(1, 2.2, EInOut(p))); speed = Mix(38, 45, p); break;
            case 6:  // a thread
                MmSky(g, t, Mix(5, 3.6, p), 92); StarTunnel(g, t, 2600, 0.7, cx, cy, 4);
                Mallow(g, cx + 8 * jx, H * 0.46, 300, 2 * jx, t, "alarm", 0, 0.8, Mix(2.4, 4.2, p)); speed = Mix(45, 52, p); break;
            case 7:  // half the speed of light
                MmSky(g, t, Mix(3.6, 2.95, p), 100); StarTunnel(g, t, 3000, 0.8, cx, cy, 4);
                Mallow(g, cx + 12 * jx, Mix(H * 0.25, H * 0.62, p), 230, 4 * jx, t, "panic", 0, 1, 3.4); speed = Mix(52, 59, p); break;
            case 8:  // one last look
                MmSky(g, t, 3.0, 95); StarTunnel(g, t, 3200, 0.8, cx, cy, 4);
                Mallow(g, cx + 24 * jx, cy + 24 * jy, 1000, 3 * jx, t, u < 0.5 ? "sad" : "pain", 0, 0.8, 1.15); speed = 59; break;
            case 9:  // impact
            {
                MmGround(g, t, 0.25);
                var nc = NoCam(g);
                double gx = cx, gy = H * 0.6;
                Glow(g, gx, gy, 250 + 700 * EOut(C01(u)), Color.FromArgb(220, 190, 255), C01(1.1 - u / 1.6));
                for (int q = 0; q < 3; q++) { double r2 = 80 + 1500 * EOut(C01((u - q * 0.12) / 1.4)); using (var pen = new Pen(A(Color.White, C01(1 - u / 1.5)), 12 - q * 3)) g.DrawEllipse(pen, F(gx - r2), F(gy - r2 * 0.18), F(r2 * 2), F(r2 * 0.36)); }
                g.Restore(nc);
                WhiteFlash(g, 0.95 * Math.Exp(-u * 4), Color.FromArgb(235, 225, 255));
                break;
            }
            case 10: // energy comparison
            {
                MmGround(g, t, 0.3);
                var nc = NoCam(g);
                double x0 = 120, y1 = H * 0.38, y2 = H * 0.50;
                using (var pa = RoundRect(70, y1 - 110, W - 140, 360, 30)) using (var br = new SolidBrush(Color.FromArgb(190, 6, 10, 22))) g.FillPath(br, pa);
                using (var pa = RoundRect(x0, y1 - 22, Math.Max(1, 840 * EOut(Lin(u, 0, 0.7))), 52, 26)) using (var br = new SolidBrush(Color.FromArgb(250, 240, 225))) g.FillPath(br, pa);
                Txt(g, "YOU: ~35 KILOTONS", 46, x0, y1 - 60, Color.White, 1, -1, Head, FontStyle.Bold, 4, Ink, 6);
                using (var pa = RoundRect(x0, y2 - 22, Math.Max(1, 360 * EOut(Lin(u, 0.4, 1.1))), 52, 26)) using (var br = new SolidBrush(red)) g.FillPath(br, pa);
                Txt(g, "HIROSHIMA: ~15", 46, x0, y2 + 66, Color.FromArgb(255, 170, 150), Lin(u, 0.4, 0.7), -1, Head, FontStyle.Bold, 4, Ink, 6);
                g.Restore(nc);
                break;
            }
            case 11: // the ground does not care
                { MmGround(g, t, Mix(0.25, 0.5, p)); var nn = NoCam(g); Glow(g, cx, H * 0.72, 330 * (1 - 0.5 * p), Color.FromArgb(220, 190, 255), 0.85 * (1 - 0.6 * p)); var rn = new Random(9); for (int i = 0; i < 40; i++) { double an = 3.14 + rn.NextDouble() * 3.14, d = 60 + 420 * rn.NextDouble() * EOut(C01(u / 1.2)); Disc(g, cx + Math.Cos(an) * d, H * 0.72 + Math.Sin(an) * d * 0.35 + 40 * u * u, 3 + 8 * rn.NextDouble(), Color.FromArgb(255, 238, 210), 1 - 0.4 * p); } g.Restore(nn); break; }
            case 12: // a second marshmallow peers down
                MmSky(g, t, 14, 75); Mallow(g, cx, H * 0.46, 620, -10 + 5 * Math.Sin(t), t, "suspicious", Math.Sin(u * 3), 0.8, 1); break;
            default: // you're next
                MmSky(g, t, Mix(14, 6, EInOut(p)), 75); Mallow(g, cx, H * 0.4 + H * 0.12 * EIn(p), Mix(620, 260, p), 30 * p, t, u < 0.7 ? "curious" : "panic", 0, 0.6, 1 + 0.5 * EIn(p)); break;
        }
        g.Restore(st);
        double next = k + 1 < cut.Length ? cut[k + 1] : c.Dur + 9;
        if (k != 9 && Math.Min(k == 0 ? 9 : u, next - lt) < 0.09) Dim(g, 0.6, Color.FromArgb(4, 4, 14));
        if (speed > 0)
        {
            var nc = NoCam(g);
            Txt(g, "YOUR SPEED", 34, cx, H * 0.235, Color.FromArgb(200, 215, 235), 0.95, 0, Head, FontStyle.Bold, 4, Ink, 6);
            Txt(g, speed.ToString("0", inv) + "% OF LIGHT", 78, cx, H * 0.278, speed > 45 ? red : Color.FromArgb(140, 230, 255), 1, 0, Head, FontStyle.Bold, 7, Ink, 2);
            g.Restore(nc);
        }
        TopHook(g, "YOU ARE A", "MARSHMALLOW", 0, lt, 1 - Lin(lt, L1 - 0.3, L1 - 0.2), yel);
        TopHook(g, "200 BILLION x", "EARTH'S GRAVITY", L1, lt, Lin(lt, L1, L1 + 0.1) * (1 - Lin(lt, L2 - 0.3, L2 - 0.2)), Color.White);
        TopHook(g, "MORE THAN", "2x HIROSHIMA", L5 + 1.4, lt, Lin(lt, L5 + 1.4, L5 + 1.5) * (1 - Lin(lt, L6 - 0.3, L6 - 0.2)), yel);
        TopHook(g, "10 BILLION x", "STRONGER THAN STEEL", L6 + 0.8, lt, Lin(lt, L6 + 0.8, L6 + 0.9) * (1 - Lin(lt, L7 - 0.3, L7 - 0.2)), yel);
        TopHook(g, "NOW IMAGINE", "IT'S YOU", L7, lt, Lin(lt, L7, L7 + 0.1), yel);
        CtaButton(g, Lin(lt, c.E(7) + 0.2, c.E(7) + 0.5));
    }
}

public static class AbScoreMallowShort
{
    static int[] C(params int[] n) { return n; }
    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        double hit = ls[5] - 0.2;
        m.Pad(0, ls[1], C(60, 64, 67, 72), 0.16, 0.3, 0.3, 0.8);
        for (double q = 0.1; q < 3.2; q += 0.45) m.Bell(q, 84 + (int)(q * 4) % 7, 0.025, 0.8, 0.3, true);
        m.Drone(ls[1] - 0.3, hit, 28, 0.17, 0.6, 0.2);
        m.Pad(ls[1] - 0.3, hit, C(38, 45, 50, 53), 0.18, 0.15, 1.0, 0.2);
        for (double q = ls[1]; q < hit - 0.2; ) { double k = (q - ls[1]) / Math.Max(1, hit - ls[1]); m.Heart(q, 0.16 + 0.2 * k); q += 1.0 - 0.65 * k; }
        m.Hit(ls[1] - 0.1, 0.3);
        m.Whoosh(ls[2], 1.6, 0.14); m.Whoosh(ls[3], 1.4, 0.16);
        m.Creak(ls[3] + 0.2, 1.4); m.Creak(ls[3] + 1.7, 1.0);
        m.Riser(ls[4] - 0.4, hit - ls[4] + 0.4, 0.2);
        m.Boom(hit, 0.65); m.SubDrop(hit, 0.5); m.Tom(hit, 0.4, 38);
        m.Rumble(hit, ls[7], 0.05, 0.12);
        m.Pad(ls[5], ls[7], C(36, 43, 48, 51), 0.14, 0.1, 1.5, 1.5);
        m.Hit(ls[6] + 0.8, 0.35);
        for (double q = ls[6] + 1.8; q < le[6] + 0.3; q += 0.5) m.Bell(q, 79, 0.02, 0.7, -0.3, true);
        m.Riser(ls[7], dur - ls[7] - 0.3, 0.18);
        double[] cuts = { 1.6, ls[2] - 0.2, ls[2] + 1.8, ls[3] + 1.6, ls[4] - 0.2, ls[4] + 1.8, ls[6] - 0.2, ls[7] - 0.2 };
        foreach (var T in cuts) { m.Hit(T, 0.09); m.Whoosh(T, 0.3, 0.07); }
        m.BedDip(dur - 0.4, dur - 0.05, dur, 0.01, 0.0);
        for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 9.0);
    }
}