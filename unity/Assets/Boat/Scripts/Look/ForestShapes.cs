using System.Collections.Generic;
using UnityEngine;

// The forest island's trees as shapes (B150, B213), from numbers: a timber tree (a straight grey trunk whose foot flares into six root ridges running into the ground, L12, where five flat fins stood like a tripod's legs, and a high dark crown of many rough leaf clumps over a few limbs, L12, where eight smooth heaps read as blobs), a resin tree (a thick gnarled trunk scored with glossy amber resin, a wide low crown), a windfall (a fallen trunk, mossy on top, with its root plate), a pine (a tall bare reddish trunk, a high flat crown of dark needles), a spruce (close tiers of blue-green branches to the ground), an aspen (a slender pale trunk with dark marks, a light green crown of small leaves) and the growth under them (a bush, a fern's arching fronds, a young spruce), each whole for near and plain for far; and where each of ForestTrees' trees stands as a turn, a place and a size. Colours in the vertices (a: how glossy). Plain arithmetic for the core; Islands makes the meshes and draws them many at a time.
public static partial class ForestShapes
{
    public const float TimberHeight = 30f, TimberGirth = 3.1f, ResinHeight = 18f, ResinGirth = 4.9f, CrownFrom = 0.6f, ResinCrownFrom = 0.5f, RootPlate = 1.6f;
    public static readonly Color Bark = new(0.13f, 0.13f, 0.12f, 0f), BarkFoot = new(0.055f, 0.055f, 0.045f, 0f), Lichen = new(0.21f, 0.22f, 0.18f, 0f);
    public static readonly Color Leaves = new(0.016f, 0.038f, 0.013f, 0f), LeavesLit = new(0.035f, 0.068f, 0.022f, 0f), ResinBark = new(0.11f, 0.085f, 0.06f, 0f), Amber = new(0.62f, 0.34f, 0.05f, 0.85f);
    public static readonly Color Moss = new(0.08f, 0.13f, 0.04f, 0f), Earth = new(0.12f, 0.09f, 0.06f, 0f);
    public const float PineHeight = 26f, PineGirth = 2.2f, PineCrownFrom = 0.68f, SpruceHeight = 20f, SpruceGirth = 1.6f, AspenHeight = 15f, AspenGirth = 1.1f, AspenCrownFrom = 0.45f;
    public const float SaplingHeight = 4f;
    public static readonly Color PineBark = new(0.16f, 0.1f, 0.07f, 0f), PineNeedles = new(0.018f, 0.04f, 0.022f, 0f), PineNeedlesLit = new(0.04f, 0.07f, 0.035f, 0f);
    public static readonly Color SpruceNeedles = new(0.012f, 0.03f, 0.032f, 0f), SpruceNeedlesLit = new(0.03f, 0.06f, 0.065f, 0f);
    public static readonly Color AspenBark = new(0.5f, 0.5f, 0.44f, 0f), AspenScar = new(0.08f, 0.08f, 0.07f, 0f), AspenLeaves = new(0.07f, 0.13f, 0.025f, 0f), AspenLeavesLit = new(0.14f, 0.22f, 0.04f, 0f);
    public const float BushHeight = 1.4f, FernHeight = 0.8f;
    public static readonly Color Undergrowth = new(0.025f, 0.055f, 0.016f, 0f), UndergrowthLit = new(0.06f, 0.11f, 0.03f, 0f), Frond = new(0.05f, 0.11f, 0.025f, 0f), FrondLit = new(0.1f, 0.19f, 0.04f, 0f);

    public sealed class Shape
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Color> colors = new();
        public readonly List<int> tris = new();
        public readonly List<Vector4> sway = new();
        public readonly List<Color> unders = new();
        public readonly List<Vector2> cut = new();
        public readonly List<float> grew = new();
        public int cutSheet, cutFrom = -1;

        public bool Cut => cut.Count > 0;

        public int CutFrom => cutFrom >= 0 ? cutFrom : Cut ? 0 : tris.Count;

        public List<Vector4> Second()
        {
            var second = Unders().ConvertAll(c => (Vector4)c);
            for (int i = 0; i < cut.Count; i++)
                if (cut[i] != Vector2.zero) second[i] = new Vector4(cut[i].x, cut[i].y, i < grew.Count ? grew[i] : 0f, 0f);
            return second;
        }

        public void CutLast()
        {
            if (!Cut) return;
            while (cut.Count < verts.Count) cut.Add(default);
            var leaves = new List<int>();
            int kept = 0;
            for (int i = 0; i < tris.Count; i += 3)
            {
                bool leaf = cut[tris[i]] != Vector2.zero;
                for (int k = 0; k < 3; k++)
                    if (leaf) leaves.Add(tris[i + k]);
                    else tris[kept++] = tris[i + k];
            }
            tris.RemoveRange(kept, tris.Count - kept);
            cutFrom = kept;
            tris.AddRange(leaves);
        }

        public int Tris => tris.Count / 3;

        public Shape NothingUnder(float height)
        {
            int cutAt = CutFrom, kept = 0, wood = 0;
            for (int i = 0; i < tris.Count; i += 3)
            {
                if (Mathf.Min(verts[tris[i]].y, Mathf.Min(verts[tris[i + 1]].y, verts[tris[i + 2]].y)) < height) continue;
                for (int k = 0; k < 3; k++) tris[kept++] = tris[i + k];
                if (i < cutAt) wood = kept;
            }
            tris.RemoveRange(kept, tris.Count - kept);
            if (cutFrom >= 0) cutFrom = wood;
            return this;
        }

        static float Light(Color c) => 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;

        public void UnderFrom(int from, Color under)
        {
            while (unders.Count < from && unders.Count < colors.Count) unders.Add(colors[unders.Count]);
            float whole = 0f;
            for (int i = from; i < colors.Count; i++) whole += Light(colors[i]) / (colors.Count - from);
            while (unders.Count < verts.Count)
            {
                float by = whole > 1e-5f && unders.Count < colors.Count ? Mathf.Clamp(Light(colors[unders.Count]) / whole, 0.62f, 1.3f) : 1f;
                if (unders.Count == from) by = 1f;
                unders.Add(new Color(under.r * by, under.g * by, under.b * by, under.a));
            }
        }

        public List<Color> Unders()
        {
            var u = new List<Color>(unders.Count > colors.Count ? unders.GetRange(0, colors.Count) : unders);
            while (u.Count < colors.Count) u.Add(colors[u.Count]);
            return u;
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, Color col)
        {
            int k = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
            for (int i = 0; i < 4; i++) { normals.Add(n); colors.Add(col); }
            tris.Add(k); tris.Add(k + 1); tris.Add(k + 2);
            tris.Add(k); tris.Add(k + 2); tris.Add(k + 3);
        }
    }

    public static Shape Timber(bool whole)
    {
        var s = new Shape();
        int sides = whole ? 24 : 5;
        float crown = TimberHeight * CrownFrom, r = TimberGirth / (2f * Mathf.PI);
        float[] rings = whole ? new[] { -0.6f, 0f, 0.25f, 0.6f, 1.1f, 1.8f, 2.6f, 6f, 11f, 16f, crown, crown + 3f } : new[] { 0f, 8f, crown + 3f };
        float Plain(float y) => r * (1f - 0.4f * y / TimberHeight) * (y < 2.5f ? 1f + 0.5f * Mathf.Pow(Mathf.Clamp01(1f - y / 2.5f), 2f) : 1f);
        if (whole) Trunk(s, sides, rings, (y, a) => Plain(y) + RootFlare(y, a, r), y => Vector2.zero, (y, a) => TrunkColour(y, a, 11), 3);
        else Trunk(s, sides, rings, y => Plain(y), y => Vector2.zero, (y, a) => TrunkColour(y, a, 11), 3);
        int leaves = s.verts.Count;
        if (whole) Leafy(s, 21, crown, TimberHeight, 18, 5.6f, 5.1f, Leaves, LeavesLit, 0.62f, 0.28f);
        else Crown(s, 21, crown, TimberHeight, 4, 6.8f, 4.4f, 5, 3);
        Fit(s, TimberHeight);
        Sways(s, leaves, TimberHeight);
        return s;
    }

    public static Shape Resin(bool whole)
    {
        var s = new Shape();
        int sides = whole ? 9 : 5;
        float crown = ResinHeight * ResinCrownFrom, r = ResinGirth / (2f * Mathf.PI);
        var rings = new List<float>();
        int steps = whole ? 9 : 3;
        for (int i = 0; i <= steps; i++) rings.Add((crown + 2f) * i / steps);
        Trunk(s, sides, rings.ToArray(), y => r * (1f - 0.25f * y / ResinHeight) * (1f + 0.25f * Mathf.Sin(y * 1.3f)), y => new Vector2(0.7f * Mathf.Sin(y * 0.33f), 0.5f * Mathf.Sin(y * 0.27f + 1f)), (y, a) => ResinColour(y, a), whole ? 2 : 1);
        int leaves = s.verts.Count;
        if (whole) Leafy(s, 37, crown, ResinHeight, 16, 5.4f, 6f, Leaves, LeavesLit, 0.62f, 0.32f);
        else Crown(s, 37, crown, ResinHeight, 4, 6.6f, 6f, 5, 3);
        Fit(s, ResinHeight);
        Sways(s, leaves, ResinHeight);
        return s;
    }

    public static Shape Log(bool whole)
    {
        var s = new Shape();
        int sides = whole ? 8 : 5;
        for (int i = 0; i < sides; i++)
        {
            float a0 = 2f * Mathf.PI * i / sides, a1 = 2f * Mathf.PI * (i + 1) / sides;
            var n0 = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f);
            var n1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f);
            var mid = (n0 + n1).normalized;
            var col = mid.y > 0.4f ? Color.Lerp(Bark, Moss, 0.7f) : Color.Lerp(Bark, BarkFoot, 0.5f);
            s.Quad(n0, n0 + Vector3.forward, n1 + Vector3.forward, n1, mid, col);
        }
        for (int i = 0; i < sides; i++)
        {
            float a0 = 2f * Mathf.PI * i / sides, a1 = 2f * Mathf.PI * (i + 1) / sides;
            var p0 = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f) * RootPlate;
            var p1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * RootPlate;
            s.Quad(Vector3.zero, p0, p1, Vector3.zero, Vector3.back, Earth);
            s.Quad(Vector3.forward, new Vector3(p1.x, p1.y, 0f) / RootPlate + Vector3.forward, new Vector3(p0.x, p0.y, 0f) / RootPlate + Vector3.forward, Vector3.forward, Vector3.forward, ResinBark);
        }
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(Vector4.zero);
        return s;
    }

    public const int LumpLeaves = 16;

    public static Shape Lump()
    {
        var s = new Shape();
        for (int h = 0; h < 6; h++)
        {
            float a = h * 2.39996f, outward = h == 0 ? 0f : Mathf.Lerp(0.3f, 0.62f, Seeded.Short(83, h));
            float high = h == 0 ? BushHeight * 0.55f : Mathf.Lerp(BushHeight * 0.28f, BushHeight * 0.6f, Seeded.Short(84, h)) * (1.1f - 0.35f * outward);
            var at = new Vector3(Mathf.Cos(a) * outward, high, Mathf.Sin(a) * outward);
            float shade = Mathf.Lerp(0.75f, 1.3f, Seeded.Short(85, h));
            Lumpy(s, at, h == 0 ? 0.62f : Mathf.Lerp(0.42f, 0.55f, Seeded.Short(86, h)), 5, 3, 81 + h, Undergrowth * shade, UndergrowthLit * shade, 0.8f, 0.55f);
        }
        for (int k = 0; k < LumpLeaves; k++)
        {
            float a = k * 2.39996f, rise = Mathf.Lerp(0.3f, 1f, Seeded.Short(87, k)), outward = 0.62f * (1.15f - 0.55f * rise);
            var at = new Vector3(Mathf.Cos(a) * outward, rise * BushHeight * 0.8f, Mathf.Sin(a) * outward);
            var n = (at - new Vector3(0f, BushHeight * 0.35f, 0f)).normalized;
            var side = Vector3.Cross(n, Vector3.up).sqrMagnitude > 1e-4f ? Vector3.Cross(n, Vector3.up).normalized * 0.09f : Vector3.right * 0.09f;
            var foot = at - n * 0.06f;
            var tip = at + n * 0.24f + Vector3.up * 0.04f;
            var col = Color.Lerp(UndergrowthLit, UndergrowthLit * 1.5f, Seeded.Short(88, k));
            s.Quad(foot - side, foot + side, tip + side * 0.5f, tip - side * 0.5f, (n + Vector3.up).normalized, col);
            s.Quad(tip - side * 0.5f, tip + side * 0.5f, foot + side, foot - side, (n + Vector3.up).normalized, col * 0.8f);
        }
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(SwayPlan.Leaves(s.verts[i].y, BushHeight, s.verts[i]));
        return s;
    }

    public const float ShrubWide = 2.2f;

    public static Shape Bush(bool whole)
    {
        if (whole) return Shrub();
        var s = new Shape();
        for (int h = 0; h < 2; h++)
        {
            float a = h * 2.4f;
            var at = h == 0 ? new Vector3(0f, BushHeight * 0.45f, 0f) : new Vector3(Mathf.Cos(a) * 0.55f, BushHeight * 0.35f, Mathf.Sin(a) * 0.55f);
            Heap(s, at, h == 0 ? 0.85f : 0.6f, 5, 3, 81 + h, Undergrowth, UndergrowthLit, 0.75f);
        }
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(SwayPlan.Leaves(s.verts[i].y, BushHeight, s.verts[i]));
        return s;
    }

    public static Shape Fern(bool whole)
    {
        var s = new Shape();
        int fronds = whole ? 8 : 5;
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var side = Vector3.Cross(Vector3.up, way).normalized;
            float length = Mathf.Lerp(0.8f, 1.15f, Seeded.Short(91, f));
            Vector3 Along(float t) => way * (length * t) + Vector3.up * (FernHeight * Mathf.Sin(t * Mathf.PI * 0.85f) * (1f - 0.35f * t));
            int segs = whole ? 4 : 2;
            for (int k = 0; k < segs; k++)
            {
                float t0 = (float)k / segs, t1 = (k + 1f) / segs;
                float w0 = 0.16f * Mathf.Sin(Mathf.Lerp(0.15f, 1f, t0) * Mathf.PI), w1 = 0.16f * Mathf.Sin(Mathf.Lerp(0.15f, 1f, t1) * Mathf.PI);
                var col = Color.Lerp(Frond, FrondLit, 0.3f + 0.5f * t1);
                var n = Vector3.Cross(Along(t1) - Along(t0), side).normalized;
                if (n.y < 0f) n = -n;
                s.Quad(Along(t0) - side * w0, Along(t0) + side * w0, Along(t1) + side * w1, Along(t1) - side * w1, n, col);
                s.Quad(Along(t1) - side * w1, Along(t1) + side * w1, Along(t0) + side * w0, Along(t0) - side * w0, -n, col * 0.7f);
            }
        }
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(SwayPlan.Leaves(s.verts[i].y, FernHeight, s.verts[i]));
        return s;
    }

    public static Shape Pine(bool whole)
    {
        var s = new Shape();
        int sides = whole ? 8 : 5;
        float crown = PineHeight * PineCrownFrom, r = PineGirth / (2f * Mathf.PI);
        float[] rings = whole ? new[] { 0f, 1f, 6f, 12f, crown, crown + 4f } : new[] { 0f, crown + 4f };
        Trunk(s, sides, rings, y => r * (1f - 0.5f * y / PineHeight) * (y < 1f ? 1.3f - 0.3f * y : 1f), y => new Vector2(0.25f * Mathf.Sin(y * 0.2f), 0f), (y, a) => Color.Lerp(BarkFoot, PineBark, Mathf.Clamp01(y / 3f)), 5);
        int leaves = s.verts.Count;
        Crown(s, 51, crown, PineHeight, whole ? 6 : 3, whole ? 3.4f : 4.2f, 3f, whole ? 7 : 5, whole ? 4 : 3, PineNeedles, PineNeedlesLit, 0.45f);
        Fit(s, PineHeight);
        Sways(s, leaves, PineHeight);
        return s;
    }

    public static Shape Spruce(bool whole)
    {
        var s = new Shape();
        float r = SpruceGirth / (2f * Mathf.PI);
        Trunk(s, 5, new[] { 0f, SpruceHeight * 0.95f }, y => r * (1f - 0.8f * y / SpruceHeight), y => Vector2.zero, (y, a) => Color.Lerp(BarkFoot, PineBark, 0.5f), 7);
        int leaves = s.verts.Count;
        int tiers = whole ? 7 : 3, round = whole ? 9 : 6;
        for (int k = 0; k < tiers; k++)
        {
            float f = (float)k / tiers;
            float low = Mathf.Lerp(0.6f, SpruceHeight * 0.82f, f), high = Mathf.Lerp(SpruceHeight * 0.3f, SpruceHeight, Mathf.Pow((k + 1f) / tiers, 0.9f));
            float reach = Mathf.Lerp(3.2f, 0.9f, f);
            Skirt(s, low, high, reach, round, 61 + k, SpruceNeedles, SpruceNeedlesLit);
        }
        Sways(s, leaves, SpruceHeight);
        return s;
    }

    public static Shape Aspen(bool whole)
    {
        var s = new Shape();
        int sides = whole ? 7 : 4;
        float crown = AspenHeight * AspenCrownFrom, r = AspenGirth / (2f * Mathf.PI);
        float[] rings = whole ? new[] { 0f, 2f, 5f, crown, crown + 3f } : new[] { 0f, crown + 3f };
        Trunk(s, sides, rings, y => r * (1f - 0.55f * y / AspenHeight), y => new Vector2(0.15f * Mathf.Sin(y * 0.4f), 0.1f * Mathf.Sin(y * 0.3f)), (y, a) => AspenColour(y, a), 9);
        int leaves = s.verts.Count;
        if (whole) Leafy(s, 71, crown, AspenHeight, 12, 2.4f, 2.1f, AspenLeaves, AspenLeavesLit, 0.62f, 0.07f);
        else Crown(s, 71, crown, AspenHeight, 3, 3f, 1.6f, 5, 3, AspenLeaves, AspenLeavesLit, 0.62f);
        Fit(s, AspenHeight);
        Sways(s, leaves, AspenHeight);
        return s;
    }

    public static Shape Sapling(bool whole)
    {
        var s = new Shape();
        Trunk(s, 4, new[] { 0f, SaplingHeight }, y => 0.05f * (1f - 0.7f * y / SaplingHeight), y => Vector2.zero, (y, a) => Color.Lerp(BarkFoot, PineBark, 0.6f), 13);
        int leaves = s.verts.Count;
        int tiers = whole ? 3 : 2;
        for (int k = 0; k < tiers; k++)
        {
            float f = (float)k / tiers;
            Skirt(s, Mathf.Lerp(0.5f, SaplingHeight * 0.7f, f), Mathf.Lerp(SaplingHeight * 0.55f, SaplingHeight, (k + 1f) / tiers), Mathf.Lerp(0.9f, 0.35f, f), whole ? 7 : 5, 101 + k, SpruceNeedles, SpruceNeedlesLit);
        }
        Sways(s, leaves, SaplingHeight);
        return s;
    }

    static void Skirt(Shape s, float low, float high, float reach, int round, int seed, Color dark, Color lit)
    {
        int first = s.verts.Count;
        var top = new Vector3(0f, high, 0f);
        for (int i = 0; i <= round; i++)
        {
            float a = 2f * Mathf.PI * i / round;
            float lump = 1f + 0.25f * (Seeded.Short(seed, i % round) - 0.5f);
            var rim = new Vector3(Mathf.Cos(a) * reach * lump, low + 0.25f * (Seeded.Short(seed + 1, i % round) - 0.5f), Mathf.Sin(a) * reach * lump);
            var n = new Vector3(Mathf.Cos(a) * (high - low), reach, Mathf.Sin(a) * (high - low)).normalized;
            s.verts.Add(top); s.normals.Add(Vector3.up); s.colors.Add(lit);
            s.verts.Add(rim); s.normals.Add(n); s.colors.Add(Color.Lerp(dark, lit, 0.3f * Seeded.Short(seed + 2, i % round)));
        }
        for (int i = 0; i < round; i++)
        {
            int a = first + i * 2, b = a + 2;
            s.tris.Add(a); s.tris.Add(b + 1); s.tris.Add(a + 1);
            s.tris.Add(a); s.tris.Add(a + 1); s.tris.Add(b + 1);
        }
    }

    static Color AspenColour(float y, float a)
    {
        float mark = Seeded.Short(17, Mathf.FloorToInt(y / 0.9f) * 13 + Mathf.FloorToInt(a * 1.5f));
        var bark = y < 0.8f ? Color.Lerp(AspenScar, AspenBark, y / 0.8f) : AspenBark;
        return mark > 0.82f ? AspenScar : bark;
    }

    public static float HeightOf(ForestTrees.Kind kind) => kind switch
    {
        ForestTrees.Kind.Resin => ResinHeight,
        ForestTrees.Kind.Pine => PineHeight,
        ForestTrees.Kind.Spruce => SpruceHeight,
        ForestTrees.Kind.Aspen => AspenHeight,
        ForestTrees.Kind.Bush => BushHeight,
        ForestTrees.Kind.Fern => FernHeight,
        ForestTrees.Kind.Sapling => SaplingHeight,
        _ => TimberHeight,
    };

    public static float GirthOf(ForestTrees.Kind kind) => kind switch
    {
        ForestTrees.Kind.Resin => ResinGirth,
        ForestTrees.Kind.Pine => PineGirth,
        ForestTrees.Kind.Spruce => SpruceGirth,
        ForestTrees.Kind.Aspen => AspenGirth,
        ForestTrees.Kind.Sapling => 0.3f,
        ForestTrees.Kind.Bush or ForestTrees.Kind.Fern => 1f,
        _ => TimberGirth,
    };

    static Shape Shrub()
    {
        var unit = PlantShapes.Bush(false);
        var s = new Shape();
        for (int i = 0; i < unit.verts.Count; i++)
        {
            var v = unit.verts[i];
            var p = new Vector3(v.x * ShrubWide, v.y * BushHeight, v.z * ShrubWide);
            s.verts.Add(p);
            s.normals.Add(unit.normals[i]);
            s.colors.Add(unit.colors[i]);
            s.sway.Add(SwayPlan.Leaves(p.y, BushHeight, p));
        }
        s.tris.AddRange(unit.tris);
        return s;
    }

    public static Shape Of(ForestTrees.Kind kind, bool whole) => !whole && TrueSize.On && FineCrown(kind) is { } fine ? fine : whole ? Made(kind, true) : PlantAfarKept.Of($"forest {kind} 1", Made(kind, false), () => Made(kind, true));

    static Shape Made(ForestTrees.Kind kind, bool whole) => kind switch
    {
        ForestTrees.Kind.Resin => Resin(whole),
        ForestTrees.Kind.Windfall => Log(whole),
        ForestTrees.Kind.Pine => Pine(whole),
        ForestTrees.Kind.Spruce => Spruce(whole),
        ForestTrees.Kind.Aspen => Aspen(whole),
        ForestTrees.Kind.Bush => Bush(whole),
        ForestTrees.Kind.Fern => Fern(whole),
        ForestTrees.Kind.Sapling => Sapling(whole),
        _ => Timber(whole),
    };

    public static Shape Roofed(ForestTrees.Kind kind, bool whole) => Closed(kind, Of(kind, whole));

    public static Shape Closed(ForestTrees.Kind kind, Shape made) => made.NothingUnder(WindCushion.Wood(kind).under * WindCushion.Buried * HeightOf(kind));

    public static void Stand(ForestTrees.Tree t, Vector2 centre, out Vector3 at, out Quaternion turn, out Vector3 size)
    {
        at = new Vector3(centre.x + t.foot.x, t.foot.y, centre.y + t.foot.z);
        var along = t.tip - t.foot;
        if (t.kind == ForestTrees.Kind.Windfall)
        {
            float radius = t.Across * 0.5f;
            turn = Quaternion.LookRotation(along.normalized, Vector3.up);
            size = new Vector3(radius, radius, along.magnitude);
            return;
        }
        float reference = HeightOf(t.kind), girth = GirthOf(t.kind);
        if (ForestTrees.Low(t.kind))
        {
            turn = Quaternion.FromToRotation(Vector3.up, along.normalized) * Quaternion.Euler(0f, t.turn, 0f);
            size = Vector3.one * (t.height / reference);
            if (t.blown > 0f) size.x = size.z = size.x / t.kept;
            return;
        }
        float up = t.height / reference, wide = Mathf.Lerp(1f, t.girth / girth, 0.5f) * Mathf.Sqrt(up);
        turn = Quaternion.FromToRotation(Vector3.up, along.normalized) * Quaternion.Euler(0f, t.turn, 0f);
        size = new Vector3(wide, up, wide);
    }

    public static Matrix4x4 Placed(ForestTrees.Tree t, Vector2 centre)
    {
        Stand(t, centre, out var at, out var turn, out var size);
        var along = (t.tip - t.foot).normalized;
        if (t.sunk > 0f) return WindPruned.Placed(WindPruned.Sunk(at, along, t.sunk), t.turn, along, size.x * t.broad, size.y * (t.height + t.sunk) / t.height, t.blown, t.tilt);
        return t.blown > 0f ? WindPruned.Placed(at, t.turn, along, size.x, size.y, t.blown) : Matrix4x4.TRS(at, turn, size);
    }

    internal static void Sways(Shape s, int leaves, float top)
    {
        s.sway.Clear();
        for (int i = 0; i < s.verts.Count; i++)
            s.sway.Add(i < leaves ? SwayPlan.Vertex(s.verts[i].y, top, 0f, 0f, 0f, SwayPlan.ForestStiff) : SwayPlan.Leaves(s.verts[i].y, top, s.verts[i]));
    }

    internal static void Fit(Shape s, float height)
    {
        float top = float.MinValue;
        foreach (var v in s.verts) top = Mathf.Max(top, v.y);
        float k = height / top;
        for (int i = 0; i < s.verts.Count; i++) s.verts[i] = new Vector3(s.verts[i].x, s.verts[i].y * k, s.verts[i].z);
    }

    static void Trunk(Shape s, int sides, float[] rings, System.Func<float, float> radius, System.Func<float, Vector2> bend, System.Func<float, float, Color> colour, int seed) =>
        Trunk(s, sides, rings, (y, a) => radius(y), bend, colour, seed);

    static void Trunk(Shape s, int sides, float[] rings, System.Func<float, float, float> radius, System.Func<float, Vector2> bend, System.Func<float, float, Color> colour, int seed)
    {
        int first = s.verts.Count;
        for (int j = 0; j < rings.Length; j++)
        {
            float y = rings[j];
            var o = bend(y);
            for (int i = 0; i <= sides; i++)
            {
                float a = 2f * Mathf.PI * i / sides, r = radius(y, a);
                float bump = 1f + 0.08f * (Seeded.Short(seed * 97 + j, i % sides) - 0.5f);
                var n = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                s.verts.Add(new Vector3(o.x, y, o.y) + n * r * bump);
                s.normals.Add(n);
                s.colors.Add(colour(y, a));
            }
        }
        for (int j = 0; j < rings.Length - 1; j++)
            for (int i = 0; i < sides; i++)
            {
                int a = first + j * (sides + 1) + i, b = a + 1, c = a + sides + 1, d = c + 1;
                s.tris.Add(a); s.tris.Add(c); s.tris.Add(b);
                s.tris.Add(b); s.tris.Add(c); s.tris.Add(d);
            }
    }

    public const float FlareHigh = 2.6f;
    const int Roots = 6;

    internal static float RootFlare(float y, float a, float r)
    {
        float t = Mathf.Clamp01(1f - Mathf.Max(y, 0f) / FlareHigh);
        if (t <= 0f) return 0f;
        float most = 0f;
        for (int k = 0; k < Roots; k++)
        {
            float at = (k * 360f / Roots + 17f + 20f * (Seeded.Short(13, k) - 0.5f)) * Mathf.Deg2Rad;
            float off = Mathf.DeltaAngle(a * Mathf.Rad2Deg, at * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            float reach = Mathf.Lerp(1.6f, 2.5f, Seeded.Short(11, k)) - r;
            float high = Mathf.Lerp(0.75f, 1.1f, Seeded.Short(12, k));
            float ridge = Mathf.Exp(-off * off / (0.09f + 0.12f * (1f - t)));
            most = Mathf.Max(most, reach * ridge * Mathf.Pow(t, 2.6f / high));
        }
        return most + r * 0.35f * t * t;
    }

    static void Leafy(Shape s, int seed, float from, float to, int heaps, float size, float spread, Color dark, Color lit, float flat, float limb)
    {
        float mid = (from + to) * 0.5f;
        for (int h = 0; h < heaps; h++)
        {
            float a = h * 2.39996f + Seeded.Short(seed, h), outward = h == 0 ? 0f : spread * Mathf.Lerp(0.75f, 1.2f, Mathf.Sqrt(Seeded.Short(seed + 1, h)));
            float r = size * (h == 0 ? 0.75f : Mathf.Lerp(0.5f, 0.65f, Seeded.Short(seed + 2, h)));
            float low = from + r * 0.5f, high = to - r * flat;
            float y = Mathf.Lerp(low, high, Mathf.Clamp01(0.25f + 0.75f * Seeded.Short(seed + 3, h) * (1f - 0.5f * outward / Mathf.Max(spread, 0.01f)) + (h == 0 ? 0.6f : 0f)));
            var at = new Vector3(Mathf.Cos(a) * outward, y, Mathf.Sin(a) * outward);
            float shade = Mathf.Lerp(0.7f, 1.35f, Seeded.Short(seed + 4, h));
            Lumpy(s, at, r, 6, 3, seed * 13 + h, dark * shade, lit * shade, flat, 0.5f);
            if (h > 0 && h % 2 == 1)
                Limb(s, new Vector3(0f, Mathf.Lerp(from - 1f, mid, Seeded.Short(seed + 5, h)), 0f), at - Vector3.up * r * 0.3f, limb * Mathf.Lerp(0.6f, 1f, Seeded.Short(seed + 6, h)), Color.Lerp(BarkFoot, Bark, 0.7f));
        }
    }

    internal static void Lumpy(Shape s, Vector3 at, float r, int round, int up, int seed, Color dark, Color lit, float flat, float rough)
    {
        int first = s.verts.Count;
        for (int j = 0; j <= up; j++)
            for (int i = 0; i <= round; i++)
            {
                float a = 2f * Mathf.PI * (i + 0.5f * (j % 2)) / round, b = Mathf.PI * ((float)j / up - 0.5f);
                var n = new Vector3(Mathf.Cos(b) * Mathf.Cos(a), Mathf.Sin(b), Mathf.Cos(b) * Mathf.Sin(a));
                float lump = 1f + rough * (Seeded.Short(seed, j * (round + 1) + i % round) - 0.5f);
                var p = at + new Vector3(n.x * r, n.y * r * flat, n.z * r) * lump;
                s.verts.Add(p);
                s.normals.Add((n + new Vector3(0f, 0.25f, 0f)).normalized);
                s.colors.Add(Color.Lerp(dark, lit, Mathf.Clamp01(n.y * 0.5f + 0.5f * Seeded.Short(seed + 5, j * (round + 1) + i % round))));
            }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < round; i++)
            {
                int a = first + j * (round + 1) + i, b = a + 1, c = a + round + 1, d = c + 1;
                s.tris.Add(a); s.tris.Add(c); s.tris.Add(b);
                s.tris.Add(b); s.tris.Add(c); s.tris.Add(d);
            }
    }

    static void Limb(Shape s, Vector3 from, Vector3 to, float r, Color col)
    {
        var along = (to - from).normalized;
        var a = Vector3.Cross(along, Vector3.up).sqrMagnitude > 1e-4f ? Vector3.Cross(along, Vector3.up).normalized : Vector3.right;
        var b = Vector3.Cross(along, a);
        for (int i = 0; i < 4; i++)
        {
            float t0 = i * Mathf.PI * 0.5f, t1 = (i + 1) * Mathf.PI * 0.5f;
            var d0 = a * Mathf.Cos(t0) + b * Mathf.Sin(t0);
            var d1 = a * Mathf.Cos(t1) + b * Mathf.Sin(t1);
            s.Quad(from + d0 * r, to + d0 * r * 0.4f, to + d1 * r * 0.4f, from + d1 * r, (d0 + d1).normalized, col);
        }
    }

    static void Crown(Shape s, int seed, float from, float to, int heaps, float size, float spread, int round, int up) => Crown(s, seed, from, to, heaps, size, spread, round, up, Leaves, LeavesLit, 0.62f);

    static void Crown(Shape s, int seed, float from, float to, int heaps, float size, float spread, int round, int up, Color dark, Color lit, float flat)
    {
        float mid = (from + to) * 0.5f;
        for (int h = 0; h < heaps; h++)
        {
            Vector3 at;
            float r;
            if (h == 0)
            {
                at = new Vector3(0f, mid + (to - mid) * 0.25f, 0f);
                r = size * 1.15f;
            }
            else
            {
                float a = 2f * Mathf.PI * (h + Seeded.Short(seed, h) * 0.6f) / (heaps - 1);
                at = new Vector3(Mathf.Cos(a) * spread, Mathf.Lerp(from + size * 0.4f, to - size * 0.5f, Seeded.Short(seed + 1, h)), Mathf.Sin(a) * spread);
                r = size * Mathf.Lerp(0.7f, 1f, Seeded.Short(seed + 2, h));
            }
            Heap(s, at, r, round, up, seed * 13 + h, dark, lit, flat);
        }
    }

    internal static void Heap(Shape s, Vector3 at, float r, int round, int up, int seed, Color dark, Color lit, float flat)
    {
        int first = s.verts.Count;
        for (int j = 0; j <= up; j++)
            for (int i = 0; i <= round; i++)
            {
                float a = 2f * Mathf.PI * i / round, b = Mathf.PI * ((float)j / up - 0.5f);
                var n = new Vector3(Mathf.Cos(b) * Mathf.Cos(a), Mathf.Sin(b), Mathf.Cos(b) * Mathf.Sin(a));
                float lump = 1f + 0.22f * (Seeded.Short(seed, j * (round + 1) + i % round) - 0.5f);
                var p = at + new Vector3(n.x * r, n.y * r * flat, n.z * r) * lump;
                s.verts.Add(p);
                s.normals.Add(n);
                var col = Color.Lerp(dark, lit, Mathf.Clamp01(n.y * 0.6f + 0.4f * Seeded.Short(seed + 5, i)));
                s.colors.Add(col);
            }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < round; i++)
            {
                int a = first + j * (round + 1) + i, b = a + 1, c = a + round + 1, d = c + 1;
                s.tris.Add(a); s.tris.Add(c); s.tris.Add(b);
                s.tris.Add(b); s.tris.Add(c); s.tris.Add(d);
            }
    }

    static Color TrunkColour(float y, float a, int seed)
    {
        var bark = Color.Lerp(BarkFoot, Bark, Mathf.Clamp01(y / 4f));
        float patch = Seeded.Short(seed, Mathf.FloorToInt(y / 3f) * 17 + Mathf.FloorToInt(a * 2f));
        return patch > 0.7f ? Color.Lerp(bark, Lichen, 0.6f) : bark;
    }

    static Color ResinColour(float y, float a)
    {
        int band = Mathf.FloorToInt(a / (2f * Mathf.PI) * 9f + 0.5f) % 9;
        bool weeps = (band == 2 || band == 6) && y > 0.8f && y < 8f;
        return weeps ? Amber : Color.Lerp(BarkFoot, ResinBark, Mathf.Clamp01(y / 3f));
    }
}
