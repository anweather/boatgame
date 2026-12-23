// One face in one state (#1661): A as now; B worn, nothing fallen; C one bad winter; D the same run on for centuries, its older falls long since a grown over heap. Makes the rock, lets it fall, breaks and settles what fell, and gathers what a picture draws: the skin, the pieces, and what each hit of a ray is made of.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public sealed class CliffState
{
    public const int SkinMark = 0, FirstPiece = 1;
    public const float Swells = 1.33f, Steep = 0.7f;

    public readonly RockPlace place;
    public readonly RockKind kind;
    public readonly char state;
    public readonly RockTree tree;
    public readonly RockFalls falls;
    public readonly WornFace face;
    public readonly RockSkin skin;
    public readonly Settling settled;
    public readonly Breaking broken;
    public readonly Rays rays;
    public readonly int winters;
    public readonly float whole, took, fine, let;
    public readonly List<(string what, double seconds)> clock = new();
    readonly float[] lies;
    readonly float[] floors;

    public bool Has(int leaf) => falls != null && falls.gone[leaf];

    public CliffState(RockPlace place, RockKind kind, char state, int seed, float step, bool drops = true)
    {
        this.place = place;
        this.kind = kind;
        this.state = state;
        var watch = Stopwatch.StartNew();
        double last = 0;
        void Took(string what)
        {
            clock.Add((what, watch.Elapsed.TotalSeconds - last));
            last = watch.Elapsed.TotalSeconds;
            Console.Error.Write($"{what} {clock[^1].seconds:0.0} ");
        }
        tree = new RockTree(kind, seed, place.lo, place.hi, place.turn, place.Old, place.Within);
        Took("rock cut");
        face = new WornFace(tree, place.Old, state == 'A' ? 0f : state == 'D' ? 2.6f : 1.7f, state == 'A' ? 0f : state == 'D' ? 0.85f : 0.45f);
        Took("worn");
        if (state is 'C' or 'D')
        {
            falls = new RockFalls(tree, place.Old, place.Spared, place.Lip, place.foot);
            for (int l = 0; l < falls.rock.Length; l++)
                if (falls.rock[l] > 0f && !place.Spared(tree.Block(l).Corners()[0])) whole += falls.rock[l];
            Took("leaning");
            winters = state == 'C' ? 14 : 40;
            falls.Winters(1, winters, w => state == 'C' ? 0.05f * w : 0.024f * w, state == 'C' ? 0.04f : 0.3f, whole);
            foreach (var f in falls.falls) took += f.volume;
            Took("fallen");
            int recent = Recent(), index = 0;
            var was = new bool[tree.leaves.Count];
            broken = new Breaking(tree, place.Old, was, place.foot);
            int bins = Mathf.CeilToInt(place.Long) + 40;
            lies = new float[bins];
            foreach (var f in falls.falls)
            {
                bool late = index++ >= recent;
                float fines = broken.fine;
                if (late)
                {
                    broken.Fall(f);
                    let += f.volume;
                }
                var n = tree.nodes[f.node];
                for (int l = n.from; l < n.to; l++) was[l] = true;
                float loose = late ? broken.fine - fines : f.volume * 0.12f;
                Spread(f.middle, loose * Swells);
            }
            Smooth();
            floors = new float[bins];
            for (int i = 0; i < bins; i++) floors[i] = Floor(i - 20f);
            face.heap = Lie;
            fine = broken.fine;
            Took("broken up");
        }
        skin = new RockSkin(state == 'A' ? null : tree, falls?.gone, face.Off);
        if (state is 'C' or 'D')
        {
            Console.Error.Write($"[{broken.pieces.Count} pieces] ");
            if (!drops) broken.pieces.Clear();
            settled = Settled(seed);
            Console.Error.Write($"[{broken.pieces.Count} pieces, {settled.steps} steps, {settled.restless} restless] ");
            Took("settled");
        }
        var lo = new Vector3(Mathf.Min(place.from.x, place.to.x), 0f, Mathf.Min(place.from.y, place.to.y));
        skin.Made(place.lo, place.hi, step);
        Took("skin");
        var at = new List<Vector3>(skin.at);
        var tris = new List<int>(skin.tris);
        var marks = new List<int>(Enumerable.Repeat(SkinMark, skin.tris.Count / 3));
        if (settled != null)
            for (int k = 0; k < settled.lying.Count; k++)
            {
                var p = settled.lying[k];
                int from = at.Count;
                at.AddRange(p.stood);
                foreach (var r in p.rings)
                    for (int i = 1; i + 1 < r.Length; i++)
                    {
                        tris.Add(from + r[0]);
                        tris.Add(from + r[i]);
                        tris.Add(from + r[i + 1]);
                        marks.Add(FirstPiece + k);
                    }
            }
        rays = new Rays(at, tris, marks);
        Took("boxed for rays");
    }

    Settling Settled(int seed)
    {
        const float Strip = 23f;
        var strips = broken.pieces.GroupBy(p => Mathf.FloorToInt(place.Along(p.at) / Strip)).OrderBy(g => g.Key).ToList();
        var clear = new Clearance(place.lo, place.hi, skin.Solid);
        Console.Error.Write("clear ");
        Settling all = new(skin, clear, kind.rubs, 0f);
        for (int turn = 0; turn < 2; turn++)
        {
            var now = strips.Where(g => (g.Key & 1) == turn).ToList();
            var made = new Settling[now.Count];
            System.Threading.Tasks.Parallel.For(0, now.Count, i =>
            {
                made[i] = new Settling(skin, clear, kind.rubs, 0f, all);
                foreach (var p in Settling.OutsideFirst(now[i], new Vector3(place.outward.x, 0f, place.outward.y))) Let(made[i], p, seed);
            });
            foreach (var m in made) m.lying.RemoveAll(p => p.at.x < place.lo.x + 3f || p.at.x > place.hi.x - 3f || p.at.z < place.lo.z + 3f || p.at.z > place.hi.z - 3f);
            all.Joined(made);
            Console.Error.Write($"half {all.steps} ");
        }
        return all;
    }

    void Let(Settling into, RockPiece p, int seed)
    {
        float U(int k) => Seeded.Unit(seed, 16681 + k, p.leaf, Mathf.RoundToInt(p.volume * 1000f));
        var side = new Vector3(place.outward.y, 0f, -place.outward.x) * (2.4f * (U(1) - 0.5f));
        var way = new Vector3(place.outward.x, 0.1f, place.outward.y);
        p.at += way * (0.3f + 0.5f * p.round);
        bool lodges = U(5) < 0.13f;
        into.Drop(p, way * (0.8f + 3.2f * U(0)) + side, new Vector3(U(2) - 0.5f, U(3) - 0.5f, U(4) - 0.5f) * (2.4f / Mathf.Max(0.6f, p.round)), way, lodges ? 999f : LieTop(p.at) + 9f);
    }

    float LieTop(Vector3 p) => Lie(new Vector3(p.x, 999f, p.z)) is var y && y < -50f ? 0f : y;

    int Recent()
    {
        if (state == 'C') return 0;
        int from = falls.falls.Count;
        for (float sum = 0f; from > 0 && sum < 0.022f * whole; from--) sum += falls.falls[from - 1].volume;
        return from;
    }

    float Floor(float s)
    {
        var at = place.from + (place.to - place.from).normalized * s;
        float reach = 60f;
        while (reach > -120f && place.Height(at.x + place.outward.x * reach, at.y + place.outward.y * reach) < Mathf.Max(3f, place.foot + 3f)) reach -= 1f;
        at += place.outward * (reach + 7f);
        return place.Height(at.x, at.y);
    }

    void Spread(Vector3 at, float volume)
    {
        float s = place.Along(at) + 20f;
        float wide = 3f + 0.12f * Mathf.Max(0f, at.y), sum = 0f;
        for (int i = 0; i < lies.Length; i++) sum += Mathf.Exp(-(i - s) * (i - s) / (2f * wide * wide));
        for (int i = 0; i < lies.Length; i++) lies[i] += volume * Mathf.Exp(-(i - s) * (i - s) / (2f * wide * wide)) / sum;
    }

    void Smooth()
    {
        for (int i = 0; i < lies.Length; i++) lies[i] = Mathf.Sqrt(2f * Steep * lies[i]) * Mathf.Clamp01((i - 24f) / 14f);
    }

    float Lie(Vector3 p)
    {
        float s = Mathf.Clamp(place.Along(p) + 20f, 0f, lies.Length - 1.01f);
        int i = (int)s;
        float high = Mathf.Lerp(lies[i], lies[i + 1], s - i);
        if (high < 0.05f) return -99f;
        float level = Mathf.Lerp(floors[i], floors[i + 1], s - i) + high - Steep * place.FromFoot(p);
        if (p.y > level + 2f) return level;
        return level + Mathf.Min(high * 0.12f, 1.2f) * Shaping.Rough(new Vector2(p.x, p.z), 9f, 3, 41);
    }

    public Glow Grey(int mark, Vector3 at, Vector3 n, float far) => new(0.3f, 0.3f, 0.3f);

    static float N(float x, float y, int salt) => Shaping.Noise(x, y, salt);

    static Glow Mix(Glow a, Glow b, float t) => Glow.Lerp(a, b, t);

    public Glow Stone(int mark, Vector3 at, Vector3 n, float far)
    {
        float s = place.Along(at), grain = far < 160f ? 0.5f * N(s / 0.22f, at.y / 0.22f + at.x, 71) + 0.7f * N(s / 0.9f, at.y / 0.8f + at.x * 0.5f, 72) : 0f, broad = N(s / 14f, at.y / 11f, 73);
        Glow old = kind.old, fresh = kind.fresh, stain = kind.stain;
        if (mark >= FirstPiece)
        {
            var p = settled.lying[mark - FirstPiece];
            float tone = 0.82f + 0.3f * Seeded.Unit(tree.seed, 16690, p.leaf), age = Seeded.Unit(tree.seed, 16691, p.leaf, mark) * (state == 'C' ? 0.55f : 0.9f);
            var c = Mix(fresh, old, age) * (tone * (1f + 0.22f * grain));
            if (at.y < 1.1f + 0.5f * broad) c = Mix(c, stain, 0.75f);
            return c;
        }
        if (state != 'A' && face.Heap(at + n * -0.03f) && n.y > 0.35f && n.y < 0.97f)
        {
            var fill = Mix(old, fresh, state == 'C' ? 0.6f : 0.25f) * (0.85f + 0.35f * grain);
            float green = state == 'D' ? Mathf.Clamp01((at.y - 3.2f) / 2f + broad + 0.5f * grain) : 0f;
            return Mix(at.y < 1f ? Mix(fill, stain, 0.6f) : fill, Grass(s, at, broad, grain), green);
        }
        int leaf = tree.LeafAt(at - n * 0.12f), air = tree.LeafAt(at + n * 0.2f);
        bool softBed = state != 'A' && !tree.uncut[leaf] && tree.Soft(tree.Bed(leaf)), scar = falls != null && falls.gone[air];
        float bed = state == 'A' ? 0.5f : tree.uncut[leaf] ? 0.4f : Seeded.Unit(tree.seed, 16692, tree.Bed(leaf)), block = state == 'A' ? 0.5f : Seeded.Unit(tree.seed, 16693, leaf);
        Glow rock = Mix(old, (Glow)kind.softColour, softBed ? 0.42f + 0.3f * broad : 0f) * (0.8f + 0.28f * bed + 0.16f * block + 0.14f * broad + 0.16f * grain);
        float run = N(s / 2.1f, at.y / 34f, 74) + 0.6f * N(s / 0.7f, at.y / 15f, 75);
        float dirty = Mathf.Clamp01(0.32f + 0.75f * run + 0.3f * broad) * Mathf.Clamp01(1f - Mathf.Abs(n.y));
        float young = scar ? state == 'C' ? falls.wentAt[air] > 3 ? 1f : 0.35f : Mathf.Clamp01((falls.wentAt[air] - winters * 0.72f) / (winters * 0.28f)) : 0f;
        rock = Mix(rock, stain, dirty * 0.72f * (1f - young));
        rock = Mix(rock, (Glow)kind.fresh * (0.9f + 0.18f * block + 0.18f * grain + 0.07f * broad), young * (softBed ? 0.35f : 0.8f));
        if (state != 'A' && far < 260f)
        {
            float edge = 99f, dark = 0f;
            foreach (var cut in tree.Block(leaf).cuts)
                if (Mathf.Abs(Vector3.Dot(cut.n, n)) < 0.8f && -cut.Over(at) < edge)
                {
                    edge = -cut.Over(at);
                    float seen = Seeded.Unit(tree.seed, 16694, Mathf.RoundToInt(cut.d * 50f * Mathf.Sign(cut.d)));
                    dark = 0.75f * seen * seen * seen;
                }
            float wide = 0.05f + far * 0.0007f;
            rock = rock * (1f - dark * Mathf.Clamp01(1.2f - edge / wide) * Mathf.Clamp01(1.4f - far / 200f));
        }
        float moss = Mathf.Clamp01((n.y - 0.18f) * 1.7f + 0.6f * broad + 0.35f * grain - 0.15f) * (1f - young) * Mathf.Clamp01((at.y - 5f) / 8f) * (kind == RockKind.Chalk ? 0.5f : 1f);
        rock = Mix(rock, new Glow(0.1f, 0.115f, 0.05f), 0.7f * moss);
        float grass = Mathf.Clamp01((n.y - 0.56f + 0.13f * broad + 0.1f * grain) * 6f) * Mathf.Clamp01((at.y - 4f) / 5f) * (1f - 0.92f * young);
        rock = Mix(rock, Grass(s, at, broad, grain), grass);
        return at.y < 1.3f + 0.7f * broad ? Mix(rock, stain * 0.8f, 0.8f) : rock;
    }

    static Glow Grass(float s, Vector3 at, float broad, float grain) => new Glow(0.085f + 0.02f * broad, 0.115f + 0.015f * broad, 0.035f) * (0.85f + 0.3f * grain + 0.2f * N(at.x / 1.9f, at.z / 1.9f, 78));
}
