using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Ep3 v2: one continuous first-person fall, shown through real gravitational lensing (AbLens.cs).
// Scene names start with "n2_". The viewer wears an indestructible suit, so they survive to the surface.
public static partial class Ab
{
    static readonly string[] FallKeys = { "n2_step", "n2_fall", "n2_lens", "n2_stretch", "n2_clock", "n2_fall2" };
    static readonly double[] FallRv = { 2600, 1400, 70, 24, 9, 4.4, 2.905 };

    // distance from the star's centre (in Schwarzschild radii) at absolute time t, continuous through the whole fall
    static double FallR(double t)
    {
        var tk = new double[7];
        for (int i = 0; i < 6; i++) tk[i] = SceneStart(FallKeys[i]);
        tk[6] = SceneEnd("n2_fall2");
        if (t <= tk[0]) return FallRv[0];
        for (int i = 0; i < 6; i++)
            if (t < tk[i + 1])
            {
                double k = C01((t - tk[i]) / Math.Max(0.01, tk[i + 1] - tk[i]));
                if (i == 5) k = k * k * k; else k = 0.15 * k + 0.85 * Sm(k);
                return Math.Exp(Mix(Math.Log(FallRv[i]), Math.Log(FallRv[i + 1]), k));
            }
        return FallRv[6];
    }

    static LensCam NewLens(double r, double t)
    {
        return new LensCam { r = r, skyGain = 2.6, exposure = 1.0, starSpin = t * 0.35, fovDeg = 80, skyLon0 = 2.3 };
    }

    static void LensDraw(Graphics g, LensCam C, double glow = 0.3)
    {
        LensRender(g, C);
        double sx, sy, rad;
        if (C.stand) return;
        if (LensStarScreen(C, out sx, out sy, out rad))
        {
            if (rad < 4) { StarPoint(g, sx, sy, 10, Color.FromArgb(200, 230, 255), 1); Glow(g, sx, sy, 90, NBlue, 0.5); }
            else if (rad < 160) Glow(g, sx, sy, rad * 1.9 + 30, NBlue, glow);
        }
    }

    // helmet visor + live readouts
    static void VisorHud(Graphics g, double r, double a, double t, bool standing = false, double jitter = 0)
    {
        if (a <= 0.01) return;
        var nc = NoCam(g);
        try
        {
            // visor rim: dark soft edge
            using (var p = new GraphicsPath(FillMode.Alternate))
            {
                p.AddRectangle(new RectangleF(-60, -60, W + 120, H + 120));
                p.AddEllipse(F(-W * 0.09), F(-H * 0.2), F(W * 1.18), F(H * 1.4));
                using (var br = new SolidBrush(Color.FromArgb(B(235 * a), 4, 6, 12))) g.FillPath(br, p);
            }
            using (var ep = new GraphicsPath()) { ep.AddEllipse(F(-W * 0.09), F(-H * 0.2), F(W * 1.18), F(H * 1.4));
                using (var pg = new PathGradientBrush(ep) { CenterColor = Color.FromArgb(0, 4, 6, 12), SurroundColors = new[] { Color.FromArgb(B(215 * a), 4, 6, 12) } })
                { pg.Blend = new Blend { Positions = new[] { 0f, 0.14f, 1f }, Factors = new[] { 0f, 1f, 1f } }; g.FillPath(pg, ep); } }
            using (var rim = new Pen(Color.FromArgb(B(90 * a), 120, 190, 255), 2f)) g.DrawEllipse(rim, F(-W * 0.09), F(-H * 0.2), F(W * 1.18), F(H * 1.4));

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            Func<double, string> big = n => n >= 1e9 ? (n / 1e9).ToString(n >= 1e11 ? "0" : "0.0", inv) + " BILLION" : n >= 1e6 ? (n / 1e6).ToString("0.0", inv) + " MILLION" : n.ToString("N0", inv);
            double alt = Math.Max(0, (r - NS_R) * 4.13), v = standing ? 0 : Math.Sqrt(1 / r), gg = 2.0e11 * Math.Pow(NS_R / r, 2), rate = Math.Sqrt(1 - 1 / r);
            Color c = Color.FromArgb(140, 230, 255), hot = Color.FromArgb(255, 120, 90);
            var rj = new Random((int)(t * 30));
            Func<double> J = () => jitter > 0 ? (rj.NextDouble() - 0.5) * 40 * jitter : 0;
            double x0 = 250, x1 = W - 250, y0 = 150, y1 = H - 150;
            Txt(g, "ALTITUDE", 24, x0 + J(), y0 - 44, Color.FromArgb(200, 215, 235), a * 0.9, -1, Head, FontStyle.Bold, 3, Ink, 6);
            Txt(g, standing ? "0 KM  (SURFACE)" : (alt < 10 ? alt.ToString("0.000", inv) : big(alt)) + " KM", 48, x0 + J(), y0, c, a, -1, Head, FontStyle.Bold, 4, Ink, 2);
            Txt(g, "SPEED", 24, x1 + J(), y0 - 44, Color.FromArgb(200, 215, 235), a * 0.9, 1, Head, FontStyle.Bold, 3, Ink, 6);
            Txt(g, (v * 100).ToString("0.0", inv) + "% LIGHT", 48, x1 + J(), y0, v > 0.3 ? hot : c, a, 1, Head, FontStyle.Bold, 4, Ink, 2);
            Txt(g, "GRAVITY", 24, x1 + J(), y1 - 44, Color.FromArgb(200, 215, 235), a * 0.9, 1, Head, FontStyle.Bold, 3, Ink, 6);
            Txt(g, big(gg) + " g", 48, x1 + J(), y1, gg > 1e6 ? hot : c, a, 1, Head, FontStyle.Bold, 4, Ink, 2);
            Txt(g, "YOUR CLOCK", 24, x0 + J(), y1 - 44, Color.FromArgb(200, 215, 235), a * 0.9, -1, Head, FontStyle.Bold, 3, Ink, 6);
            Txt(g, (rate * 100).ToString("0.0", inv) + "% SPEED", 48, x0 + J(), y1, rate < 0.95 ? hot : c, a, -1, Head, FontStyle.Bold, 4, Ink, 2);
            // tiny suit status
            Txt(g, "SUIT: INTACT", 24, W / 2.0, H - 70, Color.FromArgb(120, 255, 160), a * 0.9, 0, Head, FontStyle.Bold, 3, Ink, 6);
        }
        finally { g.Restore(nc); }
    }

    // "ship computer replay" frame around the 2D explainer shots
    static void ReplayFrame(Graphics g, double a, double t)
    {
        if (a <= 0.01) return;
        var nc = NoCam(g);
        try
        {
            Color c = Color.FromArgb(140, 230, 255);
            double m = 46, L = 90;
            foreach (var cx in new[] { m, W - m }) foreach (var cy in new[] { m, H - m })
            {
                double sx = cx < W / 2 ? 1 : -1, sy = cy < H / 2 ? 1 : -1;
                Line(g, cx, cy, cx + L * sx, cy, c, 4, a * 0.85); Line(g, cx, cy, cx, cy + L * sy, c, 4, a * 0.85);
            }
            for (int y = 0; y < H; y += 6) using (var br = new SolidBrush(Color.FromArgb(B(16 * a), 0, 0, 0))) g.FillRectangle(br, 0, y, W, 2);
            double blink = (Math.Sin(t * 6) > 0) ? 1 : 0.35;
            Disc(g, m + 34, m + 40, 9, Color.FromArgb(255, 80, 70), a * blink);
            Txt(g, "SHIP COMPUTER  ·  REPLAY", 26, m + 56, m + 40, c, a * 0.9, -1, Head, FontStyle.Bold, 0, null, 6);
        }
        finally { g.Restore(nc); }
    }

    static void WhiteFlash(Graphics g, double k, Color? col = null)
    {
        if (k <= 0.003) return;
        var c = col ?? Color.FromArgb(235, 245, 255);
        var nc = NoCam(g);
        using (var br = new SolidBrush(Color.FromArgb(B(255 * k), c.R, c.G, c.B))) g.FillRectangle(br, -60, -60, W + 120, H + 120);
        g.Restore(nc);
    }

    static bool NScene2(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        switch (s)
        {
            // ======================= COLD OPEN: already standing on it =======================
            case "n2_coldsurf":
            {
                double tw = c.Cue("whoosh", c.L(1) + 3), tsh = c.Cue("shimmer", c.L(1) + 1);
                var C = NewLens(2.903, t); C.stand = true; C.fovDeg = 100;
                C.pitch = Mix(-0.55, 0.1, EInOut(Lin(lt, 0.6, tsh + 0.6))) + 0.25 * SmT(lt, tw, tw + 3) ;
                C.yaw = 3.3 + 0.05 * lt;
                C.skySpin = 0.04 * lt + 0.9 * Math.Pow(Math.Max(0, lt - tw), 1.6) * 0.15;
                LensDraw(g, C);
                VisorHud(g, 2.903, Lin(lt, 0.3, 1.0), t, true);
                Pop(g, "HUNDREDS OF SPINS A SECOND", 84, W / 2.0, 250, Color.White, lt, tw + 0.2, 1 - Lin(lt, c.L(2) - 0.2, c.L(2)));
                WhiteFlash(g, 1 - Lin(lt, 0, 0.35));
                return true;
            }
            case "n2_titlefall":
            {
                double tb = c.Cue("boom", c.Dur - 1.5);
                double k = EInOut(Lin(lt, 0.2, tb - 0.2));
                double r = Math.Exp(Mix(Math.Log(2.95), Math.Log(500), k));
                var C = NewLens(r, t); C.pitch = Mix(0.9, 0, k); C.fovDeg = Mix(100, 60, k);
                LensDraw(g, C);
                if (lt < tb)
                {
                    GlitchFx(g, t, 0.08 * (1 - k) + 0.03);
                    var nc = NoCam(g); double ba = 0.9 * (Math.Sin(t * 8) > -0.3 ? 1 : 0.4); using (var br = new SolidBrush(Color.FromArgb(B(255 * ba), 255, 255, 255))) { g.FillPolygon(br, new[] { new PointF(130, 70), new PointF(130, 112), new PointF(100, 91) }); g.FillPolygon(br, new[] { new PointF(162, 70), new PointF(162, 112), new PointF(132, 91) }); } Txt(g, "REWIND", 44, 180, 91, Color.White, ba, -1, Head, FontStyle.Bold, 4, Ink, 4); g.Restore(nc);
                }
                Pop(g, "WHAT HAPPENS IF YOU FALL", 90, W / 2.0, 170, Color.White, lt, tb);
                Pop(g, "INTO A NEUTRON STAR?", 130, W / 2.0, H - 170, NBlue, lt, tb + 0.2);
                WhiteFlash(g, 0.8 * (1 - Lin(lt, tb, tb + 0.35)) * Lin(lt, tb - 0.05, tb));
                return true;
            }

            // ======================= 1. THE APPROACH =======================
            case "n2_replay":
            {
                double ts = c.Cue("slam", c.L(0) + 3), th = c.Cue("hit", c.L(1) + 3);
                Space(g, t, lt * 10, lt * 3, 1, "red", 0.4, 0.9);
                double imp = EInOut(Lin(lt, ts - 0.35, ts + 0.45));
                double dim = SmT(lt, 1.0, ts - 0.4);
                double R = Mix(400, 40, imp) * (1 + 0.03 * Math.Sin(lt * 5) * (1 - imp));
                if (imp < 0.98)
                    LiveStar(g, W / 2.0, H / 2.0, R, Lerp(Color.FromArgb(255, 220, 160), Color.FromArgb(200, 90, 60), dim), Lerp(Color.FromArgb(230, 80, 40), Color.FromArgb(120, 30, 20), dim), 1 - 0.3 * imp, t, 9);
                if (lt > ts - 0.4 && lt < th + 0.6)
                {
                    var r = new Random(4); double ia = Fade(lt, ts - 0.4, th + 0.6, 0.15, 0.4);
                    for (int i = 0; i < 160; i++)
                    {
                        double an = r.NextDouble() * 6.283, ph = r.NextDouble(), u = ((lt * 1.8 + ph) % 1.0);
                        double r0 = 700 * (1 - u) + 20, r1 = Math.Max(20, r0 - 90);
                        Line(g, W / 2.0 + Math.Cos(an) * r0, H / 2.0 + Math.Sin(an) * r0, W / 2.0 + Math.Cos(an) * r1, H / 2.0 + Math.Sin(an) * r1, Color.FromArgb(255, 200, 150), 3, ia * 0.7);
                    }
                }
                double coreR = Mix(60, 14, EInOut(Lin(lt, ts, th)));
                if (lt > ts - 0.1) { Glow(g, W / 2.0, H / 2.0, coreR * 4, NBlue, Lin(lt, ts - 0.1, ts + 0.3) * 0.7); NStar(g, W / 2.0, H / 2.0, coreR, t, 0.3, 0.3, 0.2, Lin(lt, ts, ts + 0.3)); }
                Pop(g, "UNDER 1 SECOND", 110, W / 2.0, 150, NRed, lt, ts, 1 - Lin(lt, c.L(1) - 0.2, c.L(1)));
                Pop(g, "EARTH-SIZED CORE  >  CITY-SIZED", 80, W / 2.0, 150, NBlue, lt, th);
                ReplayFrame(g, 1, t);
                return true;
            }
            case "n2_beam":
            {
                var C = NewLens(420, t); C.fovDeg = 60; C.yaw = 0.05 * Math.Sin(lt * 0.4); C.pitch = 0.03 * Math.Sin(lt * 0.3);
                LensDraw(g, C, 0.5);
                double sx, sy, rad; LensStarScreen(C, out sx, out sy, out rad);
                // two beams sweeping round twice a second; each pass hits the camera with a flash
                double a0 = SceneStart("n2_beam") + 0.3;
                double ph = ((t - a0) / 0.5) % 1.0; if (ph < 0) ph += 1;
                double ang = ph * 2 * Math.PI;
                for (int sgn = -1; sgn <= 1; sgn += 2)
                {
                    double an = ang + (sgn > 0 ? 0 : Math.PI), len = 2400, wid = 0.09 + 0.05 * Math.Abs(Math.Sin(an));
                    var pts = new[] { new PointF(F(sx), F(sy)), new PointF(F(sx + Math.Cos(an - wid) * len), F(sy + Math.Sin(an - wid) * len * 0.55)), new PointF(F(sx + Math.Cos(an + wid) * len), F(sy + Math.Sin(an + wid) * len * 0.55)) };
                    using (var path = new GraphicsPath()) { path.AddPolygon(pts);
                        using (var br = new PathGradientBrush(path) { CenterPoint = new PointF(F(sx), F(sy)), CenterColor = Color.FromArgb(150, 200, 230, 255), SurroundColors = new[] { Color.FromArgb(0, 120, 180, 255) } }) g.FillPath(br, path); }
                }
                for (int sgn = -1; sgn <= 1; sgn += 2) { double an = ang + (sgn > 0 ? 0 : Math.PI); for (int q = 1; q <= 8; q++) Glow(g, sx + Math.Cos(an) * q * 110, sy + Math.Sin(an) * q * 60, 70 + q * 12, Color.FromArgb(170, 210, 255), 0.22); }
                double fl = Math.Pow(Math.Max(0, Math.Cos(ang)), 30);
                WhiteFlash(g, 0.55 * fl, Color.FromArgb(200, 225, 255));
                if (fl > 0.5) GlitchFx(g, t, 0.15);
                VisorHud(g, 420, 0, t);
                Pop(g, "A COSMIC LIGHTHOUSE", 100, W / 2.0, 150, NBlue, lt, c.Cue("hit", 2) + 0.3, 1 - Lin(lt, c.Cue("pop", c.Dur - 2) - 0.2, c.Cue("pop", c.Dur - 2)));
                Pop(g, "HUNDREDS OF TIMES A SECOND", 84, W / 2.0, 150, Color.White, lt, c.Cue("pop", c.Dur - 2));
                Cockpit(g, 1);
                return true;
            }
            case "n2_mag":
            {
                double tg = c.Cue("glitch", 1.5), th = c.Cue("hit", c.L(1) + 3);
                var C = NewLens(250, t); C.fovDeg = 55; C.yaw = 0.06 * Math.Sin(lt * 0.5);
                LensDraw(g, C, 0.5);
                double gl = 0.5 * Lin(lt, tg, tg + 0.2) * (0.6 + 0.4 * Math.Sin(t * 13));
                if (lt > tg) GlitchFx(g, t, gl);
                Cockpit(g, 1);
                // credit card on the dashboard, its stripe scrambling
                double ca = Lin(lt, c.L(1) + 0.3, c.L(1) + 0.7), wipe = Lin(lt, th, th + 0.8);
                if (ca > 0)
                {
                    var nc = NoCam(g);
                    double cx = W * 0.5, cy = H * 0.62;
                    using (var p = RoundRect(cx - 200, cy - 125, 400, 250, 22)) using (var br = new LinearGradientBrush(new RectangleF(F(cx - 200), F(cy - 125), 400, 250), A(Color.FromArgb(40, 90, 200), ca), A(Color.FromArgb(120, 60, 200), ca), 30f)) g.FillPath(br, p);
                    var rr = new Random((int)(t * 12));
                    for (int k = 0; k < 48; k++) { double qx = cx - 200 + k * 8.3; using (var br = new SolidBrush(A(Color.FromArgb(15, 15, 20), ca))) g.FillRectangle(br, F(qx + (rr.NextDouble() - 0.5) * 34 * wipe), F(cy - 75 + (rr.NextDouble() - 0.5) * 50 * wipe), 8, 44); }
                    Disc(g, cx - 125, cy + 25, 22, Color.FromArgb(B(255 * ca), 230, 190, 90), 1);
                    if (wipe > 0.5) Txt(g, "WIPED", 80, cx, cy + 175, NRed, wipe, 0, Head, FontStyle.Bold, 6, Ink, 2);
                    g.Restore(nc);
                }
                Pop(g, "MAGNETIC FIELD", 110, W / 2.0, 250, NPurple, lt, tg, 1 - Lin(lt, c.L(1) - 0.2, c.L(1)));
                Pop(g, "FROM HALFWAY TO THE MOON", 84, W / 2.0, 250, NPurple, lt, th + 0.2);
                return true;
            }

            // ======================= 3. THE FALL =======================
            case "n2_step":
            {
                double tw = c.Cue("whoosh", c.Dur - 1);
                double r = FallR(t);
                var C = NewLens(r, t); C.fovDeg = 70; C.yaw = 0.12 * Math.Sin(lt * 0.3); C.roll = 0.15 * SmT(lt, tw, tw + 2);
                LensDraw(g, C, 0.5);
                Cockpit(g, 1 - Lin(lt, tw - 0.1, tw + 0.6));
                VisorHud(g, r, Lin(lt, tw, tw + 0.6), t);
                Pop(g, "INDESTRUCTIBLE SUIT: ON", 84, W / 2.0, 260, Color.FromArgb(120, 255, 160), lt, 1.2, 1 - Lin(lt, tw - 1.4, tw - 1.1));
                Pop(g, "ENGINES OFF", 110, W / 2.0, 260, NRed, lt, tw - 1.0, 1 - Lin(lt, tw + 0.4, tw + 0.7));
                return true;
            }
            case "n2_fall":
            {
                double tsh = c.Cue("shimmer", c.Dur - 2);
                double r = FallR(t);
                var C = NewLens(r, t); C.fovDeg = 75;
                C.yaw = 0.22 * Math.Sin(lt * 0.17) + 0.08; C.pitch = 0.1 * Math.Sin(lt * 0.13 + 1); C.roll = 0.15 + 0.1 * Math.Sin(lt * 0.1);
                LensDraw(g, C);
                VisorHud(g, r, 1, t);
                Pop(g, "LIGHT ITSELF BENDS", 100, W / 2.0, 260, NGold, lt, tsh);
                return true;
            }
            case "n2_stretch":
            {
                double tdr = c.Cue("drop", c.Dur * 0.5), tp = c.Cue("pop", c.Dur - 2);
                double r = FallR(t);
                var C = NewLens(r, t); C.fovDeg = 80; C.pitch = 0.42; C.yaw = 0.1 * Math.Sin(lt * 0.2);
                LensDraw(g, C);
                // the unprotected you: stretched, then pulled apart into a stream
                double st = 1 + 4.5 * EInOut(Lin(lt, 0.8, tdr));
                double dis = Lin(lt, tdr - 0.2, tdr + 1.2);
                var nc = NoCam(g);
                double px = W * 0.66, py = H * 0.47;
                if (dis < 1)
                {
                    var gs = g.Save(); g.TranslateTransform(F(px), F(py)); g.ScaleTransform(F(1 / Math.Sqrt(st)), F(st));
                    Person(g, 0, 60, 190, Color.FromArgb(255, 120, 100), 0.85 * (1 - dis));
                    g.Restore(gs);
                }
                if (dis > 0)
                {
                    var rnd = new Random(6);
                    for (int i = 0; i < 260; i++) { double u = ((lt * 0.6 + rnd.NextDouble()) % 1.0); Glow(g, px + (rnd.NextDouble() - 0.5) * 24 * (1 - u), py - 80 + u * H * 0.75, 4 + 4 * rnd.NextDouble(), i % 4 == 0 ? NGold : NRed, dis * 0.85); }
                }
                Txt(g, "WITHOUT THE SUIT", 38, px + 70, py - 40, NRed, Lin(lt, 0.8, 1.2), -1, Head, FontStyle.Bold, 4, Ink, 4);
                // you, in the suit: unharmed
                double qx = W * 0.32, qy = H * 0.5;
                Person(g, qx, qy + 90, 190, Color.FromArgb(225, 235, 250), Lin(lt, 0.3, 0.7));
                Txt(g, "YOU (SUIT ON)", 38, qx, qy - 150, Color.FromArgb(120, 255, 160), Lin(lt, 0.5, 0.9), 0, Head, FontStyle.Bold, 4, Ink, 4);
                // pull arrows: feet pulled harder than head
                for (int k = 0; k < 2; k++) { double ax = k == 0 ? qx - 70 : qx + 70; Line(g, ax, qy - 40, ax, qy - 10, NGold, 4, 0.8 * Lin(lt, 1, 1.4)); Line(g, ax, qy + 100, ax, qy + 175, NRed, 7, 0.9 * Lin(lt, 1, 1.4)); }
                g.Restore(nc);
                VisorHud(g, r, 1, t);
                Pop(g, "SPAGHETTIFICATION", 110, W / 2.0, 260, NGold, lt, tp);
                return true;
            }
            case "n2_lens":
            {
                double ts = c.Cue("slam", c.Dur - 2);
                double r = FallR(t);
                var C = NewLens(r, t); double angR = Math.Asin(Math.Min(1, 3.58 * Math.Sqrt(1 - 1 / r) / r)); C.fovDeg = 2 * Math.Atan(Math.Tan(angR) * 960 / 300) * 180 / Math.PI; C.posPhi = 0.35 * lt / Math.Max(1, c.Dur); C.yaw = -0.6 * angR; C.pitch = -0.2 * angR;
                C.starSpin = 0;   // hold the surface still so the marked spot stays put
                // a spot on the far side of the star (115 degrees round from the point facing you)
                double ang = Math.PI / 2 + 0.55 * Math.Max(0.05, LensPsiMax(r) - Math.PI / 2);
                V3d e1, fw, rt, up; CamBasis(C, out e1, out fw, out rt, out up);
                V3d far = (e1 * Math.Cos(ang) + up * Math.Sin(ang)).N();
                C.track = true; C.tx = far.x; C.ty = far.y; C.tz = far.z;
                LensDraw(g, C);
                double ma = Lin(lt, ts - 1.5, ts - 1.0);
                if (C.trackD < 0.02 && ma > 0)
                {
                    var nc = NoCam(g);
                    double pr = 26 + 6 * Math.Sin(t * 5);
                    Ring(g, C.trackSX, C.trackSY, pr, NGold, 5, ma); Ring(g, C.trackSX, C.trackSY, pr + 16, NGold, 2, ma * 0.6);
                    double ly = C.trackSY < 330 ? 1 : -1; Line(g, C.trackSX + pr * 0.8, C.trackSY + pr * 0.8 * ly, C.trackSX + 170, C.trackSY + 130 * ly, NGold, 3, ma);
                    Txt(g, "THE FAR SIDE", 44, C.trackSX + 180, C.trackSY + 150 * ly, NGold, ma, -1, Head, FontStyle.Bold, 5, Ink, 4);
                    g.Restore(nc);
                }
                // small diagram: light from the back curving round to your eye
                {
                    var nc = NoCam(g); double da = Lin(lt, 1.0, 1.6) * (1 - Lin(lt, ts - 1.6, ts - 1.2) * 0.0);
                    double cx = W - 360, cy = 560, R = 70;
                    using (var br = new SolidBrush(Color.FromArgb(B(160 * da), 6, 10, 22))) g.FillRectangle(br, F(cx - 140), F(cy - 130), 360, 240);
                    Disc(g, cx, cy, R, Color.FromArgb(225, 235, 255), da);
                    double ex = cx + 190, ey = cy;
                    Disc(g, ex, ey, 10, Color.White, da);
                    double k = (lt * 0.6) % 1.0;
                    using (var pen = new Pen(A(NGold, da), 4f))
                    {
                        g.DrawBezier(pen, F(cx - R * 0.55), F(cy - R * 0.85), F(cx - R * 0.3), F(cy - R * 2.1), F(cx + R * 1.6), F(cy - R * 1.6), F(ex - 12), F(ey - 4));
                    }
                    Disc(g, cx - R * 0.55, cy - R * 0.85, 9, NGold, da);
                    Txt(g, "LIGHT FROM THE BACK", 26, cx + 40, cy + 95, NGold, da, 0, Head, FontStyle.Bold, 0, null, 3);
                    g.Restore(nc);
                }
                VisorHud(g, r, 1, t);
                return true;
            }
            case "n2_clock":
            {
                double tg = c.Cue("glitch", 1), th = c.Cue("hit", c.Dur - 1.5);
                double r = FallR(t);
                var C = NewLens(r, t); C.fovDeg = 85; C.yaw = 0.35 + 0.05 * Math.Sin(lt * 0.4); C.pitch = 0.1;
                LensDraw(g, C);
                double rate = Math.Sqrt(1 - 1 / r), secs0 = lt * 6;
                var nc = NoCam(g);
                double ca = Lin(lt, 0.3, 0.8);
                double sMine = lt < tg ? secs0 : tg * 6 + (lt - tg) * 6 * Mix(1, 0.81, Lin(lt, tg, th));
                Clock(g, W * 0.37, H * 0.56, 150, sMine, Color.FromArgb(255, 120, 100), ca, "YOUR WATCH");
                Clock(g, W * 0.63, H * 0.56, 150, secs0, Color.FromArgb(140, 230, 255), ca, "BACK HOME");
                g.Restore(nc);
                VisorHud(g, r, 1, t);
                return true;
            }
            case "n2_fall2":
            {
                double r = FallR(t);
                double k = Lin(lt, 0, c.Dur);
                var C = NewLens(r, t); C.fovDeg = Mix(85, 105, k); C.pitch = Mix(0.05, 0.95, EInOut(k)); C.roll = 0.3 * Math.Sin(lt * 0.5) * k;
                LensDraw(g, C);
                StarTunnel(g, t, 200 + 2600 * k * k, 0.6 * k, W / 2.0, H * 0.75, 3);
                VisorHud(g, r, 1, t, false, k * k * 0.6);
                WhiteFlash(g, Lin(lt, c.Dur - 0.3, c.Dur - 0.02));
                return true;
            }

            // ======================= 4. THE SURFACE =======================
            case "n2_land":
            {
                double tsh = c.Cue("shimmer", c.Dur - 1.5);
                var C = NewLens(2.903, t); C.stand = true; C.fovDeg = 100;
                C.pitch = Mix(-0.7, 0.05, EInOut(Lin(lt, 0.8, tsh + 1.0))); C.yaw = 0.05 * lt;
                C.skySpin = 0.05 * lt;
                LensDraw(g, C);
                VisorHud(g, 2.903, 1, t, true, 0.6 * (1 - Lin(lt, 0, 1.2)));
                WhiteFlash(g, 1 - Lin(lt, 0.1, 1.3));
                return true;
            }
            case "n2_surface":
            {
                double th = c.Cue("hit", c.Dur - 1.5);
                var C = NewLens(2.903, t); C.stand = true; C.fovDeg = 100;
                C.pitch = 0.05 - 0.12 * SmT(lt, th - 1.5, th); C.yaw = 0.4 + 0.06 * lt; C.skySpin = 0.05 * (lt + SceneStart("n2_surface"));
                LensDraw(g, C);
                // a ruler on the ground for the "mountains"
                double ra = Lin(lt, th - 0.2, th + 0.2);
                if (ra > 0)
                {
                    var nc = NoCam(g);
                    double gx = W / 2.0, gy = H * 0.72;
                    Line(g, gx - 300, gy, gx + 300, gy, NGold, 4, ra);
                    for (int i = 0; i <= 10; i++) Line(g, gx - 300 + i * 60, gy, gx - 300 + i * 60, gy - (i % 5 == 0 ? 26 : 14), NGold, 3, ra);
                    using (var p = new GraphicsPath()) { p.AddBezier(F(gx - 40), F(gy - 2), F(gx - 15), F(gy - 9), F(gx + 15), F(gy - 9), F(gx + 40), F(gy - 2)); using (var pen = new Pen(A(Color.White, ra), 3f)) g.DrawPath(pen, p); }
                    Txt(g, "TALLEST \"MOUNTAIN\"", 30, gx, gy + 40, Color.White, ra, 0, Head, FontStyle.Bold, 4, Ink, 3);
                    g.Restore(nc);
                }
                VisorHud(g, 2.903, 1, t, true);
                return true;
            }
            case "n2_drop":
            {
                double tp = c.Cue("pop", 1.2), tb = c.Cue("boom", c.Dur - 1.5);
                var C = NewLens(2.903, t); C.stand = true; C.fovDeg = 100; C.pitch = 0.3 - 0.25 * SmT(lt, tb - 0.4, tb); C.yaw = 0.8 + 0.04 * lt; C.skySpin = 0.05 * (lt + SceneStart("n2_drop"));
                LensDraw(g, C);
                var nc = NoCam(g);
                double gx = W * 0.52, gy = H * 0.7;
                if (lt > tp && lt < tb)
                {
                    double k = Math.Pow(Lin(lt, tp, tb), 3);
                    double mx = Mix(W * 0.45, gx, k), my = Mix(-40, gy, k);
                    Glow(g, mx, my, 40 + 40 * k, Color.White, 0.6);
                    using (var p = RoundRect(mx - 14, my - 18, 28, 36, 9)) using (var br = new SolidBrush(Color.FromArgb(250, 245, 235))) g.FillPath(br, p);
                    if (k > 0.2) Line(g, mx, my - 30, mx - (mx - W * 0.45) * 0.3, my - 260 * k, Color.FromArgb(200, 220, 255), 6, 0.5 * k);
                    if (k < 0.15) Txt(g, "1 MARSHMALLOW", 34, mx + 40, my + 10, Color.White, 1 - Lin(k, 0.1, 0.15), -1, Head, FontStyle.Bold, 4, Ink, 3);
                }
                if (lt >= tb)
                {
                    double e = lt - tb;
                    Glow(g, gx, gy, 300 + 900 * EOut(C01(e / 1.2)), Color.FromArgb(200, 170, 255), Math.Exp(-e * 1.6));
                    for (int q = 0; q < 3; q++) { double rr = 80 + 1400 * EOut(C01((e - q * 0.12) / 1.6)); using (var pen = new Pen(A(Color.White, C01(1 - e / 1.6) * (1 - q * 0.25)), 8 - q * 2)) g.DrawEllipse(pen, F(gx - rr), F(gy - rr * 0.18), F(rr * 2), F(rr * 0.36)); }
                }
                g.Restore(nc);
                WhiteFlash(g, 0.9 * Math.Exp(-Math.Max(0, lt - tb) * 5) * (lt > tb ? 1 : 0), Color.FromArgb(225, 215, 255));
                VisorHud(g, 2.903, 1, t, true, lt > tb ? 0.5 * Math.Exp(-(lt - tb) * 2) : 0);
                return true;
            }
            case "n2_spin":
            {
                double tw = c.Cue("whoosh", 2);
                var C = NewLens(2.903, t); C.stand = true; C.fovDeg = 110; C.pitch = Mix(0.25, 0.85, EInOut(Lin(lt, 0, 2.5))); C.yaw = 4.0 + 0.03 * lt;
                double sp0 = 0.05 * (lt + SceneStart("n2_spin")), acc = Math.Max(0, lt - tw);
                C.skySpin = sp0 + 0.5 * acc * Math.Min(acc, 2.5) / 2.5 * 1.2;
                LensDraw(g, C);
                VisorHud(g, 2.903, 1, t, true);
                Pop(g, "SLOWED DOWN 1,000,000x", 70, W / 2.0, 250, Color.White, lt, tw + 1.2);
                return true;
            }
            case "n2_lookup":
            {
                double tso = c.Cue("sonar", c.Dur - 1.5);
                var C = NewLens(2.903, t); C.stand = true; C.fovDeg = 105; C.pitch = Mix(0.3, 1.05, EInOut(Lin(lt, 0, 2))); C.yaw = 4.2; C.skySpin = 0.05 * (lt + SceneStart("n2_lookup"));
                LensDraw(g, C);
                var nc = NoCam(g);
                double cx = W * 0.55, cy = H * 0.33, a = Lin(lt, 0.6, 1.4), sep = 46;
                for (int sgn = -1; sgn <= 1; sgn += 2)
                {
                    double ph = t * 2.2 + (sgn > 0 ? 0 : Math.PI);
                    double x = cx + Math.Cos(ph) * sep, y = cy + Math.Sin(ph) * sep * 0.45;
                    Glow(g, x, y, 60, NBlue, 0.6 * a); StarPoint(g, x, y, 9, Color.White, a);
                }
                Ring(g, cx, cy, 120 + 10 * Math.Sin(t * 3), NGold, 3, Lin(lt, tso, tso + 0.3) * 0.8);
                g.Restore(nc);
                Pop(g, "TWO NEUTRON STARS", 100, W / 2.0, 250, NGold, lt, tso + 0.1);
                VisorHud(g, 2.903, 1, t, true);
                return true;
            }
        }
        return false;
    }
}
