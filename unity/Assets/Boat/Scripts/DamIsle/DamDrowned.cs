using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// What lies under the lake (701): a street of stone houses, some with their slab roofs still on, a square tower whose top the full lake just covers to its last course, a well, walls of old gardens; and what stands in it, the trees that died when the water came.
public sealed class DamDrowned
{
    public readonly CastleShape houses = new(), trees = new();
    readonly DamLand land;
    int turn;
    static readonly Color Silted = new(0.50f, 0.47f, 0.39f), Slab = new(0.36f, 0.36f, 0.32f), Dead = new(0.55f, 0.53f, 0.49f);
    public static readonly (float x, float z, float turned, float wide, float deep, bool roofed)[] Stood =
    {
        (-30f, 11.5f, 8f, 5.2f, 4.2f, true), (-37.5f, 11f, 6f, 4.6f, 4.4f, true), (-46f, 9.5f, 4f, 6f, 4.4f, false), (-32f, -2.5f, 6f, 4.8f, 4f, false), (-40f, -4.5f, 4f, 5.4f, 4.2f, true), (-48.5f, -6f, 0f, 4.4f, 4f, true), (-14f, 13.5f, 2f, 5f, 4.2f, true), (-13f, -8f, 60f, 4.6f, 4f, false),
    };
    public static readonly Vector2 Tower = new(-23.5f, 16.5f), Well = new(-20.5f, 1f);

    float U(float a, float b) => Mathf.Lerp(a, b, Seeded.Unit(DamSite.Seed, 83, turn++));

    public DamDrowned(DamLand land)
    {
        this.land = land;
        foreach (var h in Stood) House(h.x, h.z, h.turned, h.wide, h.deep, h.roofed);
        Rise();
        Round();
        Gardens();
        Dying();
        Kerbs(land.ways[3], land.ways[4]);
        Kerbs(land.ways[4], land.ways[3]);
    }

    void Kerbs(DamWay way, DamWay other)
    {
        for (int k = 1; k + 1 < way.at.Length; k++)
            for (int side = -1; side <= 1; side += 2)
            {
                if (U(0f, 1f) < 0.10f) continue;
                Vector3 p = way.at[k], d = way.at[k + 1] - way.at[k - 1];
                var at = new Vector2(p.x, p.z) + new Vector2(-d.z, d.x).normalized * (side * (way.half + 0.12f + U(-0.08f, 0.08f)));
                if (other.From(at, out _) < other.half + 0.3f) continue;
                float half = U(0.32f, 0.5f), high = U(0.02f, 0.15f);
                houses.Frame(new Vector3(at.x, land.Height(at), at.y), Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg + U(-7f, 7f));
                houses.Box(-half, half, -0.7f, high, -0.2f, U(0.14f, 0.26f), CastleIsleStuff.Block, Silted * U(0.7f, 1f), Sides.Lid, false);
            }
    }

    float Low(Vector2 p, float r)
    {
        float low = 1e9f;
        for (int k = 0; k < 8; k++) low = Mathf.Min(low, land.Height(p + new Vector2(Mathf.Sin(k * 0.785f), Mathf.Cos(k * 0.785f)) * r));
        return low;
    }

    void House(float x, float z, float turned, float wide, float deep, bool roofed)
    {
        float y = land.Height(new Vector2(x, z)) + 0.05f, w = wide * 0.5f, d = deep * 0.5f, high = roofed ? 2.35f : U(1.2f, 2f);
        houses.Frame(new Vector3(x, y, z), turned);
        var c = Silted * U(0.86f, 1.06f);
        int door = land.ways[3].From(new Vector2(x, z + d + 1f), out _) < land.ways[3].From(new Vector2(x, z - d - 1f), out _) ? 1 : -1;
        var way = new Hole(U(-0.6f, 0.6f), 1.05f, 0f, roofed ? 1.95f : 3f);
        houses.Wall(true, door * (d - 0.24f), -w, w, -0.8f, 0f, 0.48f, CastleIsleStuff.Field, c * 0.8f);
        if (roofed) houses.Wall(true, door * (d - 0.24f), -w, w, 0f, high, 0.48f, CastleIsleStuff.Field, c, way);
        else
        {
            houses.Wall(true, door * (d - 0.24f), -w, way.mid - 0.55f, 0f, high, 0.48f, CastleIsleStuff.Field, c);
            houses.Wall(true, door * (d - 0.24f), way.mid + 0.55f, w, 0f, high * 0.75f, 0.48f, CastleIsleStuff.Field, c);
        }
        houses.Wall(true, -door * (d - 0.24f), -w, w, -0.8f, high, 0.48f, CastleIsleStuff.Field, c * 0.96f);
        foreach (int side in new[] { -1, 1 })
            if (roofed || side < 0) houses.Wall(false, side * (w - 0.24f), -d + 0.48f, d - 0.48f, -0.8f, high, 0.48f, CastleIsleStuff.Field, c * 0.93f, new Hole(0f, 0.6f, 1.7f, 0.6f));
            else for (int k = 0; k < 4; k++) houses.Wall(false, w - 0.24f, Mathf.Lerp(-d + 0.48f, d - 0.48f, k / 4f), Mathf.Lerp(-d + 0.48f, d - 0.48f, (k + 1) / 4f), -0.8f, high * U(0.3f, 0.95f), 0.48f, CastleIsleStuff.Field, c * 0.93f);
        Jar(-door * (d - 0.85f), -w + 0.95f, U(0.8f, 1.1f));
        if (wide > 5f) Jar(-door * (d - 0.8f), -w + 1.65f, U(0.6f, 0.9f));
        houses.Box(w - 1.7f, w - 0.65f, 0f, 0.38f, -0.7f, 0.7f, CastleIsleStuff.Block, c * 0.8f);
        if (!roofed) return;
        Roof(w, d, high, deep * 0.42f, c);
    }

    void Roof(float w, float d, float high, float rise, Color c)
    {
        const int Rows = 4;
        for (int side = -1; side <= 1; side += 2)
        {
            for (int r = 0; r < Rows; r++) Row(w + 0.28f, d + 0.28f, high - 0.1f, rise + 0.1f, side, r / (float)Rows, Mathf.Min(1f, (r + 1.3f) / Rows));
            foreach (float x1 in new[] { -w + 0.01f, w - 0.01f }) houses.Triangle(V(x1, high, side * d), V(x1, high, 0f), V(x1, high + rise - 0.06f, 0f), CastleIsleStuff.Field, c * 0.95f, V(x1, 0f, 0f));
        }
        for (int k = 0; k < 4; k++) houses.Solid(-w, w, high + rise * k / 4f - 0.1f, high + rise * (k + 1f) / 4f, -d * (1f - k / 4f), d * (1f - k / 4f));
    }

    void Row(float w, float d, float high, float rise, int side, float t0, float t1)
    {
        float z0 = side * Mathf.Lerp(d, 0f, t0), z1 = side * Mathf.Lerp(d, 0f, t1), y0 = high + rise * t0 + 0.09f, y1 = high + rise * t1 + 0.03f;
        for (float at = -w; at < w - 0.05f;)
        {
            float run = Mathf.Min(U(0.5f, 1.05f), w - at);
            if (U(0f, 1f) > 0.07f || t0 == 0f)
            {
                var own = Slab * U(0.78f, 1.2f);
                Vector3 a = V(at + 0.012f, y0, z0), b = V(at + run - 0.012f, y0, z0), e = V(at + run - 0.012f, y1, z1), f = V(at + 0.012f, y1, z1), down = V(0f, -0.08f, 0f);
                houses.Quad(a, b, e, f, CastleIsleStuff.Block, own, V(0f, 1f, side * 0.6f));
                houses.Quad(a, b, b + down, a + down, CastleIsleStuff.Block, own * 0.6f, V(0f, 0f, side));
                houses.Quad(a + down, b + down, e + down, f + down, CastleIsleStuff.Block, own * 0.35f, V(0f, -1f, -side * 0.6f));
            }
            at += run;
        }
    }

    void Jar(float z, float x, float tall)
    {
        var line = new Vector3[6];
        var round = new float[6];
        for (int k = 0; k < 6; k++) (line[k], round[k]) = (V(x, tall * k / 5f, z), new[] { 0.15f, 0.27f, 0.33f, 0.28f, 0.15f, 0.18f }[k] * (0.7f + 0.3f * tall));
        houses.firm = false;
        houses.Tube(line, round, 10, CastleIsleStuff.Painted, new Color(0.45f, 0.31f, 0.22f));
        houses.firm = true;
        houses.Solid(x - 0.25f, x + 0.25f, 0f, tall, z - 0.25f, z + 0.25f);
    }

    void Rise()
    {
        float y = Low(Tower, 2f), top = 30.75f;
        houses.Frame(new Vector3(Tower.x, 0f, Tower.y), 12f);
        int courses = Mathf.CeilToInt((top - y) / 0.62f);
        for (int k = 0; k < courses; k++)
        {
            float a = y - 0.4f + k * 0.62f, b = a + 0.605f, w = 1.75f - 0.012f * k + U(-0.02f, 0.02f), door = k < 4 ? 0.55f : 0f, light = k > 5 && k < 8 ? 0.3f : 0f;
            var c = Silted * U(0.84f, 1.08f);
            foreach (int side in new[] { -1, 1 })
            {
                float gap = side < 0 ? Mathf.Max(door, light) : light;
                if (k == courses - 1 && side > 0) continue;
                if (gap > 0f)
                {
                    houses.Box(-w, -gap, a, b, side * (w - 0.27f) - 0.27f, side * (w - 0.27f) + 0.27f, CastleIsleStuff.Block, c);
                    houses.Box(gap, w, a, b, side * (w - 0.27f) - 0.27f, side * (w - 0.27f) + 0.27f, CastleIsleStuff.Block, c * 0.95f);
                }
                else
                {
                    float cut = U(-0.7f, 0.7f);
                    houses.Box(-w, cut - 0.01f, a, b, side * (w - 0.27f) - 0.27f, side * (w - 0.27f) + 0.27f, CastleIsleStuff.Block, c);
                    houses.Box(cut + 0.01f, w, a, b, side * (w - 0.27f) - 0.27f, side * (w - 0.27f) + 0.27f, CastleIsleStuff.Block, c * 0.93f);
                }
                houses.Box(side * (w - 0.27f) - 0.27f, side * (w - 0.27f) + 0.27f, a, b, -w + 0.54f, w - 0.54f, CastleIsleStuff.Block, c * U(0.9f, 1.05f));
            }
        }
    }

    void Round()
    {
        float y = land.Height(Well);
        houses.Frame(new Vector3(Well.x, y, Well.y));
        houses.firm = false;
        for (int k = 0; k < 11; k++)
        {
            float a = k * 2f * Mathf.PI / 11f, b = (k + 0.995f) * 2f * Mathf.PI / 11f;
            Vector3 P(float r, float t, float h) => V(Mathf.Cos(t) * r, h, Mathf.Sin(t) * r);
            var c = Silted * U(0.8f, 1.05f);
            houses.Quad(P(1.05f, a, -0.3f), P(1.05f, b, -0.3f), P(1.05f, b, 0.72f), P(1.05f, a, 0.72f), CastleIsleStuff.Block, c, P(1f, (a + b) * 0.5f, 0f));
            houses.Quad(P(1.05f, a, 0.72f), P(1.05f, b, 0.72f), P(0.72f, b, 0.72f), P(0.72f, a, 0.72f), CastleIsleStuff.Block, c, Vector3.up);
            houses.Quad(P(0.72f, a, 0.72f), P(0.72f, b, 0.72f), P(0.72f, b, -0.3f), P(0.72f, a, -0.3f), CastleIsleStuff.Block, c * 0.5f, P(-1f, (a + b) * 0.5f, 0f));
        }
        houses.firm = true;
        houses.Solid(-0.95f, 0.95f, -0.3f, 0.72f, -0.95f, 0.95f);
    }

    void Gardens()
    {
        foreach (var (a, b) in new[] { (new Vector2(-54f, 14f), new Vector2(-40f, 20f)), (new Vector2(-40f, 20f), new Vector2(-29f, 20.5f)), (new Vector2(-55f, -12f), new Vector2(-38f, -13f)), (new Vector2(-8f, 1f), new Vector2(6f, -1f)), (new Vector2(-8f, 14f), new Vector2(12f, 11f)), (new Vector2(12f, 11f), new Vector2(30f, 8f)) })
        {
            int n = Mathf.CeilToInt((b - a).magnitude / 1.6f);
            float way = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
            for (int k = 0; k < n; k++)
            {
                if (U(0f, 1f) < 0.18f) continue;
                var p = Vector2.Lerp(a, b, (k + 0.5f) / n);
                houses.Frame(new Vector3(p.x, land.Height(p), p.y), way + U(-3f, 3f));
                houses.Box(-0.8f, 0.8f, -0.5f, U(0.3f, 0.85f), -0.25f, 0.25f, CastleIsleStuff.Field, Silted * U(0.7f, 0.95f));
            }
        }
    }

    void Dying()
    {
        int stood = 0;
        for (int k = 0; k < 900 && stood < 64; k++)
        {
            float a = U(0f, 6.283f), r = U(0.62f, 1.02f);
            var p = DamSite.Basin + new Vector2(Mathf.Sin(a) * 64f, Mathf.Cos(a) * 76f) * r;
            float y = land.Height(p);
            if (y < 21.5f || y > 30.6f || DamNoise.Of(p.x / 24f, p.y / 24f, 60) < 0.36f || (p - DamSite.Street).magnitude < 27f || p.y < -96f) continue;
            bool near = false;
            foreach (var w in land.ways) near |= w.From(p, out _) < 3f;
            foreach (var t in trunks) near |= (t - p).sqrMagnitude < 14f;
            if (near) continue;
            trunks.Add(p);
            stood++;
            Tree(p, y);
        }
    }

    readonly List<Vector2> trunks = new();

    void Tree(Vector2 p, float y)
    {
        float high = U(5.5f, 12.5f), thick = high * U(0.024f, 0.036f), lean = U(0f, 0.10f), way = U(0f, 6.283f);
        trees.Frame(new Vector3(p.x, y - 0.4f, p.y));
        trees.firm = false;
        const int Parts = 6;
        var line = new Vector3[Parts + 1];
        var round = new float[Parts + 1];
        for (int k = 0; k <= Parts; k++)
        {
            float t = k / (float)Parts;
            line[k] = V(Mathf.Sin(way) * lean * high * t + U(-0.13f, 0.13f) * t, high * t, Mathf.Cos(way) * lean * high * t + U(-0.13f, 0.13f) * t);
            round[k] = thick * (1f - 0.80f * t) * (k == 0 ? 1.5f : 1f);
        }
        var c = Dead * U(0.72f, 1.05f);
        trees.Tube(line, round, 6, CastleIsleStuff.Wood, c, true);
        int boughs = (int)U(4f, 10f);
        for (int b = 0; b < boughs; b++)
        {
            float t = U(0.32f, 0.95f), a = b * 2.4f + U(-0.5f, 0.5f), far = high * U(0.10f, 0.30f) * (1.15f - 0.75f * t);
            Vector3 from = CastlePlant.On(line, t), mid = from + CastlePlant.Round(a) * (far * 0.55f) + V(0f, far * U(0.05f, 0.4f), 0f), tip = from + CastlePlant.Round(a + U(-0.4f, 0.4f)) * far + V(0f, far * U(0.2f, 0.9f), 0f);
            float r = thick * (1f - 0.8f * t) * 0.6f;
            trees.Tube(new[] { from, mid, tip }, new[] { r, r * 0.6f, 0.012f }, 4, CastleIsleStuff.Wood, c * U(0.85f, 1.05f));
            if (far > 1f) trees.Tube(new[] { mid, mid + CastlePlant.Round(a + 1.1f) * (far * 0.4f) + V(0f, far * 0.3f, 0f) }, new[] { r * 0.5f, 0.01f }, 3, CastleIsleStuff.Wood, c * 0.95f);
        }
        trees.Solid(-thick, thick, 0f, high * 0.8f, -thick, thick);
    }
}
