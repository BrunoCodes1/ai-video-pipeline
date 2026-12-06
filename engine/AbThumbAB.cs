using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// A/B challenger thumbnails for the older videos (1280x720). One huge subject, one threat or feeling, 2-3 words.
public static partial class Ab
{
    static readonly Color AbYel = Color.FromArgb(255, 215, 40), AbRed = Color.FromArgb(255, 52, 40);

    static void AbBg(Graphics g, Color top, Color bottom)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, 1280, 721), top, bottom, 90f)) g.FillRectangle(br, 0, 0, 1280, 720);
    }
    static void AbSpecks(Graphics g, int seed, int n, double a)
    {
        var r = new Random(seed);
        for (int i = 0; i < n; i++) Disc(g, r.NextDouble() * 1280, r.NextDouble() * 720, 0.6 + 2.2 * Math.Pow(r.NextDouble(), 3), Color.FromArgb(215, 230, 245), a * (0.3 + 0.7 * r.NextDouble()));
    }

    public static void ThumbAB(string path, string id)
    {
        W = 1920; H = 1080;
        Graphics g; using (var bmp = Canvas(out g))
        {
            g.ScaleTransform(F(W / 1280.0), F(W / 1280.0));
            if (id == "shark_eye")
            {   // nose to nose with the eye
                AbBg(g, Color.FromArgb(8, 30, 46), Color.FromArgb(0, 4, 10));
                double len = 7600;
                Shark(g, 900 - 405 * len / 1000, 350 + 30 * len / 1000, len, 0, 0.4, new SharkOpt { eye = 0.55, pale = 0.35 });
                SoftEllipse(g, 120, 360, 640, 560, Color.Black, 1);
                AbSpecks(g, 4, 130, 0.5);
                ThumbText(g, "IN ITS", 170, 330, 260, Color.White, -3, 560);
                ThumbText(g, "EYE", 270, 320, 490, AbYel, -3, 560);
            }
            else if (id == "shark_diver")
            {   // something enormous and ancient behind a tiny diver
                AbBg(g, Color.FromArgb(18, 78, 112), Color.FromArgb(0, 6, 14));
                SmoothGlow(g, 720, 0, 620, Color.FromArgb(150, 215, 245), 0.55);
                Shark(g, 450, 440, 1180, 6, 0.4, new SharkOpt { eye = 1.0, pale = 0.5 });
                LoneDiver(g, 1140, 480, 1.25, -14);
                SoftEllipse(g, 1135, 425, 120, 120, Color.FromArgb(200, 235, 255), 0.35);
                AbSpecks(g, 6, 150, 0.45);
                ThumbText(g, "OLDER THAN", 120, 400, 100, Color.White, -2, 720);
                ThumbText(g, "AMERICA", 170, 400, 250, AbYel, -2, 720);
            }
            else if (id == "neutron_stretch")
            {   // pulled into a thread
                AbBg(g, Color.FromArgb(10, 8, 30), Color.FromArgb(2, 2, 8));
                AbSpecks(g, 9, 260, 0.8);
                SmoothGlow(g, 1010, 900, 760, Color.FromArgb(120, 190, 255), 0.9);
                Disc(g, 1010, 980, 450, Color.FromArgb(215, 238, 255), 1);
                SmoothGlow(g, 1010, 830, 380, Color.White, 0.9);
                var st = g.Save(); g.TranslateTransform(930, 70); g.RotateTransform(-9); g.ScaleTransform(0.72f, 2.05f);
                AstronautPanic(g, 0, 235, 245, 0);
                g.Restore(st);
                for (int i = 0; i < 26; i++) { var r = new Random(i + 3); double x = 700 + r.NextDouble() * 520, y = 40 + r.NextDouble() * 420; Line(g, x, y, x + (1010 - x) * 0.16, y + (980 - y) * 0.16, Color.FromArgb(185, 220, 255), 2 + 3 * r.NextDouble(), 0.55); }
                ThumbText(g, "STRETCHED", 140, 360, 250, Color.White, -3, 640);
                ThumbText(g, "ALIVE", 220, 360, 450, AbRed, -3, 640);
            }
            else if (id == "neutron_face")
            {   // the face, filling the frame, lit by what it is falling into
                AbBg(g, Color.FromArgb(12, 14, 44), Color.FromArgb(2, 2, 8));
                AbSpecks(g, 11, 220, 0.8);
                SmoothGlow(g, -40, 360, 820, Color.FromArgb(140, 200, 255), 0.95);
                Disc(g, -330, 360, 480, Color.FromArgb(226, 242, 255), 1);
                AstronautPanic(g, 840, 1585, 1500, -7);
                ThumbText(g, "NO", 220, 255, 235, Color.White, -4, 420);
                ThumbText(g, "ESCAPE", 170, 270, 460, AbYel, -4, 480);
            }
            else if (id == "ocean_behind")
            {   // the diver has not turned around yet
                AbBg(g, Color.FromArgb(4, 30, 48), Color.FromArgb(0, 1, 4));
                SoftEllipse(g, 470, 420, 640, 460, Color.FromArgb(70, 160, 185), 0.75);
                var lp = AnglerLure(480, 450, 1040, 1, 0.5);
                SoftEllipse(g, lp.X, lp.Y, 540, 480, Color.FromArgb(120, 200, 235), 0.45);
                Angler(g, 480, 450, 1040, 1, 0.5, 1.0, 1.0, Color.FromArgb(2, 10, 20), 1, 1.2);
                AngryEye(g, 636, 275, 36, 1);
                AstronautPanic(g, 1120, 640, 300, 12);
                AbSpecks(g, 13, 160, 0.45);
                ThumbText(g, "BEHIND YOU", 150, 500, 90, AbYel, -2, 860);
            }
            else if (id == "ocean_crack")
            {   // the visor giving way
                AbBg(g, Color.FromArgb(2, 16, 28), Color.FromArgb(0, 1, 3));
                AbSpecks(g, 17, 200, 0.5);
                SoftEllipse(g, 880, 360, 620, 520, Color.FromArgb(40, 130, 170), 0.55);
                AstronautPanic(g, 880, 1585, 1500, 5);
                var r = new Random(12); double cx = 1040, cy = 235;
                for (int k = 0; k < 11; k++)
                {
                    double an = k * 0.571 + r.NextDouble() * 0.3, x = cx, y = cy;
                    for (int s = 0; s < 4; s++) { double nx = x + Math.Cos(an) * (30 + 34 * r.NextDouble()), ny = y + Math.Sin(an) * (30 + 34 * r.NextDouble()); Line(g, x, y, nx, ny, Color.White, 7 - s * 1.5, 0.95); x = nx; y = ny; an += (r.NextDouble() - 0.5) * 0.9; }
                }
                ThumbText(g, "11 KM", 210, 285, 255, Color.White, -3, 480);
                ThumbText(g, "DOWN", 210, 285, 475, AbRed, -3, 480);
            }
            else if (id == "star_million")
            {   // one star that breaks into thousands
                AbBg(g, Color.FromArgb(14, 10, 40), Color.FromArgb(2, 2, 10));
                AbSpecks(g, 19, 240, 0.7);
                double cx = 850, cy = 400;
                SmoothGlow(g, cx, cy, 520, Color.FromArgb(255, 180, 80), 0.55);
                var st = g.Save(); g.SetClip(new RectangleF(0, 0, F(cx), 720), CombineMode.Intersect);
                SmoothGlow(g, cx, cy, 340, Color.FromArgb(180, 215, 255), 0.95); Disc(g, cx, cy, 185, Color.FromArgb(236, 246, 255), 1);
                g.Restore(st);
                var r = new Random(7);
                for (int i = 0; i < 1100; i++)
                {
                    double an = -Math.PI / 2 + Math.PI * r.NextDouble(), d = 300 * Math.Pow(r.NextDouble(), 0.65), x = cx + Math.Cos(an) * d, y = cy + Math.Sin(an) * d, s = 1.5 + 6 * Math.Pow(r.NextDouble(), 3);
                    if (s > 4.5) SmoothGlow(g, x, y, s * 3, Color.FromArgb(255, 200, 110), 0.6);
                    Disc(g, x, y, s, r.NextDouble() < 0.6 ? Color.FromArgb(255, 228, 150) : Color.White, 1);
                }
                Line(g, cx, 130, cx, 670, AbRed, 9, 1);
                ThumbText(g, "1 STAR?", 150, 330, 130, Color.White, -3, 600);
                ThumbText(g, "OR 1,000?", 140, 340, 600, AbYel, -3, 620);
            }
            else if (id == "star_gone")
            {   // you are looking at something that is no longer there
                AbBg(g, Color.FromArgb(30, 6, 12), Color.FromArgb(2, 1, 4));
                AbSpecks(g, 23, 260, 0.7);
                double cx = 900, cy = 360;
                SmoothGlow(g, cx, cy, 500, Color.FromArgb(255, 90, 40), 0.7);
                Disc(g, cx, cy, 250, Color.FromArgb(255, 170, 90), 1);
                SmoothGlow(g, cx - 60, cy - 60, 220, Color.FromArgb(255, 245, 200), 0.95);
                var r = new Random(31);
                for (int i = 0; i < 520; i++)
                {   // the right side crumbling away
                    double x = cx + 40 + 330 * Math.Pow(r.NextDouble(), 0.8), y = cy + (r.NextDouble() - 0.5) * 540, k = C01((x - cx - 40) / 330), s = 4 + 26 * (1 - k) * r.NextDouble();
                    using (var br = new SolidBrush(Color.FromArgb(20, 5, 10))) g.FillRectangle(br, F(x), F(y), F(s), F(s));
                    if (i % 3 == 0) Disc(g, x + 70 * k, y - 30 * k, 2 + 5 * r.NextDouble(), Color.FromArgb(255, 150, 70), 1 - 0.6 * k);
                }
                Astronaut(g, 590, 690, 150, Color.White, Color.White);
                ThumbText(g, "IT'S", 170, 290, 170, Color.White, -3, 460);
                ThumbText(g, "GONE", 240, 300, 380, AbRed, -3, 500);
            }
            g.Dispose();
            SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), 1280, 720, path, false);
        }
    }
}
