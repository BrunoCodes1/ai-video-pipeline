using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Threading.Tasks;

// Real-imagery upgrade: telescope backdrops (ESA/Webb, ESA/Hubble, CC BY 4.0), textured lit planets
// (Solar System Scope, CC BY 4.0) and the Anton display font. Enabled with Ab.UseAssets(dir).
public static partial class Ab
{
    // screen-locked overlays (headlines, HUD, cockpit) draw with the transform from before the camera move
    [ThreadStatic] static Matrix camBase;
    static GraphicsState NoCam(Graphics g) { var s = g.Save(); if (camBase != null) g.Transform = camBase; return s; }

    public static string AssetDir = null;
    public static bool Real { get { return AssetDir != null; } }
    [ThreadStatic] static double curT;

    public static void UseAssets(string dir)
    {
        if (!Directory.Exists(dir)) return;
        AssetDir = dir;
    }

    // ---------- backdrops ----------
    static readonly Dictionary<string, string> nebImage = new Dictionary<string, string> {
        { "teal", "weic2205a" }, { "violet", "heic1509a" }, { "red", "heic1501a" }, { "warm", "weic2216a" }, { "deep", "weic2209a" }, { "quintet", "weic2208a" } };
    [ThreadStatic] static Dictionary<string, Bitmap> imgCache;
    static Bitmap Img(string name)
    {
        if (imgCache == null) imgCache = new Dictionary<string, Bitmap>();
        Bitmap b; if (imgCache.TryGetValue(name, out b)) return b;
        string p = Path.Combine(AssetDir, "imagery", "work", name + ".jpg");
        if (!File.Exists(p)) p = Path.Combine(AssetDir, "imagery", "textures", name + ".jpg");
        b = File.Exists(p) ? new Bitmap(p) : null;
        imgCache[name] = b; return b;
    }
    // cover-fit a telescope image behind everything, drifting with the camera (deep parallax layer)
    static bool RealBackdrop(Graphics g, string neb, double px, double py, double zoom, double a)
    {
        string key; if (!Real || !nebImage.TryGetValue(neb, out key)) return false;
        var b = Img(key); if (b == null) return false;
        double sc = Math.Max(W / (double)b.Width, H / (double)b.Height) * 1.22 * Math.Pow(Math.Max(1, zoom), 0.15);
        double w = b.Width * sc, h = b.Height * sc;
        double mx = (w - W) / 2, my = (h - H) / 2;
        double ox = Math.Max(-mx, Math.Min(mx, -px * 0.3 + mx * 0.6 * Math.Sin(curT * 0.06))), oy = Math.Max(-my, Math.Min(my, -py * 0.3 + my * 0.5 * Math.Cos(curT * 0.05)));
        Sprite(g, b, W / 2.0 + ox, H / 2.0 + oy, w, h, 0, Color.White, a * 0.52);   // kept dim: the subject must always win
        return true;
    }

    // ---------- textured, lit spheres ----------
    class Tex { public int W, H; public int[] Px; }
    static readonly Dictionary<string, Tex> texCache = new Dictionary<string, Tex>();
    static Tex GetTex(string name)
    {
        lock (texCache)
        {
            Tex t; if (texCache.TryGetValue(name, out t)) return t;
            string p = Path.Combine(AssetDir, "imagery", "textures", name + ".jpg");
            if (!File.Exists(p)) { texCache[name] = null; return null; }
            using (var b = new Bitmap(p))
            {
                t = new Tex { W = b.Width, H = b.Height, Px = new int[b.Width * b.Height] };
                var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                System.Runtime.InteropServices.Marshal.Copy(d.Scan0, t.Px, 0, t.Px.Length); b.UnlockBits(d);
            }
            texCache[name] = t; return t;
        }
    }
    static int Sample(Tex t, double u, double v)
    {
        u -= Math.Floor(u); v = C01(v);
        int x = Math.Min(t.W - 1, (int)(u * t.W)), y = Math.Min(t.H - 1, (int)(v * t.H));
        return t.Px[y * t.W + x];
    }
    // lon0 rotates the globe; light = direction to the sun in screen space (x right, y up, z toward camera)
    static bool TexSphere(Graphics g, string day, string night, string clouds, double x, double y, double r, double lon0, double tiltDeg,
                          double lx, double ly, double lz, double a, Color rim, bool emissive = false)
    {
        if (!Real || r < 2 || a <= 0.01) return false;
        var tD = GetTex(day); if (tD == null) return false;
        var tN = night != null ? GetTex(night) : null; var tC = clouds != null ? GetTex(clouds) : null;
        double ll = Math.Sqrt(lx * lx + ly * ly + lz * lz); lx /= ll; ly /= ll; lz /= ll;
        int S = (int)Math.Ceiling(r * 2) + 4; double c0 = S / 2.0;
        double ct = Math.Cos(tiltDeg * Math.PI / 180), st = Math.Sin(tiltDeg * Math.PI / 180);
        var buf = new int[S * S];
        Parallel.For(0, S, j =>
        {
            for (int i = 0; i < S; i++)
            {
                double nx = (i + 0.5 - c0) / r, ny = -(j + 0.5 - c0) / r, d2 = nx * nx + ny * ny;
                if (d2 > 1.0) { double dd = Math.Sqrt(d2); if (dd < 1 + 1.5 / r) { } else continue; }
                double nz = Math.Sqrt(Math.Max(0, 1 - d2));
                double cov = C01((1 - Math.Sqrt(d2)) * r + 0.5);
                if (cov <= 0) continue;
                // tilt the globe around the x axis, then read lat/lon
                double y2 = ny * ct - nz * st, z2 = ny * st + nz * ct;
                double lat = Math.Asin(Math.Max(-1, Math.Min(1, y2))), lon = Math.Atan2(nx, z2) + lon0;
                double u = lon / (2 * Math.PI) + 0.5, v = 0.5 - lat / Math.PI;
                int cd = Sample(tD, u, v);
                double R = (cd >> 16) & 255, G = (cd >> 8) & 255, Bl = cd & 255;
                if (!emissive)
                {
                    double L = nx * lx + ny * ly + nz * lz;
                    double dayK = Sm((L + 0.08) / 0.3), sh = 0.12 + 0.95 * Math.Max(0, L);
                    double cl = 0; if (tC != null) { int cc = Sample(tC, u, v); cl = ((cc >> 16) & 255) / 255.0; }
                    R = R * sh * dayK + 255 * cl * dayK * 0.9 * sh; G = G * sh * dayK + 255 * cl * dayK * 0.9 * sh; Bl = Bl * sh * dayK + 255 * cl * dayK * 0.9 * sh;
                    if (tN != null) { int cn = Sample(tN, u, v); double nk = (1 - dayK) * 1.6 * (1 - cl * 0.7); R += ((cn >> 16) & 255) * nk; G += ((cn >> 8) & 255) * nk * 0.9; Bl += (cn & 255) * nk * 0.6; }
                    double rk = Math.Pow(1 - nz, 2.5) * (0.35 + 0.65 * dayK);
                    R += rim.R * rk * 0.8; G += rim.G * rk * 0.8; Bl += rim.B * rk * 0.8;
                }
                else { double limb = 0.55 + 0.45 * Math.Pow(nz, 0.5); R *= limb * 1.25; G *= limb * 1.15; Bl *= limb; }
                int al = B(255 * cov * a);
                buf[j * S + i] = (al << 24) | (B(R) << 16) | (B(G) << 8) | B(Bl);
            }
        });
        using (var bmp = new Bitmap(S, S, PixelFormat.Format32bppArgb))
        {
            var d = bmp.LockBits(new Rectangle(0, 0, S, S), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            System.Runtime.InteropServices.Marshal.Copy(buf, 0, d.Scan0, buf.Length); bmp.UnlockBits(d);
            g.DrawImage(bmp, F(x - c0), F(y - c0), S, S);
        }
        return true;
    }

    // ---------- display font ----------
    static PrivateFontCollection pfc; static FontFamily famDisplay; static bool triedDisplay;
    static FontFamily Display
    {
        get
        {
            if (!triedDisplay)
            {
                lock (texCache)
                {
                    if (!triedDisplay)
                    {
                        triedDisplay = true;
                        string p = AssetDir == null ? null : Path.Combine(AssetDir, "fonts", "Anton-Regular.ttf");
                        if (p != null && File.Exists(p)) { pfc = new PrivateFontCollection(); pfc.AddFontFile(p); famDisplay = pfc.Families[0]; }
                    }
                }
            }
            return famDisplay;
        }
    }
    static bool HasDisplay { get { return Display != null; } }
}
