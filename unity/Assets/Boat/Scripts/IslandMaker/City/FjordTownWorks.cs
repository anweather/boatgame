using System.Collections.Generic;
using UnityEngine;

// The fjord town's works that are no building (#1028), each a building kit recipe with the place it is laid at, from the town's plan and its ground: the wharf's quay (a plank deck on a crib of logs filled with stone, piles and mooring posts at the river's edge), a crane at each store row, the timber bridges on their trestles with their rails, the market's well under its little roof, and the mill's race, a trough on posts from the stream to the wheel.
public static class FjordTownWorks
{
    public const float PlankWide = 0.26f, CribLog = 0.32f, CribFoot = -2.6f, RailHigh = 1.05f, TrestleEvery = 4.5f;

    static float U(int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(k, 77, salt);

    static KitRecipe Recipe(string type, float wide, float deep, int seed) => new(FjordTownKit.Id, type, BuildingRole.Street, false, wide, deep, seed);

    static float Turn(Vector2 along) => Mathf.Atan2(-along.y, along.x) * Mathf.Rad2Deg;

    public static float QuayLevel(FjordTownPlan plan)
    {
        float sum = 0f;
        int n = 0;
        foreach (var b in plan.buildings)
        {
            if (b.use != FjordTownUse.WharfStore) continue;
            sum += b.pad.floor;
            n++;
        }
        return sum / n - 0.25f;
    }

    public static IEnumerable<(KitRecipe recipe, Vector3 corner, float turn)> Of(FjordTownPlan plan)
    {
        float level = QuayLevel(plan);
        foreach (var w in plan.ways)
        {
            if (w.kind == FjordTownWayKind.Quay)
                for (int i = 1; i < w.line.Length; i++) yield return Quay(w.line[i - 1], w.line[i], w.width, level, i);
            if (w.kind == FjordTownWayKind.Bridge) yield return Bridge(plan, w, level);
        }
        int n = 0;
        foreach (var w in plan.works)
        {
            n++;
            if (w.kind == FjordTownWorkKind.Crane) yield return Crane(w, level, n);
            if (w.kind == FjordTownWorkKind.MillRace) yield return Race(plan, w);
            if (w.kind == FjordTownWorkKind.Well) yield return (Well(w.width, n), new Vector3(w.from.x, plan.ground.Height(w.from.x, w.from.y), w.from.y), 0f);
        }
    }

    static (KitRecipe, Vector3, float) Quay(Vector2 a, Vector2 b, float wide, float level, int seed)
    {
        var along = (b - a).normalized;
        float length = Vector2.Distance(a, b) + 0.03f, half = wide * 0.5f;
        var r = Recipe("quay", length, wide, seed);
        r.Fine();
        r.Begin(KitPart.Decking, CityLooks.WornPlank);
        int boards = Mathf.RoundToInt(length / PlankWide);
        for (int k = 0; k < boards; k++)
        {
            float x = length * k / boards, past = 0.08f * U(seed * 40 + k, 3301);
            r.Box(U(seed * 40 + k, 3303) < 0.3f ? CityLooks.OldPlank : CityLooks.WornPlank, new Vector3(x, -0.07f, -half - past), new Vector3(x + length / boards - 0.012f, 0.012f * U(seed * 40 + k, 3305), half + 0.4f));
        }
        for (int k = 1; k <= 3; k++)
            foreach (float x in new[] { -PlankWide * k, length + PlankWide * (k - 1) }) r.Box(CityLooks.WornPlank, new Vector3(x, -0.07f - 0.012f * k, -half), new Vector3(x + PlankWide - 0.012f, -0.012f * k, half + 0.3f));
        string log = CityLooks.OldLog;
        r.Begin(KitPart.Beam, log);
        foreach (float z in new[] { -half + 0.18f, 0f, half - 0.1f }) r.Box(log, new Vector3(0f, -0.33f, z - 0.13f), new Vector3(length, -0.07f, z + 0.13f));
        float foot = CribFoot - level;
        r.Begin(KitPart.Wall, CityLooks.Damp);
        r.Box(CityLooks.Damp, new Vector3(0f, foot, -half + 0.32f), new Vector3(length, -0.36f, half));
        r.Begin(KitPart.Beam, log);
        for (float y = foot + 0.1f; y < -0.4f; y += CribLog * 1.35f)
            r.Add(SolidShape.Smooth, log, new Vector3(length * 0.5f, y, -half + 0.24f), new Vector3(CribLog, length + 0.1f, CribLog), Quaternion.Euler(0f, 0f, 90f));
        for (int k = 0; k < 9; k++)
        {
            float x = length * U(seed * 9 + k, 3307), y = Mathf.Lerp(foot + 0.6f, -0.5f, U(seed * 9 + k, 3309));
            r.Add(SolidShape.Box, U(seed * 9 + k, 3311) < 0.5f ? CityLooks.Dulled : CityLooks.Rubble, new Vector3(x, y, -half + 0.3f), new Vector3(0.45f, 0.26f, 0.2f), Quaternion.Euler(0f, 0f, 20f * (U(seed * 9 + k, 3313) - 0.5f)));
        }
        bool moors = seed % 3 == 0;
        r.Begin(KitPart.Post, log);
        r.Add(SolidShape.Smooth, log, new Vector3(0.2f, (foot + (moors ? 0.85f : -0.05f)) * 0.5f, -half + 0.02f), new Vector3(0.3f, (moors ? 0.85f : -0.05f) - foot, 0.3f), Quaternion.identity);
        if (moors) KitParts.Lashing(r, new Vector3(0.2f, 0.5f, -half + 0.02f), 0.3f);
        r.FineTo();
        r.PlainBox(CityLooks.WornPlank, new Vector3(-0.1f, -0.12f, -half), new Vector3(length + 0.1f, 0f, half + 0.4f));
        r.PlainBox(log, new Vector3(-0.1f, foot, -half + 0.1f), new Vector3(length + 0.1f, -0.12f, -half + 0.5f));
        if (moors) r.PlainBox(log, new Vector3(0.05f, -0.5f, -half - 0.13f), new Vector3(0.35f, 0.85f, -half + 0.17f));
        return (r, new Vector3(a.x, level, a.y), Turn(along));
    }

    static (KitRecipe, Vector3, float) Bridge(FjordTownPlan plan, FjordTownWay w, float level)
    {
        Vector2 a = w.line[0], b = w.line[w.line.Length - 1], along = (b - a).normalized;
        float length = Vector2.Distance(a, b), half = w.width * 0.5f, arch = Mathf.Min(0.6f, length * 0.02f);
        float from = plan.ground.Height(a.x, a.y) + 0.12f, to = plan.ground.Height(b.x, b.y) + 0.12f;
        if (w.name == "the holm bridge") from = level;
        float Top(float x) => Mathf.Lerp(0f, to - from, x / length) + arch * Mathf.Sin(Mathf.PI * Mathf.Clamp01(x / length));
        var r = Recipe("timber bridge", length, w.width, 3);
        r.Fine();
        string log = CityLooks.OldLog;
        int boards = Mathf.RoundToInt(length / PlankWide);
        r.Begin(KitPart.Decking, CityLooks.WornPlank);
        for (int k = 0; k < boards; k++)
        {
            float x = length * k / boards, y = Top(x);
            r.Box(U(k, 3321) < 0.3f ? CityLooks.OldPlank : CityLooks.WornPlank, new Vector3(x, y - 0.07f, -half - 0.05f * U(k, 3323)), new Vector3(x + length / boards - 0.012f, y, half + 0.05f * U(k, 3325)));
        }
        int spans = Mathf.Max(1, Mathf.RoundToInt(length / TrestleEvery));
        for (int i = 0; i <= spans; i++)
        {
            float x = Mathf.Clamp(length * i / spans, 0.15f, length - 0.15f), y = Top(x);
            var p = a + along * x;
            float ground = plan.ground.Height(p.x, p.y) - from - 0.5f;
            foreach (float s in new[] { -1f, 1f })
            {
                r.Begin(KitPart.Post, log);
                float high = y - 0.3f - ground;
                r.Add(SolidShape.Smooth, log, new Vector3(x, ground + high * 0.5f, s * (half - 0.12f + high * 0.05f)), new Vector3(0.28f, high + 0.05f, 0.28f), Quaternion.Euler(-s * 5.7f, 0f, 0f));
                if (half > 1f) r.Box(log, new Vector3(x - 0.07f, y - 0.35f, s * half - 0.07f), new Vector3(x + 0.07f, y + RailHigh, s * half + 0.07f));
            }
            r.Begin(KitPart.Beam, log);
            r.Box(log, new Vector3(x - 0.15f, y - 0.42f, -half - 0.25f), new Vector3(x + 0.15f, y - 0.2f, half + 0.25f));
            foreach (float s in new[] { -1f, 1f }) r.PlainBox(log, new Vector3(x - 0.14f, ground, s * half - 0.14f), new Vector3(x + 0.14f, half > 1f ? y + RailHigh : y, s * half + 0.14f));
            if (y - 0.3f - ground > 1.6f && half > 1f)
                foreach (float s in new[] { -1f, 1f }) KitParts.Beam(r, log, new Vector3(x + 0.12f * s, y - 0.5f, s * (half - 0.1f)), new Vector3(x + 0.12f * s, Mathf.Max(ground + 0.4f, y - 0.5f - 2f * half), -s * half), 0.13f);
            if (i == spans) continue;
            float x1 = Mathf.Clamp(length * (i + 1) / spans, 0.15f, length - 0.15f), y1 = Top(x1);
            void Span(string look, float up, float z, float high, float wide) => r.Plain(SolidShape.Box, look, new Vector3((x + x1) * 0.5f, (y + y1) * 0.5f + up, z), new Vector3(x1 - x + 0.3f, high, wide), Quaternion.Euler(0f, 0f, Mathf.Atan2(y1 - y, x1 - x) * Mathf.Rad2Deg));
            Span(CityLooks.WornPlank, -0.12f, 0f, 0.24f, w.width);
            foreach (float s in new[] { -1f, 1f }) if (half > 1f) Span(CityLooks.WornPlank, RailHigh - 0.05f, s * half, 0.14f, 0.12f);
            foreach (float z in half > 1f ? new[] { -half + 0.2f, 0f, half - 0.2f } : new[] { -half + 0.2f, half - 0.2f })
                KitParts.Beam(r, log, new Vector3(x, y - 0.15f, z), new Vector3(x1, y1 - 0.15f, z), 0.2f, false);
            if (half <= 1f)
            {
                KitParts.Beam(r, CityLooks.Pole, new Vector3(x, y + 0.95f, -half), new Vector3(x1, y1 + 0.95f, -half), 0.08f);
                KitParts.Beam(r, log, new Vector3(x, y - 0.1f, -half), new Vector3(x, y + 1f, -half), 0.1f);
                continue;
            }
            foreach (float s in new[] { -1f, 1f })
            {
                KitParts.Beam(r, CityLooks.WornPlank, new Vector3(x, y + RailHigh, s * half), new Vector3(x1, y1 + RailHigh, s * half), 0.12f, false);
                KitParts.Beam(r, CityLooks.WornPlank, new Vector3(x, y + 0.55f, s * half), new Vector3(x1, y1 + 0.55f, s * half), 0.08f, false);
            }
        }
        r.FineTo();
        return (r, new Vector3(a.x, from, a.y), Turn(along));
    }

    public static Vector2 CraneFoot(FjordTownWork w)
    {
        var along = (w.to - w.from).normalized;
        return w.to - along * 2.1f + new Vector2(-along.y, along.x) * 2.6f;
    }

    static (KitRecipe, Vector3, float) Crane(FjordTownWork w, float level, int seed)
    {
        var r = Recipe("quay crane", 0.6f, 0.6f, seed);
        string log = CityLooks.OldLog;
        float high = 4.3f, reach = 2.6f, turned = 25f * (U(seed, 3331) - 0.5f);
        KitParts.Post(r, log, new Vector3(0f, -0.5f, 0f), high + 0.5f, 0.36f);
        KitParts.Beam(r, log, new Vector3(-0.9f, high - 0.25f, 0f), new Vector3(reach, high + 0.35f, 0f), 0.22f, false);
        KitParts.Beam(r, log, new Vector3(0f, high - 1.9f, 0f), new Vector3(reach * 0.62f, high + 0.05f, 0f), 0.16f, false);
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Beam(r, log, new Vector3(0f, 1.4f, 0f), new Vector3(-0.75f, 0f, s * 0.8f), 0.16f, false);
            KitParts.Beam(r, CityLooks.WornPlank, new Vector3(-0.32f, 1.1f, s * 0.34f), new Vector3(-0.32f, 1.1f, s * 0.6f), 0.07f);
        }
        KitParts.Beam(r, CityLooks.WornPlank, new Vector3(-0.32f, 1.1f, -0.32f), new Vector3(-0.32f, 1.1f, 0.32f), 0.26f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(-0.32f, 1.2f, 0f), new Vector3(-0.4f, high - 0.05f, 0f), 0.04f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(reach - 0.1f, high + 0.3f, 0f), new Vector3(reach - 0.1f, 1.5f, 0f), 0.045f);
        KitParts.Beam(r, CityLooks.Tarred, new Vector3(reach - 0.1f, 1.55f, 0f), new Vector3(reach - 0.1f, 1.28f, 0f), 0.1f);
        var along = (w.to - w.from).normalized;
        var at = CraneFoot(w);
        return (r, new Vector3(at.x, level, at.y), Turn(along) + turned);
    }

    public const float FlightSteep = 0.72f, FlightTread = 0.27f;

    public static IEnumerable<(KitRecipe recipe, Vector3 corner, float turn)> Flight(FjordTownWay w, System.Func<float, float, float> height)
    {
        var at = new List<Vector2>();
        for (int i = 1; i < w.line.Length; i++)
        {
            float length = Vector2.Distance(w.line[i - 1], w.line[i]);
            int n = Mathf.Max(1, Mathf.RoundToInt(length / FlightTread));
            for (int k = 0; k < n; k++) at.Add(Vector2.Lerp(w.line[i - 1], w.line[i], (k + 0.5f) / n));
        }
        var top = new float[at.Count];
        for (int k = 0; k < at.Count; k++) top[k] = height(at[k].x, at[k].y);
        for (int k = 1; k < at.Count; k++) top[k] = Mathf.Max(top[k], top[k - 1] - FlightSteep * FlightTread);
        for (int k = at.Count - 2; k >= 0; k--) top[k] = Mathf.Max(top[k], top[k + 1] - FlightSteep * FlightTread);
        for (int k = 0; k < at.Count; k++)
        {
            float ground = height(at[k].x, at[k].y);
            float lowest = ground;
            for (int i = Mathf.Max(0, k - 2); i <= Mathf.Min(at.Count - 1, k + 2); i++) lowest = Mathf.Min(lowest, height(at[i].x, at[i].y));
            if (top[k] - lowest < 0.24f && top[k] - ground < 0.04f) continue;
            var along = (at[Mathf.Min(k + 1, at.Count - 1)] - at[Mathf.Max(0, k - 1)]).normalized;
            var r = Recipe("a stone step", FlightTread, w.width, k);
            r.Begin(KitPart.Stair, CityLooks.Dulled);
            float half = w.width * 0.5f + 0.06f * U(k, 3351);
            r.Box(U(k, 3353) < 0.5f ? CityLooks.Dulled : CityLooks.Rubble, new Vector3(-FlightTread * 0.62f, lowest - top[k] - 0.45f, -half), new Vector3(FlightTread * 0.62f, 0.02f, half));
            yield return (r, new Vector3(at[k].x, top[k], at[k].y), Turn(along));
        }
    }

    static (KitRecipe, Vector3, float) Race(FjordTownPlan plan, FjordTownWork w)
    {
        var mill = plan.buildings.Find(b => b.use == FjordTownUse.Mill);
        var inward = (mill.pad.centre - w.to).normalized;
        var upstream = new Vector2(-inward.y, inward.x);
        if (Vector2.Dot(upstream, w.from - w.to) < 0f) upstream = -upstream;
        var end = w.to - inward * (FjordTownSteads.WheelOff + FjordTownSteads.WheelWide * 0.5f) + upstream * (FjordTownSteads.WheelAcross * 0.5f - 0.15f);
        float ends = mill.pad.floor + FjordTownSteads.WheelAxle + 0.55f, starts = Mathf.Max(ends + 0.25f, plan.ground.Height(w.from.x, w.from.y) + 0.1f), wide = 0.62f;
        var along = (end - w.from).normalized;
        float length = Vector2.Distance(end, w.from);
        var r = Recipe("mill race", length, wide, 5);
        float Level(float x) => Mathf.Lerp(0f, ends - starts, x / length);
        KitParts.Beam(r, CityLooks.OldPlank, new Vector3(0f, -0.03f, 0f), new Vector3(length, Level(length) - 0.03f, 0f), 0.06f, false);
        foreach (float s in new[] { -0.2f, 0f, 0.2f }) KitParts.Beam(r, CityLooks.WornPlank, new Vector3(0f, 0f, s * wide * 1.6f), new Vector3(length, Level(length), s * wide * 1.6f), 0.2f, false);
        foreach (float s in new[] { -1f, 1f })
            foreach (float up in new[] { 0.12f, 0.27f }) KitParts.Beam(r, CityLooks.WornPlank, new Vector3(0f, up, s * wide * 0.5f), new Vector3(length, Level(length) + up, s * wide * 0.5f), 0.14f, false);
        KitParts.Beam(r, CityLooks.Opening, new Vector3(0.02f, 0.06f, 0f), new Vector3(length - 0.02f, Level(length) + 0.06f, 0f), 0.24f, false);
        for (float x = 0.5f; x < length; x += 1.7f)
        {
            var p = w.from + along * x;
            float ground = plan.ground.Height(p.x, p.y) - starts - 0.4f, high = Level(x) - 0.08f - ground;
            r.Begin(KitPart.Post, CityLooks.OldLog);
            if (high > 0.45f)
                foreach (float s in new[] { -1f, 1f }) r.Box(CityLooks.OldLog, new Vector3(x - 0.07f, ground, s * wide * 0.42f - 0.07f), new Vector3(x + 0.07f, Level(x) - 0.08f, s * wide * 0.42f + 0.07f));
            r.Box(CityLooks.OldLog, new Vector3(x - 0.06f, Level(x) - 0.2f, -wide * 0.7f), new Vector3(x + 0.06f, Level(x) - 0.07f, wide * 0.7f));
        }
        return (r, new Vector3(w.from.x, starts, w.from.y), Turn(along));
    }

    static KitRecipe Well(float wide, int seed)
    {
        var r = Recipe("market well", wide, wide, seed);
        float half = wide * 0.5f + 0.1f;
        for (int k = 0; k < 10; k++)
            for (int row = 0; row < 3; row++)
            {
                float a = 36f * (k + (row % 2) * 0.5f);
                r.Begin(KitPart.Wall, CityLooks.Dulled);
                r.Add(SolidShape.Box, U(k * 3 + row, 3341) < 0.5f ? CityLooks.Dulled : CityLooks.Rubble, Quaternion.Euler(0f, a, 0f) * new Vector3(half, 0.02f + row * 0.28f, 0f), new Vector3(0.3f, 0.27f, 0.54f), Quaternion.Euler(0f, a, 0f));
            }
        KitParts.RoundFloor(r, CityLooks.Opening, new Vector3(0f, 0.25f, 0f), half - 0.1f, 0.2f);
        foreach (float s in new[] { -1f, 1f }) KitParts.Post(r, CityLooks.WornPlank, new Vector3(s * (half + 0.12f), -0.2f, 0f), 2.4f, 0.14f);
        KitParts.Beam(r, CityLooks.WornPlank, new Vector3(-half - 0.3f, 1.3f, 0f), new Vector3(half + 0.3f, 1.3f, 0f), 0.17f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0f, 1.3f, 0.08f), new Vector3(0f, 0.7f, 0.08f), 0.03f);
        KitParts.Tub(r, CityLooks.WornPlank, new Vector3(0f, 0.45f, 0.08f), 0.32f, 0.3f);
        TimberParts.Roof(r, CityLooks.OldPlank, null, -half - 0.2f, -0.55f, half + 0.2f, 0.55f, 2.1f, 0.55f, false, seed, 0.2f, 0.2f, 0.2f);
        return r;
    }
}
