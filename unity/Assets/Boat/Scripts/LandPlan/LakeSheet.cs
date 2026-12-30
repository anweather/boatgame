using System.Collections.Generic;
using UnityEngine;

// The face of a river's lakes as one more sheet a finger over the river's own water (#1770, drawn by Boat/Lake Water): each corner told how deep it is there and how open the water lies round it, so that the deep shows the sky and the shallows their ground. Its lilies and reeds: LakeGrowth. Of a planted isle's river alone (PlantedIsland.lakes).
public sealed class LakeSheet
{
    public const float Every = 2f, Over = 0.02f, Beyond = 4f;
    public const int Seed = 1775;

    public readonly List<Vector3> at = new();
    public readonly List<Vector4> water = new();
    public readonly List<int> tris = new();

    public static LakeSheet Of(RiverLand land)
    {
        var sheet = new LakeSheet();
        foreach (var still in land.stills)
            if (still.kind == RiverStill.Kind.Lake) sheet.Lay(land, still);
        return sheet;
    }

    void Lay(RiverLand land, RiverStill still)
    {
        var from = still.at - still.half - Vector2.one * Beyond;
        int wide = Mathf.CeilToInt(2f * (still.half.x + Beyond) / Every) + 1, high = Mathf.CeilToInt(2f * (still.half.y + Beyond) / Every) + 1, first = at.Count;
        var deep = new float[wide * high];
        GridRows.Each(high, j =>
        {
            for (int i = 0; i < wide; i++) deep[j * wide + i] = Deep(land, still, from + new Vector2(i, j) * Every);
        });
        for (int k = 0; k < deep.Length; k++)
        {
            var p = from + new Vector2(k % wide, k / wide) * Every;
            at.Add(new Vector3(p.x, still.level + Over, p.y));
            water.Add(new Vector4(deep[k], RiverNoise.Ease(0f, 16f, -still.Out(p)), Bay(p), 0f));
        }
        for (int j = 0; j + 1 < high; j++)
            for (int i = 0; i + 1 < wide; i++)
            {
                int k = j * wide + i;
                if (Mathf.Max(Mathf.Max(deep[k], deep[k + 1]), Mathf.Max(deep[k + wide], deep[k + wide + 1])) <= 0f) continue;
                tris.AddRange(new[] { first + k, first + k + wide, first + k + 1, first + k + 1, first + k + wide, first + k + wide + 1 });
            }
    }

    static float Deep(RiverLand land, RiverStill still, Vector2 p) => still.Out(p) > Beyond ? -1f : still.level - land.At(p).ground;

    public static float Bay(Vector2 p) => RiverNoise.Ease(0.02f, 0.4f, RiverNoise.At(Seed, p.x / 33f, p.y / 33f));
}
