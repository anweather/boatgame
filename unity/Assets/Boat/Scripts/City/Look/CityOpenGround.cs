using System.Collections.Generic;
using UnityEngine;

// What stands on a great city's open ground (C53, from C50's plan): on the market's worn earth kelp racks, benches, a line and a midden round its floor (Square); each play green's play things at the plan's places, fenced round with a way in from its street, a bench and beach rye (Green, C54); and each open plot's by its use (Open): a yard, a garden patch of rye, a bone midden, a kelp drying ground, a boat hauled up. Every green and plot is taken before the streets are fronted (Spaces), and out to its street too but where it keeps its street's fence.
public sealed class CityOpenGround
{
    public const int SquareBearings = 24;
    public const float SquareFromFloor = 3f, SquareStreetClear = 1f;
    public int onSquare;

    readonly CityPieces on;
    readonly CityPlan plan;
    readonly CityBlocks blocks;
    readonly System.Func<Vector2, float> ground;
    readonly float sea;
    readonly string city;
    readonly KitType[] kinds;

    public CityOpenGround(CityPieces on)
    {
        this.on = on;
        (plan, blocks, ground, sea, city, kinds) = (on.plan, on.blocks, on.ground, on.sea, on.city, on.kinds);
    }

    public void Square()
    {
        if (plan.marketRadius <= 0f || blocks.marketWide <= 0f) return;
        var front = blocks.marketFront;
        var side = new Vector2(front.y, -front.x);
        float hw = blocks.marketWide * 0.5f + CityPaving.FloorBeyond, hd = blocks.marketDeep * 0.5f + CityPaving.FloorBeyond;
        string[] round = { "kelp rack", "jawbone bench", "drying line", "jawbone bench", "kelp rack", "harpoon rack", "jawbone bench", "midden" };
        for (int i = 0; i < SquareBearings; i++)
        {
            float a = (i + 0.5f) * Mathf.PI * 2f / SquareBearings;
            var dir = side * Mathf.Cos(a) + front * Mathf.Sin(a);
            float toEdge = Mathf.Min(Mathf.Abs(Mathf.Cos(a)) > 1e-3f ? hw / Mathf.Abs(Mathf.Cos(a)) : float.MaxValue, Mathf.Abs(Mathf.Sin(a)) > 1e-3f ? hd / Mathf.Abs(Mathf.Sin(a)) : float.MaxValue);
            string name = round[i % round.Length];
            var kind = on.Kind(name);
            var recipe = kind != null ? KitBuildings.Front(city, kind, kind.frontage, CityFronts.SeedFrom + 300 + i) : KitBuildings.Furniture(city, name);
            if (recipe == null) continue;
            var faces = -dir;
            var at = Vector2.zero;
            bool found = false;
            for (float r = toEdge + SquareFromFloor + recipe.depth; r < plan.marketRadius + CityPaving.ReachBeyond - 2f && !found; r += 2f)
            {
                at = blocks.marketAt + dir * r;
                found = OnSquare(at, recipe.frontage + recipe.depth);
            }
            if (!found) continue;
            on.Stand(recipe, at, name == "jawbone bench" ? faces : new Vector2(-faces.y, faces.x) * (Vector2.Dot(new Vector2(-faces.y, faces.x), front) >= 0f ? 1f : -1f));
            on.taken.Put((at, faces, recipe.frontage, recipe.depth));
            onSquare++;
        }
    }

    bool OnSquare(Vector2 at, float size)
    {
        if (ground(at) < sea + CityFronts.OnLand || on.taken.Near(at, size * 0.5f + CityFronts.Taken)) return false;
        foreach (var st in plan.streets)
            if (st.way.Nearest(at, out _) < st.way.halfWidth + SquareStreetClear + size * 0.5f) return false;
        return true;
    }

    public const float ToStreet = 3.5f, OpenIn = 0.7f, RyeRows = 1.3f, RyeApart = 1.1f;
    public const string Yard = "a yard", Garden = "a garden patch", MiddenUse = "a bone midden", KelpGround = "a kelp drying ground", Hauled = "a boat hauled up";
    public readonly SortedDictionary<string, int> uses = new();
    public int greens, playThings, openThings;
    readonly List<(Vector2 mid, Vector2 front, float wide, float deep)> spaces = new();

    static bool FencedFront(string use) => use == Yard || use == Garden;

    public void Spaces()
    {
        foreach (var a in plan.areas)
            if (a.kind == CityOpen.Green) Space(a.at, a.front, a.width, a.depth, true);
        foreach (var p in plan.open) Space(p.at, p.front, p.width, p.depth, !FencedFront(p.use));
    }

    void Space(Vector2 at, Vector2 front, float w, float d, bool toStreet)
    {
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var k = toStreet ? (at + front * (ToStreet * 0.5f), front, w, d + ToStreet) : (at, front, w, d);
        spaces.Add(k);
        on.taken.Put(k);
    }

    public bool InSpace(Vector2 at)
    {
        foreach (var k in spaces)
            if (CityBlocks.Distance(k, at) <= 0.2f) return true;
        return false;
    }

    public void Open()
    {
        foreach (var a in plan.areas)
        {
            if (a.kind != CityOpen.Green) continue;
            greens++;
            foreach (var t in a.things)
            {
                var front = t.facing.sqrMagnitude > 1e-6f ? t.facing.normalized : a.front.normalized;
                on.Stand(KitBuildings.PlayThing(city, t.kind), t.at, front, false);
                playThings++;
            }
            if (KitBuildings.Face(city).Play.Count > 0) Green(a);
        }
        foreach (var p in plan.open) Plot(p);
    }

    void Plot(CityPlot p)
    {
        string use = p.use ?? Yard;
        uses.TryGetValue(use, out int n);
        uses[use] = n + 1;
        var l = new OpenPlot(p);
        if (use == Garden) GardenPatch(l);
        else if (use == MiddenUse) Heaps(l);
        else if (use == KelpGround) KelpRacks(l);
        else
        {
            LineAndChest(l, use);
            if (use == Yard) YardFence(l);
        }
    }

    readonly struct OpenPlot
    {
        public readonly Vector2 at, front, side;
        public readonly int seed;
        public readonly float unit, hand, wide, deep;

        public OpenPlot(CityPlot p)
        {
            at = p.at;
            front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
            side = new Vector2(front.y, -front.x);
            seed = CityPieces.SeedAt(CityFronts.SeedFrom + 21, p.at);
            unit = Seeded.Unit(seed, 1);
            hand = unit < 0.5f ? 1f : -1f;
            (wide, deep) = (p.width, p.depth);
        }

        public Vector2 At(float x, float z) => at + side * (x * wide * 0.5f) - front * (z * deep * 0.5f);
    }

    void GardenPatch(OpenPlot l)
    {
        for (float z = -l.deep * 0.5f + OpenIn + 0.5f; z <= l.deep * 0.5f - OpenIn; z += RyeRows)
            for (float x = -l.wide * 0.5f + OpenIn + 0.3f; x <= l.wide * 0.5f - OpenIn; x += RyeApart)
            {
                int k = Mathf.RoundToInt(z * 10f) * 31 + Mathf.RoundToInt(x * 10f);
                if (Seeded.Unit(l.seed, 100 + k) < 0.15f) continue;
                on.Stand(KitBuildings.Front(city, on.Kind("rye tuft"), 0.6f, l.seed + k), l.at + l.side * x - l.front * z, l.front, false);
                openThings++;
            }
    }

    void Heaps(OpenPlot l)
    {
        int heaps = 2 + (l.unit < 0.4f ? 1 : 0);
        var kind = on.Kind("midden");
        for (int i = 0; i < heaps; i++)
        {
            float x = Mathf.Lerp(-0.5f, 0.5f, (i + 0.5f) / heaps) * l.hand, z = Mathf.Lerp(-0.2f, 0.5f, Seeded.Unit(l.seed, 10 + i));
            var turn = Quaternion.Euler(0f, Seeded.Unit(l.seed, 20 + i) * 60f - 30f, 0f) * new Vector3(l.front.x, 0f, l.front.y);
            on.Stand(KitBuildings.Front(city, kind, kind.frontage * Mathf.Lerp(0.8f, 1.3f, Seeded.Unit(l.seed, 30 + i)), l.seed + i), l.At(x, z), new Vector2(turn.x, turn.z).normalized);
            openThings++;
        }
    }

    void KelpRacks(OpenPlot l)
    {
        var kind = on.Kind("kelp rack");
        for (float z = -l.deep * 0.5f + 1.5f; z <= l.deep * 0.5f - 1f; z += kind.depth + 1.4f)
        {
            on.Stand(KitBuildings.Front(city, kind, Mathf.Min(kind.frontage, l.wide - 1f), l.seed + Mathf.RoundToInt(z * 10f)), l.at - l.front * z, l.front);
            openThings++;
        }
    }

    void LineAndChest(OpenPlot l, string use)
    {
        var line = on.Kind("drying line");
        on.Stand(KitBuildings.Front(city, line, Mathf.Min(line.frontage, l.wide - 1.2f), l.seed + 3), l.at - l.front * (l.deep * 0.5f) + l.front * 1.2f, l.front);
        on.Stand(KitBuildings.Furniture(city, "baleen chest"), l.At(0.55f * l.hand, 0.35f), l.side * l.hand);
        on.Stand(KitBuildings.Furniture(city, use == Hauled ? "harpoon rack" : "vertebra stool"), l.At(0.5f * l.hand, -0.1f), l.side * l.hand);
        openThings += 3;
    }

    void YardFence(OpenPlot l)
    {
        var fence = on.Kind("rib fence");
        foreach (float sd in new[] { -1f, 1f })
        {
            var pa = l.at + l.side * (sd * (l.wide * 0.5f - 0.3f)) + l.front * (l.deep * 0.5f - 0.6f);
            var pb = l.at + l.side * (sd * (l.wide * 0.5f - 0.3f)) - l.front * (l.deep * 0.5f - 0.4f);
            if (on.Place(fence, pa, pb, -l.side * sd, float.NaN, l.seed + 40 + (int)sd)) openThings++;
        }
    }

    public const float GreenIn = 0.35f, GateWide = 2.4f, RyeAway = 0.9f, RyeEvery = 1.3f, RyeShare = 0.45f;
    public int greenRye, greenEdges, greenBenches;

    void Green(CityArea a)
    {
        var front = a.front.normalized;
        var side = new Vector2(front.y, -front.x);
        float hw = a.width * 0.5f - GreenIn, hd = a.depth * 0.5f - GreenIn;
        int seed = CityPieces.SeedAt(CityFronts.SeedFrom + 61, a.at);
        Vector2 At(float x, float z) => a.at + side * x + front * z;
        var fence = on.Kind("rib fence");
        if (fence != null)
        {
            if (on.Place(fence, At(-hw, -hd), At(hw, -hd), front, float.NaN, seed + 1)) greenEdges++;
            foreach (float sd in new[] { -1f, 1f })
            {
                if (on.Place(fence, At(sd * hw, -hd + 0.3f), At(sd * hw, hd - 0.3f), -side * sd, float.NaN, seed + 2 + (int)sd)) greenEdges++;
                if (on.Place(fence, At(sd * hw, hd), At(sd * GateWide * 0.5f, hd), -front, float.NaN, seed + 5 + (int)sd)) greenEdges++;
            }
        }
        bool sand = CityOpen.PlayGround(plan, a, out var sat, out var sw, out var sdp);
        var (pf, pt) = CityOpen.PlayPath(plan, a);
        var bench = KitBuildings.Furniture(city, "jawbone bench");
        if (bench != null && sand)
        {
            float bx = Vector2.Dot(sat - a.at, side), bz = Vector2.Dot(sat - a.at, front) - sdp * 0.5f + 0.2f;
            float hand = Seeded.Unit(seed, 9) < 0.5f ? -1f : 1f;
            var spot = At(Mathf.Clamp(bx + hand * (sw * 0.3f), -hw + 1.6f, hw - 1.6f), bz - 0.6f);
            if (Vector2.Distance(spot, ClosestOn(pf, pt, spot)) > 1.6f)
            {
                on.Stand(bench, spot, front);
                on.taken.Put((spot, front, bench.frontage, bench.depth));
                greenBenches++;
            }
        }
        var tuft = on.Kind("rye tuft");
        if (tuft == null) return;
        for (float z = -hd + RyeAway; z < hd - RyeAway; z += RyeEvery)
            for (float x = -hw + RyeAway; x < hw - RyeAway; x += RyeEvery)
            {
                int k = Mathf.RoundToInt(z * 10f) * 131 + Mathf.RoundToInt(x * 10f);
                var p = At(x + (Seeded.Unit(seed, 200 + k) - 0.5f) * RyeEvery * 0.7f, z + (Seeded.Unit(seed, 400 + k) - 0.5f) * RyeEvery * 0.7f);
                if (CityPaving.Noise(p) * 0.5f + 0.5f < 1f - RyeShare * 1.6f || Seeded.Unit(seed, 600 + k) > 0.8f) continue;
                if (sand && CityBlocks.Distance((sat, front, sw + RyeAway * 2f, sdp + RyeAway * 2f), p) <= 0f) continue;
                if (Vector2.Distance(p, ClosestOn(pf, pt, p)) < CityOpen.PlayPathWide * 0.5f + RyeAway) continue;
                var r = KitBuildings.Front(city, tuft, tuft.frontage, seed + k);
                if (r == null) continue;
                var c = p + side * (tuft.frontage * 0.5f) + front * (tuft.depth * 0.5f);
                blocks.kits.Add(new CityBlocks.Laid(r, new Vector3(c.x, ground(p), c.y), CityBlocks.Facing(front), false));
                greenRye++;
            }
    }

    static Vector2 ClosestOn(Vector2 a, Vector2 b, Vector2 p)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return a + ab * t;
    }
}
