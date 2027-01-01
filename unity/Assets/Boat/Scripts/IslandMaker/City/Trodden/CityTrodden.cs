using System.Collections.Generic;
using UnityEngine;

// A great city's ground as its people have worn it (#1790, brief 503), for every street and place CityFloors gives no paving: the villages' own small map (TroddenSite, TroddenMap) laid over the whole city: each street bare in its middle with wheel ruts down it and its edges given over to grass, the more so the less it is kept; the market, the squares and the crossings trodden all over; a path from each door to its street and the wet ground at the step; earth worn a little past boards and laid stones too. Grass is what its blades keep off (KeptGround), ragged at the same edge. In the plan's own frame; nothing is rolled.
public static class CityTrodden
{
    public const float LitterMost = 0.42f;
    public const int Finest = 2048, Salt = 5030;
    public const float DoorHalf = 0.5f, DoorLongest = 14f, DoorWear = 0.85f, RutsFrom = 1.9f, RutsApart = 0.72f, RutWanders = 0.35f, RutEvery = 5f, PlaceShare = 0.86f, Beside = 0.7f, GrassTo = 0.98f, GrassFrom = 1.22f, WalkedHalf = 1.1f;

    public const float GrownInMost = 0.4f, GrownInLeast = 0.7f, MainLeast = 0.75f, PuddleEvery = 17f, PuddleChance = 0.5f, PuddleFlat = 0.05f;
    public const int BitsMost = 30000;

    public static float Least(CityStreet s, float upkeep) => Mathf.Max(s.main ? MainLeast : 0f, Mathf.Lerp(GrownInMost, GrownInLeast, upkeep * upkeep));

    public static float Bare(StreetUpkeep upkeep, CityStreet s, Vector2 at) => Mathf.Max(0.6f, s.way.halfWidth) * TroddenMap.Grown(at, Least(s, upkeep.At(s, at).upkeep));

    static void Puddles(TroddenSite site, CityStreet s, Vector2[] line, float half, System.Func<Vector2, float> ground)
    {
        float gone = PuddleEvery * Seeded.Unit(site.seed, Mathf.RoundToInt(line[0].x), Mathf.RoundToInt(line[0].y));
        for (int k = 1; k < line.Length; k++)
        {
            Vector2 a = line[k - 1], way = line[k] - a;
            float run = way.magnitude;
            if (run < 1e-3f) continue;
            way /= run;
            Vector2 side = new(way.y, -way.x);
            for (; gone < run; gone += PuddleEvery)
            {
                var at = a + way * gone;
                int x = Mathf.RoundToInt(at.x * 4f), z = Mathf.RoundToInt(at.y * 4f);
                if (Seeded.Unit(site.seed, x, z, 1) > PuddleChance) continue;
                at += side * (half * 0.5f * (Seeded.Unit(site.seed, x, z, 2) * 2f - 1f));
                if (Mathf.Abs(ground(at + way) - ground(at - way)) > PuddleFlat * 2f) continue;
                site.Mark(TroddenWork.Puddle, at, way, 0.12f + 0.3f * Seeded.Unit(site.seed, x, z, 3), 0.2f + 0.6f * Seeded.Unit(site.seed, x, z, 4));
            }
            gone -= run;
        }
    }

    public static TroddenSite Of(CityPlan plan, System.Func<Vector2, float> ground)
    {
        var site = new TroddenSite { seed = Salt + Mathf.RoundToInt(plan.market.x * 7f + plan.market.y * 13f), windFrom = plan.wind, most = Finest, bitsMost = BitsMost, litterMost = LitterMost };
        var upkeep = new StreetUpkeep(plan);
        foreach (var s in plan.streets)
        {
            if (s.way.points.Count < 2 || s.kind == CityStreetKind.Bridge) continue;
            float half = Mathf.Max(0.6f, s.way.halfWidth);
            foreach (var run in CityFloors.Runs(plan, s, ground))
            {
                if (run.floor == CityFloor.Decks) continue;
                var line = Flat(run.line);
                var middle = line[line.Length / 2];
                float kept = upkeep.At(s, middle).upkeep, wear = CityFloors.Wear(kept);
                if (run.floor != CityFloor.Worn)
                {
                    site.ways.Add(new TroddenWay(line, half + Beside, 0.8f));
                    continue;
                }
                site.ways.Add(new TroddenWay(line, half, wear, false, true, Least(s, kept)));
                Puddles(site, s, line, half, ground);
                site.ways.Add(new TroddenWay(Wandered(line, 0f, Mathf.Min(0.5f, half * 0.3f), site.seed), Mathf.Min(WalkedHalf, half * 0.55f), wear, false, true));
                if (half < RutsFrom) continue;
                foreach (float side in new[] { -RutsApart, RutsApart }) site.ways.Add(new TroddenWay(Wandered(line, side, RutWanders, site.seed + 3), 0.3f, wear, true, true));
            }
        }
        foreach (var a in plan.areas)
            if (a.radius > 0f && (a.kind == CityYard.Square || CityJoins.IsJoint(a)) && ground(a.at) > 0f && CityFloors.Of(plan, a) == CityFloor.Worn && !Formed(site, a, CityFloors.Wear(upkeep.Square(a, a.at).upkeep))) Place(site, a.at, a.radius * PlaceShare, CityFloors.Wear(upkeep.Square(a, a.at).upkeep));
        if (plan.marketRadius > 0f && ground(plan.market) > 0f && !plan.areas.Exists(a => a.kind == CityYard.Square && a.at == plan.market && CityFloors.Of(plan, a) == CityFloor.Flags)) Market(site, plan, ground);
        foreach (var p in plan.plots)
        {
            if (!CityClear.Drawn(p) || p.street == null) continue;
            var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
            var door = p.Building + front * (p.BuildingDepth * 0.5f);
            if (ground(door) < 0.2f) continue;
            float off = p.street.way.Nearest(door, out _) - p.street.way.halfWidth * 0.5f;
            site.Mark(TroddenWork.Door, door, front, 0.6f, 0.2f);
            if (off > 0.5f && off < DoorLongest) site.ways.Add(new TroddenWay(new[] { door, door + front * off }, DoorHalf, DoorWear, false, true));
        }
        foreach (var (line, half, wear) in QuayTrodden.Ways(plan)) site.ways.Add(new TroddenWay(line, half, wear, false, true));
        return site;
    }

    public const float MarketWear = 0.72f, LaneHalf = 1.7f, MouthWithin = 12f, WorkEvery = 95f, HeapEvery = 5.2f;
    static readonly TroddenWork[] Works = { TroddenWork.Straw, TroddenWork.Shells, TroddenWork.Fish, TroddenWork.Straw, TroddenWork.Strewn, TroddenWork.Wash };

    static void Market(TroddenSite site, CityPlan plan, System.Func<Vector2, float> ground)
    {
        float round = plan.marketRadius;
        if (plan.marketForm == null) Place(site, plan.market, round, MarketWear);
        var mouths = new List<Vector2>();
        foreach (var s in plan.streets)
            foreach (var end in new[] { s.way.points[0], s.way.points[^1] })
            {
                var p = new Vector2(end.x, end.z);
                if (Mathf.Abs((p - plan.market).magnitude - round) < MouthWithin && !mouths.Exists(m => (m - p).magnitude < 5f)) mouths.Add(p);
            }
        for (int k = 0; k < mouths.Count; k++)
        {
            var across = plan.market + (plan.market - mouths[k]).normalized * (round * 0.55f);
            Vector2 bend = plan.market + new Vector2(mouths[k].y - plan.market.y, plan.market.x - mouths[k].x).normalized * (round * 0.22f * (k % 2 == 0 ? 1f : -1f));
            site.ways.Add(new TroddenWay(Wandered(new[] { mouths[k], bend, across }, 0f, 0.6f, site.seed + k), LaneHalf, 1f, false, true));
        }
        int works = Mathf.RoundToInt(Mathf.PI * round * round / WorkEvery);
        for (int k = 0; k < works; k++)
        {
            float a = k * 2.39996f + Seeded.Unit(site.seed, k, 1), off = round * 0.92f * Mathf.Sqrt((k + 0.5f) / works);
            var at = plan.market + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * off;
            if (ground(at) > 0.2f) site.Mark(Works[k % Works.Length], at, new Vector2(Mathf.Cos(a * 1.7f), Mathf.Sin(a * 1.7f)), 0.5f + 0.9f * Seeded.Unit(site.seed, k, 2), 0.4f + HeapEvery * 0.25f * Seeded.Unit(site.seed, k, 3));
        }
    }

    static bool Formed(TroddenSite site, CityArea a, float wear)
    {
        if (a.form == null) return false;
        float half = a.form.Within, to = Mathf.Max(0.05f, Mathf.Min(a.form.Reach(a.form.axis), a.form.Reach(-a.form.axis)) - half), across = Mathf.Max(0.05f, a.form.Reach(a.form.Across) - half);
        if (across > to) site.ways.Add(new TroddenWay(new[] { a.at - a.form.Across * across, a.at + a.form.Across * across }, half, wear, false, true));
        else site.ways.Add(new TroddenWay(new[] { a.at - a.form.axis * to, a.at + a.form.axis * to }, half, wear, false, true));
        return true;
    }

    static void Place(TroddenSite site, Vector2 at, float radius, float wear) => site.ways.Add(new TroddenWay(new[] { at - new Vector2(0.05f, 0f), at + new Vector2(0.05f, 0f) }, radius, wear, false, true));

    static Vector2[] Flat(List<Vector3> line) => line.ConvertAll(p => new Vector2(p.x, p.z)).ToArray();

    static Vector2[] Wandered(Vector2[] line, float aside, float by, int seed)
    {
        var made = new List<Vector2>();
        float gone = 0f;
        for (int k = 0; k < line.Length; k++)
        {
            Vector2 before = line[Mathf.Max(0, k - 1)], after = line[Mathf.Min(line.Length - 1, k + 1)], way = (after - before).normalized, side = new(way.y, -way.x);
            if (k > 0) gone += (line[k] - line[k - 1]).magnitude;
            made.Add(line[k] + side * (aside + by * Swing(gone, seed)));
            if (k == line.Length - 1) break;
            float run = (line[k + 1] - line[k]).magnitude;
            Vector2 along = (line[k + 1] - line[k]) / Mathf.Max(run, 1e-4f), across = new(along.y, -along.x);
            for (float t = RutEvery; t < run - 1f; t += RutEvery) made.Add(line[k] + along * t + across * (aside + by * Swing(gone + t, seed)));
        }
        return made.ToArray();
    }

    static float Swing(float at, int seed) => Mathf.Sin(at * 0.21f + seed % 17) * 0.6f + Mathf.Sin(at * 0.083f + seed % 11) * 0.4f;

    public static KeptGround Grassless(CityPlan plan, KeptGround buildings, System.Func<Vector2, float> ground)
    {
        Vector2 lo = Vector2.one * float.MaxValue, hi = Vector2.one * float.MinValue;
        void Grow(Vector2 p, float r)
        {
            lo = Vector2.Min(lo, p - Vector2.one * r);
            hi = Vector2.Max(hi, p + Vector2.one * r);
        }
        foreach (var s in plan.streets)
            foreach (var p in s.way.points) Grow(new Vector2(p.x, p.z), s.way.halfWidth * GrassFrom + 1f);
        Grow(plan.market, plan.marketRadius * GrassFrom);
        if (buildings != null)
        {
            Grow(buildings.from, 0f);
            Grow(buildings.from + new Vector2(buildings.wide, buildings.deep) * buildings.cell, 0f);
        }
        var kept = new KeptGround(lo, hi, CityBare.BuiltCell);
        var upkeep = new StreetUpkeep(plan);
        foreach (var s in plan.streets)
        {
            float half = Mathf.Max(0.6f, s.way.halfWidth);
            for (int k = 1; k < s.way.points.Count; k++) Along(kept, new Vector2(s.way.points[k - 1].x, s.way.points[k - 1].z), new Vector2(s.way.points[k].x, s.way.points[k].z), half, Least(s, upkeep.At(s, new Vector2(s.way.points[k].x, s.way.points[k].z)).upkeep));
        }
        foreach (var a in plan.areas)
            if (a.radius > 0f && (a.kind == CityYard.Square || CityJoins.IsJoint(a))) Along(kept, a.at, a.at, a.radius * PlaceShare);
        Along(kept, plan.market, plan.market, plan.marketRadius);
        foreach (var (line, half, _) in QuayTrodden.Ways(plan))
            for (int k = 1; k < line.Length; k++) Along(kept, line[k - 1], line[k], half * QuayTrodden.GrassGone, QuayTrodden.Least);
        foreach (var p in plan.plots)
        {
            if (!CityClear.Drawn(p) || p.street == null) continue;
            var door = p.Building + p.front * (p.BuildingDepth * 0.5f);
            float off = p.street.way.Nearest(door, out _) - p.street.way.halfWidth * 0.5f;
            if (off > 0.5f && off < DoorLongest) Along(kept, door, door + p.front * off, DoorHalf);
        }
        if (buildings == null) return kept;
        for (int j = 0; j < kept.deep; j++)
            for (int i = 0; i < kept.wide; i++)
                if (buildings.Kept(kept.from + new Vector2(i, j) * kept.cell)) kept.cells[j * kept.wide + i] = 255;
        return kept;
    }

    static void Along(KeptGround kept, Vector2 a, Vector2 b, float half, float least = 1f)
    {
        float reach = half * GrassFrom + kept.cell;
        int i0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x) - reach - kept.from.x) / kept.cell)), i1 = Mathf.Min(kept.wide - 1, Mathf.CeilToInt((Mathf.Max(a.x, b.x) + reach - kept.from.x) / kept.cell));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.y, b.y) - reach - kept.from.y) / kept.cell)), j1 = Mathf.Min(kept.deep - 1, Mathf.CeilToInt((Mathf.Max(a.y, b.y) + reach - kept.from.y) / kept.cell));
        var ab = b - a;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var p = kept.from + new Vector2(i, j) * kept.cell;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), off = (a + ab * t - p).magnitude / (half * TroddenMap.Grown(p, least));
                byte to = (byte)Mathf.RoundToInt(255f * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(GrassTo, GrassFrom, off))));
                int k = j * kept.wide + i;
                if (to > kept.cells[k]) kept.cells[k] = to;
            }
    }
}
