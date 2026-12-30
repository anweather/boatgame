// The shape of a wall of broken rock by a river (#1770, RiverRock): every block's face with its edge worn round, its sides going back into the cracks, its open head going back into the ground behind; the slab a fall strikes, what has fallen before it, and the rounded masses that lie in the turf. The same blocks at every fineness. RiverWallShape hands over what a corner is painted with.
using UnityEngine;

public static class RiverRockShape
{
    public const float SidesBack = 1.7f, HeadBack = 3f, Under = 0.3f, HeadDrops = 0.7f, Feels = 0.12f, Crevice = 0.4f, Lit = 1.05f;

    public static void Into(RiverPieces.Piece piece, RiverWallShape.Told told)
    {
        var rock = new RiverRock(told.on);
        foreach (var block in rock.blocks) Block(piece, told, rock, block);
        foreach (var mass in rock.masses) Mass(piece, told, mass);
    }

    static Vector3 Slope(RiverRock rock, RockBlock b, Vector2 p, Vector3 toward)
    {
        Vector2 x = Vector2.right * Feels, y = Vector2.up * Feels;
        var n = Vector3.Cross(rock.Place(p + x, b.Front(p + x)) - rock.Place(p - x, b.Front(p - x)), rock.Place(p + y, b.Front(p + y)) - rock.Place(p - y, b.Front(p - y)));
        return (Vector3.Dot(n, toward) < 0f ? -n : n).normalized;
    }

    static void Block(RiverPieces.Piece piece, RiverWallShape.Told t, RiverRock rock, RockBlock b)
    {
        float step = t.level == 0 ? 0.62f : t.level == 1 ? 1.3f : 99f, tone = RiverNoise.Hash(t.wall.seed + 581, b.id, 1);
        var ring = new System.Collections.Generic.List<(Vector2 at, bool open)>();
        for (int k = 0; k < b.ring.Count; k++)
        {
            Vector2 a = b.ring[k], c = b.ring[(k + 1) % b.ring.Count];
            int parts = Mathf.Clamp(Mathf.CeilToInt((c - a).magnitude / step), 1, 12);
            for (int n = 0; n < parts; n++) ring.Add((Vector2.Lerp(a, c, n / (float)parts), b.open[k]));
        }
        int many = ring.Count;
        Vector2 out2 = rock.At(b.middle.x, 1f) - rock.At(b.middle.x, 0f), along2 = rock.At(b.middle.x + 0.5f, 0f) - rock.At(b.middle.x - 0.5f, 0f);
        Vector3 facing = new Vector3(out2.x, 0f, out2.y).normalized, along = new Vector3(along2.x, 0f, along2.y).normalized;
        float bevel = t.level == 2 ? 0f : Mathf.Clamp(0.09f * b.size, 0.05f, 0.24f) * (0.7f + 0.8f * RiverNoise.Hash(t.wall.seed + 582, b.id, 2));
        var turned = new Vector3[many];
        var sides = new Vector3[many];
        for (int k = 0; k < many; k++)
        {
            var way = ring[(k + 1) % many].at - ring[k].at;
            sides[k] = (along * way.y - Vector3.up * way.x).normalized;
        }
        for (int k = 0; k < many; k++) turned[k] = (sides[k] + sides[(k + many - 1) % many]).normalized;
        int first = piece.at.Count;
        float worn = bevel * 0.85f;
        for (int k = 0; k < many; k++)
        {
            var p = ring[k].at;
            var n = Slope(rock, b, p, facing);
            t.Corner(rock.Place(p, b.Front(p) - worn), (n + turned[k] * (t.level == 2 ? 0.2f : 0.95f)).normalized, tone, RiverThings.Rock, 0.8f);
        }
        int rounds = t.level == 0 && b.size > 1.1f ? 2 : t.level < 2 ? 1 : 0;
        for (int r = 0; r < rounds; r++)
            for (int k = 0; k < many; k++)
            {
                var to = b.middle - ring[k].at;
                var p = ring[k].at + to * (r == 0 ? Mathf.Min(bevel * 1.15f / Mathf.Max(to.magnitude, 0.05f), 0.45f) : 0.5f);
                t.Corner(rock.Place(p, b.Front(p)), Slope(rock, b, p, facing), tone, RiverThings.Rock, Lit);
            }
        int centre = piece.at.Count;
        t.Corner(rock.Place(b.middle, b.depth), Slope(rock, b, b.middle, facing), tone, RiverThings.Rock, Lit);
        for (int k = 0; k < many; k++)
        {
            int next = (k + 1) % many;
            for (int r = 0; r < rounds; r++)
            {
                RiverWallShape.Facing(piece, first + r * many + k, first + r * many + next, first + (r + 1) * many + next, facing);
                RiverWallShape.Facing(piece, first + r * many + k, first + (r + 1) * many + next, first + (r + 1) * many + k, facing);
            }
            RiverWallShape.Facing(piece, first + rounds * many + k, first + rounds * many + next, centre, facing);
        }
        for (int k = 0; k < many; k++)
        {
            Vector2 a = ring[k].at, c = ring[(k + 1) % many].at;
            if (ring[k].open) Head(piece, t, rock, b, a, c, worn, tone);
            else if (t.level < 2 || b.atTheTop) Side(piece, t, rock, b, a, c, sides[k], worn, b.atTheTop ? HeadBack : SidesBack, tone);
        }
    }

    static void Side(RiverPieces.Piece piece, RiverWallShape.Told t, RiverRock rock, RockBlock b, Vector2 a, Vector2 c, Vector3 way, float worn, float back, float tone)
    {
        int first = piece.at.Count;
        float near = 0.45f;
        for (int r = 0; r < 3; r++)
            foreach (var p in new[] { a, c }) t.Corner(rock.Place(p, b.Front(p) - worn - (r == 0 ? 0f : rock.Back(p.x, r == 1 ? near : back))), way, tone, RiverThings.Rock, r == 0 ? 0.85f : r == 1 ? 0.7f : Crevice);
        for (int r = 0; r < 2; r++)
        {
            RiverWallShape.Facing(piece, first + 2 * r, first + 2 * r + 1, first + 2 * r + 3, way);
            RiverWallShape.Facing(piece, first + 2 * r, first + 2 * r + 3, first + 2 * r + 2, way);
        }
    }

    static void Head(RiverPieces.Piece piece, RiverWallShape.Told t, RiverRock rock, RockBlock b, Vector2 a, Vector2 c, float worn, float tone)
    {
        int first = piece.at.Count;
        var lifts = new Vector3(0f, 0.09f, 0f);
        for (int r = 0; r < 4; r++)
            foreach (var p in new[] { a, c })
            {
                float back = r == 0 ? 0f : r == 1 ? 0.25f : r == 2 ? 1.3f : HeadBack;
                var at = rock.Place(p, b.Front(p) - worn - rock.Back(p.x, back)) + (r == 0 ? Vector3.zero : lifts);
                if (r == 2) at.y += 0.14f * RiverNoise.At(t.wall.seed + 583, at.x / 1.1f, at.z / 1.1f);
                if (r == 3) at.y = Mathf.Clamp(t.wall.under(new Vector2(at.x, at.z)) - Under, at.y - HeadDrops, at.y + 0.05f);
                t.Corner(at, r == 0 ? (Vector3.up + (at - rock.Place(p, b.Front(p) - worn - 0.3f)).normalized * 0.8f).normalized : Vector3.up, tone, RiverThings.Rock, r == 0 ? 0.9f : Lit);
            }
        for (int r = 0; r < 3; r++)
        {
            RiverWallShape.Facing(piece, first + 2 * r, first + 2 * r + 1, first + 2 * r + 3, Vector3.up);
            RiverWallShape.Facing(piece, first + 2 * r, first + 2 * r + 3, first + 2 * r + 2, Vector3.up);
        }
    }

    const int Flats = 9;

    static void Mass(RiverPieces.Piece piece, RiverWallShape.Told t, in RockMass m)
    {
        int parts = t.level == 0 ? 5 : t.level == 1 ? 3 : 2, salt = m.salt;
        var ways = new Vector3[Flats];
        var offs = new float[Flats];
        float U(int k, int what) => RiverNoise.Hash(what + 590, salt, k);
        for (int k = 0; k < Flats; k++)
        {
            var way = k < 6 ? (k % 2 == 0 ? 1f : -1f) * (k < 2 ? Vector3.right : k < 4 ? Vector3.up : Vector3.forward) : new Vector3(U(k, 1) < 0.5f ? 1f : -1f, 0.35f + 0.6f * U(k, 2), U(k, 3) < 0.5f ? 1f : -1f);
            ways[k] = (way + new Vector3(U(k, 4) - 0.5f, U(k, 5) - 0.5f, U(k, 6) - 0.5f) * (k < 6 ? 0.42f : 0.5f)).normalized;
            offs[k] = k < 6 ? 0.86f + 0.24f * U(k, 7) : 0.88f + 0.4f * U(k, 7);
        }
        float Round(Vector3 d, out Vector3 way)
        {
            float sum = 0f;
            way = Vector3.zero;
            for (int k = 0; k < Flats; k++)
            {
                float over = Mathf.Max(Vector3.Dot(ways[k], d), 0f) / offs[k], own = over * over;
                own *= own;
                own *= own;
                own *= own;
                sum += own;
                way += ways[k] * (own / Mathf.Max(over, 0.01f));
            }
            return 1f / Mathf.Sqrt(Mathf.Sqrt(Mathf.Sqrt(Mathf.Sqrt(sum))));
        }
        float tone = U(0, 8);
        for (int f = 0; f < 6; f++)
        {
            Vector3 up = f < 2 ? Vector3.right : f < 4 ? Vector3.up : Vector3.forward, right = f < 2 ? Vector3.up : f < 4 ? Vector3.forward : Vector3.right, over = Vector3.Cross(up, right);
            if (f % 2 == 1) up = -up;
            if (f == 3) continue;
            int first = piece.at.Count;
            for (int j = 0; j <= parts; j++)
                for (int i = 0; i <= parts; i++)
                {
                    var d = (up + right * (2f * i / parts - 1f) + over * (2f * j / parts - 1f)).normalized;
                    float r = Round(d, out var way);
                    var p = Vector3.Scale(d * r, m.half);
                    var n = m.turned * new Vector3(way.x / m.half.x, way.y / m.half.y, way.z / m.half.z).normalized;
                    var at = m.at + m.turned * p;
                    at += n * (0.09f * Mathf.Min(m.half.x, 1.2f) * RiverNoise.At(m.salt, at.x / 0.9f + at.y, at.z / 0.9f - at.y));
                    t.Corner(at, n, tone, RiverThings.Rock, Mathf.Lerp(0.6f, Lit, RiverNoise.Ease(-0.8f, 0.2f, p.y / m.half.y)));
                }
            for (int j = 0; j < parts; j++)
                for (int i = 0; i < parts; i++)
                {
                    int k = first + j * (parts + 1) + i;
                    var facing = m.turned * up;
                    RiverWallShape.Facing(piece, k, k + 1, k + parts + 2, facing);
                    RiverWallShape.Facing(piece, k, k + parts + 2, k + parts + 1, facing);
                }
        }
    }
}
