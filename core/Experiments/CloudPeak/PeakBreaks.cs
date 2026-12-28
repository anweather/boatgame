// What the game's own sums do with a mountain of 2,600 m (brief 312): the island maker, the wind's shadow, the cloud over land, the far view's caps and its mesh, each asked as it stands.
using System;
using UnityEngine;

public static class PeakBreaks
{
    public static void All()
    {
        Console.WriteLine($"island maker: a big island's hills are held to {IslandValleys.MostPeak} m, its land within {IslandRecipe.MostLandReach} m; a cone that high in that reach leans {Mathf.Atan(CloudPeakGround.Summit / IslandRecipe.MostLandReach) * Mathf.Rad2Deg:0} degrees from shore to top");
        var hill = new WindShadow.Hill { top = Vector2.zero, centre = Vector2.zero, turned = Vector2.right, high = CloudPeakGround.Summit, whole = 1f, half = 2500f, stretch = 1f, seed = 312 };
        var lee = new WindShadow();
        lee.Lay(hill);
        lee.Blow(Vector2.right, 2f, 1f, 0.0);
        foreach (float km in new[] { 2.6f, 5f, 8f, 11.9f, 12.1f, 20f, 30f, 40f, 45f }) Console.WriteLine($"  wind {km:0.0} km behind it: {lee.At(new Vector2(km * 1000f, 0f)).share:0.00} of the open wind");
        Console.WriteLine($"  counted as {lee.hills[0].reach:0} m high, its shadow {WindShadow.NearlyBack * lee.hills[0].reach / 1000f:0.0} km long and at most {2f * WindShadow.WidestLee:0} m wide; hills are looked for within {(WindShadow.Furthest + WindShadow.GatherPast) / 1000f:0.0} km of the eye, so there the shadow ends at a step");
        float deep = Sky.DefaultCloudTop - Sky.DefaultCloudBase;
        Console.WriteLine($"cloud over land: at midday to {Sky.DefaultCloudBase + 0.6f * deep + 100f:0} m at most, over the island's middle: over the town by {Sky.DefaultCloudBase + 0.6f * deep + 100f - CloudPeakGround.Town:0} m");
        Console.WriteLine($"far view: a tall island is drawn to {Reach.TallSeenTo / 1000f:0} km, a low one to {Reach.LowSeenTo / 1000f:0}; islands are gathered within {Reach.LowSeenTo / 1000f:0} km; over the curve this one is seen to {PeakSights.SeenFrom(WorldShapes.Now, PeakSights.DeckEye) / 1000f:0} km");
        int n = IslandFar.MadeMostPoints;
        Console.WriteLine($"  its far shape {n} points a side, one each {2f * CloudPeakGround.Farthest / n:0} m, {2 * n * n} triangles; at the forest island's 8 m it would have {2f * Mathf.Pow(2f * CloudPeakGround.Farthest / 8f, 2f):0}");
        Console.WriteLine($"  the island itself shown from {Reach.TallNear * 1.25f:0} m of its middle, measured to the sea there: it reaches {CloudPeakGround.Farthest:0} m, so on its own shore, and in the town at {CloudPeakGround.Town:0} m, one would stand on the far shape");
        Console.WriteLine($"  built within {Reach.BuildWithin:0} m of its ground, dropped past {Reach.DropBeyond:0}");
        foreach (float step in new[] { 2f, 4f }) Console.WriteLine($"collider: a grid of {step:0} m over its square has {Mathf.Pow(6000f / step, 2f) / 1e6f:0.0} million heights ({Mathf.Pow(6000f / step, 2f) * 4f / 1048576f:0} MB); on a slope of 1.4 a cell's edge rises {1.4f * step:0.0} m, on the wall {2.9f * step:0.0}");
    }
}
