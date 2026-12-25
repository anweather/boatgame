using UnityEngine;

// Which flora zone a place on an island is (F60; docs/design/studies/island-flora/, "How an island is laid out"), read from the island's plan alone: deep water, the reef flat and lagoon, the wet beach below high water, the strand's sand above it, the salt scrub within a few metres' rise of the sea, the village's gardens, a hollow's stream bank, the dry upper slope, the hilltop the plan keeps open, and the lowland between.
public static class FloraZones
{
    public const float DeepBelow = -6f, StrandGreen = 0.45f, ScrubRise = 3f, VillageReach = 1.6f, VillageAbove = 2.2f, HollowReach = 12f, HollowDeep = 0.6f, DryFrom = 0.55f, Nudge = 0.75f;

    public static FloraZone At(IslandPlan plan, Vector2 xz)
    {
        float h = plan.Height(xz);
        if (h < DeepBelow) return FloraZone.Deep;
        if (h < 0f) return FloraZone.ReefFlat;
        var local = xz - plan.centre;
        float water = LandLook.HighWaterAt(local);
        if (h < water) return FloraZone.Beach;
        if (LandLook.GreenAt(local, h, Upright(plan, xz)) < StrandGreen) return FloraZone.Strand;
        float peak = plan.Extent.peak;
        if (InlandPlants.OnTheHilltop(plan, h, peak)) return FloraZone.Hilltop;
        if (plan.villageRound > 0f && h > water + VillageAbove && (xz - plan.village).magnitude < plan.villageRound * VillageReach) return FloraZone.VillageGardens;
        if (h < water + ScrubRise) return FloraZone.SaltScrub;
        if (Hollow(plan, xz, h) > HollowDeep) return FloraZone.StreamBank;
        if (peak > 0f && h > DryFrom * peak) return FloraZone.DrySlope;
        return FloraZone.Lowland;
    }

    public static float Upright(IslandPlan plan, Vector2 xz)
    {
        float dx = plan.Height(xz + new Vector2(Nudge, 0f)) - plan.Height(xz - new Vector2(Nudge, 0f));
        float dz = plan.Height(xz + new Vector2(0f, Nudge)) - plan.Height(xz - new Vector2(0f, Nudge));
        var n = new Vector3(-dx, 2f * Nudge, -dz).normalized;
        return n.y;
    }

    public static float Hollow(IslandPlan plan, Vector2 xz, float h)
    {
        float sum = 0f;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI * 0.25f;
            sum += plan.Height(xz + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * HollowReach);
        }
        return sum / 8f - h;
    }
}
