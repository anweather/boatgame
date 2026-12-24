// The plan of the first quarter of the city under the sea (brief 316): which house hangs, stands or lies where, the lamps along the deep street, the pens on the top, the market in the grotto's light, the bells of air, and what is laid in and round each house. No seed but each house's own number.
using System.Collections.Generic;
using UnityEngine;

public sealed class DeepTown
{
    public readonly List<DeepHome> homes = new();
    public readonly DeepCurrents currents = new();
    public readonly List<DeepHome.Rod_> rods = new();
    public readonly List<DeepHome.Cloth> cloths = new();
    public readonly List<DeepHome.Lamp> lamps = new();
    public readonly List<DeepHome.Good> goods = new();
    public readonly List<(Vector3 at, float wide, float high)> pens = new();
    public readonly List<(Vector3 at, float wide)> hung = new();

    public static readonly Color Ochre = new(0.84f, 0.62f, 0.28f), Rose = new(0.86f, 0.48f, 0.5f), Violet = new(0.76f, 0.58f, 0.7f), Cream = new(0.88f, 0.8f, 0.62f), Olive = new(0.42f, 0.44f, 0.18f), Gold = new(0.72f, 0.6f, 0.22f), Pale = new(0.86f, 0.82f, 0.72f), Teal = new(0.24f, 0.55f, 0.52f), Brick = new(0.72f, 0.24f, 0.16f), Tan = new(0.72f, 0.64f, 0.44f);
    static readonly Color[] Living = { Ochre, Rose, Violet, Cream, new(0.62f, 0.6f, 0.36f), new(0.78f, 0.48f, 0.34f) };

    public DeepTown()
    {
        Nests();
        Heaps();
        Halls();
        Shelves();
        Pipes();
        Wreck();
        Market();
        Pens();
        StreetLamps();
        Bells();
        Skull();
        Green();
        Chapels();
        Planted();
        Garlands();
        Hung();
        Beyond();
        foreach (var h in homes) h.Settled();
        foreach (var h in homes) if (h.kitchen is { } over && DeepRock.Off(h.World(over + Vector3.up * 0.3f)) < 0.3f) NoChimney(h, over);
        Yards();
    }

    DeepHome New(DeepKind kind, string who, Vector3 at, float yaw)
    {
        int n = homes.Count;
        var h = new DeepHome { kind = kind, who = who, at = at, yaw = yaw, seed = 31900 + n * 17, colour = Living[(n * 5 + 1) % Living.Length], second = Living[(n * 3 + 2) % Living.Length] };
        homes.Add(h);
        return h;
    }

    static Vector3[] Bow(Vector3 a, Vector3 mid, Vector3 b, int n = 15)
    {
        var line = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (n - 1f);
            line[i] = a * ((1f - t) * (1f - t)) + mid * (2f * t * (1f - t)) + b * (t * t);
        }
        return line;
    }

    static DeepHome.Rod_ Rib(Vector3 a, Vector3 mid, Vector3 b, float thick, float tip) => new() { at = Bow(a, mid, b), thick = thick, tip = tip, stuff = DeepStuff.Bone, colour = Pale };

    static DeepHome.Rod_ Cord(Vector3 a, Vector3 b, float sag = 0f, float gives = 0f) => new() { at = Bow(a, (a + b) * 0.5f + Vector3.down * sag, b, 6), thick = 0.022f, tip = 0.022f, stuff = DeepStuff.Cord, colour = Tan, gives = gives };

    static void Lit(DeepHome h, Vector3 at, bool ember, float strong)
    {
        h.lamps.Add(new DeepHome.Lamp { at = at, ember = ember, strong = strong });
        h.rods.Add(Cord(at + Vector3.up * 0.16f, at + Vector3.up * 0.75f));
    }

    static void Sling(DeepHome h, Vector3 a, Vector3 b, Color c)
    {
        h.rods.Add(Cord(a + Vector3.up * 0.5f + (a - b) * 0.12f, a));
        h.rods.Add(Cord(b + Vector3.up * 0.5f + (b - a) * 0.12f, b));
        h.goods.Add(new DeepHome.Good { at = (a + b) * 0.5f, shape = "hammock", size = (b - a).magnitude, colour = c, turn = -Mathf.Atan2(b.z - a.z, b.x - a.x) * Mathf.Rad2Deg });
    }

    static void Hung(DeepHome h, Vector3 at, float up, string shape, float size, Color c)
    {
        float gives = shape is "float" or "bladder" ? Mathf.Min(0.9f, up * 0.4f) : 0f;
        var string_ = Cord(at, at + Vector3.up * up, 0f, gives);
        string_.thick = string_.tip = 0.011f;
        h.rods.Add(string_);
        h.goods.Add(new DeepHome.Good { at = at + Vector3.up * up, shape = shape, size = size, colour = c, turn = at.x * 40f, gives = gives });
    }

    static void Lies(DeepHome h, Vector3 at, string shape, float size, Color c, float turn = 0f) => h.goods.Add(new DeepHome.Good { at = at, shape = shape, size = size, colour = c, turn = turn });

    void Curtain(DeepHome h, Vector3 a, Vector3 b, float long_, int n, DeepStuff stuff = DeepStuff.Kelp)
    {
        h.rods.Add(new DeepHome.Rod_ { at = new[] { a, b }, thick = 0.035f, tip = 0.035f, stuff = DeepStuff.Bone, colour = Pale });
        for (int i = 0; i < n; i++)
        {
            float t = 0.66f * (i + 0.5f + 0.5f * (h.U(20 + i) - 0.5f)) / n, w = 0.36f / n;
            var c = i % 4 == 0 ? Gold : Olive;
            h.cloths.Add(new DeepHome.Cloth { a = Vector3.Lerp(a, b, t - w), b = Vector3.Lerp(a, b, t + w), fall = Vector3.down * long_ * (1.1f + 0.45f * h.U(40 + i)), stuff = stuff, colour = c * (0.8f + 0.4f * h.U(60 + i)), gives = 0.6f });
        }
    }

    void Nest(string who, float x, float y, float out_, int kindSide, bool roof, float size, Vector3? free = null, float turned = 0f)
    {
        float tilt = (DeepRock.Edge(x + 3f) - DeepRock.Edge(x - 3f)) / 6f;
        var h = New(DeepKind.Nest, who, free ?? DeepRock.OnWall(x, y, out_), free == null ? -Mathf.Atan(tilt) * Mathf.Rad2Deg : turned);
        float s = size, k = kindSide;
        h.eggs.Add((Vector3.zero, new Vector3(3f, 2.4f, 2.8f) * s));
        h.eggs.Add((new Vector3(-2.3f * k, 1.55f, -0.3f) * s, new Vector3(1.95f, 1.7f, 1.85f) * s));
        if (h.U(1) > 0.35f) h.eggs.Add((new Vector3(-1.7f * k, -1.5f, 0.5f) * s, new Vector3(1.5f, 1.2f, 1.4f) * s));
        h.floor = -1.35f * s;
        for (int i = 0; i < 3; i++) h.stalks.Add((new Vector3((i - 1) * 1.5f, 0.6f + 1.1f * h.U(3 + i), -1.6f) * s, new Vector3((i - 1) * 2.4f, 1.4f + 1.8f * h.U(6 + i), -5f) * s, 0.45f * s, 0.95f * s));
        h.stalks.Add((new Vector3(0.4f, -1.5f, -1.2f) * s, new Vector3(0.2f, -3f, -4.6f) * s, 0.6f * s, 1.1f * s));
        h.open.Add((new Vector3(2.75f * k, 0.15f, 1.1f) * s, new Vector3(1.5f, 1.25f, 1.5f) * s));
        var way = roof ? new Vector3(0.25f * k, 0.95f, 0.2f).normalized : new Vector3(-0.35f * k, 0.05f, 1f).normalized;
        h.holes.Add(new DeepHome.Hole { at = roof ? new Vector3(0.6f * k, 2.3f, 0.5f) * s : new Vector3(-0.95f * k, 0.12f, 2.68f) * s, way = way, wide = 0.62f, rim = true });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(-3.2f * k, 1.9f, 1.2f) * s, way = new Vector3(-0.75f * k, 0.1f, 0.65f).normalized, wide = 0.3f, rim = true });
        h.bowls.Add((new Vector3(0.8f * k, h.floor + 0.05f, -1.2f), 0.55f));
        h.bowls.Add((new Vector3(-0.5f * k, h.floor + 0.05f, -1.6f), 0.4f));
        for (int i = 0; i < 3; i++)
        {
            float a = (-0.16f + 0.86f * i) * k * s;
            float r = Mathf.Sqrt(Mathf.Max(0.1f, 1f - a * a / (9f * s * s)));
            h.rods.Add(Rib(new Vector3(a * 1.15f, -2.3f * s * r, 1.9f * s * r), new Vector3(a * 1.3f, 1.2f * s, 5.1f * s * r), new Vector3(a, 2.62f * s * r, -1.2f * s), 0.12f, 0.08f));
        }
        Veranda(h, kindSide, s);
        Curtain(h, new Vector3(1.55f * k, 1.5f, 2.35f) * s, new Vector3(3.1f * k, 1.25f, 0.2f) * s, 1.3f * s, 10);
        Lit(h, new Vector3(0.1f * k, 0.95f, -0.3f) * s, true, 1f);
        Pane(h, new Vector3(-3.2f * k, 1.9f, 1.2f) * s, new Vector3(-0.75f * k, 0.1f, 0.65f), 0.3f, h.U(12) > 0.25f);
        Pane(h, new Vector3(-2.62f * k, 0.95f, 1.36f) * s, new Vector3(-0.22f * k, -0.05f, 1f), 0.24f, h.U(12) > 0.25f);
        if (roof)
        {
            Pane(h, new Vector3(0.1f * k, -0.35f, 2.78f) * s, new Vector3(0f, 0.05f, 1f), 0.33f, true);
            Beside(h, new Vector3(1.55f * k, 1.7f, 0.9f) * s, new Vector3(1.6f * k, 3.4f, 1f) * s);
        }
        else
        {
            Beside(h, new Vector3(-1.95f * k, 0.6f, 1.5f) * s, new Vector3(-2.05f * k, 1.15f, 2.75f) * s);
            Doorstep(h, new Vector3(-1f * k * s, 0.12f * s - 1.2f, 2.72f * s), kindSide);
            Hood(h, new Vector3(-0.98f * k * s, 0.12f * s + 0.98f, 2.55f * s));
        }
        Kitchen(h, new Vector3(-2.75f * k, 2.7f, -0.55f) * s, new Vector3(-2.95f * k, 4.1f, -0.6f) * s);
        Sling(h, new Vector3(-2.9f * k, 1.3f, 0.45f) * s, new Vector3(-1.7f * k, 1.35f, -1.35f) * s, h.second);
        if (h.U(9) > 0.4f) Sling(h, new Vector3(-3.1f * k, 2.1f, -0.2f) * s, new Vector3(-2.2f * k, 2.1f, -1.4f) * s, h.colour);
        Furnished(h, kindSide, s);
        h.rooms.Add(new Vector3(0.3f * k, 0f, 0.1f) * s);
        h.rooms.Add(new Vector3(-2.2f * k, 1.95f, -0.1f) * s);
    }

    static void Pane(DeepHome h, Vector3 at, Vector3 way, float wide, bool lit)
    {
        way = way.normalized;
        if (!h.holes.Exists(o => (o.at - at).magnitude < 0.1f)) h.holes.Add(new DeepHome.Hole { at = at, way = way, wide = wide, rim = true });
        h.panes.Add((at - way * 0.1f, way, wide + 0.03f, lit));
        var side = Vector3.Cross(Vector3.up, way).normalized;
        var up = Vector3.Cross(way, side);
        foreach (var bar in new[] { side, up }) h.rods.Add(new DeepHome.Rod_ { at = new[] { at - way * 0.05f - bar * (wide + 0.05f), at - way * 0.02f, at - way * 0.05f + bar * (wide + 0.05f) }, thick = 0.032f, tip = 0.032f, stuff = DeepStuff.Bone, colour = Pale * 0.8f });
    }

    static void Beside(DeepHome h, Vector3 root, Vector3 at)
    {
        h.lamps.Add(new DeepHome.Lamp { at = at, ember = true, strong = 1.9f });
        var hook = at + Vector3.up * 0.42f;
        h.rods.Add(Rib(root, (root + hook) * 0.5f + Vector3.up * 0.45f, hook, 0.09f, 0.05f));
        h.rods.Add(Cord(hook, at + Vector3.up * 0.16f));
    }

    static void Veranda(DeepHome h, int k, float s)
    {
        Vector3 a = new Vector3(1.35f * k, -0.75f, 2.5f) * s, mid = new Vector3(3.35f * k, -0.75f, 2.5f) * s, b = new Vector3(3.3f * k, -0.75f, 0.1f) * s;
        foreach (float up in new[] { 0f, 0.62f }) h.rods.Add(new DeepHome.Rod_ { at = Bow(a + Vector3.up * up, mid + Vector3.up * up, b + Vector3.up * up), thick = up > 0f ? 0.06f : 0.08f, tip = up > 0f ? 0.06f : 0.08f, stuff = DeepStuff.Bone, colour = Pale });
        var rail = Bow(a, mid, b, 9);
        for (int i = 0; i < 9; i++) h.rods.Add(new DeepHome.Rod_ { at = new[] { rail[i], rail[i] + Vector3.up * (i % 4 == 0 ? 0.8f : 0.62f) }, thick = i % 4 == 0 ? 0.07f : 0.04f, tip = i % 4 == 0 ? 0.05f : 0.04f, stuff = DeepStuff.Bone, colour = Pale });
        h.cloths.Add(new DeepHome.Cloth { a = rail[5] + Vector3.up * 0.64f, b = rail[7] + Vector3.up * 0.64f, fall = new Vector3(0.1f * k, -0.75f, 0.1f), stuff = DeepStuff.Silk, colour = h.second, gives = 0.35f });
    }

    static void Doorstep(DeepHome h, Vector3 at, int k)
    {
        h.steps.Add((at, 0.82f));
        for (int i = 0; i < 9; i++) Lies(h, at + new Vector3((0.5f + 0.2f * (i % 3)) * k, 0.17f + 0.05f * (i / 5), 0.05f + 0.17f * (i / 3)), i % 4 == 3 ? "star" : "shell", 0.09f + 0.05f * h.U(50 + i), Living[i % 6], i * 67f);
        Vector3 foot = at + new Vector3(-0.62f * k, 0.2f, 0.2f), top = foot + new Vector3(-0.12f * k, 1.25f, -0.42f);
        h.rods.Add(new DeepHome.Rod_ { at = new[] { foot + (top - foot) * 0.12f, top }, thick = 0.03f, tip = 0.025f, stuff = DeepStuff.Bone, colour = Pale });
        h.goods.Add(new DeepHome.Good { at = foot, shape = "broom", size = 0.34f, colour = Gold, turn = 20f });
    }

    static void Hood(DeepHome h, Vector3 at)
    {
        h.steps.Add((at, 0.86f));
        for (int i = 0; i < 9; i++)
        {
            float a = (18f + 18f * i) * Mathf.Deg2Rad, b = (30f + 18f * i) * Mathf.Deg2Rad;
            h.cloths.Add(new DeepHome.Cloth { a = at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.92f, b = at + new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * 0.92f, fall = Vector3.down * (0.2f + 0.12f * h.U(140 + i)), stuff = DeepStuff.Silk, colour = i % 2 == 0 ? h.second : Cream, gives = 0.12f });
        }
    }

    static void Kitchen(DeepHome h, Vector3 foot, Vector3 top)
    {
        h.stalks.Add((foot, top, 0.44f, 0.3f));
        h.holes.Add(new DeepHome.Hole { at = top + Vector3.up * 0.2f, way = Vector3.up, wide = 0.17f, rim = true });
        h.kitchen = top + Vector3.up * 0.35f;
    }

    static void NoChimney(DeepHome h, Vector3 over)
    {
        h.stalks.RemoveAll(s => (s.b - over).magnitude < 0.5f);
        h.holes.RemoveAll(o => (o.at - over).magnitude < 0.5f);
        h.kitchen = null;
        h.Settled();
    }

    static void Furnished(DeepHome h, int k, float s)
    {
        float f = h.floor;
        switch ((h.seed / 17) % 5)
        {
            case 0:
                for (int i = 0; i < 6; i++) Lies(h, new Vector3((-1.2f + 0.45f * i) * k, f + 0.03f, -1.7f + 0.22f * (i & 1)), "shell", 0.16f + 0.05f * h.U(20 + i), i % 2 == 0 ? Cream : Rose, i * 70f);
                Hung(h, new Vector3(1.2f * k, f + 0.05f, -0.4f), 1.5f, "float", 0.16f, Teal);
                Hung(h, new Vector3(1.5f * k, f + 0.05f, -0.8f), 1.1f, "float", 0.13f, Gold);
                break;
            case 1:
                h.rods.Add(Rib(new Vector3(-1.3f * k, f, -1.6f), new Vector3(-1.4f * k, 0f, -1.8f), new Vector3(-1.2f * k, 1.1f, -1.5f), 0.05f, 0.04f));
                h.rods.Add(Rib(new Vector3(0.5f * k, f, -1.9f), new Vector3(0.6f * k, 0f, -2f), new Vector3(0.4f * k, 1.1f, -1.7f), 0.05f, 0.04f));
                h.cloths.Add(new DeepHome.Cloth { a = new Vector3(-1.2f * k, 0.95f, -1.52f), b = new Vector3(0.42f * k, 0.95f, -1.72f), fall = Vector3.down * 1.5f, stuff = DeepStuff.Silk, colour = Violet, gives = 0.03f });
                Lies(h, new Vector3(1.1f * k, f + 0.05f, -1.2f), "basket", 0.3f, Tan);
                break;
            case 2:
                for (int i = 0; i < 4; i++) Lies(h, new Vector3((0.2f + 0.5f * i) * k, f + 0.05f, -1.75f + 0.3f * (i & 1)), "jar", 0.2f + 0.05f * h.U(24 + i), i % 2 == 0 ? Ochre : Cream);
                h.cloths.Add(new DeepHome.Cloth { a = new Vector3(-0.8f, 1.55f, -1.4f) * s, b = new Vector3(0.9f, 1.55f, -1.4f) * s, fall = new Vector3(0f, -0.25f, 0.9f), stuff = DeepStuff.Net, colour = Tan, gives = 0.04f });
                for (int i = 0; i < 4; i++) Lies(h, new Vector3(-0.6f + 0.4f * i, 1.5f, -0.95f) * s, "float", 0.13f, i % 2 == 0 ? Teal : Violet);
                break;
            case 3:
                Lies(h, new Vector3(0.9f * k, f + 0.05f, -1.1f), "anemone", 0.42f, Rose);
                Lies(h, new Vector3(1.4f * k, f + 0.05f, -0.4f), "anemone", 0.3f, Violet);
                Lies(h, new Vector3(-0.6f * k, f + 0.05f, -1.6f), "basket", 0.34f, Tan);
                Hung(h, new Vector3(-0.7f * k, f + 0.05f, -0.7f), 0.9f, "star", 0.14f, Brick);
                break;
            default:
                for (int i = 0; i < 5; i++) Hung(h, new Vector3((-0.9f + 0.4f * i) * k, f + 0.02f, -1.7f), 0.7f + 0.5f * h.U(30 + i), i % 2 == 0 ? "float" : "star", 0.11f, Living[i % Living.Length]);
                Lies(h, new Vector3(1.2f * k, f + 0.05f, -0.9f), "spoon", 0.4f, Pale, 40f);
                break;
        }
    }

    void Nests()
    {
        Nest("the weaver of sea silk", 32.5f, -19.6f, 2.1f, -1, false, 1f);
        Nest("two sisters who do not speak", 36.2f, -13.9f, 3.6f, 1, false, 0.9f);
        homes[^1].colour = Cream;
        homes[^1].second = Rose;
        Nest("whoever keeps the upper bell", 51.5f, -17.6f, 2.2f, -1, false, 1.05f);
        Nest("a herder and four children", 56.2f, -24.4f, 3f, -1, true, 1.05f);
        Nest("the shell sorter", -47f, -16.6f, 1.8f, 1, false, 0.95f);
        Nest("a family of seven", -38f, -19.6f, 2.5f, 1, true, 1.12f);
        Nest("the one who hums for babies", -31f, -17f, 1.6f, -1, false, 0.92f);
        Nest("the net mender", -24.2f, -19.4f, 2.2f, 1, false, 1f);
        Nest("a pair just wed", -13.5f, -15.6f, 3.2f, -1, true, 0.85f);
        Nest("the pilot of the Fall", -14f, -24.6f, 3.4f, -1, false, 1f);
        Nest("a sponge gardener", -36f, -29f, 3f, 1, false, 0.95f);
        Nest("the lamp keeper's mother", 60f, -39f, 3f, -1, false, 0.9f);
        Nest("someone who fell from a ship", 2f, -38.6f, 2.8f, 1, false, 0.85f);
    }

    void Heap(string who, Vector3 at, float yaw, int seed, float size)
    {
        var h = New(DeepKind.Heap, who, at, yaw);
        float s = size;
        h.floor = -0.95f * s;
        Vector3[] c = { new(0f, 0.6f, 0f), new(2.9f, 0.3f, 0.5f), new(-2.7f, 0.2f, -0.3f), new(0.9f, 3.1f, -0.5f), new(-1.7f, 2.7f, 0.2f) };
        Vector3[] r = { new(2.3f, 1.95f, 2.2f), new(1.8f, 1.6f, 1.8f), new(1.7f, 1.45f, 1.7f), new(1.7f, 1.5f, 1.6f), new(1.35f, 1.2f, 1.3f) };
        int n = 4 + (h.U(1) > 0.5f ? 1 : 0);
        for (int i = 0; i < n; i++) h.eggs.Add((c[i] * s, r[i] * s));
        h.stalks.Add((new Vector3(0f, -0.4f, 0f) * s, new Vector3(0f, -2f, 0f) * s, 2f * s, 2.5f * s));
        h.holes.Add(new DeepHome.Hole { at = new Vector3(0.35f, 0.7f, 2.17f) * s, way = new Vector3(0.12f, 0.05f, 1f).normalized, wide = 0.64f, rim = true });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(0.9f, 4.55f, -0.3f) * s, way = new Vector3(0.05f, 1f, 0.15f).normalized, wide = 0.6f, rim = true });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(4.1f, 0.6f, 1.75f) * s, way = new Vector3(0.7f, 0.1f, 0.7f).normalized, wide = 0.55f, rim = true });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(-3.6f, 0.5f, 1.05f) * s, way = new Vector3(-0.55f, 0.1f, 0.83f).normalized, wide = 0.34f, rim = true });
        h.bowls.Add((new Vector3(-0.8f, h.floor + 0.05f, -0.8f), 0.5f));
        for (int i = 0; i < 4; i++) h.rods.Add(Rib(new Vector3(-3.4f + 2.1f * i, -1f, 1.6f) * s, new Vector3(-2.7f + 1.9f * i, 3.9f, 3.1f) * s, new Vector3(-1.2f + 0.9f * i, 4.7f, -1.2f) * s, 0.14f, 0.07f));
        Lit(h, new Vector3(0.1f, 1.15f, -0.5f) * s, true, 1f);
        Lit(h, new Vector3(2.9f, 0.9f, 0.2f) * s, false, 0.7f);
        Pane(h, new Vector3(-3.6f, 0.5f, 1.05f) * s, new Vector3(-0.55f, 0.1f, 0.83f), 0.34f, true);
        Pane(h, new Vector3(0.7f, 3.2f, 1.08f) * s, new Vector3(-0.05f, 0.1f, 1f), 0.3f, h.U(13) > 0.3f);
        Beside(h, new Vector3(1.35f, 0.9f, 1.75f) * s, new Vector3(1.4f, 1.75f, 2.95f) * s);
        Doorstep(h, new Vector3(0.38f * s, 0.7f * s - 1.25f, 2.35f * s), 1);
        Hood(h, new Vector3(0.38f * s, 0.7f * s + 1f, 2.1f * s));
        Kitchen(h, new Vector3(-3.2f, 1.2f, -0.45f) * s, new Vector3(-3.4f, 3f, -0.5f) * s);
        Sling(h, new Vector3(0.2f, 2.9f, -1.3f) * s, new Vector3(1.9f, 2.9f, -1.1f) * s, h.second);
        Sling(h, new Vector3(-3.4f, 0.4f, -1f) * s, new Vector3(-2f, 0.4f, -1.3f) * s, h.colour);
        Furnished(h, h.U(2) > 0.5f ? 1 : -1, s * 0.9f);
        h.rooms.Add(new Vector3(0f, 0.6f, 0.3f) * s);
        h.rooms.Add(new Vector3(2.7f, 0.35f, 0.4f) * s);
        h.rooms.Add(new Vector3(0.9f, 3.1f, -0.2f) * s);
    }

    void Heaps()
    {
        Heap("three households and a grandmother", DeepRock.OnWall(-41f, -33.3f, 4f), 8f, 1, 0.95f);
        Heap("the dyers", DeepRock.OnWall(-27f, -33.3f, 3.8f), -12f, 2, 0.9f);
        Heap("the coral planters", DeepRock.OnWall(44f, -43.9f, 3.6f), 5f, 3, 1f);
        Heap("the old herder's sons", DeepRock.OnWall(-6f, -43.9f, 3f), -8f, 4, 1.05f);
        Heap("the bead stringers", new Vector3(-16f, -31.9f, -47f), 128f, 5, 1.05f);
        Heap("the market's cook", new Vector3(37f, -31.9f, -45f), -115f, 6, 1f);
        Heap("the watch over the arch", new Vector3(84.5f, -8.9f, 22f), 25f, 7, 0.85f);
    }

    void Hall(string who, Vector3 at, float yaw, float half, float high, float deep, int work)
    {
        var h = New(DeepKind.RibHall, who, at, yaw);
        h.vault = (half, high, deep);
        h.floor = 0f;
        for (float x = -half + 0.4f; x <= half + 0.1f; x += 1.45f)
            for (int s = -1; s <= 1; s += 2)
            {
                float bow = DeepHome.Bowed(x, half, h.seed), j = 0.14f * (Seeded.Unit(h.seed, 40 + Mathf.RoundToInt(x * 7f), s + 2) - 0.5f);
                h.rods.Add(Rib(new Vector3(x + j, -0.5f, (deep + 0.05f) * s), new Vector3(x + j, high * 1.12f * bow, (deep + 0.55f) * s), new Vector3(x, high * bow + 0.12f, 0.1f * s), 0.17f, 0.12f));
            }
        h.rods.Add(new DeepHome.Rod_ { at = Bow(new Vector3(-half - 0.5f, high * 0.66f, 0f), new Vector3(0f, high * 1.36f, 0f), new Vector3(half + 1.4f, high * 0.6f, 0f)), thick = 0.24f, tip = 0.12f, stuff = DeepStuff.Bone, colour = Pale });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(-half + 0.1f, 1.7f, -0.6f), way = Vector3.right, wide = 0.72f, rim = true });
        for (int i = 0; i < 3; i++) Lit(h, new Vector3(-half + 1.8f + i * (half - 1.4f), (high - 1.35f) * (i == 1 ? 1f : 0.78f), 0f), i == 1, 1.1f);
        Curtain(h, new Vector3(-half + 0.5f, high * 0.62f, deep * 0.76f), new Vector3(-half + 3.6f, high * 0.72f, deep * 0.76f), high * 0.5f, 9);
        if (work == 0)
        {
            for (int i = 0; i < 3; i++)
            {
                float x = -1.6f + 2.4f * i;
                h.rods.Add(Rib(new Vector3(x - 0.9f, -0.1f, -1f), new Vector3(x - 0.9f, 1.5f, -1.1f), new Vector3(x - 0.9f, 2.7f, -1.2f), 0.07f, 0.05f));
                h.rods.Add(Rib(new Vector3(x + 0.9f, -0.1f, -1f), new Vector3(x + 0.9f, 1.5f, -1.1f), new Vector3(x + 0.9f, 2.7f, -1.2f), 0.07f, 0.05f));
                h.cloths.Add(new DeepHome.Cloth { a = new Vector3(x - 0.85f, 2.55f, -1.15f), b = new Vector3(x + 0.85f, 2.55f, -1.15f), fall = new Vector3(0f, -2f, 0.1f), stuff = DeepStuff.Silk, colour = i == 0 ? Cream : i == 1 ? Teal : Rose, gives = 0.05f });
                h.cloths.Add(new DeepHome.Cloth { a = new Vector3(x - 0.6f, high - 0.9f, 1.1f), b = new Vector3(x + 0.7f, high - 0.9f, 1.3f), fall = new Vector3(0f, -1.7f, 0f), stuff = DeepStuff.Silk, colour = Living[(i + 2) % 6], gives = 0.4f });
            }
        }
        else if (work == 1)
            for (int i = 0; i < 12; i++) Lies(h, new Vector3(-half + 1.2f + (i % 6) * 1.5f, 0.02f, -1.6f + 0.9f * (i / 6)), i % 2 == 0 ? "jar" : "jar1", 0.26f + 0.12f * h.U(70 + i), i % 3 == 0 ? Ochre : Cream);
        else
            for (int i = 0; i < 9; i++)
            {
                Lies(h, new Vector3(-half + 1.4f + i * 0.95f, 0.02f, -1.5f + 0.4f * (i % 3)), i % 2 == 0 ? "basket" : "shell", 0.3f, i % 2 == 0 ? Tan : Rose, i * 47f);
                if (i % 3 == 0) Hung(h, new Vector3(-half + 1.6f + i * 0.9f, 0f, 0.4f), 1.7f, "float", 0.2f, Teal);
            }
        h.rooms.Add(new Vector3(0f, 1.6f, 0f));
        h.rooms.Add(new Vector3(half - 1f, 1.6f, 0f));
    }

    void Halls()
    {
        Hall("the loom hall", DeepRock.OnWall(28f, DeepRock.Street + 0.1f, 2.4f), 0f, 5.6f, 4.3f, 3f, 0);
        Hall("where lamps are fed", DeepRock.OnWall(9f, DeepRock.Street + 0.1f, 2.2f), 0f, 4.4f, 3.9f, 2.7f, 1);
        Hall("the hall of the long hum", new Vector3(8f, DeepRock.GrottoFloor + 0.1f, -58.5f), 180f, 6.5f, 6.2f, 3.4f, 2);
        Hall("the coral nursery", DeepRock.OnWall(-39.5f, DeepRock.Street + 0.1f, 2.6f), 0f, 4.2f, 3.8f, 2.6f, 2);
    }

    void Shelf(string who, Vector3 at, float yaw, int levels, float wide)
    {
        var h = New(DeepKind.Shelves, who, at, yaw);
        h.floor = 0.25f;
        h.stalks.Add((new Vector3(0f, -1.8f, -0.6f), new Vector3(0.2f, levels * 2.35f - 2.2f, -0.6f), 1.1f, 0.5f));
        for (int l = 0; l < levels; l++)
        {
            float w = wide * (1f - 0.13f * l), y = l * 2.35f, sx = (l & 1) == 0 ? 0.3f : -0.45f;
            h.plates.Add((new Vector3(sx, y, 0.1f * l), w));
            if (l > 0) h.holes.Add(new DeepHome.Hole { at = new Vector3(sx + 1.4f, y + 0.12f, 0.9f), way = Vector3.up, wide = 0.7f, rim = true });
            if (l == levels - 1) continue;
            for (int i = 0; i < 9; i++)
            {
                float a = (i * 40f + 10f) * Mathf.Deg2Rad, b = (i * 40f + 46f) * Mathf.Deg2Rad, r = w * 0.8f;
                if (i is 1 or 2 || (i == 5 && l == 0)) continue;
                Vector3 pa = new(sx + Mathf.Cos(a) * r, y + 2.32f, Mathf.Sin(a) * r), pb = new(sx + Mathf.Cos(b) * r, y + 2.32f, Mathf.Sin(b) * r);
                Curtain(h, pa, pb, 1.9f, 4, i % 4 == 0 ? DeepStuff.Net : DeepStuff.Kelp);
            }
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 90f + 30f) * Mathf.Deg2Rad;
                h.rods.Add(Rib(new Vector3(sx + Mathf.Cos(a) * w * 0.88f, y - 0.1f, Mathf.Sin(a) * w * 0.88f), new Vector3(sx + Mathf.Cos(a) * w * 1.15f, y + 1.2f, Mathf.Sin(a) * w * 1.15f), new Vector3(sx + Mathf.Cos(a) * w * 0.78f, y + 2.5f, Mathf.Sin(a) * w * 0.78f), 0.1f, 0.08f));
            }
            Lit(h, new Vector3(sx - 0.9f, y + 1.45f, 0.9f), l == 0, 0.8f);
            Sling(h, new Vector3(sx - 1.6f, y + 1f, -1.3f), new Vector3(sx - 0.2f, y + 1f, -1.9f), Living[(l + h.seed) % 6]);
            h.rooms.Add(new Vector3(sx + 0.9f, y + 1.2f, 1.2f));
            for (int i = 0; i < 4; i++) Lies(h, new Vector3(sx - 1.4f + 0.7f * i, y + 0.28f, 1.7f - 0.3f * (i & 1)), i % 2 == 0 ? "basket" : "jar", 0.22f, i % 2 == 0 ? Tan : Ochre);
        }
    }

    void Shelves()
    {
        Shelf("the herder of the first pen", new Vector3(22f, -9.2f, -46f), 30f, 2, 3.1f);
        Shelf("the herder's uncle, who counts", new Vector3(70f, -9.3f, -31f), -60f, 2, 2.9f);
        Shelf("those who watch the sand", new Vector3(-40f, -9.2f, -27f), 70f, 2, 3f);
        Shelf("the kelp cutters", DeepRock.OnWall(18f, -44.6f, 3.4f), 0f, 3, 3f);
        Shelf("the changers of shells", new Vector3(-6f, -32.6f, -55f), 155f, 3, 3.2f);
    }

    void Piped(string who, Vector3 at, float yaw, float size)
    {
        var h = New(DeepKind.Pipes, who, at, yaw);
        float s = size;
        h.thick = 0.24f;
        Vector3[] a = { new(0f, -0.9f, 0f), new(2.3f, -0.9f, 0.5f), new(-2.2f, -0.9f, 0.2f), new(0.8f, -0.9f, -2f) };
        float[] tall = { 6.4f, 4.6f, 5.3f, 7.6f }, r = { 1.55f, 1.3f, 1.35f, 1.2f };
        for (int i = 0; i < 4; i++)
        {
            var lean = new Vector3(a[i].x * 0.22f, 0f, a[i].z * 0.2f + 0.2f);
            h.pipes.Add((a[i] * s, (a[i] + Vector3.up * tall[i] + lean) * s, r[i] * s, r[i] * 1.12f * s));
            for (int k = 0; k < 2; k++) h.holes.Add(new DeepHome.Hole { at = new Vector3(a[i].x + (i == 1 ? 1.05f : i == 2 ? -1.1f : 0.2f), 1.5f + 1.7f * k, a[i].z + (i is 1 or 2 ? 0.85f : r[i])) * s, way = new Vector3(i == 1 ? 0.7f : i == 2 ? -0.7f : 0f, 0f, 1f).normalized, wide = k == 0 && i == 0 ? 0.62f : 0.3f, rim = true });
        }
        h.holes.Add(new DeepHome.Hole { at = new Vector3(1.2f, 0.7f, 0.25f) * s, way = new Vector3(0.95f, 0f, 0.2f).normalized, wide = 0.6f, rim = false });
        h.holes.Add(new DeepHome.Hole { at = new Vector3(-1.15f, 0.8f, 0.1f) * s, way = new Vector3(0.98f, 0f, -0.1f).normalized, wide = 0.6f, rim = false });
        for (int i = 0; i < 3; i++)
        {
            Lit(h, (a[i] + new Vector3(0.1f, tall[i] * 0.52f, 0f)) * s, i == 0, 0.9f);
            Sling(h, (a[i] + new Vector3(-0.8f, 1.9f, -0.5f)) * s, (a[i] + new Vector3(0.6f, 1.9f, -0.75f)) * s, Living[(i + h.seed) % 6]);
        }
        Hung(h, (a[0] + new Vector3(0.5f, 0.6f, -0.4f)) * s, 0.8f, "star", 0.14f, Brick);
        Lies(h, (a[0] + new Vector3(-0.4f, 0.5f, -0.5f)) * s, "jar", 0.24f, Ochre);
        Lies(h, (a[1] + new Vector3(0f, 0.5f, -0.3f)) * s, "shell", 0.22f, Rose);
        h.rooms.Add((a[0] + new Vector3(0f, 1.7f, 0f)) * s);
        h.rooms.Add((a[1] + new Vector3(0f, 1.7f, 0f)) * s);
        h.rooms.Add((a[2] + new Vector3(0f, 1.7f, 0f)) * s);
    }

    void Pipes()
    {
        Piped("the oldest five", DeepRock.OnWall(53f, -44.2f, 3.2f), 0f, 0.95f);
        Piped("the bell keeper of the deep", DeepRock.OnWall(-16f, -44.2f, 3.6f), -6f, 0.92f);
        Piped("the ones who sleep by day", new Vector3(41f, -32.2f, -29f), -80f, 1.05f);
        Piped("the counters of storms", DeepRock.OnWall(-52f, -34.4f, 1.8f), 10f, 0.8f);
    }

    void Wreck()
    {
        var h = New(DeepKind.Wreck, "eleven families in a ship", DeepRock.OnWall(41f, -28.9f, 5.2f), 5f);
        h.hull = new DeepHull();
        h.floor = 0.2f;
        for (int i = 0; i < 5; i++) Lit(h, new Vector3(-10f + 5f * i, 3.4f + 0.5f * (i & 1), 0f), i is 1 or 3, 1.2f);
        for (int i = 0; i < 7; i++) Sling(h, new Vector3(-11f + 3.2f * i, 3.9f, -1.5f), new Vector3(-9.6f + 3.2f * i, 3.9f, -1.6f), Living[i % 6]);
        for (int i = 0; i < 4; i++) h.cloths.Add(new DeepHome.Cloth { a = new Vector3(-9f + 5f * i, 4.7f, -1.3f), b = new Vector3(-9f + 5f * i, 4.7f, 1.3f), fall = Vector3.down * 2.6f, stuff = DeepStuff.Net, colour = Tan, gives = 0.25f });
        for (int i = 0; i < 4; i++) Curtain(h, new Vector3(-9.2f + 5f * i, 4.6f, -1.6f), new Vector3(-9.2f + 5f * i, 4.6f, 1.7f), 2.4f, 12);
        for (int i = 0; i < 10; i++) Lies(h, new Vector3(-10f + 2.1f * i, 0.3f, -1.7f + 0.8f * (i & 1)), i % 3 == 0 ? "basket" : i % 3 == 1 ? "jar" : "shell", 0.3f, i % 3 == 0 ? Tan : Ochre, i * 50f);
        h.rods.Add(new DeepHome.Rod_ { at = new[] { new Vector3(-3f, 0.6f, 0f), new Vector3(-3.6f, -1.6f, 0.4f) }, thick = 0.26f, tip = 0.22f, stuff = DeepStuff.Oak, colour = new Color(0.3f, 0.24f, 0.18f) });
        h.rods.Add(new DeepHome.Rod_ { at = new[] { new Vector3(-3.4f, -0.7f, 0.6f), new Vector3(-1f, -0.9f, 13f) }, thick = 0.24f, tip = 0.15f, stuff = DeepStuff.Oak, colour = new Color(0.3f, 0.24f, 0.18f) });
        for (int i = 0; i < 6; i++) h.cloths.Add(new DeepHome.Cloth { a = new Vector3(-3f + 0.35f * i, -0.75f, 3f + 1.5f * i), b = new Vector3(-2.7f + 0.35f * i, -0.75f, 4f + 1.5f * i), fall = Vector3.up * 1.6f, stuff = DeepStuff.Silk, colour = Living[i], gives = 1f });
        for (int i = 0; i < 4; i++) Lit(h, new Vector3(-9f + 6f * i, 4.2f, 4.1f), i % 2 == 1, 1f);
        h.rooms.Add(new Vector3(-8f, 2.4f, 0f));
        h.rooms.Add(new Vector3(0.5f, 2.4f, 0f));
        h.rooms.Add(new Vector3(8.6f, 2.4f, 0f));
    }

    void Market()
    {
        string[] sells = { "shells", "kelp flour", "lamps", "silk", "sponges", "things from above", "beads", "salted light", "babies' floats" };
        for (int i = 0; i < 9; i++)
        {
            float a = (i * 40f + 14f) * Mathf.Deg2Rad, r = 10.5f + 1.6f * (i & 1);
            if (i is 2 or 7) r += 2.5f;
            var at = new Vector3(9f + Mathf.Cos(a) * r * 1.15f, DeepRock.GrottoFloor + 0.05f, -37f + Mathf.Sin(a) * r * 0.86f);
            StallAt(sells[i], at, 90f - a * Mathf.Rad2Deg + 180f, i);
        }
        Around();
    }

    void StallAt(string sells, Vector3 at, float yaw, int i)
    {
            var h = New(DeepKind.Stall, sells, at, yaw);
            h.floor = 0.9f;
            h.stalks.Add((new Vector3(0f, -0.6f, 0f), new Vector3(0f, 0.75f, 0f), 0.6f, 0.34f));
            h.plates.Add((new Vector3(0f, 0.85f, 0f), 1.45f));
            for (int s = -1; s <= 1; s += 2) h.rods.Add(Rib(new Vector3(1.7f * s, -0.3f, -0.9f), new Vector3(2.3f * s, 2.6f, -0.6f), new Vector3(0.25f * s, 3.5f, 0.2f), 0.13f, 0.06f));
            h.cloths.Add(new DeepHome.Cloth { a = new Vector3(-1.7f, 2.1f, -0.75f), b = new Vector3(1.7f, 2.1f, -0.75f), fall = new Vector3(0f, 1.15f, 1.5f), stuff = i % 2 == 0 ? DeepStuff.Net : DeepStuff.Silk, colour = i % 2 == 0 ? Tan : Living[i % 6], gives = 0.75f });
            Lit(h, new Vector3(0.95f, 2.1f, 0.2f), i % 4 == 2, 0.8f);
            for (int g = 0; g < 9; g++)
            {
                float t = g * 0.7f + i, q = 0.35f + 0.1f * g;
                Lies(h, new Vector3(Mathf.Cos(t) * q, 1.02f + 0.3f * q * q * 0.4f, Mathf.Sin(t) * q), i % 3 == 0 ? "shell" : i % 3 == 1 ? "jar" : "star", 0.13f + 0.05f * h.U(g), Living[(g + i) % 6], g * 63f);
            }
            for (int g = i % 2; g < 7; g += 2) Hung(h, new Vector3(-1.5f + 0.5f * g + 0.3f * h.U(70 + g), g % 2 == 0 ? 0f : 1f, 0.9f + 0.3f * (g & 1)), 1.4f + 1.5f * h.U(80 + g), g % 3 == 0 ? "bladder" : "float", 0.15f + 0.12f * h.U(90 + g), Living[(g * 2 + i) % 6]);
            for (int g = 0; g < 3; g++) Lies(h, new Vector3(-1.7f + 1.1f * g, 0.05f, -1.2f), "basket", 0.36f, Tan);
    }

    void Around()
    {
        var sold = new[] { "lamps by the night", "a hot nothing, very popular", "news", "hooks and hairpins" };
        for (int i = 0; i < 4; i++) StallAt(sold[i], DeepRock.OnWall(i == 3 ? -38f : 34f - 17.5f * i, DeepRock.Street + 0.05f, i == 3 ? 10.6f : 9.6f), 180f, i + 9);
        string[] sunk = { "jar", "shell", "basket", "star", "jar", "brain0", "sponge1" };
        for (int i = 0; i < 90; i++)
        {
            int heap = i / 9;
            float b = heap * 0.628f + 0.3f, r = 4.6f + 2.2f * (heap % 3), t = i * 2.4f, q = 0.32f * Mathf.Sqrt(i % 9 + 0.5f);
            var c = new Vector3(8f + r * Mathf.Cos(b) + q * Mathf.Cos(t), DeepRock.GrottoFloor + 0.3f, -37.5f + r * 0.85f * Mathf.Sin(b) + q * Mathf.Sin(t));
            string shape = sunk[heap % sunk.Length];
            if (shape == "jar" && i % 9 % 3 != 0) shape = "jar1";
            goods.Add(new DeepHome.Good { at = c, shape = shape, size = shape == "basket" ? 0.3f : 0.12f + 0.17f * Seeded.Unit(31850, i) * Seeded.Unit(31851, i), colour = Living[(i + heap) % 6], turn = i * 71f });
        }
        Post(new Vector3(-4.5f, DeepRock.GrottoFloor, -34.3f), 2.75f, new Vector3(0.62f, 0f, 0.78f), true);
        for (int i = 0; i < 11; i++)
        {
            float a = i * 32.7f * Mathf.Deg2Rad;
            var foot = new Vector3(10f + Mathf.Cos(a) * 21f, DeepRock.GrottoFloor, -37f + Mathf.Sin(a) * 15.5f);
            if (foot.z > -21f && Mathf.Abs(foot.x - 10f) < 11f) continue;
            Post(foot, 3.1f, new Vector3(-Mathf.Cos(a), 0f, -Mathf.Sin(a)), i % 5 == 0);
        }
    }

    void Post(Vector3 foot, float high, Vector3 way, bool ember)
    {
        var tip = foot + Vector3.up * high + way * 0.95f;
        rods.Add(Rib(foot + Vector3.down * 0.5f, foot + Vector3.up * high * 1.25f - way * 0.3f, tip, 0.13f, 0.05f));
        lamps.Add(new DeepHome.Lamp { at = tip + Vector3.down * 0.42f, ember = ember, strong = 1.15f });
        rods.Add(Cord(tip, tip + Vector3.down * 0.26f));
    }

    void StreetLamps()
    {
        for (int i = 0; i < 13; i++)
        {
            float x = 66f - i * 8.9f;
            float out_ = i % 3 == 1 ? 2f : 10.2f;
            if (x is > -34f and < -22f) out_ = 9.4f;
            Post(new Vector3(x, DeepRock.Street - 0.1f, DeepRock.Edge(x) + out_), 3.4f, new Vector3(0f, 0f, out_ > 5f ? -1f : 1f), i == 4 || i == 10);
        }
        for (int i = 0; i < 26; i++)
        {
            float x = 64f - i * 4.35f, high = DeepRock.Street + 4.2f + 0.5f * (i % 3), out_ = 5f + 1.6f * (i % 2);
            if (x is > -35f and < -21f) continue;
            lamps.Add(new DeepHome.Lamp { at = DeepRock.OnWall(x, high, out_), ember = i % 7 == 3, strong = 0.7f });
            rods.Add(Cord(DeepRock.OnWall(x, high + 0.16f, out_), DeepRock.OnWall(x - 0.3f, high + 0.7f, out_ - 0.2f)));
            rods.Add(Cord(DeepRock.OnWall(x - 0.3f, high + 0.7f, out_ - 0.2f), DeepRock.OnWall(x - 0.6f, DeepRock.Street + 8.4f, 1.2f), 0.4f));
        }
        for (int i = 0; i < 17; i++)
        {
            float x = 37f - i * 3.1f, whole = 1f - 0.028f * Mathf.Abs(i - 7f);
            rods.Add(Rib(DeepRock.OnWall(x + 0.4f, DeepRock.Street + 7.2f * whole, 0.3f), DeepRock.OnWall(x - 0.3f, DeepRock.Street + 9.4f * whole, 11.4f), DeepRock.OnWall(x, DeepRock.Street - 0.6f, 10.4f), 0.24f, 0.2f));
        }
        rods.Add(new DeepHome.Rod_ { at = Bow(DeepRock.OnWall(41f, DeepRock.Street + 7.1f, 0.6f), DeepRock.OnWall(12f, DeepRock.Street + 7.7f, 1f), DeepRock.OnWall(-16f, DeepRock.Street + 6.6f, 0.6f), 40), thick = 0.42f, tip = 0.3f, stuff = DeepStuff.Bone, colour = Pale });
        var fall = currents.lines[0].at;
        for (int i = 34; i + 4 < fall.Length; i += 5)
        {
            bool left = i / 5 % 2 == 0;
            var p = fall[i] + new Vector3(left ? -3f : 2.9f, 0.4f, left ? -0.6f : 0.4f);
            var root = DeepRock.OnWall(p.x, p.y - 0.8f, 0.4f);
            if (p.y > -9f) root = new Vector3(p.x + (left ? -1.1f : 1.1f), DeepRock.Lane - 0.4f, p.z - 0.5f);
            rods.Add(new DeepHome.Rod_ { at = Bow(root, (root + p) * 0.5f + Vector3.up * 1.3f, p + Vector3.up * 0.35f, 12), thick = 0.24f, tip = 0.1f, stuff = DeepStuff.Bone, colour = Pale });
            lamps.Add(new DeepHome.Lamp { at = p, ember = i / 5 % 3 == 0, strong = 1f });
            var way = (fall[i + 3] - fall[i]).normalized;
            cloths.Add(new DeepHome.Cloth { a = p + new Vector3(0f, 0.36f, 0f), b = p + new Vector3(0.12f, 0.75f, 0.1f), fall = way * 3.4f, stuff = DeepStuff.Silk, colour = Living[i / 5 % 6], gives = 0.6f });
        }
        foreach (var (t, side) in new[] { (0.15f, 1f), (0.45f, -1f), (0.75f, 1f) })
        {
            int k = Mathf.FloorToInt(t * (DeepRock.Dark.Length - 1));
            var p = Vector3.Lerp(DeepRock.Dark[k], DeepRock.Dark[k + 1], t * (DeepRock.Dark.Length - 1) - k);
            lamps.Add(new DeepHome.Lamp { at = p + new Vector3(1.5f * side, 1.7f, 0f), ember = false, strong = 1f });
            rods.Add(Cord(p + new Vector3(1.5f * side, 1.85f, 0f), p + new Vector3(1.6f * side, 3.4f, 0f)));
        }
        for (int i = 0; i < 6; i++)
        {
            float x = -47f + i * 5.6f;
            lamps.Add(new DeepHome.Lamp { at = DeepRock.OnWall(x, -23.6f - 1.5f * (i & 1), 5.6f), ember = false, strong = 0.8f });
            rods.Add(Rib(DeepRock.OnWall(x, -24.6f - 1.5f * (i & 1), 0f), DeepRock.OnWall(x, -22.6f - 1.5f * (i & 1), 3f), DeepRock.OnWall(x, -23.2f - 1.5f * (i & 1), 5.6f), 0.12f, 0.04f));
        }
    }

    void Pens()
    {
        foreach (var (x, z, w) in new[] { (49f, -40f, 5.2f), (61f, -43f, 4.4f), (57f, -30.5f, 3.8f) })
        {
            var c = new Vector3(x, DeepRock.Lane, z);
            pens.Add((c, w, 3.4f));
            const int n = 14;
            for (int i = 0; i < n; i++)
            {
                float a = i * 2f * Mathf.PI / n, b = (i + 1) * 2f * Mathf.PI / n;
                Vector3 pa = c + new Vector3(Mathf.Cos(a) * w, 0f, Mathf.Sin(a) * w), pb = c + new Vector3(Mathf.Cos(b) * w, 0f, Mathf.Sin(b) * w), up = Vector3.up * 3.2f;
                if (i % 2 == 0) rods.Add(Rib(pa + Vector3.down * 0.6f, pa + Vector3.up * 1.9f + (pa - c) * 0.13f, pa * 0.93f + c * 0.07f + Vector3.up * 3.7f, 0.12f, 0.05f));
                cloths.Add(new DeepHome.Cloth { a = pa + up, b = pb + up, fall = -up * 1.12f, stuff = DeepStuff.Net, colour = Tan, gives = 0.12f });
                rods.Add(Cord(pa + up, pb + up, 0.12f));
                if (i % 2 == 1) goods.Add(new DeepHome.Good { at = pa + up * 1.03f, shape = "float", size = 0.17f, colour = i % 4 == 1 ? Teal : Gold });
            }
        }
    }

    void Yards()
    {
        string[] lie = { "basket", "jar", "shell", "jar1", "float", "basket", "jar", "star" };
        for (int n = 0; n < homes.Count; n++)
        {
            var h = homes[n];
            bool street = h.at.y < -40f && h.kind is DeepKind.Heap or DeepKind.RibHall or DeepKind.Pipes or DeepKind.Shelves;
            if (!street) continue;
            for (int i = 0; i < 16; i++)
            {
                float x = (i % 2 == 0 ? -1f : 1f) * (1.5f + 0.36f * i) , z = 3.1f + 0.9f * h.U(100 + i);
                var at = h.World(new Vector3(x, 0f, z));
                float floor = at.y < -40f ? DeepRock.Street : at.y < -20f ? DeepRock.GrottoFloor : DeepRock.Lane;
                if (at.y > -20f) continue;
                string shape = lie[(i + n) % lie.Length];
                float size = shape == "basket" ? 0.36f : shape == "jar" ? 0.24f + 0.14f * h.U(130 + i) : 0.2f;
                goods.Add(new DeepHome.Good { at = new Vector3(at.x, floor + 0.12f + (shape == "float" ? 1.6f + h.U(i) : 0f), at.z), shape = shape, size = size, colour = shape == "basket" ? Tan : Living[(i + n) % 6], turn = i * 53f, gives = shape == "float" ? 0.8f : 0f });
                if (shape == "float") rods.Add(Cord(new Vector3(at.x, floor, at.z), new Vector3(at.x, floor + 1.6f + h.U(i), at.z), 0f, 0.8f));
            }
        }
        for (int i = 0; i < 9; i++)
        {
            float x = 58f - i * 12.5f;
            if (x is > -36f and < -20f) continue;
            Vector3 a = new(x, DeepRock.Street - 0.3f, DeepRock.Edge(x) + 9.8f), b = new(x - 4.5f, DeepRock.Street - 0.3f, DeepRock.Edge(x - 4.5f) + 9.6f);
            rods.Add(Rib(a, a + new Vector3(0.2f, 1.5f, 0.5f), a + new Vector3(0f, 2.6f, 0.2f), 0.1f, 0.05f));
            rods.Add(Rib(b, b + new Vector3(-0.2f, 1.5f, 0.5f), b + new Vector3(0f, 2.6f, 0.2f), 0.1f, 0.05f));
            Vector3 ta = a + new Vector3(0f, 2.3f, 0.2f), tb = b + new Vector3(0f, 2.3f, 0.2f);
            rods.Add(Cord(ta, tb, 0.25f));
            if (i % 3 == 0) cloths.Add(new DeepHome.Cloth { a = ta, b = tb, fall = Vector3.down * 1.7f, stuff = DeepStuff.Net, colour = Tan, gives = 0.2f });
            else for (int c = 0; c < 4; c++) cloths.Add(new DeepHome.Cloth { a = Vector3.Lerp(ta, tb, 0.06f + 0.23f * c), b = Vector3.Lerp(ta, tb, 0.22f + 0.23f * c), fall = Vector3.up * (1.1f + 0.3f * (c % 2)), stuff = DeepStuff.Silk, colour = Living[(c + i) % 6], gives = 0.9f });
        }
    }

    void Skull()
    {
        var h = New(DeepKind.Skull, "the whale whose ribs are the street", new Vector3(15f, -14.4f, -41f), -46f);
        h.colour = h.second = Pale;
        h.thick = 0.34f;
        h.floor = -4.4f;
        h.eggs.Add((new Vector3(0f, -2.4f, 0f), new Vector3(2.9f, 2.3f, 2.4f)));
        h.eggs.Add((new Vector3(0f, -4.3f, 0.5f), new Vector3(1.9f, 1.7f, 1.7f)));
        h.stalks.Add((new Vector3(0f, -5.2f, 0.4f), new Vector3(0f, -13.2f, 2.5f), 1.15f, 0.22f));
        h.stalks.Add((new Vector3(1.4f, -4.4f, 0.5f), new Vector3(0.35f, -12.4f, 2.2f), 0.55f, 0.2f));
        h.stalks.Add((new Vector3(-1.4f, -4.4f, 0.5f), new Vector3(-0.35f, -12.4f, 2.2f), 0.55f, 0.2f));
        for (int s = -1; s <= 1; s += 2)
        {
            h.holes.Add(new DeepHome.Hole { at = new Vector3(2.5f * s, -3f, -0.9f), way = new Vector3(0.86f * s, -0.12f, -0.5f).normalized, wide = 0.74f, rim = true });
            h.stalks.Add((new Vector3(2f * s, -1.6f, 0.9f), new Vector3(3.7f * s, -3.1f, 1.1f), 0.75f, 0.45f));
            h.holes.Add(new DeepHome.Hole { at = new Vector3(0.55f * s, -2.2f, 2.3f), way = new Vector3(0.2f * s, 0.25f, 1f).normalized, wide = 0.27f });
            h.rods.Add(Rib(new Vector3(3.5f * s, -2.9f, 1f), new Vector3(8.4f * s, -8.6f, 0.4f), new Vector3(0.4f * s, -15f, 2.6f), 0.5f, 0.34f));
            for (int f = -1; f <= 1; f += 2) h.rods.Add(new DeepHome.Rod_ { at = new[] { new Vector3(1.5f * s, -0.9f, 1.1f * f), new Vector3(1.9f * s, 4.5f, 1.9f * f) }, thick = 0.1f, tip = 0.1f, stuff = DeepStuff.Oak, colour = new Color(0.2f, 0.19f, 0.18f) });
            for (int i = 0; i < 3; i++) Lit(h, new Vector3((3.1f - 0.55f * i) * s, -6.6f - 2.2f * i, 1f + 0.5f * i), i == 1, 1.1f);
        }
        Lit(h, new Vector3(0f, -2.3f, 0f), true, 2.4f);
        h.rooms.Add(new Vector3(0f, -2.9f, 0.3f));
    }

    public static readonly Vector3[] Hoops = { new(14.6f, -6.2f, -27.6f), new(18.4f, -7.3f, -30.6f), new(22.6f, -6.3f, -33.2f), new(27f, -7.2f, -35.4f), new(31f, -7f, -36.4f) };

    void Green()
    {
        for (int i = 0; i < Hoops.Length; i++)
        {
            var c = Hoops[i];
            var way = (Hoops[Mathf.Min(i + 1, Hoops.Length - 1)] - Hoops[Mathf.Max(i - 1, 0)]).normalized;
            var side = Vector3.Cross(Vector3.up, way).normalized;
            const int n = 18;
            var ring = new Vector3[n + 1];
            for (int k = 0; k <= n; k++) ring[k] = c + side * (0.95f * Mathf.Cos(k * 2f * Mathf.PI / n)) + Vector3.up * (0.95f * Mathf.Sin(k * 2f * Mathf.PI / n));
            rods.Add(new DeepHome.Rod_ { at = ring, thick = 0.075f, tip = 0.075f, stuff = DeepStuff.Bone, colour = Living[i % 6] });
            for (int k = 0; k < 7; k++) cloths.Add(new DeepHome.Cloth { a = ring[k + 1], b = ring[k + 2], fall = way * 0.75f + Vector3.up * 0.5f, stuff = DeepStuff.Silk, colour = Living[(i + k) % 6], gives = 0.8f });
            if (i > 0 && i < Hoops.Length - 1) rods.Add(Cord(new Vector3(c.x, DeepRock.Lane - 0.4f, c.z), c + Vector3.down * 0.95f));
        }
        string[] toys = { "shell", "star", "jar", "float", "spoon", "shell", "bladder", "star" };
        for (int i = 0; i < 22; i++)
        {
            float a = i * 2.4f, r = 1.6f + 0.95f * Mathf.Sqrt(i);
            var at = new Vector3(23.5f + r * Mathf.Cos(a), DeepRock.Lane + 0.1f, -31f + 0.8f * r * Mathf.Sin(a));
            string shape = toys[i % toys.Length];
            bool light = shape is "float" or "bladder";
            float up = light ? 1.1f + 1.3f * Seeded.Unit(31870, i) : 0f;
            goods.Add(new DeepHome.Good { at = at + Vector3.up * up, shape = shape, size = light ? 0.24f : 0.2f, colour = Living[i % 6], turn = i * 77f, gives = light ? 0.9f : 0f });
            if (light) rods.Add(Cord(at, at + Vector3.up * up, 0f, 0.9f));
        }
        for (int i = 0; i < 4; i++)
        {
            float x = 19.6f + 2.5f * i, z = -26.9f - 0.5f * (i & 1);
            rods.Add(Rib(new Vector3(x - 0.9f, DeepRock.Lane - 0.5f, z), new Vector3(x, DeepRock.Lane + 4.6f, z - 0.3f), new Vector3(x + 0.9f, DeepRock.Lane - 0.5f, z), 0.1f, 0.1f));
            var seat = new Vector3(x, DeepRock.Lane + 1.05f, z - 0.15f);
            goods.Add(new DeepHome.Good { at = seat, shape = "hammock", size = 1.1f, colour = Living[(i + 2) % 6] });
            rods.Add(Cord(seat + new Vector3(-0.55f, 0f, 0f), new Vector3(x - 0.3f, DeepRock.Lane + 1.95f, z - 0.15f)));
            rods.Add(Cord(seat + new Vector3(0.55f, 0f, 0f), new Vector3(x + 0.3f, DeepRock.Lane + 1.95f, z - 0.15f)));
        }
    }

    public static Vector3 InChapel(int i, float x, float y, float z)
    {
        var (at, _, mouth) = DeepRock.Chapels[i];
        var way = new Vector3(mouth.x - at.x, 0f, mouth.z - at.z).normalized;
        return new Vector3(at.x, DeepRock.GrottoFloor, at.z) + way * z + new Vector3(way.z, 0f, -way.x) * x + Vector3.up * y;
    }

    void Chapels()
    {
        for (int i = 0; i < DeepRock.Chapels.Length; i++)
        {
            var (at, wide, _) = DeepRock.Chapels[i];
            var lamp = at + Vector3.up * (i == 0 ? -0.5f : 1.1f);
            lamps.Add(new DeepHome.Lamp { at = lamp, ember = i is 0 or 3, strong = i == 0 ? 3f : 1.9f });
            rods.Add(Cord(lamp + Vector3.up * 0.16f, at + Vector3.up * (wide.y + 0.3f)));
        }
        for (int i = 0; i < DeepRock.RibFeet.Length; i++)
        {
            var foot = DeepRock.RibFeet[i];
            var middle = new Vector3(10f, 0f, -37f);
            Vector3 low = Vector3.Lerp(new Vector3(foot.x, 0f, foot.y), middle, 0.09f), high = Vector3.Lerp(new Vector3(foot.x, 0f, foot.y), middle, 0.29f);
            low.y = -25.5f + (i & 1);
            high.y = -18.9f;
            foreach (var p in new[] { low, high })
            {
                lamps.Add(new DeepHome.Lamp { at = p, ember = false, strong = 2.5f });
                rods.Add(Cord(p + Vector3.up * 0.16f, p + Vector3.up * 2.8f + (new Vector3(foot.x, p.y, foot.y) - p) * 0.35f));
            }
        }
        for (int i = 0; i < 16; i++) goods.Add(new DeepHome.Good { at = InChapel(2, -2.9f + 0.75f * (i % 8), 0.45f + 0.62f * (i / 8), -2.5f - 0.35f * (i / 8)), shape = "bladder", size = 0.34f, colour = Pale, turn = i * 60f });
        for (int i = 0; i < 9; i++) goods.Add(new DeepHome.Good { at = InChapel(4, -2f + 0.5f * i, 0.45f, -1.9f + 0.5f * (i & 1)), shape = i % 2 == 0 ? "jar" : "shell", size = 0.32f, colour = Living[i % 6], turn = i * 60f });
        for (int i = 0; i < 7; i++) goods.Add(new DeepHome.Good { at = InChapel(3, -1.8f + 0.6f * i, 0.42f, -2.2f), shape = "basket", size = 0.4f, colour = Tan, turn = i * 40f });
        rods.Add(Rib(InChapel(0, 0.02f, 0.1f, -0.88f), InChapel(0, 0.02f, 0.8f, -0.88f), InChapel(0, 0.02f, 1.35f, -0.88f), 0.12f, 0.16f));
        goods.Add(new DeepHome.Good { at = InChapel(0, 0.02f, 1.38f, -0.88f), shape = "anemone", size = 0.5f, colour = new Color(0.95f, 0.1f, 0.06f) });
    }

    void Garlands()
    {
        foreach (var (a, b) in new[]
        {
            (DeepRock.OnWall(34.5f, -10.6f, 5.6f), DeepRock.OnWall(50.5f, -14.2f, 5.8f)), (DeepRock.OnWall(37f, -15.6f, 6.6f), DeepRock.OnWall(54.5f, -21f, 7f)), (DeepRock.OnWall(32f, -22.4f, 7.4f), DeepRock.OnWall(49.5f, -19.6f, 6.4f)),
        })
        {
            var line = Bow(a, (a + b) * 0.5f + Vector3.down * 2.6f, b, 33);
            rods.Add(new DeepHome.Rod_ { at = line, thick = 0.035f, tip = 0.035f, stuff = DeepStuff.Cord, colour = Tan });
            for (int i = 1; i + 1 < line.Length; i++)
            {
                if (i % 5 == 0) lamps.Add(new DeepHome.Lamp { at = line[i] + Vector3.down * 0.35f, ember = i % 10 == 0, strong = 0.8f });
                else cloths.Add(new DeepHome.Cloth { a = Vector3.Lerp(line[i], line[i + 1], 0.1f), b = Vector3.Lerp(line[i], line[i + 1], 0.85f), fall = new Vector3(0f, 0.95f, 0.15f), stuff = DeepStuff.Silk, colour = i % 3 == 0 ? Cream : i % 3 == 1 ? Rose : Gold, gives = 0.9f });
            }
            foreach (var end in new[] { a, b }) rods.Add(Rib(new Vector3(end.x, end.y - 1.4f, DeepRock.Edge(end.x) - 1.5f), new Vector3(end.x, end.y + 1.6f, end.z - 2f), end, 0.16f, 0.07f));
        }
    }

    void Hung()
    {
        foreach (var (at, wide, from) in new[]
        {
            (DeepRock.OnWall(13.2f, -40.2f, 4.4f), 1.75f, new Vector3(0f, 3.2f, -0.6f)), (DeepRock.OnWall(66.5f, -29.5f, 4.6f), 1.75f, new Vector3(0.4f, 2.6f, -5.6f)), (new Vector3(-6.5f, -28.6f, -51.5f), 1.9f, new Vector3(-1.5f, 13f, -5f)),
            (new Vector3(33f, -28.4f, -33.5f), 1.9f, new Vector3(0.6f, 14f, 3f)), (DeepRock.OnWall(-45f, -28.4f, 6.3f), 1.75f, new Vector3(0f, 2.6f, -6.9f)),
        })
        {
            var h = New(DeepKind.Bell, "a bell of air, for whoever needs it", at, 0f);
            h.dome = wide;
            h.floor = 0f;
            hung.Add((at + Vector3.up * 0.12f, wide - 0.4f));
            var top = new Vector3(0f, wide * 0.95f, 0f);
            h.rods.Add(from.z < -2f && from.y < 4f ? new DeepHome.Rod_ { at = Bow(from, from * 0.4f + Vector3.up * 3.2f, top + Vector3.up * 0.5f), thick = 0.26f, tip = 0.12f, stuff = DeepStuff.Bone, colour = Pale } : Cord(top + Vector3.up * 0.3f, from));
            for (int i = 0; i < 3; i++) h.rods.Add(Cord(new Vector3(Mathf.Cos(i * 2.094f) * wide * 0.8f, wide * 0.62f, Mathf.Sin(i * 2.094f) * wide * 0.8f), top + Vector3.up * 0.5f));
            foreach (var (r, y, thick) in new[] { (wide + 0.02f, 0.02f, 0.11f), (wide - 0.24f, 0.34f, 0.045f) })
            {
                var ring = new Vector3[29];
                for (int i = 0; i < ring.Length; i++) ring[i] = new Vector3(Mathf.Cos(i * Mathf.PI / 14f) * r, y, Mathf.Sin(i * Mathf.PI / 14f) * r);
                h.rods.Add(new DeepHome.Rod_ { at = ring, thick = thick, tip = thick, stuff = DeepStuff.Bone, colour = Pale });
            }
            h.lamps.Add(new DeepHome.Lamp { at = new Vector3(0f, wide * 0.62f, 0f), ember = true, strong = 1.1f });
            h.lamps.Add(new DeepHome.Lamp { at = new Vector3(0.3f, -1.5f, 0.2f), ember = false, strong = 1f });
            h.rods.Add(Cord(new Vector3(0.3f, -1.34f, 0.2f), new Vector3(wide - 0.24f, 0.3f, 0.2f)));
            h.rooms.Add(new Vector3(0f, 0.55f, 0f));
        }
    }

    void Beyond()
    {
        int first = homes.Count;
        foreach (var (x, y, out_, side, size) in new[]
        {
            (-60f, -16.2f, 2.4f, 1, 0.95f), (-63f, -37f, 3f, -1, 1.05f), (-71f, -14.6f, 2.6f, -1, 1.1f), (-75.5f, -33.5f, 2.6f, 1, 1f), (-82f, -15.6f, 2.8f, 1, 0.9f), (-84f, -41f, 3f, -1, 1.1f),
            (-91.5f, -33f, 3f, 1, 1.1f), (-94.5f, -14f, 3.4f, -1, 1.15f), (-99.5f, -40f, 3.4f, 1, 1f), (-103.5f, -32.6f, 3.6f, -1, 0.95f), (-106f, -15.4f, 3.6f, 1, 1f),
            (74f, -34.5f, 3f, -1, 1f), (80f, -44f, 3.4f, 1, 1.1f), (96f, -13.8f, 3f, 1, 1.1f), (101f, -24.5f, 3f, -1, 1f), (92f, -33.5f, 3.2f, 1, 0.95f), (109.5f, -17f, 3f, -1, 0.95f), (107f, -36.5f, 3.4f, 1, 1.1f),
        }) Nest("somebody one does not know yet", x, y, out_, side, false, size);
        for (int i = first; i < homes.Count; i++)
        {
            var h = homes[i];
            h.away = true;
            h.rooms.Clear();
            h.goods.Clear();
            h.cloths.RemoveAll(c => c.stuff != DeepStuff.Silk);
            h.rods.RemoveAll(r => r.thick < 0.05f && r.stuff != DeepStuff.Oak);
            h.bowls.Clear();
        }
        for (int i = 0; i < 8; i++)
        {
            float x = -57f - 7.4f * i;
            Post(new Vector3(x, DeepRock.Road - 0.3f, DeepRock.Edge(x) + (i % 2 == 0 ? 1.4f : 6.4f)), 3f, new Vector3(0f, 0f, i % 2 == 0 ? 1f : -1f), i % 3 == 1);
        }
    }

    void Planted()
    {
        var c = DeepRock.OnWall(-1f, DeepRock.Street, 4.4f);
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI / 3f;
            var foot = c + new Vector3(2f * Mathf.Cos(a), -0.4f, 1.6f * Mathf.Sin(a));
            rods.Add(Rib(foot, c + new Vector3(2.9f * Mathf.Cos(a), 2.6f, 2.3f * Mathf.Sin(a)), c + new Vector3(0.2f * Mathf.Cos(a), 2.9f, 0.2f * Mathf.Sin(a)), 0.12f, 0.07f));
        }
        for (int i = 0; i < 26; i++)
        {
            float a = i * 2.4f, r = 1.7f + 0.35f * Seeded.Unit(31880, i);
            goods.Add(new DeepHome.Good { at = c + new Vector3(r * Mathf.Cos(a), 0.05f + 0.028f * i, 0.8f * r * Mathf.Sin(a)), shape = i % 3 == 0 ? "lettuce0" : i % 3 == 1 ? "staghorn1" : "brain0", size = 0.3f, colour = Living[i % 6], turn = i * 90f });
        }
    }

    void Bells()
    {
        rods.Add(new DeepHome.Rod_ { at = new[] { DeepRock.OnWall(17f, -43.95f, 4.4f), DeepRock.OnWall(21.6f, -43.95f, 4.5f) }, thick = 0.2f, tip = 0.2f, stuff = DeepStuff.Oak, colour = new Color(0.45f, 0.36f, 0.26f) });
        for (int i = 0; i < 3; i++) rods.Add(Rib(DeepRock.OnWall(17.4f + 1.9f * i, -45.2f, 4.5f), DeepRock.OnWall(17.3f + 1.9f * i, -44.6f, 4.7f), DeepRock.OnWall(17.4f + 1.9f * i, -44f, 4.45f), 0.14f, 0.12f));
        foreach (bool upper in new[] { true, false })
        {
            var c = DeepRock.BellAt(upper);
            float r = DeepRock.BellWide(upper) - 0.55f;
            const int n = 36;
            var lip = new Vector3[49];
            for (int i = 0; i < lip.Length; i++) lip[i] = c + new Vector3(Mathf.Cos(i * Mathf.PI / 24f), 0f, Mathf.Sin(i * Mathf.PI / 24f)) * (DeepRock.BellWide(upper) + 0.12f) + Vector3.down * 0.16f;
            rods.Add(new DeepHome.Rod_ { at = lip, thick = 0.3f, tip = 0.3f, stuff = DeepStuff.Bone, colour = Pale });
            for (int i = 0; i < 40; i++)
            {
                float a = i * 0.157f, w = Seeded.Unit(31890, i);
                goods.Add(new DeepHome.Good { at = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (DeepRock.BellWide(upper) + 0.36f) + Vector3.down * (0.1f + 0.2f * w), shape = i % 3 == 0 ? "shell" : i % 3 == 1 ? "lettuce0" : "brain0", size = 0.16f + 0.16f * w, colour = Living[i % 6], turn = i * 80f });
            }
            for (int i = 0; i < n; i++)
            {
                float a = i * 2f * Mathf.PI / n, b = (i + 1) * 2f * Mathf.PI / n;
                Vector3 pa = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), pb = c + new Vector3(Mathf.Cos(b) * r, 0f, Mathf.Sin(b) * r);
                rods.Add(new DeepHome.Rod_ { at = new[] { pa + Vector3.up * 0.12f, pb + Vector3.up * 0.12f }, thick = 0.2f, tip = 0.2f, stuff = DeepStuff.Oak, colour = new Color(0.45f, 0.36f, 0.26f) });
                if (i % 5 == 0) rods.Add(Rib(pa + (pa - c) * 0.13f + Vector3.up * 0.1f, pa + Vector3.up * 1.1f + (pa - c) * 0.3f, c + (pa - c) * 0.3f + Vector3.up * 2.75f, 0.1f, 0.06f));
            }
            lamps.Add(new DeepHome.Lamp { at = c + new Vector3(0.2f, 1.9f, 0f), ember = true, strong = 1.5f });
            rods.Add(Cord(c + new Vector3(0.2f, 2.06f, 0f), c + new Vector3(0.2f, 2.9f, 0f)));
        }
    }
}
