using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 02 thumbnails (1280x720). Lead with the creature's face/eye.
public static partial class Ab
{
    static void ShipSil(Graphics g, double x, double y, double s, Color c, double a)
    {
        using (var br = new SolidBrush(A(c, a)))
        {
            g.FillPolygon(br, new[] { new PointF(F(x - 120 * s), F(y)), new PointF(F(x + 120 * s), F(y)), new PointF(F(x + 95 * s), F(y + 30 * s)), new PointF(F(x - 95 * s), F(y + 30 * s)) });
            g.FillRectangle(br, F(x - 4 * s), F(y - 160 * s), F(8 * s), F(160 * s));
            g.FillRectangle(br, F(x - 70 * s), F(y - 120 * s), F(6 * s), F(120 * s));
            g.FillPolygon(br, new[] { new PointF(F(x + 6 * s), F(y - 150 * s)), new PointF(F(x + 85 * s), F(y - 40 * s)), new PointF(F(x + 6 * s), F(y - 40 * s)) });
            g.FillPolygon(br, new[] { new PointF(F(x - 64 * s), F(y - 110 * s)), new PointF(F(x - 10 * s), F(y - 30 * s)), new PointF(F(x - 64 * s), F(y - 30 * s)) });
        }
    }
    public static void ThumbShark(string path, int v)
    {
        Graphics g; using (var bmp = Canvas(out g))
        {
            if (v == 1)   // 400 YEARS OLD: huge head rising, tiny old ship on the surface
            {
                DeepBg(g, 3, 0.75, 0.9, 1);
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, 150), Color.FromArgb(90, 150, 190), Color.FromArgb(0, 90, 150, 190), 90f)) g.FillRectangle(br, 0, 0, W, 150);
                ShipSil(g, 1500, 60, 0.55, Color.FromArgb(10, 20, 30), 0.95);
                double len = 3600, rot = -14; var e0 = SharkEye(0, 0, len, rot);
                double sx = 560 - e0.X, sy = 470 - e0.Y;
                Glow(g, 560, 420, 700, Color.FromArgb(90, 150, 190), 0.35);
                Shark(g, sx, sy, len, rot, 1.2, new SharkOpt { pale = 0.35, eye = 1.6 });
                Glow(g, 560, 470, 160, Cold, 0.7);
                using (var br = new LinearGradientBrush(new Rectangle(0, 560, W, 520), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(230, 0, 2, 8), 90f)) g.FillRectangle(br, 0, 560, W, 520);
                Vignette(g, 1.0);
                ThumbText(g, "400", 330, 1380, 470, Color.FromArgb(255, 215, 40), -4, 900);
                ThumbText(g, "YEARS OLD", 150, 1380, 690, Color.White, -4, 900);
            }
            else if (v == 2)  // STILL ALIVE? giant eye
            {
                DeepBg(g, 3, 1, 0, 1);
                double len = 5200; var e = SharkEye(0, 0, len, 8);
                Glow(g, 560, 420, 600, Color.FromArgb(60, 110, 150), 0.4);
                Shark(g, 520 - e.X, 380 - e.Y, len, 8, 0.6, new SharkOpt { pale = 0.3, eye = 1.8 });
                Glow(g, 520, 380, 200, Cold, 0.7);
                using (var br = new LinearGradientBrush(new Rectangle(0, 650, W, 430), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(220, 0, 2, 8), 90f)) g.FillRectangle(br, 0, 650, W, 430);
                Vignette(g, 1);
                ThumbText(g, "STILL", 190, 1450, 330, Color.White, -4, 820);
                ThumbText(g, "ALIVE?", 230, 1450, 560, Color.FromArgb(255, 215, 40), -4, 820);
                ThumbText(g, "SINCE BEFORE 1776", 64, 1450, 760, Cold, -4, 820);
            }
            else              // SAME SHARK: 1700s ship above, modern sub below, one shark
            {
                DeepBg(g, 3, 0.8, 0.6, 1);
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, 140), Color.FromArgb(120, 170, 200), Color.FromArgb(0, 120, 170, 200), 90f)) g.FillRectangle(br, 0, 0, W, 140);
                ShipSil(g, 330, 70, 0.6, Color.FromArgb(10, 20, 30), 0.95);
                Txt(g, "1700s", 60, 330, 180, Color.White, 1, 0, Head, FontStyle.Bold, 8, Color.Black);
                using (var br = new SolidBrush(Color.FromArgb(230, 230, 190, 60)))
                {
                    g.FillEllipse(br, 1380, 230, 380, 110); g.FillRectangle(br, 1530, 190, 70, 60);
                }
                Txt(g, "TODAY", 60, 1570, 400, Color.White, 1, 0, Head, FontStyle.Bold, 8, Color.Black);
                Shark(g, 900, 690, 1800, -4, 2.0, new SharkOpt { pale = 0.75, eye = 1.4 });
                Vignette(g, 0.8);
                ThumbText(g, "SAME SHARK", 200, W / 2.0, 960, Color.FromArgb(255, 215, 40), -2, 1700);
            }
            g.Dispose();
            SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), 1280, 720, path, false);
        }
    }
}
