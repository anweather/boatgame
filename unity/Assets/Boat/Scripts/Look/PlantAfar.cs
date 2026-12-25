using System.Collections.Generic;
using UnityEngine;

// A plant's form for farther off, made from the plant itself (450): its leaves gathered in as many heaps as the form may have leaves, each heap answered by one of its own leaves, where the heap is, grown to the heap's size, in the plant's own colours and lit as the heap is, so the outline, the gaps the light comes through and the lean stay the plant's; a crown of solid clumps is answered by fewer clumps; its trunk a three-sided stick along the real one's bend and its thickest limbs a blade each, or the wood its plain form has already (PlainWood); from Straight on its trunk is two crossed boards without the bend and the limbs are counted from there. How many leaves, how much they grow and how their colour is mended is a Recipe the ashore bench finds and PlantAfarKept keeps.
public static class PlantAfar
{
    public readonly struct Recipe
    {
        public readonly int leaves, limbs, seed;
        public readonly float grow;
        public readonly Color mend;

        public Recipe(int leaves, int limbs, int seed, float grow, Color mend)
        {
            this.leaves = leaves;
            this.limbs = limbs;
            this.seed = seed;
            this.grow = grow;
            this.mend = mend;
        }
    }

    sealed class Piece
    {
        public readonly List<int> corners = new(), tris = new();
        public bool leaf, cut, solid;
        public float area;
        public Vector3 middle, normal;
    }

    public const int PlainWood = -1, Straight = 10;
    const int ClumpSides = 6, ClumpTris = ClumpSides * 2;
    const int Straightened = 4;
    const float LeastRing = 0.004f, TrunkWaist = 0.5f, Slim = 3.5f, TowardHeap = 0.6f, SmoothLit = 0.5f, MostGrown = 9f, TowardHeapColour = 0.5f, Solid = 0.5f, FlatEnough = 0.35f, MostClumps = 0.6f, ClumpWaist = 0.32f, ClumpRagged = 0.3f, Skyward = 0.45f, IntoCrown = 0.7f, MostStretched = 1.5f;

    public static ForestShapes.Shape Of(ForestShapes.Shape whole, ForestShapes.Shape plain, Recipe r)
    {
        var made = new ForestShapes.Shape { cutSheet = whole.cutSheet };
        var under = whole.unders.Count > 0 ? whole.Unders() : null;
        var pieces = Pieces(whole);
        var leaves = pieces.FindAll(p => p.leaf && p.area > 0f);
        if (whole.Cut && leaves.Exists(p => p.cut)) leaves.RemoveAll(p => !p.cut);
        if (r.limbs == PlainWood) Kept(made, plain, under != null);
        else Wood(made, whole, pieces.FindAll(p => !p.leaf), r.limbs % Straight, r.limbs >= Straight, under != null, Middle(leaves));
        Vector3 low = Vector3.one * float.MaxValue, high = Vector3.one * float.MinValue;
        foreach (int v in whole.tris) (low, high) = (Vector3.Min(low, whole.verts[v]), Vector3.Max(high, whole.verts[v]));
        int leafFrom = made.verts.Count;
        bool clumped = Clumped(leaves);
        if (clumped) leaves.RemoveAll(p => !p.solid);
        foreach (var heap in Heaps(leaves, clumped ? Mathf.Max(1, r.leaves * 2 / ClumpTris) : r.leaves, r.seed))
        {
            int first = made.verts.Count;
            if (clumped) Clump(made, whole, under, leaves, heap, r);
            else Leaf(made, whole, under, leaves, heap, r);
            Within(made.verts, first, low, high);
        }
        AsHigh(made.verts, leafFrom, high.y);
        if (whole.Cut)
        {
            while (made.cut.Count < made.verts.Count) made.cut.Add(default);
            made.CutLast();
        }
        return made;
    }

    static void AsHigh(List<Vector3> verts, int first, float high)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        for (int i = first; i < verts.Count; i++) (lo, hi) = (Mathf.Min(lo, verts[i].y), Mathf.Max(hi, verts[i].y));
        if (hi <= lo || hi >= high) return;
        float up = Mathf.Min(MostStretched, (high - lo) / (hi - lo));
        for (int i = first; i < verts.Count; i++) verts[i] = new Vector3(verts[i].x, lo + (verts[i].y - lo) * up, verts[i].z);
    }

    static void Within(List<Vector3> verts, int first, Vector3 low, Vector3 high)
    {
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        for (int i = first; i < verts.Count; i++) (lo, hi) = (Vector3.Min(lo, verts[i]), Vector3.Max(hi, verts[i]));
        float over = Mathf.Max(1f, Mathf.Max((hi.x - lo.x) / Mathf.Max(high.x - low.x, 1e-4f), Mathf.Max((hi.y - lo.y) / Mathf.Max(high.y - low.y, 1e-4f), (hi.z - lo.z) / Mathf.Max(high.z - low.z, 1e-4f))));
        if (over > 1f)
        {
            var middle = (lo + hi) * 0.5f;
            for (int i = first; i < verts.Count; i++) verts[i] = middle + (verts[i] - middle) / over;
            (lo, hi) = (middle + (lo - middle) / over, middle + (hi - middle) / over);
        }
        static float Back(float lo, float hi, float low, float high) => Mathf.Max(0f, low - lo) - Mathf.Max(0f, hi - high);
        var back = new Vector3(Back(lo.x, hi.x, low.x, high.x), Back(lo.y, hi.y, low.y, high.y), Back(lo.z, hi.z, low.z, high.z));
        for (int i = first; i < verts.Count; i++) verts[i] += back;
    }

    static void Kept(ForestShapes.Shape into, ForestShapes.Shape plain, bool unders)
    {
        foreach (var piece in Pieces(plain))
        {
            if (piece.leaf) continue;
            var to = new Dictionary<int, int>();
            foreach (int v in piece.corners)
            {
                to[v] = into.verts.Count;
                into.verts.Add(plain.verts[v]);
                into.normals.Add(plain.normals[v]);
                into.colors.Add(plain.colors[v]);
                into.sway.Add(v < plain.sway.Count ? plain.sway[v] : Vector4.zero);
            }
            foreach (int v in piece.tris) into.tris.Add(to[v]);
        }
        if (unders) into.unders.AddRange(into.colors);
    }

    static Vector3? Middle(List<Piece> leaves)
    {
        if (leaves.Count == 0) return null;
        Vector3 sum = Vector3.zero;
        float area = 0f;
        foreach (var p in leaves)
        {
            sum += p.middle * p.area;
            area += p.area;
        }
        return sum / area;
    }

    static List<Piece> Pieces(ForestShapes.Shape s)
    {
        var top = new int[s.verts.Count];
        for (int i = 0; i < top.Length; i++) top[i] = i;
        int Root(int i)
        {
            while (top[i] != i) i = top[i] = top[top[i]];
            return i;
        }
        bool Leafy(int v) => s.Cut && s.cut[v] != Vector2.zero || v < s.sway.Count && s.sway[v].y > 0f;
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            top[Root(s.tris[t + 1])] = Root(s.tris[t]);
            top[Root(s.tris[t + 2])] = Root(s.tris[t]);
        }
        var leafy = new bool[top.Length];
        foreach (int v in s.tris) leafy[Root(v)] |= Leafy(v);
        var welded = new Dictionary<(int, int, int), int>();
        foreach (int v in s.tris)
        {
            if (leafy[Root(v)]) continue;
            var p = s.verts[v];
            var at = (Mathf.RoundToInt(p.x * 2000f), Mathf.RoundToInt(p.y * 2000f), Mathf.RoundToInt(p.z * 2000f));
            if (welded.TryGetValue(at, out int other)) top[Root(v)] = Root(other);
            else welded[at] = v;
        }
        var byRoot = new Dictionary<int, Piece>();
        var all = new List<Piece>();
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            int root = Root(s.tris[t]);
            if (!byRoot.TryGetValue(root, out var piece))
            {
                byRoot[root] = piece = new Piece { leaf = leafy[root], cut = s.Cut && s.cut[s.tris[t]] != Vector2.zero };
                all.Add(piece);
            }
            Vector3 a = s.verts[s.tris[t]], b = s.verts[s.tris[t + 1]], c = s.verts[s.tris[t + 2]];
            float area = Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            piece.area += area;
            piece.middle += (a + b + c) * (area / 3f);
            piece.normal += (s.normals[s.tris[t]] + s.normals[s.tris[t + 1]] + s.normals[s.tris[t + 2]]) * area;
            for (int k = 0; k < 3; k++) piece.tris.Add(s.tris[t + k]);
        }
        foreach (var p in all)
        {
            if (p.area > 0f) p.middle /= p.area;
            if (p.leaf && !p.cut && p.normal.magnitude < FlatEnough * 3f * p.area) (p.area, p.solid) = (p.area * Solid, true);
            foreach (int v in new SortedSet<int>(p.tris)) p.corners.Add(v);
        }
        return all;
    }

    static Vector3 Longest(ForestShapes.Shape s, Piece p, out Vector3 low, out Vector3 high)
    {
        Vector3 from = p.middle;
        (low, high) = (from, from);
        for (int round = 0; round < 3; round++)
        {
            float most = -1f;
            var seen = high;
            foreach (int v in p.corners)
            {
                float d = (s.verts[v] - from).sqrMagnitude;
                if (d > most) (most, high) = (d, s.verts[v]);
            }
            low = seen;
            from = high;
        }
        if (low.y > high.y) (low, high) = (high, low);
        return high - low;
    }

    static (Vector3 at, float round, Color colour, Vector4 sway) Ring(ForestShapes.Shape s, Piece p, Vector3 low, Vector3 way, float at, float reach)
    {
        Vector3 middle = Vector3.zero;
        Vector4 colour = Vector4.zero, sway = Vector4.zero;
        var near = new List<int>();
        float length = way.magnitude;
        for (float wide = reach; near.Count < 3 && wide < 4f; wide *= 1.6f)
        {
            near.Clear();
            foreach (int v in p.corners)
                if (Mathf.Abs(Vector3.Dot(s.verts[v] - low, way) / (length * length) - at) <= wide) near.Add(v);
        }
        foreach (int v in near)
        {
            middle += s.verts[v] / near.Count;
            colour += (Vector4)s.colors[v] / near.Count;
            if (v < s.sway.Count) sway += s.sway[v] / near.Count;
        }
        float round = 0f;
        foreach (int v in near)
        {
            var off = s.verts[v] - middle;
            round += (off - way * (Vector3.Dot(off, way) / (length * length))).magnitude / near.Count;
        }
        middle += way * (at - Vector3.Dot(middle - low, way) / (length * length));
        return (middle, Mathf.Max(round, LeastRing), colour, sway);
    }

    static void Wood(ForestShapes.Shape into, ForestShapes.Shape s, List<Piece> wood, int limbs, bool straight, bool unders, Vector3? crown)
    {
        var sticks = new List<(float seen, Piece piece, Vector3 low, Vector3 way)>();
        foreach (var p in wood)
        {
            var way = Longest(s, p, out var low, out _);
            for (int k = 0; k < Straightened && way.sqrMagnitude > 1e-8f; k++)
            {
                Vector3 foot = Ring(s, p, low, way, 0f, 0.12f).at, end = Ring(s, p, low, way, 1f, 0.12f).at;
                (low, way) = (foot, end - foot);
            }
            if (way.sqrMagnitude > 1e-8f) sticks.Add((p.area, p, low, way));
        }
        sticks.Sort((a, b) => b.seen != a.seen ? b.seen.CompareTo(a.seen) : a.low.y.CompareTo(b.low.y));
        for (int k = 0; k < sticks.Count && k <= limbs; k++)
        {
            var (_, piece, low, way) = sticks[k];
            Vector3 across = Vector3.Cross(way, Mathf.Abs(way.normalized.y) > 0.9f ? Vector3.right : Vector3.up).normalized, other = Vector3.Cross(across, way.normalized);
            if (k == 0 && straight) Crossed(into, s, piece, low, way, across, other, limbs == 0 ? crown : null);
            else if (k == 0) Trunk(into, s, piece, low, way, across, other, limbs == 0 ? crown : null);
            else Limb(into, s, piece, low, way, k % 2 == 0 ? across : other);
        }
        if (unders) into.unders.AddRange(into.colors);
    }

    static void Put(ForestShapes.Shape into, Vector3 at, Vector3 n, Color c, Vector4 sway)
    {
        into.verts.Add(at);
        into.normals.Add(n.normalized);
        into.colors.Add(c);
        into.sway.Add(sway);
    }

    static void Trunk(ForestShapes.Shape into, ForestShapes.Shape s, Piece piece, Vector3 low, Vector3 way, Vector3 across, Vector3 other, Vector3? crown)
    {
        int first = into.verts.Count;
        foreach (float t in new[] { 0f, TrunkWaist, 1f })
        {
            var ring = Ring(s, piece, low, way, t, 0.08f);
            for (int k = 0; k < 3; k++)
            {
                float a = k * 2.0944f;
                var n = across * Mathf.Cos(a) + other * Mathf.Sin(a);
                Put(into, ring.at + n * (ring.round * 1.15f), n, ring.colour, ring.sway);
            }
        }
        for (int j = 0; j < 2; j++)
            for (int k = 0; k < 3; k++)
            {
                int a = first + j * 3 + k, b = first + j * 3 + (k + 1) % 3;
                foreach (int v in new[] { a, a + 3, b, b, a + 3, b + 3 }) into.tris.Add(v);
            }
        if (crown is not { } on || Vector3.Dot(on - low - way, way) <= 0f) return;
        int top = into.verts.Count - 1, last = top - 2;
        Put(into, on, way, into.colors[top], into.sway[top]);
        for (int k = 0; k < 3; k++)
            foreach (int v in new[] { last + k, top + 1, last + (k + 1) % 3 }) into.tris.Add(v);
    }

    static void Crossed(ForestShapes.Shape into, ForestShapes.Shape s, Piece piece, Vector3 low, Vector3 way, Vector3 across, Vector3 other, Vector3? crown)
    {
        var foot = Ring(s, piece, low, way, 0.12f, 0.12f);
        var top = Ring(s, piece, low, way, 1f, 0.08f);
        if (crown is { } on && Vector3.Dot(on - low - way, way) > 0f) (top.at, top.round) = (Vector3.Lerp(top.at, on, IntoCrown), top.round * 0.7f);
        var ground = foot.at + (top.at - foot.at) * -0.14f;
        foreach (var (side, n) in new[] { (across, other), (other, across) })
        {
            int first = into.verts.Count;
            Put(into, ground - side * foot.round, n - side, foot.colour, foot.sway);
            Put(into, ground + side * foot.round, n + side, foot.colour, foot.sway);
            Put(into, top.at - side * top.round, n - side, top.colour, top.sway);
            Put(into, top.at + side * top.round, n + side, top.colour, top.sway);
            foreach (int v in new[] { 0, 2, 1, 1, 2, 3 }) into.tris.Add(first + v);
        }
    }

    static void Limb(ForestShapes.Shape into, ForestShapes.Shape s, Piece piece, Vector3 low, Vector3 way, Vector3 side)
    {
        var foot = Ring(s, piece, low, way, 0f, 0.15f);
        var end = Ring(s, piece, low, way, 1f, 0.15f);
        int first = into.verts.Count;
        var n = Vector3.Cross(side, way).normalized + Vector3.up * 0.5f;
        Put(into, foot.at - side * foot.round, n, foot.colour, foot.sway);
        Put(into, foot.at + side * foot.round, n, foot.colour, foot.sway);
        Put(into, end.at, n, end.colour, end.sway);
        foreach (int v in new[] { first, first + 1, first + 2 }) into.tris.Add(v);
    }

    static List<List<int>> Heaps(List<Piece> leaves, int most, int seed)
    {
        var heaps = new List<List<int>>();
        int count = Mathf.Min(most, leaves.Count);
        if (count == 0) return heaps;
        var middles = new List<Vector3>();
        var off = new float[leaves.Count];
        int next = (int)(Seeded.Short(seed, 0) * leaves.Count) % leaves.Count;
        System.Array.Fill(off, float.MaxValue);
        while (middles.Count < count)
        {
            middles.Add(leaves[next].middle);
            float farthest = -1f;
            int then = 0;
            for (int i = 0; i < leaves.Count; i++)
            {
                off[i] = Mathf.Min(off[i], (leaves[i].middle - middles[middles.Count - 1]).sqrMagnitude);
                if (off[i] > farthest) (farthest, then) = (off[i], i);
            }
            next = then;
        }
        for (int round = 0; round < 5; round++)
        {
            heaps.Clear();
            foreach (var _ in middles) heaps.Add(new List<int>());
            for (int i = 0; i < leaves.Count; i++)
            {
                int best = 0;
                for (int k = 1; k < middles.Count; k++)
                    if ((leaves[i].middle - middles[k]).sqrMagnitude < (leaves[i].middle - middles[best]).sqrMagnitude) best = k;
                heaps[best].Add(i);
            }
            for (int k = 0; k < middles.Count; k++)
            {
                if (heaps[k].Count == 0) continue;
                Vector3 sum = Vector3.zero;
                float area = 0f;
                foreach (int i in heaps[k])
                {
                    sum += leaves[i].middle * leaves[i].area;
                    area += leaves[i].area;
                }
                middles[k] = sum / area;
            }
        }
        heaps.RemoveAll(h => h.Count == 0);
        return heaps;
    }

    static void Leaf(ForestShapes.Shape into, ForestShapes.Shape s, List<Color> under, List<Piece> leaves, List<int> heap, Recipe r)
    {
        Vector3 middle = Vector3.zero, normal = Vector3.zero;
        float area = 0f;
        foreach (int i in heap)
        {
            middle += leaves[i].middle * leaves[i].area;
            normal += leaves[i].normal;
            area += leaves[i].area;
        }
        middle /= area;
        float pick = Seeded.Short(r.seed + 1, heap[0]) * area;
        var chosen = leaves[heap[0]];
        foreach (int i in heap)
        {
            chosen = leaves[i];
            pick -= chosen.area;
            if (pick <= 0f) break;
        }
        float grown = Mathf.Min(MostGrown, r.grow * Mathf.Sqrt(area / chosen.area));
        var at = Vector3.Lerp(chosen.middle, middle, TowardHeap);
        var n = Vector3.Lerp(chosen.normal.normalized, normal.normalized, SmoothLit);
        Vector4 colour = Vector4.zero, back = Vector4.zero, sway = Vector4.zero, all = Vector4.zero;
        foreach (int i in heap)
            foreach (int v in leaves[i].corners) all += (Vector4)s.colors[v] * (leaves[i].area / (area * leaves[i].corners.Count));
        foreach (int v in chosen.corners)
        {
            float share = 1f / chosen.corners.Count;
            colour += (Vector4)s.colors[v] * share;
            if (under != null) back += (Vector4)under[v] * share;
            if (v < s.sway.Count) sway += s.sway[v] * share;
        }
        colour += (all + colour * -1f) * TowardHeapColour;
        Color Mended(Vector4 c, float shade) => new Color(c.x * r.mend.r * shade, c.y * r.mend.g * shade, c.z * r.mend.b * shade, c.w);
        if (chosen.cut) Card(into, s, chosen, at, grown, n, Mended(colour, 1f), sway);
        else
        {
            var way = Longest(s, chosen, out var low, out _);
            float length = way.magnitude, wide = 2f * chosen.area / Mathf.Max(length, 1e-5f), longer = grown, wider = grown;
            if (length > Slim * wide)
            {
                wider = Mathf.Min(grown * grown, Mathf.Max(grown, length / (Slim * wide)));
                longer = grown * grown / wider;
            }
            way = way.normalized;
            var side = Vector3.Cross(way, n);
            side = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            Vector3 foot = at - way * (length * longer * 0.5f), end = at + way * (length * longer * 0.5f), out_ = side * (wide * wider * 0.5f);
            int first = into.verts.Count;
            Put(into, foot, n, Mended(colour, 0.85f), new Vector4(sway.x, sway.y * 0.4f, sway.z, sway.w));
            Put(into, Vector3.Lerp(foot, end, 0.48f) - out_, n - side * 0.35f, Mended(colour, 0.92f), sway);
            Put(into, end, n, Mended(colour, 1.1f), sway);
            Put(into, Vector3.Lerp(foot, end, 0.48f) + out_, n + side * 0.35f, Mended(colour, 1.08f), sway);
            foreach (int v in new[] { 0, 1, 2, 0, 2, 3 }) into.tris.Add(first + v);
        }
        if (under != null)
            for (int k = 0; k < 4; k++) into.unders.Add(chosen.cut ? into.colors[into.colors.Count - 4 + k] : Mended(back, 1f));
    }

    static bool Clumped(List<Piece> leaves)
    {
        float all = 0f, solid = 0f;
        foreach (var p in leaves)
        {
            all += p.area;
            if (p.solid) solid += p.area;
        }
        return solid > MostClumps * all;
    }

    static void Clump(ForestShapes.Shape into, ForestShapes.Shape s, List<Color> under, List<Piece> leaves, List<int> heap, Recipe r)
    {
        Vector3 low = Vector3.one * float.MaxValue, high = Vector3.one * float.MinValue;
        foreach (int i in heap)
            foreach (int v in leaves[i].corners) (low, high) = (Vector3.Min(low, s.verts[v]), Vector3.Max(high, s.verts[v]));
        Vector3 middle = (low + high) * 0.5f, half = (high - low) * (0.5f * r.grow);
        Vector4 lit = Vector4.zero, dark = Vector4.zero, back = Vector4.zero, sway = Vector4.zero;
        int above = 0, below = 0;
        foreach (int i in heap)
            foreach (int v in leaves[i].corners)
            {
                bool upper = s.normals[v].y > 0.3f;
                if (upper) (lit, above) = (lit + s.colors[v], above + 1);
                else (dark, below) = (dark + s.colors[v], below + 1);
                if (under != null) back += (Vector4)under[v];
                if (v < s.sway.Count) sway += s.sway[v];
            }
        int all = above + below;
        lit = above > 0 ? lit / above : dark / below;
        dark = below > 0 ? dark / below : lit;
        sway /= all;
        back /= all;
        Color Mended(Vector4 c) => new Color(c.x * r.mend.r, c.y * r.mend.g, c.z * r.mend.b, c.w);
        void Corner(Vector3 on, float height)
        {
            var n = new Vector3(on.x / Mathf.Max(half.x, 1e-4f), on.y / Mathf.Max(half.y, 1e-4f), on.z / Mathf.Max(half.z, 1e-4f)).normalized + Vector3.up * Skyward;
            Put(into, middle + Vector3.Scale(on, half), n, Mended(Vector4.zero + dark * (1f - height) + lit * height), sway);
            if (under != null) into.unders.Add(Mended(back));
        }
        int first = into.verts.Count;
        Corner(Vector3.up, 1f);
        Corner(Vector3.down, 0f);
        float turned = Seeded.Short(r.seed + 2, heap[0]) * 6.28f;
        for (int k = 0; k < ClumpSides; k++)
        {
            float a = turned + k * 2f * Mathf.PI / ClumpSides;
            bool lower = k % 2 == 1;
            float out_ = 1f - ClumpRagged * Seeded.Short(r.seed + 3 + k, heap[0]);
            Corner(new Vector3(Mathf.Cos(a) * out_, lower ? -ClumpWaist : ClumpWaist, Mathf.Sin(a) * out_), lower ? 0.35f : 0.75f);
        }
        for (int k = 0; k < ClumpSides; k++)
        {
            int a = first + 2 + k, b = first + 2 + (k + 1) % ClumpSides;
            foreach (int v in new[] { first, b, a, first + 1, a, b }) into.tris.Add(v);
        }
    }

    static float Part(float v) => v - Mathf.Floor(v);

    static void Card(ForestShapes.Shape into, ForestShapes.Shape s, Piece piece, Vector3 at, float grown, Vector3 n, Color colour, Vector4 sway)
    {
        Vector2 low = Vector2.one, high = Vector2.zero, mean = Vector2.zero, open = Vector2.zero;
        foreach (int v in piece.corners)
        {
            var uv = new Vector2(Part(s.cut[v].x), Part(s.cut[v].y));
            low = Vector2.Min(low, uv);
            high = Vector2.Max(high, uv);
            mean += uv / piece.corners.Count;
            open += (s.cut[v] - uv) / piece.corners.Count;
        }
        float uu = 0f, uv2 = 0f, vv = 0f;
        Vector3 middle = Vector3.zero, pu = Vector3.zero, pv = Vector3.zero;
        foreach (int v in piece.corners) middle += s.verts[v] / piece.corners.Count;
        foreach (int v in piece.corners)
        {
            float u = Part(s.cut[v].x) - mean.x, w = Part(s.cut[v].y) - mean.y;
            uu += u * u;
            uv2 += u * w;
            vv += w * w;
            pu += (s.verts[v] - middle) * u;
            pv += (s.verts[v] - middle) * w;
        }
        float over = uu * vv - uv2 * uv2;
        if (Mathf.Abs(over) < 1e-12f) return;
        Vector3 a = (pu * vv - pv * uv2) / over, b = (pv * uu - pu * uv2) / over;
        open = new Vector2(Mathf.Round(open.x), Mathf.Round(open.y));
        int first = into.verts.Count;
        while (into.cut.Count < first) into.cut.Add(default);
        var half = (high + low) * 0.5f;
        for (int k = 0; k < 4; k++)
        {
            var uv = new Vector2(k % 2 == 0 ? low.x : high.x, k < 2 ? low.y : high.y);
            Put(into, at + (a * (uv.x - half.x) + b * (uv.y - half.y)) * grown, n, colour, sway);
            into.cut.Add(uv + open);
        }
        foreach (int v in new[] { 0, 1, 3, 0, 3, 2 }) into.tris.Add(first + v);
    }
}
