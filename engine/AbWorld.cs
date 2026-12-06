using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// The lensing "world": galaxy cluster WHL0137-08, the Sunrise Arc and Earendel (artist's impression).
public static partial class Ab
{
    class Gal { public double x, y, s, q, rot, br; public int kind; public Color c; }
    static List<Gal> gals;
    static List<double[]> arcPts;          // x, y, size, brightness
    public const double ArcR = 360, EarAng = 262;
    public static double EarX { get { return ArcR * Math.Cos(EarAng * Math.PI / 180); } }
    public static double EarY { get { return ArcR * Math.Sin(EarAng * Math.PI / 180); } }

    static void BuildWorld()
    {
        if (gals != null) return;
        var r = new Random(77); var list = new List<Gal>();
        list.Add(new Gal { x = 12, y = 18, s = 130, q = 0.78, rot = 25, br = 1.0, kind = 0, c = Color.FromArgb(255, 232, 195) });
        for (int i = 0; i < 85; i++)
        {
            double rr = 470 * Math.Pow(r.NextDouble(), 0.75), th = r.NextDouble() * 6.283;
            list.Add(new Gal { x = rr * Math.Cos(th) * 1.15, y = rr * Math.Sin(th) * 0.9, s = 10 + 38 * Math.Pow(r.NextDouble(), 2.5), q = 0.55 + 0.45 * r.NextDouble(), rot = r.NextDouble() * 180, br = 0.6 + 0.4 * r.NextDouble(), kind = 0, c = Color.FromArgb(255, 225 + r.Next(25), 180 + r.Next(40)) });
        }
        for (int i = 0; i < 9; i++)
        {
            double rr = 250 + 500 * r.NextDouble(), th = r.NextDouble() * 6.283;
            list.Add(new Gal { x = rr * Math.Cos(th) * 1.3, y = rr * Math.Sin(th), s = 45 + 45 * r.NextDouble(), q = 0.35 + 0.6 * r.NextDouble(), rot = r.NextDouble() * 180, br = 0.8, kind = 1, c = Color.FromArgb(255, 220, 235, 255) });
        }
        for (int i = 0; i < 260; i++)   // faint distant background galaxies
            list.Add(new Gal { x = (r.NextDouble() * 2 - 1) * 1500, y = (r.NextDouble() * 2 - 1) * 900, s = 3 + 9 * r.NextDouble(), q = 0.4 + 0.6 * r.NextDouble(), rot = r.NextDouble() * 180, br = 0.25 + 0.35 * r.NextDouble(), kind = 2, c = Color.FromArgb(255, 255, 170 + r.Next(60), 140 + r.Next(80)) });
        gals = list;
        arcPts = new List<double[]>();
        for (int i = 0; i < 420; i++)
        {
            double a0 = 226, a1 = 300, u = i / 419.0, ang = Mix(a0, a1, u) * Math.PI / 180;
            double prof = Math.Sin(Math.PI * u); prof = Math.Pow(prof, 0.6);
            double off = (r.NextDouble() - 0.5) * 10 * prof;
            double rr = ArcR + off;
            double knot = Fbm(u * 9, 0.5, 21, 3);
            arcPts.Add(new[] { rr * Math.Cos(ang), rr * Math.Sin(ang), Mix(5, 12, prof) * (0.7 + 0.6 * r.NextDouble()), prof * (0.45 + 0.8 * knot) });
        }
    }

    public class WorldOpt
    {
        public double arcGlow = 0, crit = 0, earA = 1, earSize = 1, labelA = 0, galA = 1, impression = 1, nebA = 0.45, starA = 1, flicker = 0;
        public string neb = "teal";
    }

    // zoom: screen px per world unit; (cx,cy): world point at screen centre.
    public static void World(Graphics g, double t, double zoom, double cx, double cy, WorldOpt o)
    {
        BuildWorld();
        Space(g, t, cx * 0.3 * Math.Min(zoom, 3), cy * 0.3 * Math.Min(zoom, 3), zoom, o.neb, o.nebA, o.starA);
        Func<double, double> SX = x => W / 2.0 + (x - cx) * zoom;
        Func<double, double> SY = y => H / 2.0 + (y - cy) * zoom;
        double ga = o.galA;
        foreach (var q in gals)
        {
            double sx = SX(q.x), sy = SY(q.y), s = q.s * zoom;
            if (s > 900) continue;
            double a = ga * q.br * (q.kind == 2 ? 0.8 : 1) * (1 - Lin(s, 260, 900));
            if (q.kind == 0)
            {
                Sprite(g, GlowBmp(), sx, sy, s * 3.2, s * 3.2 * q.q, q.rot, q.c, a * 0.18);
                Sprite(g, EllBmp(), sx, sy, s * 1.6, s * 1.6 * q.q, q.rot, q.c, a);
            }
            else if (q.kind == 1) Sprite(g, SpiralBmp(), sx, sy, s, s * q.q, q.rot, q.c, a * 0.9);
            else Sprite(g, EllBmp(), sx, sy, Math.Max(2, s), Math.Max(2, s * q.q), q.rot, q.c, a);
        }
        // Sunrise Arc
        foreach (var p in arcPts)
        {
            double sx = SX(p[0]), sy = SY(p[1]), s = p[2] * zoom;
            Color c = Lerp(Color.FromArgb(255, 120, 70), Color.FromArgb(255, 200, 120), p[3]);
            double big = 1 - Lin(s * 1.7, 120, 520);          // huge close-up sprites fade out (no orange screen)
            Sprite(g, GlowBmp(), sx, sy, s * 1.7, s * 1.7, 0, c, Math.Min(1, 0.18 + 0.45 * p[3]) * (0.85 + 0.6 * o.arcGlow) * big);
            if (p[3] > 0.55) Sprite(g, GlowBmp(), sx, sy, s * 0.6, s * 0.6, 0, Color.FromArgb(255, 235, 190), 0.5 * big);
        }
        if (o.arcGlow > 0)
            foreach (var p in arcPts) if (((int)(p[0] * 7)) % 3 == 0) Sprite(g, GlowBmp(), SX(p[0]), SY(p[1]), p[2] * zoom * 6, p[2] * zoom * 6, 0, GoldD, 0.08 * o.arcGlow * (1 - Lin(p[2] * zoom * 6, 200, 700)));
        // close-up: faint warm haze of the host galaxy behind the star
        // critical curve (dashed), crossing the arc at Earendel
        if (o.crit > 0)
        {
            var pts = new List<PointF>();
            int n = 60; double k = EOut(o.crit);
            for (int i = 0; i <= (int)(n * k); i++)
            {
                double u = (i / (double)n - 0.5) * 2;   // -1..1
                double wx = EarX + u * 260 + u * u * 40, wy = EarY + u * 170 - u * u * 55;
                pts.Add(new PointF(F(SX(wx)), F(SY(wy))));
            }
            if (pts.Count > 1)
                using (var p = new Pen(A(Cyan, 0.85 * Lin(o.crit, 0, 0.2)), 3f) { DashStyle = DashStyle.Dash }) g.DrawLines(p, pts.ToArray());
        }
        // Earendel
        if (o.earA > 0)
        {
            double tw = 1 + 0.08 * Math.Sin(t * 2.3) + o.flicker * 0.5 * Math.Sin(t * 37) * Math.Sin(t * 11);
            double sz = (2.6 + 1.6 * Math.Log(Math.Max(1, zoom))) * o.earSize * tw;
            StarPoint(g, SX(EarX), SY(EarY), sz, StarBlue, o.earA);
        }
        if (o.impression > 0) Txt(g, "ARTIST'S IMPRESSION", 18, W - 60, H - 44, Soft, 0.55 * o.impression, 1, Body, FontStyle.Regular, 0, null, 2);
    }
    public static PointF WorldToScreen(double x, double y, double zoom, double cx, double cy) { return new PointF(F(W / 2.0 + (x - cx) * zoom), F(H / 2.0 + (y - cy) * zoom)); }
}
