// The fallen stones of the Evening Door (#1660), a few shapes laid many times, as the game draws them: which lie near enough to an eye to be seen, a list a shape for one draw each, every stone grown out of nothing over the last of its reach so none comes or goes at once; a shape as corners the broken rock's shader paints; and which are big enough to be met.
using System.Collections.Generic;
using UnityEngine;

public sealed class LooseStones
{
    public const float Patch = 48f, Grows = 0.3f, MovedBy = 1f, MetFrom = 1.1f, MetBelow = 34f, GreatFrom = 3f;
    const byte Tones = 36, Lies = 204;

    readonly Vector3[][] shapes;
    readonly int[][] faces;
    readonly float[] round;
    readonly Dictionary<(int, int), List<DoorRockStone>> patches = new();
    readonly List<DoorRockStone> great = new();
    readonly float biggest;

    public LooseStones(DoorRock rock)
    {
        shapes = rock.shapes;
        faces = rock.shapeFaces;
        round = new float[shapes.Length];
        for (int s = 0; s < shapes.Length; s++)
            foreach (var c in shapes[s]) round[s] = Mathf.Max(round[s], c.magnitude);
        foreach (var stone in rock.stones)
        {
            if (stone.size > GreatFrom)
            {
                great.Add(stone);
                continue;
            }
            var key = Of(stone.at);
            if (!patches.TryGetValue(key, out var some)) patches[key] = some = new List<DoorRockStone>();
            some.Add(stone);
            biggest = Mathf.Max(biggest, stone.size);
        }
    }

    public int Kinds => shapes.Length * 2;

    static (int, int) Of(Vector3 at) => (Mathf.FloorToInt(at.x / Patch), Mathf.FloorToInt(at.z / Patch));

    public static float Grown(float away, float size) => Mathf.Clamp01((DoorRock.StonesShown * size - away) / (Grows * DoorRock.StonesShown * size));

    public float Round(in DoorRockStone stone) => round[stone.shape] * stone.size;

    IEnumerable<DoorRockStone> Within(Vector3 eye, float reach)
    {
        foreach (var stone in great) yield return stone;
        for (int j = Mathf.FloorToInt((eye.z - reach) / Patch); j <= Mathf.FloorToInt((eye.z + reach) / Patch); j++)
            for (int i = Mathf.FloorToInt((eye.x - reach) / Patch); i <= Mathf.FloorToInt((eye.x + reach) / Patch); i++)
            {
                if (!patches.TryGetValue((i, j), out var some)) continue;
                foreach (var stone in some) yield return stone;
            }
    }

    public int Seen(Vector3 eye, Vector3 middle, List<Matrix4x4>[] into)
    {
        foreach (var list in into) list.Clear();
        int sum = 0;
        foreach (var stone in Within(eye, DoorRock.StonesShown * biggest))
        {
            float share = Grown((stone.at - eye).magnitude, stone.size);
            if (share <= 0f) continue;
            into[2 * stone.shape + (stone.fresh ? 1 : 0)].Add(Matrix4x4.TRS(middle + stone.at, stone.turn, Vector3.one * (stone.size * share)));
            sum++;
        }
        return sum;
    }

    public int FacesOf(int kind) => faces[kind / 2].Length / 3;

    public List<DoorRockStone> Met()
    {
        var some = new List<DoorRockStone>(great);
        foreach (var patch in patches.Values)
            foreach (var stone in patch)
                if (Round(stone) >= MetFrom && stone.at.y < MetBelow) some.Add(stone);
        return some;
    }

    public void Lay(in DoorRockStone stone, List<Vector3> at, List<int> tris)
    {
        int first = at.Count;
        foreach (var corner in shapes[stone.shape]) at.Add(stone.at + stone.turn * corner * stone.size);
        foreach (int t in faces[stone.shape]) tris.Add(first + t);
    }

    public CliffPiece.Part Drawn(int kind)
    {
        var from = shapes[kind / 2];
        var tris = faces[kind / 2];
        var corners = new CliffPiece.Corner[tris.Length];
        var look = new Color32((byte)(kind % 2 == 1 ? 255 : 0), (byte)((kind * 5 & 7) * Tones), CliffPiece.Rock, Lies);
        for (int t = 0; t < tris.Length; t += 3)
        {
            var way = Vector3.Cross(from[tris[t + 1]] - from[tris[t]], from[tris[t + 2]] - from[tris[t]]).normalized;
            for (int c = 0; c < 3; c++) corners[t + c] = new CliffPiece.Corner { at = from[tris[t + c]], way = CliffPiece.Packed(way), look = look };
        }
        var own = new int[tris.Length];
        for (int k = 0; k < own.Length; k++) own[k] = k;
        return new CliffPiece.Part { corners = corners, tris = own, curtain = own.Length };
    }
}
