using UnityEngine;
using Hole = SaltParts.Hole;

// The great salt store of the white city (docs/design/studies/city-from-ground/quarters/salt/kinds.md): a stepped white hill of cut salt 44 m square, its stairs worn by baskets, and on it a wind tower four times any house's, which is open from top to bottom: the light falls down it 30 m into the hall under the steps, on to the heap that is the city's year. The hall is roofed by stepping each course in over the last, for salt will not span. One climbs outside, terrace by terrace, then round the inside of the shaft to the look-out.
public static class SaltStore
{
    public const float Wide = 44f, Deep = 47f, Out = 2.6f, One = 6.2f, Two = 11.8f, Three = 17f, LookOut = 33.6f, Top = 42f;
    public const float HalfOne = 22f, HalfTwo = 16.8f, HalfThree = 11.6f, HalfTower = 4.6f, HeapReach = 8.4f, HeapHigh = 5.6f;
    const string Block = SaltParts.Block, Pillar = SaltParts.Pillar, Sand = SaltParts.Sand, Old = SaltParts.Old, Rose = SaltParts.Rose, Palm = SaltParts.Palm, Grey = SaltParts.GreyPalm, DeepPink = SaltParts.Deep;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static Vector3 Middle => V(Wide * 0.5f, 0f, Out + Wide * 0.5f);

    static readonly (Vector3 o, Vector3 a)[] Sides = { (Vector3.back, Vector3.right), (Vector3.forward, Vector3.left), (Vector3.left, Vector3.back), (Vector3.right, Vector3.forward) };

    public static void Make(KitRecipe r, SettlementBuilding h)
    {
        var c = Middle;
        int seed = h.seed;
        Step(r, c, HalfOne, -SaltFloors.Under, One, 0, seed);
        Step(r, c, HalfTwo, One, Two, 1, seed + 10);
        Step(r, c, HalfThree, Two, Three, 2, seed + 20);
        Terrace(r, c, HalfOne - 0.4f, HalfTwo - 0.6f, One, seed);
        Terrace(r, c, HalfTwo - 0.4f, HalfThree - 0.6f, Two, seed + 1);
        Terrace(r, c, HalfThree - 0.4f, HalfTower - 0.6f, Three, seed + 2);
        Climb(r, c, seed);
        Hall(r, c, seed);
        Tower(r, c, seed);
        r.Begin(KitPart.Floor, Sand);
        r.Box(Sand, c + V(-HalfOne + 0.1f, -SaltFloors.Under, -HalfOne + 0.1f), c + V(HalfOne - 0.1f, 0f, HalfOne - 0.1f));
        r.Box(Old, V(1f, -SaltFloors.Under - 0.1f, 0f), V(Wide - 1f, 0f, Out + 0.2f));
        r.Door(c.x, 4.4f, 4.6f, Out, 0f);
        r.Threshold(V(c.x - 0.8f, 0f, Out), V(c.x + 0.8f, 2.5f, c.z - 15f), Out);
        r.Room(c + V(-14.6f, 0f, -14.6f), c + V(14.6f, 2.2f, -9.6f), false);
        r.Block(SolidShape.Box, Block, c + V(-HalfOne, 0f, -HalfOne), c + V(HalfOne, One, HalfOne));
        r.Block(SolidShape.Box, Block, c + V(-HalfTwo, One, -HalfTwo), c + V(HalfTwo, Two, HalfTwo));
        r.Block(SolidShape.Box, Block, c + V(-HalfThree, Two, -HalfThree), c + V(HalfThree, Three, HalfThree));
        r.Block(SolidShape.Box, Block, c + V(-HalfTower, Three, -HalfTower), c + V(HalfTower, Top, HalfTower));
    }

    static bool Gate(int step, int side) => step == 0 && side is 0 or 2;

    static void Step(KitRecipe r, Vector3 c, float half, float y0, float y1, int step, int seed)
    {
        for (int side = 0; side < 4; side++)
        {
            var (o, a) = Sides[side];
            Vector3 p = c + o * half - a * half, q = c + o * half + a * half;
            var f = new SaltWalling { seed = seed + side, thick = 1f, batter = 0.055f, crust = step == 0 ? 0.5f : 0.3f, proud = 0.035f, outside = Block, stain = step == 0 ? 1.4f : 0f };
            if (Gate(step, side)) f.With(new Hole(half, y0, side == 0 ? 4.4f : 3.2f, side == 0 ? 5f : 4f, side == 0 ? 2.1f : 1.8f));
            SaltWalls.Wall(r, V(p.x, 0f, p.z), V(q.x, 0f, q.z), y0, y1 + 0.02f, o, f);
            float inset = half - 0.055f * (y1 - y0);
            Vector3 lp = c + o * inset - a * inset, lq = c + o * inset + a * inset;
            void Lip(float from, float to)
            {
                var lip = new SaltWalling { seed = seed + 5 + side, thick = 0.5f, batter = 0f, crust = 0f, outside = Pillar };
                SaltWalls.Wall(r, lp + a * from, lp + a * to, y1, y1 + 0.95f, o, lip);
            }
            float length = (lq - lp).magnitude, open = Landing(step, side, length);
            if (float.IsNaN(open)) Lip(0f, length);
            else
            {
                Lip(0f, open - 0.85f);
                Lip(open + 0.85f, length);
            }
            r.Begin(KitPart.Wall, Pillar);
            int ribs = step == 0 ? 11 : step == 1 ? 9 : 6;
            for (int k = 0; k <= ribs; k++)
            {
                float u = -half + 0.7f + (2f * half - 1.4f) * k / ribs, high = (y1 - y0) * (0.93f - 0.05f * (k % 2)), z = o == Vector3.back ? u : 0f;
                if (Gate(step, side) && Mathf.Abs(u) < 3.4f) continue;
                if (side == 0 && step < 3 && UnderStair(step, u)) continue;
                var foot = c + o * (half + 0.1f - 0.0275f * high) + a * u;
                r.Add(SolidShape.Box, k % 4 == 3 ? Old : Block, V(foot.x, y0 + high * 0.5f, foot.z), Around(a, 0.85f, high, 0.95f), Quaternion.AngleAxis(-3.15f, Vector3.Cross(Vector3.up, o) * -1f));
            }
            for (int k = 0; k < ribs; k++)
            {
                float u = -half + 0.7f + (2f * half - 1.4f) * (k + 0.5f) / ribs;
                if (k % 2 == 1 || Gate(step, side) && Mathf.Abs(u) < 4f || side == 0 && UnderStair(step, u)) continue;
                var at = c + o * (half - 0.055f * (y1 - y0 - 1.3f) + 0.02f) + a * u;
                r.Add(SolidShape.Box, CityLooks.Opening, V(at.x, y1 - 1.3f, at.z), Around(a, 0.34f, 1.05f, 0.06f), Quaternion.identity);
            }
        }
    }

    static bool UnderStair(int step, float u) => step switch { 0 => Mathf.Abs(u) is > 7f and < 21f, 1 => u is > 2f and < 15.5f, _ => u is > -10.6f and < 1.5f };

    static float Landing(int step, int side, float length) => side != 0 ? float.NaN : step switch { 0 => length * 0.5f - 7.6f, 1 => length * 0.5f + 2.9f, _ => length * 0.5f + 0.4f };

    static Vector3 Around(Vector3 a, float along, float high, float deep) => Mathf.Abs(a.x) > 0.5f ? V(along, high, deep) : V(deep, high, along);

    static void Terrace(KitRecipe r, Vector3 c, float half, float inner, float y, int seed)
    {
        r.Begin(KitPart.FlatRoof, Sand);
        r.Box(Sand, c + V(-half, y - 0.3f, -half), c + V(half, y, -inner));
        r.Box(Sand, c + V(-half, y - 0.3f, inner), c + V(half, y, half));
        r.Box(Sand, c + V(-half, y - 0.3f, -inner), c + V(-inner, y, inner));
        r.Box(Sand, c + V(inner, y - 0.3f, -inner), c + V(half, y, inner));
        for (int k = 0; k < 14; k++)
        {
            float u = -half + 1.6f + (2f * half - 3.2f) * SaltParts.U(seed, k, 8501);
            var (o, a) = Sides[1 + k % 3];
            var at = c + o * (half - 1.15f) + a * u + Vector3.up * y;
            if (k % 3 == 0)
            {
                r.Begin(KitPart.Plank, Palm);
                for (int row = 0; row < 2; row++)
                {
                    r.Add(SolidShape.Box, Grey, at + Vector3.up * (0.35f + 0.55f * row), Around(a, 1.9f, 0.05f, 0.6f), Quaternion.identity);
                    for (int i = 0; i < 4; i++) SaltParts.Cone(r, at + a * (-0.7f + 0.46f * i) + Vector3.up * (0.38f + 0.55f * row), 0.3f, 0.42f);
                }
                foreach (float s in new[] { -0.9f, 0.9f }) r.Add(SolidShape.Box, Palm, at + a * s + Vector3.up * 0.55f, V(0.07f, 1.1f, 0.07f), Quaternion.identity);
            }
            else if (k % 3 == 1) SaltParts.Heap(r, at, 0.9f, 0.8f, Pillar, seed + k, false, 10);
            else for (int i = 0; i < 3; i++) SaltParts.Basket(r, at + a * (0.75f * i), 0.66f, 0.44f, i == 1 ? null : Pillar, seed + k + i);
        }
    }

    static void Climb(KitRecipe r, Vector3 c, int seed)
    {
        float front = c.z - HalfOne;
        float run = 10.6f;
        void Flight(float headX, float way, float z, float y0, float y1, float wide, float length)
        {
            SaltParts.Stairs(r, V(headX - way * length, y0, z), Vector3.right * way, wide, y1 - y0, length);
            var s = new SaltWalling { seed = seed + (int)(y0 * 3f), thick = 0.3f, batter = 0f, crust = 0f, ends = true };
            r.Begin(KitPart.Wall, Pillar);
            int n = 7;
            for (int k = 0; k < n; k++)
            {
                float t = (k + 0.5f) / n, x = headX - way * length * (1f - t), top = Mathf.Lerp(y0, y1, (k + 0.9f) / n) + 0.42f;
                r.Box(k % 3 == 1 ? Old : Pillar, V(x - length / n * 0.5f, y0, z - wide * 0.5f - 0.3f), V(x + length / n * 0.5f, top, z - wide * 0.5f));
            }
            r.Box(Block, V(Mathf.Min(headX, headX + way * 1.7f), y0, z - wide * 0.5f - 0.3f), V(Mathf.Max(headX, headX + way * 1.7f), y1, z + wide * 0.5f + 1f));
            r.Box(Pillar, V(Mathf.Min(headX, headX + way * 1.7f), y1, z - wide * 0.5f - 0.3f), V(Mathf.Max(headX, headX + way * 1.7f), y1 + 0.8f, z - wide * 0.5f));
        }
        Flight(c.x - 8.5f, 1f, front - 1.15f, 0f, One, 1.8f, run);
        float second = c.z - HalfTwo;
        Flight(c.x + 3.8f, -1f, second - 1.05f, One, Two, 1.7f, 9.6f);
        float third = c.z - HalfThree;
        Flight(c.x - 0.5f, 1f, third - 1.05f, Two, Three, 1.7f, 9f);
    }

    static readonly (float half, float y)[] Corbel = MakeCorbel();

    static (float half, float y)[] MakeCorbel()
    {
        const int n = 12;
        var steps = new (float, float)[n + 1];
        for (int k = 0; k <= n; k++)
        {
            float t = k / (float)n;
            steps[k] = (Mathf.Lerp(15.6f, HalfTower - 0.55f, t), 4.6f + 11.7f * Mathf.Pow(t, 0.94f));
        }
        return steps;
    }

    static void Hall(KitRecipe r, Vector3 c, int seed)
    {
        var s = new SaltParts.Shape(r);
        float reach = Corbel[0].half;
        for (int side = 0; side < 4; side++)
        {
            var (o, a) = Sides[side];
            float gate = side == 0 ? 4.4f : 3.2f;
            var f = new SaltWalling { seed = seed + 40 + side, thick = 0.02f, batter = 0f, crust = 0f, capped = false, ends = false, proud = 0f };
            if (Gate(0, side))
            {
                var hole = new Hole(reach, -0.02f, gate, side == 0 ? 5f : 4f, side == 0 ? 2.1f : 1.8f);
                f.With(hole);
                for (int k = 0; k < 12; k++)
                {
                    float u0 = Mathf.Lerp(hole.From, hole.To, k / 12f), u1 = Mathf.Lerp(hole.From, hole.To, (k + 1f) / 12f);
                    Vector3 P(float u, float out_) => c + o * out_ + a * (u - reach) + Vector3.up * hole.Top(u);
                    s.Quad(k % 3 == 0 ? Old : Pillar, P(u0, reach), P(u1, reach), P(u1, HalfOne - 0.9f), P(u0, HalfOne - 0.9f), Vector3.down);
                }
                foreach (float e in new[] { -1f, 1f })
                {
                    float u = e * gate * 0.5f, high = hole.Top(hole.From);
                    s.Quad(Pillar, c + o * reach + a * u, c + o * (HalfOne - 0.9f) + a * u, c + o * (HalfOne - 0.9f) + a * u + Vector3.up * high, c + o * reach + a * u + Vector3.up * high, -a * e);
                }
            }
            SaltWalls.Wall(r, c + o * reach - a * reach, c + o * reach + a * reach, 0f, Corbel[0].y, o, f);
            for (int k = 0; k + 1 < Corbel.Length; k++)
            {
                var (h0, y0) = Corbel[k];
                var (h1, y1) = Corbel[k + 1];
                s.Quad(k % 3 == 1 ? Old : Pillar, c + o * h0 - a * h0 + Vector3.up * y0, c + o * h0 + a * h0 + Vector3.up * y0, c + o * h1 + a * h1 + Vector3.up * y0, c + o * h1 - a * h1 + Vector3.up * y0, Vector3.down);
                s.Quad(k % 4 == 2 ? Rose : Block, c + o * h1 - a * h1 + Vector3.up * y0, c + o * h1 + a * h1 + Vector3.up * y0, c + o * h1 + a * h1 + Vector3.up * y1, c + o * h1 - a * h1 + Vector3.up * y1, -o);
            }
        }
        r.Within = true;
        for (int side = 0; side < 4; side++)
        {
            var (o, a) = Sides[side];
            r.Begin(KitPart.Wall, Pillar);
            foreach (float u in new[] { -11.5f, -6.4f, 6.4f, 11.5f })
            {
                r.Add(SolidShape.Box, Pillar, c + o * (reach - 0.5f) + a * u + Vector3.up * 2.3f, Around(a, 1.1f, 4.6f, 1f), Quaternion.identity);
                r.Add(SolidShape.Box, Old, c + o * (reach - 0.7f) + a * u + Vector3.up * 0.3f, Around(a, 1.5f, 0.6f, 1.4f), Quaternion.identity);
                SaltParts.Lantern(r, c + o * (reach - 1.22f) + a * u + Vector3.up * 2.9f, 0.4f, false);
            }
        }
        r.Within = false;
        SaltFloors.Paved(r, c.x - reach, c.z - reach, c.x + reach, c.z + reach, 0f, seed, Block, Pillar, 1.5f);
        Heap(r, c, seed);
        Beam(r, c, seed);
        r.Within = true;
        foreach (var (x, z, look, reach2) in new[] { (-12f, 12f, Rose, 2.6f), (12f, 12f, Old, 2.7f), (12f, -3.5f, Block, 2.2f), (12f, 4.5f, Pillar, 2.5f) }) SaltParts.Heap(r, c + V(x, 0f, z), reach2, reach2 * 0.72f, look, seed + (int)(x + z), true, 16);
        for (int k = 0; k < 14; k++) SaltParts.Barrel(r, c + V(9.3f + 0.72f * (k % 6), k > 11 ? 0.88f : 0f, -13.6f + 0.72f * (k > 11 ? 0.5f : k / 6)), 0.66f, 0.88f, k == 3 || k == 7);
        for (int k = 0; k < 9; k++) r.Add(SolidShape.Smooth, k % 2 == 0 ? CityLooks.OldPlait : CityLooks.Plait, c + V(-14f + 0.8f * (k % 3), 0.36f + 0.6f * (k / 6), -3f + 0.8f * (k / 3 % 2)), V(0.72f, 0.72f, 0.72f), Quaternion.identity);
        SaltThings.Put(r, "weigher's desk", c.x - 8.6f, 0f, c.z - 12.6f, 0f, SaltThings.Bench(2.4f, Pillar, seed));
        SaltThings.Put(r, "weigher's weights", c.x - 11.6f, 0f, c.z - 12.8f, 0f, SaltTradeThings.Trade("weights", seed));
        SaltThings.Put(r, "tally cords", c.x - 9.2f, 3.4f, c.z - reach + 0.06f, 0f, SaltThings.Hanging(Rose, DeepPink, seed, 3.4f, 2f));
        SaltThings.Put(r, "tally cords", c.x + 9.2f, 3.4f, c.z - reach + 0.06f, 0f, SaltThings.Hanging(DeepPink, CityLooks.Linen, seed + 3, 3.4f, 2f));
        r.Within = false;
    }

    public static float HeapAt(float d) => HeapHigh * Mathf.Clamp01(1f - d / HeapReach) * (1f - 0.12f * Mathf.Clamp01(1f - d / 1.6f));

    static void Heap(KitRecipe r, Vector3 c, int seed)
    {
        var g = new Grown(r);
        const int n = 40, rings = 12;
        g.Sheet(n, rings, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / n, t = (float)j / rings, d = HeapReach * (1f - t) * (1f + 0.06f * TestGround.Noise(Mathf.Cos(a) * 2f, Mathf.Sin(a) * 2f, 8511) * (1f - t));
            float ridge = 0.16f * TestGround.Noise(a * 5f, t * 2f, 8513) * Mathf.Sin(Mathf.PI * t);
            return c + V(Mathf.Cos(a) * d, Mathf.Max(0f, HeapAt(HeapReach * (1f - t)) + ridge), Mathf.Sin(a) * d);
        }, (i, j) => j < 2 && (i * 7) % 5 < 2 ? Block : Pillar, true);
        SaltParts.Slat(r, Palm, c + V(-1.2f, 0.12f, -HeapReach - 1.1f), c + V(-1.2f, HeapAt(2.6f) + 0.25f, -2.9f), 0.62f, 0.07f, Vector3.up);
        for (int k = 0; k < 11; k++)
        {
            var p = Vector3.Lerp(c + V(-1.2f, 0.16f, -HeapReach - 1.1f), c + V(-1.2f, HeapAt(2.6f) + 0.29f, -2.9f), (k + 0.5f) / 11f);
            r.Add(SolidShape.Box, Grey, p + Vector3.up * 0.03f, V(0.62f, 0.05f, 0.06f), Quaternion.Euler(-33f, 0f, 0f));
        }
    }

    static void Beam(KitRecipe r, Vector3 c, int seed)
    {
        var at = c + V(-9.6f, 5.9f, -5.4f);
        r.Begin(KitPart.Beam, Palm);
        SaltParts.Bar(r, CityLooks.Rope, at, at + Vector3.up * 3.35f, 0.12f);
        SaltParts.Bar(r, Palm, at + V(0f, 0.05f, -3.6f), at + V(0f, -0.35f, 3.6f), 0.34f);
        SaltParts.Bar(r, Grey, at + V(0f, 0.1f, -1f), at + V(0f, -0.1f, 1f), 0.46f);
        r.Add(SolidShape.Box, DeepPink, at + Vector3.down * 0.62f, V(0.08f, 1f, 0.2f), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f })
        {
            var hook = at + V(0f, s < 0f ? 0.03f : -0.33f, s * 3.4f);
            float y = s < 0f ? 1.05f : 0.62f;
            foreach (var (x, z) in new[] { (-0.95f, -0.95f), (0.95f, -0.95f), (-0.95f, 0.95f), (0.95f, 0.95f) }) SaltParts.Bar(r, CityLooks.Rope, hook, V(hook.x + x, y, hook.z + z), 0.045f);
            r.Add(SolidShape.Smooth, Palm, V(hook.x, y - 0.06f, hook.z), V(2.9f, 0.14f, 2.9f), Quaternion.identity);
            if (s < 0f)
                for (int k = 0; k < 4; k++) r.Add(SolidShape.Box, k % 2 == 0 ? Pillar : Old, V(hook.x - 0.55f + 0.75f * (k % 2), y + 0.35f, hook.z - 0.5f + 0.85f * (k / 2)), V(0.62f, 0.68f, 0.62f), Quaternion.Euler(0f, 8f * k, 0f));
            else
            {
                SaltParts.Heap(r, V(hook.x, y, hook.z), 1.25f, 0.85f, Pillar, seed + 7, false, 14);
            }
        }
    }

    static void Tower(KitRecipe r, Vector3 c, int seed)
    {
        float half = HalfTower, t = 0.55f, sill = LookOut + 0.95f, head = Top - 1.5f, wide = 1.12f, size = 2f * (half - t);
        TowerWalls(r, c, seed, half, t, sill, head);
        float x0 = c.x - half + t, z0 = c.z - half + t;
        r.Begin(KitPart.Floor, Sand);
        void Ring(float y)
        {
            r.Box(Sand, V(x0, y - 0.3f, z0), V(x0 + size, y, z0 + wide));
            r.Box(Sand, V(x0 + size - wide, y - 0.3f, z0 + wide), V(x0 + size, y, z0 + size));
            r.Box(Sand, V(x0, y - 0.3f, z0 + size - wide), V(x0 + size - wide, y, z0 + size));
            r.Box(Sand, V(x0, y - 0.3f, z0 + size - wide - 2f), V(x0 + wide, y, z0 + size - wide));
            r.Box(Pillar, V(x0, y - 0.3f, z0 + size - wide - 2.12f), V(x0 + wide, y + 0.95f, z0 + size - wide - 2f));
            float rail = 0.95f, th = 0.16f;
            r.Box(Pillar, V(x0 + wide - th, y - 0.3f, z0 + wide - th), V(x0 + size - wide + th, y + rail, z0 + wide));
            r.Box(Pillar, V(x0 + wide - th, y - 0.3f, z0 + size - wide), V(x0 + size - wide + th, y + rail, z0 + size - wide + th));
            r.Box(Pillar, V(x0 + size - wide, y - 0.3f, z0 + wide), V(x0 + size - wide + th, y + rail, z0 + size - wide));
            r.Box(Pillar, V(x0 + wide - th, y - 0.3f, z0 + wide), V(x0 + wide, y + rail, z0 + size - wide));
        }
        r.Box(Sand, V(x0, Three - 0.3f, z0), V(x0 + size, Three, z0 + wide));
        r.Box(Sand, V(x0 + size - wide, Three - 0.3f, z0 + wide), V(x0 + size, Three, z0 + size));
        r.Box(Sand, V(x0, Three - 0.3f, z0 + size - wide), V(x0 + size - wide, Three, z0 + size));
        r.Box(Sand, V(x0, Three - 0.3f, z0 + wide), V(x0 + wide, Three, z0 + size - wide));
        foreach (var (ax, az, bx, bz) in new[] { (wide - 0.16f, wide - 0.16f, size - wide + 0.16f, wide), (wide - 0.16f, size - wide, size - wide + 0.16f, size - wide + 0.16f), (size - wide, wide, size - wide + 0.16f, size - wide), (wide - 0.16f, wide, wide, size - wide) })
            r.Box(Pillar, V(x0 + ax, Three - 0.3f, z0 + az), V(x0 + bx, Three + 0.95f, z0 + bz));
        SaltWorkhouses.Wound(r, x0, z0, size, wide, Three, LookOut, Block, false);
        r.Begin(KitPart.Floor, Sand);
        Ring(LookOut);
    }

    static void TowerWalls(KitRecipe r, Vector3 c, int seed, float half, float t, float sill, float head)
    {
        for (int side = 0; side < 4; side++)
        {
            var (o, a) = Sides[side];
            var f = new SaltWalling { seed = seed + 60 + side, thick = t, batter = 0f, crust = 0.3f, proud = 0.05f };
            if (side == 0) f.With(new Hole(1.16f, Three, 1.02f, 2.5f, 1.6f));
            for (int k = 0; k < 3; k++) f.With(new Hole(half, Three + 4.9f + 3.2f * k, 0.36f, 1.3f, 0.7f));
            SaltWalls.Wall(r, c + o * half - a * half, c + o * half + a * half, Three, sill, o, f);
            r.Begin(KitPart.Tower, Block);
            foreach (float u in new[] { -half + 0.45f, -half / 3f, half / 3f, half - 0.45f })
                r.Add(SolidShape.Box, Block, c + o * (half - 0.45f) + a * u + Vector3.up * ((sill + head) * 0.5f), Around(a, Mathf.Abs(u) > 3f ? 0.9f : 0.5f, head - sill, 0.8f), Quaternion.identity);
            for (int k = 0; k < 4; k++)
                r.Add(SolidShape.Box, k % 2 == 0 ? Palm : Grey, c + o * (half - 0.4f) + Vector3.up * (head - 0.25f - 0.36f * k), Around(a, 2f * half - 1f, 0.06f, 0.5f), Quaternion.AngleAxis(34f, a));
            foreach (float y in new[] { 0.42f, 0.74f })
                foreach (float u in new[] { -half * 0.62f, 0f, half * 0.62f }) SaltParts.Bar(r, Grey, c + o * (half - 0.1f) + a * u + Vector3.up * Mathf.Lerp(Three, LookOut, y), c + o * (half + 0.95f) + a * u + Vector3.up * Mathf.Lerp(Three, LookOut, y), 0.2f);
        }
        foreach (float y in new[] { sill - 0.25f, head })
        {
            float g = half + 0.28f;
            r.Box(Pillar, c + V(-g, y, -g), c + V(g, y + 0.35f, -half + 0.3f));
            r.Box(Pillar, c + V(-g, y, half - 0.3f), c + V(g, y + 0.35f, g));
            r.Box(Pillar, c + V(-g, y, -half + 0.3f), c + V(-half + 0.3f, y + 0.35f, half - 0.3f));
            r.Box(Pillar, c + V(half - 0.3f, y, -half + 0.3f), c + V(g, y + 0.35f, half - 0.3f));
        }
        float eye = half - 1.75f;
        foreach (var (g, y0, y1, look) in new[] { (half, head + 0.35f, head + 0.62f, Sand), (half - 0.45f, head + 0.62f, Top, Block), (half - 0.3f, Top, Top + 0.22f, Pillar) })
        {
            r.Box(look, c + V(-g, y0, -g), c + V(g, y1, -eye));
            r.Box(look, c + V(-g, y0, eye), c + V(g, y1, g));
            r.Box(look, c + V(-g, y0, -eye), c + V(-eye, y1, eye));
            r.Box(look, c + V(eye, y0, -eye), c + V(g, y1, eye));
        }
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f }) r.Add(SolidShape.Pyramid, Pillar, c + V(x * (half - 0.8f), Top + 1.1f, z * (half - 0.8f)), V(0.9f, 1.8f, 0.9f), Quaternion.identity);
        foreach (float z in new[] { -0.75f, 0.75f }) SaltParts.Bar(r, Palm, c + V(-half + 0.4f, Top - 0.5f, z), c + V(half - 0.4f, Top - 0.5f, z), 0.18f);
        SaltParts.Bar(r, CityLooks.Rope, c + Vector3.up * (Top - 0.5f), c + Vector3.up * (LookOut + 4.2f), 0.05f);
        SaltParts.Lantern(r, c + Vector3.up * (LookOut + 3.4f), 1.1f, false);
        r.Glow(SolidShape.Round, CityLooks.Glow, c + Vector3.up * (LookOut + 3.4f), Vector3.one * 1.8f, Quaternion.identity);
    }
}
