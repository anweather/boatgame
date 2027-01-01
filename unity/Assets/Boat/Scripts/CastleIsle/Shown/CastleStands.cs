using System.Collections.Generic;
using UnityEngine;

// The castle island's plants as the game's leaf shader draws them (#1823, Look/Shaders/CutLeaf, many at once from a buffer of places): each kind and form at its levels as corners in that shader's order, and which plant is drawn at which level from where one stands. A plant is chosen by its distance over its own size, as on the island's page; one behind the eye is left out unless it is near enough to throw its shade into view. The two lanterns nearest a plant, of those within LampNear metres of it, stand by number in the last row of its place (GardenLight.hlsl). Asked again only when the eye has moved or turned enough (Stale).
public sealed class CastleStands
{
    public const float Moved = 1.5f, Turned = 6f, Margin = 14f, ShadesTo = 45f, Bloom = 1.75f, LampNear = 12f;
    public const int LampsMost = 128;
    public const int CutSteps = 15;
    static readonly Color bark = new(0.12f, 0.09f, 0.07f);

    public sealed class Level
    {
        public CastlePlant plant;
        public Vector4[] cut, sway;
        public Color[] tint;
        public float upto;
        public readonly List<Matrix4x4> places = new();
    }

    public sealed class Kind
    {
        public CastleIsleTree tree;
        public int form;
        public float reach, high;
        public Level[] levels;
        public readonly List<Matrix4x4> stands = new();
        public readonly List<float> sizes = new();
    }

    public readonly List<Kind> kinds = new();
    public Vector3 low = Vector3.one * 1e9f, high = Vector3.one * -1e9f;
    Vector3 from = Vector3.one * 1e9f;
    Vector3 way = Vector3.forward;

    public CastleStands(CastleIsleWoods woods, IReadOnlyList<Vector3> lamps) : this(woods.all, lamps)
    {
    }

    public CastleStands(IEnumerable<CastleIsleWoods.Stand> woods, IReadOnlyList<Vector3> lamps)
    {
        var by = new Dictionary<(CastleIsleTree, int), Kind>();
        foreach (var s in woods)
        {
            if (s.when == CastleIsleWoods.Before) continue;
            if (!by.TryGetValue((s.tree, s.shape), out var kind))
            {
                float tall = CastlePlants.High(s.tree);
                by[(s.tree, s.shape)] = kind = new Kind { tree = s.tree, form = s.shape, high = tall, reach = Mathf.Max(tall * 0.6f, CastlePlants.Wide(s.tree) * 1.4f) + 1f };
                kinds.Add(kind);
            }
            kind.stands.Add(Lamplit(Placed(s), lamps, s.at + Vector3.up * (CastlePlants.High(s.tree) * s.size * 0.5f)));
            kind.sizes.Add(s.size);
            (low, high) = (Vector3.Min(low, s.at - Vector3.one * 8f), Vector3.Max(high, s.at + Vector3.one * 14f));
        }
        foreach (var kind in kinds)
        {
            var upto = CastlePlants.Upto(kind.tree);
            kind.levels = new Level[upto.Length];
            for (int l = 0; l < upto.Length; l++) kind.levels[l] = Laid(CastlePlants.Make(kind.tree, kind.form, l), upto[l], Flowers(kind.tree));
        }
    }

    static bool Flowers(CastleIsleTree tree) => tree is CastleIsleTree.Cherry or CastleIsleTree.CherryTall or CastleIsleTree.OldCherry or CastleIsleTree.WildCherry;

    static Level Laid(CastlePlant p, float upto, bool flowers)
    {
        float bright = flowers ? Bloom : 1f;
        int n = p.at.Count;
        var level = new Level { plant = p, upto = upto, cut = new Vector4[n], sway = new Vector4[n], tint = new Color[n] };
        for (int k = 0; k < n; k++)
        {
            bool plain = p.cut[k] < 0.1f;
            level.cut[k] = new Vector4(Mathf.Round(p.open[k] * CutSteps) + p.on[k].x, Mathf.Round(Mathf.Clamp01(p.loose[k]) * CutSteps) + p.on[k].y, flowers && !plain ? 1f : 0f, 0f);
            level.sway[k] = new Vector4(0.0016f * Mathf.Max(0f, p.at[k].y), 0f, p.beat[k] * 6.2831853f, 0f);
            var c = p.tint[k];
            level.tint[k] = plain ? new Color(c.r / bark.r, c.g / bark.g, c.b / bark.b, 1f) : new Color(c.r * bright, c.g * bright * Mathf.Lerp(1f, 1.07f, bright - 1f), c.b * bright * Mathf.Lerp(1f, 1.04f, bright - 1f), 1f);
        }
        return level;
    }

    public static Matrix4x4 Placed(CastleIsleWoods.Stand s)
    {
        float c = Mathf.Cos(s.turn) * s.size, d = Mathf.Sin(s.turn) * s.size;
        var m = default(Matrix4x4);
        (m.m00, m.m02, m.m03) = (c, -d, s.at.x);
        (m.m11, m.m13) = (s.size, s.at.y);
        (m.m20, m.m22, m.m23) = (d, c, s.at.z);
        m.m33 = 1f;
        return m;
    }

    public static Matrix4x4 Lamplit(Matrix4x4 place, IReadOnlyList<Vector3> lamps, Vector3 middle)
    {
        int first = 0, second = 0;
        float near = LampNear * LampNear, next = near;
        for (int k = 0; k < Mathf.Min(lamps.Count, LampsMost); k++)
        {
            float off = (lamps[k] - middle).sqrMagnitude;
            if (off < near) (second, next, first, near) = (first, near, k + 1, off);
            else if (off < next) (second, next) = (k + 1, off);
        }
        (place.m32, place.m33) = (first, second);
        return place;
    }

    public bool Stale(Vector3 eye, Vector3 ahead) => (eye - from).sqrMagnitude > Moved * Moved || Vector3.Dot(ahead, way) < Mathf.Cos(Turned * Mathf.Deg2Rad);

    public void Pick(Vector3 eye, Vector3 ahead, float halfAngle, float zoom, float share = 1f)
    {
        (from, way) = (eye, ahead);
        float cos = Mathf.Cos(Mathf.Min(178f, halfAngle + Margin) * Mathf.Deg2Rad), sin = Mathf.Sqrt(Mathf.Max(0f, 1f - cos * cos));
        foreach (var kind in kinds)
        {
            foreach (var l in kind.levels) l.places.Clear();
            for (int n = 0; n < kind.stands.Count; n++)
            {
                var place = kind.stands[n];
                float size = kind.sizes[n];
                Vector3 to = new(place.m03 - eye.x, place.m13 + kind.high * size * 0.5f - eye.y, place.m23 - eye.z);
                float far = to.magnitude, scaled = far / (size * zoom * share);
                int k = 0;
                while (k < kind.levels.Length && !(scaled < kind.levels[k].upto)) k++;
                if (k == kind.levels.Length || !Seen(to, far, kind.reach * size, ahead, cos, sin)) continue;
                kind.levels[k].places.Add(place);
            }
        }
    }

    static bool Seen(Vector3 to, float far, float reach, Vector3 ahead, float cos, float sin)
    {
        if (far < ShadesTo + reach) return true;
        float along = Vector3.Dot(to, ahead), off = Mathf.Sqrt(Mathf.Max(0f, far * far - along * along));
        return off * cos - along * sin < reach;
    }
}
