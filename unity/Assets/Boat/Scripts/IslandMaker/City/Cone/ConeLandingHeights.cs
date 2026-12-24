using UnityEngine;
using static ConePen;

// The upper town of the cone's landing quarter (ConeLandingWorks): the wind rose under the great vane where everyone looks up, the greens with their swings and pumice heaps, what is hung overhead, the standing stones, the crater's lake of fire.
public static class ConeLandingHeights
{
    internal static void LookUp(SettlementPlan plan)
    {
        ConeSpot.Put(plan, "wind rose", 188.6f, 11.4f, ConeLandingGround.Level(4), q =>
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
        foreach (float s in new[] { 5.1f, 17.9f }) ConeSpot.Put(plan, "ohia", 185f, s, ConeLandingGround.Level(4), q => { q.p.Block(Lava, V(-0.7f, 0f, -0.7f), V(0.7f, 0.5f, 0.7f), 0.05f, 0.05f, CityLooks.Soot); q.p.OhiaTree(V(0f, 0.4f, 0f), 4.2f, (int)s, 0.6f); });
    }

    internal static void Greens(SettlementPlan plan)
    {
        int n = 0;
        foreach (var (name, k, r, s, along, deep) in ConeLanding.Greens)
        {
            int which = n++;
            ConeSpot.Put(plan, name, r, s, ConeLandingGround.Level(k), q =>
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

    internal static void Overhead(SettlementPlan plan)
    {
        foreach (var (k, a, b) in new[] { (3, -17.6f, -24.5f), (4, -17.4f, -22f), (5, -17.6f, -21.6f) })
        {
            float r = ConeLandingGround.Backs[k] + 8.5f, mid = (a + b) * 0.5f, half = Mathf.Abs(a - b) * 0.5f;
            ConeSpot.Put(plan, "over the steps", r, mid, ConeLandingGround.Level(k), q =>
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
                ConeSpot.Put(plan, "over the street", r, s, ConeLandingGround.Level(k), q =>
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

    internal static void Stones(SettlementPlan plan)
    {
        for (int k = 1; k < 7; k++)
            foreach (float e in new[] { -1f, 1f })
                for (int i = 0; i < 2; i++)
                {
                    bool road = k == 2;
                    float r = road ? ConeLanding.StreetMiddle(2) + (i == 0 ? -4.2f : 4.2f) : ConeLanding.StreetMiddle(k) + (i == 0 ? -3f : 2f), s = e * (i == 0 || road ? 64f : 66.5f);
                    int seed = k * 4 + i + (e > 0f ? 2 : 0);
                    var at = ConeLandingGround.At(r, s);
                    ConeSpot.Put(plan, road ? "gate stone" : "standing stone", r, s, ConeLandingGround.HeightAt(at.x, at.y), q =>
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
            ConeSpot.Put(plan, "standing stone", r, s, ConeLandingGround.HeightAt(at.x, at.y), q => Standing(q.p, Vector3.zero, 2.6f, seed));
        }
    }

    internal static void Rim(SettlementPlan plan)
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
        ConeSpot.Put(plan, "the lip", 50.6f, 0f, top, q =>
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
}
