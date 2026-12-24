using UnityEngine;
using static ConePen;

// The stairs of the cone's landing quarter (ConeLandingWorks): the great stair's flights with their lamps and their run of water, the lesser stairs and ramps, the gate at the foot and the arches over them.
public static class ConeLandingStairs
{
    internal static void Flight(SettlementPlan plan, ConeFlight f)
    {
        float run = ConeLanding.FlightRun, rise = ConeLandingGround.Rise;
        ConeSpot.Put(plan, f.main ? "stair" : "side stair", f.Foot, f.s, ConeLandingGround.Level(f.from), q =>
        {
            var p = q.p;
            int seed = f.from * 7 + (int)f.s;
            p.As(GrownShown.Whole, () => p.Steps(V(0f, 0.02f, 0f), Vector3.forward, rise - 0.02f, ConeLanding.FlightSteps, run, f.half * 2f, k => k % 8 == 7 ? Rust : ConePen.Pick(f.main ? ConePen.Lavas : ConePen.Clinkers, seed, k, 9011), 0.5f, true));
            p.As(GrownShown.Plain, () => p.Steps(V(0f, 0.02f, 0f), Vector3.forward, rise - 0.02f, 9, run, f.half * 2f, k => k % 3 == 2 ? Rust : Sheen, 0.5f, true));
            foreach (float e in new[] { -1f, 1f })
            {
                float x0 = e * f.half, x1 = e * (f.half + (f.main ? 0.75f : 0.4f));
                Sloped(p, Mathf.Min(x0, x1), Mathf.Max(x0, x1), -0.55f, run, 0.55f, rise + 0.62f, -0.2f, f.main ? 6 : 4, seed + (int)e * 9);
                for (int k = 0; k < (f.main ? 4 : 1); k++)
                {
                    float z = f.main ? run * (k + 0.5f) / 4f : run * (e > 0f ? 0.3f : 0.75f), y = Mathf.Lerp(0.55f, rise + 0.62f, (z + 0.55f) / (run + 0.55f));
                    if (f.main) { p.Block(Lava, V((x0 + x1) * 0.5f - 0.3f, y - 0.4f, z - 0.3f), V((x0 + x1) * 0.5f + 0.3f, y + 0.42f, z + 0.3f), 0.06f, 0.06f, Rust); p.Lantern(V((x0 + x1) * 0.5f, y + 0.42f, z), 0.46f, ConePen.Amber); }
                    else p.Lantern(V((x0 + x1) * 0.5f, y - 0.05f, z), 0.32f, ConePen.Amber);
                }
            }
            if (!f.main) return;
            for (int k = 0; k < ConeLanding.FlightSteps; k++)
            {
                float z = run * k / ConeLanding.FlightSteps, y = (rise - 0.02f) * (k + 1f) / ConeLanding.FlightSteps + 0.05f, zz = run * (k + 1f) / ConeLanding.FlightSteps;
                p.Poly(CityLooks.SpringWater, Vector3.up, V(2.72f, y, z - 0.01f), V(3.12f, y, z - 0.01f), V(3.12f, y, zz), V(2.72f, y, zz));
                p.Poly(k % 2 == 0 ? CityLooks.SpringWater : ConePen.Clear, Vector3.back, V(2.72f, y - rise / ConeLanding.FlightSteps, z - 0.02f), V(3.12f, y - rise / ConeLanding.FlightSteps, z - 0.02f), V(3.12f, y, z - 0.02f), V(2.72f, y, z - 0.02f));
            }
        });
    }

    static void Sloped(ConePen p, float x0, float x1, float z0, float z1, float y0, float y1, float foot, int parts, int seed)
    {
        for (int k = 0; k < parts; k++)
        {
            float t0 = (float)k / parts, t1 = (k + 1f) / parts, a = Mathf.Lerp(z0, z1, t0), b = Mathf.Lerp(z0, z1, t1), c = Mathf.Lerp(y0, y1, t0), d = Mathf.Lerp(y0, y1, t1), low = foot + (y1 - y0) * t0 * (foot < -0.5f ? 1f : 0f);
            string look = ConePen.Pick(ConePen.Clinkers, seed, k, 9013);
            p.Poly(look, Vector3.left, V(x0, low, a), V(x0, low, b), V(x0, d, b), V(x0, c, a));
            p.Poly(look, Vector3.right, V(x1, low, a), V(x1, low, b), V(x1, d, b), V(x1, c, a));
            p.Poly(k % 2 == 0 ? Sheen : Clinker, Vector3.up, V(x0 - 0.05f, c + 0.03f, a), V(x1 + 0.05f, c + 0.03f, a), V(x1 + 0.05f, d + 0.03f, b), V(x0 - 0.05f, d + 0.03f, b));
            foreach (float x in new[] { x0 - 0.05f, x1 + 0.05f }) p.Poly(Clinker, x < (x0 + x1) * 0.5f ? Vector3.left : Vector3.right, V(x, c - 0.1f, a), V(x, d - 0.1f, b), V(x, d + 0.03f, b), V(x, c + 0.03f, a));
            if (k == 0) p.Poly(look, Vector3.back, V(x0, low, a), V(x1, low, a), V(x1, c + 0.03f, a), V(x0, c + 0.03f, a));
            if (k == parts - 1) p.Poly(look, Vector3.forward, V(x0, low, b), V(x1, low, b), V(x1, d + 0.03f, b), V(x0, d + 0.03f, b));
        }
    }

    internal static void LongFlight(SettlementPlan plan)
    {
        float a = ConeLandingGround.FlightLow, run = ConeLandingGround.FlightRun, low = ConeLandingGround.Level(6), mid = ConeLandingGround.FlightLevel(a - run), rise = mid - low;
        const float half = 2.6f;
        for (int part = 0; part < 2; part++)
        {
            float foot = part == 0 ? a : a - run - ConeLandingGround.RestLong, y = part == 0 ? low : mid;
            for (int c = 0; c < 4; c++)
            {
                float z = run * c / 4f, up = rise * c / 4f;
                int chunk = part * 4 + c;
                ConeSpot.Put(plan, "long flight", foot - z, 0f, y + up, q =>
                {
                    q.p.As(GrownShown.Whole, () => q.p.Steps(V(0f, 0.01f, 0f), Vector3.forward, rise / 4f, 21, run / 4f, half * 2f, k => k % 7 == 6 ? Rust : ConePen.Pick(ConePen.Lavas, chunk, k, 9021), 0.9f));
                    q.p.As(GrownShown.Plain, () => q.p.Steps(V(0f, 0.01f, 0f), Vector3.forward, rise / 4f, 4, run / 4f, half * 2f, k => k % 2 == 1 ? Rust : Sheen, 2f));
                    foreach (float e in new[] { -1f, 1f })
                    {
                        Sloped(q.p, e > 0f ? half : -half - 0.7f, e > 0f ? half + 0.7f : -half, 0f, run / 4f, 0.5f, rise / 4f + 0.5f, -1.4f, 3, chunk * 5 + (int)e);
                        float z = run / 8f * (e > 0f ? 0.6f : 1.6f), y = 0.5f + rise / 4f * z / (run / 4f);
                        q.p.Block(Lava, V(e * (half + 0.35f) - 0.28f, y - 0.4f, z - 0.28f), V(e * (half + 0.35f) + 0.28f, y + 0.4f, z + 0.28f), 0.06f, 0.06f, Rust);
                        q.p.Lantern(V(e * (half + 0.35f), y + 0.4f, z), 0.46f, ConePen.Amber);
                    }
                });
            }
        }
        ConeSpot.Put(plan, "halfway rest", a - run - ConeLandingGround.RestLong * 0.5f, 0f, mid, q =>
        {
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 6; j++) q.p.Poly(ConePen.Pick(ConePen.Clinkers, i, j, 9025), Vector3.up, V(-5.4f + 1.2f * i, 0.02f, -3f + j), V(-4.2f + 1.2f * i, 0.02f, -3f + j), V(-4.2f + 1.2f * i, 0.02f, -2f + j), V(-5.4f + 1.2f * i, 0.02f, -2f + j));
            foreach (float e in new[] { -1f, 1f })
            {
                q.p.Block(Sheen, V(e * 4.6f - 0.4f, 0f, -2.2f), V(e * 4.6f + 0.4f, 0.44f, 2.2f), 0.04f, 0.04f, Ash);
                q.p.r.Rest(q.p.at + q.p.turn * V(e * 4.35f, 0.44f, -1.2f), KitRest.Bearing(q.p.turn, -90f * e), RestPose.Seat, e > 0f ? 1 : 3);
                q.p.Block(Clinker, V(e * 5.4f - 0.3f, -2f, -3f), V(e * 5.4f + 0.3f, 1f, 3f), 0.1f, 0f);
                q.p.Block(Clinker, V(e > 0f ? half + 0.05f : -5.6f, -2f, -3.3f), V(e > 0f ? 5.6f : -half - 0.05f, 0.85f, -2.8f), 0f, 0.08f);
            }
            foreach (float e in new[] { -1f, 1f }) q.p.Bar(Ohia, V(4.6f, 0f, e * 0.9f + 1.4f), V(4.6f, 2.9f, e * 0.55f + 1.4f), 0.18f, SolidShape.Round);
            q.p.Bar(Ohia, V(4.6f, 2.8f, 0.3f), V(4.6f, 2.8f, 2.5f), 0.18f, SolidShape.Round);
            q.p.r.Handled(HandWords.Bell, () =>
            {
                q.p.Turned(V(4.6f, 1.55f, 1.4f), new[] { new Vector2(0.46f, 0f), new Vector2(0.34f, 0.25f), new Vector2(0.26f, 0.75f), new Vector2(0f, 0.9f) }, 14, ConePen.Obsidian);
            });
        });
    }

    internal static void Ramps(SettlementPlan plan)
    {
        foreach (var (inner, outer, from, to, low) in ConeLandingGround.Ramps)
        {
            int n = Mathf.RoundToInt(Mathf.Abs(to - from) / 3.4f);
            for (int k = 0; k < n; k++)
            {
                float a = Mathf.Lerp(from, to, (float)k / n), b = Mathf.Lerp(from, to, (k + 1f) / n), ha = ConeLandingGround.Rise * k / n, hb = ConeLandingGround.Rise * (k + 1f) / n;
                if (a > b) (a, b, ha, hb) = (b, a, hb, ha);
                int seed = k + low * 40;
                ConeSpot.Put(plan, "ramp", outer, (a + b) * 0.5f, ConeLandingGround.Level(low), q =>
                {
                    Vector3 c = q.On(outer, a), d = q.On(outer, b), e = q.On(inner, b), f = q.On(inner, a);
                    float high = Mathf.Max(ha, hb);
                    for (int i = 0; i < 3; i++)
                    {
                        float t0 = i / 3f, t1 = (i + 1) / 3f;
                        q.p.Poly(ConePen.Pick(ConePen.Clinkers, seed, i, 9051), Vector3.up, Vector3.Lerp(c, d, t0) + Vector3.up * (Mathf.Lerp(ha, hb, t0) + 0.03f), Vector3.Lerp(c, d, t1) + Vector3.up * (Mathf.Lerp(ha, hb, t1) + 0.03f), Vector3.Lerp(f, e, t1) + Vector3.up * (Mathf.Lerp(ha, hb, t1) + 0.03f), Vector3.Lerp(f, e, t0) + Vector3.up * (Mathf.Lerp(ha, hb, t0) + 0.03f));
                    }
                    const int cols = 3;
                    for (int i = 0; i < cols; i++)
                    {
                        float t0 = (float)i / cols, t1 = (i + 1f) / cols, x0 = Mathf.Lerp(c.x, d.x, t0), x1 = Mathf.Lerp(c.x, d.x, t1), y0 = Mathf.Lerp(ha, hb, t0) + 0.68f, y1 = Mathf.Lerp(ha, hb, t1) + 0.68f;
                        int rows = Mathf.Max(1, Mathf.RoundToInt(high / 0.8f));
                        for (int j = 0; j < rows; j++) q.p.Poly(ConePen.Pick(ConePen.Clinkers, seed * 9 + j, i, 9053), Vector3.back, V(x0, (y0 + 0.2f) * j / rows - 0.2f, -0.15f), V(x1, (y1 + 0.2f) * j / rows - 0.2f, -0.15f), V(x1, (y1 + 0.2f) * (j + 1) / rows - 0.2f, -0.15f), V(x0, (y0 + 0.2f) * (j + 1) / rows - 0.2f, -0.15f));
                        q.p.Poly(Sheen, Vector3.up, V(x0, y0, -0.18f), V(x1, y1, -0.18f), V(x1, y1, 0.3f), V(x0, y0, 0.3f));
                        q.p.Poly(Clinker, Vector3.forward, V(x0, y0 - 0.75f, 0.3f), V(x1, y1 - 0.75f, 0.3f), V(x1, y1, 0.3f), V(x0, y0, 0.3f));
                    }
                    if (seed % 3 == 0) q.p.Lamp(V(0f, (ha + hb) * 0.5f + 0.6f, 0.06f), 0.4f, seed);
                });
            }
        }
    }

    static void Arch(ConePen p, float half, float high, float thick, float deep, string[] tones, int seed, string crown)
    {
        const int parts = 14;
        Vector3 Q(float t, float grow, float z) { float a = Mathf.PI * (1f - t); return V(Mathf.Cos(a) * (half + grow), high - half + Mathf.Sin(a) * (half + grow) * 1.08f, z); }
        foreach (float e in new[] { -1f, 1f }) p.Block(tones[0], V(e > 0f ? half : -half - thick * 1.35f, 0f, -deep * 0.65f), V(e > 0f ? half + thick * 1.35f : -half, high - half + 0.05f, deep * 0.65f), 0.06f, 0.1f);
        for (int k = 0; k < parts; k++)
        {
            string look = ConePen.Pick(tones, seed, k, 9061);
            float t0 = (float)k / parts, t1 = (k + 1f) / parts, z = deep * 0.5f;
            var up = Q((t0 + t1) * 0.5f, 0f, 0f) - V(0f, high - half, 0f);
            p.Poly(look, Vector3.back, Q(t0, 0f, -z), Q(t1, 0f, -z), Q(t1, thick, -z), Q(t0, thick, -z));
            p.Poly(look, Vector3.forward, Q(t0, 0f, z), Q(t1, 0f, z), Q(t1, thick, z), Q(t0, thick, z));
            p.Poly(look, up, Q(t0, thick, -z), Q(t1, thick, -z), Q(t1, thick, z), Q(t0, thick, z));
            p.Poly(look, -up, Q(t0, 0f, -z), Q(t1, 0f, -z), Q(t1, 0f, z), Q(t0, 0f, z));
        }
        if (crown == null) return;
        p.Ball(V(0f, high + thick + 0.55f + half * 0.08f, 0f), 1.15f, crown, 14);
        p.Lit(V(0f, high + thick + 0.55f + half * 0.08f, 0f), 0.95f, crown == ConePen.Amber ? CityLooks.Glow : crown);
        p.Turned(V(0f, high + thick - 0.1f + half * 0.08f, 0f), new[] { new Vector2(0.55f, 0f), new Vector2(0.3f, 0.12f), new Vector2(0.42f, 0.3f), new Vector2(0f, 0.3f) }, 10, Rust);
    }

    internal static void Gates(SettlementPlan plan)
    {
        ConeSpot.Put(plan, "stair gate", 289f, 0f, ConeLandingGround.Level(0), q =>
        {
            Arch(q.p, 4f, 7.6f, 1.05f, 1.9f, ConePen.Clinkers, 41, ConePen.Amber);
            foreach (float e in new[] { -1f, 1f })
            {
                q.p.Block(Lava, V(e * 5.9f - 0.75f, 0f, -0.8f), V(e * 5.9f + 0.75f, 9.6f, 0.8f), 0.42f, 0.42f);
                q.p.Block(Pumice, V(e * 5.9f - 0.5f, 6.4f, -0.55f), V(e * 5.9f + 0.5f, 6.8f, 0.55f), 0f, 0f);
                q.p.Lantern(V(e * 5.9f, 9.6f, 0f), 0.7f, ConePen.Ruby);
                q.p.Both(CityLooks.FlameDeep, V(e * 5.9f - 0.42f, 6.3f, -0.72f), V(e * 5.9f + 0.42f, 6.3f, -0.72f), V(e * 5.9f + 0.4f, 2.6f, -0.92f), V(e * 5.9f - 0.4f, 2.3f, -0.92f));
                q.p.Both(CityLooks.Linen, V(e * 5.9f - 0.12f, 5.6f, -0.78f), V(e * 5.9f + 0.12f, 5.6f, -0.78f), V(e * 5.9f + 0.3f, 4.2f, -0.86f), V(e * 5.9f - 0.05f, 4.2f, -0.86f));
            }
            q.p.Floats(V(-3.7f, 5.6f, 0f), V(3.7f, 5.6f, 0f), 0.5f, 11, 43, 0.34f, 0.6f);
        });
        foreach (var (k, crown) in new[] { (1, ConePen.Blue), (3, ConePen.Green), (5, ConePen.Ruby) })
            ConeSpot.Put(plan, "stair arch", ConeLandingGround.Backs[k] + 9.4f, 0f, ConeLandingGround.Level(k), q =>
            {
                Arch(q.p, 3.35f, 5.9f, 0.7f, 1.1f, k == 5 ? ConePen.Pumices : ConePen.Clinkers, 50 + k, crown);
                q.p.Floats(V(-3f, 4.4f, 0f), V(3f, 4.4f, 0f), 0.4f, 9, 60 + k, 0.26f, 0.5f);
            });
        ConeSpot.Put(plan, "stair arch", ConeLandingGround.FlightLow + 1f, 0f, ConeLandingGround.Level(6), q =>
        {
            Arch(q.p, 2.8f, 5.6f, 0.8f, 1.2f, ConePen.Pumices, 71, ConePen.Amber);
            q.p.Floats(V(-2.6f, 4.2f, 0f), V(2.6f, 4.2f, 0f), 0.4f, 8, 72, 0.26f, 0.5f);
        });
    }
}
