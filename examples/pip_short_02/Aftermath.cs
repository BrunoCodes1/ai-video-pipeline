using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// What the impact did (heat, fire, waves, soot and sulfur, freeze) and the scoreboard.
public static partial class RunTest
{
    static void Fill(Graphics g, Color top, Color bottom)
    {
        var a = new Rectangle(-200, -200, W + 400, H + 400);
        using (var b = new LinearGradientBrush(a, top, bottom, 90f)) g.FillRectangle(b, a);
    }
    static void Flames(Graphics g, double t, double baseY, double h, double scroll, int seed, Color outer, Color inner)
    {
        for (int i = -1; i < 11; i++)
        {
            double x = i * 130 - scroll % 130, k = Math.Abs(i + (int)(scroll / 130) + seed);
            double tall = h * (0.6 + (k * 37 % 50) / 100.0) * (1 + 0.14 * Math.Sin(t * 11 + k * 2)), sway = 34 * Math.Sin(t * 8 + k);
            Poly(g, outer, P(x - 90, baseY), P(x - 40, baseY - tall * 0.5), P(x + sway, baseY - tall), P(x + 40, baseY - tall * 0.42), P(x + 100, baseY));
            Poly(g, inner, P(x - 40, baseY), P(x + sway * 0.5, baseY - tall * 0.55), P(x + 52, baseY));
        }
    }
    static void Wave(Graphics g, double x, double t)
    {
        Blob(g, C(24, 110, 140), P(x - 700, 1500), P(x - 520, 900), P(x - 250, 520), P(x + 90, 430), P(x + 330, 560), P(x + 300, 720), P(x + 150, 640), P(x + 30, 760), P(x + 90, 1040), P(x + 260, 1280), P(x + 340, 1500));
        for (int i = 0; i < 4; i++) Line(g, C(120, 220, 225, 190), 24, P(x - 470 + i * 110, 1340), P(x - 360 + i * 90, 940 - i * 50), P(x - 120 + i * 70, 640 - i * 20));
        for (int i = 0; i < 16; i++) { double a = i * 0.42; Oval(g, C(235, 252, 255), x + 40 + Math.Cos(a - 2.4) * 290 + 10 * Math.Sin(t * 9 + i), 700 + Math.Sin(a - 2.4) * 270, 34 + i % 3 * 12, 30 + i % 3 * 10); }
    }
    static void Clouds(Graphics g, double t, Color c, double y, double speed, double r, int seed)
    {
        var rn = new Random(seed);
        for (int i = 0; i < 16; i++)
        {
            double x = Frac(rn.NextDouble() + t * speed) * (W + 700) - 350, yy = y + rn.Next(-110, 130), rr = r * (0.7 + rn.NextDouble() * 0.7);
            Glow(g, c, x, yy, rr * 1.5, rr);
        }
    }
    static void Snow(Graphics g, double t)
    {
        var r = new Random(12);
        for (int i = 0; i < 150; i++)
        {
            double sp = 120 + r.NextDouble() * 340, x = Frac(r.NextDouble() + t * 0.12) * (W + 100) - 50, y = (t * sp + r.Next(H)) % (H + 60) - 30, s = 2 + r.NextDouble() * 8;
            Oval(g, C(232, 244, 255, 220), x, y, s, s);
        }
    }
    static void Sweat(Graphics g, double t, double x, double y)
    {
        for (int i = 0; i < 5; i++)
        {
            double p = Frac(t * 1.3 + i * 0.2), dx = (i % 2 == 0 ? -1 : 1) * (210 + i * 18);
            double sy = y - 150 + p * 260;
            Blob(g, C(150, 220, 255), P(x + dx, sy - 40), P(x + dx + 20, sy + 6), P(x + dx, sy + 24), P(x + dx - 20, sy + 6));
        }
    }

    static void Effects(Graphics g, int n, double t, double u, double q, double punch)
    {
        switch (n)
        {
            case 6:   // heat pulse
                using (var cam = Cam((1.04 + 0.1 * q) * punch, 540, 960, 9, t))
                    Compose(g, cam, t,
                        gg => { gg.Transform = cam; Fill(gg, C(255, 232, 150), C(120, 14, 10)); for (int i = 0; i < 3; i++) { double p = Frac(t * 0.9 + i / 3.0); Glow(gg, C(255, 255, 230, (int)(210 * (1 - p))), 540, 260, 200 + p * 1300, 140 + p * 900); } },
                        gg => { gg.Transform = cam; for (int i = 0; i < 8; i++) { var pts = new PointF[12]; for (int k = 0; k < 12; k++) pts[k] = P(60 + i * 140 + 26 * Math.Sin(k * 1.1 + t * 9 + i), 1900 - k * 150); Line(gg, C(255, 240, 200, 60), 18, pts); } Sweat(gg, t, 540, 960); gg.ResetTransform(); Embers(gg, t * 2); },
                        Hero(gg => Face(gg, 540 + 6 * Math.Sin(t * 30), 980, 1.8, 3 * Math.Sin(t * 5), "squeeze", t)));
                Big(g, "SEARING HEAT", 170, 540, 330, Color.White, u);
                break;
            case 7:   // wildfires
                using (var cam = Cam(1.16 * punch, 540, 1070, 10, t))
                    Compose(g, cam, t,
                        gg => { gg.Transform = cam; Fill(gg, C(40, 6, 14), C(230, 88, 24)); Clouds(gg, t, C(46, 18, 24, 220), 520, 0.1, 190, 5); Flames(gg, t, Ground - 40, 520, t * 260, 3, C(190, 52, 20), C(255, 134, 30)); Earth(gg, t * Speed); },
                        gg => { gg.Transform = cam; Flames(gg, t, 2050, 480, t * 900, 11, C(255, 108, 24), C(255, 214, 90)); gg.ResetTransform(); Embers(gg, t * 3); },
                        Hero(gg => Girl(gg, t, 600, 0, 0, 1.22f), (float)Ground));
                Big(g, "WILDFIRES", 200, 540, 330, Gold, u);
                break;
            case 8:   // giant waves
                using (var cam = Cam(1.06 * punch, 540, 1040, 14, t))
                    Compose(g, cam, t,
                        gg => { gg.Transform = cam; Fill(gg, C(60, 18, 40), C(236, 120, 60)); Clouds(gg, t, C(52, 26, 44, 210), 480, 0.08, 200, 9); Earth(gg, t * Speed); },
                        gg => { gg.ResetTransform(); SeaFront(gg, t * 1.6); },
                        Foe(gg => Wave(gg, 80 + 420 * q, t), 0, true),
                        Hero(gg => Girl(gg, t * 1.2, 800, 0, 0, 1.0f), (float)Ground));
                Big(g, "GIANT WAVES", 180, 540, 300, Aqua, u);
                break;
            case 9:   // soot and sulfur
                using (var cam = Cam((1.02 + 0.08 * q) * punch, 540, 960, 3, t))
                    Compose(g, cam, t,
                        gg =>
                        {
                            gg.Transform = cam; Fill(gg, C(60, 52, 20), C(34, 22, 18));
                            Oval(gg, C(255, 214, 120, (int)(255 * (1 - Cl(q * 1.3)))), 540, 520, 130, 130);
                            Clouds(gg, t, C(168, 148, 40, 235), 330 + 220 * q, 0.07, 230, 21); Clouds(gg, t, C(88, 76, 30, 240), 520 + 200 * q, -0.05, 250, 22); Clouds(gg, t, C(30, 24, 20, 245), 180 + 300 * q, 0.11, 270, 23);
                        },
                        gg => { gg.Transform = cam; Clouds(gg, t, C(150, 134, 44, 120), 1500, 0.14, 240, 31); },
                        Hero(gg => Face(gg, 540, 1180 + 20 * Math.Abs(Math.Sin(t * 9)), 1.45, 5 * Math.Sin(t * 9), "side", t)));
                Big(g, "SOOT + SULFUR", 160, 540, 300, Gold, u); Big(g, "no more sunlight", 80, 540, 460, Color.White, u - 0.6);
                break;
            case 10:  // freezing dark
                using (var cam = Cam((1.04 + 0.1 * q) * punch, 540, 960, 2, t))
                    Compose(g, cam, t,
                        gg => { gg.Transform = cam; Fill(gg, C(4, 6, 20), C(44, 70, 110)); Clouds(gg, t, C(20, 26, 46, 230), 420, 0.05, 260, 41); Mountains(gg, 400); },
                        gg => { gg.ResetTransform(); Snow(gg, t); },
                        Hero(gg => Face(gg, 540 + 9 * Math.Sin(t * 55), 1060, 1.6, 0, "squeeze", t), 0, true));
                Big(g, "EVERYTHING FREEZES", 118, 540, 300, Aqua, u);
                break;
            default:  // frozen solid
                using (var cam = Cam((1.0 + 0.12 * q) * punch, 540, 960, 14 * Math.Max(0, 1 - u * 3), t))
                    Compose(g, cam, t,
                        gg => { gg.Transform = cam; Fill(gg, C(3, 5, 18), C(36, 60, 100)); Glow(gg, C(120, 200, 255, 130), 540, 1040, 620, 720); },
                        gg =>
                        {
                            gg.Transform = cam;
                            var ice = new[] { P(190, 620), P(420, 540), P(780, 570), P(900, 760), P(880, 1400), P(700, 1500), P(300, 1480), P(170, 1300) };
                            using (var b = new SolidBrush(C(160, 222, 255, 105))) gg.FillPolygon(b, ice);
                            using (var p = new Pen(C(232, 250, 255, 235), 12) { LineJoin = LineJoin.Round }) gg.DrawPolygon(p, ice);
                            Line(gg, C(255, 255, 255, 170), 26, P(250, 720), P(250, 1120)); Line(gg, C(255, 255, 255, 120), 14, P(300, 700), P(300, 860)); Line(gg, C(255, 255, 255, 140), 18, P(640, 610), P(780, 640), P(830, 740));
                            gg.ResetTransform(); Snow(gg, t * 0.5);
                        },
                        Hero(gg => Face(gg, 540, 940, 1.35, -5, "dizzy", 0), 0, true));
                Big(g, "PIP TAPS OUT", 175, 540, 330, Color.White, u);
                break;
        }
    }

    // the notebook scoreboard from round 1
    static void Scoreboard(Graphics g, double t, double u)
    {
        bool scored = u > 1.0;
        g.ResetTransform();
        g.SetClip(new Rectangle(0, 0, W, 960)); Sky(g, 0.5); g.ResetClip();
        using (var b = new LinearGradientBrush(new Rectangle(0, 955, W, 975), C(40, 160, 170), C(1, 8, 22), 90f)) g.FillRectangle(b, 0, 960, W, 960);
        Bug(g, 240, 1800 + 14 * Math.Sin(t * 3), 0.5, -6, t, false); Bug(g, 860, 1720 + 14 * Math.Sin(t * 4), 0.36, 8, t + 1, false, -1); SeaFront(g, t);
        Line(g, Color.White, 12, P(-20, 960), P(W + 20, 960));
        using (var cam = Cam(1.0, 540, 960, 0, t))
            Compose(g, cam, t, gg => { }, gg => { }, Hero(gg => Face(gg, 540, 430 + 22 * Math.Sin(t * 5), 1.05, 7 * Math.Sin(t * 4), "happy", t, false)));

        double k = Cl(u / 0.3) - 1, pop = 1 + 2.7 * k * k * k + 1.7 * k * k;
        var st = g.Save(); g.TranslateTransform(540, 1150); g.RotateTransform(-2); g.ScaleTransform((float)pop + 0.001f, (float)pop + 0.001f);
        using (var b = new SolidBrush(C(0, 0, 0, 120))) g.FillRectangle(b, -446, -232, 920, 500);
        using (var b = new SolidBrush(C(250, 243, 222))) g.FillRectangle(b, -460, -250, 920, 500);
        using (var p = new Pen(C(90, 140, 200, 90), 3)) for (int i = 0; i < 3; i++) g.DrawLine(p, -448, -88 + i * 130, 448, -88 + i * 130);
        using (var b = new SolidBrush(C(205, 195, 160, 165))) g.FillRectangle(b, -90, -276, 180, 52);
        using (var hand = new Font("Ink Free", 92, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var sf = new StringFormat { Alignment = StringAlignment.Center })
        using (var ink = new SolidBrush(Ink))
        using (var red = new SolidBrush(C(200, 50, 60)))
        {
            g.DrawString("PIP'S SCOREBOARD", hand, ink, 0, -200, sf);
            g.DrawString("Above:  1", hand, ink, 0, -62, sf);
            g.DrawString("Below:  " + (scored ? 1 : 0), hand, scored ? red : ink, 0, 68, sf);
        }
        g.Restore(st);
        if (scored)
        {
            var r = new Random(5); double c = u - 1.0;
            for (int i = 0; i < 110; i++)
            {
                double vx = (r.NextDouble() - 0.5) * 1400, vy = -300 - r.NextDouble() * 1300;
                var s2 = g.Save(); g.TranslateTransform((float)(540 + vx * c), (float)(1220 + vy * c + 800 * c * c)); g.RotateTransform((float)(c * 500 + i * 33));
                using (var b = new SolidBrush(i % 3 == 0 ? Gold : i % 3 == 1 ? Aqua : C(255, 110, 120))) g.FillRectangle(b, -14, -8, 28, 16);
                g.Restore(s2);
            }
        }
        Big(g, "BELOW WINS!", 180, 540, 170, Aqua, u - 1.0);
        Big(g, "YOU PICK THE TIEBREAKER", 92, 540, 1560, Color.White, u - 1.8);
    }

    public static string Comment;   // screenshot of the comment that suggested the round

    static void Thanks(Graphics g, double t, double u)
    {
        g.ResetTransform();
        Fill(g, C(46, 14, 66), C(4, 40, 62));
        Glow(g, C(255, 190, 90, 150), 540, 800, 800, 640);
        var r = new Random(31);
        for (int i = 0; i < 60; i++) { double x = r.Next(W), y = Frac(r.NextDouble() - t * (0.04 + r.NextDouble() * 0.08)) * H, s = 3 + r.NextDouble() * 6; Oval(g, C(255, 230, 170, 150), x, y, s, s); }

        Big(g, "THIS ONE CAME FROM", 100, 540, 300, Color.White, u);
        Big(g, "YOUR COMMENT", 160, 540, 450, Gold, u - 0.2);

        double k = Cl((u - 0.25) / 0.3) - 1, pop = 1 + 2.7 * k * k * k + 1.7 * k * k;
        if (u > 0.25)
            using (var shot = Image.FromFile(Comment))
            {
                var st = g.Save(); g.TranslateTransform(540, 760); g.RotateTransform(-1.5f); g.ScaleTransform((float)pop + 0.001f, (float)pop + 0.001f);
                float w = 950, h = w * shot.Height / shot.Width, z = w / shot.Width;
                using (var b = new SolidBrush(C(0, 0, 0, 130))) g.FillRectangle(b, -w / 2 - 6, -h / 2 + 2, w + 40, h + 44);
                g.FillRectangle(Brushes.White, -w / 2 - 20, -h / 2 - 20, w + 40, h + 40);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(shot, new RectangleF(-w / 2, -h / 2, w, h), new RectangleF(0, 0, shot.Width, shot.Height), GraphicsUnit.Pixel);
                g.Restore(st);
            }
        using (var cam = Cam(1.0, 540, 960, 0, t))
            Compose(g, cam, t, gg => { }, gg => { }, Hero(gg => Face(gg, 540, 1270 + 20 * Math.Sin(t * 6), 1.15, 8 * Math.Sin(t * 5), "happy", t)));
        Big(g, "THANK YOU!", 190, 540, 1600, Aqua, u - 1.5);
    }
}
