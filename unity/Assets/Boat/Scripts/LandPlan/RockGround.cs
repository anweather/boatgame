using UnityEngine;

// Which kind of rock the ground at a place would hold (B82), by its height, slope, the foot of steep ground and the noise that clumps them, the forest island's waterline and cove by their own rule; and what is kept clear of rocks: the village and its way to the dock, the hill path, bare and built places, the shrine's ledge and the palms' stems.
public static class RockGround
{
    public const float BeachTop = 1.6f, PathClear = 0.6f, ClearOfStem = 4.5f, TopClear = 1.6f, BareRoom = 2.5f;
    public const float CoveOut = 25f, LandingClear = 14f, HeadlandSea = 30f, OutcropSteep = 1.2f;
    public const float WaterlineFrom = -4f, WaterlineTo = 4f;

    public const float GrownTopsBoulders = 0.1f;

    internal static bool Choose(IslandPlan plan, Vector2 local, float h, float slope, float peak, System.Func<Vector2, float> ground, float roll, out IslandRocks.Kind kind)
    {
        kind = IslandRocks.Kind.Stone;
        var world = plan.Anchor + local;
        float clump = Mathf.Clamp01(IslandPlan.Noise(world * 0.035f + new Vector2(311f, 97f)) * 1.6f + 0.5f);
        clump *= clump;
        if (plan.kind == IslandKind.Tall && TallKind(plan, ground, local, h, slope, peak, roll, clump, out kind, out bool any)) return any;
        if (h < BeachTop)
        {
            if (slope > 0.25f) return false;
            kind = IslandRocks.Kind.Stone;
            float beach = plan.kind == IslandKind.Atoll ? 0.12f : plan.kind == IslandKind.Islet ? 0.5f : 0.45f;
            return roll < beach * clump;
        }
        if (h < 1.6f || plan.kind == IslandKind.Atoll) return false;
        float rise = peak > 0f ? h / peak : 0f;
        bool crag = plan.kind == IslandKind.Islet;
        float chance;
        if (rise > 0.55f && slope < (crag ? 1.3f : 0.75f) && plan.Grown != null)
        {
            kind = IslandRocks.Kind.Boulder;
            chance = GrownTopsBoulders * (0.3f + clump);
        }
        else if (rise > 0.55f && slope < (crag ? 1.3f : 0.75f))
        {
            kind = IslandRocks.Kind.Outcrop;
            chance = (crag ? 0.4f : 0.25f) * (0.4f + clump);
        }
        else if (slope > 0.45f)
        {
            kind = IslandRocks.Kind.Boulder;
            chance = (crag ? 0.6f : 0.4f) * (0.3f + clump);
        }
        else if (Foot(ground, local, h))
        {
            kind = IslandRocks.Kind.Scree;
            chance = 0.5f * (0.3f + clump);
        }
        else
        {
            kind = IslandRocks.Kind.Boulder;
            chance = 0.04f * clump;
        }
        return roll < chance;
    }

    static bool TallKind(IslandPlan plan, System.Func<Vector2, float> ground, Vector2 local, float h, float slope, float peak, float roll, float clump, out IslandRocks.Kind kind, out bool any)
    {
        kind = IslandRocks.Kind.Block;
        any = false;
        if (OnTheCove(plan, local, h))
        {
            kind = IslandRocks.Kind.Boulder;
            any = roll < 0.5f * (0.3f + clump);
            return true;
        }
        bool waterline = h >= WaterlineFrom && h <= WaterlineTo;
        if (waterline && Foot(ground, local, Mathf.Max(h, 0f)))
        {
            kind = roll < 0.5f * clump + 0.1f ? IslandRocks.Kind.Column : IslandRocks.Kind.Block;
            any = roll < 0.95f;
            return true;
        }
        if (h < BeachTop) return h < 0.35f;
        float rise = peak > 0f ? h / peak : 0f;
        if (Foot(ground, local, h))
        {
            float chance = 0.75f * (0.3f + clump), share = roll / Mathf.Max(chance, 1e-4f);
            kind = share < 0.2f ? IslandRocks.Kind.Column : share < 0.45f ? IslandRocks.Kind.Boulder : share < 0.75f ? IslandRocks.Kind.Scree : IslandRocks.Kind.Block;
            any = roll < chance;
            return true;
        }
        if (slope > OutcropSteep || rise > 0.55f && slope < 0.75f)
        {
            kind = IslandRocks.Kind.Outcrop;
            any = roll < 0.35f * (0.3f + clump);
            return true;
        }
        if (slope > 0.45f || rise > 0.55f)
        {
            kind = IslandRocks.Kind.Block;
            any = roll < 0.3f * (0.3f + clump);
            return true;
        }
        any = roll < 0.04f * clump;
        return true;
    }

    static bool OnTheCove(IslandPlan plan, Vector2 local, float h)
    {
        var t = plan.tall;
        if (t == null || h < 0.35f || h > BeachTop + 1.5f) return false;
        var world = plan.centre + local;
        return (world - t.cove).magnitude < TallLand.CoveRound + CoveOut && (world - t.landing).magnitude > LandingClear
            && (world - t.landingWater).magnitude > LandingClear && (world - t.streamMouth).magnitude > IslandRocks.MouthClear;
    }

    internal static bool Headland(System.Func<Vector2, float> ground, Vector2 local)
    {
        int sea = 0;
        for (int k = 0; k < 12; k++)
        {
            float a = k * Mathf.PI / 6f;
            if (ground(local + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * HeadlandSea) < -0.5f) sea++;
        }
        return sea >= 7;
    }

    static bool Foot(System.Func<Vector2, float> ground, Vector2 local, float h)
    {
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (ground(local + way * 9f) - h > 4.5f && ground(local + way * 4.5f) - h > 1.6f) return true;
        }
        return false;
    }

    public const float LedgeClear = TallLand.LedgeFlat + 3f;

    internal static bool Clear(IslandPlan plan, Vector2 local, WithinReach<Vector2> clearOf, bool inWater = false)
    {
        if (!inWater && plan.made is ILeftByWater { Left: true } left && left.InWater(local)) return false;
        var world = plan.Anchor + local;
        if (plan.bare != null)
            for (int k = 0; k < 5; k++)
                if (plan.bare(local + (k == 0 ? Vector2.zero : new Vector2(Mathf.Cos(k * Mathf.PI * 0.5f), Mathf.Sin(k * Mathf.PI * 0.5f)) * BareRoom))) return false;
        if (plan.built != null)
            for (int k = 0; k < 5; k++)
                if (plan.built.Kept(local + (k == 0 ? Vector2.zero : new Vector2(Mathf.Cos(k * Mathf.PI * 0.5f), Mathf.Sin(k * Mathf.PI * 0.5f)) * BareRoom))) return false;
        if (plan.tall != null && (world - plan.tall.shrineLedge).magnitude < LedgeClear) return false;
        if (plan.villageRound > 0f)
        {
            var v = world - plan.village;
            if (v.magnitude < plan.villageRound * 1.6f) return false;
            float along = Vector2.Dot(v, plan.villageWay);
            float toDock = Vector2.Dot(plan.dockFrom - plan.village, plan.villageWay) + 12f;
            if (along > 0f && along < toDock && (v - plan.villageWay * along).magnitude < 10f) return false;
        }
        if (plan.path != null && (plan.path.From(world) < HillPath.Worn + PathClear || (world - plan.path.Top).magnitude < HillPath.Pad * TopClear)) return false;
        foreach (var c in clearOf.At(local))
            if ((c - local).sqrMagnitude < ClearOfStem * ClearOfStem) return false;
        return true;
    }

    internal static bool OffThePath(IslandPlan plan, Vector2 local, float wide) => OffTheFootpath(plan, local, wide) && (plan.path == null || plan.path.From(plan.Anchor + local) >= HillPath.Worn + PathClear + wide * 0.55f);

    static bool OffTheFootpath(IslandPlan plan, Vector2 local, float wide) => plan.planted?.trodden.Count is null or 0 || !IslandWorld.Current.OldLand || plan.planted.FromAWayWithin(local, wide) >= wide * 0.55f;
}
