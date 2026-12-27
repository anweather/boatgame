using System;
using System.Collections.Generic;
using UnityEngine;

// The shape a city's building is given from far off (#477): of many pieces it could be made of, shells of all of it, of one look or of a slice (AfarProfile), and its own posts and slabs, the few that together keep its outline from all round for no more triangles than it may have (Most), taken one at a time, each the one that mends the outline most.
public sealed class AfarFitted
{
    public const int Most = 66, OpenMost = 900;
    public const float DotsAMetre = 2.5f;
    const int Dots = 44, QuickStarts = 3, SlowStarts = 16, Solids = 28, OpenSolids = 400, LeastDots = 3, Swaps = 3;
    const float Enough = 0.9f, Open = 0.8f, OpenGains = 0.15f, LeastArea = 0.02f, Post = 0.3f, PostRound = 1.15f, Longest = 1.2f, Dear = 0.35f;

    static readonly (float round, float up, int counts)[] looks = { (0f, 1f, 3), (90f, 1f, 3), (45f, 1f, 2), (135f, 1f, 2), (30f, 35f, 1), (300f, 35f, 1) };
    static readonly int[] quick = { 5, 8, 10, 12, 15 }, slow = { 3, 4, 6, 7, 9, 11, 13, 14, 16, 17 };

    sealed class Piece
    {
        public AfarShape shape;
        public int[] covers;
        public int triangles, most;
        public float each;
    }

    readonly AfarWhole whole;
    readonly KitRecipe recipe;
    readonly int most;
    readonly AfarView[] views;
    readonly int[] first, counts, marks;
    readonly bool[] there;
    readonly List<Piece> pieces = new();
    readonly List<int> covered = new();
    int mark;
    float kept;

    AfarFitted(KitRecipe recipe, AfarWhole whole, int most)
    {
        (this.recipe, this.whole, this.most) = (recipe, whole, most);
        first = new int[looks.Length + 1];
        views = Array.ConvertAll(looks, l => whole.From(AfarLight.Way(l.round, l.up), Dots));
        for (int k = 0; k < views.Length; k++) first[k + 1] = first[k] + views[k].hit.Length;
        there = new bool[first[^1]];
        counts = new int[first[^1]];
        marks = new int[first[^1]];
        for (int k = 0; k < views.Length; k++)
            for (int dot = 0; dot < views[k].hit.Length; dot++)
            {
                there[first[k] + dot] = views[k].hit[dot] != AfarView.Nothing;
                counts[first[k] + dot] = looks[k].counts;
            }
    }

    public static AfarShape Of(KitRecipe recipe, AfarWhole whole, int most = Most)
    {
        var shape = Of(recipe, whole, most, Solids, out float kept);
        if (kept >= Open) return shape;
        var own = Of(recipe, whole, OpenMost, OpenSolids, out float ownKept);
        return ownKept > kept + OpenGains ? own : shape;
    }

    static AfarShape Of(KitRecipe recipe, AfarWhole whole, int most, int solids, out float kept)
    {
        var f = new AfarFitted(recipe, whole, most);
        var shape = f.Fitted(solids);
        kept = f.kept;
        return shape;
    }

    AfarShape Fitted(int solids)
    {
        if (most <= Most) Shells(quick, false);
        Own(solids);
        var shape = Chosen(QuickStarts);
        if (kept >= Enough || most > Most) return shape;
        Shells(slow, true);
        return Chosen(SlowStarts);
    }

    void Offer(AfarShape shape)
    {
        if (shape.Triangles == 0 || shape.Triangles > most) return;
        var solid = new AfarSolid(shape);
        int now = ++mark;
        covered.Clear();
        for (int k = 0; k < views.Length; k++) views[k].Covers(solid, first[k], marks, now, covered);
        int good = 0, all = 0;
        foreach (int dot in covered)
        {
            all += counts[dot];
            if (there[dot]) good += counts[dot];
        }
        if (2 * good - all > LeastDots) pieces.Add(new Piece { shape = shape, covers = covered.ToArray(), triangles = shape.Triangles, each = 1f / Mathf.Pow(shape.Triangles, Dear) });
    }

    void Shells(int[] cuts, bool again)
    {
        var all = new List<int>();
        for (int t = 0; t < whole.solid.triangles.Count; t += 3) all.Add(t);
        Shells(all, true, cuts, again);
        foreach (var look in whole.Looks(LeastArea)) Shells(look, false, cuts, again);
    }

    void Shells(List<int> triangles, bool every, int[] cuts, bool again)
    {
        var levels = new AfarProfile.Levels(whole.solid, triangles);
        foreach (var p in levels.Within(true, 0, again ? 0 : AfarProfile.Bins))
        {
            foreach (int bands in every ? new[] { 1, 2, 3, 4, 5, 6, 7 } : new[] { 1, 2, 3, 5 }) Offer(p.Shell(bands, false, DotsAMetre));
            foreach (int bands in new[] { 1, 2, 3 }) Offer(p.Shell(bands, true, DotsAMetre));
        }
        foreach (int cut in cuts)
        {
            foreach (var p in levels.Within(true, 0, cut)) Sliced(p, every, again);
            foreach (var p in levels.Within(true, cut, AfarProfile.Bins)) Sliced(p, every, again);
            foreach (var p in levels.Within(false, 0, cut)) Sliced(p, every, again);
            foreach (var p in levels.Within(false, cut, AfarProfile.Bins)) Sliced(p, every, again);
        }
    }

    void Sliced(AfarProfile p, bool every, bool again)
    {
        foreach (int bands in new[] { 1, 2, 3 }) Offer(p.Shell(bands, false, DotsAMetre));
        if (every || again) Offer(p.Shell(2, true, DotsAMetre));
        if (again) Offer(p.Shell(3, true, DotsAMetre));
    }

    static float Large(KitSolid s)
    {
        float x = Mathf.Abs(s.size.x), y = Mathf.Abs(s.size.y), z = Mathf.Abs(s.size.z);
        return Mathf.Max(x * y, Mathf.Max(y * z, x * z));
    }

    void Own(int solids)
    {
        var own = recipe.near.FindAll(s => Mathf.Max(Mathf.Abs(s.size.x), Mathf.Max(Mathf.Abs(s.size.y), Mathf.Abs(s.size.z))) > Longest);
        own.Sort((a, b) => Large(b).CompareTo(Large(a)));
        for (int i = 0; i < Mathf.Min(solids, own.Count); i++) Offer(Own(own[i]));
    }

    static AfarShape Own(KitSolid solid)
    {
        var mesh = new KitMesh { plain = true, plainBones = true, leavesApart = true };
        mesh.Add(solid, Vector3.zero, Quaternion.identity);
        Vector3 lo = Vector3.one * float.MaxValue, hi = -lo;
        var back = Quaternion.Inverse(solid.turn);
        foreach (var k in mesh.skins)
            foreach (var v in k.vertices) (lo, hi) = (Vector3.Min(lo, back * v), Vector3.Max(hi, back * v));
        var s = new AfarShape(DotsAMetre);
        if (lo.x > hi.x) return s;
        var size = hi - lo;
        int along = size.x >= size.y && size.x >= size.z ? 0 : size.y >= size.z ? 1 : 2;
        float thick = Mathf.Max(size[(along + 1) % 3], size[(along + 2) % 3]);
        if (thick > size[along] * Post)
        {
            s.Upright(lo, hi);
            return s.Moved(solid.turn, Vector3.zero);
        }
        Vector3 foot = (lo + hi) * 0.5f, top = foot;
        foot[along] = lo[along];
        top[along] = hi[along];
        s.Pole(solid.turn * foot, solid.turn * top, thick * PostRound);
        return s;
    }

    int Mends(Piece p, int[] over)
    {
        int good = 0, bad = 0;
        foreach (int dot in p.covers)
        {
            if (over[dot] != 0) continue;
            if (there[dot]) good += counts[dot];
            else bad += counts[dot];
        }
        p.most = good;
        return good - bad;
    }

    static void Lay(Piece p, int[] over, int by)
    {
        foreach (int dot in p.covers) over[dot] += by;
    }

    int Fill(List<Piece> taken, int[] over, int left)
    {
        int all = 0;
        foreach (var p in pieces) p.most = int.MaxValue;
        while (true)
        {
            Piece best = null;
            float most = 0f;
            int mended = 0;
            foreach (var p in pieces)
            {
                if (p.triangles > left || p.most <= LeastDots || p.most * p.each <= most) continue;
                int mends = Mends(p, over);
                float worth = mends * p.each;
                if (mends <= LeastDots || worth <= most) continue;
                (best, most, mended) = (p, worth, mends);
            }
            if (best == null) return all;
            taken.Add(best);
            Lay(best, over, 1);
            left -= best.triangles;
            all += mended;
        }
    }

    AfarShape Chosen(int starts)
    {
        var over = new int[there.Length];
        var worth = pieces.ConvertAll(p => p.triangles <= most ? Mends(p, over) : int.MinValue);
        var order = new List<int>();
        for (int i = 0; i < pieces.Count; i++) order.Add(i);
        order.Sort((a, b) => worth[b] != worth[a] ? worth[b].CompareTo(worth[a]) : a.CompareTo(b));
        List<Piece> best = null;
        int least = int.MinValue;
        for (int k = 0; k < Mathf.Min(starts, order.Count); k++)
        {
            Array.Clear(over, 0, over.Length);
            var taken = new List<Piece> { pieces[order[k]] };
            Lay(taken[0], over, 1);
            int score = worth[order[k]] + Fill(taken, over, most - taken[0].triangles);
            for (int round = 0; round < Swaps; round++) score = Swapped(taken, over, score);
            if (score > least) (best, least) = (taken, score);
        }
        int wanted = 0;
        for (int dot = 0; dot < there.Length; dot++)
            if (there[dot]) wanted += counts[dot];
        kept = least / (float)Mathf.Max(1, wanted);
        var shape = new AfarShape(DotsAMetre);
        if (best != null) foreach (var p in best) shape.Take(p.shape);
        return shape;
    }

    int Swapped(List<Piece> taken, int[] over, int score)
    {
        for (int i = 0; i < taken.Count; i++)
        {
            var out_ = taken[i];
            Lay(out_, over, -1);
            int without = score - Mends(out_, over), used = 0;
            taken.RemoveAt(i);
            foreach (var p in taken) used += p.triangles;
            var tried = new List<Piece>();
            var on = (int[])over.Clone();
            int now = without + Fill(tried, on, most - used);
            if (now > score)
            {
                for (int k = 0; k < tried.Count; k++) taken.Insert(i + k, tried[k]);
                Array.Copy(on, over, on.Length);
                score = now;
                continue;
            }
            taken.Insert(i, out_);
            Lay(out_, over, 1);
        }
        return score;
    }
}
