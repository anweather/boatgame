using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The grain of the building kit's plain looks: a look with no painting of its own (KitPaintings) was one flat colour, for its skin said nowhere of its paint it lay; here each gets its substance's own small tiling drawing (timber, bark, straw, stone, coral, weave, plait, rope), its places worked out by the metre from the skin itself: wood along each face's longest edge and in rings on a round end, stone and cloth over the axis a face looks along most, a tube along its path where Grown laid it. The drawing changes no look's mean colour, no draw, and no triangle but two for a round end; what glows, a spring shows its stones.
public static class PlainGrain
{
    enum Way { Along, Over }

    sealed class Drawing
    {
        public readonly KitPainting painting;
        public readonly Way way;
        public readonly float across, along;

        public Drawing(KitPainting painting, Way way, float across, float along) => (this.painting, this.way, this.across, this.along) = (painting, way, across, along);
    }

    static float Weave(float u, float v, int around, int up, int salt) => HullPaint.Woven(u * around, v * up, around, up, salt);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static Color Toned(float light, float warm = 0f) => new(Mathf.Clamp01(light * (1f + warm)), Mathf.Clamp01(light), Mathf.Clamp01(light * (1f - warm)), 1f);

    static float Off(float a, float b) => Mathf.Abs(Mathf.Repeat(a - b + 0.5f, 1f) - 0.5f);

    static Color Timber(float u, float v)
    {
        float light = 0.78f, sway = 0.05f * (Weave(u, v, 3, 4, 9901) - 0.5f);
        for (int k = 0; k < 3; k++)
        {
            float x = Off(u, 0.17f + 0.31f * k) * 0.5f, y = Off(v, 0.2f + 0.29f * k) * 2f, knot = Mathf.Sqrt(x * x * 9f + y * y);
            sway += 0.05f * Mathf.Exp(-knot * 14f);
            light -= 0.4f * Ease(0.05f, 0.02f, knot) - 0.08f * Ease(0.09f, 0.06f, knot);
        }
        u = Mathf.Repeat(u + sway, 1f);
        float grain = Weave(u, v, 46, 5, 9902), fine = Weave(u, v, 110, 14, 9903), broad = Weave(u, v, 7, 3, 9904), split = Weave(u, v, 23, 3, 9905);
        light *= 0.7f + 0.26f * grain + 0.16f * fine + 0.24f * broad;
        light *= 1f - 0.6f * Ease(0.84f, 0.95f, split) * Ease(0.3f, 0.6f, Weave(u, v, 5, 7, 9906));
        return Toned(light, 0.05f * (broad - 0.5f));
    }

    static Color Bark(float u, float v)
    {
        u = Mathf.Repeat(u + 0.022f * (Weave(u, v, 7, 9, 9911) - 0.5f), 1f);
        float ridge = Mathf.Abs(Weave(u, v, 30, 5, 9912) - 0.5f) * 2f, crack = Weave(u, v, 19, 16, 9913), fine = Weave(u, v, 128, 40, 9916), broad = Weave(u, v, 4, 3, 9914), lichen = Weave(u, v, 9, 14, 9915);
        float light = (0.62f + 0.14f * broad + 0.2f * fine) * (1f - 0.55f * Ease(0.2f, 0.04f, ridge)) * (1f - 0.25f * Ease(0.8f, 0.9f, crack)) + 0.07f * Ease(0.4f, 0.8f, ridge);
        return Color.Lerp(Toned(light, 0.05f), new Color(0.78f, 0.82f, 0.74f), 0.16f * Ease(0.6f, 0.9f, lichen));
    }

    static Color Straw(float u, float v)
    {
        float stem = Weave(u, v, 60, 4, 9921), fine = Weave(u, v, 120, 11, 9922), broad = Weave(u, v, 6, 3, 9923);
        return Toned((0.5f + 0.34f * stem + 0.18f * fine) * (0.82f + 0.3f * broad), 0.04f * (stem - 0.5f));
    }

    static Color Stone(float u, float v)
    {
        float broad = Weave(u, v, 4, 4, 9931), middle = Weave(u, v, 13, 13, 9932), speck = Weave(u, v, 70, 70, 9933), fine = Weave(u, v, 128, 128, 9934), vein = Mathf.Abs(Weave(u, v, 6, 9, 9935) - 0.5f) + 0.12f * Mathf.Abs(middle - 0.5f);
        float light = 0.56f + 0.2f * broad + 0.14f * middle + 0.12f * (fine - 0.5f);
        light *= 1f - 0.3f * Ease(0.68f, 0.92f, speck) - 0.12f * Ease(0.02f, 0.004f, vein);
        light += 0.1f * Ease(0.24f, 0.1f, speck);
        float lichen = Ease(0.68f, 0.8f, 0.7f * Weave(u, v, 9, 9, 9936) + 0.3f * speck);
        return Color.Lerp(Toned(light, 0.05f * (broad - 0.5f)), new Color(0.5f, 0.5f, 0.38f), 0.3f * lichen);
    }

    static Color Coral(float u, float v)
    {
        float broad = Weave(u, v, 4, 4, 9941), middle = Weave(u, v, 12, 12, 9942), pits = Weave(u, v, 46, 46, 9943), fine = Weave(u, v, 128, 128, 9944);
        float light = (0.66f + 0.2f * broad + 0.12f * (fine - 0.5f)) * (1f - 0.3f * Ease(0.55f, 0.95f, pits) * Ease(0.2f, 0.55f, middle)) * (1f - 0.24f * Ease(0.6f, 0.9f, Weave(u, v, 90, 90, 9946)));
        return Color.Lerp(Toned(light, 0.03f), new Color(0.42f, 0.42f, 0.34f), 0.3f * Ease(0.45f, 0.95f, 0.6f * Weave(u, v, 7, 7, 9945) + 0.4f * middle));
    }

    static Color Cloth(float u, float v)
    {
        const int threads = 96;
        float x = u * threads, y = v * threads;
        bool over = ((int)x + (int)y) % 2 == 0;
        float thread = 0.86f + 0.14f * Mathf.Sin(Mathf.PI * (over ? x - (int)x : y - (int)y));
        float slub = over ? Weave(u, v, threads, 9, 9951) : Weave(u, v, 9, threads, 9952), worn = Weave(u, v, 5, 5, 9953);
        return Toned(0.78f * thread * (0.8f + 0.22f * slub) * (0.84f + 0.28f * worn));
    }

    static Color Plait(float u, float v)
    {
        const int strips = 40;
        float x = u * strips, y = v * strips;
        int i = (int)x, j = (int)y;
        bool level = (i / 2 + j) % 2 == 0;
        float a = level ? y - j : x - i, own = 0.5f + 0.5f * KitNoise.Hash(level ? j : i, level ? i / 2 : j / 2, 9961), fibre = level ? Weave(u, v, 20, 160, 9962) : Weave(u, v, 160, 20, 9963);
        return Toned(0.84f * (0.76f + 0.24f * Mathf.Sin(Mathf.PI * a)) * (0.8f + 0.22f * own) * (0.84f + 0.24f * fibre), 0.06f * (own - 0.5f));
    }

    static Color Twist(float u, float v)
    {
        float lay = Mathf.Repeat(u * 2f + v * 8f, 1f), hair = Weave(u, v, 40, 90, 9974);
        return Toned(0.86f * (0.42f + 0.58f * Mathf.Sin(Mathf.PI * lay)) * (0.76f + 0.32f * hair), 0.03f);
    }

    static Color Leaf(float u, float v)
    {
        float vein = Weave(u, v, 48, 3, 9971), broad = Weave(u, v, 9, 3, 9972), spent = Ease(0.66f, 0.86f, Weave(u, v, 12, 9, 9973));
        return Color.Lerp(Toned(0.66f + 0.2f * vein + 0.16f * broad), new Color(0.82f, 0.62f, 0.3f), 0.35f * spent);
    }

    static Color Pool(float u, float v)
    {
        float wide = 9f, x = u * wide, y = v * wide, nearest = 9f, whose = 0f;
        int cx = (int)x, cy = (int)y;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                int a = (cx + i + 9) % 9, b = (cy + j + 9) % 9;
                float px = cx + i + 0.5f + 0.38f * KitNoise.Hash(a, b, 9991), py = cy + j + 0.5f + 0.38f * KitNoise.Hash(a, b, 9992), far = Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
                if (far < nearest) (nearest, whose) = (far, 0.5f + 0.5f * KitNoise.Hash(a, b, 9993));
            }
        float bed = (0.3f + 0.4f * whose) * (1f - 0.7f * Ease(0.3f, 0.62f, nearest)), glint = Ease(0.05f, 0.01f, Mathf.Abs(Weave(u, v, 7, 7, 9994) - 0.5f)) * Ease(0.4f, 0.7f, Weave(u, v, 5, 5, 9995));
        return Color.Lerp(Toned(0.12f + bed, 0.1f), new Color(0.8f, 0.95f, 1f), 0.5f * glint);
    }

    static readonly Drawing leaf = new(new KitPainting("grain-leaf", 128, 128, Leaf), Way.Along, 0.3f, 0.9f);
    static readonly Drawing pool = new(new KitPainting("grain-pool", 256, 256, Pool), Way.Over, 0.9f, 0.9f);
    static readonly Drawing timber = new(new KitPainting("grain-timber", 256, 512, Timber), Way.Along, 0.5f, 2f);
    static readonly Drawing bark = new(new KitPainting("grain-bark", 512, 512, Bark), Way.Along, 1f, 1.6f);
    static readonly Drawing straw = new(new KitPainting("grain-straw", 256, 256, Straw), Way.Along, 0.4f, 1f);
    static readonly Drawing stone = new(new KitPainting("grain-stone", 256, 256, Stone), Way.Over, 0.8f, 0.8f);
    static readonly Drawing coral = new(new KitPainting("grain-coral", 256, 256, Coral), Way.Over, 0.8f, 0.8f);
    static readonly Drawing cloth = new(new KitPainting("grain-cloth", 512, 512, Cloth), Way.Over, 0.45f, 0.45f);
    static readonly Drawing plait = new(new KitPainting("grain-plait", 512, 512, Plait), Way.Over, 0.6f, 0.6f);
    static readonly Drawing twist = new(new KitPainting("grain-twist", 64, 128, Twist), Way.Along, 0.06f, 0.24f);

    static readonly HashSet<string> none = new()
    {
        CityLooks.HomeFlameLow, CityLooks.HomeFlameHigh, CityLooks.LampFlame, CityLooks.OilFlame, CityLooks.OilPane, CityLooks.Ember, CityLooks.Yolk, CityLooks.Moss, CityLooks.Herb, CityLooks.WhiteFeather,
        CityLooks.Limewash, CityLooks.OldLimewash, CityLooks.Cob, CityLooks.Lining, CityLooks.Soot, CityLooks.Gilding, CityLooks.Bronze, CityLooks.Copper, CityLooks.Stockfish, CityLooks.Window, CityLooks.Glow, CityLooks.SmokeHole, CityLooks.Opening, CityLooks.Missing,
        CityLooks.CutSpray, CityLooks.CutGreen, CityLooks.CutShore, CityLooks.Plait, CityLooks.OldPlait, CityLooks.Grass, CityLooks.Leafage, CityLooks.PalmLeaf, CityLooks.DryLeaf, CityLooks.Turf, CityLooks.FarTurf, CityLooks.CliffTurf, CityLooks.EarthFloor,
    };

    static readonly Dictionary<string, Drawing> own = new()
    {
        { CityLooks.TreeBark, bark }, { CityLooks.HomeSpring, pool }, { CityLooks.Coral, coral }, { CityLooks.OldCoral, coral },
    };

    static Drawing DrawingOf(string look)
    {
        string plain = KitMesh.Unworn(KitMesh.Unsheltered(KitMesh.Outdoors(look)));
        if (KitPaintings.Of(look) != null || none.Contains(plain) || plain.EndsWith(KitMesh.Afar)) return null;
        if (own.TryGetValue(plain, out var its)) return its;
        return KitMesh.PaintOf(look) switch
        {
            nameof(KitLook.WornPlank) or nameof(KitLook.FreshPlank) or nameof(KitLook.Log) or nameof(KitLook.Pole) or nameof(KitLook.Sealed) or nameof(KitLook.Tarred) or nameof(KitLook.Adzed) => timber,
            nameof(KitLook.Thatch) => straw,
            nameof(KitLook.Flax) => leaf,
            nameof(KitLook.Stone) => stone,
            nameof(KitLook.Cloth) => cloth,
            nameof(KitLook.Mat) => plait,
            nameof(KitLook.Rope) => twist,
            _ => null,
        };
    }

    public static IEnumerable<KitPainting> All => new[] { leaf, pool, timber, bark, straw, stone, coral, cloth, plait, twist }.Select(d => d.painting);

    public static KitPainting Of(string look) => DrawingOf(look)?.painting;

    public static bool Runs(string look) => DrawingOf(look) is { way: Way.Along };

    public static Vector2 Along(string look, float around, float along) => DrawingOf(look) is { } d ? new Vector2(around / d.across, along / d.along) : Vector2.zero;

    public static Color SeenAs(string look) => KitPaintings.Seen(KitMesh.Outdoors(look));

    static int Axis(Vector3 n)
    {
        float x = Mathf.Abs(n.x), y = Mathf.Abs(n.y), z = Mathf.Abs(n.z);
        return y >= x && y >= z ? 1 : x >= z ? 0 : 2;
    }

    static Vector2 Over(Vector3 p, int axis) => axis == 1 ? new Vector2(p.x, p.z) : axis == 0 ? new Vector2(p.z, p.y) : new Vector2(p.x, p.y);

    const int RoundEnd = 5;

    static void Rings(KitMesh.Skin k, KitMesh.Skin made, Drawing d, int f, int to, Vector3 a, Vector3 n)
    {
        var rim = new List<int> { k.triangles[f] };
        bool turned = k.triangles[f + 1] > k.triangles[f + 2];
        rim.Add(k.triangles[f + (turned ? 2 : 1)]);
        for (int i = f; i < to; i += 3) rim.Add(k.triangles[i + (turned ? 1 : 2)]);
        var middle = Vector3.zero;
        foreach (int v in rim) middle += k.vertices[v] / rim.Count;
        float own = Mathf.Repeat(middle.x * 3.1f + middle.y * 1.7f + middle.z * 2.3f, 1f);
        int first = made.vertices.Count;
        void Put(Vector3 p, Vector2 uv)
        {
            made.vertices.Add(p);
            made.normals.Add(k.normals[rim[0]]);
            made.uvs.Add(uv);
        }
        Put(middle, new Vector2(own, own));
        foreach (int v in rim) Put(k.vertices[v], new Vector2(own + RingsWide * (k.vertices[v] - middle).magnitude / d.across, own + 0.004f * (made.vertices.Count - first)));
        for (int i = 0; i < rim.Count; i++)
        {
            int p = first + 1 + i, q = first + 1 + (i + 1) % rim.Count;
            made.triangles.Add(first);
            made.triangles.Add(turned ? q : p);
            made.triangles.Add(turned ? p : q);
        }
    }

    const float RingsWide = 1.4f;

    public static KitMesh.Skin Laid(KitMesh.Skin k)
    {
        if (k.vertices.Count == 0 || DrawingOf(k.look) is not { } d) return k;
        var made = new KitMesh.Skin(k.look, k.part, k.cell);
        made.soft.AddRange(k.soft);
        var origin = new Vector3(Mathf.Floor(k.vertices[0].x), Mathf.Floor(k.vertices[0].y), Mathf.Floor(k.vertices[0].z));
        var uses = new int[k.vertices.Count];
        foreach (int t in k.triangles) uses[t]++;
        var placed = new Dictionary<(int, int), int>();
        int Put(int v, int side, Vector2 uv)
        {
            if (placed.TryGetValue((v, side), out int at)) return at;
            placed[(v, side)] = at = made.vertices.Count;
            made.vertices.Add(k.vertices[v]);
            made.normals.Add(k.normals[v]);
            made.uvs.Add(uv);
            return at;
        }
        for (int f = 0; f < k.triangles.Count;)
        {
            int first = k.triangles[f], to = f + 3;
            while (to < k.triangles.Count && k.triangles[to] == first) to += 3;
            Vector3 a = k.vertices[first], n = Vector3.zero;
            bool told = false, apart = true;
            for (int i = f; i < to; i += 3)
            {
                Vector3 ab = k.vertices[k.triangles[i + 1]] - a, ac = k.vertices[k.triangles[i + 2]] - a;
                n += Vector3.Cross(ab, ac);
                told |= k.UvOf(k.triangles[i]) != Vector2.zero || k.UvOf(k.triangles[i + 1]) != Vector2.zero || k.UvOf(k.triangles[i + 2]) != Vector2.zero;
                apart &= uses[k.triangles[i + 1]] <= 2 && uses[k.triangles[i + 2]] <= 2;
            }
            apart &= uses[first] == (to - f) / 3;
            int axis = Axis(n);
            Vector3 along = Vector3.zero, across = Vector3.zero;
            if (d.way == Way.Along && !told && apart)
            {
                var was = a;
                for (int i = f; i < to; i += 3)
                {
                    foreach (int c in new[] { 1, 2 })
                    {
                        var next = k.vertices[k.triangles[i + c]];
                        if (c == 1 && i > f) { was = next; continue; }
                        if ((next - was).sqrMagnitude > along.sqrMagnitude * 1.0001f) along = next - was;
                        was = next;
                    }
                }
                if ((a - was).sqrMagnitude > along.sqrMagnitude * 1.0001f) along = a - was;
                along = along.normalized;
                if (along.y < -1e-3f || Mathf.Abs(along.y) <= 1e-3f && along.x + along.z * 0.37f < 0f) along = -along;
                across = Vector3.Cross(n, along).normalized;
            }
            if (along != Vector3.zero && (to - f) / 3 >= RoundEnd - 2)
            {
                Rings(k, made, d, f, to, a, n.normalized);
                f = to;
                continue;
            }
            for (int i = f; i < to; i++)
            {
                int v = k.triangles[i];
                var p = k.vertices[v] - origin;
                if (told) made.triangles.Add(Put(v, 3, k.UvOf(v)));
                else if (along != Vector3.zero) made.triangles.Add(Put(v, 4, new Vector2(Vector3.Dot(p, across) / d.across, Vector3.Dot(p, along) / d.along)));
                else
                {
                    var over = Over(p, axis);
                    made.triangles.Add(Put(v, axis, d.way == Way.Along ? new Vector2(over.y / d.across, over.x / d.along) : new Vector2(over.x / d.across, over.y / d.along)));
                }
            }
            f = to;
        }
        return made;
    }
}
