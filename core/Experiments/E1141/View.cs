using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// The game's fair-weather clouds drawn from an eye over the curved sea, marched as the sky shader marches them (its step by distance, its longer stride through empty air, its 220 steps at most) and lit by its sun, sky and haze sums with plain colours in place of the air's: to lay two cloud bases side by side, and to count what each march costs.
public sealed class View
{
    public const float Fov = 60f, UpTo = 5450f, FarBand = 60000f;
    const int Most = 220, EmptyBefore = 4, FarStrides = 10;

    public readonly int width, height;
    public readonly Vector3[] colour;
    public readonly float[] cover;
    public float steps, ranOut;

    View(int width, int height)
    {
        this.width = width;
        this.height = height;
        colour = new Vector3[width * height];
        cover = new float[width * height];
    }

    public static float Radius => PaceSettings.Default[WorldRadius.Km] * 1000f;

    public static View Draw(CloudTrial clouds, float eye, float hour, float humidity, float overcast, float yaw, float pitch, int width, int height)
    {
        var v = new View(width, height);
        var sun = Sky.SunDirection(hour, Sky.DefaultLatitude);
        var sunlight = new Vector3(1f, Mathf.Lerp(0.72f, 0.96f, sun.y), Mathf.Lerp(0.42f, 0.90f, sun.y)) * Mathf.Lerp(1.6f, 2.4f, sun.y);
        float tan = Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad), y0 = yaw * Mathf.Deg2Rad, p0 = pitch * Mathf.Deg2Rad;
        Vector3 ahead = new(Mathf.Sin(y0) * Mathf.Cos(p0), Mathf.Sin(p0), Mathf.Cos(y0) * Mathf.Cos(p0)), right = new(Mathf.Cos(y0), 0f, -Mathf.Sin(y0)), up = Vector3.Cross(ahead, right);
        long all = 0;
        int rays = 0, out220 = 0;
        Parallel.For(0, height, y =>
        {
            long mine = 0;
            int n = 0, spent = 0;
            for (int x = 0; x < width; x++)
            {
                float u = (x + 0.5f - width * 0.5f) / (height * 0.5f) * tan, w = (height * 0.5f - (y + 0.5f)) / (height * 0.5f) * tan;
                var d = (ahead + right * u + up * w).normalized;
                int k = y * width + x;
                float dip = Mathf.Sqrt(2f * eye / Radius);
                if (d.y < -dip)
                {
                    v.colour[k] = Vector3.Lerp(new Vector3(0.05f, 0.13f, 0.20f), Clear(0f) * 0.6f, Mathf.Exp((d.y + dip) * 14f));
                    continue;
                }
                n++;
                v.colour[k] = Ray(clouds, eye, d, sun, sunlight, humidity, overcast, ref mine, ref spent, out v.cover[k]);
            }
            Interlocked.Add(ref all, mine);
            Interlocked.Add(ref rays, n);
            Interlocked.Add(ref out220, spent);
        });
        v.steps = all / (float)Mathf.Max(rays, 1);
        v.ranOut = out220 / (float)Mathf.Max(rays, 1);
        return v;
    }

    public static Vector3 Clear(float e) => Vector3.Lerp(new Vector3(0.66f, 0.77f, 0.88f), new Vector3(0.14f, 0.30f, 0.66f), 1f - Mathf.Exp(-Mathf.Max(e, 0f) / 0.28f));

    static float Reach(float eye, float up, float height)
    {
        float r = Radius + eye, b = up * r, c = (eye - height) * (2f * Radius + eye + height);
        return -b + Mathf.Sqrt(Mathf.Max(b * b - c, 0f));
    }

    static Vector3 Ray(CloudTrial clouds, float eye, Vector3 d, Vector3 sun, Vector3 sunlight, float humidity, float overcast, ref long steps, ref int spent, out float covered)
    {
        var behind = Clear(Mathf.Asin(Mathf.Clamp01(d.y)));
        float start = Reach(eye, d.y, clouds.cloudBase), end = Reach(eye, d.y, UpTo);
        float mu = Vector3.Dot(d, sun), phase = Mathf.Lerp(Phase(mu, -0.15f), Phase(mu, 0.7f), 0.45f);
        Vector3 top = new(0.42f, 0.55f, 0.75f), bottom = new(0.30f, 0.38f, 0.48f);
        bool band = start >= FarBand;
        float farFrom = Mathf.Max(start, FarBand), farStride = Mathf.Max(end - farFrom, 0f) / FarStrides, ds = Mathf.Clamp(25f + start * 0.006f, 25f, 400f), t = band ? farFrom + 0.5f * farStride : start + 0.5f * ds;
        float through = 1f, weighted = 0f, weight = 0f;
        var light = Vector3.zero;
        int empty = 0, i = 0;
        for (; i < Most; i++)
        {
            if (!band && t > FarBand && end > FarBand)
            {
                band = true;
                t = farFrom + 0.5f * farStride;
            }
            if (t > end || through < 0.01f) break;
            steps++;
            ds = band ? farStride : Mathf.Clamp(25f + t * 0.006f, 25f, 400f);
            float stride = !band && empty >= EmptyBefore ? Mathf.Max(ds, Mathf.Min(ds * 2.5f, 250f)) : ds, flat2 = t * t * (1f - d.y * d.y);
            var p = new Vector3(d.x * t, eye + d.y * t + flat2 / (2f * Radius), d.z * t);
            float dens = clouds.Density(p, t, humidity, overcast, out float local);
            if (dens > 0.001f && stride > ds)
            {
                t -= stride - ds;
                empty = 0;
                continue;
            }
            if (dens <= 0.001f)
            {
                t += stride;
                empty++;
                continue;
            }
            empty = 0;
            float od = 0f, along = 60f, step = 80f;
            for (int k = 0; k < 4; k++)
            {
                od += clouds.Density(p + sun * along, -1f, humidity, overcast, out _) * CloudTrial.Thick * step;
                step *= 1.8f;
                along += step;
            }
            float lit = Mathf.Max(Mathf.Exp(-od), 0.65f * Mathf.Exp(-0.22f * od)) * phase;
            var c = sunlight * lit + Vector3.Lerp(bottom, top, Mathf.Clamp01(local * 1.2f)) * (0.45f + 0.55f * Mathf.Exp(-0.04f * od));
            float taken = 1f - Mathf.Exp(-dens * CloudTrial.Thick * ds);
            light += c * (through * taken);
            weighted += through * taken * t;
            weight += through * taken;
            through *= 1f - taken;
            t += ds;
        }
        if (i == Most) spent++;
        covered = 1f - through;
        if (weight <= 0f) return behind;
        float haze = Mathf.SmoothStep(0f, 1f, (weighted / weight - 12000f) / 46000f) * 0.92f;
        return Vector3.Lerp(light, behind * covered, haze) + behind * through;
    }

    static float Phase(float mu, float g) => (1f - g * g) / Mathf.Pow(Mathf.Max(1f + g * g - 2f * g * mu, 1e-4f), 1.5f) * 0.55f;

    public void Into(Png png, int x0, int y0)
    {
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var c = colour[y * width + x];
                png.Set(x0 + x, y0 + y, Tone(c.x), Tone(c.y), Tone(c.z));
            }
    }

    static byte Tone(float v)
    {
        v = v < 0.6f ? v : 0.6f + 0.4f * (1f - Mathf.Exp(-(v - 0.6f) / 0.4f));
        return (byte)Mathf.Clamp(Mathf.RoundToInt(255f * Mathf.Pow(Mathf.Clamp01(v), 1f / 2.2f)), 0, 255);
    }
}
