using System.Collections.Generic;
using UnityEngine;

// The island maker's way in (D26): the island of a square from the world's seed, its recipe rolled and shaped, then checked; one that fails is shaped again from the next seed of the same recipe, and at the last its cliffs and reef are taken away, so every island has a beach to land on. The same square always makes the same island (D2).
public static class IslandMaker
{
    public const int Tries = 6, MostPatches = 7, LandingsOnBig = 2;
    public const float FarmedLandPerPatch = 120000f, HarbourDepth = 5.5f, RiverWetness = 0.7f, RiverPeak = 45f, BridgeSag = 0.6f, OffALake = 1f, FarthestAshore = 200f;
    public const string NoGorge = "ruins";
    public const float LevelShare = 0.85f, RimShare = 0.45f, CityShore = 1f;

    public static IslandShape For(int worldSeed, int i, int j) => Fitted(IslandRecipe.Roll(worldSeed, i, j), out _);

    public static IslandShape Fitted(IslandRecipe recipe, out int tries)
    {
        if (recipe.Grown)
        {
            tries = 1;
            return new IslandShape(recipe);
        }
        int first = recipe.seed;
        for (tries = 1; tries <= Tries; tries++)
        {
            YoungLand.Know(recipe);
            var shape = new IslandShape(recipe);
            if (IslandCheck.Fit(shape) && (!IslandRecipe.Big(recipe.scale) || IslandCheck.Landings(shape).Count >= LandingsOnBig)) return shape;
            var next = IslandRecipe.Of(recipe.biome, first + tries * 7919, recipe.scale);
            next.warmth = recipe.warmth;
            next.wetness = recipe.wetness;
            next.strangeness = recipe.strangeness;
            next.beachesInBays = recipe.beachesInBays;
            (next.face, next.brow, next.foot, next.body) = (recipe.face, recipe.brow, recipe.foot, recipe.body);
            if (recipe.Years > 0)
            {
                next.Granted = recipe.Granted;
                next.Aged();
            }
            recipe = next;
        }
        recipe.cliffs = 0f;
        recipe.reef = ReefKind.None;
        recipe.beaches = (int)IslandRecipe.MostBeaches;
        recipe.NeverAged();
        return new IslandShape(recipe);
    }

    public static IslandSites Settle(IslandShape shape, SiteGrant grant, CityOrder order = null)
    {
        var sites = Settled(shape, grant, order);
        if (sites.city != null) Hinterland.Lay(shape, sites);
        return sites;
    }

    static IslandSites Settled(IslandShape shape, SiteGrant grant, CityOrder order)
    {
        if (shape.recipe.Grown)
        {
            var bare = new IslandShape(shape.recipe.Bare());
            var settled = Settled(bare, grant, order);
            shape.TakeWorks(bare);
            if (settled.city != null) shape.keep = CityKeep.Of(bare, settled.city);
            Streams(shape, shape.GrownShape.Valleys, shape.GrownAt, shape.GrownWins);
            if (settled.city != null) CityWalls.OnTheGroundAsLaid(shape, settled.city.wall);
            return settled;
        }
        if (grant == SiteGrant.City && order != null && LandFirst.Takes(order.theme) && RoundTheCity.Settled(shape, order) is { } round) return round;
        var plan = SitePlanner.Plan(shape, grant);
        if (grant == SiteGrant.City) plan.order = order ?? new CityOrder { theme = CityThemes.Best(shape.recipe.biome, shape.recipe.form), name = CityNames.For(shape.recipe.seed), key = shape.recipe.seed };
        Shape(shape, plan);
        return plan;
    }

    static CityTheme ThemeOf(IslandShape shape, IslandSites plan) => plan.order?.theme ?? CityThemes.Best(shape.recipe.biome, shape.recipe.form);

    public static void Shape(IslandShape shape, IslandSites plan)
    {
        Work(shape, plan);
        Tread(shape, plan);
    }

    public static void Work(IslandShape shape, IslandSites plan)
    {
        shape.works.Clear();
        shape.ways.Clear();
        shape.fields.Clear();
        shape.rivers.Clear();
        shape.floats.Clear();
        shape.banks.Clear();
        shape.gorge = null;
        plan.city = null;
        int seed = shape.recipe.seed;
        foreach (var site in plan.sites)
        {
            float r = site.type.radius, ground = shape.Natural(site.at);
            int s = seed + (int)(site.at.x * 3f) + (int)(site.at.y * 5f);
            switch (site.type.work)
            {
                case SiteWork.City:
                {
                    if (shape.worn != null) break;
                    var theme = ThemeOf(shape, plan);
                    if (theme.levels) shape.works.Add(new Earthwork { kind = EarthworkKind.Level, at = site.at, radius = r * LevelShare, rim = r * RimShare, level = Mathf.Clamp(ground, 2.5f, 12f), terraces = 1, terrace = theme.Rules.terrace > 0f ? theme.Rules.terrace : Mathf.Clamp(shape.recipe.peak * 0.05f, 2.5f, 4.5f), seed = s, shore = CityShore });
                    if (theme.floats) Pontoon(shape, site.at);
                    else Port(shape, site.at, CityPlans.HarbourRadius);
                    break;
                }
                case SiteWork.Crag:
                    shape.works.Add(new Earthwork { kind = EarthworkKind.Crag, at = site.at, radius = r * 1.1f, level = Mathf.Max(ground + 14f, 22f), seed = s });
                    break;
                case SiteWork.Knoll:
                    shape.works.Add(new Earthwork { kind = EarthworkKind.Crag, at = site.at, radius = r * 1.6f, level = ground + 8f, seed = s });
                    break;
                case SiteWork.Platform:
                    shape.works.Add(new Earthwork { kind = EarthworkKind.Level, at = site.at, radius = r * 0.9f, rim = r * 0.4f, level = Mathf.Max(ground, 1.5f), seed = s });
                    break;
                case SiteWork.MarketTown:
                    shape.works.Add(new Earthwork { kind = EarthworkKind.Level, at = site.at, radius = r * 0.7f, rim = r * 0.5f, level = Mathf.Max(ground, 1.5f), terraces = 1, terrace = 2f, seed = s });
                    shape.fields.Add(new FieldPatch { at = site.at, radius = r * 2.6f, hole = r * 1.05f, turn = Seeded.Plan(seed, 801) * Mathf.PI, seed = s });
                    break;
                case SiteWork.Farm:
                    shape.fields.Add(new FieldPatch { at = site.at, radius = r * Mathf.Lerp(3f, 5f, Seeded.Plan(s, 802)), turn = Seeded.Plan(s, 803) * Mathf.PI, seed = s, plotLong = Mathf.Lerp(34f, 60f, Seeded.Plan(s, 804)), hole = 14f });
                    break;
            }
        }
        if (shape.worn == null)
        {
            Rivers(shape, plan);
            OldStreams.Lay(shape, plan);
            Streams(shape, shape.Valleys, Vector2.zero, _ => true);
        }
        Farmland(shape, plan);
    }

    public static void Tread(IslandShape shape, IslandSites plan)
    {
        Trodden(shape, plan);
        var city = plan.sites.Find(x => x.type.work == SiteWork.City);
        if (city != null) plan.city = CityLayouts.Lay(shape, plan, city, plan.order ?? new CityOrder { theme = ThemeOf(shape, plan), name = CityNames.For(shape.recipe.seed), key = shape.recipe.seed });
    }

    public static void Trodden(IslandShape shape, IslandSites plan)
    {
        Ways(shape, plan);
        if (shape.ways.Count > 0 && !IslandCheck.Fit(shape)) shape.ways.Clear();
        int laid = shape.ways.Count;
        plan.views = Views.Plan(shape, plan, (to, kind) => Keeps(shape, () => Add(shape, Joint(shape, to), to, kind)));
        if (shape.ways.Count > laid && !IslandCheck.Fit(shape))
        {
            shape.ways.RemoveRange(laid, shape.ways.Count - laid);
            plan.views = Views.Plan(shape, plan, (_, _) => false);
        }
        var city = plan.sites.Find(x => x.type.work == SiteWork.City);
        if (city != null && ThemeOf(shape, plan).uncut)
            foreach (var w in shape.ways) w.laid = true;
        foreach (var site in plan.sites) site.height = shape.Height(site.at);
    }

    static void Pontoon(IslandShape shape, Vector2 city)
    {
        var landings = IslandCheck.Landings(shape);
        landings.Sort((a, b) => (a.shore - city).sqrMagnitude.CompareTo((b.shore - city).sqrMagnitude));
        foreach (var l in landings)
        {
            var seaward = IslandShape.Compass(l.bearing);
            for (float t = 0f; t <= CityPlans.PontoonLongest; t += CityPlans.PontoonStep)
            {
                if (shape.Height(l.shore + seaward * t) > -ShipAccess.Deep) continue;
                var quay = new FloatingQuay { at = l.shore, to = l.shore + seaward * (t + CityPlans.PontoonStep) };
                shape.floats.Add(quay);
                var best = ShipAccess.Best(shape);
                if (best != null && best.quay) return;
                shape.floats.Remove(quay);
                break;
            }
        }
    }

    static void Rivers(IslandShape shape, IslandSites plan)
    {
        var site = plan.sites.Find(x => x.type.work == SiteWork.Gorge);
        bool wants = site != null || (shape.recipe.wetness >= RiverWetness && shape.recipe.peak >= RiverPeak);
        bool lakes = OldLand.Holds(shape.recipe) && shape.Water is { lakes: { Count: > 0 } };
        if (!wants && !lakes) return;
        bool led = site != null && shape.Old?.gorge != null && shape.Water is not { lakes: { Count: > 0 } };
        var flood = led ? null : HillWater.Of(shape, p => shape.Height(p));
        var emptied = new HashSet<HillLake>();
        if (wants) River(shape, site, flood, emptied);
        if (shape.gorge != null) SitePlanner.ClearTheGorge(shape, plan, site);
        if (shape.Water == null || shape.Old != null && !shape.recipe.brooks) return;
        foreach (var lake in shape.Water.lakes)
        {
            if (emptied.Contains(lake)) continue;
            var spill = Gorge.Stream(shape, lake, flood, emptied);
            foreach (var part in shape.Old != null ? OldStreams.Parted(spill, OldStreams.FewestIn) : new List<GorgePlan> { spill })
            {
                var stream = new RiverWork(part);
                shape.rivers.Add(stream);
                if (!IslandCheck.Fit(shape)) shape.rivers.Remove(stream);
            }
        }
    }

    static void River(IslandShape shape, IslandSite site, Flood flood, HashSet<HillLake> emptied)
    {
        var g = site != null && OldStreams.Kept(shape) is { } kept ? kept : Gorge.River(shape, site != null, flood, emptied);
        if (site != null && !g.HasGorge) site.type = SiteTypes.Find(NoGorge);
        if (g.river.Count == 0) return;
        var work = new RiverWork(g);
        shape.rivers.Add(work);
        if (!IslandCheck.Fit(shape))
        {
            shape.rivers.Remove(work);
            emptied.Clear();
            if (site != null) site.type = SiteTypes.Find(NoGorge);
            return;
        }
        if (!g.HasGorge) return;
        shape.gorge = g;
        site.at = (g.bridgeA + g.bridgeB) * 0.5f;
    }

    static void Streams(IslandShape shape, IslandValleys valleys, Vector2 origin, System.Func<Vector2, bool> open)
    {
        if (valleys == null) return;
        int before = shape.rivers.Count;
        shape.rivers.AddRange(IslandValleys.Works(valleys, origin, shape.Natural, open));
        if (!IslandCheck.Fit(shape) || (IslandRecipe.Big(shape.recipe.scale) && IslandCheck.Landings(shape).Count < LandingsOnBig)) shape.rivers.RemoveRange(before, shape.rivers.Count - before);
    }

    static void Farmland(IslandShape shape, IslandSites plan)
    {
        var recipe = shape.recipe;
        if (recipe.biome.fields.Length == 0) return;
        int want = Mathf.Clamp(Mathf.RoundToInt(recipe.EstimatedLand / FarmedLandPerPatch), 1, MostPatches);
        for (int k = 0, tries = 0; k < want && tries < 60; tries++)
        {
            float a = Seeded.Plan(recipe.seed, 830 + tries) * Mathf.PI * 2f, d = Mathf.Sqrt(Seeded.Plan(recipe.seed, 890 + tries)) * recipe.radius * 0.75f;
            var local = new Vector2(Mathf.Cos(a) * d * recipe.stretch, Mathf.Sin(a) * d);
            float c = Mathf.Cos(recipe.turn), s = Mathf.Sin(recipe.turn);
            var p = new Vector2(local.x * c - local.y * s, local.x * s + local.y * c);
            float h = shape.Natural(p);
            float steep = Mathf.Abs(shape.Natural(p + new Vector2(10f, 0f)) - h) / 10f + Mathf.Abs(shape.Natural(p + new Vector2(0f, 10f)) - h) / 10f;
            if (shape.LakeOn(p) != null) continue;
            if (h < 2f || steep > FieldPatch.SteepestField) continue;
            bool clear = true;
            foreach (var site in plan.sites)
                if (site.type.tier > SiteTier.Minor && site.type.work != SiteWork.Farm && (site.at - p).magnitude < site.type.radius * 1.3f) clear = false;
            if (!clear) continue;
            shape.fields.Add(new FieldPatch { at = p, radius = Mathf.Lerp(70f, 150f, Seeded.Plan(recipe.seed, 950 + k)), turn = Seeded.Plan(recipe.seed, 960 + k) * Mathf.PI, seed = recipe.seed + k * 7919, plotLong = Mathf.Lerp(34f, 64f, Seeded.Plan(recipe.seed, 970 + k)) });
            k++;
        }
    }

    static void Port(IslandShape shape, Vector2 city, float r)
    {
        var landings = IslandCheck.Landings(shape);
        landings.Sort((a, b) => (a.shore - city).sqrMagnitude.CompareTo((b.shore - city).sqrMagnitude));
        foreach (float reach in new[] { 0.7f, 1f })
            foreach (var l in landings)
            {
                var seaward = IslandShape.Compass(l.bearing);
                var harbour = new Earthwork { kind = EarthworkKind.Harbour, at = l.shore + seaward * 45f, radius = Mathf.Max(r * reach, 90f), depth = HarbourDepth };
                var channel = new Earthwork { kind = EarthworkKind.Channel, at = l.shore, to = l.shore + seaward * (shape.recipe.Reach + ShipAccess.Swing), radius = ShipAccess.Swing, depth = HarbourDepth };
                shape.works.Add(harbour);
                shape.works.Add(channel);
                var best = ShipAccess.Best(shape);
                if (best != null && best.quay && IslandCheck.Fit(shape)) return;
                shape.works.Remove(harbour);
                shape.works.Remove(channel);
            }
    }

    static Vector2? NearestLanding(IslandShape shape, Vector2 to)
    {
        Vector2? best = null;
        foreach (var l in IslandCheck.Landings(shape))
            if (!best.HasValue || (l.shore - to).sqrMagnitude < (best.Value - to).sqrMagnitude) best = l.shore;
        return best;
    }

    static bool Add(IslandShape shape, Vector2 from, Vector2 to, WayKind kind)
    {
        float off = Way.HalfWidthOf(kind) + OffALake;
        from = Ashore(shape, from, to, off);
        to = Ashore(shape, to, from, off);
        if ((to - from).magnitude < 8f) return true;
        var way = WayFinder.Find(shape.Height, from, to, kind, 4f, shape.Water, IslandRecipe.Big(shape.recipe.scale) ? WayFinder.MostCellsOnBig : WayFinder.MostCells);
        if (way == null || InALake(shape, way)) return false;
        shape.ways.Add(way);
        return true;
    }

    static bool InALake(IslandShape shape, Way way) => shape.Water != null && shape.Water.lakes.Count > 0 && way.points.Exists(q => shape.Water.Within(new Vector2(q.x, q.z), way.halfWidth));

    static Vector2 Ashore(IslandShape shape, Vector2 at, Vector2 toward, float off)
    {
        if (shape.Water == null || !shape.Water.Within(at, off)) return at;
        float bearing = IslandShape.Bearing(toward - at);
        for (float r = HillLake.Fine; r < FarthestAshore; r += HillLake.Fine)
            for (int k = 0; k < 24; k++)
            {
                var p = at + IslandShape.Compass(bearing + (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 15f) * r;
                if (!shape.Water.Within(p, off) && shape.Height(p) > 1f) return p;
            }
        return at;
    }

    static bool Trailhead(IslandShape shape, Vector2 to)
    {
        var landings = IslandCheck.Landings(shape);
        landings.Sort((a, b) => (a.shore - to).sqrMagnitude.CompareTo((b.shore - to).sqrMagnitude));
        foreach (var l in landings)
            if (Add(shape, Inland(shape, l.shore, to), to, WayKind.Path)) return true;
        return Add(shape, Joint(shape, to), to, WayKind.Path);
    }

    static bool Keeps(IslandShape shape, System.Func<bool> lay)
    {
        int before = shape.ways.Count;
        if (!lay()) return false;
        if (shape.ways.Count == before || IslandCheck.Landings(shape).Count > 0) return true;
        shape.ways.RemoveRange(before, shape.ways.Count - before);
        return false;
    }

    static Vector2 OnLand(IslandShape shape, Vector2 from, Vector2 to)
    {
        for (float t = 1f; t > 0.05f; t -= 0.05f)
        {
            var p = Vector2.Lerp(from, to, t);
            if (shape.Height(p) > 1f) return p;
        }
        return from;
    }

    static Vector2 Inland(IslandShape shape, Vector2 shore, Vector2 toward)
    {
        var way = (toward - shore).sqrMagnitude > 1f ? (toward - shore).normalized : -shore.normalized;
        for (float t = 4f; t < 60f; t += 2f)
            if (shape.Height(shore + way * t) > 1.2f) return shore + way * t;
        return shore + way * 12f;
    }

    static Vector2 Joint(IslandShape shape, Vector2 to)
    {
        Vector2 best = to;
        float bestD = float.MaxValue;
        foreach (var w in shape.ways)
            foreach (var p in w.points)
            {
                var q = new Vector2(p.x, p.z);
                float d = (q - to).sqrMagnitude;
                if (d < bestD)
                {
                    bestD = d;
                    best = q;
                }
            }
        var landing = NearestLanding(shape, to);
        if (landing.HasValue)
        {
            var inland = Inland(shape, landing.Value, to);
            if ((inland - to).sqrMagnitude < bestD) best = inland;
        }
        return best;
    }

    static void Ways(IslandShape shape, IslandSites plan)
    {
        int seed = shape.recipe.seed;
        var order = new List<IslandSite>(plan.sites);
        order.Sort((a, b) => b.type.tier.CompareTo(a.type.tier));
        foreach (var site in order)
        {
            if (shape.Natural(site.at) <= 0f) continue;
            float r = site.type.radius;
            switch (site.type.work)
            {
                case SiteWork.City when shape.worn != null:
                    break;
                case SiteWork.City:
                case SiteWork.MarketTown:
                {
                    var landing = NearestLanding(shape, site.at);
                    if (landing.HasValue) Add(shape, Inland(shape, landing.Value, site.at), site.at, WayKind.MainStreet);
                    if (site.type.work == SiteWork.City) break;
                    int radials = Mathf.Clamp(site.rooms / 2, 3, 7);
                    float first = Seeded.Plan(seed, 810) * 360f;
                    var ring = new List<Vector2>();
                    for (int k = 0; k < radials; k++)
                    {
                        float bearing = first + k * 360f / radials + (Seeded.Plan(seed, 811 + k) - 0.5f) * 30f;
                        var end = OnLand(shape, site.at, site.at + IslandShape.Compass(bearing) * r * Mathf.Lerp(0.7f, 0.95f, Seeded.Plan(seed, 820 + k)));
                        Add(shape, site.at, end, WayKind.Street);
                        var mid = OnLand(shape, site.at, site.at + IslandShape.Compass(bearing + 180f / radials) * r * 0.5f);
                        if ((mid - site.at).magnitude > r * 0.25f) ring.Add(mid);
                    }
                    for (int k = 0; k < ring.Count; k++) Add(shape, ring[k], ring[(k + 1) % ring.Count], WayKind.Street);
                    break;
                }
                case SiteWork.Gorge:
                {
                    var g = shape.gorge;
                    if (g == null) break;
                    float side = Trailhead(shape, Gorge.RimStart(g, 1f)) ? 1f : Trailhead(shape, Gorge.RimStart(g, -1f)) ? -1f : 1f;
                    g.rimWalkFrom = Gorge.RimStart(g, side);
                    g.lookout = Gorge.Lookout(g, side);
                    var rim = Gorge.RimWalk(g, side);
                    if (rim.Count > 1) shape.ways.Add(WayFinder.Along(shape.Height, rim, WayKind.Path));
                    shape.ways.Add(WayFinder.Span(g.bridgeA, shape.Height(g.bridgeA), g.bridgeB, shape.Height(g.bridgeB), BridgeSag));
                    Add(shape, Gorge.BridgeEnd(g, -side), g.lookout, WayKind.Path);
                    break;
                }
                case SiteWork.Crag:
                {
                    var foot = Joint(shape, site.at);
                    var landing = NearestLanding(shape, site.at);
                    var toward = landing.HasValue ? (landing.Value - site.at).normalized : Vector2.up;
                    var base_ = site.at + toward * r * 1.25f;
                    if (shape.Height(base_) > 1f)
                    {
                        Add(shape, foot, base_, WayKind.Path);
                        Add(shape, base_, site.at, WayKind.Ramp);
                    }
                    else Add(shape, foot, site.at, WayKind.Ramp);
                    break;
                }
                default:
                    if (site.type.tier == SiteTier.Minor && !site.type.lure) break;
                    Add(shape, Joint(shape, site.at), site.at, site.type.tier == SiteTier.Great ? WayKind.Street : WayKind.Path);
                    break;
            }
        }
    }

    public static List<IslandShape> Sheet(int worldSeed, int count)
    {
        var all = new List<IslandShape>();
        for (int k = 0; k < count; k++)
        {
            var b = Biomes.All[k % Biomes.All.Length];
            all.Add(Fitted(IslandRecipe.Of(b, worldSeed * 131 + k * 977), out _));
        }
        return all;
    }
}
