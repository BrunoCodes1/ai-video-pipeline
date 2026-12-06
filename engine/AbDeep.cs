using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// "BELOW" episodes: deep ocean backdrop, procedural Greenland shark, and the episode 02 scenes.
public static partial class Ab
{
    public static string Theme = "space";
    static readonly Color Cold = Color.FromArgb(150, 215, 240), ColdD = Color.FromArgb(70, 150, 190), Bio = Color.FromArgb(90, 240, 220);

    // ---------- ocean ----------
    public static void DeepBg(Graphics g, double t, double depth, double rays = 0, double snow = 1)
    {
        Color top = Lerp(Color.FromArgb(14, 62, 92), Color.FromArgb(3, 10, 20), depth);
        Color bot = Lerp(Color.FromArgb(3, 16, 30), Color.FromArgb(0, 2, 6), depth);
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), top, bot, 90f)) g.FillRectangle(br, 0, 0, W, H);
        if (rays > 0)
            for (int i = 0; i < 7; i++)
            {
                double x = 150 + i * 280 + 70 * Math.Sin(t * 0.25 + i * 1.7), wv = 30 + 20 * Math.Sin(i * 2.3);
                var poly = new[] { new PointF(F(x - wv), -10), new PointF(F(x + wv), -10), new PointF(F(x + wv * 5 + 120), H), new PointF(F(x - wv * 2 + 60), H) };
                using (var br = new LinearGradientBrush(new RectangleF(0, -10, W, H + 10), Color.FromArgb(B(28 * rays), 160, 220, 255), Color.FromArgb(0, 160, 220, 255), 90f)) g.FillPolygon(br, poly);
            }
        if (snow > 0) MarineSnow(g, t, snow);
    }
    static void MarineSnow(Graphics g, double t, double a)
    {
        var r = new Random(91);
        for (int i = 0; i < 170; i++)
        {
            double x0 = r.NextDouble() * (W + 100), y0 = r.NextDouble() * (H + 100), sp = 6 + r.NextDouble() * 18, sz = 1 + 3.5 * Math.Pow(r.NextDouble(), 2), ph = r.NextDouble() * 6.28;
            double y = (y0 + t * sp) % (H + 100) - 50, x = x0 + Math.Sin(t * 0.4 + ph) * 14 - 50;
            double al = a * (0.25 + 0.45 * r.NextDouble());
            if (sz > 3) Glow(g, x, y, sz * 2.5, Color.FromArgb(200, 225, 240), al * 0.5);
            else Disc(g, x, y, sz * 0.6, Color.FromArgb(200, 225, 240), al);
        }
        for (int i = 0; i < 10; i++)   // bioluminescent specks
        {
            double x = r.NextDouble() * W, y = r.NextDouble() * H, ph = r.NextDouble() * 6.28;
            double p = Math.Pow(Math.Max(0, Math.Sin(t * 0.7 + ph)), 6);
            if (p > 0.02) Glow(g, x, y, 10, Bio, a * p * 0.9);
        }
    }

    // ---------- the shark ----------
    public class SharkOpt { public double alpha = 1, eye = 0.8, parasite = 1, tailSpeed = 0.94, pale = 0.5, turn = 0; }
    // Side view, head to the right. (x,y) = body centre, len = nose-to-tail length in px.
    public static void Shark(Graphics g, double x, double y, double len, double rotDeg, double t, SharkOpt o)
    {
        if (o.alpha <= 0.01) return;
        var st = g.Save();
        g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rotDeg)); float k = F(len / 1000.0); g.ScaleTransform(k, k);
        double ph = t * o.tailSpeed * 2 * Math.PI / 6.7 * 6;   // slow sway
        Func<double, double> sway = u => 26 * Math.Sin(ph - u * 3.2) * Math.Pow(1 - u, 2.2);
        // thick cigar body, thin caudal peduncle, blunt rounded head (Greenland sharks are not pointy)
        Func<double, double> hh = u =>
        {
            u = Math.Max(0, Math.Min(1, u));
            double grow = 0.13 + 0.87 * Math.Pow(Math.Sin(Math.PI * 0.5 * Math.Min(1, u / 0.5)), 0.9);
            double taper = u > 0.5 ? 1 - 0.12 * (u - 0.5) / 0.5 : 1;
            double nose = u > 0.8 ? 0.42 + 0.58 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((u - 0.8) / 0.2, 2))) : 1;
            return 112 * grow * taper * nose;
        };
        Func<double, double> X = u => -500 + 1000 * u;
        Color dark = Lerp(Color.FromArgb(34, 38, 44), Color.FromArgb(78, 84, 90), o.pale), mid = Lerp(Color.FromArgb(62, 68, 74), Color.FromArgb(116, 122, 124), o.pale), belly = Lerp(Color.FromArgb(108, 110, 108), Color.FromArgb(170, 168, 160), o.pale);
        // caudal fin
        double tx = X(0), ty = sway(0);
        var cf = new[] { new PointF(F(tx + 30), F(ty - 8)), new PointF(F(tx - 150), F(ty - 165 + sway(0) * 0.6)), new PointF(F(tx - 105), F(ty - 10)), new PointF(F(tx - 135), F(ty + 120 + sway(0) * 0.6)), new PointF(F(tx + 30), F(ty + 12)) };
        using (var br = new SolidBrush(A(dark, o.alpha))) g.FillClosedCurve(br, cf, FillMode.Winding, 0.25f);
        // fins (drawn under body edges)
        Action<double, double, double, double, bool> fin = (u, w, hgt, lean, below) =>
        {
            double fx = X(u), fy = sway(u) + (below ? hh(u) * 0.85 : -hh(u) * 0.9);
            double dir = below ? 1 : -1;
            var p = new[] { new PointF(F(fx - w / 2), F(fy)), new PointF(F(fx - w * 0.1 - lean), F(fy + dir * hgt)), new PointF(F(fx + w * 0.15 - lean * 0.6), F(fy + dir * hgt * 0.75)), new PointF(F(fx + w / 2), F(fy)) };
            using (var br = new SolidBrush(A(below ? mid : dark, o.alpha))) g.FillClosedCurve(br, p, FillMode.Winding, 0.35f);
        };
        fin(0.56, 110, 70, 30, false); fin(0.34, 85, 55, 25, false); fin(0.73, 130, 95, 55, true); fin(0.38, 80, 45, 25, true);
        // body
        var top = new List<PointF>(); var bot = new List<PointF>();
        for (double u = 0; u <= 1.0001; u += 0.0125) { top.Add(new PointF(F(X(u)), F(sway(u) - hh(u) * 0.92))); bot.Add(new PointF(F(X(u)), F(sway(u) + hh(u) * 1.05))); }
        // rounded snout: a half-ellipse joining top and bottom at the nose
        double nx = X(1), ntop = sway(1) - hh(1) * 0.92, nbot = sway(1) + hh(1) * 1.05, nr = (nbot - ntop) / 2, ncy = (nbot + ntop) / 2;
        for (int q = 1; q < 12; q++) { double an = -Math.PI / 2 + Math.PI * q / 12; top.Add(new PointF(F(nx + nr * 0.3 * Math.Cos(an)), F(ncy + nr * Math.Sin(an)))); }
        bot.Reverse();
        var pts = new List<PointF>(top); pts.AddRange(bot);
        using (var body = new GraphicsPath())
        {
            body.AddPolygon(pts.ToArray());
            using (var br = new LinearGradientBrush(new RectangleF(-520, -130, 1040, 260), A(dark, o.alpha), A(belly, o.alpha), 90f))
            {
                br.InterpolationColors = new ColorBlend(3) { Colors = new[] { A(dark, o.alpha), A(mid, o.alpha), A(belly, o.alpha) }, Positions = new[] { 0f, 0.55f, 1f } };
                g.FillPath(br, body);
            }
            // rim light from above: a translucent gradient fill of the same body path (no clipping: GDI+ clip regions are very slow)
            using (var br = new LinearGradientBrush(new RectangleF(-520, -130, 1040, 260), Color.FromArgb(B(70 * o.alpha), 170, 215, 240), Color.FromArgb(0, 170, 215, 240), 90f))
            {
                br.InterpolationColors = new ColorBlend(3) { Colors = new[] { Color.FromArgb(B(70 * o.alpha), 170, 215, 240), Color.FromArgb(0, 170, 215, 240), Color.FromArgb(0, 170, 215, 240) }, Positions = new[] { 0f, 0.35f, 1f } };
                g.FillPath(br, body);
            }
            var r = new Random(4);
            for (int i = 0; i < 90; i++)   // mottling, kept inside the body outline
            {
                double u = 0.06 + 0.86 * r.NextDouble(), hv = hh(u), rs = 3 + r.NextDouble() * 9;
                double px = X(u), py = sway(u) + (r.NextDouble() * 2 - 1) * Math.Max(0, hv * 0.85 - rs);
                Disc(g, px, py, rs, r.NextDouble() < 0.5 ? Color.FromArgb(170, 175, 170) : Color.FromArgb(30, 32, 36), o.alpha * 0.16);
            }
            using (var p = new Pen(A(Color.FromArgb(200, 200, 195), o.alpha * 0.35), 3f))   // scars
            {
                g.DrawBezier(p, F(X(0.62)), F(sway(0.62) - 40), F(X(0.66)), F(sway(0.66) - 60), F(X(0.7)), F(sway(0.7) - 30), F(X(0.74)), F(sway(0.74) - 45));
                g.DrawBezier(p, F(X(0.45)), F(sway(0.45) + 10), F(X(0.48)), F(sway(0.48) - 5), F(X(0.5)), F(sway(0.5) + 20), F(X(0.53)), F(sway(0.53) + 8));
            }
        }
        // gills, mouth
        using (var p = new Pen(A(Color.FromArgb(28, 30, 34), o.alpha * 0.7), 4f))
            for (int i = 0; i < 5; i++) { double gx = X(0.79 + i * 0.012); g.DrawLine(p, F(gx), F(sway(0.8) - 18), F(gx - 6), F(sway(0.8) + 34)); }
        // underslung mouth: downturned line on the belly side, small lower teeth
        double mx0 = X(0.86), mx1 = X(0.955), my = sway(0.9) + hh(0.9) * 0.62;
        using (var p = new Pen(A(Color.FromArgb(18, 18, 22), o.alpha * 0.9), 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawBezier(p, F(mx0), F(my + 14), F(mx0 + 25), F(my - 2), F(mx1 - 25), F(my - 4), F(mx1), F(my + 6));
        using (var br = new SolidBrush(A(Color.FromArgb(215, 210, 195), o.alpha * 0.85)))
            for (int q = 0; q < 6; q++) { double tx2 = Mix(mx0 + 14, mx1 - 10, q / 5.0), ty2 = my + 3 - 6 * Math.Sin(Math.PI * q / 5.0); g.FillPolygon(br, new[] { new PointF(F(tx2 - 4), F(ty2)), new PointF(F(tx2 + 4), F(ty2)), new PointF(F(tx2), F(ty2 - 9)) }); }
        // eye: dark socket, cloudy milky iris, faint cold glow
        double ex = X(0.905), ey = sway(0.905) - 30;
        Glow(g, ex, ey, 40, Cold, o.alpha * o.eye * 0.55);
        Disc(g, ex, ey, 15, Color.FromArgb(20, 24, 28), o.alpha);
        using (var ep = new GraphicsPath())
        {
            ep.AddEllipse(F(ex - 12), F(ey - 11), 24, 22);
            using (var br = new PathGradientBrush(ep) { CenterPoint = new PointF(F(ex - 3), F(ey - 3)), CenterColor = A(Color.FromArgb(235, 245, 248), o.alpha), SurroundColors = new[] { A(Color.FromArgb(120, 160, 175), o.alpha) } }) g.FillPath(br, ep);
        }
        Disc(g, ex + 1, ey + 1, 4.5, Color.FromArgb(70, 95, 110), o.alpha * 0.7);   // ghost of a pupil under the cloud
        Disc(g, ex - 5, ey - 5, 2.5, Color.White, o.alpha * 0.9);                    // wet highlight
        // parasite: a pale copepod body with two trailing egg sacs
        if (o.parasite > 0)
        {
            double w1 = Math.Sin(t * 1.3) * 5, w2 = Math.Sin(t * 1.1 + 1) * 5;
            using (var br = new SolidBrush(A(Color.FromArgb(232, 222, 205), o.alpha * o.parasite))) g.FillEllipse(br, F(ex - 4), F(ey + 4), 8, 16);
            using (var p = new Pen(A(Color.FromArgb(225, 212, 192), o.alpha * o.parasite), 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawBezier(p, F(ex - 2), F(ey + 18), F(ex - 6 + w1), F(ey + 32), F(ex + 2 + w1), F(ey + 44), F(ex - 3 + w1 * 1.4), F(ey + 58));
                g.DrawBezier(p, F(ex + 2), F(ey + 18), F(ex + 7 + w2), F(ey + 30), F(ex + 1 + w2), F(ey + 44), F(ex + 6 + w2 * 1.4), F(ey + 56));
            }
        }
        g.Restore(st);
    }
    // where the eye is on screen (for callouts / zooms)
    public static PointF SharkEye(double x, double y, double len, double rotDeg)
    {
        double ex = (-500 + 905) * len / 1000.0, ey = -30 * len / 1000.0, a = rotDeg * Math.PI / 180;
        return new PointF(F(x + ex * Math.Cos(a) - ey * Math.Sin(a)), F(y + ex * Math.Sin(a) + ey * Math.Cos(a)));
    }
    static void SharkSil(Graphics g, double x, double y, double len, Color c, double a)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); float k = F(len / 1000.0); g.ScaleTransform(k, k);
        var pts = new List<PointF>();
        Func<double, double> sh = u => Math.Pow(Math.Sin(Math.PI * Math.Min(0.97, 0.06 + 0.94 * Math.Pow(Math.Max(0, u), 0.72))), 0.8);
        for (double u = 0; u <= 1.0001; u += 0.025) pts.Add(new PointF(F(-500 + 1000 * u), F(-100 * sh(u))));
        for (int q = 1; q < 8; q++) { double an = -Math.PI / 2 + Math.PI * q / 8, r0 = 105 * sh(1); pts.Add(new PointF(F(500 + r0 * 0.8 * Math.Cos(an)), F(5 + r0 * Math.Sin(an)))); }
        for (double u = 1; u >= -0.0001; u -= 0.025) pts.Add(new PointF(F(-500 + 1000 * u), F(110 * sh(u))));
        using (var br = new SolidBrush(A(c, a))) { g.FillPolygon(br, pts.ToArray()); g.FillPolygon(br, new[] { new PointF(-490, 0), new PointF(-650, -150), new PointF(-600, 0), new PointF(-630, 110) }); g.FillPolygon(br, new[] { new PointF(40, -95), new PointF(-10, -160), new PointF(110, -90) }); }
        g.Restore(st);
    }

    static double Now(Ctx c) { return c.lt; }

    // ---------- scene dispatch ----------
    static bool DeepScene(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        switch (s)
        {
            // ======== vertical Short scenes (W=1080, H=1920) ========
            case "s_eye":
            {
                DeepBg(g, t, 1, 0, 1);
                double len = Mix(5200, 3800, SmT(lt, 0, c.Dur)); var e = SharkEye(0, 0, len, 8);
                Glow(g, W / 2.0, H * 0.45, 700, Color.FromArgb(60, 110, 150), 0.4);
                Shark(g, W * 0.42 - e.X, H * 0.45 - e.Y, len, 8, t, new SharkOpt { pale = 0.32, eye = 1.6 });
                Glow(g, W * 0.42, H * 0.45, 180, Cold, 0.6);
                double a = Fade(lt, 0, c.Dur + 1, 0.05, 0.3), sc = Back(Lin(lt, 0, 0.3));
                var st = g.Save(); g.TranslateTransform(W / 2f, F(H * 0.14)); g.ScaleTransform(F(Math.Max(0.01, sc)), F(Math.Max(0.01, sc)));
                ThumbText(g, "ALIVE BEFORE", 110, 0, -70, Color.White, 0, 1000);
                ThumbText(g, "AMERICA EXISTED", 110, 0, 70, Color.FromArgb(255, 215, 40), 0, 1000);
                g.Restore(st);
                Vignette(g, 0.8);
                return true;
            }
            case "s_lens":
            {
                DeepBg(g, t, 0.95, 0, 0.8);
                double cx = W / 2.0, cy = H * 0.42;
                for (int i = 10; i >= 1; i--) { double rr = i * 38, a = Lin(lt, 0.1 + (10 - i) * 0.05, 0.4 + (10 - i) * 0.05); using (var br = new SolidBrush(A(Lerp(Color.FromArgb(120, 170, 200), Color.FromArgb(200, 230, 245), i / 10.0), a * 0.35))) g.FillEllipse(br, F(cx - rr), F(cy - rr * 0.82), F(2 * rr), F(2 * rr * 0.82)); }
                Glow(g, cx, cy, 120, Color.FromArgb(255, 220, 150), 0.9); Disc(g, cx, cy, 34, Color.FromArgb(255, 235, 190), 1);
                Txt(g, "INSIDE ITS EYE", 60, cx, H * 0.17, Cold, Fade(lt, 0.1, c.Dur + 1, 0.2, 0.3), 0, Head, FontStyle.Bold, 6, Ink, 6);
                double tb = c.Cue("boom", c.Dur * 0.6);
                double fl = Lin(lt, tb, tb + 0.15) * (1 - Lin(lt, tb + 0.4, tb + 1.4));
                if (lt > tb) { Glow(g, cx, H * 0.62, 600, Color.FromArgb(255, 160, 80), 0.6 * (1 - Lin(lt, tb, tb + 3))); Txt(g, "NUCLEAR BOMB CARBON", 64, cx, H * 0.62, Color.FromArgb(255, 190, 120), Lin(lt, tb, tb + 0.2), 0, Head, FontStyle.Bold, 6, Ink, 3); }
                if (fl > 0) using (var br = new SolidBrush(Color.FromArgb(B(200 * fl), 255, 240, 210))) g.FillRectangle(br, 0, 0, W, H);
                return true;
            }
            case "s_392":
            {
                DeepBg(g, t, 0.9, 0.3, 1);
                Shark(g, W / 2.0 + 40 * Math.Sin(t * 0.3), H * 0.5, 1500, -60, t, new SharkOpt { pale = 0.4, eye = 1.3 });
                return true;
            }
            case "s_three":
            {
                DeepBg(g, t, 0.85, 0.2, 1);
                string[] tags = { "SLOWER THAN YOU WALK", "PARASITES ON ITS EYES", "POISONOUS FLESH" };
                double[] at = { 0.1, c.Cue("pop", 1.8, 0), c.Cue("pop", 3.2, 1) };
                int which = lt >= at[2] ? 2 : lt >= at[1] ? 1 : 0;
                if (which == 0) { Shark(g, Mix(-300, W + 300, Lin(lt, 0, at[1] + 1)), H * 0.48, 900, 0, t, new SharkOpt { pale = 0.4 }); }
                else if (which == 1) { double len = 4200; var e = SharkEye(0, 0, len, 0); Shark(g, W * 0.45 - e.X, H * 0.45 - e.Y, len, 0, t, new SharkOpt { pale = 0.35, eye = 1.5 }); }
                else { Glow(g, W / 2.0, H * 0.45, 400, Red, 0.4); Txt(g, "☠", 380, W / 2.0, H * 0.45, Color.FromArgb(255, 110, 90), 1, 0, Fam("Segoe UI Symbol", "Segoe UI"), FontStyle.Regular); }
                double sc = Back(Lin(lt, at[which], at[which] + 0.3));
                var st = g.Save(); g.TranslateTransform(W / 2f, F(H * 0.17)); g.ScaleTransform(F(Math.Max(0.01, sc)), F(Math.Max(0.01, sc)));
                ThumbText(g, tags[which], 100, 0, 0, which == 2 ? Color.FromArgb(255, 110, 90) : Color.White, 0, 1000);
                g.Restore(st);
                return true;
            }
            case "s_150":
            {
                DeepBg(g, t, 0.95, 0, 1);
                double x = W / 2.0, y0 = H * 0.62, y1 = H * 0.2, f = EInOut(Lin(lt, 0.3, c.Dur - 0.5));
                using (var br = new SolidBrush(Color.FromArgb(40, 60, 80))) g.FillRectangle(br, F(x - 50), F(y1), 100, F(y0 - y1));
                using (var br = new LinearGradientBrush(new RectangleF(F(x - 50), F(y1), 100, F(y0 - y1)), Cold, ColdD, 90f)) g.FillRectangle(br, F(x - 50), F(y0 - (y0 - y1) * f), 100, F((y0 - y1) * f));
                Txt(g, string.Format("{0:0} YEARS", 150 * f), 80, x + 90, y0 - (y0 - y1) * f, Color.White, 1, -1, Head, FontStyle.Bold, 6, Ink);
                Txt(g, "ADULTHOOD", 54, x, y1 - 130, Gold, Lin(f, 0.9, 1), 0, Head, FontStyle.Bold, 5, Ink, 6);
                return true;
            }
            case "s_end":
            {
                DeepBg(g, t, 1, 0, 1);
                double len = 1900; Shark(g, W / 2.0, H * 0.5, len, -90 + 6 * Math.Sin(t * 0.4), t, new SharkOpt { pale = 0.35, eye = 1.5, alpha = 0.85 });
                double a = Fade(lt, 0.1, c.Dur + 1, 0.3, 0.3), sc = Back(Lin(lt, 0.1, 0.45));
                var st = g.Save(); g.TranslateTransform(W / 2f, F(H * 0.15)); g.ScaleTransform(F(Math.Max(0.01, sc)), F(Math.Max(0.01, sc)));
                ThumbText(g, "WHY WON'T", 120, 0, -75, Color.White, 0, 1000);
                ThumbText(g, "THIS SHARK DIE?", 110, 0, 70, Cold, 0, 1000);
                g.Restore(st);
                double b = Fade(lt, c.L(0) + 1.5, c.Dur + 1, 0.3, 0.3) * (0.75 + 0.25 * Math.Sin(t * 6));
                using (var path = RoundRect(W / 2.0 - 380, H * 0.86 - 60, 760, 120, 60)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, path);
                Txt(g, "FULL STORY ON THE CHANNEL", 46, W / 2.0, H * 0.86, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 2);
                return true;
            }
            case "eye_open":
            {
                DeepBg(g, t, 1, 0, 0.8);
                double tb = c.Cue("boom", c.Dur * 0.7);
                double snap = EOut(Lin(lt, tb - 0.05, tb + 0.25));
                double z = LogLerp(9, 13, SmT(lt, 0, tb)) * (1 + 0.25 * snap);   // creeping push-in, then a hard punch on "still alive"
                double len = 1000 * z;
                var e = SharkEye(0, 0, len, -4);
                var o = new SharkOpt { alpha = 0.8 + 0.2 * Lin(lt, 0, 0.6), eye = 0.5 + 1.6 * snap, pale = 0.35 };
                Shark(g, W / 2.0 - e.X, H / 2.0 - e.Y, len, -4, t, o);
                Glow(g, W / 2.0, H / 2.0, 120 + 380 * snap, Cold, 0.15 + 0.6 * snap * (1 - 0.5 * Lin(lt, tb + 0.4, tb + 2)));
                if (snap > 0 && lt < tb + 0.25) using (var br = new SolidBrush(Color.FromArgb(B(200 * (1 - Lin(lt, tb, tb + 0.25))), 220, 240, 255))) g.FillRectangle(br, 0, 0, W, H);
                Vignette(g, 1);
                return true;
            }
            case "head_on":
            {
                // front view: the shark coming straight at the camera out of the dark
                DeepBg(g, t, 1, 0, 1);
                double k = Math.Pow(SmT(lt, 0, c.Dur + 0.4), 1.6);
                double sc = Mix(0.25, 1.9, k), cx = W / 2.0 + 30 * Math.Sin(t * 0.5), cy = H * 0.52 + 20 * Math.Sin(t * 0.37);
                double hw = 330 * sc, hh2 = 250 * sc;
                Glow(g, cx, cy, hw * 1.6, Color.FromArgb(70, 110, 140), 0.35);
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(F(cx - hw), F(cy - hh2), F(2 * hw), F(2 * hh2));
                    using (var br = new PathGradientBrush(path) { CenterPoint = new PointF(F(cx), F(cy - hh2 * 0.35)), CenterColor = Color.FromArgb(255, 108, 116, 122), SurroundColors = new[] { Color.FromArgb(255, 22, 26, 30) } }) g.FillPath(br, path);
                }
                using (var br = new SolidBrush(Color.FromArgb(255, 24, 28, 32)))   // pectoral fins
                {
                    g.FillPolygon(br, new[] { new PointF(F(cx - hw * 0.8), F(cy + hh2 * 0.2)), new PointF(F(cx - hw * 2.0), F(cy + hh2 * 0.9)), new PointF(F(cx - hw * 0.7), F(cy + hh2 * 0.6)) });
                    g.FillPolygon(br, new[] { new PointF(F(cx + hw * 0.8), F(cy + hh2 * 0.2)), new PointF(F(cx + hw * 2.0), F(cy + hh2 * 0.9)), new PointF(F(cx + hw * 0.7), F(cy + hh2 * 0.6)) });
                }
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    double ex = cx + sd * hw * 0.72, ey = cy - hh2 * 0.18;
                    Glow(g, ex, ey, 60 * sc, Cold, 0.9);
                    Disc(g, ex, ey, 16 * sc, Color.FromArgb(220, 238, 245), 1);
                    using (var p = new Pen(Color.FromArgb(230, 225, 210), F(3 * sc))) g.DrawBezier(p, F(ex), F(ey + 14 * sc), F(ex + sd * 6 * sc), F(ey + 40 * sc), F(ex - sd * 4 * sc), F(ey + 60 * sc), F(ex + sd * 3 * sc), F(ey + 80 * sc + 6 * sc * Math.Sin(t * 2)));
                }
                using (var p = new Pen(Color.FromArgb(255, 10, 10, 12), F(10 * sc))) g.DrawArc(p, F(cx - hw * 0.55), F(cy + hh2 * 0.15), F(hw * 1.1), F(hh2 * 0.7), 200, 140);
                using (var br = new SolidBrush(Color.FromArgb(230, 215, 210, 195)))
                    for (int q = 0; q < 9; q++) { double tx = cx - hw * 0.42 + q * hw * 0.105, ty = cy + hh2 * 0.24 - Math.Sin(Math.PI * q / 8) * hh2 * 0.07; g.FillPolygon(br, new[] { new PointF(F(tx - 7 * sc), F(ty)), new PointF(F(tx + 7 * sc), F(ty)), new PointF(F(tx), F(ty + 18 * sc)) }); }
                Vignette(g, 1);
                return true;
            }
            case "retina":
            {
                DeepBg(g, t, 0.95, 0, 0.6);
                double cx = 660, cy = 520, R = 330, a = Fade(lt, 0.1, c.Dur + 1, 0.4, 0.3);
                // cross-section of the back of the eye: layers + rod cells
                for (int i = 0; i < 5; i++) Ring(g, cx, cy, R - i * 14, Lerp(Color.FromArgb(200, 120, 110), Color.FromArgb(150, 190, 210), i / 4.0), 12, a * 0.8);
                var r = new Random(3);
                double live = SmT(lt, c.Cue("boom", 4), c.Cue("boom", 4) + 1.2);
                for (int i = 0; i < 70; i++)
                {
                    double an = Math.PI * (0.65 + 0.7 * i / 69.0), r0 = R - 80, r1 = R - 150 - 30 * r.NextDouble();
                    double x0 = cx + r0 * Math.Cos(an), y0 = cy + r0 * Math.Sin(an), x1 = cx + r1 * Math.Cos(an), y1 = cy + r1 * Math.Sin(an);
                    Line(g, x0, y0, x1, y1, Lerp(Color.FromArgb(90, 100, 110), Bio, live), 6, a);
                    if (live > 0) Glow(g, x1, y1, 10, Bio, live * (0.5 + 0.5 * Math.Sin(t * 4 + i)));
                }
                Glow(g, cx - 120, cy, 90, Color.FromArgb(240, 245, 250), 0.6 * a);
                Txt(g, "ROD CELLS ONLY · BUILT FOR THE DARK", 30, 1360, 330, Cold, Fade(lt, 1.5, c.Dur + 1, 0.4, 0.3), 0, Head, FontStyle.Bold, 0, null, 2);
                Txt(g, "SHARKS 100+ YEARS OLD", 30, 1360, 400, Soft, Fade(lt, 1.0, c.Dur + 1, 0.4, 0.3), 0, Head, FontStyle.Regular, 0, null, 3);
                Txt(g, "NO SIGN OF DECAY", 56, 1360, 520, Bio, live, 0, Head, FontStyle.Bold, 5, Ink, 3);
                Txt(g, "ILLUSTRATION", 18, W - 60, H - 44, Soft, 0.5, 1, Body, FontStyle.Regular, 0, null, 2);
                return true;
            }
            case "fishery":
            {
                // 1700s: night, sea ice, a hole, lamps burning shark-liver oil
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(10, 14, 28), Color.FromArgb(40, 46, 60), 90f)) g.FillRectangle(br, 0, 0, W, H);
                Space(g, t, 0, 0, 1, "teal", 0.15, 0.5);
                using (var br = new LinearGradientBrush(new Rectangle(0, 620, W, 460), Color.FromArgb(200, 214, 226), Color.FromArgb(120, 136, 150), 90f)) g.FillRectangle(br, 0, 620, W, 460);
                using (var br = new SolidBrush(Color.FromArgb(255, 4, 10, 18))) g.FillEllipse(br, 760, 720, 400, 110);
                double pull = 0.5 + 0.5 * Math.Sin(t * 0.8);
                Line(g, 960, 300, 960, 760, Color.FromArgb(60, 50, 40), 4, 1);
                using (var br = new SolidBrush(Color.FromArgb(255, 30, 24, 20)))   // two hunters, silhouettes
                    foreach (var hx in new[] { 700.0, 1220 })
                    { g.FillEllipse(br, F(hx - 26), 470, 52, 52); g.FillRectangle(br, F(hx - 34), 520, 68, 130); g.FillRectangle(br, F(hx - 30), 650, 24, 80); g.FillRectangle(br, F(hx + 6), 650, 24, 80); }
                Line(g, 700, 560, 960, 400 + 20 * pull, Color.FromArgb(30, 24, 20), 10, 1);
                foreach (var lx in new[] { 380.0, 1560 })   // oil lamps
                {
                    Glow(g, lx, 600, 180, Color.FromArgb(255, 180, 90), 0.5 + 0.1 * Math.Sin(t * 9 + lx));
                    Disc(g, lx, 600, 14, Color.FromArgb(255, 230, 170), 1);
                }
                double a2 = Fade(lt, c.L(1) + 0.3, c.L(2), 0.4, 0.4);
                Txt(g, "LIVER OIL → LAMPS · UNTIL SYNTHETIC OIL TOOK OVER", 32, W / 2.0, 980, Color.FromArgb(255, 210, 150), a2, 0, Head, FontStyle.Bold, 4, Ink, 2);
                double a3 = Fade(lt, c.Cue("boom", 99) - 0.1, c.L(2), 0.2, 0.4);
                Txt(g, "THE OLDEST WAS ALREADY ALIVE", 54, W / 2.0, 180, Color.White, a3, 0, Serif, FontStyle.Italic);
                Txt(g, "ILLUSTRATION", 18, W - 60, H - 44, Soft, 0.5, 1, Body, FontStyle.Regular, 0, null, 2);
                return true;
            }
            case "legend":
            {
                DeepBg(g, t, 0.7, 0.4, 1);
                double ph = c.Idx == 0 ? Lin(lt, 0, c.E(0)) : 1;
                // the cloth drifting down, unfolding into the shark
                double cx = Mix(300, 960, ph), cy = Mix(150, 520, ph);
                if (lt < c.L(1) + 0.5)
                {
                    using (var br = new SolidBrush(Color.FromArgb(B(230 * (1 - Lin(lt, c.L(1) - 1, c.L(1) + 0.5))), 230, 220, 180)))
                        g.FillPolygon(br, new[] { new PointF(F(cx - 60), F(cy - 30 + 10 * Math.Sin(t * 2))), new PointF(F(cx + 50), F(cy - 40)), new PointF(F(cx + 70 + 10 * Math.Sin(t * 3)), F(cy + 30)), new PointF(F(cx - 40), F(cy + 45)) });
                }
                double sh = SmT(lt, c.L(1) - 1, c.L(1) + 1.5);
                Glow(g, 960, 540, 520 * sh, Color.FromArgb(120, 230, 210), 0.35 * sh);
                Shark(g, 960, 540, 1300 * Math.Max(0.05, sh), -4, t, new SharkOpt { alpha = sh, pale = 0.45, eye = 1.4 });
                double na = Fade(lt, c.Cue("moan", 2.5), c.Dur + 1, 0.4, 0.3);
                Txt(g, "SKALUGSUAK", 90, W / 2.0, 140, Color.FromArgb(210, 240, 235), na, 0, Serif, FontStyle.Bold, 0, null, 8, 0.6);
                Txt(g, "INUIT LEGEND", 28, W / 2.0, 210, Soft, na, 0, Head, FontStyle.Regular, 0, null, 8);
                double sa = Fade(lt, c.Cue("bell", 99) - 0.1, c.Dur + 1, 0.4, 0.3);
                Txt(g, "SEDNA, GODDESS OF THE DEEP", 44, W / 2.0, 930, Color.FromArgb(255, 215, 150), sa, 0, Head, FontStyle.Bold, 4, Ink, 4);
                Txt(g, "ILLUSTRATION", 18, W - 60, H - 44, Soft, 0.5, 1, Body, FontStyle.Regular, 0, null, 2);
                return true;
            }
            case "muscle":
            {
                DeepBg(g, t, 0.9, 0.1, 0.7);
                double px = 300, py = 230, pw = 1320, ph = 540, a = Fade(lt, 0.2, c.Dur + 1, 0.4, 0.3);
                Panel(g, px, py, pw, ph, a);
                Line(g, px + 100, py + ph - 80, px + pw - 60, py + ph - 80, Color.White, 2, a); Line(g, px + 100, py + 50, px + 100, py + ph - 80, Color.White, 2, a);
                Txt(g, "SHARK AGE (YEARS)", 24, px + pw / 2.0, py + ph - 40, Soft, a, 0, Head, FontStyle.Regular, 0, null, 3);
                Txt(g, "MUSCLE METABOLISM", 24, px + 60, py + 34, Soft, a, -1, Head, FontStyle.Regular, 0, null, 2);
                double k = Lin(lt, c.L(0) + 3, c.L(0) + 7);
                var typ = new List<PointF>(); var shk = new List<PointF>();
                for (double u = 0; u <= k + 1e-6; u += 0.02)
                {
                    double x = Mix(px + 120, px + pw - 80, u);
                    typ.Add(new PointF(F(x), F(py + 120 + 300 * u * u)));
                    shk.Add(new PointF(F(x), F(py + 150 + 10 * Math.Sin(u * 12))));
                }
                if (typ.Count > 1)
                {
                    using (var p = new Pen(A(Color.FromArgb(220, 120, 110), a * 0.8), 4f) { DashStyle = DashStyle.Dash }) g.DrawLines(p, typ.ToArray());
                    using (var p = new Pen(A(Bio, a), 6f)) g.DrawLines(p, shk.ToArray());
                }
                Txt(g, "60", 22, px + 120, py + ph - 55, Soft, a, 0, Head, FontStyle.Regular); Txt(g, "200", 22, px + pw - 80, py + ph - 55, Soft, a, 0, Head, FontStyle.Regular);
                Txt(g, "GREENLAND SHARK: FLAT", 28, px + pw - 90, py + 115, Bio, a * Lin(k, 0.8, 1), 1, Head, FontStyle.Bold);
                Txt(g, "TYPICAL AGEING (ILLUSTRATIVE)", 24, px + pw - 90, py + 380, Color.FromArgb(220, 140, 130), a * Lin(k, 0.8, 1), 1, Head, FontStyle.Regular);
                Txt(g, "EARLY RESULT · 2024 · 23 SHARKS", 26, W / 2.0, 120, Soft, Fade(lt, c.L(1), c.Dur + 1, 0.4, 0.3), 0, Head, FontStyle.Bold, 0, null, 4);
                return true;
            }
            case "eye_open_unused":
            {
                return false;
            }
            case "shark_pass":
            {
                DeepBg(g, t, 0.85, 0.15, 1);
                double k = Lin(lt, -0.5, c.Dur + 2);
                double len = 1500, x = Mix(-900, W + 700, k), y = H * 0.55 + 30 * Math.Sin(t * 0.3);
                Shark(g, x, y, len, -3, t, new SharkOpt { pale = 0.45 });
                string[] tags = { "SLOWER THAN YOU WALK", "PARASITES ON ITS EYES", "POISONOUS FLESH" };
                double[] at = { c.L(0) + 0.3, c.Cue("pop", c.L(0) + 2, 0), c.Cue("pop", c.L(0) + 3, 1) };
                for (int i = 0; i < 3; i++)
                {
                    double a = Fade(lt, at[i], c.L(1) + 0.2, 0.15, 0.4);
                    double sc = Back(Lin(lt, at[i], at[i] + 0.3));
                    var st = g.Save(); g.TranslateTransform(F(W / 2.0), F(190 + i * 95)); g.ScaleTransform(F(Math.Max(0.01, sc)), F(Math.Max(0.01, sc)));
                    Txt(g, tags[i], 64, 0, 0, i == 2 ? Color.FromArgb(255, 110, 90) : Color.White, a, 0, Head, FontStyle.Bold, 5, Ink, 3);
                    g.Restore(st);
                }
                return true;
            }
            case "title_card":
            {
                DeepBg(g, t, 1, 0, 1);
                SharkSil(g, W / 2.0 + 80 * Math.Sin(t * 0.1), H * 0.62, 1700, Color.FromArgb(20, 40, 55), 0.9);
                var ep = new PointF(F(W / 2.0 + 80 * Math.Sin(t * 0.1) + 330), F(H * 0.62 - 40));
                Glow(g, ep.X, ep.Y, 60, Cold, 0.5 + 0.2 * Math.Sin(t * 2));
                double a = Fade(lt, 0.1, c.Dur + 1, 0.6, 0.3);
                double sc = Mix(1.06, 1, EOut(Lin(lt, 0, 1.2)));
                var st = g.Save(); g.TranslateTransform(W / 2f, 300f); g.ScaleTransform(F(sc), F(sc));
                Txt(g, "WHY WON'T", 120, 0, -70, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 10, 0.5);
                Txt(g, "THIS SHARK DIE?", 120, 0, 70, Cold, a, 0, Head, FontStyle.Bold, 0, null, 10, 0.5);
                g.Restore(st);
                double tb = c.Cue("boom", 99);
                double ba = Fade(lt, tb - 0.05, c.L(1) + 0.3, 0.1, 0.5);
                if (ba > 0)
                {
                    Glow(g, W / 2.0, 900, 300, Color.FromArgb(255, 170, 90), ba * 0.7);
                    Txt(g, "NUCLEAR BOMBS?", 54, W / 2.0, 900, Color.FromArgb(255, 190, 120), ba, 0, Head, FontStyle.Bold, 4, Ink, 4);
                }
                double qa = Fade(lt, c.L(1) + 0.3, c.Dur + 1, 0.4, 0.3);
                Txt(g, "THIS COLD · THIS DARK · THIS LONG", 40, W / 2.0, 900, Cold, qa, 0, Head, FontStyle.Regular, 4, Ink, 6);
                return true;
            }
            case "no_rings":
            {
                DeepBg(g, t, 0.8, 0.1, 0.6);
                double a1 = Fade(lt, 0.4, c.Dur + 1, 0.4, 0.3), a2 = Fade(lt, c.L(0) + 4.5, c.Dur + 1, 0.4, 0.3);
                Panel(g, 180, 220, 700, 600, a1);
                for (int i = 12; i >= 1; i--) Ring(g, 530, 500, i * 18, i % 2 == 0 ? Color.FromArgb(230, 210, 170) : Color.FromArgb(160, 130, 100), 6, a1);
                Disc(g, 530, 500, 14, Color.FromArgb(240, 220, 180), a1);
                Txt(g, "MOST FISH", 44, 530, 760, Color.White, a1, 0, Head, FontStyle.Bold, 0, null, 3);
                Txt(g, "GROWTH RINGS = AGE", 28, 530, 800, Soft, a1, 0, Head, FontStyle.Regular, 0, null, 3);
                Panel(g, 1040, 220, 700, 600, a2, Red);
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(1240, 350, 300, 300);
                    using (var br = new PathGradientBrush(path) { CenterColor = A(Color.FromArgb(200, 210, 215), a2), SurroundColors = new[] { A(Color.FromArgb(110, 125, 135), a2) } }) g.FillPath(br, path);
                }
                Txt(g, "?", 180, 1390, 500, Color.FromArgb(255, 110, 90), a2, 0, Head, FontStyle.Bold, 6, Ink);
                Txt(g, "GREENLAND SHARK", 44, 1390, 760, Color.White, a2, 0, Head, FontStyle.Bold, 0, null, 3);
                Txt(g, "SOFT CARTILAGE · NO RINGS", 28, 1390, 800, Soft, a2, 0, Head, FontStyle.Regular, 0, null, 3);
                return true;
            }
            case "lens":
            {
                DeepBg(g, t, 0.95, 0, 0.5);
                double cx = W / 2.0, cy = 520, z = Mix(1.0, 1.15, SmT(lt, 0, c.Dur));
                Glow(g, cx, cy, 420 * z, ColdD, 0.35);
                int nL = 11;
                for (int i = nL; i >= 1; i--)
                {
                    double rr = i * 30 * z, a = Lin(lt, 0.3 + (nL - i) * 0.08, 0.6 + (nL - i) * 0.08);
                    Color c1 = Lerp(Color.FromArgb(120, 170, 200), Color.FromArgb(200, 230, 245), i / (double)nL);
                    using (var br = new SolidBrush(A(c1, a * 0.35))) g.FillEllipse(br, F(cx - rr), F(cy - rr * 0.82), F(2 * rr), F(2 * rr * 0.82));
                    Ring(g, cx, cy, rr, Color.FromArgb(220, 240, 250), 1.5, a * 0.5);
                }
                double cap = SmT(lt, c.L(1), c.L(1) + 0.8);
                double pulse = 1 + 0.15 * cap * Math.Sin(t * 4);
                Glow(g, cx, cy, 70 * z * pulse, Color.FromArgb(255, 220, 150), 0.6 + 0.4 * cap);
                Disc(g, cx, cy, 26 * z, Color.FromArgb(255, 235, 190), 1);
                double la = Fade(lt, c.L(0) + 2.5, c.Dur + 1, 0.4, 0.3);
                Callout(g, cx, cy, cx + 360, cy - 250, "CENTRE: FORMED BEFORE BIRTH", la, Gold);
                Callout(g, cx + 300 * z, cy, cx + 420, cy + 260, "OUTER LAYERS: ADDED LATER", la * 0.9, Cold);
                Txt(g, "TIME CAPSULE", 70, W / 2.0, 940, Gold, Fade(lt, c.Cue("bell", c.L(1) + 3), c.Dur + 1, 0.2, 0.3), 0, Head, FontStyle.Bold, 5, Ink, 6, 0.6);
                Txt(g, "INSIDE THE EYE LENS", 32, W / 2.0, 120, Soft, Fade(lt, 0.3, c.Dur + 1, 0.4, 0.3), 0, Head, FontStyle.Regular, 0, null, 8);
                return true;
            }
            case "bomb":
            {
                double tb = c.Cue("boom", c.L(0) + 1);
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(30, 26, 40), Color.FromArgb(70, 50, 40), 90f)) g.FillRectangle(br, 0, 0, W, H);
                double k = EOut(Lin(lt, tb, tb + 3.5));
                if (lt > tb - 0.05)
                {
                    double bx = 560, by = 760;
                    Glow(g, bx, by - 260 * k, 520 * k + 40, Color.FromArgb(255, 160, 80), 0.6 * (1 - 0.4 * k));
                    using (var br = new SolidBrush(Color.FromArgb(B(230 * Math.Min(1, k * 2)), 190, 120, 80))) g.FillRectangle(br, F(bx - 30), F(by - 260 * k), 60, F(260 * k));
                    for (int i = 0; i < 9; i++) Disc(g, bx + Math.Cos(i * 0.7) * 120 * k, by - 300 * k + Math.Sin(i * 1.3) * 50 * k, 90 * k, Color.FromArgb(220, 150, 100), 0.85);
                    Glow(g, bx, by - 300 * k, 140 * k, Color.FromArgb(255, 230, 170), 0.6);
                }
                using (var br = new SolidBrush(Color.FromArgb(25, 20, 22))) g.FillRectangle(br, 0, 760, W, H - 760);
                // C-14 graph on the right
                double ga = Fade(lt, tb + 1.0, c.Dur + 1, 0.5, 0.3);
                Panel(g, 980, 180, 820, 520, ga);
                double gx0 = 1040, gx1 = 1760, gy0 = 640, gy1 = 240;
                Line(g, gx0, gy0, gx1, gy0, Color.White, 2, ga); Line(g, gx0, gy0, gx0, gy1, Color.White, 2, ga);
                var pts = new List<PointF>(); double pg = Lin(lt, tb + 1.2, tb + 4);
                for (double yr = 1940; yr <= 1940 + 60 * pg; yr += 0.5)
                {
                    double v = yr < 1954 ? 0.05 : 0.05 + 0.95 * Math.Exp(-Math.Pow((yr - 1964) / (yr < 1964 ? 4.0 : 14.0), 2));
                    pts.Add(new PointF(F(Mix(gx0, gx1, (yr - 1940) / 60)), F(Mix(gy0, gy1, v))));
                }
                if (pts.Count > 1) using (var p = new Pen(A(Color.FromArgb(255, 170, 90), ga), 5f)) g.DrawLines(p, pts.ToArray());
                Txt(g, "1940", 22, gx0, gy0 + 26, Soft, ga, 0, Head, FontStyle.Regular); Txt(g, "2000", 22, gx1, gy0 + 26, Soft, ga, 0, Head, FontStyle.Regular);
                Txt(g, "RADIOACTIVE CARBON IN THE AIR", 26, (gx0 + gx1) / 2, 210, Soft, ga, 0, Head, FontStyle.Regular, 0, null, 2);
                Txt(g, "BOMB SPIKE", 30, Mix(gx0, gx1, 24 / 60.0) + 40, gy1 + 10, Color.FromArgb(255, 190, 120), ga * Lin(pg, 0.45, 0.6), -1, Head, FontStyle.Bold);
                double oa = Fade(lt, c.L(1), c.Dur + 1, 0.4, 0.3);
                if (oa > 0) for (int i = 0; i < 5; i++) Arrow(g, 1100 + i * 140, 720, 1080 + i * 140, 900 + 20 * Math.Sin(t * 2 + i), Cold, 4, oa);
                Txt(g, "INTO THE OCEAN · INTO EVERY NEWBORN ANIMAL", 30, 1390, 990, Cold, oa, 0, Head, FontStyle.Bold, 4, Ink, 2);
                Txt(g, "ILLUSTRATION", 18, W - 60, H - 44, Soft, 0.5, 1, Body, FontStyle.Regular, 0, null, 2);
                return true;
            }
            case "sharks28":
            {
                DeepBg(g, t, 0.9, 0.05, 0.6);
                double hl = SmT(lt, c.L(1) + 2.0, c.L(1) + 3.0);
                for (int i = 0; i < 28; i++)
                {
                    int col = i % 7, row = i / 7;
                    double sz = 70 + i * 6.2, x = 230 + col * 245, y = 260 + row * 165;
                    double pop = Back(Lin(lt, 0.3 + i * 0.05, 0.6 + i * 0.05));
                    bool young = i < 5;
                    Color cc = young ? Bio : Color.FromArgb(120, 140, 155);
                    if (young) Glow(g, x, y, sz * 0.7, Bio, 0.3 * pop);
                    SharkSil(g, x, y, sz * Math.Max(0.01, pop), cc, (i == 27 ? 1 : 1 - 0.6 * hl) * 0.9);
                }
                double a = Fade(lt, c.L(0) + 1.5, c.L(1) + 0.3, 0.4, 0.4);
                Txt(g, "GLOWING = BORN AFTER THE BOMBS", 34, W / 2.0, 120, Bio, a, 0, Head, FontStyle.Bold, 4, Ink, 3);
                if (hl > 0) { Ring(g, 230 + 6 * 245, 260 + 3 * 165, 150, Gold, 5, hl); Txt(g, "THE LARGEST · ~5 M", 32, 230 + 6 * 245 - 20, 260 + 3 * 165 - 180, Gold, hl, 1, Head, FontStyle.Bold, 4, Ink, 2); }
                return true;
            }
            case "age392":
            {
                DeepBg(g, t, 0.95, 0, 0.8);
                Shark(g, W / 2.0 + 40 * Math.Sin(t * 0.2), 430, 1500, -2, t, new SharkOpt { pale = 0.55, eye = 1 });
                double ra = Fade(lt, c.L(1) - 0.1, c.Dur + 1, 0.4, 0.3);
                if (ra > 0)
                {
                    double x0 = 460, x1 = 1460, y = 760; Func<double, double> X = v => Mix(x0, x1, (v - 250) / 300.0);
                    Line(g, X(272), y, X(512), y, Cold, 10, ra);
                    foreach (var v in new[] { 272.0, 392, 512 }) { Line(g, X(v), y - 22, X(v), y + 22, Color.White, 4, ra); Txt(g, v.ToString("0"), 40, X(v), y + 60, v == 392 ? Gold : Color.White, ra, 0, Head, FontStyle.Bold); }
                    Txt(g, "± 120 YEARS", 30, X(392), y - 50, Cold, ra, 0, Head, FontStyle.Bold, 0, null, 3);
                    double lo = Lin(lt, c.Cue("pop", c.L(1) + 4), c.Cue("pop", c.L(1) + 4) + 0.4);
                    Ring(g, X(272), y, 40, Gold, 4, ra * lo);
                }
                return true;
            }
            case "usa_timeline":
            {
                DeepBg(g, t, 0.9, 0, 0.6);
                double x0 = 160, x1 = 1760, y = 560; Func<double, double> X = yr => Mix(x0, x1, (yr - 1480) / (2026 - 1480));
                Line(g, x0, y, x1, y, Color.FromArgb(150, 170, 190), 4, 1);
                foreach (var yr in new[] { 1500, 1600, 1700, 1800, 1900, 2000 }) { Line(g, X(yr), y - 12, X(yr), y + 12, Soft, 2, 0.8); Txt(g, yr.ToString(), 24, X(yr), y + 40, Soft, 0.8, 0, Head, FontStyle.Regular); }
                double ka = EOut(Lin(lt, 0.2, 1.4));
                using (var br = new SolidBrush(A(Cold, 0.35 * ka))) g.FillRectangle(br, F(X(1504)), F(y - 30), F((X(1744) - X(1504)) * ka), 60);
                Txt(g, "SHARK BORN (ESTIMATE RANGE)", 30, (X(1504) + X(1744)) / 2, y - 70, Cold, ka, 0, Head, FontStyle.Bold, 0, null, 2);
                double tb = c.Cue("boom", c.L(0) + 2);
                double ua = Lin(lt, tb - 0.1, tb + 0.2);
                if (ua > 0)
                {
                    double ux = X(1776), dy = -120 * (1 - Back(Lin(lt, tb - 0.1, tb + 0.3)));
                    Line(g, ux, y + 30, ux, y - 180 + dy, Color.White, 4, ua);
                    using (var br = new SolidBrush(A(Red, ua))) g.FillPolygon(br, new[] { new PointF(F(ux), F(y - 180 + dy)), new PointF(F(ux + 110), F(y - 150 + dy)), new PointF(F(ux), F(y - 120 + dy)) });
                    Txt(g, "1776 · USA FOUNDED", 34, ux, y - 220 + dy, Color.White, ua, 0, Head, FontStyle.Bold, 4, Ink, 2);
                }
                double ea = Fade(lt, c.L(1) + 0.1, c.Dur + 1, 0.6, 0.3);
                Txt(g, "...AND IT'S NOT THE STRANGEST PART", 50, W / 2.0, 900, Color.FromArgb(255, 120, 100), ea, 0, Serif, FontStyle.Italic, 0, null, 1);
                return true;
            }
            case "scale":
            {
                DeepBg(g, t, 0.55, 0.5, 1);
                double sy = 560;
                Shark(g, 1100, sy, 1300, 0, t, new SharkOpt { pale = 0.5 });
                // diver silhouette for scale (1.8 m vs 6.5 m)
                double dh = 1300 * 1.8 / 6.5, dx = 300, dy = sy + 140;
                Glow(g, dx, dy - dh / 2, dh * 0.9, Cold, 0.25);
                using (var br = new SolidBrush(Color.FromArgb(235, 150, 190, 210)))
                {
                    g.FillEllipse(br, F(dx - 18), F(dy - dh), 36, 36);
                    g.FillRectangle(br, F(dx - 22), F(dy - dh + 36), 44, F(dh * 0.45));
                    g.FillRectangle(br, F(dx - 20), F(dy - dh * 0.45), 16, F(dh * 0.45)); g.FillRectangle(br, F(dx + 4), F(dy - dh * 0.45), 16, F(dh * 0.45));
                }
                Txt(g, "YOU", 28, dx, dy + 30, Color.White, 1, 0, Head, FontStyle.Bold, 0, null, 3);
                double a = Fade(lt, c.L(0) + 4, c.Dur + 1, 0.4, 0.3);
                Line(g, 450, sy + 240, 1750, sy + 240, Gold, 3, a); Line(g, 450, sy + 225, 450, sy + 255, Gold, 3, a); Line(g, 1750, sy + 225, 1750, sy + 255, Gold, 3, a);
                Txt(g, "~6.5 METRES · ~1 TONNE", 48, 1100, sy + 300, Gold, a, 0, Head, FontStyle.Bold, 4, Ink, 3);
                double ta = Fade(lt, c.Cue("creak", 2) - 0.2, c.Dur + 1, 0.4, 0.3);
                Txt(g, "WATER: BARELY ABOVE FREEZING", 34, W / 2.0, 120, Cold, ta, 0, Head, FontStyle.Bold, 4, Ink, 3);
                return true;
            }
            case "speed":
            {
                DeepBg(g, t, 0.7, 0.3, 0.8);
                if (c.Idx == 0 || lt < c.L(1) - 0.2)
                {
                    double tt = Math.Max(0, lt - 0.5);
                    double walk = 1.4, shark = 0.34, px = 60;   // px per metre per second display
                    double hx = Math.Min(1700, 240 + walk * tt * px * 1.6), sx2 = Math.Min(1700, 240 + shark * tt * px * 1.6);
                    Line(g, 240, 380, 1700, 380, Color.FromArgb(90, 120, 150), 3, 0.8); Line(g, 240, 640, 1700, 640, Color.FromArgb(90, 120, 150), 3, 0.8);
                    Txt(g, "YOU WALKING · ~1.4 m/s", 30, 240, 320, Color.White, 1, -1, Head, FontStyle.Bold, 0, null, 2);
                    Txt(g, "GREENLAND SHARK · 0.34 m/s", 30, 240, 580, Cold, 1, -1, Head, FontStyle.Bold, 0, null, 2);
                    Disc(g, hx, 380, 18, Color.White, 1);
                    Shark(g, sx2 + 120, 640, 240, 0, t, new SharkOpt { pale = 0.5, parasite = 0 });
                }
                else
                {
                    double ph = t * 2 * Math.PI / 6.7;
                    Shark(g, W / 2.0, 520, 1400, 0, t, new SharkOpt { pale = 0.5, tailSpeed = 1.0 });
                    double beat = Math.Pow(Math.Max(0, Math.Cos(ph)), 30);
                    Ring(g, 330, 520, 60 + 40 * beat, Cold, 4, 0.4 + 0.6 * beat);
                    Txt(g, "1 TAIL BEAT", 30, 330, 640, Cold, 1, 0, Head, FontStyle.Bold, 0, null, 2);
                    Txt(g, "EVERY ~6.7 s", 26, 330, 680, Soft, 1, 0, Head, FontStyle.Regular, 0, null, 2);
                }
                return true;
            }
            case "parasite":
            {
                DeepBg(g, t, 1, 0, 0.7);
                double z = LogLerp(3.5, 9, SmT(lt, 0, c.Dur));
                double len = 1000 * z; var e = SharkEye(0, 0, len, 0);
                Shark(g, W * 0.42 - e.X, H * 0.45 - e.Y, len, 0, t, new SharkOpt { pale = 0.35, eye = 1.2 });
                double ca = Fade(lt, c.L(1) + 1.2, c.Dur + 1, 0.4, 0.3);
                Callout(g, W * 0.42 + 4, H * 0.45 + 60, W * 0.42 + 380, H * 0.45 + 240, "PARASITIC COPEPOD, CLAMPED TO THE EYE", ca, Color.FromArgb(240, 225, 200));
                double td = c.Cue("drop", c.L(1) + 8);
                double blind = SmT(lt, td, td + 1.0);
                if (blind > 0) using (var br = new SolidBrush(Color.FromArgb(B(165 * blind), 200, 215, 220))) g.FillRectangle(br, 0, 0, W, H);
                Txt(g, "PRACTICALLY BLIND?", 90, W / 2.0, H / 2.0, Color.FromArgb(40, 50, 60), blind, 0, Head, FontStyle.Bold, 0, null, 6);
                return true;
            }
            case "growth":
            {
                DeepBg(g, t, 0.8, 0.15, 0.8);
                double yrs = 60 * Lin(lt, 0.5, c.Dur), cm = yrs * 0.8;
                Panel(g, 260, 260, 1400, 380, 1);
                for (int i = 0; i <= 50; i += 5) { double x = 320 + i * 25.6; Line(g, x, 560, x, i % 10 == 0 ? 520 : 540, Color.White, 2, 0.8); if (i % 10 == 0) Txt(g, i + " cm", 22, x, 595, Soft, 1, 0, Head, FontStyle.Regular); }
                using (var br = new SolidBrush(A(Cold, 0.7))) g.FillRectangle(br, 320, 460, F(cm * 25.6), 40);
                Txt(g, string.Format("{0:0} YEARS", yrs), 60, 960, 340, Color.White, 1, 0, Head, FontStyle.Bold, 0, null, 3);
                Txt(g, string.Format("+{0:0} cm", cm), 40, 320 + cm * 25.6 + 20, 480, Cold, 1, -1, Head, FontStyle.Bold);
                return true;
            }
            case "maturity":
            {
                DeepBg(g, t, 0.9, 0, 0.8);
                double x0 = 220, x1 = 1700, y = 520; double f = EInOut(Lin(lt, 0.4, c.L(0) + 4.5));
                using (var br = new SolidBrush(Color.FromArgb(40, 60, 80))) g.FillRectangle(br, F(x0), F(y - 30), F(x1 - x0), 60);
                using (var br = new LinearGradientBrush(new RectangleF(F(x0), F(y - 30), F(x1 - x0), 60), Cold, ColdD, 0f)) g.FillRectangle(br, F(x0), F(y - 30), F((x1 - x0) * f), 60);
                Txt(g, "0", 28, x0, y + 70, Soft, 1, 0, Head, FontStyle.Regular); Txt(g, "150 YEARS: ADULT", 32, x1, y + 70, Gold, Lin(f, 0.95, 1), 0, Head, FontStyle.Bold);
                // two human lifetimes for comparison
                double ha = Fade(lt, c.L(0) + 2.5, c.Dur + 1, 0.4, 0.3);
                for (int i = 0; i < 2; i++)
                {
                    double hx0 = x0 + (x1 - x0) * i * 0.5, hx1 = hx0 + (x1 - x0) * 0.5 - 8;
                    using (var br = new SolidBrush(A(Color.FromArgb(200, 120, 100), ha * 0.8))) g.FillRectangle(br, F(hx0), F(y - 110), F(hx1 - hx0), 22);
                    Txt(g, "A HUMAN LIFETIME", 22, (hx0 + hx1) / 2, y - 140, Color.FromArgb(230, 160, 140), ha, 0, Head, FontStyle.Regular, 0, null, 2);
                }
                Txt(g, "...BEFORE A SINGLE PUP", 56, W / 2.0, 850, Color.White, Fade(lt, c.L(1), c.Dur + 1, 0.6, 0.3), 0, Serif, FontStyle.Italic);
                return true;
            }
            case "report1957":
            {
                DeepBg(g, t, 0.9, 0, 0.7);
                double a = Fade(lt, 0.2, c.L(1) + 0.4, 0.5, 0.5), k = EOut(Lin(lt, 0.2, 1));
                var st = g.Save(); g.TranslateTransform(W / 2f, F(480 + 50 * (1 - k))); g.RotateTransform(-4);
                using (var br = new SolidBrush(A(Color.FromArgb(232, 222, 196), a))) g.FillRectangle(br, -420, -250, 840, 500);
                Txt(g, "FIELD RECORD", 30, -370, -200, Color.FromArgb(120, 60, 40), a, -1, Serif, FontStyle.Bold);
                Txt(g, "Somniosus microcephalus", 40, -370, -120, Color.FromArgb(30, 30, 30), a, -1, Serif, FontStyle.Italic);
                Txt(g, "Gravid female · pups recorded", 32, -370, -50, Color.FromArgb(40, 40, 40), a, -1, Serif, FontStyle.Regular);
                Txt(g, "1957", 120, 250, 120, Color.FromArgb(160, 40, 30), a, 0, Serif, FontStyle.Bold);
                Txt(g, "ILLUSTRATIVE", 18, 370, 230, Color.FromArgb(120, 110, 90), a * 0.8, 1, Body, FontStyle.Regular, 0, null, 2);
                g.Restore(st);
                double qa = Fade(lt, c.L(1) - 0.2, c.Dur + 1, 0.4, 0.3);
                string[] qs = { "WHERE ARE THEY BORN?", "HOW MANY PUPS?", "WHERE DO THE YOUNG GO?" };
                for (int i = 0; i < 3; i++) Txt(g, qs[i], 44, W / 2.0, 330 + i * 120, Cold, qa * Lin(lt, c.L(1) + i * 1.2, c.L(1) + i * 1.2 + 0.3), 0, Head, FontStyle.Bold, 4, Ink, 3);
                return true;
            }
            case "stomach":
            {
                DeepBg(g, t, 0.95, 0, 0.6);
                Panel(g, 160, 170, 1600, 740, 1, Color.FromArgb(120, 90, 70));
                Txt(g, "STOMACH CONTENTS · REPORTED", 34, W / 2.0, 220, Soft, 1, 0, Head, FontStyle.Bold, 0, null, 6);
                string[] items = { "FISH", "SEALS", "REINDEER", "HORSE", "POLAR BEAR*" };
                double[] at = { c.L(0) + 2.6, c.L(0) + 3.3, c.Cue("pop", 5, 0), c.Cue("pop", 6, 1), c.Cue("pop", 7, 2) };
                for (int i = 0; i < 5; i++)
                {
                    double a = Back(Lin(lt, at[i], at[i] + 0.3)), x = 330 + i * 315, y = 520;
                    if (a <= 0) continue;
                    var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(a), F(a));
                    Panel(g, -130, -150, 260, 300, 1, i >= 2 ? Red : (Color?)null);
                    ItemIcon(g, i, 0, -30);
                    Txt(g, items[i], 30, 0, 100, Color.White, 1, 0, Head, FontStyle.Bold);
                    g.Restore(st);
                }
                Txt(g, "*ALMOST CERTAINLY SCAVENGED", 26, W / 2.0, 860, Soft, Lin(lt, at[4] + 0.5, at[4] + 1), 0, Head, FontStyle.Regular, 0, null, 3);
                return true;
            }
            case "seal":
            {
                DeepBg(g, t, 0.6, 0.6, 1);
                double sx = 960 + 30 * Math.Sin(t * 0.3), sy = 230;
                using (var br = new SolidBrush(Color.FromArgb(230, 20, 25, 30))) { g.FillEllipse(br, F(sx - 160), F(sy - 40), 320, 80); g.FillEllipse(br, F(sx + 110), F(sy - 45), 90, 70); }
                for (int i = 0; i < 3; i++) Ring(g, sx + 150, sy - 70 - ((t * 40 + i * 40) % 120), 6, Color.FromArgb(200, 230, 240), 2, 0.6);
                Txt(g, "Z z z", 34, sx + 200, sy - 110, Color.FromArgb(200, 230, 240), 0.6, 0, Serif, FontStyle.Italic);
                // slow, silent rise from the dark... then a sudden lunge at the seal right before the cut
                double td = c.Cue("drop", c.L(0) + 5.5);
                double rise = SmT(lt, c.L(0) + 1, td - 0.6);
                double lunge = EInOut(Lin(lt, td - 0.6, td));
                double sy2 = Mix(H + 300, 640, rise) - 380 * lunge, rot = -12 - 50 * lunge, len2 = 1400 * (1 + 0.35 * lunge);
                Shark(g, 960 + 60 * lunge, sy2, len2, rot, t, new SharkOpt { pale = 0.4, eye = 1 + 1.5 * lunge, alpha = 0.95 });
                if (lunge > 0) for (int i = 0; i < 25; i++) { double bx = 960 + Math.Sin(i * 2.1) * 260 * lunge, by = sy2 - 200 - (i * 37 % 300) * lunge; Ring(g, bx, by, 4 + i % 5, Color.FromArgb(200, 230, 240), 2, 0.7 * lunge); }
                double cut = Lin(lt, c.Cue("drop", 99), c.Cue("drop", 99) + 0.15);
                if (cut > 0) using (var br = new SolidBrush(Color.FromArgb(B(255 * cut), 0, 0, 0))) g.FillRectangle(br, 0, 0, W, H);
                Txt(g, "UNPROVEN", 90, W / 2.0, H / 2.0, Color.FromArgb(255, 110, 90), cut * Lin(lt, c.Cue("drop", 99) + 0.6, c.Cue("drop", 99) + 1), 0, Head, FontStyle.Bold, 0, null, 10);
                return true;
            }
            case "wreck":
            {
                double ts = c.Cue("sonar", 0.3);
                bool sonar = c.Idx == 0;
                if (sonar)
                {
                    using (var br = new SolidBrush(Color.FromArgb(2, 14, 10))) g.FillRectangle(br, 0, 0, W, H);
                    double cx = W / 2.0, cy = H / 2.0;
                    for (int i = 1; i <= 4; i++) Ring(g, cx, cy, i * 110, Color.FromArgb(40, 200, 120), 2, 0.5);
                    double ang = (t * 1.6) % (2 * Math.PI);
                    Line(g, cx, cy, cx + 440 * Math.Cos(ang), cy + 440 * Math.Sin(ang), Color.FromArgb(80, 255, 160), 3, 0.9);
                    double pa = Math.Pow(Math.Max(0, Math.Cos(ang - 0.6)), 20);
                    Glow(g, cx + 250 * Math.Cos(0.6), cy + 250 * Math.Sin(0.6), 40, Color.FromArgb(80, 255, 160), 0.4 + 0.6 * pa);
                    Txt(g, "SS CENTRAL AMERICA · SANK 1857", 40, cx, 80, Color.FromArgb(120, 255, 170), Fade(lt, ts, c.Dur + 1, 0.3, 0.3), 0, Head, FontStyle.Bold, 0, null, 4);
                    Txt(g, "HURRICANE · HUNDREDS LOST · TONS OF GOLD", 28, cx, 1000, Color.FromArgb(120, 255, 170), Fade(lt, c.L(0) + 4, c.Dur + 1, 0.3, 0.3), 0, Head, FontStyle.Regular, 0, null, 3);
                    return true;
                }
                DeepBg(g, t, 1, 0, 1);
                // seabed + wreck
                using (var br = new LinearGradientBrush(new Rectangle(0, 780, W, 300), Color.FromArgb(20, 30, 34), Color.FromArgb(5, 8, 10), 90f)) g.FillRectangle(br, 0, 780, W, 300);
                using (var br = new SolidBrush(Color.FromArgb(255, 14, 18, 22)))
                {
                    g.FillPolygon(br, new[] { new PointF(380, 820), new PointF(520, 700), new PointF(1150, 690), new PointF(1290, 760), new PointF(1240, 830), new PointF(420, 840) });
                    g.FillEllipse(br, 760, 600, 170, 170);   // paddle wheel housing
                    g.FillRectangle(br, 660, 560, 26, 140); g.FillRectangle(br, 980, 590, 22, 110);
                }
                using (var p = new Pen(Color.FromArgb(60, 120, 140, 150), 3f)) { for (int i = 0; i < 8; i++) g.DrawLine(p, 845, 685, F(845 + 80 * Math.Cos(i * 0.785)), F(685 + 80 * Math.Sin(i * 0.785))); }
                Glow(g, 845, 700, 400, Color.FromArgb(60, 120, 140), 0.15);
                double k = Lin(lt, c.L(1) - c.L(1) + 0.3 - 0.3 + 0, c.Dur);
                k = Lin(lt, 0.3, c.Dur + 2);
                Shark(g, Mix(W + 700, -700, k), 520 + 20 * Math.Sin(t * 0.4), 1100, 2, t, new SharkOpt { pale = 0.7, eye = 1, alpha = 0.85 });
                // depth gauge
                double da = Fade(lt, 0.3, c.Dur + 1, 0.5, 0.3);
                Panel(g, 1620, 120, 220, 360, da);
                Txt(g, "DEPTH", 22, 1730, 160, Soft, da, 0, Head, FontStyle.Regular, 0, null, 4);
                double dep = 2200 * EOut(Lin(lt, 0.3, 3));
                Txt(g, string.Format("{0:N0} m", dep), 44, 1730, 300, Cold, da, 0, Head, FontStyle.Bold);
                Txt(g, "1988 · SUBMERSIBLE", 20, 1730, 430, Soft, da, 0, Head, FontStyle.Regular, 0, null, 2);
                return true;
            }
            case "tmao":
            {
                DeepBg(g, t, 0.85, 0.1, 0.6);
                double cx = 620, cy = 520, a = Fade(lt, 0.3, c.Dur + 1, 0.5, 0.3);
                double rot = t * 0.3;
                var atoms = new[] { new[] { 0.0, -150 }, new[] { 140.0, 70 }, new[] { -140.0, 70 } };
                for (int i = 0; i < 3; i++)
                {
                    double ax = cx + atoms[i][0] * Math.Cos(rot) - atoms[i][1] * Math.Sin(rot) * 0.3, ay = cy + atoms[i][1];
                    Line(g, cx, cy, ax, ay, Color.White, 8, a);
                    Disc(g, ax, ay, 48, Color.FromArgb(90, 90, 96), a); Txt(g, "CH₃", 30, ax, ay, Color.White, a, 0, Head, FontStyle.Bold);
                }
                Line(g, cx, cy, cx + 30, cy + 190, Color.White, 8, a); Disc(g, cx + 30, cy + 190, 44, Color.FromArgb(220, 60, 60), a); Txt(g, "O", 36, cx + 30, cy + 190, Color.White, a, 0, Head, FontStyle.Bold);
                Disc(g, cx, cy, 56, Color.FromArgb(70, 110, 220), a); Txt(g, "N", 40, cx, cy, Color.White, a, 0, Head, FontStyle.Bold);
                Txt(g, "TMAO", 90, 1300, 380, Color.White, a, 0, Head, FontStyle.Bold, 5, Ink, 6);
                Txt(g, "PROTECTS ITS PROTEINS IN COLD & PRESSURE", 28, 1300, 470, Soft, a, 0, Head, FontStyle.Regular, 0, null, 2);
                double ta = Fade(lt, c.L(1) + 0.3, c.Dur + 1, 0.3, 0.3);
                Panel(g, 1000, 600, 600, 220, ta, Red);
                Txt(g, "FRESH = TOXIC", 56, 1300, 670, Color.FromArgb(255, 110, 90), ta, 0, Head, FontStyle.Bold);
                Txt(g, "EFFECTS LIKENED TO BEING VERY DRUNK", 26, 1300, 750, Color.White, ta, 0, Head, FontStyle.Regular, 0, null, 2);
                return true;
            }
            case "hakarl":
            {
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(60, 74, 90), Color.FromArgb(30, 36, 44), 90f)) g.FillRectangle(br, 0, 0, W, H);
                using (var br = new SolidBrush(Color.FromArgb(40, 46, 50))) g.FillRectangle(br, 0, 840, W, 240);
                using (var p = new Pen(Color.FromArgb(70, 52, 38), 18f)) { g.DrawLine(p, 560, 840, 560, 300); g.DrawLine(p, 1360, 840, 1360, 300); g.DrawLine(p, 540, 310, 1380, 310); g.DrawLine(p, 560, 300, 960, 200); g.DrawLine(p, 1360, 300, 960, 200); }
                for (int i = 0; i < 12; i++)
                {
                    double x = 620 + i * 62, sw = 8 * Math.Sin(t * 1.4 + i);
                    using (var br = new SolidBrush(Color.FromArgb(200, 186, 170, 150))) g.FillPolygon(br, new[] { new PointF(F(x - 14), 320), new PointF(F(x + 14), 320), new PointF(F(x + 10 + sw), 560), new PointF(F(x - 10 + sw), 560) });
                }
                for (int i = 0; i < 40; i++) { double y = (i * 53 + t * 260) % H, x = (i * 97 + t * 400) % W; Line(g, x, y, x + 30, y + 4, Color.FromArgb(220, 230, 240), 2, 0.25); }   // wind/snow
                double a = Fade(lt, 0.5, c.Dur + 1, 0.4, 0.3);
                Txt(g, "HÁKARL", 110, W / 2.0, 120, Color.White, a, 0, Serif, FontStyle.Bold, 5, Ink);
                Txt(g, "FERMENTED FOR WEEKS · HUNG TO DRY FOR MONTHS", 32, W / 2.0, 940, Color.White, a, 0, Head, FontStyle.Bold, 4, Ink, 2);
                Txt(g, "ILLUSTRATION", 18, W - 60, H - 44, Soft, 0.5, 1, Body, FontStyle.Regular, 0, null, 2);
                return true;
            }
            case "cold_clock":
            {
                DeepBg(g, t, 0.85, 0.15, 0.8);
                // thermometer
                Panel(g, 300, 200, 220, 640, 1);
                using (var br = new SolidBrush(Color.FromArgb(40, 60, 80))) g.FillRectangle(br, 395, 260, 30, 480);
                double lv = 0.18 + 0.02 * Math.Sin(t);
                using (var br = new SolidBrush(Cold)) g.FillRectangle(br, 395, F(740 - 480 * lv), 30, F(480 * lv));
                Disc(g, 410, 770, 40, Cold, 1);
                Txt(g, "~0°C", 40, 410, 860, Cold, 1, 0, Head, FontStyle.Bold);
                // slow clock
                double cx = 1200, cy = 500, R = 260;
                Ring(g, cx, cy, R, Color.White, 6, 0.9);
                for (int i = 0; i < 12; i++) { double an = i * Math.PI / 6; Line(g, cx + (R - 30) * Math.Cos(an), cy + (R - 30) * Math.Sin(an), cx + (R - 8) * Math.Cos(an), cy + (R - 8) * Math.Sin(an), Color.White, 4, 0.9); }
                double sec = -Math.PI / 2 + t * 0.06;
                Line(g, cx, cy, cx + (R - 40) * Math.Cos(sec), cy + (R - 40) * Math.Sin(sec), Red, 5, 1);
                Line(g, cx, cy, cx + 150 * Math.Cos(-2.2), cy + 150 * Math.Sin(-2.2), Color.White, 10, 1);
                Disc(g, cx, cy, 14, Color.White, 1);
                string[] slow = { "HEARTBEAT", "METABOLISM", "AGEING?" };
                for (int i = 0; i < 3; i++) Txt(g, slow[i] + " ↓", 40, 1200, 830 + i * 0 + (i - 1) * 0, i == 2 ? Gold : Cold, Fade(lt, c.L(0) + 6 + i * 1.3, i < 2 ? c.L(0) + 7.2 + i * 1.3 : c.Dur + 1, 0.2, 0.2), 0, Head, FontStyle.Bold, 4, Ink, 3);
                return true;
            }
            case "genome":
            {
                DeepBg(g, t, 0.95, 0, 0.6);
                Helix(g, 560, 520, 760, t, 1, false, 0);
                double a = Fade(lt, c.Cue("whoosh", 4) - 0.2, c.Dur + 1, 0.4, 0.3);
                double k = EOut(Lin(lt, c.Cue("whoosh", 4), c.Cue("whoosh", 4) + 1.5));
                Txt(g, "GENOME SIZE", 30, 1350, 240, Soft, a, 0, Head, FontStyle.Regular, 0, null, 6);
                using (var br = new SolidBrush(A(Color.FromArgb(200, 150, 130), a))) g.FillRectangle(br, 1000, 310, F(320 * k), 60);
                Txt(g, "HUMAN ~3.1 BN", 26, 1000, 400, Color.FromArgb(230, 170, 150), a, -1, Head, FontStyle.Bold);
                using (var br = new SolidBrush(A(Cold, a))) g.FillRectangle(br, 1000, 450, F(650 * k), 60);
                Txt(g, "GREENLAND SHARK ~6.5 BN", 26, 1000, 540, Cold, a, -1, Head, FontStyle.Bold);
                double ja = Fade(lt, c.Cue("glitch", 9), c.Dur + 1, 0.3, 0.3);
                Txt(g, "70%+ REPEATING \"JUMPING GENES\"", 40, 1330, 700, Gold, ja, 0, Head, FontStyle.Bold, 4, Ink, 2);
                return true;
            }
            case "repair":
            {
                DeepBg(g, t, 0.95, 0, 0.6);
                double fix = SmT(lt, c.Cue("shimmer", 1) + 0.3, c.Cue("shimmer", 1) + 3);
                Helix(g, W / 2.0, 470, 1200, t, 1, true, fix);
                double a = Fade(lt, c.L(0) + 6, c.Dur + 1, 0.4, 0.3);
                Panel(g, 560, 780, 800, 140, a, Red);
                Txt(g, "PROMISING · NOT PROVEN", 56, W / 2.0, 850, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 3);
                return true;
            }
            case "ending":
            {
                DeepBg(g, t, 1, 0, 1);
                double k = SmT(lt, 0, c.Dur + 0.5);
                double len = Mix(900, 5200, Math.Pow(k, 1.6));
                var e = SharkEye(0, 0, len, -5 + 10 * k);
                double fade = 1 - Lin(lt, c.Dur - 1.2, c.Dur);
                Shark(g, W / 2.0 - e.X * Math.Pow(k, 1.3), H / 2.0 - e.Y * Math.Pow(k, 1.3), len, -5 + 10 * k, t, new SharkOpt { pale = 0.55, eye = 1, alpha = 0.95 * fade });
                Vignette(g, 1);
                return true;
            }
            case "vote":
            {
                DeepBg(g, t, 1, 0, 1);
                SharkSil(g, W / 2.0, 700, 1600, Color.FromArgb(14, 30, 42), 0.9);
                double a = Fade(lt, 0.3, c.Dur + 1, 0.4, 0.3);
                Panel(g, 260, 220, 1400, 330, a, ColdD);
                Txt(g, "IF YOU COULD ASK A", 50, W / 2.0, 300, Soft, a, 0, Head, FontStyle.Bold, 0, null, 4);
                Txt(g, "400-YEAR-OLD SHARK", 88, W / 2.0, 395, Cold, a, 0, Head, FontStyle.Bold, 0, null, 4);
                Txt(g, "ONE THING... WHAT WOULD IT BE?", 50, W / 2.0, 485, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 4);
                Txt(g, "TELL ME IN THE COMMENTS", 38, W / 2.0, 640, Gold, Fade(lt, c.Cue("bell", 6), c.Dur + 1, 0.3, 0.3) * (0.75 + 0.25 * Math.Sin(t * 5)), 0, Head, FontStyle.Bold, 0, null, 6);
                return true;
            }
            case "outro":
            {
                double k = EInOut(Lin(lt, c.Cue("whoosh", 2) - 0.3, c.Cue("whoosh", 2) + 3.5));
                double surf = Mix(-400, H + 300, k);   // surface line moves down as we rise
                Space(g, t, 0, 0, 1, "teal", 0.35, 1);
                var st = g.Save(); g.SetClip(new RectangleF(0, F(surf), W, H + 400));
                DeepBg(g, t, 0.6, 0.8, 1);
                g.Restore(st);
                Line(g, 0, surf, W, surf, Color.FromArgb(170, 225, 255), 3, 0.9);
                double a = Fade(lt, c.Cue("whoosh", 2) + 1.5, c.L(0) + c.L(0) + 99, 0.5, 0.5);
                Txt(g, "NEXT TIME", 34, W / 2.0, 400, Soft, a * (1 - Lin(lt, c.L(1) - 0.3, c.L(1) + 0.2)), 0, Head, FontStyle.Regular, 0, null, 10);
                Txt(g, "ABOVE", 170, W / 2.0, 520, Color.White, a * (1 - Lin(lt, c.L(1) - 0.3, c.L(1) + 0.2)), 0, Head, FontStyle.Bold, 0, null, 18, 0.8);
                double b = Fade(lt, c.L(1) + 0.2, c.Dur + 1, 0.5, 0.3);
                Txt(g, "ABOVE & BELOW EARTH", 90, W / 2.0, 460, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 8, 0.6);
                double sb = Fade(lt, c.L(1) + 2.2, c.Dur + 1, 0.3, 0.3), sc = Back(Lin(lt, c.L(1) + 2.2, c.L(1) + 2.6));
                using (var path = RoundRect(W / 2.0 - 200 * sc, 590, Math.Max(1, 400 * sc), 90, 45)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), sb))) g.FillPath(br, path);
                Txt(g, "SUBSCRIBE", 44, W / 2.0, 635, Color.White, sb, 0, Head, FontStyle.Bold, 0, null, 4);
                return true;
            }
            case "endscreen":
            {
                DeepBg(g, t, 0.9, 0.2, 1);
                double a = Fade(lt, 0.2, c.Dur + 0.5, 0.6, 1.2);
                Txt(g, "ABOVE & BELOW EARTH", 56, W / 2.0, 120, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 8);
                Txt(g, "WHAT WOULD YOU ASK IT? TELL ME BELOW", 30, W / 2.0, 185, Gold, a, 0, Head, FontStyle.Regular, 0, null, 4);
                Ring(g, 420, 560, 150, Color.FromArgb(120, 140, 180), 3, a * 0.6, DashStyle.Dash);
                Panel(g, 860, 330, 760, 406, a * 0.5);
                Txt(g, "WATCH NEXT", 30, 1240, 300, Soft, a, 0, Head, FontStyle.Regular, 0, null, 6);
                return true;
            }
        }
        return false;
    }

    static void ItemIcon(Graphics g, int i, double x, double y)
    {
        Color c = Color.FromArgb(200, 215, 225);
        using (var br = new SolidBrush(c))
        using (var p = new Pen(c, 10f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            switch (i)
            {
                case 0: g.FillEllipse(br, F(x - 70), F(y - 28), 120, 56); g.FillPolygon(br, new[] { new PointF(F(x + 40), F(y)), new PointF(F(x + 90), F(y - 35)), new PointF(F(x + 90), F(y + 35)) }); break;
                case 1: g.FillEllipse(br, F(x - 90), F(y - 30), 170, 60); g.FillEllipse(br, F(x + 50), F(y - 45), 60, 50); break;
                case 2:
                    g.DrawLine(p, F(x), F(y + 70), F(x), F(y - 60)); g.DrawLine(p, F(x), F(y - 10), F(x - 50), F(y - 60)); g.DrawLine(p, F(x), F(y - 30), F(x + 50), F(y - 80));
                    g.DrawLine(p, F(x - 50), F(y - 60), F(x - 70), F(y - 100)); g.DrawLine(p, F(x + 50), F(y - 80), F(x + 75), F(y - 110)); break;
                case 3: using (var p2 = new Pen(c, 22f)) g.DrawArc(p2, F(x - 60), F(y - 70), 120, 140, 200, 320); break;
                case 4:
                    g.FillEllipse(br, F(x - 50), F(y - 20), 100, 90);
                    for (int k = 0; k < 4; k++) g.FillEllipse(br, F(x - 60 + k * 32), F(y - 70), 30, 36);
                    break;
            }
        }
    }

    static void Helix(Graphics g, double cx, double cy, double len, double t, double a, bool broken, double fix)
    {
        int n = 40;
        for (int i = 0; i < n; i++)
        {
            double u = i / (double)(n - 1), x = cx - len / 2 + u * len, ph = u * 10 + t * 0.8;
            double y1 = cy + 110 * Math.Sin(ph), y2 = cy - 110 * Math.Sin(ph);
            bool gap = broken && Math.Abs(u - 0.5) < 0.08 * (1 - fix);
            if (!gap) Line(g, x, y1, x, y2, Color.FromArgb(120, 170, 200), 4, a * 0.5);
            Disc(g, x, y1, 9, Cold, a); Disc(g, x, y2, 9, Gold, a);
        }
        if (broken && fix > 0 && fix < 1) for (int k = 0; k < 12; k++) Glow(g, cx + Math.Sin(t * 7 + k) * 40, cy + Math.Cos(t * 5 + k * 2) * 100, 14, Bio, fix * (1 - fix) * 3);
    }
}
