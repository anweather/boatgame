using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands between the buildings of the cone's landing quarter, as building kit pieces laid by their place on the mountain: the quay and its mole, the great stair's flights with their lamps and their run of water, the lesser stairs, the walls of great stones that hold each terrace, the low walls along the edges, the paving, the gate at the stair's foot and its arches, the market's stalls and tree, the works' yards, the fountains and the Cold Spring, the hot pools stepping down the rock, the greens with their swings and pumice heaps, the wind rose under the great vane where everyone looks up, the standing stones, the crater's lake of fire, boats, and what is hung overhead.
public static class ConeLandingWorks
{
    const string Lava = ConePen.Lava, Ohia = ConePen.Ohia, Pumice = ConePen.Pumice, Clinker = ConePen.Clinker, Rust = ConePen.Rust, Ash = ConePen.Ash, Fern = ConePen.Fern, Sheen = ConePen.Sheen;

    sealed class Spot
    {
        public ConePen p;
        public float r0, s0, y;
        Vector3 corner;
        Quaternion back;

        public Spot(float r, float s, float y, ConePen p, Vector3 corner, float turn)
        {
            (r0, s0, this.y, this.p, this.corner) = (r, s, y, p, corner);
            back = Quaternion.Euler(0f, -turn, 0f);
        }

        public Vector3 On(float r, float s, float up = 0f)
        {
            var q = ConeLandingGround.At(r, s);
            return back * (new Vector3(q.x, corner.y + up, q.y) - corner);
        }

        public float Ground(Vector3 local)
        {
            var w = corner + Quaternion.Inverse(back) * local;
            return ConeLandingGround.HeightAt(w.x, w.z) - corner.y;
        }
    }

    static float U(int a, int b, int salt) => ConePen.U(a, b, salt);

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static void Put(SettlementPlan plan, string what, float r, float s, float y, Action<Spot> laid)
    {
        var recipe = new KitRecipe("plain", what, BuildingRole.Street, true, 1f, 1f, plan.pieces.Count);
        var at = ConeLandingGround.At(r, s);
        float turn = FishingQuarter.Bearing(-ConeLandingGround.Out(r, s));
        var corner = new Vector3(at.x, y, at.y);
        var pen = new ConePen(recipe);
        laid(new Spot(r, s, y, pen, corner, turn));
        plan.pieces.Add((recipe, corner, turn));
    }

    static float Level(int k) => ConeLandingGround.Level(k);

    public static void Lay(SettlementPlan plan)
    {
        Quay(plan);
        foreach (var f in ConeLanding.Flights) Flight(plan, f);
        LongFlight(plan);
        for (int k = 0; k < ConeLandingGround.Terraces; k++)
        {
            Paved(plan, k);
            Faces(plan, k);
            if (k > 0) Edges(plan, k);
        }
        Ramps(plan);
        Gates(plan);
        Landing(plan);
        Yards(plan);
        Market(plan);
        foreach (var w in ConeLanding.Waters) Water(plan, w.name, w.terrace, w.r, w.s);
        Springs(plan);
        LookUp(plan);
        Greens(plan);
        Overhead(plan);
        Stones(plan);
        Rim(plan);
        Planted(plan);
        Clutter(plan);
    }

    static void Quay(SettlementPlan plan)
    {
        for (int k = 0; k < 12; k++)
        {
            float a = -27f + 4.5f * k, b = a + 4.5f, mid = (a + b) * 0.5f;
            int seed = k;
            Put(plan, "quay", 300f, mid, ConeLandingGround.Landing, q =>
            {
                q.p.Wall(new ConeWallForm { from = q.On(300f, a, -4.2f), along = (q.On(300f, b) - q.On(300f, a)).normalized, length = Vector3.Distance(q.On(300f, a), q.On(300f, b)), high = 4.2f, thick = 0.9f, batter = 0.35f, course = 0.7f, stone = 1.7f, tones = ConePen.Lavas, seed = 900 + seed, lined = false });
                if (Mathf.Abs(mid) > 3.6f) q.p.Block(Clinker, q.On(300f, a, 0f) + V(0.05f, 0f, 0.05f), q.On(299f, b, 0.2f), 0.02f, 0.05f, Sheen);
                if (seed % 2 == 0 && Mathf.Abs(mid) > 5f)
                {
                    q.p.Turned(q.On(298.2f, mid), new[] { new Vector2(0.26f, 0f), new Vector2(0.2f, 0.45f), new Vector2(0.32f, 0.62f), new Vector2(0.28f, 0.78f), new Vector2(0f, 0.82f) }, 10, Clinker);
                    q.p.Solid(SolidShape.Round, CityLooks.Rope, q.On(298.2f, mid, 0.2f), V(0.56f, 0.12f, 0.56f));
                }
                if (seed % 3 == 1) q.p.Lamp(q.On(298.6f, a + 1f), 1.35f, seed);
            });
        }
        for (int k = 0; k < 9; k++)
        {
            float r1 = 300f + 42f * k / 9f, r2 = 300f + 42f * (k + 1f) / 9f, half = ConeLanding.MoleHalf;
            int seed = k;
            Put(plan, "mole", (r1 + r2) * 0.5f, 0f, ConeLanding.MoleHigh, q =>
            {
                float l = r2 - r1;
                foreach (float e in new[] { -1f, 1f })
                    q.p.Wall(new ConeWallForm { from = V(e * half, -4.6f, e > 0f ? -l * 0.5f : l * 0.5f), along = V(0f, 0f, e), face = V(e, 0f, 0f), length = l, high = 4.6f, thick = 0.9f, batter = 0.5f, course = 0.75f, stone = 1.8f, seed = 930 + seed * 2 + (int)e, lined = false });
                for (int i = 0; i < 5; i++)
                    for (int j = 0; j < 4; j++) q.p.Poly(ConePen.Pick(ConePen.Lavas, seed, i * 5 + j, 9001), Vector3.up, V(-half + 2f * half * i / 5f, 0f, -l * 0.5f + l * j / 4f), V(-half + 2f * half * (i + 1) / 5f, 0f, -l * 0.5f + l * j / 4f), V(-half + 2f * half * (i + 1) / 5f, 0f, -l * 0.5f + l * (j + 1) / 4f), V(-half + 2f * half * i / 5f, 0f, -l * 0.5f + l * (j + 1) / 4f));
                q.p.Lamp(V(seed % 2 == 0 ? -half + 0.35f : half - 0.35f, 0f, 0f), 1.2f, seed, seed == 8 ? ConePen.Ruby : ConePen.Amber);
                q.p.Solid(SolidShape.Round, Clinker, V(seed % 2 == 0 ? half - 0.4f : -half + 0.4f, 0.3f, 0.6f), V(0.4f, 0.6f, 0.4f));
                if (seed == 8) q.p.Wall(new ConeWallForm { from = V(-half, -4.6f, -l * 0.5f), length = half * 2f, high = 4.6f, thick = 0.9f, batter = 0.5f, course = 0.75f, stone = 1.8f, seed = 951, lined = false });
            });
        }
        Put(plan, "quay steps", 300f, 0f, ConeLanding.MoleHigh, q => q.p.Steps(V(0f, 0f, -0.2f), Vector3.forward, ConeLandingGround.Landing - ConeLanding.MoleHigh, 4, 1.4f, 6.4f, k => ConePen.Pick(ConePen.Clinkers, k, 3), 0.8f, true));
        Boat(plan, 318f, -6.6f, 8f, 9.5f, 1, true);
        Boat(plan, 329f, 24f, 200f, 11.5f, 2, true);
        Boat(plan, 312f, 7.2f, 176f, 6.5f, 3, false);
        Boat(plan, 306.5f, -15f, 96f, 6.8f, 4, false);
        Boat(plan, 306f, 18f, 84f, 7.6f, 5, true);
        Boat(plan, 336f, -26f, 40f, 6.4f, 6, true);
        Boat(plan, 299f, -36f, 12f, 6f, 7, false, true);
        Boat(plan, 300.5f, -41.5f, -9f, 5.4f, 8, false, true);
    }

    static void Boat(SettlementPlan plan, float r, float s, float turn, float long_, int seed, bool sail, bool ashore = false)
    {
        var at = ConeLandingGround.At(r, s);
        Put(plan, "boat", r, s, ashore ? ConeLandingGround.HeightAt(at.x, at.y) + 0.05f : -0.18f, q => q.p.Moved(Vector3.zero, turn, () => Hull(q.p, long_, seed, sail, ashore)));
    }

    public static void Hull(ConePen p, float l, int seed, bool sail, bool ashore)
    {
        float w = l * 0.13f, high = 0.55f + l * 0.05f;
        Vector3 S(float t, float u)
        {
            float z = Mathf.Lerp(-l * 0.5f, l * 0.5f, t), open = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.03f + 0.94f * t))), 0.62f), a = Mathf.PI * u, sheer = high * (0.72f + 1.15f * Mathf.Pow(Mathf.Abs(t - 0.5f) * 2f, 2.6f));
            return V(-Mathf.Cos(a) * w * open, sheer - Mathf.Pow(Mathf.Max(0f, Mathf.Sin(a)), 0.7f) * (sheer + 0.32f * open), z * (1f + 0.05f * (sheer / high - 0.7f)));
        }
        var g = new Grown(p.r) { at = p.at, turn = p.turn };
        g.Leaf(8, 14, (i, j) => S(j / 14f, i / 8f), seed % 3 == 0 ? CityLooks.DarkWood : seed % 3 == 1 ? Clinker : Ohia, Ohia);
        foreach (int e in new[] { 0, 1 })
            for (int j = 0; j < 14; j++)
            {
                p.Bar(seed % 2 == 0 ? Rust : Pumice, S(j / 14f, e), S((j + 1) / 14f, e), 0.1f);
                if (j is > 3 and < 11 && j % 2 == 0) p.Ball(S(j / 14f, e) + V(e == 0 ? -0.12f : 0.12f, -0.12f, 0f), 0.24f, ConePen.Glasses[(j + seed) % 5], 6);
            }
        for (int k = 0; k < 3; k++) p.Bar(Ohia, V(-w * 0.9f, high * 0.62f, l * (-0.22f + 0.2f * k)), V(w * 0.9f, high * 0.62f, l * (-0.22f + 0.2f * k)), 0.14f);
        if (!ashore)
        {
            p.Bar(Ohia, V(0f, high * 0.7f, -l * 0.18f), V(w * 3.1f, high * 0.7f, -l * 0.18f), 0.1f, SolidShape.Round);
            p.Bar(Ohia, V(0f, high * 0.7f, l * 0.16f), V(w * 3.1f, high * 0.7f, l * 0.16f), 0.1f, SolidShape.Round);
            p.Block(Pumice, V(w * 3.1f - 0.2f, -0.15f, -l * 0.3f), V(w * 3.1f + 0.2f, 0.3f, l * 0.28f), 0.08f, 0.3f);
        }
        if (!sail) return;
        float mast = l * 0.85f;
        p.Bar(Ohia, V(0f, 0f, -l * 0.08f), V(0f, mast, -l * 0.04f), 0.16f, SolidShape.Round);
        string cloth = seed % 2 == 0 ? CityLooks.FlameDeep : CityLooks.Linen, mark = seed % 2 == 0 ? CityLooks.Linen : CityLooks.FlameDeep;
        if (seed % 5 == 1) { p.Bar(Ohia, V(-l * 0.22f, mast * 0.93f, -l * 0.05f), V(l * 0.22f, mast * 0.93f, -l * 0.05f), 0.1f); p.Solid(SolidShape.Round, cloth, V(0f, mast * 0.9f, -l * 0.07f), V(0.3f, l * 0.42f, 0.3f), 0f, 0f, 90f); return; }
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++)
            {
                Vector3 Q(int a, int b) { float u = a / 5f - 0.5f, v = b / 5f; return V(u * l * 0.46f * (1f - 0.25f * v), Mathf.Lerp(high + 0.9f, mast * 0.95f, v), -l * 0.05f - 0.55f * Mathf.Cos(u * 3f) * Mathf.Sin(Mathf.PI * (0.15f + 0.8f * v))); }
                p.Both(i == 2 && j > 0 || i is 1 or 3 && j == 1 ? mark : cloth, Q(i, j), Q(i + 1, j), Q(i + 1, j + 1), Q(i, j + 1));
            }
        p.Bar(CityLooks.Rope, V(0f, mast, -l * 0.04f), V(0f, high, l * 0.45f), 0.03f);
        p.Bar(CityLooks.Rope, V(0f, mast, -l * 0.04f), V(0f, high, -l * 0.45f), 0.03f);
    }

    static void Flight(SettlementPlan plan, ConeFlight f)
    {
        float run = ConeLanding.FlightRun, rise = ConeLandingGround.Rise;
        Put(plan, f.main ? "stair" : "side stair", f.Foot, f.s, Level(f.from), q =>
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

    static void LongFlight(SettlementPlan plan)
    {
        float a = ConeLandingGround.FlightLow, run = ConeLandingGround.FlightRun, low = Level(6), mid = ConeLandingGround.FlightLevel(a - run), rise = mid - low;
        const float half = 2.6f;
        for (int part = 0; part < 2; part++)
        {
            float foot = part == 0 ? a : a - run - ConeLandingGround.RestLong, y = part == 0 ? low : mid;
            for (int c = 0; c < 4; c++)
            {
                float z = run * c / 4f, up = rise * c / 4f;
                int chunk = part * 4 + c;
                Put(plan, "long flight", foot - z, 0f, y + up, q =>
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
        Put(plan, "halfway rest", a - run - ConeLandingGround.RestLong * 0.5f, 0f, mid, q =>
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

    static bool Built(int terrace, float s) => terrace is >= 0 and <= 6 && (ConeLanding.Roofed(terrace, s, 0.05f) || ConeLanding.Climbed(terrace, s, 0.4f));

    static bool Behind(int terrace, float s) => ConeLandingData.All.Any(h => h.terrace == terrace && Mathf.Abs(s - h.s * ConeLandingGround.Backs[terrace] / (ConeLandingGround.Backs[terrace] + h.deep)) < h.wide * 0.5f + 0.1f);

    static IEnumerable<(float from, float to)> Clear(float from, float to, float step, Func<float, bool> shut)
    {
        const float fine = 0.2f;
        float open = float.NaN;
        for (float s = from; s <= to + 0.01f; s += fine)
        {
            if (!shut(s) && s < to)
            {
                if (float.IsNaN(open)) open = s;
                if (s - open < step) continue;
                yield return (open, s);
                open = s;
            }
            else if (!float.IsNaN(open))
            {
                if (s - open > 0.35f) yield return (open, s);
                open = float.NaN;
            }
        }
    }

    static void Faces(SettlementPlan plan, int k)
    {
        float r = ConeLandingGround.Backs[k];
        foreach (var (a, b) in Clear(-88f, 88f, 4.6f, s => Built(k, s) || Behind(k, s) || k == 6 && Mathf.Abs(s) < ConeLandingGround.FlightHalf))
        {
            float mid = (a + b) * 0.5f;
            int seed = k * 97 + Mathf.RoundToInt(mid * 3f);
            Put(plan, "terrace wall", r, mid, Level(k), q =>
            {
                Vector3 c = q.On(r, a), d = q.On(r, b);
                float foot = Mathf.Min(0f, Mathf.Min(q.Ground(q.On(r + 1f, a)), q.Ground(q.On(r + 1f, b)))), top = k == 6 ? Mathf.Clamp(Mathf.Min(q.Ground(q.On(r - 1.2f, a)), q.Ground(q.On(r - 1.2f, b))) + 0.25f, 0.6f, 6f) : Mathf.Max(q.Ground(q.On(r - 1f, a)), q.Ground(q.On(r - 1f, b)));
                if (top - foot < 0.5f) return;
                foot -= 0.4f;
                q.p.Wall(new ConeWallForm { from = V(c.x, foot, Mathf.Min(c.z, d.z)), length = d.x - c.x, high = top - foot, thick = 0.5f, batter = 0.62f, course = 0.78f, stone = 1.35f, tones = k % 2 == 0 ? ConePen.Lavas : ConePen.Clinkers, seed = 1000 + seed, lined = false });
                for (int i = 0; i < 3; i++)
                    if (U(seed, i, 9031) < 0.42f) q.p.FernPlant(V(Mathf.Lerp(c.x, d.x, 0.2f + 0.6f * U(seed, i, 9033)), Mathf.Lerp(foot + 0.5f, top, U(seed, i, 9035)), -0.45f), 0.5f + 0.4f * U(seed, i, 9037), seed + i);
                if (U(seed, 9, 9031) < 0.25f) q.p.Clump(V((c.x + d.x) * 0.5f, top - 0.2f, -0.4f), V(0.9f, 0.55f, 0.4f), seed, 0.7f);
            });
        }
    }

    static void Edges(SettlementPlan plan, int k)
    {
        float r = ConeLandingGround.Front(k);
        bool Shut(float s) => ConeLanding.Walked(k - 1, s) || ConeLanding.Climbed(k - 1, s, 0.75f) || RampMeets(k, s);
        int n = 0;
        foreach (var (a, b) in Clear(-66f, 66f, 4.2f, Shut))
        {
            float mid = (a + b) * 0.5f;
            int seed = k * 31 + n++;
            Put(plan, "low wall", r, mid, Level(k), q =>
            {
                Vector3 c = q.On(r - 0.42f, a), d = q.On(r - 0.42f, b);
                ConeHouseKit.Low(q.p, V(c.x, -0.05f, Mathf.Min(c.z, d.z) - 0.4f), V(d.x, 0.62f, Mathf.Max(c.z, d.z) + 0.02f), ConePen.Lavas, seed);
                if (seed % 2 == 0) q.p.Lamp(V((c.x + d.x) * 0.5f, 0.6f, -0.05f), 0.5f, seed);
                if (seed % 3 == 1) q.p.Jar(V(c.x + 0.8f, 0.62f, 0f), 0.4f, 0.42f, Rust, 8);
                if (seed % 3 == 1) q.p.Clump(V(c.x + 0.8f, 1.2f, 0f), V(0.4f, 0.3f, 0.35f), seed, 0.6f);
            });
        }
    }

    static bool RampMeets(int k, float s)
    {
        foreach (var (_, _, _, to, low) in ConeLandingGround.Ramps)
            if (low == k - 1 && Mathf.Abs(s - (to + Mathf.Sign(to) * 2.2f)) < 2.3f) return true;
        return false;
    }

    static bool Pooled(int k, float r, float s) => k == 3 && s is > -42f and < -32f && r < 204f;

    static void Paved(SettlementPlan plan, int k)
    {
        float inner = ConeLandingGround.Backs[k] + 0.3f, outer = k == 0 ? 299f : ConeLandingGround.Front(k) - 0.05f, most = k == 0 ? 27f : 62f;
        const float chunk = 7f;
        for (float a = -most; a < most - 0.1f; a += chunk)
        {
            float from = a, to = Mathf.Min(most, a + chunk), mid = (from + to) * 0.5f;
            Put(plan, "paving", (inner + outer) * 0.5f, mid, Level(k), q =>
            {
                float each = k == 2 ? 1.25f : 1.05f;
                int rows = Mathf.RoundToInt((outer - inner) / each), cols = Mathf.RoundToInt((to - from) / (each * 1.15f)), seed = k * 100 + Mathf.RoundToInt(from);
                Vector3 P(int i, int j)
                {
                    float jr = i <= 0 || i >= cols || j <= 0 || j >= rows ? 0f : 0.55f;
                    return q.On(inner + (outer - inner) * (j + jr * (U(seed, i * 41 + j, 9041) - 0.5f)) / rows, from + (to - from) * (i + jr * (U(seed, i * 41 + j, 9043) - 0.5f)) / cols, 0.02f);
                }
                q.p.As(GrownShown.Whole, () =>
                {
                    for (int i = 0; i < cols; i++)
                        for (int j = 0; j < rows; j++)
                        {
                            Vector3 c = P(i, j), d = P(i + 1, j), e = P(i + 1, j + 1), f = P(i, j + 1), m = (c + d + e + f) * 0.25f;
                            float r = inner + (outer - inner) * (j + 0.5f) / rows, s = from + (to - from) * (i + 0.5f) / cols;
                            if (Under(k, r, s) || Built(k, s) && r < ConeLandingGround.Backs[k] + 8.4f || Pooled(k, r, s) || !float.IsNaN(ConeLandingGround.RampAt(r, s)) || OnGreen(k, r, s)) continue;
                            float grow = 0.955f;
                            bool main = Mathf.Abs(s) < 3.4f, middle = Mathf.Abs(r - ConeLanding.StreetMiddle(k)) < 1.3f;
                            string look = main && (i + j) % 2 == 0 ? Rust : middle && U(seed, i * 41 + j, 9045) < 0.45f ? Ash : ConePen.Pick(k == 6 ? HighStreet : k == 2 ? MarketFloor : ConePen.Lavas, seed, i * 41 + j, 9047);
                            q.p.Poly(look, Vector3.up, Vector3.Lerp(m, c, grow), Vector3.Lerp(m, d, grow), Vector3.Lerp(m, e, grow), Vector3.Lerp(m, f, grow));
                        }
                });
            });
        }
    }

    static readonly string[] HighStreet = { CityLooks.Rubble, CityLooks.Dulled, Ash, CityLooks.Rubble, Sheen, CityLooks.Dulled }, MarketFloor = { CityLooks.Dulled, Sheen, CityLooks.Rubble, Rust, CityLooks.Dulled, Ash };

    static bool Under(int k, float r, float s)
    {
        foreach (var h in ConeLandingData.All)
            if (h.terrace == k && Mathf.Abs(s - h.s) < h.wide * 0.5f - 0.1f && r < ConeLandingGround.Backs[k] + h.deep - 0.2f) return true;
        return false;
    }

    static bool OnGreen(int k, float r, float s)
    {
        foreach (var g in ConeLanding.Greens)
            if (g.terrace == k && Mathf.Abs(s - g.s) < g.along * 0.5f && Mathf.Abs(r - g.r) < g.deep * 0.5f - 0.4f) return true;
        return false;
    }

    static void Ramps(SettlementPlan plan)
    {
        foreach (var (inner, outer, from, to, low) in ConeLandingGround.Ramps)
        {
            int n = Mathf.RoundToInt(Mathf.Abs(to - from) / 3.4f);
            for (int k = 0; k < n; k++)
            {
                float a = Mathf.Lerp(from, to, (float)k / n), b = Mathf.Lerp(from, to, (k + 1f) / n), ha = ConeLandingGround.Rise * k / n, hb = ConeLandingGround.Rise * (k + 1f) / n;
                if (a > b) (a, b, ha, hb) = (b, a, hb, ha);
                int seed = k + low * 40;
                Put(plan, "ramp", outer, (a + b) * 0.5f, Level(low), q =>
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

    static void Gates(SettlementPlan plan)
    {
        Put(plan, "stair gate", 289f, 0f, Level(0), q =>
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
            Put(plan, "stair arch", ConeLandingGround.Backs[k] + 9.4f, 0f, Level(k), q =>
            {
                Arch(q.p, 3.35f, 5.9f, 0.7f, 1.1f, k == 5 ? ConePen.Pumices : ConePen.Clinkers, 50 + k, crown);
                q.p.Floats(V(-3f, 4.4f, 0f), V(3f, 4.4f, 0f), 0.4f, 9, 60 + k, 0.26f, 0.5f);
            });
        Put(plan, "stair arch", ConeLandingGround.FlightLow + 1f, 0f, Level(6), q =>
        {
            Arch(q.p, 2.8f, 5.6f, 0.8f, 1.2f, ConePen.Pumices, 71, ConePen.Amber);
            q.p.Floats(V(-2.6f, 4.2f, 0f), V(2.6f, 4.2f, 0f), 0.4f, 8, 72, 0.26f, 0.5f);
        });
    }

    public static void Stall(ConePen p, int seed, float wide = 2.6f)
    {
        string[] cloths = { CityLooks.FlameDeep, CityLooks.Saffron, Fern, CityLooks.Indigo, CityLooks.Linen, CityLooks.Madder };
        string a = ConePen.Pick(cloths, seed, 1), b = seed % 2 == 0 ? CityLooks.Linen : Fern;
        float half = wide * 0.5f;
        foreach (float x in new[] { -half, half }) foreach (float z in new[] { -0.95f, 0.85f }) p.Bar(Ohia, V(x, 0f, z), V(x, z < 0f ? 2.1f : 2.6f, z), 0.1f, SolidShape.Round);
        p.Cloth(a, V(-half - 0.25f, 2.08f, -1.25f), V(half + 0.25f, 2.08f, -1.25f), V(half + 0.25f, 2.65f, 1f), V(-half - 0.25f, 2.65f, 1f), 0.16f, 6, 4, b);
        for (int k = 0; k < 3; k++) p.Block(Lava, V(-half + 0.1f, 0f, -0.75f + 0.36f * k), V(half - 0.1f, 0.32f + 0.26f * k, -0.39f + 0.36f * k), 0.02f, 0.01f, k == 2 ? Ohia : Sheen);
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 9; k++)
            {
                var at = V(-half + 0.35f + (wide - 0.7f) * k / 8f, 0.32f + 0.26f * row, -0.57f + 0.36f * row);
                switch (seed % 6)
                {
                    case 0: p.Bottle(at, 0.14f + 0.06f * U(seed, k + row * 9, 9071), 0.22f + 0.24f * U(seed, k + row * 9, 9073), ConePen.Glasses[(k + row) % 5]); break;
                    case 1: p.Jar(at, 0.2f, 0.2f + 0.1f * U(seed, k + row * 9, 9075), ConePen.Pick(new[] { Rust, Ash, Clinker, Pumice }, seed, k + row * 9), 7); break;
                    case 2: if (k % 2 == 0) p.Solid(SolidShape.Dome, k % 4 == 0 ? CityLooks.Saffron : CityLooks.LeafLight, at + V(0f, 0.09f, 0f), V(0.4f, 0.2f, 0.3f)); break;
                    case 3: if (k % 3 == 0) ConeRooms.Tuna(p, at + V(0.1f, 0.1f, 0f), 0.6f, 80f, 0f); break;
                    case 4: p.Solid(SolidShape.Prism, ConePen.Obsidian, at + V(0f, 0.03f, 0f), V(0.08f, 0.32f, 0.03f), 15f * k, 82f); break;
                    default: p.Ball(at + V(0f, 0.11f, 0f), 0.2f + 0.06f * U(seed, k + row * 9, 9077), ConePen.Glasses[(k * 2 + row) % 5], 8); break;
                }
            }
        p.Lantern(V(half - 0.3f, 1.62f, -1.05f), 0.28f, seed % 3 == 0 ? ConePen.Ruby : ConePen.Amber);
        ConeRooms.Crate(p, V(half + 0.6f, 0f, 0.5f), seed);
    }

    public static readonly (float r, float s, float turn, int kind)[] Stalls =
    {
        (238f, -26f, 0f, 0), (238f, -20.5f, 0f, 1), (238.2f, -14.8f, 0f, 2), (229f, -27f, 180f, 3), (229f, -21f, 180f, 4), (229f, -15.2f, 180f, 5), (238.5f, 9f, 0f, 6), (229.3f, 9.5f, 180f, 8), (241.5f, 29f, 0f, 7), (231f, 33f, 180f, 10), (240f, 36.5f, 0f, 11),
    };

    static void Market(SettlementPlan plan)
    {
        foreach (var (r, s, turn, kind) in Stalls) Put(plan, "stall", r, s, Level(2), q => q.p.Moved(Vector3.zero, turn, () => Stall(q.p, kind)));
        Put(plan, "market tree", 234.5f, 21f, Level(2), q =>
        {
            for (int k = 0; k < 14; k++)
            {
                float a0 = 360f * k / 14f, a1 = 360f * (k + 1f) / 14f;
                Vector3 P(float a, float reach, float y) => ConePen.Way(a) * reach + Vector3.up * y;
                string look = ConePen.Pick(ConePen.Lavas, k, 5, 9081);
                q.p.Poly(look, ConePen.Way((a0 + a1) * 0.5f), P(a0, 2.7f, 0f), P(a1, 2.7f, 0f), P(a1, 2.6f, 0.46f), P(a0, 2.6f, 0.46f));
                q.p.Poly(k % 3 == 0 ? Rust : Ash, Vector3.up, P(a0, 2.6f, 0.46f), P(a1, 2.6f, 0.46f), P(a1, 1.7f, 0.46f), P(a0, 1.7f, 0.46f));
                q.p.Poly(CityLooks.Soot, Vector3.up, P(a0, 1.7f, 0.45f), P(a1, 1.7f, 0.45f), P(0f, 0f, 0.5f));
            }
            q.p.OhiaTree(V(0f, 0.3f, 0f), 10.5f, 77, 0.62f);
            for (int k = 0; k < 7; k++) q.p.Float(ConePen.Way(51f * k) * 2.6f + V(0f, 6.2f + 0.4f * (k % 3), 0f), 1f + 0.5f * U(77, k, 9083), 0.42f, ConePen.Glasses[k % 5], true);
        });
        foreach (var (r, s) in new[] { (235f, -39f), (236.5f, -44f) })
            Put(plan, "knapping floor", r, s, Level(2), q =>
            {
                q.p.Lathe(Vector3.zero, new[] { new Vector2(1.7f, 0.03f), new Vector2(0.02f, 0.035f) }, 12, (i, _) => i % 3 == 0 ? ConePen.Obsidian : CityLooks.Soot);
                for (int k = 0; k < 34; k++) q.p.Solid(SolidShape.Pyramid, ConePen.Obsidian, ConePen.Way(137f * k) * (1.6f * Mathf.Sqrt(k / 34f)) + V(0f, 0.05f, 0f), V(0.1f, 0.08f, 0.16f), 40f * k, 60f);
                foreach (float a in new[] { 40f, 170f, 290f }) q.p.Block(Sheen, ConePen.Way(a) * 1.5f + V(-0.25f, 0f, -0.25f), ConePen.Way(a) * 1.5f + V(0.25f, 0.4f, 0.25f), 0.04f, 0.04f, Ash);
                q.p.Block(ConePen.Obsidian, V(-0.35f, 0f, -0.3f), V(0.3f, 0.7f, 0.3f), 0.14f, 0.1f);
            });
        foreach (var (r, s, turn) in new[] { (243.5f, -5.2f, 90f), (243.5f, 5.2f, -90f), (226.5f, 4.6f, -90f), (244.8f, -33f, 180f), (244.8f, 20.5f, 180f) })
            Put(plan, "bench", r, s, Level(2), q => q.p.Moved(Vector3.zero, turn, () =>
            {
                q.p.Block(Sheen, V(-1.1f, 0f, -0.3f), V(1.1f, 0.43f, 0.25f), 0.03f, 0.03f, Ash);
                q.p.r.Rest(q.p.at + q.p.turn * V(0f, 0.43f, -0.05f), KitRest.Bearing(q.p.turn, 180f), RestPose.Seat, 3);
                q.p.Block(Lava, V(-1.1f, 0f, 0.25f), V(1.1f, 0.9f, 0.45f), 0.05f, 0.04f);
            }));
        foreach (float r in new[] { 241.5f, 234f, 227f }) foreach (float e in new[] { -1f, 1f }) Put(plan, "stair lamp", r, e * 3.9f, Level(2), q => { q.p.Block(Lava, V(-0.32f, 0f, -0.32f), V(0.32f, 1.3f, 0.32f), 0.12f, 0.12f, Rust); q.p.Lantern(V(0f, 1.3f, 0f), 0.46f, ConePen.Amber); });
        for (int k = 0; k < 8; k++)
        {
            float s = k < 4 ? -30f + 6.6f * k : 7.5f + 9f * (k - 4);
            int seed = k;
            Put(plan, "market lines", 233.5f, s, Level(2), q =>
            {
                foreach (float z in new[] { -7.6f, 7.6f }) { q.p.Bar(Ohia, V(0f, 0f, z), V(0f, 4.5f, z), 0.16f, SolidShape.Round); q.p.Block(Lava, V(-0.25f, 0f, z - 0.25f), V(0.25f, 0.4f, z + 0.25f), 0.05f, 0.05f); }
                q.p.Floats(V(0f, 4.4f, -7.6f), V(0f, 4.4f, 7.6f), 0.75f, 13, 200 + seed, 0.32f, 0.5f);
                if (seed is not 3 and not 7) q.p.Floats(V(0f, 4.4f, -7.6f), V(seed < 4 ? 6.6f : 9f, 4.4f, 7.6f), 0.95f, 13, 230 + seed, 0.28f, 0.35f);
            });
        }
    }

    public static void Goat(ConePen p, Vector3 foot, float turn, int seed, bool laden) => p.Moved(foot, turn, () =>
    {
        string coat = ConePen.Pick(new[] { CityLooks.Linen, Rust, CityLooks.DarkWood, Ash }, seed, 1);
        new Grown(p.r) { at = p.at, turn = p.turn }.Tube(new[] { V(0f, 0.62f, -0.48f), V(0f, 0.66f, -0.2f), V(0f, 0.63f, 0.2f), V(0f, 0.6f, 0.48f) }, t => 0.12f + 0.1f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => coat);
        p.Bar(coat, V(0f, 0.68f, -0.42f), V(0f, 0.98f, -0.6f), 0.15f);
        p.Solid(SolidShape.Box, coat, V(0f, 1.02f, -0.7f), V(0.14f, 0.16f, 0.3f), 0f, 20f);
        foreach (float e in new[] { -1f, 1f })
        {
            p.Bar(Lava, V(0.05f * e, 1.1f, -0.6f), V(0.13f * e, 1.36f, -0.38f), 0.045f);
            foreach (float z in new[] { -0.36f, 0.38f }) p.Bar(coat, V(0.11f * e, 0.55f, z), V(0.11f * e, 0f, z + 0.03f), 0.075f);
            if (laden) p.Block(CityLooks.WornPlank, V(e > 0f ? 0.2f : -0.52f, 0.45f, -0.25f), V(e > 0f ? 0.52f : -0.2f, 0.82f, 0.28f));
        }
        if (laden) p.Solid(SolidShape.Box, CityLooks.FlameDeep, V(0f, 0.86f, 0f), V(0.5f, 0.05f, 0.5f));
        p.Solid(SolidShape.Cone, coat, V(0f, 0.72f, 0.56f), V(0.07f, 0.16f, 0.07f), 0f, 40f);
    });

    static void Landing(SettlementPlan plan)
    {
        Put(plan, "sheer legs", 296.5f, 15.5f, Level(0), q =>
        {
            foreach (float e in new[] { -1.5f, 1.5f }) q.p.Bar(Ohia, V(e, 0f, 0f), V(0f, 7.6f, -3.4f), 0.24f, SolidShape.Round);
            q.p.Bar(CityLooks.Rope, V(0f, 7.5f, -3.4f), V(0f, 0.3f, 4.6f), 0.05f);
            q.p.Bar(CityLooks.Rope, V(0f, 7.5f, -3.4f), V(0f, 2.9f, -3.4f), 0.04f);
            ConeRooms.Crate(q.p, V(0f, 2.3f, -3.4f), 5);
            q.p.Block(Lava, V(-0.5f, 0f, 4.2f), V(0.5f, 0.7f, 5f), 0.1f, 0.1f);
        });
        for (int k = 0; k < 9; k++)
        {
            int seed = k;
            Put(plan, "cargo", 291f + 1.15f * (k % 3), 17.5f + 1.25f * (k / 3) + (k % 3) * 0.1f, Level(0), q => { ConeRooms.Crate(q.p, Vector3.zero, seed); if (seed % 3 == 0) ConeRooms.Crate(q.p, V(0f, 0.6f, 0f), seed + 5); });
        }
        Put(plan, "pumice heap", 284f, 24f, Level(0), q =>
        {
            for (int k = 0; k < 40; k++) { float a = 137.5f * k, out_ = 2f * Mathf.Sqrt(k / 40f); q.p.Block(ConePen.Pick(ConePen.Pumices, k, 1), ConePen.Way(a) * out_ + V(-0.32f, 0.9f * (1f - out_ / 2.1f), -0.28f), ConePen.Way(a) * out_ + V(0.32f, 0.32f + 0.95f * (1f - out_ / 2.1f), 0.28f), 0.09f, 0.08f); }
        });
        foreach (var (r, s, seed) in new[] { (292f, -31f, 1), (292.5f, -40.5f, 2), (289f, -48f, 3) })
            Put(plan, "net rack", r, s, ConeLandingGround.HeightAt(ConeLandingGround.At(r, s).x, ConeLandingGround.At(r, s).y), q =>
            {
                foreach (float e in new[] { -2.4f, 0f, 2.4f }) q.p.Bar(Ohia, V(e, -0.2f, 0f), V(e, 2.1f, 0f), 0.12f, SolidShape.Round);
                q.p.Bar(Ohia, V(-2.6f, 2.05f, 0f), V(2.6f, 2.05f, 0f), 0.09f, SolidShape.Round);
                if (seed == 2) for (int k = 0; k < 14; k++) q.p.Both(k % 3 == 0 ? CityLooks.Madder : CityLooks.Stockfish, V(-2.3f + 0.34f * k, 2f, 0f), V(-2.05f + 0.34f * k, 2f, 0f), V(-2.1f + 0.34f * k, 1.2f, 0.04f), V(-2.25f + 0.34f * k, 1.1f, 0.04f));
                else HomeParts.Net(q.p.r, V(-2.4f, 2.02f, 0.03f), V(2.4f, 2.02f, 0.03f), 1.4f, 0.15f, seed, 0.3f);
                for (int k = 0; k < 6; k++) q.p.Ball(V(-2.1f + 0.8f * k, 0.55f + 0.1f * (k % 2), 0.1f), 0.22f, ConePen.Glasses[k % 5], 7);
            });
        Put(plan, "slip", 290f, -58f, 1.6f, q =>
        {
            for (int k = 0; k < 7; k++) q.p.Bar(ConePen.TreeFern, V(-1.8f, q.Ground(V(0f, 0f, 6f - 2.4f * k)) + 0.08f, 6f - 2.4f * k), V(1.8f, q.Ground(V(0f, 0f, 6f - 2.4f * k)) + 0.08f, 6f - 2.4f * k), 0.22f, SolidShape.Round);
            float up = q.Ground(Vector3.zero) + 0.75f;
            q.p.Bar(Ohia, V(0f, up, -4.6f), V(0f, up + 0.25f, 5f), 0.3f);
            for (int k = 0; k < 11; k++)
            {
                float z = -4.2f + 0.85f * k, wide = 1.45f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (k + 1.2f) / 13.4f)), 0.6f);
                foreach (float e in new[] { -1f, 1f })
                {
                    q.p.Bar(Ohia, V(0f, up + 0.05f, z), V(e * wide * 0.8f, up + 0.42f, z), 0.12f);
                    q.p.Bar(Ohia, V(e * wide * 0.8f, up + 0.4f, z), V(e * wide, up + 1.5f, z), 0.11f);
                }
            }
            foreach (float e in new[] { -1f, 1f })
                for (int row = 0; row < 2; row++)
                    for (int k = 0; k < 10; k++)
                    {
                        float W(int j) => e * (1.45f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (j + 1.2f) / 13.4f)), 0.6f) * 0.82f + 0.07f);
                        q.p.Both(CityLooks.FreshPlank, V(W(k), up + 0.4f + 0.3f * row, -4.2f + 0.85f * k), V(W(k + 1), up + 0.4f + 0.3f * row, -3.35f + 0.85f * k), V(W(k + 1) + e * 0.06f, up + 0.68f + 0.3f * row, -3.35f + 0.85f * k), V(W(k) + e * 0.06f, up + 0.68f + 0.3f * row, -4.2f + 0.85f * k));
                    }
            foreach (float e in new[] { -1f, 1f }) foreach (float z in new[] { -2.5f, 2f }) q.p.Bar(ConePen.TreeFern, V(e * 2.6f, up - 0.9f, z), V(e * 1.3f, up + 1f, z), 0.16f, SolidShape.Round);
            for (int k = 0; k < 6; k++) q.p.Block(CityLooks.FreshPlank, V(3.2f, up - 0.75f + 0.13f * k, -2.5f + 0.1f * k), V(4.1f, up - 0.65f + 0.13f * k, 2.5f));
        });
        foreach (var (r, s, turn, k) in new[] { (283f, 9.3f, 60f, 1), (281.8f, 7.6f, 100f, 2), (287f, 31f, -90f, 3) }) Put(plan, "goat", r, s, Level(0), q => Goat(q.p, Vector3.zero, turn, k, k != 2));
    }

    static void Yards(SettlementPlan plan)
    {
        for (int k = 0; k < 5; k++)
        {
            int seed = k;
            string glass = ConePen.Glasses[k];
            Put(plan, "cullet heap", 265f, 6.4f + 2.6f * k, Level(1), q =>
            {
                for (int i = 0; i < 26; i++) { float a = 137.5f * i, out_ = 0.95f * Mathf.Sqrt(i / 26f); q.p.Solid(SolidShape.Pyramid, glass, ConePen.Way(a) * out_ + V(0f, 0.1f + 0.55f * (1f - out_), 0f), V(0.32f, 0.3f, 0.22f), 57f * i, 40f * i); }
                q.p.As(GrownShown.Plain, () => q.p.Turned(Vector3.zero, new[] { new Vector2(1f, 0f), new Vector2(0f, 0.8f) }, 6, glass));
                _ = seed;
            });
        }
        Put(plan, "float rack", 261.2f, 25.4f, Level(1), q =>
        {
            foreach (float e in new[] { -2.2f, 2.2f }) q.p.Bar(Ohia, V(0f, 0f, e), V(0f, 2.9f, e), 0.14f, SolidShape.Round);
            foreach (float y in new[] { 1f, 1.9f, 2.8f }) { q.p.Bar(Ohia, V(0f, y, -2.4f), V(0f, y, 2.4f), 0.08f); for (int k = 0; k < 8; k++) q.p.Float(V(0f, y, -1.95f + 0.55f * k), 0.08f, 0.34f + 0.12f * U(k, (int)(y * 9f), 9091), ConePen.Glasses[(k + (int)(y * 3f)) % 5], k % 3 == 0); }
        });
        Put(plan, "pot yard", 262.4f, 45f, Level(1), q =>
        {
            for (int k = 0; k < 26; k++) q.p.Jar(V(-6f + 1.05f * (k % 13) + 0.2f * U(k, 1, 9093), 0.02f, -1.1f + 1.3f * (k / 13) + 0.3f * U(k, 2, 9093)), 0.42f + 0.4f * U(k, 3, 9093), 0.5f + 0.7f * U(k, 4, 9093), ConePen.Pick(new[] { Rust, Ash, Clinker, Rust, Pumice }, k, 5), 9);
        });
        Put(plan, "clay pit", 262f, 36.4f, Level(1), q =>
        {
            q.p.Lathe(Vector3.zero, new[] { new Vector2(1.6f, 0f), new Vector2(1.6f, 0.5f), new Vector2(1.3f, 0.5f), new Vector2(1.3f, 0.36f), new Vector2(0f, 0.37f) }, 14, (i, j) => j == 3 ? Rust : ConePen.Pick(ConePen.Lavas, i, j));
        });
        Put(plan, "charcoal", 261.6f, 36.6f, Level(1), q => { for (int k = 0; k < 14; k++) q.p.Solid(SolidShape.Dome, CityLooks.Soot, ConePen.Way(137f * k) * (0.9f * Mathf.Sqrt(k / 14f)) + V(0f, 0.2f, 0f), V(0.7f, 0.5f, 0.6f), 40f * k); });
        foreach (var (r, s, turn, k) in new[] { (262.6f, -3.8f, 200f, 4), (263.6f, 21.2f, 80f, 5) }) Put(plan, "goat", r, s, Level(1), q => Goat(q.p, Vector3.zero, turn, k, true));
    }

    static void Water(SettlementPlan plan, string name, int k, float r, float s) => Put(plan, name, r, s, Level(k), q =>
    {
        if (k == 6 && s < -20f)
        {
            var p = q.p;
            for (int i = 0; i < 26; i++)
            {
                float a = Mathf.PI * i / 25f, x = -Mathf.Cos(a) * 3.1f, y = Mathf.Sin(a) * 3.6f;
                p.Solid(SolidShape.Dome, ConePen.Pick(ConePen.Clinkers, i, 3), V(x, y, 1.2f + 0.5f * U(i, 5, 9101)), V(1.7f, 1.5f, 2.4f), 50f * i, 20f * U(i, 6, 9101));
            }
            p.Lathe(V(0f, 0f, 1.9f), new[] { new Vector2(2.7f, 0f), new Vector2(2.5f, 2.2f), new Vector2(1.2f, 3.3f), new Vector2(0.05f, 3.5f) }, 14, (_, _) => CityLooks.Soot, 90f, -90f, true);
            p.Lathe(Vector3.zero, new[] { new Vector2(2.3f, 0f), new Vector2(2.3f, 0.6f), new Vector2(1.9f, 0.6f), new Vector2(1.9f, 0.42f) }, 18, (i, j) => ConePen.Pick(ConePen.Lavas, i, j));
            p.Lathe(Vector3.zero, new[] { new Vector2(1.95f, 0.45f), new Vector2(0.01f, 0.455f) }, 18, (_, _) => CityLooks.SpringWater);
            for (int i = 0; i < 6; i++) p.Poly(i % 2 == 0 ? ConePen.Clear : CityLooks.SpringWater, Vector3.back, V(-0.5f + 0.16f * i, 0.45f, 0.7f), V(-0.34f + 0.16f * i, 0.45f, 0.7f), V(-0.34f + 0.16f * i, 2.3f, 1.3f), V(-0.5f + 0.16f * i, 2.3f, 1.3f));
            for (int i = 0; i < 7; i++) p.FernPlant(V(-3.3f + 1.1f * i, i is 0 or 6 ? 0f : 2.9f + 0.8f * Mathf.Sin(i), i is 0 or 6 ? -0.2f : 0.6f), 0.95f, i);
            p.Lantern(V(2.5f, 0.55f, -0.6f), 0.34f, ConePen.Blue);
            return;
        }
        bool big = k is 0 or 2;
        float reach = big ? 1.75f : 1.05f;
        q.p.Lathe(Vector3.zero, new[] { new Vector2(reach + 0.35f, 0f), new Vector2(reach + 0.35f, 0.16f), new Vector2(reach, 0.16f), new Vector2(reach * 1.05f, 0.66f), new Vector2(reach * 0.86f, 0.66f), new Vector2(reach * 0.82f, 0.5f) }, 14, (i, j) => ConePen.Pick(j < 2 ? ConePen.Lavas : ConePen.Clinkers, i, j + k));
        q.p.Lathe(Vector3.zero, new[] { new Vector2(reach * 0.88f, 0.52f), new Vector2(0.01f, 0.525f) }, 14, (_, _) => CityLooks.SpringWater);
        q.p.Turned(Vector3.zero, new[] { new Vector2(0.26f, 0.4f), new Vector2(0.18f, 1f), new Vector2(0.3f, 1.35f), new Vector2(0.1f, 1.6f), new Vector2(0f, big ? 2.2f : 1.7f) }, 10, Pumice);
        for (int i = 0; i < 4; i++) q.p.Bar(ConePen.Clear, V(0f, 1.25f, 0f) + ConePen.Way(90f * i + 45f) * 0.25f, V(0f, 0.55f, 0f) + ConePen.Way(90f * i + 45f) * 0.62f, 0.06f);
        q.p.Lantern(V(0f, big ? 2.15f : 1.65f, 0f), 0.36f, ConePen.Blue);
        for (int i = 0; i < 2; i++) q.p.Jar(ConePen.Way(70f + 150f * i) * (reach + 0.62f), 0.36f, 0.5f, i == 0 ? Rust : Ash, 8);
    });

    static void Springs(SettlementPlan plan)
    {
        var steps = new[] { (0.1f, 0f, 5f, 1.1f), (-1.1f, -1.9f, 5.2f, 1.9f), (-2.3f, 1.3f, 6.2f, 2.7f), (-3.6f, -0.9f, 7.4f, 3.6f), (-4.75f, 0.6f, 9.2f, 4.6f) };
        Put(plan, "hot pools", 213.9f, -43.5f, Level(3), q =>
        {
            const int n = 26;
            for (int k = 0; k < steps.Length; k++)
            {
                var (y, x, wide, deep) = steps[k];
                float drop = k == steps.Length - 1 ? 5.55f + y : y - steps[k + 1].Item1 + 0.25f;
                Vector3 P(int i, float grow, float up)
                {
                    float a = Mathf.PI * i / n, lobes = 1f + 0.055f * Mathf.Sin(5f * a + 2f * k);
                    return V(x - Mathf.Cos(a) * (wide * 0.5f + grow) * lobes, y + up, 0.2f - Mathf.Sin(a) * (deep + grow) * lobes);
                }
                for (int i = 0; i < n; i++)
                {
                    var out_ = P(i, 1f, 0f) - P(i, 0f, 0f);
                    q.p.Poly(CityLooks.SpringWater, Vector3.up, V(x, y, 0.6f), P(i, -0.1f, 0f), P(i + 1, -0.1f, 0f));
                    q.p.Poly(Pumice, Vector3.up, P(i, 0.03f, 0.09f), P(i + 1, 0.03f, 0.09f), P(i + 1, -0.13f, 0.06f), P(i, -0.13f, 0.06f));
                    for (int j = 0; j < 3; j++)
                    {
                        float t0 = j / 3f, t1 = (j + 1) / 3f;
                        string look = U(k, i, 9197) < 0.3f ? ConePen.Warm : j == 2 && U(k, i, 9199) < 0.35f ? CityLooks.BreadCrust : CityLooks.Travertine;
                        q.p.Poly(look, out_ + Vector3.up * 0.2f, P(i, 0.03f + 0.3f * t0 * t0, 0.09f - drop * t0), P(i + 1, 0.03f + 0.3f * t0 * t0, 0.09f - drop * t0), P(i + 1, 0.03f + 0.3f * t1 * t1, 0.09f - drop * t1), P(i, 0.03f + 0.3f * t1 * t1, 0.09f - drop * t1));
                    }
                    if (i is 8 or 9 or 17) q.p.Poly(CityLooks.SpringWater, out_, P(i, 0.06f, 0.1f), P(i + 1, 0.06f, 0.1f), P(i + 1, 0.42f, 0.12f - drop), P(i, 0.42f, 0.12f - drop));
                }
            }
        });
        Put(plan, "washing place", 219.8f, -46.5f, Level(2), q =>
        {
            foreach (float e in new[] { -2.2f, 2.2f }) q.p.Bar(Ohia, V(e, 0f, 0f), V(e, 2.1f, 0f), 0.12f, SolidShape.Round);
            q.p.Washing(V(-2.2f, 2.05f, 0f), V(2.2f, 2.05f, 0f), 0.12f, 6, 9);
            q.p.Block(Sheen, V(-1.6f, 0f, 1f), V(1.6f, 0.4f, 1.7f), 0.05f, 0.05f, Ash);
        });
    }

    static void LookUp(SettlementPlan plan)
    {
        Put(plan, "wind rose", 188.6f, 11.4f, Level(4), q =>
        {
            var p = q.p;
            for (int ring = 0; ring < 4; ring++)
            {
                int n = 32;
                for (int i = 0; i < n; i++)
                {
                    float a0 = 360f * i / n, a1 = 360f * (i + 1f) / n, r0 = ring * 1.25f, r1 = r0 + 1.25f;
                    Vector3 P(float a, float reach) => ConePen.Way(a) * reach + V(0f, 0.045f, 0f);
                    bool ray = ring < 3 && i % 4 == 0 || ring == 1 && i % 2 == 0;
                    p.Poly(ray ? ConePen.Glasses[i / 4 % 5] : ring == 3 ? (i % 2 == 0 ? Pumice : Lava) : ConePen.Pick(ConePen.Lavas, ring, i), Vector3.up, P(a0, r0), P(a1, r0), P(a1, r1), P(a0, r1));
                }
            }
            p.Lathe(Vector3.zero, new[] { new Vector2(0.85f, 0f), new Vector2(0.7f, 0.7f), new Vector2(0.35f, 0.9f) }, 12, (i, _) => ConePen.Pick(ConePen.Clinkers, i, 4));
            p.Bar(Ohia, V(0f, 0.7f, 0f), V(0f, 13f, 0f), 0.34f, SolidShape.Round);
            p.Bar(Ohia, V(-1.2f, 12.4f, 0f), V(2.8f, 12.4f, 0f), 0.14f, SolidShape.Round);
            string[] tail = { CityLooks.FlameDeep, CityLooks.Saffron, CityLooks.Linen };
            for (int t = 0; t < 3; t++)
                for (int k = 0; k < 9; k++)
                {
                    Vector3 S(int j, float w) => V(2.7f - 0.9f * t + 0.95f * j, 12.2f - 1.15f * t - 0.11f * j - w + 0.22f * Mathf.Sin(j * 0.9f + t), 0.35f * Mathf.Sin(j * 0.8f + t * 2f));
                    p.Both(tail[t], S(k, 0f), S(k + 1, 0f), S(k + 1, 0.85f - 0.06f * (k + 1)), S(k, 0.85f - 0.06f * k));
                }
            p.Ball(V(0f, 13.2f, 0f), 0.7f, ConePen.Blue, 12);
            for (int k = 0; k < 5; k++)
            {
                float a = -64f + 32f * k;
                p.Moved(ConePen.Way(a) * 6.1f, a, () =>
                {
                    if (Mathf.Abs(a) > 60f) return;
                    p.Block(Sheen, V(-1.25f, 0f, -0.75f), V(1.25f, 0.4f, 0.1f), 0.03f, 0.03f, Ash);
                    p.Poly(Ash, V(0f, 0.6f, -1f), V(-1.2f, 0.4f, 0.05f), V(1.2f, 0.4f, 0.05f), V(1.2f, 1.05f, 0.85f), V(-1.2f, 1.05f, 0.85f));
                    foreach (float e in new[] { -1f, 1f }) p.Poly(Lava, V(e, 0f, 0f), V(1.2f * e, 0f, 0.05f), V(1.2f * e, 0.4f, 0.05f), V(1.2f * e, 1.05f, 0.85f), V(1.2f * e, 0f, 0.95f));
                    p.Poly(Lava, Vector3.forward, V(-1.2f, 0f, 0.95f), V(1.2f, 0f, 0.95f), V(1.2f, 1.05f, 0.85f), V(-1.2f, 1.05f, 0.85f));
                });
            }
        });
        foreach (float s in new[] { 5.1f, 17.9f }) Put(plan, "ohia", 185f, s, Level(4), q => { q.p.Block(Lava, V(-0.7f, 0f, -0.7f), V(0.7f, 0.5f, 0.7f), 0.05f, 0.05f, CityLooks.Soot); q.p.OhiaTree(V(0f, 0.4f, 0f), 4.2f, (int)s, 0.6f); });
    }

    static void Greens(SettlementPlan plan)
    {
        int n = 0;
        foreach (var (name, k, r, s, along, deep) in ConeLanding.Greens)
        {
            int which = n++;
            Put(plan, name, r, s, Level(k), q =>
            {
                var p = q.p;
                int cols = Mathf.RoundToInt(along * 1.8f), rows = Mathf.RoundToInt((deep - 0.8f) * 1.8f);
                for (int i = 0; i < cols; i++)
                    for (int j = 0; j < rows; j++)
                    {
                        float a = s - along * 0.5f + along * i / cols, b = a + along / cols, c = r - deep * 0.5f + 0.4f + (deep - 0.8f) * j / rows, d = c + (deep - 0.8f) / rows;
                        p.Poly(U(which * 7 + i, j, 9111) < 0.6f ? CityLooks.Turf : U(which * 7 + i, j, 9111) < 0.85f ? CityLooks.Mossed : CityLooks.LeafDeep, Vector3.up, q.On(c, a, 0.03f), q.On(c, b, 0.03f), q.On(d, b, 0.03f), q.On(d, a, 0.03f));
                    }
                for (int i = 0; i < 70; i++) p.FernPlant(q.On(r - deep * 0.42f + deep * 0.84f * U(which, i, 9113), s + along * 0.48f * (U(which, i, 9115) < 0.5f ? -1f : 1f) * (0.8f + 0.2f * U(which, i, 9117)), 0.02f), 0.22f + 0.16f * U(which, i, 9119), i);
                p.Moved(q.On(r - 1.2f, s - along * 0.27f), 0f, () =>
                {
                    for (int i = 0; i < 24; i++) { float a = 137.5f * i, out_ = 1.75f * Mathf.Sqrt(i / 24f), up = 1.25f * (1f - out_ / 1.9f); p.Block(ConePen.Pick(ConePen.Pumices, which, i), ConePen.Way(a) * out_ + V(-0.45f, 0f, -0.42f), ConePen.Way(a) * out_ + V(0.45f, 0.24f + up, 0.42f), 0.08f, 0.08f); }
                });
                p.Moved(q.On(r - 0.6f, s + along * 0.25f), 15f, () =>
                {
                    foreach (float e in new[] { -1.5f, 1.5f }) foreach (float z in new[] { -0.8f, 0.8f }) p.Bar(ConePen.TreeFern, V(e, 0f, z), V(e, 2.7f, 0f), 0.16f, SolidShape.Round);
                    p.Bar(ConePen.TreeFern, V(-1.8f, 2.7f, 0f), V(1.8f, 2.7f, 0f), 0.18f, SolidShape.Round);
                    foreach (float e in new[] { -0.65f, 0.65f }) { foreach (float z in new[] { -0.22f, 0.22f }) p.Bar(CityLooks.Rope, V(e + z, 2.65f, 0f), V(e + z, 0.55f, 0.3f * e), 0.03f); p.Block(Ohia, V(e - 0.28f, 0.5f, 0.3f * e - 0.12f), V(e + 0.28f, 0.56f, 0.3f * e + 0.12f)); }
                });
                for (int i = 0; i < 9; i++) p.Lathe(q.On(r + deep * 0.3f, s - along * 0.4f + 0.95f * i), new[] { new Vector2(0.34f, 0.03f), new Vector2(0.3f, 0.16f + 0.05f * (i % 3)), new Vector2(0.02f, 0.17f + 0.05f * (i % 3)) }, 9, (_, j) => j == 0 ? Lava : ConePen.Glasses[i % 5]);
                p.Moved(q.On(r - deep * 0.36f, s + 0.5f), 0f, () => { p.Block(Sheen, V(-1.2f, 0f, -0.3f), V(1.2f, 0.42f, 0.3f), 0.04f, 0.04f, Ash); });
                p.Lamp(q.On(r + deep * 0.38f, s + along * 0.4f), 1.4f, which, ConePen.Glasses[which]);
                if (which > 0) { p.Block(Lava, q.On(r - deep * 0.3f, s + along * 0.42f) + V(-0.7f, 0f, -0.7f), q.On(r - deep * 0.3f, s + along * 0.42f) + V(0.7f, 0.4f, 0.7f), 0.05f, 0.05f, CityLooks.Soot); p.OhiaTree(q.On(r - deep * 0.3f, s + along * 0.42f, 0.3f), 4.6f, 90 + which, 0.6f); }
            });
        }
    }

    static void Overhead(SettlementPlan plan)
    {
        foreach (var (k, a, b) in new[] { (3, -17.6f, -24.5f), (4, -17.4f, -22f), (5, -17.6f, -21.6f) })
        {
            float r = ConeLandingGround.Backs[k] + 8.5f, mid = (a + b) * 0.5f, half = Mathf.Abs(a - b) * 0.5f;
            Put(plan, "over the steps", r, mid, Level(k), q =>
            {
                var p = q.p;
                if (k != 3)
                {
                    for (int side = 0; side < 2; side++)
                    {
                        var f = new ConeWallForm { from = V(side == 0 ? -half : half, 3.55f, side == 0 ? 0.1f : 2f), along = V(side == 0 ? 1f : -1f, 0f, 0f), face = V(0f, 0f, side == 0 ? -1f : 1f), length = half * 2f, high = 1.95f, thick = 0.25f, batter = 0f, tones = ConePen.Pumices, seed = 400 + k + side, lined = false, course = 0.4f, stone = 0.7f };
                        f.holes.Add(new ConeHole { at = half, sill = 0.45f, wide = 1.1f, high = 1.1f, glass = k == 4 ? ConePen.Ruby : ConePen.Blue, trim = Rust });
                        p.Wall(f);
                    }
                    p.Poly(Ohia, Vector3.down, V(-half, 3.55f, 0.1f), V(half, 3.55f, 0.1f), V(half, 3.55f, 2f), V(-half, 3.55f, 2f));
                    p.Poly(Rust, Vector3.up, V(-half, 5.5f, 0f), V(half, 5.5f, 0f), V(half, 5.5f, 2.1f), V(-half, 5.5f, 2.1f));
                    foreach (float x in new[] { -half + 0.5f, 0f, half - 0.5f }) p.Bar(Ohia, V(x, 3.5f, -0.1f), V(x, 3.5f, 2.2f), 0.18f);
                    p.Lantern(V(0.75f, 2.95f, 0.6f), 0.3f, k == 4 ? ConePen.Amber : ConePen.Ruby);
                    p.Lit(V(0f, 4.6f, 1f), 1f);
                }
                p.Washing(V(-half, 4.9f, 3.4f), V(half, 5.2f, 3.4f), 0.2f, 4, 40 + k);
                p.Floats(V(-half, 6.6f, 6f), V(half, 6.9f, 6f), 0.35f, 6, 45 + k, 0.24f, 0.6f);
                p.Floats(V(-half, 3.4f, -0.7f), V(half, 3.4f, -0.7f), 0.3f, 6, 48 + k, 0.24f, 0.7f);
            });
        }
        for (int k = 3; k < 6; k++)
            foreach (var (s, seed) in new[] { (-10.8f, 1), (12f, 2), (22.8f, 3), (-28.6f, 4), (-37f, 5), (41f, 6) })
            {
                if (k == 4 && s is > 3f and < 20f || k == 5 && s > 30f || k == 3 && s < -20f) continue;
                float r = ConeLanding.StreetMiddle(k), wide = ConeLandingGround.Front(k) - ConeLandingGround.Backs[k] - 8.5f;
                int number = k * 10 + seed;
                Put(plan, "over the street", r, s, Level(k), q =>
                {
                    float front = -(ConeLandingGround.Front(k) - r) - 0.7f, back = r - ConeLandingGround.Backs[k] - 8.6f;
                    if (number % 3 != 0)
                    {
                        q.p.Bar(Ohia, V(0f, 0f, front + 0.1f), V(0f, 3.4f, front + 0.1f), 0.12f, SolidShape.Round);
                        if (number % 2 == 0) q.p.Washing(V(0f, 3.3f, front + 0.1f), V(0.4f, 4.5f, back), 0.25f, 6, number);
                        else q.p.Floats(V(0f, 3.3f, front + 0.1f), V(0.4f, 4.5f, back), 0.35f, 10, number, 0.25f, 0.45f);
                        return;
                    }
                    foreach (float e in new[] { -1.7f, 1.7f }) q.p.Bar(Ohia, V(e, 0f, front + 0.1f), V(e, 3.05f, front + 0.1f), 0.12f, SolidShape.Round);
                    q.p.Cloth(number % 2 == 0 ? CityLooks.FlameDeep : Fern, V(-1.8f, 3f, front), V(1.8f, 3f, front), V(1.8f, 4.3f, back), V(-1.8f, 4.3f, back), 0.35f, 6, 6, number % 2 == 0 ? CityLooks.Saffron : ConePen.TreeFern);
                    _ = wide;
                });
            }
    }

    public static void Standing(ConePen p, Vector3 foot, float high, int seed)
    {
        float w = high * 0.17f;
        p.Moved(foot, 40f * U(seed, 1, 9121) - 20f, () =>
        {
            var lean = V(0.09f * high * (U(seed, 2, 9121) - 0.5f), high, 0.09f * high * (U(seed, 3, 9121) - 0.5f));
            Vector3 P(int i, float grow, float t) { float a = 0.7854f + 1.5708f * i; return Vector3.Lerp(Vector3.down * 0.6f, lean, t) + V(Mathf.Cos(a) * w * grow * 1.5f, 0f, Mathf.Sin(a) * w * grow * 0.9f); }
            for (int i = 0; i < 4; i++)
            {
                var n = P(i, 1f, 0f) + P(i + 1, 1f, 0f) - Vector3.down * 1.2f;
                p.Poly(ConePen.Pick(ConePen.Lavas, seed, i), n, P(i, 1f, 0f), P(i + 1, 1f, 0f), P(i + 1, 1.08f, 0.55f), P(i, 1.08f, 0.55f));
                p.Poly(ConePen.Pick(ConePen.Clinkers, seed, i), n, P(i, 1.08f, 0.55f), P(i + 1, 1.08f, 0.55f), P(i + 1, 0.55f, 0.97f), P(i, 0.55f, 0.97f));
                p.Poly(Sheen, Vector3.up, P(i, 0.55f, 0.97f), P(i + 1, 0.55f, 0.97f), lean * 1.04f);
            }
            p.Solid(SolidShape.Box, seed % 2 == 0 ? ConePen.Ruby : ConePen.Amber, lean * 0.72f + V(0f, 0f, -w * 0.95f), V(w * 0.5f, w * 0.9f, 0.08f));
        });
    }

    static void Stones(SettlementPlan plan)
    {
        for (int k = 1; k < 7; k++)
            foreach (float e in new[] { -1f, 1f })
                for (int i = 0; i < 2; i++)
                {
                    bool road = k == 2;
                    float r = road ? ConeLanding.StreetMiddle(2) + (i == 0 ? -4.2f : 4.2f) : ConeLanding.StreetMiddle(k) + (i == 0 ? -3f : 2f), s = e * (i == 0 || road ? 64f : 66.5f);
                    int seed = k * 4 + i + (e > 0f ? 2 : 0);
                    var at = ConeLandingGround.At(r, s);
                    Put(plan, road ? "gate stone" : "standing stone", r, s, ConeLandingGround.HeightAt(at.x, at.y), q =>
                    {
                        Standing(q.p, Vector3.zero, road ? 6.4f : 2.8f + 1.4f * U(seed, 5, 9123), seed);
                        if (road && i == 0) q.p.Floats(V(0f, 5.4f, 0f), V(0f, 5.4f, -8.4f), 0.7f, 9, seed, 0.34f, 0.6f);
                        if (road) q.p.Lamp(V(-1.6f * e, 0f, i == 0 ? -1f : 1f), 1.3f, seed, ConePen.Ruby);
                    });
                }
        for (int k = 0; k < 10; k++)
        {
            float e = k % 2 == 0 ? -1f : 1f, s = e * (76f + 13f * (k / 2)), r = ConeLanding.StreetMiddle(2) + 14f * (Mathf.Abs(s) - 60f) / 90f + (k % 4 < 2 ? 3f : -3f);
            var at = ConeLandingGround.At(r, s);
            int seed = 60 + k;
            Put(plan, "standing stone", r, s, ConeLandingGround.HeightAt(at.x, at.y), q => Standing(q.p, Vector3.zero, 2.6f, seed));
        }
    }

    static void Rim(SettlementPlan plan)
    {
        var c = ConeLandingGround.At(ConeLandingGround.PlatformAt - 1f, 0f);
        float top = ConeLandingGround.Platform;
        var plume = plan.buildings.Find(b => b.kit == ConeLandingData.Tower).at;
        var tower = new Vector3(plume.x - c.x, 0f, plume.y - c.y);
        for (int k = 0; k < 36; k++)
        {
            float a0 = 10f * k, a1 = a0 + 10f, away = Mathf.Abs(Mathf.DeltaAngle(a0 + 5f, 180f));
            int seed = k;
            var recipe = new KitRecipe("plain", "platform edge", BuildingRole.Street, true, 1f, 1f, k);
            var p = new ConePen(recipe);
            Vector3 P(float a, float reach, float y) => ConePen.Way(a) * reach + Vector3.up * y;
            for (int i = 0; i < 4; i++) p.Poly(ConePen.Pick(ConePen.Lavas, k, i, 9131), Vector3.up, P(a0, 17.6f + 1.2f * i, 0.02f), P(a1, 17.6f + 1.2f * i, 0.02f), P(a1, 18.75f + 1.2f * i, 0.02f), P(a0, 18.75f + 1.2f * i, 0.02f));
            plan.pieces.Add((recipe, new Vector3(c.x, top, c.y), 0f));
            if (away < 9f || away > 170f || (tower - P(a0 + 5f, 22.6f, 0f)).magnitude < 4.2f) continue;
            p.Poly(Clinker, -ConePen.Way(a0 + 5f), P(a0, 22.3f, 0f), P(a1, 22.3f, 0f), P(a1, 22.35f, 0.95f), P(a0, 22.35f, 0.95f));
            p.Poly(ConePen.Pick(ConePen.Rusts, k, 3), Vector3.up, P(a0, 22.35f, 0.95f), P(a1, 22.35f, 0.95f), P(a1, 22.9f, 0.95f), P(a0, 22.9f, 0.95f));
            p.Poly(Clinker, ConePen.Way(a0 + 5f), P(a0, 22.9f, 0.95f), P(a1, 22.9f, 0.95f), P(a1, 23.6f, -3f), P(a0, 23.6f, -3f));
            if (k % 3 == 0) p.Lamp(P(a0 + 5f, 22.6f, 0.9f), 0.55f, seed, away > 120f ? ConePen.Ruby : ConePen.Amber);
        }
        Put(plan, "the lip", 50.6f, 0f, top, q =>
        {
            for (int i = 0; i < 9; i++) q.p.Block(i % 3 == 1 ? Rust : Clinker, V(-3.8f + 7.6f * i / 9f, -0.45f, -1.6f), V(-3.8f + 7.6f * (i + 1f) / 9f, 0.02f, 2.4f));
            for (int i = 0; i < 4; i++) q.p.Block(Lava, V(-3.4f + 2f * i, -3.4f, -1.2f), V(-2.7f + 2f * i, -0.4f, 1.9f), 0f, 0.9f);
            for (int i = 0; i < 9; i++) q.p.Bar(ConePen.Obsidian, V(-3.7f + 0.925f * i, 0f, 2.3f), V(-3.7f + 0.925f * i, 0.95f, 2.3f), 0.06f);
            foreach (float y in new[] { 0.5f, 0.95f }) q.p.Bar(ConePen.Obsidian, V(-3.8f, y, 2.3f), V(3.8f, y, 2.3f), 0.07f);
            foreach (float e in new[] { -3.75f, 3.75f }) { q.p.Block(Clinker, V(e - 0.25f, -0.4f, -1.6f), V(e + 0.25f, 0.95f, 2.4f), 0f, 0f); q.p.Lamp(V(e, 0.9f, 1.9f), 0.5f, 3, ConePen.Ruby); }
        });
        plan.decks.Add((new[] { ConeLandingGround.At(53f, 0f), ConeLandingGround.At(48.4f, 0f) }, 3.6f, new[] { top, top }));
        var lake = new KitRecipe("plain", "lake of fire", BuildingRole.Street, true, 1f, 1f, 5);
        var pen = new ConePen(lake);
        for (int i = 0; i < 40; i++) pen.Poly(i % 2 == 0 ? ConePen.Fire : ConePen.White, Vector3.up, Vector3.zero, ConePen.Way(9f * i) * 35f, ConePen.Way(9f * i + 9f) * 35f);
        const int cells = 24;
        Vector3 L(int i, int j) => V((i - cells * 0.5f + 0.85f * (U(i, j, 9133) - 0.5f)) * 2.9f + (j % 2) * 1.2f, 0f, (j - cells * 0.5f + 0.85f * (U(i, j, 9135) - 0.5f)) * 2.9f);
        for (int i = 0; i < cells; i++)
            for (int j = 0; j < cells; j++)
            {
                Vector3 a = L(i, j), b = L(i + 1, j), d = L(i + 1, j + 1), e = L(i, j + 1), m = (a + b + d + e) * 0.25f;
                float out_ = m.magnitude, river = Mathf.Abs(TestGround.Noise(m.x / 11f, m.z / 11f, 9145));
                if (out_ > 34f) continue;
                if (river < 0.13f)
                {
                    pen.Poly(ConePen.White, Vector3.up, a + V(0f, 0.05f, 0f), b + V(0f, 0.05f, 0f), d + V(0f, 0.05f, 0f), e + V(0f, 0.05f, 0f));
                    continue;
                }
                float grow = Mathf.Lerp(0.8f, 0.97f, Mathf.Clamp01(river * 2.2f));
                pen.Poly(ConePen.Pick(new[] { CityLooks.Soot, ConePen.Obsidian, CityLooks.Soot, Clinker }, i, j), Vector3.up, Vector3.Lerp(m, a, grow) + V(0f, 0.14f, 0f), Vector3.Lerp(m, b, grow) + V(0f, 0.14f, 0f), Vector3.Lerp(m, d, grow) + V(0f, 0.14f, 0f), Vector3.Lerp(m, e, grow) + V(0f, 0.14f, 0f));
            }
        for (int k = 0; k < 5; k++) ConeTempleKit.Flames(pen, ConePen.Way(70f * k + 20f) * (8f + 4f * (k % 3)), 1.6f, 4f + 2f * U(k, 1, 9143), 80 + k, 7);
        foreach (float a in new[] { 180f, 140f, 220f, 40f, 320f }) pen.Lit(ConePen.Way(a) * 17f + V(0f, 9f, 0f), 7f, CityLooks.HomeFlameHigh);
        plan.pieces.Add((lake, new Vector3(ConeLandingGround.Middle.x, ConeLandingGround.LakeLevel, ConeLandingGround.Middle.y), 0f));
    }

    static void Planted(SettlementPlan plan)
    {
        int n = 0;
        for (int i = 0; i < 46; i++)
            for (int j = 0; j < 14; j++)
            {
                float s = -172f + 7.6f * (i + 0.8f * U(i, j, 9151)), r = 146f + 11.5f * (j + 0.8f * U(i, j, 9153));
                bool town = r > 150f && ConeLandingGround.Kept(s) > 0f && Mathf.Abs(s) < 70f;
                if (town || r < 158f && Mathf.Abs(s) < 9f || r > ConeLandingGround.Shore(s / r) - 14f || U(i, j, 9155) > (r > 210f ? 0.62f : 0.36f)) continue;
                if (Mathf.Abs(r - ConeLanding.StreetMiddle(2) - 14f * (Mathf.Abs(s) - 60f) / 90f) < 3.2f) continue;
                var at = ConeLandingGround.At(r, s);
                int seed = 300 + n++;
                bool tree = U(i, j, 9157) < 0.6f;
                Put(plan, tree ? "ohia" : "ferns", r, s, ConeLandingGround.HeightAt(at.x, at.y), q =>
                {
                    if (tree) q.p.OhiaTree(Vector3.zero, 3.6f + 3f * U(seed, 1, 9159), seed, 0.3f + 0.35f * U(seed, 2, 9159));
                    else for (int k = 0; k < 6; k++) { var o = ConePen.Way(60f * k + 40f * U(seed, k, 9161)) * (1.7f * U(seed, k, 9163)); q.p.FernPlant(V(o.x, q.Ground(o), o.z), 0.8f + 0.7f * U(seed, k, 9165), seed + k); }
                });
            }
        for (int k = 0; k < 34; k++)
        {
            float e = k % 2 == 0 ? -1f : 1f, r = 103f + 1.4f * k, s = e * (7.5f + 16f * U(k, 1, 9167));
            var at = ConeLandingGround.At(r, s);
            int seed = 700 + k;
            Put(plan, k % 3 == 0 ? "ohia" : "ferns", r, s, ConeLandingGround.HeightAt(at.x, at.y), q =>
            {
                if (seed % 3 == 1) q.p.OhiaTree(Vector3.zero, 2.2f + 1.4f * U(seed, 1, 9169), seed, 0.6f);
                else for (int j = 0; j < 4; j++) { var o = ConePen.Way(90f * j) * (1.2f * U(seed, j, 9171)); q.p.FernPlant(V(o.x, q.Ground(o), o.z), 0.6f + 0.5f * U(seed, j, 9173), seed + j); }
            });
        }
    }

    static void Clutter(SettlementPlan plan)
    {
        foreach (var (k, s) in new[] { (3, -10.95f), (3, 11.55f), (3, 19.5f), (3, 34.6f), (4, -10.95f), (4, -38.2f), (4, -30f), (4, 27.9f), (4, 43.8f), (5, -10.95f), (5, 11.75f), (5, -36.4f), (5, 19.8f), (5, -28f), (1, -12.3f), (1, -19.3f), (0, -34f), (0, -41f) })
        {
            float r = ConeLandingGround.Backs[k] + (k < 2 ? 5.4f : 8.75f);
            int seed = k * 50 + (int)(s * 2f);
            Put(plan, "doorstep things", r, s, Level(k), q =>
            {
                q.p.As(GrownShown.Whole, () =>
                {
                    switch (Mathf.Abs(seed) % 4)
                    {
                        case 0: foreach (float x in new[] { -0.3f, 0.12f, 0.45f }) q.p.Bar(Ohia, V(x, 0f, -0.35f), V(x + 0.05f, 1.75f, 0.05f), 0.04f); for (int k2 = 0; k2 < 5; k2++) q.p.Bar(Ohia, V(-0.45f + 0.09f * k2, 0.05f, -0.42f), V(-0.45f + 0.09f * k2, 0.35f, -0.37f), 0.02f); break;
                        case 1: ConeRooms.Crate(q.p, V(0f, 0f, -0.2f), seed + 200); break;
                        case 2: for (int i = 0; i < 4; i++) q.p.Jar(V(-0.35f + 0.33f * (i % 2), 0f, -0.45f + 0.35f * (i / 2)), 0.32f, 0.4f + 0.12f * i, i % 2 == 0 ? Rust : Ash, 8); break;
                        default: HomeParts.Basket(q.p.r, V(0f, 0f, -0.3f), 0.55f, 0.4f, seed % 2 == 0 ? CityLooks.LeafLight : CityLooks.Saffron, Mathf.Abs(seed)); break;
                    }
                });
            });
        }
        foreach (float s in new[] { -54f, -37.2f, -19.5f, 17.7f, 35.6f, 41f, 48f, 55f })
            Put(plan, "high street bed", s is < -30f and > -40f ? 159.4f : s is 35.6f ? 162f : 156.2f, s, Level(6), q =>
            {
                q.p.Block(Lava, V(-1.1f, 0f, -0.8f), V(1.1f, 0.5f, 0.8f), 0.05f, 0.05f, CityLooks.Soot);
                q.p.OhiaTree(V(-0.3f, 0.4f, 0f), 3.4f, 500 + (int)s, 0.6f);
                q.p.FernPlant(V(0.6f, 0.45f, -0.2f), 0.6f, (int)s);
                q.p.Block(Sheen, V(-1.1f, 0f, -1.45f), V(1.1f, 0.42f, -0.85f), 0.03f, 0.03f, Ash);
            });
        foreach (var (k, r, s, turn, g) in new[] { (3, 209f, 26.6f, 120f, 7), (2, 224.4f, 30.8f, 20f, 8), (5, 176f, 0.8f, 175f, 9) }) Put(plan, "goat", r, s, Level(k), q => Goat(q.p, Vector3.zero, turn, g, g != 7));
    }
}
