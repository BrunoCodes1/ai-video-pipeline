using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Venus long, house style: cut away from each scene every few seconds to a reacting face, a punch-in or the astronaut.
public static partial class Ab
{
    public static bool VenusDirected = false;

    public static void ThumbVenusFace(string path)
    {
        W = 1920; H = 1080; Graphics g; using (var bmp = Canvas(out g))
        {
            VBackdrop(g, 0.4, H * 0.66, 0.3);
            Venera(g, W * 0.86, H * 0.9, 1.35, 0.85, 1);
            VisorFace(g, W * 0.62, H * 0.56, 500, 0.4, "alarm", 0.9, 0.2, 1);
            SoftEllipse(g, W * 0.12, H * 0.45, 760, 700, Color.Black, 0.9);
            ThumbText(g, "SOMETHING", 190, 500, 270, Color.White, -3, 940);
            ThumbText(g, "IS ALREADY", 190, 500, 480, Color.White, -3, 940);
            ThumbText(g, "HERE", 300, 500, 760, Color.FromArgb(255, 215, 40), -3, 940);
            g.Dispose(); SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), 1280, 720, path, false);
        }
    }

    static void CloudLayers(Graphics g, double t, double a, double speed)
    {
        for (int layer = 0; layer < 3; layer++)
        {
            var r = new Random(501 + layer);
            Color col = layer == 0 ? Color.FromArgb(190, 140, 70) : layer == 1 ? Color.FromArgb(255, 222, 150) : Color.FromArgb(255, 246, 214);
            for (int i = 0; i < 7; i++)
            {
                double y = (r.NextDouble() * (H + 500) - t * speed * (0.35 + 0.45 * layer)) % (H + 500); if (y < 0) y += H + 500;
                SoftEllipse(g, r.NextDouble() * W, y - 250, 200 + 120 * layer, 50 + 22 * layer, col, a * (0.35 + 0.12 * layer));
            }
        }
    }
    static void AcidSplats(Graphics g, double e, double t)
    {
        if (e <= 0) return;
        var nc = NoCam(g); var r = new Random(88);
        for (int i = 0; i < 22; i++)
        {
            double born = r.NextDouble() * 2.6, x = r.NextDouble() * W, y = r.NextDouble() * H * 0.8, s = 16 + 46 * r.NextDouble();
            if (e < born) continue;
            double age = e - born, grow = EOut(C01(age / 0.12));
            Seg(g, x, y, x, y + 90 * C01(age / 1.4), Color.FromArgb(196, 232, 90), s * 0.35, 0.6);
            Disc(g, x, y, s * grow, Color.FromArgb(206, 240, 100), 0.75);
            Disc(g, x - s * 0.3, y - s * 0.3, s * 0.22 * grow, Color.White, 0.8);
        }
        g.Restore(nc);
    }
    static void RaceCar(Graphics g, double x, double y, double s, double t)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(s), F(s));
        for (int i = 0; i < 6; i++) Seg(g, -230 - 40 * (i % 3), -50 + i * 20, -520 - 60 * (i % 2), -50 + i * 20, Color.White, 6, 0.6);
        using (var br = new SolidBrush(Color.FromArgb(214, 30, 36)))
        {
            g.FillPolygon(br, new[] { P(-190, 0), P(-170, -34), P(-60, -40), P(-20, -74), P(50, -66), P(80, -30), P(230, -6), P(230, 14), P(-190, 18) });
            g.FillRectangle(br, -210, -82, 62, 18); g.FillRectangle(br, -186, -80, 14, 70); g.FillRectangle(br, 192, 8, 72, 14);
        }
        Disc(g, 16, -70, 22, Color.White, 1);
        foreach (double wx in new[] { -130.0, 150.0 }) { Disc(g, wx, 14, 46, Color.FromArgb(16, 14, 14), 1); Disc(g, wx, 14, 19, Color.FromArgb(190, 190, 196), 1); Seg(g, wx - 17 * Math.Cos(t * 40), 14 - 17 * Math.Sin(t * 40), wx + 17 * Math.Cos(t * 40), 14 + 17 * Math.Sin(t * 40), Color.Black, 5, 1); }
        g.Restore(st);
    }
    static void LeadMelt(Graphics g, double cx, double by, double s, double melt, double t)
    {
        double h = 330 * s * (1 - 0.82 * melt), w = (340 + 420 * melt) * s;
        SoftEllipse(g, cx, by, w * 0.85, 130 * s, Color.FromArgb(255, 130, 40), 0.75);
        using (var br = new SolidBrush(Color.FromArgb(150, 156, 172))) g.FillEllipse(br, F(cx - w * (0.4 + 0.3 * melt)), F(by - 26 * s), F(w * (0.8 + 0.6 * melt)), F(60 * s * (0.3 + melt)));
        using (var pa = RoundRect(cx - w / 2, by - h, w, h, Math.Min(h / 2 - 1, 18 + 130 * melt)))
        using (var br = new LinearGradientBrush(new RectangleF(F(cx - w / 2), F(by - h - 1), F(w), F(h + 2)), Color.FromArgb(226, 232, 244), Color.FromArgb(104, 108, 132), 90f)) g.FillPath(br, pa);
        for (int i = 0; i < 6 && melt > 0.05; i++)
        {
            double q = (t * 0.7 + i * 0.37) % 1.0, x = cx - w * 0.42 + w * 0.84 * i / 5.0;
            Seg(g, x, by - h * 0.75, x, by - h * 0.75 + h * 0.75 * q, Color.FromArgb(205, 212, 228), 20 * s, 0.9);
            Disc(g, x, by - h * 0.75 + h * 0.75 * q, 16 * s, Color.FromArgb(222, 228, 240), 1);
        }
        for (int i = 0; i < 5; i++) { double q = (t * 0.5 + i / 5.0) % 1.0; SoftEllipse(g, cx - 200 * s + i * 100 * s + 24 * Math.Sin(t * 5 + i), by - h - 260 * s * q, 30 * s, 70 * s, Color.FromArgb(255, 214, 150), 0.35 * (1 - q)); }
    }

    static bool VenusCut(Graphics g, Ctx c, string s)
    {
        if (s == "v5_journey") { VenusJourney(g, c); return true; }
        if (!VenusDirected || s == "v5_sample" || s.StartsWith("s5_")) return VenusInner(g, c, s);
        double t = c.t, lt = c.lt;
        int n = Math.Max(1, (int)Math.Round(c.Dur / 3.1));
        double seg = c.Dur / n; int k = Math.Min(n - 1, (int)(lt / seg));
        double u = lt - k * seg, p = C01(u / seg);
        int ord = 0; foreach (char ch in s) ord += ch;
        double h; string f1, f2;
        switch (s)
        {
            case "v5_space": h = -1; f1 = "happy"; f2 = "curious"; break;
            case "v5_entry": h = 75; f1 = "curious"; f2 = "alarm"; break;
            case "v5_clouds": h = 62; f1 = "suspicious"; f2 = "pain"; break;
            case "v5_wind": h = 60; f1 = "alarm"; f2 = "panic"; break;
            case "v5_lightning": h = 55; f1 = "alarm"; f2 = "suspicious"; break;
            case "v5_sweet": h = 55; f1 = "curious"; f2 = "happy"; break;
            case "v5_balloon": h = 54; f1 = "curious"; f2 = "happy"; break;
            case "v5_sweet2": h = 54; f1 = "happy"; f2 = "sad"; break;
            case "v5_under": h = 45; f1 = "curious"; f2 = "alarm"; break;
            case "v5_heat": h = 25; f1 = "sad"; f2 = "panic"; break;
            case "v5_thick": h = 8; f1 = "curious"; f2 = "happy"; break;
            case "v5_mount": h = 4; f1 = "curious"; f2 = "suspicious"; break;
            case "v5_find": h = 0; f1 = "suspicious"; f2 = "alarm"; break;
            case "v5_venera": h = 0; f1 = "curious"; f2 = "sad"; break;
            default: h = 0; f1 = "sad"; f2 = "alarm"; break;
        }
        // 0 = the scene, 1 = face, 2 = punch-in, 3 = astronaut
        int kind = k == 0 ? 0 : new[] { 3, 0, 2, 1, 3, 0 }[(k - 1 + ord % 2 * 2) % 6];
        if (s == "v5_end" && k == n - 1) kind = 0;
        var st = g.Save();
        if (kind == 0 || kind == 2)
        {
            double z = kind == 2 ? 1.75 + 0.12 * p : 1 + 0.07 * (1 - EOut(C01(u / 0.3))) + 0.05 * p;
            double fx = W * (kind == 2 && (ord + k) % 2 == 0 ? 0.38 : kind == 2 ? 0.62 : 0.5), fy = H * (kind == 2 ? 0.6 : 0.5);
            g.TranslateTransform(F(fx), F(fy)); g.ScaleTransform(F(z), F(z)); g.TranslateTransform(F(-fx), F(-fy));
            bool ok = VenusInner(g, c, s); g.Restore(st);
            if (u < 0.08 && k > 0) Dim(g, 0.5, Color.FromArgb(10, 4, 0));
            return ok;
        }
        ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.08);
        if (h < 0) { StarsBg(g, t); VenusBall(g, W * 0.86, H * 0.9, 520, t); }
        else
        {
            var v = new VView { h = h, sink = h > 0 ? 1 : 0.05, wind = h > 55 ? 1.4 : h > 0 ? 0.8 : 0.15, droplets = h > 46 && h < 68 ? 1 : 0 };
            VenusSky(g, t, v); if (h < 10) VenusGround(g, t, H * (h > 0 ? 0.86 : 0.68), 0.2 + 0.01 * k, 0.9);
        }
        bool shaky = s == "v5_wind" || s == "v5_clouds" || s == "v5_heat";
        if (kind == 1)
        {
            string face = p < 0.55 ? f1 : f2;
            double dx = shaky ? 18 * Math.Sin(t * 27) : 14 * Math.Sin(t * 1.3);
            double x = W * (k % 4 == 1 ? 0.5 : k % 4 == 2 ? 0.36 : 0.62) + dx;
            // what is happening around you, behind and in front of the visor
            if (s == "v5_balloon") VegaBalloon(g, W * 0.82 - 60 * p, H * 0.4, 1.4, t, 1);
            if (s == "v5_venera" || (s == "v5_find" && k > n / 2)) Venera(g, W * (x > W * 0.5 ? 0.18 : 0.82), H * 0.8, 1.1, 0.8, 1);
            if (s == "v5_lightning") { double fl = Math.Max(0, Math.Sin(t * 9)); Bolt(g, W * 0.14, -40, H * 0.9, 3 + (int)(t * 3), fl); Bolt(g, W * 0.86, -40, H * 0.7, 9 + (int)(t * 3), 1 - fl); }
            bool close = (k + ord) % 3 == 0;
            double rad = close ? 1000 : (k % 2 == 0 ? 600 : 440);
            VisorFace(g, close ? W * 0.5 + dx : x, H * (close ? 0.55 : 0.52), rad + 60 * p, t, face, Math.Sin(u * 2.2), 0.15, h < 0 ? 0 : h < 30 ? 1 : 0.35);
            var rn = new Random(77 + k);
            if (s == "v5_clouds" || s == "v5_under") for (int i = 0; i < 46; i++) { double px = rn.NextDouble() * W, py = (rn.NextDouble() * H + t * 900) % H; Seg(g, px, py, px - 6, py + 54, Color.FromArgb(235, 255, 190), 6, 0.6); }
            if (s == "v5_wind" || s == "v5_entry") for (int i = 0; i < 34; i++) { double px = (rn.NextDouble() * W - t * 2600) % W; if (px < 0) px += W; double py = rn.NextDouble() * H; Seg(g, px, py, px + 220, py - 12, Color.White, 5, 0.45); }
            if (s == "v5_heat") VisorHeat(g, 0.35 + 0.4 * p, t);
        }        else
        {
            if (h > 0 || h < 0)
            {
                int pose = (k + ord) % 3;
                if (h > 0) CloudLayers(g, t, 0.45, 1100);
                if (pose == 0) AstronautPanic(g, W * 0.5 + 220 * Math.Sin(t * (shaky ? 3 : 0.8)), H * 0.58 + 80 * Math.Sin(t * 1.7), 620, (shaky ? 90 : 35) * Math.Sin(t * (shaky ? 2.4 : 1.1)));
                else if (pose == 1) AstronautPanic(g, Mix(W * 0.2, W * 0.75, p), Mix(H * 0.2, H * 0.78, p), Mix(360, 760, p), 260 * p);
                else AstronautPanic(g, W * 0.55, Mix(H * 0.72, H * 0.34, p), Mix(900, 300, EOut(p)), -40 + 90 * p);
            }
            else
            {
                SoftEllipse(g, Mix(W * 0.45, W * 0.7, p), H * 0.8, 420, 120, Color.FromArgb(255, 235, 190), 0.6);
                Astronaut(g, Mix(W * 0.18, W * 0.52, p), H * 0.9 - 22 * Math.Abs(Math.Sin(t * 5)), 600, Color.White, Color.White);
            }
        }
        g.Restore(st);
        if (u < 0.08) Dim(g, 0.5, Color.FromArgb(10, 4, 0));
        return true;
    }
}