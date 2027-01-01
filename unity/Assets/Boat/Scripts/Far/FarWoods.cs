using System.Collections.Generic;
using UnityEngine;

// What stands on an island far off, each a thing by itself (#1709): a tree a small crown over its own shade, where one height a point made of a wood one smooth blanket; a village's roofs. They are laid past the grid's own points in its far shape, so what reads the grid reads it as before, and are one draw with it. Each tree and each great stone has a moment of its own at which it goes, after the ground, when the island itself takes the far shape's place (goesAt, how much is left then, 657), so that none stands see-through against the sky while one sails half a kilometre.
public static class FarWoods
{
    public const int Sides = 5, FewSides = 4;
    public const float FewUnder = 3f, PalmDip = 1.9f, Lean = 1.3f;
    public const float StemsFrom = 5f, StemHalf = 0.65f, StemStout = 26f, StemWide = 3f, Fuller = 1.16f, ShoulderWide = 0.8f, ShoulderDown = 0.3f, StemInto = 0.4f, IntoCrown = 0.4f, HeapFuller = 1.2f, HeapOver = 0.62f, PeakFuller = 1.45f, PeakAside = 0.2f, HeapTopLit = 1.22f, HeapRimLit = 0.8f, ShownUnder = 1.5f, StoneLean = 2.4f, GoesLast = 0.02f, GoesFirst = 0.75f, FrondsRise = 0.6f, FrondsHang = 1.5f;
    const int HeapSides = 3;
    public static readonly Color Bark = new(0.11f, 0.075f, 0.05f);
    public const float TopLit = 1.16f, RimLit = 0.86f, OwnTone = 0.16f, WallTone = 0.55f;

    static float Hash(float x, float z, int salt)
    {
        unchecked
        {
            uint h = (uint)Mathf.FloorToInt(x * 8f) * 374761393u + (uint)Mathf.FloorToInt(z * 8f) * 668265263u + (uint)salt * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777215f;
        }
    }

    public static float[] Cover(List<ForestFar.Top> tops, int n, float step, float half)
    {
        var open = new float[n * n];
        for (int k = 0; k < open.Length; k++) open[k] = 1f;
        foreach (var t in tops)
        {
            float x = (t.tip.x + half) / step, z = (t.tip.z + half) / step, reach = t.crown / step + 0.5f, most = Mathf.Min(1f, Mathf.PI * t.crown * t.crown / (step * step));
            for (int j = Mathf.Max(0, Mathf.CeilToInt(z - reach)); j <= Mathf.Min(n - 1, Mathf.FloorToInt(z + reach)); j++)
                for (int i = Mathf.Max(0, Mathf.CeilToInt(x - reach)); i <= Mathf.Min(n - 1, Mathf.FloorToInt(x + reach)); i++)
                {
                    float d = Mathf.Sqrt((i - x) * (i - x) + (j - z) * (j - z)) / reach;
                    open[j * n + i] *= 1f - most * Mathf.Clamp01(1.5f * (1f - d));
                }
        }
        for (int k = 0; k < open.Length; k++) open[k] = 1f - open[k];
        return open;
    }

    sealed class Made
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Color> colors = new();
        public readonly List<int> tris = new(), crownOf = new();
        public readonly List<float> goesAt = new();
        public readonly List<int> heaps = new();
        public int tree = -1;
        public float goes;

        public int Put(Vector3 at, Vector3 normal, Color colour)
        {
            verts.Add(at);
            normals.Add(normal);
            colour.a = 1f;
            colors.Add(colour);
            crownOf.Add(tree);
            goesAt.Add(goes);
            return verts.Count - 1;
        }

        public void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color colour)
        {
            var normal = Vector3.Cross(b - a, c - a).normalized;
            int from = Put(a, normal, colour);
            Put(b, normal, colour);
            Put(c, normal, colour);
            if (d == a) tris.AddRange(new[] { from, from + 1, from + 2 });
            else
            {
                Put(d, normal, colour);
                tris.AddRange(new[] { from, from + 1, from + 2, from, from + 2, from + 3 });
            }
        }
    }

    static void Crown(Made into, ForestFar.Top t)
    {
        int sides = t.crown < FewUnder ? FewSides : Sides;
        float own = 1f + OwnTone * (2f * Hash(t.tip.x, t.tip.z, 1) - 1f), turn = Hash(t.tip.x, t.tip.z, 2) * 2f * Mathf.PI;
        var peak = TrueSize.On ? t.tip + new Vector3(Hash(t.tip.x, t.tip.z, 21) - 0.5f, 0f, Hash(t.tip.x, t.tip.z, 22) - 0.5f) * (t.crown * 0.7f) : t.tip;
        int top = into.Put(peak, Vector3.up, t.leaf * (TopLit * own));
        for (int k = 0; k < sides; k++)
        {
            float a = turn - 2f * Mathf.PI * k / sides, own_ = Hash(t.tip.x, t.tip.z, 3 + k), wide = t.crown * Fuller * (TrueSize.On ? 0.6f + 0.75f * own_ : 0.85f + 0.3f * own_), dip = t.dip * (TrueSize.On ? 0.55f + 0.8f * Hash(t.tip.x, t.tip.z, 12 + k) : 1f);
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            if (t.palm) (wide, dip) = (t.crown * (0.7f + 0.5f * own_), t.dip * (k % 2 == 0 ? -FrondsRise : FrondsHang) + Hash(t.tip.x, t.tip.z, 12 + k));
            into.Put(t.tip + out_ * wide + Vector3.down * dip, (out_ * Lean + Vector3.up).normalized, t.leaf * (RimLit * own));
        }
        if (!t.round)
        {
            for (int k = 0; k < sides; k++) into.tris.AddRange(new[] { top, top + 1 + k, top + 1 + (k + 1) % sides });
            return;
        }
        int under = top + 1 + sides;
        for (int k = 0; k < sides; k++)
        {
            var rim = into.verts[top + 1 + k];
            var over = into.normals[top + 1 + k];
            var middle = t.tip + Vector3.down * t.dip;
            into.verts[top + 1 + k] = Vector3.Lerp(middle, rim, ShoulderWide) + Vector3.up * (t.dip * (1f - ShoulderDown));
            into.normals[top + 1 + k] = (over + Vector3.up).normalized;
            into.colors[top + 1 + k] = Color.Lerp(into.colors[top], into.colors[top + 1 + k], 0.5f);
            into.Put(rim, over, t.leaf * (RimLit * own));
        }
        for (int k = 0; k < sides; k++)
        {
            int next = (k + 1) % sides;
            into.tris.AddRange(new[] { top, top + 1 + k, top + 1 + next, top + 1 + k, under + k, under + next, top + 1 + k, under + next, top + 1 + next });
        }
    }

    static void Heap(Made into, ForestFar.Top t, IslandSeen.Heap h, bool round)
    {
        float own = 1f + OwnTone * (2f * Hash(h.top.x, h.top.z, 1) - 1f), turn = Hash(h.top.x, h.top.z, 2) * 2f * Mathf.PI;
        float Of(int salt) => Hash(h.top.x, h.top.z, salt);
        int first = into.verts.Count, over = round ? HeapSides : 1, from = into.tris.Count;
        var middle = Vector3.zero;
        for (int k = 0; h.corners != null && k < h.corners.Length; k++) middle += h.corners[k] / h.corners.Length;
        void Own(int k, float lean, float lit)
        {
            var out_ = h.corners[k] - middle;
            out_.y = 0f;
            into.Put(h.corners[k], (out_.normalized * lean + Vector3.up).normalized, t.leaf * (lit * own));
        }
        void Corner(int k, float turned, float wide, float dip, float lean, float lit)
        {
            if (h.corners != null)
            {
                Own(k, lean, lit);
                return;
            }
            float a = turn - Mathf.PI * (turned + 0.5f * (Of(30 + k) - 0.5f)) / HeapSides;
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            into.Put(h.top + out_ * (h.half * wide * (0.75f + 0.5f * Of(3 + k))) + Vector3.down * (h.deep * dip), (out_ * (t.stone ? lean * StoneLean : lean) + Vector3.up).normalized, t.leaf * (lit * own));
        }
        for (int k = 0; k < over; k++) Corner(k, 2f * k, round ? HeapOver : PeakAside, round ? 0.3f * Of(12 + k) : 0f, round ? 0.5f * Lean : 0f, HeapTopLit);
        for (int k = over; k < over + HeapSides; k++) Corner(k, 2f * (k - over) + 1f, round ? HeapFuller : PeakFuller, 0.6f + 0.5f * Of(12 + k), Lean, HeapRimLit);
        if (round) into.tris.AddRange(new[] { first, first + 1, first + 2 });
        for (int k = 0; k < HeapSides; k++)
        {
            int next = (k + 1) % HeapSides, rim = first + over + k, on = first + over + next;
            if (round) into.tris.AddRange(new[] { first + k, rim, first + next, first + next, rim, on });
            else into.tris.AddRange(new[] { first, rim, on });
        }
        if (t.shut) into.tris.AddRange(new[] { first + over + 2, first + over + 1, first + over });
        into.heaps.AddRange(new[] { from, into.tris.Count, first, over });
    }

    static float Under(ForestFar.Top t)
    {
        float under = float.MaxValue;
        foreach (var h in t.heaps) under = Mathf.Min(under, h.top.y - h.deep * (1f - IntoCrown));
        return t.tip.y - under;
    }

    static void Stem(Made into, Vector3 tip, float dip, float tall, float half, bool bothSides, Color bark)
    {
        var out_ = new Vector2(tip.x, tip.z).normalized;
        var side = new Vector3(-out_.y, 0f, out_.x) * half;
        int from = into.Put(tip + Vector3.down * dip, Vector3.up, bark);
        into.Put(tip + Vector3.down * tall + side, Vector3.up, bark);
        into.Put(tip + Vector3.down * tall - side, Vector3.up, bark);
        into.tris.AddRange(new[] { from, from + 1, from + 2 });
        if (bothSides) into.tris.AddRange(new[] { from, from + 2, from + 1 });
    }

    static void Roof(Made into, IslandSeen.Roof r)
    {
        Vector3 along = new(Mathf.Sin(r.turn), 0f, Mathf.Cos(r.turn)), across = new(along.z, 0f, -along.x), foot = new(r.at.x, r.foot, r.at.y), eaves = Vector3.up * (r.eaves - r.foot), ridge = Vector3.up * (r.top - r.foot);
        Vector3 l = along * (r.deep * 0.5f), w = across * (r.wide * 0.5f);
        var wall = r.colour * WallTone;
        into.Face(foot + eaves - w - l, foot + eaves - w + l, foot + ridge + l * 0.8f, foot + ridge - l * 0.8f, r.colour);
        into.Face(foot + eaves + w + l, foot + eaves + w - l, foot + ridge - l * 0.8f, foot + ridge + l * 0.8f, r.colour);
        into.Face(foot + eaves + w - l, foot + eaves - w - l, foot + ridge - l * 0.8f, foot + eaves + w - l, r.colour * 0.85f);
        into.Face(foot + eaves - w + l, foot + eaves + w + l, foot + ridge + l * 0.8f, foot + eaves - w + l, r.colour * 0.85f);
        (l, w) = (l * 0.86f, w * 0.86f);
        foreach (var (a, b) in new[] { (-w - l, -w + l), (-w + l, w + l), (w + l, w - l), (w - l, -w - l) }) into.Face(foot + a, foot + b, foot + eaves + b, foot + eaves + a, wall);
    }

    public static void Stand(ForestFar.Shape on, List<ForestFar.Top> tops, List<IslandSeen.Roof> roofs)
    {
        var made = new Made();
        for (int k = 0; k < tops.Count; k++)
        {
            var t = tops[k];
            made.tree = t.stone ? -1 : k;
            made.goes = Mathf.Lerp(GoesLast, GoesFirst, Hash(t.tip.x, t.tip.z, 41));
            if (t.heaps == null) Crown(made, t);
            else
                for (int h = 0; h < t.heaps.Length; h++) Heap(made, t, t.heaps[h], t.round && (h == 0 || h < t.heaps.Length - 1));
            made.tree = -1;
            if (t.stone) continue;
            if (t.heaps == null ? t.stem > StemsFrom : t.stem - Under(t) > ShownUnder) Stem(made, t.tip, t.heaps == null ? t.dip * StemInto : Under(t), t.stem, t.shut ? StemHalf * Mathf.Max(1f, t.stem / StemStout) : StemHalf, t.heaps == null || t.shut, t.bark.a > 0f ? t.bark : Bark);
        }
        made.goes = 0f;
        foreach (var r in roofs)
            if (r.deep > 0f) Roof(made, r);
            else if (r.wide > StemWide) Crown(made, new ForestFar.Top { tip = new Vector3(r.at.x, r.top, r.at.y), crown = r.wide * 0.5f, dip = r.top - r.eaves, leaf = r.colour });
            else Stem(made, new Vector3(r.at.x, r.top, r.at.y), 0f, r.top - r.foot, r.wide, true, Bark);
        int grid = on.verts.Length, tris = on.tris.Length;
        on.standing = made.verts.Count;
        on.heaps = made.heaps.ToArray();
        for (int k = 0; k < on.heaps.Length; k += 4) (on.heaps[k], on.heaps[k + 1], on.heaps[k + 2]) = (on.heaps[k] + tris, on.heaps[k + 1] + tris, on.heaps[k + 2] + grid);
        on.crownOf = made.crownOf.ToArray();
        on.goesAt = made.goesAt.ToArray();
        var (verts, normals, colors) = (new Vector3[grid + on.standing], new Vector3[grid + on.standing], new Color[grid + on.standing]);
        for (int k = 0; k < verts.Length; k++)
        {
            verts[k] = k < grid ? on.verts[k] : made.verts[k - grid];
            normals[k] = k < grid ? on.normals[k] : made.normals[k - grid];
            colors[k] = k < grid ? on.colors[k] : made.colors[k - grid];
            on.highest = Mathf.Max(on.highest, verts[k].y);
        }
        on.things = new int[made.tris.Count];
        for (int k = 0; k < on.things.Length; k++) on.things[k] = grid + made.tris[k];
        var all = new int[tris + on.things.Length];
        for (int k = 0; k < all.Length; k++) all[k] = k < tris ? on.tris[k] : on.things[k - tris];
        (on.verts, on.normals, on.colors, on.tris) = (verts, normals, colors, all);
    }
}
