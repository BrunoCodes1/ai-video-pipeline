using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

public static partial class Ab
{
    // Thumbnail: glowing dot on the golden arc, red ring, slanted "NOT A STAR?" headline. Saved 1280x720 JPG.
    public static void Thumb(string path)
    {
        using (var bmp = new Bitmap(W, H, PixelFormat.Format24bppRgb))
        using (var g = Graphics.FromImage(bmp))
        {
            Setup(g); devW = W; devH = H;
            double zoom = 3.4, cx = EarX + 118, cy = EarY + 32;
            var o = new WorldOpt { earA = 1, earSize = 2.4, arcGlow = 1.0, nebA = 0.3, impression = 0, galA = 1 };
            World(g, 2.0, zoom, cx, cy, o);
            var p = WorldToScreen(EarX, EarY, zoom, cx, cy);
            Glow(g, p.X, p.Y, 220, StarBlue, 0.55);
            StarPoint(g, p.X, p.Y, 13, StarBlue, 1);
            using (var pen = new Pen(Color.FromArgb(240, 235, 30, 30), 14f)) g.DrawEllipse(pen, p.X - 150, p.Y - 150, 300, 300);
            Vignette(g, 1.0);
            var st = g.Save();
            g.TranslateTransform(1290, 720); g.RotateTransform(-7);
            Txt(g, "NOT A", 200, 0, -120, Color.White, 1, 0, Head, FontStyle.Bold, 26, Color.Black, 0, 0, 1200);
            Txt(g, "STAR?", 270, 0, 110, Color.FromArgb(255, 210, 60), 1, 0, Head, FontStyle.Bold, 30, Color.Black, 0, 0, 1200);
            g.Restore(st);
            using (var path2 = RoundRect(60, 900, 600, 110, 22))
            using (var br = new SolidBrush(Color.FromArgb(235, 10, 12, 24))) g.FillPath(br, path2);
            Txt(g, "12.9 BILLION YEARS", 58, 360, 955, Color.White, 1, 0, Head, FontStyle.Bold, 0, null, 0, 0, 560);
            using (var small = new Bitmap(1280, 720, PixelFormat.Format24bppRgb))
            using (var g2 = Graphics.FromImage(small))
            {
                g2.InterpolationMode = InterpolationMode.HighQualityBicubic; g2.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g2.DrawImage(bmp, 0, 0, 1280, 720);
                var enc = Array.Find(ImageCodecInfo.GetImageEncoders(), e => e.MimeType == "image/jpeg");
                var ep = new EncoderParameters(1); ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 93L);
                small.Save(path, enc, ep);
            }
        }
    }
}
