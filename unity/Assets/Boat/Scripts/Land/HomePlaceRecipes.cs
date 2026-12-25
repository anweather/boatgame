// The home island's places as recipes (#1555): the lookout cairn, the notched stone, the spring and the old camp in the building kit's shapes and shared looks, each laid stone by stone on the ground it is given (the drawn ground, so nothing floats on a slope), whole, plain (a recipe of its own, its big parts only) and as a block; and the great old tree by its shape (GreatTreeShape). The recipe's own frame has its corner at the place's middle less half its plot, z the way the place faces, and its y counted from Level, below the lowest ground under it. The notched stone's slot is cut where the pole star stands from the eyes of a body on the flat stone at its foot.
using System.Collections.Generic;
using UnityEngine;

public sealed class HomePlaceBuilt
{
    public HomePlace place;
    public KitRecipe whole, plain;
    public ForestShapes.Shape treeWhole, treePlain, treeBlock;
    public float level, plot;
    public Vector3 waterAt;
    public float waterRound;
    public Vector3 slotAt, slotSize, eye;
    public readonly List<GreatTreeShape.Stem> stems = new();

    public bool IsTree => treeWhole != null;

    public Quaternion Turn => Quaternion.Euler(0f, place.turn, 0f);

    public Vector3 Corner(IslandPlan plan)
    {
        var at = place.World(plan);
        return new Vector3(at.x, level, at.y) - Turn * new Vector3(plot * 0.5f, 0f, plot * 0.5f);
    }

    public Vector3 InTheWorld(IslandPlan plan, Vector3 local) => Corner(plan) + Turn * (local + new Vector3(plot * 0.5f, 0f, plot * 0.5f));
}

public static class HomePlaceRecipes
{
    public const float Below = 0.6f, StarHigh = Warmth.HomeLatitude;
    public const float CairnHigh = 1.8f, CairnFoot = 1.65f, CairnTop = 0.5f, SightFrom = 1.85f, SightLong = 0.8f;
    public const int CairnCourses = 11;
    public const float StoneAhead = 1f, FootBack = -HomePlaces.StoneFoot, SlotWide = 0.2f, SlotHigh = 0.5f, StoneWide = 1.5f, StoneThick = 0.36f, StoneOver = 0.55f, FootStone = 0.9f, FootHigh = 0.14f;
    public const float BasinRound = 0.72f;
    public const int Days = 27, DaysARow = 9;

    sealed class Ground
    {
        public KitRecipe r;
        public System.Func<Vector2, float> at;
        public float half;
        int stones;

        float U() => Seeded.Short(1555, stones++);

        public float Vary(float from, float to) => Mathf.Lerp(from, to, U());

        public Vector3 In(float x, float up, float z) => new(x + half, at(new Vector2(x, z)) + up, z + half);

        public void Put(SolidShape shape, string look, Vector3 middle, Vector3 size, Quaternion turn) => r.Add(shape, look, middle, size, turn);

        public void Lies(string look, float x, float z, Vector3 size, float yaw, float sunk = 0.04f, SolidShape shape = SolidShape.Box) =>
            Put(shape, look, In(x, size.y * 0.5f - sunk, z), size, Along(x, z, yaw));

        public Quaternion Along(float x, float z, float yaw)
        {
            const float d = 0.35f;
            float dx = at(new Vector2(x + d, z)) - at(new Vector2(x - d, z)), dz = at(new Vector2(x, z + d)) - at(new Vector2(x, z - d));
            return Quaternion.FromToRotation(Vector3.up, new Vector3(-dx / (2f * d), 1f, -dz / (2f * d)).normalized) * Quaternion.Euler(0f, yaw, 0f);
        }

        public void Pole(string look, Vector3 from, Vector3 to, float thick) =>
            Put(SolidShape.Round, look, (from + to) * 0.5f, new Vector3(thick, (to - from).magnitude, thick), Quaternion.FromToRotation(Vector3.up, (to - from).normalized));
    }

    public static HomePlaceBuilt Of(IslandPlan plan, HomePlaceKind kind, System.Func<Vector2, float> drawn)
    {
        var place = plan.Places[kind];
        var middle = place.World(plan);
        var turn = Quaternion.Euler(0f, place.turn, 0f);
        float High(Vector2 local)
        {
            var v = turn * new Vector3(local.x, 0f, local.y);
            return drawn(middle + new Vector2(v.x, v.z));
        }
        var built = new HomePlaceBuilt { place = place, plot = place.reach * 2f };
        if (kind == HomePlaceKind.GreatOldTree)
        {
            built.level = High(Vector2.zero);
            float Under(Vector2 local) => High(local) - built.level;
            built.treeWhole = GreatTreeShape.Of(GreatTreeShape.Level.Whole, Under);
            built.treePlain = GreatTreeShape.Of(GreatTreeShape.Level.Plain, Under);
            built.treeBlock = GreatTreeShape.Of(GreatTreeShape.Level.Block, Under);
            if (plan.planted?.home != null)
                foreach (var s in new[] { built.treeWhole, built.treePlain, built.treeBlock }) GreatTreeShape.NoTallerThan(s, HomePlanted.OldTreeUnderKass);
            built.stems.AddRange(GreatTreeShape.StrandsOf(Under));
            built.stems.AddRange(GreatTreeShape.PillarsOf(Under));
            return built;
        }
        float lowest = float.MaxValue;
        for (float x = -place.reach; x <= place.reach; x += 0.5f)
            for (float z = -place.reach; z <= place.reach; z += 0.5f) lowest = Mathf.Min(lowest, High(new Vector2(x, z)));
        built.level = lowest - Below;
        built.whole = Made(plan, built, kind, true, High);
        built.plain = Made(plan, built, kind, false, High);
        built.whole.block.Clear();
        built.whole.block.AddRange(built.plain.block);
        return built;
    }

    static KitRecipe Made(IslandPlan plan, HomePlaceBuilt built, HomePlaceKind kind, bool whole, System.Func<Vector2, float> high)
    {
        var r = KitRecipe.Thing("home", kind.ToString(), built.plot, built.plot, 1);
        var g = new Ground { r = r, half = built.plot * 0.5f, at = local => high(local) - built.level };
        r.Begin(KitPart.Footing, CityLooks.Rubble);
        switch (kind)
        {
            case HomePlaceKind.LookoutCairn: Cairn(plan, built, g, whole); break;
            case HomePlaceKind.NotchedStone: Notched(built, g, whole); break;
            case HomePlaceKind.Spring: Spring(built, g, whole); break;
            default: Camp(g, whole); break;
        }
        return r;
    }

    static string StoneLook(float u) => u < 0.6f ? CityLooks.Rubble : u < 0.85f ? CityLooks.Dulled : CityLooks.Mossed;

    static void Block(Ground g, SolidShape shape, string look, Vector3 middle, Vector3 size) => g.r.Block(shape, look, middle - size * 0.5f, middle + size * 0.5f);

    public static float CairnRound(float up) => Mathf.Lerp(CairnFoot, CairnTop, up / CairnHigh);

    static void Cairn(IslandPlan plan, HomePlaceBuilt built, Ground g, bool whole)
    {
        float foot = g.at(Vector2.zero), low = foot;
        for (int k = 0; k < 8; k++) low = Mathf.Min(low, g.at(new Vector2(Mathf.Sin(k * Mathf.PI / 4f), Mathf.Cos(k * Mathf.PI / 4f)) * CairnFoot));
        int courses = whole ? CairnCourses : 4;
        float course = CairnHigh / courses;
        var middle = new Vector3(g.half, 0f, g.half);
        for (int c = 0; c < courses; c++)
        {
            float round = CairnRound(c * course), from = c == 0 ? low - 0.1f : foot + c * course, to = foot + (c + 1) * course;
            g.Put(SolidShape.Round, CityLooks.Rubble, middle + Vector3.up * ((from + to) * 0.5f), new Vector3(round * 2f - 0.36f, to - from, round * 2f - 0.36f), Quaternion.Euler(0f, c * 17f, 0f));
            if (!whole) continue;
            int stones = Mathf.Max(5, Mathf.RoundToInt(2f * Mathf.PI * round / 0.5f));
            for (int k = 0; k < stones; k++)
            {
                float a = (k + (c % 2) * 0.5f + g.Vary(-0.12f, 0.12f)) * 360f / stones;
                var size = new Vector3(g.Vary(0.44f, 0.62f), course * g.Vary(0.85f, 1.2f), g.Vary(0.38f, 0.5f));
                var way = Quaternion.Euler(0f, a, 0f) * Vector3.forward * (round - 0.22f);
                float up = c == 0 ? g.at(new Vector2(way.x, way.z)) + size.y * 0.4f : foot + (c + 0.5f) * course;
                g.Put(SolidShape.Box, StoneLook(g.Vary(0f, 1f)), middle + way + Vector3.up * up, size, Quaternion.Euler(g.Vary(-6f, 9f), a + g.Vary(-12f, 12f), g.Vary(-6f, 6f)));
            }
        }
        g.Put(SolidShape.Round, CityLooks.Rubble, middle + Vector3.up * (foot + CairnHigh - 0.02f), new Vector3(0.95f, 0.1f, 0.85f), Quaternion.Euler(0f, 20f, 0f));
        var at = built.place.World(plan);
        foreach (var sight in plan.Places.sights)
        {
            float bearing = HomePlaces.Facing(sight.centre - at) - built.place.turn;
            var way = Quaternion.Euler(0f, bearing, 0f) * Vector3.forward;
            var slab = way * (SightFrom + SightLong * 0.4f);
            var tip = way * (SightFrom + SightLong * 0.9f);
            g.Lies(CityLooks.Rubble, slab.x, slab.z, new Vector3(0.5f, 0.13f, SightLong * 0.8f), bearing);
            g.Lies(CityLooks.Rubble, tip.x, tip.z, new Vector3(0.26f, 0.11f, SightLong * 0.4f), bearing);
        }
        Block(g, SolidShape.Cone, CityLooks.Rubble, middle + Vector3.up * ((low + foot + CairnHigh * 1.25f) * 0.5f), new Vector3(CairnFoot * 2f, foot + CairnHigh * 1.25f - low, CairnFoot * 2f));
    }

    static void Notched(HomePlaceBuilt built, Ground g, bool whole)
    {
        float footTop = g.at(new Vector2(0f, FootBack)) + FootHigh - 0.02f;
        float eye = footTop + HomePlaces.EyeHigh, away = StoneAhead - FootBack;
        float slot = eye + away * Mathf.Tan(StarHigh * Mathf.Deg2Rad);
        float bottom = g.at(new Vector2(0f, StoneAhead)) - 0.45f, low = slot - SlotHigh * 0.5f, high = slot + SlotHigh * 0.5f, top = high + StoneOver;
        built.eye = new Vector3(0f, eye, FootBack);
        built.slotAt = new Vector3(0f, slot, StoneAhead);
        built.slotSize = new Vector3(SlotWide, SlotHigh, StoneThick);
        const string look = CityLooks.Rubble;
        float z = StoneAhead + g.half, x = g.half, jamb = (StoneWide - SlotWide) * 0.5f;
        void Slab(SolidShape shape, string l, float x0, float x1, float y0, float y1, float thick) =>
            g.Put(shape, l, new Vector3(x + (x0 + x1) * 0.5f, (y0 + y1) * 0.5f, z), new Vector3(x1 - x0, y1 - y0, thick), Quaternion.identity);
        float knee = Mathf.Lerp(bottom, low, 0.55f);
        Slab(SolidShape.Box, look, -StoneWide * 0.5f - 0.12f, StoneWide * 0.5f + 0.06f, bottom, knee, StoneThick + 0.1f);
        Slab(SolidShape.Box, look, -StoneWide * 0.5f, StoneWide * 0.5f, knee, low, StoneThick);
        Slab(SolidShape.Box, look, -SlotWide * 0.5f - jamb, -SlotWide * 0.5f, low, high, StoneThick);
        Slab(SolidShape.Box, look, SlotWide * 0.5f, SlotWide * 0.5f + jamb * 0.92f, low, high, StoneThick);
        Slab(SolidShape.Box, look, -StoneWide * 0.47f, StoneWide * 0.42f, high, Mathf.Lerp(high, top, 0.4f), StoneThick);
        g.Put(SolidShape.Box, look, new Vector3(x - 0.08f, Mathf.Lerp(high, top, 0.52f), z), new Vector3(StoneWide * 0.78f, StoneOver * 0.55f, StoneThick * 0.92f), Quaternion.Euler(0f, 0f, 11f));
        g.Put(SolidShape.Box, look, new Vector3(x - StoneWide * 0.45f, Mathf.Lerp(knee, high, 0.4f), z), new Vector3(0.3f, (high - knee) * 0.95f, StoneThick * 0.85f), Quaternion.Euler(0f, 0f, -4f));
        g.Put(SolidShape.Box, look, new Vector3(x + StoneWide * 0.42f, Mathf.Lerp(knee, high, 0.3f), z), new Vector3(0.34f, (high - knee) * 0.8f, StoneThick * 0.9f), Quaternion.Euler(0f, 0f, 5f));
        g.Lies(CityLooks.Rubble, 0f, FootBack, new Vector3(FootStone, FootHigh, FootStone * 0.85f), 0f, 0.02f, SolidShape.Round);
        for (int k = 0; k < (whole ? 14 : 4); k++)
        {
            float a = (k + 0.5f) * Mathf.PI * 2f / (whole ? 14 : 4), wide = g.Vary(0.28f, 0.5f);
            g.Lies(StoneLook(g.Vary(0f, 1f)), Mathf.Cos(a) * 0.98f, StoneAhead + Mathf.Sin(a) * 0.42f, new Vector3(wide, wide * 0.6f, wide * 0.8f), g.Vary(0f, 180f), 0.08f);
        }
        if (whole)
            for (int k = 0; k < 9; k++)
            {
                float side = k % 2 == 0 ? -1f : 1f, up = Mathf.Lerp(knee, high, k / 9f);
                g.Put(SolidShape.Box, CityLooks.Mossed, new Vector3(x + side * g.Vary(0.4f, 0.62f), up, z + (k % 3 == 0 ? -1f : 1f) * StoneThick * 0.5f), new Vector3(g.Vary(0.1f, 0.24f), g.Vary(0.08f, 0.2f), 0.03f), Quaternion.Euler(0f, 0f, g.Vary(-30f, 30f)));
            }
        void Far(float x0, float x1, float y0, float y1) => g.r.Block(SolidShape.Box, look, new Vector3(x + x0, y0, z - StoneThick * 0.5f), new Vector3(x + x1, y1, z + StoneThick * 0.5f));
        Far(-StoneWide * 0.5f, StoneWide * 0.5f, bottom, low);
        Far(-StoneWide * 0.5f, -SlotWide * 0.5f, low, high);
        Far(SlotWide * 0.5f, StoneWide * 0.5f, low, high);
        Far(-StoneWide * 0.47f, StoneWide * 0.42f, high, top - 0.15f);
    }

    static void Spring(HomePlaceBuilt built, Ground g, bool whole)
    {
        float rim = float.MinValue;
        for (int k = 0; k < 8; k++) rim = Mathf.Max(rim, g.at(new Vector2(Mathf.Sin(k * Mathf.PI / 4f), Mathf.Cos(k * Mathf.PI / 4f)) * BasinRound));
        rim += 0.3f;
        built.waterAt = new Vector3(0f, rim - 0.1f, 0f);
        built.waterRound = BasinRound;
        int stones = whole ? 13 : 7;
        for (int k = 0; k < stones; k++)
        {
            float a = k * 360f / stones;
            bool lip = k == 0;
            var way = Quaternion.Euler(0f, a, 0f) * Vector3.forward * (BasinRound + 0.16f);
            float bottom = g.at(new Vector2(way.x, way.z)) - 0.12f, top = lip ? rim - 0.11f : rim + g.Vary(-0.03f, 0.08f);
            g.Put(SolidShape.Box, lip ? CityLooks.Damp : g.Vary(0f, 1f) < 0.5f ? CityLooks.Mossed : CityLooks.Damp, new Vector3(way.x + g.half, (bottom + top) * 0.5f, way.z + g.half),
                new Vector3(2f * Mathf.PI * (BasinRound + 0.16f) / stones * g.Vary(0.98f, 1.12f), top - bottom, g.Vary(0.28f, 0.38f)), Quaternion.Euler(0f, a + g.Vary(-5f, 5f), 0f));
        }
        for (int c = 0; c < (whole ? 3 : 1); c++)
            for (int k = -1 - c % 2; k <= 1; k++)
            {
                float x = (k + (c % 2) * 0.5f) * 0.62f, up = rim + c * 0.26f;
                float bottom = c == 0 ? g.at(new Vector2(x, -1.2f)) - 0.1f : up, top = up + 0.26f;
                g.Put(SolidShape.Box, StoneLook(g.Vary(0.3f, 1f)), new Vector3(x + g.half, (bottom + top) * 0.5f, -1.2f + g.half), new Vector3(g.Vary(0.56f, 0.66f), top - bottom, g.Vary(0.34f, 0.46f)), Quaternion.Euler(0f, g.Vary(-6f, 6f), 0f));
            }
        g.Lies(CityLooks.Rubble, 1.45f, 0.35f, new Vector3(0.75f, 0.16f, 0.6f), 24f);
        Block(g, SolidShape.Round, CityLooks.Mossed, new Vector3(g.half, rim - 0.2f, g.half), new Vector3(BasinRound * 2.6f, 0.6f, BasinRound * 2.6f));
        Block(g, SolidShape.Box, CityLooks.Mossed, new Vector3(g.half, rim + 0.3f, g.half - 1.2f), new Vector3(1.9f, 0.9f, 0.4f));
        if (!whole) return;
        g.Put(SolidShape.Box, CityLooks.Damp, new Vector3(g.half, rim + 0.17f, g.half - 0.95f), new Vector3(0.3f, 0.06f, 0.5f), Quaternion.Euler(8f, 0f, 0f));
        var gourd = g.In(1.42f, 0.13f, 0.33f);
        g.r.Begin(KitPart.Tub, CityLooks.FreshPlank);
        g.Put(SolidShape.Dome, CityLooks.FreshPlank, gourd + Vector3.up * 0.13f, new Vector3(0.23f, 0.1f, 0.23f), Quaternion.identity);
        g.Put(SolidShape.Dome, CityLooks.FreshPlank, gourd + Vector3.up * 0.04f, new Vector3(0.23f, 0.09f, 0.23f), Quaternion.Euler(180f, 0f, 0f));
        g.Put(SolidShape.Round, CityLooks.FreshPlank, gourd + Vector3.up * 0.21f, new Vector3(0.07f, 0.12f, 0.07f), Quaternion.Euler(0f, 0f, 8f));
        g.Put(SolidShape.Round, CityLooks.Rope, gourd + Vector3.up * 0.185f, new Vector3(0.095f, 0.03f, 0.095f), Quaternion.identity);
        for (int k = 0; k < 11; k++)
        {
            float a = Mathf.Lerp(-0.9f, 0.9f, k / 10f) + g.Vary(-0.06f, 0.06f), away = g.Vary(1.22f, 1.6f);
            g.Lies(CityLooks.Limewash, Mathf.Sin(a) * away, Mathf.Cos(a) * away, new Vector3(g.Vary(0.07f, 0.13f), 0.05f, g.Vary(0.08f, 0.14f)), g.Vary(0f, 360f), 0.01f, SolidShape.Cone);
        }
    }

    static void Camp(Ground g, bool whole)
    {
        const string pole = CityLooks.OldLog;
        float Thick(float thick) => whole ? thick : 0.13f;
        g.r.Begin(KitPart.Post, pole);
        var apex = g.In(-0.1f, 1.75f, -0.6f);
        g.Pole(pole, g.In(-1.15f, -0.2f, -0.4f), apex + new Vector3(0.14f, 0.24f, -0.02f), Thick(0.1f));
        g.Pole(pole, g.In(0.95f, -0.2f, -0.75f), apex + new Vector3(-0.16f, 0.26f, 0.03f), Thick(0.1f));
        var far = g.In(0.35f, 0.05f, -3.5f);
        g.Pole(pole, apex + new Vector3(0f, 0.02f, 0.2f), far, Thick(0.11f));
        for (int k = 0; k < (whole ? 6 : 3); k++)
        {
            float t = (k + 0.6f) / (whole ? 6.5f : 3.5f), side = k % 2 == 0 ? -1f : 1f;
            var ridge = Vector3.Lerp(apex, far, t);
            var foot = g.In(ridge.x - g.half + side * g.Vary(0.95f, 1.35f), 0.02f, ridge.z - g.half + g.Vary(-0.3f, 0.3f));
            bool fallen = k % 3 == 1;
            var head = fallen ? g.In(ridge.x - g.half - side * 0.5f, 0.1f, ridge.z - g.half + 0.5f) : ridge + Vector3.up * 0.06f;
            g.Pole(pole, foot, head, Thick(g.Vary(0.055f, 0.08f)));
        }
        for (int k = 0; k < (whole ? 5 : 2); k++)
        {
            float x = (k % 2 == 0 ? -0.75f : 0.8f) + g.Vary(-0.2f, 0.2f), z = -1.1f - k * 0.5f;
            var at = g.In(x, whole && k < 2 ? 0.42f - k * 0.1f : 0.05f, z);
            var lie = k < 2 ? Quaternion.Euler(g.Vary(-8f, 8f), g.Vary(-20f, 20f), k % 2 == 0 ? 38f : -32f) : g.Along(x, z, g.Vary(-40f, 40f));
            g.Put(SolidShape.Box, CityLooks.OldThatch, at, new Vector3(g.Vary(0.8f, 1.1f), 0.07f, g.Vary(0.6f, 0.9f)), lie);
        }
        const float hearthX = 0.35f, hearthZ = 1.35f;
        int ring = whole ? 10 : 4;
        for (int k = 0; k < ring; k++)
        {
            float a = k * Mathf.PI * 2f / ring, wide = whole ? g.Vary(0.2f, 0.32f) : 0.42f;
            g.Lies(StoneLook(g.Vary(0f, 1f)), hearthX + Mathf.Cos(a) * 0.5f, hearthZ + Mathf.Sin(a) * 0.5f, new Vector3(wide, wide * 0.62f, wide * 0.8f), g.Vary(0f, 180f));
        }
        g.Lies(CityLooks.Soot, hearthX, hearthZ, new Vector3(0.82f, 0.06f, 0.82f), 0f, 0.02f, SolidShape.Round);
        const float postX = -1.5f, postZ = 1.1f;
        var post = g.In(postX, -0.3f, postZ);
        g.Pole(CityLooks.OldPlank, post, post + new Vector3(0.04f, 1.75f, 0.02f), 0.2f);
        Block(g, SolidShape.Pyramid, pole, new Vector3(g.half, (g.at(new Vector2(0f, -0.6f)) + 0.9f), g.half - 1.7f), new Vector3(1.8f, 1.8f, 2.6f));
        Block(g, SolidShape.Box, CityLooks.OldPlank, post + Vector3.up * 0.87f, new Vector3(0.2f, 1.75f, 0.2f));
        if (!whole) return;
        KitParts.Lashing(g.r, apex, 0.2f, false);
        for (int k = 0; k < 3; k++)
            g.Pole(CityLooks.Soot, g.In(hearthX - 0.3f + k * 0.12f, 0.06f, hearthZ - 0.25f + k * 0.16f), g.In(hearthX + 0.28f - k * 0.05f, 0.09f, hearthZ - 0.05f + k * 0.12f), 0.07f);
        Paddle(g, 1.75f, 0.9f);
        g.r.Begin(KitPart.Post, CityLooks.OldPlank);
        for (int k = 0; k < Days; k++)
        {
            int row = k / DaysARow, along = k % DaysARow;
            float up = 1.42f - along * 0.075f, a = 62f + row * 34f;
            var way = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            g.Put(SolidShape.Box, CityLooks.Opening, post + new Vector3(0.03f, 0.3f + up * 0.88f, 0.015f) + way * 0.093f, new Vector3(0.062f, 0.014f, 0.02f), Quaternion.Euler(0f, a, k % 5 == 0 ? 6f : -3f));
        }
    }

    static void Paddle(Ground g, float x, float z)
    {
        g.r.Begin(KitPart.Plank, CityLooks.WornPlank);
        const float yaw = 28f;
        var way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        var side = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
        g.Pole(CityLooks.WornPlank, g.In(x - way.x * 0.62f, 0.05f, z - way.z * 0.62f), g.In(x + way.x * 0.42f, 0.05f, z + way.z * 0.42f), 0.05f);
        var blade = new Vector2(x + way.x * 0.62f, z + way.z * 0.62f);
        g.Lies(CityLooks.WornPlank, blade.x - side.x * 0.055f, blade.y - side.z * 0.055f, new Vector3(0.1f, 0.03f, 0.52f), yaw - 3f, 0f);
        g.Lies(CityLooks.WornPlank, blade.x + side.x * 0.085f, blade.y + side.z * 0.085f, new Vector3(0.09f, 0.03f, 0.46f), yaw + 7f, 0f);
    }
}
