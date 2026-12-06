using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Episode 3 toolkit: 3D neutron star, spacetime grid, night city, balance, clocks, atoms, HUD. Theme "neutron".
public static partial class Ab
{
    public static void InitNeutron()
    {
        foreach (var k in new[] { "n_open", "n_teaser", "n_title", "n_end", "n_fall", "n_impact", "n_marsh", "n_flash" }) NoTag.Add(k);
        foreach (var k in new[] { "n_title", "n_supernova", "n_flash" }) HardCut.Add(k);
    }
    static double SceneStart(string name) { for (int i = 0; i < N; i++) if (scn[i] == name) return shotT[i]; return 0; }
    static double SceneEnd(string name) { double e = 0; for (int i = 0; i < N; i++) if (scn[i] == name) e = i + 1 < N ? shotT[i + 1] : DUR; return e; }

    struct V3 { public double X, Y, Z; public V3(double x, double y, double z) { X = x; Y = y; Z = z; }
        public static V3 operator +(V3 a, V3 b) { return new V3(a.X + b.X, a.Y + b.Y, a.Z + b.Z); }
        public static V3 operator *(V3 a, double k) { return new V3(a.X * k, a.Y * k, a.Z * k); } }

    // ---------- the neutron star ----------
    // spin: visual turns/s; beamA/fieldA: 0..1; viewTiltDeg tips the spin axis toward the camera; magnetar = purple field
    static void NStar(Graphics g, double x, double y, double r, double t, double spin, double beamA, double fieldA, double a = 1,
                      double alphaDeg = 35, double viewTiltDeg = 18, bool magnetar = false, double phase0 = 0)
    {
        if (a <= 0.01 || r < 0.5) return;
        double v = viewTiltDeg * Math.PI / 180, al = alphaDeg * Math.PI / 180, ph = phase0 + 2 * Math.PI * spin * t;
        var S = new V3(0, Math.Cos(v), Math.Sin(v)); var e1 = new V3(1, 0, 0); var e2 = new V3(0, Math.Sin(v), -Math.Cos(v));
        var M = S * Math.Cos(al) + (e1 * Math.Cos(ph) + e2 * Math.Sin(ph)) * Math.Sin(al);
        // perpendiculars to M
        var p1 = Norm(Cross(M, new V3(0.3, 0.1, 0.95))); var p2 = Cross(M, p1);
        Color fc = magnetar ? Color.FromArgb(230, 120, 255) : Color.FromArgb(120, 190, 255);
        Color hot = Color.FromArgb(225, 240, 255), limb = magnetar ? Color.FromArgb(150, 110, 255) : Color.FromArgb(90, 150, 255);
        // halo
        Glow(g, x, y, r * 7, limb, a * 0.28);
        Glow(g, x, y, r * 2.6, Color.FromArgb(170, 210, 255), a * 0.55);
        // back beams + back field lines
        for (int sgn = -1; sgn <= 1; sgn += 2) if (M.Z * sgn < 0) Beam(g, x, y, r, M * sgn, beamA * a);
        if (fieldA > 0.01) FieldLines(g, x, y, r, M, p1, p2, t, fieldA * a, fc, false);
        // body
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(F(x - r), F(y - r), F(2 * r), F(2 * r));
            using (var br = new PathGradientBrush(p) { CenterColor = A(hot, a), SurroundColors = new[] { A(limb, a) }, FocusScales = new PointF(0.55f, 0.55f), CenterPoint = new PointF(F(x - r * 0.2), F(y - r * 0.25)) }) g.FillPath(br, p);
        }
        // rotating surface structure
        var rnd = new Random(19);
        for (int i = 0; i < 70; i++)
        {
            double lat = Math.Asin(rnd.NextDouble() * 2 - 1), lon = rnd.NextDouble() * 6.283 + ph * 0.999;
            var P = (e1 * Math.Cos(lon) + e2 * Math.Sin(lon)) * Math.Cos(lat) + S * Math.Sin(lat);
            if (P.Z <= 0) continue;
            double sz = r * (0.08 + 0.1 * rnd.NextDouble());
            Glow(g, x + P.X * r * 0.97, y - P.Y * r * 0.97, sz, i % 4 == 0 ? Color.FromArgb(40, 80, 200) : Color.White, a * 0.35 * P.Z);
        }
        // hot spots at the magnetic poles
        for (int sgn = -1; sgn <= 1; sgn += 2)
        {
            var P = M * sgn; if (P.Z < -0.15) continue;
            double vis = C01(P.Z + 0.15);
            Glow(g, x + P.X * r, y - P.Y * r, r * 0.55, Color.FromArgb(200, 235, 255), a * vis);
            Glow(g, x + P.X * r, y - P.Y * r, r * 0.22, Color.White, a * vis);
        }
        if (fieldA > 0.01) FieldLines(g, x, y, r, M, p1, p2, t, fieldA * a, fc, true);
        for (int sgn = -1; sgn <= 1; sgn += 2) if (M.Z * sgn >= 0) Beam(g, x, y, r, M * sgn, beamA * a);
    }
    static V3 Cross(V3 a, V3 b) { return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X); }
    static V3 Norm(V3 a) { double l = Math.Sqrt(a.X * a.X + a.Y * a.Y + a.Z * a.Z); return a * (1 / Math.Max(1e-9, l)); }
    static void Beam(Graphics g, double x, double y, double r, V3 d, double a)
    {
        if (a <= 0.01) return;
        double px = d.X, py = -d.Y, l = Math.Sqrt(px * px + py * py);
        double toward = Math.Pow(C01(d.Z), 6);        // beam pointing at camera: a flash
        if (l > 0.05)
        {
            double ang = Math.Atan2(py, px) * 180 / Math.PI, L = r * 16 * l;
            double bx = x + px / l * (r + L / 2), by = y + py / l * (r + L / 2);
            Sprite(g, GlowBmp(), bx, by, L, r * 2.2, ang, Color.FromArgb(150, 200, 255), a * 0.45);
            Sprite(g, GlowBmp(), bx, by, L * 0.9, r * 0.7, ang, Color.White, a * 0.75);
        }
        if (toward > 0.01) { Glow(g, x + d.X * r, y - d.Y * r, r * 9, Color.FromArgb(190, 220, 255), a * toward * 0.8); }
    }
    static void FieldLines(Graphics g, double x, double y, double r, V3 M, V3 p1, V3 p2, double t, double a, Color c, bool front)
    {
        for (int set = 0; set < 2; set++)
            for (int k = 0; k < 7; k++)
            {
                double psi = k * 2 * Math.PI / 7 + set * 0.4, Lr = set == 0 ? 3.4 : 6.5;
                var u = p1 * Math.Cos(psi) + p2 * Math.Sin(psi);
                double th0 = Math.Asin(Math.Sqrt(1 / Lr));
                PointF prev = PointF.Empty; bool hasPrev = false; int nseg = 44;
                for (int j = 0; j <= nseg; j++)
                {
                    double th = th0 + (Math.PI - 2 * th0) * j / nseg, rr = Lr * Math.Sin(th) * Math.Sin(th);
                    var P = (M * Math.Cos(th) + u * Math.Sin(th)) * rr;
                    bool hidden = P.Z < 0 && P.X * P.X + P.Y * P.Y < 1;
                    bool isFront = P.Z >= 0;
                    var q = new PointF(F(x + P.X * r), F(y - P.Y * r));
                    if (hasPrev && !hidden && isFront == front)
                        using (var pen = new Pen(A(c, a * (set == 0 ? 0.55 : 0.3) * (isFront ? 1 : 0.6)), F(Math.Max(1.2, r * 0.03)))) g.DrawLine(pen, prev, q);
                    prev = q; hasPrev = !hidden;
                    // flowing plasma beads
                    double s = ((t * 0.35 + k * 0.13 + set * 0.5) % 1.0) * nseg;
                    if (!hidden && isFront == front && Math.Abs(j - s) < 0.5) Glow(g, q.X, q.Y, r * 0.12, Color.White, a * 0.9);
                }
            }
    }

    // ---------- 3D projection ----------
    static bool P3(double X, double Y, double Z, double yaw, double pitch, double dist, double f, double cx, double cy, out PointF p, out double zc)
    {
        double cyw = Math.Cos(yaw), syw = Math.Sin(yaw);
        double x1 = X * cyw - Z * syw, z1 = X * syw + Z * cyw;
        double cp = Math.Cos(pitch), sp = Math.Sin(pitch);
        double y2 = Y * cp + z1 * sp, z2 = -Y * sp + z1 * cp + dist;
        zc = z2;
        if (z2 < 0.5) { p = PointF.Empty; return false; }
        p = new PointF(F(cx + x1 * f / z2), F(cy - y2 * f / z2)); return true;
    }

    // spacetime grid with a gravity well (and optional ripples). Units: grid spans [-S,S].
    static void GridWell(Graphics g, double t, double cx, double cy, double depth, double wellR, double yaw, double pitch, double dist, double f,
                         double rippleA, double rippleK, double rippleW, double a, Color c, double S = 30, int n = 30, double ox = 0, double oz = 0)
    {
        if (a <= 0.01) return;
        Func<double, double, double> h = (X, Z) =>
        {
            double r = Math.Sqrt((X - ox) * (X - ox) + (Z - oz) * (Z - oz));
            double y = -depth * wellR / Math.Sqrt(r * r + wellR * wellR);
            if (rippleA > 0) y += rippleA * Math.Sin(r * rippleK - t * rippleW) / (1 + r * 0.15);
            return y;
        };
        for (int dir = 0; dir < 2; dir++)
            for (int i = 0; i <= n; i++)
            {
                double u = -S + 2 * S * i / n; PointF prev = PointF.Empty; bool hp = false; double zp = 0;
                for (int j = 0; j <= 80; j++)
                {
                    double w = -S + 2 * S * j / 80.0, X = dir == 0 ? u : w, Z = dir == 0 ? w : u;
                    PointF q; double zc;
                    bool ok = P3(X, h(X, Z), Z, yaw, pitch, dist, f, cx, cy, out q, out zc);
                    if (ok && hp)
                    {
                        double fade = C01(1 - Math.Sqrt(X * X + Z * Z) / (S * 1.05));
                        using (var pen = new Pen(A(c, a * (0.25 + 0.6 * fade)), F(Math.Max(1, 2.6 * 30 / Math.Max(5, zc))))) g.DrawLine(pen, prev, q);
                    }
                    prev = q; hp = ok; zp = zc;
                }
            }
    }

    // ---------- night city from above (units km) ----------
    static void City(Graphics g, double t, double cx, double cy, double yaw, double pitch, double dist, double f, double a, double ringA)
    {
        var r = new Random(2024);
        PointF q; double zc;
        // river
        var riv = new List<PointF>();
        for (double X = -45; X <= 45; X += 1) { if (P3(X, 0, 4 * Math.Sin(X * 0.12) + 2 * Math.Sin(X * 0.31), yaw, pitch, dist, f, cx, cy, out q, out zc)) riv.Add(q); }
        if (riv.Count > 1) using (var pen = new Pen(Color.FromArgb(B(200 * a), 6, 14, 34), 14f)) g.DrawLines(pen, riv.ToArray());
        // streets
        using (var pen = new Pen(Color.FromArgb(B(70 * a), 255, 170, 80), 2f))
            for (int i = 0; i < 160; i++)
            {
                double rr = r.NextDouble() * 30, a0 = r.NextDouble() * 6.283, X0 = rr * Math.Cos(a0), Z0 = rr * Math.Sin(a0), L = 2 + r.NextDouble() * 5;
                double ang = (i % 2 == 0 ? 0 : Math.PI / 2) + Math.Floor(rr / 8) * 0.35;   // street grids, rotated per district
                PointF q2; double z2;
                if (P3(X0 - Math.Cos(ang) * L, 0, Z0 - Math.Sin(ang) * L, yaw, pitch, dist, f, cx, cy, out q, out zc) && P3(X0 + Math.Cos(ang) * L, 0, Z0 + Math.Sin(ang) * L, yaw, pitch, dist, f, cx, cy, out q2, out z2)) g.DrawLine(pen, q, q2);
            }
        // warm sky-glow over the centre, then the lights
        if (P3(0, 0, 0, yaw, pitch, dist, f, cx, cy, out q, out zc)) Sprite(g, GlowBmp(), q.X, q.Y, 30 * f / zc * 2.6, 30 * f / zc * 1.1, 0, Color.FromArgb(255, 150, 70), a * 0.45);
        for (int i = 0; i < 4200; i++)
        {
            double rr = -9 * Math.Log(1 - r.NextDouble() * 0.97), an = r.NextDouble() * 6.283;
            double X = rr * Math.Cos(an), Z = rr * Math.Sin(an);
            double pick = r.NextDouble(), rv = r.NextDouble();
            if (!P3(X, 0, Z, yaw, pitch, dist, f, cx, cy, out q, out zc)) continue;
            double s = Math.Max(2.4, 190 / zc * (0.6 + rv));
            Color col = pick < 0.7 ? Color.FromArgb(255, 180, 90) : pick < 0.9 ? Color.FromArgb(255, 235, 180) : Color.FromArgb(170, 210, 255);
            Glow(g, q.X, q.Y, s * 2.2, col, a * (0.55 + 0.08 * Math.Sin(t * 2 + i) + 0.35 * rv));
            if (rv > 0.85) Disc(g, q.X, q.Y, s * 0.35, Color.FromArgb(255, 245, 220), a * 0.9);
        }
        // the ring road (~25 km radius)
        if (ringA > 0.01)
        {
            var ring = new List<PointF>();
            for (int k = 0; k <= 120; k++) { double an = k * 2 * Math.PI / 120; if (P3(25 * Math.Cos(an), 0, 25 * Math.Sin(an) * 0.92, yaw, pitch, dist, f, cx, cy, out q, out zc)) ring.Add(q); }
            if (ring.Count > 2)
            {
                using (var pen = new Pen(A(Color.FromArgb(255, 200, 60), ringA * 0.35), 16f)) g.DrawLines(pen, ring.ToArray());
                using (var pen = new Pen(A(Color.FromArgb(255, 235, 150), ringA), 4f)) g.DrawLines(pen, ring.ToArray());
            }
        }
    }

    // ---------- props ----------
    static void Balance(Graphics g, double cx, double cy, double half, double tiltDeg, double a, Action<double, double> left, Action<double, double> right)
    {
        double tr = tiltDeg * Math.PI / 180;
        double lx = cx - half * Math.Cos(tr), ly = cy - half * Math.Sin(tr), rx = cx + half * Math.Cos(tr), ry = cy + half * Math.Sin(tr);
        using (var br = new SolidBrush(A(Color.FromArgb(120, 140, 180), a))) g.FillPolygon(br, new[] { new PointF(F(cx), F(cy)), new PointF(F(cx - 70), F(cy + 420)), new PointF(F(cx + 70), F(cy + 420)) });
        Line(g, lx, ly, rx, ry, Color.FromArgb(200, 215, 240), 12, a);
        Disc(g, cx, cy, 16, Color.White, a);
        foreach (var side in new[] { -1, 1 })
        {
            double px = side < 0 ? lx : rx, py = side < 0 ? ly : ry, pany = py + 230;
            Line(g, px, py, px - 110, pany, Color.FromArgb(160, 175, 210), 3, a); Line(g, px, py, px + 110, pany, Color.FromArgb(160, 175, 210), 3, a);
            using (var p = new Pen(A(Color.FromArgb(200, 215, 240), a), 8f)) g.DrawArc(p, F(px - 130), F(pany - 40), 260, 80, 0, 180);
            if (side < 0) left(px, pany); else right(px, pany);
        }
    }
    static void Person(Graphics g, double x, double y, double h, Color c, double a)
    {
        if (a <= 0.01) return;
        Disc(g, x, y - h * 0.82, h * 0.13, c, a);
        using (var p = new Pen(A(c, a), F(Math.Max(1, h * 0.2))) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(p, F(x), F(y - h * 0.62), F(x), F(y - h * 0.2));
        Line(g, x, y - h * 0.22, x - h * 0.13, y, c, Math.Max(1, h * 0.12), a); Line(g, x, y - h * 0.22, x + h * 0.13, y, c, Math.Max(1, h * 0.12), a);
    }
    static void Clock(Graphics g, double x, double y, double r, double secs, Color c, double a, string label)
    {
        Glow(g, x, y, r * 1.8, c, a * 0.35);
        Disc(g, x, y, r, Color.FromArgb(235, 240, 250), a);
        Ring(g, x, y, r, c, r * 0.08, a);
        for (int k = 0; k < 12; k++) { double an = k * Math.PI / 6; Line(g, x + Math.Sin(an) * r * 0.78, y - Math.Cos(an) * r * 0.78, x + Math.Sin(an) * r * 0.9, y - Math.Cos(an) * r * 0.9, Color.FromArgb(30, 35, 55), r * 0.04, a); }
        double sa = secs / 60 * 2 * Math.PI, ma = secs / 3600 * 2 * Math.PI * 12;
        Line(g, x, y, x + Math.Sin(ma) * r * 0.55, y - Math.Cos(ma) * r * 0.55, Color.FromArgb(30, 35, 55), r * 0.07, a);
        Line(g, x, y, x + Math.Sin(sa) * r * 0.82, y - Math.Cos(sa) * r * 0.82, Color.FromArgb(230, 50, 50), r * 0.025, a);
        Disc(g, x, y, r * 0.06, Color.FromArgb(30, 35, 55), a);
        Txt(g, label, r * 0.3, x, y + r * 1.35, c, a, 0, Head, FontStyle.Bold, 6, Ink, 3);
    }
    // atom: nucleus + electron cloud; collapse 0..1 pulls electrons into the nucleus
    static void Atom(Graphics g, double x, double y, double r, double t, double collapse, double stretch, double a)
    {
        double rr = r * (1 - 0.94 * collapse);
        Sprite(g, GlowBmp(), x, y, rr * 2.6 * (1 + stretch * 2), rr * 2.6 / (1 + stretch), 0, Color.FromArgb(90, 160, 255), a * 0.35);
        for (int k = 0; k < 3; k++)
        {
            var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(k * 60 + t * 8));
            using (var p = new Pen(A(Color.FromArgb(150, 200, 255), a * 0.6), 2.5f)) g.DrawEllipse(p, F(-rr * (1 + stretch)), F(-rr * 0.35 / (1 + stretch)), F(2 * rr * (1 + stretch)), F(0.7 * rr / (1 + stretch)));
            double e = t * (2.2 + k * 0.4) + k * 2;
            Glow(g, Math.Cos(e) * rr * (1 + stretch), Math.Sin(e) * rr * 0.35 / (1 + stretch), 14, Color.White, a);
            g.Restore(st);
        }
        Glow(g, x, y, 22 + 30 * collapse, collapse > 0.5 ? Color.FromArgb(120, 190, 255) : Color.FromArgb(255, 160, 120), a);
        Disc(g, x, y, 7 + 10 * collapse, Color.White, a);
    }
    static void Spoon(Graphics g, double x, double y, double s, double rot, double glowA, double a)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(rot)); g.ScaleTransform(F(s), F(s));
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(-90, -60, 180, 120);
            using (var br = new LinearGradientBrush(new RectangleF(-90, -60, 180, 120), Color.FromArgb(B(255 * a), 230, 235, 245), Color.FromArgb(B(255 * a), 110, 120, 140), 70f)) g.FillPath(br, p);
        }
        using (var br = new LinearGradientBrush(new RectangleF(80, -14, 330, 28), Color.FromArgb(B(255 * a), 200, 205, 220), Color.FromArgb(B(255 * a), 120, 125, 145), 90f)) using (var p = RoundRect(80, -14, 330, 28, 14)) g.FillPath(br, p);
        // the neutron-star matter in the bowl
        Glow(g, 0, -8, 120, Color.FromArgb(150, 200, 255), glowA * a * 0.7);
        using (var p = new GraphicsPath()) { p.AddEllipse(-64, -38, 128, 66); using (var br = new PathGradientBrush(p) { CenterColor = A(Color.White, glowA * a), SurroundColors = new[] { A(Color.FromArgb(90, 150, 255), glowA * a) } }) g.FillPath(br, p); }
        g.Restore(st);
    }
    static void GoldRing(Graphics g, double x, double y, double r, double t, double a)
    {
        double tilt = 0.32 + 0.12 * Math.Sin(t * 0.6);
        Glow(g, x, y, r * 2.4, Color.FromArgb(255, 190, 80), a * 0.35);
        for (int pass = 0; pass < 2; pass++)
        {
            // back half then front half
            using (var p = new Pen(A(pass == 0 ? Color.FromArgb(150, 100, 30) : Color.FromArgb(255, 205, 90), a), F(r * 0.22)))
                g.DrawArc(p, F(x - r), F(y - r * tilt), F(2 * r), F(2 * r * tilt), pass == 0 ? 180 : 0, 180);
            if (pass == 1) using (var p = new Pen(A(Color.FromArgb(255, 245, 200), a * 0.8), F(r * 0.05))) g.DrawArc(p, F(x - r * 0.98), F(y - r * tilt * 0.9), F(2 * r * 0.98), F(2 * r * tilt * 0.9), 20, 140);
        }
        for (int k = 0; k < 3; k++) { double an = t * 0.9 + k * 2.1; double gx = x + Math.Cos(an) * r, gy = y + Math.Sin(an) * r * tilt; if (Math.Sin(an) > 0) StarPoint(g, gx, gy, r * 0.05, Color.FromArgb(255, 240, 200), a * 0.9); }
    }
    // HUD for the fall: p = 0..1 progress from 2,000,000 km to the surface (12 km radius)
    static void FallHud(Graphics g, double p, double t, double a)
    {
        if (a <= 0.01) return;
        var nc = NoCam(g); try { FallHudDraw(g, p, t, a); } finally { g.Restore(nc); }
    }
    static void FallHudDraw(Graphics g, double p, double t, double a)
    {
        double rkm = 2.0e6 * Math.Pow(12 / 2.0e6, C01(p)), alt = Math.Max(0, rkm - 12);
        double v = Math.Min(0.6, 0.6 * Math.Sqrt(12 / rkm)), gg = 2.0e11 * Math.Pow(12 / rkm, 2);
        Color c = Color.FromArgb(140, 230, 255);
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        Func<double, string> big = n => n >= 1e9 ? (n / 1e9).ToString("0.0", inv) + " BILLION" : n >= 1e6 ? (n / 1e6).ToString("0.0", inv) + " MILLION" : n.ToString("N0", inv);
        Txt(g, "ALTITUDE", 26, 80, 80, Soft, a * 0.8, -1, Head, FontStyle.Regular, 0, null, 6);
        Txt(g, big(alt) + " KM", 52, 80, 125, c, a, -1, Head, FontStyle.Bold, 4, Ink, 2);
        Txt(g, "SPEED", 26, W - 80, 80, Soft, a * 0.8, 1, Head, FontStyle.Regular, 0, null, 6);
        Txt(g, (v * 100).ToString("0.00", inv) + "% LIGHT", 52, W - 80, 125, v > 0.3 ? Color.FromArgb(255, 120, 90) : c, a, 1, Head, FontStyle.Bold, 4, Ink, 2);
        Txt(g, "GRAVITY", 26, W - 80, H - 150, Soft, a * 0.8, 1, Head, FontStyle.Regular, 0, null, 6);
        Txt(g, big(gg) + " g", 52, W - 80, H - 105, gg > 1e6 ? Color.FromArgb(255, 120, 90) : c, a, 1, Head, FontStyle.Bold, 4, Ink, 2);
        // corner brackets
        using (var pen = new Pen(A(c, a * 0.6), 3f))
            foreach (var cx in new[] { 40, W - 40 }) foreach (var cy in new[] { 40, H - 40 })
            { int sx = cx < W / 2 ? 1 : -1, sy = cy < H / 2 ? 1 : -1; g.DrawLine(pen, cx, cy, cx + 60 * sx, cy); g.DrawLine(pen, cx, cy, cx, cy + 60 * sy); }
        if (Math.Sin(t * 8) > 0) Disc(g, 60, H - 70, 9, Color.FromArgb(255, 70, 60), a);
        Txt(g, "REC", 26, 80, H - 70, Color.FromArgb(255, 90, 80), a, -1, Head, FontStyle.Bold);
    }
    // big in-scene headline that pops in (top area, above the slam band)
    [ThreadStatic] static bool hudOn;
    static void Pop(Graphics g, string s, double size, double x, double y, Color c, double lt, double t0, double a = 1)
    {
        double k = Lin(lt, t0, t0 + 0.3); if (k <= 0 || a <= 0.01) return;
        if (hudOn && y < 260) y += 120;   // keep headlines clear of the fall HUD
        double sc = Back(k);
        var st = NoCam(g); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(Math.Max(0.01, sc)), F(Math.Max(0.01, sc)));
        if (HasDisplay) Txt(g, s, size * 1.08, 0, 0, c, a * C01(k * 3), 0, Display, FontStyle.Regular, size * 0.1, Ink, 1, 0.8);
        else Txt(g, s, size, 0, 0, c, a * C01(k * 3), 0, Head, FontStyle.Bold, size * 0.07, Ink, 2, 0.8);
        g.Restore(st);
    }
    // particle shell explosion (supernova / kilonova)
    static void Blast(Graphics g, double x, double y, double age, double R, int seed, Color c1, Color c2, double a)
    {
        if (age < 0 || a <= 0.01) return;
        double e = EOut(C01(age / 1.6)), e2 = EOut(C01(age / 8));
        var r = new Random(seed);
        // soft gas shell first, then fine bright filaments of debris
        for (int i = 0; i < 70; i++)
        {
            double an = r.NextDouble() * 6.283, rr = R * (0.5 + 0.5 * r.NextDouble()) * (0.35 * e + 0.65 * e2);
            Glow(g, x + Math.Cos(an) * rr, y + Math.Sin(an) * rr * 0.9, R * (0.25 + 0.2 * r.NextDouble()) * (0.4 + e2), i % 2 == 0 ? c1 : c2, a * 0.16);
        }
        for (int i = 0; i < 900; i++)
        {
            double an = r.NextDouble() * 6.283, sp = 0.7 + 0.45 * r.NextDouble(), rr = R * sp * (0.35 * e + 0.65 * e2);
            double tail = 0.06 + 0.1 * r.NextDouble();
            double px = x + Math.Cos(an) * rr, py = y + Math.Sin(an) * rr * 0.9;
            Color cc = i % 3 == 0 ? Color.White : i % 2 == 0 ? c1 : c2;
            Line(g, px, py, x + Math.Cos(an) * rr * (1 - tail), y + Math.Sin(an) * rr * 0.9 * (1 - tail), cc, 1.5 + 2 * r.NextDouble(), a * 0.55 * (1 - 0.4 * e2));
        }
        Ring(g, x, y, R * 1.2 * e, Color.FromArgb(255, 240, 220), 30 * (1 - e) + 2, a * (1 - e));
        Glow(g, x, y, R * 1.3 * (1 - e) + 40, Color.White, a * (1 - e));
    }
}
