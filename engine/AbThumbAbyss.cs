using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 04 thumbnails (1280x720): the same panicking white-suit character as ep3, now sinking into the black.
public static partial class Ab
{
    static void DeepGradient(Graphics g, double topLight)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(18, 90, 150), Color.FromArgb(0, 2, 8), 90f))
        {
            br.InterpolationColors = new ColorBlend(4) { Colors = new[] { Color.FromArgb(40, 140, 200), Color.FromArgb(8, 50, 100), Color.FromArgb(1, 10, 28), Color.FromArgb(0, 2, 6) }, Positions = new[] { 0f, 0.18f * (float)topLight + 0.02f, 0.5f, 1f } };
            g.FillRectangle(br, 0, 0, W, H);
        }
    }
    // one needle tooth: wide at the base, curving to a thin bright tip  (scary thumbnails use a 1280x720 space)
    static bool fangHot;
    static void Fang(Graphics g, double bx, double by, double tx, double ty, double w, double a)
    {
        double dx = tx - bx, dy = ty - by, len = Math.Sqrt(dx * dx + dy * dy); if (len < 2 || a < 0.02) return;
        double nx = -dy / len, ny = dx / len, bend = len * 0.13 * (tx < 640 ? -1 : 1);
        using (var p = new GraphicsPath())
        {
            p.AddBezier(F(bx + nx * w / 2), F(by + ny * w / 2), F(bx + dx * 0.45 + nx * (w * 0.3 + bend)), F(by + dy * 0.45 + ny * (w * 0.3 + bend)), F(tx + nx * bend * 0.35), F(ty + ny * bend * 0.35), F(tx), F(ty));
            p.AddBezier(F(tx), F(ty), F(tx - nx), F(ty - ny), F(bx + dx * 0.45 - nx * (w * 0.3 - bend)), F(by + dy * 0.45 - ny * (w * 0.3 - bend)), F(bx - nx * w / 2), F(by - ny * w / 2));
            p.CloseFigure();
            using (var br = new LinearGradientBrush(new PointF(F(bx - dx * 0.02), F(by - dy * 0.02)), new PointF(F(tx + dx * 0.02), F(ty + dy * 0.02)), fangHot ? Color.FromArgb(B(255 * a), 128, 120, 100) : Color.FromArgb(B(255 * a), 70, 64, 52), fangHot ? Color.FromArgb(B(255 * a), 255, 255, 255) : Color.FromArgb(B(255 * a), 232, 242, 236))) g.FillPath(br, p);
        }
        Line(g, bx + dx * 0.2, by + dy * 0.2, bx + dx * 0.75, by + dy * 0.75, Color.White, Math.Max(1, w * (fangHot ? 0.16 : 0.08)), a * (fangHot ? 0.85 : 0.28));
    }
    static PointF Quad(PointF a, PointF c, PointF b, double t)
    {
        double u = 1 - t; return new PointF(F(u * u * a.X + 2 * u * t * c.X + t * t * b.X), F(u * u * a.Y + 2 * u * t * c.Y + t * t * b.Y));
    }
    // a small, cold, lidded predator eye
    static void DeadEye(Graphics g, double x, double y, double r, double a)
    {
        SoftEllipse(g, x, y, r * 5, r * 4, Color.FromArgb(150, 255, 225), 0.35 * a);
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(F(x - r), F(y - r * 0.78), F(2 * r), F(1.56 * r));
            using (var pg = new PathGradientBrush(p) { CenterPoint = new PointF(F(x), F(y)), CenterColor = Color.FromArgb(B(255 * a), 230, 255, 232), SurroundColors = new[] { Color.FromArgb(B(255 * a), 40, 105, 92) } }) g.FillPath(pg, p);
        }
        using (var br = new SolidBrush(Color.FromArgb(B(255 * a), 0, 3, 4))) g.FillEllipse(br, F(x - r * 0.13), F(y - r * 0.6), F(r * 0.26), F(r * 1.2));   // slit pupil
        Disc(g, x - r * 0.4, y - r * 0.25, r * 0.1, Color.White, a);
    }
    static void Lure(Graphics g, PointF root, PointF mid, PointF tip, double a)
    {
        using (var pen = new Pen(Color.FromArgb(B(230 * a), 62, 88, 100), 9f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, root, mid, new PointF(tip.X - 90, tip.Y - 80), tip);
        SoftEllipse(g, tip.X, tip.Y, 330, 330, Color.FromArgb(120, 215, 255), 0.5 * a);
        SoftEllipse(g, tip.X, tip.Y, 90, 90, Color.FromArgb(200, 245, 255), a);
        Disc(g, tip.X, tip.Y, 15, Color.White, a);
    }
    static void Murk(Graphics g, int seed, int n)
    {
        var r = new Random(seed);
        for (int i = 0; i < n; i++) { double x = r.NextDouble() * 1280, y = r.NextDouble() * 720; Disc(g, x, y, 0.8 + 2.4 * Math.Pow(r.NextDouble(), 3), Color.FromArgb(170, 205, 215), 0.10 + 0.4 * r.NextDouble()); }
    }
    static void EdgeDark(Graphics g, double w)
    {
        Color k = Color.FromArgb(250, 0, 1, 3), z = Color.FromArgb(0, 0, 1, 3);
        using (var br = new LinearGradientBrush(new RectangleF(-1, 0, F(w + 2), 720), k, z, 0f)) g.FillRectangle(br, 0, 0, F(w), 720);
        using (var br = new LinearGradientBrush(new RectangleF(F(1280 - w - 1), 0, F(w + 2), 720), z, k, 0f)) g.FillRectangle(br, F(1280 - w), 0, F(w), 720);
    }
    // a lone diver, almost a silhouette, rim-lit; head at (x, y), scale s (1 = about 260 px tall)
    static bool diverNoFins;
    static void LoneDiver(Graphics g, double x, double y, double s, double rot)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot)); g.ScaleTransform(F(s), F(s));
        Color body = Color.FromArgb(26, 36, 48), rim = Color.FromArgb(185, 232, 255);
        Action<PointF[], float> limb = (pts, w) =>
        {
            using (var o = new Pen(rim, w + 5) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawLines(o, pts);
            using (var i = new Pen(body, w) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawLines(i, pts);
        };
        Action<float, float, float> fin = (fx, fy, ang) =>
        {
            var fs = g.Save(); g.TranslateTransform(fx, fy); g.RotateTransform(ang);
            var poly = new[] { new PointF(-11, -6), new PointF(11, -6), new PointF(25, 62), new PointF(8, 52), new PointF(-4, 66), new PointF(-24, 58) };
            using (var o = new Pen(rim, 5) { LineJoin = LineJoin.Round }) g.DrawPolygon(o, poly);
            using (var br = new SolidBrush(body)) g.FillPolygon(br, poly);
            g.Restore(fs);
        };
        if (!diverNoFins) { fin(-24, 248, 18); fin(54, 230, -34); }
        else using (var br = new SolidBrush(body)) using (var o = new Pen(rim, 5)) { g.FillEllipse(br, -44, 232, 40, 30); g.DrawEllipse(o, -44, 232, 40, 30); g.FillEllipse(br, 36, 216, 40, 30); g.DrawEllipse(o, 36, 216, 40, 30); }
        limb(new[] { new PointF(-26, 64), new PointF(-70, 76), new PointF(-88, 126) }, 27);     // arms drifting out
        limb(new[] { new PointF(28, 64), new PointF(70, 98), new PointF(104, 84) }, 27);
        limb(new[] { new PointF(-16, 140), new PointF(-36, 192), new PointF(-24, 250) }, 32);   // legs
        limb(new[] { new PointF(18, 140), new PointF(40, 184), new PointF(54, 232) }, 32);
        using (var br = new SolidBrush(body)) { g.FillEllipse(br, -102, 114, 28, 28); g.FillEllipse(br, 92, 70, 28, 28); }   // gloves
        using (var p = RoundRect(-44, 34, 88, 122, 34)) { using (var o = new Pen(rim, 5)) g.DrawPath(o, p); using (var br = new SolidBrush(body)) g.FillPath(br, p); }
        using (var p = RoundRect(-27, 52, 54, 78, 14)) { using (var br = new SolidBrush(Color.FromArgb(44, 60, 78))) g.FillPath(br, p); using (var o = new Pen(Color.FromArgb(150, 185, 232, 255), 2.5f)) g.DrawPath(o, p); }
        Line(g, -9, 62, -9, 120, Color.FromArgb(120, 150, 175), 6, 0.8); Line(g, 9, 62, 9, 120, Color.FromArgb(120, 150, 175), 6, 0.8);   // twin tanks
        using (var o = new Pen(rim, 5)) g.DrawEllipse(o, -39, -36, 78, 78);
        using (var br = new SolidBrush(body)) g.FillEllipse(br, -38, -35, 76, 76);
        using (var o = new Pen(Color.FromArgb(150, 185, 232, 255), 3)) g.DrawEllipse(o, -27, -22, 54, 50);
        using (var o = new Pen(Color.FromArgb(210, 230, 250, 255), 5) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(o, -22, -18, 44, 42, 195, 70);
        SoftEllipse(g, 0, -34, 34, 30, Color.White, 1); Disc(g, 0, -34, 6, Color.White, 1);   // helmet lamp
        g.Restore(st);
    }
    // helmet-lamp cone, computed per pixel with soft edges and dither (GDI+ gradients show stripes here)
    static void Beam(Graphics g, double x, double y, double ex, double ey, double half, double a)
    {
        double dx = ex - x, dy = ey - y, len = Math.Sqrt(dx * dx + dy * dy); dx /= len; dy /= len;
        using (var bm = new Bitmap(1280, 720, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
        {
            var data = bm.LockBits(new Rectangle(0, 0, 1280, 720), System.Drawing.Imaging.ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            var px = new int[1280 * 720]; var r = new Random(41);
            for (int j = 0; j < 720; j++)
                for (int i = 0; i < 1280; i++)
                {
                    double along = (i - x) * dx + (j - y) * dy; if (along <= 0 || along >= len * 1.15) continue;
                    double across = Math.Abs(-(i - x) * dy + (j - y) * dx), wid = 14 + half * along / len, q = across / wid; if (q >= 1.25) continue;
                    double v = a * 105 * (1 - Sm(C01((q - 0.45) / 0.8))) * Math.Pow(C01(1 - along / (len * 1.15)), 1.1) * C01(along / 40);
                    int al = (int)Math.Round(v + (r.NextDouble() + r.NextDouble() - 1) * 2.0); if (al <= 0) continue;
                    px[j * 1280 + i] = (Math.Min(255, al) << 24) | (225 << 16) | (245 << 8) | 255;
                }
            System.Runtime.InteropServices.Marshal.Copy(px, 0, data.Scan0, px.Length);
            bm.UnlockBits(data);
            g.DrawImage(bm, new Rectangle(0, 0, 1280, 720), 0, 0, 1280, 720, GraphicsUnit.Pixel);
        }
    }
    static void Bubbles2(Graphics g, double x, double y, int n)
    {
        for (int i = 0; i < n; i++) { double yy = y - i * 14 - (i % 3) * 6, xx = x + 18 * Math.Sin(i * 1.9) - i * 2; double s = 3 + (i % 4) * 2.6; using (var pen = new Pen(Color.FromArgb(200, 215, 240, 250), 2f)) g.DrawEllipse(pen, F(xx - s), F(yy - s), F(2 * s), F(2 * s)); }
    }

    // v4: you are sinking straight into an open mouth that you have not seen yet
    static void ThumbMaw(Graphics g)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, 1280, 721), Color.Black, Color.Black, 90f))
        {
            br.InterpolationColors = new ColorBlend(3) { Colors = new[] { Color.FromArgb(10, 58, 90), Color.FromArgb(1, 14, 26), Color.FromArgb(0, 1, 3) }, Positions = new[] { 0f, 0.45f, 1f } };
            g.FillRectangle(br, 0, 0, 1280, 720);
        }
        Murk(g, 9, 190);
        using (var head = new GraphicsPath())
        {
            head.AddClosedCurve(new[] { new PointF(-60, 800), new PointF(-20, 480), new PointF(170, 280), new PointF(420, 285), new PointF(640, 345), new PointF(860, 280), new PointF(1110, 275), new PointF(1300, 480), new PointF(1340, 800) }, 0.5f);
            using (var br = new SolidBrush(Color.FromArgb(3, 7, 11))) g.FillPath(br, head);
            var st = g.Save(); g.SetClip(head);
            SoftEllipse(g, 900, 250, 520, 330, Color.FromArgb(80, 150, 165), 0.55);   // the lure lights the brow
            SoftEllipse(g, 380, 280, 360, 220, Color.FromArgb(60, 120, 140), 0.35);
            var r = new Random(21);
            for (int i = 0; i < 900; i++) { double x = r.NextDouble() * 1280, y = 270 + r.NextDouble() * 450; double l = Math.Exp(-(Math.Pow((x - 900) / 480.0, 2) + Math.Pow((y - 300) / 220.0, 2))); Disc(g, x, y, 1 + 4 * Math.Pow(r.NextDouble(), 2), r.NextDouble() < 0.5 ? Color.FromArgb(120, 185, 195) : Color.Black, 0.12 + 0.4 * l * r.NextDouble()); }
            g.Restore(st);
        }
        PointF L = new PointF(40, 610), R = new PointF(1240, 610), up = new PointF(640, 160), dn = new PointF(640, 900);
        using (var m = new GraphicsPath())
        {
            var pts = new System.Collections.Generic.List<PointF>();
            for (int i = 0; i <= 40; i++) pts.Add(Quad(L, up, R, i / 40.0));
            for (int i = 40; i >= 0; i--) pts.Add(Quad(L, dn, R, i / 40.0));
            m.AddPolygon(pts.ToArray());
            using (var br = new SolidBrush(Color.FromArgb(16, 2, 5))) g.FillPath(br, m);
            var st = g.Save(); g.SetClip(m);
            SoftEllipse(g, 640, 430, 520, 170, Color.FromArgb(150, 28, 36), 0.55);   // wet red throat edge
            SoftEllipse(g, 640, 610, 420, 230, Color.Black, 1);                       // bottomless centre
            SoftEllipse(g, 640, 600, 300, 170, Color.Black, 1);
            g.Restore(st);
        }
        var rt = new Random(5);
        for (int i = 1; i < 24; i++)
        {
            double u = i / 24.0 + (rt.NextDouble() - 0.5) * 0.014, vis = 0.35 + 0.65 * Math.Sin(Math.PI * u);
            var bp = Quad(L, up, R, u);
            double len = (i % 4 == 1 ? 215 : i % 2 == 0 ? 120 : 68) * (0.4 + 0.6 * Math.Sin(Math.PI * u));
            Fang(g, bp.X, bp.Y - 6, bp.X + (640 - bp.X) * 0.07 + (rt.NextDouble() - 0.5) * 26, bp.Y + len, 11 + len * 0.095, vis);
        }
        for (int i = 1; i < 22; i++)
        {
            double u = i / 22.0 + (rt.NextDouble() - 0.5) * 0.018, vis = 0.3 + 0.7 * Math.Sin(Math.PI * u);
            var bp = Quad(L, dn, R, u);
            double len = (i % 4 == 2 ? 230 : i % 2 == 0 ? 130 : 78) * (0.4 + 0.6 * Math.Sin(Math.PI * u));
            Fang(g, bp.X, bp.Y + 10, bp.X + (640 - bp.X) * 0.06 + (rt.NextDouble() - 0.5) * 30, bp.Y - len, 12 + len * 0.095, vis);
        }
        EdgeDark(g, 250);
        DeadEye(g, 265, 372, 27, 1);
        DeadEye(g, 1015, 372, 27, 1);
        Beam(g, 641, 90, 640, 500, 170, 0.75);
        SoftEllipse(g, 645, 165, 170, 200, Color.FromArgb(180, 225, 245), 0.4);
        LoneDiver(g, 645, 112, 0.9, -7);
        Bubbles2(g, 640, 72, 6);
        Lure(g, new PointF(840, 335), new PointF(790, 90), new PointF(925, 135), 1);
        ThumbText(g, "DON'T LOOK", 120, 285, 82, Color.White, -3, 500);
        ThumbText(g, "DOWN", 185, 275, 242, Color.FromArgb(255, 52, 40), -3, 460);
    }

    // a furious eye: slanted, narrowed, burning, under a heavy brow ridge. side = -1 left eye, +1 right eye
    static void AngryEye(Graphics g, double x, double y, double r, int side)
    {
        SoftEllipse(g, x, y + r * 0.2, r * 4.6, r * 3.4, Color.FromArgb(255, 70, 30), 0.6);
        Func<double, double, PointF> P = (u, v) => new PointF(F(x - side * u * r), F(y + v * r));   // +u points to the middle of the face
        using (var p = new GraphicsPath())
        {
            p.AddBezier(P(-1.65, -0.85), P(-0.5, -0.55), P(0.6, -0.05), P(1.65, 0.62));          // straight, slanting top edge
            p.AddBezier(P(1.65, 0.62), P(0.8, 1.15), P(-0.9, 0.95), P(-1.65, -0.85));            // rounded bottom edge
            p.CloseFigure();
            using (var pg = new PathGradientBrush(p) { CenterPoint = P(0.1, 0.25), CenterColor = Color.FromArgb(255, 255, 236, 120), SurroundColors = new[] { Color.FromArgb(255, 205, 28, 12) } }) g.FillPath(pg, p);
        }
        using (var br = new SolidBrush(Color.FromArgb(255, 10, 0, 0))) g.FillEllipse(br, F(x - side * 0.2 * r - r * 0.13), F(y - r * 0.22), F(r * 0.26), F(r * 0.98));
        Disc(g, x - side * 0.55 * r, y + r * 0.12, r * 0.1, Color.White, 1);
        using (var pen = new Pen(Color.FromArgb(255, 1, 4, 6), F(r * 0.55)) { StartCap = LineCap.Round, EndCap = LineCap.Triangle }) g.DrawBezier(pen, P(-2.5, -1.45), P(-0.8, -1.15), P(0.5, -0.45), P(2.0, 0.6));   // brow
        using (var pen = new Pen(Color.FromArgb(120, 150, 205, 200), 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, P(-2.4, -1.78), P(-0.7, -1.48), P(0.55, -0.78), P(2.05, 0.22));
    }
    // snarl wrinkles running down between the eyes
    static void Furrows(Graphics g)
    {
        for (int side = -1; side <= 1; side += 2)
            for (int k = 0; k < 3; k++)
            {
                float x0 = F(640 + side * (175 - k * 40)), y0 = F(196 + k * 6), x1 = F(640 + side * (38 - k * 8)), y1 = F(292 + k * 18);
                using (var pen = new Pen(Color.FromArgb(165 - k * 35, 0, 3, 6), 13 - k * 3) { StartCap = LineCap.Round, EndCap = LineCap.Triangle }) g.DrawBezier(pen, x0, y0, F(x0 - side * 55), F(y0 + 6), F(x1 + side * 18), F(y1 - 45), x1, y1);
                using (var pen = new Pen(Color.FromArgb(70 - k * 14, 150, 205, 200), 2.5f)) g.DrawBezier(pen, x0, y0 + 9, F(x0 - side * 55), F(y0 + 15), F(x1 + side * 30), F(y1 - 40), F(x1 + side * 11), y1);
            }
    }

    // v5: your lamp finds something that was already watching you
    static void ThumbWatcher(Graphics g, bool bold, bool angry = false)
    {
        using (var br = new SolidBrush(Color.FromArgb(0, 2, 5))) g.FillRectangle(br, 0, 0, 1280, 720);
        SoftEllipse(g, 640, 360, 780, 520, Color.FromArgb(50, 110, 130), 0.35);
        Murk(g, 31, 170);
        var rt = new Random(8);
        PointF L = new PointF(90, angry ? 505 : 400), R = new PointF(1190, angry ? 505 : 400), up = new PointF(640, angry ? 195 : 250), dn = new PointF(640, angry ? 845 : 830);
        SoftEllipse(g, 640, 460, 420, 210, Color.FromArgb(150, 24, 28), angry ? 0.75 : 0.35);
        for (int i = 1; i < 22; i++)
        {
            double u = i / 22.0, vis = Math.Pow(Math.Sin(Math.PI * u), bold ? 0.55 : 1.6);
            var bp = Quad(L, up, R, u);
            double len = (i % 4 == 1 ? 185 : i % 2 == 0 ? 110 : 66) * (0.45 + 0.55 * vis);
            Fang(g, bp.X, bp.Y, bp.X + (640 - bp.X) * 0.06 + (rt.NextDouble() - 0.5) * 22, bp.Y + len, 11 + len * 0.09, vis);
        }
        for (int i = 1; i < 20; i++)
        {
            double u = i / 20.0, vis = Math.Pow(Math.Sin(Math.PI * u), bold ? 0.55 : 1.6);
            var bp = Quad(L, dn, R, u);
            double len = (i % 4 == 2 ? 175 : i % 2 == 0 ? 105 : 62) * (0.45 + 0.55 * vis);
            Fang(g, bp.X, bp.Y, bp.X + (640 - bp.X) * 0.05 + (rt.NextDouble() - 0.5) * 24, bp.Y - len, 11 + len * 0.09, vis * (bold ? 1 : 0.85));
        }
        if (angry)
        {
            // four huge canines
            foreach (var u in new[] { 0.29, 0.71 }) { var bp = Quad(L, up, R, u); Fang(g, bp.X, bp.Y - 8, bp.X + (640 - bp.X) * 0.1, bp.Y + 215, 50, 1); }
            foreach (var u in new[] { 0.22, 0.78 }) { var bp = Quad(L, dn, R, u); Fang(g, bp.X, bp.Y + 12, bp.X + (640 - bp.X) * 0.04, bp.Y - 190, 44, 1); }
        }
        EdgeDark(g, bold ? 190 : 300);
        if (angry) { Furrows(g); AngryEye(g, 340, 236, 52, -1); AngryEye(g, 940, 236, 52, 1); }
        else { DeadEye(g, 315, 238, 36, 1); DeadEye(g, 965, 238, 36, 1); }
        Beam(g, 640, 488, 640, 250, 280, 0.9);
        SoftEllipse(g, 640, 610, 200, 190, Color.FromArgb(180, 225, 245), 0.4);
        LoneDiver(g, 640, 515, 0.8, 0);
        if (!bold) ThumbText(g, "NOT ALONE", 140, 640, 82, Color.White, -2, 640);
        else
        {
            ThumbText(g, "NOT", 150, 432, 94, Color.White, -2, 250);
            ThumbText(g, "ALONE", 150, 784, 82, Color.FromArgb(255, 52, 40), -2, 400);
        }
    }
    public static void ThumbAbyss(string path, int v)
    {
        Graphics g; using (var bmp = Canvas(out g))
        {
            Color yel = Color.FromArgb(255, 215, 40);
            fangHot = v >= 6;
            if (v >= 4) g.ScaleTransform(F(W / 1280.0), F(W / 1280.0));
            if (v == 4) ThumbMaw(g);
            else if (v >= 5) ThumbWatcher(g, v >= 6, v == 7);
            else if (v == 1)   // the diver sinking past an anglerfish, 11 KM DOWN
            {
                DeepGradient(g, 1);
                // light from the far-away surface + rays
                SmoothGlow(g, W * 0.62, -40, 330, Color.FromArgb(200, 240, 255), 0.75);
                for (int i = 0; i < 5; i++)
                {
                    double x0 = W * 0.62 + (i - 2) * 70 + 20 * Math.Sin(i * 3.1), sp = (i - 2) * 260, wv = 30 + 25 * Math.Sin(i * 2.3);
                    using (var br = new LinearGradientBrush(new RectangleF(0, -2, W, H * 0.75f), Color.FromArgb(32, 190, 235, 255), Color.FromArgb(0, 190, 235, 255), 90f))
                        g.FillPolygon(br, new[] { new PointF(F(x0 - wv), 0), new PointF(F(x0 + wv), 0), new PointF(F(x0 + sp + wv * 4), F(H * 0.7)), new PointF(F(x0 + sp - wv * 3), F(H * 0.7)) });
                }
                var r = new Random(3);
                for (int i = 0; i < 140; i++) { double x = r.NextDouble() * W, y = r.NextDouble() * H; Disc(g, x, y, 1 + 2 * r.NextDouble(), Color.FromArgb(190, 220, 235), 0.25 + 0.4 * r.NextDouble() * (1 - y / H)); }
                // the anglerfish rising out of the black, lower left
                { var lp = AnglerLure(W * 0.27, H * 0.9, 860, 1, 0.6); SoftEllipse(g, lp.X, lp.Y, 520, 520, Color.FromArgb(150, 220, 255), 0.35); }
                Angler(g, W * 0.27, H * 0.9, 860, 1, 0.6, 0.95, 0.8, Color.FromArgb(2, 10, 24), 1, 1.3);
                // the diver, sinking head-first and panicking, bubbles streaming up
                AstronautPanic(g, W * 0.68, H * 0.2, 420, 196);
                for (int i = 0; i < 18; i++) { double y = H * 0.5 - i * 26 - (i % 3) * 8, x = W * 0.66 + 10 * Math.Sin(i * 1.7) - 10; double s = 4 + (i % 4) * 3; using (var pen = new Pen(Color.FromArgb(200, 225, 245, 255), 2f)) g.DrawEllipse(pen, F(x - s), F(y - s), F(2 * s), F(2 * s)); }
                // depth gauge
                DepthBadge(g, W - 190, H - 80, "10,935 M");
                ThumbText(g, "11 KM DOWN", 210, 560, 190, yel, -3, 1050);
            }
            else if (v == 2)   // the scale: from the sunlit top to the black bottom, a tiny diver at the end
            {
                DeepGradient(g, 1);
                double[] dm = { 200, 1000, 3800, 6000, 10935 }; string[] dl = { "200 M  SUNLIGHT ENDS", "1,000 M  TOTAL DARKNESS", "3,800 M  TITANIC", "6,000 M  THE TRENCH", "10,935 M  THE BOTTOM" };
                for (int i = 0; i < 5; i++)
                {
                    double y = 70 + Math.Pow(dm[i] / 10935.0, 0.8) * (H - 140);
                    Line(g, 40, y, 330, y, Color.FromArgb(200, 220, 240), 3, 0.8);
                    Txt(g, dl[i], 26, 40, y - 20, i == 4 ? yel : Color.White, 1, -1, Head, FontStyle.Bold, 5, Ink, 2);
                }
                TitanicGhost(g, W * 0.38, 70 + Math.Pow(3800 / 10935.0, 0.8) * (H - 140) - 20, 300, 0.8, 0);
                // lamp pool at the bottom with the diver standing in it
                SmoothGlow(g, W * 0.7, H * 0.96, 300, Color.FromArgb(200, 190, 170), 0.55);
                using (var br = new SolidBrush(Color.FromArgb(90, 84, 74))) g.FillEllipse(br, F(W * 0.7 - 260), F(H * 0.93), 520, 60);
                Astronaut(g, W * 0.7, H * 0.95, 120, Color.White, Color.White);
                SmoothGlow(g, W * 0.7 - 6, H * 0.95 - 104, 90, Color.FromArgb(255, 250, 220), 0.5);
                // something big with a light, right behind
                Angler(g, W * 0.88, H * 0.7, 260, -1, 0.2, 0.5, 0.25, Color.FromArgb(0, 4, 12), 1, 1.1);
                ThumbText(g, "11 KM DOWN", 210, 1150, 200, yel, -3, 1050);
            }
            else   // v3: first person, an anglerfish lit by your lamp, HUD
            {
                using (var br = new SolidBrush(Color.FromArgb(1, 3, 8))) g.FillRectangle(br, 0, 0, W, H);
                SoftEllipse(g, W * 0.5, H * 0.62, 950, 760, Color.FromArgb(215, 225, 225), 0.3);
                var r = new Random(5);
                for (int i = 0; i < 120; i++) { double x = r.NextDouble() * W, y = r.NextDouble() * H; double d2 = Math.Pow((x - W / 2.0) / W, 2) + Math.Pow((y - H * 0.56) / H, 2); Disc(g, x, y, 1 + 2.5 * r.NextDouble(), Color.FromArgb(230, 228, 215), 0.7 * Math.Exp(-d2 * 6)); }
                Angler(g, W * 0.5, H * 0.74, 1000, -1, 0.4, 1.0, 0.95, Color.FromArgb(1, 3, 8), 1, 1);
                // helmet rim
                using (var vp = new GraphicsPath(FillMode.Alternate)) { vp.AddRectangle(new RectangleF(-60, -60, W + 120, H + 120)); vp.AddEllipse(F(-W * 0.06), F(-H * 0.16), F(W * 1.12), F(H * 1.32)); using (var br = new SolidBrush(Color.FromArgb(250, 3, 5, 10))) g.FillPath(br, vp); }

                ThumbText(g, "11 KM DOWN", 200, 960, 170, yel, -2, 1300);
            }
            g.Dispose();
            SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), 1280, 720, path, false);
        }
    }
    static void DepthBadge(Graphics g, double x, double y, string s)
    {
        using (var p = RoundRect(x - 140, y - 38, 280, 76, 38)) { using (var br = new SolidBrush(Color.FromArgb(220, 8, 14, 24))) g.FillPath(br, p); using (var pen = new Pen(Color.FromArgb(220, 120, 200, 255), 3f)) g.DrawPath(pen, p); }
        Txt(g, s, 40, x, y, Color.White, 1, 0, Head, FontStyle.Bold, 0, null, 2);
    }
}
