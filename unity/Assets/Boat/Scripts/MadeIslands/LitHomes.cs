using System.Collections.Generic;
using UnityEngine;

// The lamps of an ordinary island's homes as they are seen from another island (D36): one at the landing each place comes down to, the one light it shows after dark, worked out from the island's plan with no home laid, and whether the island's own ground hides it from an eye far off. Null where nobody lives, or where the people are not in play. Metres round the island's middle, up from the sea.
public sealed class LitHomes
{
    public const float LampUp = 2.6f, StepsFrom = 6f, Step = 4f;

    public readonly IslandShape shape;
    public readonly Vector3[] lamps;

    LitHomes(IslandShape shape, Vector3[] lamps)
    {
        this.shape = shape;
        this.lamps = lamps;
    }

    public static LitHomes Of(int worldSeed, PlacedIsland p, WorldSites w, IslandShape shape, IslandSites sites)
    {
        if (sites == null || sites.city != null || w.GrantOf(p) == SiteGrant.City || WorldSites.Quiet(p)) return null;
        var lamps = new List<Vector3>();
        foreach (var home in IslandHomes.On(worldSeed, p, w, shape, sites))
        {
            if (HomesHands.Of(home.people) is not { InPlay: true } || HomesMaker.LandingOf(shape, home.site) is not { } landing) continue;
            lamps.Add(new Vector3(landing.shore.x, Mathf.Max(shape.Height(landing.shore), 0.5f) + LampUp, landing.shore.y));
        }
        return lamps.Count > 0 ? new LitHomes(shape, lamps.ToArray()) : null;
    }

    public bool ShowsTo(Vector2 from, float eye, Vector3 lamp)
    {
        var to = from - new Vector2(lamp.x, lamp.z);
        float away = to.magnitude, over = 2f * shape.recipe.Reach;
        for (float t = StepsFrom; t < Mathf.Min(over, away); t += Step)
            if (shape.Height(new Vector2(lamp.x, lamp.z) + to * (t / away)) > Mathf.Lerp(lamp.y, eye, t / away)) return false;
        return true;
    }
}
