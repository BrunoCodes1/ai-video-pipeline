using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

public static partial class Ab
{
    static double LogLerp(double a, double b, double k) { return Math.Exp(Mix(Math.Log(a), Math.Log(b), k)); }

    static void Scene(Graphics g, Ctx c, string s)
    {
        double t = c.t, lt = c.lt;
        if (Theme == "deep" && DeepScene(g, c, s)) return;
        if (Theme == "parasite" && ParasiteScene(g, c, s)) return;
        if (Theme == "venus" && VenusScene(g, c, s)) return;
        if (Theme == "abyss" && AbyssScene(g, c, s)) return;
        if (s.StartsWith("v_") && SpaceShort(g, c, s)) return;
        if (Theme == "neutron" && NeutronScene(g, c, s)) return;
        if (s.StartsWith("s3_") && ShortNeutron(g, c, s)) return;
        switch (s)
        {
            // ================= COLD OPEN =================
            case "dot": case "dot_earth":
            {
                double z = 46 * Math.Exp(-0.012 * t);
                var o = new WorldOpt { earA = Lin(t, 0.2, 1.4), nebA = 0.22, galA = 1, impression = 0, earSize = 1.7 };
                World(g, t, z, EarX + 0.4, EarY + 0.2, o);
                if (s == "dot")
                {
                    double a = Fade(lt, c.L(0) + 1.2, c.Dur + 0.5, 0.8, 0.3);
                    Txt(g, "THE FARTHEST SINGLE STAR EVER SEEN", 30, W / 2.0, 150, Color.FromArgb(220, 230, 250), a, 0, Head, FontStyle.Regular, 0, null, 3);
                }
                else LightTimeline(g, c);
                break;
            }
            case "dot_doubt":
            {
                double z = 46 * Math.Exp(-0.012 * t);
                double flick = lt > c.L(0) ? 0.6 : 0;
                var o = new WorldOpt { earA = 1, nebA = 0.12, galA = 0.6, impression = 0, flicker = flick, starA = 0.6, earSize = 1.7 };
                World(g, t, z, EarX + 0.4, EarY + 0.2, o);
                double rA = SmT(lt, c.L(0) + 0.5, c.L(0) + 1.2);
                var st = g.Save(); g.TranslateTransform(W / 2f, H / 2f); g.RotateTransform(F(t * 20));
                Ring(g, 0, 0, 150, Red, 4, rA * 0.9, DashStyle.Dash);
                g.Restore(st);
                double kq = c.Cue("glitch", c.L(0) + (c.E(0) - c.L(0)) * 0.55);
                double ga = Fade(lt, kq, c.Dur + 1, 0.1, 0.2);
                if (ga > 0)
                {
                    double jx = Math.Sin(t * 53) * 6 * (1 - Lin(lt, kq, kq + 0.5));
                    Txt(g, "NOT A STAR?", 130, W / 2.0 - 7 + jx, 870, Color.FromArgb(255, 40, 40), ga * 0.7);
                    Txt(g, "NOT A STAR?", 130, W / 2.0 + 7 + jx, 870, Color.FromArgb(40, 220, 255), ga * 0.7);
                    Txt(g, "NOT A STAR?", 130, W / 2.0 + jx, 870, Color.White, ga, 0, Head, FontStyle.Bold, 6, Color.Black);
                }
                break;
            }
            case "reveal":
            {
                double k = EInOut(Lin(lt, 0, 2.8));
                double z = Mix(LogLerp(46 * Math.Exp(-0.012 * c.gs), 1.05, k), 1, 0);
                double pz = 1 + 0.35 * SmT(lt, c.L(2) - 0.5, c.Dur);
                z *= pz;
                double cx = Mix(EarX, Mix(0, EarX * 0.5, SmT(lt, c.L(2) - 0.5, c.Dur)), k), cy = Mix(EarY, Mix(-120, EarY * 0.6, SmT(lt, c.L(2) - 0.5, c.Dur)), k);
                cx += Math.Sin(t * 0.2) * 12 * k;
                var o = new WorldOpt { earA = 1, nebA = 0.45, arcGlow = 0.3 * SmT(lt, c.L(1) + 2, c.L(1) + 3) };
                World(g, t, z, cx, cy, o);
                Flash(g, lt, 0.0, 0.5, 0.55);
                // title
                double ta = Fade(lt, c.L(0) - 0.1, c.E(0) + 1.6, 0.4, 0.6);
                double sc = Mix(1.08, 1.0, EOut(Lin(lt, c.L(0) - 0.1, c.L(0) + 1.5)));
                var st = g.Save(); g.TranslateTransform(W / 2f, 480f); g.ScaleTransform(F(sc), F(sc));
                Txt(g, "EARENDEL", 150, 0, 0, Color.White, ta, 0, Head, FontStyle.Bold, 0, null, 14, 0.45);
                Txt(g, "THE FARTHEST STAR EVER SEEN", 34, 0, 105, Gold, ta * 0.95, 0, Head, FontStyle.Regular, 0, null, 6);
                g.Restore(st);
                // labels on line 1
                var pE = WorldToScreen(EarX, EarY, z, cx, cy);
                var pC = WorldToScreen(12, 18, z, cx, cy);
                double la = Fade(lt, c.L(1) + 0.8, c.E(1) + 0.6, 0.5, 0.5);
                Callout(g, pC.X, pC.Y, pC.X + 220, pC.Y + 160, "GALAXY CLUSTER = THE LENS", la);
                double la2 = Fade(lt, c.L(1) + 3.0, c.E(1) + 0.6, 0.5, 0.5);
                var pA = WorldToScreen(ArcR * Math.Cos(240 * Math.PI / 180), ArcR * Math.Sin(240 * Math.PI / 180), z, cx, cy);
                Callout(g, pA.X, pA.Y, pA.X - 160, pA.Y - 120, "STRETCHED GALAXY", la2, Gold);
                double la3 = Fade(lt, c.L(1) + 5.2, c.E(1) + 0.6, 0.5, 0.5);
                Callout(g, pE.X, pE.Y, pE.X + 170, pE.Y - 140, "EARENDEL", la3, StarBlue);
                break;
            }
            case "sting": Sting(g, c); break;
            case "ch_card": ChapterCard(g, c); break;

            // ================= 1. THE IMPOSSIBLE PROBLEM =================
            case "andromeda":
            {
                double z1 = SmT(lt, c.L(1) - 0.2, c.E(1));
                double zoom = LogLerp(1, 2.6, z1);
                double fx = 330, fy = -70;   // focus point (galaxy coords, px at zoom 1)
                Space(g, t, lt * 6, 0, zoom, "violet", 0.25, 1);
                double cxo = fx * Sm(z1), cyo = fy * Sm(z1);
                double gw = 1500 * zoom, gh = 470 * zoom;
                var st = g.Save();
                g.TranslateTransform(F(W / 2.0 - cxo * zoom), F(H / 2.0 - cyo * zoom + 20));
                g.RotateTransform(-32);
                Sprite(g, GlowBmp(), 0, 0, gw * 1.2, gh * 1.4, 0, Color.FromArgb(255, 220, 190), 0.25);
                Sprite(g, SpiralBmp(), 0, 0, gw, gh, 0 + lt * 0.4, Color.FromArgb(255, 240, 225), 1.0);
                // resolved stars appear as we zoom
                var r = new Random(5);
                double sa = Lin(zoom, 1.4, 2.4);
                if (sa > 0)
                    for (int i = 0; i < 700; i++)
                    {
                        double ux = (r.NextDouble() - 0.5) * 520 + 280, uy = (r.NextDouble() - 0.5) * 260 + 40;
                        double rad = 0.5 + 1.4 * Math.Pow(r.NextDouble(), 4);
                        Color col = r.NextDouble() < 0.3 ? Color.FromArgb(200, 220, 255) : Color.FromArgb(255, 235, 210);
                        Disc(g, ux * zoom * 0.62, uy * zoom * 0.62 * 0.31 / 0.31, rad * Math.Sqrt(zoom), col, sa * (0.4 + 0.6 * r.NextDouble()));
                    }
                g.Restore(st);
                double a = Fade(lt, c.Cue("slam", c.L(0) + 2.5) - 0.1, c.E(0) + 1.0, 0.3, 0.6);
                Txt(g, "ANDROMEDA", 80, W / 2.0, 820, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 8, 0.6);
                Txt(g, "2.5 MILLION LIGHT-YEARS AWAY", 38, W / 2.0, 900, Gold, a, 0, Head, FontStyle.Regular, 0, null, 4);
                double b = Fade(lt, c.L(1) + 1.5, c.Dur + 1, 0.5, 0.3);
                Txt(g, "INDIVIDUAL STARS: BARELY VISIBLE", 36, W / 2.0, 900, Color.White, b, 0, Head, FontStyle.Regular, 4, Ink, 3);
                break;
            }
            case "ruler": Ruler(g, c); break;
            case "deepfield": case "question":
            {
                double zoom = s == "deepfield" ? LogLerp(1, 2.4, SmT(lt, 0, c.Dur + 2)) : 2.5 + lt * 0.02;
                DeepField(g, t, zoom, s == "question" ? 0.35 : 1);
                if (s == "deepfield")
                {
                    double ra = Fade(lt, c.L(2), c.Dur + 1, 0.4, 0.3);
                    Ring(g, W / 2.0, H / 2.0, 70 - 10 * Lin(lt, c.L(2), c.L(2) + 0.6), Cyan, 3, ra, DashStyle.Dash);
                    Txt(g, "ONE STAR IN HERE?", 34, W / 2.0, H / 2.0 + 120, Cyan, ra, 0, Head, FontStyle.Regular, 4, Ink, 3);
                }
                else
                {
                    double a1 = Fade(lt, c.L(0) - 0.1, c.Dur + 1, 0.3, 0.3);
                    Txt(g, "SO HOW DID WE SEE ONE?", 96, W / 2.0, 470, Color.White, a1 * (1 - 0.6 * Lin(lt, c.L(1), c.L(1) + 0.4)), 0, Head, FontStyle.Bold, 5, Ink, 3, 0.6);
                    double tb = c.Cue("boom", c.L(1) + 1.8); double a2 = Fade(lt, tb, c.Dur + 1, 0.25, 0.3);
                    double sc = Mix(1.3, 1, Back(Lin(lt, tb, tb + 0.3)));
                    var st = g.Save(); g.TranslateTransform(W / 2f, 620f); g.ScaleTransform(F(sc), F(sc));
                    Txt(g, "THE UNIVERSE CHEATED.", 84, 0, 0, Gold, a2, 0, Head, FontStyle.Bold, 5, Ink, 3, 1);
                    g.Restore(st);
                }
                break;
            }

            // ================= 2. EINSTEIN'S MAGNIFYING GLASS =================
            case "spacetime": SpaceTime(g, c); break;
            case "eclipse": Eclipse(g, c); break;
            case "lens_diagram": LensDiagram(g, c); break;
            case "wineglass": WineGlass(g, c); break;
            case "arc":
            {
                double k = SmT(lt, 0, c.Dur);
                double zoom = Mix(1.9, 2.5, k);
                double ang = Mix(232, 286, k) * Math.PI / 180;
                var o = new WorldOpt { arcGlow = SmT(lt, c.L(0) + 1.5, c.L(0) + 3), earA = 0.9 };
                World(g, t, zoom, ArcR * Math.Cos(ang) * 0.85, ArcR * Math.Sin(ang) * 0.85 + 60, o);
                break;
            }
            case "critical":
            {
                double zoom = Mix(2.6, 4.2, SmT(lt, 0, c.Dur));
                var o = new WorldOpt { crit = Lin(lt, c.L(0) + 1.0, c.L(0) + 3.5), earSize = 1 + 0.5 * SmT(lt, c.L(1), c.L(1) + 2), arcGlow = 0.3 };
                World(g, t, zoom, EarX + 60, EarY + 40, o);
                var pE = WorldToScreen(EarX, EarY, zoom, EarX + 60, EarY + 40);
                double la = Fade(lt, c.L(0) + 2.5, c.Dur + 1, 0.5, 0.3);
                Txt(g, "CRITICAL CURVE", 30, pE.X + 330, pE.Y + 250, Cyan, la, 0, Head, FontStyle.Regular, 4, Ink, 3);
                Txt(g, "(INVISIBLE: ILLUSTRATED)", 20, pE.X + 330, pE.Y + 285, Cyan, la * 0.7, 0, Body, FontStyle.Regular, 3, Ink);
                MagMeter(g, 1650, 200, 560, Lin(lt, c.L(1) + 0.5, c.E(1) - 0.5) * 3.55, Fade(lt, c.L(1), c.Dur + 1, 0.5, 0.3), false);
                double ra = Fade(lt, c.L(2) + 0.2, c.Dur + 1, 0.4, 0.3);
                Txt(g, "2022 ESTIMATES: ~1,000x TO 40,000x", 60, W / 2.0, 905, Color.White, ra, 0, Head, FontStyle.Bold, 5, Ink, 3, 0.6);
                break;
            }
            case "steady": Steady(g, c); break;

            // ================= 3. THE MONSTER IN THE DARK =================
            case "headline": Headline(g, c); break;
            case "timeline": UniverseTimeline(g, c); break;
            case "redshift": Redshift(g, c); break;
            case "mass": Mass(g, c); break;
            case "webb": Webb(g, c); break;
            case "temp": Temp(g, c); break;
            case "companion": Companion(g, c); break;
            case "ghost": Ghost(g, c); break;
            case "name": NameCard(g, c); break;

            // ================= 4. WHERE IS IT NOW? =================
            case "expand": Expand(g, c, false); break;
            case "never": Expand(g, c, true); break;

            // ================= 5. THE TWIST =================
            case "twist":
            {
                var o = new WorldOpt { earA = 1, nebA = 0.2, galA = 0.7, flicker = 0.4, impression = 0 };
                World(g, t, 9 + lt * 0.3, EarX, EarY, o);
                Flash(g, lt, 0, 0.25, 0.7);
                double a = Fade(lt, 0.05, c.Dur + 1, 0.05, 0.3);
                double j = Math.Sin(t * 71) * 10 * (1 - Lin(lt, 0, 0.8));
                Txt(g, "2025", 300, W / 2.0 - 10 + j, 560, Color.FromArgb(255, 40, 40), a * 0.6);
                Txt(g, "2025", 300, W / 2.0 + 10 - j, 560, Color.FromArgb(40, 220, 255), a * 0.6);
                Txt(g, "2025", 300, W / 2.0, 560, Color.White, a, 0, Head, FontStyle.Bold, 8, Ink);
                Txt(g, "THE STORY GETS COMPLICATED", 40, W / 2.0, 760, Gold, Fade(lt, c.L(0) + 2.0, c.Dur + 1, 0.4, 0.3), 0, Head, FontStyle.Regular, 4, Ink, 4);
                Scanlines(g, 0.25 * (1 - Lin(lt, 0, 1.2)));
                break;
            }
            case "spectrum": Spectrum(g, c); break;
            case "dial": Dial(g, c); break;
            case "logic": Logic(g, c); break;
            case "globular": Globular(g, c); break;
            case "tug": Tug(g, c); break;
            case "flicker": Flicker(g, c); break;

            // ================= 6. WHY IT MATTERS =================
            case "pullout":
            {
                double k = EInOut(Lin(lt, 0, c.Dur));
                double zoom = LogLerp(7, 1.0, k);
                var o = new WorldOpt { earA = 1, arcGlow = 0.2 };
                World(g, t, zoom, Mix(EarX, 0, k), Mix(EarY, -100, k), o);
                double a1 = Fade(lt, c.L(0) + 1.4, c.Dur + 1, 0.3, 0.4), a2 = Fade(lt, c.L(0) + 3.6, c.Dur + 1, 0.3, 0.4);
                Txt(g, "ONE GIANT STAR?", 58, 640, 820, StarBlue, a1, 0, Head, FontStyle.Bold, 5, Ink, 2);
                Txt(g, "OR A NEWBORN CLUSTER?", 58, 1300, 920, Gold, a2, 0, Head, FontStyle.Bold, 5, Ink, 2);
                break;
            }
            case "firststars": FirstStars(g, c); break;
            case "either": Either(g, c); break;
            case "vote":
            {
                var o = new WorldOpt { earA = 1, nebA = 0.35, arcGlow = 0.4, impression = 0 };
                World(g, t, 3.2 + lt * 0.05, EarX, EarY + 40, o);
                double a = Fade(lt, 0.2, c.Dur + 1, 0.4, 0.3);
                Panel(g, W / 2.0 - 600, 690, 1200, 250, a, GoldD);
                StarIcon(g, W / 2.0 - 520, 780, 34, StarBlue, a);
                Txt(g, "STAR", 92, W / 2.0 - 110, 780, StarBlue, a, 1, Head, FontStyle.Bold, 0, null, 4);
                Txt(g, "or", 50, W / 2.0, 780, Color.White, a, 0, Serif, FontStyle.Italic);
                Txt(g, "CLUSTER", 92, W / 2.0 + 110, 780, Gold, a, -1, Head, FontStyle.Bold, 0, null, 4);
                for (int i = 0; i < 6; i++) Disc(g, W / 2.0 + 535 + 16 * Math.Cos(i * 1.05), 780 + 16 * Math.Sin(i * 1.05), 6, Gold, a);
                double b = Fade(lt, c.L(0) + 2.5, c.Dur + 1, 0.3, 0.3) * (0.75 + 0.25 * Math.Sin(t * 5));
                Txt(g, "VOTE IN THE COMMENTS", 40, W / 2.0, 885, Color.White, b, 0, Head, FontStyle.Regular, 0, null, 6);
                break;
            }
            case "outro": Outro(g, c); break;
            case "endscreen": EndScreen(g, c); break;
            default:
                Space(g, t, 0, 0, 1);
                Txt(g, "[" + s + "]", 60, W / 2.0, H / 2.0, Red);
                break;
        }
    }

    // ---------- shared bits ----------
    static void Flash(Graphics g, double lt, double t0, double dur, double max)
    {
        double a = max * (1 - Lin(lt, t0, t0 + dur)) * (lt >= t0 ? 1 : 0);
        if (a > 0) using (var br = new SolidBrush(Color.FromArgb(B(255 * a), 255, 255, 255))) g.FillRectangle(br, 0, 0, W, H);
    }
    static void Scanlines(Graphics g, double a)
    {
        if (a <= 0) return;
        using (var p = new Pen(Color.FromArgb(B(255 * a), 0, 0, 0), 2f)) for (int y = 0; y < H; y += 6) g.DrawLine(p, 0, y, W, y);
    }
    static void StarIcon(Graphics g, double x, double y, double r, Color c, double a)
    {
        var pts = new PointF[10];
        for (int i = 0; i < 10; i++) { double rr = i % 2 == 0 ? r : r * 0.42, an = -Math.PI / 2 + i * Math.PI / 5; pts[i] = new PointF(F(x + rr * Math.Cos(an)), F(y + rr * Math.Sin(an))); }
        using (var br = new SolidBrush(A(c, a))) g.FillPolygon(br, pts);
    }
    static void Sun(Graphics g, double x, double y, double r, double a, double t)
    {
        Glow(g, x, y, r * 3, Color.FromArgb(255, 190, 90), a * 0.5);
        if (Real && TexSphere(g, "2k_sun", null, null, x, y, r, t * 0.05, 0, 0, 0, 1, a, Color.White, true)) { Glow(g, x, y, r * 1.3, Color.FromArgb(255, 220, 150), a * 0.45); return; }
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(F(x - r), F(y - r), F(2 * r), F(2 * r));
            using (var br = new PathGradientBrush(p) { CenterColor = A(Color.FromArgb(255, 250, 220), a), SurroundColors = new[] { A(Color.FromArgb(255, 170, 50), a) } }) g.FillPath(br, p);
        }
    }
    static void Earth(Graphics g, double x, double y, double r, double a)
    {
        Glow(g, x, y, r * 1.8, Color.FromArgb(120, 180, 255), a * 0.4);
        if (Real && TexSphere(g, "2k_earth_daymap", "2k_earth_nightmap", "2k_earth_clouds", x, y, r, curT * 0.06 + 2.0, 20, -0.55, 0.3, 0.75, a, Color.FromArgb(110, 170, 255))) return;
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(F(x - r), F(y - r), F(2 * r), F(2 * r));
            using (var br = new PathGradientBrush(p) { CenterPoint = new PointF(F(x - r * 0.35), F(y - r * 0.35)), CenterColor = A(Color.FromArgb(120, 190, 255), a), SurroundColors = new[] { A(Color.FromArgb(20, 60, 140), a) } }) g.FillPath(br, p);
            var st = g.Save(); g.SetClip(p, CombineMode.Intersect);
            using (var br = new SolidBrush(A(Color.FromArgb(70, 160, 90), a * 0.9)))
            {
                g.FillEllipse(br, F(x - r * 0.6), F(y - r * 0.5), F(r * 0.7), F(r * 0.55));
                g.FillEllipse(br, F(x + r * 0.1), F(y + r * 0.05), F(r * 0.6), F(r * 0.7));
            }
            g.Restore(st);
        }
    }

    // Light-travel timeline at the bottom of the cold open.
    static void LightTimeline(Graphics g, Ctx c)
    {
        double lt = c.lt, a = Fade(lt, c.L(0) - 0.1, c.Dur + 1, 0.5, 0.3);
        if (a <= 0) return;
        double x0 = 260, x1 = 1660, y = 760;
        Func<double, double> X = ago => x0 + (x1 - x0) * (1 - ago / 12.9);
        Line(g, x0, y, x1, y, Color.FromArgb(120, 140, 180), 3, a);
        double p = EInOut(Lin(lt, c.L(0) + 0.3, c.E(0) + 0.5));
        Line(g, x0, y, Mix(x0, x1, p), y, StarBlue, 5, a);
        Glow(g, Mix(x0, x1, p), y, 26, StarBlue, a);
        Disc(g, x0, y, 8, StarBlue, a);
        Txt(g, "LIGHT LEAVES EARENDEL", 24, x0, y - 40, StarBlue, a, 0, Head, FontStyle.Regular, 3, Ink, 2);
        Txt(g, "12.9 BILLION YEARS AGO", 20, x0, y + 34, Soft, a, 0, Head, FontStyle.Regular, 3, Ink, 1);
        Disc(g, x1, y, 8, Color.White, a);
        Txt(g, "TODAY", 24, x1, y - 40, Color.White, a, 0, Head, FontStyle.Regular, 3, Ink, 2);
        double b = Fade(lt, c.L(1) - 0.2, c.Dur + 1, 0.5, 0.3);
        double xs = X(4.6), xe = X(4.54);
        Sun(g, xs - 14, y, 14, b, lt);
        Txt(g, "OUR SUN FORMS", 22, xs - 14, y - 44, Gold, b, 0, Head, FontStyle.Regular, 3, Ink, 2);
        Txt(g, "4.6 BN YEARS AGO", 18, xs - 14, y + 34, Soft, b, 0, Head, FontStyle.Regular, 3, Ink);
        double e = Fade(lt, c.L(1) + 1.2, c.Dur + 1, 0.5, 0.3);
        Earth(g, xe + 40, y, 12, e);
        Txt(g, "EARTH", 22, xe + 40, y + 44, Color.FromArgb(140, 200, 255), e, 0, Head, FontStyle.Regular, 3, Ink, 2);
        double h = Fade(lt, c.L(1) + 0.4, c.Dur + 1, 0.6, 0.3);
        if (h > 0)
            using (var br = new SolidBrush(Color.FromArgb(B(40 * h), 140, 180, 255))) g.FillRectangle(br, F(x0), F(y - 10), F(xs - 40 - x0), 20f);
    }

    static void Sting(Graphics g, Ctx c)
    {
        double lt = c.lt;
        Space(g, c.t, 0, lt * 30, 1, "teal", 0.3, 1);
        double hy = 560 + 60 * (1 - EOut(Lin(lt, 0, 1.0)));
        using (var br = new LinearGradientBrush(new RectangleF(0, F(hy), W, F(H - hy + 2)), Color.FromArgb(10, 50, 90), Color.FromArgb(2, 8, 20), 90f)) g.FillRectangle(br, 0, F(hy), W, F(H - hy + 2));
        Line(g, 0, hy, W, hy, Color.FromArgb(120, 200, 255), 2, 0.8);
        var r = new Random(4);
        for (int i = 0; i < 50; i++) { double x = r.NextDouble() * W, y = hy + 20 + r.NextDouble() * (H - hy), ph = r.NextDouble() * 6; Disc(g, x, y - (lt * 25 * (0.5 + r.NextDouble())) % 200, 1.5 + r.NextDouble() * 2, Color.FromArgb(160, 210, 255), 0.3 + 0.2 * Math.Sin(c.t * 2 + ph)); }
        double a = Fade(lt, 0.15, c.Dur, 0.5, 0.5);
        Txt(g, "ABOVE", 120, W / 2.0, hy - 90, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 16, 1.2 * (0.6 + 0.4 * Math.Sin(lt * 3)));
        Txt(g, "&", 50, W / 2.0, hy, Gold, a, 0, Serif, FontStyle.Italic);
        Txt(g, "BELOW", 120, W / 2.0, hy + 90, Color.FromArgb(120, 190, 255), a * 0.6, 0, Head, FontStyle.Bold, 0, null, 16);
        Txt(g, "EARTH", 32, W / 2.0, hy + 175, Soft, a, 0, Head, FontStyle.Regular, 0, null, 20);
        Arrow(g, W / 2.0 - 330, hy - 40, W / 2.0 - 330, hy - 140 - 10 * Math.Sin(lt * 4), Gold, 5, a);
    }

    static void ChapterCard(Graphics g, Ctx c)
    {
        double lt = c.lt;
        string[] nebs = { "teal", "teal", "violet", "warm", "teal", "red", "warm" };
        int ch = chap[c.cur];
        if (Theme == "deep") DeepBg(g, c.t, 0.95, 0.2, 1);
        else Space(g, c.t, lt * 20, 0, 1.2, nebs[Math.Min(6, ch)], 0.5, 0.8);
        double a = Fade(lt, 0.05, c.Dur + 0.3, 0.25, 0.4);
        double k = EOut(Lin(lt, 0.05, 0.9));
        Txt(g, string.Format("{0:D2}", ch), 360, W / 2.0, 470, Color.FromArgb(255, 255, 255), a * 0.08, 0, Head, FontStyle.Bold);
        Txt(g, string.Format("CHAPTER {0}", ch), 34, W / 2.0, 420, GoldD, a, 0, Head, FontStyle.Regular, 0, null, 10);
        Line(g, W / 2.0 - 260 * k, 460, W / 2.0 + 260 * k, 460, GoldD, 2, a);
        double sc = Mix(1.06, 1, k);
        var st = g.Save(); g.TranslateTransform(W / 2f, 540f); g.ScaleTransform(F(sc), F(sc));
        Txt(g, caps[c.cur], 96, 0, 0, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 4, 0.8);
        g.Restore(st);
    }

    static void Ruler(Graphics g, Ctx c)
    {
        double lt = c.lt;
        Space(g, c.t, lt * 4, 0, 1, "teal", 0.18, 0.5);
        double k = EInOut(Lin(lt, c.L(1) - 0.2, c.L(1) + 2.6));
        double s = LogLerp(520, 0.27, k);     // px per metre
        double x0 = 230, y = 560;
        Line(g, x0, y, W + 50, y, Color.FromArgb(110, 130, 170), 3, 1);
        // us
        Sprite(g, SpiralBmp(), x0, y - 70, 110, 110, c.t * 3, Color.FromArgb(255, 230, 210), 0.9);
        Txt(g, "US", 28, x0, y + 50, Color.White, 1, 0, Head, FontStyle.Regular, 0, null, 3);
        // Andromeda at 1 m
        double xa = x0 + s * 1.0;
        double aa = 1 - Lin(k, 0.6, 0.85);
        Sprite(g, SpiralBmp(), xa, y - 70, 110, 45, -20, Color.FromArgb(255, 240, 225), Math.Max(0.35, aa));
        Txt(g, "ANDROMEDA", 26, xa, y + 50, Color.White, aa, 0, Head, FontStyle.Regular, 0, null, 3);
        double ma = Fade(lt, 0.2, c.L(1) + 0.6, 0.5, 0.5);
        Line(g, x0, y + 110, xa, y + 110, Gold, 4, ma);
        Line(g, x0, y + 95, x0, y + 125, Gold, 4, ma); Line(g, xa, y + 95, xa, y + 125, Gold, 4, ma);
        Txt(g, "1 METRE", 54, (x0 + xa) / 2, y + 170, Gold, ma, 0, Head, FontStyle.Bold, 0, null, 4);
        // km ticks
        double ka = Lin(k, 0.5, 0.9);
        for (int km = 1; km <= 5; km++)
        {
            double xk = x0 + s * km * 1000;
            if (xk > W + 40) continue;
            Line(g, xk, y - 14, xk, y + 14, Color.FromArgb(160, 180, 220), 3, ka);
            Txt(g, km + " km", 26, xk, y + 48, Soft, ka, 0, Head, FontStyle.Regular);
        }
        // Earendel at 5.16 km
        double xe = x0 + s * 5160;
        if (xe < W + 60)
        {
            StarPoint(g, xe, y - 70, 5, StarBlue, Lin(k, 0.6, 1));
            Txt(g, "EARENDEL", 30, xe, y - 150, StarBlue, Lin(k, 0.7, 1), 0, Head, FontStyle.Bold, 0, null, 3);
        }
        double t5 = c.Cue("whoosh", c.L(1) + 2.0); double ea = Fade(lt, t5, c.Dur + 1, 0.3, 0.3);
        double sc = Mix(1.3, 1, Back(Lin(lt, t5, t5 + 0.3)));
        var st = g.Save(); g.TranslateTransform(W / 2f, 280f); g.ScaleTransform(F(sc), F(sc));
        Txt(g, "MORE THAN 5 KILOMETRES", 84, 0, 0, Color.White, ea, 0, Head, FontStyle.Bold, 5, Ink, 3, 0.7);
        g.Restore(st);
    }

    static List<double[]> dfGals;
    static void DeepField(Graphics g, double t, double zoom, double a)
    {
        using (var br = new SolidBrush(Color.FromArgb(3, 4, 10))) g.FillRectangle(br, 0, 0, W, H);
        if (dfGals == null)
        {
            var r = new Random(19); var l = new List<double[]>();
            for (int i = 0; i < 1300; i++)
            {
                double sz = 3 + 46 * Math.Pow(r.NextDouble(), 3.0);
                l.Add(new[] { (r.NextDouble() - 0.5) * 2100, (r.NextDouble() - 0.5) * 1250, sz, 0.35 + 0.65 * r.NextDouble(), r.NextDouble() * 180, r.Next(3), r.NextDouble() });
            }
            dfGals = l;
        }
        foreach (var q in dfGals)
        {
            double sx = W / 2.0 + q[0] * zoom, sy = H / 2.0 + q[1] * zoom, s = q[2] * zoom;
            Color col = q[6] < 0.33 ? Color.FromArgb(255, 200, 150) : q[6] < 0.66 ? Color.FromArgb(255, 240, 220) : Color.FromArgb(200, 215, 255);
            if (q[5] == 2 && s > 14) Sprite(g, SpiralBmp(), sx, sy, s * 1.6, s * 1.6 * q[3], q[4], col, a * 0.9);
            else Sprite(g, EllBmp(), sx, sy, Math.Max(2.5, s), Math.Max(2.5, s * q[3]), q[4], col, a * 0.9);
        }
        Sprite(g, EllBmp(), W / 2.0, H / 2.0, 9 * zoom, 6 * zoom, 30, Color.FromArgb(255, 150, 110), a);
    }

    static void SpaceTime(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(4, 6, 18), Color.FromArgb(14, 10, 34), 90f)) g.FillRectangle(br, 0, 0, W, H);
        double depth = 3.2 * SmT(lt, 0.8, 3.5);
        Func<double, double, PointF> P = (u, v) =>
        {
            double r2 = (u * u + (v - 8) * (v - 8));
            double z = -depth * Math.Exp(-r2 / 7.0);
            double d = v + 6;
            return new PointF(F(W / 2.0 + u * 1100 / d), F(330 + (3.5 - z) * 1100 / d));
        };
        using (var p = new Pen(Color.FromArgb(120, 90, 160, 255), 1.6f))
        {
            for (int i = -14; i <= 14; i++) { var pts = new List<PointF>(); for (double v = 0; v <= 22; v += 0.25) pts.Add(P(i, v)); g.DrawLines(p, pts.ToArray()); }
            for (double v = 0; v <= 22; v += 1) { var pts = new List<PointF>(); for (double u = -14; u <= 14; u += 0.25) pts.Add(P(u, v)); g.DrawLines(p, pts.ToArray()); }
        }
        var m = P(0, 8);
        Sun(g, m.X, m.Y - 50, 62, 1, t);
        // light ray bending around the mass
        double ra = Fade(lt, c.L(1) - 0.2, c.Dur + 1, 0.4, 0.3);
        if (ra > 0)
        {
            var pts = new List<PointF>();
            for (double u = -1; u <= 1.0001; u += 0.02)
            {
                double x = W / 2.0 + u * 900, bend = 120 * Math.Exp(-u * u * 5);
                pts.Add(new PointF(F(x), F(m.Y - 230 + bend * 0.9 + u * 40)));
            }
            int n = (int)(pts.Count * EOut(Lin(lt, c.L(1) + 0.3, c.L(1) + 2.5)));
            if (n > 1)
            {
                var sub = pts.GetRange(0, n).ToArray();
                using (var p = new Pen(A(Gold, ra * 0.35), 14f)) g.DrawLines(p, sub);
                using (var p = new Pen(A(Color.White, ra), 3.5f)) g.DrawLines(p, sub);
                Glow(g, sub[n - 1].X, sub[n - 1].Y, 30, Gold, ra);
            }
            Txt(g, "MASS BENDS SPACE...", 40, 380, 230, Color.White, Fade(lt, c.L(1) - 0.2, c.Dur + 1, 0.3, 0.3), 0, Head, FontStyle.Bold, 4, Ink, 3);
            Txt(g, "...SO IT BENDS LIGHT", 40, 1540, 230, Gold, Fade(lt, c.L(1) + 1.6, c.Dur + 1, 0.3, 0.3), 0, Head, FontStyle.Bold, 4, Ink, 3);
        }
        Txt(g, "GENERAL RELATIVITY", 30, W / 2.0, 120, Soft, Fade(lt, 0.4, c.Dur + 1, 0.5, 0.3), 0, Head, FontStyle.Regular, 0, null, 8);
    }

    static void Eclipse(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, 0, 0, 1, "teal", 0.1, 0.5);
        double cx = W / 2.0, cy = 500, R = 150;
        Glow(g, cx, cy, R * 3.4, Color.FromArgb(220, 230, 255), 0.45);
        for (int i = 0; i < 9; i++) Sprite(g, SpikeBmp(), cx, cy, R * 5.2, R * 0.5, i * 20 + 7, Color.FromArgb(230, 235, 255), 0.25);
        Glow(g, cx, cy, R * 1.6, Color.White, 0.75);
        Disc(g, cx, cy, R, Color.FromArgb(2, 2, 6), 1);
        double sh = 26 * SmT(lt, c.L(2) + 0.6, c.L(2) + 2.8);
        double la = Fade(lt, c.L(2), c.Dur + 1, 0.5, 0.3);
        double ea = Fade(lt, c.L(1) + 0.2, c.L(2) + 0.3, 0.4, 0.4);
        Txt(g, "EXPEDITION LED BY ARTHUR EDDINGTON", 34, W / 2.0, 900, Color.White, ea, 0, Head, FontStyle.Regular, 4, Ink, 3);
        double[] angs = { 20, 75, 140, 200, 255, 320 };
        foreach (var an in angs)
        {
            double rr = R * 1.75 + (an % 3) * 20, ar = an * Math.PI / 180;
            double tx = cx + rr * Math.Cos(ar), ty = cy + rr * Math.Sin(ar);
            double ax = cx + (rr + sh) * Math.Cos(ar), ay = cy + (rr + sh) * Math.Sin(ar);
            Ring(g, tx, ty, 9, Color.FromArgb(200, 210, 240), 2, la * 0.8, DashStyle.Dot);
            StarPoint(g, ax, ay, 3.2, StarBlue, 1, false);
            if (sh > 4) Arrow(g, tx, ty, ax - (ax - tx) * 0.25, ay - (ay - ty) * 0.25, Gold, 2.5, la);
        }
        Txt(g, "TRUE POSITION", 24, 1460, 420, Color.FromArgb(200, 210, 240), la, -1, Head, FontStyle.Regular, 0, null, 2);
        Ring(g, 1430, 420, 9, Color.FromArgb(200, 210, 240), 2, la, DashStyle.Dot);
        StarPoint(g, 1430, 465, 3.2, StarBlue, la, false);
        Txt(g, "WHERE IT APPEARED", 24, 1460, 465, Color.White, la, -1, Head, FontStyle.Regular, 0, null, 2);
        Txt(g, "(SHIFT EXAGGERATED)", 18, 1460, 498, Soft, la, -1, Head, FontStyle.Regular, 0, null, 2);
        Txt(g, "TOTAL SOLAR ECLIPSE", 30, W / 2.0, 110, Soft, Fade(lt, 0.3, c.Dur + 1, 0.5, 0.3), 0, Head, FontStyle.Regular, 0, null, 8);
    }

    static void LensDiagram(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 5, 0, 1, "teal", 0.2, 0.6);
        double ex = 230, ey = 540, cx = 960, sx = 1700;
        Earth(g, ex, ey, 34, 1);
        Txt(g, "US", 28, ex, ey + 70, Color.White, 1, 0, Head, FontStyle.Regular, 0, null, 3);
        BuildWorld();
        for (int i = 0; i < 40; i++)
        {
            var q = gals[i];
            Sprite(g, EllBmp(), cx + q.x * 0.28, ey + q.y * 0.28, q.s * 0.7, q.s * 0.7 * q.q, q.rot, q.c, 0.95);
        }
        Glow(g, cx, ey, 190, Color.FromArgb(255, 220, 170), 0.18);
        StarPoint(g, sx, ey, 4, StarBlue, 1);
        Txt(g, "EARENDEL", 28, sx, ey + 70, StarBlue, 1, 0, Head, FontStyle.Regular, 0, null, 3);
        Txt(g, "GALAXY CLUSTER", 28, cx, ey + 200, Gold, Fade(lt, 0.8, c.Dur + 1, 0.4, 0.3), 0, Head, FontStyle.Regular, 0, null, 3);
        // light paths: star -> around cluster -> Earth
        double ra = Fade(lt, c.L(1) - 0.3, c.Dur + 1, 0.4, 0.3);
        double straight = Fade(lt, 1.0, c.L(1) + 0.5, 0.4, 0.6);
        Line(g, sx, ey, ex, ey, Color.FromArgb(200, 120, 120), 2, straight * 0.6, DashStyle.Dash);
        for (int sgn = -1; sgn <= 1; sgn += 2)
        {
            var pts = new List<PointF>();
            for (double u = 0; u <= 1.0001; u += 0.01)
            {
                double x = Mix(sx, ex, u), y = ey + sgn * 230 * Math.Sin(Math.PI * u) * (0.75 + 0.25 * Math.Sin(Math.PI * u));
                pts.Add(new PointF(F(x), F(y)));
            }
            using (var p = new Pen(A(StarBlue, ra * 0.25), 10f)) g.DrawLines(p, pts.ToArray());
            using (var p = new Pen(A(StarBlue, ra * 0.9), 2.5f)) g.DrawLines(p, pts.ToArray());
            for (int k = 0; k < 3; k++)
            {
                double u = ((t * 0.35 + k / 3.0) % 1.0);
                int idx = (int)(u * (pts.Count - 1));
                Glow(g, pts[idx].X, pts[idx].Y, 16, StarBlue, ra);
            }
            // apparent image: extend tangent back from Earth
            double ia = Fade(lt, c.L(1) + 2.5, c.Dur + 1, 0.5, 0.3);
            Line(g, ex, ey, 1250, ey + sgn * 420, Color.White, 2, ia * 0.6, DashStyle.Dot);
            StarPoint(g, 1250, ey + sgn * 420, 3.5, StarBlue, ia * 0.8, false);
            if (sgn < 0) Txt(g, "WHAT WE SEE: BRIGHTER, STRETCHED", 26, 1250, ey - 470, Color.White, ia, 0, Head, FontStyle.Regular, 4, Ink, 2);
        }
    }

    static void WineGlass(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(232, 226, 212), Color.FromArgb(205, 198, 182), 90f)) g.FillRectangle(br, 0, 0, W, H);
        using (var p = new Pen(Color.FromArgb(40, 90, 110, 160), 1.5f)) for (int y = 120; y < H; y += 46) g.DrawLine(p, 0, y, W, y);
        double sX = W / 2.0 + 40, sY = H / 2.0, sR = 16, tE = 105, Rg = 240;
        double k = EInOut(Lin(lt, 0.6, c.E(0) + 0.3));
        double gx = Mix(-300, sX - 6, k) + Math.Sin(t * 0.7) * 6 * k, gy = sY + 10 + Math.Cos(t * 0.5) * 5 * k;
        var r = new Random(3);
        using (var br = new SolidBrush(Color.FromArgb(30, 30, 50)))
            for (int i = 0; i < 900; i++)
            {
                double a = r.NextDouble() * 6.283, rr = sR * Math.Sqrt(r.NextDouble());
                double px = sX + rr * Math.Cos(a), py = sY + rr * Math.Sin(a);
                double bx = px - gx, by = py - gy, b = Math.Sqrt(bx * bx + by * by);
                if (b > Rg * 0.98) { g.FillEllipse(br, F(px - 1.6), F(py - 1.6), 3.2f, 3.2f); continue; }
                double ux = bx / Math.Max(b, 1e-6), uy = by / Math.Max(b, 1e-6);
                double rt = Math.Sqrt(b * b + 4 * tE * tE);
                double tp = (b + rt) / 2, tm = (b - rt) / 2;
                double u = b / tE, mu = (u * u + 2) / (2 * u * Math.Sqrt(u * u + 4));
                foreach (var th in new[] { tp, tm })
                {
                    double ix = gx + ux * th, iy = gy + uy * th;
                    double m = th == tp ? mu + 0.5 : mu - 0.5;
                    int al = B(255 * Math.Min(1, m * 0.9));
                    if (Math.Sqrt((ix - gx) * (ix - gx) + (iy - gy) * (iy - gy)) > Rg) continue;
                    using (var b2 = new SolidBrush(Color.FromArgb(al, 30, 30, 50))) g.FillEllipse(b2, F(ix - 1.8), F(iy - 1.8), 3.6f, 3.6f);
                }
            }
        // glass base
        using (var p = new GraphicsPath())
        {
            p.AddEllipse(F(gx - Rg), F(gy - Rg), F(2 * Rg), F(2 * Rg));
            using (var br = new PathGradientBrush(p) { CenterColor = Color.FromArgb(18, 200, 230, 255), SurroundColors = new[] { Color.FromArgb(70, 150, 190, 230) } }) g.FillPath(br, p);
        }
        Ring(g, gx, gy, Rg, Color.White, 6, 0.55);
        Ring(g, gx, gy, Rg - 14, Color.FromArgb(140, 180, 220), 3, 0.5);
        using (var p = new Pen(Color.FromArgb(150, 255, 255, 255), 10f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(p, F(gx - Rg + 30), F(gy - Rg + 30), F(2 * Rg - 60), F(2 * Rg - 60), 200, 50);
        Ring(g, gx, gy, 28, Color.White, 3, 0.4);
        double ta = Fade(lt, c.E(0) - 1.2, c.Dur + 1, 0.4, 0.3);
        Txt(g, "A DOT, SMEARED INTO AN ARC", 46, W / 2.0, 140, Color.FromArgb(30, 30, 50), ta, 0, Head, FontStyle.Bold, 0, null, 3);
        Txt(g, "WINE-GLASS BASE = GRAVITATIONAL LENS", 28, W / 2.0, 960, Color.FromArgb(60, 60, 80), Fade(lt, 1.2, c.Dur + 1, 0.4, 0.3), 0, Head, FontStyle.Regular, 0, null, 3);
    }

    static void MagMeter(Graphics g, double x, double y, double h, double level, double a, bool small)
    {
        if (a <= 0) return;
        Panel(g, x - 70, y - 40, 200, h + 110, a);
        double y0 = y + h;
        using (var br = new SolidBrush(A(Color.FromArgb(40, 50, 80), a))) g.FillRectangle(br, F(x), F(y), 28, F(h));
        double lv = C01(level / 4.0);
        using (var br = new LinearGradientBrush(new RectangleF(F(x), F(y), 28, F(h)), A(Gold, a), A(Cyan, a), 90f)) g.FillRectangle(br, F(x), F(y0 - h * lv), 28, F(h * lv));
        string[] lab = { "x1", "x10", "x100", "x1,000", "x10,000" };
        for (int i = 0; i <= 4; i++)
        {
            double yy = y0 - h * i / 4.0;
            Line(g, x - 8, yy, x + 36, yy, Color.White, 2, a * 0.8);
            Txt(g, lab[i], 22, x + 48, yy, Color.White, a, -1, Head, FontStyle.Regular);
        }
        Txt(g, "MAGNIFICATION", 20, x + 30, y + h + 40, Soft, a, 0, Head, FontStyle.Regular, 0, null, 2);
    }

    static void Steady(Graphics g, Ctx c)
    {
        double lt = c.lt;
        Space(g, c.t, lt * 3, 0, 1, "teal", 0.2, 0.5);
        double px = 260, py = 200, pw = 1400, ph = 520;
        double a = Fade(lt, 0.1, c.Dur + 1, 0.4, 0.3);
        Panel(g, px, py, pw, ph, a);
        Line(g, px + 90, py + ph - 70, px + pw - 50, py + ph - 70, Color.White, 2, a);
        Line(g, px + 90, py + 40, px + 90, py + ph - 70, Color.White, 2, a);
        Txt(g, "BRIGHTNESS", 22, px + 50, py + ph / 2.0, Soft, a, 0, Head, FontStyle.Regular, 0, null, 2);
        Txt(g, "OBSERVATIONS OVER 3.5 YEARS", 22, px + pw / 2.0, py + ph - 35, Soft, a, 0, Head, FontStyle.Regular, 0, null, 2);
        // a flash would look like this
        double fa = Fade(lt, c.L(0) + 1.5, c.Dur + 1, 0.4, 0.3) * 0.7;
        var fl = new List<PointF>();
        for (double u = 0; u <= 1.0001; u += 0.01) fl.Add(new PointF(F(px + 90 + u * (pw - 140)), F(py + ph - 110 - 300 * Math.Exp(-Math.Pow((u - 0.45) / 0.03, 2)))));
        using (var p = new Pen(A(Red, fa), 3f) { DashStyle = DashStyle.Dash }) g.DrawLines(p, fl.ToArray());
        Txt(g, "A LUCKY FLASH WOULD LOOK LIKE THIS", 22, px + pw * 0.45 + 260, py + 120, Red, fa, 0, Head, FontStyle.Regular, 0, null, 2);
        int n = 9; double prog = Lin(lt, c.L(0) + 0.4, c.E(0));
        double yb = py + ph - 330;
        var pts = new List<PointF>();
        for (int i = 0; i < n; i++)
        {
            if (i > prog * n) break;
            double x = px + 150 + i * (pw - 260) / (n - 1.0), y = yb + 14 * Math.Sin(i * 2.1);
            pts.Add(new PointF(F(x), F(y)));
            Line(g, x, y - 22, x, y + 22, StarBlue, 2, a * 0.7);
            Glow(g, x, y, 16, StarBlue, a);
            Disc(g, x, y, 6, Color.White, a);
        }
        if (pts.Count > 1) using (var p = new Pen(A(StarBlue, a * 0.5), 2f)) g.DrawLines(p, pts.ToArray());
        double sa = Fade(lt, c.L(1) + 0.8, c.Dur + 1, 0.4, 0.3);
        Txt(g, "STEADY. SOMETHING IS REALLY THERE.", 40, px + pw / 2.0, py - 50, Color.White, sa, 0, Head, FontStyle.Bold, 4, Ink, 2);
    }

    static void Headline(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 3, 0, 1, "warm", 0.25, 0.6);
        double a = Fade(lt, 0.1, c.L(1) + 0.4, 0.5, 0.5);
        double k = EOut(Lin(lt, 0.1, 0.9));
        var st = g.Save(); g.TranslateTransform(W / 2f, F(470 + 60 * (1 - k))); g.RotateTransform(F(-3 + 1.5 * k));
        using (var br = new SolidBrush(A(Color.FromArgb(245, 242, 235), a))) g.FillRectangle(br, -520, -300, 1040, 600);
        Txt(g, "SCIENTIFIC PAPER  ·  30 MARCH 2022", 26, -470, -240, Color.FromArgb(120, 60, 40), a, -1, Head, FontStyle.Regular, 0, null, 2);
        Line(g, -470, -205, 470, -205, Color.FromArgb(120, 60, 40), 2, a);
        Txt(g, "A highly magnified star", 60, -470, -130, Color.FromArgb(20, 20, 30), a, -1, Serif, FontStyle.Bold);
        Txt(g, "at redshift 6.2", 60, -470, -55, Color.FromArgb(20, 20, 30), a, -1, Serif, FontStyle.Bold);
        Txt(g, "Welch et al.  ·  lead author: Brian Welch, Johns Hopkins University", 24, -470, 30, Color.FromArgb(70, 70, 80), a, -1, Body, FontStyle.Italic);
        for (int i = 0; i < 6; i++) using (var br = new SolidBrush(A(Color.FromArgb(200, 200, 205), a))) g.FillRectangle(br, -470, 90 + i * 30, i == 5 ? 500 : 940, 10);
        g.Restore(st);
        // RELICS grid
        double b = Fade(lt, c.L(1) - 0.2, c.Dur + 1, 0.4, 0.3);
        if (b > 0)
        {
            Txt(g, "RELICS: A HUBBLE SURVEY OF 41 GALAXY CLUSTERS", 40, W / 2.0, 170, Color.White, b, 0, Head, FontStyle.Bold, 4, Ink, 2);
            var r = new Random(8);
            for (int i = 0; i < 41; i++)
            {
                int col = i % 9, row = i / 9;
                double x = 400 + col * 140, y = 300 + row * 140;
                double pop = Back(Lin(lt, c.L(1) + i * 0.03, c.L(1) + 0.4 + i * 0.03));
                bool hit = i == 22;
                double hl = hit ? SmT(lt, c.L(1) + 2.2, c.L(1) + 2.8) : 0;
                Panel(g, x - 55, y - 55, 110, 110, b * pop, hit && hl > 0 ? Gold : (Color?)null);
                for (int j = 0; j < 9; j++) Sprite(g, EllBmp(), x + (r.NextDouble() - 0.5) * 70, y + (r.NextDouble() - 0.5) * 70, 6 + 14 * r.NextDouble(), 6 + 10 * r.NextDouble(), r.NextDouble() * 180, Color.FromArgb(255, 235, 200), b * pop * (1 - 0.6 * (hit ? 0 : SmT(lt, c.L(1) + 2.2, c.L(1) + 2.8))));
                if (hit && hl > 0) { Ring(g, x, y, 70, Gold, 4, b * hl); Txt(g, "WHL0137-08", 26, x, y + 90, Gold, b * hl, 0, Head, FontStyle.Bold, 4, Ink); }
            }
        }
    }

    static void UniverseTimeline(Graphics g, Ctx c)
    {
        double lt = c.lt;
        Space(g, c.t, lt * 4, 0, 1, "violet", 0.25, 0.6);
        double x0 = 200, x1 = 1720, y = 540;
        Func<double, double> X = age => x0 + (x1 - x0) * age / 13.8;
        double zz = 1 + 0.06 * SmT(lt, 0, c.Dur);
        g.TranslateTransform(W / 2f, H / 2f); g.ScaleTransform(F(zz), F(zz)); g.TranslateTransform(-W / 2f, -H / 2f);
        // Icarus's light travelling to us (~9 bn years) during line 1
        double tp = Lin(lt, c.L(1) + 0.3, c.E(1));
        if (tp > 0 && tp < 1)
        {
            double xp = Mix(X(13.8 - 9.0), x1, EInOut(tp));
            for (int q = 0; q < 14; q++) Glow(g, xp - q * 10, y, 22 - q, StarBlue, (1 - q / 14.0) * Math.Sin(Math.PI * tp));
        }
        using (var br = new LinearGradientBrush(new RectangleF(F(x0), F(y - 6), F(x1 - x0), 12), Color.FromArgb(255, 240, 200), Color.FromArgb(60, 90, 160), 0f)) g.FillRectangle(br, F(x0), F(y - 6), F(x1 - x0), 12);
        Glow(g, x0, y, 60, Color.White, 0.8);
        Txt(g, "BIG BANG", 28, x0, y + 50, Color.White, 1, 0, Head, FontStyle.Bold, 0, null, 3);
        Txt(g, "TODAY", 28, x1, y + 50, Color.White, 1, 0, Head, FontStyle.Bold, 0, null, 3);
        Txt(g, "13.8 BN YEARS", 20, x1, y + 82, Soft, 1, 0, Head, FontStyle.Regular);
        for (int i = 1; i <= 13; i++) Line(g, X(i), y - 12, X(i), y + 12, Color.White, 1.5, 0.4);
        // Icarus
        double ia = Fade(lt, c.L(0) + 1.5, c.Dur + 1, 0.4, 0.3) * (1 - 0.55 * SmT(lt, c.L(2), c.L(2) + 0.6));
        double xi = X(13.8 - 9.0);
        Line(g, xi, y - 20, xi, y - 160, Color.White, 2, ia);
        StarPoint(g, xi, y - 180, 4, StarBlue, ia, false);
        Txt(g, "ICARUS (2018)", 44, xi, y - 235, Color.White, ia, 0, Head, FontStyle.Bold, 0, null, 2);
        Txt(g, "UNIVERSE ~4 BN YEARS OLD", 28, xi, y - 285, Soft, ia, 0, Head, FontStyle.Regular, 0, null, 2);
        double ib = Fade(lt, c.L(1) + 0.2, c.Dur + 1, 0.4, 0.3) * (1 - 0.55 * SmT(lt, c.L(2), c.L(2) + 0.6));
        Txt(g, "BLUE SUPERGIANT  ·  LIGHT ~9 BN YEARS OLD", 28, xi, y - 330, StarBlue, ib, 0, Head, FontStyle.Regular, 0, null, 2);
        // Earendel
        double tE = c.Cue("boom", c.L(2) + 0.4); double ea = Fade(lt, tE, c.Dur + 1, 0.2, 0.3);
        double xe = X(0.9);
        double sc = Back(Lin(lt, tE, tE + 0.4));
        Line(g, xe, y + 20, xe, y + 20 + 150 * sc, StarBlue, 3, ea);
        StarPoint(g, xe, y + 190, 6 * Math.Max(0.2, sc), StarBlue, ea);
        Txt(g, "EARENDEL", 40, xe + 40, y + 190, StarBlue, ea, -1, Head, FontStyle.Bold, 0, null, 3);
        Txt(g, "~900 MILLION YEARS AFTER THE BIG BANG", 22, xe + 40, y + 232, Soft, ea, -1, Head, FontStyle.Regular, 0, null, 2);
        if (ea > 0 && ia > 0) Arrow(g, xi - 20, y - 120, xe + 40, y - 60, Gold, 3, ea * 0.8 * Lin(lt, c.L(2) + 0.8, c.L(2) + 1.4));
    }

    static void Redshift(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 4, 0, 1, "teal", 0.15, 0.5);
        double str = 1 + 6.2 * SmT(lt, c.L(0) + 2.0, c.E(0));
        var pts = new List<PointF>(); var cols = new List<Color>();
        double ph = 0, x0 = 120, x1 = 1800;
        for (double x = x0; x <= x1; x += 2)
        {
            double u = (x - x0) / (x1 - x0);
            double lam = 40 * Mix(1, str, u);
            ph += 2 * Math.PI * 2 / lam;
            pts.Add(new PointF(F(x), F(470 + 110 * Math.Sin(ph - t * 6))));
        }
        for (int i = 1; i < pts.Count; i++)
        {
            double u = (pts[i].X - x0) / (x1 - x0) * Lin(str, 1, 3);
            Color cc = u < 0.5 ? Lerp(Color.FromArgb(90, 140, 255), Color.FromArgb(120, 255, 160), u * 2) : Lerp(Color.FromArgb(120, 255, 160), Color.FromArgb(255, 70, 60), (u - 0.5) * 2);
            if (str < 1.2) cc = Color.FromArgb(90, 140, 255);
            using (var p = new Pen(cc, 5f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(p, pts[i - 1], pts[i]);
        }
        Txt(g, "EARENDEL", 30, x0 + 60, 650, StarBlue, 1, 0, Head, FontStyle.Bold, 0, null, 3);
        Txt(g, "US", 30, x1 - 40, 650, Color.White, 1, 0, Head, FontStyle.Bold, 0, null, 3);
        double a = Fade(lt, c.L(1) - 0.2, c.Dur + 1, 0.3, 0.3);
        Txt(g, "z = 6.2", 110, W / 2.0, 220, Color.White, a, 0, Serif, FontStyle.Italic, 5, Ink, 0, 0.6);
        Txt(g, "WAVELENGTHS STRETCHED 7.2x", 30, W / 2.0, 320, Gold, a, 0, Head, FontStyle.Regular, 0, null, 3);
        double a7 = Fade(lt, c.L(2) + 0.3, c.Dur + 1, 0.4, 0.3);
        Txt(g, "THE UNIVERSE WAS ~7x SMALLER", 44, W / 2.0, 800, Color.White, a7, 0, Head, FontStyle.Bold, 4, Ink, 3);
        double b = Fade(lt, c.L(0) + 0.8, c.L(1), 0.4, 0.4);
        Txt(g, "EXPANDING SPACE STRETCHES LIGHT", 40, W / 2.0, 220, Color.White, b, 0, Head, FontStyle.Bold, 4, Ink, 3);
    }

    static void Mass(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 4, 0, 1, "teal", 0.25, 0.6);
        double k = EInOut(Lin(lt, c.L(0) + 1.8, c.L(0) + 3.6));
        double tx = 1380, ty = 470;
        for (int i = 0; i < 50; i++)
        {
            int col = i % 10, row = i / 10;
            double x = 220 + col * 62, y = 330 + row * 62;
            double pop = Back(Lin(lt, 0.2 + i * 0.02, 0.5 + i * 0.02));
            double px = Mix(x, tx, k), py = Mix(y, ty, k);
            Sun(g, px, py, 20 * pop * (1 - 0.6 * k), 1 - k * 0.9, t);
        }
        double s = 40 + 110 * k;
        StarPoint(g, tx, ty, s * 0.25, StarBlue, Lin(k, 0.3, 1), false);
        Glow(g, tx, ty, s * 1.6, StarBlue, 0.8 * Lin(k, 0.3, 1));
        Disc(g, tx, ty, s * 0.7, Color.FromArgb(225, 238, 255), Lin(k, 0.5, 1));
        Txt(g, "50 SUNS", 36, 500, 260, Gold, 1 - Lin(k, 0, 0.4), 0, Head, FontStyle.Bold, 0, null, 3);
        Txt(g, "EARENDEL (2022 ESTIMATE)", 32, tx, ty + 230, StarBlue, Lin(k, 0.6, 1), 0, Head, FontStyle.Bold, 0, null, 3);
    }

    static void Webb(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 8, 0, 1, "violet", 0.35, 0.8);
        double cx = W / 2.0 + 30 * Math.Sin(t * 0.3), cy = 470, sc = 1 + 0.08 * lt / c.Dur;
        var st = g.Save(); g.TranslateTransform(F(cx), F(cy)); g.ScaleTransform(F(sc), F(sc)); g.RotateTransform(F(-6 + lt * 0.8));
        // sunshield layers
        for (int i = 4; i >= 0; i--)
        {
            var sh = new[] { new PointF(-520 + i * 6, 250 + i * 10), new PointF(0, 170 + i * 10), new PointF(520 - i * 6, 250 + i * 10), new PointF(0, 380 + i * 8) };
            using (var br = new SolidBrush(Color.FromArgb(255, 150 + i * 15, 130 + i * 15, 190 + i * 10))) g.FillPolygon(br, sh);
        }
        // hex mirror: 18 segments
        double hs = 62;
        var cells = new List<PointF>();
        for (int q = -2; q <= 2; q++) for (int r = -2; r <= 2; r++)
        {
            int s3 = -q - r; if (Math.Abs(s3) > 2 || (q == 0 && r == 0)) continue;
            cells.Add(new PointF(F(hs * 1.5 * q), F(hs * Math.Sqrt(3) * (r + q / 2.0))));
        }
        foreach (var cpt in cells)
        {
            var hex = new PointF[6];
            for (int i = 0; i < 6; i++) { double an = i * Math.PI / 3; hex[i] = new PointF(F(cpt.X + hs * 0.95 * Math.Cos(an)), F(cpt.Y + hs * 0.95 * Math.Sin(an) - 20)); }
            double glint = Math.Exp(-Math.Pow((cpt.X - Mix(-500, 500, (lt / 3.0) % 1.4)) / 90, 2));
            using (var br = new LinearGradientBrush(new RectangleF(cpt.X - F(hs), cpt.Y - F(hs) - 20, F(hs * 2), F(hs * 2)), Color.FromArgb(255, 245, 200, 110), Color.FromArgb(255, 180, 120, 40), 60f)) g.FillPolygon(br, hex);
            using (var br = new SolidBrush(Color.FromArgb(B(200 * glint), 255, 255, 240))) g.FillPolygon(br, hex);
            using (var p = new Pen(Color.FromArgb(160, 90, 60, 20), 2f)) g.DrawPolygon(p, hex);
        }
        using (var p = new Pen(Color.FromArgb(220, 200, 200, 210), 5f)) { g.DrawLine(p, -200, 160, 0, -330); g.DrawLine(p, 200, 160, 0, -330); g.DrawLine(p, 0, 120, 0, -330); }
        Disc(g, 0, -335, 18, Color.FromArgb(230, 200, 120), 1);
        g.Restore(st);
        double a = Fade(lt, 0.4, c.Dur + 1, 0.5, 0.3);
        Txt(g, "JAMES WEBB SPACE TELESCOPE", 44, W / 2.0, 130, Color.White, a, 0, Head, FontStyle.Bold, 4, Ink, 4);
        Txt(g, "ILLUSTRATION", 18, W - 60, H - 44, Soft, 0.5, 1, Body, FontStyle.Regular, 0, null, 2);
    }

    static void Temp(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 3, 0, 1, "teal", 0.2, 0.5);
        double ph1 = Fade(lt, 0.1, c.L(2) + 0.2, 0.4, 0.4);
        if (ph1 > 0)
        {
            double x0 = 420, y1 = 360, y2 = 560, maxK = 17000, wpx = 1150;
            double k = EOut(Lin(lt, 0.6, 2.4));
            Txt(g, "SURFACE TEMPERATURE", 34, W / 2.0, 220, Soft, ph1, 0, Head, FontStyle.Regular, 0, null, 6);
            Sun(g, x0 - 120, y1, 40, ph1, t);
            using (var br = new SolidBrush(A(Color.FromArgb(255, 180, 60), ph1))) g.FillRectangle(br, F(x0), F(y1 - 26), F(wpx * 5800 / maxK * k), 52);
            Txt(g, "OUR SUN: ~5,800 K", 32, x0 + wpx * 5800 / maxK * k + 20, y1, Color.White, ph1, -1, Head, FontStyle.Bold);
            double k2 = EOut(Lin(lt, c.L(1) - 1.0 + 0.0, c.L(1) + 1.0));
            if (lt < c.L(1) - 1.0) k2 = 0;
            k2 = Math.Max(k2, EOut(Lin(lt, 2.4, 4.2)));
            StarPoint(g, x0 - 120, y2, 10, StarBlue, ph1);
            using (var br = new LinearGradientBrush(new RectangleF(F(x0), F(y2 - 26), F(wpx), 52), A(Color.FromArgb(140, 190, 255), ph1), A(Color.FromArgb(90, 140, 255), ph1), 0f)) g.FillRectangle(br, F(x0), F(y2 - 26), F(wpx * 13000 / maxK * k2), 52);
            using (var br = new SolidBrush(A(Color.FromArgb(160, 200, 255), ph1 * 0.45))) g.FillRectangle(br, F(x0 + wpx * 13000 / maxK * k2), F(y2 - 26), F(wpx * 3000 / maxK * k2), 52);
            Txt(g, "EARENDEL: 13,000-16,000 K", 32, x0 + wpx * 16000 / maxK * k2 - 10, y2 + 60, StarBlue, ph1 * Lin(k2, 0.6, 1), 1, Head, FontStyle.Bold);
        }
        double ph2 = Fade(lt, c.L(2) - 0.1, c.Dur + 1, 0.4, 0.3);
        if (ph2 > 0)
        {
            Sun(g, 520, 470, 30, ph2, t);
            Txt(g, "THE SUN", 30, 520, 580, Gold, ph2, 0, Head, FontStyle.Regular, 0, null, 3);
            double grow = EOut(Lin(lt, c.L(2) + 0.3, c.L(2) + 2.2));
            Glow(g, 1300, 470, 60 + 360 * grow, StarBlue, ph2 * 0.8);
            Glow(g, 1300, 470, 40 + 120 * grow, Color.White, ph2);
            Txt(g, "EARENDEL", 30, 1300, 760, StarBlue, ph2, 0, Head, FontStyle.Bold, 4, Ink, 3);
        }
    }

    static void Companion(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 4, 0, 1, "teal", 0.35, 0.8);
        double cx = 900, cy = 480;
        double an = t * 0.9;
        double rx = 420, ry = 130;
        double bx = cx + rx * Math.Cos(an), by = cy + ry * Math.Sin(an);
        bool behind = Math.Sin(an) < 0;
        double ca = Fade(lt, 0.8, c.Dur + 1, 0.8, 0.3);
        using (var p = new Pen(A(Color.FromArgb(255, 150, 120), ca * 0.35), 2f) { DashStyle = DashStyle.Dash }) g.DrawEllipse(p, F(cx - rx), F(cy - ry), F(2 * rx), F(2 * ry));
        if (behind) { Glow(g, bx, by, 70, Color.FromArgb(255, 110, 70), ca); Disc(g, bx, by, 22, Color.FromArgb(255, 150, 110), ca); }
        Glow(g, cx, cy, 300, StarBlue, 0.7); Glow(g, cx, cy, 110, Color.White, 1);
        Disc(g, cx, cy, 70, Color.FromArgb(235, 245, 255), 1);
        if (!behind) { Glow(g, bx, by, 70, Color.FromArgb(255, 110, 70), ca); Disc(g, bx, by, 22, Color.FromArgb(255, 150, 110), ca); }
        Txt(g, "A COOLER, REDDER COMPANION?", 40, W / 2.0, 820, Color.FromArgb(255, 170, 140), ca, 0, Head, FontStyle.Bold, 4, Ink, 3);
        Txt(g, "HINTED AT IN WEBB'S DATA", 26, W / 2.0, 880, Soft, ca, 0, Head, FontStyle.Regular, 0, null, 3);
        Txt(g, "ARTIST'S IMPRESSION", 18, W - 60, H - 44, Soft, 0.5, 1, Body, FontStyle.Regular, 0, null, 2);
    }

    static void Ghost(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 2, 0, 1, "red", 0.2 + 0.15 * SmT(lt, c.L(1), c.L(1) + 3), 0.7);
        double cx = 640, cy = 470;
        double die = c.Cue("boom", c.L(1) + (c.E(1) - c.L(1)) * 0.42);
        double swell = SmT(lt, c.L(1), die);
        bool alive = lt < die;
        double ex = Lin(lt, die, die + 2.0);
        if (alive)
        {
            double r = 70 + 90 * swell;
            Color col = Lerp(Color.FromArgb(235, 245, 255), Color.FromArgb(255, 160, 120), swell);
            Glow(g, cx, cy, r * 3.2, Lerp(StarBlue, Color.FromArgb(255, 120, 90), swell), 0.8);
            Disc(g, cx, cy, r, col, 1);
        }
        else
        {
            Flash(g, lt, die, 0.6, 0.85);
            Ring(g, cx, cy, 80 + 700 * EOut(ex), Color.FromArgb(255, 200, 160), 6 * (1 - ex) + 1, 1 - ex);
            Ring(g, cx, cy, 160, Color.FromArgb(200, 210, 240), 3, 0.6 * Lin(lt, die + 1.5, die + 2.5), DashStyle.Dash);
            Txt(g, "GONE", 30, cx, cy, Soft, 0.7 * Lin(lt, die + 1.5, die + 2.5), 0, Head, FontStyle.Regular, 0, null, 6);
        }
        // fuel gauge (line 0)
        double fa = Fade(lt, 0.3, c.L(1) + 0.3, 0.4, 0.5);
        if (fa > 0)
        {
            Panel(g, 1180, 300, 520, 240, fa);
            Txt(g, "LIFESPAN OF A GIANT STAR", 26, 1440, 350, Soft, fa, 0, Head, FontStyle.Regular, 0, null, 2);
            double fuel = 1 - EInOut(Lin(lt, c.L(0) + 1.5, c.E(0)));
            using (var br = new SolidBrush(A(Color.FromArgb(40, 50, 80), fa))) g.FillRectangle(br, 1220, 400, 440, 40);
            using (var br = new SolidBrush(A(Lerp(Red, Cyan, fuel), fa))) g.FillRectangle(br, 1220, 400, F(440 * fuel), 40);
            Txt(g, "A FEW MILLION YEARS", 34, 1440, 490, Color.White, fa, 0, Head, FontStyle.Bold);
        }
        // light still travelling to us (line 1 end + line 2)
        double la = Fade(lt, die + 0.8, c.Dur + 1, 0.5, 0.3);
        if (la > 0)
        {
            for (int k = 0; k < 6; k++)
            {
                double x = 900 + ((t * 120 + k * 160) % 960);
                Line(g, x, cy - 30, x + 60, cy - 30, StarBlue, 3, la * 0.6);
            }
            StarPoint(g, 1720, cy - 30, 6, StarBlue, la);
            Txt(g, "WHAT WE SEE", 30, 1720, cy + 60, StarBlue, la, 0, Head, FontStyle.Bold, 0, null, 3);
            Txt(g, "WHAT'S THERE NOW", 30, cx, cy + 250, Soft, la * Lin(lt, die + 1.5, die + 2.5), 0, Head, FontStyle.Bold, 0, null, 3);
        }
        double ga = Fade(lt, c.L(2) + 0.2, c.Dur + 1, 0.6, 0.3);
        Txt(g, "WE'RE LOOKING AT A GHOST", 70, W / 2.0, 180, Color.White, ga, 0, Serif, FontStyle.Italic, 0, null, 2, 0.8);
    }

    static void NameCard(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 2, 0, 1, "warm", 0.25, 0.7);
        double hy = 820;
        Glow(g, W / 2.0, hy + 140, 900, Color.FromArgb(255, 170, 90), 0.55 * SmT(lt, 0, 2.5));
        using (var br = new LinearGradientBrush(new RectangleF(0, F(hy), W, F(H - hy + 2)), Color.FromArgb(10, 8, 12), Color.FromArgb(2, 2, 4), 90f)) g.FillRectangle(br, 0, F(hy), W, F(H - hy + 2));
        Line(g, 0, hy, W, hy, Color.FromArgb(255, 190, 120), 2, 0.7);
        StarPoint(g, W / 2.0, 250, 5, StarBlue, Lin(lt, 0.3, 1.3));
        double a = Fade(lt, 0.2, c.Dur + 1, 0.8, 0.3);
        Txt(g, "Earendel", 150, W / 2.0, 430, Color.White, a, 0, Serif, FontStyle.Regular, 0, null, 4, 0.7);
        double b = Fade(lt, c.L(0) + 2.2, c.Dur + 1, 0.5, 0.3);
        Txt(g, "OLD ENGLISH", 28, W / 2.0, 560, GoldD, b, 0, Head, FontStyle.Regular, 0, null, 10);
        Txt(g, "“morning star”  ·  “rising light”", 54, W / 2.0, 640, Gold, b, 0, Serif, FontStyle.Italic);
        double d = Fade(lt, c.L(1) + 0.2, c.Dur + 1, 0.5, 0.3);
        Txt(g, "A NOD TO TOLKIEN, ON PURPOSE", 30, W / 2.0, 740, Soft, d, 0, Head, FontStyle.Regular, 0, null, 6);
    }

    // Expanding grid. never=false: light travels to us; never=true: our beam never arrives.
    static void Expand(Graphics g, Ctx c, bool never)
    {
        double lt = c.lt, t = c.t;
        using (var br = new SolidBrush(Color.FromArgb(4, 6, 16))) g.FillRectangle(br, 0, 0, W, H);
        double grow = never ? 1 + 0.06 * lt + 0.004 * lt * lt : 1 + 0.6 * SmT(lt, c.L(2) - 0.5, c.E(2) + 1) + 0.2 * SmT(lt, c.L(3), c.Dur);
        double cx = W / 2.0, cy = 500, sp = 120 * grow / (never ? 1.6 : 1.3);
        using (var p = new Pen(Color.FromArgb(70, 80, 130, 220), 1.5f))
        {
            for (int i = -12; i <= 12; i++) { double x = cx + i * sp; if (x > -10 && x < W + 10) g.DrawLine(p, F(x), 120, F(x), 880); }
            for (int j = -3; j <= 3; j++) { double y = cy + j * sp; if (y > 120 && y < 880) g.DrawLine(p, 0, F(y), W, F(y)); }
        }
        var r = new Random(12);
        for (int i = 0; i < 60; i++)
        {
            double gx = (r.NextDouble() - 0.5) * 22, gy = (r.NextDouble() - 0.5) * 6;
            double x = cx + gx * sp, y = cy + gy * sp;
            if (y < 130 || y > 870) continue;
            Sprite(g, EllBmp(), x, y, 14, 9, r.NextDouble() * 180, Color.FromArgb(255, 235, 200), 0.7);
        }
        double ux = -6.2, tx = 6.2;   // Earth at left, Earendel at right (grid units)
        double exs = cx + ux * sp, txs = cx + tx * sp;
        Earth(g, Math.Max(60, exs), cy, 26, 1);
        Txt(g, "US", 26, Math.Max(60, exs), cy + 55, Color.White, 1, 0, Head, FontStyle.Regular, 0, null, 3);
        if (!never)
        {
            StarPoint(g, Math.Min(W - 60, txs), cy, 5, StarBlue, 1 - 0.6 * SmT(lt, c.L(3), c.L(3) + 1));
            double p = EInOut(Lin(lt, c.L(1) - 0.5, c.E(2)));
            double px = Mix(txs, exs, p);
            for (int k = 0; k < 18; k++) Glow(g, px + k * 9, cy, 14 - k * 0.6, StarBlue, (1 - k / 18.0) * Lin(lt, c.L(1) - 0.6, c.L(1) - 0.2) * (1 - Lin(p, 0.97, 1)));
            double a1 = Fade(lt, c.L(1) + 0.5, c.Dur + 1, 0.4, 0.3);
            Panel(g, 420, 140, 1080, 120, a1);
            Txt(g, "LIGHT TRAVEL TIME:  12.9 BILLION YEARS", 38, W / 2.0, 200, StarBlue, a1, 0, Head, FontStyle.Bold, 0, null, 2);
            double a2 = Fade(lt, c.Cue("boom", c.L(3) + 0.8), c.Dur + 1, 0.3, 0.3);
            if (a2 > 0)
            {
                Panel(g, 420, 760, 1080, 120, a2, GoldD);
                Txt(g, "DISTANCE TODAY:  ~28 BILLION LIGHT-YEARS", 38, W / 2.0, 820, Gold, a2, 0, Head, FontStyle.Bold, 0, null, 2);
                Line(g, Math.Max(60, exs), cy + 110, Math.Min(W - 60, txs), cy + 110, Gold, 3, a2);
                Ring(g, Math.Min(W - 60, txs), cy, 30, Gold, 3, a2, DashStyle.Dash);
            }
            double a0 = Fade(lt, 0.3, c.L(1) - 0.3, 0.3, 0.3);
            Txt(g, "BRAIN-BREAKER", 60, W / 2.0, 200, Color.White, a0, 0, Head, FontStyle.Bold, 5, Ink, 6);
            double a3 = Fade(lt, c.L(2) + 0.3, c.L(3) + 0.3, 0.4, 0.3);
            Txt(g, "SPACE STRETCHES WHILE THE LIGHT TRAVELS", 34, W / 2.0, 820, Color.White, a3, 0, Head, FontStyle.Regular, 4, Ink, 3);
        }
        else
        {
            StarPoint(g, Math.Min(W - 60, txs), cy, 4, StarBlue, 0.25);
            Ring(g, Math.Min(W - 60, txs), cy, 30, Gold, 3, 0.8, DashStyle.Dash);
            Txt(g, "WHERE EARENDEL IS NOW", 24, Math.Min(W - 60, txs) - 10, cy - 60, Gold, 0.9, 1, Head, FontStyle.Regular, 0, null, 2);
            // beam progress in grid units: slows as expansion wins, then fades
            double b0 = c.L(1) - 0.3;
            double bu = lt < b0 ? 0 : 7.5 * (1 - Math.Exp(-(lt - b0) * 0.35));
            double bx = Math.Max(60, exs) + bu * sp;
            double ba = Lin(lt, b0, b0 + 0.3) * (1 - 0.8 * Lin(lt, c.L(1) + 4, c.Dur));
            if (bx > W) bx = W;
            using (var p = new Pen(A(Gold, ba * 0.4), 14f)) g.DrawLine(p, F(Math.Max(60, exs)), F(cy), F(bx), F(cy));
            using (var p = new Pen(A(Color.White, ba), 3f)) g.DrawLine(p, F(Math.Max(60, exs)), F(cy), F(bx), F(cy));
            Glow(g, bx, cy, 30, Gold, ba);
            double a0 = Fade(lt, 0.3, c.L(1) - 0.2, 0.3, 0.3);
            Txt(g, "AND THE EXPANSION IS SPEEDING UP", 46, W / 2.0, 200, Color.White, a0, 0, Head, FontStyle.Bold, 5, Ink, 3);
            double a2 = Fade(lt, c.L(2) + 0.2, c.Dur + 1, 0.5, 0.3);
            Txt(g, "WE CAN SEE ITS PAST. WE CAN NEVER REACH IT.", 44, W / 2.0, 200, Gold, a2, 0, Serif, FontStyle.Italic, 0, null, 1);
        }
    }

    static void Spectrum(Graphics g, Ctx c)
    {
        double lt = c.lt;
        Space(g, c.t, lt * 3, 0, 1, "red", 0.15, 0.5);
        double px = 230, py = 170, pw = 1460, ph = 600;
        double a = Fade(lt, 0.1, c.Dur + 1, 0.4, 0.3);
        Panel(g, px, py, pw, ph, a);
        double x0 = px + 100, x1 = px + pw - 60, y0 = py + ph - 80;
        Line(g, x0, y0, x1, y0, Color.White, 2, a); Line(g, x0, py + 40, x0, y0, Color.White, 2, a);
        Txt(g, "WAVELENGTH", 22, (x0 + x1) / 2, y0 + 40, Soft, a, 0, Head, FontStyle.Regular, 0, null, 3);
        Txt(g, "BRIGHTNESS", 22, px + 55, py + ph / 2.0, Soft, a, 0, Head, FontStyle.Regular, 0, null, 2);
        Func<double, double> curve = u => y0 - 90 - 260 * Math.Exp(-u * 2.2) * (1 + 0.08 * Math.Sin(u * 18)) - 60 * u;
        double k1 = EOut(Lin(lt, c.L(0) + 2.0, c.L(0) + 4.5));
        var pts = new List<PointF>();
        for (double u = 0; u <= k1 + 1e-6; u += 0.01) pts.Add(new PointF(F(Mix(x0, x1, u)), F(curve(u))));
        if (pts.Count > 1) using (var p = new Pen(A(Gold, a), 4f)) g.DrawLines(p, pts.ToArray());
        double ka = Lin(lt, c.L(0) + 3.0, c.L(0) + 3.6);
        Txt(g, "KNOWN STAR CLUSTER IN THE ARC", 26, x1 - 20, py + 80, Gold, a * ka, 1, Head, FontStyle.Bold, 0, null, 2);
        double k2 = Lin(lt, c.L(0) + 5.0, c.E(0) + 1.0);
        var r = new Random(6);
        for (int i = 0; i < 9; i++)
        {
            double u = 0.06 + i * 0.11; if (u / 1.0 > k2 * 1.1) break;
            double y = curve(u) + (r.NextDouble() - 0.5) * 22, x = Mix(x0, x1, u);
            Line(g, x, y - 26, x, y + 26, StarBlue, 2, a);
            Disc(g, x, y, 8, StarBlue, a);
        }
        Txt(g, "EARENDEL (MEASURED POINTS)", 26, x1 - 20, py + 120, StarBlue, a * Lin(k2, 0.05, 0.2), 1, Head, FontStyle.Bold, 0, null, 2);
        Txt(g, "SIMPLIFIED ILLUSTRATION", 18, px + pw - 20, y0 + 50, Soft, a * 0.7, 1, Body, FontStyle.Regular, 0, null, 2);
        double ma = Fade(lt, c.L(1) + 1.0, c.Dur + 1, 0.4, 0.3);
        Txt(g, "THE MATCH WAS UNCOMFORTABLE", 50, W / 2.0, 100, Color.White, ma, 0, Head, FontStyle.Bold, 4, Ink, 3);
    }

    static void Dial(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 3, 0, 1, "red", 0.2, 0.5);
        double cx = W / 2.0, cy = 700, R = 420;
        // log scale 10 .. 10,000 over 180 degrees
        Func<double, double> ang = m => Math.PI + Math.PI * (Math.Log10(m) - 1) / 3.0;
        using (var p = new Pen(Color.FromArgb(200, 60, 70, 110), 34f)) g.DrawArc(p, F(cx - R), F(cy - R), F(2 * R), F(2 * R), 180, 180);
        double z0 = ang(43) * 180 / Math.PI, z1 = ang(67) * 180 / Math.PI;
        double tbm = c.Cue("boom", c.L(0) + 4.2); double za = Lin(lt, tbm - 0.2, tbm + 0.1);
        using (var p = new Pen(A(Red, 0.9 * za), 34f)) g.DrawArc(p, F(cx - R), F(cy - R), F(2 * R), F(2 * R), F(z0), F(z1 - z0));
        double w0 = ang(1000) * 180 / Math.PI;
        using (var p = new Pen(Color.FromArgb(120, 90, 225, 240), 34f)) g.DrawArc(p, F(cx - R), F(cy - R), F(2 * R), F(2 * R), F(w0), F(360 - w0));
        foreach (var m in new[] { 10.0, 100, 1000, 10000 })
        {
            double an = ang(m);
            Line(g, cx + (R - 40) * Math.Cos(an), cy + (R - 40) * Math.Sin(an), cx + (R + 25) * Math.Cos(an), cy + (R + 25) * Math.Sin(an), Color.White, 3, 0.9);
            Txt(g, "x" + m.ToString("N0"), 30, cx + (R + 75) * Math.Cos(an), cy + (R + 60) * Math.Sin(an), Color.White, 0.9, 0, Head, FontStyle.Bold);
        }
        double k = EInOut(Lin(lt, c.Cue("riser", tbm - 2.2), tbm));
        double wob = Math.Sin(t * 18) * 2 * (1 - Lin(lt, tbm, tbm + 1.3)) * Lin(lt, tbm - 0.2, tbm);
        double m0 = LogLerp(4000, 54, k);
        double an2 = ang(m0) + wob * Math.PI / 180;
        Line(g, cx, cy, cx + (R - 60) * Math.Cos(an2), cy + (R - 60) * Math.Sin(an2), Gold, 10, 1);
        Disc(g, cx, cy, 26, Gold, 1);
        Txt(g, "2022: THOUSANDS", 34, cx + 300, cy - R - 40, Cyan, 1 - 0.5 * k, 0, Head, FontStyle.Bold, 0, null, 2);
        Txt(g, "2025 RE-ESTIMATE: x43-67", 54, cx, cy + 120, Red, za, 0, Head, FontStyle.Bold, 4, Ink, 2, 0.5);
        Txt(g, "MAGNIFICATION", 30, cx, 170, Soft, 1, 0, Head, FontStyle.Regular, 0, null, 8);
    }

    static void Logic(Graphics g, Ctx c)
    {
        double lt = c.lt;
        Space(g, c.t, lt * 4, 0, 1, "red", 0.18, 0.5);
        string[] box = { "LESS\nMAGNIFICATION", "OBJECT MUST BE\nBRIGHTER", "TOO BRIGHT FOR\nONE STAR?", "A DENSE BALL\nOF MANY STARS?" };
        double[] at = { c.L(0) + 2.2, c.L(0) + 4.0, c.L(1) + 0.5, c.L(1) + 3.0 };
        for (int i = 0; i < 4; i++)
        {
            double a = Fade(lt, at[i], c.Dur + 1, 0.3, 0.3);
            double sc = Back(Lin(lt, at[i], at[i] + 0.35));
            double x = 150 + i * 420, y = 400;
            var st = g.Save(); g.TranslateTransform(F(x + 170), F(y + 110)); g.ScaleTransform(F(Math.Max(0.01, sc)), F(Math.Max(0.01, sc)));
            Panel(g, -170, -110, 340, 220, a, i == 3 ? Gold : (Color?)null);
            var parts = box[i].Split('\n');
            Txt(g, parts[0], 32, 0, -22, i == 3 ? Gold : Color.White, a, 0, Head, FontStyle.Bold);
            Txt(g, parts[1], 32, 0, 22, i == 3 ? Gold : Color.White, a, 0, Head, FontStyle.Bold);
            g.Restore(st);
            if (i > 0) Arrow(g, x - 70, y + 110, x - 12, y + 110, Gold, 4, a);
        }
        Txt(g, "WHY IT MATTERS", 34, W / 2.0, 230, Soft, Fade(lt, 0.3, c.Dur + 1, 0.4, 0.3), 0, Head, FontStyle.Regular, 0, null, 8);
    }

    static void GlobBall(Graphics g, double x, double y, double r, Color col, double a, int seed, int n)
    {
        var rnd = new Random(seed);
        Glow(g, x, y, r * 1.6, col, a * 0.6);
        for (int i = 0; i < n; i++)
        {
            double rr = r * Math.Pow(rnd.NextDouble(), 1.8), an = rnd.NextDouble() * 6.283;
            Disc(g, x + rr * Math.Cos(an), y + rr * Math.Sin(an), 0.8 + rnd.NextDouble() * 1.6 * r / 60, col, a * (0.5 + 0.5 * rnd.NextDouble()));
        }
    }

    static void Globular(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        double zk = EInOut(Lin(lt, c.L(1) - 0.5, c.L(1) + 1.5));
        double zoom = LogLerp(1, 4.5, zk);
        double gx = 1300, gy = 300;   // the cluster we zoom into
        Space(g, t, lt * 3, 0, zoom, "violet", 0.2, 0.6);
        double ox = Mix(W / 2.0, gx, zk), oy = Mix(H / 2.0, gy, zk);
        Func<double, double> X = x => W / 2.0 + (x - ox) * zoom;
        Func<double, double> Y = y => H / 2.0 + (y - oy) * zoom;
        Sprite(g, SpiralBmp(), X(W / 2.0), Y(H / 2.0), 700 * zoom, 700 * zoom, t * 2, Color.FromArgb(255, 235, 220), 0.95);
        double[][] gc = { new[] { 1300.0, 300 }, new[] { 560.0, 230 }, new[] { 420.0, 760 }, new[] { 1450.0, 820 }, new[] { 1600.0, 520 }, new[] { 330.0, 480 }, new[] { 980.0, 120 }, new[] { 1080.0, 940 } };
        double young = SmT(lt, c.L(1) + 1.8, c.L(1) + 3.5);
        for (int i = 0; i < gc.Length; i++)
        {
            Color col = i == 0 ? Lerp(Color.FromArgb(255, 225, 170), Color.FromArgb(170, 210, 255), young) : Color.FromArgb(255, 225, 170);
            GlobBall(g, X(gc[i][0]), Y(gc[i][1]), 26 * zoom, col, 1, 100 + i, i == 0 ? 500 : 140);
        }
        double a = Fade(lt, c.L(0) + 2.5, c.L(1) - 0.3, 0.4, 0.4);
        Txt(g, "ANCIENT GLOBULAR CLUSTERS AROUND OUR GALAXY", 38, W / 2.0, 980, Gold, a, 0, Head, FontStyle.Bold, 4, Ink, 2);
        double b = Fade(lt, c.L(1) + 1.6, c.Dur + 1, 0.4, 0.3);
        Txt(g, "REWIND ~13 BILLION YEARS...", 44, W / 2.0, 900, StarBlue, b, 0, Head, FontStyle.Bold, 4, Ink, 3);
        if (b > 0) Scanlines(g, 0.12 * Math.Max(0, 1 - Math.Abs(lt - (c.L(1) + 2.5))));
    }

    static void Tug(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 3, 0, 1, "teal", 0.25, 0.6);
        double off = 60 * Math.Sin(t * 1.3) * Math.Sin(t * 0.37);
        double y = 520;
        Line(g, 260, y, 1660, y, Color.FromArgb(200, 170, 120), 9, 1);
        Disc(g, W / 2.0 + off, y, 16, Red, 1);
        Line(g, W / 2.0, y - 80, W / 2.0, y + 80, Color.White, 2, 0.5, DashStyle.Dash);
        StarPoint(g, 260 + off, y, 12, StarBlue, 1);
        Txt(g, "ONE STAR", 60, 400 + off, y - 130, StarBlue, 1, 0, Head, FontStyle.Bold, 0, null, 4);
        GlobBall(g, 1660 + off, y, 60, Color.FromArgb(255, 220, 160), 1, 7, 300);
        Txt(g, "A CLUSTER", 60, 1520 + off, y - 130, Gold, 1, 0, Head, FontStyle.Bold, 0, null, 4);
        double a = Fade(lt, c.L(0) + 2.0, c.Dur + 1, 0.4, 0.3);
        Panel(g, 360, 720, 1200, 170, a);
        Txt(g, "THE DISCOVERY TEAM'S RESPONSE:", 26, W / 2.0, 765, Soft, a, 0, Head, FontStyle.Regular, 0, null, 3);
        Txt(g, "The new study only tested the cluster idea.", 40, W / 2.0, 820, Color.White, a, 0, Serif, FontStyle.Italic);
        Txt(g, "(PARAPHRASED)", 18, W / 2.0, 862, Soft, a * 0.8, 0, Body, FontStyle.Regular, 0, null, 2);
    }

    static void Flicker(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 3, 0, 1, "teal", 0.2, 0.5);
        double ta = Fade(lt, 0.1, c.Dur + 1, 0.3, 0.3);
        Txt(g, "THE TEST: MICROLENSING", 56, W / 2.0, 120, Color.White, ta, 0, Head, FontStyle.Bold, 4, Ink, 3);
        // left: line of sight with drifting foreground stars
        double ly = 470;
        Earth(g, 140, ly, 22, 1);
        StarPoint(g, 840, ly, 4, StarBlue, 1);
        Line(g, 165, ly, 830, ly, StarBlue, 2, 0.5, DashStyle.Dash);
        Glow(g, 490, ly, 170, Color.FromArgb(255, 220, 170), 0.15);
        for (int i = 0; i < 12; i++)
        {
            double x = 420 + (i % 4) * 45 + 15 * Math.Sin(i), y = ly - 160 + ((t * 30 + i * 37) % 320);
            Disc(g, x, y, 4, Color.FromArgb(255, 230, 190), 0.9);
        }
        Txt(g, "STARS IN THE LENS CLUSTER DRIFT ACROSS", 22, 490, ly + 210, Soft, ta, 0, Head, FontStyle.Regular, 0, null, 2);
        // right: two graphs
        double gx = 1010, gw = 760;
        GraphBox(g, gx, 240, gw, 180, "ONE STAR: SHOULD FLICKER", StarBlue, u => 0.5 + 0.35 * Math.Pow(Math.Max(0, Math.Sin(u * 23 + 1)), 18) + 0.2 * Math.Pow(Math.Max(0, Math.Sin(u * 11 + 3)), 30), Fade(lt, c.L(0) + 3.0, c.Dur + 1, 0.4, 0.3), Lin(lt, c.L(0) + 3, c.E(0)));
        GraphBox(g, gx, 500, gw, 180, "A CLUSTER: STAYS SMOOTH", Gold, u => 0.5 + 0.03 * Math.Sin(u * 9), Fade(lt, c.L(2) - 0.2, c.Dur + 1, 0.4, 0.3), Lin(lt, c.L(2), c.E(2)));
        double ic = Fade(lt, c.L(1) + 0.3, c.L(2) + 0.2, 0.4, 0.4);
        if (ic > 0)
        {
            Panel(g, 420, 780, 1080, 150, ic, StarBlue);
            Txt(g, "ICARUS, 2018: A PASSING STAR BOOSTED IT 2,000x+", 32, W / 2.0, 855, Color.White, ic, 0, Head, FontStyle.Bold, 0, null, 2);
        }
        double oa = Fade(lt, c.L(3) - 0.2, c.Dur + 1, 0.4, 0.3);
        if (oa > 0)
        {
            Panel(g, 420, 780, 1080, 150, oa, Red);
            Txt(g, "SO FAR: NO CLEAR FLICKER... YET", 52, W / 2.0, 855, Color.White, oa, 0, Head, FontStyle.Bold, 0, null, 2);
        }
    }
    static void GraphBox(Graphics g, double x, double y, double w, double h, string title, Color col, Func<double, double> f, double a, double prog)
    {
        if (a <= 0) return;
        Panel(g, x, y, w, h, a);
        Txt(g, title, 24, x + 20, y + 28, col, a, -1, Head, FontStyle.Bold, 0, null, 2);
        var pts = new List<PointF>();
        for (double u = 0; u <= prog + 1e-6; u += 0.004) pts.Add(new PointF(F(x + 20 + u * (w - 40)), F(y + h - 20 - f(u) * (h - 70))));
        if (pts.Count > 1) using (var p = new Pen(A(col, a), 3f)) g.DrawLines(p, pts.ToArray());
    }

    static void FirstStars(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 4, 0, 1, "violet", 0.25 + 0.2 * SmT(lt, 0, 4), 0.25);
        var r = new Random(31);
        for (int i = 0; i < 34; i++)
        {
            double x = 150 + r.NextDouble() * 1620, y = 160 + r.NextDouble() * 700, on = r.NextDouble() * (c.E(0) - 0.5) + 0.5;
            double a = SmT(lt, on, on + 0.8);
            Glow(g, x, y, 60, Color.FromArgb(150, 190, 255), a * 0.5);
            StarPoint(g, x, y, 3 + r.NextDouble() * 3, StarBlue, a, r.NextDouble() < 0.3);
        }
        double la = Fade(lt, c.L(0) + 2.5, c.L(1) + 1.0, 0.4, 0.4);
        Txt(g, "HYDROGEN", 44, 600, 260 + 10 * Math.Sin(t), Color.FromArgb(255, 140, 160), la, 0, Head, FontStyle.Bold, 4, Ink, 6);
        Txt(g, "HELIUM", 44, 1320, 780 + 10 * Math.Sin(t + 1), Color.FromArgb(255, 220, 140), la, 0, Head, FontStyle.Bold, 4, Ink, 6);
        double b = Fade(lt, c.L(1) + 0.3, c.Dur + 1, 0.4, 0.3);
        Txt(g, "THE FIRST STARS: NEVER CONFIRMED", 46, W / 2.0, 520, Color.White, b, 0, Head, FontStyle.Bold, 5, Ink, 3, 0.4);
    }

    static void Either(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 3, 0, 1, "teal", 0.3, 0.6);
        double a1 = Fade(lt, c.L(1) - 0.1, c.Dur + 1, 0.4, 0.3), a2 = Fade(lt, c.L(1) + (c.E(1) - c.L(1)) * 0.48, c.Dur + 1, 0.4, 0.3);
        Panel(g, 140, 200, 780, 560, a1, StarBlue);
        StarPoint(g, 530, 400, 10, StarBlue, a1);
        Txt(g, "IF IT'S A STAR", 48, 530, 590, StarBlue, a1, 0, Head, FontStyle.Bold, 0, null, 3);
        Txt(g, "the farthest single star ever seen", 32, 530, 660, Color.White, a1, 0, Serif, FontStyle.Italic);
        Panel(g, 1000, 200, 780, 560, a2, GoldD);
        GlobBall(g, 1390, 400, 80, Color.FromArgb(180, 210, 255), a2, 9, 400);
        Txt(g, "IF IT'S A CLUSTER", 48, 1390, 590, Gold, a2, 0, Head, FontStyle.Bold, 0, null, 3);
        Txt(g, "a baby globular cluster, up close", 32, 1390, 660, Color.White, a2, 0, Serif, FontStyle.Italic);
        double w = Fade(lt, c.Cue("boom", c.L(0)), c.L(1) + 0.3, 0.15, 0.4);
        Txt(g, "EARENDEL WINS", 110, W / 2.0, 470, Color.White, w, 0, Head, FontStyle.Bold, 6, Ink, 6, 0.8);
    }

    static void Outro(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        double k = EInOut(Lin(lt, c.L(0) + 0.2, c.L(0) + 4.5));   // camera dives from sky into the sea
        double hy = Mix(H + 300, -200, k);
        Space(g, t, 0, -k * 400, 1, "teal", 0.35, 1);
        using (var br = new LinearGradientBrush(new RectangleF(0, F(hy), W, F(H + 400)), Color.FromArgb(20, 70, 110), Color.FromArgb(1, 6, 18), 90f)) g.FillRectangle(br, 0, F(hy), W, F(H + 400));
        if (hy < H) Line(g, 0, hy, W, hy, Color.FromArgb(150, 210, 255), 3, 0.8);
        // god rays + particles below the surface
        if (hy < H)
        {
            for (int i = 0; i < 6; i++)
            {
                double x = 200 + i * 300 + 60 * Math.Sin(t * 0.3 + i);
                var poly = new[] { new PointF(F(x - 20), F(hy)), new PointF(F(x + 20), F(hy)), new PointF(F(x + 120), H), new PointF(F(x - 40), H) };
                using (var br = new LinearGradientBrush(new RectangleF(0, F(hy), W, F(Math.Max(10, H - hy))), Color.FromArgb(22, 170, 225, 255), Color.FromArgb(0, 170, 225, 255), 90f)) g.FillPolygon(br, poly);
            }
            var r = new Random(8);
            for (int i = 0; i < 120; i++)
            {
                double x = r.NextDouble() * W, y = hy + 20 + ((r.NextDouble() * 1400 - t * 20 * (0.3 + r.NextDouble())) % 1400 + 1400) % 1400;
                if (y > hy && y < H) Disc(g, x, y, 1 + r.NextDouble() * 2, Color.FromArgb(170, 220, 255), 0.35);
            }
        }
        double a = Fade(lt, c.L(0) + 3.5, c.L(1) + 0.2, 0.5, 0.5);
        Txt(g, "NEXT TIME", 34, W / 2.0, 420, Soft, a, 0, Head, FontStyle.Regular, 0, null, 10);
        Txt(g, "BELOW", 170, W / 2.0, 540, Color.FromArgb(140, 210, 255), a, 0, Head, FontStyle.Bold, 0, null, 18, 0.8);
        Arrow(g, W / 2.0, 650, W / 2.0, 760 + 10 * Math.Sin(t * 4), Color.FromArgb(140, 210, 255), 6, a);
        double b = Fade(lt, c.L(1) + 0.2, c.Dur + 1, 0.5, 0.3);
        Txt(g, "ABOVE & BELOW EARTH", 90, W / 2.0, 460, Color.White, b, 0, Head, FontStyle.Bold, 0, null, 8, 0.6);
        double sb = Fade(lt, c.L(1) + 2.2, c.Dur + 1, 0.3, 0.3);
        double sc = Back(Lin(lt, c.L(1) + 2.2, c.L(1) + 2.6));
        using (var path = RoundRect(W / 2.0 - 200 * sc, 590, 400 * sc, 90, 45))
        using (var br = new SolidBrush(A(Color.FromArgb(220, 30, 40), sb))) g.FillPath(br, path);
        Txt(g, "SUBSCRIBE", 44, W / 2.0, 635, Color.White, sb, 0, Head, FontStyle.Bold, 0, null, 4);
    }

    static void EndScreen(Graphics g, Ctx c)
    {
        double lt = c.lt, t = c.t;
        Space(g, t, lt * 6, 0, 1, "teal", 0.45, 1);
        using (var br = new LinearGradientBrush(new RectangleF(0, 760, W, 322), Color.FromArgb(0, 10, 40, 70), Color.FromArgb(230, 2, 8, 20), 90f)) g.FillRectangle(br, 0, 760, W, 322);
        double a = Fade(lt, 0.2, c.Dur + 0.5, 0.6, 1.2);
        Txt(g, "ABOVE & BELOW EARTH", 56, W / 2.0, 120, Color.White, a, 0, Head, FontStyle.Bold, 0, null, 8);
        Txt(g, "STAR OR CLUSTER? TELL ME BELOW", 30, W / 2.0, 185, Gold, a, 0, Head, FontStyle.Regular, 0, null, 4);
        // placeholders where YouTube end-screen elements go (left: subscribe; right: two videos)
        Ring(g, 420, 560, 150, Color.FromArgb(120, 140, 180), 3, a * 0.6, DashStyle.Dash);
        Panel(g, 860, 330, 760, 427 * 0.95, a * 0.5);
        Txt(g, "WATCH NEXT", 30, 1240, 300, Soft, a, 0, Head, FontStyle.Regular, 0, null, 6);
    }
}
