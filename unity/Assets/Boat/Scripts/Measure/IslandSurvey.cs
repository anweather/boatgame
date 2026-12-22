using System.Collections.Generic;
using UnityEngine;

// The islands a survey films from above (T130, tools/measure/land/survey.mjs): the home island, the forest island, the city nearest home, then the islands the seed's first crossings reach (from home, each crossing to the nearest island not yet reached), and for each the eye of a slow drift at 45 degrees down: across the island and in toward it, framed to its usual radius along its length, a made island to the farthest land of its drawn shape (T131); and before the drift, the arrival: the eye coming in along the same line from ArriveFrom out to where the drift begins (T131).
public sealed class SurveyStop
{
    public string name;
    public Vector2 centre, from;
    public float reach;
    public int key = -1;
    public IslandRecipe recipe;
}

public static class IslandSurvey
{
    public const int Crossings = 10;
    public const float LookOut = 1.5f, Down = 45f, Across = 0.3f, InFrom = 1.3f, InTo = 0.9f, LeastReach = 80f, Fov = 60f, ArriveFrom = 3000f;
    public const int DraftCells = 97;

    public static int Count => 3 + Crossings;

    public static List<SurveyStop> Stops(int worldSeed, int crossings = Crossings)
    {
        var home = IslandPlan.Home(worldSeed);
        var forest = IslandPlan.Forest(worldSeed);
        var wreck = IslandPlan.Wreck(worldSeed);
        var avoid = new List<Vector3>();
        foreach (var p in new[] { home, wreck, forest }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        var placed = IslandLayout.All(worldSeed, avoid);
        var sites = WorldSites.Make(worldSeed, placed);
        var all = new List<SurveyStop>
        {
            new SurveyStop { name = "wreck", centre = wreck.centre, reach = DrawnReach(wreck) },
        };
        foreach (var p in placed) all.Add(new SurveyStop { name = Named(sites, p.key), centre = p.centre, reach = ReachOf(p.recipe), key = p.key, recipe = p.recipe });
        var stops = new List<SurveyStop>
        {
            new SurveyStop { name = "home", centre = home.centre, from = home.centre + home.villageWay.normalized * 1000f, reach = DrawnReach(home) },
            new SurveyStop { name = "forest", centre = forest.centre, from = World.HomeCentre, reach = DrawnReach(forest) },
        };
        SurveyStop city = null;
        foreach (var s in all)
            if (sites.cityKeys.Contains(s.key) && (city == null || World.Distance(s.centre, World.HomeCentre) < World.Distance(city.centre, World.HomeCentre))) city = s;
        if (city != null) stops.Add(new SurveyStop { name = "city-" + city.name, centre = city.centre, from = World.HomeCentre, reach = city.reach, key = city.key, recipe = city.recipe });
        var reached = new HashSet<SurveyStop>();
        if (city != null) reached.Add(city);
        var at = World.HomeCentre;
        for (int n = 0; n < crossings; n++)
        {
            SurveyStop next = null;
            float best = float.MaxValue;
            foreach (var s in all)
            {
                if (reached.Contains(s)) continue;
                float d = World.Distance(at, s.centre);
                if (d < best) { best = d; next = s; }
            }
            if (next == null) break;
            reached.Add(next);
            stops.Add(new SurveyStop { name = $"crossing{n + 1}-{next.name}", centre = next.centre, from = at, reach = next.reach, key = next.key, recipe = next.recipe });
            at = next.centre;
        }
        foreach (var s in stops)
            if (s.recipe != null) s.reach = DrawnReach(IslandMaker.Fitted(s.recipe, out _));
        return stops;
    }

    static string Named(WorldSites sites, int key) => sites.names.TryGetValue(key, out var n) ? n : "island" + key;

    public static float ReachOf(IslandPlan p) => p.radius * Mathf.Max(1f, p.stretch);

    public static float ReachOf(IslandRecipe r) => r.radius * Mathf.Max(1f, r.form == Landform.Twins ? 1.4f : r.stretch);

    public static float DrawnReach(IslandPlan p)
    {
        float side = p.half * LookOut, step = 2f * side / (DraftCells - 1), most = 0f;
        for (int j = 0; j < DraftCells; j++)
            for (int i = 0; i < DraftCells; i++)
            {
                var at = p.centre + new Vector2(-side + i * step, -side + j * step);
                if (p.Height(at) > 0f) most = Mathf.Max(most, (at - p.centre).magnitude + step);
            }
        if (p.villageRound > 0f) most = Mathf.Max(most, (p.village - p.centre).magnitude + p.VillageReach);
        return most;
    }

    public static float DrawnReach(IslandShape shape)
    {
        var draft = new IslandDraft(shape, DraftCells);
        float most = 0f;
        for (int j = 0; j < draft.cells; j++)
            for (int i = 0; i < draft.cells; i++)
                if (draft.heights[j * draft.cells + i] > 0f) most = Mathf.Max(most, draft.At(i, j).magnitude + draft.step);
        return most;
    }

    public static float Distance(SurveyStop s, float fovDegrees = Fov) => Mathf.Max(s.reach, LeastReach) / Mathf.Tan(fovDegrees * 0.5f * Mathf.Deg2Rad);

    public static Vector3 Eye(SurveyStop s, float t, float seaLevel, float fovDegrees = Fov) =>
        Along(s, Distance(s, fovDegrees) * Mathf.Lerp(InFrom, InTo, t), Distance(s, fovDegrees) * Across * (t - 0.5f), seaLevel);

    public static Vector3 Arriving(SurveyStop s, float t, float seaLevel, float fovDegrees = Fov)
    {
        float begins = Distance(s, fovDegrees) * InFrom;
        float from = Mathf.Max(ArriveFrom / Mathf.Cos(Down * Mathf.Deg2Rad), begins);
        return Along(s, Mathf.Lerp(from, begins, t), -Distance(s, fovDegrees) * Across * 0.5f, seaLevel);
    }

    static Vector3 Along(SurveyStop s, float d, float aside, float seaLevel)
    {
        var toward = Toward(s);
        var side = new Vector2(toward.y, -toward.x);
        float down = Down * Mathf.Deg2Rad;
        var flat = s.centre - toward * (d * Mathf.Cos(down)) + side * aside;
        return new Vector3(flat.x, seaLevel + d * Mathf.Sin(down), flat.y);
    }

    static Vector2 Toward(SurveyStop s)
    {
        var toward = World.Offset(s.from, s.centre);
        if (toward.sqrMagnitude < 1f) toward = Vector2.up;
        return toward.normalized;
    }

    public static float Yaw(SurveyStop s)
    {
        var toward = Toward(s);
        return Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg;
    }
}
