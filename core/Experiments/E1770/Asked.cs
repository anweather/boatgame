// The two islands of #1770 as the long ages are asked them: the jungle's dome of seed 1 from its shape, the Valley Island from its file, each on a square grid with what is held (the shore ring, the beaches, the places people have) and the rain by the side the weather comes from.
using System;
using System.Linq;
using UnityEngine;

public static class Asked
{
    public const int Dome = 537591808;
    public static IslandShape shape;
    public static IsleFileGround valley;

    public static IslandShape DomeShape()
    {
        if (shape != null) return shape;
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        return shape = IslandMaker.Fitted(placed.First(p => p.key == Dome).recipe, out _);
    }

    public static AgesAsked OfDome(float metres, float weatherBearing)
    {
        var s = DomeShape();
        float reach = s.recipe.OwnLandReach + 40f;
        return Of(p => s.Natural(p), p =>
        {
            float inland = s.Inland(p, out _);
            if (inland <= 0f) return 0f;
            float ring = IslandShape.Edge(8f, 34f, inland), beach = s.BeachAt(p);
            return Mathf.Max(ring, 0.3f * (1f - beach) * IslandShape.Edge(1f, 5f, inland));
        }, s.recipe.seed, reach, metres, weatherBearing);
    }

    public static AgesAsked OfValley(float metres, float weatherBearing)
    {
        valley ??= IsleFileGround.Read("unity/Assets/StreamingAssets/ValleyIsle");
        return Of(p => valley.HeightAt(p), p =>
        {
            float h = valley.HeightAt(p);
            return h <= 0f ? 0f : IslandShape.Edge(1.5f, 12f, h);
        }, 1770, valley.Reach, metres, weatherBearing);
    }

    static AgesAsked Of(Func<Vector2, float> height, Func<Vector2, float> worn, int seed, float reach, float metres, float weatherBearing)
    {
        int wide = Mathf.CeilToInt(2f * reach / metres / 8f) * 8 + 1;
        var a = new AgesAsked { seed = seed, wide = wide, cell = Mathf.RoundToInt(metres * 256f), ground = new int[wide * wide], holds = new int[wide * wide] };
        var w = IslandShape.Compass(weatherBearing);
        for (int c = 0; c < a.ground.Length; c++)
        {
            var p = At(a, c);
            a.ground[c] = Mathf.RoundToInt(height(p) * 100f) * 655;
            a.holds[c] = Mathf.RoundToInt(worn(p) * 256f);
        }
        a.RainFrom(Mathf.RoundToInt(w.x * 100f), Mathf.RoundToInt(w.y * 100f));
        return a;
    }

    public static Vector2 At(AgesAsked a, int c) => new Vector2((c % a.wide - a.wide / 2) * a.cell / 256f, (c / a.wide - a.wide / 2) * a.cell / 256f);
}
