using System.Collections.Generic;
using UnityEngine;

// The ground people trod, swept and dug on the castle island (#1823), as shapes laid a finger's breadth over the game's own ground on its own grid: its ways and courts of pale earth, the moss they tend, the pebbles of the streams and the pond, with the petals on them (CastleGround.shader). A corner carries what covers it (CastleCover) and how far within the edge it lies.
public sealed class CastleTreads
{
    public const float Over = 0.045f, From = 1.6f, Fades = 1.6f, Square = 112f;

    public sealed class Piece
    {
        public readonly List<Vector3> at = new(), up = new(), more = new();
        public readonly List<Color32> cover = new();
        public readonly List<int> tris = new();
        public Vector3 low = Vector3.one * 1e9f, high = Vector3.one * -1e9f;
    }

    readonly CastleIsle isle;
    readonly CastleSpared spared;
    readonly int n;
    readonly float step;
    public readonly List<Piece> pieces = new();

    public CastleTreads(CastleIsle isle, CastleSpared spared)
    {
        (this.isle, this.spared) = (isle, spared);
        n = IslandPlan.PointsOf(CastleIsleRock.Half, CastleLand.Step, out step);
        int each = Mathf.RoundToInt(Square / step);
        for (int j = 0; j + 1 < n; j += each)
            for (int i = 0; i + 1 < n; i += each) Laid(i, j, Mathf.Min(i + each, n - 1), Mathf.Min(j + each, n - 1));
    }

    Vector2 At(int i, int j) => new(i * step - CastleIsleRock.Half, j * step - CastleIsleRock.Half);

    void Laid(int i0, int j0, int i1, int j1)
    {
        var piece = new Piece();
        var known = new Dictionary<int, int>();
        for (int j = j0; j < j1; j++)
            for (int i = i0; i < i1; i++)
            {
                float a = spared.Trod(At(i, j)), b = spared.Trod(At(i + 1, j)), c = spared.Trod(At(i, j + 1)), d = spared.Trod(At(i + 1, j + 1));
                if (Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d)) >= From) continue;
                int p = Corner(piece, known, i, j), q = Corner(piece, known, i + 1, j), r = Corner(piece, known, i, j + 1), s = Corner(piece, known, i + 1, j + 1);
                piece.tris.AddRange(new[] { p, r, q, q, r, s });
            }
        if (piece.tris.Count > 0) pieces.Add(piece);
    }

    int Corner(Piece to, Dictionary<int, int> known, int i, int j)
    {
        if (known.TryGetValue(j * n + i, out int k)) return k;
        known[j * n + i] = k = to.at.Count;
        var p = At(i, j);
        var at = new Vector3(p.x, isle.land.Height(p) + Over, p.y);
        to.at.Add(at);
        to.up.Add(new Vector3(isle.land.Height(p - Vector2.right) - isle.land.Height(p + Vector2.right), 2f, isle.land.Height(p - Vector2.up) - isle.land.Height(p + Vector2.up)).normalized);
        to.cover.Add(new Color32(Read(isle.cover.after, p, 0), Read(isle.cover.after, p, 1), Read(isle.cover.after, p, 2), Read(isle.cover.after, p, 3)));
        to.more.Add(new Vector3(Read(isle.cover.more, p, 0) / 255f, Read(isle.cover.more, p, 1) / 255f, Mathf.Clamp01((From - spared.Trod(p)) / Fades)));
        (to.low, to.high) = (Vector3.Min(to.low, at), Vector3.Max(to.high, at));
        return k;
    }

    static byte Read(byte[] from, Vector2 p, int which)
    {
        const int wide = CastleIsleLand.Wide, half = wide / 2;
        float x = Mathf.Clamp(p.x + half, 0f, wide - 1.001f), y = Mathf.Clamp(p.y + half, 0f, wide - 1.001f);
        int i = (int)x, j = (int)y;
        float On(int a, int b) => from[(b * wide + a) * 4 + which];
        return (byte)Mathf.RoundToInt(Mathf.Lerp(Mathf.Lerp(On(i, j), On(i + 1, j), x - i), Mathf.Lerp(On(i, j + 1), On(i + 1, j + 1), x - i), y - j));
    }
}
