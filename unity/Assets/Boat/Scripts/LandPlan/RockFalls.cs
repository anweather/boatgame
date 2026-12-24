// What falls off a face and in what order (#1661). Each block knows what each of its sides leans on: rock, or open air. A branch of the tree (one block, or a slab of many) comes away when its own weight, less what is held up under it and more if it leans out, is greater than what its cracks still hold; a crack holds less near the old face, less in soft beds, less near the crest where the frost gets in, and less in some stretches of cliff than others. When one goes its neighbours lean on nothing there and are shaken, and are asked next, so falls come in clusters. Whatever is left leaning on nothing at all comes down too.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public readonly struct RockLean
{
    public readonly int on;
    public readonly float area, deep;
    public readonly Vector3 n;

    public RockLean(int on, float area, float deep, Vector3 n)
    {
        this.on = on;
        this.area = area;
        this.deep = deep;
        this.n = n;
    }
}

public struct RockFall
{
    public int node, winter;
    public float volume;
    public Vector3 middle;
}

public sealed class RockFalls
{
    public const float Weight = 27f, Hold = 210f, OpenTo = 5.5f, Blocked = 0.12f, Shaken = 1.45f, Most = 900f, Fewest = 0.3f;

    public readonly RockTree tree;
    public readonly bool[] gone;
    public readonly int[] wentAt;
    public readonly List<RockFall> falls = new();
    public readonly float[] rock;
    readonly RockLean[][] leans;
    readonly List<int>[] leant;
    readonly Func<Vector3, float> old;
    readonly Func<Vector3, bool> spared;
    readonly float[] weak;
    readonly float crest, foot;
    readonly Vector3[] middles;
    readonly bool rooted;
    readonly float[] summed;

    static readonly List<int> none = new();

    public RockFalls(RockTree tree, Func<Vector3, float> old, Func<Vector3, bool> spared, Func<Vector3, float> lip, float foot, bool[] before = null, bool rooted = false)
    {
        this.tree = tree;
        this.old = old;
        this.spared = spared;
        this.foot = foot;
        this.rooted = rooted;
        int n = tree.leaves.Count;
        gone = before ?? new bool[n];
        wentAt = new int[n];
        rock = new float[n];
        weak = new float[n];
        middles = new Vector3[n];
        leans = new RockLean[n][];
        Parallel.For(0, n, l =>
        {
            leans[l] = Array.Empty<RockLean>();
            var body = tree.Block(l);
            float volume = body.Volume(out var middle);
            body.Bounds(out var lo, out var hi);
            middles[l] = middle;
            float round = (hi - lo).magnitude * 0.5f, f = old(middle);
            if (f > round * 1.2f || f < -(RockTree.Deep + round) || round > 26f) return;
            rock[l] = volume * Inside(body, middle);
            rock[l] = Mathf.Max(rock[l], 0.002f * volume);
            float below = lip(middle) - middle.y, stretch = RockNoise.Rough(middle.x + 0.6f * middle.z, middle.y * 0.8f, 34f, 3, tree.seed * 7 + 5);
            weak[l] = Mathf.Exp(-2.1f * stretch) * (0.45f + 0.55f * Mathf.Clamp01((below - 1f) / 9f)) * (0.55f + 0.45f * Mathf.Clamp01((middle.y - foot) / 9f)) * tree.kind.holds * (0.35f + 0.65f * tree.Hardness(tree.Bed(l)));
            leans[l] = Sides(l, body);
        });
        leant = new List<int>[n];
        for (int l = 0; l < n; l++) leant[l] = none;
        for (int l = 0; l < n; l++)
            foreach (var s in leans[l])
            {
                if (leant[s.on] == none) leant[s.on] = new List<int>();
                if (leant[s.on].Count == 0 || leant[s.on][^1] != l) leant[s.on].Add(l);
            }
        summed = new float[tree.nodes.Count];
        for (int k = summed.Length - 1; k >= 0; k--)
        {
            var o = tree.nodes[k];
            summed[k] = o.under < 0 ? rock[o.from] : summed[o.under] + summed[o.over];
        }
    }

    float Inside(ConvexRock body, Vector3 middle)
    {
        int all = 0, within = 0;
        foreach (var r in body.rings)
            foreach (var p in r)
                for (int k = 1; k <= 3; k++)
                {
                    all++;
                    if (old(Vector3.Lerp(middle, p, k * 0.31f)) < 0f) within++;
                }
        return within / (float)all;
    }

    RockLean[] Sides(int leaf, ConvexRock body)
    {
        var some = new List<RockLean>();
        for (int f = 0; f < body.rings.Count; f++)
        {
            var r = body.rings[f];
            var n = body.cuts[f].n;
            for (int i = 1; i + 1 < r.Length; i++)
            {
                Vector3 a = r[0], b = r[i], c = r[i + 1];
                float area = 0.5f * Vector3.Cross(b - a, c - a).magnitude;
                int cuts = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(area / 0.6f)), 1, 5);
                float each = area / (cuts * cuts);
                for (int u = 0; u < cuts; u++)
                    for (int v = 0; v < 2 * (cuts - u) - 1; v++)
                    {
                        float s = (u + (v % 2 == 0 ? 0.3333f : 0.6667f)) / cuts, t = (v / 2 + (v % 2 == 0 ? 0.3333f : 0.6667f)) / cuts;
                        var p = a + (b - a) * s + (c - a) * t;
                        float deep = -old(p);
                        if (deep <= 0f) continue;
                        some.Add(new RockLean(tree.LeafAt(p + n * 0.02f), each, deep, n));
                    }
            }
        }
        return some.ToArray();
    }

    struct Asked
    {
        public float drive, hold, volume;
        public Vector3 middle;

        public float Load(float worn) => volume <= 0f ? 0f : drive / (Hold * (1f - worn) * hold + 1e-3f);
    }

    Asked Ask(int node)
    {
        if (summed[node] > Most || summed[node] < Fewest) return default;
        var n = tree.nodes[node];
        float volume = 0f, held = 0f, ways = 0f, stopped = 0f, plan = 0f, bearing = 0f, tipped = 0f;
        var middle = Vector3.zero;
        for (int l = n.from; l < n.to; l++)
        {
            if (gone[l]) continue;
            volume += rock[l];
            middle += middles[l] * rock[l];
        }
        if (volume < Fewest || volume > Most) return default;
        middle /= volume;
        if (spared(middle)) return default;
        const float e = 0.8f;
        var outward = new Vector3(old(middle + Vector3.right * e) - old(middle - Vector3.right * e), 0f, old(middle + Vector3.forward * e) - old(middle - Vector3.forward * e)).normalized;
        for (int l = n.from; l < n.to; l++)
        {
            if (gone[l]) continue;
            foreach (var s in leans[l])
            {
                if (s.on >= n.from && s.on < n.to) continue;
                bool free = gone[s.on];
                float way = Vector3.Dot(s.n, outward);
                if (way > 0.35f)
                {
                    ways += s.area;
                    if (!free) stopped += s.area;
                }
                if (s.n.y < -0.4f)
                {
                    plan += s.area;
                    if (!free) bearing += s.area;
                    tipped += s.area * Mathf.Max(0f, -Vector3.Dot(s.n, outward));
                }
                if (free) continue;
                float open = Mathf.Clamp01(s.deep / OpenTo);
                held += s.area * weak[l] * (0.17f + 0.83f * open * Mathf.Sqrt(open)) * (Mathf.Abs(s.n.y) > 0.4f ? 0.3f : 1f);
            }
        }
        if (ways > 0f && stopped > Blocked * (ways + 0.2f * Mathf.Pow(volume, 0.6667f))) return default;
        float under = plan > 0f ? bearing / plan : 0f, slides = plan > 0f ? tipped / plan : 0f;
        float drive = volume * Weight * (0.2f + 1.1f * (1f - under) + 0.8f * slides);
        return new Asked { drive = drive, hold = held, volume = volume, middle = middle };
    }

    public void Winters(int from, int count, Func<int, float> worn, float share, float whole)
    {
        float took = 0f;
        foreach (var f in falls) took += f.volume;
        var first = new Asked[tree.nodes.Count];
        var stale = new bool[first.Length];
        Array.Fill(stale, true);
        var changed = new List<int>();
        for (int w = from; w < from + count && took < share * whole; w++)
        {
            float age = worn(w);
            Parallel.For(0, first.Length, k =>
            {
                if (stale[k]) first[k] = Ask(k);
                stale[k] = false;
            });
            var line = new SortedSet<(float, int)>();
            for (int k = 0; k < first.Length; k++)
                if (first[k].Load(age) > 1f) line.Add((-first[k].Load(age), k));
            while (line.Count > 0 && took < share * whole)
            {
                var next = line.Min;
                line.Remove(next);
                var (was, node) = next;
                var now = Ask(node);
                float shake = -was > now.Load(age) + 1e-4f ? Shaken : 1f;
                if (now.Load(age) * shake <= 1f) continue;
                Drop(node, now, w);
                took += now.volume;
                var asked = new HashSet<int>();
                var n = tree.nodes[node];
                for (int l = n.from; l < n.to; l++)
                {
                    changed.Add(l);
                    foreach (var s in leans[l])
                    {
                        if (gone[s.on]) continue;
                        for (int k = tree.leaves[s.on]; k > 0 && summed[k] <= Most && asked.Add(k); k = tree.nodes[k].up)
                        {
                            var then = Ask(k);
                            if (then.Load(age) * Shaken > 1f) line.Add((-then.Load(age) * Shaken, k));
                        }
                    }
                }
            }
            int fallen = falls.Count;
            Loose(w);
            for (int f = fallen; f < falls.Count; f++) changed.Add(tree.nodes[falls[f].node].from);
            foreach (int l in changed)
            {
                Stale(l);
                foreach (int o in leant[l]) Stale(o);
            }
            changed.Clear();
        }

        void Stale(int l)
        {
            for (int k = tree.leaves[l]; k >= 0 && !stale[k]; k = tree.nodes[k].up) stale[k] = true;
        }
    }

    void Drop(int node, Asked a, int winter)
    {
        var n = tree.nodes[node];
        for (int l = n.from; l < n.to; l++)
            if (!gone[l])
            {
                gone[l] = true;
                wentAt[l] = winter;
            }
        falls.Add(new RockFall { node = node, winter = winter, volume = a.volume, middle = a.middle });
    }

    public int Loose(int winter)
    {
        int n = gone.Length, dropped = 0;
        var held = new bool[n];
        var line = new Queue<int>();
        for (int l = 0; l < n; l++)
            if (rock[l] <= 0f ? old(middles[l]) < 0f : old(middles[l]) < -RockTree.Deep + 3f || rooted && middles[l].y < foot)
            {
                held[l] = true;
                line.Enqueue(l);
            }
        while (line.TryDequeue(out int l))
        {
            if (gone[l]) continue;
            foreach (int o in leant[l])
            {
                if (held[o] || gone[o]) continue;
                held[o] = true;
                line.Enqueue(o);
            }
        }
        for (int l = 0; l < n; l++)
        {
            if (gone[l] || held[l] || rock[l] <= 0f) continue;
            Drop(tree.leaves[l], new Asked { volume = rock[l], middle = middles[l] }, winter);
            dropped++;
        }
        return dropped;
    }
}
