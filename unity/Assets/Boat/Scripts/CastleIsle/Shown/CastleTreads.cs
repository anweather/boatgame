using System.Collections.Generic;
using UnityEngine;

// The ground people trod, swept and dug on the castle island (#1823), as shapes laid a finger's breadth over the game's own ground on its own grid: its ways and courts of pale earth, the moss they tend, the pebbles of the streams and the pond, with the petals on them (CastleGround.shader); and the earth held behind the stones of the steps (CastleSteps.Held). By a bridge it is cut finer and ends at the deck, lying on the game's own squares as they are folded. A corner carries what covers it (CastleCover) and how far within the edge it lies.
public sealed class CastleTreads
{
    public const float Over = CastleSteps.Over, From = 1.6f, Fades = 1.6f, Square = 112f, BridgeRound = 6.5f;
    const int Finer = 7;

    public sealed class Piece
    {
        public bool held;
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
        n = IslandPlan.PointsOf(CastleIsleRock.Half, CastleIsleGround.Step, out step);
        int each = Mathf.RoundToInt(Square / step);
        for (int j = 0; j + 1 < n; j += each)
            for (int i = 0; i + 1 < n; i += each) Laid(i, j, Mathf.Min(i + each, n - 1), Mathf.Min(j + each, n - 1));
        Held();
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
                if (isle.land.waters.OffCrossing(At(i, j)) < BridgeRound)
                {
                    ByABridge(piece, i, j);
                    continue;
                }
                int p = Corner(piece, known, i, j), q = Corner(piece, known, i + 1, j), r = Corner(piece, known, i, j + 1), s = Corner(piece, known, i + 1, j + 1);
                piece.tris.AddRange(new[] { p, r, q, q, r, s });
            }
        if (piece.tris.Count > 0) pieces.Add(piece);
    }

    int Corner(Piece to, Dictionary<int, int> known, int i, int j)
    {
        if (known.TryGetValue(j * n + i, out int k)) return k;
        var p = At(i, j);
        return known[j * n + i] = Put(to, new Vector3(p.x, isle.land.Height(p) + Over, p.y), Mathf.Clamp01((From - spared.Trod(p)) / Fades));
    }

    void ByABridge(Piece to, int i, int j)
    {
        float a = isle.land.Height(At(i, j)), b = isle.land.Height(At(i + 1, j)), c = isle.land.Height(At(i, j + 1)), d = isle.land.Height(At(i + 1, j + 1));
        var at = new int[(Finer + 1) * (Finer + 1)];
        for (int k = 0; k < at.Length; k++)
        {
            float u = k % (Finer + 1) / (float)Finer, v = k / (Finer + 1) / (float)Finer;
            var p = At(i, j) + new Vector2(u, v) * step;
            float high = u + v <= 1f ? a + u * (b - a) + v * (c - a) : d + (1f - u) * (c - d) + (1f - v) * (b - d);
            at[k] = Put(to, new Vector3(p.x, high + Over, p.y), Mathf.Clamp01((From - spared.Trod(p)) / Fades));
        }
        for (int k = 0; k < Finer * Finer; k++)
        {
            int p = k / Finer * (Finer + 1) + k % Finer;
            var mid = (to.at[at[p]] + to.at[at[p + Finer + 2]]) * 0.5f;
            if (!isle.land.waters.OnDeck(new Vector2(mid.x, mid.z), -0.04f)) to.tris.AddRange(new[] { at[p], at[p + Finer + 1], at[p + 1], at[p + 1], at[p + Finer + 1], at[p + Finer + 2] });
        }
    }

    void Held()
    {
        var by = new Dictionary<(int, int), Piece>();
        foreach (var s in isle.steps.all)
        {
            var from = s.At(s.station, 0f, 0f);
            var key = (Mathf.FloorToInt(from.x / Square), Mathf.FloorToInt(from.z / Square));
            if (!by.TryGetValue(key, out var piece)) pieces.Add(by[key] = piece = new Piece { held = true });
            int first = piece.at.Count, wide = 0;
            foreach (var row in CastleSteps.Held(s))
            {
                foreach (var (at, within) in row) Put(piece, at, within);
                wide = row.Length;
            }
            bool turned = s.till > s.station;
            for (int k = first; k + wide < piece.at.Count; k++)
                if ((k - first) % wide != wide - 1) piece.tris.AddRange(turned ? new[] { k, k + 1, k + wide, k + 1, k + wide + 1, k + wide } : new[] { k, k + wide, k + 1, k + 1, k + wide, k + wide + 1 });
            for (int k = first; k < piece.at.Count; k++) piece.up[k] = Vector3.Slerp(piece.up[k], Vector3.up, 0.5f).normalized;
        }
    }

    int Put(Piece to, Vector3 at, float within)
    {
        int k = to.at.Count;
        var p = new Vector2(at.x, at.z);
        to.at.Add(at);
        to.up.Add(new Vector3(isle.land.Height(p - Vector2.right) - isle.land.Height(p + Vector2.right), 2f, isle.land.Height(p - Vector2.up) - isle.land.Height(p + Vector2.up)).normalized);
        to.cover.Add(new Color32(Read(isle.cover.after, p, 0), Read(isle.cover.after, p, 1), Read(isle.cover.after, p, 2), Read(isle.cover.after, p, 3)));
        to.more.Add(new Vector3(Read(isle.cover.more, p, 0) / 255f, Read(isle.cover.more, p, 1) / 255f, within));
        (to.low, to.high) = (Vector3.Min(to.low, at), Vector3.Max(to.high, at));
        return k;
    }

    static byte Read(byte[] from, Vector2 p, int which)
    {
        const int wide = CastleIsleRaised.Wide, half = wide / 2;
        float x = Mathf.Clamp(p.x + half, 0f, wide - 1.001f), y = Mathf.Clamp(p.y + half, 0f, wide - 1.001f);
        int i = (int)x, j = (int)y;
        float On(int a, int b) => from[(b * wide + a) * 4 + which];
        return (byte)Mathf.RoundToInt(Mathf.Lerp(Mathf.Lerp(On(i, j), On(i + 1, j), x - i), Mathf.Lerp(On(i, j + 1), On(i + 1, j + 1), x - i), y - j));
    }
}
