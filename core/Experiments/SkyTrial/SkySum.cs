using System;
using UnityEngine;

// The clear sky's picture in plain sums for the sky experiments: Sky.shader's air, moon, stars' glow and high veil as SkyCommon.hlsl adds them up, with no cumulus, no cirrus streaks and the veil's own streaks at their mean, then the tone curve; the veil's sum can be handed in, so a trial is measured beside today's.
public static class SkySum
{
    public delegate Vector3 Veil(SkyLit s, Vector3 d, Vector3 sky, float high, float mid);

    static float Sat(float v) => Mathf.Clamp01(v);

    static float Step(float a, float b, float v)
    {
        float t = Sat((v - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b - a) * t;

    public static Vector3 View(float bearing, float up)
    {
        float b = bearing * Mathf.Deg2Rad, e = up * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(b) * Mathf.Cos(e), Mathf.Sin(e), Mathf.Cos(b) * Mathf.Cos(e));
    }

    static Vector3 UnderWhite(Vector3 c)
    {
        const float from = 0.8f, span = 0.2f;
        float most = Mathf.Max(c.x, Mathf.Max(c.y, c.z));
        return most <= from ? c : c * ((from + span * (1f - Mathf.Exp(-(most - from) / span))) / most);
    }

    static Vector3 Deepened(SkyLit s, Vector3 c)
    {
        if (s.deep.x <= 0f && s.deep.y <= 0f) return c;
        float t = Sat(SkyLit.Lum(c) / Mathf.Max(s.deepWhite, 1e-6f)), most = Mathf.Max(Mathf.Max(c.x, Mathf.Max(c.y, c.z)), 1e-6f);
        float dark = Mathf.Pow(t, s.deep.x), rich = s.deep.y * (1f - t);
        return new Vector3(c.x * dark * Mathf.Pow(Mathf.Max(c.x / most, 1e-4f), rich), c.y * dark * Mathf.Pow(Mathf.Max(c.y / most, 1e-4f), rich), c.z * dark * Mathf.Pow(Mathf.Max(c.z / most, 1e-4f), rich));
    }

    public static Vector3 Air(SkyLit s, Vector3 d)
    {
        var over = new Vector3(d.x, Mathf.Max(d.y, 0f), d.z).normalized;
        var col = UnderWhite(Deepened(s, SkyLit.Times(Atmosphere.Sky(over, s.light, SkyLit.Eye * 0.001f, 24) * s.exposure, s.sunColor)));
        float low = 1f - Sat(s.light.y / 0.1f), nu = Sat(Vector3.Dot(over, s.light));
        return SkyLit.Times(col, Lerp(Vector3.one, new Vector3(1f, 0.62f, 0.36f), low * nu * nu * nu * nu));
    }

    static Vector3 Glow(SkyLit s, Vector3 d) => s.nightGlow * ((1f - 0.5f * Sat(d.y)) * s.night);

    public static Vector3 SunAt(SkyLit s, float y) => SkyLit.Times(s.sunColor, Atmosphere.Transmittance(Atmosphere.Ground + y * 0.001f, s.light.y));

    static float Phase(float mu, float g) => (1f - g * g) / Mathf.Pow(Mathf.Max(1f + g * g - 2f * g * mu, 1e-4f), 1.5f);

    public static Vector3 White(SkyLit s, Vector3 d) => SunAt(s, 9000f) * (0.75f * (0.6f + 0.4f * Phase(Vector3.Dot(d, s.light), 0.5f))) + s.top * 0.5f;

    public static Vector3 GreyVeil(SkyLit s, Vector3 d, Vector3 sky, float mid)
    {
        if (mid <= 0.01f) return sky;
        float cover = Sat(mid * 1.15f);
        var grey = s.top * 0.525f + SunAt(s, 4500f) * (0.06f + 0.5f * Mathf.Pow(Sat(Vector3.Dot(d, s.light)), 24f));
        return Lerp(sky, grey, Mathf.Min(cover, 0.985f) * Step(0f, 0.03f, d.y));
    }

    public static Vector3 VeilToday(SkyLit s, Vector3 d, Vector3 sky, float high, float mid)
    {
        if (d.y < 0.005f) return sky;
        float fade = Step(0f, 0.03f, d.y);
        if (high > 0.01f)
        {
            sky = Lerp(sky, White(s, d), Sat(high * 0.85f * 0.5f) * fade);
            float angle = Vector3.Angle(d, s.light), past = Mathf.Max(angle - 22.5f, 0f);
            float ring = Mathf.Exp(-(angle - 22.5f) * (angle - 22.5f) / 1.21f) + (angle >= 22.5f ? 0.3f * Mathf.Exp(-past * past / 9f) : 0f);
            sky += SkyLit.Times(SunAt(s, 9000f), new Vector3(1f, 0.94f, 0.88f)) * (ring * high * (1f - mid) * 0.2f * fade);
        }
        return GreyVeil(s, d, sky, mid);
    }

    public static Vector3 VeilWithoutRing(SkyLit s, Vector3 d, Vector3 sky, float high, float mid)
    {
        if (d.y < 0.005f) return sky;
        if (high > 0.01f) sky = Lerp(sky, White(s, d), Sat(high * 0.85f * 0.5f) * Step(0f, 0.03f, d.y));
        return GreyVeil(s, d, sky, mid);
    }

    public static Vector3 Moon(SkyLit s, Vector3 d, out float cover, float ash = 0.012f, float flat = 0.88f)
    {
        cover = 0f;
        if (Vector3.Dot(d, s.moon) < Mathf.Cos(s.moonSize * 1.1f)) return Vector3.zero;
        var side = Vector3.Cross(s.moon, Vector3.up).normalized;
        var up = Vector3.Cross(side, s.moon);
        float x = Vector3.Dot(d, side) / Mathf.Sin(s.moonSize), y = Vector3.Dot(d, up) / Mathf.Sin(s.moonSize), rr = x * x + y * y;
        var n = side * x + up * y - s.moon * Mathf.Sqrt(Sat(1f - rr));
        float lit = Sat(Vector3.Dot(n, s.sun) * 4f);
        cover = Sat((1f - Mathf.Sqrt(rr)) * 14f);
        return s.moonLight * ((lit * flat + ash) * cover);
    }

    public static Vector3 Linear(SkyLit s, Vector3 d, Veil veil = null, bool moon = true, Func<SkyLit, Vector3, Vector3> ownMoon = null)
    {
        var sky = Air(s, d);
        if (s.night > 0.001f) sky += Glow(s, d);
        if (ownMoon != null) sky += ownMoon(s, d);
        else if (moon) sky += Moon(s, d, out _);
        return (veil ?? VeilToday)(s, d, sky, s.high, s.mid);
    }

    public static float Srgb(float v)
    {
        float c = Sat(v);
        return 255f * (c <= 0.0031308f ? c * 12.92f : 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f);
    }

    public static Vector3 Shown(Vector3 c)
    {
        c = Vector3.Max(c, Vector3.zero);
        float m = Mathf.Max(c.x, Mathf.Max(c.y, c.z));
        float held = ToneCurve.Held(m), white = ToneCurve.TowardWhite(m);
        var kept = m > 1e-5f ? c * (held / m) : c;
        kept = Lerp(kept, Vector3.one * held, white);
        return new Vector3(Srgb(kept.x), Srgb(kept.y), Srgb(kept.z));
    }

    public static void Draw(SkyLit s, Veil veil, float yaw, float pitch, float fov, int w, int h, string path)
    {
        var png = new Png(w, h);
        var forward = View(yaw, pitch);
        var right = View(yaw + 90f, 0f);
        var up = Vector3.Cross(forward, right);
        float tall = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), wide = tall * w / h;
        System.Threading.Tasks.Parallel.For(0, h, y =>
        {
            for (int x = 0; x < w; x++)
            {
                var d = (forward + right * (((x + 0.5f) / w * 2f - 1f) * wide) + up * ((1f - (y + 0.5f) / h * 2f) * tall)).normalized;
                var c = d.y < 0f ? Shown(s.horizon) : Shown(Linear(s, d, veil));
                png.Set(x, y, (byte)(c.x + 0.5f), (byte)(c.y + 0.5f), (byte)(c.z + 0.5f));
            }
        });
        png.Save(path);
    }

    public static float Grey(Vector3 shown) => SkyLit.Lum(shown);
}
