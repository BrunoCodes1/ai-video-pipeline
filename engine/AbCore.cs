using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Threading.Tasks;

// AboveAndBelowEarth 2D engine (GDI+). Timeline driven by narration lines; one scene per group of lines.
public static partial class Ab
{
    public static int W = 1920, H = 1080; public const int FPS = 30;
    public static bool ShortMode = false;
    static double[] ls, le, shotT; static string[] caps, scn; static int[] chap, gFirst, gLast; static double DUR; static int N;
    static Dictionary<int, string> chapTitle = new Dictionary<int, string>();

    public class Ctx
    {
        public double t, gs, ge; public int first, last, cur;
        public double lt { get { return t - gs; } }
        public double K { get { return C01((t - gs) / Math.Max(0.01, ge - gs)); } }
        public double Dur { get { return ge - gs; } }
        public double L(int k) { return ls[Math.Min(last, first + k)] - gs; }   // line k start, scene-local
        public double E(int k) { return le[Math.Min(last, first + k)] - gs; }   // line k end, scene-local
        public int Idx { get { return cur - first; } }
        // scene-local time of the k-th cue with this name, or `fallback`
        public double Cue(string name, double fallback, int k = 0) { double a = CueAbs(first, last, name, k); return a < 0 ? fallback : a - gs; }
    }

    public static void Init(double[] lineStart, double[] lineEnd, double[] shotStart, string[] captions, string[] scenes, int[] chapters, double dur)
    {
        ls = lineStart; le = lineEnd; shotT = shotStart; caps = captions; scn = scenes; chap = chapters; DUR = dur; N = ls.Length;
        gFirst = new int[N]; gLast = new int[N];
        for (int i = 0; i < N; i++)
        {
            int a = i; while (a > 0 && scn[a - 1] == scn[i]) a--;
            int b = i; while (b < N - 1 && scn[b + 1] == scn[i]) b++;
            gFirst[i] = a; gLast[i] = b;
            if (scn[i] == "ch_card") chapTitle[chap[i]] = caps[i];
        }
    }

    static int LineAt(double t) { int i = 0; while (i < N - 1 && shotT[i + 1] <= t) i++; return i; }
    static Ctx MakeCtx(int i, double t)
    {
        var c = new Ctx { t = t, cur = i, first = gFirst[i], last = gLast[i] };
        c.gs = shotT[c.first]; c.ge = c.last + 1 < N ? shotT[c.last + 1] : DUR;
        return c;
    }

    // ---------------- math ----------------
    public static float F(double x) { return (float)x; }
    public static double C01(double x) { return x < 0 ? 0 : x > 1 ? 1 : x; }
    public static double Lin(double t, double a, double b) { return C01((t - a) / (b - a)); }
    public static double Sm(double x) { x = C01(x); return x * x * (3 - 2 * x); }
    public static double SmT(double t, double a, double b) { return Sm(Lin(t, a, b)); }
    public static double EOut(double x) { x = C01(x); return 1 - Math.Pow(1 - x, 3); }
    public static double EInOut(double x) { x = C01(x); return x < 0.5 ? 4 * x * x * x : 1 - Math.Pow(-2 * x + 2, 3) / 2; }
    public static double Back(double x) { x = C01(x); double c1 = 1.70158, c3 = c1 + 1; return 1 + c3 * Math.Pow(x - 1, 3) + c1 * Math.Pow(x - 1, 2); }
    public static double Mix(double a, double b, double k) { return a + (b - a) * k; }
    // fade in over [a,a+fi], out over [b-fo,b]
    public static double Fade(double t, double a, double b, double fi, double fo) { return Lin(t, a, a + fi) * (1 - Lin(t, b - fo, b)); }
    public static int B(double x) { return x < 0 ? 0 : x > 255 ? 255 : (int)x; }
    public static Color A(Color c, double a) { return Color.FromArgb(B(c.A * a), c.R, c.G, c.B); }
    public static Color Lerp(Color a, Color b, double k) { k = C01(k); return Color.FromArgb(B(Mix(a.A, b.A, k)), B(Mix(a.R, b.R, k)), B(Mix(a.G, b.G, k)), B(Mix(a.B, b.B, k))); }
    static double Hash(int x, int y, int s) { unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + s * 1442695041); h = (h ^ (h >> 13)) * 1274126177; h ^= h >> 16; return (h & 0xFFFFFF) / (double)0xFFFFFF; } }
    static double VNoise(double x, double y, int s)
    {
        int xi = (int)Math.Floor(x), yi = (int)Math.Floor(y); double fx = x - xi, fy = y - yi;
        double u = fx * fx * (3 - 2 * fx), v = fy * fy * (3 - 2 * fy);
        double a = Hash(xi, yi, s), b = Hash(xi + 1, yi, s), c = Hash(xi, yi + 1, s), d = Hash(xi + 1, yi + 1, s);
        return Mix(Mix(a, b, u), Mix(c, d, u), v);
    }
    static double Fbm(double x, double y, int s, int oct)
    {
        double sum = 0, amp = 0.5, f = 1, norm = 0;
        for (int o = 0; o < oct; o++) { sum += amp * VNoise(x * f, y * f, s + o * 17); norm += amp; amp *= 0.5; f *= 2.03; }
        return sum / norm;
    }

    // ---------------- palette ----------------
    public static readonly Color Gold = Color.FromArgb(255, 214, 150), GoldD = Color.FromArgb(232, 160, 70), Ice = Color.FromArgb(170, 215, 255),
        StarBlue = Color.FromArgb(200, 225, 255), Cyan = Color.FromArgb(90, 225, 240), Red = Color.FromArgb(255, 90, 80), Ink = Color.FromArgb(5, 7, 16),
        Soft = Color.FromArgb(150, 165, 195), Magenta = Color.FromArgb(220, 110, 200), White = Color.White;

    // ---------------- fonts / text ----------------
    static FontFamily famHead, famBody, famSerif;
    static FontFamily Fam(string name, string fallback) { try { return new FontFamily(name); } catch { return new FontFamily(fallback); } }
    static FontFamily Head { get { if (famHead == null) famHead = Fam("Bahnschrift", "Segoe UI"); return famHead; } }
    static FontFamily Body { get { if (famBody == null) famBody = Fam("Segoe UI", "Arial"); return famBody; } }
    static FontFamily Serif { get { if (famSerif == null) famSerif = Fam("Georgia", "Times New Roman"); return famSerif; } }

    static string Track(string s, int n)
    {
        n = (int)Math.Round(n * 0.35);
        if (n <= 0) return s;
        var sb = new System.Text.StringBuilder(); string sp = new string(' ', n);
        for (int i = 0; i < s.Length; i++) { sb.Append(s[i]); if (i < s.Length - 1) sb.Append(sp); }
        return sb.ToString();
    }

    // Text via path: align -1 left, 0 centre, 1 right. y is the vertical centre.
    public static RectangleF Txt(Graphics g, string s, double size, double x, double y, Color col, double alpha = 1, int align = 0,
        FontFamily fam = null, FontStyle st = FontStyle.Bold, double outline = 0, Color? oc = null, int track = 0, double glow = 0, double maxW = 1780)
    {
        if (alpha <= 0.003 || string.IsNullOrEmpty(s)) return RectangleF.Empty;
        fam = fam ?? Head;
        using (var p = new GraphicsPath(FillMode.Winding))
        using (var sf = new StringFormat(StringFormat.GenericTypographic))
        {
            sf.Alignment = align < 0 ? StringAlignment.Near : align > 0 ? StringAlignment.Far : StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            p.AddString(Track(s, track), fam, (int)st, F(size), new PointF(F(x), F(y)), sf);
            var bb = p.GetBounds();
            if (maxW > 0 && bb.Width > maxW)
                using (var m = new Matrix())
                {
                    float k = F(maxW / bb.Width);
                    m.Translate(F(x), F(y)); m.Scale(k, k); m.Translate(F(-x), F(-y));
                    p.Transform(m);
                }
            if (glow > 0)
                for (int k = 3; k >= 1; k--)
                    using (var gp = new Pen(A(col, alpha * glow * 0.12), F(size * 0.06 * k)) { LineJoin = LineJoin.Round }) g.DrawPath(gp, p);
            if (outline > 0)
                using (var op = new Pen(A(oc ?? Color.Black, alpha), F(outline)) { LineJoin = LineJoin.Round }) g.DrawPath(op, p);
            using (var br = new SolidBrush(A(col, alpha))) g.FillPath(br, p);
            return p.GetBounds();
        }
    }

    // Slam caption: pops in with overshoot, holds, fades.
    public static void Slam(Graphics g, string s, double t, double t0, double t1, double y, double size, Color col)
    {
        double a = Fade(t, t0, t1, 0.12, 0.35);
        if (a <= 0) return;
        // "#" = count the number up
        if (s.StartsWith("#"))
        {
            s = s.Substring(1);
            var mt = System.Text.RegularExpressions.Regex.Match(s, @"\d[\d,]*(\.\d+)?");
            if (mt.Success)
            {
                double val = double.Parse(mt.Value.Replace(",", ""), System.Globalization.CultureInfo.InvariantCulture);
                int dec = mt.Groups[1].Success ? mt.Groups[1].Value.Length - 1 : 0;
                double cur = val * EOut(Lin(t, t0, t0 + 0.75));
                string num = cur.ToString((mt.Value.Contains(",") ? "N" : "F") + dec, System.Globalization.CultureInfo.InvariantCulture);
                s = s.Substring(0, mt.Index) + num + s.Substring(mt.Index + mt.Length);
            }
        }
        // spark burst
        double bt = t - t0;
        if (bt > 0 && bt < 0.8)
        {
            var r = new Random(s.Length * 7 + (int)(t0 * 10));
            for (int q = 0; q < 26; q++)
            {
                double an = r.NextDouble() * 6.283, sp = 260 + r.NextDouble() * 420, dd = sp * EOut(bt / 0.8);
                double px = W / 2.0 + Math.Cos(an) * dd * 1.6, py = y + Math.Sin(an) * dd * 0.45;
                Glow(g, px, py, 5 + r.NextDouble() * 6, q % 3 == 0 ? Gold : Color.White, (1 - bt / 0.8) * 0.9);
            }
        }
        double k = Back(Lin(t, t0, t0 + 0.32));
        double sc = Mix(1.35, 1.0, k);
        var st = g.Save();
        g.TranslateTransform(W / 2f, F(y)); g.ScaleTransform(F(sc), F(sc));
        // dark band behind
        double bw = s.Length * size * 0.42 + 120;
        using (var lg = new LinearGradientBrush(new RectangleF(F(-bw / 2), F(-size * 0.75), F(bw), F(size * 1.5)), Color.Transparent, Color.Transparent, 0f))
        {
            var cb = new ColorBlend(5) { Colors = new[] { Color.Transparent, A(Ink, 0.55 * a), A(Ink, 0.65 * a), A(Ink, 0.55 * a), Color.Transparent }, Positions = new[] { 0f, 0.2f, 0.5f, 0.8f, 1f } };
            lg.InterpolationColors = cb;
            g.FillRectangle(lg, F(-bw / 2), F(-size * 0.75), F(bw), F(size * 1.5));
        }
        if (HasDisplay) Txt(g, s, size * 1.05, 0, 0, col, a, 0, Display, FontStyle.Regular, size * 0.09, Color.FromArgb(10, 10, 20), 1, 0.8);
        else Txt(g, s, size, 0, 0, col, a, 0, Head, FontStyle.Bold, size * 0.06, Color.FromArgb(10, 10, 20), 2, 0.8);
        g.Restore(st);
    }

    // ---------------- sprites ----------------
    [ThreadStatic] static Bitmap glowBmp, spikeBmp, spiralBmp, ellBmp, starsA, starsB, vignette;
    [ThreadStatic] static Dictionary<string, Bitmap> nebCache;

    static Bitmap MakeBmp(int w, int h, Func<double, double, double[]> f)
    {
        var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        var data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        var buf = new byte[w * h * 4];
        Parallel.For(0, h, y =>
        {
            for (int x = 0; x < w; x++)
            {
                var c = f(x, y); int o = (y * w + x) * 4;
                buf[o] = (byte)B(c[2]); buf[o + 1] = (byte)B(c[1]); buf[o + 2] = (byte)B(c[0]); buf[o + 3] = (byte)B(c[3]);
            }
        });
        System.Runtime.InteropServices.Marshal.Copy(buf, 0, data.Scan0, buf.Length);
        bmp.UnlockBits(data);
        return bmp;
    }
    static Bitmap GlowBmp()
    {
        if (glowBmp == null)
            glowBmp = MakeBmp(128, 128, (x, y) =>
            {
                double dx = (x - 63.5) / 63.5, dy = (y - 63.5) / 63.5, r = Math.Sqrt(dx * dx + dy * dy);
                double a = (Math.Exp(-r * r * 9) * 0.75 + Math.Exp(-r * r * 2.2) * 0.25) * Sm(1 - r);
                return new double[] { 255, 255, 255, a * 255 };
            });
        return glowBmp;
    }
    static Bitmap EllBmp()   // elliptical galaxy profile (de Vaucouleurs-ish)
    {
        if (ellBmp == null)
            ellBmp = MakeBmp(128, 128, (x, y) =>
            {
                double dx = (x - 63.5) / 63.5, dy = (y - 63.5) / 63.5, r = Math.Sqrt(dx * dx + dy * dy);
                double a = Math.Exp(-7.0 * (Math.Pow(Math.Max(r, 1e-4), 0.5) - 0.0)) * 2.2 * Sm(1 - r);
                return new double[] { 255, 255, 255, Math.Min(1, a) * 255 };
            });
        return ellBmp;
    }
    static Bitmap SpiralBmp()
    {
        if (spiralBmp == null)
        {
            int S = 512;
            spiralBmp = MakeBmp(S, S, (x, y) =>
            {
                double dx = (x - S / 2.0) / (S / 2.0), dy = (y - S / 2.0) / (S / 2.0), r = Math.Sqrt(dx * dx + dy * dy);
                if (r > 1) return new double[] { 0, 0, 0, 0 };
                double th = Math.Atan2(dy, dx);
                double arm = Math.Pow(Math.Cos(2 * (th - Math.Log(r + 0.05) * 2.6)) * 0.5 + 0.5, 3);
                double n = Fbm(x * 0.03, y * 0.03, 5, 4);
                double disk = Math.Exp(-r * 3.2);
                double bulge = Math.Exp(-r * r * 60);
                double dust = Math.Pow(Math.Cos(2 * (th - Math.Log(r + 0.05) * 2.6) + 0.9) * 0.5 + 0.5, 6) * 0.6 * Sm(r * 4);
                double I = disk * (0.35 + 0.9 * arm * (0.6 + 0.8 * n)) * (1 - dust) + bulge * 1.4;
                I *= Sm((1 - r) * 3);
                double blue = arm * Sm(r * 2.5);
                double R = 255 * Mix(1.0, 0.72, blue), G = 255 * Mix(0.9, 0.82, blue), Bb = 255 * Mix(0.72, 1.0, blue);
                return new double[] { R, G, Bb, Math.Min(1, I * 1.25) * 255 };
            });
        }
        return spiralBmp;
    }
    static Bitmap SpikeBmp()   // one diffraction spike, horizontal, fades to ends
    {
        if (spikeBmp == null)
            spikeBmp = MakeBmp(256, 16, (x, y) =>
            {
                double dx = Math.Abs(x - 127.5) / 127.5, dy = Math.Abs(y - 7.5) / 7.5;
                double a = Math.Pow(1 - dx, 2.2) * Math.Exp(-dy * dy * 5);
                return new double[] { 255, 255, 255, a * 255 };
            });
        return spikeBmp;
    }

    public static void Sprite(Graphics g, Bitmap b, double x, double y, double w, double h, double rotDeg, Color tint, double alpha)
    {
        if (alpha <= 0.004 || w < 0.5 || h < 0.5) return;
        if (x + w < -50 || x - w > W + 50 || y + h < -50 || y - h > H + 50) return;
        var cm = new ColorMatrix(new float[][] {
            new float[] { tint.R / 255f, 0, 0, 0, 0 }, new float[] { 0, tint.G / 255f, 0, 0, 0 }, new float[] { 0, 0, tint.B / 255f, 0, 0 },
            new float[] { 0, 0, 0, F(C01(alpha) * tint.A / 255.0), 0 }, new float[] { 0, 0, 0, 0, 1 } });
        using (var ia = new ImageAttributes())
        {
            ia.SetColorMatrix(cm);
            var st = g.Save();
            g.TranslateTransform(F(x), F(y));
            if (rotDeg != 0) g.RotateTransform(F(rotDeg));
            g.DrawImage(b, new Rectangle((int)(-w / 2), (int)(-h / 2), (int)Math.Max(1, w), (int)Math.Max(1, h)), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel, ia);
            g.Restore(st);
        }
    }
    public static void Glow(Graphics g, double x, double y, double r, Color c, double a) { Sprite(g, GlowBmp(), x, y, r * 2, r * 2, 0, c, a); }

    // A bright point source with JWST-style 6+2 diffraction spikes.
    public static void StarPoint(Graphics g, double x, double y, double size, Color c, double a, bool spikes = true)
    {
        Glow(g, x, y, size * 3.2, c, a * 0.45);
        Glow(g, x, y, size * 1.1, Color.White, a);
        if (!spikes) return;
        for (int k = 0; k < 3; k++) Sprite(g, SpikeBmp(), x, y, size * 14, size * 0.9, 30 + 60 * k, c, a * 0.8);
        Sprite(g, SpikeBmp(), x, y, size * 7, size * 0.6, 90, c, a * 0.5);
    }

    // ---------------- backgrounds ----------------
    static Bitmap StarLayer(int seed, int count, double rmin, double rmax, double bright)
    {
        var bmp = new Bitmap(2400, 1400, PixelFormat.Format32bppArgb);
        var rnd = new Random(seed);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < count; i++)
            {
                double x = rnd.NextDouble() * 2400, y = rnd.NextDouble() * 1400, r = Mix(rmin, rmax, Math.Pow(rnd.NextDouble(), 3));
                double tmp = rnd.NextDouble();
                Color c = tmp < 0.15 ? Color.FromArgb(255, 210, 170) : tmp < 0.45 ? Color.FromArgb(200, 220, 255) : Color.White;
                int al = B(255 * bright * Mix(0.25, 1, rnd.NextDouble()));
                using (var br = new SolidBrush(Color.FromArgb(al, c))) g.FillEllipse(br, F(x - r), F(y - r), F(2 * r), F(2 * r));
                if (r > rmax * 0.6)
                    using (var br = new SolidBrush(Color.FromArgb(al / 6, c))) g.FillEllipse(br, F(x - r * 3), F(y - r * 3), F(6 * r), F(6 * r));
            }
        }
        return bmp;
    }
    static Bitmap Nebula(string key, Color c1, Color c2, int seed, double density)
    {
        if (nebCache == null) nebCache = new Dictionary<string, Bitmap>();
        Bitmap b;
        if (nebCache.TryGetValue(key, out b)) return b;
        b = MakeBmp(960, 540, (x, y) =>
        {
            double u = x / 960.0 * 3.2, v = y / 540.0 * 1.8;
            double wx = Fbm(u + 3, v, seed + 1, 4), wy = Fbm(u, v + 7, seed + 2, 4);
            double d = Fbm(u + wx * 1.4, v + wy * 1.4, seed, 6);
            double m = Fbm(u * 0.7 + 11, v * 0.7, seed + 3, 3);
            double a = C01((d - (0.62 - density * 0.25)) * 2.6);
            a = Math.Pow(a, 1.4) * 0.9;
            double fil = Math.Pow(C01(1 - Math.Abs(d - 0.55) * 9), 3) * 0.35;
            Color c = Lerp(c1, c2, Sm((m - 0.35) * 2.5));
            return new double[] { c.R, c.G, c.B, C01(a + fil * a) * 255 };
        });
        nebCache[key] = b;
        return b;
    }

    // Space backdrop: deep gradient, nebula, two parallax star layers. (px,py) camera pan in px; zoom >= 1.
    public static void Space(Graphics g, double t, double px, double py, double zoom, string neb = "teal", double nebA = 0.55, double starA = 1)
    {
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(4, 6, 16), Color.FromArgb(10, 8, 26), 70f)) g.FillRectangle(br, 0, 0, W, H);
        if (nebA > 0 && !RealBackdrop(g, neb, px, py, zoom, Math.Min(1, nebA * 1.1)))
        {
            Bitmap nb = neb == "warm" ? Nebula("warm", Color.FromArgb(200, 90, 60), Color.FromArgb(240, 170, 90), 31, 0.45)
                      : neb == "violet" ? Nebula("violet", Color.FromArgb(110, 70, 200), Color.FromArgb(220, 90, 160), 57, 0.5)
                      : neb == "red" ? Nebula("red", Color.FromArgb(170, 30, 40), Color.FromArgb(240, 110, 60), 77, 0.5)
                      : Nebula("teal", Color.FromArgb(40, 120, 170), Color.FromArgb(150, 80, 190), 11, 0.5);
            double z = 1.12 * Math.Pow(zoom, 0.12);
            double w = W * z, h = H * z;
            Sprite(g, nb, W / 2.0 - px * 0.15, H / 2.0 - py * 0.15, w, h, 0, Color.White, nebA);
        }
        if (starsA == null) { starsA = StarLayer(3, 2600, 0.5, 1.3, 0.75); starsB = StarLayer(9, 260, 0.9, 2.4, 1.0); }
        DrawLayer(g, starsA, px * 0.3, py * 0.3, Math.Pow(zoom, 0.05), starA);
        DrawLayer(g, starsB, px * 0.6, py * 0.6, Math.Pow(zoom, 0.1), starA);
        // a few twinkling bright stars
        var rnd = new Random(42);
        for (int i = 0; i < 14; i++)
        {
            double x = rnd.NextDouble() * W, y = rnd.NextDouble() * H, ph = rnd.NextDouble() * 6.28, sz = 1.2 + rnd.NextDouble() * 1.6;
            double tw = 0.55 + 0.45 * Math.Sin(t * (0.8 + rnd.NextDouble()) + ph);
            double sx = (x - px * 0.8) % W; if (sx < 0) sx += W; double sy = (y - py * 0.8) % H; if (sy < 0) sy += H;
            StarPoint(g, sx, sy, sz, StarBlue, starA * 0.55 * tw, sz > 2.2);
        }
    }
    static void DrawLayer(Graphics g, Bitmap b, double px, double py, double z, double a)
    {
        double w = b.Width * z, h = b.Height * z;
        double x = W / 2.0 - w / 2 - px, y = H / 2.0 - h / 2 - py;
        // wrap so the layer always covers
        while (x > 0) x -= w; while (x + w < W) { Sprite(g, b, x + w * 1.5, y + h / 2, w, h, 0, Color.White, a); x += w; }
        Sprite(g, b, x + w / 2, y + h / 2, w, h, 0, Color.White, a);
        if (x + w < W) Sprite(g, b, x + w * 1.5, y + h / 2, w, h, 0, Color.White, a);
    }

    public static void Vignette(Graphics g, double strength = 1)
    {
        if (vignette == null)
            vignette = MakeBmp(480, 270, (x, y) =>
            {
                double dx = (x - 239.5) / 239.5, dy = (y - 134.5) / 134.5, r = Math.Sqrt(dx * dx * 0.9 + dy * dy * 1.1);
                return new double[] { 0, 0, 0, C01((r - 0.55) * 0.9) * 210 };
            });
        Sprite(g, vignette, W / 2.0, H / 2.0, W + 8, H + 8, 0, Color.White, strength);
    }

    public static void Line(Graphics g, double x1, double y1, double x2, double y2, Color c, double w, double a = 1, DashStyle ds = DashStyle.Solid)
    {
        if (a <= 0.003) return;
        using (var p = new Pen(A(c, a), F(w)) { DashStyle = ds, StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(p, F(x1), F(y1), F(x2), F(y2));
    }
    public static void Disc(Graphics g, double x, double y, double r, Color c, double a = 1)
    {
        if (a <= 0.003) return;
        using (var br = new SolidBrush(A(c, a))) g.FillEllipse(br, F(x - r), F(y - r), F(2 * r), F(2 * r));
    }
    public static void Ring(Graphics g, double x, double y, double r, Color c, double w, double a = 1, DashStyle ds = DashStyle.Solid)
    {
        if (a <= 0.003) return;
        using (var p = new Pen(A(c, a), F(w)) { DashStyle = ds }) g.DrawEllipse(p, F(x - r), F(y - r), F(2 * r), F(2 * r));
    }
    public static void Panel(Graphics g, double x, double y, double w, double h, double a, Color? edge = null)
    {
        if (a <= 0.003) return;
        using (var path = RoundRect(x, y, w, h, 18))
        {
            using (var br = new SolidBrush(Color.FromArgb(B(170 * a), 8, 12, 28))) g.FillPath(br, path);
            using (var p = new Pen(A(edge ?? Color.FromArgb(90, 120, 170), a * 0.8), 2f)) g.DrawPath(p, path);
        }
    }
    public static GraphicsPath RoundRect(double x, double y, double w, double h, double r)
    {
        var p = new GraphicsPath(); float d = F(r * 2);
        p.AddArc(F(x), F(y), d, d, 180, 90); p.AddArc(F(x + w - r * 2), F(y), d, d, 270, 90);
        p.AddArc(F(x + w - r * 2), F(y + h - r * 2), d, d, 0, 90); p.AddArc(F(x), F(y + h - r * 2), d, d, 90, 90); p.CloseFigure();
        return p;
    }
    // Arrow with head
    public static void Arrow(Graphics g, double x1, double y1, double x2, double y2, Color c, double w, double a)
    {
        if (a <= 0.003) return;
        using (var p = new Pen(A(c, a), F(w)) { StartCap = LineCap.Round })
        {
            p.CustomEndCap = new AdjustableArrowCap(3.2f, 3.6f, true);
            g.DrawLine(p, F(x1), F(y1), F(x2), F(y2));
        }
    }
    public static void Callout(Graphics g, double x, double y, double tx, double ty, string s, double a, Color? c = null)
    {
        if (a <= 0.003) return;
        Color col = c ?? Color.FromArgb(220, 230, 250);
        double k = EOut(a);
        Line(g, x, y, Mix(x, tx, k), Mix(y, ty, k), col, 2, a * 0.8);
        Disc(g, x, y, 4, col, a);
        Txt(g, s, 30, tx + (tx >= x ? 12 : -12), ty, col, a, tx >= x ? -1 : 1, Head, FontStyle.Regular, 4, Color.FromArgb(5, 7, 16));
    }

    static readonly HashSet<string> NoTag = new HashSet<string> { "dot", "dot_earth", "dot_doubt", "reveal", "sting", "ch_card", "endscreen", "twist", "eye_open", "head_on", "shark_pass", "title_card", "ending" };
    static readonly HashSet<string> HardCut = new HashSet<string> { "dot_doubt", "reveal", "ch_card", "twist", "sting", "title_card", "age392" };

    static void DrawScene(Graphics g, int i, double t)
    {
        var c = MakeCtx(i, t);
        var st = g.Save();
        Scene(g, c, scn[i]);
        g.Restore(st);
    }

    [ThreadStatic] static Bitmap tmpBmp;
    [ThreadStatic] static int devW, devH;
    // ---------------- word-timed cues ----------------
    static double[] cueT = new double[0]; static string[] cueN = new string[0]; static int[] cueL = new int[0];
    public static void SetCues(double[] t, string[] n, int[] l) { cueT = t; cueN = n; cueL = l; }
    // absolute time of the k-th cue named `name` within lines [first..last], or -1
    static double CueAbs(int first, int last, string name, int k = 0)
    {
        for (int q = 0; q < cueT.Length; q++) if (cueL[q] >= first && cueL[q] <= last && cueN[q] == name) { if (k == 0) return cueT[q]; k--; }
        return -1;
    }
    static double SlamAt(int i) { for (int q = 0; q < cueT.Length; q++) if (cueL[q] == i && cueN[q] == "slam") return cueT[q]; return ls[i] + 0.15; }

    static void Frame(Graphics g, double t)
    {
        curT = t;
        int i = LineAt(t);
        // camera punch / shake / flash / glitch driven by cues
        double punch = 0, sx = 0, sy = 0, flash = 0, glitch = 0;
        for (int q = 0; q < cueT.Length; q++)
        {
            double dt = t - cueT[q];
            if (dt < 0 || dt > 1.5) continue;
            switch (cueN[q])
            {
                case "boom": punch += 0.035 * Math.Exp(-dt * 6); { double am = 11 * Math.Exp(-dt * 6.5); sx += am * Math.Sin(dt * 83); sy += am * Math.Cos(dt * 71); } flash += 0.22 * Math.Exp(-dt * 12); break;
                case "hit": punch += 0.022 * Math.Exp(-dt * 9); break;
                case "slam": punch += 0.012 * Math.Exp(-dt * 10); break;
                case "glitch": if (dt < 0.4) glitch = Math.Max(glitch, 1 - dt / 0.4); break;
            }
        }
        var baseT = g.Transform;
        if (punch > 0.0005 || Math.Abs(sx) + Math.Abs(sy) > 0.05)
        {
            double sc = 1 + punch;
            g.TranslateTransform(F(W / 2.0 + sx), F(H / 2.0 + sy)); g.ScaleTransform(F(sc), F(sc)); g.TranslateTransform(-W / 2f, -H / 2f);
        }
        if (Theme == "parasite" && !ShortMode) FlowScenes(g, i, t); else DrawScene(g, i, t);
        // crossfade from the previous scene
        double tr = 0.45;
        int f = gFirst[i];
        if (Theme != "parasite" && f > 0 && t - shotT[f] < tr && !HardCut.Contains(scn[f]) && !HardCut.Contains(scn[f - 1]))
        {
            if (tmpBmp == null || tmpBmp.Width != devW) tmpBmp = new Bitmap(devW, devH, PixelFormat.Format32bppArgb);
            using (var g2 = Graphics.FromImage(tmpBmp))
            {
                Setup(g2); g2.Transform = g.Transform; g2.SetClip(new RectangleF(0, 0, W, H));
                DrawScene(g2, f - 1, t);
            }
            var tf = g.Transform; var clip = g.Clip; g.ResetTransform(); g.ResetClip();
            double k = Sm((t - shotT[f]) / tr);
            var cm = new ColorMatrix { Matrix33 = F(1 - k) };
            using (var ia = new ImageAttributes())
            {
                ia.SetColorMatrix(cm);
                g.DrawImage(tmpBmp, new Rectangle(0, 0, devW, devH), 0, 0, devW, devH, GraphicsUnit.Pixel, ia);
            }
            g.Transform = tf; g.Clip = clip;
        }
        g.Transform = baseT;
        if (scn[i] != "wineglass" && Theme != "venus" && Theme != "parasite") Dust(g, t);
        if (Theme != "abyss" && Theme != "venus" && Theme != "parasite") Vignette(g, 0.9);
        // light streak on soft scene changes and on whoosh cues
        if (Theme != "parasite" && f > 0 && !HardCut.Contains(scn[f]) && !HardCut.Contains(scn[f - 1])) Streak(g, (t - shotT[f] + 0.05) / 0.55, 0);
        for (int q = 0; q < cueT.Length; q++) if (Theme != "parasite" && cueN[q] == "whoosh") { double u = (t - cueT[q] + 0.1) / 0.6; if (u > 0 && u < 1) Streak(g, u, 1); }
        if (flash > 0.004) using (var br = new SolidBrush(Color.FromArgb(B(255 * flash), 255, 250, 235))) g.FillRectangle(br, 0, 0, W, H);
        if (glitch > 0) GlitchFx(g, t, glitch);
        // chapter tag (top-left)
        if (!ShortMode && Theme != "neutron" && Theme != "abyss" && Theme != "venus" && Theme != "parasite" && !NoTag.Contains(scn[i]) && chapTitle.ContainsKey(chap[i]))
        {
            double a = 0.75 * Lin(t, shotT[f], shotT[f] + 0.6);
            Txt(g, string.Format("{0:D2}", chap[i]), 26, 70, 62, GoldD, a, -1, Head, FontStyle.Bold);
            Line(g, 112, 62, 140, 62, GoldD, 2, a);
            Txt(g, chapTitle[chap[i]], 24, 152, 62, Color.FromArgb(200, 210, 230), a, -1, Head, FontStyle.Regular, 0, null, 2);
        }
        // slam caption of the current line
        if (!string.IsNullOrEmpty(caps[i]) && scn[i] != "ch_card" && !NoSlam.Contains(scn[i]))
        {
            double t1 = i + 1 < N ? Math.Max(le[i] + 0.2, shotT[i + 1]) : le[i] + 0.5;
            if (ShortMode) Slam(g, caps[i], t, SlamAt(i), t1, H * 0.30, 110, Color.FromArgb(255, 215, 40));
            else if (scn[i] == "p7_open") Slam(g, caps[i], t, SlamAt(i), t1, 900, 132, Color.FromArgb(255, 215, 40));
            else Slam(g, caps[i], t, SlamAt(i), t1, 905, 78, Color.White);
        }
        if (ShortMode) WordCaptions(g, t);
    }

    // Shorts: word-by-word captions, 3-word chunks, active word in yellow (timing from character position in the line).
    static double MeasureW(string s, double size)
    {
        using (var p = new GraphicsPath(FillMode.Winding))
        using (var sf = new StringFormat(StringFormat.GenericTypographic))
        { p.AddString(s, Head, (int)FontStyle.Bold, F(size), new PointF(0, 0), sf); return p.GetBounds().Width; }
    }
    public static string[] lineText = new string[0];
    public static void SetLineText(string[] s) { lineText = s; }
    static void WordCaptions(Graphics g, double t)
    {
        for (int i = 0; i < N; i++)
        {
            if (i >= lineText.Length || string.IsNullOrEmpty(lineText[i]) || t < ls[i] - 0.05 || t > le[i] + 0.1) continue;
            var words = lineText[i].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int total = 0; foreach (var w in words) total += w.Length + 1;
            double u = C01((t - ls[i]) / Math.Max(0.1, le[i] - ls[i]));
            int acc = 0, cur = words.Length - 1;
            for (int k = 0; k < words.Length; k++) { if ((acc + words[k].Length + 1) / (double)total > u) { cur = k; break; } acc += words[k].Length + 1; }
            int c0 = cur / 3 * 3;
            double y = H * 0.75;
            var chunk = new System.Collections.Generic.List<string>();
            for (int k = c0; k < Math.Min(words.Length, c0 + 3); k++) chunk.Add(words[k].ToUpperInvariant());
            // measure each word, lay the chunk out centred
            double size = 92, gap = 30, totalW = 0; var ws = new double[chunk.Count];
            for (int k = 0; k < chunk.Count; k++) { ws[k] = MeasureW(chunk[k], size * 1.08) + size * 0.14; totalW += ws[k] + (k > 0 ? gap : 0); }
            double sc = Math.Min(1, (W - 80) / Math.Max(1, totalW)); double x = W / 2.0 - totalW * sc / 2;
            for (int k = 0; k < chunk.Count; k++)
            {
                bool active = c0 + k == cur;
                double pop = active ? 1 + 0.12 * (1 - EOut(C01((u * total - 0) / 1))) : 1;
                Txt(g, chunk[k], size * sc * (active ? 1.08 : 1), x + ws[k] * sc / 2, y, active ? Color.FromArgb(255, 215, 40) : Color.White, 1, 0, Head, FontStyle.Bold, size * 0.14 * sc, Color.Black, 0, 0, 2000);
                x += (ws[k] + gap) * sc;
            }
            break;
        }
    }

    // drifting foreground dust for depth
    static void Dust(Graphics g, double t)
    {
        var r = new Random(77);
        for (int k = 0; k < 36; k++)
        {
            double sp = 8 + r.NextDouble() * 22, x0 = r.NextDouble() * (W + 200), y0 = r.NextDouble() * H, sz = 1.5 + r.NextDouble() * 4.5, ph = r.NextDouble() * 6.28;
            double x = (x0 - t * sp) % (W + 200); if (x < 0) x += W + 200; x -= 100;
            double y = y0 + Math.Sin(t * 0.3 + ph) * 18;
            Glow(g, x, y, sz * 2.2, Color.FromArgb(200, 220, 255), 0.10 + 0.06 * Math.Sin(t * 0.8 + ph));
        }
    }
    // diagonal light streak sweeping across; u in 0..1
    static void Streak(Graphics g, double u, int style)
    {
        if (u <= 0 || u >= 1) return;
        double a = Math.Sin(Math.PI * u) * (style == 0 ? 0.45 : 0.3);
        double x = Mix(-500, W + 500, EInOut(u));
        Color c = style == 0 ? Color.FromArgb(255, 235, 200) : Color.FromArgb(190, 220, 255);
        Sprite(g, GlowBmp(), x, H / 2.0, 260, H * 2.2, 14, c, a * 0.5);
        Sprite(g, GlowBmp(), x, H / 2.0, 70, H * 2.2, 14, Color.White, a);
    }
    static void GlitchFx(Graphics g, double t, double k)
    {
        var r = new Random((int)(t * 30));
        for (int b = 0; b < 7; b++)
        {
            double y = r.NextDouble() * H, h = 6 + r.NextDouble() * 40, off = (r.NextDouble() - 0.5) * 80 * k;
            Color c = b % 3 == 0 ? Color.FromArgb(B(90 * k), 255, 40, 60) : b % 3 == 1 ? Color.FromArgb(B(90 * k), 40, 220, 255) : Color.FromArgb(B(60 * k), 255, 255, 255);
            using (var br = new SolidBrush(c)) g.FillRectangle(br, F(off), F(y), W, F(h));
        }
        using (var p = new Pen(Color.FromArgb(B(70 * k), 0, 0, 0), 2f)) for (int y = 0; y < H; y += 5) g.DrawLine(p, 0, y, W, y);
    }
    static readonly HashSet<string> NoSlam = new HashSet<string> { "reveal", "dot_doubt", "twist", "dial", "expand", "question", "flicker", "name", "ruler", "andromeda" };
    static double SlamDelay(int i) { return 0.15; }

    static void Setup(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.CompositingQuality = CompositingQuality.HighQuality; g.InterpolationMode = InterpolationMode.HighQualityBilinear;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
    }

    public static string Render(string outDir, int from, int to, int step, double scale, string prefix = "f", int threads = 1)
    {
        Directory.CreateDirectory(outDir);
        var enc = Array.Find(ImageCodecInfo.GetImageEncoders(), e => e.MimeType == "image/jpeg");
        var errors = new System.Collections.Concurrent.ConcurrentBag<string>();
        var frames = new List<int>(); for (int f = from; f < to; f += step) frames.Add(f);
        Parallel.ForEach(frames, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, threads) }, f =>
        {
            try
            {
                int w = (int)(W * scale), h = (int)(H * scale);
                devW = w; devH = h;
                using (var bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb))
                using (var g = Graphics.FromImage(bmp))
                {
                    Setup(g);
                    g.ScaleTransform(F(scale), F(scale));
                    g.SetClip(new RectangleF(0, 0, W, H));
                    Frame(g, f / (double)FPS);
                    var ep = new EncoderParameters(1); ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 95L);
                    bmp.Save(Path.Combine(outDir, prefix + (f + 1).ToString("D6") + ".jpg"), enc, ep);
                }
            }
            catch (Exception ex) { errors.Add(f + ": " + ex.ToString()); }
        });
        return errors.Count == 0 ? "ok " + frames.Count : string.Join("\n", errors);
    }
}
