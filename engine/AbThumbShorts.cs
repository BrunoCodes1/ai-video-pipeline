using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Vertical (1080x1920) thumbnails for the Shorts. Key content stays between y = 250 and 1650.
public static partial class Ab
{
    static readonly Color TsY = Color.FromArgb(255, 215, 40), TsR = Color.FromArgb(255, 52, 40);

    static void Head2(Graphics g, string a, double sa, string b, double sb, Color cb, double y)
    {
        ThumbText(g, a, sa, 540, y, Color.White, -3, 940);
        ThumbText(g, b, sb, 540, y + sa * 0.5 + sb * 0.56, cb, -3, 980);
    }
    static void Shade(Graphics g, double top, double bottom)
    {
        if (top > 0) using (var br = new LinearGradientBrush(new RectangleF(0, -1, 1080, 702), Color.FromArgb(B(235 * top), 0, 0, 0), Color.FromArgb(0, 0, 0, 0), 90f)) g.FillRectangle(br, 0, 0, 1080, 700);
        if (bottom > 0) using (var br = new LinearGradientBrush(new RectangleF(0, 1219, 1080, 702), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(B(235 * bottom), 0, 0, 0), 90f)) g.FillRectangle(br, 0, 1220, 1080, 700);
    }

    // extreme close-up of an ancient Greenland shark: scarred skin, a huge cloudy eye, the parasite that hangs from it
    static void SharkEyeCloseUp(Graphics g, double x, double y)
    {
        var r = new Random(41);
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, 1080, 1921), Color.FromArgb(24, 40, 52), Color.FromArgb(10, 16, 22), 90f))
        {
            br.InterpolationColors = new ColorBlend(3) { Colors = new[] { Color.FromArgb(16, 30, 42), Color.FromArgb(78, 92, 100), Color.FromArgb(9, 15, 20) }, Positions = new[] { 0f, 0.52f, 1f } };
            g.FillRectangle(br, 0, 0, 1080, 1920);
        }
        // mottled, pitted skin
        for (int i = 0; i < 2600; i++)
        {
            double px = r.NextDouble() * 1080, py = r.NextDouble() * 1920, s = 2 + 15 * Math.Pow(r.NextDouble(), 3);
            Disc(g, px, py, s, r.NextDouble() < 0.5 ? Color.FromArgb(10, 16, 22) : Color.FromArgb(150, 164, 170), 0.10 + 0.20 * r.NextDouble());
        }
        // old scars
        for (int i = 0; i < 16; i++)
        {
            double px = r.NextDouble() * 1080, py = 520 + r.NextDouble() * 1000, l = 80 + 200 * r.NextDouble(), an = -0.6 + r.NextDouble() * 1.2;
            using (var pen = new Pen(Color.FromArgb(80, 196, 206, 208), F(2 + 4 * r.NextDouble())) { StartCap = LineCap.Triangle, EndCap = LineCap.Triangle }) g.DrawBezier(pen, F(px), F(py), F(px + l * 0.3), F(py + l * an * 0.2), F(px + l * 0.7), F(py + l * an), F(px + l), F(py + l * an * 0.8));
        }
        // folds of skin ringing the eye
        for (int k = 5; k >= 1; k--)
        {
            double rx = 330 + k * 46, ry = 270 + k * 44;
            using (var pen = new Pen(Color.FromArgb(150 - k * 18, 6, 10, 14), F(26 - k * 3))) { g.DrawArc(pen, F(x - rx), F(y - ry), F(2 * rx), F(2 * ry), 195 + k * 4, 150 - k * 8); g.DrawArc(pen, F(x - rx), F(y - ry), F(2 * rx), F(2 * ry), 18 + k * 5, 140 - k * 9); }
            using (var pen = new Pen(Color.FromArgb(70 - k * 10, 190, 205, 212), 4)) g.DrawArc(pen, F(x - rx), F(y - ry + 18), F(2 * rx), F(2 * ry), 200 + k * 4, 140 - k * 8);
        }
        SoftEllipse(g, x, y, 560, 500, Color.FromArgb(120, 220, 255), 0.4);
        // socket and eyeball
        using (var br = new SolidBrush(Color.FromArgb(4, 8, 12))) g.FillEllipse(br, F(x - 340), F(y - 300), 680, 600);
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(F(x - 300), F(y - 268), 600, 536);
            using (var pg = new PathGradientBrush(p) { CenterPoint = new PointF(F(x - 50), F(y - 40)), CenterColor = Color.FromArgb(236, 250, 255), SurroundColors = new[] { Color.FromArgb(20, 52, 72) } })
            { pg.Blend = new Blend { Positions = new[] { 0f, 0.35f, 1f }, Factors = new[] { 0f, 0.65f, 1f } }; g.FillPath(pg, p); }
        }
        // iris fibres, pupil clouded over
        for (int i = 0; i < 220; i++)
        {
            double an = r.NextDouble() * 6.283, r0 = 70 + 40 * r.NextDouble(), r1 = r0 + 50 + 100 * r.NextDouble();
            Line(g, x + Math.Cos(an) * r0, y + Math.Sin(an) * r0 * 0.94, x + Math.Cos(an) * r1, y + Math.Sin(an) * r1 * 0.94, r.NextDouble() < 0.5 ? Color.FromArgb(120, 200, 225) : Color.FromArgb(30, 80, 105), 3, 0.45);
        }
        using (var br = new SolidBrush(Color.FromArgb(255, 1, 6, 10))) g.FillEllipse(br, F(x - 62), F(y - 150), 124, 300);
        SoftEllipse(g, x + 20, y + 10, 170, 150, Color.FromArgb(210, 235, 245), 0.2);   // the cloudy film
        // heavy upper lid
        using (var lid = new GraphicsPath())
        {
            lid.AddBezier(F(x - 345), F(y - 100), F(x - 260), F(y - 380), F(x + 240), F(y - 360), F(x + 345), F(y + 20));
            lid.AddBezier(F(x + 345), F(y + 20), F(x + 150), F(y - 60), F(x - 120), F(y - 190), F(x - 345), F(y - 100));
            using (var br = new SolidBrush(Color.FromArgb(52, 66, 76))) g.FillPath(br, lid);
            using (var pen = new Pen(Color.FromArgb(8, 12, 16), 10)) g.DrawPath(pen, lid);
        }
        // wet highlights
        Disc(g, x - 130, y - 96, 36, Color.White, 0.95); Disc(g, x - 70, y - 128, 14, Color.White, 0.9);
        // the parasite: anchored in the eye, trailing two pale egg strings
        double ax = x + 96, ay = y + 36;
        SoftEllipse(g, ax, ay, 90, 90, Color.FromArgb(255, 90, 70), 0.7);
        using (var br = new SolidBrush(Color.FromArgb(240, 226, 205))) { g.FillEllipse(br, F(ax - 22), F(ay - 14), 52, 120); g.FillEllipse(br, F(ax - 12), F(ay - 30), 30, 40); }
        for (int side = -1; side <= 1; side += 2)
            using (var pen = new Pen(Color.FromArgb(238, 214, 190), 19) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawBezier(pen, F(ax + side * 8), F(ay + 96), F(ax + side * 90), F(ay + 220), F(ax - side * 40), F(ay + 330), F(ax + side * 56), F(ay + 450));
        // the edge of its mouth below
        double my = 1480;
        using (var mouth = new GraphicsPath())
        {
            mouth.AddBezier(-40, F(my + 110), 260, F(my - 40), 700, F(my - 30), 1120, F(my + 40));
            mouth.AddBezier(1120, F(my + 40), 800, F(my + 200), 300, F(my + 230), -40, F(my + 110));
            using (var br = new SolidBrush(Color.FromArgb(10, 3, 5))) g.FillPath(br, mouth);
        }
        for (int i = 0; i < 17; i++)
        {
            double u = (i + 0.5) / 17.0, bx = Mix(20, 1060, u), by = my + 100 - 120 * Math.Sin(Math.PI * Math.Min(1, u * 1.06)) + 40 * u * u;
            using (var br = new SolidBrush(Color.FromArgb(226, 220, 200))) g.FillPolygon(br, new[] { new PointF(F(bx - 24), F(by)), new PointF(F(bx + 24), F(by)), new PointF(F(bx + 4), F(by + 62 + 24 * (i % 2))) });
        }
    }

    public static void ThumbShort(string path, string id)
    {
        W = 1080; H = 1920; diverNoFins = false; fangHot = true;
        Graphics g; using (var bmp = Canvas(out g))
        {
            var r = new Random(12);
            if (id == "ocean")
            {
                using (var br = new SolidBrush(Color.FromArgb(0, 3, 7))) g.FillRectangle(br, 0, 0, W, H);
                SoftEllipse(g, 540, 1000, 900, 950, Color.FromArgb(40, 105, 125), 0.55);
                for (int i = 0; i < 220; i++) Disc(g, r.NextDouble() * W, r.NextDouble() * H, 1 + 3.5 * Math.Pow(r.NextDouble(), 3), Color.FromArgb(180, 210, 220), 0.15 + 0.4 * r.NextDouble());
                SoftEllipse(g, 540, 1180, 520, 330, Color.FromArgb(160, 24, 30), 0.8);
                PointF L = new PointF(40, 1230), R = new PointF(1040, 1230), up = new PointF(540, 750), dn = new PointF(540, 1860);
                for (int i = 1; i < 18; i++) { double u = i / 18.0, vis = Math.Pow(Math.Sin(Math.PI * u), 0.5); var p = Quad(L, up, R, u); double len = (i % 4 == 1 ? 300 : i % 2 == 0 ? 170 : 100) * (0.5 + 0.5 * vis); Fang(g, p.X, p.Y, p.X + (540 - p.X) * 0.07, p.Y + len, 20 + len * 0.1, vis); }
                for (int i = 1; i < 16; i++) { double u = i / 16.0, vis = Math.Pow(Math.Sin(Math.PI * u), 0.5); var p = Quad(L, dn, R, u); double len = (i % 4 == 2 ? 280 : i % 2 == 0 ? 170 : 100) * (0.5 + 0.5 * vis); Fang(g, p.X, p.Y, p.X + (540 - p.X) * 0.06, p.Y - len, 20 + len * 0.1, vis); }
                AngryEye(g, 270, 800, 82, -1); AngryEye(g, 810, 800, 82, 1);
                SoftEllipse(g, 540, 1300, 230, 260, Color.FromArgb(200, 235, 250), 0.55);
                LoneDiver(g, 540, 1250, 1.15, 0);
                Shade(g, 0.8, 0.5);
                Head2(g, "WHAT'S", 190, "DOWN THERE?", 190, TsR, 310);
            }
            else if (id == "neutron")
            {
                var LC = NewLens(3.25, 0); LC.fovDeg = 96; LC.pitch = 0.9; LC.yaw = 0.15; LC.skyGain = 3.6; LC.starGain = 0.95; LC.res = 2; LC.skyLon0 = 1.6;
                LensRender(g, LC);
                SoftEllipse(g, 540, 1750, 1000, 700, Color.FromArgb(190, 225, 255), 0.6);
                StarTunnel(g, 0, 3000, 0.85, 540, 1700, 3);
                SoftEllipse(g, 540, 1120, 520, 560, Color.FromArgb(6, 12, 30), 0.8);
                AstronautPanic(g, 540, 1520, 780, 20);
                Wrench(g, 860, 720, 230, -35);
                Shade(g, 0.85, 0.2);
                Head2(g, "NO WAY", 220, "BACK", 330, TsY, 300);
            }
            else if (id == "shark")
            {
                SharkEyeCloseUp(g, 540, 1055);
                Shade(g, 0.92, 0.85);
                Head2(g, "400 YEARS", 215, "OLD", 255, TsR, 270);
                ThumbText(g, "STILL WATCHING", 125, 540, 1725, TsY, -2, 980);
            }
            else if (id == "star")
            {
                Space(g, 4, 0, 0, 1.2, "deep", 0.8, 1);
                SoftEllipse(g, 540, 1080, 760, 260, Color.FromArgb(255, 150, 70), 0.75);
                SoftEllipse(g, 540, 1080, 420, 420, Color.FromArgb(150, 200, 255), 0.9);
                BigStar(g, 540, 1080, 74, Color.FromArgb(200, 225, 255), 1, 2);
                using (var pen = new Pen(TsR, 20)) g.DrawEllipse(pen, 540 - 250, 1080 - 250, 500, 500);
                Arrow(g, 900, 1560, 740, 1320, TsR, 28, 1);
                Shade(g, 0.8, 0.6);
                Head2(g, "THIS IS NOT", 170, "A STAR?", 260, TsY, 340);
                ThumbText(g, "12.9 BILLION YEARS AGO", 74, 540, 1640, Color.White, -2, 940);
            }
            else if (id == "venus")
            {
                VenusSky(g, 3, new VView { h = 0, sink = 0.02, wind = 0.1 });
                var st = g.Save(); VenusGround(g, 3, 1080, 0.3, 0.9); g.Restore(st);
                SoftEllipse(g, 540, 1020, 700, 640, Color.FromArgb(255, 112, 30), 0.6);
                Blurred(g, 3, 1, g2 => Venera(g2, 540, 1060, 2.35, 0.14, 1));
                foreach (var cx in new[] { -50.0, 52.0 }) { double ex = 540 + cx * 2.35, ey = 1060 + 20 * 2.35; SoftEllipse(g, ex, ey, 200, 170, Color.FromArgb(255, 70, 30), 0.9); Disc(g, ex, ey, 36, Color.FromArgb(255, 226, 120), 1); Disc(g, ex, ey, 14, Color.FromArgb(120, 10, 0), 1); Disc(g, ex - 13, ey - 13, 8, Color.White, 1); }
                Shade(g, 0.9, 0.8);
                Head2(g, "STILL", 260, "THERE?", 290, TsR, 280);
                ThumbText(g, "ON VENUS", 130, 540, 1580, TsY, -2, 900);
            }
            else if (id == "back")
            {
                var LC = NewLens(26, 0); double angR = Math.Asin(Math.Min(1, 3.58 * Math.Sqrt(1 - 1 / 26.0) / 26.0));
                LC.fovDeg = 2 * Math.Atan(Math.Tan(angR) * 540 / 420) * 180 / Math.PI; LC.starSpin = 0.4; LC.res = 2; LC.pitch = angR * 0.45;
                LensRender(g, LC);
                SoftEllipse(g, 540, 1150, 700, 700, Color.FromArgb(120, 180, 255), 0.35);
                using (var pen = new Pen(TsY, 18)) g.DrawEllipse(pen, 190, 730, 180, 180);
                Arrow(g, 110, 1480, 235, 935, TsY, 28, 1);
                Shade(g, 0.8, 0.8);
                Head2(g, "YOU CAN SEE", 170, "ITS BACK", 250, TsY, 270);
                ThumbText(g, "WHILE FACING IT", 100, 540, 1580, Color.White, -2, 940);
            }
            else if (id == "scream")
            {
                Dusk(g); Crowd(g, 2.0, 0.3, 1, false, false);
                SoftEllipse(g, 540, 1150, 720, 760, Color.FromArgb(255, 70, 40), 0.75);
                for (int i = 0; i < 5; i++) Ring(g, 540, 1180, 430 + 150 * i, Color.White, 26 - 4 * i, 0.85 - 0.15 * i);
                Flying(g, 1.3, 0.35, 34);
                Person(g, 540, 1200, 385, You, 1, 0.1, 1, false);
                Shade(g, 0.85, 0.3);
                Head2(g, "8 BILLION", 230, "SCREAM", 300, TsY, 280);
            }
            else if (id == "moon")
            {
                NightSky8(g, 1, 0.5); Moon8(g, 540, 820, 600, 1); City8(g, 1560, 1, 0); Person(g, 540, 1470, 270, You, 1, 1, 0, true);
                Shade(g, 0.8, 0.2);
                Head2(g, "MOON", 330, "FALLING", 300, TsY, 270);
            }
            else // marsh
            {
                var LC = NewLens(11, 0); LC.fovDeg = 62; LC.pitch = 0.4; LC.starSpin = 0.4; LC.skyGain = 3; LC.res = 2;
                LensRender(g, LC);
                SoftEllipse(g, 540, 790, 380, 380, Color.FromArgb(255, 150, 70), 0.55);
                for (int i = 0; i < 60; i++) { double x = 540 + (r.NextDouble() - 0.5) * 300, y = 690 - r.NextDouble() * 260; Line(g, x, y, x, y - 60 - 140 * r.NextDouble(), Color.FromArgb(255, 190, 110), 3 + 5 * r.NextDouble(), 0.7); }
                Marshmallow(g, 540, 790, 340, 16, 1);
                Shade(g, 0.85, 0.7);
                Head2(g, "1 MARSHMALLOW", 150, "2x HIROSHIMA", 190, TsR, 290);
                ThumbText(g, "NEUTRON STAR", 110, 540, 1600, TsY, -2, 940);
            }
            g.Dispose();
            SaveScaled(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height), 1080, 1920, path, false);
        }
    }
}
