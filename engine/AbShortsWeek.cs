using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Week 1 Shorts (4-6 Dec). One victim, a new shot every few seconds, faces that act.
public static partial class Ab
{
    static int WCut(Ctx c, out double u, out double p, out double[] cut)
    {
        // two shots per spoken line
        var list = new System.Collections.Generic.List<double>();
        for (int i = 0; i < 7; i++)
        {
            double a = i == 0 ? 0 : c.L(i) - 0.2, b = i < 6 ? c.L(i + 1) - 0.2 : c.Dur;
            list.Add(a); list.Add(a + (b - a) * 0.52);
        }
        cut = list.ToArray();
        return ShotAt(c.lt, c.Dur, cut, out u, out p);
    }
    static void WHooks(Graphics g, Ctx c, string a1, string a2, string m1, string m2, string z1, string z2, string cta)
    {
        double lt = c.lt;
        TopHook(g, a1, a2, 0, lt, 1 - Lin(lt, c.L(1) - 0.3, c.L(1) - 0.2), Color.FromArgb(255, 215, 40));
        TopHook(g, m1, m2, c.L(3), lt, Lin(lt, c.L(3), c.L(3) + 0.1) * (1 - Lin(lt, c.L(4) - 0.3, c.L(4) - 0.2)), Color.FromArgb(255, 215, 40));
        TopHook(g, z1, z2, c.L(6) + 0.5, lt, Lin(lt, c.L(6) + 0.5, c.L(6) + 0.6), Color.FromArgb(255, 62, 48));
        double b = cta == null ? 0 : Lin(lt, c.E(6) + 0.2, c.E(6) + 0.5);
        if (b > 0.01) { var nc = NoCam(g); using (var path = RoundRect(W / 2.0 - 410, H * 0.66 - 70, 820, 140, 70)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, path); Txt(g, cta, 52, W / 2.0, H * 0.66, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 2); g.Restore(nc); }
    }
    static void WDip(Graphics g, double u, int k, double[] cut, double lt)
    {
        double next = k + 1 < cut.Length ? cut[k + 1] : 1e9;
        if (Math.Min(k == 0 ? 9 : u, next - lt) < 0.08) Dim(g, 0.6, Color.FromArgb(0, 0, 6));
    }
    static void Frost(Graphics g, double x, double y, double r, double a)
    {
        var rn = new Random(21);
        for (int i = 0; i < 90; i++) { double an = rn.NextDouble() * 6.28, d = r * (0.72 + 0.28 * rn.NextDouble()); Disc(g, x + Math.Cos(an) * d, y + Math.Sin(an) * d, 4 + 14 * rn.NextDouble(), Color.FromArgb(220, 240, 255), a * 0.7); }
    }
    // astronaut head with no helmet
    static void BareHead(Graphics g, double x, double y, double r, double t, string face, double lookX, double lookY, double cold)
    {
        Color skin = Lerp(Color.FromArgb(226, 170, 130), Color.FromArgb(150, 170, 205), cold), line = Color.FromArgb(40, 20, 14);
        using (var br = new SolidBrush(Color.FromArgb(206, 208, 216))) g.FillClosedCurve(br, new[] { P(x - r * 1.7, y + r * 2.6), P(x - r * 1.4, y + r * 1.15), P(x - r * 0.5, y + r * 0.8), P(x + r * 0.5, y + r * 0.8), P(x + r * 1.4, y + r * 1.15), P(x + r * 1.7, y + r * 2.6) }, FillMode.Winding, 0.35f);
        using (var pen = new Pen(Color.FromArgb(120, 112, 118), F(r * 0.16))) g.DrawArc(pen, F(x - r * 0.7), F(y + r * 0.45), F(r * 1.4), F(r * 0.7), 0, 180);
        Disc(g, x, y - r * 0.18, r * 1.04, Color.FromArgb(66, 40, 28), 1);
        Disc(g, x, y, r, skin, 1);
        t += 0.6;
        ActEye(g, face, x - r * 0.36, y - r * 0.08, r * 0.2, t, lookX, lookY, skin, line, 1, -1);
        ActEye(g, face, x + r * 0.36, y - r * 0.08, r * 0.2, t, lookX, lookY, skin, line, 1, 1);
        using (var br = new SolidBrush(Color.FromArgb(90, 30, 36))) using (var pen = new Pen(line, F(r * 0.05)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            if (face == "panic" || face == "alarm") g.FillEllipse(br, F(x - r * 0.16), F(y + r * 0.4), F(r * 0.32), F(r * 0.3));
            else if (face == "sleepy") g.DrawEllipse(pen, F(x - r * 0.07), F(y + r * 0.5), F(r * 0.14), F(r * 0.1));
            else if (face == "pain") g.DrawArc(pen, F(x - r * 0.2), F(y + r * 0.48), F(r * 0.4), F(r * 0.24), 200, 140);
            else g.DrawArc(pen, F(x - r * 0.22), F(y + r * 0.3), F(r * 0.44), F(r * 0.28), 20, 140);
        }
    }
    static void Diamond(Graphics g, double x, double y, double s, double rot, double a)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot)); g.ScaleTransform(F(s), F(s));
        using (var br = new SolidBrush(A(Color.FromArgb(170, 225, 255), a))) g.FillPolygon(br, new[] { P(-60, -20), P(-30, -55), P(30, -55), P(60, -20), P(0, 70) });
        using (var br = new SolidBrush(A(Color.White, a * 0.85))) g.FillPolygon(br, new[] { P(-30, -55), P(0, -20), P(-60, -20) });
        using (var br = new SolidBrush(A(Color.FromArgb(90, 160, 230), a * 0.8))) g.FillPolygon(br, new[] { P(0, -20), P(60, -20), P(0, 70) });
        g.Restore(st);
        Glow(g, x, y, 90 * s, Color.FromArgb(180, 230, 255), a * 0.35);
    }
    static void Neptune(Graphics g, double t, double depth)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, -200, W, H + 400), Lerp(Color.FromArgb(90, 160, 235), Color.FromArgb(10, 24, 70), depth), Lerp(Color.FromArgb(24, 66, 160), Color.FromArgb(2, 4, 18), depth), 90f)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        var r = new Random(31);
        for (int i = 0; i < 34; i++) { double y = (r.NextDouble() * (H + 400) - t * 160 * (0.5 + depth)) % (H + 400); if (y < -200) y += H + 400; SoftEllipse(g, (r.NextDouble() * W + t * 220) % (W + 600) - 300, y, 330, 46, Color.FromArgb(200, 230, 255), 0.22 * (1 - depth)); }
    }

    // ---- 1: no helmet ----
    static void SW1(Graphics g, Ctx c)
    {
        double t = c.t, u, p; double[] cut; int k = WCut(c, out u, out p, out cut);
        double cx = W / 2.0, cy = H * 0.46;
        var st = g.Save(); ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09);
        StarsBg(g, t);
        switch (k)
        {
            case 0: BareHead(g, cx, cy, 330, t, "happy", 0, 0, 0); break;
            case 1: BareHead(g, cx, cy, 330, t, "alarm", 0.9, -0.3, 0); { double q = EOut(p); VisorFace(g, cx + 200 + 700 * q, cy - 300 - 300 * q, 330 * (1 - 0.5 * q), t, "curious", 0, 0, 0); } break;
            case 2: BareHead(g, cx, cy, 460, t, "panic", 0, 0, 0); break;
            case 3: BareHead(g, cx, cy, 380, t, u < 0.6 ? "curious" : "pain", 0, 0.5, 0.15); for (int i = 0; i < 24; i++) { double q = (u * 1.2 + i / 24.0) % 1.0; Disc(g, cx + 30 * Math.Sin(i * 2) + 260 * q * Math.Sin(i), cy + 200 + 360 * q, 7 + 14 * q, Color.FromArgb(225, 240, 255), 0.8 * (1 - q)); } break;
            case 4: // the countdown
            case 5:
                BareHead(g, cx, cy + 120, 300, t, "panic", 0, 0, k == 4 ? 0.2 : 0.35);
                { var nc = NoCam(g); double left = k == 4 ? Mix(15, 10, p) : Mix(10, 6, p); Txt(g, Math.Ceiling(left).ToString("0", Inv), 300, cx, H * 0.23, Color.FromArgb(255, 90, 70), 1, 0, Head, FontStyle.Bold, 12, Ink, 2); g.Restore(nc); } break;
            case 6: BareHead(g, cx, cy, 900, t, "alarm", Math.Sin(u * 5), 0, 0.4); break;
            case 7: // tongue
                BareHead(g, cx, cy, 420, t, "pain", 0, 0, 0.45); for (int i = 0; i < 30; i++) { double q = (u * 2 + i / 30.0) % 1.0; Ring(g, cx + 70 * Math.Sin(i * 3.1), cy + 240 - 60 * q, 6 + 22 * q, Color.White, 3, 1 - q); } break;
            case 8: BareHead(g, cx, cy, 360, t * 0.4, "sleepy", 0, 0.3, 0.6); Frost(g, cx, cy, 360, p); break;
            case 9: Dim(g, 0.2 + 0.6 * p, Color.Black); AstronautPanic(g, cx - 120 * p, cy + 220, 620, -20 + 60 * p); break;
            case 10: // the rescue
                AstronautPanic(g, cx - 160, cy + 260, 440, 40 + 20 * p); Astronaut(g, Mix(W * 1.15, W * 0.66, EOut(p)), cy + 360, 520, Color.White, Color.White); break;
            case 11: BareHead(g, cx, cy, 420, t, "sleepy", 0, 0, 0.3); { var nc = NoCam(g); Txt(g, "~90 SECONDS", 100, cx, H * 0.23, Color.FromArgb(150, 230, 255), 1, 0, Head, FontStyle.Bold, 9, Ink, 4); g.Restore(nc); } break;
            case 12: BareHead(g, cx, cy, 360, t, "alarm", 0, 0, 0.1); break;
            default: BareHead(g, cx, cy, 360 + 500 * EIn(p), t, "suspicious", -0.6, 0, 0.05); break;
        }
        g.Restore(st); WDip(g, u, k, cut, c.lt);
        WHooks(g, c, "NO HELMET", "IN SPACE", "YOU HAVE", "15 SECONDS", "DON'T HOLD", "YOUR BREATH", null);
    }

    // ---- 2: diamond rain ----
    static void SW2(Graphics g, Ctx c)
    {
        double t = c.t, u, p; double[] cut; int k = WCut(c, out u, out p, out cut);
        double cx = W / 2.0, cy = H * 0.46;
        var st = g.Save(); ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09);
        Action<int, double, double> rain = (n, sp, s) => { var r = new Random(41); for (int i = 0; i < n; i++) { double x = r.NextDouble() * W, y = (r.NextDouble() * (H + 300) + t * sp * (0.6 + r.NextDouble())) % (H + 300) - 150; Diamond(g, x, y, s * (0.4 + r.NextDouble()), 30 * Math.Sin(t * 3 + i), 0.95); } };
        switch (k)
        {
            case 0: StarsBg(g, t); SoftEllipse(g, cx, cy, 620, 620, Color.FromArgb(70, 140, 255), 0.55); Disc(g, cx, cy, 330 + 60 * p, Color.FromArgb(62, 120, 220), 1); for (int i = -2; i <= 2; i++) SoftEllipse(g, cx + 40 * Math.Sin(t + i), cy + i * 105, 300, 28, Color.FromArgb(190, 225, 255), 0.45); rain(16, 1100, 0.9); Diamond(g, cx, Mix(H * 0.3, H * 0.6, p), 3.0, 25 * Math.Sin(t * 3), 1); break;
            case 1: Neptune(g, t, 0); AstronautPanic(g, cx, Mix(H * 0.18, H * 0.55, p), 480, 40 * p); break;
            case 2: Neptune(g, t, 0.1); VisorFace(g, cx, cy, 440, t, "curious", 0, -0.6, 0); break;
            case 3: Neptune(g, t * 3, 0.15); AstronautPanic(g, cx + 140 * Math.Sin(t * 5), cy + 220, 460, 70 * Math.Sin(t * 4)); break;
            case 4: Neptune(g, t, 0.45); VisorFace(g, cx, cy, 500, t, "suspicious", Math.Sin(u * 4), -0.4, 0); SoftEllipse(g, cx, H * 0.92, 820, 520, Color.FromArgb(255, 110, 40), 0.25 + 0.5 * p); break;
            case 5: Neptune(g, t, 0.55); Diamond(g, cx + 20 * Math.Sin(t * 3), Mix(H * 0.12, H * 0.5, EOut(p)), 3.2, 20 * Math.Sin(t * 2), 1); break;
            case 6: Neptune(g, t, 0.6); VisorFace(g, cx, cy + 140, 520, t, "alarm", 0, -0.9, 0); Diamond(g, cx + 150, Mix(H * 0.1, H * 0.3, p), 1.5, 40 * p, 1); break;
            case 7: Neptune(g, t, 0.65); rain(26, 900, 1.0); break;
            case 8: Neptune(g, t, 0.75); Astronaut(g, cx, H * 0.7, 560, Color.White, Color.White); rain(50, 1500, 0.8); break;
            case 9: Neptune(g, t, 0.75); VisorFace(g, cx + 16 * Math.Sin(t * 30), cy, 640, t, "pain", 0, 0, 0); rain(14, 1900, 0.9); break;
            case 10: Neptune(g, t, 0.9); for (int i = 0; i < 40; i++) Diamond(g, (i * 211) % W, H * 0.62 + (i % 7) * 60, 1.0 + (i % 3) * 0.5, i * 37, 0.9); SoftEllipse(g, cx, H * 0.75, 700, 260, Color.FromArgb(180, 230, 255), 0.4); break;
            case 11: Neptune(g, t, 0.9); Diamond(g, cx, cy, 4.2 + p, 8 * Math.Sin(t), 1); break;
            case 12: Neptune(g, t, 0.95); VisorFace(g, cx, cy, 460, t, "happy", 0, 0.8, 0); rain(10, 700, 0.8); break;
            default: Neptune(g, t, 0.97); AstronautPanic(g, cx, Mix(cy, H * 1.15, EIn(p)), 520 - 260 * p, 120 * p); rain(24, 1200, 0.7); break;
        }
        g.Restore(st); WDip(g, u, k, cut, c.lt);
        WHooks(g, c, "IT MAY RAIN", "DIAMONDS HERE", "CARBON,", "CRUSHED", "AND YOU CAN", "NEVER LEAVE", null);
    }

    // ---- 3: swallowed whole ----
    static void Swallower(Graphics g, double x, double y, double s, double t, double belly, string face)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(s), F(s));
        Color body = Color.FromArgb(78, 72, 104), edge = Color.FromArgb(150, 205, 245);
        double wv = 18 * Math.Sin(t * 4);
        using (var br = new SolidBrush(body)) g.FillPolygon(br, new[] { P(-300, 0), P(-480, -110 + wv), P(-440, wv), P(-480, 110 + wv) });
        if (belly > 0) { var sag = new[] { P(-210, 20), P(-60, 20), P(130, 25), P(170, 40 + 120 * belly), P(60, 60 + 270 * belly), P(-110, 60 + 250 * belly), P(-220, 50 + 100 * belly) }; using (var br = new SolidBrush(Color.FromArgb(96, 74, 112))) g.FillClosedCurve(br, sag, FillMode.Winding, 0.5f); using (var pen = new Pen(edge, 7)) g.DrawClosedCurve(pen, sag, 0.5f, FillMode.Winding); }
        using (var pen = new Pen(edge, 9)) g.DrawClosedCurve(pen, new[] { P(-340, 0), P(-100, -80), P(150, -105), P(300, -60), P(260, 0), P(150, 50), P(-100, 60) }, 0.4f, FillMode.Winding);
        using (var br = new SolidBrush(body)) g.FillClosedCurve(br, new[] { P(-340, 0), P(-100, -80), P(150, -105), P(300, -60), P(260, 0), P(150, 50), P(-100, 60) }, FillMode.Winding, 0.4f);
        double open = face == "gape" ? 150 : 40;
        using (var br = new SolidBrush(Color.FromArgb(10, 4, 8))) g.FillPolygon(br, new[] { P(80, 0), P(330, -60), P(300, -60 + open + 40) });
        using (var br = new SolidBrush(Color.FromArgb(232, 232, 220))) for (int i = 0; i < 7; i++) { double q = i / 7.0; g.FillPolygon(br, new[] { P(110 + 200 * q, -8 - 48 * q), P(128 + 200 * q, -12 - 48 * q), P(122 + 200 * q, 24 - 48 * q) }); g.FillPolygon(br, new[] { P(105 + 175 * q, 6 + (open - 20) * q), P(123 + 175 * q, 8 + (open - 20) * q), P(112 + 175 * q, -24 + (open - 20) * q) }); }
        ActEye(g, face == "gape" ? "angry" : face, 150, -52, 30, t, 0.8, 0.2, body, Color.FromArgb(6, 4, 8), 1, -1);
        g.Restore(st);
        Glow(g, x, y, 460 * s, Color.FromArgb(90, 120, 170), 0.12);
    }
    static void Deep(Graphics g, double t, double d) { Dive(g, t, new DView { d = d, sink = 0.05, lamp = 1, lampY = 0.46, lampR = 640 }); }
    static void SW3(Graphics g, Ctx c)
    {
        double t = c.t, u, p; double[] cut; int k = WCut(c, out u, out p, out cut);
        double cx = W / 2.0, cy = H * 0.46;
        var st = g.Save(); ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09);
        Deep(g, t, 1500);
        switch (k)
        {
            case 0: Swallower(g, W * 0.36, cy, 1.5 + 0.25 * p, t, 0, "gape"); break;
            case 1: SnapperAt(g, cx, cy, 340, -54, 3600, 1, t * 0.4, "curious", 0.9, 0); break;
            case 2: Swallower(g, W * 0.4, cy, 0.62, t, 0, "sleepy"); Snapper(g, W * 0.82, cy - 330, 360, -1, t, 1, 0, "happy", 0.5, 0.5); break;
            case 3: Swallower(g, cx, cy, 1.5 + 0.3 * p, t, 0, "suspicious"); break;
            case 4: SnapperAt(g, cx, cy, 340, -54, 2400, -1, t * 0.5, "happy", -0.3, 0); break;
            case 5: Swallower(g, Mix(-W * 0.2, W * 0.28, EOut(p)), cy + 120, 0.9, t * 1.6, 0, "angry"); Snapper(g, W * 0.76, cy - 60, 460, -1, t, 1, 0, "alarm", 0.9, 0.5); break;
            case 6: SnapperAt(g, cx, cy, 340, -54, 4400, -1, t * 0.3, "alarm", 0.9, 0.3); break;
            case 7: Swallower(g, W * 0.34, cy, 1.7, t, 0, "gape"); break;
            case 8: Swallower(g, W * 0.4, cy, 1.15, t * 2, 0, "gape"); Snapper(g, Mix(W * 0.92, W * 0.68, p), cy - 20, 460, -1, t * 4, 1 - Lin(p, 0.8, 1), 1, "panic", 0, 0); break;
            case 9: Swallower(g, cx, cy, 1.15, t, EOut(p), "happy"); break;
            case 10: Swallower(g, cx, cy - 60, 1.35, t * 0.5, 1, "sleepy"); Snapper(g, cx - 30, cy + 220, 260, -1, t * 3, 0.75, 0, "pain", 0, 0); break;
            case 11: Snapper(g, cx, cy, 700, -1, t * 0.3, 0.85, 0, "sad", 0, 0.5); Dim(g, 0.35, Color.FromArgb(60, 6, 14)); break;
            case 12: for (int i = 0; i < 20; i++) { double q = (u * 0.7 + i / 20.0) % 1.0; Ring(g, cx + 300 * Math.Sin(i * 2.6), H * 0.75 - 900 * q, 10 + 20 * q, Color.FromArgb(200, 235, 210), 4, 1 - q); } Swallower(g, cx, Mix(H * 0.62, H * 0.38, p), 1.0, 0, 1, "sleepy"); break;
            default: Dive(g, t, new DView { d = 3, sink = -0.4 }); Swallower(g, cx, Mix(H * 0.6, H * 0.3, EOut(p)), 1.1, 0, 1, "sleepy"); break;
        }
        g.Restore(st); WDip(g, u, k, cut, c.lt);
        WHooks(g, c, "HALF YOUR", "SIZE?", "IT EATS", "FISH LIKE YOU", "SOMETIMES IT", "REGRETS IT", null);
    }

    // ---- 4: lead melts here ----
    static void SW4(Graphics g, Ctx c)
    {
        double t = c.t, u, p; double[] cut; int k = WCut(c, out u, out p, out cut);
        double cx = W / 2.0, cy = H * 0.46;
        var st = g.Save(); ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09);
        VBackdrop(g, t, H * 0.58, 0.2 + 0.02 * k);
        Action<double> lead = melt => LeadMelt(g, cx, H * 0.66, 1.15, melt, t);
        switch (k)
        {
            case 0: lead(0.15 + 0.55 * p); break;
            case 1: VisorFace(g, cx, cy, 420, t, "happy", 0, 0, 0.4); break;
            case 2: lead(0.05 * p); break;
            case 3: lead(0.05 + 0.15 * p); break;
            case 4: lead(0.2 + 0.3 * p); break;
            case 5: lead(0.5 + 0.5 * EInOut(p)); break;
            case 6: VisorFace(g, cx + 12 * Math.Sin(t * 25), cy, 560, t, "alarm", 0, 0.4, 1); break;
            case 7: AstronautPanic(g, cx, H * 0.72, 640, 8 * Math.Sin(t * 9)); break;
            case 8: // the air
            case 9: Astronaut(g, cx, H * 0.78, 640 * (k == 9 ? 1 - 0.12 * p : 1), Color.White, Color.White); for (int i = 0; i < 6; i++) { double q = (u * 0.8 + i / 6.0) % 1.0, d = 620 * (1 - q) + 150; Ring(g, cx, H * 0.6, d, Color.FromArgb(255, 200, 130), 8, q * 0.7); } break;
            case 10: VisorFace(g, cx, cy, 640, t, "pain", 0, 0, 1); for (int i = 0; i < 7; i++) Seg(g, cx - 40, cy - 420 + i * 6, cx - 300 + i * 100, cy - 300 + 40 * (i % 3) * p, Color.White, 5, p); break;
            case 11: VisorFace(g, cx, cy, 520, t, "panic", Math.Sin(t * 8), 0, 1); VisorHeat(g, p, t); break;
            case 12: Venera(g, cx, H * 0.74, 1.9, 0.5 + 0.4 * p, 1); break;
            default: Venera(g, cx, H * 0.74, 2.4 + 0.5 * p, 0.9, 1); break;
        }
        g.Restore(st); WDip(g, u, k, cut, c.lt);
        WHooks(g, c, "THIS PLANET", "MELTS LEAD", "870 °F", "DAY AND NIGHT", "SOMETHING IS", "ALREADY HERE", null);
    }

    // ---- 5: falling into a black hole ----
    static void Hole(Graphics g, double x, double y, double r, double t)
    {
        SoftEllipse(g, x, y, r * 2.6, r * 1.1, Color.FromArgb(255, 150, 60), 0.55);
        Glow(g, x, y, r * 2.2, Color.FromArgb(255, 180, 90), 0.5);
        for (int i = 0; i < 5; i++) Ring(g, x, y, r * (1.06 + 0.07 * i) + 4 * Math.Sin(t * 6 + i), Color.FromArgb(255, 220 - 30 * i, 140 - 22 * i), 12 - 2 * i, 0.9 - 0.13 * i);
        Disc(g, x, y, r, Color.Black, 1);
    }
    static void Stretched(Graphics g, double x, double y, double size, double long_, double t)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(1 / Math.Sqrt(long_)), F(long_));
        AstronautPanic(g, 0, 0, size, 6 * Math.Sin(t * 7)); g.Restore(st);
    }
    static void SW5(Graphics g, Ctx c)
    {
        double t = c.t, u, p; double[] cut; int k = WCut(c, out u, out p, out cut);
        double cx = W / 2.0, cy = H * 0.46;
        var st = g.Save(); ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09);
        StarsBg(g, t);
        switch (k)
        {
            case 0: Hole(g, cx, H * 0.86, 300, t); Stretched(g, cx, cy + 190, 300, 2.0 + 0.8 * EOut(p), t); break;
            case 1: VisorFace(g, cx, cy, 460, t, "alarm", 0, 0.9, 0); break;
            case 2: Hole(g, cx, cy, 150 + 90 * p, t); break;
            case 3: Hole(g, cx, H * 0.7, 300, t); AstronautPanic(g, cx - 220, H * 0.24 + 200 * p, 260, 50 * p); break;
            case 4: Hole(g, cx, H * 0.92, 380, t); Stretched(g, cx, cy + 60, 400, 1.6 + 1.0 * p, t); break;
            case 5: VisorFace(g, cx, cy, 520, t, "pain", 0, 0.5, 0); break;
            case 6: Hole(g, cx, H * 0.85, 360, t); Stretched(g, cx, cy + 190, 290, 2.6 + 1.0 * p, t); break;
            case 7: Hole(g, cx, H * 0.85, 360, t); Stretched(g, cx, cy + 190, 270, 3.4 + 1.2 * p, t * 2); break;
            case 8: VisorFace(g, cx + 14 * Math.Sin(t * 28), cy, 640, t, "panic", 0, 0, 0); break;
            case 9: Hole(g, cx, cy + 100, 330 + 80 * p, t); for (int i = 0; i < 40; i++) { double q = (u * 0.8 + i / 40.0) % 1.0, an = i * 2.4 + q * 5, d = 760 * (1 - q) + 330; Disc(g, cx + d * Math.Cos(an), cy + 100 + d * 0.7 * Math.Sin(an), 12 * (1 - q) + 4, Color.White, 0.9); } break;
            case 10: Astronaut(g, cx - 260, H * 0.3, 360, Color.White, Color.White); Hole(g, cx + 180, H * 0.7, 250, t); Stretched(g, cx + 180, H * 0.5, 200, 1.5, t * 0.4); break;
            case 11: Hole(g, cx, H * 0.7, 300, t); { var tint = Color.FromArgb(255, 70, 50); SoftEllipse(g, cx, H * 0.4, 180, 260, tint, 0.8 * (1 - p)); } break;
            case 12: Hole(g, cx, cy, 420 + 120 * p, t); break;
            default: Hole(g, cx, cy, 540 + 1100 * EIn(p), t); break;
        }
        g.Restore(st); WDip(g, u, k, cut, c.lt);
        WHooks(g, c, "FEET FIRST INTO", "A BLACK HOLE", "YOU START", "TO STRETCH", "NOTHING", "GETS OUT", "▶  MORE ON THE CHANNEL");
    }
    // ---- 6: the anglerfish mate ----
    static void Mate(Graphics g, double x, double y, double s, double t, string face, int dir)
    {
        var st = Pose(g, x, y, s, 4 * Math.Sin(t * 3), dir);
        Color body = Color.FromArgb(150, 112, 96);
        using (var br = new SolidBrush(body)) { g.FillPolygon(br, new[] { P(-70, 0), P(-150, -50 + 12 * Math.Sin(t * 9)), P(-150, 50 + 12 * Math.Sin(t * 9)) }); g.FillEllipse(br, -90, -60, 180, 120); }
        using (var pen = new Pen(Color.FromArgb(200, 175, 205, 230), 4)) g.DrawEllipse(pen, -90, -60, 180, 120);
        ActEye(g, face, 34, -16, 28, t, 0.7, 0, body, Color.FromArgb(40, 20, 14), 1, -1);
        using (var pen = new Pen(Color.FromArgb(40, 20, 14), 6)) g.DrawArc(pen, 40, 6, 46, 30, 20, 130);
        g.Restore(st);
    }
    static void Her(Graphics g, double x, double y, double size, double t, string face)
    {
        Angler(g, x, y, size, 1, t, 0.35, 0.85, WaterCol(1500), 1);
        EyeOn(g, x, y, size, 1, 3 * Math.Sin(t * 0.8), 150, -170, 60, face, t, 0.8, 0.2, Color.FromArgb(58, 48, 46));
    }
    static void SW6(Graphics g, Ctx c)
    {
        double t = c.t, u, p; double[] cut; int k = WCut(c, out u, out p, out cut);
        double cx = W / 2.0, cy = H * 0.46;
        var st = g.Save(); ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09);
        Deep(g, t, 1500);
        switch (k)
        {
            case 0: Her(g, W * 0.45, cy, 1500, t, "alarm"); Mate(g, Mix(W * 0.86, W * 0.68, EOut(Math.Min(1, p * 2.5))), cy + 300, 1.4, t * 3, "angry", -1); break;
            case 1: Mate(g, cx, cy, 4.6, t, "sad", 1); break;
            case 2: Mate(g, W * 0.26, cy + 260, 1.0, t, "curious", 1); Glow(g, W * 0.82, cy - 300, 260, Color.FromArgb(140, 220, 255), 0.5 + 0.4 * p); break;
            case 3: Mate(g, cx, cy, 3.4, t, "alarm", 1); break;
            case 4: Her(g, Mix(W * 0.1, W * 0.4, EOut(p)), cy + 120, 900, t, "sleepy"); Mate(g, W * 0.88, cy + 380, 0.55, t, "alarm", -1); break;
            case 5: Her(g, W * 0.4, cy + 200, 1500, t, "curious"); break;
            case 6: Her(g, W * 0.34, cy + 80, 950, t, "curious"); Mate(g, Mix(W * 0.95, W * 0.74, p), cy + 330, 0.7, t * 2, "happy", -1); break;
            case 7: Her(g, W * 0.34, cy + 80, 950, t, "alarm"); Mate(g, Mix(W * 0.74, W * 0.56, EIn(p)), cy + 370, 0.7, t * 3, "angry", -1); break;
            case 8: Her(g, W * 0.45, cy, 1500, t * 0.5, "calm"); Mate(g, W * 0.68, cy + 470, 1.3, t * 0.5, "happy", -1); break;
            case 9: Mate(g, cx, cy, 4.4, t * 0.4, p < 0.5 ? "curious" : "alarm", -1); SoftEllipse(g, 0, cy, 380, 700, Color.FromArgb(58, 48, 46), 1); break;
            case 10: Mate(g, cx, cy, 4.4, t * 0.3, "sleepy", -1); SoftEllipse(g, 0, cy, Mix(420, 820, p), 800, Color.FromArgb(58, 48, 46), 1); break;
            case 11: Her(g, W * 0.45, cy, 1500, t * 0.5, "happy"); Mate(g, W * 0.66, cy + 440, 1.2 * (1 - 0.35 * p), 0, "sleepy", -1); break;
            case 12: Her(g, cx - 100, cy + 100, 1000, t, "calm"); Disc(g, W * 0.52, cy + 385, 54 - 24 * p, Color.FromArgb(120, 90, 78), 1); break;
            default: Her(g, cx - 100 - 300 * EIn(p), cy + 100, 1000 - 300 * p, t, "suspicious"); Disc(g, W * 0.52 - 300 * EIn(p), cy + 385, 28, Color.FromArgb(120, 90, 78), 1); break;
        }
        g.Restore(st); WDip(g, u, k, cut, c.lt);
        WHooks(g, c, "YOU ONLY WANT", "ONE THING", "BITE HER", "AND SEE", "YOU CAN NEVER", "LET GO", null);
    }

    // ---- 7: what if 8 billion people screamed at once ----
    static void Person(Graphics g, double x, double y, double r, Color shirt, int skinId, double t, double scream, bool inhale, string mood = null)
    {
        Color[] skins = { Color.FromArgb(244, 200, 164), Color.FromArgb(222, 166, 122), Color.FromArgb(168, 112, 78), Color.FromArgb(112, 74, 56) };
        Color skin = skins[skinId % 4], line = Color.FromArgb(36, 18, 14);
        double sh = scream * r * 0.09 * Math.Sin(t * 47 + skinId * 2.1); x += sh; y += sh * 0.6;
        using (var br = new SolidBrush(shirt)) g.FillClosedCurve(br, new[] { P(x - r * 1.5, y + r * 3.4), P(x - r * 1.25, y + r * 1.2), P(x, y + r * 0.8), P(x + r * 1.25, y + r * 1.2), P(x + r * 1.5, y + r * 3.4) }, FillMode.Winding, 0.35f);
        Disc(g, x, y - r * 0.14, r * 1.05, skinId % 3 == 0 ? Color.FromArgb(52, 32, 24) : skinId % 3 == 1 ? Color.FromArgb(150, 96, 44) : Color.FromArgb(24, 20, 24), 1);
        Disc(g, x, y + r * 0.05, inhale ? r * 1.03 : r * 0.96, skin, 1);
        using (var pen = new Pen(line, F(Math.Max(1.5, r * 0.09))) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            if (scream > 0.3) { g.DrawLines(pen, new[] { P(x - r * 0.56, y - r * 0.32), P(x - r * 0.24, y - r * 0.14), P(x - r * 0.56, y + r * 0.02) }); g.DrawLines(pen, new[] { P(x + r * 0.56, y - r * 0.32), P(x + r * 0.24, y - r * 0.14), P(x + r * 0.56, y + r * 0.02) }); }
            else if (mood == "dazed") foreach (int d in new[] { -1, 1 }) { double ex = x + d * r * 0.36, ey = y - r * 0.12; Disc(g, ex, ey, r * 0.24, Color.White, 1); for (int j = 1; j <= 3; j++) g.DrawArc(pen, F(ex - r * 0.07 * j), F(ey - r * 0.07 * j), F(r * 0.14 * j), F(r * 0.14 * j), F(t * 500 * d + j * 120), 220); }
            else foreach (int d in new[] { -1, 1 }) { Disc(g, x + d * r * 0.36, y - r * 0.12, r * 0.22, Color.White, 1); Disc(g, x + d * r * 0.36 + (mood == "nervous" ? r * 0.1 * Math.Sign(Math.Sin(t * 5)) : r * 0.04 * Math.Sin(t * 1.7 + skinId)), y - r * 0.12, r * (mood == "nervous" ? 0.08 : 0.11), line, 1); }
            if (scream > 0.3) { double o = r * (0.46 + 0.08 * Math.Sin(t * 31 + skinId)); using (var br = new SolidBrush(Color.FromArgb(96, 20, 30))) g.FillEllipse(br, F(x - o * 0.75), F(y + r * 0.16), F(o * 1.5), F(o * 1.55)); using (var br = new SolidBrush(Color.FromArgb(230, 100, 110))) g.FillEllipse(br, F(x - o * 0.45), F(y + r * 0.16 + o * 0.95), F(o * 0.9), F(o * 0.5)); }
            else if (mood == "dazed") g.DrawLines(pen, new[] { P(x - r * 0.34, y + r * 0.45), P(x - r * 0.17, y + r * 0.33), P(x, y + r * 0.47), P(x + r * 0.17, y + r * 0.33), P(x + r * 0.34, y + r * 0.45) });
            else if (mood == "nervous") g.DrawLine(pen, F(x - r * 0.22), F(y + r * 0.42), F(x + r * 0.22), F(y + r * 0.36));
            else if (inhale) g.DrawEllipse(pen, F(x - r * 0.12), F(y + r * 0.34), F(r * 0.24), F(r * 0.24));
            else g.DrawArc(pen, F(x - r * 0.3), F(y + r * 0.18), F(r * 0.6), F(r * 0.4), 20, 140);
        }
    }
    static Color You = Color.FromArgb(255, 205, 30);
    static void Dusk(Graphics g)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, -200, W, H + 400), Color.FromArgb(20, 18, 60), Color.FromArgb(236, 104, 70), 90f)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
    }
    // rows of people receding to the horizon
    static void Crowd(Graphics g, double t, double top, double scream, bool inhale, bool you)
    {
        var rn = new Random(77);
        Color[] shirts = { Color.FromArgb(70, 120, 200), Color.FromArgb(190, 66, 76), Color.FromArgb(60, 150, 120), Color.FromArgb(130, 90, 170), Color.FromArgb(90, 96, 116), Color.FromArgb(220, 226, 236) };
        int row = 0;
        for (double y = H * top; y < H + 300; row++)
        {
            double r = 9 + 120 * Math.Pow(Math.Max(0, (y - H * top) / (H * (1 - top))), 1.25);
            for (double x = -r + (row % 2) * r * 1.2; x < W + r * 2; x += r * 2.35)
            {
                int sk = rn.Next(1000); Color sh = shirts[rn.Next(shirts.Length)];
                Person(g, x + (rn.NextDouble() - 0.5) * r * 0.5, y + (rn.NextDouble() - 0.5) * r * 0.4 + r * 0.08 * Math.Sin(t * 2.3 + sk), r, sh, sk, t, scream, inhale);
            }
            y += r * 1.55;
        }
        if (you) { double yy = H * 0.52; SoftEllipse(g, W / 2.0, yy + 60, 280, 300, You, 0.55); Person(g, W / 2.0, yy, 118, You, 1, t, scream, inhale); }
    }
    static void Waves7(Graphics g, double x, double y, double t, double a, double reach)
    {
        for (int i = 0; i < 5; i++) { double q = (t * 1.5 + i / 5.0) % 1.0; Ring(g, x, y, 60 + reach * q, Color.White, 22 * (1 - q) + 3, a * (1 - q)); }
    }
    static void Globe7(Graphics g, double x, double y, double r, double t)
    {
        SoftEllipse(g, x, y, r * 1.45, r * 1.45, Color.FromArgb(80, 160, 255), 0.5);
        Disc(g, x, y, r, Color.FromArgb(34, 92, 180), 1);
        var st = g.Save();
        using (var clip = new GraphicsPath()) { clip.AddEllipse(F(x - r), F(y - r), F(r * 2), F(r * 2)); g.SetClip(clip, CombineMode.Intersect); }
        var rn = new Random(5);
        for (int i = 0; i < 16; i++) SoftEllipse(g, x + (rn.NextDouble() - 0.5) * r * 1.8, y + (rn.NextDouble() - 0.5) * r * 1.8, r * (0.15 + 0.25 * rn.NextDouble()), r * (0.1 + 0.2 * rn.NextDouble()), Color.FromArgb(70, 170, 90), 0.95);
        for (int i = 0; i < 260; i++) { double px = x + (rn.NextDouble() - 0.5) * r * 1.8, py = y + (rn.NextDouble() - 0.5) * r * 1.8; Disc(g, px, py, r * 0.008, Color.FromArgb(255, 225, 120), 0.5 + 0.5 * Math.Sin(t * 5 + i)); }
        SoftEllipse(g, x + r * 0.75, y + r * 0.55, r * 1.1, r * 1.1, Color.FromArgb(0, 2, 20), 0.85);
        g.Restore(st);
    }
    // hats, phones and cups thrown about
    static void Flying(Graphics g, double t, double age, int n, bool rocks = false)
    {
        var rn = new Random(99);
        for (int i = 0; i < n; i++)
        {
            double x0 = rn.NextDouble() * W, y0 = H * (0.45 + 0.5 * rn.NextDouble()), vx = (rn.NextDouble() - 0.5) * 900, vy = -(500 + 1200 * rn.NextDouble()), a = (age + rn.NextDouble() * 1.1) % 1.5;
            var st = g.Save(); g.TranslateTransform(F(x0 + vx * a), F(y0 + vy * a + 700 * a * a)); g.RotateTransform(F(t * (200 + 400 * rn.NextDouble()))); double s = 0.7 + rn.NextDouble(); g.ScaleTransform(F(s), F(s));
            if (rocks) { using (var br = new SolidBrush(i % 2 == 0 ? Color.FromArgb(44, 28, 34) : Color.FromArgb(255, 140, 40))) g.FillPolygon(br, new[] { P(-24, -8), P(-4, -26), P(24, -12), P(18, 18), P(-12, 24) }); }
            else if (i % 3 == 0) { using (var br = new SolidBrush(Color.FromArgb(220, 50, 60))) { g.FillPie(br, -34, -30, 68, 60, 180, 180); g.FillRectangle(br, -8, -4, 62, 9); } }
            else if (i % 3 == 1) { using (var br = new SolidBrush(Color.FromArgb(20, 22, 34))) g.FillRectangle(br, -17, -31, 34, 62); using (var br = new SolidBrush(Color.FromArgb(120, 220, 255))) g.FillRectangle(br, -13, -26, 26, 50); }
            else { using (var br = new SolidBrush(Color.White)) g.FillPolygon(br, new[] { P(-20, -26), P(20, -26), P(13, 28), P(-13, 28) }); }
            g.Restore(st);
        }
    }

    static void SW7(Graphics g, Ctx c)
    {
        double t = c.t, u, p; double[] cut; int k = WCut(c, out u, out p, out cut);
        double cx = W / 2.0, cy = H * 0.46;
        double loud = Lin(c.lt, c.L(3), c.L(3) + 0.12) * (1 - Lin(c.lt, c.L(4) - 0.35, c.L(4) - 0.1));
        var st = g.Save(); ShotCam(g, u, p, k % 2 == 0 ? 0.09 : -0.09);
        if (loud > 0.1) g.TranslateTransform(F(26 * Math.Sin(t * 61)), F(20 * Math.Sin(t * 53)));
        {
            double beat = (c.lt % (60.0 / 140)) / (60.0 / 140);
            double z = 1 + 0.035 * Math.Pow(1 - beat, 3) + (u > 0.55 && k != 11 ? 0.14 : 0) + (k == 12 ? 0.03 * Math.Sin(t * 40) : 0);
            g.TranslateTransform(F(cx), F(cy)); g.ScaleTransform(F(z), F(z)); g.RotateTransform(F(u > 0.55 ? (k % 2 == 0 ? 2.2 : -2.2) : 0)); g.TranslateTransform(F(-cx), F(-cy));
        }
        switch (k)
        {
            case 0: Dusk(g); Crowd(g, t, 0.28, 0, false, false); break;
            case 1: StarsBg(g, t); Globe7(g, cx, cy + 60, 430 + 90 * p, t); break;
            case 2: Dusk(g); { var s2 = g.Save(); double z = 1 + 0.5 * EOut(p); g.TranslateTransform(F(cx), F(H * 0.54)); g.ScaleTransform(F(z), F(z)); g.TranslateTransform(F(-cx), F(-H * 0.54)); Crowd(g, t, 0.22, 0, false, true); g.Restore(s2); } break;
            case 3: Dusk(g); Crowd(g, t, 0.4, 0, false, false); Person(g, cx, cy, 340, You, 1, t, 0, false, "nervous"); break;
            case 4: Dusk(g); Crowd(g, t, 0.26, 0, true, true); break;
            case 5: Dusk(g); Person(g, cx, cy, 380 + 70 * EOut(p), You, 1, t, 0, true); break;
            default:
                if (loud > 0.3)
                {
                    Dusk(g);
                    if ((int)(c.lt / 0.5) % 3 == 1) { Person(g, cx, cy, 460, You, 1, t, 1, false); Waves7(g, cx, cy + 200, t, 0.8, 900); }
                    else if ((int)(c.lt / 0.5) % 3 == 2) { StarsBg(g, t); Globe7(g, cx, cy, 300, t); Waves7(g, cx, cy, t, 0.9, 760); }
                    else { Crowd(g, t, 0.24, 1, false, true); Waves7(g, cx, H * 0.52, t, 0.85, 1100); }
                }
                else if (k <= 8) { Dusk(g); Crowd(g, t, 0.45, 0, false, false); Person(g, cx + 6 * Math.Sin(t * 33), cy, 360, You, 1, t, 0, false, "dazed"); Waves7(g, cx - 330, cy, t * 0.7, 0.55, 260); Waves7(g, cx + 330, cy, t * 0.7, 0.55, 260); }
                else if (k == 9) { Dusk(g); Crowd(g, t, 0.24, 0, false, true); for (int i = 0; i < 17; i++) { double h = 70 + 330 * Math.Abs(Math.Sin(t * 7 + i * 1.7)); using (var br = new SolidBrush(Color.FromArgb(210, 255, 215, 40))) g.FillRectangle(br, F(60 + i * 57), F(H * 0.36 - h), 34f, F(h)); } }
                else if (k == 10)
                {
                    Dusk(g);
                    using (var br = new SolidBrush(Color.FromArgb(30, 66, 52))) g.FillRectangle(br, -200, F(H * 0.55), W + 400, H);
                    var s2 = g.Save(); g.SetClip(new RectangleF(-200, F(H * 0.45), F(W * 0.34 + 200), F(H * 0.14)), CombineMode.Intersect); Crowd(g, t, 0.5, 0, false, false); g.Restore(s2);
                    Waves7(g, 40, H * 0.55, t * 0.5, 0.4 * (1 - p), 560);
                    Person(g, W * 0.7, H * 0.55, 130, Color.FromArgb(220, 226, 236), 2, t, 0, false, "nervous");
                    TxtW(g, "?", 170, W * 0.82, H * 0.43, Color.White, 1, 300);
                }
                else if (k == 11) { StarsBg(g, t); Disc(g, cx, H * 0.62, 400, Color.FromArgb(190, 192, 200), 1); var rn = new Random(8); for (int i = 0; i < 14; i++) { double an = rn.NextDouble() * 6.28, d = 130 + 230 * rn.NextDouble(); Disc(g, cx + d * Math.Cos(an), H * 0.62 + d * Math.Sin(an), 18 + 40 * rn.NextDouble(), Color.FromArgb(150, 152, 164), 1); } ActEye(g, "sleepy", cx - 100, H * 0.6, 60, t, 0, 0, Color.FromArgb(190, 192, 200), Ink, 1, -1); ActEye(g, "sleepy", cx + 100, H * 0.6, 60, t, 0, 0, Color.FromArgb(190, 192, 200), Ink, 1, 1); Globe7(g, W * 0.76, H * 0.3, 100, t); }
                else if (k == 12)
                {
                    Dusk(g);
                    using (var br = new SolidBrush(Color.FromArgb(18, 40, 76))) g.FillRectangle(br, -200, F(H * 0.64), W + 400, H);
                    SoftEllipse(g, cx, H * 0.4, 520, 520, Color.FromArgb(255, 120, 30), 0.85);
                    var rn = new Random(13);
                    for (int i = 0; i < 46; i++) { double q = (u * 0.5 + rn.NextDouble()) % 1.0; Disc(g, cx + (rn.NextDouble() - 0.5) * (120 + 760 * q), H * 0.45 - 620 * q + 40 * Math.Sin(i), 40 + 130 * q, Lerp(Color.FromArgb(255, 150, 50), Color.FromArgb(62, 44, 56), Math.Min(1, q * 1.6)), 0.95); }
                    using (var br = new SolidBrush(Color.FromArgb(34, 22, 32))) g.FillPolygon(br, new[] { P(cx - 470, H * 0.66), P(cx - 100, H * 0.45), P(cx + 100, H * 0.45), P(cx + 470, H * 0.66) });
                    for (int i = 0; i < 22; i++) { double q = (u * 1.3 + i / 22.0) % 1.0, vx = (i % 11 - 5) * 90; Disc(g, cx + vx * q, H * 0.45 - 700 * q + 800 * q * q, 12, Color.FromArgb(255, 190, 60), 1); }
                    Waves7(g, cx, H * 0.45, t * 0.8, 0.7, 900);
                }
                else { Dusk(g); Crowd(g, t, 0.28, 0, p > 0.45, false); Person(g, cx, H * 0.52, 150 + 190 * EOut(p), You, 1, t, 0, p > 0.45, "nervous"); }
                break;
        }
        if (loud > 0.3) Flying(g, t, c.lt - c.L(3), 46);
        if (k == 12) Flying(g, t * 1.4, u, 22, true);
        g.Restore(st);
        {
            var nc = NoCam(g);
            if (loud > 0.3 || k == 12 || k == 1 || k == 4)
            {
                var rn = new Random((int)(t * 18));
                for (int i = 0; i < 34; i++)
                {
                    double an = rn.NextDouble() * 6.283, d = 640 + 260 * rn.NextDouble();
                    using (var br = new SolidBrush(Color.FromArgb(120, 255, 255, 255))) g.FillPolygon(br, new[] { P(cx + d * Math.Cos(an), cy + d * 1.3 * Math.Sin(an)), P(cx + 1600 * Math.Cos(an - 0.008), cy + 2100 * Math.Sin(an - 0.008)), P(cx + 1600 * Math.Cos(an + 0.008), cy + 2100 * Math.Sin(an + 0.008)) });
                }
            }
            double since = u > 0.55 ? 9 : u;
            double fl = Math.Max(k > 0 && since < 0.1 ? 1 - since / 0.1 : 0, c.lt >= c.L(3) && c.lt < c.L(3) + 0.25 ? 1 - (c.lt - c.L(3)) / 0.25 : 0);
            if (fl > 0.02) using (var br = new SolidBrush(A(Color.White, 0.6 * fl))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
            g.Restore(nc);
        }
        WHooks(g, c, "8 BILLION PEOPLE", "ONE SCREAM", "SCREAM", "NOW", "ONE VOLCANO", "BEAT US ALL", null);
    }

    // ---- 8: what if the Moon fell towards you ----
    static void Moon8(Graphics g, double x, double y, double r, double t)
    {
        SoftEllipse(g, x, y, r * 1.35, r * 1.35, Color.FromArgb(170, 190, 235), 0.4);
        if (!TexSphere(g, "2k_moon", null, null, x, y, r, 0.35 + t * 0.012, 6, -0.55, 0.35, 0.75, 1, Color.FromArgb(150, 160, 190))) Disc(g, x, y, r, Color.FromArgb(196, 196, 204), 1);
    }
    static void Earth8(Graphics g, double x, double y, double r, double t)
    {
        SoftEllipse(g, x, y, r * 1.3, r * 1.3, Color.FromArgb(70, 150, 255), 0.55);
        if (!TexSphere(g, "2k_earth_daymap", "2k_earth_nightmap", "2k_earth_clouds", x, y, r, -1.4 + t * 0.03, 18, -0.7, 0.3, 0.65, 1, Color.FromArgb(90, 160, 255))) Disc(g, x, y, r, Color.FromArgb(34, 92, 180), 1);
    }
    static void NightSky8(Graphics g, double t, double glow)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, -200, W, H + 400), Color.FromArgb(3, 5, 22), Lerp(Color.FromArgb(30, 52, 104), Color.FromArgb(170, 70, 40), glow), 90f)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
        var rn = new Random(4);
        for (int i = 0; i < 130; i++) Disc(g, rn.NextDouble() * W, rn.NextDouble() * H * 0.7, 1.5 + 2.5 * rn.NextDouble(), Color.White, 0.35 + 0.35 * Math.Sin(t * 3 + i));
    }
    static void City8(Graphics g, double baseY, double t, double shake)
    {
        var rn = new Random(19);
        for (double x = -60; x < W + 60; )
        {
            double w = 70 + 90 * rn.NextDouble(), h = 90 + 300 * rn.NextDouble(), dx = shake * 12 * Math.Sin(t * 40 + x);
            using (var br = new SolidBrush(Color.FromArgb(10, 14, 30))) g.FillRectangle(br, F(x + dx), F(baseY - h), F(w - 8), F(H - baseY + h + 200));
            for (double wy = baseY - h + 20; wy < baseY - 10; wy += 38) for (double wx = x + 12; wx < x + w - 28; wx += 28) if (rn.NextDouble() < 0.4) using (var br = new SolidBrush(Color.FromArgb(255, 214, 110))) g.FillRectangle(br, F(wx + dx), F(wy), 13f, 18f);
            x += w;
        }
    }
    static void Wave8(Graphics g, double crestX, double baseY, double height, double t)
    {
        var pts = new[] { P(-250, H + 300), P(-250, baseY - height * 0.7), P(crestX * 0.4, baseY - height), P(crestX * 0.8, baseY - height * 1.08), P(crestX + 140, baseY - height * 0.86), P(crestX + 60, baseY - height * 0.62), P(crestX + 40, baseY - height * 0.3), P(crestX + 330, baseY + 60), P(W + 250, baseY + 120), P(W + 250, H + 300) };
        using (var br = new LinearGradientBrush(new Rectangle(0, (int)(baseY - height - 200), W, (int)(height + H)), Color.FromArgb(52, 150, 190), Color.FromArgb(5, 30, 70), 90f)) g.FillClosedCurve(br, pts, FillMode.Winding, 0.35f);
        var rn = new Random(23);
        for (int i = 0; i < 90; i++) { double q = rn.NextDouble(), x = q * (crestX + 150), y = baseY - height * (0.78 + 0.3 * Math.Sin(Math.PI * Math.Min(1, q))) + 45 * Math.Sin(t * 6 + i) + 40 * rn.NextDouble(); Disc(g, x, y, 8 + 26 * rn.NextDouble() * q, Color.FromArgb(235, 250, 255), 0.85); }
    }
    static void Shards8(Graphics g, double x, double y, double r, double q, double t)
    {
        using (var pen = new Pen(Color.FromArgb(255, 140, 40), F(r * 0.017)) { LineJoin = LineJoin.Round }) { var rn = new Random(31); for (int c = 0; c < 6; c++) { double an = c * 1.05 + 0.3, px = x, py = y; for (int j = 1; j <= 5; j++) { double d = r * 0.19 * j, nx = x + d * Math.Cos(an + 0.35 * (rn.NextDouble() - 0.5)), ny = y + d * Math.Sin(an + 0.35 * (rn.NextDouble() - 0.5)); if (j <= 1 + q * 6) g.DrawLine(pen, F(px), F(py), F(nx), F(ny)); px = nx; py = ny; } } }
        var r2 = new Random(47);
        for (int i = 0; i < 46; i++) { double an = r2.NextDouble() * 6.283, d = r * (0.9 + q * (0.3 + 1.1 * r2.NextDouble())), s = r * (0.02 + 0.06 * r2.NextDouble()); var st = g.Save(); g.TranslateTransform(F(x + d * Math.Cos(an)), F(y + d * Math.Sin(an))); g.RotateTransform(F(t * 90 + i * 40)); using (var br = new SolidBrush(i % 4 == 0 ? Color.FromArgb(255, 150, 50) : Color.FromArgb(150, 148, 154))) g.FillPolygon(br, new[] { P(-s, -s * 0.4), P(-s * 0.1, -s), P(s, -s * 0.3), P(s * 0.6, s * 0.8), P(-s * 0.6, s * 0.7) }); g.Restore(st); }
    }
    static void Watcher8(Graphics g, double x, double y, double r, double t, string mood, double scream = 0)
    {
        Person(g, x, y, r, You, 1, t, scream, false, mood);
    }
    // ---- "you": a full-body acting rig (head centre x,y; head radius r). Feet sit about 4.75r below the head centre. ----
    // act: scream, nervous, shade, cool, run, hop, flail, hug
    static void Hero8(Graphics g, double x, double y, double r, double t, string act, double p = 0)
    {
        Color skin = Color.FromArgb(222, 166, 122), line = Color.FromArgb(36, 18, 14), hair = Color.FromArgb(96, 54, 30), jeans = Color.FromArgb(52, 76, 140), shoe = Color.FromArgb(236, 238, 244), dk = Color.FromArgb(214, 160, 10);
        bool run = act == "run", hop = act == "hop", flail = act == "flail", scream = act == "scream" || run || flail;
        double bob = r * 0.07 * Math.Sin(t * 5.2), lean = 0, jx = 0;
        if (run) { bob = -r * 0.28 * Math.Abs(Math.Sin(t * 11)); lean = 0.55 * r; }
        if (hop) bob = -r * 0.55 * Math.Abs(Math.Sin(t * 9));
        if (act == "scream") jx = r * 0.035 * Math.Sin(t * 41);
        if (act == "hug" || act == "nervous") jx = r * 0.03 * Math.Sin(t * 33);
        double hx = x + jx + lean * 0.5, hy = y + bob, sx = x + jx + lean * 0.2, sy = hy + r * 1.2, px = x - lean * 0.35, py = y + r * 2.95 + bob * 0.6;
        foreach (int d in new[] { -1, 1 })   // legs
        {
            double fx = x + d * r * 0.62, fy = y + r * 4.7, ph = t * 11 + (d > 0 ? Math.PI : 0);
            if (run) { fx = x - lean * 0.2 + r * 1.35 * Math.Sin(ph); fy -= r * 0.95 * Math.Max(0, Math.Cos(ph)); }
            if (hop) { double up = Math.Max(0, d * Math.Sin(t * 9)); fy -= r * (1.3 * up) - bob * 0.4; fx += d * r * 0.35 * up; }
            if (flail) fx += r * 0.2 * Math.Sin(t * 9 + d);
            Limb8(g, px + d * r * 0.34, py, fx, fy, r * 1.0, r * 1.0, run ? -1 : d, r * 0.5, jeans);
            using (var br = new SolidBrush(shoe)) g.FillEllipse(br, F(fx - r * 0.34 + (run ? r * 0.18 : d * r * 0.12)), F(fy - r * 0.2), F(r * 0.68), F(r * 0.4));
        }
        using (var br = new SolidBrush(You)) g.FillClosedCurve(br, new[] { P(sx - r * 0.92, sy + r * 0.05), P(sx, sy - r * 0.35), P(sx + r * 0.92, sy + r * 0.05), P(px + r * 0.68, py + r * 0.15), P(px, py + r * 0.28), P(px - r * 0.68, py + r * 0.15) }, FillMode.Winding, 0.3f);
        using (var pen = new Pen(dk, F(Math.Max(1, r * 0.07))) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { g.DrawLine(pen, F(sx - r * 0.2), F(sy + r * 0.05), F(sx - r * 0.24 + r * 0.08 * Math.Sin(t * 7)), F(sy + r * 0.65)); g.DrawLine(pen, F(sx + r * 0.2), F(sy + r * 0.05), F(sx + r * 0.24 + r * 0.08 * Math.Sin(t * 7 + 1)), F(sy + r * 0.65)); g.DrawArc(pen, F(px - r * 0.45), F(py - r * 0.75), F(r * 0.9), F(r * 0.7), 25, 130); }
        Disc(g, sx, sy - r * 0.2, r * 0.78, dk, 1);   // hood
        for (int i = 0; i < 7; i++)   // hair stands up when screaming, streams back when running
        {
            double an = -2.5 + i * 0.31, len = (scream ? 1.42 : 1.2) + 0.09 * Math.Sin(t * 8 + i * 1.7) + (i == 3 ? 0.14 : 0), sweep = run ? -0.4 : 0.05 * Math.Sin(t * 6 + i);
            using (var br = new SolidBrush(hair)) g.FillPolygon(br, new[] { P(hx + r * 0.82 * Math.Cos(an - 0.3), hy + r * 0.82 * Math.Sin(an - 0.3)), P(hx + r * len * Math.Cos(an + sweep), hy + r * len * Math.Sin(an + sweep)), P(hx + r * 0.82 * Math.Cos(an + 0.3), hy + r * 0.82 * Math.Sin(an + 0.3)) });
        }
        Disc(g, hx, hy, r * 1.02, hair, 1);
        foreach (int d in new[] { -1, 1 }) Disc(g, hx + d * r * 0.93, hy + r * 0.08, r * 0.2, skin, 1);
        Disc(g, hx, hy + r * 0.09, r * 0.93, skin, 1);
        foreach (int d in new[] { -1, 1 }) SoftEllipse(g, hx + d * r * 0.55, hy + r * 0.36, r * 0.28, r * 0.19, Color.FromArgb(235, 90, 90), 0.55);
        double blink = (t + 0.4) % 2.7 < 0.11 ? 0.12 : 1, lookX = run ? -0.11 : 0.05 * Math.Sin(t * 2.4), lookY = run ? 0 : -0.07;
        if (act == "nervous" || act == "hug") { lookX = 0.1 * Math.Tanh(4 * Math.Sin(t * 3.1)); lookY = -0.05; }
        using (var pen = new Pen(line, F(Math.Max(1.2, r * 0.085))) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            double ew = scream ? 0.29 : 0.25, eh = (act == "shade" ? 0.15 : ew) * blink;
            foreach (int d in new[] { -1, 1 })
            {
                double ex = hx + d * r * 0.37, ey = hy - r * 0.08;
                using (var br = new SolidBrush(Color.White)) g.FillEllipse(br, F(ex - r * ew), F(ey - r * eh), F(r * ew * 2), F(r * eh * 2));
                if (blink > 0.5) Disc(g, ex + r * lookX, ey + r * lookY * (eh / 0.25), r * (scream ? 0.085 : 0.11), line, 1);
                double raise = (scream ? 0.5 : act == "shade" ? 0.3 : 0.42) + 0.04 * Math.Sin(t * 4 + d), slant = act == "shade" ? 0.06 : -0.12;   // worried: inner ends up
                g.DrawLine(pen, F(ex - d * r * 0.2), F(ey - r * (raise - slant)), F(ex + d * r * 0.2), F(ey - r * (raise + slant)));
            }
            g.DrawArc(pen, F(hx - r * 0.09), F(hy + r * 0.08), F(r * 0.18), F(r * 0.16), 20, 140);
            if (scream)
            {
                double mw = 0.3 + 0.03 * Math.Sin(t * 23), mh = 0.46 + 0.09 * Math.Sin(t * 17);
                using (var br = new SolidBrush(Color.FromArgb(96, 20, 30))) g.FillEllipse(br, F(hx - r * mw), F(hy + r * 0.36), F(r * mw * 2), F(r * mh));
                using (var br = new SolidBrush(Color.FromArgb(230, 100, 110))) g.FillEllipse(br, F(hx - r * mw * 0.6), F(hy + r * (0.36 + mh * 0.62)), F(r * mw * 1.2), F(r * mh * 0.34));
            }
            else if (act == "cool") g.DrawArc(pen, F(hx - r * 0.3), F(hy + r * 0.28), F(r * 0.65), F(r * 0.36), 10, 130);
            else if (act == "hop") { using (var br = new SolidBrush(Color.White)) g.FillRectangle(br, F(hx - r * 0.3), F(hy + r * 0.42), F(r * 0.6), F(r * 0.24)); g.DrawRectangle(pen, F(hx - r * 0.3), F(hy + r * 0.42), F(r * 0.6), F(r * 0.24)); g.DrawLine(pen, F(hx - r * 0.3), F(hy + r * 0.54), F(hx + r * 0.3), F(hy + r * 0.54)); }
            else { var m = new PointF[7]; for (int i = 0; i < 7; i++) m[i] = P(hx - r * 0.3 + i * r * 0.1, hy + r * (0.52 + 0.045 * Math.Sin(i * 2.1 + t * 9))); g.DrawCurve(pen, m); }
        }
        if (act == "cool")   // sunglasses drop into place
        {
            double gy = Mix(hy - r * 1.7, hy - r * 0.1, EOut(C01(p)));
            using (var br = new SolidBrush(Color.FromArgb(14, 14, 22))) { foreach (int d in new[] { -1, 1 }) g.FillEllipse(br, F(hx + d * r * 0.4 - r * 0.36), F(gy - r * 0.25), F(r * 0.72), F(r * 0.52)); g.FillRectangle(br, F(hx - r * 0.86), F(gy - r * 0.16), F(r * 1.72), F(r * 0.11)); }
            foreach (int d in new[] { -1, 1 }) Disc(g, hx + d * r * 0.4 - r * 0.12, gy - r * 0.06, r * 0.07, Color.White, 0.9);
        }
        else for (int i = 0; i < 3; i++)   // flying sweat
        {
            double q = (t * 1.5 + i * 0.34) % 1.0; int d = i % 2 == 0 ? 1 : -1; if (run) d = -1;
            Disc(g, hx + d * r * (1.05 + 0.65 * q), hy - r * 0.55 + r * (1.5 * q * q - 0.35 * q) + i * r * 0.12, r * 0.11 * (1 - q * 0.5), Color.FromArgb(160, 220, 255), 1 - q);
        }
        foreach (int d in new[] { -1, 1 })   // arms last so hands can cover the face
        {
            double ax = d * 1.35, ay = 2.2, bend = d; double w = Math.Sin(t * 13 + d * 1.9);
            if (act == "scream") { ax = d * (1.06 + 0.04 * w); ay = 0.5 + 0.05 * w; }
            else if (act == "nervous") { ax = d * 0.28 + 0.05 * Math.Sin(t * 8); ay = 1.55 + 0.06 * d * Math.Sin(t * 8); }
            else if (act == "shade") { if (d > 0) { ax = 0.55; ay = -0.62; } else { ax = -1.3; ay = 2.35 + 0.1 * Math.Sin(t * 5); } }
            else if (act == "cool") { if (d > 0) { double q = EOut(C01(p)); ax = Mix(1.2, 0.98, q); ay = Mix(-1.5, -0.1, q); } else { ax = -1.6; ay = 1.0; } }
            else if (run) { double ph = t * 11 + (d > 0 ? 0 : Math.PI); ax = 0.2 * d + 1.45 * Math.Sin(ph) + 0.3; ay = 1.5 - 0.85 * Math.Cos(ph); bend = 1; }
            else if (hop) { ax = d * (1.85 + 0.15 * w); ay = 0.7 + 0.45 * w; }
            else if (flail) { double an = t * 10 * d + d; ax = d * 1.6 + 0.55 * Math.Cos(an); ay = -0.35 + 0.75 * Math.Sin(an); }
            else if (act == "hug") { ax = -d * 0.62; ay = 1.65 + (d > 0 ? 0.3 : 0); }
            double handX = sx + ax * r, handY = hy + ay * r;
            Limb8(g, sx + d * r * 0.74, sy + r * 0.12, handX, handY, r * 0.98, r * 0.98, bend, r * 0.4, dk);
            Disc(g, handX, handY, r * 0.25, skin, 1);
            if (act == "scream" || flail || hop) for (int j = -1; j <= 1; j++) Disc(g, handX + j * r * 0.14, handY - r * 0.27 + Math.Abs(j) * r * 0.05, r * 0.085, skin, 1);
        }
    }
    // two-bone limb: the joint bends towards "bend" so arms and legs curve instead of sticking out
    static void Limb8(Graphics g, double x0, double y0, double x1, double y1, double a, double b, double bend, double w, Color col)
    {
        double dx = x1 - x0, dy = y1 - y0, d = Math.Max(1e-3, Math.Sqrt(dx * dx + dy * dy)), reach = Math.Min(d, a + b - 1e-3);
        double along = (a * a - b * b + reach * reach) / (2 * reach), off = Math.Sqrt(Math.Max(0, a * a - along * along)), ux = dx / d, uy = dy / d;
        double nx = -uy, ny = ux; if (nx * bend < 0) { nx = -nx; ny = -ny; }
        double jx = x0 + ux * along * d / reach + nx * off, jy = y0 + uy * along * d / reach + ny * off;
        using (var pen = new Pen(col, F(Math.Max(1.5, w))) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, P(x0, y0), P(x0 + (jx - x0) * 0.9, y0 + (jy - y0) * 0.9), P(x1 + (jx - x1) * 0.9, y1 + (jy - y1) * 0.9), P(x1, y1));
    }
    // the opening picture (also the last, so it loops)
    static void Looming8(Graphics g, double t, double grow)
    {
        NightSky8(g, t, 0.35);
        Moon8(g, W * 0.5, H * 0.34, 520 + 190 * grow, t);
        City8(g, H * 0.69, t, 0.5);
        Hero8(g, W * 0.5, H * 0.575, 135, t, "scream");
    }
    static void Lab(Graphics g, string s, double size, double x, double y, Color col, double a = 1)
    {
        double fit = Math.Min(size * 0.85, 2 * Math.Min(x, W - x) * 0.9 / (s.Length * 0.58)); if (a > 0.01) Txt(g, s, fit, x, y, col, a, 0, Head, FontStyle.Bold, fit * 0.09, Ink, 0);
    }
    static void Box8(Graphics g, double x, double y, double w, double h, Color col)
    {
        using (var br = new SolidBrush(col)) g.FillRectangle(br, F(x), F(y), F(w), F(h));
    }
    static void Water8(Graphics g, double top, double t, double a)
    {
        var pts = new PointF[18];
        for (int i = 0; i < 16; i++) pts[i] = P(-200 + i * (W + 400) / 15.0, top + 14 * Math.Sin(i * 1.7 + t * 5));
        pts[16] = P(W + 200, H + 300); pts[17] = P(-200, H + 300);
        using (var br = new SolidBrush(A(Color.FromArgb(40, 140, 190), a))) g.FillPolygon(br, pts);
        using (var pen = new Pen(Color.FromArgb(225, 245, 255), 10)) for (int i = 0; i < 15; i++) g.DrawLine(pen, pts[i], pts[i + 1]);
    }
    static void Block8(Graphics g, double x, double baseY, double w, double h, int floors)
    {
        Box8(g, x, baseY - h, w, h, Color.FromArgb(150, 110, 96));
        Box8(g, x - 10, baseY - h - 16, w + 20, 18, Color.FromArgb(104, 70, 62));
        for (int fl = 0; fl < floors; fl++) for (int j = 0; j < 3; j++) Box8(g, x + w * 0.12 + j * w * 0.28, baseY - h + h * (fl + 0.22) / floors, w * 0.18, h / floors * 0.5, Color.FromArgb(255, 222, 130));
    }
    static void Liberty8(Graphics g, double x, double baseY, double h)
    {
        var col = Color.FromArgb(120, 200, 170);
        Box8(g, x - h * 0.16, baseY - h * 0.34, h * 0.32, h * 0.34, Color.FromArgb(160, 140, 120));
        using (var br = new SolidBrush(col)) { g.FillPolygon(br, new[] { P(x - h * 0.13, baseY - h * 0.34), P(x - h * 0.05, baseY - h * 0.7), P(x + h * 0.05, baseY - h * 0.7), P(x + h * 0.13, baseY - h * 0.34) }); g.FillPolygon(br, new[] { P(x + h * 0.04, baseY - h * 0.68), P(x + h * 0.16, baseY - h * 0.9), P(x + h * 0.2, baseY - h * 0.88), P(x + h * 0.09, baseY - h * 0.64) }); }
        Disc(g, x, baseY - h * 0.74, h * 0.05, col, 1); Disc(g, x + h * 0.19, baseY - h * 0.95, h * 0.04, Color.FromArgb(255, 200, 60), 1);
    }
    static void Dino8(Graphics g, double x, double y, double s)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(s), F(s));
        using (var br = new SolidBrush(Color.FromArgb(110, 170, 90)))
        {
            g.FillEllipse(br, -110, -70, 200, 130);
            g.FillPolygon(br, new[] { P(-90, -30), P(-250, 20), P(-80, 30) });
            g.FillPolygon(br, new[] { P(40, -40), P(90, -150), P(140, -140), P(90, 0) });
            g.FillEllipse(br, 80, -185, 120, 70);
            g.FillRectangle(br, -60, 30, 36, 90); g.FillRectangle(br, 30, 30, 36, 90);
        }
        Disc(g, 150, -162, 13, Color.White, 1); Disc(g, 154, -162, 7, Ink, 1);
        g.Restore(st);
    }

    static void SW8(Graphics g, Ctx c)
    {
        double t = c.t, u, p; double cx = W / 2.0, cy = H * 0.46, lt = c.lt;
        const int N = 9;
        var cuts = new double[N * 2];
        for (int i = 0; i < N; i++) { double a0 = i == 0 ? 0 : c.L(i) - 0.2, b0 = i < N - 1 ? c.L(i + 1) - 0.2 : c.Dur; cuts[i * 2] = a0; cuts[i * 2 + 1] = a0 + (b0 - a0) * 0.52; }
        int k = ShotAt(lt, c.Dur, cuts, out u, out p);
        int last = N * 2 - 1;
        bool chart = k == 2 || k == 4 || k == 6 || k == 8 || k == 10 || k == 15;
        var st = g.Save(); ShotCam(g, u, p, chart ? 0.02 : k % 2 == 0 ? 0.09 : -0.09);
        {
            double beat = (lt % (60.0 / 150)) / (60.0 / 150), shake = (k == 7 || k == 9 || k == 11 || k >= 13 && k <= 16) ? 1 : 0;
            double z = 1 + (chart ? 0.012 : 0.035) * Math.Pow(1 - beat, 3) + (u > 0.55 && !chart && k != last && k != 0 ? 0.1 : 0);
            g.TranslateTransform(F(cx + shake * 15 * Math.Sin(t * 57)), F(cy + shake * 11 * Math.Sin(t * 49))); g.ScaleTransform(F(z), F(z)); g.TranslateTransform(F(-cx), F(-cy));
        }
        Color yel = Color.FromArgb(255, 215, 40), red = Color.FromArgb(255, 62, 48), ice = Color.FromArgb(150, 230, 255);
        switch (k)
        {
            case 0: Looming8(g, t, EOut(p)); break;
            case 1: StarsBg(g, t); Earth8(g, cx - 200, H * 0.66, 330, t); { double q = EIn(p); double mx = Mix(W * 0.86, W * 0.62, q), my = Mix(H * 0.24, H * 0.46, q); for (int i = 1; i <= 7; i++) SoftEllipse(g, mx + i * 55, my - i * 62, 150 - i * 14, 150 - i * 14, Color.FromArgb(190, 210, 255), 0.4 - i * 0.045); Moon8(g, mx, my, 130 + 60 * q, t); } break;
            case 2: // thirty Earths fit in the gap
                {
                    StarsBg(g, t); int n = (int)(30 * C01(p * 1.15) + 0.5);
                    Moon8(g, W * 0.2, H * 0.2, 40, t); Earth8(g, W * 0.2, H * 0.84, 62, t);
                    for (int i = 0; i < n; i++) { double y = H * 0.84 - 62 - 17 - i * (H * 0.64 - 130) / 30.0; Earth8(g, W * 0.2, y, 18, t); }
                    Lab(g, n.ToString(Inv), 330, W * 0.63, H * 0.4, yel); Lab(g, "EARTHS FIT", 100, W * 0.63, H * 0.52, Color.White); Lab(g, "IN THE GAP", 100, W * 0.63, H * 0.58, Color.White);
                }
                break;
            case 3: StarsBg(g, t); Earth8(g, cx, H * 0.88, 430, t); Moon8(g, cx, Mix(H * 0.22, H * 0.4, EIn(p)), 210 + 60 * p, t); { int days = 5 - (int)(p * 4.99); Lab(g, days + (days == 1 ? " DAY" : " DAYS"), 190, cx, H * 0.64, yel); } break;
            case 4: // today versus day four
                NightSky8(g, t, 0); Moon8(g, W * 0.27, H * 0.34, 125, t); Moon8(g, W * 0.7, H * 0.34, 125 + 125 * EOut(C01(p * 1.6)), t);
                Lab(g, "TODAY", 90, W * 0.27, H * 0.52, Color.White); Lab(g, "DAY 4", 90, W * 0.7, H * 0.52, yel); Lab(g, "2x WIDER", 150, cx, H * 0.61, yel, C01((p - 0.3) * 4)); City8(g, H * 0.88, t, 0); break;
            case 5: // four times brighter
                NightSky8(g, t, 0); Moon8(g, cx, H * 0.33, 260, t); City8(g, H * 0.66, t, 0);
                SoftEllipse(g, cx, H * 0.33, 1100, 1100, Color.FromArgb(215, 230, 255), 0.15 + 0.65 * EOut(p)); Hero8(g, cx, H * 0.61, 120, t, p < 0.45 ? "shade" : "cool", (p - 0.45) / 0.2); Lab(g, "4x BRIGHTER", 150, cx, H * 0.52, ice); break;
            case 6: // the tide grows from 6 ft to 48 ft
                {
                    NightSky8(g, t, 0.15); double baseY = H * 0.68, ft = 11.0, q = EInOut(C01((p - 0.15) / 0.75)), level = Mix(6, 48, q);
                    Moon8(g, W * 0.82, H * 0.2, 100 + 100 * q, t); Block8(g, W * 0.36, baseY, 420, 45 * ft, 4);
                    Box8(g, -200, baseY, W + 400, H, Color.FromArgb(60, 46, 40));
                    Hero8(g, W * 0.17, baseY - 4.75 * 12, 12, t, level < 7 ? "nervous" : "flail");
                    Water8(g, baseY - level * ft, t, 0.72);
                    for (int m = 0; m <= 48; m += 12) { Box8(g, W - 150, baseY - m * ft - 3, 70, 6, Color.White); Lab(g, m + "", 44, W - 50, baseY - m * ft, Color.White); }
                    Lab(g, Math.Round(level).ToString(Inv) + " FT", 220, cx, H * 0.29, yel);
                }
                break;
            case 7: // on the roof as it goes under
                NightSky8(g, t, 0.2); Moon8(g, W * 0.76, H * 0.22, 220, t); Block8(g, cx - 230, H * 0.9, 460, 820, 4);
                Hero8(g, cx, H * 0.9 - 836 - 4.75 * 70, 70, t, "flail");
                Water8(g, Mix(H * 0.8, H * 0.43, EIn(p)), t, 0.85); break;
            case 8: // ocean bulge pulled toward the Moon
                {
                    StarsBg(g, t); double q = EOut(C01(p * 1.2)); Moon8(g, cx, H * 0.2, 130 + 60 * q, t);
                    using (var br = new SolidBrush(Color.FromArgb(215, 50, 160, 220))) g.FillEllipse(br, F(cx - 330), F(H * 0.5 - 330 - 260 * q), 660f, F(660 + 330 * q));
                    Earth8(g, cx, H * 0.5, 290, t);
                    for (int i = 0; i < 5; i++) { double w = (t * 1.6 + i / 5.0) % 1.0; Lab(g, "▲", 66, cx - 240 + i * 120, Mix(H * 0.38, H * 0.28, w), ice, 1 - w); }
                    Lab(g, "PULL x" + ((int)Mix(8, 1000, q)).ToString(Inv), 150, cx, H * 0.665, yel);
                }
                break;
            case 9: // wall of water dwarfs the Statue of Liberty
                NightSky8(g, t, 0.45); Moon8(g, W * 0.82, H * 0.16, 260, t);
                Wave8(g, Mix(-100, W * 0.52, EOut(p)), H * 0.74, 1000, t); Liberty8(g, W * 0.76, H * 0.7, 360);
                Box8(g, -200, H * 0.7, W + 400, H, Color.FromArgb(12, 34, 64));
                Lab(g, "HUNDREDS OF FEET", 100, cx, H * 0.665, yel); break;
            case 10: // tsunami height comparison
                {
                    NightSky8(g, t, 0.1); double baseY = H * 0.66;
                    Box8(g, 90, baseY - 190, 210, 190, Color.FromArgb(90, 170, 210)); Box8(g, 390, baseY - 250, 210, 250, Color.FromArgb(70, 140, 200));
                    double hh = 830 * EOut(C01((p - 0.2) / 0.7)); Box8(g, 700, baseY - hh, 260, hh, Color.FromArgb(235, 70, 60));
                    Lab(g, "2004", 70, 195, baseY + 55, Color.White); Lab(g, "~100 FT", 56, 195, baseY - 235, Color.White);
                    Lab(g, "2011", 70, 495, baseY + 55, Color.White); Lab(g, "~130 FT", 56, 495, baseY - 295, Color.White);
                    Lab(g, "MOON", 70, 830, baseY + 55, yel);
                    Box8(g, -200, baseY, W + 400, 8, Color.White);
                }
                break;
            case 11: NightSky8(g, t, 0.55); Moon8(g, W * 0.8, H * 0.17, 330, t); City8(g, H * 0.8, t, 1); Wave8(g, Mix(W * 0.1, W * 0.95, p), H * 0.86, 1250, t); Hero8(g, Mix(W * 0.55, W * 0.8, p), H * 0.8 - 4.75 * 100, 100, t, "run"); break;
            case 12: // the breaking distance
                {
                    StarsBg(g, t); double ex = cx, ey = H * 0.72; Earth8(g, ex, ey, 260, t);
                    using (var pen = new Pen(red, 10) { DashStyle = DashStyle.Dash }) g.DrawEllipse(pen, F(ex - 640), F(ey - 640), 1280f, 1280f);
                    double my = Mix(H * 0.1, H * 0.4, EIn(p)); Moon8(g, cx, my, 170, t); if (p > 0.55) Shards8(g, cx, my, 170, (p - 0.55) * 1.4, t);
                    Lab(g, "BREAKING LINE", 80, cx, ey - 330, red); Lab(g, "~11,000 MILES", 80, cx, ey - 245, Color.White);
                }
                break;
            case 13: NightSky8(g, t, 0.75); Moon8(g, cx, H * 0.3, 640 + 120 * p, t); Shards8(g, cx, H * 0.3, 640 + 120 * p, 0.35 + p * 0.5, t); City8(g, H * 0.8, t, 1.5); Hero8(g, cx, H * 0.57, 105, t, "hug"); break;
            case 14:
                StarsBg(g, t); Earth8(g, cx, H * 0.6, 460, t);
                { double hit = Lin(p, 0.35, 0.42); double q = EIn(C01(p / 0.4)); if (hit < 1) { Moon8(g, Mix(W * 0.95, W * 0.68, q), Mix(H * 0.12, H * 0.45, q), 200, t); Shards8(g, Mix(W * 0.95, W * 0.68, q), Mix(H * 0.12, H * 0.45, q), 200, 0.3, t); } if (hit > 0) { double w = C01((p - 0.38) / 0.62); SoftEllipse(g, W * 0.62, H * 0.52, 200 + 700 * w, 200 + 700 * w, Color.FromArgb(255, 150, 50), 0.95); SoftEllipse(g, W * 0.62, H * 0.52, 90 + 350 * w, 90 + 350 * w, Color.FromArgb(255, 245, 200), 1); for (int i = 0; i < 3; i++) Ring(g, W * 0.62, H * 0.52, 120 + 900 * w - i * 110, Color.White, 22 - 6 * i, 0.9 * (1 - w)); Shards8(g, W * 0.62, H * 0.52, 260, w, t); } }
                Lab(g, "22,000 MPH", 160, cx, H * 0.24 + 40, yel); break;
            case 15: // against the dinosaur asteroid
                {
                    StarsBg(g, t); Dino8(g, W * 0.24, H * 0.55, 1.25); Disc(g, W * 0.26, H * 0.4, 16, Color.FromArgb(255, 170, 70), 1); SoftEllipse(g, W * 0.26, H * 0.4, 60, 60, Color.FromArgb(255, 140, 40), 0.8);
                    Moon8(g, W * 0.74, H * 0.44, 60 + 230 * EOut(C01(p * 1.5)), t);
                    Lab(g, "DINOSAUR ROCK", 62, W * 0.25, H * 0.65, Color.White); Lab(g, "THE MOON", 62, W * 0.74, H * 0.65, Color.White);
                    Lab(g, "MILLIONS x", 170, cx, H * 0.2 + 40, red, C01((p - 0.25) * 4)); Lab(g, "MORE ENERGY", 100, cx, H * 0.27 + 40, red, C01((p - 0.25) * 4));
                }
                break;
            case 16: // lava ground, boiling sea
                {
                    using (var br = new LinearGradientBrush(new Rectangle(0, -200, W, H + 400), Color.FromArgb(40, 8, 6), Color.FromArgb(255, 110, 30), 90f)) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                    var rn = new Random(61);
                    for (int i = 0; i < 40; i++) { double q = (rn.NextDouble() + t * 0.7) % 1.0, x = rn.NextDouble() * W; SoftEllipse(g, x, H * 0.68 - q * H * 0.6, 60 + 140 * q, 60 + 140 * q, Color.FromArgb(225, 215, 210), 0.45 * (1 - q)); }
                    Box8(g, -200, H * 0.68, W + 400, H, Color.FromArgb(40, 16, 14));
                    for (int i = 0; i < 26; i++) SoftEllipse(g, rn.NextDouble() * W, H * (0.69 + 0.3 * rn.NextDouble()), 150, 34, Color.FromArgb(255, 150 + (int)(70 * Math.Sin(t * 4 + i)), 30), 0.95);
                    for (int i = 0; i < 22; i++) { double q = (rn.NextDouble() + t * 1.6) % 1.0; Ring(g, rn.NextDouble() * W, H * 0.7 - 60 * q, 10 + 40 * q, Color.FromArgb(255, 220, 150), 6, 1 - q); }
                    Hero8(g, cx, H * 0.69 - 4.75 * 125, 125, t, "hop");
                }
                break;
            default: Looming8(g, t, 0.2 * p - 0.2); break;
        }
        g.Restore(st); WDip(g, u, k == last ? 0 : k, cuts, lt);
        {
            var nc = NoCam(g);
            if (k == 1 || k == 9 || k == 11 || k == 13 || k == 14)
            {
                var rn = new Random((int)(t * 18));
                for (int i = 0; i < 26; i++) { double an = rn.NextDouble() * 6.283, d = 660 + 260 * rn.NextDouble(); using (var br = new SolidBrush(Color.FromArgb(100, 255, 255, 255))) g.FillPolygon(br, new[] { P(cx + d * Math.Cos(an), cy + d * 1.3 * Math.Sin(an)), P(cx + 1600 * Math.Cos(an - 0.008), cy + 2100 * Math.Sin(an - 0.008)), P(cx + 1600 * Math.Cos(an + 0.008), cy + 2100 * Math.Sin(an + 0.008)) }); }
            }
            double fl = k > 0 && u <= 0.55 && u < 0.08 ? 1 - u / 0.08 : 0;
            if (k == 14 && p > 0.36 && p < 0.56) fl = 1 - (p - 0.36) / 0.2;
            if (fl > 0.02) using (var br = new SolidBrush(A(Color.White, 0.55 * fl))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
            g.Restore(nc);
        }
        Action<string, string, int, int, Color> head = (a, b, from, to, col) => { double t0 = from == 0 ? -1 : c.L(from) - 0.15, t1 = to >= N ? c.Dur + 1 : c.L(to) - 0.15; if (lt >= t0 && lt < t1) TopHook(g, a, b, t0, lt, 1, col); };
        head("THE MOON IS", "FALLING", 0, 1, red);
        head("240,000 MILES", "5 DAYS", 1, 2, yel);
        head("HALFWAY", "DAY 4", 2, 3, yel);
        head("TIDES", "8x STRONGER", 3, 4, yel);
        head("FINAL 2 HOURS", "1000x", 4, 5, red);
        head("BIGGER THAN ANY", "OCEAN TSUNAMI", 5, 6, red);
        head("THE MOON", "BREAKS", 6, 7, yel);
        if (k == 17) head("NOWHERE", "TO HIDE", 8, 9, red);
    }

    static bool WeekShort(Graphics g, Ctx c, string s)
    {
        switch (s)
        {
            case "s5_w1": SW1(g, c); return true;
            case "s5_w2": SW2(g, c); return true;
            case "s5_w3": SW3(g, c); return true;
            case "s5_w4": SW4(g, c); return true;
            case "s5_w5": SW5(g, c); return true;
            case "s5_w6": SW6(g, c); return true;
            case "s5_w7": SW7(g, c); return true;
            case "s5_w8": SW8(g, c); return true;
        }
        return false;
    }
}

public static class AbScoreWeek
{
    static int[] C(params int[] n) { return n; }
    // original hype track: 150 bpm drift-phonk style. Hard distorted kick and 808, loud cowbell hook,
    // claps, rolling hats, snare build into the scream, double-time energy after it.
    static void Beat(AabeMix m, double dur, double hush0, double hush1)
    {
        int sr = AabeMix.SR; double step = 60.0 / 150 / 4; var r = new Random(3);
        int[] hook = { 76, 0, 76, 79, 0, 76, 0, 74, 76, 0, 71, 0, 74, 71, 69, 0 };
        int[] hook2 = { 76, 0, 76, 83, 0, 81, 0, 79, 76, 0, 79, 0, 74, 76, 71, 74 };
        Func<double, double> hz = n => 440 * Math.Pow(2, (n - 69) / 12.0);
        Action<double, double, Func<double, double>, double> put = (t0, len, wave, pan) => {
            int a = (int)(t0 * sr), n = (int)(len * sr);
            for (int i = 0; i < n && a + i < m.BL.Length; i++) { if (a + i < 0) continue; double s = i / (double)sr, v = wave(s) * Math.Min(1, (n - i) / (0.006 * sr)); m.BL[a + i] += (float)(v * (1 - pan)); m.BR[a + i] += (float)(v * (1 + pan)); }
        };
        Action<double, double> clap = (t, g) => { double lp = 0; put(t, 0.2, s => { double nz = r.NextDouble() * 2 - 1; lp += (nz - lp) * 0.3; double burst = s < 0.03 ? (((int)(s / 0.01)) % 2 == 0 ? 1 : 0.3) : 1; return g * (nz - lp * 0.5) * burst * Math.Exp(-s * 20); }, 0.04); };
        // build-up while everyone breathes in
        for (double t = hush0, gap = 0.2; t < hush1 - 0.12; t += gap, gap = Math.Max(0.045, gap * 0.82)) clap(t, 0.1 + 0.2 * (t - hush0) / (hush1 - hush0));
        for (int k = 0; k * step < dur - 0.1; k++)
        {
            double t = k * step; int s16 = k % 16, bar = (k / 16) % 4;
            if (t > hush0 - 0.05 && t < hush1) continue;
            bool big = t >= hush1;
            if (s16 % 4 == 0 || s16 == 14) { double ph = 0; put(t, 0.2, s => { ph += (50 + 170 * Math.Exp(-s * 40)) / sr; return 0.46 * Math.Tanh(3.0 * Math.Sin(6.283 * ph)) * Math.Exp(-s * 12); }, 0); }
            if (s16 == 0 || s16 == 3 || s16 == 6 || s16 == 10 || s16 == 14) { double f0 = hz(s16 == 10 ? 31 : s16 == 14 ? 35 : bar == 3 ? 29 : 28), ph = 0; put(t, step * 3, s => { ph += f0 * (1 + 0.5 * Math.Exp(-s * 45)) / sr; return 0.27 * Math.Tanh(4.0 * Math.Sin(6.283 * ph)) * Math.Exp(-s * 3); }, 0); }
            if (s16 == 4 || s16 == 12) clap(t, 0.44);
            { double prev = 0; double g0 = s16 % 4 == 2 ? 0.17 : 0.08; put(t, 0.06, s => { double nz = r.NextDouble() * 2 - 1, h = nz - prev; prev = nz; return g0 * h * Math.Exp(-s * (s16 % 4 == 2 ? 40 : 90)); }, s16 % 2 == 0 ? 0.3 : -0.3); }
            if (big && bar % 2 == 1 && s16 >= 12) { double prev = 0; put(t + step / 2, 0.04, s => { double nz = r.NextDouble() * 2 - 1, h = nz - prev; prev = nz; return 0.09 * h * Math.Exp(-s * 90); }, 0); }
            int note = (bar % 2 == 0 ? hook : hook2)[s16];
            if (note > 0) { double f1 = hz(note); Func<double, double> bell = s => { double sq = Math.Sign(Math.Sin(6.283 * f1 * s)) + Math.Sign(Math.Sin(6.283 * f1 * 1.482 * s)); return (big ? 0.12 : 0.085) * Math.Tanh(1.6 * sq) * (0.35 * Math.Exp(-s * 6) + 0.65 * Math.Exp(-s * 28)); }; put(t, 0.22, bell, -0.12); put(t + step * 1.5, 0.12, s => 0.3 * bell(s), 0.45); }
            if (big && s16 == 0 && bar == 0) { double lp = 0; put(t, 1.1, s => { double nz = r.NextDouble() * 2 - 1; lp += (nz - lp) * 0.6; return 0.2 * (nz - lp) * Math.Exp(-s * 3.2); }, 0); }
        }
    }
    // a crowd scream: many wobbling voices with harmonics, plus breathy noise
    static void Roar(AabeMix m, double t0, double t1, double amp)
    {
        int sr = AabeMix.SR, a = (int)(t0 * sr), b = Math.Min(m.FL.Length, (int)(t1 * sr));
        var r = new Random(9); int n = 90; var f = new double[n]; var ph = new double[n]; var vr = new double[n]; var pan = new double[n];
        for (int v = 0; v < n; v++) { f[v] = 260 + 620 * r.NextDouble(); ph[v] = r.NextDouble(); vr[v] = 3 + 5 * r.NextDouble(); pan[v] = r.NextDouble(); }
        double lp = 0, hp = 0;
        for (int i = a; i < b; i++)
        {
            double s = (i - a) / (double)sr, env = Math.Min(1, s / 0.18) * Math.Min(1, (b - i) / (0.5 * sr)), l = 0, rr = 0;
            for (int v = 0; v < n; v++)
            {
                ph[v] += f[v] * (1 + 0.03 * Math.Sin(6.283 * vr[v] * s + v) - 0.04 * s / Math.Max(1, t1 - t0)) / sr;
                double w = 6.283 * ph[v], x = Math.Sin(w) + 0.55 * Math.Sin(2 * w) + 0.35 * Math.Sin(3 * w);
                l += x * (1 - pan[v]); rr += x * pan[v];
            }
            double nz = r.NextDouble() * 2 - 1; lp += (nz - lp) * 0.3; hp += (lp - hp) * 0.06; double air = (lp - hp) * 1.6;
            m.FL[i] += (float)(amp * env * (l / 14 + air)); m.FR[i] += (float)(amp * env * (rr / 14 + air));
        }
    }
    public static void Build(string[] voFiles, double[] ls, double[] le, double[] shotT, string[] scn, int[] chap, string[] caps,
                             double[] cueT, string[] cueN, int[] cueL, double dur, string outPath)
    {
        var m = new AabeMix(dur);
        if (scn[0] == "s5_w8")
        {
            Beat(m, dur, ls[7] - 0.7, ls[7] - 0.02);
            m.Boom(0.02, 0.5); m.Riser(ls[7], 1.2, 0.22); m.Boom(ls[2], 0.4); m.Splash(ls[3] + 0.5, 0.4); m.Boom(ls[4], 0.5); m.Rumble(ls[4], ls[6], 0.14, 0.2); m.Splash(ls[5] + 1.2, 0.5); m.Boom(ls[6], 0.5); m.Creak(ls[6] + 0.8, 0.22);
            { double a7 = ls[7] - 0.2, b7 = a7 + (ls[8] - ls[7]) * 0.52; double hitT = a7 + (b7 - a7) * 0.38; m.Boom(hitT, 0.75); m.SubDrop(hitT, 0.5); m.Rumble(ls[8] - 0.2, dur - 0.3, 0.2, 0.04); }
            for (int i = 1; i < 9; i++) { double a0 = ls[i] - 0.2, b0 = i < 8 ? ls[i + 1] - 0.2 : dur; m.Hit(a0, 0.13); m.Whoosh(a0, 0.25, 0.11); m.Whoosh(a0 + (b0 - a0) * 0.52, 0.2, 0.09); m.Pop(a0 + (b0 - a0) * 0.52, 0.06); }
            for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
            m.Render(outPath, 5.0); return;
        }
        if (scn[0] == "s5_w7")
        {
            Beat(m, dur, ls[2] - 0.1, ls[3] - 0.02);
            m.Riser(ls[3], 1.5, 0.22); m.Whoosh(ls[2], 1.2, 0.2); m.Boom(ls[3], 0.55); Roar(m, ls[3] + 0.05, ls[4] - 0.1, 0.34); m.Boom(ls[6], 0.6); m.Rumble(ls[6], dur - 0.3, 0.12, 0.04);
            for (int i = 1; i < 7; i++) { double a0 = ls[i] - 0.1, b0 = i < 6 ? ls[i + 1] - 0.1 : dur; m.Hit(a0, 0.14); m.Whoosh(a0, 0.25, 0.12); m.Whoosh(a0 + (b0 - a0) * 0.52, 0.2, 0.09); m.Pop(a0 + (b0 - a0) * 0.8, 0.07); }
            for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
            m.Render(outPath, 5.0); return;
        }
        bool sea = scn[0] == "s5_w3" || scn[0] == "s5_w6", venus = scn[0] == "s5_w4";
        double turn = ls[4] - 0.2;
        m.Pad(0, ls[2], sea ? C(45, 52, 57, 60) : C(50, 57, 62, 65), 0.15, 0.2, 0.5, 1.0);
        m.Drone(ls[1], dur - 0.3, venus ? 27 : sea ? 24 : 29, 0.16, 1.0, 0.8);
        m.Pad(ls[2], turn, C(38, 45, 50, 53), 0.17, 0.12, 1.0, 0.4);
        m.Pad(turn, dur - 0.3, C(36, 43, 48, 49), 0.18, 0.15, 0.2, 1.0);
        if (sea) { m.Bubbles(0.1, 2.0, 24, 0.05); m.Growl(ls[3], 2.0, 0.12, -0.7, 0.4); m.Moan(ls[5], 0.1, 150, 70, 3.0); }
        else { m.Rumble(0, dur - 0.3, 0.04, 0.1); m.Breath(0.3, ls[3], 0.04, 2.4); m.Sonar(ls[5], 0.07); }
        for (double q = ls[2]; q < dur - 1.5; ) { double k = (q - ls[2]) / Math.Max(1, dur - ls[2]); m.Heart(q, 0.14 + 0.2 * k); q += 1.1 - 0.55 * k; }
        m.Riser(turn - 1.8, 1.8, 0.17); m.Boom(turn, 0.5); m.Tom(turn, 0.3, 44);
        for (int i = 1; i < 7; i++)
        {
            double a = ls[i] - 0.2, b = i < 6 ? ls[i + 1] - 0.2 : dur;
            m.Hit(a, 0.12); m.Whoosh(a, 0.35, 0.07); m.Whoosh(a + (b - a) * 0.52, 0.3, 0.05);
        }
        m.Boom(ls[6] + 0.5, 0.45); m.SubDrop(ls[6] + 0.5, 0.35);
        
        m.BedDip(dur - 0.4, dur - 0.05, dur, 0.01, 0.0);
        for (int i = 0; i < voFiles.Length; i++) if (!string.IsNullOrEmpty(voFiles[i])) m.AddVoice(voFiles[i], ls[i], 1.0);
        m.Render(outPath, 9.0);
    }
}