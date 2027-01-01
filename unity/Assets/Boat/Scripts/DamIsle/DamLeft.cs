using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// What lies on the bed of the dam's lake (702) and is found when the water is let down: the trees that fell since, half in the mud; what people left when the water came, each where it was last used: a cart with a wheel off by the road, a boat that sank at its rope, a millstone before the ruined house, a trough by the well, a bench, jars, a plough in the garden, a ladder, a hearth with its pot; and stones. All of it firm where one could trip on it, none of it higher than a body steps or walks round.
public sealed class DamLeft
{
    public readonly CastleShape things = new(), timber = new();
    readonly DamLand land;
    int turn;
    static readonly Color Sodden = new(0.29f, 0.245f, 0.19f), Grey = new(0.40f, 0.375f, 0.325f), Grit = new(0.46f, 0.44f, 0.38f), Clayish = new(0.42f, 0.29f, 0.21f), Rust = new(0.33f, 0.20f, 0.12f);

    float U(float a, float b) => Mathf.Lerp(a, b, Seeded.Unit(DamSite.Seed, 171, turn++));

    public DamLeft(DamLand land)
    {
        this.land = land;
        things.firm = timber.firm = false;
        Cart(new Vector2(-26.5f, 1.6f), 24f);
        Boat(new Vector2(12f, 17.5f), 62f);
        Millstone(new Vector2(-35.2f, 0.8f), 15f);
        Trough(new Vector2(-18.2f, 2.6f), 70f);
        Bench(new Vector2(-41.6f, 7.6f), 4f);
        Plough(new Vector2(-4f, 6.4f), 140f);
        Ladder(new Vector2(-33.6f, 8.2f), 100f);
        Hearth(new Vector2(-46.2f, 9.2f));
        Jars(new Vector2(-28.2f, 8.2f), 5);
        Jars(new Vector2(-43.4f, -1.6f), 4);
        Timber();
    }

    Vector3 On(Vector2 p, float up = 0f) => new(p.x, land.Height(p) + up, p.y);

    void Firm(CastleShape s, float x0, float x1, float high, float z0, float z1) => Firm(s, x0, x1, -0.3f, high, z0, z1);

    static void Firm(CastleShape s, float x0, float x1, float low, float high, float z0, float z1)
    {
        s.firm = true;
        s.Solid(x0, x1, low, high, z0, z1);
        s.firm = false;
    }

    void Wheel(Vector3 mid, Vector3 along, Vector3 over, float round, Color c)
    {
        const int Parts = 14;
        var line = new Vector3[Parts + 1];
        var thick = new float[Parts + 1];
        for (int k = 0; k <= Parts; k++) (line[k], thick[k]) = (mid + (along * Mathf.Cos(k * 6.2832f / Parts) + over * Mathf.Sin(k * 6.2832f / Parts)) * round, 0.055f);
        things.Tube(line, thick, 6, CastleIsleStuff.Wood, c);
        for (int k = 0; k < 7; k++)
        {
            if (k == 3) continue;
            float a = k * 6.2832f / 7f;
            things.Tube(new[] { mid, mid + (along * Mathf.Cos(a) + over * Mathf.Sin(a)) * round }, new[] { 0.035f, 0.028f }, 5, CastleIsleStuff.Wood, c * 0.94f, true);
        }
        var out1 = Vector3.Cross(along, over).normalized;
        things.Tube(new[] { mid - out1 * 0.12f, mid + out1 * 0.12f }, new[] { 0.10f, 0.10f }, 8, CastleIsleStuff.Wood, c * 0.8f, true);
    }

    void Cart(Vector2 p, float degrees)
    {
        things.Frame(On(p), degrees);
        float tips = 0.20f;
        Vector3 Bed(float x, float y, float z) => V(x, 0.42f + y + z * tips, z);
        for (int k = 0; k < 6; k++)
        {
            float x = -0.52f + k * 0.21f;
            if (k == 4) continue;
            things.Quad(Bed(x, 0f, -0.95f), Bed(x + 0.195f, 0f, -0.95f), Bed(x + 0.195f, 0f, U(0.7f, 1f)), Bed(x, 0f, U(0.7f, 1f)), CastleIsleStuff.Boards, Sodden * U(0.85f, 1.2f), Vector3.up);
            things.Quad(Bed(x, -0.05f, -0.95f), Bed(x + 0.195f, -0.05f, -0.95f), Bed(x + 0.195f, -0.05f, 0.9f), Bed(x, -0.05f, 0.9f), CastleIsleStuff.Boards, Sodden * 0.5f, Vector3.down);
        }
        foreach (int side in new[] { -1, 1 })
        {
            things.Tube(new[] { Bed(side * 0.56f, -0.03f, -1.05f), Bed(side * 0.56f, -0.03f, 1.1f), Bed(side * 0.46f, -0.08f, 2.5f) }, new[] { 0.05f, 0.05f, 0.035f }, 6, CastleIsleStuff.Wood, Sodden * 1.1f, true);
            for (int k = 0; k < 4; k++) things.Tube(new[] { Bed(side * 0.56f, 0f, -0.85f + k * 0.55f), Bed(side * 0.62f, 0.38f + U(-0.12f, 0.05f), -0.85f + k * 0.55f) }, new[] { 0.024f, 0.02f }, 5, CastleIsleStuff.Wood, Sodden, true);
        }
        things.Tube(new[] { Bed(-0.62f, 0.36f, -0.9f), Bed(-0.62f, 0.34f, 0.85f) }, new[] { 0.028f, 0.028f }, 5, CastleIsleStuff.Wood, Sodden * 1.05f, true);
        things.Tube(new[] { V(-0.85f, 0.40f, -0.1f), V(0.78f, 0.36f, -0.1f) }, new[] { 0.045f, 0.045f }, 6, CastleIsleStuff.Wood, Sodden * 0.8f, true);
        Wheel(V(-0.78f, 0.42f, -0.1f), Vector3.forward, V(-0.08f, 1f, 0f).normalized, 0.52f, Sodden * 1.1f);
        Wheel(V(1.55f, 0.07f, 0.55f), Vector3.forward, V(1f, 0.10f, 0f).normalized, 0.52f, Sodden * 1.05f);
        Firm(things, -0.7f, 0.7f, 0.45f, -1f, 1f);
    }

    void Boat(Vector2 p, float degrees)
    {
        var hull = DamBoats.Small();
        things.Frame(On(p, 0.02f), degrees);
        float heel = 0.36f, c = Mathf.Cos(heel), d = Mathf.Sin(heel);
        int first = things.at.Count;
        for (int k = 0; k < hull.at.Count; k++)
        {
            Vector3 a = hull.at[k] * 1.25f, n = hull.up[k];
            things.Corner(V(a.x * c - a.y * d, a.x * d + a.y * c, a.z), V(n.x * c - n.y * d, n.x * d + n.y * c, n.z), hull.on[k], hull.stuff[k], Color.Lerp(hull.colour[k], Grey, 0.75f) * 0.8f);
        }
        for (int k = 0; k < hull.tris.Count; k += 3) things.Tri(first + hull.tris[k], first + hull.tris[k + 1], first + hull.tris[k + 2]);
        Firm(things, -0.75f, 0.6f, 0.4f, -2f, 2f);
        things.Tube(new[] { V(0f, 0.30f, 2.3f), V(0.3f, 0.03f, 3.1f), V(0.1f, 0.02f, 4.2f), V(0.7f, 0.03f, 5.1f) }, new[] { 0.02f, 0.02f, 0.02f, 0.02f }, 5, CastleIsleStuff.Rope, Grey * 0.8f);
        things.Box(0.5f, 0.95f, -0.15f, 0.24f, 4.95f, 5.35f, CastleIsleStuff.Block, Grit * 0.8f);
    }

    void Disc(Vector3 mid, Vector3 axis, float round, float hole, float thick, Color c)
    {
        const int Parts = 18;
        Vector3 a = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized, b = Vector3.Cross(axis, a), up = axis * (thick * 0.5f);
        for (int k = 0; k < Parts; k++)
        {
            float s = k * 6.2832f / Parts, t = (k + 1) * 6.2832f / Parts;
            Vector3 p = a * Mathf.Cos(s) + b * Mathf.Sin(s), q = a * Mathf.Cos(t) + b * Mathf.Sin(t);
            things.Quad(mid + p * hole + up, mid + q * hole + up, mid + q * round + up, mid + p * round + up, CastleIsleStuff.Block, c, axis);
            things.Quad(mid + p * hole - up, mid + q * hole - up, mid + q * round - up, mid + p * round - up, CastleIsleStuff.Block, c * 0.8f, -axis);
            things.Quad(mid + p * round + up, mid + q * round + up, mid + q * round - up, mid + p * round - up, CastleIsleStuff.Block, c * 0.86f, p + q);
            things.Quad(mid + p * hole + up, mid + q * hole + up, mid + q * hole - up, mid + p * hole - up, CastleIsleStuff.Block, c * 0.45f, -p - q);
        }
    }

    void Millstone(Vector2 p, float degrees)
    {
        things.Frame(On(p), degrees);
        Disc(V(0f, 0.10f, 0f), V(0.05f, 1f, 0.03f).normalized, 0.62f, 0.10f, 0.24f, Grit);
        Disc(V(0.86f, 0.36f, 0.1f), V(0.86f, 0.50f, 0.05f).normalized, 0.60f, 0.10f, 0.20f, Grit * 0.9f);
        Firm(things, -0.55f, 1.2f, 0.4f, -0.55f, 0.6f);
    }

    void Trough(Vector2 p, float degrees)
    {
        things.Frame(On(p), degrees);
        foreach (int side in new[] { -1, 1 })
        {
            things.Box(-0.95f, 0.95f, -0.2f, 0.46f, side * 0.33f - 0.08f, side * 0.33f + 0.08f, CastleIsleStuff.Block, Grit * U(0.9f, 1.05f));
            things.Box(side * 0.87f - 0.08f, side * 0.87f + 0.08f, -0.2f, 0.46f, -0.25f, 0.25f, CastleIsleStuff.Block, Grit * U(0.85f, 1f));
        }
        things.Box(-0.8f, 0.8f, -0.1f, 0.22f, -0.25f, 0.25f, CastleIsleStuff.Moss, new Color(0.17f, 0.16f, 0.10f));
        Firm(things, -0.95f, 0.95f, 0.46f, -0.41f, 0.41f);
    }

    void Bench(Vector2 p, float degrees)
    {
        things.Frame(On(p), degrees);
        things.Box(-0.9f, 0.9f, 0.36f, 0.47f, -0.2f, 0.2f, CastleIsleStuff.Block, Grit);
        foreach (int side in new[] { -1, 1 }) things.Box(side * 0.62f - 0.13f, side * 0.62f + 0.13f, -0.2f, 0.36f, -0.17f, 0.17f, CastleIsleStuff.Block, Grit * 0.85f);
        Firm(things, -0.9f, 0.9f, 0.47f, -0.2f, 0.2f);
    }

    void Plough(Vector2 p, float degrees)
    {
        things.Frame(On(p), degrees);
        things.Tube(new[] { V(0f, 0.10f, -1.1f), V(0f, 0.30f, -0.2f), V(0f, 0.42f, 0.9f), V(0.05f, 0.30f, 2.1f) }, new[] { 0.06f, 0.07f, 0.055f, 0.045f }, 6, CastleIsleStuff.Wood, Sodden * 1.1f, true);
        foreach (int side in new[] { -1, 1 }) things.Tube(new[] { V(0f, 0.12f, -0.9f), V(side * 0.18f, 0.52f, -1.35f), V(side * 0.27f, 0.78f + side * 0.05f, -1.75f) }, new[] { 0.035f, 0.03f, 0.03f }, 5, CastleIsleStuff.Wood, Sodden, true);
        things.Quad(V(-0.03f, 0.22f, -0.7f), V(0.02f, 0.18f, -0.1f), V(0.03f, -0.12f, 0.15f), V(-0.15f, -0.12f, -0.6f), CastleIsleStuff.Bronze, Rust, Vector3.left);
        things.Quad(V(-0.02f, 0.22f, -0.7f), V(0.03f, 0.18f, -0.1f), V(0.04f, -0.12f, 0.15f), V(-0.14f, -0.12f, -0.6f), CastleIsleStuff.Bronze, Rust * 0.8f, Vector3.right);
    }

    void Ladder(Vector2 p, float degrees)
    {
        things.Frame(On(p, 0.05f), degrees);
        foreach (int side in new[] { -1, 1 }) things.Tube(new[] { V(side * 0.22f, 0.03f, -1.5f), V(side * 0.21f, 0.05f, 1.6f) }, new[] { 0.035f, 0.03f }, 6, CastleIsleStuff.Wood, Sodden * 1.15f, true);
        for (int k = 0; k < 8; k++)
            if (k != 5) things.Tube(new[] { V(-0.22f, 0.05f, -1.3f + k * 0.38f), V(k == 2 ? 0.02f : 0.22f, k == 2 ? -0.02f : 0.05f, -1.3f + k * 0.38f) }, new[] { 0.02f, 0.02f }, 5, CastleIsleStuff.Wood, Sodden, true);
    }

    void Hearth(Vector2 p)
    {
        things.Frame(On(p, 0.05f));
        for (int k = 0; k < 8; k++)
        {
            float a = k * 0.785f + U(-0.12f, 0.12f), r = U(0.40f, 0.48f), h = U(0.10f, 0.2f);
            things.Box(Mathf.Cos(a) * r - 0.11f, Mathf.Cos(a) * r + 0.11f, -0.1f, h, Mathf.Sin(a) * r - 0.09f, Mathf.Sin(a) * r + 0.09f, CastleIsleStuff.Block, Grit * U(0.55f, 0.8f));
        }
        Pot(V(0.05f, 0.02f, 0f), 0.42f, 0f, Rust * 0.6f, CastleIsleStuff.Bronze);
    }

    void Pot(Vector3 at, float tall, float lies, Color c, CastleIsleStuff stuff = CastleIsleStuff.Earth)
    {
        var line = new Vector3[7];
        var round = new float[7];
        float a = U(0f, 6.28f);
        var axis = Vector3.Lerp(Vector3.up, V(Mathf.Cos(a), 0.12f, Mathf.Sin(a)), lies).normalized;
        for (int k = 0; k < 7; k++) (line[k], round[k]) = (at + axis * (tall * k / 6f) + Vector3.up * (lies * tall * 0.28f), tall * new[] { 0.16f, 0.30f, 0.37f, 0.36f, 0.27f, 0.17f, 0.20f }[k]);
        things.Tube(line, round, 11, stuff, c);
    }

    void Jars(Vector2 p, int many)
    {
        things.Frame(On(p), U(0f, 360f));
        for (int k = 0; k < many; k++) Pot(V((k % 3) * 0.5f + U(-0.1f, 0.1f), -0.04f, k / 3 * 0.52f + U(-0.1f, 0.1f)), U(0.45f, 0.8f), k % 3 == 1 ? 0.95f : U(0f, 0.18f), Clayish * U(0.75f, 1.1f));
    }

    bool Free(Vector2 p, float round)
    {
        foreach (var w in land.ways) if (w.From(p, out _) < w.half + round) return false;
        foreach (var h in DamDrowned.Stood) if ((new Vector2(h.x, h.z) - p).magnitude < 4.5f + round) return false;
        return (p - DamDrowned.Tower).magnitude > 3f + round && DamBody.InLake(p.x, p.y);
    }

    void Timber()
    {
        int laid = 0;
        for (int k = 0; k < 600 && laid < 22; k++)
        {
            float a = U(0f, 6.283f), r = U(0.45f, 1.0f), way = U(0f, 6.283f), far = U(3.5f, 8.5f);
            Vector2 p = DamSite.Basin + new Vector2(Mathf.Sin(a) * 64f, Mathf.Cos(a) * 76f) * r, d = new Vector2(Mathf.Sin(way), Mathf.Cos(way)), q = p + d * far;
            float y = land.Height(p), z = land.Height(q);
            if (y is < 22.5f or > 30.2f || z is < 22f or > 30.4f || Mathf.Abs(y - z) > far * 0.35f || p.y < -90f || !Free(p, 1.2f) || !Free(q, 1.2f) || !Free((p + q) * 0.5f, 1.2f)) continue;
            Fallen(p, q, y, z, far);
            laid++;
        }
    }

    void Fallen(Vector2 p, Vector2 q, float y, float z, float far)
    {
        timber.Frame(Vector3.zero);
        float thick = far * U(0.022f, 0.034f) + 0.06f;
        var c = Grey * U(0.70f, 1.05f);
        const int Parts = 6;
        var line = new Vector3[Parts + 1];
        var round = new float[Parts + 1];
        for (int k = 0; k <= Parts; k++)
        {
            float t = k / (float)Parts;
            var at = Vector2.Lerp(p, q, t);
            line[k] = new Vector3(at.x + U(-0.1f, 0.1f), Mathf.Max(Mathf.Lerp(y, z, t), land.Height(at)) + thick * (0.45f + 0.5f * t), at.y + U(-0.1f, 0.1f));
            round[k] = thick * (1f - 0.68f * t);
        }
        timber.Tube(line, round, 7, CastleIsleStuff.Wood, c, true);
        var way = (line[Parts] - line[0]).normalized;
        var aside = Vector3.Cross(Vector3.up, way).normalized;
        for (int k = 0; k < 7; k++)
        {
            float a = k * 6.2832f / 7f + U(-0.3f, 0.3f), out1 = U(0.35f, 0.9f);
            var to = line[0] + (aside * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a)) * out1 - way * U(0.1f, 0.5f);
            timber.Tube(new[] { line[0] + way * 0.2f, Vector3.Lerp(line[0], to, 0.6f) + Vector3.up * 0.05f, to }, new[] { thick * 0.5f, thick * 0.32f, 0.012f }, 4, CastleIsleStuff.Wood, c * 0.8f);
        }
        for (int k = 0; k < 5; k++)
        {
            float t = U(0.35f, 0.92f), side = U(0f, 1f) < 0.5f ? -1f : 1f, out1 = far * U(0.08f, 0.2f);
            var from = CastlePlant.On(line, t);
            var tip = from + aside * (side * out1) + Vector3.up * U(0.0f, 0.75f) + way * (out1 * 0.6f);
            timber.Tube(new[] { from, Vector3.Lerp(from, tip, 0.55f) + Vector3.up * 0.06f, tip }, new[] { thick * 0.34f, thick * 0.2f, 0.01f }, 4, CastleIsleStuff.Wood, c * U(0.85f, 1.05f));
        }
        var mid = (line[0] + line[Parts]) * 0.5f;
        timber.Frame(mid, Mathf.Atan2(way.z, way.x) * Mathf.Rad2Deg);
        float low = Mathf.Min(line[0].y, line[Parts].y) - mid.y;
        Firm(timber, -far * 0.5f, far * 0.5f, low - 0.5f, Mathf.Min(low + thick * 1.6f, 0.4f), -thick * 0.8f, thick * 0.8f);
    }
}
