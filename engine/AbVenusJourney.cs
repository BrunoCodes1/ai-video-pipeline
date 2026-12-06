using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Venus, told as one continuous fall. Clouds are computed per pixel so they have depth and light.
public static partial class Ab
{
    const int JN = 512;
    static float[] jNoise;
    static readonly object jLock = new object();

    static void JInit()
    {
        lock (jLock)
        {
            if (jNoise != null) return;
            var res = new float[JN * JN];
            var rnd = new Random(1234);
            double amp = 0.5;
            for (int cells = 4; cells <= 256; cells *= 2)
            {
                var grid = new double[cells * cells];
                for (int i = 0; i < grid.Length; i++) grid[i] = rnd.NextDouble();
                for (int y = 0; y < JN; y++)
                    for (int x = 0; x < JN; x++)
                    {
                        double gx = x * (double)cells / JN, gy = y * (double)cells / JN;
                        int x0 = (int)gx, y0 = (int)gy, x1 = (x0 + 1) % cells, y1 = (y0 + 1) % cells;
                        double fx = gx - x0, fy = gy - y0; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
                        double a = grid[y0 * cells + x0] * (1 - fx) + grid[y0 * cells + x1] * fx;
                        double b = grid[y1 * cells + x0] * (1 - fx) + grid[y1 * cells + x1] * fx;
                        res[y * JN + x] += (float)(amp * (a * (1 - fy) + b * fy));
                    }
                amp *= 0.52;
            }
            float lo = 9, hi = -9; foreach (var v in res) { if (v < lo) lo = v; if (v > hi) hi = v; }
            for (int i = 0; i < res.Length; i++) res[i] = (res[i] - lo) / (hi - lo);
            jNoise = res;
        }
    }
    static double JN2(double u, double v)
    {
        u -= Math.Floor(u / JN) * JN; v -= Math.Floor(v / JN) * JN;
        int x0 = (int)u, y0 = (int)v; double fx = u - x0, fy = v - y0; x0 &= JN - 1; y0 &= JN - 1; int x1 = (x0 + 1) & (JN - 1), y1 = (y0 + 1) & (JN - 1);
        double a = jNoise[y0 * JN + x0] * (1 - fx) + jNoise[y0 * JN + x1] * fx, b = jNoise[y1 * JN + x0] * (1 - fx) + jNoise[y1 * JN + x1] * fx;
        return a * (1 - fy) + b * fy;
    }
    static double JS(double a, double b, double x) { double q = (x - a) / (b - a); q = q < 0 ? 0 : q > 1 ? 1 : q; return q * q * (3 - 2 * q); }

    // run a per-pixel shader at half size, then draw it over the whole frame
    delegate void JShader(double x, double y, out double r, out double gr, out double b);
    static void JPaint(Graphics g, double alpha, JShader f)
    {
        JInit();
        int w = 960, h = 540;
        var px = new int[w * h];
        int al = B(255 * alpha);
        System.Threading.Tasks.Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                double r, gr, b; f((i + 0.5) / w * 1.778 - 0.889, (j + 0.5) / h - 0.5, out r, out gr, out b);
                px[j * w + i] = (al << 24) | (B(r) << 16) | (B(gr) << 8) | B(b);
            }
        });
        using (var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb))
        {
            var d = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(px, 0, d.Scan0, px.Length); bmp.UnlockBits(d);
            var old = g.InterpolationMode; g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            using (var ia = new ImageAttributes())
            {
                ia.SetWrapMode(WrapMode.TileFlipXY);
                g.DrawImage(bmp, new Rectangle(-60, -34, W + 120, H + 68), 0, 0, w, h, GraphicsUnit.Pixel, ia);
            }
            g.InterpolationMode = old;
        }
    }

    // looking down on the cloud ocean; alt shrinks as you fall
    static void JCloudSea(Graphics g, double t, double alt, double alpha)
    {
        double hz = -0.16;
        JPaint(g, alpha, (double x, double y, out double r, out double gr, out double b) =>
        {
            double sx = x + 0.34, sy = y - (hz - 0.08), sd = Math.Sqrt(sx * sx + sy * sy);
            double sun = Math.Exp(-sd * 9), halo = Math.Exp(-sd * 2.4);
            if (y <= hz)
            {
                double q = JS(-0.5, hz, y);
                r = 4 + 120 * q * q * q + 255 * sun + 90 * halo; gr = 5 + 80 * q * q * q + 236 * sun + 56 * halo; b = 14 + 52 * q * q * q + 200 * sun + 20 * halo;
                return;
            }
            double z = alt / (y - hz + 0.012), wx = x * z * 62, wz = z * 62 + t * 7;
            double warp = JN2(wx * 0.35 + 90, wz * 0.35) * 42;
            double d = JN2(wx + warp, wz + warp);
            double lit = JN2(wx + warp - 5, wz + warp + 9);
            double shade = 0.5 + (d - lit) * 3.4;
            double puff = JS(0.28, 0.74, d);
            shade = shade < 0 ? 0 : shade > 1 ? 1 : shade;
            r = 92 + 130 * shade + 40 * puff; gr = 56 + 112 * shade + 40 * puff; b = 34 + 68 * shade + 30 * puff;
            double haze = Math.Exp(-(y - hz) * 9);
            r += (228 - r) * haze; gr += (172 - gr) * haze; b += (112 - b) * haze;
            r += 60 * halo; gr += 34 * halo;
        });
    }

    // rounded puffs: folded noise at two sizes
    static double JBillow(double u, double v)
    {
        double a = 1 - Math.Abs(JN2(u, v) * 2 - 1), b = 1 - Math.Abs(JN2(u * 2.3 + 40, v * 2.3 + 17) * 2 - 1), c = JN2(u * 5.1, v * 5.1);
        return a * 0.56 + b * 0.30 + c * 0.14;
    }

    // flying down a shaft of towering cloud: layers rush outward, lit from above, optionally by lightning inside
    static void JCanyon(Graphics g, double travel, double dark, double flash, double fx0, double fy0, double alpha)
    {
        const int N = 8;
        JPaint(g, alpha, (double x, double y, out double r, out double gr, out double b) =>
        {
            double rr = Math.Sqrt(x * x + y * y);
            double far = Math.Exp(-rr * rr * 14);
            double cr = 58 + 150 * far, cg = 34 + 100 * far, cb = 22 + 52 * far;
            cr *= 1 - dark * 0.9; cg *= 1 - dark * 0.9; cb *= 1 - dark * 0.88;
            double fdx = x - fx0, fdy = y - fy0, fl = flash * Math.Exp(-(fdx * fdx + fdy * fdy) * 9);
            cr += 200 * fl; cg += 215 * fl; cb += 255 * fl;
            double baseI = Math.Floor(travel);
            for (int k = N - 1; k >= 0; k--)
            {
                double id = baseI + k + 1, z = (id - travel) / N;           // 1 = far, 0 = at the camera
                double scale = 0.18 + z * 1.5;
                double u = x * scale * 120 + id * 137.3, v = y * scale * 120 + id * 71.9;
                double d = JBillow(u, v);
                double hole = 0.30 * (0.35 + (1 - z)) + 0.05;
                double edge = JS(hole * 0.8, hole * 1.15 + 0.05, rr + (d - 0.62) * 0.7);
                double a = edge * JS(0.52, 0.62, d + (rr - hole) * 0.42) * JS(0.0, 0.10, z) * JS(1.0, 0.82, z);
                if (a < 0.004) continue;
                double above = JBillow(u, v - 7);
                double s = 0.34 + (d - above) * 4.0 + (d - 0.66) * 1.1; s = s < 0 ? 0 : s > 1 ? 1 : s;
                double rim = 1 - JS(0.60, 0.74, d + (rr - hole) * 0.42); s = Math.Min(1, s + rim * (y < 0.1 ? 0.5 : 0.2));
                double top = 1.0 - JS(-0.45, 0.5, y) * 0.55;
                double near = 1 - z;
                double lr = (52 + 196 * s * top) * (1 - 0.42 * near), lg = (28 + 152 * s * top) * (1 - 0.46 * near), lb = (20 + 90 * s * top) * (1 - 0.44 * near);
                lr *= 1 - dark * 0.86; lg *= 1 - dark * 0.87; lb *= 1 - dark * 0.82;
                double lf = flash * Math.Exp(-(fdx * fdx + fdy * fdy) * 3.2) * (0.25 + z) * (1.25 - s * 0.6);
                lr += 190 * lf; lg += 205 * lf; lb += 255 * lf;
                cr += (lr - cr) * a; cg += (lg - cg) * a; cb += (lb - cb) * a;
            }
            double vig = 1 - JS(0.35, 1.05, rr) * 0.6;
            r = cr * vig; gr = cg * vig; b = cb * vig;
        });
    }

    static void JFire(Graphics g, double x, double y, double len, double angDeg, double a, double t)
    {
        if (a <= 0.01) return;
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.RotateTransform(F(angDeg));
        var r = new Random(5);
        for (int i = 0; i < 60; i++)
        {
            double q = (r.NextDouble() + t * (1.6 + r.NextDouble())) % 1.0, off = (r.NextDouble() - 0.5) * (40 + 190 * q);
            SoftEllipse(g, off, -q * len, 26 + 60 * (1 - q), 70 + 90 * (1 - q), q < 0.25 ? Color.FromArgb(255, 238, 190) : q < 0.6 ? Color.FromArgb(255, 140, 50) : Color.FromArgb(170, 50, 24), a * (1 - q) * 0.75);
        }
        SoftEllipse(g, 0, 40, 170, 120, Color.FromArgb(255, 196, 120), a);
        g.Restore(st);
    }

    static void VenusJourney(Graphics g, Ctx c)
    {
        double t = c.t, lt = c.lt;
        double s2 = c.L(1) - 0.3, s3 = c.L(2) - 0.4, s4 = c.L(3) - 0.6, s5 = c.L(4) - 0.3, s6 = c.L(5) - 0.3, s7 = c.L(6) - 0.5;
        if (lt < s3)
        {
            // the planet, whole and quiet; then you leave
            StarsBg(g, t);
            double k = C01(lt / s3);
            VenusBall(g, Mix(W * 0.64, W * 0.56, k), Mix(H * 0.5, H * 0.56, k), Mix(250, 470, EInOut(k)), t);
            if (lt > s2)
            {
                double q = C01((lt - s2) / (s3 - s2));
                AstronautPanic(g, Mix(W * 0.14, W * 0.5, EOut(q)), Mix(H * 0.78, H * 0.52, EOut(q)), Mix(620, 90, EOut(q)), -30 + 110 * q);
            }
        }
        else if (lt < s4)
        {
            // the atmosphere takes hold
            StarsBg(g, t);
            double q = C01((lt - s3) / (s4 - s3)), shake = 10 * q;
            double rad = 2300, topY = Mix(H * 0.72, H * 0.46, EIn(q));
            SoftEllipse(g, W * 0.5, topY + rad, rad * 1.07, rad * 1.07, Color.FromArgb(255, 170, 90), 0.75);
            VenusBall(g, W * 0.5, topY + rad, rad, t * 0.4);
            double ax = Mix(W * 0.3, W * 0.56, q) + shake * Math.Sin(t * 31), ay = Mix(H * 0.18, H * 0.6, q) + shake * Math.Cos(t * 37);
            JFire(g, ax, ay, 620, -34, JS(0.12, 0.6, q), t);
            AstronautPanic(g, ax, ay, 190, 40 + 25 * Math.Sin(t * 5));
            if (q > 0.85) WhiteFlash(g, (q - 0.85) / 0.15 * 0.8, Color.FromArgb(255, 226, 180));
        }
        else if (lt < s5)
        {
            double q = C01((lt - s4) / (s5 - s4));
            JCloudSea(g, t, Mix(0.62, 0.1, EInOut(q)), 1);
            double ax = W * 0.6 + 40 * Math.Sin(t * 0.9), ay = Mix(H * 0.24, H * 0.66, EIn(q));
            AstronautPanic(g, ax, ay, Mix(260, 120, q), 20 * Math.Sin(t * 0.8) + 30 * q);
            if (lt - s4 < 0.5) WhiteFlash(g, 0.8 * (1 - (lt - s4) / 0.5), Color.FromArgb(255, 226, 180));
            if (q > 0.84) WhiteFlash(g, (q - 0.84) / 0.16, Color.FromArgb(214, 170, 116));
        }
        else
        {
            // inside: the light drains away, then something flickers
            double e = lt - s5;
            double dark = 0.78 * JS(s6 - 0.6, s6 + 2.2, lt);
            double flash = 0; double fx = 0.3, fy = -0.06;
            double[] at = { s7 + 0.5, s7 + 1.5, s7 + 1.72, s7 + 3.1 }; double[] xs = { 0.34, -0.42, -0.4, 0.05 }, ys = { -0.08, 0.1, 0.08, -0.02 };
            for (int i = 0; i < at.Length; i++) if (lt >= at[i]) { double f = Math.Exp(-(lt - at[i]) * 6) * (i == 3 ? 1.5 : 0.9); if (f > flash) { flash = f; fx = xs[i]; fy = ys[i]; } }
            JCanyon(g, e * 2.3, dark, flash, fx, fy, 1);
            if (flash > 0.45 && lt >= at[3]) { int seed = 11 + (int)(lt * 14); Bolt(g, W * 0.74, -20, H * 0.9, seed, C01(flash)); Bolt(g, W * 0.7, H * 0.2, H * 0.5, seed + 5, C01(flash * 0.8)); Bolt(g, W * 0.22, H * 0.1, H * 0.6, seed + 9, C01(flash * 0.6)); }
            double ax = W * 0.5 + 130 * Math.Sin(t * 0.7), ay = H * 0.55 + 60 * Math.Sin(t * 1.1);
            SoftEllipse(g, ax, ay - 30, 150, 150, Color.FromArgb(255, 220, 170), 0.18 + 0.2 * dark);
            AstronautPanic(g, ax, ay, 210 - 50 * C01(e / 12), 14 * Math.Sin(t * 0.9) + 18 * Math.Sin(t * 0.37));
            if (e < 0.6) WhiteFlash(g, 1 - e / 0.6, Color.FromArgb(214, 170, 116));
        }
    }
    static double fx0Screen(double x) { return x / 1.778; }
}
