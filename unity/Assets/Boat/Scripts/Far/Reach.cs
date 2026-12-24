using System.Collections.Generic;
using UnityEngine;

// How far things are drawn (B168, unity/docs/islands-and-land.md "How far things are drawn"): the one place for the world's distances; the horizon is the world's shape's (WorldShapes.Now, B175, the radius dial). Each island is drawn as itself within its hand-over (NearWithin, never nearer than PastTheShore off its own edge, or one on a vast island's shore would stand on its far shape, measured in three dimensions from the eye to the sea at its middle, Away: straight above too, #20) and as its far shape past it, the two crossing over a band past the hand-over (ShownFrom, F40: the island itself shown from the band's far edge under its far shape, which fades out across the band, FarLeft, so the shore, surf and roads come in by degrees and not in a frame); a far shape is drawn while its top stands over the curve of the world from the eye and the air (Air.Seen) has left more than one step of colour of it; past DrawnAt every far shape is drawn nearer and smaller (Air.hlsl's EarthBent); the islands are built and dropped, their ground and palms drawn in full and coarse, at fixed distances, each turned into a share of the screen for the camera's own field of view.
public static class Reach
{
    public const float SeaReach = 6000f, DrawnAt = Air.DrawnAt, BoundsShrunkFrom = 6500f, CameraFar = 525000f;
    public const float TallNear = 1200f, LowNear = 2000f, PastTheShore = 300f, HandOverBand = 0.25f, BuildWithin = 3200f, DropBeyond = 4600f;
    public const float GroundNear = SmallLevels.RocksNearTo, PalmNear = 140f, NearDrawnTo = 4200f, PalmsSimpleTo = NearDrawnTo * 0.6f;
    public const float Faintest = 1f / 255f, TallSeenTo = 60000f, LowSeenTo = 40000f, PalmsTallest = 16f, LowTallest = 96f, LooksFrom = 25f;

    public static float NearWithin(IslandSeen plan) => plan.Tall ? TallNear : Mathf.Max(LowNear, plan.half + PastTheShore);

    public static float Away(Vector2 centre, Vector2 eye, float eyeHeight) => new Vector3(centre.x - eye.x, eyeHeight, centre.y - eye.y).magnitude;

    public static bool WoodsAsked(IslandSeen plan, Vector3 eye) => plan.WoodsKnown || Away(World.Near(plan.centre, new Vector2(eye.x, eye.z)), new Vector2(eye.x, eye.z), eye.y) > BuildWithin;

    public static float ShownFrom(IslandSeen plan) => NearWithin(plan) * (1f + HandOverBand);

    public static bool ShownNear(IslandSeen plan, float away) => away < ShownFrom(plan);

    public static float FarLeft(IslandSeen plan, float away) => Mathf.Clamp01((away - NearWithin(plan)) / (ShownFrom(plan) - NearWithin(plan)));

    public static float Share(float size, float distance, float fieldOfView) => Mathf.Clamp(size / (distance * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad)), 0.0005f, 0.99f);

    public static float Horizon(float height) => WorldShapes.Now.Horizon(height);

    public static float OverHorizon(IWorldShape shape, float eye, float top) => shape.Horizon(eye) + shape.Horizon(top);

    public static float OverHorizon(float eye, float top) => OverHorizon(WorldShapes.Now, eye, top);

    public static float PixelsOver(IWorldShape shape, float top, float nearest, float eye, float fieldOfView, float rows)
    {
        float hidden = shape.Drop(Mathf.Max(0f, nearest - shape.Horizon(eye)), 0f);
        float over = top - hidden;
        if (over <= 0f) return 0f;
        return over / (Mathf.Max(nearest, 1f) * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad)) * rows;
    }

    public static float AirSeenTo(Air air)
    {
        if (!air.under && air.reach <= 0f) return float.MaxValue;
        float a = air.Linear, g = air.Gaussian, most = -Mathf.Log(Faintest);
        if (g <= 0f) return a > 0f ? most / a : float.MaxValue;
        return (-a + Mathf.Sqrt(a * a + 4f * g * g * most)) / (2f * g * g);
    }

    public static float AirSeenTo(Air air, float eye, float top)
    {
        if (!LowHaze.Asked || air.under || air.reach <= 0f) return AirSeenTo(air);
        air.reach = 1f / LowHaze.LinearTo(air, eye, Mathf.Max(top, 0f), 0f, 0f);
        return AirSeenTo(air);
    }

    public static float MostSeen(IslandSeen plan) => plan.Tall || plan.Grown ? TallSeenTo : LowSeenTo;

    public static float SeenTo(IslandSeen plan, Air air, float eye, float top) => Mathf.Min(Mathf.Min(MostSeen(plan), OverHorizon(eye, top)), AirSeenTo(air, eye, top));

    public static float Tallest(IslandSeen plan) => plan.Tall ? plan.TallHighest + 40f : Mathf.Max(plan.Extent.peak, 4f) + PalmsTallest + (FarSights.SmokeShown ? FarSights.MostOver(plan) : 0f);

    public static float LooksTo(IslandSeen plan, float eye) => Mathf.Min(MostSeen(plan), OverHorizon(eye + LooksFrom, Tallest(plan)));

    public static float LooksTo(float eye, float peak) => Mathf.Min(LowSeenTo, OverHorizon(eye + LooksFrom, Mathf.Max(peak, 4f) + PalmsTallest));

    public static void Wanted(int worldSeed, Vector2 eye, float eyeHeight, List<IslandSeen> near, List<IslandSeen> into)
    {
        into.Clear();
        IslandsSeen.Near(worldSeed, eye, LowSeenTo, near);
        bool forest = false;
        foreach (var p in near)
        {
            forest |= p.Tall;
            if ((p.centre - eye).magnitude - p.half <= LooksTo(p, eyeHeight)) into.Add(p);
        }
        var f = IslandsSeen.Forest(worldSeed);
        f = f.Moved(new Vector2(World.Near(f.centre.x, World.Of(eye).x) - f.centre.x, 0f) - World.By);
        if (!forest && (f.centre - eye).magnitude - f.half <= LooksTo(f, eyeHeight)) into.Add(f);
        var home = IslandsSeen.Home(worldSeed);
        if (home.Grown)
        {
            home = home.Moved(new Vector2(World.Near(home.centre.x, World.Of(eye).x) - home.centre.x, 0f) - World.By);
            bool listed = false;
            foreach (var p in into) listed |= p.Original == home.Original;
            if (!listed && (home.centre - eye).magnitude - home.half <= LooksTo(home, eyeHeight)) into.Add(home);
        }
        into.Sort((a, b) => (a.centre - eye).sqrMagnitude.CompareTo((b.centre - eye).sqrMagnitude));
    }
}
