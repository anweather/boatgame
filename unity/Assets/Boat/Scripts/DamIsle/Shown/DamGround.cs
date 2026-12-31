using System.Collections.Generic;
using UnityEngine;

// The ground of the dam's island that is looked at from close by (702), as sheets laid a finger over the game's own ground on its own grid: the trodden ways, the stream's gravel and the beach (CastleGround.shader), and the bed the lake leaves when it is let down, which only DamBed.shader paints: cracked mud, silt, stones, weed. A corner carries what covers it and how far within the sheet's ragged edge it lies.
public sealed class DamGround
{
    public const float Over = 0.045f, From = 1.6f, Fades = 1.6f, Square = 112f, BedFrom = 0.4f, BeachEnds = 4f;

    public sealed class Piece
    {
        public bool bed;
        public readonly List<Vector3> at = new(), up = new(), more = new();
        public readonly List<Color32> cover = new();
        public readonly List<int> tris = new();
        public Vector3 low = Vector3.one * 1e9f, high = Vector3.one * -1e9f;
    }

    public readonly List<Piece> pieces = new();
    readonly DamIsle isle;
    readonly int n;
    readonly float step;

    public DamGround(DamIsle isle)
    {
        this.isle = isle;
        n = IslandPlan.PointsOf(DamLand.Half, DamIsleGround.Step, out step);
        int each = Mathf.RoundToInt(Square / step);
        foreach (bool bed in new[] { false, true })
            for (int j = 0; j + 1 < n; j += each)
                for (int i = 0; i + 1 < n; i += each) Laid(bed, i, j, Mathf.Min(i + each, n - 1), Mathf.Min(j + each, n - 1));
    }

    Vector2 At(int i, int j) => new(i * step - DamLand.Half, j * step - DamLand.Half);

    float Off(bool bed, Vector2 p)
    {
        if (bed) return (BedFrom - isle.cover.Under(p)) * 1.5f;
        float stream = isle.cover.OffStream(p) - 2.2f;
        return Mathf.Min(isle.cover.Way(p), stream) + BeachEnds * isle.cover.Sand(p);
    }

    void Laid(bool bed, int i0, int j0, int i1, int j1)
    {
        var piece = new Piece { bed = bed };
        var known = new Dictionary<int, int>();
        for (int j = j0; j < j1; j++)
            for (int i = i0; i < i1; i++)
            {
                float near = Mathf.Min(Mathf.Min(Off(bed, At(i, j)), Off(bed, At(i + 1, j))), Mathf.Min(Off(bed, At(i, j + 1)), Off(bed, At(i + 1, j + 1))));
                if (near >= From) continue;
                int p = Corner(piece, known, i, j), q = Corner(piece, known, i + 1, j), r = Corner(piece, known, i, j + 1), s = Corner(piece, known, i + 1, j + 1);
                piece.tris.AddRange(new[] { p, r, q, q, r, s });
            }
        if (piece.tris.Count > 0) pieces.Add(piece);
    }

    static byte B(float v) => (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(v));

    int Corner(Piece to, Dictionary<int, int> known, int i, int j)
    {
        if (known.TryGetValue(j * n + i, out int k)) return k;
        var p = At(i, j);
        var on = isle.cover;
        var at = new Vector3(p.x, isle.land.Height(p) + Over, p.y);
        float within = Mathf.Clamp01((From - Off(to.bed, p)) / Fades), way = Mathf.Clamp01(1.1f - Mathf.Max(0f, on.Way(p) + 0.4f) * 0.9f);
        to.at.Add(at);
        to.up.Add(isle.land.Up(p));
        to.cover.Add(to.bed ? new Color32(B(way), B(on.Silt(p)), B(on.Washed(p)), B(Mathf.Clamp01((DamSite.CrestHigh - at.y) / 20f))) : new Color32(B(way * (0.52f + 0.5f * DamNoise.Heaped(p, 2.6f, 91))), B(on.Leaves(p)), 0, 0));
        to.more.Add(new Vector3(0f, to.bed ? 0f : Mathf.Max(way, Mathf.Clamp01(1.2f - Mathf.Max(0f, on.OffStream(p)) * 0.4f)), within));
        (to.low, to.high) = (Vector3.Min(to.low, at), Vector3.Max(to.high, at));
        return known[j * n + i] = to.at.Count - 1;
    }
}
