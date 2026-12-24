// The great cities of the world's seeds for #1671: the first few of each of the nine kinds, settled as the game settles them, with their skylines, and each kind's landing quarter from the one list of places with the lamps its pieces hold.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Town
{
    public int seed, key;
    public string kind;
    public IslandShape shape;
    public CityPlan plan;
    public System.Func<Vector2, float> height;

    public float Height(Vector2 p) => height != null ? height(p) : shape.Height(p);

    public CityNight Night(bool own) => kind == Towns.Home ? new CityNight(CityNights.Warm, 17.6f, 6.4f, 21f, 23.6f) : CityKinds.NightOf(CityKinds.Find(kind), own ? CityNights.OwnOf(kind) : CityNights.Warm);

    CitySkyline now, own;
    float[] ground;

    public CitySkyline Skyline(bool ownNight)
    {
        lock (this)
        {
            if (kind == Towns.Home) return own ??= Towns.HomeLights(plan);
            if (ownNight) return own ??= CitySkyline.Of(plan, p => shape.Height(p), 0f, true, Night(true));
            return now ??= CitySkyline.Of(plan, p => shape.Height(p), 0f, true, Night(false));
        }
    }

    public (int n, float[] h) Ground()
    {
        const int n = 104;
        lock (this)
        {
            if (ground != null) return (n, ground);
            ground = new float[n * n];
            for (int k = 0; k < ground.Length; k++) ground[k] = Height(plan.centre + new Vector2((k % n - n / 2) * global::Night.Step, (k / n - n / 2) * global::Night.Step));
            return (n, ground);
        }
    }

    public string Name => $"{plan.name} ({kind}, seed {seed})";
}

public static class Towns
{
    public const string Home = "home";
    static readonly List<Vector3> gourds = new();
    static Vector3 homeLight;

    public static Town HomeVillage()
    {
        HomeIslandGround.Fill();
        var place = PlaceList.Find(HomeVillageMade.Key);
        gourds.Clear();
        void Glows(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
        {
            foreach (var g in r.glows)
                if (g.look != CityLooks.SmokeHole) gourds.Add(corner + turn * (mirrored ? new Vector3(r.frontage - g.at.x, g.at.y, g.at.z) : g.at));
        }
        foreach (var b in place.Plan.buildings)
        {
            var (corner, turn) = place.stands(b, 0f);
            Glows(SettlementKinds.Make(b, CottageDress.Below(b, place.Ground.Height)), corner, turn, b.mirrored);
        }
        foreach (var (recipe, corner, turn) in place.Plan.pieces) Glows(recipe, corner, Quaternion.Euler(0f, turn, 0f), false);
        homeLight = gourds.OrderByDescending(g => g.y).First();
        gourds.Remove(homeLight);
        float Height(Vector2 p) => place.Ground.Height(p.x, p.y);
        var centre = new Vector2(homeLight.x, homeLight.z);
        Vector2 best = centre, way = Vector2.up;
        float nearest = float.MaxValue;
        for (int a = 0; a < 360; a += 5)
            for (float d = 5f; d < 500f && d < nearest; d += 3f)
            {
                var to = IslandShape.Compass(a);
                if (Mathf.Max(Height(centre + to * d), Height(centre + to * (d + 60f))) > -0.5f) continue;
                nearest = d;
                best = centre + to * d;
                way = to;
            }
        return new Town { kind = Home, height = Height, plan = new CityPlan { name = "the home village", centre = centre, quay = best, seaward = way } };
    }

    public static CitySkyline HomeLights(CityPlan plan)
    {
        var s = new CitySkyline();
        void One(Vector3 at, Color c, float size, Vector2 hours)
        {
            c.a = size;
            s.lights.Add(at);
            s.lightColours.Add(c);
            s.lightHours.Add(hours);
            s.lightMoves.Add(Vector4.zero);
        }
        One(homeLight, new Color(0.75f, 0.52f, 0.36f), 2.4f, Vector2.zero);
        foreach (var g in gourds) One(g, new Color(0.3f, 0.13f, 0.07f), 0.8f, new Vector2(0f, 5f));
        return s;
    }

    public static List<Town> Of(int seeds, int each)
    {
        var found = new List<(WorldSites ws, PlacedIsland p, int seed, string kind)>();
        foreach (var world in Enumerable.Range(1, seeds).AsParallel().AsOrdered().Select(seed =>
        {
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            return (seed, placed, ws: WorldSites.Make(seed, placed));
        }))
            foreach (int k in world.ws.cityKeys)
            {
                string kind = world.ws.ThemeOf(k).id;
                if (found.Count(f => f.kind == kind) < each) found.Add((world.ws, world.placed.First(p => p.key == k), world.seed, kind));
            }
        var towns = new Town[found.Count];
        Parallel.For(0, found.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            var (ws, p, seed, kind) = found[i];
            var (shape, sites) = IslandsKept.SettledIn(null, "", seed, p.key, p.recipe, ws.GrantOf(p), ws.OrderOf(p), out _);
            towns[i] = sites.city == null ? null : new Town { seed = seed, key = p.key, kind = kind, shape = shape, plan = sites.city };
        });
        return towns.Where(t => t != null).OrderBy(t => Array.FindIndex(CityKinds.All, k => k.id == t.kind)).ThenBy(t => t.seed).ToList();
    }
}
