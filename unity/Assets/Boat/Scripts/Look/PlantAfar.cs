using System.Collections.Generic;
using UnityEngine;

// A plant's form for farther off, made from the plant itself (450): its leaves gathered in as many heaps as the form may have leaves, each heap answered by one of its own leaves, where the heap is, grown to the heap's size, in the plant's own colours and lit as the heap is, so the outline, the gaps the light comes through and the lean stay the plant's; a crown of solid clumps is answered by fewer clumps; its trunk a three-sided stick along the real one's bend and its thickest limbs a blade each, or the wood its plain form has already (PlainWood); from Straight on its trunk is two crossed boards without the bend and the limbs are counted from there. How many leaves, how much they grow and how their colour is mended is a Recipe the ashore bench finds and PlantAfarKept keeps.
public static partial class PlantAfar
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
    const float LeastRing = 0.004f, TrunkWaist = 0.5f, Slim = 3.5f, TowardHeap = 0.6f, SmoothLit = 0.5f, MostGrown = 9f, TowardHeapColour = 0.5f, Solid = 0.5f, FlatEnough = 0.35f, MostClumps = 0.6f, ClumpWaist = 0.32f, ClumpRagged = 0.3f, Skyward = 0.45f, IntoCrown = 0.7f, MostStretched = 1.5f, FullPicture = 0.2f, EmptyEdge = 0.09f;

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

    static void Put(ForestShapes.Shape into, Vector3 at, Vector3 n, Color c, Vector4 sway)
    {
        into.verts.Add(at);
        into.normals.Add(n.normalized);
        into.colors.Add(c);
        into.sway.Add(sway);
    }

    const int Rounds = 5;

    static List<List<int>> Heaps(List<Piece> leaves, int most, int seed)
    {
        var heaps = new List<List<int>>();
        int count = Mathf.Min(most, leaves.Count);
        if (count == 0) return heaps;
        var middles = Apart(leaves, count, seed);
        for (int round = 0; round < Rounds; round++)
        {
            heaps.Clear();
            foreach (var _ in middles) heaps.Add(new List<int>());
            for (int i = 0; i < leaves.Count; i++) heaps[Nearest(middles, leaves[i].middle)].Add(i);
            for (int k = 0; k < middles.Count; k++)
                if (heaps[k].Count > 0) middles[k] = Middle(heaps[k].ConvertAll(i => leaves[i])).Value;
        }
        heaps.RemoveAll(h => h.Count == 0);
        return heaps;
    }

    static List<Vector3> Apart(List<Piece> leaves, int count, int seed)
    {
        var middles = new List<Vector3>();
        var off = new float[leaves.Count];
        System.Array.Fill(off, float.MaxValue);
        int next = (int)(Seeded.Short(seed, 0) * leaves.Count) % leaves.Count;
        while (middles.Count < count)
        {
            var middle = leaves[next].middle;
            middles.Add(middle);
            for (int i = 0; i < leaves.Count; i++) off[i] = Mathf.Min(off[i], (leaves[i].middle - middle).sqrMagnitude);
            next = 0;
            for (int i = 1; i < leaves.Count; i++)
                if (off[i] > off[next]) next = i;
        }
        return middles;
    }

    static int Nearest(List<Vector3> middles, Vector3 at)
    {
        int best = 0;
        for (int k = 1; k < middles.Count; k++)
            if ((at - middles[k]).sqrMagnitude < (at - middles[best]).sqrMagnitude) best = k;
        return best;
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
        if (high.x - low.x > FullPicture) (low.x, high.x) = (Mathf.Lerp(low.x, high.x, EmptyEdge), Mathf.Lerp(high.x, low.x, EmptyEdge));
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
