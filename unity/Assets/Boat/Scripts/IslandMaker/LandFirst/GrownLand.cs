using System.Collections.Generic;
using UnityEngine;

// What grows on an island that had its life before its city (#1807, -life-first), as what is kept with the island once the planner is gone: three bytes a cell (what grows, how much of it is left, how close it is grazed), the plants that stand by themselves, and the tracks trodden. Bytes says how much that is. Asked with a little drift of its own, so no wood ends along the cells.
public sealed class GrownLand : ILivingGround
{
    public const float DriftBy = 3.4f, DriftOver = 9f, GrazedFrom = 0.25f, GrazedWhole = 0.75f;

    public int wide, seed;
    public float cell;
    public Vector2 from;
    public byte[] grows, left, grazed;
    public readonly List<LivingStood> stood = new();
    public readonly List<GrownTrack> tracks = new();

    public List<LivingStood> Stood => stood;

    public LivingHere At(Vector2 p)
    {
        var q = p + new Vector2(PlantFields.At(seed, 1821, p, DriftOver) - 0.5f, PlantFields.At(seed, 1822, p, DriftOver) - 0.5f) * (2f * DriftBy);
        int x = Mathf.RoundToInt((q.x - from.x) / cell), y = Mathf.RoundToInt((q.y - from.y) / cell);
        if (x < 0 || y < 0 || x >= wide || y >= wide) return new LivingHere { any = true };
        int c = y * wide + x;
        return new LivingHere { any = true, grows = (Grows)grows[c], left = left[c] / 255f, grazed = grazed[c] / 255f };
    }

    public static float Drift(int seed, Vector2 p, float wide) => PlantFields.At(seed, 1807, p, wide);

    public static byte Grazes(float pressure) => (byte)(PlantFields.Step(GrazedFrom, GrazedWhole, pressure) * 255f);

    public long Bytes
    {
        get
        {
            long sum = grows.Length + left.Length + grazed.Length + stood.Count * 40L;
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
