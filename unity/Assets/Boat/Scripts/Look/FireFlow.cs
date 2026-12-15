using UnityEngine;

// A fire as a 2D flow of hot gas (X37): stable fluids on a square grid (semi-Lagrangian advection, sharpened for the heat, fuel and soot by a MacCormack step; a pressure projection), fuel fed at the bed by the recipe and the seed, burnt into heat and soot, the heat lifting and cooling, the swirls kept up by vorticity confinement and stirred by a seeded climbing noise. Row 0 is the bottom, a wall; the top is open, the sides open with a calming band or, for a tiling fire, wrapped.
public sealed class FireFlow
{
    public readonly FireRecipe Recipe;
    public readonly int N;
    public float Time { get; private set; }

    public readonly float[] U, V, HeatField, SootField, FuelField;
    readonly float[] u2, v2, s2, back, into, stream, stirX, stirY, pressure, pressure2, divergence, curl;
    readonly float h;

    public FireFlow(FireRecipe recipe)
    {
        Recipe = recipe;
        N = recipe.Grid;
        h = 1f / N;
        int c = N * N;
        U = new float[c];
        V = new float[c];
        HeatField = new float[c];
        SootField = new float[c];
        FuelField = new float[c];
        u2 = new float[c];
        v2 = new float[c];
        s2 = new float[c];
        back = new float[c];
        stream = new float[(N + 1) * (N + 1)];
        stirX = new float[c];
        stirY = new float[c];
        into = new float[c];
        pressure = new float[c];
        pressure2 = new float[c];
        divergence = new float[c];
        curl = new float[c];
    }

    public void Step()
    {
        float dt = Recipe.StepSeconds;
        Feed(dt);
        Burn(dt);
        Push(dt);
        Advect(U, V, U, u2, dt);
        Advect(U, V, V, v2, dt);
        System.Array.Copy(u2, U, U.Length);
        System.Array.Copy(v2, V, V.Length);
        Project(dt);
        AdvectInPlace(HeatField, dt);
        AdvectInPlace(SootField, dt);
        AdvectInPlace(FuelField, dt);
        Time += dt;
    }

    public void Frame()
    {
        Stir();
        for (int i = 0; i < Recipe.StepsPerFrame; i++) Step();
    }

    int Wrap(int x) => Recipe.Tiles ? (x % N + N) % N : Mathf.Clamp(x, 0, N - 1);

    float Noise(float x, float t, int salt, int period)
    {
        int ix = Mathf.FloorToInt(x), it = Mathf.FloorToInt(t);
        float fx = x - ix, ft = t - it;
        float a = Lattice(ix, it, period, salt), b = Lattice(ix + 1, it, period, salt);
        float c = Lattice(ix, it + 1, period, salt), d = Lattice(ix + 1, it + 1, period, salt);
        fx = fx * fx * (3f - 2f * fx);
        ft = ft * ft * (3f - 2f * ft);
        return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), ft);
    }

    float Lattice(int ix, int it, int period, int salt)
    {
        if (period > 0) ix = (ix % period + period) % period;
        return Seeded.Unit(Recipe.Seed, ix + 4096 * salt, it, salt);
    }

    static float Smooth(float from, float to, float x)
    {
        float t = Mathf.Clamp((x - from) / (to - from), 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    public float BedAt(float x)
    {
        var r = Recipe;
        float half = r.BedWidth * 0.5f;
        float edge;
        if (r.Tiles) edge = 1f;
        else
        {
            float d = Mathf.Abs(x - r.BedCentre);
            edge = 1f - Smooth(half * (1f - r.BedSoft), half, d);
        }
        if (edge <= 0f) return 0f;
        float lx = r.Tiles ? x * Mathf.Max(1, Mathf.RoundToInt(r.Licks)) : (x - r.BedCentre + half) / Mathf.Max(1e-4f, r.BedWidth) * r.Licks;
        float t = Time * r.LickRate;
        int period = r.Tiles ? Mathf.Max(1, Mathf.RoundToInt(r.Licks)) : 0;
        float n = 0.65f * Noise(lx, t, 1, period) + 0.35f * Noise(lx * 2f, t * 1.7f, 2, period * 2);
        float licks = Mathf.Clamp((n - 0.5f) * 2.2f + 0.5f, 0f, 1f);
        float shaped = 1f - r.LickDepth + r.LickDepth * licks * licks;
        return edge * shaped * r.PulseAt(Time);
    }

    void Feed(float dt)
    {
        var r = Recipe;
        int rows = Mathf.Max(2, Mathf.RoundToInt(r.BedHeight * N));
        int floor = Mathf.RoundToInt(r.BedFloor * N);
        for (int x = 0; x < N; x++)
        {
            float bed = BedAt((x + 0.5f) * h);
            if (bed <= 0f) continue;
            for (int y = floor; y < floor + rows && y < N; y++)
            {
                int i = y * N + x;
                float want = r.Fuel * bed;
                if (FuelField[i] < want) FuelField[i] = want;
                float rise = r.Rise * (0.6f + 0.4f * bed);
                if (V[i] < rise) V[i] = rise;
            }
        }
    }

    void Burn(float dt)
    {
        var r = Recipe;
        float take = 1f - Mathf.Exp(-r.Burn * dt);
        float fade = Mathf.Exp(-r.SootFade * dt);
        for (int i = 0; i < FuelField.Length; i++)
        {
            float burnt = FuelField[i] * take;
            FuelField[i] -= burnt;
            float heat = HeatField[i] + burnt * r.Heat;
            heat -= dt * (r.CoolFloor + r.Cool * heat + r.CoolHot * heat * heat * heat);
            HeatField[i] = heat > 0f ? heat : 0f;
            SootField[i] = (SootField[i] + burnt * r.Soot) * fade;
        }
    }

    void Stir()
    {
        var r = Recipe;
        int period = r.Tiles ? Mathf.Max(1, Mathf.RoundToInt(r.StirScale)) : 0;
        float t = Time * r.StirRate, climb = Time * r.StirClimb * r.StirScale;
        int m = N + 1;
        for (int y = 0; y <= N; y++)
            for (int x = 0; x <= N; x++)
            {
                float sx = x * h * r.StirScale, sy = y * h * r.StirScale - climb;
                stream[y * m + x] = Noise3(sx, sy, t, period) + 0.5f * Noise3(sx * 2f, sy * 2f + 5f, t * 1.6f, period * 2);
            }
        float a = r.Stir / r.StirScale * N;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int i = y * N + x, j = y * m + x;
                float dy = (stream[j + m] + stream[j + m + 1] - stream[j] - stream[j + 1]) * 0.5f;
                float dx = (stream[j + 1] + stream[j + m + 1] - stream[j] - stream[j + m]) * 0.5f;
                stirX[i] = a * dy;
                stirY[i] = -a * dx;
            }
    }

    float Noise3(float x, float y, float t, int period)
    {
        int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y), it = Mathf.FloorToInt(t);
        float fx = x - ix, fy = y - iy, ft = t - it;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        ft = ft * ft * (3f - 2f * ft);
        float c0 = Mathf.Lerp(Mathf.Lerp(Corner(ix, iy, it, period), Corner(ix + 1, iy, it, period), fx), Mathf.Lerp(Corner(ix, iy + 1, it, period), Corner(ix + 1, iy + 1, it, period), fx), fy);
        float c1 = Mathf.Lerp(Mathf.Lerp(Corner(ix, iy, it + 1, period), Corner(ix + 1, iy, it + 1, period), fx), Mathf.Lerp(Corner(ix, iy + 1, it + 1, period), Corner(ix + 1, iy + 1, it + 1, period), fx), fy);
        return Mathf.Lerp(c0, c1, ft);
    }

    float Corner(int ix, int iy, int it, int period)
    {
        if (period > 0) ix = (ix % period + period) % period;
        return Seeded.Unit(Recipe.Seed + 7919, ix, iy, it);
    }

    float Edge(int x)
    {
        if (Recipe.Tiles) return 1f;
        int band = N / 10, d = Mathf.Min(x, N - 1 - x);
        return d >= band ? 1f : 0.9f + 0.1f * d / band;
    }

    void Push(float dt)
    {
        var r = Recipe;
        for (int y = 1; y < N - 1; y++)
            for (int x = 0; x < N; x++)
            {
                int i = y * N + x;
                float dvdx = V[y * N + Wrap(x + 1)] - V[y * N + Wrap(x - 1)];
                float dudy = U[i + N] - U[i - N];
                curl[i] = (dvdx - dudy) * 0.5f / h;
            }
        float drag = Mathf.Exp(-r.Drag * dt);
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int i = y * N + x;
                float fx = 0f, fy = 0f;
                if (y >= 2 && y < N - 2)
                {
                    float gx = (Mathf.Abs(curl[y * N + Wrap(x + 1)]) - Mathf.Abs(curl[y * N + Wrap(x - 1)])) * 0.5f;
                    float gy = (Mathf.Abs(curl[i + N]) - Mathf.Abs(curl[i - N])) * 0.5f;
                    float len = Mathf.Sqrt(gx * gx + gy * gy) + 1e-6f;
                    float w = curl[i];
                    fx = r.Swirl * h * gy / len * w;
                    fy = -r.Swirl * h * gx / len * w;
                }
                float stir = Mathf.Min(1f, HeatField[i] * 3f + FuelField[i]);
                fx += stirX[i] * stir;
                fy += stirY[i] * stir + r.Lift * HeatField[i] - r.SootWeight * SootField[i];
                float calm = drag * Edge(x);
                U[i] = (U[i] + dt * fx) * calm;
                V[i] = (V[i] + dt * fy) * calm;
            }
    }

    float Sample(float[] f, float x, float y)
    {
        x -= 0.5f;
        y -= 0.5f;
        if (y < 0f) y = 0f;
        if (y > N - 1) y = N - 1;
        int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
        float fx = x - x0, fy = y - y0;
        int y1 = Mathf.Min(y0 + 1, N - 1);
        int xa = Wrap(x0), xb = Wrap(x0 + 1);
        if (!Recipe.Tiles && (x < 0f || x > N - 1))
        {
            xa = xb = Mathf.Clamp(Mathf.RoundToInt(x), 0, N - 1);
            fx = 0f;
        }
        float a = f[y0 * N + xa], b = f[y0 * N + xb], c = f[y1 * N + xa], d = f[y1 * N + xb];
        return (a + (b - a) * fx) + ((c + (d - c) * fx) - (a + (b - a) * fx)) * fy;
    }

    void Advect(float[] u, float[] v, float[] f, float[] into, float dt)
    {
        float k = dt / h;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int i = y * N + x;
                float px = x + 0.5f - u[i] * k, py = y + 0.5f - v[i] * k;
                into[i] = Sample(f, px, py);
            }
    }

    void AdvectInPlace(float[] f, float dt)
    {
        Advect(U, V, f, s2, dt);
        Advect(U, V, s2, back, -dt);
        float k = dt / h;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int i = y * N + x;
                float sharp = s2[i] + 0.5f * (f[i] - back[i]);
                float px = x - U[i] * k, py = y - V[i] * k;
                int x0 = Mathf.FloorToInt(px), y0 = Mathf.Clamp(Mathf.FloorToInt(py), 0, N - 1), y1 = Mathf.Min(y0 + 1, N - 1);
                int xa = Wrap(x0), xb = Wrap(x0 + 1);
                float lo = Mathf.Min(Mathf.Min(f[y0 * N + xa], f[y0 * N + xb]), Mathf.Min(f[y1 * N + xa], f[y1 * N + xb]));
                float hi = Mathf.Max(Mathf.Max(f[y0 * N + xa], f[y0 * N + xb]), Mathf.Max(f[y1 * N + xa], f[y1 * N + xb]));
                into[i] = sharp < lo ? lo : sharp > hi ? hi : sharp;
            }
        System.Array.Copy(into, f, f.Length);
    }

    void Project(float dt)
    {
        bool open = !Recipe.Tiles;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int i = y * N + x;
                float ur = U[y * N + Wrap(x + 1)];
                float ul = U[y * N + Wrap(x - 1)];
                float vu = y < N - 1 ? V[i + N] : V[i], vd = y > 0 ? V[i - N] : 0f;
                divergence[i] = -0.5f * (ur - ul + vu - vd);
                pressure[i] = 0f;
            }
        var p = pressure;
        var q = pressure2;
        for (int pass = 0; pass < Recipe.PressurePasses; pass++)
        {
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int i = y * N + x;
                    float l = open && x == 0 ? 0f : p[y * N + Wrap(x - 1)];
                    float r = open && x == N - 1 ? 0f : p[y * N + Wrap(x + 1)];
                    float d = y > 0 ? p[i - N] : p[i];
                    float u = y < N - 1 ? p[i + N] : 0f;
                    q[i] = (divergence[i] + l + r + d + u) * 0.25f;
                }
            var t = p;
            p = q;
            q = t;
        }
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int i = y * N + x;
                float l = open && x == 0 ? 0f : p[y * N + Wrap(x - 1)];
                float r = open && x == N - 1 ? 0f : p[y * N + Wrap(x + 1)];
                float d = y > 0 ? p[i - N] : p[i];
                float u = y < N - 1 ? p[i + N] : 0f;
                U[i] -= 0.5f * (r - l);
                V[i] -= 0.5f * (u - d);
                if (y == 0) V[i] = 0f;
            }
    }

    public float HeatHeight()
    {
        double sum = 0, weighted = 0;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float t = HeatField[y * N + x];
                sum += t;
                weighted += t * (y + 0.5f);
            }
        return sum > 0 ? (float)(weighted / sum * h) : 0f;
    }
}
