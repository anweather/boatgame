using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

// A great city's island has room for its districts and the fields that feed it (C95, the user, 2026-11-30: "The rest of the island exists to support the city"; D63, the user, 2026-12-04: "the islands with cities on them feel like they should be bigger": LandWanted, never under LandLeast), grown outward round the city as one island (the user, on the second try's thin neck: "the island grows outward around the city"): once the world has its five cities and their kinds, each city's island as fitted keeps its own recipe and is given grown land, a broad rolling island of its biome (the giant's a bigger giant, its own form and lie) whose shore runs RimInside inside the city's coast and round both its flanks, centred inland of the city (straight in, or turned up to Turns either way for room, and on the city nearest home turned first off the way its boats come in), as large as brings the island's land to LandWanted; the grown land is held down seaward of the city's coast (IslandRecipe.keepFrom) and, once the city is laid, under its own ground (CityKeep), and stops where its land would come within IslandLayout.Apart of another island's, more than PastSquare past its square's edge, or near home's hand-made islands (HomeKeep). The hulks live by trade alone (TradeAlone) and are not grown. Each grown island keeps its recipe as placed, and making the world's sites again starts from those (AsPlaced).
public static class CityIslands
{
    public const float LandWanted = 3600000f, LandLeast = 3000000f, HomeKeep = 4000f, PastSquare = 1400f, FacesHome = 0.7f;
    public const float RimInside = 40f, CutPast = 20f, Overlap = 1.6f, LeastGrown = 120f, LookStep = 8f, LandStep = 36f, TurnGain = 1.15f, Reached = 0.99f, MostStretch = 1.3f, MostRough = 0.22f;
    public const int Halvings = 10;

    public static readonly string[] TradeAlone = { "hulks" };

    public static readonly float[] Turns = { 0f, 20f, -20f, 40f, -40f };

    static readonly ConcurrentDictionary<string, IslandRecipe> made = new();

    public static bool Grows(CityTheme theme) => theme != null && System.Array.IndexOf(TradeAlone, theme.id) < 0;

    public static void Grow(WorldSites ws, List<PlacedIsland> placed)
    {
        if (LandFirst.By != null) FirstIslands.Ahead(placed.FindAll(p => ws.cityKeys.Contains(p.key) && LandFirst.Takes(ws.ThemeOf(p.key))).ConvertAll(ws.OrderOf), ws.worldSeed);
        foreach (var p in placed)
        {
            if (!ws.cityKeys.Contains(p.key)) continue;
            if (LandFirst.Takes(ws.ThemeOf(p.key)) && MadeFirst(ws, p, placed)) continue;
            if (!Grows(ws.ThemeOf(p.key))) continue;
            p.asPlaced ??= p.recipe;
            p.recipe = GrownOf(p, placed);
        }
    }

    static bool MadeFirst(WorldSites ws, PlacedIsland p, List<PlacedIsland> placed)
    {
        var room = Room(p, placed);
        var recipe = FirstIslands.For(ws.OrderOf(p), ws.worldSeed, p.centre, new Vector2Int(p.i, p.j), room, KeyOf(p, room));
        if (recipe == null) return false;
        p.asPlaced ??= p.recipe;
        (recipe.warmth, recipe.wetness, recipe.strangeness) = (p.asPlaced.warmth, p.asPlaced.wetness, p.asPlaced.strangeness);
        p.recipe = recipe;
        return true;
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
        bare.grownStretch = from.grownStretch;
        bare.grownRough = from.grownRough;
        bare.grownLand = from.grownLand;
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
            if (World.Distance(o.centre, p.centre) < 2f * IslandRecipe.Square) {
                var off = World.Offset(p.centre, o.centre);
                room.Add(new Vector3(off.x, off.y, o.recipe.LandReach + IslandLayout.Apart));
            }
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
        if (LandOf(shape.recipe, null) >= LandWanted) return shape.recipe;
        var (shore, toCity) = Harbour(shape, SitePlanner.Plan(shape, SiteGrant.City).sites[0].at);
        return Outward(shape.recipe, shore, toCity, centre, square, room);
    }

    public static IslandRecipe Outward(IslandRecipe bare, Vector2 shore, Vector2 toCity, Vector2 centre, Vector2Int square, List<Vector3> room, float behind = 0f)
    {
        float own = LandOf(bare, null);
        if (own >= LandWanted || SleepingBody.Is(bare)) return bare;
        float coast = Vector2.Dot(shore, toCity) - behind;
        var anchor = shore - toCity * (RimInside + behind);
        IslandRecipe best = null;
        float bestLand = own;
        foreach (float turn in OffTheWayFromHome(centre, toCity))
        {
            var inward = -Turned(toCity, turn);
            var grown = Sized(bare, toCity, inward, anchor, coast, centre, square, room, out float land);
            if (grown == null) continue;
            if (land > bestLand * TurnGain || (best == null && land > bestLand))
            {
                best = grown;
                bestLand = land;
            }
            if (bestLand >= LandWanted * Reached) break;
        }
        if (best == null) return bare;
        best.grownLand = bestLand;
        return best;
    }

    static float[] OffTheWayFromHome(Vector2 centre, Vector2 seaward)
    {
        var toHome = World.Offset(centre, World.HomeCentre);
        if (toHome.magnitude > WorldSites.HomeCityWithinKm * 1000f || Vector2.Dot(toHome.normalized, seaward) > FacesHome) return Turns;
        float side = seaward.x * toHome.y - seaward.y * toHome.x > 0f ? 1f : -1f;
        return new[] { 40f * side, 20f * side, 0f, -20f * side, -40f * side };
    }

    static IslandRecipe Sized(IslandRecipe bare, Vector2 toCity, Vector2 inward, Vector2 anchor, float coast, Vector2 centre, Vector2Int square, List<Vector3> room, out float land)
    {
        land = 0f;
        float lo = LeastGrown, hi = FullRadius(bare) * Overlap;
        if (!Fits(bare, toCity, inward, anchor, coast, centre, square, room, lo)) return null;
        if (!Fits(bare, toCity, inward, anchor, coast, centre, square, room, hi))
            for (int k = 0; k < Halvings; k++)
            {
                float mid = 0.5f * (lo + hi);
                if (Fits(bare, toCity, inward, anchor, coast, centre, square, room, mid)) lo = mid;
                else hi = mid;
            }
        else lo = hi;
        var most = Grown(bare, toCity, inward, anchor, coast, lo);
        land = LandOf(most, null);
        if (land <= LandWanted) return most;
        float small = LeastGrown, big = lo;
        IslandRecipe chosen = most;
        for (int k = 0; k < Halvings; k++)
        {
            float mid = 0.5f * (small + big);
            var g = Grown(bare, toCity, inward, anchor, coast, mid);
            float l = LandOf(g, null);
            if (l >= LandWanted)
            {
                big = mid;
                chosen = g;
                land = l;
            }
            else small = mid;
        }
        return chosen;
    }

    public static float FullRadius(IslandRecipe bare) => Mathf.Sqrt(LandWanted / (Mathf.PI * GrownStretch(bare) * 0.8f));

    static float GrownStretch(IslandRecipe bare) => IsGiant(bare) ? bare.stretch : Mathf.Min(bare.stretch, MostStretch);

    public static bool IsGiant(IslandRecipe r) => r.biome != null && r.biome.id == WorldSites.GiantBiome;

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    public static (Vector2 shore, Vector2 seaward) Harbour(IslandShape shape, Vector2 site)
    {
        Landing best = null;
        foreach (var l in IslandCheck.Landings(shape))
            if (best == null || (l.shore - site).sqrMagnitude < (best.shore - site).sqrMagnitude) best = l;
        if (best != null) return (best.shore, IslandShape.Compass(best.bearing));
        var out_ = site.sqrMagnitude > 1f ? site.normalized : Vector2.right;
        float t = Mathf.Max(0f, Vector2.Dot(site, out_));
        while (t < shape.recipe.LandReach && shape.Natural(out_ * t) > 0f) t += LookStep;
        return (out_ * t, out_);
    }

    static IslandRecipe Grown(IslandRecipe bare, Vector2 toCity, Vector2 inward, Vector2 anchor, float coast, float r)
    {
        var grown = bare.Bare();
        bool giant = IsGiant(bare);
        grown.grownRadius = r;
        grown.grownSeed = (int)(float)(Seeded.Plan(bare.seed, 950) * 1e9f);
        grown.grownTurn = giant ? bare.turn : Mathf.Atan2(inward.y, inward.x) + Mathf.PI * 0.5f;
        grown.grownStretch = GrownStretch(bare);
        grown.grownRough = giant ? bare.rough : Mathf.Min(bare.rough, MostRough);
        grown.grownPeak = bare.form == Landform.Shelf ? bare.peak : Mathf.Min(bare.peak, bare.peak * IslandRecipe.PeakForRadius(r) / IslandRecipe.PeakForRadius(bare.radius));
        var at = anchor + inward * Rim(grown, inward);
        grown.grownX = at.x;
        grown.grownY = at.y;
        grown.awayX = -toCity.x;
        grown.awayY = -toCity.y;
        grown.keepFrom = -coast - CutPast;
        return grown;
    }

    static float Rim(IslandRecipe grown, Vector2 inward)
    {
        float c = Mathf.Cos(-grown.grownTurn), s = Mathf.Sin(-grown.grownTurn);
        var q = new Vector2(inward.x * c - inward.y * s, inward.x * s + inward.y * c);
        return grown.grownRadius / new Vector2(q.x / grown.grownStretch, q.y).magnitude;
    }

    static bool Fits(IslandRecipe bare, Vector2 toCity, Vector2 inward, Vector2 anchor, float coast, Vector2 centre, Vector2Int square, List<Vector3> room, float r)
    {
        var g = Grown(bare, toCity, inward, anchor, coast, r);
        float reach = g.GrownLandReach;
        var at = g.GrownAt;
        foreach (var o in room)
            if ((new Vector2(o.x, o.y) - at).magnitude - o.z < reach) return false;
        var off = centre + at - WorldSites.Middle(square);
        if (centre.y + at.y + reach > World.North || centre.y + at.y - reach < World.South) return false;
        return Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y)) + reach <= IslandRecipe.Square * 0.5f + PastSquare;
    }

    public static float LandOf(IslandRecipe r, IslandShape made)
    {
        var shape = made ?? new IslandShape(r);
        float half = r.LandReach + LandStep;
        int n = Mathf.CeilToInt(2f * half / LandStep), land = 0;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                if (shape.IsLand(new Vector2(-half + (i + 0.5f) * LandStep, -half + (j + 0.5f) * LandStep))) land++;
        return land * LandStep * LandStep;
    }
}
