using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rock of the city above the clouds (IslandMaker/City/Grounds/PeakRock) as an isle raises, streams and draws it, as GorgeRock is for the worn gorge: PeakRock's solid skinned by the gorge's own skin (GorgeSkin) in the cliffs' four finenesses, coarse for the whole mountain, fine by the ways one walks; what lies under the isle's own ground is left out. Where people walk (Walked) the town's own cells hold what a foot meets (Met, kept in the town's file), made from the finest skin, the one that is drawn there; elsewhere the chunks are solid themselves. The isle's grid keeps all its squares: the mountain (PeakMountain) lies inside the rock wherever the rock is seen.
public sealed class PeakCliffs : IBrokenRock, IBeddedRock
{
    public const float Sunk = 2.5f, OutTo = 4.2f, HeadTo = 3.4f, FootFrom = 1.6f;

    static readonly (CliffKey, CliffSolid)[] None = new (CliffKey, CliffSolid)[0];

    readonly float[] heights;
    readonly int n;
    readonly float step, half;
    readonly Vector3 off;

    public PeakCliffs(TownSpot spot, float[] heights, int n, float step, float half)
    {
        (this.heights, this.n, this.step, this.half) = ((float[])heights.Clone(), n, step, half);
        off = OffOf(spot);
        Chunks = new PeakChunks(this);
    }

    public static Vector3 OffOf(TownSpot spot) => new(spot.size * 0.5f, spot.sea, spot.size * 0.5f);

    public Vector3 Off => off;

    public float Rock(Vector3 local) => PeakRock.Rock(local + off);

    public RockChunks Chunks { get; }
    public LooseStones Stones => null;
    public IReadOnlyList<FreshScar> Scars => System.Array.Empty<FreshScar>();
    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => None;
    public bool Hole(int i, int j) => false;
    public bool InHole(float x, float z) => false;
    public bool Changed(float x, float z) => false;
    public float TopAt(float x, float z, float from = float.MaxValue) => Drawn(x, z);
    public float StandsAt(float x, float z) => Drawn(x, z);
    public bool Seated(ref Vector3 at) => true;

    public float Drawn(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], u - i, v - j);
    }

    static bool Around(Vector3 p, float x0, float x1, float z0, float z1, float floor) => p.x > x0 - OutTo && p.x < x1 + OutTo && p.z > z0 - OutTo && p.z < z1 + OutTo && p.y > floor - FootFrom && p.y < floor + HeadTo;

    public static bool Walked(Vector3 p)
    {
        if (p.y < 2f) return false;
        if (p.y > 33f) return ByWays(p) || CrownSolid.Walked(p - PeakWays.CrownAt, OutTo, FootFrom, HeadTo);
        foreach (var l in PeakRock.Ledges)
            if (Around(p, l.from, l.to, l.front, l.back, l.level)) return true;
        foreach (var o in new[] { PeakRock.Near, PeakRock.Far })
            if (Around(p, o.at.x - o.round, o.at.x + o.round, o.at.y - o.round, o.at.y + o.round, o.top)) return true;
        return ByWays(p) || PeakHanging.Housed(p) > -1f;
    }

    static bool ByWays(Vector3 p)
    {
        foreach (var w in PeakWays.All)
        {
            if (p.y > 40f && w.name != PeakWays.Ladder) continue;
            float d = PeakWays.Near(w, p, out float floor);
            if (d < w.half + OutTo && p.y > floor - FootFrom && p.y < floor + HeadTo) return true;
        }
        return false;
    }

    public CliffPiece Piece(CliffKey key, out CliffSolid met)
    {
        float cell = key.Cell;
        var skin = GorgeSkin.Made(Rock, key.Lo, cell);
        var piece = new CliffPiece { key = key, raw = skin.tris.Count / 3, lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
        var part = new RockPart();
        var place = new int[skin.at.Count];
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            if (Under(skin.at[skin.tris[t]]) && Under(skin.at[skin.tris[t + 1]]) && Under(skin.at[skin.tris[t + 2]])) continue;
            for (int c = 0; c < 3; c++)
            {
                int v = skin.tris[t + c];
                if (place[v] == 0)
                {
                    var p = skin.at[v] + off;
                    var way = PeakRock.Out(p, Mathf.Min(0.3f, cell * 0.3f));
                    part.corners.Add(new CliffPiece.Corner { at = skin.at[v], way = CliffPiece.Packed(way), look = PeakRock.Look(p, way) });
                    place[v] = part.corners.Count;
                }
                part.tris.Add(place[v] - 1);
            }
        }
        met = key.level is CliffKey.Feet or CliffKey.Near ? Solid(key, part) : null;
        part.curtain = part.tris.Count;
        part.Hang(cell);
        foreach (var c in part.corners) (piece.lo, piece.hi) = (Vector3.Min(piece.lo, c.at), Vector3.Max(piece.hi, c.at));
        if (part.corners.Count == 0) piece.lo = piece.hi = key.Middle;
        piece.rock = part.Done();
        piece.ground = new RockPart().Done();
        return piece;
    }

    bool Under(Vector3 local) => local.y < Drawn(local.x, local.z) - Sunk;

    CliffSolid Solid(CliffKey key, RockPart part)
    {
        var tris = new List<int>(part.tris.Count);
        var lo = Vector3.one * float.MaxValue;
        var hi = Vector3.one * float.MinValue;
        for (int t = 0; t < part.tris.Count; t += 3)
        {
            var middle = (part.corners[part.tris[t]].at + part.corners[part.tris[t + 1]].at + part.corners[part.tris[t + 2]].at) / 3f;
            if (Walked(middle + off)) continue;
            for (int c = 0; c < 3; c++)
            {
                tris.Add(part.tris[t + c]);
                (lo, hi) = (Vector3.Min(lo, part.corners[part.tris[t + c]].at), Vector3.Max(hi, part.corners[part.tris[t + c]].at));
            }
        }
        if (tris.Count == 0) lo = hi = key.Middle;
        return new CliffSolid { key = key, at = part.corners.Select(c => c.at).ToArray(), tris = tris.ToArray(), lo = lo, hi = hi, stones = new List<CliffStone>() };
    }

    public static List<(Vector3[] at, int[] tris)> Met(TownSpot spot) => Met(OffOf(spot), Vector3.zero, p => Walked(p) && !OfCrown(p));

    public static List<(Vector3[] at, int[] tris)> MetOnTheCrown(TownSpot spot) => Met(OffOf(spot), PeakWays.CrownAt, p => OfCrown(p) && Walked(p));

    static bool OfCrown(Vector3 p) => p.y > 33f && !ByWays(p);

    static List<(Vector3[] at, int[] tris)> Met(Vector3 off, Vector3 from, System.Func<Vector3, bool> walked)
    {
        var keys = PeakChunks.Kept(off, CliffKey.Finest);
        var made = new (Vector3[] at, int[] tris)[keys.Count];
        LowWork.For(0, keys.Count, k =>
        {
            var skin = GorgeSkin.Made(p => PeakRock.Rock(p + off), keys[k].Lo, keys[k].Cell);
            var tris = new List<int>();
            for (int t = 0; t < skin.tris.Count; t += 3)
                if (walked((skin.at[skin.tris[t]] + skin.at[skin.tris[t + 1]] + skin.at[skin.tris[t + 2]]) / 3f + off)) tris.AddRange(skin.tris.GetRange(t, 3));
            made[k] = (skin.at.Select(p => p + off - from).ToArray(), tris.ToArray());
        });
        return made.Where(m => m.tris.Length > 0).ToList();
    }
}

public sealed class PeakChunks : RockChunks
{
    static readonly float[] FinerBy = { float.MaxValue, 150f, 40f, 6f };
    static readonly Vector3 From = new(-70f, -1850f, 40f), To = new(420f, 250f, 470f);

    public PeakChunks(PeakCliffs of)
    {
        var lists = Lists(of.Off, CliffKey.Finest);
        for (int level = 0; level < CliffKey.Levels; level++) List(level, lists[level]);
    }

    public static List<CliffKey> Kept(Vector3 off, int level) => Lists(off, level)[level];

    public static List<CliffKey>[] Lists(Vector3 off, int finest)
    {
        var walked = Steps();
        float size = new CliffKey(0, 0, 0, 0).Size;
        Vector3 lo = (From - off) / size, hi = (To - off) / size;
        var found = new List<CliffKey>();
        for (int x = Mathf.FloorToInt(lo.x); x <= Mathf.FloorToInt(hi.x); x++)
            for (int y = Mathf.FloorToInt(lo.y); y <= Mathf.FloorToInt(hi.y); y++)
                for (int z = Mathf.FloorToInt(lo.z); z <= Mathf.FloorToInt(hi.z); z++) found.Add(new CliffKey(0, x, y, z));
        var lists = new List<CliffKey>[finest + 1];
        for (int level = 0; level <= finest; level++)
        {
            var asked = found;
            var meets = new bool[asked.Count];
            LowWork.For(0, asked.Count, k => meets[k] = GorgeSkin.Meets(p => PeakRock.Rock(p + off), asked[k].Lo, asked[k].Size));
            lists[level] = asked.Where((_, k) => meets[k]).ToList();
            found = new List<CliffKey>();
            foreach (var key in lists[level])
                for (int c = 0; c < 8 && level < finest && Off(key, off, walked) < FinerBy[level + 1]; c++) found.Add(key.Finer(c));
        }
        return lists;
    }

    static float Off(CliffKey key, Vector3 off, List<Vector3> walked)
    {
        Vector3 lo = key.Lo + off, hi = lo + Vector3.one * key.Size;
        float best = float.MaxValue;
        foreach (var p in walked) best = Mathf.Min(best, (Vector3.Max(lo, Vector3.Min(hi, p)) - p).sqrMagnitude);
        return Mathf.Sqrt(best);
    }

    static List<Vector3> Steps()
    {
        var all = new List<Vector3>();
        foreach (var w in PeakWays.All)
            for (int i = 1; i < w.line.Length; i++)
            {
                int n = Mathf.CeilToInt((w.line[i] - w.line[i - 1]).magnitude / 1.5f);
                for (int k = 0; k <= n; k++) all.Add(Vector3.Lerp(w.line[i - 1], w.line[i], k / (float)n) + Vector3.up);
            }
        foreach (var (_, line, _) in CrownSolid.Ways())
            for (int i = 1; i < line.Length; i++)
            {
                int n = Mathf.CeilToInt((line[i] - line[i - 1]).magnitude / 1.5f);
                for (int k = 0; k <= n; k++) all.Add(PeakWays.CrownAt + Vector3.Lerp(line[i - 1], line[i], k / (float)n) + Vector3.up);
            }
        return all;
    }

    public override int KeptTo => CliffKey.Feet;
    public override bool Solids => true;
    public override CliffKey Over(CliffKey key) => key.Coarser;
    public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);
    public override float Within(CliffKey key) => GorgeChunks.DrawnWithin[key.level];
    public override float Till(CliffKey key) => GorgeChunks.DrawnTill[key.level];
}
