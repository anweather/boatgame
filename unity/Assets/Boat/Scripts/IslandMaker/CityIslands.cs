using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

// A great city's island is about ten times the city (C95, the user, 2026-11-30: "City should be like 10% of the island area in most cases. The rest of the island exists to support the city"), grown away from the city (the user's answer: "the city's own ground stays exactly as it was and the new land is added on the far side"): once the world has its five cities and their kinds, each city's island as fitted keeps its own recipe and is given grown land, a rolling island of its biome joined to its far side (the side away from where the city stands, turned up to Turns either way for room), as much as brings the island's land to LandWanted; the grown land is held down behind KeepAhead past the city's site (IslandRecipe.keepFrom) and, once the city is laid, under its own ground (CityKeep), and stops where its land would come within IslandLayout.Apart of another island's, of its square's edge or of home's hand-made islands (HomeKeep). The hulks live by trade alone (TradeAlone) and are not grown. Each grown island keeps its recipe as placed, and making the world's sites again starts from those (AsPlaced).
public static class CityIslands
{
    public const float CityLand = 226000f, Tenfold = 10f, LandOverEstimate = 1.25f, HomeKeep = 4000f;
    public const float KeepAhead = 560f, JoinOverlap = 60f, NearShare = 0.8f, Overlap = 1.12f, LeastGrown = 120f, JoinStep = 20f, JoinWide = 160f, LookStep = 8f;

    public static readonly string[] TradeAlone = { "hulks" };

    public static readonly float[] Turns = { 0f, 20f, -20f, 40f, -40f };

    static readonly ConcurrentDictionary<string, IslandRecipe> made = new();

    public static bool Grows(CityTheme theme) => theme != null && System.Array.IndexOf(TradeAlone, theme.id) < 0;

    public static float LandWanted => Tenfold * CityLand / LandOverEstimate;

    public static void Grow(WorldSites ws, List<PlacedIsland> placed)
    {
        foreach (var p in placed)
        {
            if (!ws.cityKeys.Contains(p.key) || !Grows(ws.ThemeOf(p.key))) continue;
            p.asPlaced ??= p.recipe;
            p.recipe = GrownOf(p, placed);
        }
    }

    public static void AsPlaced(List<PlacedIsland> placed)
    {
        foreach (var p in placed)
            if (p.asPlaced != null) p.recipe = p.asPlaced;
    }

    public static IslandRecipe GrownOf(PlacedIsland p, List<PlacedIsland> placed)
    {
        var room = Room(p, placed);
        string key = KeyOf(p, room);
        var r = made.GetOrAdd(key, _ => Make(p.asPlaced ?? p.recipe, p.centre, new Vector2Int(p.i, p.j), room));
        return r.Grown ? Copy(r) : p.asPlaced ?? p.recipe;
    }

    static IslandRecipe Copy(IslandRecipe r) => r.Bare().With(r);

    static IslandRecipe With(this IslandRecipe bare, IslandRecipe from)
    {
        bare.grownX = from.grownX;
        bare.grownY = from.grownY;
        bare.grownRadius = from.grownRadius;
        bare.grownPeak = from.grownPeak;
        bare.grownTurn = from.grownTurn;
        bare.grownSeed = from.grownSeed;
        bare.awayX = from.awayX;
        bare.awayY = from.awayY;
        bare.keepFrom = from.keepFrom;
        return bare;
    }

    static List<Vector3> Room(PlacedIsland p, List<PlacedIsland> placed)
    {
        var room = new List<Vector3>();
        foreach (var o in placed)
        {
            if (o == p) continue;
            if (World.Distance(o.centre, p.centre) < 2f * IslandRecipe.Square) room.Add(new Vector3(o.centre.x - p.centre.x, o.centre.y - p.centre.y, o.recipe.LandReach + IslandLayout.Apart));
        }
        var home = World.HomeCentre - p.centre;
        room.Add(new Vector3(home.x, home.y, HomeKeep + IslandLayout.Apart));
        return room;
    }

    static string KeyOf(PlacedIsland p, List<Vector3> room)
    {
        var r = p.asPlaced ?? p.recipe;
        var o = new System.Text.StringBuilder();
        o.Append(r.seed).Append('/').Append(r.biome?.id).Append('/').Append(r.form).Append('/').Append(r.scale);
        foreach (float f in new[] { r.radius, r.stretch, r.turn, r.rough, r.peak, r.beachArc, r.beachBearing, r.cliffs, r.reefOut, r.reefWidth, r.deep, p.centre.x, p.centre.y })
            o.Append('/').Append(System.BitConverter.ToInt32(System.BitConverter.GetBytes(f), 0));
        o.Append('/').Append(r.beaches).Append('/').Append(r.reef).Append('/').Append(p.i).Append(',').Append(p.j);
        foreach (var v in room)
            o.Append('|').Append(System.BitConverter.ToInt32(System.BitConverter.GetBytes(v.x), 0)).Append(',').Append(System.BitConverter.ToInt32(System.BitConverter.GetBytes(v.y), 0)).Append(',').Append(System.BitConverter.ToInt32(System.BitConverter.GetBytes(v.z), 0));
        return o.ToString();
    }

    public static IslandRecipe Make(IslandRecipe asPlaced, Vector2 centre, Vector2Int square, List<Vector3> room)
    {
        var shape = IslandMaker.Fitted(asPlaced, out _);
        var bare = shape.recipe;
        if (bare.OwnEstimatedLand >= LandWanted) return bare;
        var site = SitePlanner.Plan(shape, SiteGrant.City).sites[0].at;
        var from = site.sqrMagnitude > 1f ? -site.normalized : Vector2.right;
        float r0 = FullRadius(bare);
        IslandRecipe best = null;
        float bestLand = 0f;
        foreach (float turn in Turns)
        {
            var away = Turned(from, turn);
            float far = Farthest(shape, away);
            float keepFrom = Mathf.Min(KeepAhead - site.magnitude, far - JoinOverlap);
            float nearEdge = far - JoinOverlap;
            float lo = 0f, hi = r0;
            if (!Fits(bare, centre, square, room, away, nearEdge, LeastGrown)) continue;
            if (Fits(bare, centre, square, room, away, nearEdge, hi)) lo = hi;
            else
                for (int k = 0; k < 12; k++)
                {
                    float mid = 0.5f * (lo + hi);
                    if (Fits(bare, centre, square, room, away, nearEdge, mid)) lo = mid;
                    else hi = mid;
                }
            var grown = Joined(bare, away, keepFrom, nearEdge, lo, centre, square, room);
            if (grown == null) continue;
            float land = IslandRecipe.GrownLandOf(grown.grownRadius, bare.stretch);
            if (land > bestLand * 1.15f)
            {
                best = grown;
                bestLand = land;
            }
        }
        return best ?? bare;
    }

    public static float FullRadius(IslandRecipe bare) => Mathf.Sqrt(Mathf.Max(0f, LandWanted - bare.OwnEstimatedLand) * Overlap / (Mathf.PI * bare.stretch * 0.8f));

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    public static float Farthest(IslandShape shape, Vector2 away)
    {
        float most = 0f, reach = shape.recipe.LandReach;
        for (float turn = -60f; turn <= 60f; turn += 10f)
        {
            var d = Turned(away, turn);
            for (float t = 0f; t <= reach; t += LookStep)
                if (shape.Natural(d * t) > 0f) most = Mathf.Max(most, Vector2.Dot(d * t, away));
        }
        return most;
    }

    static float CentreAlong(float nearEdge, float r) => nearEdge + r * NearShare;

    static bool Fits(IslandRecipe bare, Vector2 centre, Vector2Int square, List<Vector3> room, Vector2 away, float nearEdge, float r) => FitsAt(bare, centre, square, room, away * CentreAlong(nearEdge, r), r);

    static bool FitsAt(IslandRecipe bare, Vector2 centre, Vector2Int square, List<Vector3> room, Vector2 at, float r)
    {
        float reach = bare.GrownReachOf(r);
        foreach (var o in room)
            if ((new Vector2(o.x, o.y) - at).magnitude - o.z < reach) return false;
        var off = centre + at - WorldSites.Middle(square);
        return Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y)) + reach <= IslandRecipe.Square * 0.5f - IslandLayout.Apart * 0.5f;
    }

    static IslandRecipe Joined(IslandRecipe bare, Vector2 away, float keepFrom, float nearEdge, float r, Vector2 centre, Vector2Int square, List<Vector3> room)
    {
        if (r < LeastGrown) return null;
        var grown = bare.Bare();
        grown.grownRadius = r;
        grown.grownSeed = (int)(float)(Seeded.Plan(bare.seed, 950) * 1e9f);
        grown.grownTurn = Seeded.Plan(bare.seed, 952) * Mathf.PI;
        grown.grownPeak = bare.form == Landform.Shelf ? bare.peak : Mathf.Min(bare.peak, bare.peak * IslandRecipe.PeakForRadius(r) / IslandRecipe.PeakForRadius(bare.radius));
        grown.awayX = away.x;
        grown.awayY = away.y;
        grown.keepFrom = keepFrom;
        for (float along = CentreAlong(nearEdge, r); along >= keepFrom; along -= JoinStep)
        {
            var at = away * along;
            if (!FitsAt(bare, centre, square, room, at, r)) continue;
            grown.grownX = at.x;
            grown.grownY = at.y;
            if (Joins(new IslandShape(grown), away, along)) return grown;
        }
        return null;
    }

    static bool Joins(IslandShape shape, Vector2 away, float to)
    {
        var side = new Vector2(-away.y, away.x);
        for (float off = 0f; off <= JoinWide; off += JoinStep * 2f)
            if (JoinsAlong(shape, away, side * off, to) || (off > 0f && JoinsAlong(shape, away, -side * off, to))) return true;
        return false;
    }

    static bool JoinsAlong(IslandShape shape, Vector2 away, Vector2 off, float to)
    {
        bool seen = false;
        for (float t = 0f; t <= to; t += LookStep)
        {
            shape.Natural(off + away * t, out float inland, out _);
            if (inland > 0f) seen = true;
            else if (seen) return false;
        }
        return seen;
    }
}
