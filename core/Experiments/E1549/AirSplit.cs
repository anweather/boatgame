using UnityEngine;

// Atmosphere.cs's air copied for experiment #1549, its march kept apart into the light scattered once by the gas (Rayleigh), once by the haze (Mie) and many times, with knobs to thin the haze, thicken the ozone and scale the many-times light, to find where the dusk sky's blue goes.
public sealed class AirSplit
{
    const float Ground = Atmosphere.Ground, Top = Atmosphere.Top;
    const int TransmittanceW = Atmosphere.TransmittanceW, TransmittanceH = Atmosphere.TransmittanceH, MultiW = Atmosphere.MultiW, MultiH = Atmosphere.MultiH;

    public struct Parts
    {
        public Vector3 gas, haze, many;
        public Vector3 All => gas + haze + many;
    }

    public readonly float haze, ozone;
    readonly Vector3[] transmittance = new Vector3[TransmittanceW * TransmittanceH], multi = new Vector3[MultiW * MultiH];

    public AirSplit(float haze = 1f, float ozone = 1f)
    {
        this.haze = haze;
        this.ozone = ozone;
        Make();
    }

    void Air(float h, out Vector3 rayleigh, out float mie, out Vector3 extinction)
    {
        float r = Mathf.Exp(-h / Atmosphere.RayleighHeight), m = Mathf.Exp(-h / Atmosphere.MieHeight) * haze;
        float o = Mathf.Max(0f, 1f - Mathf.Abs(h - 25f) / 15f) * ozone;
        rayleigh = Atmosphere.RayleighScattering * r;
        mie = Atmosphere.MieScattering * m;
        extinction = rayleigh + Vector3.one * (Atmosphere.MieExtinction * m) + Atmosphere.OzoneAbsorption * o;
    }

    static float ToSphere(float r, float mu, float radius)
    {
        float b = r * mu, c = r * r - radius * radius;
        float disc = b * b - c;
        return disc < 0f ? -1f : -b + Mathf.Sqrt(disc);
    }

    static float ToGround(float r, float mu)
    {
        if (mu >= 0f) return -1f;
        float b = r * mu, c = r * r - Ground * Ground;
        float disc = b * b - c;
        return disc < 0f ? -1f : -b - Mathf.Sqrt(disc);
    }

    void Make()
    {
        float H = Mathf.Sqrt(Top * Top - Ground * Ground);
        for (int j = 0; j < TransmittanceH; j++)
            for (int i = 0; i < TransmittanceW; i++)
            {
                float xr = (j + 0.5f) / TransmittanceH, xmu = (i + 0.5f) / TransmittanceW;
                float rho = H * xr, r = Mathf.Sqrt(rho * rho + Ground * Ground);
                float dmin = Top - r, dmax = rho + H, d = dmin + xmu * (dmax - dmin);
                float mu = d == 0f ? 1f : Mathf.Clamp((H * H - rho * rho - d * d) / (2f * r * d), -1f, 1f);
                transmittance[j * TransmittanceW + i] = March(r, mu, d, 40);
            }

        const int dirs = 64, steps = 20;
        var sphere = new Vector3[dirs];
        for (int k = 0; k < dirs; k++)
        {
            float y = 1f - (k + 0.5f) / dirs * 2f, rad = Mathf.Sqrt(1f - y * y), phi = k * 2.399963f;
            sphere[k] = new Vector3(Mathf.Cos(phi) * rad, y, Mathf.Sin(phi) * rad);
        }
        for (int j = 0; j < MultiH; j++)
            for (int i = 0; i < MultiW; i++)
            {
                float muS = (i + 0.5f) / MultiW * 2f - 1f;
                float r = Ground + (j + 0.5f) / MultiH * (Top - Ground);
                var sun = new Vector3(Mathf.Sqrt(Mathf.Max(0f, 1f - muS * muS)), muS, 0f);
                Vector3 second = Vector3.zero, fms = Vector3.zero;
                foreach (var v in sphere)
                {
                    float mu = v.y;
                    float tg = ToGround(r, mu), tt = ToSphere(r, mu, Top);
                    float length = tg > 0f ? tg : tt;
                    if (length <= 0f) continue;
                    float dt = length / steps;
                    Vector3 T = Vector3.one, L = Vector3.zero, F = Vector3.zero;
                    for (int s = 0; s < steps; s++)
                    {
                        float t = (s + 0.5f) * dt;
                        var p = new Vector3(0f, r, 0f) + v * t;
                        float pr = p.magnitude, h = pr - Ground;
                        Air(h, out var ray, out float mie, out var ext);
                        var scat = ray + Vector3.one * mie;
                        var step = Exp(-ext * dt);
                        var tSun = Transmittance(pr, Vector3.Dot(p / pr, sun));
                        var integ = Div(Vector3.one - step, ext);
                        L += Mul(Mul(T, Mul(scat, tSun)), integ) * (1f / (4f * Mathf.PI));
                        F += Mul(Mul(T, scat), integ);
                        T = Mul(T, step);
                    }
                    second += L;
                    fms += F;
                }
                second /= dirs;
                fms /= dirs;
                multi[j * MultiW + i] = Div(second, Vector3.one - fms);
            }
    }

    Vector3 March(float r, float mu, float d, int steps)
    {
        Vector3 depth = Vector3.zero;
        float dt = d / steps;
        for (int s = 0; s < steps; s++)
        {
            float t = (s + 0.5f) * dt;
            float h = Mathf.Sqrt(r * r + t * t + 2f * r * mu * t) - Ground;
            Air(h, out _, out _, out var ext);
            depth += ext * dt;
        }
        return Exp(-depth);
    }

    public Vector3 Transmittance(float r, float mu)
    {
        if (ToGround(r, mu) > 0f) return Vector3.zero;
        float H = Mathf.Sqrt(Top * Top - Ground * Ground);
        float rho = Mathf.Sqrt(Mathf.Max(0f, r * r - Ground * Ground));
        float d = Mathf.Max(0f, ToSphere(r, mu, Top));
        float dmin = Top - r, dmax = rho + H;
        float u = Mathf.Clamp01((d - dmin) / Mathf.Max(dmax - dmin, 1e-4f)), v = Mathf.Clamp01(rho / H);
        return Sample(transmittance, TransmittanceW, TransmittanceH, u, v);
    }

    public Vector3 Multi(float r, float muS)
    {
        float u = Mathf.Clamp01(muS * 0.5f + 0.5f), v = Mathf.Clamp01((r - Ground) / (Top - Ground));
        return Sample(multi, MultiW, MultiH, u, v);
    }

    public Parts Sky(Vector3 view, Vector3 sun, float height, int steps)
    {
        var parts = new Parts();
        float r = Ground + Mathf.Max(height, 0.001f);
        float mu = view.y;
        float tg = ToGround(r, mu), tt = ToSphere(r, mu, Top);
        float length = tg > 0f ? tg : tt;
        if (length <= 0f) return parts;
        float nu = Vector3.Dot(view, sun);
        float phaseR = 3f / (16f * Mathf.PI) * (1f + nu * nu);
        float g = Atmosphere.MieG, g2 = g * g;
        float phaseM = 3f / (8f * Mathf.PI) * (1f - g2) * (1f + nu * nu) / ((2f + g2) * Mathf.Pow(1f + g2 - 2f * g * nu, 1.5f));
        Vector3 T = Vector3.one;
        float last = 0f;
        for (int s = 0; s < steps; s++)
        {
            float f = (s + 1f) / steps, t = length * f * f, dt = t - last;
            float tm = last + dt * 0.5f;
            last = t;
            var p = new Vector3(0f, r, 0f) + view * tm;
            float pr = p.magnitude;
            Air(pr - Ground, out var ray, out float mie, out var ext);
            float muS = Vector3.Dot(p / pr, sun);
            var tSun = Transmittance(pr, muS);
            var step = Exp(-ext * dt);
            var weight = Mul(T, Div(Vector3.one - step, ext));
            parts.gas += Mul(Mul(ray * phaseR, tSun), weight);
            parts.haze += Mul(Vector3.one * (mie * phaseM), Mul(tSun, weight));
            parts.many += Mul(Mul(ray + Vector3.one * mie, Multi(pr, muS)), weight);
            T = Mul(T, step);
        }
        return parts;
    }

    static Vector3 Sample(Vector3[] data, int w, int h, float u, float v)
    {
        float x = Mathf.Clamp(u * w - 0.5f, 0f, w - 1f), y = Mathf.Clamp(v * h - 0.5f, 0f, h - 1f);
        int x0 = (int)x, y0 = (int)y, x1 = Mathf.Min(x0 + 1, w - 1), y1 = Mathf.Min(y0 + 1, h - 1);
        float fx = x - x0, fy = y - y0;
        var a = Vector3.Lerp(data[y0 * w + x0], data[y0 * w + x1], fx);
        var b = Vector3.Lerp(data[y1 * w + x0], data[y1 * w + x1], fx);
        return Vector3.Lerp(a, b, fy);
    }

    static Vector3 Exp(Vector3 v) => new(Mathf.Exp(v.x), Mathf.Exp(v.y), Mathf.Exp(v.z));
    static Vector3 Mul(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);
    static Vector3 Div(Vector3 a, Vector3 b) => new(a.x / Mathf.Max(b.x, 1e-6f), a.y / Mathf.Max(b.y, 1e-6f), a.z / Mathf.Max(b.z, 1e-6f));
}
