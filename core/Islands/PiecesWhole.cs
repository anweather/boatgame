// Whether an island's ground is whole once its rock is made into the pieces that are drawn (#1770): a straight look down at sixteen places of every square the rock takes out of the ground's grid, a gorge's squares and the broken cliffs' alike, at the pieces as they are handed on: lightened, parted, and joined with the gorge's. A hair between two pieces is bare; one sees through it only where no curtain hangs behind (through).
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class PiecesWhole
{
    const int Across = 4;

    public int places, bare, through, most;
    public Vector3 at;

    readonly bool[] covered, behind;
    readonly int n, wide;
    readonly float step, half;

    public PiecesWhole(IBrokenRock rock, int n, float step, float half, int level)
    {
        (this.n, this.step, this.half) = (n, step, half);
        wide = (n - 1) * Across;
        covered = new bool[wide * wide];
        behind = new bool[wide * wide];
        var keys = rock.Chunks.At(level);
        var pieces = new CliffPiece[keys.Count];
        Parallel.For(0, keys.Count, k => pieces[k] = rock.Piece(keys[k], out _));
        foreach (var piece in pieces)
        {
            if (piece == null) continue;
            Laid(piece.rock);
            Laid(piece.ground);
        }
        for (int k = 0; k < covered.Length; k++)
        {
            int i = k % wide / Across, j = k / wide / Across;
            if (!rock.Hole(i, j)) continue;
            places++;
            if (covered[k]) continue;
            bare++;
            if (!behind[k]) through++;
            at = new Vector3(Place(k % wide), rock.Drawn(Place(k % wide), Place(k / wide)), Place(k / wide));
        }
        foreach (var piece in pieces)
            if (piece != null) most = Math.Max(most, Math.Max(piece.rock.corners.Length, piece.ground.corners.Length));
    }

    float Place(int k) => (k + 0.5f) * step / Across - half;

    void Laid(CliffPiece.Part part)
    {
        for (int t = 0; t < part.tris.Length; t += 3) Laid(t < part.curtain ? covered : behind, part.corners[part.tris[t]].at, part.corners[part.tris[t + 1]].at, part.corners[part.tris[t + 2]].at);
    }

    void Laid(bool[] on, Vector3 a, Vector3 b, Vector3 c)
    {
        const float Rounded = -1e-3f;
        float area = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
        if (Mathf.Abs(area) < 1e-6f) return;
        Vector3 lo = Vector3.Min(a, Vector3.Min(b, c)), hi = Vector3.Max(a, Vector3.Max(b, c));
        int First(float v) => Mathf.Max(0, Mathf.FloorToInt((v + half) / step * Across - 0.5f));
        int Last(float v) => Mathf.Min(wide - 1, Mathf.CeilToInt((v + half) / step * Across - 0.5f));
        for (int j = First(lo.z); j <= Last(hi.z); j++)
            for (int i = First(lo.x); i <= Last(hi.x); i++)
            {
                float x = Place(i), z = Place(j), v = ((x - a.x) * (c.z - a.z) - (c.x - a.x) * (z - a.z)) / area, w = ((b.x - a.x) * (z - a.z) - (x - a.x) * (b.z - a.z)) / area;
                if (v >= Rounded && w >= Rounded && v + w <= 1f - Rounded) on[j * wide + i] = true;
            }
    }

    public override string ToString() => $"bare {bare * step * step / (Across * Across):0.0} m2 ({bare} of {places} places, {through} seen through), one at {at}, the most corners in a piece {most}";
}
