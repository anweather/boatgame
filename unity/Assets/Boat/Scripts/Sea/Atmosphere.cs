using UnityEngine;

// The air (after Hillaire 2020, "A Scalable and Production Ready Sky and Atmosphere Rendering
// Technique", and his MIT reference code): Earth's Rayleigh, Mie and ozone, a planet 6360 km across to a
// 100 km top. Two tables come out of it, made once (they depend only on the air, D2):
//   - transmittance: how much sunlight gets through the air to a height, at a sun angle (256 x 64);
//   - multiple scattering: the light scattered round and round, as seen from a height at a sun angle
//     (32 x 32), so the sky isn't too dark at dusk.
// The sky shader marches the sky per pixel with them; this marches it on the CPU too, for the horizon's
// colour (the haze, the fog), the sky's light on the clouds, and the sun's colour where you are (gold
// and dim at sunset). Units: km and 1/km.
public static class Atmosphere
{
    public const float Ground = 6360f, Top = 6460f;
    public static readonly Vector3 RayleighScattering = new(0.005802f, 0.013558f, 0.0331f);
    public const float RayleighHeight = 8f;
    public const float MieScattering = 0.003996f, MieExtinction = 0.00444f, MieHeight = 1.2f, MieG = 0.8f;
    public static readonly Vector3 OzoneAbsorption = new(0.00065f, 0.001881f, 0.000085f);

    public const int TransmittanceW = 256, TransmittanceH = 64, MultiW = 32, MultiH = 32;

    static Texture2D transmittanceTex, multiTex;
    static Vector3[] transmittance, multi;

    public static Texture2D TransmittanceTable { get { Make(); return transmittanceTex; } }
    public static Texture2D MultipleScatteringTable { get { Make(); return multiTex; } }

    // The air at a height (km): Rayleigh and Mie scattering, and extinction (scattering, Mie's
    // absorption, ozone's).
    static void Air(float h, out Vector3 rayleigh, out float mie, out Vector3 extinction)
    {
        float r = Mathf.Exp(-h / RayleighHeight), m = Mathf.Exp(-h / MieHeight);
        float ozone = Mathf.Max(0f, 1f - Mathf.Abs(h - 25f) / 15f);
        rayleigh = RayleighScattering * r;
        mie = MieScattering * m;
        extinction = rayleigh + Vector3.one * (MieExtinction * m) + OzoneAbsorption * ozone;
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

    static void Make()
    {
        if (transmittanceTex != null && multiTex != null) return;
        // Transmittance, in Bruneton's parametrisation (fine near the horizon).
        transmittance = new Vector3[TransmittanceW * TransmittanceH];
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
        transmittanceTex = Table("Atmosphere transmittance", TransmittanceW, TransmittanceH, transmittance);

        // Multiple scattering (Hillaire's eq. 5-10): second-order light from every direction, assumed
        // isotropic, summed as a geometric series.
        multi = new Vector3[MultiW * MultiH];
        const int dirs = 64, steps = 20;
        var sphere = new Vector3[dirs];
        for (int k = 0; k < dirs; k++)
        {
            // An even spread over the sphere (a Fibonacci lattice): fixed, no chance.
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
        multiTex = Table("Atmosphere multiple scattering", MultiW, MultiH, multi);
    }

    // Transmittance along a ray from r at mu for a distance d.
    static Vector3 March(float r, float mu, float d, int steps)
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

    /// <summary>Sunlight let through from the top of the air to a radius (km) at a sun cosine; none
    /// below the horizon.</summary>
    public static Vector3 Transmittance(float r, float mu)
    {
        if (transmittance == null) Make();
        if (ToGround(r, mu) > 0f) return Vector3.zero;
        float H = Mathf.Sqrt(Top * Top - Ground * Ground);
        float rho = Mathf.Sqrt(Mathf.Max(0f, r * r - Ground * Ground));
        float d = Mathf.Max(0f, ToSphere(r, mu, Top));
        float dmin = Top - r, dmax = rho + H;
        float u = Mathf.Clamp01((d - dmin) / Mathf.Max(dmax - dmin, 1e-4f)), v = Mathf.Clamp01(rho / H);
        return Sample(transmittance, TransmittanceW, TransmittanceH, u, v);
    }

    static Vector3 Multi(float r, float muS)
    {
        float u = Mathf.Clamp01(muS * 0.5f + 0.5f), v = Mathf.Clamp01((r - Ground) / (Top - Ground));
        return Sample(multi, MultiW, MultiH, u, v);
    }

    /// <summary>The sky's radiance in a direction, seen from a height (km), for sunlight of 1.</summary>
    public static Vector3 Sky(Vector3 view, Vector3 sun, float height = 0.001f, int steps = 32)
    {
        if (multi == null) Make();
        float r = Ground + Mathf.Max(height, 0.001f);
        float mu = view.y;
        float tg = ToGround(r, mu), tt = ToSphere(r, mu, Top);
        float length = tg > 0f ? tg : tt;
        if (length <= 0f) return Vector3.zero;
        float nu = Vector3.Dot(view, sun);
        float phaseR = 3f / (16f * Mathf.PI) * (1f + nu * nu);
        float g = MieG, g2 = g * g;
        float phaseM = 3f / (8f * Mathf.PI) * (1f - g2) * (1f + nu * nu) / ((2f + g2) * Mathf.Pow(1f + g2 - 2f * g * nu, 1.5f));
        Vector3 T = Vector3.one, L = Vector3.zero;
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
            var single = Mul(ray * phaseR + Vector3.one * (mie * phaseM), tSun);
            var multiple = Mul(ray + Vector3.one * mie, Multi(pr, muS));
            var step = Exp(-ext * dt);
            L += Mul(Mul(T, single + multiple), Div(Vector3.one - step, ext));
            T = Mul(T, step);
        }
        return L;
    }

    static Texture2D Table(string name, int w, int h, Vector3[] data)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBAHalf, false, true)
        {
            name = name,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.DontSave,
        };
        var px = new Color[data.Length];
        for (int i = 0; i < data.Length; i++) px[i] = new Color(data[i].x, data[i].y, data[i].z, 1f);
        tex.SetPixels(px);
        tex.Apply(false, false);
        return tex;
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
