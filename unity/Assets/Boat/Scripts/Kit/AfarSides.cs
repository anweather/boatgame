using System;
using System.Collections.Generic;
using UnityEngine;

// The sides of a shape seen from afar, fitted to the whole building as an eye sees it from each way (#477): every side is some patches, each told what the building throws back there (Told) and counted wherever it shows (Look, Shown); Fit tries for one side at a time how far its facings lean and spread and how much brighter or darker in each colour it is, keeping what brings every whole view under every sun nearest what the building gives (Wanted) without leaving what it shows at that very place (There).
public sealed class AfarSides
{
    const int Rounds = 3;
    const float Own = 0.1f, Held = 0.03f, Least = 0.4f, Most = 2.2f, Nearest = 0.45f;

    static readonly float[][] tries =
    {
        new[] { -0.6f, -0.35f, -0.15f, 0f, 0.15f, 0.35f, 0.6f, 0.85f },
        new[] { 0f, 0.15f, 0.3f, 0.5f, 0.75f, 1.1f, 1.6f, 2.4f },
        new[] { 0f, 0.25f, 0.6f, 1.2f },
    };

    sealed class Seen
    {
        public AfarGleam gleam;
        public float share;
        public int all;
        public int[] counts;
        public readonly AfarTold wanted = new(AfarLight.Suns);
        public readonly Vector3[] off = new Vector3[AfarLight.Suns];
        public readonly float[] weighs = new float[AfarLight.Suns];
    }

    sealed class Side
    {
        public readonly List<int> patches = new();
        public Vector3 bend;
        public Vector3 times = Vector3.one;
        public Vector3[] gives, gleams;
        public (Vector3 both, Vector3 own, Vector3 left) there;
        public Vector3 palest;
    }

    readonly Side[] sides;
    readonly (Vector3 way, Vector3 out_)[] patches;
    readonly AfarTold[] told;
    readonly List<Seen> looks = new();
    readonly Stack<Vector3[]> spare = new();

    public AfarSides(int sides, int patches)
    {
        this.sides = new Side[sides];
        for (int k = 0; k < sides; k++) this.sides[k] = new Side();
        this.patches = new (Vector3, Vector3)[patches];
        told = new AfarTold[patches];
        for (int k = 0; k < patches; k++) told[k] = new AfarTold(AfarLight.Suns);
    }

    public void Patch(int patch, int side, Vector3 way, Vector3 out_)
    {
        patches[patch] = (way, out_);
        sides[side].patches.Add(patch);
    }

    public void Look(AfarGleam gleam, float share) => looks.Add(new Seen { gleam = gleam, share = share, counts = new int[patches.Length] });

    public void Shown(int patch)
    {
        looks[^1].counts[patch]++;
        looks[^1].all++;
    }

    public AfarTold Told(int patch) => told[patch];

    public AfarTold Wanted => looks[^1].wanted;

    public Vector3 Times(int side) => sides[side].times;

    public Vector3 Bent(int side, Vector3 way, Vector3 out_) => Bent(way, out_, sides[side].bend);

    static Vector3 Bent(Vector3 way, Vector3 out_, Vector3 bend)
    {
        var bent = (way * (1f - Mathf.Abs(bend.x)) + new Vector3(out_.x * bend.y, out_.y * bend.z - bend.x, out_.z * bend.y)).normalized;
        float along = Vector3.Dot(bent, way);
        return along >= Nearest ? bent : ((bent - way * along).normalized * Mathf.Sqrt(1f - Nearest * Nearest) + way * Nearest).normalized;
    }

    public void Fit()
    {
        foreach (var l in looks)
            for (int sun = 0; sun < l.off.Length && l.wanted.Known && l.all > 0; sun++)
            {
                var wanted = l.wanted.Shown(sun);
                l.off[sun] = -wanted;
                l.weighs[sun] = l.share / Mathf.Max(1e-6f, AfarLight.Bright(wanted) * AfarLight.Bright(wanted));
            }
        foreach (var s in sides)
        {
            s.patches.RemoveAll(p => !told[p].Known);
            Gives(s, Vector3.zero);
            Laid(s, 1f);
        }
        for (int round = 0; round < Rounds; round++)
            foreach (var s in sides) Fit(s);
    }

    public void Measured(int looked, int side, Vector3 colour, Vector3 facing)
    {
        var l = looks[looked];
        int cell = AfarGleam.Cell(facing), gleam = l.gleam.GleamCell(facing);
        for (int sun = 0; sun < AfarLight.Suns; sun++)
        {
            int at = looked * AfarLight.Suns + sun;
            sides[side].gives[at] += AfarLight.Times(colour, AfarGleam.Thrown(cell, sun)) / l.all;
            sides[side].gleams[at] += l.gleam.Gleam(gleam, sun) / l.all;
        }
    }

    public void Remeasure()
    {
        foreach (var s in sides)
        {
            Laid(s, -1f);
            Array.Clear(s.gives, 0, s.gives.Length);
            Array.Clear(s.gleams, 0, s.gleams.Length);
        }
    }

    public void Even()
    {
        foreach (var s in sides) Laid(s, 1f);
        for (int round = 0; round < Rounds; round++)
            foreach (var s in sides)
            {
                Laid(s, -1f);
                s.times = Best(s).times;
                Laid(s, 1f);
            }
    }

    Vector3[] Emptied()
    {
        if (!spare.TryPop(out var had)) return new Vector3[looks.Count * AfarLight.Suns];
        Array.Clear(had, 0, had.Length);
        return had;
    }

    void Spared(Vector3[] gives, Vector3[] gleams)
    {
        spare.Push(gives);
        spare.Push(gleams);
    }

    void Gives(Side s, Vector3 bend)
    {
        (s.gives, s.gleams) = (Emptied(), Emptied());
        s.there = default;
        s.palest = Vector3.zero;
        foreach (int p in s.patches)
        {
            var facing = Bent(patches[p].way, patches[p].out_, bend);
            var colour = told[p].Answer(facing);
            int cell = AfarGleam.Cell(facing);
            There(s, p, colour, cell);
            s.palest = Vector3.Max(s.palest, colour);
            for (int k = 0; k < looks.Count; k++)
            {
                var l = looks[k];
                if (l.counts[p] == 0) continue;
                float share = l.counts[p] / (float)l.all;
                int gleam = l.gleam.GleamCell(facing);
                for (int sun = 0; sun < AfarLight.Suns; sun++)
                {
                    s.gives[k * AfarLight.Suns + sun] += AfarLight.Times(colour, AfarGleam.Thrown(cell, sun)) * share;
                    s.gleams[k * AfarLight.Suns + sun] += l.gleam.Gleam(gleam, sun) * share;
                }
            }
        }
    }

    void There(Side s, int patch, Vector3 colour, int cell)
    {
        float seen = 0f;
        foreach (var l in looks)
            if (l.all > 0) seen += l.counts[patch] / (float)l.all * l.share;
        var (both, own, left) = s.there;
        for (int sun = 0; sun < AfarLight.Suns; sun++)
        {
            Vector3 wanted = Vector3.Max(Vector3.zero, told[patch].Shown(sun) - AfarLight.Sheen), gives = AfarLight.Times(colour, AfarGleam.Thrown(cell, sun));
            float w = seen * Own / Mathf.Max(1e-6f, AfarLight.Bright(wanted) * AfarLight.Bright(wanted));
            both += AfarLight.Times(gives, wanted) * w;
            own += AfarLight.Times(gives, gives) * w;
            left += AfarLight.Times(wanted, wanted) * w;
        }
        s.there = (both, own, left);
    }

    void Laid(Side s, float by)
    {
        for (int k = 0; k < looks.Count; k++)
            for (int sun = 0; sun < AfarLight.Suns; sun++)
            {
                int at = k * AfarLight.Suns + sun;
                looks[k].off[sun] += (AfarLight.Times(s.gives[at], s.times) + s.gleams[at]) * by;
            }
    }

    (Vector3 times, float off) Best(Side s)
    {
        var (both, own, left) = s.there;
        for (int k = 0; k < looks.Count; k++)
            for (int sun = 0; sun < AfarLight.Suns; sun++)
            {
                int at = k * AfarLight.Suns + sun;
                float w = looks[k].weighs[sun];
                Vector3 gives = s.gives[at], off = looks[k].off[sun] + s.gleams[at];
                both -= AfarLight.Times(gives, off) * w;
                own += AfarLight.Times(gives, gives) * w;
                left += AfarLight.Times(off, off) * w;
            }
        var times = Vector3.one;
        float all = 0f;
        for (int c = 0; c < 3; c++)
        {
            float hold = Held * looks.Count;
            times[c] = Mathf.Clamp((both[c] + hold) / (own[c] + hold), Least, Mathf.Clamp(1f / Mathf.Max(1e-3f, s.palest[c]), 1f, Most));
            all += left[c] - 2f * times[c] * both[c] + times[c] * times[c] * own[c] + hold * (times[c] - 1f) * (times[c] - 1f);
        }
        return (times, all);
    }

    void Fit(Side s)
    {
        if (s.patches.Count == 0) return;
        Laid(s, -1f);
        float least = Best(s).off;
        for (int c = 0; c < tries.Length; c++)
        {
            var kept = (s.bend, Best(s).times, s.gives, s.gleams, s.there, s.palest);
            foreach (float tried in tries[c])
            {
                var bend = s.bend;
                bend[c] = tried;
                Gives(s, bend);
                var (times, off) = Best(s);
                if (off >= least)
                {
                    Spared(s.gives, s.gleams);
                    continue;
                }
                least = off;
                Spared(kept.gives, kept.gleams);
                kept = (bend, times, s.gives, s.gleams, s.there, s.palest);
            }
            (s.bend, s.times, s.gives, s.gleams, s.there, s.palest) = kept;
        }
        Laid(s, 1f);
    }
}
