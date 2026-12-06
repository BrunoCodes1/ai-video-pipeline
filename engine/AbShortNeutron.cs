using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Ep3 vertical Short (1080x1920). Scene names start with "s3_".
public static partial class Ab
{
    static bool ShortNeutron(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        Color yel = Color.FromArgb(255, 215, 40);
        var st0 = g.Save();
        camBase = g.Transform;
        double z = 1.05 + 0.12 * Sm(c.K);
        double dx = 16 * Math.Sin(t * 0.23) + 4 * Math.Sin(t * 1.3), dy = 20 * Math.Sin(t * 0.17 + 1) + 4 * Math.Sin(t * 1.7 + 2);
        g.TranslateTransform(F(W / 2.0 + dx), F(H / 2.0 + dy)); g.ScaleTransform(F(z), F(z)); g.RotateTransform(F(0.8 * Math.Sin(t * 0.13) + 0.25 * Math.Sin(t * 0.63))); g.TranslateTransform(-W / 2f, -H / 2f);
        bool ok = true;
        switch (s)
        {
            case "s3_hook":
            {
                double tb = c.Cue("boom", c.Dur * 0.8);
                VSpace(g, t, 0, lt * 20, "teal", 0.3, 0.8);
                double yaw = 0.3 + lt * 0.05, pitch = 0.6, dist = 70 - lt * 2;
                City(g, t, W / 2.0, H * 0.66, yaw, pitch, dist, 900, 1, Lin(lt, 0.8, 1.3));
                PointF q; double zc; P3(0, Mix(30, 15, EOut(Lin(lt, 0, 1.5))), 0, yaw, pitch, dist, 900, W / 2.0, H * 0.66, out q, out zc);
                double rr = 10 * 900 / zc;
                Sprite(g, GlowBmp(), q.X, q.Y + rr * 3, rr * 12, rr * 5, 0, NBlue, 0.35);
                NStar(g, q.X, q.Y, rr, t, 0.15, 0.7, 0.5, 1, 45, 14);
                if (lt < 0.25) using (var fb = new SolidBrush(Color.FromArgb(B(230 * (1 - lt / 0.25)), 225, 240, 255))) g.FillRectangle(fb, -50, -50, W + 100, H + 100);
                TopHook(g, "THIS STAR IS", "THE SIZE OF A CITY", 0, lt, 1 - Lin(lt, tb - 0.15, tb), Color.White);
                TopHook(g, "BUT IT'S HEAVIER", "THAN THE SUN", tb, lt, Lin(lt, tb, tb + 0.1), yel);
                break;
            }
            case "s3_spoon":
            {
                double ts = c.Cue("slam", c.Dur * 0.6);
                VSpace(g, t, 0, lt * 25, "violet", 0.4, 1);
                Glow(g, W / 2.0, H * 0.5, 700, NBlue, 0.4);
                Spoon(g, W * 0.42, H * 0.5, 2.6, -40 + 6 * Math.Sin(t), 1, 1);
                var r = new Random(14);
                for (int i = 0; i < 50; i++) { double u = ((lt * 0.3 + r.NextDouble()) % 1.0); Glow(g, W * 0.42 + (r.NextDouble() - 0.5) * 300, H * 0.5 - 40 - u * 500, 6 + 8 * r.NextDouble(), NBlue, (1 - u) * 0.8); }
                double kc = EOut(Lin(lt, ts, ts + 0.9));
                TopHook(g, "ONE TEASPOON", "WEIGHS", 0.2, lt, 1 - Lin(lt, ts - 0.15, ts), Color.White);
                if (lt > ts - 0.05)
                {
                    var st = g.Save(); g.TranslateTransform(W / 2f, F(H * 0.14)); double sc = Back(Lin(lt, ts, ts + 0.3)); g.ScaleTransform(F(sc), F(sc));
                    ThumbText(g, (1000000000 * kc).ToString("N0", System.Globalization.CultureInfo.InvariantCulture), 130, 0, -40, yel, 0, 1000);
                    ThumbText(g, "TONNES", 100, 0, 90, Color.White, 0, 1000);
                    g.Restore(st);
                }
                break;
            }
            case "s3_fall":
            {
                double td = c.Cue("drop", c.Dur * 0.85);
                { double rr0 = Math.Exp(Mix(Math.Log(70), Math.Log(18), Sm(lt / c.Dur))); var LC0 = NewLens(rr0, t); LC0.fovDeg = 70; LC0.pitch = 0.55; LC0.yaw = 0.05 * Math.Sin(lt * 0.4); LensDraw(g, LC0); }
                double stt = 1 + 3.5 * EInOut(Lin(lt, 0.3, td));
                double dis = Lin(lt, td - 0.3, td + 1.0);
                if (dis < 1)
                {
                    var st = g.Save(); g.TranslateTransform(W / 2f, F(H * 0.3)); g.ScaleTransform(F(1.3 / Math.Sqrt(stt)), F(stt));
                    Person(g, 0, 120, 180, Color.White, 1 - dis);
                    g.Restore(st);
                }
                var r = new Random(6);
                for (int i = 0; i < 300; i++) { double u = ((lt * 0.6 + r.NextDouble()) % 1.0); Glow(g, W / 2.0 + (r.NextDouble() - 0.5) * 40 * (1 - u), H * 0.2 + u * H * 0.6, 5 + 4 * r.NextDouble(), i % 4 == 0 ? yel : NBlue, dis * 0.9); }
                TopHook(g, "GRAVITY", "STRETCHES YOU", 0.3, lt, 1 - Lin(lt, td - 0.15, td), Color.White);
                TopHook(g, "INTO A STREAM", "OF ATOMS", td, lt, Lin(lt, td, td + 0.1), yel);
                break;
            }
            case "s3_back":
            {
                double tsh = c.Cue("shimmer", c.Dur * 0.6);
                {
                    double rr = Math.Exp(Mix(Math.Log(60), Math.Log(30), lt / c.Dur));
                    var LC = NewLens(rr, t); double angR = Math.Asin(Math.Min(1, 3.58 * Math.Sqrt(1 - 1 / rr) / rr));
                    LC.fovDeg = 2 * Math.Atan(Math.Tan(angR) * 540 / 330) * 180 / Math.PI; LC.starSpin = 0; LC.posPhi = 0.2 * lt / c.Dur;
                    double ang = Math.PI / 2 + 0.55 * Math.Max(0.05, LensPsiMax(rr) - Math.PI / 2);
                    V3d e1, fw, rt, up; CamBasis(LC, out e1, out fw, out rt, out up); V3d far = (e1 * Math.Cos(ang) + up * Math.Sin(ang)).N();
                    LC.track = true; LC.tx = far.x; LC.ty = far.y; LC.tz = far.z;
                    LensDraw(g, LC);
                    double ma = Lin(lt, tsh - 0.6, tsh - 0.2);
                    if (LC.trackD < 0.02 && ma > 0)
                    {
                        var nc = NoCam(g); double pr = 30 + 6 * Math.Sin(t * 5);
                        Ring(g, LC.trackSX, LC.trackSY, pr, yel, 6, ma); Ring(g, LC.trackSX, LC.trackSY, pr + 18, yel, 2, ma * 0.6);
                        Line(g, LC.trackSX - pr * 0.8, LC.trackSY - pr * 0.6, LC.trackSX - 80, LC.trackSY - 60, yel, 4, ma);
                        Txt(g, "THE FAR SIDE", 52, LC.trackSX - 90, LC.trackSY - 75, yel, ma, 1, Head, FontStyle.Bold, 6, Ink, 4);
                        g.Restore(nc);
                    }
                }
                TopHook(g, "GRAVITY", "BENDS LIGHT", 0.2, lt, 1 - Lin(lt, tsh - 0.15, tsh), Color.White);
                TopHook(g, "YOU SEE", "ITS BACK", tsh, lt, Lin(lt, tsh, tsh + 0.1), yel);
                break;
            }
            case "s3_impact":
            {
                double ts = c.Cue("slam", c.Dur * 0.6), k = EInOut(Lin(lt, 0, c.Dur));
                { double rr = Math.Exp(Mix(Math.Log(6), Math.Log(2.91), k * k)); var LC = NewLens(rr, t); LC.fovDeg = Mix(70, 95, k); LC.pitch = Mix(0.1, 0.95, k); LensDraw(g, LC); }
                StarTunnel(g, t, 600 + 2400 * k * k, 0.7, W / 2.0, H * 0.7, 3);
                TopHook(g, "YOU'D HIT AT", "50%+ LIGHT SPEED", ts, lt, Lin(lt, ts, ts + 0.1), Color.FromArgb(255, 110, 90));
                using (var br = new SolidBrush(Color.FromArgb(B(255 * Lin(lt, c.Dur - 0.3, c.Dur)), 255, 255, 255))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                break;
            }
            case "s3_gold":
            {
                double tb = c.Cue("boom", 3), tend = c.L(0) + c.E(0) - c.L(0) - 1.6;
                VSpace(g, t, 0, lt * 15, "warm", 0.35, 0.9);
                if (lt < tb)
                {
                    double k = C01(lt / tb), sep = Mix(260, 30, Math.Pow(k, 1.6)), ph = 8 * Math.PI * Math.Pow(k, 2.2);
                    for (int sgn = -1; sgn <= 1; sgn += 2) NStar(g, W / 2.0 + Math.Cos(ph) * sep * sgn, H * 0.42 + Math.Sin(ph) * sep * 0.5 * sgn, 50, t, 0.3, 0.3, 0.2, 1, 35, 18, false, sgn);
                }
                Blast(g, W / 2.0, H * 0.42, lt - tb, 700, 17, Color.FromArgb(255, 150, 60), NGold, 1);
                double gr = EOut(Lin(lt, tb + 1.2, tb + 2.2));
                if (gr > 0) GoldRing(g, W / 2.0, H * 0.45, 300 * gr, t, gr);
                TopHook(g, "THE GOLD IN", "YOUR RING?", 0.2, lt, 1 - Lin(lt, tb - 0.15, tb), yel);
                TopHook(g, "FORGED IN A", "STAR CRASH", tb, lt, Lin(lt, tb, tb + 0.1), yel);
                double b = Lin(lt, tb + 1.4, tb + 1.7) * (0.85 + 0.15 * Math.Sin(t * 6));
                using (var path = RoundRect(W / 2.0 - 420, H * 0.665 - 60, 840, 120, 60)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, path);
                Txt(g, "THE WHOLE FALL: ON THE CHANNEL", 46, W / 2.0, H * 0.665, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 1);
                // loop: fade to the same white flash the Short opens on, so the replay is seamless
                using (var br = new SolidBrush(Color.FromArgb(B(230 * Lin(lt, c.Dur - 0.35, c.Dur)), 225, 240, 255))) g.FillRectangle(br, -50, -50, W + 100, H + 100);
                break;
            }
            // ---------------- Short #2: "You can see its back" (s3_bk_*) ----------------
            case "s3_bk_hook":
            case "s3_bk_end":
            {
                bool end = s == "s3_bk_end";
                double tsh = end ? 0 : c.Cue("shimmer", c.Dur * 0.6);
                double rr = end ? Mix(26, 21, Sm(lt / c.Dur)) : Mix(30, 26, Sm(lt / c.Dur));
                var LC = NewLens(rr, t); double angR = Math.Asin(Math.Min(1, 3.58 * Math.Sqrt(1 - 1 / rr) / rr));
                LC.fovDeg = 2 * Math.Atan(Math.Tan(angR) * 540 / 330) * 180 / Math.PI; LC.starSpin = 0.25 * t; LC.posPhi = 0.05 * t;
                double ang = Math.PI / 2 + 0.55 * Math.Max(0.05, LensPsiMax(rr) - Math.PI / 2);
                V3d e1, fw, rt, up; CamBasis(LC, out e1, out fw, out rt, out up); V3d far = (e1 * Math.Cos(ang) + up * Math.Sin(ang)).N();
                LC.track = true; LC.tx = far.x; LC.ty = far.y; LC.tz = far.z;
                LensDraw(g, LC);
                double ma = end ? 1 : Lin(lt, 0.35, 0.7);
                if (LC.trackD < 0.02 && ma > 0)
                {
                    var nc = NoCam(g); double pr = 30 + 6 * Math.Sin(t * 5);
                    Ring(g, LC.trackSX, LC.trackSY, pr, yel, 6, ma); Ring(g, LC.trackSX, LC.trackSY, pr + 18, yel, 2, ma * 0.6);
                    Line(g, LC.trackSX + pr * 0.8, LC.trackSY - pr * 0.6, LC.trackSX + 80, LC.trackSY - 60, yel, 4, ma);
                    Txt(g, "THE FAR SIDE", 52, LC.trackSX + 90, LC.trackSY - 75, yel, ma, -1, Head, FontStyle.Bold, 6, Ink, 4);
                    g.Restore(nc);
                }
                if (!end)
                {
                    if (lt < 0.25) WhiteFlash(g, 0.9 * (1 - lt / 0.25), Color.FromArgb(225, 240, 255));
                    TopHook(g, "YOU CAN SEE", "ITS BACK", 0, lt, 1, yel);
                }
                else
                {
                    TopHook(g, "FALL INTO ONE", "WITH ME", 0.1, lt, 1, yel);
                    CtaButton(g, Lin(lt, 0.4, 0.7) * (0.85 + 0.15 * Math.Sin(t * 6)));
                    WhiteFlash(g, 0.9 * Lin(lt, c.Dur - 0.35, c.Dur), Color.FromArgb(225, 240, 255));
                }
                break;
            }
            case "s3_bk_size":
            {
                double tb = c.Cue("boom", c.Dur * 0.8);
                VSpace(g, t, 0, lt * 20, "teal", 0.3, 0.8);
                double yaw = 0.3 + lt * 0.05, pitch = 0.6, dist = 70 - lt * 2;
                City(g, t, W / 2.0, H * 0.62, yaw, pitch, dist, 900, 1, Lin(lt, 0.6, 1.1));
                PointF q; double zc; P3(0, Mix(30, 15, EOut(Lin(lt, 0, 1.5))), 0, yaw, pitch, dist, 900, W / 2.0, H * 0.62, out q, out zc);
                double rr = 10 * 900 / zc;
                Sprite(g, GlowBmp(), q.X, q.Y + rr * 3, rr * 12, rr * 5, 0, NBlue, 0.35);
                NStar(g, q.X, q.Y, rr, t, 0.15, 0.7, 0.5, 1, 45, 14);
                TopHook(g, "A NEUTRON STAR", "SIZE OF A CITY", 0.1, lt, 1 - Lin(lt, tb - 0.15, tb), Color.White);
                TopHook(g, "BUT HEAVIER", "THAN THE SUN", tb, lt, Lin(lt, tb, tb + 0.1), yel);
                break;
            }
            case "s3_bk_bend":
            {
                double tw = c.Cue("whoosh", c.Dur * 0.85);
                VSpace(g, t, 0, lt * 10, "deep", 0.25, 0.7);
                RayDiagram(g, W / 2.0, H * 0.40, 205, H * 0.665, lt, Lin(lt, 0.1, 0.6), Lin(lt, c.Dur * 0.35, c.Dur * 0.35 + 0.5));
                TopHook(g, "GRAVITY", "BENDS LIGHT", 0.1, lt, 1 - Lin(lt, tw - 0.15, tw), Color.White);
                TopHook(g, "LIGHT FROM THE BACK", "REACHES YOU", tw, lt, Lin(lt, tw, tw + 0.1), yel);
                break;
            }
            case "s3_bk_quarter":
            {
                double ts = c.Cue("slam", c.L(0) + 2.5), th = c.Cue("hit", c.Dur - 1);
                double rr = 60;
                var LC = NewLens(rr, t); double angR = Math.Asin(Math.Min(1, 3.58 * Math.Sqrt(1 - 1 / rr) / rr));
                LC.fovDeg = 2 * Math.Atan(Math.Tan(angR) * 540 / Mix(200, 235, Sm(lt / c.Dur))) * 180 / Math.PI; LC.starSpin = 0.25 * t; LC.posPhi = 0.05 * t;
                LensDraw(g, LC);
                double frac = (1 - Math.Cos(LensPsiMax(rr))) / 2;
                double kc = EOut(Lin(lt, ts, ts + 0.9));
                TopHook(g, "NOT JUST", "THE FRONT", 0.1, lt, 1 - Lin(lt, ts - 0.15, ts), Color.White);
                TopHook(g, "YOU SEE", ((int)Math.Round(100 * frac * kc)).ToString() + "% OF IT", ts, lt, Lin(lt, ts, ts + 0.1), yel);
                Pop(g, "A NORMAL BALL: 50%", 64, W / 2.0, H * 0.69, Color.White, lt, th - 0.5);
                break;
            }
            // ---------------- Short #3: marshmallow (s3_mm_*) ----------------
            case "s3_mallow": g.Restore(st0); camBase = null; ShortMallow(g, c); return true;
            case "s3_mm_hook":
            case "s3_mm_end":
            {
                bool end = s == "s3_mm_end";
                var LC = NewLens(25, t); LC.fovDeg = 70; LC.starSpin = 0.25 * t; LC.posPhi = 0.04 * t; LensDraw(g, LC);
                double bob = 18 * Math.Sin(t * 1.3);
                Glow(g, W / 2.0, H * 0.33 + bob, 260, Color.FromArgb(255, 240, 220), 0.25);
                Marshmallow(g, W / 2.0, H * 0.33 + bob, 230, 12 * Math.Sin(t * 0.9), 1);
                if (!end)
                {
                    if (lt < 0.25) WhiteFlash(g, 0.9 * (1 - lt / 0.25), Color.FromArgb(225, 240, 255));
                    TopHook(g, "MARSHMALLOW", "VS NEUTRON STAR", 0, lt, 1, yel);
                }
                else
                {
                    TopHook(g, "NOW IMAGINE", "IT'S YOU", 0.1, lt, 1, yel);
                    CtaButton(g, Lin(lt, 0.4, 0.7) * (0.85 + 0.15 * Math.Sin(t * 6)));
                    WhiteFlash(g, 0.9 * Lin(lt, c.Dur - 0.35, c.Dur), Color.FromArgb(225, 240, 255));
                }
                break;
            }
            case "s3_mm_fall":
            case "s3_mm_speed":
            {
                bool sp = s == "s3_mm_speed";
                double k = Lin(lt, 0, c.Dur);
                double rr = sp ? Math.Exp(Mix(Math.Log(9), Math.Log(2.93), Math.Pow(k, 1.6))) : Math.Exp(Mix(Math.Log(70), Math.Log(9), k));
                var LC = NewLens(rr, t); LC.fovDeg = sp ? Mix(75, 100, k * k) : 75; LC.starSpin = 0.25 * t; LC.posPhi = 0.04 * t; LensDraw(g, LC);
                double v = Math.Sqrt(1 / rr);
                StarTunnel(g, t, 200 + 2600 * v * v, 0.6, W / 2.0, H * 0.5, 1 + 3 * v);
                double tumble = 25 * Math.Sin(t * 1.7);
                Marshmallow(g, W / 2.0 + 10 * Math.Sin(t * 2.3), H * 0.42, 90, tumble, 1);
                var inv = System.Globalization.CultureInfo.InvariantCulture;
                var nc = NoCam(g);
                Txt(g, "MARSHMALLOW SPEED", 34, W / 2.0, H * 0.615, Color.FromArgb(200, 215, 235), 0.95, 0, Head, FontStyle.Bold, 4, Ink, 6);
                Txt(g, (v * 100).ToString("0.0", inv) + "% OF LIGHT", 78, W / 2.0, H * 0.66, v > 0.3 ? Color.FromArgb(255, 110, 90) : Color.FromArgb(140, 230, 255), 1, 0, Head, FontStyle.Bold, 7, Ink, 2);
                g.Restore(nc);
                if (!sp)
                {
                    double tw = c.Cue("whoosh", c.Dur * 0.85);
                    TopHook(g, "200 BILLION x", "EARTH'S GRAVITY", 0.2, lt, 1, Color.White);
                }
                else
                {
                    double ts = c.Cue("slam", c.Dur * 0.8);
                    TopHook(g, "IT HITS AT", "50%+ LIGHT SPEED", 0.1, lt, 1, Color.FromArgb(255, 110, 90));
                    WhiteFlash(g, Lin(lt, c.Dur - 0.3, c.Dur), Color.FromArgb(235, 225, 255));
                }
                break;
            }
            case "s3_mm_boom":
            {
                double tb = c.Cue("boom", c.Dur * 0.85);
                var LC = NewLens(2.903, t); LC.stand = true; LC.fovDeg = 85; LC.pitch = 0.25; LC.yaw = 0.8 + 0.03 * lt; LC.skySpin = 0.05 * t;
                LensDraw(g, LC);
                var nc = NoCam(g);
                double gx = W / 2.0, gy = H * 0.6, e = lt;
                Glow(g, gx, gy, 250 + 450 * EOut(C01(e / 1.2)), Color.FromArgb(200, 170, 255), 0.9 * C01(1 - e / 2.2));
                for (int q = 0; q < 3; q++) { double r2 = 80 + 1400 * EOut(C01((e - q * 0.12) / 1.8)); using (var pen = new Pen(A(Color.White, C01(1 - e / 1.8) * (1 - q * 0.25)), 8 - q * 2)) g.DrawEllipse(pen, F(gx - r2), F(gy - r2 * 0.18), F(r2 * 2), F(r2 * 0.36)); }
                // energy bars: one marshmallow (~35 kt) vs Hiroshima (~15 kt)
                double ba = Lin(lt, 0.8, 1.2), bb = Lin(lt, tb - 0.3, tb);
                if (ba > 0)
                {
                    double x0 = 120, wMax = 840, y1 = H * 0.33, y2 = H * 0.40;
                    using (var p = RoundRect(70, y1 - 95, W - 140, 290, 30)) using (var br = new SolidBrush(Color.FromArgb(B(170 * ba), 6, 10, 22))) g.FillPath(br, p);
                    double w1 = wMax * EOut(Lin(lt, 0.9, 1.8));
                    using (var p = RoundRect(x0, y1 - 22, Math.Max(1, w1), 44, 22)) using (var br = new SolidBrush(A(Color.FromArgb(250, 240, 225), ba))) g.FillPath(br, p);
                    Txt(g, "1 MARSHMALLOW  ~35 KILOTONS", 36, x0, y1 - 52, Color.White, ba, -1, Head, FontStyle.Bold, 4, Ink, 6);
                    if (bb > 0)
                    {
                        double w2 = wMax * 15 / 35.0 * EOut(Lin(lt, tb - 0.3, tb + 0.5));
                        using (var p = RoundRect(x0, y2 - 22, Math.Max(1, w2), 44, 22)) using (var br = new SolidBrush(A(Color.FromArgb(255, 110, 90), bb))) g.FillPath(br, p);
                        Txt(g, "HIROSHIMA BOMB  ~15 KILOTONS", 36, x0, y2 + 52, Color.FromArgb(255, 170, 150), bb, -1, Head, FontStyle.Bold, 4, Ink, 6);
                    }
                }
                g.Restore(nc);
                WhiteFlash(g, 0.95 * Math.Exp(-lt * 4), Color.FromArgb(235, 225, 255));
                TopHook(g, "MORE THAN", "2x HIROSHIMA", tb, lt, Lin(lt, tb, tb + 0.1), yel);
                break;
            }
            case "s3_mm_ground":
            {
                double th = c.Cue("hit", c.Dur * 0.85);
                var LC = NewLens(2.903, t); LC.stand = true; LC.fovDeg = 90; LC.pitch = Mix(0.25, 0.45, Sm(lt / c.Dur)); LC.yaw = 0.85 + 0.03 * lt; LC.skySpin = 0.05 * t;
                LensDraw(g, LC);
                var nc = NoCam(g);
                Glow(g, W / 2.0, H * 0.55, 60, Color.FromArgb(200, 170, 255), 0.5 * Math.Exp(-lt * 0.8));
                g.Restore(nc);
                TopHook(g, "AND THE", "GROUND?", 0.1, lt, 1 - Lin(lt, th - 0.15, th), Color.White);
                TopHook(g, "10 BILLION x", "STRONGER THAN STEEL", th, lt, Lin(lt, th, th + 0.1), yel);
                break;
            }
            default: ok = false; break;
        }
        g.Restore(st0);
        camBase = null;
        return ok;
    }

    // red "full video" button used at the end of the extra Shorts
    static void CtaButton(Graphics g, double b)
    {
        if (b <= 0.01) return;
        var nc = NoCam(g);
        using (var path = RoundRect(W / 2.0 - 420, H * 0.655 - 60, 840, 120, 60)) using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), b))) g.FillPath(br, path);
        Txt(g, "THE WHOLE FALL: ON THE CHANNEL", 46, W / 2.0, H * 0.655, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 1);
        g.Restore(nc);
    }

    // a soft, slightly toasted marshmallow (upright cylinder), centre (x,y), width s, tilted rot degrees
    static void Marshmallow(Graphics g, double x, double y, double s, double rot, double a)
    {
        var nc = g.Save();
        g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot));
        double w = s, h = s * 0.85, eh = s * 0.32;
        var body = new RectangleF(F(-w / 2), F(-h / 2), F(w), F(h));
        using (var p = new GraphicsPath())
        {
            p.AddArc(F(-w / 2), F(h / 2 - eh / 2), F(w), F(eh), 0, 180);
            p.AddLine(F(-w / 2), F(h / 2), F(-w / 2), F(-h / 2));
            p.AddLine(F(w / 2), F(-h / 2), F(w / 2), F(h / 2));
            p.CloseFigure();
            p.AddRectangle(body);
            using (var lg = new LinearGradientBrush(new RectangleF(F(-w * 0.57), 0, F(w * 1.14), 10), Color.White, Color.White, 0f) { WrapMode = WrapMode.TileFlipX })
            {
                var cb = new ColorBlend { Positions = new[] { 0f, 0.3f, 0.65f, 1f },
                    Colors = new[] { Color.FromArgb(B(255 * a), 205, 195, 190), Color.FromArgb(B(255 * a), 255, 252, 246), Color.FromArgb(B(255 * a), 245, 240, 232), Color.FromArgb(B(255 * a), 175, 165, 165) } };
                lg.InterpolationColors = cb;
                using (var bp = new GraphicsPath()) { double bw = w * 0.07; bp.AddBezier(F(-w / 2), F(-h / 2), F(-w / 2 - bw), F(-h / 6), F(-w / 2 - bw), F(h / 6), F(-w / 2), F(h / 2)); bp.AddArc(F(-w / 2), F(h / 2 - eh / 2), F(w), F(eh), 180, -180); bp.AddBezier(F(w / 2), F(h / 2), F(w / 2 + bw), F(h / 6), F(w / 2 + bw), F(-h / 6), F(w / 2), F(-h / 2)); bp.CloseFigure(); g.FillPath(lg, bp); }
            }
        }
        // top face, lightly toasted edge
        using (var tp = new GraphicsPath()) { tp.AddEllipse(F(-w / 2), F(-h / 2 - eh / 2), F(w), F(eh));
            using (var pg = new PathGradientBrush(tp) { CenterColor = Color.FromArgb(B(255 * a), 255, 253, 250), SurroundColors = new[] { Color.FromArgb(B(255 * a), 236, 222, 200) } }) g.FillPath(pg, tp); }
        using (var pen = new Pen(Color.FromArgb(B(70 * a), 120, 100, 90), Math.Max(1f, F(s * 0.012)))) g.DrawEllipse(pen, F(-w / 2), F(-h / 2 - eh / 2), F(w), F(eh));
        // sugar dust
        var r = new Random(3);
        for (int i = 0; i < 40; i++) Disc(g, (r.NextDouble() - 0.5) * w * 0.9, -h / 2 + r.NextDouble() * h, s * 0.006 + r.NextDouble() * s * 0.006, Color.White, a * 0.8);
        g.Restore(nc);
    }

    // side view of the star with real photon paths (Schwarzschild, R = 2.9 Rs) from its surface to a distant observer below.
    // a = diagram alpha, ab = alpha of the rays from the far side (they appear second)
    static void RayDiagram(Graphics g, double cx, double cy, double Rpx, double eyeY, double lt, double a, double ab)
    {
        if (a <= 0.01) return;
        var nc = NoCam(g);
        double s = Rpx / NS_R;
        Color front = Color.FromArgb(150, 205, 255), back = Color.FromArgb(255, 205, 70);
        Glow(g, cx, cy, Rpx * 2.2, NBlue, 0.3 * a);
        int N = 7;
        for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < N; i++)
            {
                double b = i == N - 1 ? 3.578 : 3.55 * (i + 0.6) / N;
                var pts = new System.Collections.Generic.List<PointF>();
                double u = 0, du = 1 / b, ph = 0, hph = 0.004; bool hit = false;
                for (int it = 0; it < 20000; it++)
                {
                    if (u > 1e-3) { double r = 1 / u, px = cx + side * s * r * Math.Sin(ph), py = cy + s * r * Math.Cos(ph); if (py < eyeY - 170) pts.Add(new PointF(F(px), F(py))); }
                    if (u >= 1 / NS_R) { hit = true; break; }
                    if (it > 10 && u <= 0) break;
                    // RK4 on u'' = -u + 1.5 u^2
                    Func<double, double> acc = q => -q + 1.5 * q * q;
                    double k1u = du, k1v = acc(u);
                    double k2u = du + 0.5 * hph * k1v, k2v = acc(u + 0.5 * hph * k1u);
                    double k3u = du + 0.5 * hph * k2v, k3v = acc(u + 0.5 * hph * k2u);
                    double k4u = du + hph * k3v, k4v = acc(u + hph * k3u);
                    u += hph / 6 * (k1u + 2 * k2u + 2 * k3u + k4u); du += hph / 6 * (k1v + 2 * k2v + 2 * k3v + k4v); ph += hph;
                }
                if (!hit || pts.Count < 2) continue;
                bool isBack = ph > Math.PI / 2;
                double ra = a * (isBack ? ab : 1);
                if (ra <= 0.01) continue;
                // straight run down to the eye
                var pf = pts[0]; pts.Insert(0, new PointF(F(cx + side * 6), F(eyeY - 30)));
                pts.Reverse();   // now from the surface to the eye
                using (var pen = new Pen(A(isBack ? back : front, ra * (isBack ? 1 : 0.55)), isBack ? 5f : 3f) { LineJoin = LineJoin.Round }) g.DrawLines(pen, pts.ToArray());
                // photon running along the ray
                double kk = ((lt * 0.45 + i * 0.137 + (side > 0 ? 0.5 : 0)) % 1.0);
                var q2 = pts[Math.Min(pts.Count - 1, (int)(kk * (pts.Count - 1)))];
                Glow(g, q2.X, q2.Y, isBack ? 26 : 18, isBack ? back : Color.White, ra * 0.9);
                if (isBack) Disc(g, pts[0].X, pts[0].Y, 9, back, ra);
            }
        // the star itself
        using (var sp = new GraphicsPath()) { sp.AddEllipse(F(cx - Rpx), F(cy - Rpx), F(2 * Rpx), F(2 * Rpx));
            using (var pg = new PathGradientBrush(sp) { CenterPoint = new PointF(F(cx), F(cy + Rpx * 0.3)), CenterColor = Color.FromArgb(B(255 * a), 240, 248, 255), SurroundColors = new[] { Color.FromArgb(B(255 * a), 110, 160, 235) } }) g.FillPath(pg, sp); }
        Txt(g, "FAR SIDE", 48, cx, cy - Rpx - 70, back, ab, 0, Head, FontStyle.Bold, 5, Ink, 4);
        // the eye
        double ea = a;
        using (var ep = new GraphicsPath()) { ep.AddBezier(F(cx - 70), F(eyeY), F(cx - 30), F(eyeY - 45), F(cx + 30), F(eyeY - 45), F(cx + 70), F(eyeY)); ep.AddBezier(F(cx + 70), F(eyeY), F(cx + 30), F(eyeY + 45), F(cx - 30), F(eyeY + 45), F(cx - 70), F(eyeY));
            using (var br = new SolidBrush(Color.FromArgb(B(255 * ea), 245, 248, 255))) g.FillPath(br, ep); }
        Disc(g, cx, eyeY, 24, Color.FromArgb(70, 140, 220), ea); Disc(g, cx, eyeY, 11, Color.FromArgb(10, 15, 25), ea);
        Txt(g, "YOU", 44, cx + 100, eyeY, Color.White, ea, -1, Head, FontStyle.Bold, 5, Ink, 4);
        g.Restore(nc);
    }
}
