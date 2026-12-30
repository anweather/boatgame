using System.Collections.Generic;
using UnityEngine;

// What grows on an island that had its life before its city (#1807, -life-first), as what is kept with the island once the planner is gone: two bytes a cell of the land alone (what grows and how much of it is left; how close it is grazed), the plants that stand by themselves, and the tracks trodden. Bytes says how much that is. Asked with a little drift of its own, so no wood ends along the cells; past the land it was made on it says nothing (any), and the land grown behind the city is planted by its kind's drifts.
public sealed class GrownLand : ILivingGround
{
    public const float DriftBy = 3.4f, DriftOver = 9f, GrazedFrom = 0.25f, GrazedWhole = 0.75f;

    const int LeftSteps = 31, Kinds = 8;

    public int wide, high, seed;
    public float cell;
    public Vector2 from;
    public byte[] grown, grazed;
    public readonly List<LivingStood> stood = new();
    public readonly List<GrownTrack> tracks = new();

    public List<LivingStood> Stood => stood;

    public bool Washed => false;

    public GrownLand() { }

    public GrownLand(LandField land, int seed, Grows[] grows, float[] left, float[] grazed)
    {
        (this.seed, cell) = (seed, land.cell);
        int x0 = land.wide, x1 = 0, y0 = land.wide, y1 = 0;
        for (int c = 0; c < grows.Length; c++)
            if (grows[c] != Grows.Nothing) (x0, x1, y0, y1) = (Mathf.Min(x0, c % land.wide), Mathf.Max(x1, c % land.wide), Mathf.Min(y0, c / land.wide), Mathf.Max(y1, c / land.wide));
        (wide, high, from) = (x1 - x0 + 1, y1 - y0 + 1, land.from + new Vector2(x0, y0) * cell);
        (grown, this.grazed) = (new byte[wide * high], new byte[wide * high]);
        for (int c = 0; c < grown.Length; c++)
        {
            int o = (y0 + c / wide) * land.wide + x0 + c % wide;
            grown[c] = (byte)((int)grows[o] + Kinds * Mathf.RoundToInt(left[o] * LeftSteps));
            this.grazed[c] = (byte)Mathf.RoundToInt(grazed[o] * 255f);
        }
    }

    public LivingHere At(Vector2 p)
    {
        var q = p + new Vector2(PlantFields.At(seed, 1821, p, DriftOver) - 0.5f, PlantFields.At(seed, 1822, p, DriftOver) - 0.5f) * (2f * DriftBy);
        int x = Mathf.RoundToInt((q.x - from.x) / cell), y = Mathf.RoundToInt((q.y - from.y) / cell);
        if (x < 0 || y < 0 || x >= wide || y >= high) return default;
        int c = y * wide + x;
        return new LivingHere { any = grown[c] % Kinds != (int)Grows.Nothing, grows = (Grows)(grown[c] % Kinds), left = grown[c] / Kinds / (float)LeftSteps, grazed = grazed[c] / 255f };
    }

    public static float Drift(int seed, Vector2 p, float wide) => PlantFields.At(seed, 1807, p, wide);

    public static float Grazes(float pressure) => PlantFields.Step(GrazedFrom, GrazedWhole, pressure);

    public long Bytes
    {
        get
        {
            long sum = grown.Length + grazed.Length + stood.Count * 40L;
            foreach (var t in tracks) sum += t.line.Count * 8L + 24L;
            return sum;
        }
    }
}

public sealed class GrownTrack
{
    public List<Vector2> line = new();
    public float half;
}
