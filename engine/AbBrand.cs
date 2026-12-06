using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

// Channel branding (banner, avatar, watermark) and thumbnail variants. Drawn in the 1920x1080 scene space.
public static partial class Ab
{
    static void SaveScaled(Bitmap src, Rectangle crop, int w, int h, string path, bool png)
    {
        using (var dst = new Bitmap(w, h, PixelFormat.Format24bppRgb))
        using (var g = Graphics.FromImage(dst))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(src, new Rectangle(0, 0, w, h), crop, GraphicsUnit.Pixel);
            if (png) dst.Save(path, ImageFormat.Png);
            else
            {
                var enc = Array.Find(ImageCodecInfo.GetImageEncoders(), e => e.MimeType == "image/jpeg");
                var ep = new EncoderParameters(1); ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 94L);
                dst.Save(path, enc, ep);
            }
        }
    }
    static Bitmap Canvas(out Graphics g, int scale = 2)
    {
        var bmp = new Bitmap(W * scale, H * scale, PixelFormat.Format24bppRgb);
        g = Graphics.FromImage(bmp); Setup(g); g.ScaleTransform(scale, scale); devW = W * scale; devH = H * scale;
        return bmp;
    }

    // ---------- shared art ----------
    static void Ocean(Graphics g, double hy, double t, double light)
    {
        using (var br = new LinearGradientBrush(new RectangleF(0, F(hy), W, F(H - hy + 2)), Color.FromArgb(18, 78, 120), Color.FromArgb(1, 5, 16), 90f)) g.FillRectangle(br, 0, F(hy), W, F(H - hy + 2));
        for (int i = 0; i < 9; i++)
        {
            double x = 60 + i * 230 + 40 * Math.Sin(i * 1.7);
            var poly = new[] { new PointF(F(x - 18), F(hy)), new PointF(F(x + 18), F(hy)), new PointF(F(x + 150), H), new PointF(F(x - 50), H) };
            using (var br = new LinearGradientBrush(new RectangleF(0, F(hy), W, F(H - hy)), Color.FromArgb(B(40 * light), 170, 225, 255), Color.FromArgb(0, 170, 225, 255), 90f)) g.FillPolygon(br, poly);
        }
        // surface shimmer
        Line(g, 0, hy, W, hy, Color.FromArgb(170, 225, 255), 3, 0.9);
        Sprite(g, GlowBmp(), W / 2.0, hy, W * 1.4, 60, 0, Color.FromArgb(160, 220, 255), 0.35);
        var r = new Random(21);
        for (int i = 0; i < 160; i++)
        {
            double x = r.NextDouble() * W, y = hy + 10 + r.NextDouble() * (H - hy);
            Color c = r.NextDouble() < 0.5 ? Color.FromArgb(90, 240, 255) : Color.FromArgb(140, 160, 255);
            Glow(g, x, y, 3 + r.NextDouble() * 6, c, 0.35 + 0.4 * r.NextDouble());
        }
    }
    public static void Jelly(Graphics g, double x, double y, double s, Color c, double t, double a = 1)
    {
        Glow(g, x, y, s * 2.6, c, 0.35 * a);
        // tentacles
        for (int k = 0; k < 7; k++)
        {
            double x0 = x - s * 0.55 + k * s * 1.1 / 6;
            var pts = new List<PointF>();
            for (double u = 0; u <= 1.0001; u += 0.05) pts.Add(new PointF(F(x0 + Math.Sin(u * 6 + t * 2 + k) * s * 0.12 * u), F(y + s * 0.05 + u * s * (1.6 + 0.4 * Math.Sin(k * 2.3)))));
            using (var p = new Pen(A(c, 0.55 * a), F(Math.Max(1, s * 0.035)))) g.DrawCurve(p, pts.ToArray());
        }
        using (var path = new GraphicsPath())
        {
            path.AddArc(F(x - s * 0.7), F(y - s * 0.75), F(s * 1.4), F(s * 1.5), 180, 180);
            path.AddBezier(F(x + s * 0.7), F(y), F(x + s * 0.4), F(y + s * 0.15), F(x - s * 0.4), F(y + s * 0.15), F(x - s * 0.7), F(y));
            using (var br = new PathGradientBrush(path) { CenterPoint = new PointF(F(x), F(y - s * 0.25)), CenterColor = A(Color.White, 0.95 * a), SurroundColors = new[] { A(c, 0.55 * a) } }) g.FillPath(br, path);
            using (var p = new Pen(A(Color.White, 0.6 * a), F(Math.Max(1, s * 0.03)))) g.DrawPath(p, path);
        }
    }
    static void RingPlanet(Graphics g, double x, double y, double r, double a = 1)
    {
        using (var p = new Pen(A(Color.FromArgb(230, 200, 150), 0.55 * a), F(r * 0.12))) g.DrawArc(p, F(x - r * 2.1), F(y - r * 0.5), F(r * 4.2), F(r * 1.0), 180, 180);
        using (var path = new GraphicsPath())
        {
            path.AddEllipse(F(x - r), F(y - r), F(2 * r), F(2 * r));
            using (var br = new PathGradientBrush(path) { CenterPoint = new PointF(F(x - r * 0.4), F(y - r * 0.4)), CenterColor = A(Color.FromArgb(255, 225, 180), a), SurroundColors = new[] { A(Color.FromArgb(120, 70, 50), a) } }) g.FillPath(br, path);
        }
        using (var p = new Pen(A(Color.FromArgb(240, 210, 160), 0.85 * a), F(r * 0.12))) g.DrawArc(p, F(x - r * 2.1), F(y - r * 0.5), F(r * 4.2), F(r * 1.0), 0, 180);
    }
    // Big thumbnail text: heavy outline + drop shadow
    static void ThumbText(Graphics g, string s, double size, double x, double y, Color c, double rot = 0, double maxW = 1800)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); if (rot != 0) g.RotateTransform(F(rot));
        var fam = HasDisplay ? Display : Head; var fs = HasDisplay ? FontStyle.Regular : FontStyle.Bold; double sz = HasDisplay ? size * 1.1 : size;
        Txt(g, s, sz, 10, 12, Color.Black, 0.65, 0, fam, fs, size * 0.14, Color.Black, 0, 0, maxW);
        Txt(g, s, sz, 0, 0, c, 1, 0, fam, fs, size * 0.13, Color.Black, 0, 0, maxW);
        g.Restore(st);
    }
    static void BigArrow(Graphics g, double x1, double y1, double x2, double y2, Color c, double w)
    {
        using (var p = new Pen(Color.Black, F(w + 14)) { StartCap = LineCap.Round }) { p.CustomEndCap = new AdjustableArrowCap(2.6f, 2.6f, true); g.DrawLine(p, F(x1), F(y1), F(x2), F(y2)); }
        using (var p = new Pen(c, F(w)) { StartCap = LineCap.Round }) { p.CustomEndCap = new AdjustableArrowCap(2.6f, 2.6f, true); g.DrawLine(p, F(x1), F(y1), F(x2), F(y2)); }
    }

    // ---------- banner 2560x1440 (safe area 1546x423 centre) ----------
    public static void Banner(string path)
    {
        Graphics g; using (var bmp = Canvas(out g))
        {
            double hy = 560;
            Space(g, 3, 0, 0, 1, "violet", 0.55, 1);
            Sprite(g, SpiralBmp(), 1640, 250, 300, 150, -18, Color.FromArgb(255, 240, 225), 0.85);
            RingPlanet(g, 290, 300, 70);
            StarPoint(g, 1180, 175, 7, StarBlue, 1);
            Ocean(g, hy, 3, 1);
            Jelly(g, 250, 820, 70, Color.FromArgb(120, 210, 255), 1.0);
            Jelly(g, 1660, 760, 55, Color.FromArgb(230, 140, 255), 2.0);
            Jelly(g, 1820, 930, 35, Color.FromArgb(120, 255, 220), 3.0);
            // safe-area title (x 380-1540, y 382-699)
            Txt(g, "ABOVE", 104, W / 2.0, 486, Color.White, 1, 0, Head, FontStyle.Bold, 7, Color.FromArgb(5, 8, 20), 12, 0.5);
            Txt(g, "&", 36, W / 2.0, hy - 24, Gold, 1, 0, Serif, FontStyle.Italic, 4, Color.FromArgb(5, 8, 20));
            Txt(g, "BELOW EARTH", 80, W / 2.0, 610, Color.FromArgb(150, 220, 255), 1, 0, Head, FontStyle.Bold, 6, Color.FromArgb(2, 10, 25), 9, 0.5);
            Txt(g, "THE STRANGEST THINGS IN SPACE AND THE DEEP SEA", 22, W / 2.0, 668, Color.FromArgb(230, 235, 245), 1, 0, Head, FontStyle.Regular, 4, Color.FromArgb(2, 10, 25), 4);
            g.Dispose();
            SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), 2560, 1440, path, false);
        }
    }

    // ---------- avatar 800x800 (YouTube shows it as a circle) ----------
    public static void Avatar(string path, int size)
    {
        Graphics g; using (var bmp = Canvas(out g))
        {
            double cx = W / 2.0, cy = H / 2.0, R = 540;
            Space(g, 2, 0, 0, 1, "violet", 0.6, 1);
            Ocean(g, cy + 20, 2, 1);
            StarPoint(g, cx, cy - 210, 16, StarBlue, 1);
            Glow(g, cx, cy - 210, 160, StarBlue, 0.5);
            Jelly(g, cx, cy + 210, 120, Color.FromArgb(110, 220, 255), 1.3);
            Arrow(g, cx - 330, cy - 60, cx - 330, cy - 300, Gold, 26, 1);
            Arrow(g, cx + 330, cy + 100, cx + 330, cy + 340, Color.FromArgb(150, 220, 255), 26, 1);
            Ring(g, cx, cy, R - 12, Gold, 22, 1);
            g.Dispose();
            SaveScaled(bmp, new Rectangle((int)((cx - R) * 2), (int)((cy - R) * 2), (int)(R * 4), (int)(R * 4)), size, size, path, true);
        }
    }

    // ---------- thumbnail variants (1280x720) ----------
    public static void ThumbVariant(string path, int v)
    {
        Graphics g; using (var bmp = Canvas(out g))
        {
            if (v == 4)        // zoom-in reveal: giant star -> magnifier shows a cluster
            {
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(2, 4, 14), Color.FromArgb(10, 16, 48), 35f)) g.FillRectangle(br, 0, 0, W, H);
                Sprite(g, Nebula("violet", Color.FromArgb(110, 70, 200), Color.FromArgb(220, 90, 160), 57, 0.5), W / 2.0, H / 2.0, W * 1.2, H * 1.2, 0, Color.White, 0.55);
                if (starsA == null) Space(g, 0, 0, 0, 1, "teal", 0, 0);
                Sprite(g, starsA, W / 2.0, H / 2.0, 2400, 1400, 0, Color.White, 1);
                // golden arc sweeping through the star
                for (int i = 0; i < 260; i++)
                {
                    double u = i / 259.0, ang = (200 + 95 * u) * Math.PI / 180;
                    double ax = 520 + 1250 * Math.Cos(ang) + 1150, ay = 1650 + 1250 * Math.Sin(ang) - 40;
                    double prof = Math.Pow(Math.Sin(Math.PI * u), 0.5);
                    Glow(g, ax, ay, 46 * prof + 8, Color.FromArgb(255, 150, 60), 0.35 * prof);
                    Glow(g, ax, ay, 14 * prof + 3, Color.FromArgb(255, 230, 160), 0.7 * prof);
                }
                double sx = 520, sy = 560;
                Glow(g, sx, sy, 560, Color.FromArgb(90, 150, 255), 0.55);
                Glow(g, sx, sy, 300, Color.FromArgb(170, 210, 255), 0.85);
                Glow(g, sx, sy, 120, Color.White, 1);
                for (int k = 0; k < 3; k++) Sprite(g, SpikeBmp(), sx, sy, 1500, 34, 30 + 60 * k, Color.FromArgb(210, 230, 255), 0.95);
                Sprite(g, SpikeBmp(), sx, sy, 700, 22, 90, Color.White, 0.7);
                Disc(g, sx, sy, 34, Color.White, 1);
                // magnifier inset
                double ix = 1390, iy = 640, ir = 330, sr = 80;
                double ang0 = Math.Atan2(iy - sy, ix - sx), dd = Math.Sqrt((ix - sx) * (ix - sx) + (iy - sy) * (iy - sy));
                double tA = Math.Asin((ir - sr) / dd);
                using (var cone = new GraphicsPath())
                {
                    double a1 = ang0 + Math.PI / 2 + tA, a2 = ang0 - Math.PI / 2 - tA;
                    cone.AddPolygon(new[] {
                        new PointF(F(sx + sr * Math.Cos(a1)), F(sy + sr * Math.Sin(a1))), new PointF(F(ix + ir * Math.Cos(a1)), F(iy + ir * Math.Sin(a1))),
                        new PointF(F(ix + ir * Math.Cos(a2)), F(iy + ir * Math.Sin(a2))), new PointF(F(sx + sr * Math.Cos(a2)), F(sy + sr * Math.Sin(a2))) });
                    using (var br = new SolidBrush(Color.FromArgb(55, 255, 230, 80))) g.FillPath(br, cone);
                }
                using (var p = new Pen(Color.FromArgb(255, 255, 220, 40), 10f)) g.DrawEllipse(p, F(sx - sr), F(sy - sr), F(2 * sr), F(2 * sr));
                using (var clip = new GraphicsPath())
                {
                    clip.AddEllipse(F(ix - ir), F(iy - ir), F(2 * ir), F(2 * ir));
                    using (var br = new SolidBrush(Color.FromArgb(255, 4, 6, 18))) g.FillPath(br, clip);
                    var st = g.Save(); g.SetClip(clip);
                    Glow(g, ix, iy, 300, Color.FromArgb(255, 200, 120), 0.45);
                    var r = new Random(12);
                    for (int i = 0; i < 1400; i++)
                    {
                        double rr = 250 * Math.Pow(r.NextDouble(), 1.6), an = r.NextDouble() * 6.283;
                        double px = ix + rr * Math.Cos(an), py = iy + rr * Math.Sin(an), sz = 1.5 + 4.5 * Math.Pow(r.NextDouble(), 3);
                        Color c = r.NextDouble() < 0.35 ? Color.FromArgb(170, 205, 255) : Color.FromArgb(255, 230, 170);
                        if (sz > 4) Glow(g, px, py, sz * 3, c, 0.6);
                        Disc(g, px, py, sz, c, 0.95);
                    }
                    g.Restore(st);
                }
                using (var p = new Pen(Color.Black, 26f)) g.DrawEllipse(p, F(ix - ir), F(iy - ir), F(2 * ir), F(2 * ir));
                using (var p = new Pen(Color.FromArgb(255, 255, 220, 40), 16f)) g.DrawEllipse(p, F(ix - ir), F(iy - ir), F(2 * ir), F(2 * ir));
                Vignette(g, 0.8);
                ThumbText(g, "NOT A STAR?", 230, 960, 150, Color.White, -3, 1820);
                // recolour "STAR?" yellow by overdrawing the right part
                var st2 = g.Save(); g.SetClip(new RectangleF(980, 0, 1000, 330));
                ThumbText(g, "NOT A STAR?", 230, 960, 150, Color.FromArgb(255, 215, 40), -3, 1820);
                g.Restore(st2);
            }
            else if (v == 1)        // NOT A STAR?
            {
                double zoom = 3.6, cx = EarX + 150, cy = EarY + 40;
                World(g, 2.0, zoom, cx, cy, new WorldOpt { earA = 1, earSize = 2.6, arcGlow = 1.2, nebA = 0.35, impression = 0 });
                var p = WorldToScreen(EarX, EarY, zoom, cx, cy);
                Glow(g, p.X, p.Y, 300, StarBlue, 0.7); StarPoint(g, p.X, p.Y, 18, StarBlue, 1);
                using (var pen = new Pen(Color.FromArgb(255, 240, 30, 30), 16f)) g.DrawEllipse(pen, p.X - 170, p.Y - 170, 340, 340);
                Vignette(g, 1.0);
                BigArrow(g, 1150, 560, p.X + 200, p.Y + 120, Color.FromArgb(255, 220, 40), 26);
                ThumbText(g, "NOT A", 210, 1430, 690, Color.White, -6);
                ThumbText(g, "STAR?", 290, 1400, 900, Color.FromArgb(255, 215, 40), -6);
            }
            else if (v == 2)   // STAR vs CLUSTER
            {
                Space(g, 2, 0, 0, 1, "violet", 0.5, 1);
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, W / 2, H), Color.FromArgb(120, 20, 60, 160), Color.FromArgb(0, 20, 60, 160), 0f)) g.FillRectangle(br, 0, 0, W / 2, H);
                using (var br = new LinearGradientBrush(new Rectangle(W / 2, 0, W / 2, H), Color.FromArgb(0, 200, 120, 30), Color.FromArgb(120, 200, 120, 30), 0f)) g.FillRectangle(br, W / 2, 0, W / 2, H);
                Glow(g, 480, 470, 360, StarBlue, 0.8); StarPoint(g, 480, 470, 26, StarBlue, 1);
                GlobBall(g, 1440, 470, 190, Color.FromArgb(255, 220, 150), 1, 5, 1600);
                var bolt = new[] { new PointF(1000, 0), new PointF(900, 470), new PointF(1010, 500), new PointF(920, H), new PointF(1060, 520), new PointF(950, 480) };
                using (var br = new SolidBrush(Color.FromArgb(255, 255, 230, 60))) g.FillPolygon(br, bolt);
                using (var pen = new Pen(Color.Black, 6f)) g.DrawPolygon(pen, bolt);
                ThumbText(g, "STAR", 220, 480, 860, StarBlue, -4);
                ThumbText(g, "CLUSTER?", 190, 1440, 860, Color.FromArgb(255, 215, 40), -4, 900);
                ThumbText(g, "12.9 BILLION-YEAR-OLD LIGHT", 70, W / 2.0, 110, Color.White, 0);
            }
            else               // ALREADY DEAD?
            {
                Space(g, 2, 0, 0, 1, "red", 0.6, 1);
                double x = 640, y = 520;
                Glow(g, x, y, 520, Color.FromArgb(255, 120, 80), 0.6);
                Glow(g, x, y, 260, Color.White, 0.9);
                using (var sp = new GraphicsPath())
                {
                    sp.AddEllipse(F(x - 175), F(y - 175), 350, 350);
                    using (var br = new PathGradientBrush(sp) { CenterPoint = new PointF(F(x - 50), F(y - 50)), CenterColor = Color.FromArgb(255, 150, 50, 30), SurroundColors = new[] { Color.FromArgb(255, 35, 8, 8) } }) g.FillPath(br, sp);
                }
                var cracks = new[] {
                    new[] { new PointF(F(x - 20), F(y - 172)), new PointF(F(x + 15), F(y - 70)), new PointF(F(x - 30), F(y + 10)), new PointF(F(x + 25), F(y + 110)), new PointF(F(x - 5), F(y + 172)) },
                    new[] { new PointF(F(x + 15), F(y - 70)), new PointF(F(x + 120), F(y - 40)), new PointF(F(x + 170), F(y - 50)) },
                    new[] { new PointF(F(x - 30), F(y + 10)), new PointF(F(x - 140), F(y + 60)), new PointF(F(x - 172), F(y + 40)) },
                    new[] { new PointF(F(x + 25), F(y + 110)), new PointF(F(x + 110), F(y + 125)) } };
                foreach (var cr in cracks)
                {
                    using (var pen = new Pen(Color.FromArgb(110, 255, 140, 40), 26f) { LineJoin = LineJoin.Round }) g.DrawLines(pen, cr);
                    using (var pen = new Pen(Color.FromArgb(255, 255, 220, 120), 9f) { LineJoin = LineJoin.Round }) g.DrawLines(pen, cr);
                }
                Ring(g, x, y, 330, Color.FromArgb(255, 200, 160), 8, 0.6, DashStyle.Dash);
                Vignette(g, 1.0);
                ThumbText(g, "ALREADY", 190, 1390, 400, Color.White, -5, 980);
                ThumbText(g, "DEAD?", 300, 1390, 660, Color.FromArgb(255, 70, 50), -5, 980);
                ThumbText(g, "WE'RE SEEING ITS GHOST", 64, 1390, 870, Color.FromArgb(255, 215, 40), -5, 980);
            }
            g.Dispose();
            SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), 1280, 720, path, false);
        }
    }
}
