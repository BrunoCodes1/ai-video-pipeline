using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

// "Above or Below?" #2: asteroid vs giant sea bugs. Reuses the rig and lighting in Run.cs.
public static partial class RunTest
{
    [ThreadStatic] static bool Still;
    static FontFamily Anton;
    static double[] Ls, Le; static double Total;
    public static double[] Cut;   // shot start times
    static readonly Color Gold = Color.FromArgb(255, 208, 70), Aqua = Color.FromArgb(90, 235, 215);

    public static double[] Setup(double[] ls, double[] le, double total, string font)
    {
        var pf = new PrivateFontCollection(); pf.AddFontFile(font); Anton = pf.Families[0];
        Ls = ls; Le = le; Total = total;
        Func<int, double, double> at = (i, f) => ls[i] + (le[i] - ls[i]) * f - 0.08;
        Cut = new[] { 0, ls[1] - 0.05, at(1, 0.6), ls[2] - 0.1, ls[3] - 0.1, le[3] + 0.05,
                      ls[4] - 0.1, at(4, 0.36), at(4, 0.66), ls[5] - 0.08, at(5, 0.62), ls[6] - 0.1,
                      ls[7] - 0.12, le[7] - 0.05, ls[8] - 0.1, at(8, 0.52), ls[9] - 0.1, ls[10] - 0.12, ls[11] - 0.12 };
        return Cut;
    }

    // ---------- text ----------
    static void Big(Graphics g, string s, double size, double x, double y, Color fill, double u)
    {
        if (u < 0) return;
        double q = Cl(u / 0.22) - 1, back = 1 + 2.7 * q * q * q + 1.7 * q * q, k = 1.7 - 0.7 * back;
        var st = g.Save(); g.TranslateTransform((float)x, (float)y); g.ScaleTransform((float)k, (float)k);
        using (var p = new GraphicsPath())
        using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        {
            p.FillMode = FillMode.Winding;
            lock (Anton) p.AddString(s, Anton, 0, (float)size, new PointF(0, 0), sf);
            using (var pen = new Pen(Ink, (float)(size * 0.16)) { LineJoin = LineJoin.Round }) g.DrawPath(pen, p);
            using (var b = new SolidBrush(fill)) g.FillPath(b, p);
        }
        g.Restore(st);
    }

    // ---------- front-facing Pip for close-ups ----------
    static void Face(Graphics g, double x, double y, double s, double tilt, string mood, double t, bool full = true)
    {
        var st = g.Save(); g.TranslateTransform((float)x, (float)y); g.RotateTransform((float)tilt); g.ScaleTransform((float)s, (float)s);
        Color hair = C(92, 54, 40), skin = C(255, 226, 190), suit = C(255, 178, 56), shade = C(214, 122, 34);
        double sw = 14 * Math.Sin(t * 5);
        using (var p = new Pen(Ink, 78) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(p, P(100, -110), P(220, -130 + sw), P(250, -10 - sw), P(215, 90 + sw));
        using (var p = new Pen(hair, 64) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(p, P(100, -110), P(220, -130 + sw), P(250, -10 - sw), P(215, 90 + sw));
        if (full) Blob(g, suit, P(-100, 90), P(0, 66), P(100, 90), P(150, 230), P(165, 420), P(180, 700), P(0, 730), P(-180, 700), P(-165, 420), P(-150, 230));
        else Blob(g, suit, P(-100, 90), P(0, 66), P(100, 90), P(150, 230), P(140, 360), P(0, 380), P(-140, 360), P(-150, 230));
        Line(g, shade, 14, P(-24, 96), P(-30, 180)); Line(g, shade, 14, P(24, 96), P(30, 180));
        Line(g, shade, 14, P(-70, 280), P(0, 300), P(70, 280));
        Oval(g, Ink, 0, -62, 158, 138); Oval(g, hair, 0, -62, 150, 130);
        Oval(g, Ink, 0, -34, 144, 134); Oval(g, skin, 0, -34, 138, 128);
        for (int k = -1; k <= 1; k += 2) { Oval(g, Ink, k * 140, -20, 26, 32); Oval(g, skin, k * 138, -20, 19, 25); }
        for (int k = -1; k <= 1; k += 2)
        {
            double ex = k * 54, ey = -52;
            if (mood == "dizzy") { Line(g, Ink, 13, P(ex - 24, ey - 24), P(ex + 24, ey + 24)); Line(g, Ink, 13, P(ex + 24, ey - 24), P(ex - 24, ey + 24)); continue; }
            if (mood == "squeeze" || mood == "sneeze") { Line(g, Ink, 13, P(ex - k * 26, ey - 22), P(ex + k * 14, ey), P(ex - k * 26, ey + 22)); continue; }
            if (mood == "happy") { using (var p = new Pen(Ink, 13) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(p, (float)ex - 28, (float)ey - 10, 56, 44, 200, 140); continue; }
            double er = mood == "alarm" ? 48 : 40, pr = mood == "alarm" ? 11 : 19;
            double look = mood == "side" ? 17 : 0;
            Oval(g, Ink, ex, ey, er + 6, er + 6); Oval(g, Color.White, ex, ey, er, er);
            Oval(g, Ink, ex + look, ey + 3, pr, pr); Oval(g, Color.White, ex + look - 5, ey - 4, 6, 6);
        }
        if (mood == "alarm" || mood == "side") { Line(g, Ink, 11, P(-100, -122), P(-30, -112)); Line(g, Ink, 11, P(30, -112), P(100, -122)); }
        if (mood == "alarm") { Oval(g, Ink, 0, 42, 32, 40); Oval(g, C(226, 90, 100), 0, 62, 20, 14); }
        else if (mood == "happy") using (var b = new SolidBrush(Ink)) g.FillPie(b, -46, -6, 92, 74, 0, 180);
        else if (mood == "sneeze") { Oval(g, Ink, 0, 40, 46, 38); Oval(g, C(226, 90, 100), 0, 56, 30, 16); }
        else if (mood == "tongue")
        {
            Oval(g, Ink, 0, 36, 62, 44); Oval(g, C(110, 30, 44), 0, 36, 54, 37);
            Blob(g, C(240, 110, 124), P(-36, 44), P(0, 36), P(36, 44), P(32, 100), P(0, 120), P(-32, 100));
        }
        else Line(g, Ink, 11, P(-32, 32), P(-12, 22), P(8, 36), P(30, 26));
        Oval(g, C(240, 110, 100, 90), -96, 6, 22, 14); Oval(g, C(240, 110, 100, 90), 96, 6, 22, 14);
        Blob(g, hair, P(-138, -66), P(-100, -154), P(0, -184), P(112, -147), P(138, -70), P(70, -112), P(10, -118), P(-60, -104));
        Line(g, Ink, 36, P(0, -170), P(18, -222), P(62, -226)); Line(g, hair, 22, P(0, -170), P(18, -222), P(62, -226));
        g.Restore(st);
    }

    // ---------- giant isopod, side view facing right ----------
    static void Bug(Graphics g, double x, double y, double s, double tilt, double t, bool baby, int dir = 1)
    {
        var st = g.Save(); g.TranslateTransform((float)x, (float)y); g.RotateTransform((float)tilt); g.ScaleTransform((float)(s * dir), (float)s);
        Color shell = baby ? C(238, 176, 196) : C(178, 160, 196), rib = baby ? C(196, 120, 150) : C(112, 96, 140), leg = baby ? C(214, 140, 166) : C(140, 122, 164);
        for (int i = 0; i < 7; i++)
        {
            double lx = -170 + i * 52, w = 34 * Math.Sin(t * 16 + i * 1.3);
            Limb(g, leg, 17, P(lx, 40), P(lx + 6 + w * 0.5, 104), P(lx - 20 + w, 138));
        }
        Blob(g, shell, P(-270, 40), P(-220, -40), P(-90, -120), P(80, -126), P(200, -76), P(250, 6), P(220, 56), P(40, 66), P(-160, 62));
        for (int i = 0; i < 6; i++) { double rx = -190 + i * 66, top = -118 + Math.Abs(i - 3.4) * Math.Abs(i - 3.4) * 7.5; Line(g, rib, 12, P(rx + 16, top + 8), P(rx - 8, top * 0.3), P(rx - 4, 56)); }
        Line(g, C(255, 255, 255, 90), 18, P(-120, -86), P(-20, -108), P(90, -104));
        Blob(g, rib, P(-250, 20), P(-330, 0), P(-300, 40), P(-345, 70), P(-250, 58));
        for (int k = 0; k < 2; k++) { double w = 24 * Math.Sin(t * 7 + k * 2); Line(g, Ink, 20, P(215, -30 + k * 26), P(300, -110 + k * 60 + w), P(390, -80 + k * 90 - w)); Line(g, leg, 9, P(215, -30 + k * 26), P(300, -110 + k * 60 + w), P(390, -80 + k * 90 - w)); }
        Oval(g, Ink, 168, -28, 52, 40); Oval(g, C(36, 30, 62), 168, -28, 42, 31); Oval(g, Color.White, 184, -40, 13, 11); Oval(g, Color.White, 152, -18, 6, 5);
        Line(g, Ink, 10, P(196, 26), P(228, 38));
        g.Restore(st);
    }

    // ---------- compositing ----------
    class Fig { public Action<Graphics> Draw; public double Mul; public Color Rim; public float Feet, HaloA; }
    static Fig Hero(Action<Graphics> d, float feet = 0, bool wet = false) { return new Fig { Draw = d, Mul = 0.98, Rim = wet ? C(190, 255, 244) : C(255, 238, 190), Feet = feet, HaloA = 0.7f }; }
    static Fig Foe(Action<Graphics> d, float feet = 0, bool wet = false) { return new Fig { Draw = d, Mul = 0.82, Rim = wet ? C(96, 220, 220) : C(255, 150, 72), Feet = feet, HaloA = 0.45f }; }
    static void Compose(Graphics g, Matrix cam, double t, Action<Graphics> back, Action<Graphics> front, params Fig[] figs)
    {
        g.ResetTransform(); back(g); g.ResetTransform();
        foreach (var fig in figs)
            using (var layer = Pane(cam, 1f, fig.Draw))
            {
                Relight(layer, fig.Mul, fig.Rim, 9, -8);
                if (fig.Feet > 0) { var f = new[] { P(540, fig.Feet) }; cam.TransformPoints(f); CastShadow(g, layer, f[0].Y, 0.45f); }
                Halo(g, layer, fig.HaloA, C(18, 2, 28));
                g.DrawImageUnscaled(layer, 0, 0);
            }
        g.ResetTransform(); front(g); g.ResetTransform();
    }

    // ---------- environments ----------
    static void DinoBack(Graphics g, Matrix cam, double d, double t)
    {
        g.Transform = cam; Sky(g, t); g.ResetTransform();
        Put(g, Pane(cam, 0.13f, gg => Mountains(gg, d)));
        Put(g, Pane(cam, 0.22f, gg => Trees(gg, d, 0.16, 290, 24, 860, C(116, 34, 72))));
        g.Transform = cam; Glow(g, C(255, 168, 90, 150), 700, 1220, 900, 260); g.ResetTransform();
        Put(g, Pane(cam, 0.42f, gg => Trees(gg, d, 0.42, 520, 40, 700, C(40, 12, 46))));
        g.Transform = cam; Rays(g, t); Earth(g, d); g.ResetTransform();
    }
    static void DinoFront(Graphics g, Matrix cam, double t, double scrollT) { Embers(g, t); Put(g, Pane(cam, 0.07f, gg => Front(gg, scrollT))); }

    static void SeaBack(Graphics g, Matrix cam, double t)
    {
        g.Transform = cam;
        var a = new Rectangle(-200, -200, W + 400, H + 400);
        using (var b = new LinearGradientBrush(a, Color.Black, Color.White, 90f))
        {
            b.InterpolationColors = new ColorBlend { Colors = new[] { C(60, 205, 200), C(14, 110, 138), C(5, 46, 80), C(1, 8, 22) }, Positions = new[] { 0f, 0.26f, 0.6f, 1f } };
            g.FillRectangle(b, a);
        }
        for (int i = 0; i < 6; i++) { double x = 80 + i * 190 + 60 * Math.Sin(t * 0.7 + i); Poly(g, C(190, 255, 240, 24), P(x, -200), P(x + 90, -200), P(x - 120, 1500), P(x - 360, 1500)); }
        g.ResetTransform();
        Put(g, Pane(cam, 0.12f, gg => { for (int i = 0; i < 6; i++) Bug(gg, Frac(i * 0.37 + t * 0.06) * 1500 - 200, 420 + i * 190, 0.45, 8 * Math.Sin(t + i), t + i, false); }));
        Put(g, Pane(cam, 0.3f, gg => Layer(gg, t * 120, 420, 6, (q, x, n) => { double h = 220 + Math.Abs(n * 83 % 260); Poly(q, C(3, 22, 40), P(x - 60, 2100), P(x + 90, 1850 - h), P(x + 180, 1760 - h * 0.6), P(x + 320, 2100)); })));
    }
    static void SeaFront(Graphics g, double t)
    {
        var r = new Random(77);
        for (int i = 0; i < 60; i++)
        {
            double sp = 220 + r.NextDouble() * 700, x = r.Next(W) + 22 * Math.Sin(t * 5 + i), y = H + 100 - ((t * sp + r.Next(H)) % (H + 200)), s = 5 + r.Next(20);
            using (var p = new Pen(C(200, 255, 250, 140), 4)) g.DrawEllipse(p, (float)(x - s), (float)(y - s), (float)s * 2, (float)s * 2);
            Oval(g, C(255, 255, 255, 170), x - s * 0.35, y - s * 0.35, s * 0.2, s * 0.2);
        }
    }

    static void Asteroid(Graphics g, double x, double y, double r, double t)
    {
        using (var br = new LinearGradientBrush(P(x + r * 7, y - r * 7), P(x - r, y + r), C(255, 100, 30, 0), C(255, 230, 160, 240)))
        using (var p = new Pen(br, (float)(r * 1.5)) { EndCap = LineCap.Round }) g.DrawLine(p, P(x + r * 6, y - r * 6), P(x, y));
        Glow(g, C(255, 150, 60, 250), x, y, r * 4.5, r * 4.5); Glow(g, C(255, 245, 215, 255), x, y, r * 2, r * 2);
        var rock = new PointF[11]; var rr = new Random(8);
        for (int i = 0; i < rock.Length; i++) { double an = i * Math.PI * 2 / rock.Length + t * 1.4, rad = r * (0.8 + rr.NextDouble() * 0.5); rock[i] = P(x + Math.Cos(an) * rad, y + Math.Sin(an) * rad); }
        Poly(g, C(255, 214, 120), rock);
        for (int i = 0; i < rock.Length; i++) rock[i] = P(x + r * 0.17 + (rock[i].X - x) * 0.8, y - r * 0.2 + (rock[i].Y - y) * 0.8);
        Poly(g, C(70, 28, 42), rock);
        Oval(g, C(255, 120, 50), x - r * 0.1, y - r * 0.1, r * 0.2, r * 0.15);
    }

    static void Rubble(Graphics g, double x, double y, double s, int seed)
    {
        var r = new Random(seed); var pts = new PointF[8];
        for (int i = 0; i < 8; i++) { double a = i * Math.PI / 4, d = s * (0.7 + r.NextDouble() * 0.5); pts[i] = P(x + Math.Cos(a) * d, y + Math.Sin(a) * d * 0.7); }
        using (var b = new SolidBrush(C(70, 46, 56))) g.FillPolygon(b, pts);
        using (var p = new Pen(Ink, 8) { LineJoin = LineJoin.Round }) g.DrawPolygon(p, pts);
        Line(g, C(255, 140, 70, 200), 7, pts[5], pts[6], pts[7]);
    }

    static Matrix Cam(double zoom, double fx, double fy, double shake, double t)
    {
        var m = new Matrix(); m.Translate((float)(540 + shake * Math.Sin(t * 83)), (float)(960 + shake * Math.Cos(t * 97)));
        m.Scale((float)zoom, (float)zoom); m.Translate((float)-fx, (float)-fy); return m;
    }

    // ---------- shots ----------
    static void Draw(Graphics g, double t)
    {
        int n = 0; while (n + 1 < Cut.Length && t >= Cut[n + 1]) n++;
        double u = t - Cut[n], len = (n + 1 < Cut.Length ? Cut[n + 1] : Total) - Cut[n], q = Cl(u / len);
        double punch = 1 + 0.14 * Math.Pow(1 - Cl(u / 0.25), 2), d = t * Speed;
        Still = false;
        double step = Frac(t / 0.5) * 0.5, thud = 16 * Math.Exp(-step * 14);
        switch (n)
        {
            case 0:   // hook: jaws right behind her
                using (var cam = Cam((1.4 + 0.1 * q) * punch, 560, 1050, 6 + thud, t))
                {
                    double lunge = 190 * Math.Abs(Math.Sin(u * Math.PI * 1.8));
                    Compose(g, cam, t, gg => DinoBack(gg, cam, d, t), gg => DinoFront(gg, cam, t, t),
                        Foe(gg => Rex(gg, t, 10, lunge), (float)Ground), Hero(gg => Girl(gg, t, 680, 0, 0, 1.22f), (float)Ground));
                }
                Big(g, "RUN, PIP!", 210, 540, 330, Color.White, u + 0.2);
                break;
            case 1:   // log jump
            case 2:   // slide under the fallen trunk
                {
                    bool slide = n == 2;
                    double mid = len * (slide ? 0.5 : 0.55), px = 700;
                    double jt = Cl((u - mid + 0.34) / 0.68), air = slide ? 0 : 4 * 260 * jt * (1 - jt), tuck = slide ? 0 : Cl(Math.Sin(Math.PI * jt) * 1.8);
                    double sk = slide ? Cl(2.5 - Math.Abs(u - mid) * 4.2) : 0;
                    double ox = px + (mid - u) * Speed;
                    using (var cam = Cam((slide ? 1.22 : 1.14 + 0.06 * q) * punch, 540, 1070, thud, t))
                    {
                        Compose(g, cam, t,
                            gg => { DinoBack(gg, cam, d, t); gg.Transform = cam; if (!slide && ox > -300 && ox < 1500) { Limb(gg, C(120, 76, 46), 96, P(ox - 20, Ground - 45), P(ox + 50, Ground - 45)); Oval(gg, Ink, ox + 55, Ground - 45, 36, 52); Oval(gg, C(236, 180, 112), ox + 55, Ground - 45, 29, 45); } },
                            gg =>
                            {
                                gg.Transform = cam;
                                if (slide && ox > -700 && ox < 1800)
                                {
                                    double y0 = Ground - 560, y1 = Ground - 470;
                                    Limb(gg, C(104, 62, 44), 150, P(ox - 260, y0), P(ox + 260, y1));
                                    Limb(gg, C(104, 62, 44), 40, P(ox - 150, y0 - 20), P(ox - 230, y0 - 170));
                                    Line(gg, C(255, 170, 90), 14, P(ox - 250, y0 - 62), P(ox + 252, y1 - 62));
                                    for (int i = 0; i < 4; i++) Line(gg, C(66, 38, 34), 12, P(ox - 220 + i * 120, y0 + 8 + i * 15), P(ox - 160 + i * 120, y0 + 18 + i * 15));
                                    Oval(gg, Ink, ox + 264, y1, 54, 82); Oval(gg, C(236, 180, 112), ox + 264, y1, 46, 73); Oval(gg, C(160, 104, 64), ox + 264, y1, 20, 32);
                                }
                                if (slide && sk > 0.3) Dust(gg, t, 0.12, 0, (float)px - 40, 30, 800);
                                gg.ResetTransform(); DinoFront(gg, cam, t, t);
                            },
                            Foe(gg => Rex(gg, t, (float)(40 + 30 * u), 0), (float)Ground),
                            Hero(gg =>
                            {
                                var st = gg.Save();
                                if (sk > 0) { gg.TranslateTransform((float)px, (float)(Ground - 270 + 190 * sk)); gg.RotateTransform((float)(-68 * sk)); gg.TranslateTransform((float)-px, (float)-(Ground - 270)); }
                                Girl(gg, t, (float)px, air, slide ? 0.7 * sk : tuck, 1.22f); gg.Restore(st);
                            }, (float)Ground));
                    }
                    if (!slide) { Big(g, "ABOVE", 230, 540, 300, Gold, u); Big(g, "a viewer picked this one", 66, 540, 470, Color.White, u - 0.4); }
                    else Big(g, "LAST DAY OF THE DINOS", 108, 540, 300, Color.White, u);
                }
                break;
            case 3:   // cornered
                Still = true;
                using (var cam = Cam((1.04 + 0.12 * q) * punch, 540, 1000, 4 + 10 * q, t))
                {
                    Compose(g, cam, t, gg => DinoBack(gg, cam, 900, t), gg => DinoFront(gg, cam, t, 0.31),
                        Foe(gg => { Still = true; var st = gg.Save(); gg.TranslateTransform(330, 900); gg.ScaleTransform(1.5f, 1.5f); gg.TranslateTransform(-330, -900); Rex(gg, t * 0.55, (float)(-40 + 60 * q), 40 * q); gg.Restore(st); }),
                        Hero(gg => Face(gg, 700 + 5 * Math.Sin(t * 40), 1330, 1.3, -4, "alarm", t)));
                }
                Big(g, "UH OH", 230, 540, 300, Color.White, u - 0.2);
                break;
            case 4:   // the sky lights up
                Still = true;
                using (var cam = Cam((1.08 + 0.1 * q) * punch, 560, 960, 3 + 26 * q * q, t))
                {
                    double grow = q * q;
                    Compose(g, cam, t,
                        gg => { DinoBack(gg, cam, 900, t * 0.2); gg.Transform = cam; Asteroid(gg, 860 - 210 * q, 360 + 380 * q, 60 + 170 * grow, t); },
                        gg => { DinoFront(gg, cam, t, 0.31); using (var b = new SolidBrush(C(255, 236, 190, (int)(130 * grow)))) gg.FillRectangle(b, 0, 0, W, H); },
                        new Fig { Draw = gg => { var st = gg.Save(); gg.TranslateTransform(330, 1100); gg.RotateTransform((float)(-20 * Cl(u / 0.7))); gg.TranslateTransform(-330, -1100); Rex(gg, 0.02, 10, 0); gg.Restore(st); }, Mul = 0.55, Rim = C(255, 236, 170), Feet = (float)Ground, HaloA = 0.3f },
                        Hero(gg => Face(gg, 800, 1400, 0.95, 6, "side", t)));
                }
                Big(g, "THAT IS WORSE", 150, 540, 1560, Gold, u - 0.35);
                break;
            case 5:   // impact
                using (var cam = Cam(1.1, 540, 960, 55 * (1 - q), t))
                {
                    g.Transform = cam; Sky(g, 0.5); Mountains(g, 900);
                    double r = 120 + 1500 * Math.Sqrt(q);
                    Glow(g, C(255, 120, 30, 255), 540, 1280, r * 1.25, r * 1.05); Glow(g, C(255, 226, 130, 255), 540, 1300, r * 0.8, r * 0.7); Glow(g, C(255, 255, 240, 255), 540, 1320, r * 0.45, r * 0.4);
                    for (int i = 0; i < 3; i++) { double p = q * 1.7 - i * 0.2; if (p > 0 && p < 1) using (var pen = new Pen(C(255, 244, 214, (int)(235 * (1 - p))), (float)(46 * (1 - p) + 4))) g.DrawEllipse(pen, (float)(540 - p * 1200), (float)(1300 - p * 560), (float)(p * 2400), (float)(p * 1120)); }
                    Earth(g, 900);
                    var rn = new Random(3);
                    for (int i = 0; i < 34; i++) { double a = -Math.PI * rn.NextDouble(), v = 500 + rn.NextDouble() * 1500; Rubble(g, 540 + Math.Cos(a) * v * u, 1350 + Math.Sin(a) * v * u + 700 * u * u, 18 + rn.Next(54), i); }
                    Embers(g, t * 3);
                    var fl = g.Save(); g.TranslateTransform((float)(420 - 520 * u), (float)(950 - 650 * u + 300 * u * u)); g.RotateTransform((float)(-260 * u)); g.ScaleTransform(0.55f, 0.55f); g.TranslateTransform(-100, -950);
                    Still = true; Rex(g, 0.02, 100, 0); g.Restore(fl);
                    g.ResetTransform();
                    using (var b = new SolidBrush(C(255, 252, 240, (int)(255 * Math.Max(0, 1 - u / 0.35))))) g.FillRectangle(b, 0, 0, W, H);
                }
                Big(g, "BOOM", 330, 540, 420, Gold, u - 0.15);
                break;
            case 6: case 7: case 8: case 9: case 10: case 11:
                Effects(g, n, t, u, q, punch);
                break;
            case 12:   // below: swimming from the swarm
                using (var cam = Cam((1.06 + 0.08 * q) * punch, 540, 960, 5, t))
                {
                    double py = 900 + 50 * Math.Sin(t * 3), px = 790 + 20 * Math.Sin(t * 2);
                    Compose(g, cam, t, gg => SeaBack(gg, cam, t), gg => SeaFront(gg, t),
                        Foe(gg => { Bug(gg, 160 + 130 * q, 620 + 30 * Math.Sin(t * 4), 0.62, 14, t, false); Bug(gg, 60 + 100 * q, 1330 + 30 * Math.Sin(t * 5), 0.55, -18, t + 1, false); Bug(gg, 130 + 190 * q, 990 + 34 * Math.Sin(t * 3.4), 1.05, 3, t + 2, false); }, 0, true),
                        Hero(gg => { var st = gg.Save(); gg.TranslateTransform((float)px, (float)py); gg.RotateTransform(62); gg.TranslateTransform((float)-px, (float)-(Ground - 270)); Girl(gg, t * 0.75, (float)px, 0, 0, 0.9f); gg.Restore(st); }, 0, true));
                }
                Big(g, "BELOW", 230, 540, 300, Aqua, u); Big(g, "GIANT SEA BUGS", 118, 540, 1520, Color.White, u - 0.6);
                break;
            case 13:   // one fills the screen
                using (var cam = Cam((1.0 + 0.3 * q) * punch, 540, 960, 8, t))
                    Compose(g, cam, t, gg => SeaBack(gg, cam, t), gg => SeaFront(gg, t),
                        Foe(gg => Bug(gg, 130 + 130 * q, 850, 2.2, -6, t * 0.6, false), 0, true),
                        Hero(gg => Face(gg, 820, 1460, 0.8, 10, "alarm", t), 0, true));
                break;
            case 14:   // babies climb into her ear
                using (var cam = Cam((1.0 + 0.1 * q) * punch, 520, 940, 2, t))
                    Compose(g, cam, t, gg => SeaBack(gg, cam, t), gg => SeaFront(gg, t),
                        Hero(gg => Face(gg, 580, 940, 2.0, 3 * Math.Sin(t * 3), "side", t), 0, true),
                        Foe(gg =>
                        {
                            double ear = 580 - 350, ey = 905;
                            for (int i = 3; i >= 0; i--)
                            {
                                double p = Cl((u - i * 0.36) / 1.0); if (p >= 1) continue;
                                double sx = 60 + i * 30, sy = 520 + i * 300;
                                double x = sx + (ear - sx) * p, y = sy + (ey - sy) * p - 150 * Math.Sin(Math.PI * p);
                                Bug(gg, x, y, 0.55 * (1 - 0.55 * Cl((p - 0.7) / 0.3)), 14 * Math.Sin(t * 12 + i), t * 1.5 + i, true);
                            }
                            if (u > 1.0) Bug(gg, ear - 6, ey + 8 * Math.Sin(t * 10), 0.24, -15, t * 1.5, true, -1);
                        }, 0, true));
                Big(g, "THEIR LITTLE COUSINS", 104, 540, 270, Color.White, u);
                break;
            case 15:  // one waves from her tongue
                using (var cam = Cam((1.1 + 0.1 * q) * punch, 540, 1000, 2, t))
                    Compose(g, cam, t, gg => SeaBack(gg, cam, t), gg => SeaFront(gg, t),
                        Hero(gg => Face(gg, 540, 880, 2.3, 2 * Math.Sin(t * 4), "tongue", t), 0, true),
                        Foe(gg => { Bug(gg, 540, 1075 + 8 * Math.Sin(t * 9), 0.34, -8 + 6 * Math.Sin(t * 7), t, true); Limb(gg, C(214, 140, 166), 14, P(600, 1050), P(640, 1000), P(652 + 30 * Math.Sin(t * 14), 950)); }, 0, true));
                Big(g, "LOVE TONGUES", 140, 540, 270, Aqua, u); Big(g, "(fish tongues, usually)", 74, 540, 1560, Color.White, u - 0.3);
                break;
            case 16:  // sneeze
                using (var cam = Cam((1.04 + 0.05 * q) * punch, 540, 960, u > 0.55 && u < 1.0 ? 34 : 2, t))
                {
                    bool gone = u > 0.55;
                    double fly = Cl((u - 0.55) / 1.4);
                    Compose(g, cam, t, gg => SeaBack(gg, cam, t), gg =>
                        {
                            if (gone) for (int i = 0; i < 30; i++) { double p = Cl((u - 0.55) * 1.8 - i % 5 * 0.08), a = -0.9 + i * 0.062; if (p > 0 && p < 1) Oval(gg, C(220, 255, 250, (int)(200 * (1 - p))), 480 + Math.Cos(a + 0.2) * p * 800, 990 + Math.Sin(a) * p * 700, 10 + p * 34, 10 + p * 34); }
                            SeaFront(gg, t);
                        },
                        Hero(gg => Face(gg, gone ? 400 - 60 * Math.Exp(-(u - 0.55) * 5) : 400, 940, 1.7, gone ? -10 : -8 * Cl(u / 0.5), u < 1.2 ? (gone ? "sneeze" : "squeeze") : "happy", t), 0, true),
                        Foe(gg => { if (gone) Bug(gg, 520 + 420 * fly, 990 - 330 * fly + 20 * Math.Sin(t * 8), 0.4, fly < 0.4 ? t * 900 : -12, t, true); }, 0, true));
                }
                if (u < 0.55) Big(g, "AH... AH...", 150, 540, 300, Color.White, u); else Big(g, "CHOO!", 260, 540, 300, Gold, u - 0.55);
                Big(g, "GROSS. NOT DEADLY.", 108, 540, 1540, Color.White, u - 1.3);
                break;
            case 17:
                Scoreboard(g, t, u);
                break;
            default:
                Thanks(g, t, u);
                break;
        }
        g.ResetTransform();
        // vignette and a short flash on each cut
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(-560, -420, W + 1120, H + 840);
            using (var b = new PathGradientBrush(p))
            {
                b.InterpolationColors = new ColorBlend { Colors = new[] { C(6, 0, 16, 210), C(6, 0, 16, 40), C(6, 0, 16, 0), C(6, 0, 16, 0) }, Positions = new[] { 0f, 0.24f, 0.45f, 1f } };
                g.FillPath(b, p);
            }
        }
        if (n > 0 && n != 5 && u < 0.07) using (var b = new SolidBrush(C(255, 255, 255, 70))) g.FillRectangle(b, 0, 0, W, H);
    }

    public static void Render(string dir, int fps, int[] only)
    {
        var enc = Array.Find(ImageCodecInfo.GetImageEncoders(), c => c.MimeType == "image/jpeg");
        var list = new List<int>();
        bool some = only != null && only.Length > 0;
        if (some) list.AddRange(only); else for (int i = 0; i < (int)(Total * fps); i++) list.Add(i);
        System.Threading.Tasks.Parallel.For(0, list.Count, i =>
        {
            int f = list[i];
            using (var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb))
            using (var g = Graphics.FromImage(bmp))
            using (var ep = new EncoderParameters(1))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAlias;
                Draw(g, f / (double)fps);
                ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 93L);
                bmp.Save(string.Format("{0}\\f{1:D6}.jpg", dir, (some ? i : f) + 1), enc, ep);
            }
        });
    }

    public static void Mix(string[] vo, double[] pipT, string[] pip, double total, string wav)
    {
        var m = new AabeMix(total); var c = Cut;
        for (int i = 0; i < vo.Length; i++) m.AddVoice(vo[i], Ls[i], 1.0);
        for (int i = 0; i < pip.Length; i++) m.AddVoice(pip[i], pipT[i], 0.9, 0.12);
        m.Drums(0, c[3], 150, 0.17, 0.05); m.Tension(0, c[3], 45, 0.07);
        for (double x = 0.1; x < c[3]; x += 0.5) m.Boom(x, 0.16);               // rex footfalls
        m.Growl(0.15, 0.9, 0.3, -0.5, -0.2);
        for (int i = 1; i < c.Length; i++) if (i != 5) m.Whoosh(c[i], 0.35, 0.24);
        m.Hit(c[3], 0.45); m.Growl(c[3] + 0.2, 1.3, 0.4, -0.3, 0); m.Heart(c[3] + 0.5, 0.4); m.Heart(c[3] + 1.3, 0.45);
        m.Rumble(c[4], c[5], 0.05, 0.6); m.Riser(c[5], c[5] - c[4], 0.4);
        m.Boom(c[5], 1.0); m.SubDrop(c[5], 0.6); m.Boom(c[5] + 0.18, 0.7); m.Rumble(c[5], c[6] + 0.8, 0.55, 0.05);
        m.Rumble(c[6], c[9], 0.2, 0.1); m.Hit(c[6], 0.4); m.Whoosh(c[7], 0.8, 0.4); m.Waves(c[8], c[9], 0.5); m.Splash(c[8] + 0.4, 0.45);
        m.Drone(c[9], c[12], 33, 0.22, 0.2, 0.3); m.Tension(c[9], c[11], 40, 0.08); m.Heart(c[10] + 0.2, 0.4); m.Heart(c[10] + 0.9, 0.45);
        m.Creak(c[11] - 0.2, 0.5); m.Hit(c[11], 0.55); m.SubDrop(c[11], 0.4);
        m.Splash(c[12], 0.5); m.Bubbles(c[12], 2.0, 26, 0.3); m.Drums(c[12], c[14], 140, 0.15, 0.1); m.Drone(c[12], c[16], 31, 0.18, 0.3, 0.3);
        m.Skitter(c[12] + 0.3, 2.0, 0.3); m.Hit(c[13], 0.55); m.Skitter(c[13], 0.8, 0.4);
        m.Skitter(c[14] + 0.1, 1.6, 0.35); m.Pop(c[14] + 0.9, 0.3); m.Pop(c[14] + 1.3, 0.3); m.Squelch(c[15], 0.4); m.Ding(c[15] + 0.4, 0.25);
        m.Riser(c[16] + 0.55, 0.55, 0.25); m.Boom(c[16] + 0.55, 0.5); m.Splash(c[16] + 0.55, 0.45); m.Bubbles(c[16] + 0.6, 1.0, 18, 0.35);
        m.Pad(c[17], total, new[] { 60, 64, 67, 72 }, 0.11, 0.7, 0.2, 0.6); m.Pop(c[17], 0.35); m.Ding(c[17] + 1.0, 0.5); m.Hit(c[17] + 1.0, 0.45);
        m.Whoosh(c[18], 0.35, 0.24); m.Pop(c[18] + 0.25, 0.45); m.Ding(c[18] + 1.6, 0.3);
        m.Render(wav, 9);
    }
}
