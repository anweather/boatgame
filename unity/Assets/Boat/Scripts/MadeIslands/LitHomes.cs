using System.Collections.Generic;
using UnityEngine;

// The lamps of an ordinary island's homes as they are seen from another island (D36): one at the landing each place comes down to, the one light it shows after dark, worked out from the island's plan with no home laid, and whether the island's own ground hides it from an eye far off (kept as the least slope that clears it, by bearing, so that no island's shape is held). Null where nobody lives, or where the people are not in play. Metres round the island's middle, up from the sea.
public sealed class LitHomes
{
    public const float LampUp = 2.6f, StepsFrom = 6f, Step = 4f;
    public const int Bearings = 72;

    public readonly Vector3[] lamps;
    readonly float[][] over;

    LitHomes(IslandShape shape, Vector3[] lamps)
    {
        this.lamps = lamps;
        over = new float[lamps.Length][];
        for (int i = 0; i < lamps.Length; i++) over[i] = Over(shape, lamps[i]);
    }

    static float[] Over(IslandShape shape, Vector3 lamp)
    {
        var least = new float[Bearings];
        float reach = 2f * shape.recipe.Reach;
        GridRows.Each(Bearings, k =>
        {
            var way = IslandShape.Compass(360f * k / Bearings);
            float most = float.MinValue;
            for (float t = StepsFrom; t < reach; t += Step) most = Mathf.Max(most, (shape.Height(new Vector2(lamp.x, lamp.z) + way * t) - lamp.y) / t);
            least[k] = most;
        });
        return least;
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

    public bool ShowsTo(int which, Vector2 from, float eye)
    {
        var lamp = lamps[which];
        var to = from - new Vector2(lamp.x, lamp.z);
        float slope = (eye - lamp.y) / Mathf.Max(to.magnitude, 1f), at = Mathf.Repeat(Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg, 360f) / 360f * Bearings;
        int k = Mathf.FloorToInt(at) % Bearings;
        return slope >= Mathf.Max(over[which][k], over[which][(k + 1) % Bearings]);
    }
}
