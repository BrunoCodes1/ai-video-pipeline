using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Real gravitational lensing around a neutron star (Schwarzschild metric, units of Rs = 1).
// Every pixel's light ray is traced backwards around the star:
//  - rays that reach the star show its (spinning, glowing) surface, including the parts on its far side
//  - rays that escape sample the real 8k Milky Way panorama in the direction they finally leave in.
// The bent sky, the Einstein ring, "seeing the back of the star" and the raised bowl horizon all
// come straight out of the physics, not from drawing tricks.
public static partial class Ab
{
    public const double NS_R = 2.9;          // 12 km star / 4.1 km Schwarzschild radius
    static int[] skyPx; static int skyW, skyH;
    static readonly object skyLock = new object();

    static void LoadSky()
    {
        if (skyPx != null) return;
        lock (skyLock)
        {
            if (skyPx != null) return;
            string p = System.IO.Path.Combine(AssetDir ?? "", "imagery", "textures", "8k_stars_milky_way.jpg");
            using (var src = new Bitmap(p))
            using (var bmp = new Bitmap(4096, 2048, PixelFormat.Format32bppRgb))
            {
                using (var g = Graphics.FromImage(bmp)) { g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic; g.DrawImage(src, 0, 0, 4096, 2048); }
                var d = bmp.LockBits(new Rectangle(0, 0, 4096, 2048), ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
                var a = new int[4096 * 2048]; Marshal.Copy(d.Scan0, a, 0, a.Length); bmp.UnlockBits(d);
                skyW = 4096; skyH = 2048; skyPx = a;
            }
        }
    }

    // Lookup table for one observer radius: for local angle alpha (from the outward radial) ->
    // hit (surface angle phi, emission cosine) or escape (final azimuth phi).
    class LensTab { public int N; public double r, aCrit; public double[] phi; public bool[] hit; public double[] mu; }

    static LensTab BuildTab(double r, int N)
    {
        var T = new LensTab { N = N, r = r, phi = new double[N + 1], hit = new bool[N + 1], mu = new double[N + 1] };
        double R = NS_R, uR = 1 / R, g0 = Math.Sqrt(Math.Max(1e-9, 1 - 1 / r));
        for (int i = 0; i <= N; i++)
        {
            double al = Math.PI * i / N;
            Trace(r, al, uR, g0, out T.hit[i], out T.phi[i], out T.mu[i]);
        }
        // the exact edge between "sees the star" and "sees the sky" (bisection), for an anti-aliased limb
        double lo = 0, hi = Math.PI; bool h0, hh; double ph, mu;
        Trace(r, hi, uR, g0, out hh, out ph, out mu);
        if (!hh) T.aCrit = Math.PI + 1;
        else
        {
            for (int k = 0; k < 40; k++) { double m = (lo + hi) / 2; Trace(r, m, uR, g0, out h0, out ph, out mu); if (h0) hi = m; else lo = m; }
            T.aCrit = (lo + hi) / 2;
        }
        return T;
    }

    static void Trace(double r, double al, double uR, double g0, out bool hit, out double phiOut, out double mu)
    {
        mu = 0;
        double s = Math.Sin(al);
        if (r <= NS_R * 1.00001) { hit = al > Math.PI / 2; phiOut = 0; mu = -Math.Cos(al); if (!hit) { hit = false; } }
        if (s < 1e-7)
        {
            // radial ray
            if (al > Math.PI / 2) { hit = true; phiOut = 0; mu = 1; } else { hit = false; phiOut = 0; }
            return;
        }
        double b = r * s / g0;                 // impact parameter
        double u = 1 / r;
        double v2 = 1 / (b * b) - u * u * (1 - u);
        double v = Math.Sqrt(Math.Max(0, v2)) * (al > Math.PI / 2 ? 1 : -1);
        double phi = 0, h = Math.Min(0.004, 0.5 / (r + 1));
        hit = false; phiOut = 0;
        for (int it = 0; it < 200000; it++)
        {
            // RK4 on u'' = -u + 1.5 u^2
            double k1u = v, k1v = -u + 1.5 * u * u;
            double u2 = u + 0.5 * h * k1u, v2b = v + 0.5 * h * k1v; double k2u = v2b, k2v = -u2 + 1.5 * u2 * u2;
            double u3 = u + 0.5 * h * k2u, v3 = v + 0.5 * h * k2v; double k3u = v3, k3v = -u3 + 1.5 * u3 * u3;
            double u4 = u + h * k3u, v4 = v + h * k3v; double k4u = v4, k4v = -u4 + 1.5 * u4 * u4;
            double un = u + h / 6 * (k1u + 2 * k2u + 2 * k3u + k4u), vn = v + h / 6 * (k1v + 2 * k2v + 2 * k3v + k4v);
            if (un >= uR)
            {
                double f = (uR - u) / Math.Max(1e-12, un - u); phiOut = phi + h * f; hit = true;
                // cos of the emission angle at the surface: sin(delta) = b*sqrt(1-1/R)/R
                double sd = Math.Min(1, b * Math.Sqrt(1 - uR) * uR); mu = Math.Sqrt(1 - sd * sd);
                return;
            }
            if (un <= 0)
            {
                double f = u / Math.Max(1e-12, u - un); phiOut = phi + h * f; hit = false; return;
            }
            u = un; v = vn; phi += h;
            // finer steps close to the star, bigger far out
            h = Math.Min(0.01, Math.Max(0.0015, 0.004 * (1 + (0.25 - u) * 4)));
            if (phi > 12) { phiOut = phi; hit = false; return; }
        }
        phiOut = phi;
    }

    struct V3d { public double x, y, z; public V3d(double a, double b, double c) { x = a; y = b; z = c; }
        public static V3d operator +(V3d a, V3d b) { return new V3d(a.x + b.x, a.y + b.y, a.z + b.z); }
        public static V3d operator -(V3d a, V3d b) { return new V3d(a.x - b.x, a.y - b.y, a.z - b.z); }
        public static V3d operator *(V3d a, double k) { return new V3d(a.x * k, a.y * k, a.z * k); }
        public double Dot(V3d b) { return x * b.x + y * b.y + z * b.z; }
        public V3d Cross(V3d b) { return new V3d(y * b.z - z * b.y, z * b.x - x * b.z, x * b.y - y * b.x); }
        public V3d N() { double l = Math.Sqrt(x * x + y * y + z * z); return l < 1e-12 ? this : this * (1 / l); } }

    static V3d RotAxis(V3d v, V3d k, double a)
    {
        double c = Math.Cos(a), s = Math.Sin(a);
        return v * c + k.Cross(v) * s + k * (k.Dot(v) * (1 - c));
    }

    // Shared, per-frame description of the lensing view.
    public class LensCam
    {
        public double r = 60;                // observer distance in Rs (star radius = 2.9)
        public double yaw, pitch, roll;      // camera look direction: yaw/pitch 0 = straight at the star
        public double fovDeg = 75;
        public double starSpin;              // star rotation angle (radians)
        public double skySpin;               // extra sky rotation (observer co-rotating with the surface)
        public double exposure = 1.0, skyGain = 1.6, starGain = 1.0;
        public double hot = 0;               // 0..1 extra glow/whiteness of the surface (blueshift / heat)
        public double posTheta = 0.35, posPhi = 0.0; // where the observer sits around the star
        public double skyLon0 = 2.3;         // panorama orientation
        public double res = 1.0;             // render scale (0.5 = half-res, for previews)
        public bool stand;                   // standing on the surface (see CamBasis)
        public bool track; public double tx, ty, tz;   // find where this surface point (unit vector, star frame) appears on screen
        public double trackSX = -1, trackSY = -1, trackD = 9;
    }

    static V3d SpinAxis = new V3d(0.25, 0.94, 0.22).N();

    static int Clamp255(double x) { return x < 0 ? 0 : x > 255 ? 255 : (int)x; }

    static void SampleSky(V3d d, double lon0, out double R, out double G, out double Bc)
    {
        double lon = Math.Atan2(d.z, d.x) + lon0, lat = Math.Asin(Math.Max(-1, Math.Min(1, d.y)));
        double fx = (lon / (2 * Math.PI) + 10) % 1.0 * skyW, fy = (0.5 - lat / Math.PI) * (skyH - 1);
        int x0 = (int)fx, y0 = (int)fy; double tx = fx - x0, ty = fy - y0;
        int x1 = (x0 + 1) % skyW; x0 %= skyW; int y1 = Math.Min(skyH - 1, y0 + 1); y0 = Math.Max(0, Math.Min(skyH - 1, y0));
        int c00 = skyPx[y0 * skyW + x0], c10 = skyPx[y0 * skyW + x1], c01 = skyPx[y1 * skyW + x0], c11 = skyPx[y1 * skyW + x1];
        double w00 = (1 - tx) * (1 - ty), w10 = tx * (1 - ty), w01 = (1 - tx) * ty, w11 = tx * ty;
        R = ((c00 >> 16) & 255) * w00 + ((c10 >> 16) & 255) * w10 + ((c01 >> 16) & 255) * w01 + ((c11 >> 16) & 255) * w11;
        G = ((c00 >> 8) & 255) * w00 + ((c10 >> 8) & 255) * w10 + ((c01 >> 8) & 255) * w01 + ((c11 >> 8) & 255) * w11;
        Bc = (c00 & 255) * w00 + (c10 & 255) * w10 + (c01 & 255) * w01 + (c11 & 255) * w11;
    }

    static double N3(double x, double y, double z, int s)
    {
        // cheap 3D value noise
        int xi = (int)Math.Floor(x), yi = (int)Math.Floor(y), zi = (int)Math.Floor(z);
        double fx = x - xi, fy = y - yi, fz = z - zi;
        fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy); fz = fz * fz * (3 - 2 * fz);
        double a = Hash(xi + zi * 57, yi, s), b = Hash(xi + 1 + zi * 57, yi, s), c = Hash(xi + zi * 57, yi + 1, s), d = Hash(xi + 1 + zi * 57, yi + 1, s);
        double e = Hash(xi + (zi + 1) * 57, yi, s), f = Hash(xi + 1 + (zi + 1) * 57, yi, s), g = Hash(xi + (zi + 1) * 57, yi + 1, s), h = Hash(xi + 1 + (zi + 1) * 57, yi + 1, s);
        double l0 = Mix(Mix(a, b, fx), Mix(c, d, fx), fy), l1 = Mix(Mix(e, f, fx), Mix(g, h, fx), fy);
        return Mix(l0, l1, fz);
    }

    static void ShadeStar(V3d p, double mu, LensCam C, out double R, out double G, out double Bc)
    {
        // p: unit surface normal in world space -> star frame (spinning)
        V3d q = RotAxis(p, SpinAxis, -C.starSpin);
        // a glowing, almost featureless crust: soft mottling plus fine frost-like crackle, more detail the closer you are
        double n = 0, amp = 0.5, fr = 5, norm = 0;
        int oct = C.r < 3.3 ? 9 : C.r < 8 ? 7 : 5;
        for (int o = 0; o < oct; o++) { n += amp * N3(q.x * fr + o * 3.1, q.y * fr, q.z * fr - o * 1.7, 3 + o); norm += amp; amp *= 0.55; fr *= 2.3; }
        n /= norm;
        double cr = 0; fr = 22; amp = 1;
        for (int o = 0; o < (C.r < 3.3 ? 5 : 3); o++) { double s = Math.Abs(N3(q.x * fr, q.y * fr + 7, q.z * fr, 31 + o) - 0.5); cr += amp * Math.Exp(-s * s * 1600); amp *= 0.7; fr *= 3.1; }
        // magnetic hot spots at the two poles (tilted from the spin axis): soft, blinding
        V3d mag = new V3d(0.75, 0.6, -0.28).N();
        double pc = Math.Abs(q.Dot(mag)), spot = Math.Pow(Math.Max(0, pc), 40) + 0.35 * Math.Pow(Math.Max(0, pc), 8);
        double lim = 0.62 + 0.38 * Math.Pow(Math.Max(0, mu), 0.5);       // limb darkening
        double bse = (0.8 + 0.2 * n) * lim * C.starGain + 0.06 * cr;
        double w = C.hot;
        R = 255 * (bse * (0.8 + 0.2 * w) + spot * 0.7);
        G = 255 * (bse * (0.88 + 0.12 * w) + spot * 0.75);
        Bc = 255 * (bse * 1.02 + spot * 0.8);
    }

    // Camera frame. Normal mode: yaw/pitch 0 looks straight at the star.
    // Standing mode (C.stand): you are upright on the surface (up = away from the star), yaw 0 faces "east", pitch 0 = horizon.
    static void CamBasis(LensCam C, out V3d e1, out V3d fwd, out V3d right, out V3d up)
    {
        e1 = new V3d(Math.Cos(C.posTheta) * Math.Cos(C.posPhi), Math.Sin(C.posTheta), Math.Cos(C.posTheta) * Math.Sin(C.posPhi)).N();
        V3d f0, r0, u0;
        if (C.stand)
        {
            u0 = e1; f0 = SpinAxis.Cross(e1).N(); if (f0.Dot(f0) < 0.5) f0 = new V3d(1, 0, 0); r0 = f0.Cross(u0).N();
        }
        else
        {
            f0 = e1 * -1; V3d upW = new V3d(0, 1, 0); if (Math.Abs(f0.Dot(upW)) > 0.95) upW = new V3d(1, 0, 0);
            r0 = f0.Cross(upW).N(); u0 = r0.Cross(f0).N();
        }
        fwd = RotAxis(f0, u0, C.yaw); right = RotAxis(r0, u0, C.yaw);
        fwd = RotAxis(fwd, right, C.pitch); up = RotAxis(u0, right, C.pitch);
        right = RotAxis(right, fwd, C.roll); up = RotAxis(up, fwd, C.roll);
    }

    // Render the lensed view into the frame.
    public static void LensRender(Graphics g, LensCam C, double alpha = 1)
    {
        LoadSky();
        int w = Math.Max(16, (int)(W * C.res)), h = Math.Max(16, (int)(H * C.res));
        var T = BuildTab(C.r, 4096);
        // observer position (world) and camera basis
        V3d e1, fwd, right, up; CamBasis(C, out e1, out fwd, out right, out up);
        double tf = Math.Tan(C.fovDeg * Math.PI / 360), asp = (double)h / w;
        double pixA = 2 * tf / w;            // ~angular size of one pixel
        var buf = new int[w * h];
        var rowBest = new double[h]; var rowBestX = new int[h]; for (int k = 0; k < h; k++) rowBest[k] = 9;
        V3d trackW = C.track ? RotAxis(new V3d(C.tx, C.ty, C.tz).N(), SpinAxis, C.starSpin) : new V3d(0, 0, 0);
        double ex = C.exposure;
        V3d skyAxis = SpinAxis;
        System.Threading.Tasks.Parallel.For(0, h, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 2 }, y =>
        {
            double sy = (1 - 2.0 * (y + 0.5) / h) * tf * asp;
            for (int x = 0; x < w; x++)
            {
                double sx = (2.0 * (x + 0.5) / w - 1) * tf;
                V3d d = (fwd + right * sx + up * sy).N();
                double ca = Math.Max(-1, Math.Min(1, d.Dot(e1)));
                double al = Math.Acos(ca);
                V3d e2 = (d - e1 * ca); double l2 = Math.Sqrt(e2.Dot(e2)); e2 = l2 < 1e-9 ? right : e2 * (1 / l2);
                double fi = al / Math.PI * T.N; int i0 = Math.Min(T.N - 1, (int)fi); double ft = fi - i0;
                double rr, gg, bb;
                // blend weight across the limb (anti-aliasing)
                double wStar = C01((al - T.aCrit) / pixA + 0.5);
                double sr = 0, sg = 0, sb = 0, kr = 0, kg = 0, kb = 0;
                if (wStar < 1)
                {
                    int j = i0; if (T.hit[j] && !T.hit[j + 1]) j = j + 1;   // use escape entries only
                    double ph = T.hit[i0] || T.hit[i0 + 1] ? T.phi[T.hit[i0] ? i0 + 1 : i0] : Mix(T.phi[i0], T.phi[i0 + 1], ft);
                    V3d sd = e1 * Math.Cos(ph) + e2 * Math.Sin(ph);
                    if (C.skySpin != 0) sd = RotAxis(sd, skyAxis, C.skySpin);
                    SampleSky(sd, C.skyLon0, out sr, out sg, out sb);
                    double gain = C.skyGain; sr *= gain; sg *= gain; sb *= gain;
                }
                if (wStar > 0)
                {
                    int j0 = i0, j1 = i0 + 1;
                    double ph, mu;
                    if (T.hit[j0] && T.hit[j1]) { ph = Mix(T.phi[j0], T.phi[j1], ft); mu = Mix(T.mu[j0], T.mu[j1], ft); }
                    else { int jj = T.hit[j1] ? j1 : j0; ph = T.phi[jj]; mu = T.mu[jj]; }
                    V3d p = e1 * Math.Cos(ph) + e2 * Math.Sin(ph);
                    ShadeStar(p, mu, C, out kr, out kg, out kb);
                    if (C.track && wStar > 0.5) { V3d dd = p - trackW; double q2 = dd.Dot(dd); if (q2 < rowBest[y]) { rowBest[y] = q2; rowBestX[y] = x; } }
                }
                rr = Mix(sr, kr, wStar); gg = Mix(sg, kg, wStar); bb = Mix(sb, kb, wStar);
                buf[y * w + x] = (255 << 24) | (Clamp255(rr * ex) << 16) | (Clamp255(gg * ex) << 8) | Clamp255(bb * ex);
            }
        });
        if (C.track) { C.trackD = 9; for (int k = 0; k < h; k++) if (rowBest[k] < C.trackD) { C.trackD = rowBest[k]; C.trackSX = (rowBestX[k] + 0.5) / w * (W + 4) - 2; C.trackSY = (k + 0.5) / h * (H + 4) - 2; } }
        using (var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb))
        {
            var bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(buf, 0, bd.Scan0, buf.Length); bmp.UnlockBits(bd);
            var im = g.InterpolationMode; g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            if (alpha >= 0.999) g.DrawImage(bmp, -2, -2, W + 4, H + 4);
            else using (var ia = new ImageAttributes())
            {
                var cm = new ColorMatrix { Matrix33 = (float)alpha }; ia.SetColorMatrix(cm);
                g.DrawImage(bmp, new Rectangle(-2, -2, W + 4, H + 4), 0, 0, w, h, GraphicsUnit.Pixel, ia);
            }
            g.InterpolationMode = im;
        }
    }

    public static string LensTest(string path, double r, double yaw, double pitch, double fov, double res, bool stand = false)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        using (var bmp = new Bitmap(W, H)) using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.Black);
            LensRender(g, new LensCam { r = r, yaw = yaw, pitch = pitch, fovDeg = fov, res = res, starSpin = 0.7, stand = stand });
            bmp.Save(path, ImageFormat.Jpeg);
        }
        return string.Format("{0}: {1} ms", System.IO.Path.GetFileName(path), sw.ElapsedMilliseconds);
    }

    // largest angle round the star (from the point facing you) that you can still see from distance r: the bent-light limb
    public static double LensPsiMax(double r) { var T = BuildTab(r, 64); bool h; double ph, mu; Trace(r, Math.Min(Math.PI, T.aCrit + 1e-7), 1 / NS_R, Math.Sqrt(1 - 1 / r), out h, out ph, out mu); return h ? ph : 0; }

    // where the star's centre lands on screen (for glow/overlays); false if behind the camera
    public static bool LensStarScreen(LensCam C, out double sx, out double sy, out double rad)
    {
        V3d e1, fwd, right, up; CamBasis(C, out e1, out fwd, out right, out up); V3d toStar = e1 * -1;
        double tf = Math.Tan(C.fovDeg * Math.PI / 360), asp = (double)H / W;
        double z = toStar.Dot(fwd); sx = sy = rad = 0; if (z <= 0.01) return false;
        sx = W / 2.0 + toStar.Dot(right) / z / tf * W / 2; sy = H / 2.0 - toStar.Dot(up) / z / (tf * asp) * H / 2;
        // apparent angular radius (with bending) ~ asin(b_crit/r); approximate on screen
        double bc = NS_R / Math.Sqrt(1 - 1 / NS_R), ang = Math.Asin(Math.Min(1, bc * Math.Sqrt(Math.Max(1e-6, 1 - 1 / C.r)) / C.r));
        rad = Math.Tan(ang) / tf * W / 2; return true;
    }
}
