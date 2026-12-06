using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Round 2 motion test: side-view jointed Pip running from a T. rex, with a log jump.
public static partial class RunTest
{
    const int W = 1080, H = 1920;
    const float Ground = 1400;
    const double Cycle = 0.62, Duty = 0.36, Reach = 110;
    static readonly double Speed = 2 * Reach / (Duty * Cycle);
    static readonly Color Ink = Color.FromArgb(38, 34, 48);
    static Color C(int r, int g, int b, int a = 255) { return Color.FromArgb(a, r, g, b); }
    static double Cl(double v) { return Math.Max(0, Math.Min(1, v)); }
    static double Frac(double v) { return v - Math.Floor(v); }
    static PointF P(double x, double y) { return new PointF((float)x, (float)y); }
    static void Oval(Graphics g, Color c, double x, double y, double rx, double ry) { using (var b = new SolidBrush(c)) g.FillEllipse(b, (float)(x - rx), (float)(y - ry), (float)(rx * 2), (float)(ry * 2)); }
    static void Blob(Graphics g, Color c, params PointF[] pts) { using (var b = new SolidBrush(c)) g.FillClosedCurve(b, pts, FillMode.Winding, 0.4f); using (var p = new Pen(Ink, 7) { LineJoin = LineJoin.Round }) g.DrawClosedCurve(p, pts, 0.4f, FillMode.Winding); }
    static void Poly(Graphics g, Color c, params PointF[] pts) { using (var b = new SolidBrush(c)) g.FillPolygon(b, pts); }
    static void Line(Graphics g, Color c, float w, params PointF[] pts) { using (var p = new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) g.DrawLines(p, pts); }
    static void Limb(Graphics g, Color c, float w, params PointF[] pts) { Line(g, Ink, w + 13, pts); Line(g, c, w, pts); }

    // two-bone IK: joint position between a and b; side picks which way it bends
    static PointF Joint(PointF a, ref PointF b, double l1, double l2, int side)
    {
        double dx = b.X - a.X, dy = b.Y - a.Y, d = Math.Sqrt(dx * dx + dy * dy), max = l1 + l2 - 0.5;
        if (d > max) { b = P(a.X + dx / d * max, a.Y + dy / d * max); dx = b.X - a.X; dy = b.Y - a.Y; d = max; }
        double an = Math.Atan2(dy, dx), k = Math.Acos(Math.Max(-1, Math.Min(1, (l1 * l1 + d * d - l2 * l2) / (2 * l1 * d))));
        return P(a.X + Math.Cos(an - side * k) * l1, a.Y + Math.Sin(an - side * k) * l1);
    }

    // foot path over one stride: planted and sliding back, then heel kicks up and swings through
    static readonly double[] Su = { 0, 0.2, 0.45, 0.7, 0.88, 1 };
    static readonly double[] Sx = { -110, -160, -45, 105, 148, 110 };
    static readonly double[] Sy = { 0, 100, 150, 100, 42, 0 };
    static double Spline(double[] v, double u)
    {
        int i = 0; while (i < Su.Length - 2 && u > Su[i + 1]) i++;
        double t = (u - Su[i]) / (Su[i + 1] - Su[i]), a = v[Math.Max(0, i - 1)], b = v[i], c = v[i + 1], d = v[Math.Min(v.Length - 1, i + 2)];
        return 0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t);
    }
    static void Foot(double p, out double x, out double h)
    {
        if (p < Duty) { x = Reach - 2 * Reach * p / Duty; h = 0; return; }
        double u = (p - Duty) / (1 - Duty); x = Spline(Sx, u); h = Math.Max(0, Spline(Sy, u));
    }

    static void Shoe(Graphics g, PointF a, double ang, bool far)
    {
        var st = g.Save(); g.TranslateTransform(a.X, a.Y); g.RotateTransform((float)ang);
        Blob(g, far ? C(170, 50, 56) : C(232, 72, 76), P(-30, -22), P(10, -24), P(62, -4), P(66, 18), P(0, 22), P(-32, 18));
        Line(g, Color.White, 9, P(-28, 17), P(60, 17));
        g.Restore(st);
    }

    static void Leg(Graphics g, PointF hip, double fx, double fh, double gy, bool far)
    {
        PointF ankle = P(fx, gy - 24 - fh);
        PointF knee = Joint(hip, ref ankle, 130, 130, 1);
        Limb(g, far ? C(44, 62, 104) : C(62, 90, 148), 54, hip, knee, ankle);
        double shin = Math.Atan2(ankle.Y - knee.Y, ankle.X - knee.X) * 180 / Math.PI - 90;
        Shoe(g, ankle, fh < 4 ? 0 : shin * 0.7 * Cl(fh / 60), far);
    }

    static void Arm(Graphics g, PointF sh, double swing, bool far)
    {
        // upper arm swings from the shoulder, forearm stays bent about a right angle
        double a = (90 - swing * 62) * Math.PI / 180, b = a - (82 + swing * 22) * Math.PI / 180;
        PointF el = P(sh.X + Math.Cos(a) * 92, sh.Y + Math.Sin(a) * 92), hand = P(el.X + Math.Cos(b) * 82, el.Y + Math.Sin(b) * 82);
        Limb(g, far ? C(205, 122, 34) : C(255, 170, 50), 46, sh, el, hand);
        Oval(g, Ink, hand.X, hand.Y, 29, 29); Oval(g, far ? C(224, 190, 158) : C(255, 226, 190), hand.X, hand.Y, 23, 23);
    }

    static void Head(Graphics g, double t, double flap, bool lookBack)
    {
        Color hair = C(92, 54, 40);
        // ponytail streams behind and bounces
        var tail = new[] { P(-90, -60), P(-170, -85 + flap * 26), P(-235, -45 - flap * 34), P(-290, -60 + flap * 52) };
        using (var p = new Pen(Ink, 62) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(p, tail[0], tail[1], tail[2], tail[3]);
        using (var p = new Pen(hair, 49) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(p, tail[0], tail[1], tail[2], tail[3]);
        Blob(g, hair, P(-118, -40), P(-100, -130), P(0, -165), P(100, -125), P(115, -40), P(60, 60), P(-60, 70));
        Blob(g, C(255, 226, 190), P(-62, -40), P(-30, -100), P(60, -105), P(112, -45), P(128, 5), P(112, 20), P(100, 72), P(30, 100), P(-40, 70));
        Blob(g, hair, P(-100, -80), P(-40, -158), P(60, -158), P(122, -78), P(60, -92), P(0, -80), P(-55, -30), P(-85, 10));
        Line(g, Ink, 22, P(0, -150), P(18, -196), P(56, -200)); Line(g, hair, 11, P(0, -150), P(18, -196), P(56, -200));
        for (int k = 0; k < 2; k++)
        {
            double ex = k == 0 ? 28 : 95, er = k == 0 ? 33 : 24, look = lookBack ? -11 : 8;
            Oval(g, Ink, ex, -30, er + 5, er + 9); Oval(g, Color.White, ex, -30, er, er + 4);
            Oval(g, Ink, ex + look, -28, 12, 13); Oval(g, Color.White, ex + look - 4, -33, 4, 4);
        }
        Line(g, Ink, 9, P(0, -82), P(52, -92)); Line(g, Ink, 9, P(84, -90), P(112, -76));
        double open = 18 + 6 * Math.Sin(t * 2 * Math.PI / Cycle * 2);
        Oval(g, Ink, 68, 48, 25, open + 4); Oval(g, C(226, 90, 100), 68, 48 + open * 0.45, 14, open * 0.4);
        Oval(g, C(240, 110, 100, 100), 4, 22, 22, 13);
        Oval(g, Ink, -42, -4, 19, 24); Oval(g, C(248, 208, 172), -42, -4, 13, 18);
    }

    // x = pip's hip position; air = jump height; j = 0..1 how tucked
    static void Girl(Graphics g, double t, float x, double air, double j, float s)
    {
        var st = g.Save();
        g.TranslateTransform(x, (float)(Ground - air)); g.ScaleTransform(s, s);
        double p = Frac(t / Cycle), hipH = 220 - 18 * Math.Cos(4 * Math.PI * (p - Duty / 2));
        double ax, ah, bx, bh; Foot(p, out ax, out ah); Foot(Frac(p + 0.5), out bx, out bh);
        ax += (140 - ax) * j; ah += (85 - ah) * j; bx += (-125 - bx) * j; bh += (120 - bh) * j; hipH += (215 - hipH) * j;
        double lean = 14 + 3 * Math.Sin(4 * Math.PI * p) + 8 * j;
        PointF hip = P(0, -hipH);
        double lr = lean * Math.PI / 180;
        PointF sh = P(hip.X + Math.Sin(lr) * 128, hip.Y - Math.Cos(lr) * 128);
        double swing = Math.Cos(2 * Math.PI * p) * (1 - j);
        Arm(g, P(sh.X + 8, sh.Y + 8), swing + 0.95 * j, true);
        Leg(g, hip, bx, bh, 0, true);
        // hoodie
        Limb(g, C(255, 178, 56), 112, P(hip.X, hip.Y - 8), sh);
        Line(g, C(214, 122, 34), 13, P(sh.X - 55, sh.Y - 6), P(sh.X - 76, sh.Y + 34), P(sh.X - 40, sh.Y + 40));
        Leg(g, hip, ax, ah, 0, false);
        var hs = g.Save(); g.TranslateTransform(sh.X + 22, sh.Y - 100); g.RotateTransform((float)(4 * Math.Sin(4 * Math.PI * (p - 0.08)))); g.ScaleTransform(0.92f, 0.92f);
        Head(g, t, Math.Sin(4 * Math.PI * (p - 0.15)) + j, t > 1.15 && t < 1.75);
        g.Restore(hs);
        Arm(g, P(sh.X - 6, sh.Y + 12), -swing - 0.8 * j, false);
        g.Restore(st);
    }

    static void RexLeg(Graphics g, PointF hip, double p, bool far)
    {
        double fx, fh; Foot(p, out fx, out fh);
        PointF ankle = P(hip.X + fx * 1.35 - 10, Ground - 75 - fh * 1.1);
        PointF knee = Joint(hip, ref ankle, 215, 215, 1);
        Color c = far ? C(62, 82, 60) : C(92, 122, 78);
        Limb(g, c, 120, hip, P((hip.X + knee.X) / 2 + 10, (hip.Y + knee.Y) / 2)); Limb(g, c, 76, P((hip.X + knee.X) / 2 + 10, (hip.Y + knee.Y) / 2), knee, ankle);
        PointF toe = P(ankle.X + 70, ankle.Y + 58);
        Limb(g, c, 48, ankle, toe, P(toe.X + 55, toe.Y + 6));
        Line(g, C(236, 226, 200), 14, P(toe.X + 60, toe.Y + 8), P(toe.X + 88, toe.Y + 16));
    }

    static void Rex(Graphics g, double t, float x, double lunge)
    {
        double rc = 1.0, p = Still ? 0.18 : Frac(t / rc), bob = 24 * Math.Cos(4 * Math.PI * (p - Duty / 2));
        PointF hip = P(x, Ground - 450 + bob);
        float hx = hip.X, hy = hip.Y;
        Color body = C(92, 122, 78), belly = C(196, 190, 130);
        double wag = 40 * Math.Sin(2 * Math.PI * p);
        RexLeg(g, P(hx + 35, hy - 10), Frac(p + 0.5), true);
        Blob(g, body, P(hx - 620, hy - 130 + wag), P(hx - 300, hy - 150 + wag * 0.4), P(hx - 40, hy - 175), P(hx + 170, hy - 150), P(hx + 290, hy - 200), P(hx + 320, hy - 40), P(hx + 170, hy + 80), P(hx - 40, hy + 85), P(hx - 280, hy - 40 + wag * 0.4));
        Poly(g, belly, P(hx - 20, hy + 55), P(hx + 160, hy + 55), P(hx + 280, hy - 55), P(hx + 235, hy - 5), P(hx + 90, hy + 15));
        for (int i = 0; i < 5; i++) Line(g, C(58, 84, 52), 24, P(hx - 220 + i * 95, hy - 140 + wag * 0.2 * (1 - i / 4.0)), P(hx - 190 + i * 95, hy - 75));
        RexLeg(g, hip, p, false);
        // head and jaws
        double snap = Math.Pow(Math.Abs(Math.Sin(Math.PI * t * 1.9)), 0.7);
        var st = g.Save(); g.TranslateTransform((float)(hx + 300 + lunge), (float)(hy - 190 - bob * 0.5)); g.RotateTransform((float)(-6 + 5 * Math.Sin(2 * Math.PI * p)));
        var jaw = g.Save(); g.TranslateTransform(0, 10); g.RotateTransform((float)(8 + 30 * snap));
        Blob(g, C(78, 104, 66), P(-40, 0), P(120, 12), P(290, 20), P(270, 62), P(90, 90), P(-30, 70));
        for (int i = 0; i < 6; i++) Poly(g, C(250, 244, 224), P(75 + i * 33, 18), P(91 + i * 33, -20), P(105 + i * 33, 19));
        g.Restore(jaw);
        Poly(g, C(120, 30, 44), P(0, 20), P(260, -5), P(220, 70), P(20, 70));
        Blob(g, body, P(-90, -80), P(30, -165), P(120, -150), P(180, -100), P(320, -70), P(335, -10), P(200, 10), P(60, 25), P(-70, 70));
        for (int i = 0; i < 7; i++) Poly(g, C(250, 244, 224), P(85 + i * 33, 6 - i * 2), P(100 + i * 33, 48 - i * 2), P(115 + i * 33, 4 - i * 2));
        Oval(g, Ink, 85, -95, 34, 28); Oval(g, C(255, 200, 50), 87, -94, 26, 21); Oval(g, Ink, 94, -94, 7, 18);
        Line(g, Ink, 20, P(40, -140), P(135, -108)); Oval(g, Ink, 290, -48, 10, 8);
        g.Restore(st);
        Limb(g, body, 34, P(hx + 235, hy - 20), P(hx + 295, hy + 40 + 14 * Math.Sin(t * 12)), P(hx + 350, hy + 20 + 14 * Math.Sin(t * 12)));
    }

    static void Layer(Graphics g, double scroll, double spacing, int count, Action<Graphics, float, int> draw)
    {
        double off = scroll % spacing; int first = (int)(scroll / spacing);
        for (int i = -1; i < count; i++) draw(g, (float)(i * spacing - off), first + i);
    }

    // ---------- depth and light ----------
    // draw on its own transparent sheet; res < 1 renders small so that enlarging it reads as lens blur
    static Bitmap Pane(Matrix cam, float res, Action<Graphics> draw)
    {
        var b = new Bitmap((int)(W * res), (int)(H * res), PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(b)) { g.SmoothingMode = SmoothingMode.AntiAlias; g.ScaleTransform(res, res); g.MultiplyTransform(cam); draw(g); }
        return b;
    }
    static void Put(Graphics g, Bitmap b)
    {
        using (b)
        using (var ia = new ImageAttributes()) { ia.SetWrapMode(WrapMode.TileFlipXY); g.InterpolationMode = InterpolationMode.HighQualityBilinear; g.DrawImage(b, new Rectangle(0, 0, W, H), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel, ia); }
    }
    // cel shadow on the side away from the light, hot rim on the side facing it
    static void Relight(Bitmap b, double mul, Color rim, int rimDx, int rimDy)
    {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        int n = d.Stride * b.Height, w = b.Width, h = b.Height;
        var src = new byte[n]; Marshal.Copy(d.Scan0, src, 0, n); var o = (byte[])src.Clone();
        Func<int, int, bool> solid = (x, y) => x < 0 || x >= w || y < 0 || y >= h || src[y * d.Stride + x * 4 + 3] > 110;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * d.Stride + x * 4; if (src[i + 3] == 0) continue;
                double bl = src[i], gr = src[i + 1], re = src[i + 2];
                double kr = mul, kg = mul, kb = mul;
                if (!solid(x - 28, y + 20)) { kr *= 0.60; kg *= 0.48; kb *= 0.66; }       // cool shadow side
                bl *= kb; gr *= kg; re *= kr;
                if (!solid(x + rimDx, y + rimDy)) { bl = bl * 0.12 + rim.B * 0.88; gr = gr * 0.12 + rim.G * 0.88; re = re * 0.12 + rim.R * 0.88; }
                o[i] = (byte)Math.Min(255, bl); o[i + 1] = (byte)Math.Min(255, gr); o[i + 2] = (byte)Math.Min(255, re);
            }
        Marshal.Copy(o, 0, d.Scan0, n); b.UnlockBits(d);
    }
    // the silhouette again, in one colour: used for ground shadows and the dark halo that lifts a figure off the backdrop
    static void Silhouette(Graphics g, Bitmap b, float alpha, PointF[] dest, Color c)
    {
        var m = new ColorMatrix(new[] { new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, alpha, 0 }, new float[] { c.R / 255f, c.G / 255f, c.B / 255f, 0, 1 } });
        using (var ia = new ImageAttributes()) { ia.SetColorMatrix(m); g.DrawImage(b, dest, new Rectangle(0, 0, b.Width, b.Height), GraphicsUnit.Pixel, ia); }
    }
    static void CastShadow(Graphics g, Bitmap fig, float feet, float alpha)
    {
        using (var small = new Bitmap(fig, W / 6, H / 6))
        {
            // flatten about the feet line and lean away from the light
            float k = -0.30f, lean = 0.55f;
            Func<float, float, PointF> map = (x, y) => P(x + (feet - y) * -lean, feet + (y - feet) * k);
            Silhouette(g, small, alpha, new[] { map(0, 0), map(W, 0), map(0, H) }, C(24, 6, 28));
        }
    }
    static void Halo(Graphics g, Bitmap fig, float alpha, Color c)
    {
        using (var small = new Bitmap(fig, W / 14, H / 14)) Silhouette(g, small, alpha, new[] { P(-14, -6), P(W + 14, -6), P(-14, H + 22) }, c);
    }
    static void Glow(Graphics g, Color c, double x, double y, double rx, double ry)
    {
        using (var p = new GraphicsPath())
        {
            p.AddEllipse((float)(x - rx), (float)(y - ry), (float)(rx * 2), (float)(ry * 2));
            using (var b = new PathGradientBrush(p) { CenterColor = c, SurroundColors = new[] { Color.FromArgb(0, c) } }) g.FillPath(b, p);
        }
    }

    // ---------- world ----------
    static void Sky(Graphics g, double t)
    {
        var area = new Rectangle(-100, -100, W + 200, 1500);
        using (var b = new LinearGradientBrush(area, Color.Black, Color.White, 90f))
        {
            b.InterpolationColors = new ColorBlend { Colors = new[] { C(8, 6, 30), C(46, 14, 66), C(158, 34, 66), C(255, 112, 40), C(255, 214, 120) }, Positions = new[] { 0f, 0.3f, 0.55f, 0.76f, 1f } };
            g.FillRectangle(b, area);
        }
        var r = new Random(4);
        for (int i = 0; i < 90; i++) { double s = 1.5 + r.NextDouble() * 3; Oval(g, C(255, 240, 220, 60 + r.Next(150)), r.Next(W), r.Next(520), s, s); }
        Glow(g, C(255, 224, 150, 220), 820, 900, 620, 560);
        Oval(g, C(255, 244, 205), 820, 900, 175, 175);
        // the asteroid is already on its way
        double ax = 800 - t * 20, ay = 430 + t * 30;
        using (var p = new Pen(new LinearGradientBrush(P(ax + 420, ay - 420), P(ax, ay), C(255, 120, 40, 0), C(255, 236, 180, 235)), 52) { EndCap = LineCap.Round }) g.DrawLine(p, P(ax + 400, ay - 400), P(ax, ay));
        Glow(g, C(255, 150, 60, 240), ax, ay, 250, 250); Glow(g, C(255, 240, 200, 255), ax, ay, 110, 110); var rock = new PointF[11]; var rr = new Random(8);
        for (int i = 0; i < rock.Length; i++) { double an = i * Math.PI * 2 / rock.Length + t * 1.4, rad = 46 + rr.Next(28); rock[i] = P(ax + Math.Cos(an) * rad, ay + Math.Sin(an) * rad); }
        Poly(g, C(255, 214, 120), rock);
        for (int i = 0; i < rock.Length; i++) rock[i] = P(ax + 10 + (rock[i].X - ax) * 0.82, ay - 12 + (rock[i].Y - ay) * 0.82);
        Poly(g, C(70, 28, 42), rock);
        Oval(g, C(255, 120, 50), ax - 4, ay - 6, 11, 8); Oval(g, C(255, 150, 60), ax + 28, ay - 30, 8, 7);
    }
    static void Mountains(Graphics g, double d)
    {
        Layer(g, d * 0.05, 760, 4, (gg, x, n) =>
        {
            float top = 740 + (n % 3) * 90;
            Poly(gg, C(122, 38, 82), P(x - 90, 1400), P(x + 280, top), P(x + 380, top), P(x + 770, 1400));
            Glow(gg, C(255, 130, 50, 190), x + 330, top, 110, 70);
            for (int i = 0; i < 6; i++) Oval(gg, C(60, 22, 66, 80), x + 340 - i * 40, top - 40 - i * 62, 40 + i * 16, 36 + i * 12);
        });
    }
    static void Trees(Graphics g, double d, double par, double spacing, float width, int baseTop, Color c)
    {
        Layer(g, d * par, spacing, (int)(1500 / spacing) + 3, (gg, x, n) =>
        {
            float top = baseTop + (Math.Abs(n) * 97 % 220);
            Line(gg, c, width, P(x + 100, 1400), P(x + 124, top));
            for (int k = 0; k < 7; k++)
            {
                double a = Math.PI * (0.95 + k * 0.185);
                var tip = P(x + 124 + Math.Cos(a) * 210, top + Math.Sin(a) * 60 + 70);
                var mid = P(x + 124 + Math.Cos(a) * 130, top + Math.Sin(a) * 120);
                Poly(gg, c, P(x + 124, top - width * 0.5), mid, tip, P(mid.X, mid.Y + width * 1.3), P(x + 124, top + width * 0.6));
            }
            for (int k = 0; k < 4; k++) Oval(gg, c, x + 40 + k * 70, 1330 - (k % 2) * 30, 90, 90);
        });
    }
    static void Rays(Graphics g, double t)
    {
        for (int i = 0; i < 7; i++)
        {
            double a = Math.PI * (0.30 + i * 0.12) + 0.025 * Math.Sin(t * 0.8 + i), w = 0.025 + (i % 3) * 0.012;
            Poly(g, C(255, 205, 130, 22), P(820, 900), P(820 + Math.Cos(a - w) * 1600, 900 + Math.Sin(a - w) * 1600), P(820 + Math.Cos(a + w) * 1600, 900 + Math.Sin(a + w) * 1600));
            Poly(g, C(255, 205, 130, 14), P(820, 900), P(820 - Math.Cos(a - w) * 1600, 900 - Math.Sin(a - w) * 1600), P(820 - Math.Cos(a + w) * 1600, 900 - Math.Sin(a + w) * 1600));
        }
    }
    static void Earth(Graphics g, double d)
    {
        var top = new Rectangle(-100, (int)Ground - 72, W + 200, 720);
        using (var b = new LinearGradientBrush(top, C(232, 128, 66), C(34, 12, 30), 90f))
        {
            b.InterpolationColors = new ColorBlend { Colors = new[] { C(240, 140, 70), C(150, 70, 52), C(78, 32, 44), C(22, 8, 24) }, Positions = new[] { 0f, 0.14f, 0.42f, 1f } };
            g.FillRectangle(b, top);
        }
        Glow(g, C(255, 214, 130, 170), 800, Ground - 20, 560, 100);
        Layer(g, d, 150, 10, (gg, x, n) =>
        {
            int a = Math.Abs(n);
            double rx = 24 + a % 3 * 10, ox = x + a * 53 % 90, oy = Ground + 60 + a * 71 % 300;
            Oval(gg, C(28, 8, 24, 150), ox - 16, oy + 8, rx * 1.2, 11);
            Oval(gg, C(128, 66, 54), ox, oy, rx, 13);
            Oval(gg, C(255, 166, 96, 200), ox + 5, oy - 6, rx * 0.65, 5);
            Line(gg, C(255, 184, 110, 150), 7, P(x, Ground + 12), P(x + 60, Ground + 12));
        });
    }
    static void Front(Graphics g, double t)
    {
        Layer(g, t * Speed * 1.9, 760, 4, (gg, x, n) =>
        {
            for (int k = -4; k <= 4; k++)
            {
                var a = P(x + 200, 1960); var m = P(x + 200 + k * 55, 1650 + Math.Abs(k) * 34); var e = P(x + 200 + k * 125, 1660 + Math.Abs(k) * 70);
                Poly(gg, C(12, 8, 24), a, P(m.X - 30, m.Y), e, P(m.X + 34, m.Y + 36));
            }
        });
    }
    static void Embers(Graphics g, double t)
    {
        var r = new Random(21);
        for (int i = 0; i < 70; i++)
        {
            double x = Frac(r.NextDouble() - t * (0.18 + r.NextDouble() * 0.5)) * (W + 200) - 100, y = 300 + r.NextDouble() * 1400 + 40 * Math.Sin(t * 3 + i), s = 2 + r.NextDouble() * 6;
            Glow(g, C(255, 140, 50, 150), x, y, s * 3, s * 3); Oval(g, C(255, 232, 170, 230), x, y, s * 0.6, s * 0.6);
        }
    }

    static void Dust(Graphics g, double t, double period, double phase, float x, float size, double drift)
    {
        for (int back = 0; back < 3; back++)
        {
            double hit = (Math.Floor(t / period - phase) - back + phase) * period, age = t - hit;
            if (age < 0 || age > 0.5) continue;
            for (int i = 0; i < 5; i++) Glow(g, C(255, 184, 120, (int)(230 * (1 - age / 0.5))), x - age * drift + (i - 2) * size * 0.8, Ground - 6 - i % 2 * size * 0.5 - age * 90, size * (1.0 + age * 3), size * (0.8 + age * 2.4));
        }
    }

    public static void Frames(string dir, int fps, double seconds)
    {
        int n = (int)(fps * seconds);
        System.Threading.Tasks.Parallel.For(0, n, f =>
        {
            double t = f / (double)fps, d = t * Speed;
            // log arrives under Pip at t = 3.0
            double jt = Cl((t - 2.66) / 0.68), air = 4 * 250 * jt * (1 - jt), tuck = Cl(Math.Sin(Math.PI * jt) * 1.8);
            float px = (float)(700 + 25 * Math.Sin(t * 1.7) - 40 * Math.Exp(-Math.Pow((t - 4.4) / 0.5, 2)));
            float rx = (float)(10 + 22 * t);
            double lunge = 150 * Math.Exp(-Math.Pow((t - 4.35) / 0.22, 2));
            double stepAge = Frac(t / 0.5) * 0.5, shake = 16 * Math.Exp(-stepAge * 14);
            double zoom = 1.2 + 0.08 * Cl((t - 3.6) / 1.2);
            using (var cam = new Matrix())
            using (var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb))
            using (var g = Graphics.FromImage(bmp))
            {
                cam.Translate(540, 1100); cam.Scale((float)zoom, (float)zoom); cam.Translate(-540, (float)(-1100 + shake * Math.Sin(t * 90)));
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Transform = cam; Sky(g, t); g.ResetTransform();
                Put(g, Pane(cam, 0.13f, gg => Mountains(gg, d)));
                Put(g, Pane(cam, 0.22f, gg => Trees(gg, d, 0.16, 290, 24, 860, C(116, 34, 72))));
                g.Transform = cam; Glow(g, C(255, 168, 90, 150), 700, 1220, 900, 260); g.ResetTransform();
                Put(g, Pane(cam, 0.42f, gg => Trees(gg, d, 0.42, 520, 40, 700, C(40, 12, 46))));
                g.Transform = cam; Rays(g, t); Earth(g, d);
                double logX = px + (3.0 - t) * Speed;
                if (logX > -300 && logX < 1500)
                {
                    Oval(g, C(24, 6, 28, 150), logX - 20, Ground + 2, 130, 18);
                    Limb(g, C(120, 76, 46), 96, P(logX - 20, Ground - 45), P(logX + 50, Ground - 45));
                    Line(g, C(255, 180, 100), 10, P(logX - 15, Ground - 86), P(logX + 48, Ground - 86));
                    Oval(g, Ink, logX + 55, Ground - 45, 36, 52); Oval(g, C(236, 180, 112), logX + 55, Ground - 45, 29, 45); Oval(g, C(160, 104, 64), logX + 55, Ground - 45, 12, 20);
                }
                g.ResetTransform();
                using (var rex = Pane(cam, 1f, gg => Rex(gg, t, rx, lunge)))
                using (var girl = Pane(cam, 1f, gg => Girl(gg, t, px, air, tuck, 1.22f)))
                {
                    var feet = new[] { P(px, Ground) }; cam.TransformPoints(feet);
                    Relight(rex, 0.80, C(255, 150, 72), 9, -7);
                    Relight(girl, 0.97, C(255, 238, 190), 9, -8);
                    CastShadow(g, rex, feet[0].Y, 0.45f);
                    CastShadow(g, girl, feet[0].Y, 0.5f);
                    g.Transform = cam; Dust(g, t, 0.5, 0, rx + 110, 40, 700); g.ResetTransform();
                    Halo(g, rex, 0.45f, C(30, 6, 36));
                    g.DrawImageUnscaled(rex, 0, 0);
                    Halo(g, girl, 0.7f, C(26, 4, 34));
                    g.DrawImageUnscaled(girl, 0, 0);
                }
                g.Transform = cam; if (jt <= 0 || jt >= 1) Dust(g, t, Cycle / 2, 0, px + 80, 18, 500); g.ResetTransform();
                Embers(g, t);
                Put(g, Pane(cam, 0.07f, gg => Front(gg, t)));
                // darken the corners to pull the eye to the middle
                using (var p = new GraphicsPath())
                {
                    p.AddEllipse(-560, -420, W + 1120, H + 840);
                    using (var b = new PathGradientBrush(p) { CenterColor = Color.FromArgb(0, 6, 0, 16), SurroundColors = new[] { C(6, 0, 16, 235) }, CenterPoint = P(620, 1120) })
                    {
                        b.Blend = new Blend { Positions = new[] { 0f, 0.42f, 1f }, Factors = new[] { 0f, 1f, 1f } };
                        b.Blend = new Blend { Positions = new[] { 0f, 0.5f, 1f }, Factors = new[] { 1f, 0f, 0f } };
                        b.InterpolationColors = new ColorBlend { Colors = new[] { C(6, 0, 16, 235), C(6, 0, 16, 60), C(6, 0, 16, 0), C(6, 0, 16, 0) }, Positions = new[] { 0f, 0.24f, 0.45f, 1f } };
                        g.FillPath(b, p);
                    }
                }
                bmp.Save(dir + "\\f" + f.ToString("D4") + ".png", ImageFormat.Png);
            }
        });
    }
}
