using System.Collections.Generic;
using UnityEngine;

// The face of a river's lakes as one more sheet a finger over the river's own water (#1770, drawn by Boat/Lake Water): each corner told how deep it is there and how open the water lies round it, so that the deep shows the sky and the shallows their ground; and the lilies and reeds of its quiet bays. Of a planted isle's river alone (PlantedIsland.lakes).
public sealed class LakeSheet
{
    public const float Every = 2f, Over = 0.02f, Beyond = 4f, LilyEvery = 1.7f, LilyFrom = 0.35f, LilyTo = 1.5f, ReedEvery = 0.95f, ReedTo = 0.75f;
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

    public static void Grow(RiverLand land, List<LivingStood> into)
    {
        foreach (var still in land.stills)
        {
            if (still.kind != RiverStill.Kind.Lake) continue;
            Try(LilyEvery, (p, deep, i, j) =>
            {
                float patch = RiverNoise.At(Seed + 1, p.x / 7.5f, p.y / 7.5f);
                if (deep < LilyFrom || deep > LilyTo || Bay(p) < 0.35f || patch < 0.12f || U(i, j, 3) > 0.85f) return;
                Stand(IslandPlant.WaterLily, 3, p, still.level + Over + 0.015f, 0.75f + 0.6f * U(i, j, 4), i, j);
            });
            Try(ReedEvery, (p, deep, i, j) =>
            {
                float patch = RiverNoise.At(Seed + 2, p.x / 5.5f, p.y / 5.5f);
                if (deep < -0.12f || deep > ReedTo || Bay(p) * 0.8f + patch * 0.7f < 0.42f) return;
                Stand(IslandPlant.SwordGrass, 3, p, land.At(p).ground - 0.05f, 0.9f + 0.5f * U(i, j, 4), i, j, 1.15f + 0.5f * Mathf.Max(deep, 0f));
            });

            void Try(float every, System.Action<Vector2, float, int, int> one)
            {
                int across = Mathf.CeilToInt((still.half.x + Beyond) / every), up = Mathf.CeilToInt((still.half.y + Beyond) / every);
                for (int j = -up; j <= up; j++)
                    for (int i = -across; i <= across; i++)
                    {
                        var p = still.at + new Vector2(i + U(i, j, 1), j + U(i, j, 2)) * every;
                        if (still.Out(p) < 1.5f) one(p, Deep(land, still, p), i, j);
                    }
            }

            float U(int i, int j, int what) => RiverNoise.Hash(Seed + 10 + what + still.seed * 7, i, j);

            void Stand(IslandPlant kind, int shapes, Vector2 p, float foot, float size, int i, int j, float tall = 1f) => into.Add(new LivingStood { kind = kind, shape = (byte)(U(i, j, 5) * (shapes - 0.01f)), at = p, size = size, high = size * tall, turn = 360f * U(i, j, 6), old = true, footed = true, foot = foot });
        }
    }
}
