using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hand that makes the things inside the cap town's homes, in the frame of the place each stands at (x along the wall, z into the room, y up from the floor): turned bowls and jars, carved boards and blocks, cloth, rope, baskets, sacks, bundles and small caps in the town's own materials, each with a little of its own number in it so no two are the same; a light set down with the thing that gives it; and the point of the curved wall behind a place, so what hangs lies on it.
public sealed class CapCraft
{
    public const string Flesh = CapGrowth.Flesh, Shelf = CapGrowth.Shelf, Puff = CapGrowth.Puff, Moss = CapGrowth.Moss, Tuff = CapGrowth.Tuff, Lilac = CapGrowth.Lilac, Dye = CapGrowth.Dye, Lantern = CapGrowth.Lantern;
    public const string WornTuff = CapGrowth.WornTuff, WornShelf = CapGrowth.WornShelf, WornFlesh = CapGrowth.WornFlesh, WornPuff = Puff + KitMesh.Worn, WornDye = Dye + KitMesh.Worn;
    public const string Dark = CityLooks.Tarred;
    public const float Round = 2f * Mathf.PI;

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public readonly Grown g;
    public readonly KitRecipe r;
    public readonly KitStorey lit;
    public readonly CapRoom room;
    public int number;
    int n;

    public CapCraft(Grown g, KitRecipe r, KitStorey lit, CapRoom room, int number)
    {
        this.g = g;
        this.r = r;
        this.lit = lit;
        this.room = room;
        this.number = number;
    }

    public float U() => CapGrowth.U(number, n++, 8311);

    public float Between(float a, float b) => Mathf.Lerp(a, b, U());

    public T Any<T>(params T[] of) => of[Mathf.Min(of.Length - 1, (int)(U() * of.Length))];

    public Vector3 World(Vector3 local) => g.at + g.turn * local;

    public void In(Vector3 at, Quaternion turn, Action what)
    {
        var was = (g.at, g.turn);
        g.at = was.at + was.turn * at;
        g.turn = was.turn * turn;
        what();
        (g.at, g.turn) = was;
    }

    public void In(Vector3 at, float turn, Action what) => In(at, Quaternion.Euler(0f, turn, 0f), what);

    public Vector3 OnWall(float x, float y, float proud)
    {
        var p = World(new Vector3(x, 0f, 0f));
        var m = room.Middle;
        var q = CapGrowth.OnWall(room.wall, Mathf.Atan2(p.z - m.y, p.x - m.x), room.floor + y, -room.wall.thick - proud);
        return Quaternion.Inverse(g.turn) * (q - g.at);
    }

    public void Light(Vector3 at, float size, string look = Lantern) => lit.small.Add((World(at), size, look));

    public void Lamp(Vector3 at)
    {
        lit.lamp ??= World(at);
        Light(at, 0.5f);
    }

    public void Turned(Vector3 at, string look, int sides, params (float r, float y)[] p) =>
        g.Sheet(sides, p.Length - 1, (i, j) => at + new Vector3(Mathf.Cos(Round * i / sides) * p[j].r, p[j].y, Mathf.Sin(Round * i / sides) * p[j].r), (_, _) => look, true);

    public void Board(Vector3 lo, Vector3 hi, string look, string top = null, float corner = 0.02f)
    {
        Vector3 mid = (lo + hi) * 0.5f, half = (hi - lo) * 0.5f;
        float c = Mathf.Min(corner, Mathf.Min(half.x, half.z) * 0.9f);
        Vector3 P(int i, float y, float s)
        {
            float sx = i is 0 or 1 or 6 or 7 ? 1f : -1f, sz = i < 4 ? 1f : -1f;
            bool wide = i is 0 or 3 or 4 or 7;
            return new Vector3(mid.x + sx * (half.x - (wide ? 0f : c)) * s, y, mid.z + sz * (half.z - (wide ? c : 0f)) * s);
        }
        g.Sheet(8, 1, (i, j) => P(i, j == 0 ? lo.y : hi.y, 1f), (_, _) => look, true);
        g.Sheet(8, 1, (i, j) => P(i, hi.y, 1f - j), (_, _) => top ?? look, true);
        g.Sheet(8, 1, (i, j) => P(i, lo.y, j), (_, _) => look, true);
    }

    public void Stick(Vector3 a, Vector3 b, float round, string look = Shelf, int sides = 5) => g.Tube(new[] { a, b }, _ => round, sides, (_, _) => look);

    public void Bent(string look, float round, int sides, params Vector3[] path) => g.Tube(path, _ => round, sides, (_, _) => look);

    public void Rope(Vector3 a, Vector3 b, float sag = 0.03f, float thick = 0.018f, int parts = 4) => CapGrowth.Rope(g, a, b, sag, thick, parts);

    public void Bowl(Vector3 at, float reach, float high, string look, string holds = null)
    {
        g.Handled(reach < HandWords.CupMost ? HandWords.Cup : null, () =>
        {
            Turned(at, look, 12, (reach * 0.45f, 0f), (reach * 0.85f, high * 0.45f), (reach, high), (reach * 0.88f, high), (reach * 0.7f, high * 0.45f), (0.001f, high * 0.2f));
            if (holds != null) Turned(at, holds, 10, (reach * 0.86f, high * 0.72f), (reach * 0.5f, high * 0.86f), (0.001f, high * 0.92f));
        });
    }

    public void Jar(Vector3 at, float reach, float high, string look, string lid = null)
    {
        float neck = Between(0.55f, 0.75f);
        Turned(at, look, 11, (reach * 0.62f, 0f), (reach, high * 0.34f), (reach * 0.96f, high * 0.6f), (reach * neck, high * 0.86f), (reach * (neck + 0.1f), high), (reach * (neck - 0.05f), high * 0.98f));
        if (lid != null) CapGrowth.Cap(g, new CapForm { at = at + Vector3.up * high * 0.97f, reach = reach * (neck + 0.2f), high = high * 0.2f, inner = 0.01f, number = number + n, sides = 10, rings = 3, skin = lid, crown = lid, rim = lid });
        else Turned(at, Dark, 9, (reach * (neck - 0.03f), high * 0.93f), (0.001f, high * 0.92f));
    }

    public void MossJar(Vector3 at, float reach, float high)
    {
        Turned(at, Puff, 9, (reach * 0.8f, 0f), (reach * 0.8f, high * 0.16f));
        Turned(at, Moss, 9, (reach * 0.8f, high * 0.16f), (reach, high * 0.4f), (reach * 0.95f, high * 0.7f), (reach * 0.6f, high * 0.86f), (0.001f, high * 0.9f));
        Turned(at + Vector3.up * high * 0.86f, Shelf, 9, (reach * 0.66f, 0f), (reach * 0.66f, high * 0.14f), (0.001f, high * 0.16f));
        Light(at + Vector3.up * high * 0.6f, reach * 1.6f, Moss);
    }

    public void Lit(Vector3 at, float reach, float high, bool main = false)
    {
        CapGrowth.Little(g, at, high, reach, number + n++, Lantern);
        if (main) Lamp(at + new Vector3(0f, high * 0.92f, 0f) + Vector3.forward * reach * 0.6f);
        else Light(at + Vector3.up * high * 0.9f, reach * 1.5f);
    }

    public void Hung(Vector3 hook, float drop, float reach, bool main = false)
    {
        var at = hook - Vector3.up * drop;
        Rope(hook, at + Vector3.up * reach * 0.6f, 0f, 0.016f, 1);
        CapGrowth.Cap(g, new CapForm { at = at, reach = reach, high = reach * 0.85f, inner = 0.02f, droop = reach * 0.12f, number = number + n++, sides = 12, rings = 5, skin = Lantern, crown = Lantern, rim = Puff });
        CapGrowth.Puffball(g, at - Vector3.up * reach * 0.02f, reach * 0.4f, 3, Lantern);
        if (main) Lamp(at - Vector3.up * reach * 0.5f);
        else Light(at - Vector3.up * reach * 0.5f, reach * 1.8f);
    }

    public void Basket(Vector3 at, float reach, float high, string holds = null, float heap = 0.5f)
    {
        g.Handled(reach < HandWords.CarriedMost * 0.5f ? HandWords.Basket : null, () =>
        {
            const int courses = 5;
            g.Sheet(14, courses, (i, j) =>
            {
                float a = Round * i / 14f, v = j / (float)courses, s = reach * (0.78f + 0.22f * v + 0.025f * ((i + j) % 2));
                return at + new Vector3(Mathf.Cos(a) * s, v * high, Mathf.Sin(a) * s);
            }, (i, j) => (i / 2 + j) % 2 == 0 ? CityLooks.Plait : CityLooks.OldPlait, true);
            Turned(at, CityLooks.OldPlait, 14, (reach * 0.97f, high * 0.98f), (reach * 1.05f, high * 1.03f), (reach * 0.93f, high * 1.04f), (reach * 0.88f, high * 0.7f), (0.001f, high * 0.5f));
            if (holds == null) return;
            for (int k = 0; k < 9; k++)
            {
                float a = 2.4f * k, d = reach * 0.62f * Mathf.Sqrt(k / 9f);
                var p = at + new Vector3(Mathf.Cos(a) * d, high * (0.86f + heap * 0.4f * (1f - k / 9f)), Mathf.Sin(a) * d);
                if (holds == Flesh) CapGrowth.Little(g, p, 0.09f + 0.05f * U(), 0.05f + 0.03f * U(), number + k, null, false);
                else CapGrowth.Puffball(g, p, reach * Between(0.24f, 0.36f), number + k, holds);
            }
        });
    }

    public void Sack(Vector3 at, float size, string look = Puff, bool open = false)
    {
        int m = number + n++;
        float lean = 0.16f * (U() - 0.5f) * size;
        g.Sheet(12, 7, (i, j) =>
        {
            float a = Round * i / 12f, v = j / 7f, s = new[] { 0.42f, 0.55f, 0.58f, 0.53f, 0.43f, 0.24f, open ? 0.3f : 0.12f, open ? 0.24f : 0.17f }[j] * size;
            s *= 1f + 0.07f * CapGrowth.Wave(a + 2f * v, m, 2, 5);
            return at + new Vector3(Mathf.Cos(a) * s + lean * v, size * new[] { 0f, 0.13f, 0.38f, 0.68f, 0.92f, 1.06f, 1.13f, 1.24f }[j], Mathf.Sin(a) * s * 0.85f);
        }, (_, _) => look, true);
        Turned(at + new Vector3(lean * 0.9f, size * 1.09f, 0f), CityLooks.Rope, 8, (0.13f * size, 0f), (0.17f * size, 0.02f * size), (0.13f * size, 0.05f * size));
    }

    public void Coil(Vector3 at, float reach, float thick = 0.022f, int rounds = 5) =>
        g.Tube(Enumerable.Range(0, rounds * 12 + 1).Select(k => at + new Vector3(Mathf.Cos(Round * k / 12f), 0f, Mathf.Sin(Round * k / 12f)) * (reach * (0.8f + 0.2f * CapGrowth.U(number, k / 12, 8313))) + Vector3.up * (thick * (0.8f + 1.5f * k / 12f))).ToList(), _ => thick, 5, (_, _) => CityLooks.Rope);

    public void Skein(Vector3 hook, float drop, string look, float wide = 0.05f)
    {
        for (int k = -1; k <= 1; k++)
        {
            float s = k * wide * 0.5f, d = drop * Between(0.92f, 1.05f);
            Bent(look, wide * 0.36f, 5, hook + new Vector3(s * 0.2f, 0f, 0.02f), hook + new Vector3(s, -d * 0.4f, 0.035f), hook + new Vector3(s * 1.2f, -d, 0.03f));
        }
        Stick(hook - new Vector3(0.03f, 0f, 0f), hook + new Vector3(0.03f, 0.005f, 0.05f), 0.014f);
    }

    public void Bundle(Vector3 hook, float drop, string look, int stalks = 6)
    {
        Rope(hook, hook - Vector3.up * 0.09f, 0f, 0.012f, 1);
        for (int k = 0; k < stalks; k++)
        {
            float a = Round * k / stalks + U();
            var foot = hook - Vector3.up * 0.08f;
            var tip = foot + new Vector3(Mathf.Cos(a) * drop * 0.26f, -drop * Between(0.8f, 1.05f), Mathf.Sin(a) * drop * 0.2f);
            Stick(foot, tip, 0.007f, look, 4);
            In(tip, Quaternion.Euler(180f + 20f * (U() - 0.5f), 0f, 25f * (U() - 0.5f)), () => CapGrowth.Little(g, Vector3.zero, 0.09f, 0.045f, number + k, look == Shelf ? null : look, false));
        }
    }

    public void Strung(Vector3 a, Vector3 b, int count, float size, string look = null)
    {
        Rope(a, b, 0.05f, 0.012f);
        for (int k = 0; k < count; k++)
        {
            float t = (k + 0.5f) / count;
            var p = Vector3.Lerp(a, b, t) - Vector3.up * (0.2f * t * (1f - t) + size * 0.7f);
            CapGrowth.Cap(g, new CapForm { at = p, reach = size * Between(0.8f, 1.15f), high = size * 0.7f, inner = 0.008f, droop = size * 0.3f, tilt = new Vector2(U() - 0.5f, U() - 0.5f), number = number + k, sides = 8, rings = 3, skin = look, crown = look, rim = look });
        }
    }

    public void Cloth(Vector3 a, Vector3 b, float drop, string look, float fold = 0.04f)
    {
        var along = b - a;
        var across = Vector3.Cross(along, Vector3.up).normalized;
        int m = number + n++;
        g.Leaf(10, 6, (i, j) =>
        {
            float u = i / 10f, v = j / 6f;
            return a + along * (u + 0.03f * v * CapGrowth.Wave(6f * u, m + 2, 1, 3)) - Vector3.up * (drop * v * (1f + 0.05f * CapGrowth.Wave(6f * u, m, 1, 4)) + 0.03f * Mathf.Sin(Mathf.PI * u)) + across * (fold * (0.3f + 0.7f * v) * CapGrowth.Wave(9f * u, m + 1, 1, 4));
        }, look);
    }

    public void Cloak(float x, float y, string look, bool hood = true)
    {
        if (Windowed(x, 0.2f) || ByTheFire(OnWall(x, 1f, 0f), 0.1f)) return;
        var hook = OnWall(x, y, 0.02f);
        int m = number + n++;
        float drop = Between(0.75f, 0.95f);
        g.Leaf(12, 7, (i, j) =>
        {
            float u = i / 12f - 0.5f, v = j / 7f, wide = 0.1f + 0.36f * Mathf.Pow(v, 0.7f);
            float fold = 0.028f * v * Mathf.Sin(24f * u + 5f * U0(m)) + 0.02f * CapGrowth.Wave(7f * u, m, 1, 4) * v;
            return hook + new Vector3(u * wide, -drop * v + 0.03f * Mathf.Abs(u), 0.05f + 0.09f * Mathf.Cos(Mathf.PI * u) * (0.4f + 0.6f * v) + fold);
        }, look);
        if (hood) CapGrowth.Puffball(g, hook + new Vector3(0f, -0.08f, 0.07f), 0.09f, m, look);
        Stick(hook - Vector3.forward * 0.03f, hook + new Vector3(0f, 0.02f, 0.09f), 0.016f);
    }

    static float U0(int m) => CapGrowth.U(m, 1, 8317);

    public void Net(Vector3 a, Vector3 b, float drop, int across, int down, string look = CityLooks.Net)
    {
        int m = number + n++;
        Vector3 P(float u, float v) => Vector3.Lerp(a, b, u) - Vector3.up * (drop * v * (1f - 0.35f * Mathf.Abs(2f * u - 1f)) + 0.12f * Mathf.Sin(Mathf.PI * u)) + Vector3.forward * (0.05f + 0.05f * v * CapGrowth.Wave(5f * u, m, 1, 3));
        for (int i = 0; i <= across + down; i++)
            foreach (int way in new[] { 1, -1 })
            {
                var path = new List<Vector3>();
                for (int j = 0; j <= down; j++)
                {
                    int k = way > 0 ? i - down + j : i - j;
                    if (k >= 0 && k <= across) path.Add(P(k / (float)across, j / (float)down));
                }
                if (path.Count > 1) g.Tube(path, _ => 0.0055f, 3, (_, _) => look, null, false);
            }
        g.Tube(Enumerable.Range(0, 9).Select(k => P(k / 8f, 0f)).ToList(), _ => 0.012f, 5, (_, _) => CityLooks.Rope);
        for (int k = 0; k < 5; k++) CapGrowth.Puffball(g, P((k + 0.5f) / 5f, 0f), 0.035f, k, Any(Puff, Shelf));
    }

    public void Mat(Vector3 at, float reachX, float reachZ, string look, string band, float turn = 0f)
    {
        int m = number + n++;
        In(at, turn, () => g.Sheet(26, 5, (i, j) =>
        {
            float a = Round * i / 26f, v = 1f - j / 5f, w = 1f + 0.02f * CapGrowth.Wave(a, m, 3, 7);
            return new Vector3(Mathf.Cos(a) * reachX * v * w, j == 0 ? 0.003f : 0.016f, Mathf.Sin(a) * reachZ * v * w);
        }, (_, j) => j is 1 or 3 ? band : look, true));
    }

    public void Loaf(Vector3 at, float size) => g.Handled(HandWords.Bread, () => SmallThings.Loaf(g, at, new Vector3(size * 1.9f, size * 0.95f, size * 1.35f), WornPuff, 180f * U(), Puff));

    public void Eel(Vector3 a, Vector3 b, float round, string look = CityLooks.Smoked)
    {
        var side = Vector3.Cross(b - a, Vector3.up + Vector3.forward * 0.3f).normalized * (b - a).magnitude * 0.07f;
        g.Tube(Enumerable.Range(0, 7).Select(k => Vector3.Lerp(a, b, k / 6f) + side * Mathf.Sin(k * 1.4f + number)).ToList(), t => round * Mathf.Sin(Mathf.PI * Mathf.Clamp(0.18f + 0.8f * t, 0f, 0.97f)), 6, (_, _) => look);
    }

    public void Pouffe(Vector3 at, float reach, string look, float facing)
    {
        g.Sheet(16, 7, (i, j) =>
        {
            float a = Round * i / 16f, up = Mathf.Lerp(-0.9f, 1.5708f, j / 7f), s = reach * (1f + 0.03f * CapGrowth.Wave(a, number + 3, 2, 5) - 0.05f * Mathf.Abs(Mathf.Sin(4f * a)) * Mathf.Max(0f, Mathf.Sin(up)));
            return at + new Vector3(Mathf.Cos(a) * Mathf.Cos(up) * s, 0.21f + Mathf.Sin(up) * (up > 0f ? 0.2f : 0.27f), Mathf.Sin(a) * Mathf.Cos(up) * s);
        }, (_, _) => look, true);
        CapGrowth.Puffball(g, at + Vector3.up * 0.4f, 0.035f, 2, Dye);
        Seat(at + Vector3.up * 0.4f, facing);
    }

    public void Seat(Vector3 at, float facing, int takes = 1)
    {
        var way = g.turn * (Quaternion.Euler(0f, facing, 0f) * Vector3.forward);
        r.rests.Add(new KitRest(World(at), Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, RestPose.Seat, takes, "seat"));
    }

    public void Lie(Vector3 at, float facing, int takes, string piece)
    {
        var way = g.turn * (Quaternion.Euler(0f, facing, 0f) * Vector3.forward);
        r.rests.Add(new KitRest(World(at), Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, RestPose.Lying, takes, piece));
    }

    public void Bed(float x, float z, float along, float across, string cover, int sleeps, string piece, float high = 0.42f, float turn = 0f) => In(new Vector3(x, 0f, z), turn, () =>
    {
        int m = number + n++;
        float hx = along * 0.5f, hz = across * 0.5f;
        foreach (float s in new[] { -1f, 1f })
            if (high > 0.3f) CapGrowth.Boulder(g, new Vector3(s * hx * 0.55f, 0.06f, 0f), new Vector3(0.17f, 0.15f, hz * 0.7f), 0f, m + (s > 0f ? 1 : 0), Tuff);
        Vector3 Rim(float a, float v, float y)
        {
            float c = Mathf.Cos(a), s = Mathf.Sin(a), e = Mathf.Pow(Mathf.Pow(Mathf.Abs(c), 3f) + Mathf.Pow(Mathf.Abs(s), 3f), -1f / 3f), w = 1f + 0.018f * CapGrowth.Wave(a, m, 2, 6);
            return new Vector3(c * e * hx * v * w, y + (v > 0.8f ? 0.05f * Mathf.Max(0f, -c) : 0f), s * e * hz * v * w);
        }
        var bowl = new (float v, float y)[] { (0.5f, high * 0.22f), (0.82f, high * 0.42f), (0.97f, high * 0.82f), (1f, high * 1.12f), (0.95f, high * 1.2f), (0.9f, high * 1.1f), (0.86f, high * 0.8f), (0.01f, high * 0.7f) };
        g.Sheet(28, bowl.Length - 1, (i, j) => Rim(Round * i / 28f, bowl[j].v, bowl[j].y), (_, j) => j < 2 ? CityLooks.CapFoot : j is 3 or 4 ? CityLooks.CapRim : Flesh, true);
        g.Sheet(24, 4, (i, j) => Rim(Round * i / 24f, new[] { 0.9f, 0.84f, 0.55f, 0.01f }[Mathf.Min(j, 3)], high * new[] { 0.8f, 1.02f, 1.12f, 1.14f, 1.14f }[j] + 0.012f * CapGrowth.Wave(Round * i / 24f + j, m + 4, 2, 5)), (_, _) => Puff, true);
        int pillows = sleeps > 1 ? 2 : 1;
        for (int k = 0; k < pillows; k++) CapGrowth.Boulder(g, new Vector3(-hx * 0.68f, high * 1.2f, pillows == 1 ? 0.02f : (k - 0.5f) * across * 0.42f), new Vector3(0.15f, 0.085f, Mathf.Min(0.24f, across * 0.26f)), 12f * (U() - 0.5f), m + 9 + k, k == 0 ? CityLooks.Linen : CityLooks.Cloth);
        float back = Between(-0.42f, -0.2f), thrown = U();
        g.Leaf(16, 12, (i, j) =>
        {
            float u = i / 16f, w = j / 12f * 2f - 1f, x0 = Mathf.Lerp(back + 0.05f * CapGrowth.Wave(3f * w, m + 5, 1, 3), 0.93f, u), over = Mathf.Max(0f, Mathf.Abs(w) - 0.8f) / 0.2f;
            float side = w * (0.93f + 0.1f * over), lump = 0.09f * Mathf.Exp(-w * w * 5f) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(u * 1.05f));
            float y = high * 1.2f + 0.065f + lump + 0.022f * CapGrowth.Wave(6f * u + 3f * w, m + 6, 1, 5) - (w > 0f ? 0.34f + 0.12f * thrown : 0.08f) * over * over * high * 1.7f;
            return new Vector3(x0 * hx, y, side * hz + (w > 0f ? 0.035f * over : 0f));
        }, cover);
        g.Leaf(2, 12, (i, j) =>
        {
            float w = j / 12f * 2f - 1f, x0 = back + 0.05f * CapGrowth.Wave(3f * w, m + 5, 1, 3);
            return new Vector3((x0 + 0.13f * i) * hx, high * 1.2f + 0.088f + 0.02f * i + 0.02f * CapGrowth.Wave(3f * w, m + 6, 1, 5) - 0.05f * Mathf.Max(0f, Mathf.Abs(w) - 0.8f) / 0.2f, w * 0.92f * hz);
        }, CityLooks.Linen);
        Lie(new Vector3(0f, high * 1.25f, 0f), 90f, sleeps, piece);
    });

    public bool Windowed(float x, float wide)
    {
        var p = World(new Vector3(x, 0f, 0f));
        var m = room.Middle;
        return room.Windowed(Mathf.Atan2(p.z - m.y, p.x - m.x), wide * 0.5f);
    }

    bool ByTheFire(Vector3 local, float wide)
    {
        if (lit.fire is not { } fire) return false;
        var p = World(local);
        return new Vector2(p.x - fire.x, p.z - fire.z).magnitude < 0.95f + wide * 0.5f;
    }

    public void Hanging(float x, float wide, float top, float drop, string look)
    {
        if (Windowed(x, wide) || ByTheFire(OnWall(x, 1f, 0f), wide)) return;
        string band = Any(CityLooks.Linen, Dye, CityLooks.OchreBoard, CityLooks.Madder), other = look == band ? CityLooks.Woad : band;
        int way = (int)(U() * 3f), m = number + n++;
        Vector3 On(int i, int j) => OnWall(x + (i / 18f - 0.5f) * wide, top - drop * j / 12f - 0.012f * Mathf.Abs(Mathf.Sin(0.52f * i)), 0.035f + 0.014f * CapGrowth.Wave(0.5f * i, m, 1, 4) * j / 12f);
        string At(int i, int j) => way switch
        {
            0 => j is 1 or 2 or 9 or 10 ? other : j == 6 ? CityLooks.Linen : look,
            1 => (Mathf.Abs(i - 8.5f) + Mathf.Abs(j - 5.5f) * 1.5f) % 6f < 2f ? other : look,
            _ => (i / 3 + j / 3) % 2 == 0 && j is > 1 and < 11 ? other : look,
        };
        g.Sheet(18, 12, On, At);
        g.Sheet(18, 12, On, At, false, true);
        g.Tube(Enumerable.Range(0, 7).Select(k => OnWall(x + (k / 6f - 0.5f) * (wide + 0.12f), top + 0.01f, 0.04f)).ToList(), _ => 0.016f, 6, (_, _) => Shelf);
        for (int k = 0; k < 13; k++)
        {
            var p = On(Mathf.RoundToInt(k * 1.5f), 12);
            Stick(p, p - Vector3.up * 0.07f, 0.006f, other, 3);
        }
    }

    public bool Shelves(float x, float wide, params float[] heights)
    {
        if (Windowed(x, wide)) return false;
        foreach (float y in heights)
        {
            g.Sheet(10, 1, (i, j) => OnWall(x + (i / 10f - 0.5f) * wide, y, j == 0 ? -0.03f : 0.2f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp(i / 10f, 0.06f, 0.94f))), 0.35f)), (_, _) => Shelf);
            g.Sheet(10, 1, (i, j) => OnWall(x + (i / 10f - 0.5f) * wide, y - 0.045f * (1 - j) - 0.02f, j == 0 ? -0.03f : 0.2f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp(i / 10f, 0.06f, 0.94f))), 0.35f)), (_, _) => CityLooks.CapGill, false, true);
            g.Leaf(10, 1, (i, j) => OnWall(x + (i / 10f - 0.5f) * wide, y - 0.02f * j, 0.2f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp(i / 10f, 0.06f, 0.94f))), 0.35f)), Puff);
        }
        return true;
    }

    public Vector3 OnShelf(float x, float y) => OnWall(x, y, Between(0.07f, 0.1f));

    public void Clutter(float x, float wide, float y, int count)
    {
        if (Windowed(x, wide)) return;
        for (int k = 0; k < count; k++)
        {
            var p = OnShelf(x + wide * ((k + 0.5f + 0.4f * (U() - 0.5f)) / count - 0.5f), y);
            float s = Mathf.Min(0.062f, wide / count * 0.42f);
            switch ((int)(U() * 7f))
            {
                case 0: Jar(p, s, Between(0.12f, 0.19f), Any(Tuff, WornTuff, Flesh), U() < 0.5f ? Any(CityLooks.CapSkin, Shelf) : null); break;
                case 1: Bowl(p, s, 0.06f, Any(Flesh, WornShelf), U() < 0.5f ? Any(Puff, CityLooks.CapSkin) : null); break;
                case 2: for (int j = 0; j < 3; j++) Bowl(p + Vector3.up * 0.022f * j, s * (1f - 0.05f * j), 0.045f, Any(Flesh, WornFlesh)); break;
                case 3: CapGrowth.Little(g, p, Between(0.1f, 0.15f), s * 0.8f, number + k, null, false); break;
                case 4: Board(p + new Vector3(-s, 0f, -0.05f), p + new Vector3(s, Between(0.08f, 0.13f), 0.05f), Any(WornShelf, Shelf), Dye); break;
                case 5: Turned(p, Any(Puff, Dye, CityLooks.Woad), 8, (s * 0.7f, 0f), (s * 0.75f, 0.02f), (s * 0.4f, 0.1f), (s * 0.55f, 0.12f), (0.001f, 0.125f)); break;
                default: CapGrowth.Puffball(g, p + Vector3.up * s * 0.4f, s * 0.9f, k); break;
            }
        }
    }
}
