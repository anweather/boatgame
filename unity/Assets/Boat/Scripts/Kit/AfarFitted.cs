using System;
using System.Collections.Generic;
using UnityEngine;

// The shape a city's building is given from far off (#477): of many pieces it could be made of, shells of all of it, of one look or of a slice (AfarProfile), and its own posts and slabs, the few that together keep its outline from all round for no more triangles than it may have (Most), taken one at a time, each the one that mends the outline most.
public sealed class AfarFitted
{
    public const int Most = 66, OpenMost = 6000;
    public const float DotsAMetre = 2.5f;
    const int Dots = 44, QuickStarts = 3, SlowStarts = 16, Solids = 28, LeastDots = 3, Swaps = 3;
    const float Enough = 0.9f, Open = 0.8f, OpenLong = 35f, LeastArea = 0.02f, Post = 0.3f, PostRound = 1.15f, Longest = 1.2f, OpenLongest = 0.9f, Dear = 0.35f;

    static readonly (float round, float up, int counts)[] looks = { (0f, 1f, 3), (90f, 1f, 3), (45f, 1f, 2), (135f, 1f, 2), (30f, 35f, 1), (300f, 35f, 1) };
    static readonly int[] quick = { 5, 8, 10, 12, 15 }, slow = { 3, 4, 6, 7, 9, 11, 13, 14, 16, 17 };

    sealed class Piece
    {
        public AfarProfile profile;
        public AfarShape own;
        public int[] rings;
        public int at, words, first, triangles, most;
        public bool eight;
        public float each;

        public AfarShape Shape => own ??= profile.Shell(rings, eight, DotsAMetre);
    }

    readonly AfarRoom room;
    readonly AfarWhole whole;
    readonly KitRecipe recipe;
    readonly int most;
    readonly AfarView[] views;
    readonly int[] first, counts;
    readonly uint[] there, covered;
    readonly List<Piece> pieces = new();
    float kept;

    AfarFitted(KitRecipe recipe, AfarWhole whole, int most, AfarRoom room)
    {
        (this.recipe, this.whole, this.most, this.room) = (recipe, whole, most, room);
        room.Clear();
        first = new int[looks.Length + 1];
        views = Array.ConvertAll(looks, l => whole.From(AfarLight.Way(l.round, l.up), Dots, room));
        for (int k = 0; k < views.Length; k++) first[k + 1] = first[k] + AfarDots.Words(views[k].Count) * AfarDots.Word;
        int words = first[^1] / AfarDots.Word;
        there = new uint[words];
        covered = new uint[words];
        counts = new int[words];
        for (int k = 0; k < views.Length; k++)
        {
            for (int w = first[k] / AfarDots.Word; w < first[k + 1] / AfarDots.Word; w++) counts[w] = looks[k].counts;
            for (int dot = first[k], i = 0; i < views[k].Count; dot++, i++)
                if (views[k].hit[i] != AfarView.Nothing) AfarDots.Lay(there, dot, dot);
        }
    }

    public static AfarShape Of(KitRecipe recipe, AfarWhole whole, int most = Most, AfarRoom room = null)
    {
        var f = new AfarFitted(recipe, whole, most, room ?? new AfarRoom());
        var shape = f.Fitted();
        var size = whole.hi - whole.lo;
        if (f.kept >= Open || Mathf.Max(size.x, Mathf.Max(size.y, size.z)) < OpenLong) return shape;
        var every = new AfarShape(DotsAMetre);
        foreach (var s in recipe.near)
            if (Longer(s, OpenLongest)) every.Take(Own(s));
        return every.Triangles > shape.Triangles && every.Triangles <= OpenMost ? every : shape;
    }

    AfarShape Fitted()
    {
        Shells(quick, false);
        Own();
        var shape = Chosen(QuickStarts);
        if (kept >= Enough) return shape;
        Shells(slow, true);
        return Chosen(SlowStarts);
    }

    void Offer(AfarProfile profile, int bands, bool eight)
    {
        var rings = profile.Try(bands, eight, room);
        if (Weighed() is { } piece) (piece.profile, piece.rings, piece.eight) = (profile, rings, eight);
    }

    void Offer(AfarShape shape)
    {
        room.Take(new AfarSolid(shape));
        if (Weighed() is { } piece) piece.own = shape;
    }

    Piece Weighed()
    {
        if (room.Triangles == 0 || room.Triangles > most) return null;
        Array.Clear(covered, 0, covered.Length);
        for (int k = 0; k < views.Length; k++) views[k].Covers(room, first[k], covered);
        int good = 0, all = 0, from = covered.Length, to = 0;
        for (int w = 0; w < covered.Length; w++)
        {
            if (covered[w] == 0u) continue;
            (from, to) = (Math.Min(from, w), w + 1);
            all += AfarDots.Many(covered[w]) * counts[w];
            good += AfarDots.Many(covered[w] & there[w]) * counts[w];
        }
        if (2 * good - all <= LeastDots) return null;
        var piece = new Piece { first = from, at = room.Keep(covered, from, to - from), words = to - from, triangles = room.Triangles, each = 1f / Mathf.Pow(room.Triangles, Dear) };
        pieces.Add(piece);
        return piece;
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
        var levels = room.levels.Of(whole.solid, triangles);
        foreach (var p in levels.Within(true, 0, again ? 0 : AfarProfile.Bins))
        {
            foreach (int bands in every ? new[] { 1, 2, 3, 4, 5, 6, 7 } : new[] { 1, 2, 3, 5 }) Offer(p, bands, false);
            foreach (int bands in new[] { 1, 2, 3 }) Offer(p, bands, true);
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
        foreach (int bands in new[] { 1, 2, 3 }) Offer(p, bands, false);
        if (every || again) Offer(p, 2, true);
        if (again) Offer(p, 3, true);
    }

    static float Large(KitSolid s)
    {
        float x = Mathf.Abs(s.size.x), y = Mathf.Abs(s.size.y), z = Mathf.Abs(s.size.z);
        return Mathf.Max(x * y, Mathf.Max(y * z, x * z));
    }

    static bool Longer(KitSolid s, float than) => Mathf.Max(Mathf.Abs(s.size.x), Mathf.Max(Mathf.Abs(s.size.y), Mathf.Abs(s.size.z))) > than;

    void Own()
    {
        var own = recipe.near.FindAll(s => Longer(s, Longest));
        own.Sort((a, b) => Large(b).CompareTo(Large(a)));
        for (int i = 0; i < Mathf.Min(Solids, own.Count); i++) Offer(Own(own[i]));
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

    int Mends(Piece p, uint[] over)
    {
        int good = 0, bad = 0;
        var covers = room.covers;
        for (int i = p.at, w = p.first; i < p.at + p.words; i++, w++)
        {
            uint open = covers[i] & ~over[w];
            if (open == 0u) continue;
            good += AfarDots.Many(open & there[w]) * counts[w];
            bad += AfarDots.Many(open & ~there[w]) * counts[w];
        }
        p.most = good;
        return good - bad;
    }

    void Lay(Piece p, uint[] over)
    {
        var covers = room.covers;
        for (int i = 0; i < p.words; i++) over[p.first + i] |= covers[p.at + i];
    }

    void Laid(List<Piece> taken, uint[] over)
    {
        Array.Clear(over, 0, over.Length);
        foreach (var p in taken) Lay(p, over);
    }

    int Fill(List<Piece> taken, uint[] over, int left)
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
            Lay(best, over);
            left -= best.triangles;
            all += mended;
        }
    }

    AfarShape Chosen(int starts)
    {
        var over = new uint[there.Length];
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
            Lay(taken[0], over);
            int score = worth[order[k]] + Fill(taken, over, most - taken[0].triangles);
            for (int round = 0; round < Swaps; round++) score = Swapped(taken, over, score);
            if (score > least) (best, least) = (taken, score);
        }
        int wanted = 0;
        for (int w = 0; w < there.Length; w++) wanted += AfarDots.Many(there[w]) * counts[w];
        kept = least / (float)Mathf.Max(1, wanted);
        var shape = new AfarShape(DotsAMetre);
        if (best != null) foreach (var p in best) shape.Take(p.Shape);
        return shape;
    }

    int Swapped(List<Piece> taken, uint[] over, int score)
    {
        for (int i = 0; i < taken.Count; i++)
        {
            var out_ = taken[i];
            taken.RemoveAt(i);
            Laid(taken, over);
            int without = score - Mends(out_, over), used = 0;
            foreach (var p in taken) used += p.triangles;
            var tried = new List<Piece>();
            int now = without + Fill(tried, over, most - used);
            if (now > score)
            {
                for (int k = 0; k < tried.Count; k++) taken.Insert(i + k, tried[k]);
                score = now;
                continue;
            }
            taken.Insert(i, out_);
        }
        return score;
    }
}
