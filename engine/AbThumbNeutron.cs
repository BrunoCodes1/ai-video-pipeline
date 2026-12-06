using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 03 thumbnails (1280x720). One huge bright subject, one mind-bending claim, 2-3 words.
public static partial class Ab
{
    // banding-free glow: a radial gradient instead of an up-scaled sprite
    static void SmoothGlow(Graphics g, double x, double y, double r, Color c, double a)
    {
        using (var ep = new GraphicsPath()) { ep.AddEllipse(F(x - r), F(y - r), F(2 * r), F(2 * r));
            using (var pg = new PathGradientBrush(ep) { CenterPoint = new PointF(F(x), F(y)), CenterColor = Color.FromArgb(B(255 * a), c.R, c.G, c.B), SurroundColors = new[] { Color.FromArgb(0, c.R, c.G, c.B) } })
            { pg.Blend = new Blend { Positions = new[] { 0f, 0.25f, 0.5f, 0.75f, 1f }, Factors = new[] { 0f, 0.06f, 0.22f, 0.55f, 1f } }; g.FillPath(pg, ep); } }
    }
    // astronaut silhouette (feet at x,y; h = height), facing the viewer
    static void Astronaut(Graphics g, double x, double y, double h, Color body, Color rim)
    {
        double u = h / 100.0;
        Color suit = Color.FromArgb(236, 238, 242), shade = Color.FromArgb(150, 158, 172);
        Action<GraphicsPath> fill = p => { using (var lb = new LinearGradientBrush(p.GetBounds(), suit, shade, 0f)) g.FillPath(lb, p); using (var pen = new Pen(Color.FromArgb(120, 20, 24, 34), F(1.4 * u))) g.DrawPath(pen, p); };
        using (var p = RoundRect(x - 17 * u, y - 74 * u, 34 * u, 28 * u, 5 * u)) fill(p);           // life-support pack
        using (var p = RoundRect(x - 9.5 * u, y - 44 * u, 8.5 * u, 44 * u, 3.5 * u)) fill(p);       // legs
        using (var p = RoundRect(x + 1 * u, y - 44 * u, 8.5 * u, 44 * u, 3.5 * u)) fill(p);
        using (var p = RoundRect(x - 13 * u, y - 72 * u, 26 * u, 32 * u, 7 * u)) fill(p);           // torso
        using (var p = RoundRect(x - 19 * u, y - 70 * u, 7 * u, 30 * u, 3.5 * u)) fill(p);          // arms
        using (var p = RoundRect(x + 12 * u, y - 70 * u, 7 * u, 30 * u, 3.5 * u)) fill(p);
        using (var p = new GraphicsPath()) { p.AddEllipse(F(x - 10.5 * u), F(y - 93 * u), F(21 * u), F(22 * u)); fill(p); }   // helmet
        using (var vp = new GraphicsPath()) { vp.AddEllipse(F(x - 7.5 * u), F(y - 89 * u), F(15 * u), F(12 * u));             // gold visor
            using (var vb = new LinearGradientBrush(vp.GetBounds(), Color.FromArgb(255, 230, 185, 90), Color.FromArgb(255, 70, 45, 20), 70f)) g.FillPath(vb, vp); }
        Disc(g, x - 3 * u, y - 86 * u, 1.6 * u, Color.White, 0.9);
        Line(g, x - 6 * u, y - 60 * u, x + 6 * u, y - 60 * u, Color.FromArgb(200, 60, 90), 2.5 * u, 0.9);   // chest stripe
    }
    // a panicking astronaut, falling backwards with arms and legs flailing (feet at x,y before rotation; h = height)
    static void AstronautPanic(Graphics g, double x, double y, double h, double rotDeg)
    {
        double u = h / 100.0;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rotDeg));
        Color suit = Color.FromArgb(244, 246, 250), edge = Color.FromArgb(30, 34, 46), boot = Color.FromArgb(70, 76, 92);
        Action<double, double, double, double, double, double, double> limb = (x0, y0, x1, y1, x2, y2, w) =>
        {
            using (var o = new Pen(edge, F(w * u + 3.2 * u)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawLines(o, new[] { new PointF(F(x0 * u), F(y0 * u)), new PointF(F(x1 * u), F(y1 * u)), new PointF(F(x2 * u), F(y2 * u)) });
            using (var i = new Pen(suit, F(w * u)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawLines(i, new[] { new PointF(F(x0 * u), F(y0 * u)), new PointF(F(x1 * u), F(y1 * u)), new PointF(F(x2 * u), F(y2 * u)) });
        };
        Action<double, double, double, Color> blob = (cx, cy, r, c) => { using (var b = new SolidBrush(c)) g.FillEllipse(b, F((cx - r) * u), F((cy - r) * u), F(2 * r * u), F(2 * r * u)); using (var o = new Pen(edge, F(1.6 * u))) g.DrawEllipse(o, F((cx - r) * u), F((cy - r) * u), F(2 * r * u), F(2 * r * u)); };
        // snapped safety tether trailing behind
        using (var tp = new Pen(Color.FromArgb(230, 255, 200, 60), F(2.2 * u)) { DashStyle = DashStyle.Solid })
            g.DrawBezier(tp, F(10 * u), F(-50 * u), F(40 * u), F(-30 * u), F(55 * u), F(-80 * u), F(80 * u), F(-70 * u));
        for (int k = 0; k < 3; k++) Line(g, 80 * u, -70 * u, (84 + k * 3) * u, (-75 + k * 5) * u, Color.FromArgb(255, 200, 60), 1.6 * u, 1);
        // legs kicking, then boots
        limb(-6, -30, -18, -14, -10, 0, 10);
        limb(6, -30, 20, -22, 30, -6, 10);
        blob(-10, 0, 6.5, boot); blob(30, -6, 6.5, boot);
        // backpack + torso
        using (var p = RoundRect(-17 * u, -66 * u, 34 * u, 30 * u, 5 * u)) { using (var b = new SolidBrush(Color.FromArgb(210, 214, 224))) g.FillPath(b, p); using (var o = new Pen(edge, F(1.6 * u))) g.DrawPath(o, p); }
        using (var p = RoundRect(-14 * u, -62 * u, 28 * u, 36 * u, 9 * u)) { using (var lb = new LinearGradientBrush(p.GetBounds(), suit, Color.FromArgb(190, 196, 210), 0f)) g.FillPath(lb, p); using (var o = new Pen(edge, F(1.6 * u))) g.DrawPath(o, p); }
        // chest panel with little lights
        using (var p = RoundRect(-8 * u, -52 * u, 16 * u, 10 * u, 2 * u)) { using (var b = new SolidBrush(Color.FromArgb(60, 70, 92))) g.FillPath(b, p); }
        Disc(g, -4 * u, -47 * u, 1.8 * u, Color.FromArgb(255, 70, 60), 1); Disc(g, 0, -47 * u, 1.8 * u, Color.FromArgb(255, 210, 60), 1); Disc(g, 4 * u, -47 * u, 1.8 * u, Color.FromArgb(80, 230, 120), 1);
        // arms flung up in panic, gloved hands
        limb(-12, -56, -30, -66, -34, -90, 8.5);
        limb(12, -56, 32, -52, 44, -66, 8.5);
        blob(-34, -92, 5.5, suit); blob(44, -68, 5.5, suit);
        // big helmet
        blob(0, -81, 22.5, suit);
        using (var vp = new GraphicsPath()) { vp.AddEllipse(F(-16.5 * u), F(-95 * u), F(33 * u), F(29 * u));
            using (var vb = new LinearGradientBrush(vp.GetBounds(), Color.FromArgb(255, 40, 70, 120), Color.FromArgb(255, 12, 18, 36), 90f)) g.FillPath(vb, vp);
            using (var o = new Pen(edge, F(1.6 * u))) g.DrawPath(o, vp); }
        // the face: wide eyes, raised brows, open mouth
        foreach (var ex in new[] { -6.0, 6.0 })
        {
            using (var b = new SolidBrush(Color.White)) g.FillEllipse(b, F((ex - 5) * u), F(-88 * u), F(10 * u), F(11.5 * u));
            Disc(g, (ex + 0.8) * u, -81 * u, 2.3 * u, Color.FromArgb(20, 24, 34), 1);
            Disc(g, (ex + 1.6) * u, -82.2 * u, 0.8 * u, Color.White, 1);
            using (var bp = new Pen(Color.FromArgb(235, 240, 250), F(1.3 * u)) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(bp, F((ex - 4) * u), F(-93.5 * u), F(8 * u), F(5 * u), ex < 0 ? 200 : 210, 130);
        }
        using (var b = new SolidBrush(Color.FromArgb(120, 20, 30))) g.FillEllipse(b, F(-4.2 * u), F(-76 * u), F(8.4 * u), F(8.4 * u));
        using (var b = new SolidBrush(Color.FromArgb(230, 110, 120))) g.FillEllipse(b, F(-2.6 * u), F(-71.2 * u), F(5.2 * u), F(3 * u));
        // visor glint
        using (var gp = new Pen(Color.FromArgb(170, 255, 255, 255), F(1.8 * u)) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(gp, F(-12 * u), F(-90 * u), F(24 * u), F(21 * u), 200, 50);
        // sweat drops
        foreach (var d in new[] { new[] { 24.0, -94.0 }, new[] { 28.0, -86.0 } })
            using (var dp = new GraphicsPath()) { double dx = d[0] * u, dy = d[1] * u; dp.AddBezier(F(dx), F(dy - 4 * u), F(dx + 3 * u), F(dy), F(dx + 2 * u), F(dy + 3 * u), F(dx), F(dy + 3 * u)); dp.AddBezier(F(dx), F(dy + 3 * u), F(dx - 2 * u), F(dy + 3 * u), F(dx - 3 * u), F(dy), F(dx), F(dy - 4 * u));
                using (var b = new SolidBrush(Color.FromArgb(150, 215, 255))) g.FillPath(b, dp); }
        g.Restore(st);
    }
    // a tumbling wrench
    static void Wrench(Graphics g, double x, double y, double len, double rotDeg)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rotDeg));
        Color c = Color.FromArgb(205, 212, 224), e = Color.FromArgb(30, 34, 46);
        using (var p = new GraphicsPath(FillMode.Winding))
        {
            p.AddRectangle(new RectangleF(F(-len * 0.42), F(-len * 0.055), F(len * 0.8), F(len * 0.11)));          // handle
            p.AddEllipse(F(len * 0.3), F(-len * 0.16), F(len * 0.32), F(len * 0.32));                                 // jaw head
            p.AddEllipse(F(-len * 0.56), F(-len * 0.12), F(len * 0.24), F(len * 0.24));                               // ring end
            using (var rg = new Region(p))
            {
                rg.Exclude(new RectangleF(F(len * 0.5), F(-len * 0.055), F(len * 0.2), F(len * 0.11)));               // open jaws
                using (var hole = new GraphicsPath()) { hole.AddEllipse(F(-len * 0.5), F(-len * 0.06), F(len * 0.12), F(len * 0.12)); rg.Exclude(hole); }
                using (var b = new SolidBrush(c)) g.FillRegion(b, rg);
                using (var o = new Pen(e, F(len * 0.025))) { var rects = rg.GetRegionScans(new Matrix()); }
            }
            using (var o = new Pen(Color.FromArgb(160, 30, 34, 46), F(len * 0.02))) g.DrawPath(o, p);
        }
        g.Restore(st);
    }
    public static void ThumbNeutron(string path, int v)
    {
        Graphics g; using (var bmp = Canvas(out g))
        {
            Color yel = Color.FromArgb(255, 215, 40);
            if (v == 10)  // the clean plunge: plain astronaut falling head-first, NO WAY BACK only
            {
                var LC = NewLens(3.25, 0); LC.fovDeg = 104; LC.pitch = 0.92; LC.yaw = 0.15; LC.roll = 0.08; LC.skyGain = 3.6; LC.starGain = 0.95; LC.hot = 0; LC.res = 2; LC.skyLon0 = 1.6;
                LensRender(g, LC);
                SmoothGlow(g, W * 0.5, H * 1.05, 1100, Color.FromArgb(190, 225, 255), 0.55);
                StarTunnel(g, 0, 3000, 0.85, W * 0.52, H * 0.98, 3);
                SmoothGlow(g, W * 0.635, H * 0.55, 290, Color.FromArgb(10, 18, 40), 0.75);
                for (int k = 5; k >= 0; k--)
                {
                    var st = g.Save(); g.TranslateTransform(F(W * 0.62), F(H * 0.38 - k * 34)); g.RotateTransform(168);
                    if (k > 0) { using (var ia = new SolidBrush(Color.FromArgb(B(40 - k * 6), 200, 225, 255))) g.FillEllipse(ia, -50, -300, 100, 300); }
                    else Astronaut(g, 0, 0, 330, Color.White, Color.White);
                    g.Restore(st);
                }
                SmoothGlow(g, W * 0.62, H * 0.3, 260, Color.FromArgb(255, 150, 90), 0.25);
                Vignette(g, 0.55);
                ThumbText(g, "NO WAY BACK", 190, 640, 210, Color.FromArgb(255, 215, 40), -3, 1100);
            }
            else if (v == 9)   // TOO CLOSE: tiny stretched astronaut, a huge hot pulsar in the corner
            {
                // 1. dark, blue-tinted starfield + 2. the real lensed star, big in the lower right
                var LC = NewLens(11, 0); LC.fovDeg = 64; LC.yaw = 0.27; LC.pitch = 0.2; LC.skyGain = 1.7; LC.starGain = 1.25; LC.hot = 1; LC.res = 2; LC.skyLon0 = 0.6; LC.starSpin = 0.3;
                LensRender(g, LC);
                using (var br = new SolidBrush(Color.FromArgb(22, 20, 60, 170))) g.FillRectangle(br, 0, 0, W, H);   // slight blue tint
                double sx, sy, rad; LensStarScreen(LC, out sx, out sy, out rad);
                SmoothGlow(g, sx, sy, rad * 1.5, Color.FromArgb(110, 170, 255), 0.38);
                SmoothGlow(g, sx, sy, rad * 1.12, Color.FromArgb(225, 240, 255), 0.6);
                // magnetic dipole field loops (r = L sin^2 theta), tilted with the beam axis
                double tilt = -0.32;
                foreach (var L in new[] { 1.35, 1.7, 2.15, 2.7 })
                    for (int side = -1; side <= 1; side += 2)
                    {
                        var pts = new System.Collections.Generic.List<PointF>();
                        double th0 = Math.Asin(Math.Sqrt(1 / L));
                        for (double th = th0; th <= Math.PI - th0 + 1e-6; th += 0.03)
                        {
                            double rr = L * rad * Math.Sin(th) * Math.Sin(th), px = side * rr * Math.Sin(th), py = -rr * Math.Cos(th);
                            pts.Add(new PointF(F(sx + px * Math.Cos(tilt) - py * Math.Sin(tilt)), F(sy + px * Math.Sin(tilt) + py * Math.Cos(tilt))));
                        }
                        using (var gp = new Pen(Color.FromArgb(55, 140, 200, 255), 12f)) g.DrawLines(gp, pts.ToArray());
                        using (var lp = new Pen(Color.FromArgb(190, 190, 235, 255), 3f)) g.DrawLines(lp, pts.ToArray());
                    }
                // pulsar beams from both magnetic poles
                for (int sgn = -1; sgn <= 1; sgn += 2)
                {
                    double an = -Math.PI / 2 + tilt + (sgn > 0 ? 0 : Math.PI), ox = sx + Math.Cos(an) * rad * 0.97, oy = sy + Math.Sin(an) * rad * 0.97;
                    for (int k = 11; k >= 0; k--)
                    {
                        double wd = 0.012 + k * 0.012, len = 2600;
                        var pts = new[] { new PointF(F(ox - 8), F(oy)), new PointF(F(ox + Math.Cos(an - wd) * len), F(oy + Math.Sin(an - wd) * len)), new PointF(F(ox + Math.Cos(an + wd) * len), F(oy + Math.Sin(an + wd) * len)), new PointF(F(ox + 8), F(oy)) };
                        using (var bp = new GraphicsPath()) { bp.AddPolygon(pts); using (var pg = new PathGradientBrush(bp) { CenterPoint = new PointF(F(ox), F(oy)), CenterColor = Color.FromArgb(k == 0 ? 250 : 36, 225, 238, 255), SurroundColors = new[] { Color.FromArgb(0, 150, 190, 255) } }) g.FillPath(pg, bp); }
                    }
                    if (sgn > 0) { SmoothGlow(g, ox, oy, 190, Color.White, 0.85); StarPoint(g, ox, oy, 40, Color.White, 1); }   // lens flare
                }
                // 3. speed lines converging on the star, only over the dark sky
                var rs = new Random(21);
                for (int i = 0; i < 80; i++)
                {
                    double a = Mix(2.45, 4.1, rs.NextDouble()), r0 = rad * (2.0 + rs.NextDouble() * 0.8), r1 = r0 + 250 + rs.NextDouble() * 1300;
                    bool warm = rs.NextDouble() < 0.2;
                    Line(g, sx + Math.Cos(a) * r0, sy + Math.Sin(a) * r0, sx + Math.Cos(a) * r1, sy + Math.Sin(a) * r1, warm ? Color.FromArgb(255, 170, 80) : Color.FromArgb(225, 235, 255), 2 + rs.NextDouble() * 2.5, 0.3 + 0.4 * rs.NextDouble());
                }
                // 4. the astronaut: small, stretched toward the star, rim-lit on the star side
                double ax = W * 0.47, ay = H * 0.74;
                var st = g.Save(); g.TranslateTransform(F(ax), F(ay)); g.RotateTransform(-40); g.ScaleTransform(0.85f, 1.32f);
                AstronautPanic(g, 0, 0, 240, 0);
                g.Restore(st);
                Wrench(g, W * 0.27, H * 0.7, 100, 25);
                // 5. text in the dark area
                ThumbText(g, "TOO CLOSE", 210, 560, 180, Color.FromArgb(255, 210, 63), -2, 1050);
                ThumbText(g, "1 TEASPOON = 1 BILLION TONNES", 62, 560, 335, Color.White, -2, 1000);
            }            else if (v == 8)   // the final plunge: falling head-first at half the speed of light
            {
                var LC = NewLens(3.25, 0); LC.fovDeg = 104; LC.pitch = 0.92; LC.yaw = 0.15; LC.roll = 0.08; LC.skyGain = 3.6; LC.starGain = 0.95; LC.hot = 0; LC.res = 2; LC.skyLon0 = 1.6;
                LensRender(g, LC);
                SmoothGlow(g, W * 0.5, H * 1.05, 1100, Color.FromArgb(190, 225, 255), 0.55);
                StarTunnel(g, 0, 3000, 0.85, W * 0.52, H * 0.98, 3);
                SmoothGlow(g, W * 0.66, H * 0.56, 360, Color.FromArgb(10, 18, 40), 0.7);
                // you: falling backwards toward the surface, flailing, the wrench you dropped tumbling beside you
                AstronautPanic(g, W * 0.66, H * 0.86, 420, 22);
                Wrench(g, W * 0.87, H * 0.33, 170, -35);                SmoothGlow(g, W * 0.62, H * 0.3, 260, Color.FromArgb(255, 150, 90), 0.25);
                Vignette(g, 0.55);
                ThumbText(g, "NO WAY BACK", 190, 640, 210, Color.FromArgb(255, 215, 40), -3, 1100);
            }
            else if (v == 5)   // first-person: the star fills a cracked visor, red gravity warning
            {
                var LC = NewLens(7.6, 0); LC.fovDeg = 96; LC.yaw = 0.1; LC.pitch = 0.16; LC.roll = -0.1; LC.starSpin = 0.4; LC.skyGain = 3.4; LC.starGain = 1.15; LC.hot = 1; LC.res = 2; LC.skyLon0 = 1.2;
                LensRender(g, LC);
                double sx, sy, rad; LensStarScreen(LC, out sx, out sy, out rad);
                // the pulsar's two radiation beams, cutting across the view
                for (int sgn = -1; sgn <= 1; sgn += 2)
                {
                    double an = -1.05 + (sgn > 0 ? 0 : Math.PI), len = 2400;
                    double ox = sx + Math.Cos(an) * rad * 0.97, oy = sy + Math.Sin(an) * rad * 0.97;   // leaves from the magnetic pole at the limb
                    for (int k = 11; k >= 0; k--)
                    {
                        double wd = 0.012 + k * 0.011;
                        var pts = new[] { new PointF(F(ox - Math.Sin(an) * 6), F(oy + Math.Cos(an) * 6)), new PointF(F(ox + Math.Cos(an - wd) * len), F(oy + Math.Sin(an - wd) * len)), new PointF(F(ox + Math.Cos(an + wd) * len), F(oy + Math.Sin(an + wd) * len)), new PointF(F(ox + Math.Sin(an) * 6), F(oy - Math.Cos(an) * 6)) };
                        using (var bp = new GraphicsPath()) { bp.AddPolygon(pts); using (var pg = new PathGradientBrush(bp) { CenterPoint = new PointF(F(ox), F(oy)), CenterColor = Color.FromArgb(k == 0 ? 240 : 34, 215, 230, 255), SurroundColors = new[] { Color.FromArgb(0, 170, 120, 255) } }) g.FillPath(pg, bp); }
                    }
                    SmoothGlow(g, ox, oy, 170, Color.FromArgb(200, 170, 255), 0.8);
                }
                SmoothGlow(g, sx, sy, rad * 1.75, Color.FromArgb(150, 120, 255), 0.5); SmoothGlow(g, sx, sy, rad * 1.25, Color.FromArgb(190, 225, 255), 0.45);
                // helmet visor rim
                using (var vp = new GraphicsPath(FillMode.Alternate)) { vp.AddRectangle(new RectangleF(-60, -60, W + 120, H + 120)); vp.AddEllipse(F(-W * 0.06), F(-H * 0.16), F(W * 1.12), F(H * 1.32)); using (var br = new SolidBrush(Color.FromArgb(250, 6, 8, 14))) g.FillPath(br, vp); }
                using (var ep = new GraphicsPath()) { ep.AddEllipse(F(-W * 0.06), F(-H * 0.16), F(W * 1.12), F(H * 1.32));
                    using (var pg = new PathGradientBrush(ep) { CenterColor = Color.FromArgb(0, 6, 8, 14), SurroundColors = new[] { Color.FromArgb(235, 6, 8, 14) } }) { pg.Blend = new Blend { Positions = new[] { 0f, 0.12f, 1f }, Factors = new[] { 0f, 1f, 1f } }; g.FillPath(pg, ep); } }
                using (var rim = new Pen(Color.FromArgb(150, 130, 200, 255), 5f)) g.DrawEllipse(rim, F(-W * 0.06), F(-H * 0.16), F(W * 1.12), F(H * 1.32));
                // cracks in the glass
                var rc = new Random(11); double cx0 = W * 0.8, cy0 = H * 0.2;
                for (int k = 0; k < 9; k++)
                {
                    double an = rc.NextDouble() * 6.283, x = cx0, y = cy0, len = 60 + rc.NextDouble() * 300;
                    for (int sgm = 0; sgm < 6; sgm++)
                    {
                        double nx = x + Math.Cos(an) * len / 6, ny = y + Math.Sin(an) * len / 6;
                        using (var gp = new Pen(Color.FromArgb(60, 200, 230, 255), 9f)) g.DrawLine(gp, F(x), F(y), F(nx), F(ny));
                        using (var cp = new Pen(Color.FromArgb(235, 255, 255, 255), 2.5f)) g.DrawLine(cp, F(x), F(y), F(nx), F(ny));
                        x = nx; y = ny; an += (rc.NextDouble() - 0.5) * 0.7;
                    }
                }
                Glow(g, cx0, cy0, 60, Color.White, 0.8);
                // red warning chip
                using (var pth = RoundRect(120, 830, 820, 130, 22)) using (var br = new SolidBrush(Color.FromArgb(225, 200, 25, 25))) g.FillPath(br, pth);
                ThumbText(g, "GRAVITY: 200 BILLION g", 70, 530, 895, Color.White, 0, 760);
                ThumbText(g, "NO WAY BACK", 190, 640, 230, Color.FromArgb(255, 215, 40), -3, 1100);
            }
            else if (v == 6)   // spaghettified: you, stretched toward the real lensed star
            {
                var LC = NewLens(9, 0); LC.fovDeg = 80; LC.yaw = -0.32; LC.pitch = 0.36; LC.starSpin = 0.4; LC.skyGain = 3.4; LC.starGain = 1.15; LC.hot = 1; LC.res = 2; LC.skyLon0 = 2.0;
                LensRender(g, LC);
                double sx, sy, rad; LensStarScreen(LC, out sx, out sy, out rad);
                Glow(g, sx, sy, 800, Color.FromArgb(160, 210, 255), 0.35);
                // the stream of atoms from your feet down into the star
                var rs = new Random(5);
                for (int i = 0; i < 420; i++) { double u = rs.NextDouble(); double x = Mix(W * 0.37, sx, Math.Pow(u, 0.8)) + (rs.NextDouble() - 0.5) * 50 * (1 - u), y = Mix(H * 0.62, sy - rad * 0.6, u) + (rs.NextDouble() - 0.5) * 30; Glow(g, x, y, 6 + 10 * rs.NextDouble() * (1 - u), i % 3 == 0 ? Color.FromArgb(255, 200, 90) : Color.FromArgb(255, 110, 80), 0.75); }
                var st = g.Save(); g.TranslateTransform(F(W * 0.33), F(H * 0.08)); g.RotateTransform(-24); g.ScaleTransform(0.75f, 3.1f);
                Person(g, 0, 175, 170, Color.FromArgb(255, 235, 220), 1);
                g.Restore(st);
                Glow(g, W * 0.3, H * 0.33, 260, Color.FromArgb(255, 120, 80), 0.3);
                Vignette(g, 0.7);
                ThumbText(g, "SPAGHETTIFIED", 190, 1250, 170, Color.FromArgb(255, 215, 40), -3, 1250);
            }
            else if (v == 7)   // standing on the surface under the bent Milky Way
            {
                var LC = NewLens(2.903, 0); LC.stand = true; LC.fovDeg = 100; LC.yaw = 4.0; LC.pitch = 0.3; LC.skyGain = 4.2; LC.res = 2; LC.starGain = 1.1; LC.hot = 1;
                LensRender(g, LC);
                SmoothGlow(g, W / 2.0, H * 0.74, 700, Color.FromArgb(190, 225, 255), 0.45);
                // a tiny astronaut and its shadow, for scale
                using (var br = new SolidBrush(Color.FromArgb(110, 40, 60, 100))) g.FillEllipse(br, F(W * 0.5 - 90), F(H * 0.84 - 10), 200, 26);
                Astronaut(g, W * 0.5, H * 0.84, 230, Color.FromArgb(28, 34, 50), Color.FromArgb(200, 225, 255));
                Vignette(g, 0.6);
                ThumbText(g, "STANDING ON", 150, W / 2.0, 170, Color.White, 0, 1500);
                ThumbText(g, "A NEUTRON STAR", 170, W / 2.0, 360, Color.FromArgb(255, 215, 40), 0, 1600);
            }
            else if (v == 4)   // the real lensed star, a tiny suited figure falling toward it, one number
            {
                var LC = NewLens(7.5, 0); LC.fovDeg = 62; LC.yaw = 0.42; LC.pitch = 0.05; LC.starSpin = 0.4; LC.skyGain = 3.2; LC.starGain = 1.18; LC.hot = 1;
                LensRender(g, LC);
                double sx, sy, rad; LensStarScreen(LC, out sx, out sy, out rad);
                Glow(g, sx, sy, 900, Color.FromArgb(150, 205, 255), 0.3); Glow(g, W * 0.36, H * 0.6, 160, Color.FromArgb(150, 205, 255), 0.35);
                var st = g.Save(); g.TranslateTransform(F(W * 0.36), F(H * 0.58)); g.RotateTransform(-28); g.ScaleTransform(0.85f, 1.6f);
                Person(g, 0, 60, 170, Color.White, 1);
                g.Restore(st);
                Vignette(g, 0.75);
                ThumbText(g, "200 BILLION", 150, 520, 230, Color.White, -3, 900);
                ThumbText(g, "x GRAVITY", 170, 520, 410, Color.FromArgb(255, 110, 90), -3, 900);
            }
            else if (v == 1)   // 1 TEASPOON = 1 BILLION TONNES
            {
                Space(g, 0, 0, 0, 1, "violet", 0.45, 1);
                Glow(g, 720, 520, 900, Color.FromArgb(120, 170, 255), 0.45);
                Spoon(g, 700, 520, 3.2, 200, 1, 1);
                Glow(g, 700, 520, 360, Color.White, 0.5);
                var rs = new Random(3);
                for (int i = 0; i < 60; i++) Glow(g, 700 + (rs.NextDouble() - 0.5) * 520, 520 - rs.NextDouble() * 420, 6 + 10 * rs.NextDouble(), Color.FromArgb(170, 215, 255), 0.7);
                Vignette(g, 0.9);
                ThumbText(g, "1 TEASPOON", 150, 1430, 300, Color.White, -3, 900);
                ThumbText(g, "= 1 BILLION", 150, 1430, 480, yel, -3, 900);
                ThumbText(g, "TONNES", 170, 1430, 660, yel, -3, 900);
            }
            else if (v == 2)  // a city-sized star that outweighs the Sun
            {
                Space(g, 0, 0, 0, 1, "teal", 0.25, 0.8);
                City(g, 0, W * 0.42, H * 0.72, 0.5, 0.55, 75, 950, 1, 1);
                Sprite(g, GlowBmp(), W * 0.42, H * 0.62, 1500, 500, 0, Color.FromArgb(150, 205, 255), 0.5);
                NStar(g, W * 0.42, H * 0.38, 210, 0.2, 1, 1, 0.7, 1, 45, 14);
                Vignette(g, 0.8);
                ThumbText(g, "CITY-SIZED", 150, 1480, 300, Color.White, -3, 820);
                ThumbText(g, "HEAVIER", 170, 1480, 480, yel, -3, 820);
                ThumbText(g, "THAN THE SUN", 110, 1480, 640, yel, -3, 820);
            }
            else              // spaghettified: a falling person stretched toward a blazing star
            {
                Space(g, 0, 0, 0, 1, "red", 0.35, 1);
                NStar(g, W * 0.5, H + 380, 700, 0.1, 0.6, 0.6, 0.5, 1, 30, 30);
                // an astronaut stretched head-to-toe, the feet already dissolving into a stream of atoms
                double px = W * 0.3;
                Glow(g, px, H * 0.42, 420, Color.FromArgb(150, 200, 255), 0.35);
                var st = g.Save(); g.TranslateTransform(F(px), F(H * 0.2)); g.ScaleTransform(1.3f, 2.6f);
                Person(g, 0, 210, 230, Color.White, 1);
                g.Restore(st);
                var r = new Random(5);
                for (int i = 0; i < 160; i++) { double u = r.NextDouble(); Glow(g, px + (r.NextDouble() - 0.5) * 60 * (1 - u), H * 0.72 + u * 260, 5 + 7 * r.NextDouble(), i % 3 == 0 ? yel : Color.White, 0.9 * (1 - u * 0.5)); }
                Arrow(g, px + 200, 160, px + 200, 820, Color.FromArgb(255, 90, 80), 26, 1);
                Vignette(g, 0.8);
                ThumbText(g, "SPAGHETTI'D", 170, 1300, 330, yel, -4, 1150);
                ThumbText(g, "BY GRAVITY", 120, 1300, 500, Color.White, -4, 1150);
            }
            g.Dispose();
            SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), 1280, 720, path, false);
        }
    }
}
