using System.Collections.Generic;
using UnityEngine;

// The home village's flame tree, the one thing to steer home by: a great spreading tree in scarlet flower over the fire and the sail house, its trunk on spread roots, its limbs forking three times out to an umbrella of flower and leaf, a gourd lamp hung for every crew at sea, a swing and a rope ladder up to a look-out floor in its fork, and its fallen petals on the ground; whole as petals and leaves, plain as the same clumps in lumps. Its frame is its foot at the ground, y up.
public static class HomeFlameTree
{
    public const float High = 21f, Spread = 15.5f, Fork = 4.6f, TrunkRound = 1.35f, Under = 9.5f, LookOut = 7.4f;
    public const float FlowersKept = 0.34f;
    public const int Limbs = 7, Clumps = 78, Petals = 1500;

    static float U(int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(149, k, salt);

    public readonly struct Clump
    {
        public readonly Vector3 at, size;

        public Clump(Vector3 at, Vector3 size)
        {
            this.at = at;
            this.size = size;
        }
    }

    public static float CrownAt(float out_) => High - 6.6f * Mathf.Pow(out_ / Spread, 2.1f);

    public static List<Clump> Crown()
    {
        var list = new List<Clump>();
        for (int k = 0; k < Clumps; k++)
        {
            float out_ = Spread * Mathf.Sqrt((k + 0.4f) / Clumps), a = 137.5f * k + 14f * U(k, 7901);
            float wide = Mathf.Lerp(4.4f, 3.1f, out_ / Spread) * (0.8f + 0.45f * U(k, 7903)), up = CrownAt(out_) - 0.7f + 1.5f * (U(k, 7905) - 0.5f) + 1.7f * KitNoise.Noise(out_ * 0.16f + 3f * Mathf.Cos(a * Mathf.Deg2Rad), 2.2f * Mathf.Sin(a * Mathf.Deg2Rad), 7906);
            float lobe = 1f + 0.12f * Mathf.Sin(3f * a * Mathf.Deg2Rad + 1f) + 0.08f * Mathf.Sin(5f * a * Mathf.Deg2Rad);
            list.Add(new Clump(HomeParts.Way(a) * (out_ * lobe) + Vector3.up * up, new Vector3(wide, wide * 0.36f, wide)));
        }
        return list;
    }

    static List<(Vector3 from, Vector3 mid, Vector3 to, float thick, float thin)> Branches(List<Clump> crown)
    {
        var all = new List<(Vector3, Vector3, Vector3, float, float)>();
        var ends = new List<Vector3>();
        var fork = new Vector3(0.35f, Fork, 0.2f);
        for (int k = 0; k < Limbs; k++)
        {
            float a = 114f + 39f * k + 9f * U(k, 7911), out_ = 5.2f + 2f * U(k, 7913);
            var to = HomeParts.Way(a) * out_ + Vector3.up * (10.3f + 2.4f * U(k, 7915));
            all.Add((fork, HomeParts.Way(a + 9f) * (out_ * 0.42f) + Vector3.up * (Fork + 2.1f), to, 0.66f, 0.3f));
            ends.Add(to);
        }
        foreach (var (a, out_, up) in new[] { (28f, 5.2f, 14f), (72f, 6.4f, 13.2f) })
        {
            var to = HomeParts.Way(a) * out_ + Vector3.up * up;
            all.Add((fork, HomeParts.Way(a) * 1.1f + Vector3.up * 9.8f, to, 0.5f, 0.24f));
            ends.Add(to);
        }
        for (int i = 0; i < crown.Count; i++)
        {
            var c = crown[i].at;
            Vector3 best = ends[0];
            foreach (var e in ends)
                if ((e - c).sqrMagnitude < (best - c).sqrMagnitude) best = e;
            if (i % 2 == 0 || (c - best).magnitude > 4f) all.Add((best, Vector3.Lerp(best, c, 0.5f) + Vector3.down * 0.35f + HomeParts.Way(360f * U(i, 7917)) * 0.5f, c + Vector3.down * 0.2f, 0.17f, 0.05f));
        }
        return all;
    }

    public static Vector3 OnLimb(int limb, float t)
    {
        var b = Branches(Crown())[limb];
        return Vector3.Lerp(Vector3.Lerp(b.from, b.mid, t), Vector3.Lerp(b.mid, b.to, t), t);
    }

    public static (KitRecipe recipe, List<(Vector3 at, float drop)> lamps) Make(System.Func<Vector2, float> ground, HomeStorm storm = null, Vector2? stripped = null)
    {
        var r = new KitRecipe("plain", "flame tree", BuildingRole.Street, true, 1f, 1f, 149);
        storm ??= HomeStorm.Calm;
        var crown = Crown();
        var g = new Grown(r);
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        g.Tube(new[] { new Vector3(-0.1f, -0.5f, 0f), new Vector3(-0.05f, 0.4f, 0f), new Vector3(0.05f, 1.4f, 0.05f), new Vector3(0.2f, 2.9f, 0.1f), new Vector3(0.35f, Fork, 0.2f), new Vector3(0.4f, Fork + 0.9f, 0.2f) },
            t => TrunkRound * (1.25f - 0.55f * Mathf.Sin(Mathf.PI * Mathf.Min(0.5f, t)) + 0.22f * Mathf.Clamp01((t - 0.6f) * 2.5f)), 18, (i, j) => (i * 7 + j * 3) % 11 == 0 ? CityLooks.OldCoral : CityLooks.TreeBark,
            (a, t) => 1f + 0.16f * Mathf.Sin(5f * a + 2f * t) * (1f - 0.5f * t) + 0.06f * Mathf.Sin(11f * a));
        for (int k = 0; k < 9; k++)
        {
            float a = 40f * k + 18f * U(k, 7921), l = 2.6f + 2.4f * U(k, 7923);
            var way = HomeParts.Way(a);
            Vector3 On(float d, float up) => way * d + HomeParts.Way(a + 90f) * (0.35f * Mathf.Sin(d * 1.3f + k)) + Vector3.up * (ground(new Vector2((way * d).x, (way * d).z)) + up);
            g.Tube(new[] { way * 0.55f + Vector3.up * 1.7f, On(1.15f, 0.72f), On(l * 0.6f, 0.2f), On(l, -0.16f) }, t => Mathf.Lerp(0.42f, 0.1f, t), 8, (_, _) => CityLooks.TreeBark);
        }
        foreach (var (from, mid, to, thick, thin) in Branches(crown))
        {
            var path = new Vector3[6];
            for (int i = 0; i < 6; i++)
            {
                float t = i / 5f;
                path[i] = Vector3.Lerp(Vector3.Lerp(from, mid, t), Vector3.Lerp(mid, to, t), t);
            }
            g.Tube(path, t => Mathf.Lerp(thick, thin, Mathf.Pow(t, 0.8f)), thick > 0.3f ? 10 : 6, (_, _) => CityLooks.TreeBark);
        }
        var whole = new Grown(r) { shown = GrownShown.Whole };
        var plain = new Grown(r) { shown = GrownShown.Plain };
        for (int c = 0; c < crown.Count; c++)
        {
            var clump = crown[c];
            if (CutLeaves.On && stripped == null)
            {
                HomeSprays.Clump(r, clump, c, storm);
                continue;
            }
            if (CutLeaves.On)
            {
                HomeSprays.Stripped(r, clump, c, stripped.Value);
                continue;
            }
            int leaves = 285;
            if (stripped is { } blew)
            {
                float lee = 0.5f + 0.5f * Vector2.Dot(new Vector2(clump.at.x, clump.at.z).normalized, blew);
                leaves = Mathf.RoundToInt(6f + 34f * lee * U(c, 7945));
            }
            for (int k = 0; k < leaves; k++)
            {
                int own = c * 1000 + k;
                float a = 6.283f * U(own, 7931), up = Mathf.Lerp(-0.75f, 1f, Mathf.Pow(U(own, 7933), 0.8f)), round = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up)), deep = 0.72f + 0.36f * U(own, 7935);
                var way = new Vector3(Mathf.Cos(a) * round, up, Mathf.Sin(a) * round);
                var at = clump.at + (stripped == null ? Vector3.Scale(way, clump.size) * deep : way * (0.18f + 0.3f * U(own, 7947)) + Vector3.down * 0.25f);
                bool flower = up > -0.12f && U(own, 7937) < (stripped == null ? storm.Fallen > 0f ? FlowersKept : 0.86f : 0.12f);
                if (storm.Fallen > 0f && U(own, 7943) < 0.3f) continue;
                float pick = U(own, 7939);
                string look = flower ? pick < 0.58f ? CityLooks.Flame : pick < 0.86f ? CityLooks.FlameDeep : CityLooks.FlameGold : pick < 0.5f ? CityLooks.LeafLight : pick < 0.88f ? CityLooks.Leaf : CityLooks.LeafDeep;
                HomeParts.Card(whole.Of(look), at, (Vector3.Scale(way, new Vector3(0.7f, 1f, 0.7f)) + Vector3.up * 0.35f).normalized, stripped != null ? 0.2f + 0.14f * U(own, 7941) : flower ? 0.57f + 0.31f * U(own, 7941) : 0.74f, own);
            }
            if (stripped == null) Lump(plain, clump, 1.05f, 9, c);
        }
        if (stripped != null)
        {
            HomeParts.Bar(r, CityLooks.Drift, new Vector3(0.4f, Fork, 0.2f), new Vector3(0.4f, High - 2f, 0.2f), 0.16f);
            r.Block(SolidShape.Box, CityLooks.TreeBark, new Vector3(-0.9f, 0f, -0.9f), new Vector3(0.9f, 12f, 0.9f));
            r.Block(SolidShape.Dome, CityLooks.TreeBark, new Vector3(-Spread * 0.5f, 10f, -Spread * 0.5f), new Vector3(Spread * 0.5f, High * 0.86f, Spread * 0.5f));
            return (r, new());
        }
        var petals = new Grown(r) { shown = GrownShown.Whole };
        int fallen = storm.Fallen > 0f ? Petals * 5 : Petals;
        if (CutLeaves.On)
        {
            HomeSprays.Petals(r, fallen / HomeSprays.PetalsAPatch, Spread + 1.5f, ground);
            fallen = 0;
        }
        for (int k = 0; k < fallen; k++)
        {
            float a = 360f * U(k, 7951), d = 2.2f + (Spread + 1.5f) * Mathf.Sqrt(U(k, 7953));
            var at = HomeParts.Way(a) * d;
            at.y = ground(new Vector2(at.x, at.z)) + 0.02f;
            float s = 0.035f + 0.035f * U(k, 7955);
            var turn = Quaternion.Euler(14f * U(k, 7957), 360f * U(k, 7959), 14f * U(k, 7961));
            Vector3 u = turn * Vector3.right * s, v = turn * Vector3.forward * (s * 0.7f);
            var skin = petals.Of(U(k, 7963) < 0.6f ? CityLooks.Flame : U(k, 7963) < 0.85f ? CityLooks.FlameDeep : CityLooks.FlameGold);
            Vector3 broad = at + u * 0.45f, curl = Vector3.up * (s * 0.5f);
            HomeParts.Face(skin, at - u * 1.2f, broad + v + curl, at + u * 0.95f, (Vector3.up - v * (0.4f / s)).normalized);
            HomeParts.Face(skin, at - u * 1.2f, at + u * 0.95f, broad - v + curl, (Vector3.up + v * (0.4f / s)).normalized);
        }
        Floor(r);
        var lamps = new List<(Vector3 at, float drop)>();
        var branches = Branches(crown);
        for (int k = 0; k < Limbs * 4; k++)
        {
            var b = branches[k % Limbs];
            float t = 0.45f + 0.17f * (k / Limbs);
            var at = Vector3.Lerp(Vector3.Lerp(b.from, b.mid, t), Vector3.Lerp(b.mid, b.to, t), t);
            lamps.Add((at, at.y - (2.7f + 3.6f * U(k, 7971))));
        }
        for (int k = lamps.Count - 1; k >= 0; k--)
            if (storm.Gone(HomeStorm.TreeLamps, k, lamps.Count)) lamps.RemoveAt(k);
        foreach (var (at, drop) in lamps) HomeParts.Lamp(r, at, drop, (int)(at.x * 31f + at.z * 17f), 1.25f);
        HomeParts.Bar(r, CityLooks.Drift, new Vector3(0.4f, Fork, 0.2f), new Vector3(0.4f, High + 2.6f, 0.2f), 0.16f);
        if (!storm.Any || storm.Before > HomeStorm.SailDownBy || storm.After >= 0f && storm.Put(HomeStorm.TreeLamps) < 0.5f) HomeParts.Lamp(r, new Vector3(0.4f, High + 3f, 0.2f), 0.6f, 5, 4f);
        r.canopies.Add(new KitCanopy(new Vector3(0f, Under + 1.5f, 0f), Spread * 0.66f));
        r.Block(SolidShape.Dome, CityLooks.Flame, new Vector3(-Spread, 11f, -Spread), new Vector3(Spread, High, Spread));
        r.Block(SolidShape.Box, CityLooks.TreeBark, new Vector3(-0.9f, 0f, -0.9f), new Vector3(0.9f, 12f, 0.9f));
        return (recipe: r, lamps);
    }

    static void Lump(Grown g, Clump c, float share, int sides, int seed)
    {
        Vector3 On(int i, int j)
        {
            float a = 6.283f * i / sides, up = Mathf.Lerp(-1.5708f, 1.5708f, j / 5f), s = share * (0.9f + 0.22f * U(seed * 31 + i % sides * 7 + j, 7981));
            return c.at + new Vector3(Mathf.Cos(a) * Mathf.Cos(up) * c.size.x, Mathf.Sin(up) * c.size.y, Mathf.Sin(a) * Mathf.Cos(up) * c.size.z) * s;
        }
        g.painted = (i, j) => On(i, j) is var p ? new Vector2((p.x + 0.7f * p.y) / GrownPaint.CrownWide, (p.z + 0.7f * p.y) / GrownPaint.CrownDeep) : default;
        g.Sheet(sides, 5, On, (_, j) => j < 2 ? CityLooks.CrownUnder : CityLooks.CrownTop, true);
        g.painted = null;
    }

    public static ClimbLine Ladder(System.Func<Vector2, float> ground)
    {
        var before = new Vector2(LadderX, LadderFoot - 0.6f);
        return new ClimbLine(new Vector3(LadderX, ground(new Vector2(LadderX, LadderFoot)), LadderFoot), new Vector3(LadderX, LookOut + FloorTop, LadderHead), Vector3.forward, 0.5f,
            new Vector3(before.x, ground(before), before.y), new Vector3(LadderX - 0.3f, LookOut + FloorTop, LadderHead + 0.75f));
    }

    const float LadderX = 3.2f, LadderFoot = -2.05f, LadderHead = -1.27f, FloorTop = 0.33f;

    static void Floor(KitRecipe r)
    {
        r.Begin(KitPart.Decking, CityLooks.Drift);
        for (int k = 0; k < 9; k++)
        {
            float z = -1.3f + 0.3f * k + 0.2f, half = 1.75f - 0.1f * U(k, 7991);
            StiltParts.Slat(r, k % 4 == 1 ? CityLooks.HomeGrey : CityLooks.Drift, new Vector3(1.1f, LookOut + 0.3f, z), new Vector3(1.1f + half * 1.6f, LookOut + 0.3f, z), 0.28f, 0.06f, Vector3.up);
        }
        foreach (float z in new[] { -0.9f, 1.1f }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(0.5f, LookOut + 0.2f, z), new Vector3(4.1f, LookOut + 0.2f, z), 0.13f);
        foreach (float z in new[] { -1f, 1.2f }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(3.7f, LookOut + 0.2f, z), new Vector3(1f, 4.4f, z * 0.3f), 0.12f);
        for (int k = 0; k < 4; k++) KitParts.Post(r, CityLooks.Drift, new Vector3(3.85f, LookOut + 0.3f, -1.1f + 0.75f * k), 0.85f, 0.07f);
        HomeParts.Bar(r, CityLooks.Rope, new Vector3(3.85f, LookOut + 1.1f, -1.2f), new Vector3(3.85f, LookOut + 1.1f, 1.25f), 0.05f);
        for (int s = 0; s < 2; s++) StiltParts.Line(r, new Vector3(LadderX, LookOut + 0.3f, LadderHead), new Vector3(LadderX + 0.5f * (s == 0 ? -0.55f : 0.55f), 0f, LadderFoot), 0f, 0.04f, 3);
        for (int k = 1; k < 22; k++)
        {
            float t = k / 22f, half = Mathf.Lerp(0.02f, 0.27f, t) + 0.05f;
            var at = Vector3.Lerp(new Vector3(LadderX, LookOut + 0.3f, LadderHead), new Vector3(LadderX, 0f, LadderFoot), t);
            HomeParts.Bar(r, CityLooks.Drift, at - Vector3.right * half, at + Vector3.right * half, 0.05f);
        }
    }
}
