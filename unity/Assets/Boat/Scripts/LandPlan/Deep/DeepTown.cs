// The plan of the first quarter of the city under the sea (brief 316): which house hangs, stands or lies where, the lamps along the deep street, the pens on the top, the market in the grotto's light, the bells of air, and what is laid in and round each house. No seed but each house's own number.
using System.Collections.Generic;
using UnityEngine;

public sealed partial class DeepTown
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
        Trades();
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
        for (int i = h.stalks.Count - 1; i >= 0; i--) if ((h.stalks[i].b - over).magnitude < 0.5f) h.stalks.RemoveAt(i);
        for (int i = h.holes.Count - 1; i >= 0; i--) if ((h.holes[i].at - over).magnitude < 0.5f) h.holes.RemoveAt(i);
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
}
