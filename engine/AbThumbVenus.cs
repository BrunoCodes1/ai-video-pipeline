using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 05 thumbnails, drawn in a 1280x720 space.
public static partial class Ab
{
    public static void ThumbVenus(string path, int v)
    {
        Graphics g; using (var bmp = Canvas(out g))
        {
            g.ScaleTransform(F(W / 1280.0), F(W / 1280.0));
            Color yel = Color.FromArgb(255, 215, 40), red = Color.FromArgb(255, 52, 40);
            var r = new Random(9);
            diverNoFins = true;
            if (v == 1)   // falling head-first into the furnace
            {
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, 1280, 721), Color.Black, Color.Black, 90f))
                {
                    br.InterpolationColors = new ColorBlend(4) { Colors = new[] { Color.FromArgb(34, 6, 2), Color.FromArgb(150, 44, 6), Color.FromArgb(255, 140, 24), Color.FromArgb(255, 226, 120) }, Positions = new[] { 0f, 0.4f, 0.78f, 1f } };
                    g.FillRectangle(br, 0, 0, 1280, 720);
                }
                for (int i = 0; i < 70; i++)   // boiling cloud sea
                {
                    double x = r.NextDouble() * 1380 - 50, y = 430 + 320 * r.NextDouble(), s = 60 + 190 * r.NextDouble();
                    SoftEllipse(g, x, y + s * 0.18, s * 1.5, s * 0.55, Color.FromArgb(110, 28, 4), 0.75);
                    SoftEllipse(g, x - 10, y - s * 0.06, s * 1.1, s * 0.4, Color.FromArgb(255, 168, 56), 0.65);
                }
                SoftEllipse(g, 880, 690, 520, 260, Color.FromArgb(255, 244, 190), 1);
                for (int i = 0; i < 90; i++) { double x = r.NextDouble() * 1280, y = r.NextDouble() * 600, l = 30 + 130 * r.NextDouble(); Line(g, x, y, x + (x - 880) * 0.03, y - l, Color.FromArgb(255, 200, 120), 1.5 + 3 * r.NextDouble(), 0.15 + 0.4 * r.NextDouble()); }
                SoftEllipse(g, 880, 330, 270, 300, Color.FromArgb(16, 3, 0), 0.8);
                LoneDiver(g, 880, 430, 1.25, 193);
                SoftEllipse(g, 880, 480, 190, 130, Color.FromArgb(255, 150, 40), 0.55);
                for (int i = 0; i < 40; i++) { double x = 880 + (r.NextDouble() - 0.5) * 260, y = 330 - r.NextDouble() * 260; Disc(g, x, y, 2 + 5 * r.NextDouble(), Color.FromArgb(255, 180, 70), 0.9); }
                ThumbText(g, "IT MELTS", 150, 340, 140, Color.White, -3, 580);
                ThumbText(g, "LEAD", 260, 330, 340, yel, -3, 560);
            }
            else          // something from Earth is still down there
            {
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, 1280, 721), Color.FromArgb(28, 8, 2), Color.FromArgb(120, 44, 8), 90f)) g.FillRectangle(br, 0, 0, 1280, 720);
                SoftEllipse(g, 790, 400, 640, 380, Color.FromArgb(255, 112, 30), 0.6);
                Ridge(g, 520, 150, 1, 5, 40, Color.FromArgb(58, 22, 8), 1, 0);
                var st = g.Save(); g.ScaleTransform(F(1280.0 / W), F(720.0 / H)); VenusGround(g, 0, 500 * H / 720.0, 0.3, 0.8); g.Restore(st);
                Venera(g, 800, 420, 1.45, 0.22, 1);
                // the camera ports, still catching your light
                foreach (var cx in new[] { -50.0, 52.0 })
                {
                    double ex = 800 + cx * 1.45, ey = 420 + 20 * 1.45;
                    SoftEllipse(g, ex, ey, 120, 100, Color.FromArgb(255, 70, 30), 0.85);
                    Disc(g, ex, ey, 22, Color.FromArgb(255, 226, 120), 1); Disc(g, ex, ey, 9, Color.FromArgb(120, 10, 0), 1); Disc(g, ex - 8, ey - 8, 5, Color.White, 1);
                }
                for (int i = 0; i < 130; i++) Disc(g, r.NextDouble() * 1280, r.NextDouble() * 720, 0.8 + 2.4 * Math.Pow(r.NextDouble(), 3), Color.FromArgb(255, 190, 120), 0.2 + 0.4 * r.NextDouble());
                Beam(g, 252, 480, 700, 430, 190, 0.85);
                LoneDiver(g, 230, 500, 0.8, 8);
                EdgeDark(g, 170);
                ThumbText(g, "STILL", 175, 400, 105, Color.White, -2, 420);
                ThumbText(g, "THERE", 175, 850, 92, red, -2, 440);
            }
            g.Dispose();
            SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), 1280, 720, path, false);
        }
    }
}
