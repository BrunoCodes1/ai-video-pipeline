using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;

// Vertical Short (1080x1920) composed from the landscape episode frames:
// blurred backdrop, framed 16:9 picture in the middle, hook text on top, big captions under it, end card.
public static partial class Ab
{
    public static string ComposeShort(string srcDir, string outDir, double t0, double t1, double endCard,
                                      double[] lineS, double[] lineE, string[] lineText, string hookA, string hookB, double hookSwitch)
    {
        Directory.CreateDirectory(outDir);
        int SW = 1080, SH = 1920;
        int n = (int)Math.Round((t1 - t0 + endCard) * FPS);
        var enc = Array.Find(ImageCodecInfo.GetImageEncoders(), e => e.MimeType == "image/jpeg");
        var errors = new System.Collections.Concurrent.ConcurrentBag<string>();
        Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = 8 }, k =>
        {
            try
            {
                double t = t0 + k / (double)FPS;
                bool card = t > t1;
                int src = (int)Math.Round(Math.Min(t, t1) * FPS) + 1;
                string p = Path.Combine(srcDir, "f" + src.ToString("D6") + ".jpg");
                using (var bmp = new Bitmap(SW, SH, PixelFormat.Format24bppRgb))
                using (var g = Graphics.FromImage(bmp))
                using (var img = Image.FromFile(p))
                {
                    Setup(g);
                    // blurred backdrop: tiny copy scaled up
                    using (var tiny = new Bitmap(48, 27))
                    {
                        using (var tg = Graphics.FromImage(tiny)) { tg.InterpolationMode = InterpolationMode.HighQualityBilinear; tg.DrawImage(img, 0, 0, 48, 27); }
                        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                        g.DrawImage(tiny, -400, 0, SW + 800, SH);
                    }
                    using (var br = new SolidBrush(Color.FromArgb(150, 2, 4, 12))) g.FillRectangle(br, 0, 0, SW, SH);
                    // main picture, slightly zoomed (crop 10% each side)
                    double ph = 760, py = 600;
                    var srcRect = new Rectangle(192, 108, 1536, 864);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    double cardK = card ? EOut(Lin(t, t1, t1 + 0.5)) : 0;
                    float a = F(1 - 0.75 * cardK);
                    using (var ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(new ColorMatrix { Matrix33 = a });
                        g.DrawImage(img, new Rectangle(0, (int)py, SW, (int)ph), srcRect.X, srcRect.Y, srcRect.Width, srcRect.Height, GraphicsUnit.Pixel, ia);
                    }
                    Line2(g, 0, py, SW, py, Gold, 4, 0.9 * a); Line2(g, 0, py + ph, SW, py + ph, Gold, 4, 0.9 * a);
                    // hook (top)
                    string hook = t < hookSwitch ? hookA : hookB;
                    double hp = Back(Lin(t, t < hookSwitch ? 0.1 : hookSwitch, (t < hookSwitch ? 0.1 : hookSwitch) + 0.35));
                    var st = g.Save(); g.TranslateTransform(SW / 2f, 330f); g.ScaleTransform(F(Mix(1.25, 1, hp)), F(Mix(1.25, 1, hp)));
                    var parts = hook.Split('\n');
                    for (int q = 0; q < parts.Length; q++)
                        TxtW(g, parts[q], 96, 0, (q - (parts.Length - 1) / 2.0) * 110, q == parts.Length - 1 ? Color.FromArgb(255, 215, 40) : Color.White, 1 - cardK, 1000);
                    g.Restore(st);
                    // captions (current spoken line), below the picture
                    if (!card)
                        for (int i = 0; i < lineS.Length; i++)
                            if (t >= lineS[i] - 0.05 && t <= lineE[i] + 0.15)
                            {
                                var wrap = Wrap(lineText[i], 26);
                                for (int q = 0; q < wrap.Length; q++)
                                    TxtW(g, wrap[q], 62, SW / 2.0, 1480 + q * 80 - (wrap.Length - 1) * 40, Color.White, 1, 1000);
                            }
                    // end card
                    if (card)
                    {
                        double ca = cardK;
                        TxtW(g, "STAR", 150, SW / 2.0, 820, StarBlue, ca, 1000);
                        TxtW(g, "or", 80, SW / 2.0, 950, Color.White, ca, 1000);
                        TxtW(g, "CLUSTER?", 150, SW / 2.0, 1080, Color.FromArgb(255, 215, 40), ca, 1000);
                        TxtW(g, "FULL STORY ON THE CHANNEL", 58, SW / 2.0, 1400, Color.White, ca * (0.7 + 0.3 * Math.Sin(t * 6)), 1000);
                    }
                    var ep = new EncoderParameters(1); ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 95L);
                    bmp.Save(Path.Combine(outDir, "s" + (k + 1).ToString("D6") + ".jpg"), enc, ep);
                }
            }
            catch (Exception ex) { errors.Add(k + ": " + ex.Message); }
        });
        return errors.Count == 0 ? "ok " + n : string.Join("\n", errors);
    }
    // Cut [t0,t1] out of a 16-bit stereo 44.1k wav with a fade-out at the end.
    public static void CutWav(string src, string dst, double t0, double t1, double fade)
    {
        var b = File.ReadAllBytes(src); int off = 44, sr = 44100, blk = 4;
        int a = (int)(t0 * sr), e = Math.Min((b.Length - off) / blk, (int)(t1 * sr)), n = e - a;
        using (var w = new BinaryWriter(File.Create(dst)))
        {
            w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + n * blk); w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            w.Write(16); w.Write((short)1); w.Write((short)2); w.Write(sr); w.Write(sr * blk); w.Write((short)blk); w.Write((short)16);
            w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(n * blk);
            for (int i = 0; i < n; i++)
            {
                double g = Math.Min(1, (n - i) / (fade * sr));
                for (int c = 0; c < 2; c++) w.Write((short)(BitConverter.ToInt16(b, off + (a + i) * blk + c * 2) * g));
            }
        }
    }
    static void Line2(Graphics g, double x1, double y1, double x2, double y2, Color c, double w, double a)
    { using (var p = new Pen(A(c, a), F(w))) g.DrawLine(p, F(x1), F(y1), F(x2), F(y2)); }
    static void TxtW(Graphics g, string s, double size, double x, double y, Color c, double a, double maxW)
    {
        if (a <= 0.01) return;
        Txt(g, s, size, x + 6, y + 8, Color.Black, a * 0.6, 0, Head, FontStyle.Bold, size * 0.13, Color.Black, 0, 0, maxW);
        Txt(g, s, size, x, y, c, a, 0, Head, FontStyle.Bold, size * 0.12, Color.Black, 0, 0, maxW);
    }
    static string[] Wrap(string s, int max)
    {
        var words = s.Split(' '); var lines = new System.Collections.Generic.List<string>(); string cur = "";
        foreach (var w in words) { if (cur.Length + w.Length + 1 > max && cur.Length > 0) { lines.Add(cur); cur = w; } else cur = cur.Length == 0 ? w : cur + " " + w; }
        if (cur.Length > 0) lines.Add(cur);
        return lines.ToArray();
    }
}
