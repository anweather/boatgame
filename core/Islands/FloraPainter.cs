// Paints a plant of the plant kit (F60) in side view onto a flora canvas: its trunk, stems or runners in its bark colour, its leaves as many soft strokes chosen from its palette's three greens by how each faces the sun, with its undersides, new and dead leaves, other leaf forms, flowers and fruit in the shares its variation gives, combed and leaned by the wind, every choice from Seeded; and the 1.7 m figure that stands beside the plants for scale.
using System.Collections.Generic;
using UnityEngine;

public sealed class FloraLight
{
    public Vector3 sun;
    public Color lit, shaded;
    public bool evening;
    public string name;

    public static readonly FloraLight Noon = new() { name = "noon", sun = new Vector3(-0.25f, 1f, 0.4f).normalized, lit = new Color(1f, 1f, 1f), shaded = new Color(1f, 1f, 1f) };
    public static readonly FloraLight Golden = new() { name = "golden hour", evening = true, sun = new Vector3(-1f, 0.28f, 0.35f).normalized, lit = new Color(1.3f, 0.9f, 0.58f), shaded = new Color(0.55f, 0.6f, 0.82f) };

    public Color Tone(float light) => Color.Lerp(shaded, lit, light);
}

public sealed class FloraPainter
{
    public const float FigureHeight = 1.7f;

    readonly FloraCanvas canvas;
    readonly PlantShape s;
    readonly PlantRecipe r;
    readonly FloraColours pal;
    readonly FloraLight light;
    readonly float x0, y0, scale, tintU, tintV, pick, haze;
    readonly Color hazeColour;
    readonly int seed;
    float halfWide;
    readonly List<Leaf> leaves = new();

    struct Leaf
    {
        public Vector3 at;
        public Vector2 centre, radii, whole, wholeRadii;
        public float size, aspect, angle;
        public int index;
    }

    public FloraPainter(FloraCanvas canvas, PlantShape s, float x, float ground, float scale, FloraLight light, int seed, float tintU = 0.5f, float tintV = 0.5f, float pick = 0.5f, float haze = 0f, Color hazeColour = default)
    {
        this.canvas = canvas;
        this.s = s;
        r = s.recipe;
        pal = FloraPalette.Of(s.Kind);
        this.light = light;
        x0 = x;
        y0 = ground;
        this.scale = scale;
        this.seed = seed;
        this.tintU = tintU;
        this.tintV = tintV;
        this.pick = pick;
        this.haze = haze;
        this.hazeColour = hazeColour;
        halfWide = Mathf.Max(0.05f, s.crownWide * 0.5f);
    }

    float U(int i, int salt) => Seeded.Unit(seed, i, salt);

    Vector2 Bent(Vector2 m)
    {
        float windward = 1f - Mathf.Clamp01((m.x / halfWide + 1f) * 0.5f);
        float y = Mathf.Max(0f, m.y) * (1f - s.comb * 0.55f * windward);
        return new Vector2(m.x + y * Mathf.Tan(s.lean * Mathf.Deg2Rad), y);
    }

    Vector2 Px(Vector2 m)
    {
        var b = Bent(m);
        return new Vector2(x0 + b.x * scale, y0 - b.y * scale);
    }

    Color Final(Color c, float lit)
    {
        var toned = c * light.Tone(lit);
        return Color.Lerp(toned, hazeColour, haze);
    }

    Color LeafColour(Color c) => FloraPalette.Tinted(c, pal.tint, tintU, tintV);

    void Line(Vector2 a, Vector2 b, float w0, float w1, Color c, float lit, float alpha = 1f)
    {
        var pa = Px(a);
        var pb = Px(b);
        canvas.Stroke(pa.x, pa.y, pb.x, pb.y, w0 * scale, w1 * scale, Final(c, lit), alpha);
    }

    void Blob(Vector2 at, float rx, float ry, float angle, Color c, float lit, float alpha = 1f)
    {
        var p = Px(at);
        canvas.Ellipse(p.x, p.y, rx * scale, ry * scale, angle, Final(c, lit), alpha);
    }

    float LightOf(Vector3 n) => Mathf.Clamp01(0.5f + 0.65f * Vector3.Dot(n.normalized, light.sun));

    public void Paint()
    {
        switch (r.crown)
        {
            case PlantCrown.Feather: Palm(); break;
            case PlantCrown.Tuft: Tufts(); break;
            case PlantCrown.Paddles: Paddles(); break;
            case PlantCrown.Vase: Vase(); break;
            case PlantCrown.Fronds: Fronds(); break;
            case PlantCrown.Tussock: Tussock(); break;
            case PlantCrown.Mat: Mat(); break;
            case PlantCrown.Crust: Crust(); break;
            case PlantCrown.Ribbons: Ribbons(); break;
            case PlantCrown.Candelabra: Candelabra(); break;
            case PlantCrown.Haze: Haze(); break;
            default: Crowned(); break;
        }
    }

    float AspectOf(LeafShape l) => l switch
    {
        LeafShape.Oval => 0.5f,
        LeafShape.Spoon => 0.55f,
        LeafShape.Heart => 0.85f,
        LeafShape.Lobed => 0.8f,
        LeafShape.Strap => 0.15f,
        LeafShape.Paddle => 0.3f,
        LeafShape.Needle => 0.08f,
        LeafShape.Pinnate => 0.3f,
        LeafShape.Blade => 0.06f,
        LeafShape.Hoof => 0.9f,
        LeafShape.Fleshy => 0.35f,
        LeafShape.Scale => 1f,
        _ => 0.6f,
    };

    void Crowned()
    {
        float h = s.height, deep = Mathf.Max(0.2f, s.crownDeep * h);
        Vector2 centre;
        Vector2 radii;
        switch (r.crown)
        {
            case PlantCrown.Umbrella:
                radii = new Vector2(halfWide, deep * 0.38f);
                centre = new Vector2(0f, h - radii.y);
                break;
            case PlantCrown.Mound:
                radii = new Vector2(halfWide, h);
                centre = Vector2.zero;
                break;
            case PlantCrown.Column:
                radii = new Vector2(halfWide, deep * 0.5f);
                centre = new Vector2(0f, h - radii.y);
                break;
            default:
                radii = new Vector2(halfWide, deep * 0.5f);
                centre = new Vector2(0f, h - radii.y);
                break;
        }
        bool mound = r.crown == PlantCrown.Mound;
        Trunk(centre, radii, mound);
        float area = Mathf.PI * radii.x * radii.y * (mound ? 0.5f : 1f);
        float leaf = Mathf.Max(0.04f, r.leafLong * s.leafScale);
        float aspect = AspectOf(r.leaf);
        float cover = leaf * leaf * aspect * 0.785f;
        int count = Mathf.Clamp(Mathf.RoundToInt(area * Cover / cover), 24, MostLeaves);
        float size = Mathf.Max(leaf, Mathf.Sqrt(area * Cover / (count * aspect * 0.785f)));
        if (mound) Underpaint(centre, radii, true);
        if (r.crown == PlantCrown.Tiers)
        {
            int layers = s.variation == PlantVariation.Young ? 2 : s.variation == PlantVariation.Old ? 4 : 3;
            int per = count / layers;
            for (int k = 0; k < layers; k++)
            {
                float t = layers == 1 ? 0f : k / (float)(layers - 1);
                var c = new Vector2(0f, h - deep * 0.12f - t * (deep * 0.85f));
                var rr = new Vector2(halfWide * Mathf.Lerp(0.5f, 1f, t), deep * 0.15f);
                Underpaint(c, rr, false);
                for (int i = 0; i < per; i++) AddLeaf(c, rr, size, k * 4000 + i, false, c, rr, 0f);
            }
        }
        else if (mound)
            for (int i = 0; i < count; i++) AddLeaf(centre, radii, size, i, true, centre, radii, 0f);
        else
        {
            int clumps = Mathf.Clamp(3 + Mathf.RoundToInt(radii.x * 0.9f), 3, 12);
            int per = Mathf.Max(8, count / clumps);
            for (int j = 0; j < clumps; j++)
            {
                float a = U(j, 14) * Mathf.PI * 2f, rr = Mathf.Sqrt(U(j, 15)) * 0.55f;
                var c = centre + new Vector2(Mathf.Cos(a) * radii.x, Mathf.Sin(a) * radii.y * 0.8f) * rr;
                if (j == 0) c = centre + new Vector2(0f, radii.y * 0.35f);
                var cr = radii * Mathf.Lerp(0.42f, 0.58f, U(j, 16));
                Underpaint(c, cr, false);
                for (int i = 0; i < per; i++) AddLeaf(c, cr, size, j * 5000 + i, false, centre, radii, (U(j, 17) - 0.5f) * 0.8f);
            }
        }
        DrawLeaves();
    }

    public const float Cover = 2.2f;
    public const int MostLeaves = 2600;

    void Underpaint(Vector2 centre, Vector2 radii, bool mound)
    {
        var shade = LeafColour(pal.shade);
        if (mound)
        {
            for (int k = 0; k < 5; k++)
            {
                float t = (k + 0.5f) / 5f * 2f - 1f;
                float hgt = radii.y * Mathf.Sqrt(Mathf.Max(0f, 1f - t * t));
                Blob(new Vector2(t * radii.x * 0.8f, hgt * 0.45f), radii.x * 0.28f, hgt * 0.45f, 0f, shade, 0.2f);
            }
            return;
        }
        Blob(centre, radii.x * 0.88f, radii.y * 0.85f, 0f, shade, 0.2f);
    }

    void AddLeaf(Vector2 centre, Vector2 radii, float size, int i, bool mound, Vector2 whole, Vector2 wholeRadii, float depth)
    {
        float a = U(i, 1) * Mathf.PI * 2f;
        float rr = Mathf.Sqrt(0.08f + 0.92f * U(i, 2));
        var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        if (mound) d.y = Mathf.Abs(d.y);
        else if (d.y < -0.4f) d.y *= 0.75f;
        var at = centre + new Vector2(d.x * radii.x, d.y * radii.y) * rr;
        float z = Mathf.Sqrt(Mathf.Max(0f, 1f - rr * rr)) * (U(i, 3) * 2f - 1f) + (U(i, 4) - 0.5f) * 0.6f + depth;
        leaves.Add(new Leaf { at = new Vector3(at.x, at.y, z), centre = centre, radii = radii, whole = whole, wholeRadii = wholeRadii, size = size, aspect = AspectOf(r.leaf), angle = a + (U(i, 5) - 0.5f) * 1.2f, index = i });
    }

    void DrawLeaves()
    {
        leaves.Sort((p, q) => p.at.z.CompareTo(q.at.z));
        foreach (var l in leaves)
        {
            var local = new Vector3((l.at.x - l.centre.x) / Mathf.Max(0.01f, l.radii.x), (l.at.y - l.centre.y) / Mathf.Max(0.01f, l.radii.y), l.at.z);
            var n = new Vector3((l.at.x - l.whole.x) / Mathf.Max(0.01f, l.wholeRadii.x), (l.at.y - l.whole.y) / Mathf.Max(0.01f, l.wholeRadii.y), l.at.z);
            float outer = new Vector2(n.x, n.y).magnitude;
            float lit = LightOf(local * 0.6f + n * 0.4f) * Mathf.Lerp(0.7f, 1f, Mathf.Clamp01(new Vector2(local.x, local.y).magnitude + l.at.z * 0.5f));
            float u = U(l.index, 6);
            Color c = LeafOf(l.index, u, lit, outer, n.x, n.y);
            Blob(new Vector2(l.at.x, l.at.y), l.size * 0.5f, l.size * l.aspect * 0.5f, -l.angle, c, lit);
        }
        foreach (var l in leaves)
        {
            var n = new Vector2((l.at.x - l.whole.x) / Mathf.Max(0.01f, l.wholeRadii.x), (l.at.y - l.whole.y) / Mathf.Max(0.01f, l.wholeRadii.y));
            float outer = n.magnitude;
            if (outer > 0.75f && l.at.z > -0.1f && U(l.index, 7) < s.flowerShare && pal.Flowers && FlowersShow()) Flower(new Vector2(l.at.x, l.at.y), l.index);
            else if (outer < 0.9f && n.y < 0.2f && U(l.index, 8) < s.fruitShare && pal.Fruits) Fruit(new Vector2(l.at.x, l.at.y), l.index);
        }
        leaves.Clear();
    }

    bool FlowersShow() => !(light.evening && s.Kind == FloraKind.MorningGlory);

    Color LeafOf(int i, float u, float lit, float outer, float nx, float ny)
    {
        float u2 = U(i, 9);
        Color green = LeafColour(pal.Leaf(lit));
        if (s.Kind == FloraKind.Ti && pick < 0.7f) return Shaded(pal.Form(pick / 0.7f), lit);
        if (s.Kind == FloraKind.Croton && u2 < 0.5f) return Shaded(pal.Form(U(i, 10)), lit);
        if (s.Kind == FloraKind.SeaPurslane && u2 < 0.4f) return Shaded(pal.Form(U(i, 10)), lit);
        if (s.Kind == FloraKind.Lichen && u2 < 0.18f) return Shaded(pal.Form(0f), lit);
        if (s.Kind == FloraKind.Screwpine && pick > 0.5f && u2 < 0.25f) return Shaded(pal.Form(0f), lit);
        if (u < s.deadShare && (outer < 0.75f || ny < -0.3f))
            return s.Kind == FloraKind.TropicalAlmond ? Shaded(pal.Form(U(i, 10)), lit) : Shaded(pal.deadLeaf, lit);
        if (u < s.deadShare + s.newShare && ny > 0f && outer > 0.6f) return Shaded(pal.newLeaf, lit);
        if (u < s.deadShare + s.newShare + s.undersideShare && nx < 0f && outer > 0.5f) return Shaded(pal.underside, lit);
        return green;
    }

    Color Shaded(Color c, float lit) => c * Mathf.Lerp(0.5f, 1.08f, lit);

    float FlowerSize() => s.Kind switch
    {
        FloraKind.RedHibiscus => 0.12f,
        FloraKind.BeachHibiscus => 0.1f,
        FloraKind.Frangipani => 0.08f,
        FloraKind.MorningGlory => 0.07f,
        FloraKind.CoconutPalm => 0.35f,
        FloraKind.Banana => 0.3f,
        FloraKind.Ginger => 0.18f,
        FloraKind.Heliconia => 0.25f,
        FloraKind.DwarfOhia => 0.06f,
        FloraKind.TropicalAlmond => 0.04f,
        FloraKind.BeachMahogany => 0.03f,
        FloraKind.Naupaka => 0.03f,
        FloraKind.PiliGrass => 0.06f,
        _ => 0.05f,
    };

    float FruitSize() => s.Kind switch
    {
        FloraKind.CoconutPalm => 0.25f,
        FloraKind.Breadfruit => 0.2f,
        FloraKind.Screwpine => 0.22f,
        FloraKind.Banana => 0.35f,
        FloraKind.TropicalAlmond => 0.06f,
        FloraKind.BeachMahogany => 0.04f,
        FloraKind.Kukui => 0.05f,
        FloraKind.Aalii => 0.03f,
        FloraKind.Ohelo => 0.015f,
        FloraKind.Naupaka => 0.012f,
        _ => 0.03f,
    };

    Color FlowerColour(int i)
    {
        bool onePerPlant = s.Kind == FloraKind.RedHibiscus || s.Kind == FloraKind.Frangipani || s.Kind == FloraKind.DwarfOhia || s.Kind == FloraKind.Ginger || s.Kind == FloraKind.Heliconia;
        if (s.Kind == FloraKind.BeachHibiscus) return light.evening ? pal.Flower(0.6f + U(i, 11) * 0.39f) : pal.Flower(0.2f);
        return pal.Flower(onePerPlant ? pick : U(i, 11));
    }

    void Flower(Vector2 at, int i)
    {
        float f = FlowerSize();
        var c = FlowerColour(i);
        float lit = 0.75f;
        if (s.Kind == FloraKind.Heliconia || s.Kind == FloraKind.Ginger)
        {
            Blob(at + new Vector2(0f, f * 0.4f), f * 0.18f, f * 0.5f, 0f, c, lit);
            return;
        }
        Blob(at, f * 0.5f, f * 0.42f, 0f, c, lit);
        if (s.Kind == FloraKind.Frangipani) Blob(at, f * 0.16f, f * 0.16f, 0f, pal.Flower(0.45f), lit);
        if (s.Kind == FloraKind.MorningGlory || s.Kind == FloraKind.BeachHibiscus && !light.evening) Blob(at, f * 0.14f, f * 0.14f, 0f, s.Kind == FloraKind.MorningGlory ? FloraPalette.Hex("#6A1E5A") : FloraPalette.Hex("#6A1E24"), lit);
    }

    void Fruit(Vector2 at, int i)
    {
        float f = FruitSize();
        var c = pal.Fruit(U(i, 12));
        if (s.Kind == FloraKind.RedMangrove)
        {
            Line(at, at - new Vector2(0f, 0.3f), 0.02f, 0.015f, c, 0.6f);
            return;
        }
        Blob(at, f * 0.5f, f * 0.5f, 0f, c, 0.6f);
    }

    void Trunk(Vector2 crown, Vector2 radii, bool mound)
    {
        float h = s.height;
        var bark = pal.bark;
        if (mound || r.trunk == PlantTrunk.Canes || r.trunk == PlantTrunk.Runners)
        {
            int stems = Mathf.Max(2, s.stems);
            for (int i = 0; i < stems; i++)
            {
                float x = (U(i, 20) - 0.5f) * radii.x * 0.5f;
                var top = new Vector2((U(i, 21) - 0.5f) * radii.x * 1.3f, h * Mathf.Lerp(0.45f, 0.85f, U(i, 22)));
                Line(new Vector2(x, 0f), top, Mathf.Max(0.02f, h * 0.025f), Mathf.Max(0.01f, h * 0.012f), bark, U(i, 23));
            }
            return;
        }
        float baseW = Mathf.Max(0.1f, h * 0.035f), topW = baseW * 0.55f;
        var foot = Vector2.zero;
        var crownFoot = new Vector2(0f, r.crown == PlantCrown.Tiers ? h - s.crownDeep * h * 0.15f : Mathf.Max(h * 0.25f, crown.y - radii.y * 0.4f));
        if (r.trunk == PlantTrunk.Stilted)
        {
            int roots = 7 + (s.variation == PlantVariation.Old ? 2 : 0);
            var from = new Vector2(0f, h * 0.28f);
            for (int i = 0; i < roots; i++)
            {
                float t = roots == 1 ? 0.5f : i / (float)(roots - 1);
                float x = Mathf.Lerp(-1f, 1f, t) * Mathf.Max(0.5f, radii.x * 0.55f);
                var mid = new Vector2(x * 0.6f, from.y * 0.95f + 0.1f);
                Line(from, mid, baseW * 0.35f, baseW * 0.3f, bark, 0.4f + 0.3f * t);
                Line(mid, new Vector2(x, 0f), baseW * 0.3f, baseW * 0.25f, bark, 0.4f + 0.3f * t);
            }
            foot = from;
        }
        if (r.trunk == PlantTrunk.Buttressed)
            for (int k = -1; k <= 1; k += 2) Line(new Vector2(k * baseW * 2f, 0f), new Vector2(0f, h * 0.2f), baseW * 0.6f, baseW * 0.3f, bark, k < 0 ? 0.7f : 0.4f);
        int segs = r.trunk == PlantTrunk.Gnarled ? 4 : 2;
        var prev = foot;
        for (int k = 1; k <= segs; k++)
        {
            float t = k / (float)segs;
            var next = Vector2.Lerp(foot, crownFoot, t);
            if (r.trunk == PlantTrunk.Gnarled && k < segs) next.x += (U(k, 24) - 0.5f) * h * 0.12f;
            Line(prev, next, Mathf.Lerp(baseW, topW, t - 1f / segs), Mathf.Lerp(baseW, topW, t), bark, 0.55f);
            prev = next;
        }
        int branches = Mathf.Max(2, s.branches);
        for (int i = 0; i < branches; i++)
        {
            float side = branches == 1 ? 0f : Mathf.Lerp(-1f, 1f, i / (float)(branches - 1));
            var tip = crown + new Vector2(side * radii.x * 0.7f, (U(i, 25) - 0.3f) * radii.y * 0.6f);
            var from = Vector2.Lerp(foot, crownFoot, 0.75f + 0.25f * U(i, 26));
            Line(from, tip, topW * 0.75f, topW * 0.25f, bark, side < 0 ? 0.75f : 0.45f);
        }
    }

    void Palm()
    {
        float h = s.height;
        var bark = pal.bark;
        float baseW = Mathf.Max(0.2f, 0.32f * Mathf.Clamp01(h / 8f) + 0.12f), topW = baseW * 0.7f;
        var top = new Vector2(0f, h);
        int segs = 10;
        var prev = Vector2.zero;
        for (int k = 1; k <= segs; k++)
        {
            float t = k / (float)segs;
            var next = new Vector2(Mathf.Sin(t * 1.3f) * h * 0.06f * Mathf.Sign(s.lean + 0.001f), h * t);
            Line(prev, next, Mathf.Lerp(baseW * 1.25f, topW, t - 0.1f), Mathf.Lerp(baseW * 1.25f, topW, t), bark, 0.6f);
            if (k % 2 == 0) Line(next - new Vector2(topW * 0.5f, 0f), next + new Vector2(topW * 0.5f, 0f), 0.05f, 0.05f, bark * 0.7f, 0.4f);
            prev = next;
            top = next;
        }
        int fronds = s.variation == PlantVariation.Young ? 10 : s.variation == PlantVariation.Old ? 18 : 15;
        float len = Mathf.Min(r.leafLong * s.leafScale, h * 0.5f + 0.8f);
        var order = new List<(float z, int i)>();
        for (int i = 0; i < fronds; i++) order.Add((U(i, 30) * 2f - 1f, i));
        order.Sort((a, b) => a.z.CompareTo(b.z));
        if (s.fruitShare > 0f)
        {
            int nuts = s.variation == PlantVariation.Flowering ? 9 : s.variation == PlantVariation.Old ? 6 : 0;
            for (int i = 0; i < nuts; i++)
                Blob(top + new Vector2((U(i, 31) - 0.5f) * 0.8f, -0.2f - U(i, 32) * 0.45f), 0.13f, 0.14f, 0f, pal.Fruit(pick), 0.5f);
        }
        foreach (var (z, i) in order)
        {
            float a = Mathf.Lerp(-150f, 150f, i / (float)(fronds - 1)) + (U(i, 33) - 0.5f) * 18f;
            bool dead = U(i, 34) < s.deadShare && Mathf.Abs(a) > 90f;
            bool fresh = !dead && U(i, 35) < s.newShare + 0.06f && Mathf.Abs(a) < 35f;
            float rad = a * Mathf.Deg2Rad;
            var dir = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
            float droop = dead ? 2.4f : fresh ? 0.1f : 0.9f + Mathf.Abs(a) / 150f;
            float flen = len * (dead ? 0.8f : fresh ? 0.7f : 1f) * Mathf.Lerp(0.85f, 1.1f, U(i, 36));
            var p = top;
            int steps = 9;
            for (int k = 1; k <= steps; k++)
            {
                float t = k / (float)steps;
                var d = (dir + new Vector2(0f, -droop * t)).normalized;
                if (s.comb > 0f) d = (d + new Vector2(s.comb * 0.8f * t, 0f)).normalized;
                var q = p + d * (flen / steps);
                var nrm = new Vector3(d.x, d.y + 0.6f, z);
                float lit = LightOf(nrm);
                Color c = dead ? Shaded(pal.deadLeaf, lit) : fresh ? Shaded(pal.newLeaf, lit) : LeafColour(pal.Leaf(lit));
                if (!dead && !fresh && U(i * 16 + k, 37) < s.undersideShare && d.x < 0f) c = Shaded(pal.underside, lit);
                Line(p, q, 0.06f, 0.05f, c, lit);
                float leaflet = flen * 0.16f * Mathf.Sin(Mathf.PI * Mathf.Min(0.95f, t + 0.08f));
                var side = new Vector2(-d.y, d.x);
                for (int m = 0; m < 3; m++)
                    for (int sgn = -1; sgn <= 1; sgn += 2)
                    {
                        var off = (side * sgn + new Vector2(0f, -0.9f)).normalized * leaflet;
                        var from = Vector2.Lerp(p, q, (m + 0.5f) / 3f);
                        Line(from, from + off, 0.07f, 0.02f, c, lit * (sgn > 0 ? 1f : 0.85f));
                    }
                p = q;
            }
        }
        if (s.flowerShare > 0f && s.variation == PlantVariation.Flowering) Blob(top + new Vector2(0.25f, -0.1f), 0.12f, 0.3f, 0.4f, pal.Flower(0f), 0.7f);
    }

    void Strap(Vector2 from, float angle, float length, float wide, float droop, Color c, float lit)
    {
        var dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
        var p = from;
        int steps = 5;
        for (int k = 1; k <= steps; k++)
        {
            float t = k / (float)steps;
            var d = (dir + new Vector2(s.comb * 0.6f * t, -droop * t)).normalized;
            var q = p + d * (length / steps);
            Line(p, q, wide * Mathf.Lerp(1f, 0.5f, t - 0.2f), wide * Mathf.Lerp(1f, 0.3f, t), c, lit);
            p = q;
        }
    }

    void Tuft(Vector2 at, float length, float wide, int count, int salt)
    {
        var order = new List<(float z, int i)>();
        for (int i = 0; i < count; i++) order.Add((U(salt + i, 40) * 2f - 1f, i));
        order.Sort((a, b) => a.z.CompareTo(b.z));
        foreach (var (z, i) in order)
        {
            float a = Mathf.Lerp(-2.6f, 2.6f, (i + 0.5f) / count) + (U(salt + i, 41) - 0.5f) * 0.3f;
            bool dead = U(salt + i, 42) < s.deadShare && Mathf.Abs(a) > 1.6f;
            float lit = LightOf(new Vector3(Mathf.Sin(a), Mathf.Cos(a) + 0.4f, z));
            float u = U(salt + i, 43);
            Color c = dead ? Shaded(pal.deadLeaf, lit) : LeafOf(salt + i, u + s.deadShare, lit, 1f, Mathf.Sin(a), Mathf.Cos(a));
            Strap(at, dead ? Mathf.Sign(a) * 2.9f : a, length * Mathf.Lerp(0.8f, 1.05f, U(salt + i, 44)), wide, dead ? 0.2f : 0.35f + Mathf.Abs(a) * 0.15f, c, lit);
        }
    }

    void Tufts()
    {
        float h = s.height;
        var bark = pal.bark;
        float len = Mathf.Min(r.leafLong * s.leafScale, h * 0.45f);
        if (r.trunk == PlantTrunk.Stilted)
        {
            float baseW = Mathf.Max(0.12f, h * 0.04f);
            var from = new Vector2(0f, h * 0.22f);
            for (int i = 0; i < 7; i++)
            {
                float x = Mathf.Lerp(-1f, 1f, i / 6f) * h * 0.13f;
                Line(from, new Vector2(x, 0f), baseW * 0.4f, baseW * 0.35f, bark, 0.4f + 0.06f * i);
            }
            var fork = new Vector2(0f, h * 0.6f);
            Line(from, fork, baseW, baseW * 0.8f, bark, 0.55f);
            int arms = Mathf.Max(1, s.branches);
            for (int k = 0; k < arms; k++)
            {
                float side = arms == 1 ? 0f : Mathf.Lerp(-1f, 1f, k / (float)(arms - 1));
                var tip = fork + new Vector2(side * s.crownWide * 0.35f, h * 0.4f - len * 0.4f - Mathf.Abs(side) * 0.3f);
                Line(fork, tip, baseW * 0.7f, baseW * 0.5f, bark, side < 0 ? 0.7f : 0.45f);
                Tuft(tip, len, r.leafWide * 1.5f, 16, k * 100);
                if (s.fruitShare > 0f && U(k, 45) < s.fruitShare * 4f)
                    Blob(tip + new Vector2(0.15f, -0.3f), FruitSize() * 0.55f, FruitSize() * 0.75f, 0f, pal.Fruit(U(k, 46)), 0.6f);
            }
            return;
        }
        int stems = Mathf.Max(1, s.stems);
        for (int i = 0; i < stems; i++)
        {
            var top = new Vector2((i - (stems - 1) * 0.5f) * 0.18f + (U(i, 47) - 0.5f) * 0.2f, h * Mathf.Lerp(0.6f, 0.95f, U(i, 48)) - len * 0.3f);
            Line(new Vector2((i - (stems - 1) * 0.5f) * 0.06f, 0f), top, 0.05f, 0.035f, bark, 0.5f);
            Tuft(top, len, r.leafWide * 1.2f, 14, i * 100);
            if (s.flowerShare > 0f && s.variation == PlantVariation.Flowering) Blob(top + new Vector2(0.1f, 0.2f), 0.06f, 0.18f, 0.3f, pal.Flower(0f), 0.7f);
        }
    }

    void Paddles()
    {
        float h = s.height;
        var bark = pal.bark;
        int stems = Mathf.Max(1, s.stems);
        bool banana = r.trunk == PlantTrunk.FalseStem;
        for (int i = 0; i < stems; i++)
        {
            float x = (i - (stems - 1) * 0.5f) * (banana ? 0.45f : 0.12f) + (U(i, 50) - 0.5f) * 0.15f;
            float sh = h * (banana ? Mathf.Lerp(0.7f, 1f, U(i, 51)) : Mathf.Lerp(0.6f, 1f, U(i, 51)));
            if (i > 0 && banana) sh *= 0.75f;
            var top = new Vector2(x + (U(i, 52) - 0.5f) * 0.3f, banana ? sh * 0.55f : sh * 0.8f);
            Line(new Vector2(x, 0f), top, banana ? 0.24f : 0.03f, banana ? 0.18f : 0.02f, bark, 0.5f);
            if (banana)
            {
                for (int d = 0; d < 3; d++)
                    if (U(i * 8 + d, 53) < s.deadShare * 2.5f) Strap(top - new Vector2(0f, 0.1f * d), (d % 2 == 0 ? 1f : -1f) * 2.85f, sh * 0.35f, 0.14f, 0.05f, pal.deadLeaf * 0.9f, 0.45f);
                int n = s.variation == PlantVariation.Young ? 5 : 8;
                float len = Mathf.Min(r.leafLong * s.leafScale, sh * 0.55f);
                for (int k = 0; k < n; k++)
                {
                    float a = Mathf.Lerp(-1.4f, 1.4f, (k + 0.5f) / n) + (U(i * 20 + k, 54) - 0.5f) * 0.3f;
                    float lit = LightOf(new Vector3(Mathf.Sin(a), Mathf.Cos(a) + 0.3f, U(i * 20 + k, 55) - 0.5f));
                    var dir = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                    var c = LeafColour(pal.Leaf(lit));
                    var mid = top + (dir + new Vector2(0f, -0.25f)).normalized * len * 0.5f;
                    float ang = Mathf.Atan2(-(dir.y - 0.25f), dir.x);
                    Blob(mid, len * 0.5f, r.leafWide * 0.5f * s.leafScale, ang, c, lit);
                    Line(top, top + (dir + new Vector2(0f, -0.25f)).normalized * len, 0.03f, 0.015f, pal.underside, lit * 0.9f);
                    for (int t = 1; t < 5; t++)
                        if (U(i * 100 + k * 8 + t, 56) < 0.45f + s.comb * 0.4f)
                        {
                            var cut = top + (dir + new Vector2(0f, -0.25f)).normalized * len * (t / 5f);
                            var side = new Vector2(-dir.y, dir.x);
                            Line(cut, cut + side * r.leafWide * 0.5f, 0.02f, 0.02f, hazeColour.a > 0f ? hazeColour : FloraPalette.Hex("#F4F0E6"), 1f, 0.5f);
                        }
                }
                if (s.variation == PlantVariation.Flowering && i == 0)
                {
                    var hang = top + new Vector2(0.45f, -0.2f);
                    Line(top, hang, 0.05f, 0.04f, bark, 0.5f);
                    Blob(hang + new Vector2(0f, 0.15f), 0.2f, 0.28f, 0f, pal.Fruit(0f), 0.6f);
                    Blob(hang - new Vector2(0f, 0.3f), 0.1f, 0.17f, 0f, pal.Flower(0f), 0.6f);
                }
            }
            else
            {
                int n = Mathf.Max(3, Mathf.RoundToInt(sh / 0.35f));
                for (int k = 0; k < n; k++)
                {
                    float t = (k + 1f) / (n + 1f);
                    var at = new Vector2(x, 0f) + (top - new Vector2(x, 0f)) * t;
                    float side = k % 2 == 0 ? 1f : -1f;
                    float lit = LightOf(new Vector3(side, 0.6f, U(i * 20 + k, 57) - 0.5f));
                    float len = Mathf.Min(r.leafLong * s.leafScale, sh * 0.4f);
                    var dir = new Vector2(side * 0.8f, 0.6f).normalized;
                    var c = LeafOf(i * 20 + k, U(i * 20 + k, 58), lit, 1f, side, 0.6f);
                    Blob(at + dir * len * 0.5f, len * 0.5f, r.leafWide * 0.5f, Mathf.Atan2(-dir.y, dir.x), c, lit);
                }
                if (s.flowerShare > 0f && (s.variation == PlantVariation.Flowering || U(i, 59) < s.flowerShare * 3f) && s.variation != PlantVariation.Young)
                {
                    var c = FlowerColour(i);
                    if (s.Kind == FloraKind.Heliconia)
                        for (int b = 0; b < 4; b++)
                            Blob(top + new Vector2((b % 2 == 0 ? 0.08f : -0.08f), -0.12f * b - 0.1f), 0.1f, 0.04f, b % 2 == 0 ? 0.5f : -0.5f, c, 0.75f);
                    else Blob(top + new Vector2(0f, 0.12f), 0.05f, 0.13f, 0f, c, 0.75f);
                }
            }
        }
    }

    void Vase()
    {
        float h = s.height;
        int n = s.variation == PlantVariation.Young ? 9 : 15;
        var order = new List<(float z, int i)>();
        for (int i = 0; i < n; i++) order.Add((U(i, 60) * 2f - 1f, i));
        order.Sort((a, b) => a.z.CompareTo(b.z));
        foreach (var (z, i) in order)
        {
            float a = Mathf.Lerp(-1.2f, 1.2f, (i + 0.5f) / n);
            float lit = LightOf(new Vector3(Mathf.Sin(a), Mathf.Cos(a), z));
            var c = U(i, 61) < s.deadShare ? Shaded(pal.deadLeaf, lit) : LeafColour(pal.Leaf(lit));
            Strap(new Vector2(0f, 0.05f), a, h * 1.05f, r.leafWide * s.leafScale, 0.15f + Mathf.Abs(a) * 0.35f, c, lit);
            Strap(new Vector2(0f, 0.05f), a, h * 0.95f, 0.012f, 0.15f + Mathf.Abs(a) * 0.35f, pal.bark, 0.4f);
        }
        Blob(new Vector2(0f, 0.12f), 0.15f, 0.08f, 0f, pal.deadLeaf * 0.7f, 0.4f);
    }

    void Frond(Vector2 from, float angle, float length, float droop, Color c, float lit, float pinna)
    {
        var dir = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
        var p = from;
        int steps = 8;
        for (int k = 1; k <= steps; k++)
        {
            float t = k / (float)steps;
            var d = (dir + new Vector2(s.comb * 0.7f * t, -droop * t)).normalized;
            var q = p + d * (length / steps);
            Line(p, q, 0.025f, 0.015f, c * 0.8f, lit);
            float pl = pinna * Mathf.Sin(Mathf.PI * Mathf.Min(0.97f, t + 0.05f));
            var side = new Vector2(-d.y, d.x);
            for (int sgn = -1; sgn <= 1; sgn += 2)
            {
                var off = (side * sgn * 0.9f + d * 0.4f).normalized * pl;
                var m = Vector2.Lerp(p, q, 0.5f);
                Line(m, m + off, Mathf.Max(0.03f, pl * 0.35f), 0.01f, c, lit * (sgn > 0 ? 1f : 0.85f));
            }
            p = q;
        }
    }

    void Fronds()
    {
        float h = s.height;
        int n = s.variation == PlantVariation.Young ? 6 : s.variation == PlantVariation.Old ? 12 : 9;
        float len = Mathf.Max(h * 1.1f, 0.3f);
        for (int i = 0; i < 3; i++)
            if (U(i, 62) < s.deadShare * 3f) Frond(new Vector2(0f, 0.05f), (i - 1) * 1.6f + (i == 1 ? 1.4f : 0f), len * 0.8f, 1.2f, pal.deadLeaf, 0.4f, len * 0.12f);
        var order = new List<(float z, int i)>();
        for (int i = 0; i < n; i++) order.Add((U(i, 63) * 2f - 1f, i));
        order.Sort((a, b) => a.z.CompareTo(b.z));
        foreach (var (z, i) in order)
        {
            float a = Mathf.Lerp(-1.3f, 1.3f, (i + 0.5f) / n) + (U(i, 64) - 0.5f) * 0.2f;
            float lit = LightOf(new Vector3(Mathf.Sin(a), Mathf.Cos(a) + 0.3f, z));
            bool fresh = U(i, 65) < s.newShare && Mathf.Abs(a) < 0.6f;
            var c = fresh ? Shaded(pal.newLeaf, lit) : LeafColour(pal.Leaf(lit));
            Frond(new Vector2(0f, 0.05f), a, len * (fresh ? 0.7f : 1f), fresh ? 0.2f : 0.5f + Mathf.Abs(a) * 0.4f, c, lit, len * (r.leafWide / Mathf.Max(0.1f, r.leafLong)) * 0.6f);
        }
    }

    void Tussock()
    {
        float h = s.height;
        int n = s.variation == PlantVariation.Young ? 30 : 60;
        for (int i = 0; i < n; i++)
        {
            float a = (U(i, 70) - 0.5f) * 1.6f;
            float len = h * Mathf.Lerp(0.6f, 1.15f, U(i, 71));
            float lit = LightOf(new Vector3(Mathf.Sin(a), Mathf.Cos(a), U(i, 72) - 0.5f));
            Color c = U(i, 73) < s.deadShare ? Shaded(pal.deadLeaf, lit) : LeafColour(pal.Leaf(lit));
            var foot = new Vector2((U(i, 74) - 0.5f) * s.crownWide * 0.35f, 0f);
            var dir = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            var mid = foot + dir * len * 0.55f;
            var tip = mid + (dir + new Vector2(Mathf.Sign(a) * 0.4f + s.comb * 0.8f, -0.2f)).normalized * len * 0.45f;
            Line(foot, mid, 0.012f, 0.009f, c, lit);
            Line(mid, tip, 0.009f, 0.003f, c, lit);
            if (s.flowerShare > 0f && U(i, 75) < s.flowerShare * (s.variation == PlantVariation.Flowering ? 2f : 1f) && s.variation != PlantVariation.Young)
                Line(tip, tip + new Vector2(0.06f + s.comb * 0.05f, 0.08f), 0.01f, 0.004f, pal.Flower(0f), 0.4f);
        }
    }

    void Mat()
    {
        float h = s.height, w = s.crownWide;
        if (r.trunk == PlantTrunk.Runners)
        {
            int runners = 3 + (s.variation == PlantVariation.Old ? 2 : 0);
            for (int i = 0; i < runners; i++)
            {
                float reach = w * Mathf.Lerp(0.3f, 0.5f, U(i, 80));
                Line(new Vector2(-reach, 0.02f), new Vector2(reach, 0.03f), 0.02f, 0.015f, pal.bark, 0.5f);
            }
        }
        if (s.Kind == FloraKind.Uluhe) Blob(new Vector2(0f, h * 0.3f), w * 0.48f, h * 0.35f, 0f, pal.deadLeaf, 0.4f);
        var centre = new Vector2(0f, 0f);
        var radii = new Vector2(w * 0.5f, h);
        float leaf = Mathf.Max(0.03f, r.leafLong * s.leafScale);
        float area = Mathf.PI * radii.x * radii.y * 0.5f;
        float aspect = AspectOf(r.leaf);
        int count = Mathf.Clamp(Mathf.RoundToInt(area * Cover / (leaf * leaf * aspect * 0.785f)), 30, MostLeaves);
        float size = Mathf.Max(leaf, Mathf.Sqrt(area * Cover / (count * aspect * 0.785f)));
        for (int i = 0; i < count; i++)
        {
            float x = (U(i, 81) * 2f - 1f);
            float y = (1f - x * x) * U(i, 82) * h + 0.01f;
            leaves.Add(new Leaf { at = new Vector3(x * radii.x, y, U(i, 83) * 2f - 1f), centre = centre, radii = radii, whole = centre, wholeRadii = radii, size = size, aspect = AspectOf(r.leaf), angle = (U(i, 84) - 0.5f) * 2.4f, index = i });
        }
        DrawLeaves();
    }

    void Crust()
    {
        float w = Mathf.Max(0.5f, s.crownWide * 0.05f + 0.5f);
        var rock = pal.bark;
        Blob(new Vector2(0f, w * 0.18f), w * 0.5f, w * 0.22f, 0f, rock, 0.35f);
        Blob(new Vector2(-w * 0.08f, w * 0.26f), w * 0.36f, w * 0.14f, 0f, rock * 1.25f, 0.75f);
        int n = s.variation == PlantVariation.Young ? 14 : s.variation == PlantVariation.Old ? 60 : 30;
        for (int i = 0; i < n; i++)
        {
            float x = (U(i, 90) * 2f - 1f) * w * 0.42f;
            float top = w * 0.18f + w * 0.2f * Mathf.Sqrt(Mathf.Max(0f, 1f - (x / (w * 0.5f)) * (x / (w * 0.5f))));
            float y = top - U(i, 91) * w * 0.12f * (1f - s.comb * 0.5f);
            float lit = Mathf.Clamp01(0.4f + (y - w * 0.18f) / (w * 0.2f) * 0.6f);
            var c = U(i, 92) < 0.18f ? Shaded(pal.Form(0f), lit) : LeafColour(pal.Leaf(lit));
            Blob(new Vector2(x, y), 0.03f + U(i, 93) * 0.04f, 0.015f + s.height * 0.3f, 0f, c, lit);
        }
    }

    void Ribbons()
    {
        float h = s.height;
        int n = s.variation == PlantVariation.Young ? 20 : 45;
        float w = Mathf.Max(0.4f, s.crownWide * 0.08f);
        for (int i = 0; i < n; i++)
        {
            var foot = new Vector2((U(i, 95) - 0.5f) * w, 0f);
            float len = h * Mathf.Lerp(0.5f, 1.1f, U(i, 96));
            float lean = (U(i, 97) - 0.5f) * 0.5f + s.comb * 0.8f;
            var mid = foot + new Vector2(lean * len * 0.3f, len * 0.5f);
            var tip = mid + new Vector2(lean * len * 0.6f, len * 0.45f);
            float lit = Mathf.Lerp(0.3f, 0.95f, U(i, 98));
            var c = U(i, 99) < s.deadShare ? Shaded(pal.deadLeaf, lit) : LeafColour(pal.Leaf(lit));
            Line(foot, mid, 0.008f, 0.008f, c, lit);
            Line(mid, tip, 0.008f, 0.004f, c, lit);
        }
    }

    void Candelabra()
    {
        float h = s.height;
        var bark = pal.bark;
        float baseW = Mathf.Max(0.1f, h * 0.045f);
        var fork = new Vector2(0f, h * 0.3f);
        Line(Vector2.zero, fork, baseW, baseW * 0.85f, bark, 0.6f);
        int arms = Mathf.Max(2, s.branches);
        var tips = new List<Vector2>();
        for (int k = 0; k < arms; k++)
        {
            float side = Mathf.Lerp(-1f, 1f, k / (float)(arms - 1));
            var knee = fork + new Vector2(side * halfWide * 0.5f, h * 0.25f + U(k, 100) * h * 0.1f);
            Line(fork, knee, baseW * 0.7f, baseW * 0.55f, bark, side < 0 ? 0.75f : 0.45f);
            for (int j = -1; j <= 1; j += 2)
            {
                var tip = knee + new Vector2(j * halfWide * 0.22f + side * halfWide * 0.2f, h * 0.3f * Mathf.Lerp(0.7f, 1f, U(k * 2 + j + 9, 101)));
                Line(knee, tip, baseW * 0.5f, baseW * 0.4f, bark, j < 0 ? 0.75f : 0.45f);
                tips.Add(tip);
            }
        }
        float len = Mathf.Min(r.leafLong * s.leafScale, h * 0.18f);
        int idx = 0;
        foreach (var tip in tips)
        {
            for (int i = 0; i < 9; i++)
            {
                float a = Mathf.Lerp(-1.9f, 1.9f, (i + 0.5f) / 9f);
                float lit = LightOf(new Vector3(Mathf.Sin(a), Mathf.Cos(a) + 0.3f, U(idx * 20 + i, 102) - 0.5f));
                var dir = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                var c = LeafOf(idx * 20 + i, U(idx * 20 + i, 103), lit, 1f, dir.x, dir.y);
                Blob(tip + dir * len * 0.5f, len * 0.5f, r.leafWide * 0.5f * s.leafScale, Mathf.Atan2(-dir.y, dir.x), c, lit);
            }
            if (s.flowerShare > 0f && s.variation != PlantVariation.Young && U(idx, 104) < s.flowerShare * 3f + 0.2f)
                for (int f = 0; f < 5; f++)
                    Flower(tip + new Vector2((U(idx * 8 + f, 105) - 0.5f) * 0.3f, 0.12f + U(idx * 8 + f, 106) * 0.15f), idx * 8 + f);
            idx++;
        }
    }

    void Haze()
    {
        float h = s.height, deep = s.crownDeep * h;
        var radii = new Vector2(halfWide, deep * 0.5f);
        var centre = new Vector2(0f, h - radii.y);
        Trunk(centre, radii, false);
        int n = Mathf.Clamp(Mathf.RoundToInt(radii.x * radii.y * 40f), 200, 2200);
        for (int i = 0; i < n; i++)
        {
            float a = U(i, 110) * Mathf.PI * 2f, rr = Mathf.Sqrt(U(i, 111));
            var at = centre + new Vector2(Mathf.Cos(a) * radii.x, Mathf.Sin(a) * radii.y) * rr;
            float z = U(i, 112) * 2f - 1f;
            float lit = LightOf(new Vector3(Mathf.Cos(a) * rr, Mathf.Sin(a) * rr, z));
            var c = U(i, 113) < s.deadShare * 0.5f ? Shaded(pal.deadLeaf, lit) : LeafColour(pal.Leaf(lit));
            float len = 0.5f * s.leafScale;
            Line(at, at + new Vector2(0.08f + s.comb * 0.2f, -len), 0.04f, 0.012f, c, lit, 0.9f);
        }
    }

    public static void Figure(FloraCanvas canvas, float x, float ground, float scale, Color ink)
    {
        float S(float m) => m * scale;
        canvas.Ellipse(x, ground - S(1.6f), S(0.11f), S(0.12f), 0f, ink);
        canvas.Stroke(x, ground - S(1.46f), x, ground - S(0.86f), S(0.34f), S(0.28f), ink);
        canvas.Stroke(x - S(0.08f), ground - S(0.88f), x - S(0.11f), ground, S(0.13f), S(0.1f), ink);
        canvas.Stroke(x + S(0.08f), ground - S(0.88f), x + S(0.11f), ground, S(0.13f), S(0.1f), ink);
        canvas.Stroke(x - S(0.17f), ground - S(1.4f), x - S(0.24f), ground - S(0.82f), S(0.09f), S(0.07f), ink);
        canvas.Stroke(x + S(0.17f), ground - S(1.4f), x + S(0.24f), ground - S(0.82f), S(0.09f), S(0.07f), ink);
    }

    public static float Reach(PlantShape s) => s.recipe.crown switch
    {
        PlantCrown.Feather => Mathf.Min(s.recipe.leafLong * s.leafScale, s.height * 0.5f + 0.8f) * 1.1f + s.height * 0.1f,
        PlantCrown.Crust => 0.6f,
        PlantCrown.Ribbons => Mathf.Max(0.4f, s.crownWide * 0.08f),
        PlantCrown.Tussock => s.height * 0.8f,
        PlantCrown.Fronds => s.height * 1.1f,
        PlantCrown.Vase => s.height * 1.05f,
        PlantCrown.Tuft => s.crownWide * 0.5f + s.height * 0.3f,
        _ => s.crownWide * 0.5f + s.height * Mathf.Abs(Mathf.Tan(s.lean * Mathf.Deg2Rad)),
    };

    public static float Top(PlantShape s) => s.recipe.crown == PlantCrown.Crust ? 0.35f : s.height * (s.recipe.crown == PlantCrown.Tussock ? 1.15f : s.recipe.crown == PlantCrown.Vase || s.recipe.crown == PlantCrown.Fronds ? 1.0f : 1f);
}
