using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Ep6 director: one shot table for the whole episode. The same table drives the pictures and the action sounds.
public static partial class Ab
{
    public class Shot
    {
        public double at;              // seconds from the start of the scene
        public string kind;            // base | eye | head | body | mface | custom name
        public double z = 1, fx = 0.5, fy = 0.5, lx, ly;
        public string face = "calm", bg = "reef", sfx;
    }
    static Shot Base(double at, double z = 1, double fx = 0.5, double fy = 0.5, string sfx = null) { return new Shot { at = at, kind = "base", z = z, fx = fx, fy = fy, sfx = sfx }; }
    static Shot Fish(double at, string kind, string face, string bg, string sfx = null, double lx = 0, double ly = 0) { return new Shot { at = at, kind = kind, face = face, bg = bg, sfx = sfx, lx = lx, ly = ly }; }
    static Shot Own(double at, string kind, string face = "calm", string sfx = null) { return new Shot { at = at, kind = kind, face = face, sfx = sfx }; }

    // L(k) = start of the k-th line of the scene; cue(name, fallback) = time of a word cue. All scene-local.
    public static List<Shot> ShotList(string s, Func<int, double> L, Func<string, double, double> cue, double dur)
    {
        var a = new List<Shot>();
        switch (s)
        {
            case "p7_open":
                a.Add(Base(0)); a.Add(Base(L(0) + 2.2, 2.3, 0.5, 0.66, "sting"));
                a.Add(Fish(L(1) + 0.2, "eye", "panic", "dusk", "gasp", -0.2, 0.9)); a.Add(Base(L(1) + 3.1, 1.55, 0.5, 0.7, "whoosh"));
                a.Add(Fish(L(2) - 0.1, "head", "pain", "dusk", "thud")); a.Add(Base(L(2) + 2.7, 1.0, 0.5, 0.5, "sting"));
                break;
            case "p7_hunt":
                a.Add(Own(0, "pouch")); a.Add(Base(L(1) + 1.6, 1.7, 0.27, 0.58, "whoosh")); a.Add(Own(L(2) - 0.1, "mface", "curious", "pop"));
                a.Add(Base(L(2) + 2.4, 2.6, 0.34, 0.58)); a.Add(Own(L(3) - 0.1, "hide", "panic", "sting")); a.Add(Own(L(3) + 2.6, "mface", "alarm", "gasp"));
                a.Add(Own(L(4) - 0.1, "tiny", "calm", "whoosh")); a.Add(Own(L(4) + 2.9, "mface", "sleepy")); a.Add(Own(L(5) - 0.15, "mface", "alarm", "sting"));
                a.Add(Own(L(5) + 1.3, "pov", "calm", "boom")); a.Add(Own(L(6) + 0.1, "mface", "angry", "whoosh")); a.Add(Base(L(6) + 1.6, 1.25, 0.6, 0.48, "whoosh"));
                break;
            case "p7_gills":
            {
                double sk = cue("skitter", 3);
                a.Add(Base(0)); a.Add(Base(sk - 0.2, 2.2, 0.52, 0.55, "whoosh")); a.Add(Fish(L(1) - 0.1, "eye", "alarm", "dusk", "gasp", -0.8, 0.2));
                a.Add(Fish(L(1) + 2.0, "head", "suspicious", "dusk")); a.Add(Fish(L(2) - 0.1, "body", "sleepy", "dusk")); a.Add(Fish(L(3) + 0.2, "eye", "sleepy", "dusk"));
                break;
            }
            case "p7_inside":
                a.Add(Base(0)); a.Add(Base(L(0) + 2.4, 2.4, 0.54, 0.52, "whoosh")); a.Add(Fish(L(1) - 0.1, "head", "happy", "reef", "pop"));
                a.Add(Base(L(1) + 2.2, 1.6, 0.52, 0.52)); a.Add(Fish(L(2) - 0.1, "body", "calm", "reef")); a.Add(Base(L(2) + 2.2, 2.9, 0.5, 0.5, "sting"));
                a.Add(Fish(L(3) - 0.1, "head", "suspicious", "reef", "gasp", -0.9, 0.3)); a.Add(Own(L(3) + 2.1, "scratch", "pain", "shake")); a.Add(Fish(L(4) - 0.15, "body", "happy", "reef", "pop"));
                break;
            case "p7_change":
                a.Add(Base(0)); a.Add(Base(L(0) + 1.6, 2.4, 0.5, 0.33, "sting")); a.Add(Base(L(1) - 0.1, 1.1, 0.5, 0.52, "whoosh"));
                a.Add(Base(L(1) + 2.3, 2.5, 0.38, 0.62)); a.Add(Fish(L(1) + 4.4, "eye", "sleepy", "night")); a.Add(Base(L(2) - 0.1, 1.9, 0.5, 0.36, "boom"));
                a.Add(Base(L(2) + 2.3, 0.92, 0.5, 0.52, "thud")); a.Add(Base(L(3) + 1.2, 3.0, 0.5, 0.3, "sting"));
                break;
            case "p7_crawl":
                a.Add(Base(0)); a.Add(Own(L(0) + 2.4, "walk", "calm", "whoosh")); a.Add(Fish(L(1) - 0.1, "eye", "alarm", "dusk", "gasp", -0.6, 0.6));
                a.Add(Base(L(1) + 1.9, 2.0, 0.5, 0.52)); a.Add(Fish(L(2) - 0.1, "body", "panic", "dusk", "shake")); a.Add(Own(L(2) + 2.0, "walk", "calm"));
                a.Add(Base(L(3) - 0.1, 2.7, 0.5, 0.72, "sting")); a.Add(Fish(L(4) + 0.3, "eye", "panic", "dusk", "gasp", 0, 0.9));
                break;
            case "p7_clamp":
            {
                double q = cue("squelch", 4);
                a.Add(Base(0)); a.Add(Base(q - 1.2, 2.3, 0.56, 0.66, "whoosh")); a.Add(Fish(q + 0.4, "eye", "pain", "dusk", "thud"));
                a.Add(Base(L(2) - 0.1, 1.5, 0.54, 0.66)); a.Add(Fish(L(2) + 1.7, "head", "sad", "dusk")); a.Add(Base(L(3) - 0.1, 2.8, 0.66, 0.66, "sting"));
                a.Add(Fish(L(4) - 0.1, "head", "gape", "reef", "gasp")); a.Add(Own(L(4) + 1.4, "scratch", "panic", "shake")); a.Add(Base(L(4) + 3.0, 1.9, 0.54, 0.66, "thud"));
                break;
            }
            case "p7_wither":
            {
                double h = cue("hit", dur - 2);
                a.Add(Base(0)); a.Add(Base(L(0) + 2.0, 2.4, 0.5, 0.72)); a.Add(Fish(L(1) - 0.1, "eye", "sad", "dusk", null, 0, 0.7));
                a.Add(Base(L(1) + 1.8, 1.5, 0.5, 0.68)); a.Add(Own(L(2) - 0.1, "eatfail", "curious", "whoosh")); a.Add(Own(L(2) + 2.2, "eatfail2", "sad", "thud"));
                a.Add(Fish(L(3) - 0.1, "body", "sleepy", "night")); a.Add(Base(L(3) + 1.9, 2.1, 0.5, 0.74, "sting")); a.Add(Fish(L(4) + 0.1, "eye", "suspicious", "night", null, -0.7, 0.6));
                a.Add(Base(h - 0.7, 1.7, 0.52, 0.72, "whoosh")); a.Add(Fish(h + 1.3, "head", "alarm", "dusk", "gasp"));
                break;
            }
            case "p7_replace":
                a.Add(Base(0)); a.Add(Base(L(0) + 2.2, 2.2, 0.5, 0.66, "thud")); a.Add(Fish(L(1) - 0.1, "eye", "alarm", "dusk", "gasp", 0, 0.9));
                a.Add(Own(L(1) + 1.9, "scratch", "panic", "shake")); a.Add(Base(L(2) - 0.1, 1.0, 0.5, 0.5, "boom")); a.Add(Base(L(2) + 1.8, 2.6, 0.5, 0.52, "sting"));
                break;
            case "p7_eat":
            {
                double q = cue("squelch", 8);
                a.Add(Fish(0, "head", "sleepy", "reef")); a.Add(Own(L(0) + 1.4, "hunt", "curious", "whoosh")); a.Add(Own(L(1) - 0.1, "hunt", "gape", "whoosh"));
                a.Add(Own(L(1) + 1.9, "chomp", "chew", "chomp")); a.Add(Base(L(2) - 0.1, 1.0)); a.Add(Base(q - 0.2, 2.1, 0.62, 0.64, "thud"));
                a.Add(Own(q + 2.2, "window", "calm", "chomp")); a.Add(Base(L(3) - 0.1, 1.45, 0.56, 0.66)); a.Add(Own(L(3) + 2.6, "stare", "calm", "sting"));
                a.Add(Fish(L(4) + 0.3, "body", "happy", "reef", "pop"));
                break;
            }
            case "p7_nights":
                a.Add(Base(0)); a.Add(Fish(L(0) + 1.8, "eye", "sleepy", "night")); a.Add(Fish(L(1) - 0.1, "body", "happy", "day", "pop"));
                a.Add(Own(L(1) + 2.1, "window", "calm", "thud")); a.Add(Own(L(2) - 0.1, "hunt", "gape", "whoosh")); a.Add(Own(L(2) + 1.8, "chomp", "chew", "chomp"));
                a.Add(Base(L(2) + 3.8, 1.2, 0.4, 0.5)); a.Add(Own(L(2) + 6.2, "stare", "calm", "thud")); a.Add(Own(L(3) - 0.1, "window", "calm", "whoosh"));
                a.Add(Fish(cue("skitter", L(3) + 3) - 0.2, "eye", "alarm", "day", "sting", 0, 0.9)); a.Add(Own(L(4) + 0.2, "window", "calm", "thud")); a.Add(Fish(L(4) + 2.4, "body", "sad", "dusk"));
                break;
            case "p7_mate":
            {
                double sk = cue("skitter", 3);
                a.Add(Base(0)); a.Add(Own(L(0) + 2.0, "stare", "calm", "sting")); a.Add(Base(sk - 0.1, 2.4, 0.34, 0.65, "whoosh"));
                a.Add(Base(L(1) + 0.6, 1.0)); a.Add(Own(L(1) + 2.6, "window", "calm", "thud")); a.Add(Base(L(2) - 0.1, 1.7, 0.46, 0.66, "sting"));
                break;
            }
            case "p7_brood":
                a.Add(Base(0)); a.Add(Base(L(0) + 2.0, 2.0, 0.5, 0.74, "whoosh")); a.Add(Own(L(1) - 0.1, "belly", "calm", "sting"));
                a.Add(Base(L(1) + 2.0, 3.1, 0.46, 0.78, "sting")); a.Add(Own(L(2) - 0.1, "window", "calm", "thud")); a.Add(Own(L(3) - 0.1, "stare", "calm", "thud"));
                a.Add(Base(L(3) + 2.4, 1.45, 0.52, 0.68)); a.Add(Fish(L(4) - 0.1, "eye", "alarm", "night", "gasp", 0, 0.9)); a.Add(Base(L(4) + 1.7, 2.6, 0.5, 0.78, "boom"));
                break;
            case "p7_release":
            {
                double sn = cue("sonar", L(1) + 0.4);
                a.Add(Fish(0, "eye", "sleepy", "night")); a.Add(Fish(1.2, "eye", "alarm", "night", "gasp", 0, 0.9)); a.Add(Base(sn - 0.25, 1.35, 0.5, 0.6, "boom"));
                a.Add(Own(sn + 1.7, "spew", "panic", "whoosh")); a.Add(Base(L(2) - 0.1, 2.2, 0.5, 0.62, "sting")); a.Add(Fish(L(2) + 2.2, "eye", "panic", "night", "gasp", 0.9, -0.4));
                a.Add(Own(L(3) - 0.1, "spew", "gape", "whoosh")); a.Add(Base(L(3) + 2.2, 1.0)); a.Add(Own(L(4) - 0.1, "cloud", "alarm", "thud")); a.Add(Own(L(4) + 2.2, "cloud", "sad"));
                break;
            }
            case "p7_drift":
                a.Add(Base(0)); a.Add(Own(L(0) + 2.0, "mface", "curious", "pop")); a.Add(Base(L(1) - 0.1, 2.2, 0.3, 0.64));
                a.Add(Fish(L(1) + 2.2, "body", "sad", "night")); a.Add(Own(L(2) - 0.1, "other", "happy", "pop")); a.Add(Own(L(2) + 2.2, "other", "sleepy"));
                a.Add(Own(L(3) - 0.1, "pov", "calm", "sting")); a.Add(Own(L(3) + 1.8, "mface", "angry", "whoosh")); a.Add(Own(cue("drop", L(3) + 3) - 0.1, "other", "alarm", "boom"));
                break;
            case "p7_end":
                a.Add(Fish(0, "head", "calm", "reef")); a.Add(Fish(L(0) + 2.4, "eye", "suspicious", "reef", "gasp", 0.2, 0.9)); a.Add(Own(L(1) - 0.1, "stare", "calm", "sting"));
                a.Add(Base(L(2) - 0.35, 1.0, 0.5, 0.5, "boom"));
                break;
            case "p7_reef":
            case "p7_dusk":
            {
                // pictures for these two live in AbTongueShots; only their action sounds are listed here
                if (s == "p7_reef") { a.Add(Own(L(1) + 2.1 + 1.0, "x", "calm", "whoosh")); a.Add(Own(L(1) + 3.9, "x", "calm", "chomp")); a.Add(Own(L(2) + 0.15, "x", "calm", "sting")); }
                else { a.Add(Own(cue("shimmer", L(2) + 3) - 0.3, "x", "calm", "whoosh")); a.Add(Own(L(3) + 2.3, "x", "calm", "boom")); a.Add(Own(L(3) + 2.6, "x", "calm", "gasp")); a.Add(Own(L(4) + 2.05, "x", "calm", "sting")); }
                break;
            }
            default: a.Add(Base(0)); break;
        }
        return a;
    }

    // ------------------------------------------------------------ pictures
    static void Backdrop(Graphics g, string bg, double t)
    {
        if (bg == "reef") { ReefBg(g, t, 1); return; }
        ReefBg(g, t * 0.45, 1);
        if (bg == "day") { Dim(g, 0.08, Color.FromArgb(255, 220, 150)); return; }
        if (bg == "dusk") { using (var br = new LinearGradientBrush(new Rectangle(0, -300, W, H + 601), Color.FromArgb(150, 120, 50, 80), Color.FromArgb(190, 10, 8, 34), 90f)) g.FillRectangle(br, -300, -300, W + 600, H + 600); return; }
        Dim(g, 0.68, Color.FromArgb(2, 8, 26));
    }

    // a newborn's own face, big enough to read
    static void MancaFace(Graphics g, string face, double x, double y, double s, double t, double lookX, double lookY)
    {
        var st = g.Save(); g.TranslateTransform(F(x), F(y)); g.ScaleTransform(F(s), F(s));
        Color shell = Color.FromArgb(232, 226, 208), dk = Color.FromArgb(150, 130, 116), line = Color.FromArgb(80, 56, 46);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int k = 0; k < 3; k++)
            {
                double sw = (face == "panic" ? 34 : 12) * Math.Sin(t * (face == "panic" ? 17 : 6) + k + side);
                Seg(g, side * 190, 90 + k * 80, side * (330 + 20 * k) + sw, 130 + k * 95, dk, 34, 1); Seg(g, side * (330 + 20 * k) + sw, 130 + k * 95, side * (380 + 10 * k) + sw * 1.4, 240 + k * 90, shell, 20, 1);
            }
            using (var pen = new Pen(shell, 18) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawBezier(pen, side * 90, -200, side * 150, F(-380 - 20 * Math.Sin(t * 4 + side)), side * 300, -390, F(side * 430), F(-300 + 40 * Math.Sin(t * 5 + side)));
        }
        for (int k = 3; k >= 1; k--) Blob(g, new[] { P(-250 + k * 18, 70 + k * 105), P(0, k * 105 - 10), P(250 - k * 18, 70 + k * 105), P(0, 170 + k * 105) }, shell, dk, 1, 0.6f, line, 6);
        Blob(g, new[] { P(-250, -40), P(-170, -210), P(0, -250), P(170, -210), P(250, -40), P(150, 130), P(0, 165), P(-150, 130) }, shell, dk, 1, 0.55f, line, 8);
        for (int side = -1; side <= 1; side += 2) ActEye(g, face == "gape" ? "alarm" : face, side * 108, -50, 80, t, lookX, lookY, shell, line, 1, side);
        double open = face == "alarm" ? 34 : face == "panic" ? 48 + 6 * Math.Sin(t * 20) : face == "curious" ? 16 : 0;
        if (open > 0) { using (var br = new SolidBrush(Color.FromArgb(70, 30, 26))) g.FillEllipse(br, F(-open), F(72 - open * 0.6), F(2 * open), F(open * 1.5)); }
        else using (var pen = new Pen(line, 11) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            if (face == "happy") g.DrawBezier(pen, -48, 70, -20, 112, 20, 112, 48, 70);
            else if (face == "angry") g.DrawLines(pen, new[] { P(-50, 92), P(-24, 74), P(0, 94), P(24, 74), P(50, 92) });
            else g.DrawBezier(pen, -40, 92, -14, 82, 14, 82, 40, 92);
        }
        g.Restore(st);
    }

    static void TongueDraw(Graphics g, Ctx c, string s, Shot sh, double u, double p)
    {
        double t = c.t, cx = W / 2.0, cy = H / 2.0;
        Color yel = Color.FromArgb(255, 215, 40);
        switch (sh.kind)
        {
            case "base":
            {
                double fx = W * sh.fx, fy = H * sh.fy, z = sh.z;
                if (z != 1)
                {   // slide the focus point to the middle, as far as the zoom allows
                    double tx = Math.Max(W * (1 - z), Math.Min(0, cx - fx * z)), ty = Math.Max(H * (1 - z), Math.Min(0, cy - fy * z));
                    if (z < 1) { tx = cx - fx * z; ty = cy - fy * z; using (var br = new SolidBrush(Color.FromArgb(4, 6, 10))) g.FillRectangle(br, -300, -300, W + 600, H + 600); }
                    g.TranslateTransform(F(tx), F(ty)); g.ScaleTransform(F(z), F(z));
                }
                TongueBase(g, c, s);
                break;
            }
            case "eye":
                Backdrop(g, sh.bg, t);
                SnapperAt(g, cx + (sh.face == "panic" ? 9 * Math.Sin(t * 37) : 0), cy + (sh.face == "pain" ? 12 * Math.Sin(t * 29) : 0), 340, -54, 4600, 1, t * 0.2, sh.face, sh.lx + 0.18 * Math.Sin(u * 3.3), sh.ly);
                Creep(g, 0.6);
                break;
            case "head":
                Backdrop(g, sh.bg, t);
                SnapperAt(g, W * 0.6 + (sh.face == "panic" ? 14 * Math.Sin(t * 33) : 0), H * 0.48, 340, -30, 2100, 1, t * (sh.face == "chew" ? 0.8 : 0.35), sh.face, sh.lx, sh.ly, sh.face == "gape" ? 0.6 : 0.4 * Math.Max(0, Math.Sin(t * 2.4)));
                if (sh.face == "chew") { var r = new Random(7); for (int i = 0; i < 18; i++) { double q = (u * 0.8 + r.NextDouble()) % 1.0; Disc(g, W * 0.72 + 220 * q + 60 * r.NextDouble(), H * 0.54 + 260 * q * q - 90 * r.NextDouble(), 4 + 6 * r.NextDouble(), Color.FromArgb(255, 178, 140), 1 - q); } }
                break;
            case "body":
            {
                Backdrop(g, sh.bg, t);
                double x = Mix(W * 0.4, W * 0.6, EInOut(p)), y = H * 0.5 + 30 * Math.Sin(t * 1.6);
                if (sh.face == "panic") { x += 190 * Math.Sin(u * 7); y += 90 * Math.Sin(u * 11); }
                Snapper(g, x, y, 880, 1, t * (sh.face == "panic" ? 3 : sh.face == "happy" ? 1.5 : 0.6), 1, 0, sh.face, 0.3, sh.face == "sad" ? 0.7 : 0);
                if (sh.face == "happy") FishSchool(g, t, W * 0.95 - 500 * p, H * 0.2, 260, 14, 44, -1, Color.FromArgb(30, 66, 100), 0.7, 3);
                break;
            }
            case "scratch":   // thrashing against the coral, trying to get it out
            {
                Backdrop(g, "dusk", t);
                double k = Math.Sin(u * 9);
                Snapper(g, W * 0.5 + 170 * k, H * 0.56 + 40 * Math.Sin(u * 18), 1000, 1, t * 3, 1, Math.Max(0, k), sh.face, 0.9 * Math.Sin(u * 13), -0.3);
                Coral(g, W * 0.76, H + 60, 760, Color.FromArgb(196, 90, 100), 51, t * 3, 1);
                var r = new Random(8);
                for (int i = 0; i < 30; i++) { double q = (u * 1.4 + r.NextDouble()) % 1.0, an = r.NextDouble() * 6.28; Ring(g, W * 0.7 + Math.Cos(an) * 360 * q, H * 0.6 + Math.Sin(an) * 280 * q, 5 + 12 * r.NextDouble(), Color.FromArgb(215, 238, 250), 2.5, 1 - q); }
                break;
            }
            case "pouch":     // "it started weeks ago": the newborn tumbles out of the pouch
            {
                ArcticBg(g, t);
                LouseSide(g, W * 0.4, H * 0.66, 2.3, t, 1, 1 - 0.25 * p, 0.05);
                var r = new Random(14);
                for (int i = 0; i < 22; i++) { double born = i * 0.12, age = u - born; if (age < 0) continue; Manca(g, W * 0.4 + 120 + (120 + 140 * r.NextDouble()) * age, H * 0.55 + (r.NextDouble() - 0.35) * 220 * age, 0.2 + 0.12 * r.NextDouble(), -20 + 40 * r.NextDouble(), t + i, 1); }
                double one = EOut(Lin(u, 1.0, 4.0));
                if (one > 0) Manca(g, Mix(W * 0.45, W * 0.74, one), Mix(H * 0.56, H * 0.34, one), Mix(0.3, 1.3, one), -22, t, 1);
                Creep(g, 0.7);
                break;
            }
            case "mface":
            {
                ArcticBg(g, t);
                Dim(g, 0.25, Color.FromArgb(1, 8, 16));
                SoftEllipse(g, cx, cy, 760, 560, Color.FromArgb(90, 150, 185), 0.5);
                double lx = sh.face == "curious" ? Math.Sin(u * 3.2) : sh.face == "panic" ? Math.Sin(u * 12) : 0.15 * Math.Sin(u * 2);
                MancaFace(g, sh.face, cx + (sh.face == "panic" ? 16 * Math.Sin(t * 35) : 0), cy - 30 + 16 * Math.Sin(t * 2.2), sh.face == "angry" ? 1.15 + 0.5 * p : 1.2, t, lx, sh.face == "sleepy" ? 0.5 : 0);
                if (sh.face == "angry") for (int i = 0; i < 24; i++) { double an = i * 0.262, q = (u * 1.8 + i * 0.13) % 1.0; Line(g, cx + Math.Cos(an) * (520 + 500 * q), cy + Math.Sin(an) * (360 + 360 * q), cx + Math.Cos(an) * (640 + 520 * q), cy + Math.Sin(an) * (450 + 380 * q), Color.FromArgb(180, 220, 240), 4, 0.6 * (1 - q)); }
                break;
            }
            case "hide":      // something far bigger goes by
            {
                ArcticBg(g, t);
                Coral(g, W * 0.2, H + 40, 620, Color.FromArgb(14, 52, 72), 61, t, 1); Coral(g, W * 0.34, H + 80, 480, Color.FromArgb(10, 40, 58), 62, t, 1);
                double bx = Mix(W * 1.55, -W * 0.35, p);
                Blurred(g, 3, 1, g2 => SharkSil(g2, bx, H * 0.4, 1900, Color.FromArgb(2, 10, 18), 1));
                Disc(g, bx + 760, H * 0.36, 22, Color.FromArgb(255, 214, 120), 0.95); Glow(g, bx + 760, H * 0.36, 110, Color.FromArgb(255, 190, 90), 0.5);
                Manca(g, W * 0.24 + 7 * Math.Sin(t * 31), H * 0.7 + 6 * Math.Cos(t * 27), 1.5, -30, t * 0.3, 1);
                Creep(g, 0.7);
                break;
            }
            case "tiny":      // a dot in an enormous sea
            {
                ArcticBg(g, t * 0.5);
                Dim(g, 0.4, Color.FromArgb(0, 4, 10));
                double z = 1 - 0.65 * EOut(p), x = cx + 120 * Math.Sin(t * 0.7), y = cy + 80 * Math.Sin(t * 0.9);
                SoftEllipse(g, x, y, 420 * z, 320 * z, Color.FromArgb(110, 170, 200), 0.6);
                Manca(g, x, y, 1.1 * z, 14 * Math.Sin(t * 1.4), t, 1);
                for (int i = 0; i < 3; i++) FishSchool(g, t + i * 9, W * (1.2 - ((u * 0.09 + i * 0.37) % 1.4)), H * (0.2 + 0.3 * i), 190, 10, 26, -1, Color.FromArgb(40, 80, 100), 0.55, 11 + i);
                Creep(g, 0.9);
                break;
            }
            case "pov":       // through its eyes: you, red and enormous
            {
                Backdrop(g, "dusk", t);
                double z = 1 + 0.35 * p;
                SnapperAt(g, W * 0.5, H * 0.46, 340, -54, 1700 * z, -1, t * 0.25, "sleepy", 0, 0.1);
                Manca(g, W * 0.14, H * 1.0 - 60 * p, 3.4, -42 + 5 * Math.Sin(t * 5), t, 1);
                for (int side = 0; side < 2; side++) SoftEllipse(g, side * W, H * 0.5, W * 0.42, H * 0.8, Color.Black, 0.95);
                break;
            }
            case "walk":      // seen from the side: she creeps forward inside your head
            {
                SideCut(g, t, 1, 0, 0.2);
                double go = Mix(0.15, 0.75, p);
                LouseSide(g, Mix(430, 1010, go), 790 - 20 * Math.Abs(Math.Sin(u * 7)), 0.8, t, 1, 0, 1);
                Creep(g, 0.6);
                break;
            }
            case "eatfail":
            case "eatfail2":
            {
                Backdrop(g, "dusk", t);
                bool miss = sh.kind == "eatfail2";
                SnapperAt(g, W * 0.52, H * 0.52, 470, 10, 2200, 1, t * 0.6, miss ? "sad" : "gape", 0.8, miss ? 0.8 : 0);
                double sx = miss ? W * 0.56 + 380 * p : Mix(W * 0.95, W * 0.6, p), sy = miss ? H * 0.58 + 460 * p * p : H * 0.55 + 20 * Math.Sin(t * 8);
                Shrimp(g, sx, sy, 1.5, t, 1);
                break;
            }
            case "hunt":
            {
                Dive(g, t, new DView { d = 9, sink = 0.04 });
                bool strike = sh.face == "gape";
                double lunge = strike ? EIn(Lin(u, 0.5, 1.6)) : 0;
                double mx = strike ? Mix(W * 0.4, W * 0.74, lunge) : Mix(W * 0.2, W * 0.4, p);
                for (int i = 0; i < 3; i++) Coral(g, ((i * 760 - u * 130) % (W + 600) + W + 600) % (W + 600) - 300, H + 80, 460, Color.FromArgb(150, 70, 100), 71 + i, t, 1);
                SnapperAt(g, mx, H * 0.55, 470, 10, 1700, 1, t * (1 + 2 * lunge), sh.face, 0.9, 0);
                Shrimp(g, W * 0.79 + 30 * Math.Sin(t * 8), H * 0.55 + 22 * Math.Sin(t * 5), 1.35, t, 1);
                break;
            }
            case "chomp":
            {
                Backdrop(g, "reef", t);
                SnapperAt(g, W * 0.66, H * 0.5, 440, 10, 2600, 1, t * 0.8, "chew", -0.4, 0);
                var r = new Random(4);
                for (int i = 0; i < 34; i++) { double an = r.NextDouble() * 6.28, d = 30 + 380 * r.NextDouble() * u; Disc(g, W * 0.68 + Math.Cos(an) * d, H * 0.52 + Math.Sin(an) * d * 0.7 + 60 * u * u, 4 + 9 * r.NextDouble(), Color.FromArgb(255, 180, 140), C01(1 - u / 1.8)); }
                break;
            }
            case "window":    // inside the mouth: nothing has changed
            {
                using (var br = new SolidBrush(Color.FromArgb(3, 8, 12))) g.FillRectangle(br, -200, -200, W + 400, H + 400);
                double z = Mix(1.7, 1.25, EOut(p));
                Mouth(g, t, cx, cy - 60, z, -1, 0, 1);
                Louse(g, cx, cy - 60 + 150 * z, z * 1.2, 7 * Math.Sin(u * 5), t * 1.4, 1, 1);
                Creep(g, 0.85);
                break;
            }
            case "stare":     // her face, very close, looking at you
            {
                using (var br = new SolidBrush(Color.FromArgb(16, 3, 8))) g.FillRectangle(br, -300, -300, W + 600, H + 600);
                SoftEllipse(g, cx, cy, 900, 620, Color.FromArgb(150, 40, 50), 0.55);
                double z = Mix(4.0, 5.1, EInOut(p));
                Louse(g, cx + 8 * Math.Sin(t * 1.7), cy + 112 * z, z, 3 * Math.Sin(t * 1.1), t * 0.8, 1, 0.5);
                Creep(g, 0.95);
                break;
            }
            case "belly":     // from the side: the pouch under her, full of young
            {
                using (var br = new SolidBrush(Color.FromArgb(30, 5, 13))) g.FillRectangle(br, -300, -300, W + 600, H + 600);
                SoftEllipse(g, cx, H * 0.8, 1000, 520, Color.FromArgb(170, 60, 60), 0.55);
                LouseSide(g, cx - 60 - 90 * p, 880, Mix(2.2, 2.55, p), t, 1, 0.8, 0.12);
                Creep(g, 0.85);
                break;
            }
            case "spew":      // from outside: they pour out of your face
            {
                Backdrop(g, "dusk", t);
                SnapperAt(g, W * 0.46 + 8 * Math.Sin(t * 31), H * 0.52, 440, 20, 1900, 1, t * 0.5, sh.face, -0.2, -0.5, 0.8);
                Brood(g, W * 0.49, H * 0.54, t, u + 3, 0, 0.9, 1.5, 0.1);
                Brood(g, W * 0.3, H * 0.52, t + 2, u + 1.6, 0, 0.45, 2.4, 3.3);
                break;
            }
            case "cloud":     // small, in the middle of a storm of them
            {
                Backdrop(g, "night", t);
                double x = W * 0.5, y = H * 0.55 + 20 * Math.Sin(t * 1.4);
                Snapper(g, x, y, Mix(720, 620, p), 1, t * 0.6, 1, 0, sh.face, Math.Sin(u * 4), -0.4);
                var r = new Random(77);
                for (int i = 0; i < 190; i++)
                {
                    double an = r.NextDouble() * 6.283 + t * 0.12 * (i % 2 == 0 ? 1 : -1), d = 300 + 700 * r.NextDouble() + 90 * u;
                    Manca(g, x + Math.Cos(an) * d * 1.2, y + Math.Sin(an) * d * 0.65, 0.1 + 0.17 * r.NextDouble(), an * 180 / Math.PI + 20 * Math.Sin(t * 5 + i), t + i, 0.9);
                }
                break;
            }
            case "other":     // another snapper, who has no idea
            {
                Backdrop(g, sh.face == "alarm" ? "night" : "dusk", t);
                double len = sh.face == "alarm" ? 3800 : sh.face == "sleepy" ? 1900 : 900;
                if (sh.face == "happy") { Snapper(g, W * 0.55 - 90 * p, H * 0.5, len, -1, t, 1, 0, "happy", 0.3, 0); Manca(g, W * 0.1 + 220 * p, H * 0.34, 0.3, 10, t, 1); }
                else
                {
                    SnapperAt(g, W * 0.5, H * 0.5, 340, -54, len, -1, t * 0.25, sh.face, sh.face == "alarm" ? -0.9 : 0, 0.1);
                    if (sh.face == "sleepy") Manca(g, Mix(W * 0.98, W * 0.78, p), H * 0.62, 0.6, 180, t, 1);
                    else Glow(g, W * 0.8, H * 0.66, 60, Color.FromArgb(190, 230, 255), 0.5);
                }
                Creep(g, 0.6);
                break;
            }
        }
    }

    static bool TongueScene(Graphics g, Ctx c, string s)
    {
        if (!s.StartsWith("p7_")) return false;
        Menace = true;
        if (TongueShots(g, c, s)) return true;
        var list = ShotList(s, k => c.L(k), (n, f) => c.Cue(n, f), c.Dur);
        var starts = new double[list.Count]; for (int i = 0; i < list.Count; i++) starts[i] = list[i].at;
        double u, p; int idx = ShotAt(c.lt, c.Dur, starts, out u, out p);
        var sh = list[idx];
        var st = g.Save();
        // alternate pushing in and easing back so neighbouring shots never move the same way
        if (!(s == "p7_open" && idx == 0)) ShotCam(g, u, p, idx % 2 == 0 ? 0.05 : -0.07);
        TongueDraw(g, c, s, sh, u, p);
        g.Restore(st);
        return true;
    }
}
