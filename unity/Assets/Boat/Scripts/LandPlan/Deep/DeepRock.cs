// The reef's edge as a solid (brief 316): sand lanes between coral on its top at 8 m, a wall that goes down past seeing, ledges and overhangs on it, the great grotto with two holes in its roof, the dark way into it from the deep street, the arch a ship could sail through, and the hollows that hold the bells of air. Metres, x along the edge, z out to the blue, y up from the sea's face. Only + - x / and square roots.
using UnityEngine;
using static DeepSums;

public static class DeepRock
{
    public const float GrottoFloor = -33f, Street = -45f, Lane = -9.6f, UpperBell = -16.4f, LowerBell = -43f, Road = -24f;
    public static readonly Vector3 Lo = new(-136f, -78f, -76f), Hi = new(120f, -4f, 68f);

    public readonly struct Ledge
    {
        public readonly float from, to, top, wide;
        public Ledge(float from, float to, float top, float wide) { this.from = from; this.to = to; this.top = top; this.wide = wide; }
    }

    public static readonly Ledge[] Ledges =
    {
        new(-62f, 70f, Street, 11.5f), new(24f, 57f, -30f, 12f), new(-9f, 28f, GrottoFloor - 0.2f, 8f), new(-50f, -17f, -22.5f, 5.5f), new(-46f, -20f, -34.5f, 7f), new(-134f, -57f, Road, 7.5f),
    };

    static readonly Vector4[] Pillars = { new(-25f, -47f, 3f, 1f), new(35f, -18f, 2.7f, 2f), new(24f, -57f, 2.3f, 3f), new(-9f, -22f, 2.2f, 4f) };

    public static readonly Vector3[] Dark = { new(-14f, -30.6f, -38f), new(-33f, -33f, -35f), new(-45f, -38f, -23f), new(-52f, -42f, -8f), new(-52f, -42f, 6f) };

    public static readonly Vector3 HoleA = new(12f, -10f, -27f), HoleB = new(33f, -10f, -36f);

    public static readonly (Vector3 at, Vector3 wide, Vector3 mouth)[] Chapels =
    {
        (new(-24f, -29f, -57.5f), new(5.2f, 4.2f, 5.2f), new(-14f, -29.4f, -50f)), (new(22f, -26.4f, -68f), new(4.6f, 4.2f, 4.4f), new(20f, -26.8f, -59f)),
        (new(45f, -28.8f, -61f), new(5.4f, 4.4f, 5f), new(35f, -29.2f, -52f)), (new(56f, -28.6f, -40f), new(5.4f, 4.2f, 5.4f), new(45f, -29f, -39f)), (new(47f, -28.6f, -15.5f), new(4.6f, 4f, 4.2f), new(38f, -29f, -23f)),
    };

    public static readonly Vector2[] RibFeet = { new(-27f, -31f), new(-22f, -51f), new(-3f, -63f), new(13f, -66f), new(31f, -63f), new(45f, -52f), new(51f, -33f), new(43f, -21f), new(-17f, -20f) };

    static readonly (Vector2 a, Vector2 b, float top, float low)[] Curtains =
    {
        (new(-24f, -44f), new(-15f, -52f), -14f, -24.5f), (new(-6f, -60f), new(3f, -63f), -14f, -26f), (new(38f, -58f), new(44f, -48f), -14f, -25f), (new(46f, -30f), new(40f, -22f), -15f, -24f), (new(-22f, -27f), new(-14f, -20f), -15f, -25f),
    };

    public static float Edge(float x) => 25f * Eased(-84f, -109f, x) - 34f * Eased(-114f, -134f, x) + 5.5f * GorgeNoise.Along(x / 37f + 3.3f, 31601) + 2.2f * GorgeNoise.Along(x / 12f, 31602);

    public static Vector3 OnWall(float x, float y, float out_) => new(x, y, Edge(x) + out_);

    public static Vector3 BellAt(bool upper) => upper ? OnWall(44f, UpperBell, -3f) : OnWall(-28f, LowerBell, 2.6f);

    public static float BellWide(bool upper) => upper ? 3.3f : 3.1f;

    static float Cleared(float x, float z, float cx, float cz, float rx, float rz)
    {
        float a = (x - cx) / rx, b = (z - cz) / rz;
        return Eased(1.35f, 0.8f, a * a + b * b);
    }

    public static float Sandy(float x, float z)
    {
        float bend = 5f * GorgeNoise.At(x / 40f, 3f, z / 26f, 31603);
        float g = GorgeNoise.At((x + bend) / 9.5f, 1f, z / 55f, 31604) + 0.35f * GorgeNoise.At(x / 5f, 2f, z / 9f, 31605);
        float s = Eased(0.12f, -0.16f, g);
        s = Mathf.Max(s, Cleared(x, z, 55f, -38f, 17f, 13f));
        s = Mathf.Max(s, Cleared(x, z, -30f, -22f, 13f, 9f));
        s = Mathf.Max(s, Cleared(x, z, 30f, -17f, 26f, 4.5f));
        s = Mathf.Max(s, Cleared(x, z, 57f, -8f, 5f, 12f));
        s = Mathf.Max(s, Cleared(x, z, 20f, -25f, 13f, 5f));
        s = Mathf.Max(s, Cleared(x, z, 70f, -31f, 6f, 6f));
        s = Mathf.Max(s, Cleared(x, z, -40f, -27f, 6f, 6f));
        s = Mathf.Max(s, Cleared(x, z, 22f, -46f, 6f, 6f));
        s = Mathf.Max(s, Cleared(x, z, 23.5f, -31.5f, 9f, 7f));
        return s;
    }

    public static float Top(float x, float z)
    {
        float s = Sandy(x, z), high = -7.1f + 1.1f * GorgeNoise.At(x / 6f, 5f, z / 6f, 31606) + 0.5f * GorgeNoise.At(x / 2.3f, 6f, z / 2.3f, 31607);
        float back = Eased(-52f, -74f, z) * 1.6f, edge = Eased(-16f, 0f, z - Edge(x)) * 1.2f;
        return Mathf.Lerp(high + back, Lane + 0.22f * GorgeNoise.At(x / 4f, 7f, z / 4f, 31608), s) - edge;
    }

    static float LedgeAt(in Ledge l, Vector3 p, float edge, float less, float rise)
    {
        float dx = Mathf.Max(Mathf.Max(l.from - p.x, p.x - l.to), 0f), wide = l.wide * (0.86f + 0.22f * GorgeNoise.Along(p.x / 7f, 31610 + (int)-l.top)) - less, out_ = p.z - edge - wide;
        float side = Mathf.Sqrt(dx * dx + Mathf.Max(out_, 0f) * Mathf.Max(out_, 0f)) + Mathf.Min(out_, 0f) * (dx > 0f ? 0f : 1f);
        float under = l.top - 1.3f - 0.55f * Mathf.Max(0f, -out_) - 0.25f * dx;
        return Both(Both(side * 0.9f, p.y - l.top - rise, 1.2f), (under - p.y) * 0.85f, 1.6f);
    }

    static float Hollow(Vector3 p, float edge, float from, float to, float y, float out_, float r, float floor)
    {
        float dx = Mathf.Max(Mathf.Max(from - p.x, p.x - to), 0f), dy = (p.y - y) * 1.05f, dz = (p.z - edge - out_) * 0.8f;
        float big = r * (0.85f + 0.3f * GorgeNoise.Along(p.x / 6f, 31620 + (int)-y));
        return Both(Mathf.Sqrt(dx * dx + dy * dy + dz * dz) - big, floor - p.y, 0.8f);
    }

    static float Grotto(Vector3 p, out float floor)
    {
        floor = GrottoFloor + 0.35f * GorgeNoise.At(p.x / 7f, 1f, p.z / 7f, 31630) + 0.9f * Eased(14f, 32f, Mathf.Abs(p.x - 10f));
        float room = Egg(p, new Vector3(10f, -27f, -37f), new Vector3(42f, 14.4f, 31f));
        room = Join(room, Egg(p, new Vector3(-12f, -28f, -38f), new Vector3(15f, 11f, 15f)), 4f);
        var m = new Vector3((p.x - 10f) * 0.56f, p.y + 26.5f, 0f);
        float mouth = Mathf.Max(Mathf.Sqrt(m.x * m.x + m.y * m.y) - 7.2f, -22f - p.z);
        room = Join(room, mouth, 3f);
        foreach (var c in Pillars)
        {
            float x = p.x - c.x - 0.12f * (p.y + 20f), z = p.z - c.y, waist = (p.y + 24f) / 9f;
            float post = Mathf.Sqrt(x * x + z * z) - c.z - 1.5f * waist * waist - 0.6f * GorgeNoise.At(p.x / 3f, p.y / 2.2f, p.z / 3f, 31640 + (int)c.w);
            room = Without(room, post * 0.8f, 2f);
        }
        float hole = Mathf.Min(Rod(p, HoleA + Vector3.up * 8f, HoleA + new Vector3(-2f, -8f, -3f), 8.4f, 7.6f), Rod(p, HoleB + Vector3.up * 8f, HoleB + new Vector3(-2f, -8f, -3f), 6.4f, 5.8f));
        room = Join(room, hole + 0.6f * GorgeNoise.At(p.x / 3f, p.y / 3f, p.z / 3f, 31645), 2f);
        if (room > -7f && p.y > floor - 1f)
        {
            room = Terraced(room, p, floor);
            foreach (var f in RibFeet) room = Without(room, StoneRib(p, f), 1.1f);
            foreach (var c in Curtains) room = Without(room, Curtain(p, c), 0.7f);
            room = Without(room, Drips(p), 0.8f);
        }
        foreach (var (at, wide, way) in Chapels)
        {
            if (Mathf.Abs(p.x - at.x) > 18f || Mathf.Abs(p.z - at.z) > 18f) continue;
            room = Join(room, Egg(p, at, wide), 0.9f);
            room = Join(room, Rod(p, at, way, 2.5f, 2.1f), 0.9f);
        }
        return Both(room, floor - p.y, 0.7f);
    }

    static float Terraced(float room, Vector3 p, float floor)
    {
        float up = p.y / 4.6f + 0.35f * GorgeNoise.At(p.x / 13f, 4f, p.z / 13f, 31670), step_ = up - Mathf.Floor(up), sill = Eased(0f, 0.72f, step_) * Eased(1f, 0.9f, step_);
        float much = Eased(floor + 2.5f, floor + 5f, p.y) * Eased(-15f, -19f, p.y) * Eased(-0.5f, 0.2f, GorgeNoise.At(p.x / 9f, p.y / 8f, p.z / 9f, 31671));
        return room + 1.9f * much * sill;
    }

    static float StoneRib(Vector3 p, Vector2 foot)
    {
        Vector3 a = new(foot.x, -35f, foot.y), b = Vector3.Lerp(a, new Vector3(10f, 0f, -37f), 0.05f), c = Vector3.Lerp(a, new Vector3(10f, 0f, -37f), 0.24f), d = Vector3.Lerp(a, new Vector3(10f, 0f, -37f), 0.62f);
        b.y = -24.5f; c.y = -16.4f; d.y = -11.8f;
        if (Mathf.Abs(p.x - c.x) > 22f || Mathf.Abs(p.z - c.z) > 22f) return 9f;
        float rib = Join(Join(Rod(p, a, b, 2.1f, 1.25f), Rod(p, b, c, 1.25f, 1.15f), 0.6f), Rod(p, c, d, 1.15f, 0.7f), 0.6f);
        return rib - 0.55f * GorgeNoise.At(p.x / 2.4f, p.y / 2.9f, p.z / 2.4f, 31672);
    }

    static float Curtain(Vector3 p, (Vector2 a, Vector2 b, float top, float low) c)
    {
        var ab = c.b - c.a;
        float long_ = ab.magnitude, x = (p.x - c.a.x) * ab.x / long_ + (p.z - c.a.y) * ab.y / long_, off = (p.x - c.a.x) * ab.y / long_ - (p.z - c.a.y) * ab.x / long_;
        if (x < -4f || x > long_ + 4f || Mathf.Abs(off) > 5f) return 9f;
        float share = x / long_, fold = 0.95f * GorgeNoise.Along(x / 1.5f + c.a.x, 31673), hang = c.low + 7.5f * Mathf.Abs(share - 0.42f) + 1.3f * GorgeNoise.Along(x / 0.9f, 31674);
        float sheet = Mathf.Abs(off + fold) * 0.62f - 0.42f - 0.05f * Mathf.Max(0f, p.y + 20f);
        return Both(Both(sheet, hang - p.y, 0.4f), Mathf.Max(-x, x - long_), 0.4f);
    }

    static float Drips(Vector3 p)
    {
        const float wide = 5.2f;
        float d = 9f;
        int i = Mathf.FloorToInt(p.x / wide), k = Mathf.FloorToInt(p.z / wide);
        for (int a = -1; a <= 1; a++)
            for (int b = -1; b <= 1; b++)
            {
                float u = GorgeNoise.Hash(i + a, 1, k + b, 31675), v = GorgeNoise.Hash(i + a, 2, k + b, 31675), w = GorgeNoise.Hash(i + a, 3, k + b, 31675);
                if (w < 0.42f) continue;
                float x = (i + a + 0.15f + 0.7f * u) * wide, z = (k + b + 0.15f + 0.7f * v) * wide;
                float ax = (x - 12f) / 13f, az = (z + 36f) / 12f, far = ax * ax + az * az;
                if (far < 1f) continue;
                float long_ = 2.5f + 8f * (w - 0.42f) * (w - 0.42f) * 3f + Mathf.Min(3f, far);
                d = Mathf.Min(d, Rod(p, new Vector3(x, -11f, z), new Vector3(x, -13.6f - long_, z), 1.5f, 0.3f));
            }
        return d;
    }

    static float DarkWay(Vector3 p)
    {
        float d = float.MaxValue;
        for (int i = 0; i + 1 < Dark.Length; i++) d = Mathf.Min(d, Rod(p, Dark[i], Dark[i + 1], i == 0 ? 3.6f : 2.9f, 2.9f + 0.4f * (i & 1)));
        return d;
    }

    static float Arch(Vector3 p)
    {
        float stack = Rod(p, new Vector3(98f, -84f, 47f), new Vector3(93f, -20f, 43f), 12f, 6.4f);
        float over = Join(Rod(p, new Vector3(74f, -19f, -6f), new Vector3(83f, -14.5f, 20f), 7.5f, 4.6f), Rod(p, new Vector3(83f, -14.5f, 20f), new Vector3(93f, -21f, 43f), 4.6f, 6.6f), 3f);
        return Join(stack, over, 6f);
    }

    public static float Off(Vector3 p) => Off(p, out _);

    public static float Off(Vector3 p, out float sand)
    {
        float edge = Edge(p.x), rough = 1.25f * Mottle(p, 10.5f, 31650) + 0.62f * Mottle(p, 4.1f, 31651) + 0.26f * Mottle(p, 1.7f, 31652);
        float top = p.y - Top(p.x, p.z), lean = 2.6f * GorgeNoise.At(p.x / 19f, p.y / 15f, 2f, 31653) + 0.32f * Mathf.Max(0f, -49f - p.y) + 0.05f * Mathf.Max(0f, -12f - p.y);
        float wall = p.z - edge - lean, body = Both(top * 0.9f, wall * 0.92f, 2.6f);
        body = Join(body, Arch(p), 4f);
        foreach (var l in Ledges) body = Join(body, LedgeAt(l, p, edge, 0f, -0.35f), 1.8f);
        body = Mathf.Max(body + rough * Mathf.Lerp(0.35f, 1f, Mathf.Clamp01((p.y - top < -10f ? 1f : 0.2f))), -40f);

        float worn = Hollow(p, edge, 29f, 60f, -19.5f, -0.5f, 4.3f, -23.5f);
        worn = Mathf.Min(worn, Hollow(p, edge, -46f, -19f, -18.6f, -0.5f, 3.9f, -22.4f));
        worn = Mathf.Min(worn, Hollow(p, edge, -54f, 66f, -41f, 0f, 4.6f, Street));
        worn = Mathf.Min(worn, Hollow(p, edge, 28f, 54f, -27f, -0.5f, 3.6f, -30f));
        body = Without(body, worn + 0.35f * rough, 1.4f);

        var low = BellAt(false);
        body = Join(body, Egg(p, low + new Vector3(0f, 0.9f, 0f), new Vector3(4.9f, 3.9f, 4.6f)) + 0.3f * rough, 1.6f);
        body = Without(body, Egg(p, low, new Vector3(BellWide(false), 2.9f, BellWide(false))), 0.25f);
        body = Without(body, Rod(p, low + Vector3.down * 0.2f, low + Vector3.down * 4f, BellWide(false), 5.4f), 0.3f);
        var up = BellAt(true);
        body = Without(body, Egg(p, up, new Vector3(BellWide(true), 3.1f, BellWide(true))), 0.25f);
        body = Without(body, Rod(p, up + Vector3.down * 0.3f, up + new Vector3(0f, -3.6f, 1.5f), BellWide(true), 4f), 0.4f);

        body = Without(body, Grotto(p, out float floor) + 0.3f * rough * Eased(floor + 0.3f, floor + 3f, p.y), 0.8f);
        body = Without(body, DarkWay(p) + 0.4f * rough, 0.9f);

        sand = float.MaxValue;
        foreach (var l in Ledges) sand = Mathf.Min(sand, Both(LedgeAt(l, p, edge, 1.6f, 0.05f + 0.12f * GorgeNoise.At(p.x / 3f, 4f, p.z / 3f, 31660)), edge - 5f - p.z, 0.5f));
        float lane = Sandy(p.x, p.z);
        if (lane > 0.75f && top < 1f && top > -2f) sand = Mathf.Min(sand, body);
        if (Mathf.Abs(p.y - floor) < 1.2f && p.z < edge - 6f && p.z > -68f && p.x > -27f && p.x < 47f) sand = Mathf.Min(sand, body);
        return Mathf.Min(body, sand);
    }

    public static bool InBell(Vector3 p, out float over)
    {
        foreach (bool upper in new[] { true, false })
        {
            var c = BellAt(upper);
            var r = BellWide(upper);
            over = p.y - c.y;
            if (over > 0f && Egg(p, c, new Vector3(r + 0.3f, 3.3f, r + 0.3f)) < 0f) return true;
        }
        over = 0f;
        return false;
    }
}
