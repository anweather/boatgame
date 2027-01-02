// A worn gorge and the broken cliffs of the same island as one rock (#203, #1660), when both are asked for: each keeps its own chunks and its own painting, the cliffs told apart at each corner (its way's fourth number 0); where both would stand, the gorge does.
using System.Collections.Generic;
using UnityEngine;

public sealed class JoinedRock : IBrokenRock, ILooksAgain, IGivesBack
{
    public readonly GorgeRock gorge;
    public readonly IBrokenRock cliffs;

    public JoinedRock(GorgeRock gorge, IBrokenRock cliffs)
    {
        this.gorge = gorge;
        this.cliffs = cliffs;
        Chunks = new Both(gorge.Chunks, cliffs.Chunks);
    }

    public static GorgeRock GorgeIn(IBrokenRock rock) => rock as GorgeRock ?? (rock as JoinedRock)?.gorge;

    public static StoneLayers LayersIn(IBrokenRock rock) => ((rock as JoinedRock)?.cliffs ?? rock) is IslandCliffs island ? island.cliffs.layers : null;

    public RockChunks Chunks { get; }

    public System.Action Aside() => (cliffs as ILooksAgain)?.Aside() ?? (() => { });

    public void LookAgain()
    {
        (cliffs as ILooksAgain)?.LookAgain();
        for (int level = 0; level < CliffKey.Levels; level++) Chunks.Add(cliffs.Chunks.At(level));
    }

    public LooseStones Stones => null;

    public IReadOnlyList<FreshScar> Scars => cliffs.Scars;

    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => cliffs.Standing();

    public CliffPiece Piece(CliffKey key, out CliffSolid solid)
    {
        solid = null;
        CliffSolid own = null, met = null;
        var one = gorge.Chunks.Listed(key) ? gorge.Piece(key, out own) : null;
        var other = cliffs.Chunks.Listed(key) ? cliffs.Piece(key, out met) : null;
        if (met != null) met.tris = Outside(met.at, met.tris);
        solid = own == null ? met : met == null ? own : Together(own, met);
        if (other == null) return one;
        AsCliff(other.rock);
        Trim(other.ground);
        if (other.core != null) AsCliff(other.core);
        if (one == null) return other;
        one.core = other.core;
        one.lo = Vector3.Min(one.lo, other.lo);
        one.hi = Vector3.Max(one.hi, other.hi);
        one.rock = Together(one.rock, other.rock);
        one.ground = Together(one.ground, other.ground);
        one.raw += other.raw;
        return one;
    }

    int[] Outside(Vector3[] at, int[] tris)
    {
        var kept = new List<int>(tris.Length);
        for (int t = 0; t < tris.Length; t += 3)
        {
            var middle = (at[tris[t]] + at[tris[t + 1]] + at[tris[t + 2]]) / 3f;
            if (gorge.InHole(middle.x, middle.z)) continue;
            kept.Add(tris[t]);
            kept.Add(tris[t + 1]);
            kept.Add(tris[t + 2]);
        }
        return kept.ToArray();
    }

    void AsCliff(CliffPiece.Part part)
    {
        for (int k = 0; k < part.corners.Length; k++) part.corners[k].way.a = 0;
        Trim(part);
    }

    void Trim(CliffPiece.Part part)
    {
        part.tris = Outside(System.Array.ConvertAll(part.corners, c => c.at), part.tris);
        part.curtain = Mathf.Min(part.curtain, part.tris.Length);
    }

    static CliffPiece.Part Together(CliffPiece.Part a, CliffPiece.Part b)
    {
        var corners = new List<CliffPiece.Corner>(a.corners);
        corners.AddRange(b.corners);
        var tris = new List<int>(a.tris.Length + b.tris.Length);
        Add(0, a.curtain, 0, b.curtain);
        Add(a.curtain, a.tris.Length, b.curtain, b.tris.Length);
        void Add(int from, int to, int first, int last)
        {
            for (int k = from; k < to; k++) tris.Add(a.tris[k]);
            for (int k = first; k < last; k++) tris.Add(a.corners.Length + b.tris[k]);
        }
        return new CliffPiece.Part { corners = corners.ToArray(), tris = tris.ToArray(), curtain = a.curtain + b.curtain };
    }

    static CliffSolid Together(CliffSolid a, CliffSolid b)
    {
        var at = new List<Vector3>(a.at);
        var tris = new List<int>(a.tris);
        foreach (int t in b.tris) tris.Add(a.at.Length + t);
        at.AddRange(b.at);
        var stones = new List<CliffStone>(a.stones);
        stones.AddRange(b.stones);
        return new CliffSolid { key = a.key, at = at.ToArray(), tris = tris.ToArray(), stones = stones, lo = Vector3.Min(a.lo, b.lo), hi = Vector3.Max(a.hi, b.hi) };
    }

    public bool About(int i, int j, float within) => !gorge.Hole(i, j) && cliffs is IGivesBack back && back.About(i, j, within);

    public bool WholeAlong(Vector2 from, Vector2 to) => cliffs is IGivesBack back && back.WholeAlong(from, to);

    public void CutBed(System.Func<Vector2, float, float> by) => (cliffs as IGivesBack)?.CutBed(by);

    public void GiveBack(IReadOnlyCollection<(int i, int j)> squares) => (cliffs as IGivesBack)?.GiveBack(squares);

    public bool CliffHole(int i, int j) => cliffs.Hole(i, j);

    public bool Hole(int i, int j) => gorge.Hole(i, j) || cliffs.Hole(i, j);
    public bool InHole(float x, float z) => gorge.InHole(x, z) || cliffs.InHole(x, z);
    public bool Changed(float x, float z) => gorge.InHole(x, z) ? gorge.Changed(x, z) : cliffs.Changed(x, z);
    public float Drawn(float x, float z) => gorge.Drawn(x, z);
    public float TopAt(float x, float z, float from = float.MaxValue) => gorge.InHole(x, z) ? gorge.TopAt(x, z, from) : cliffs.TopAt(x, z, from);
    public float StandsAt(float x, float z) => gorge.InHole(x, z) ? gorge.StandsAt(x, z) : cliffs.StandsAt(x, z);
    public bool Seated(ref Vector3 at) => gorge.InHole(at.x, at.z) ? gorge.Seated(ref at) : cliffs.Seated(ref at);

    sealed class Both : RockChunks
    {
        readonly RockChunks one, worn;

        public Both(RockChunks one, RockChunks other)
        {
            this.one = one;
            worn = other is CliffChunks { worn: true } ? other : one;
            for (int level = 0; level < CliffKey.Levels; level++)
            {
                var keys = new HashSet<CliffKey>(one.At(level));
                foreach (var key in other.At(level)) keys.Add(key);
                List(level, keys);
            }
        }

        public override int KeptTo => one.KeptTo;
        public override bool Solids => true;
        public override CliffKey Over(CliffKey key) => key.Coarser;
        public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);
        public override float Within(CliffKey key) => Mathf.Min(one.Within(key), worn.Within(key));
        public override float Till(CliffKey key) => Mathf.Min(one.Till(key), worn.Till(key));
    }
}
