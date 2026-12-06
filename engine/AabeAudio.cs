using System;
using System.IO;
using System.Collections.Generic;

// AboveAndBelowEarth procedural score + SFX + voice mix. Everything synthesized: no samples, no copyright.
// Stereo 44.1 kHz. Two buses: Bed (ducked under voice) and Fx (hits, not ducked), plus a reverb send.
public class AabeMix
{
    public const int SR = 44100;
    public float[] BL, BR, FL, FR, VL, VR, RevIn;  // bed, fx, voice, reverb send (mono)
    public float[] Voice;                            // mono voice for ducking
    public int N;
    Random rnd = new Random(7);

    public static double FxDuckDb = 8;
    public AabeMix(double seconds)
    {
        N = (int)(seconds * SR);
        BL = new float[N]; BR = new float[N]; FL = new float[N]; FR = new float[N];
        VL = new float[N]; VR = new float[N]; RevIn = new float[N]; Voice = new float[N];
    }

    static double Hz(double m) { return 440.0 * Math.Pow(2, (m - 69) / 12.0); }
    int I(double t) { return Math.Max(0, Math.Min(N, (int)(t * SR))); }
    static double Smooth(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }
    // fade envelope: rise over a, fall over r, inside [t0,t1]
    static double Env(double t, double t0, double t1, double a, double r)
    {
        if (t < t0 || t > t1) return 0;
        double e = 1;
        if (a > 0) e *= Smooth((t - t0) / a);
        if (r > 0) e *= Smooth((t1 - t) / r);
        return e;
    }

    // ---------- voice ----------
    public static float[] ReadWav(string path)
    {
        byte[] b = File.ReadAllBytes(path);
        int pos = 12, off = -1, len = 0, rate = SR, ch = 1, bits = 16;
        while (pos + 8 <= b.Length)
        {
            string id = System.Text.Encoding.ASCII.GetString(b, pos, 4);
            int l = BitConverter.ToInt32(b, pos + 4);
            if (id == "fmt ") { ch = BitConverter.ToInt16(b, pos + 10); rate = BitConverter.ToInt32(b, pos + 12); bits = BitConverter.ToInt16(b, pos + 22); }
            if (id == "data") { off = pos + 8; len = Math.Min(l, b.Length - off); break; }
            pos += 8 + l + (l & 1);
        }
        int bps = bits / 8, n = len / bps / ch;
        var s = new float[n];
        for (int i = 0; i < n; i++)
        {
            double acc = 0;
            for (int c = 0; c < ch; c++)
            {
                int o = off + (i * ch + c) * bps;
                acc += bits == 16 ? BitConverter.ToInt16(b, o) / 32768.0 : bits == 32 ? BitConverter.ToSingle(b, o) : (b[o] - 128) / 128.0;
            }
            s[i] = (float)(acc / ch);
        }
        // trim silence
        float peak = 0; foreach (var x in s) peak = Math.Max(peak, Math.Abs(x));
        float th = Math.Max(0.005f, peak * 0.02f);
        int a0 = 0, e0 = n - 1;
        while (a0 < n && Math.Abs(s[a0]) < th) a0++;
        while (e0 > a0 && Math.Abs(s[e0]) < th) e0--;
        a0 = Math.Max(0, a0 - rate / 50); e0 = Math.Min(n - 1, e0 + rate / 10);
        int tn = e0 - a0 + 1;
        // resample to SR (linear)
        int m = (int)((long)tn * SR / rate); var r = new float[m];
        for (int i = 0; i < m; i++) { double x = a0 + i * (double)rate / SR; int k = (int)x; double fr = x - k; r[i] = (float)(s[Math.Min(k, n - 1)] * (1 - fr) + s[Math.Min(k + 1, n - 1)] * fr); }
        return r;
    }
    public static double VoiceDur(string path) { return ReadWav(path).Length / (double)SR; }

    public void AddVoice(string path, double t, double gain, double room = 0.06)
    {
        var s = ReadWav(path);
        // gentle presence: high-shelf-ish via first difference blend + low cut
        double hp = 0, prev = 0;
        int i0 = I(t);
        for (int i = 0; i < s.Length && i0 + i < N; i++)
        {
            double x = s[i];
            hp = 0.995 * (hp + x - prev); prev = x;           // low cut ~35 Hz
            double y = hp * gain;
            VL[i0 + i] += (float)y; VR[i0 + i] += (float)y;
            Voice[i0 + i] += (float)Math.Abs(y);
            RevIn[i0 + i] += (float)(y * room);
        }
    }

    // ---------- bed layers ----------
    // Sub drone: sine + soft 2nd harmonic, slow breathing.
    public void Drone(double t0, double t1, double midi, double amp, double fadeIn, double fadeOut)
    {
        double f = Hz(midi), ph = 0, ph2 = 0;
        for (int i = I(t0); i < I(t1); i++)
        {
            double t = i / (double)SR;
            double e = Env(t, t0, t1, fadeIn, fadeOut) * (0.85 + 0.15 * Math.Sin(t * 0.35 * 2 * Math.PI));
            ph += f / SR; ph2 += f * 2.003 / SR;
            double y = (Math.Sin(2 * Math.PI * ph) + 0.25 * Math.Sin(2 * Math.PI * ph2)) * amp * e;
            BL[i] += (float)y; BR[i] += (float)y;
        }
    }

    // Pad chord: 3 detuned saws per note, one-pole lowpass with slow cutoff LFO, stereo spread.
    public void Pad(double t0, double t1, int[] notes, double amp, double bright, double fadeIn, double fadeOut)
    {
        int nv = notes.Length;
        for (int v = 0; v < nv; v++)
        {
            double pan = nv == 1 ? 0 : -0.7 + 1.4 * v / (nv - 1);
            double gl = Math.Sqrt(0.5 * (1 - pan)), gr = Math.Sqrt(0.5 * (1 + pan));
            double[] det = { -0.11, 0.0, 0.12 };
            double[] ph = { rnd.NextDouble(), rnd.NextDouble(), rnd.NextDouble() };
            double f = Hz(notes[v]);
            double lp1 = 0, lp2 = 0;
            double lfoPh = rnd.NextDouble() * 6.28;
            for (int i = I(t0); i < I(t1); i++)
            {
                double t = i / (double)SR;
                double x = 0;
                for (int d = 0; d < 3; d++)
                {
                    ph[d] += f * Math.Pow(2, det[d] / 12.0) / SR; ph[d] -= Math.Floor(ph[d]);
                    x += 2 * ph[d] - 1;
                }
                x /= 3;
                double cut = (300 + 1800 * bright) * (0.7 + 0.3 * Math.Sin(lfoPh + t * 0.18 * 2 * Math.PI)) * (0.6 + 0.4 * Env(t, t0, t1, fadeIn * 1.5, 0));
                double a = 1 - Math.Exp(-2 * Math.PI * cut / SR);
                lp1 += a * (x - lp1); lp2 += a * (lp1 - lp2);
                double y = lp2 * amp * Env(t, t0, t1, fadeIn, fadeOut) / Math.Sqrt(nv);
                BL[i] += (float)(y * gl); BR[i] += (float)(y * gr);
                RevIn[i] += (float)(y * 0.35);
            }
        }
    }

    // High shimmer: soft sine partials from a scale, each swelling in and out slowly.
    public void Shimmer(double t0, double t1, int[] scale, double amp, double density)
    {
        double t = t0;
        while (t < t1)
        {
            double len = 3 + rnd.NextDouble() * 4;
            int note = scale[rnd.Next(scale.Length)] + 24;
            double pan = rnd.NextDouble() * 1.6 - 0.8;
            double gl = Math.Sqrt(0.5 * (1 - pan)), gr = Math.Sqrt(0.5 * (1 + pan));
            double f = Hz(note), ph = 0, s = t, e = Math.Min(t1, t + len);
            for (int i = I(s); i < I(e); i++)
            {
                double tt = i / (double)SR;
                double env = Math.Sin(Math.PI * (tt - s) / (e - s)); env *= env;
                ph += f * (1 + 0.002 * Math.Sin(tt * 5)) / SR;
                double y = Math.Sin(2 * Math.PI * ph) * amp * env;
                BL[i] += (float)(y * gl); BR[i] += (float)(y * gr); RevIn[i] += (float)(y * 0.8);
            }
            t += (1.2 + rnd.NextDouble() * 2.0) / density;
        }
    }

    // Star sparkle: short bell plinks (inharmonic partials, fast decay), into reverb. Bed bus.
    public void Sparkles(double t0, double t1, int[] scale, double amp, double perSec)
    {
        double t = t0 + rnd.NextDouble() / perSec;
        while (t < t1)
        {
            Bell(t, scale[rnd.Next(scale.Length)] + 36, amp * (0.5 + 0.5 * rnd.NextDouble()), 1.4, rnd.NextDouble() * 1.6 - 0.8, false);
            t += (0.4 + rnd.NextDouble() * 1.2) / perSec;
        }
    }

    // ---------- fx ----------
    public void Bell(double t, double midi, double amp, double decay, double pan, bool fxBus)
    {
        double f = Hz(midi);
        double[] ratio = { 1, 2.756, 5.404, 8.933 };
        double[] g = { 1, 0.45, 0.22, 0.1 };
        double gl = Math.Sqrt(0.5 * (1 - pan)), gr = Math.Sqrt(0.5 * (1 + pan));
        int i0 = I(t), i1 = I(t + decay * 3);
        var L = fxBus ? FL : BL; var R = fxBus ? FR : BR;
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR, y = 0;
            for (int k = 0; k < 4; k++) y += g[k] * Math.Sin(2 * Math.PI * f * ratio[k] * tt) * Math.Exp(-tt * (1 + k * 1.5) / decay);
            y *= amp * Math.Min(1, tt * 400);
            L[i] += (float)(y * gl); R[i] += (float)(y * gr); RevIn[i] += (float)(y * 0.9);
        }
    }

    // Cinematic boom: pitch-dropping sine + lowpassed noise burst.
    public void Boom(double t, double amp)
    {
        int i0 = I(t), i1 = I(t + 4.0);
        double ph = 0, lp = 0;
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR;
            double f = 32 + 48 * Math.Exp(-tt * 6);
            ph += f / SR;
            double body = Math.Sin(2 * Math.PI * ph) * Math.Exp(-tt * 1.1);
            double n = rnd.NextDouble() * 2 - 1;
            lp += 0.04 * (n - lp);
            double noise = lp * 3.0 * Math.Exp(-tt * 5);
            double y = Math.Tanh((body * 1.3 + noise) * 1.2) * amp * Math.Min(1, tt * 300);
            FL[i] += (float)y; FR[i] += (float)y; RevIn[i] += (float)(y * 0.25);
        }
    }

    // Soft text-slam hit: short thump + click.
    public void Hit(double t, double amp)
    {
        int i0 = I(t), i1 = I(t + 0.9);
        double ph = 0, lp = 0;
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR;
            ph += (55 + 90 * Math.Exp(-tt * 25)) / SR;
            double n = rnd.NextDouble() * 2 - 1; lp += 0.25 * (n - lp);
            double y = (Math.Sin(2 * Math.PI * ph) * Math.Exp(-tt * 5) + lp * 0.6 * Math.Exp(-tt * 40)) * amp * Math.Min(1, tt * 500);
            FL[i] += (float)y; FR[i] += (float)y; RevIn[i] += (float)(y * 0.3);
        }
    }

    // Riser ending exactly at tEnd: filtered noise sweeping up + rising tone.
    public void Riser(double tEnd, double len, double amp)
    {
        int i0 = I(tEnd - len), i1 = I(tEnd);
        double lp = 0, ph = 0;
        for (int i = i0; i < i1; i++)
        {
            double p = (i - i0) / (double)(i1 - i0);
            double cut = 200 + 7000 * p * p;
            double a = 1 - Math.Exp(-2 * Math.PI * cut / SR);
            double n = rnd.NextDouble() * 2 - 1; lp += a * (n - lp);
            ph += (110 + 330 * p * p) / SR;
            double y = (lp * 0.8 + Math.Sin(2 * Math.PI * ph) * 0.25) * amp * p * p;
            double pan = Math.Sin(p * 9) * 0.3;
            FL[i] += (float)(y * (1 - pan)); FR[i] += (float)(y * (1 + pan)); RevIn[i] += (float)(y * 0.4);
        }
    }

    // Whoosh centered on t: band-swept noise, pans left to right.
    public void Whoosh(double t, double len, double amp)
    {
        int i0 = I(t - len / 2), i1 = I(t + len / 2);
        double lp = 0, hp = 0, prev = 0;
        for (int i = i0; i < i1; i++)
        {
            double p = (i - i0) / (double)Math.Max(1, i1 - i0);
            double env = Math.Sin(Math.PI * p); env = Math.Pow(env, 1.5);
            double cut = 400 + 3500 * env;
            double a = 1 - Math.Exp(-2 * Math.PI * cut / SR);
            double n = rnd.NextDouble() * 2 - 1; lp += a * (n - lp);
            hp = 0.97 * (hp + lp - prev); prev = lp;
            double y = hp * amp * env * 2.0;
            double pan = -0.8 + 1.6 * p;
            FL[i] += (float)(y * Math.Sqrt(0.5 * (1 - pan))); FR[i] += (float)(y * Math.Sqrt(0.5 * (1 + pan)));
        }
    }

    // UI tick (counter step)
    public void Tick(double t, double amp)
    {
        int i0 = I(t), i1 = I(t + 0.05);
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR;
            double y = Math.Sin(2 * Math.PI * 2400 * tt) * Math.Exp(-tt * 140) * amp + (rnd.NextDouble() * 2 - 1) * Math.Exp(-tt * 400) * amp * 0.3;
            FL[i] += (float)y; FR[i] += (float)y;
        }
    }
    // Bright "stat" ding
    public void Ding(double t, double amp) { Bell(t, 88, amp, 0.9, 0.15, true); Bell(t + 0.004, 95, amp * 0.5, 0.6, -0.15, true); }
    // Soft pop/blip for labels appearing
    public void Pop(double t, double amp)
    {
        int i0 = I(t), i1 = I(t + 0.14); double ph = 0;
        double pan = rnd.NextDouble() * 0.8 - 0.4;
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR;
            ph += (520 + 900 * Math.Min(1, tt * 25)) / SR;
            double y = Math.Sin(2 * Math.PI * ph) * Math.Exp(-tt * 30) * amp * Math.Min(1, tt * 800);
            FL[i] += (float)(y * (1 - pan)); FR[i] += (float)(y * (1 + pan)); RevIn[i] += (float)(y * 0.3);
        }
    }
    // Digital glitch: stuttered, bit-crushed noise and tone bursts
    public void Glitch(double t, double amp)
    {
        var r = new Random((int)(t * 1000));
        for (int k = 0; k < 7; k++)
        {
            double s = t + k * 0.045 + r.NextDouble() * 0.02, len = 0.02 + r.NextDouble() * 0.03;
            double f = 200 + r.NextDouble() * 1800; int hold = 4 + r.Next(30); double last = 0;
            int i0 = I(s), i1 = I(s + len);
            for (int i = i0; i < i1; i++)
            {
                if ((i - i0) % hold == 0) last = (r.NextDouble() * 2 - 1) * 0.6 + Math.Sign(Math.Sin(2 * Math.PI * f * (i - i0) / SR)) * 0.4;
                double y = last * amp * (1 - k / 9.0);
                FL[i] += (float)(y * (k % 2 == 0 ? 1 : 0.4)); FR[i] += (float)(y * (k % 2 == 0 ? 0.4 : 1));
            }
        }
    }
    // Sub drop: long falling sine for dramatic drops
    public void SubDrop(double t, double amp)
    {
        int i0 = I(t), i1 = I(t + 2.2); double ph = 0;
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR;
            ph += (25 + 60 * Math.Exp(-tt * 2.2)) / SR;
            double y = Math.Sin(2 * Math.PI * ph) * Math.Exp(-tt * 1.4) * amp * Math.Min(1, tt * 60);
            FL[i] += (float)y; FR[i] += (float)y;
        }
    }
    // Cinematic low tom / taiko-ish drum
    public void Tom(double t, double amp, double pitch = 70)
    {
        int i0 = I(t), i1 = I(t + 0.9); double ph = 0, lp = 0;
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR;
            ph += (pitch * (1 + 0.8 * Math.Exp(-tt * 18))) / SR;
            double n = rnd.NextDouble() * 2 - 1; lp += 0.08 * (n - lp);
            double y = (Math.Sin(2 * Math.PI * ph) * Math.Exp(-tt * 5.5) + lp * 2.0 * Math.Exp(-tt * 22)) * amp * Math.Min(1, tt * 600);
            y = Math.Tanh(y * 1.4);
            FL[i] += (float)y; FR[i] += (float)y; RevIn[i] += (float)(y * 0.35);
        }
    }
    // Percussion bed: toms on a slow cinematic pattern (bed bus so it ducks under the voice).
    public void Drums(double t0, double t1, double bpm, double amp, double fadeIn)
    {
        double beat = 60.0 / bpm; int k = 0;
        int[] pat = { 1, 0, 0, 1, 0, 1, 0, 0 };   // 8 eighth-notes per bar
        for (double t = t0; t < t1; t += beat / 2, k++)
        {
            if (pat[k % 8] == 0) continue;
            double e = Env(t, t0, t1 + 0.01, fadeIn, 1.5) * (k % 8 == 0 ? 1.0 : 0.7);
            int i0 = I(t), i1 = I(t + 0.8); double ph = 0;
            for (int i = i0; i < i1; i++)
            {
                double tt = (i - i0) / (double)SR;
                ph += (62 * (1 + 0.7 * Math.Exp(-tt * 16))) / SR;
                double y = Math.Tanh(Math.Sin(2 * Math.PI * ph) * Math.Exp(-tt * 6) * 1.3) * amp * e * Math.Min(1, tt * 500);
                BL[i] += (float)y; BR[i] += (float)y;
            }
        }
    }

    // Sonar ping: pure tone with long decay plus two echoes (fx bus, into reverb)
    public void Sonar(double t, double amp)
    {
        for (int e = 0; e < 3; e++)
        {
            double s = t + e * 0.55, a = amp * Math.Pow(0.35, e);
            int i0 = I(s), i1 = I(s + 2.5);
            double pan = e == 0 ? 0 : (e == 1 ? -0.5 : 0.5);
            for (int i = i0; i < i1; i++)
            {
                double tt = (i - i0) / (double)SR;
                double y = Math.Sin(2 * Math.PI * 1480 * tt) * Math.Exp(-tt * 2.6) * a * Math.Min(1, tt * 300);
                FL[i] += (float)(y * (1 - pan)); FR[i] += (float)(y * (1 + pan)); RevIn[i] += (float)(y * 1.2);
            }
        }
    }
    // Ice creak: slow resonant groan made of filtered noise with a wobbling pitch
    public void Creak(double t, double amp)
    {
        // The resonator has very high gain at low frequencies, so render it first and normalise its peak
        // (unnormalised it came out far louder than the narration).
        int i0 = I(t), i1 = I(t + 1.8); double b1 = 0, b2 = 0;
        var buf = new double[Math.Max(0, i1 - i0)]; double pk = 1e-9;
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR, u = tt / 1.8;
            double f = 140 + 90 * Math.Sin(tt * 6) + 60 * u;
            double w = 2 * Math.PI * f / SR, q = 0.985;
            double n = (rnd.NextDouble() * 2 - 1) * (0.6 + 0.4 * Math.Sin(tt * 37));
            double y0 = n + 2 * q * Math.Cos(w) * b1 - q * q * b2; b2 = b1; b1 = y0;
            buf[i - i0] = y0 * Math.Sin(Math.PI * u); pk = Math.Max(pk, Math.Abs(buf[i - i0]));
        }
        for (int i = i0; i < i1; i++)
        {
            double y = buf[i - i0] / pk * 0.05 * amp;
            BL[i] += (float)y; BR[i] += (float)(y * 0.8); RevIn[i] += (float)(y * 0.5);   // bed bus, so it ducks under the voice
        }
    }
    // Distant whale-like moan: slow sine glide with vibrato and a soft harmonic (bed bus, heavy reverb)
    public void Moan(double t, double amp, double f0 = 210, double f1 = 120, double len = 3.2)
    {
        int i0 = I(t), i1 = I(t + len); double ph = 0;
        double pan = rnd.NextDouble() * 1.2 - 0.6;
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR, u = tt / len;
            double f = Mix2(f0, f1, Math.Sin(u * Math.PI * 0.5)) * (1 + 0.012 * Math.Sin(tt * 5.5));
            ph += f / SR;
            double env = Math.Pow(Math.Sin(Math.PI * u), 1.5);
            double y = (Math.Sin(2 * Math.PI * ph) + 0.3 * Math.Sin(4 * Math.PI * ph + 0.5)) * amp * env;
            BL[i] += (float)(y * (1 - pan)); BR[i] += (float)(y * (1 + pan)); RevIn[i] += (float)(y * 1.4);
        }
    }
    static double Mix2(double a, double b, double k) { return a + (b - a) * k; }

    // Slow heartbeat pulse (bed bus).
    public void Pulse(double t0, double t1, double bpm, double amp, double fadeIn)
    {
        double step = 60.0 / bpm;
        for (double t = t0; t < t1; t += step)
        {
            double e = Env(t, t0, t1 + 0.01, fadeIn, 0);
            int i0 = I(t), i1 = I(t + 0.6);
            double ph = 0;
            for (int i = i0; i < i1; i++)
            {
                double tt = (i - i0) / (double)SR;
                ph += (48 + 20 * Math.Exp(-tt * 30)) / SR;
                double y = Math.Sin(2 * Math.PI * ph) * Math.Exp(-tt * 7) * amp * e * Math.Min(1, tt * 200);
                BL[i] += (float)y; BR[i] += (float)y;
            }
        }
    }

    // Gate the bed: multiply bed bus by a gain ramp to `level` over [t0,t1] and back at t2 over `back` seconds.
    public void BedDip(double t0, double t1, double t2, double back, double level)
    {
        for (int i = I(t0); i < I(t2 + back); i++)
        {
            double t = i / (double)SR, g;
            if (t < t1) g = 1 - (1 - level) * Smooth((t - t0) / Math.Max(1e-3, t1 - t0));
            else if (t < t2) g = level;
            else g = level + (1 - level) * Smooth((t - t2) / Math.Max(1e-3, back));
            BL[i] *= (float)g; BR[i] *= (float)g;
        }
    }

    // ---------- render ----------
    static float[] Reverb(float[] x, int seed)
    {
        int[] combs = { 1557, 1617, 1491, 1422, 1277, 1356 };
        int[] aps = { 225, 556, 441 };
        var outp = new float[x.Length];
        for (int c = 0; c < combs.Length; c++)
        {
            int d = combs[c] * 2 + seed * 23;
            var buf = new float[d]; int p = 0; float lp = 0;
            for (int i = 0; i < x.Length; i++)
            {
                float y = buf[p];
                lp = y * 0.7f + lp * 0.3f;
                buf[p] = x[i] + lp * 0.88f;
                p = (p + 1) % d;
                outp[i] += y / combs.Length;
            }
        }
        foreach (int a0 in aps)
        {
            int d = a0 + seed * 7; var buf = new float[d]; int p = 0;
            for (int i = 0; i < x.Length; i++)
            {
                float b = buf[p]; float y = -outp[i] + b;
                buf[p] = outp[i] + b * 0.5f; p = (p + 1) % d; outp[i] = y;
            }
        }
        return outp;
    }

    // Underwater bubbles: short rising sine blips (fx bus); `count` bubbles spread over `len` seconds from t.
    public void Bubbles(double t, double len, int count, double amp)
    {
        var r = new Random((int)(t * 997) + count);
        for (int k = 0; k < count; k++)
        {
            double s = t + r.NextDouble() * len, f0 = 300 + r.NextDouble() * 700, bl = 0.03 + r.NextDouble() * 0.06, a = amp * (0.4 + 0.6 * r.NextDouble());
            double pan = r.NextDouble() * 1.4 - 0.7, ph = 0;
            int i0 = I(s), i1 = I(s + bl);
            for (int i = i0; i < i1; i++)
            {
                double tt = (i - i0) / (double)SR, u = tt / bl;
                ph += f0 * (1 + 1.8 * u) / SR;
                double y = Math.Sin(2 * Math.PI * ph) * Math.Sin(Math.PI * u) * a;
                FL[i] += (float)(y * (1 - pan)); FR[i] += (float)(y * (1 + pan)); RevIn[i] += (float)(y * 0.3);
            }
        }
    }
    // Helmet breathing: band-passed noise, inhale/exhale cycle (bed bus so it sits under the voice).
    public void Breath(double t0, double t1, double amp, double period)
    {
        double lp1 = 0, lp2 = 0;
        for (int i = I(t0); i < I(t1); i++)
        {
            double t = i / (double)SR, ph = ((t - t0) % period) / period;
            double env = ph < 0.35 ? Math.Sin(Math.PI * ph / 0.35) * 0.8 : ph < 0.45 ? 0 : ph < 0.9 ? Math.Sin(Math.PI * (ph - 0.45) / 0.45) : 0;
            env *= Env(t, t0, t1, 1.5, 1.5);
            double n = rnd.NextDouble() * 2 - 1;
            double cut = ph < 0.4 ? 0.08 : 0.05;
            lp1 += cut * (n - lp1); lp2 += 0.012 * (lp1 - lp2);
            double y = (lp1 - lp2) * env * amp * 6;
            BL[i] += (float)y; BR[i] += (float)y;
        }
    }
    // Surface wash: slow swelling low-passed noise (bed bus).
    public void Waves(double t0, double t1, double amp)
    {
        double lp = 0;
        for (int i = I(t0); i < I(t1); i++)
        {
            double t = i / (double)SR;
            double sw = 0.55 + 0.45 * Math.Sin(t * 2 * Math.PI / 4.3) * Math.Sin(t * 2 * Math.PI / 7.1 + 1);
            lp += 0.03 * ((rnd.NextDouble() * 2 - 1) - lp);
            double y = lp * sw * amp * 4 * Env(t, t0, t1, 0.8, 0.6);
            BL[i] += (float)y; BR[i] += (float)(y * 0.9);
        }
    }

    // Lub-dub heartbeat.
    public void Heart(double t, double amp)
    {
        for (int beat = 0; beat < 2; beat++)
        {
            double s = t + beat * 0.21, a = beat == 0 ? amp : amp * 0.7;
            int i0 = I(s), i1 = I(s + 0.4); double ph = 0;
            for (int i = i0; i < i1; i++)
            {
                double tt = (i - i0) / (double)SR;
                ph += (52 + 34 * Math.Exp(-tt * 28)) / SR;
                double y = Math.Tanh(Math.Sin(2 * Math.PI * ph) * 1.8) * Math.Exp(-tt * 11) * a * Math.Min(1, tt * 250);
                FL[i] += (float)y; FR[i] += (float)y; RevIn[i] += (float)(y * 0.12);
            }
        }
    }
    // Something very large: a slow, throaty low growl that travels from pan0 to pan1 (fx bus + reverb).
    public void Growl(double t, double len, double amp, double pan0, double pan1)
    {
        var r = new Random((int)(t * 1000) + 3);
        int i0 = I(t), i1 = I(t + len); double ph = 0, lp = 0, lp2 = 0;
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR, u = tt / len;
            double f = 46 - 14 * u + 3 * Math.Sin(tt * 9);
            ph += f / SR;
            lp += 0.02 * ((r.NextDouble() * 2 - 1) - lp); lp2 += 0.02 * (lp - lp2);
            double flutter = 0.65 + 0.35 * Math.Sin(tt * 2 * Math.PI * 17 + 2 * Math.Sin(tt * 3));
            double saw = 2 * (ph - Math.Floor(ph + 0.5));
            double y = (Math.Tanh(saw * 1.5) * 0.5 + Math.Sin(2 * Math.PI * ph * 2.01) * 0.25 + lp2 * 7) * flutter * Math.Pow(Math.Sin(Math.PI * u), 1.6) * amp;
            double pan = pan0 + (pan1 - pan0) * u;
            FL[i] += (float)(y * (1 - pan * 0.8)); FR[i] += (float)(y * (1 + pan * 0.8)); RevIn[i] += (float)(y * 0.7);
        }
    }
    // Water pressure: deep brown noise that swells between amp0 and amp1 (bed bus), wide stereo.
    public void Rumble(double t0, double t1, double amp0, double amp1)
    {
        var r = new Random(99); double a = 0, b = 0, c = 0, d = 0;
        for (int i = I(t0); i < I(t1); i++)
        {
            double t = i / (double)SR, k = (t - t0) / Math.Max(0.1, t1 - t0);
            a += 0.006 * ((r.NextDouble() * 2 - 1) - a); b += 0.006 * (a - b);
            c += 0.006 * ((r.NextDouble() * 2 - 1) - c); d += 0.006 * (c - d);
            double amp = (amp0 + (amp1 - amp0) * k) * Env(t, t0, t1, 1.0, 0.5) * 22;
            BL[i] += (float)(b * amp); BR[i] += (float)(d * amp);
        }
    }
    // Sharp woody click, like a sperm whale's, with a short echo tail.
    public void Click(double t, double amp, double pan)
    {
        for (int e = 0; e < 3; e++)
        {
            double s = t + e * 0.13, a = amp * Math.Pow(0.32, e);
            int i0 = I(s), i1 = I(s + 0.05);
            for (int i = i0; i < i1; i++)
            {
                double tt = (i - i0) / (double)SR;
                double y = (Math.Sin(2 * Math.PI * 900 * tt) + 0.6 * Math.Sin(2 * Math.PI * 2100 * tt)) * Math.Exp(-tt * 190) * a;
                double p = e == 0 ? pan : -pan;
                FL[i] += (float)(y * (1 - p)); FR[i] += (float)(y * (1 + p)); RevIn[i] += (float)(y * 0.6);
            }
        }
    }

    // Wet squelch: short bursts of low-passed noise with a sliding resonance.
    public void Squelch(double t, double amp)
    {
        var r = new Random((int)(t * 991));
        for (int b = 0; b < 4; b++)
        {
            double s = t + b * 0.07 + r.NextDouble() * 0.04, len = 0.07 + r.NextDouble() * 0.08, f0 = 160 + r.NextDouble() * 260, ph = 0, lp = 0, pan = r.NextDouble() * 0.8 - 0.4;
            int i0 = I(s), i1 = I(s + len);
            for (int i = i0; i < i1; i++)
            {
                double u = (i - i0) / (double)Math.Max(1, i1 - i0), env = Math.Pow(Math.Sin(Math.PI * u), 2);
                lp += 0.12 * ((r.NextDouble() * 2 - 1) - lp);
                ph += (f0 * (1 + 1.4 * u)) / SR;
                double y = (lp * 2.6 + Math.Sin(2 * Math.PI * ph) * 0.45) * env * amp * (1 - b * 0.18);
                FL[i] += (float)(y * (1 - pan)); FR[i] += (float)(y * (1 + pan)); RevIn[i] += (float)(y * 0.25);
            }
        }
    }
    // High, shaking string-like pair a semitone apart that swells toward t1 (bed bus): suspense.
    public void Tension(double t0, double t1, double midi, double amp)
    {
        if (t1 - t0 < 0.8) return;
        double f1 = Hz(midi), f2 = Hz(midi + 1), p1 = 0, p2 = 0, p3 = 0;
        for (int i = I(t0); i < I(t1); i++)
        {
            double t = i / (double)SR, u = (t - t0) / (t1 - t0);
            double e = Env(t, t0, t1, Math.Min(3.0, (t1 - t0) * 0.6), 0.35) * (0.45 + 0.55 * u);
            double trem = 0.62 + 0.38 * Math.Sin(2 * Math.PI * (6.5 + 3 * u) * t);
            p1 += f1 * (1 + 0.003 * Math.Sin(t * 31)) / SR; p2 += f2 * (1 + 0.003 * Math.Sin(t * 27 + 1)) / SR; p3 += f1 * 0.5 / SR;
            double a = Math.Sin(2 * Math.PI * p1) + 0.35 * Math.Sin(4 * Math.PI * p1), b = Math.Sin(2 * Math.PI * p2) + 0.35 * Math.Sin(4 * Math.PI * p2), c = Math.Sin(2 * Math.PI * p3);
            double l = (a + 0.5 * b + 0.4 * c) * amp * e * trem, r = (b + 0.5 * a + 0.4 * c) * amp * e * trem;
            BL[i] += (float)l; BR[i] += (float)r; RevIn[i] += (float)((l + r) * 0.4);
        }
    }

    // Many tiny hooked legs: irregular dry ticks that wander across the stereo field.
    public void Skitter(double t, double len, double amp)
    {
        var r = new Random((int)(t * 773) + 5);
        for (double q = t; q < t + len; q += 0.03 + r.NextDouble() * 0.07)
        {
            double pan = -0.7 + 1.4 * (q - t) / len, f = 1800 + r.NextDouble() * 2600, a = amp * (0.35 + 0.65 * r.NextDouble());
            int i0 = I(q), i1 = I(q + 0.018);
            for (int i = i0; i < i1; i++)
            {
                double tt = (i - i0) / (double)SR;
                double y = (Math.Sin(2 * Math.PI * f * tt) * 0.6 + (r.NextDouble() * 2 - 1) * 0.5) * Math.Exp(-tt * 380) * a;
                FL[i] += (float)(y * (1 - pan)); FR[i] += (float)(y * (1 + pan)); RevIn[i] += (float)(y * 0.4);
            }
        }
    }
    public void Splash(double t, double amp)
    {
        var r = new Random(71); double lp = 0, hp = 0, prev = 0;
        int i0 = I(t), i1 = I(t + 1.4);
        for (int i = i0; i < i1; i++)
        {
            double tt = (i - i0) / (double)SR;
            lp += 0.35 * ((r.NextDouble() * 2 - 1) - lp); hp = 0.96 * (hp + lp - prev); prev = lp;
            double y = hp * amp * 1.6 * Math.Min(1, tt * 90) * Math.Exp(-tt * 3.6);
            FL[i] += (float)y; FR[i] += (float)(y * 0.85); RevIn[i] += (float)(y * 0.35);
        }
        Bubbles(t + 0.2, 1.2, 24, amp * 0.12);
    }
    public void Wings(double t, double len, double amp)
    {
        for (double q = t; q < t + len; q += 0.24) Whoosh(q, 0.2, amp * (1 - (q - t) / (len * 1.3)));
    }

    public void Render(string outPath, double duckDb)
    {
        // voice envelope follower -> duck gain for bed
        var duck = new float[N];
        double env = 0, att = 1 - Math.Exp(-1.0 / (0.02 * SR)), rel = 1 - Math.Exp(-1.0 / (0.45 * SR));
        double minG = Math.Pow(10, -duckDb / 20);
        for (int i = 0; i < N; i++)
        {
            double v = Math.Min(1, Voice[i] * 8);
            env += (v > env ? att : rel) * (v - env);
            duck[i] = (float)(1 - (1 - minG) * Math.Min(1, env * 1.5));
        }
        var rl = Reverb(RevIn, 0); var rr = Reverb(RevIn, 3);
        var L = new float[N]; var R = new float[N];
        float peak = 0;
        for (int i = 0; i < N; i++)
        {
            // sound effects also duck (less than the bed) while the narrator speaks, so they never cover the voice
            double ev = (1 - duck[i]) / Math.Max(1e-6, 1 - minG);
            double fxd = 1 - (1 - Math.Pow(10, -FxDuckDb / 20)) * ev;
            double l = BL[i] * duck[i] + FL[i] * fxd + VL[i] + rl[i] * 0.55 * (0.4 + 0.6 * duck[i]);
            double r = BR[i] * duck[i] + FR[i] * fxd + VR[i] + rr[i] * 0.55 * (0.4 + 0.6 * duck[i]);
            L[i] = (float)l; R[i] = (float)r;
            peak = Math.Max(peak, Math.Max(Math.Abs(L[i]), Math.Abs(R[i])));
        }
        // Loudness: set narration RMS (while speaking) to about -19 dBFS, then a peak limiter catches booms.
        double vs = 0; long vc = 0;
        for (int i = 0; i < N; i++) if (Math.Abs(VL[i]) > 1e-4) { vs += VL[i] * VL[i]; vc++; }
        double vrms = vc > 0 ? Math.Sqrt(vs / vc) : 0.1;
        double norm = Math.Pow(10, -19.0 / 20) / vrms;
        double lg = 1, lrel = 1 - Math.Exp(-1.0 / (0.25 * SR)), ceil = 0.89;
        int la = SR / 200;                                   // 5 ms look-ahead
        var gl = new float[N];
        for (int i = 0; i < N; i++)
        {
            double pk = 0;
            for (int j = i; j < Math.Min(N, i + la); j += 8) pk = Math.Max(pk, Math.Max(Math.Abs(L[j]), Math.Abs(R[j])) * norm);
            double target = pk > ceil ? ceil / pk : 1;
            lg = target < lg ? target : lg + lrel * (target - lg);
            gl[i] = (float)lg;
        }
        for (int i = 0; i < N; i++) { L[i] *= gl[i]; R[i] *= gl[i]; }
        using (var fs = File.Create(outPath))
        using (var bw = new BinaryWriter(fs))
        {
            int dataLen = N * 4;
            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); bw.Write(36 + dataLen);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); bw.Write(16); bw.Write((short)1); bw.Write((short)2);
            bw.Write(SR); bw.Write(SR * 4); bw.Write((short)4); bw.Write((short)16);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("data")); bw.Write(dataLen);
            for (int i = 0; i < N; i++)
            {
                double l = Math.Tanh(L[i] * norm * 1.05), r = Math.Tanh(R[i] * norm * 1.05);
                bw.Write((short)(l * 32000)); bw.Write((short)(r * 32000));
            }
        }
    }
}
