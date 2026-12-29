using System.Collections.Generic;
using UnityEngine;

// The strokes of a plant cut from the castle island's sheet (#1823, Kit/IslandSprayCastle): crowns out of round clouds, each cloud covered with small puffs of leaves that face away from it in every direction and are left out where another cloud hides them; single cards that stand or hang; trunks and boughs wrapped in the sheet's bark. A corner holds its place on the sheet, how much sky reaches it, how loosely it hangs, whether it is leaf (cut by the picture), bark or plain colour. Metres, y up, the foot at 0.
public sealed class CastlePlant
{
    public enum Cell { Pine, RedPine, Blossom, Weeping, Wild, Bud, Glossy, Camphor, Oak, Bamboo, Bark, Scrub, Azalea, Grass, Seedling, Hanging }
    public const float Leaf = 1f, Wood = 0.35f, Plain0 = 0f;

    public readonly List<Vector3> at = new(), up = new();
    public readonly List<Vector2> on = new();
    public readonly List<Color> tint = new();
    public readonly List<float> open = new(), loose = new(), beat = new(), cut = new();
    public readonly List<int> tris = new();
    readonly int seed;
    int turn;

    public CastlePlant(int seed) => this.seed = seed;

    public int Triangles => tris.Count / 3;

    public float U() => Seeded.Unit(CastleIsleRock.Seed, seed, turn++);

    public float U(float a, float b) => Mathf.Lerp(a, b, U());

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static Vector3 Round(float a) => new(Mathf.Sin(a), 0f, Mathf.Cos(a));

    int Corner(Vector3 p, Vector3 n, Cell cell, float u, float v, float sky, float hangs, float phase, float kind, Color c)
    {
        const float Edge = 0.006f;
        at.Add(p);
        up.Add(n.normalized);
        on.Add(new Vector2(((int)cell % 4 + Mathf.Clamp(u, Edge, 1f - Edge)) / 4f, ((int)cell / 4 + Mathf.Clamp(v, Edge, 1f - Edge)) / 4f));
        tint.Add(c);
        open.Add(Mathf.Clamp01(sky));
        loose.Add(hangs);
        beat.Add(phase);
        cut.Add(kind);
        return at.Count - 1;
    }

    void Tri(int a, int b, int c)
    {
        tris.Add(a);
        tris.Add(b);
        tris.Add(c);
    }

    public void Card(Cell cell, Vector3 foot, Vector3 way, Vector3 over, float length, float wide, float sky, Color c, float hangs, bool bent)
    {
        way = way.normalized;
        var side = Vector3.Cross(over, way).normalized;
        over = Vector3.Cross(way, side).normalized;
        float phase = U();
        int rows = bent ? 3 : 2, last = -1;
        for (int r = 0; r < rows; r++)
        {
            float v = r / (rows - 1f);
            var mid = foot + way * (length * v) + over * (bent ? 0.1f * length * 4f * v * (1f - v) : 0f);
            int first = at.Count;
            for (int s = -1; s <= 1; s += 2) Corner(mid + side * (s * 0.5f * wide), over + Vector3.up * 0.7f + side * (s * 0.35f), cell, 0.5f + s * 0.5f, v, sky * (0.55f + 0.45f * v), hangs * v, phase, Leaf, c);
            if (last >= 0)
            {
                Tri(last, last + 1, first + 1);
                Tri(last, first + 1, first);
            }
            last = first;
        }
    }

    public readonly struct Cloud
    {
        public readonly Vector3 at, size;
        public Cloud(Vector3 at, Vector3 size) => (this.at, this.size) = (at, size);
        public float Within(Vector3 p) => new Vector3((p.x - at.x) / size.x, (p.y - at.y) / size.y, (p.z - at.z) / size.z).magnitude;
        public Vector3 Out(Vector3 p) => new Vector3((p.x - at.x) / (size.x * size.x), (p.y - at.y) / (size.y * size.y), (p.z - at.z) / (size.z * size.z)).normalized;
    }

    static bool Buried(List<Cloud> all, int own, Vector3 p)
    {
        for (int k = 0; k < all.Count; k++) if (k != own && all[k].Within(p) < 0.74f) return true;
        return false;
    }

    public void Puffs(Cell cell, List<Cloud> all, int each, float wide, float lowest, Cloud whole, Color c, float hangs = 0.4f, float loose_ = 0.5f)
    {
        for (int own = 0; own < all.Count; own += each == 1 && all.Count > 6 ? 2 : 1)
        {
            float round = U(0f, 6.28f), tone = U(0.88f, 1.1f);
            var cloud = all[own];
            for (int k = 0; k < each; k++)
            {
                float high = Mathf.Lerp(lowest, 0.98f, (k + 0.5f) / each), out_ = Mathf.Sqrt(Mathf.Max(0f, 1f - high * high)), deep = U(0.74f, 1f);
                var d = Round(round + k * 2.39996f + U(-0.25f, 0.25f)) * out_ + Vector3.up * high;
                var p = cloud.at + V(d.x * cloud.size.x, d.y * cloud.size.y, d.z * cloud.size.z) * deep;
                if (Buried(all, own, p)) continue;
                var facing = cloud.Out(p) + V(U(-1f, 1f), U(-1f, 1f), U(-1f, 1f)) * loose_;
                Puff(cell, p, facing, wide * U(0.8f, 1.2f), U(0f, 6.28f), cloud, whole, c * (tone * U(0.92f, 1.08f)), hangs);
            }
        }
    }

    public void Puff(Cell cell, Vector3 mid, Vector3 facing, float wide, float roll, Cloud own, Cloud whole, Color c, float hangs)
    {
        facing = facing.normalized;
        Vector3 a = Vector3.Cross(facing, Mathf.Abs(facing.y) < 0.9f ? Vector3.up : Vector3.right).normalized, b = Vector3.Cross(facing, a);
        Vector3 x = (a * Mathf.Cos(roll) + b * Mathf.Sin(roll)) * (wide * 0.5f), y = (b * Mathf.Cos(roll) - a * Mathf.Sin(roll)) * (wide * 0.5f);
        float phase = U();
        int first = at.Count;
        c.a = 1f;
        for (int k = 0; k < 4; k++)
        {
            float u = k % 2, v = k / 2;
            var p = mid + x * (2f * u - 1f) + y * (2f * v - 1f) + facing * (wide * (k is 0 or 3 ? -0.17f : 0.1f));
            float under = Mathf.Clamp01(0.55f + 0.5f * (p.y - own.at.y) / own.size.y), low = Mathf.Clamp01(0.6f + 0.45f * (p.y - whole.at.y) / whole.size.y), deep = Mathf.Clamp01(whole.Within(p) * 1.25f - 0.2f);
            Corner(p, own.Out(p) * 0.62f + whole.Out(p) * 0.5f + facing * 0.12f, cell, u, v, 0.16f + 0.84f * under * (0.4f + 0.6f * low) * (0.45f + 0.55f * deep), hangs, phase, Leaf, c);
        }
        Tri(first, first + 1, first + 3);
        Tri(first, first + 3, first + 2);
    }

    public void Plain(Vector3 p, Vector3 n, Color c, float hangs) => Corner(p, n, Cell.Bark, 0.5f, 0.5f, 1f, hangs, 0.1f, Plain0, c);

    public void Rock(Vector3 p, Vector3 n, Color c, float sky) => Corner(p, n, Cell.Bark, 0.5f, 0.5f, sky, 0f, 0f, Plain0, new Color(c.r, c.g, c.b, 1f));

    public void Join(int a, int b, int c, int d)
    {
        Tri(a, b, c);
        if (d != c) Tri(c, b, d);
    }

    public static Vector3 On(Vector3[] line, float t)
    {
        float x = Mathf.Clamp01(t) * (line.Length - 1);
        int i = Mathf.Min((int)x, line.Length - 2);
        float f = x - i;
        Vector3 p0 = line[Mathf.Max(i - 1, 0)], p1 = line[i], p2 = line[i + 1], p3 = line[Mathf.Min(i + 2, line.Length - 1)];
        return 0.5f * (2f * p1 + (p2 - p0) * f + (2f * p0 - 5f * p1 + 4f * p2 - p3) * (f * f) + (3f * p1 - p0 - 3f * p2 + p3) * (f * f * f));
    }

    public void Trunk(Vector3[] line, float thick, float thin, int rings, int sides, bool pine, Color c, float flare = 0.5f, float sky = 0.75f)
    {
        int first = at.Count;
        for (int k = 0; k <= rings; k++)
        {
            float t = k / (float)rings, r = Mathf.Lerp(thick, thin, Mathf.Pow(t, 0.8f)) * (1f + flare * Mathf.Pow(1f - t, 9f));
            Vector3 p = On(line, t), way = (On(line, Mathf.Min(1f, t + 0.03f)) - On(line, Mathf.Max(0f, t - 0.03f))).normalized, a = Vector3.Cross(way, Mathf.Abs(way.y) > 0.5f ? Vector3.right : Vector3.up).normalized, b = Vector3.Cross(a, way);
            for (int s = 0; s <= sides; s++)
            {
                float u = s / (float)sides, g = u * 2f * Mathf.PI;
                var n = a * Mathf.Cos(g) + b * Mathf.Sin(g);
                Corner(p + n * r, n + Vector3.up * 0.1f, Cell.Bark, (pine ? 0.53f : 0.01f) + u * 0.46f, 0.5f * Mathf.Abs(2f - k % 4), sky, 0f, 0f, Wood, c);
            }
        }
        for (int k = 0; k < rings; k++)
            for (int s = 0; s < sides; s++)
            {
                int p = first + k * (sides + 1) + s;
                Tri(p, p + sides + 1, p + 1);
                Tri(p + 1, p + sides + 1, p + sides + 2);
            }
    }

    public void Cane(Vector3[] line, float thick, float thin, int rings, int sides, Color c)
    {
        int first = at.Count;
        for (int k = 0; k <= rings; k++)
        {
            float t = k / (float)rings, r = Mathf.Lerp(thick, thin, t);
            var p = On(line, t);
            for (int s = 0; s <= sides; s++)
            {
                float g = s * 2f * Mathf.PI / sides;
                var n = V(Mathf.Cos(g), 0.05f, Mathf.Sin(g));
                Corner(p + n * r, n, Cell.Bark, 0.5f, 0.5f, 0.35f + 0.6f * t, t * 0.3f, 0f, Plain0, c * (k % 2 == 0 ? 0.92f : 1.06f));
            }
        }
        for (int k = 0; k < rings; k++)
            for (int s = 0; s < sides; s++)
            {
                int p = first + k * (sides + 1) + s;
                Tri(p, p + sides + 1, p + 1);
                Tri(p + 1, p + sides + 1, p + sides + 2);
            }
    }
}
