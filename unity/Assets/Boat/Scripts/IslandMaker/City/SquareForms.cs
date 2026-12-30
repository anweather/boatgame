using System;
using UnityEngine;

// Shapes the cities' square pieces share (#1790), each told its looks and naming no city: a ring of blocks, a thing turned round its middle, a crown of leaves, a fish, a bucket, wares along a board, a booth's frame. What a city's thing looks like is the city's own file.
public static class SquareForms
{
    const float Round = Mathf.PI * 2f;

    public static float U(int seed, int k) => Seeded.Unit(seed, k, 1790);

    public static int Of(int seed, int k, int many) => Mathf.Min(many - 1, Mathf.FloorToInt(U(seed, k) * many));

    public static Vector3 Middle(KitRecipe r) => new(r.frontage * 0.5f, 0f, r.depth * 0.5f);

    public static void Ring(KitRecipe r, Vector3 middle, float round, float thick, float low, float high, int sides, Func<int, string> look, float turn = 0f)
    {
        float each = 2f * (round + thick * 0.5f) * Mathf.Tan(Mathf.PI / sides);
        for (int k = 0; k < sides; k++)
        {
            var by = Quaternion.Euler(0f, turn + k * 360f / sides, 0f);
            r.Add(SolidShape.Box, look(k), middle + by * new Vector3(0f, (low + high) * 0.5f + 0.004f * (k % 2), round), new Vector3(each, high - low, thick), by);
        }
    }

    public static void Boulders(KitRecipe r, Vector3 middle, float round, float big, int many, int seed, Func<int, string> look)
    {
        for (int k = 0; k < many; k++)
        {
            float a = Round * k / many, size = big * (0.85f + 0.3f * U(seed, 700 + k));
            r.Add(SolidShape.Dome, look(k), middle + new Vector3(Mathf.Cos(a) * round, size * 0.32f, Mathf.Sin(a) * round), new Vector3(size, size * 0.72f, size * 0.9f), Quaternion.Euler(0f, 90f * U(seed, 720 + k), 0f));
        }
    }

    public static void Turned(KitRecipe r, Vector3 foot, int sides, Func<int, int, string> look, params (float y, float w)[] rings) =>
        new Grown(r).Sheet(sides, rings.Length - 1, (i, j) => foot + new Vector3(Mathf.Cos(Round * i / sides) * rings[j].w, rings[j].y, Mathf.Sin(Round * i / sides) * rings[j].w), look, true);

    public static void Table(SquarePiece p, string[] boards, string leg, string foot, string clay, string dish, int seed)
    {
        const float high = 0.74f, wide = 0.96f, seat = 0.44f;
        var r = p.recipe;
        var m = Middle(r);
        for (int k = 0; k < 4; k++) r.Box(boards[k % boards.Length], m + new Vector3(-wide * 0.5f + wide * 0.25f * k + 0.005f, high - 0.05f, -0.43f + 0.02f * (k % 2)), m + new Vector3(-wide * 0.5f + wide * 0.25f * (k + 1) - 0.005f, high, 0.43f - 0.02f * ((k + 1) % 2)));
        foreach (float x in new[] { -0.3f, 0.3f })
        {
            r.Box(leg, m + new Vector3(x - 0.05f, 0.08f, -0.05f), m + new Vector3(x + 0.05f, high - 0.05f, 0.05f));
            r.Box(leg, m + new Vector3(x - 0.05f, 0f, -0.32f), m + new Vector3(x + 0.05f, 0.09f, 0.32f));
        }
        foreach (int s in new[] { -1, 1 })
        {
            float z = s * SquareLaying.SitsOut;
            r.Box(boards[0], m + new Vector3(-0.55f, seat - 0.05f, z - 0.15f), m + new Vector3(0.55f, seat, z + 0.15f));
            foreach (float x in new[] { -0.42f, 0.42f }) r.Box(foot, m + new Vector3(x - 0.07f, 0f, z - 0.12f), m + new Vector3(x + 0.07f, seat - 0.05f, z + 0.12f));
            r.Rest(m + new Vector3(0f, seat, z), s > 0 ? 0f : 180f, RestPose.Seat, 1);
        }
        p.Goods(high, () =>
        {
            r.Add(SolidShape.Round, dish, m + new Vector3(0.05f, high + 0.02f, 0f), new Vector3(0.18f, 0.04f, 0.18f), Quaternion.identity);
            SmallThings.Jar(new Grown(r) { shown = GrownShown.Whole }, m + new Vector3(-0.28f, high, 0.12f), 0.15f, 0.2f + 0.05f * U(seed, 1), clay);
            foreach (int s in new[] { -1, 1 }) r.Add(SolidShape.Round, clay, m + new Vector3(0.24f * s, high + 0.05f, 0.24f * s), new Vector3(0.09f, 0.1f, 0.09f), Quaternion.identity);
        });
        p.Lamp(m + new Vector3(0.05f, high + 0.14f, 0f)).Solid(m.x - wide * 0.5f, 0f, m.z - 0.43f, m.x + wide * 0.5f, high, m.z + 0.43f);
        foreach (int s in new[] { -1, 1 }) p.Solid(m.x - 0.55f, 0f, m.z + s * SquareLaying.SitsOut - 0.15f, m.x + 0.55f, seat, m.z + s * SquareLaying.SitsOut + 0.15f);
    }

    public static void Bucket(KitRecipe r, Vector3 at, float wide, float turn, string staves, string hoops)
    {
        SmallThings.Barrel(new Grown(r) { shown = GrownShown.Whole }, at, wide, wide * 1.02f, staves, hoops, CityLooks.Opening);
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 On(float x, float y) => at + by * new Vector3(x * wide * 0.44f, y * wide, 0f);
        new Grown(r) { shown = GrownShown.Whole }.Tube(new[] { On(-1f, 0.95f), On(-0.75f, 1.35f), On(0f, 1.52f), On(0.75f, 1.35f), On(1f, 0.95f) }, _ => 0.014f, 4, (_, _) => CityLooks.Rope);
    }

    public static void Leafy(KitRecipe r, Vector3 at, float big, int seed, string under = CityLooks.LeafDeep, string body = CityLooks.Leafage, string leaf = CityLooks.Leaf, string light = CityLooks.LeafLight, float core = 1f, float lush = 1f)
    {
        const int around = 7, up = 5;
        new Grown(r).Sheet(around, up, (i, j) =>
        {
            float a = Round * (i % around + 0.5f * (j % 2)) / around, t = Mathf.PI * j / up, ring = Mathf.Sin(t), lump = 0.8f + 0.3f * U(seed, 50 + i % around * 7 + j);
            return at + new Vector3(Mathf.Cos(a) * ring * lump, -Mathf.Cos(t) * 0.78f * (j == 0 || j == up ? 0.9f : lump), Mathf.Sin(a) * ring * lump) * (big * core);
        }, (i, j) => j == 0 ? under : j >= 3 && (i + j) % 3 == 0 ? leaf : body, true);
        int leaves = Mathf.RoundToInt((52f * big + 26f) * lush);
        for (int k = 0; k < leaves; k++)
        {
            float a = Round * U(seed, 100 + k), y = 2f * U(seed, 200 + k) - 1f, ring = Mathf.Sqrt(1f - y * y), size = (0.1f + 0.09f * U(seed, 300 + k)) * lush;
            var way = new Vector3(Mathf.Cos(a) * ring, y * 0.8f, Mathf.Sin(a) * ring);
            Vector3 p = at + way * (big * (core * 0.94f + (1.1f - core * 0.94f) * U(seed, 400 + k))), n = (way + new Vector3(U(seed, 500 + k) - 0.5f, 0.4f, U(seed, 600 + k) - 0.5f)).normalized;
            var side = Vector3.Cross(n, Mathf.Abs(n.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var along = Vector3.Cross(n, side);
            ChalkParts.Quad(r, y > 0.25f && k % 2 == 0 ? light : k % 3 == 0 ? body : leaf, p - side * size, p + along * (size * 0.6f), p + side * size, p - along * (size * 0.6f), n, GrownShown.Whole);
        }
    }

    const int Pinnae = 11;

    readonly struct FrondRun
    {
        public readonly Vector3 head, way, side;
        public readonly float far, lift, droop;

        public FrondRun(Vector3 head, float a, float far, float lift, float droop)
        {
            (this.head, this.far, this.lift, this.droop) = (head, far, lift, droop);
            way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            side = new Vector3(-way.z, 0f, way.x);
        }

        public Vector3 On(float t) => head + way * (far * t) + Vector3.up * (lift * t * 1.6f - droop * t * t);

        public float Wide(float t) => far * 0.17f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.12f + t * 0.88f)) + 0.01f;
    }

    public static void Fronds(KitRecipe r, Vector3 head, float reach, float droop, int many, int seed, string look, string light)
    {
        for (int k = 0; k < many; k++)
        {
            var f = new FrondRun(head, Round * (k + 0.4f * U(seed, 800 + k)) / many, reach * (0.8f + 0.3f * U(seed, 820 + k)), 0.35f + 0.5f * U(seed, 840 + k), droop);
            string of = k % 3 == 0 ? light : look;
            new Grown(r) { shown = GrownShown.Plain }.Leaf(2, 5, (i, j) => f.On(j / 5f) + f.side * ((i - 1f) * f.Wide(j / 5f)) - Vector3.up * (i == 1 ? 0f : f.Wide(j / 5f) * 0.5f), of);
            var near = new Grown(r) { shown = GrownShown.Whole };
            near.Leaf(1, 6, (i, j) => f.On(j / 6f) + f.side * ((i - 0.5f) * Mathf.Lerp(0.045f, 0.012f, j / 6f)), light);
            for (int n = 0; n < Pinnae * 2; n++) Pinna(near, f, n, 0.9f + 0.2f * U(seed + n, 860 + k), of);
        }
    }

    static void Pinna(Grown near, FrondRun f, int n, float own, string look)
    {
        float t = Mathf.Lerp(0.1f, 0.97f, (n / 2 + 0.5f) / Pinnae), length = f.Wide(t) * 1.5f * own, broad = f.far * 0.52f / Pinnae;
        Vector3 foot = f.On(t), along = (f.On(t + 0.02f) - foot).normalized, way = (f.side * (n % 2 == 0 ? 1f : -1f) + along * 0.55f - Vector3.up * 0.38f).normalized;
        near.Leaf(1, 2, (i, j) => foot + way * (length * j * 0.5f) - Vector3.up * (0.08f * length * j * j) + along * ((i - 0.5f) * broad * (j == 0 ? 0.6f : j == 1 ? 1f : 0.12f)), look);
    }

    public static void Fish(KitRecipe r, Vector3 at, float length, float turn, bool hung = false, string back = CityLooks.Slate)
    {
        var by = hung ? Quaternion.Euler(90f, turn, 0f) : Quaternion.Euler(0f, turn, 0f);
        new Grown(r) { shown = GrownShown.Whole }.Sheet(6, 5, (i, j) =>
        {
            float a = Round * i / 6f, w = new[] { 0f, 0.13f, 0.17f, 0.11f, 0.035f, 0.14f }[j], x = new[] { 0.5f, 0.32f, 0.08f, -0.22f, -0.4f, -0.52f }[j];
            return at + by * (new Vector3(Mathf.Cos(a) * w * (j == 5 ? 0.25f : 0.6f), Mathf.Sin(a) * w + 0.13f, x) * length);
        }, (i, _) => i is 1 or 2 ? back : CityLooks.FishSkin, true);
    }

    const float Lowest = 0.25f, Highest = 1.15f, MatFrom = 0.02f;

    public static float Counter(KitRecipe piece, out float x0, out float x1, out float z)
    {
        if (Board(piece, Lowest, Highest, 0.3f, out x0, out x1, out z) is > 0f and var board) return board;
        return Board(piece, MatFrom, Lowest, 0.16f, out x0, out x1, out z);
    }

    static float Board(KitRecipe piece, float from, float to, float in_, out float x0, out float x1, out float z)
    {
        const float OneBoard = 0.012f, Longest = 0.5f;
        float most = 0f, high = 0f;
        (x0, x1, z) = (0f, 0f, 0f);
        foreach (var s in piece.near)
        {
            s.Bounds(out _, out var top);
            if (s.shape != SolidShape.Box || top.y < from || top.y > to) continue;
            float area = 0f, left = float.MaxValue, right = float.MinValue, front = float.MaxValue, back = float.MinValue;
            foreach (var o in piece.near)
            {
                o.Bounds(out var lo, out var hi);
                if (o.shape != SolidShape.Box || Mathf.Abs(hi.y - top.y) > OneBoard || hi.x - lo.x < Longest) continue;
                area += (hi.x - lo.x) * (hi.z - lo.z);
                (left, right, front, back) = (Mathf.Min(left, lo.x), Mathf.Max(right, hi.x), Mathf.Min(front, lo.z), Mathf.Max(back, hi.z));
            }
            if (area <= most) continue;
            most = area;
            (high, x0, x1, z) = (top.y, left + 0.08f, right - 0.08f, front + Mathf.Min(in_, (back - front) * 0.5f));
        }
        return high;
    }
}
