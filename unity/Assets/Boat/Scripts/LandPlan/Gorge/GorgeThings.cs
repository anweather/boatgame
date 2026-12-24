// What people have made in a gorge (#203), as one shape: the rope bridge's planks, ropes and posts, each corner told how far along the bridge it hangs so that the shader moves it as RopeBridge does; the board that says two at most; and in the cave behind the falls a slab with the islands round this one pecked into it as they truly lie, and the small boats left before it by those who came. Drawn by Boat/Gorge Things.
using System.Collections.Generic;
using UnityEngine;

public sealed class GorgeThings
{
    public const float Split = 0f, Laid = 1f, Barked = 2f, Rough = 3f, Pecked = 4f, Ochre = 5f, Carved = 6f, Burnt = 7f;
    public const float RopeThick = 0.034f, SlabWide = 3.4f, SlabHigh = 2.1f, MapReaches = 30000f, Shelf = 0.13f;

    public readonly FallsShape.Piece shape = new();
    public readonly RopeBridge bridge;
    public readonly Vector3 slab, slabWay;
    readonly GorgeRock rock;
    readonly int seed;

    public GorgeThings(GorgeRock rock)
    {
        this.rock = rock;
        var line = rock.line;
        seed = line.given.seed;
        var a = Foot(line.given.bridgeA, line.given.bridgeB);
        var b = Foot(line.given.bridgeB, line.given.bridgeA);
        bridge = new RopeBridge(a, b, seed);
        Planks();
        foreach (float side in new[] { -1f, 1f })
        {
            Cable(side * RopeBridge.HalfWide * 0.86f, -0.05f, RopeThick * 1.15f);
            Cable(side * RopeBridge.RailWide, RopeBridge.RailHigh, RopeThick);
        }
        Hangers();
        Posts(0f, -1f);
        Posts(bridge.length, 1f);
        var steps = line.steps;
        float back = -GorgeLine.CaveDeep + 2.6f;
        var first = steps[0];
        var at = first.at + first.down * back;
        slabWay = new Vector3(first.down.x, 0f, first.down.y);
        slab = new Vector3(at.x, rock.TopAt(at.x, at.y, steps[8].water + 2.5f), at.y);
        Slab(line);
    }

    Vector3 Foot(Vector2 at, Vector2 toward)
    {
        var way = (toward - at).normalized;
        var best = at;
        for (float d = -1f; d < 14f; d += 0.25f)
        {
            var p = at + way * d;
            if (rock.TopAt(p.x, p.y) < rock.solid.Ground(p.x, p.y) - 1.2f) break;
            best = p;
        }
        best -= way * 0.7f;
        return new Vector3(best.x, rock.TopAt(best.x, best.y) + 0.12f, best.y);
    }

    float U(int k, int what) => GorgeNoise.Hash(k, what, 13, seed + 150);

    int Corner(Vector3 at, Vector3 normal, float along, float u, float v, float kind, float tone)
    {
        shape.at.Add(at);
        shape.uv.Add(new Vector2(u, v));
        shape.more.Add(new Vector4(along, kind, tone, 0f));
        shape.tint.Add(new Color(normal.x * 0.5f + 0.5f, normal.y * 0.5f + 0.5f, normal.z * 0.5f + 0.5f, along >= 0f ? 1f : 0f));
        return shape.at.Count - 1;
    }

    void Box(System.Func<float, float, float, Vector3> place, float along, float kind, float tone, float grain)
    {
        for (int face = 0; face < 6; face++)
        {
            int axis = face / 2;
            float sign = face % 2 == 0 ? 1f : -1f;
            Vector3 P(float u, float v) => axis == 0 ? place(sign, u, v) : axis == 1 ? place(u, sign, v) : place(u, v, sign);
            Vector3 p0 = P(-1f, -1f), p1 = P(1f, -1f), p2 = P(1f, 1f), p3 = P(-1f, 1f), middle = place(0f, 0f, 0f), n = Vector3.Cross(p1 - p0, p3 - p0).normalized;
            bool turned = Vector3.Dot(n, (p0 + p2) * 0.5f - middle) < 0f;
            if (turned) n = -n;
            float wide = (p1 - p0).magnitude, tall = (p3 - p0).magnitude;
            bool swap = tall > wide;
            int i = Corner(p0, n, along, 0f, grain, kind, tone), j = Corner(p1, n, along, swap ? 0f : wide, grain + (swap ? wide : 0f), kind, tone), k = Corner(p2, n, along, swap ? tall : wide, grain + (swap ? wide : tall), kind, tone), l = Corner(p3, n, along, swap ? tall : 0f, grain + (swap ? 0f : tall), kind, tone);
            shape.tris.AddRange(turned ? new[] { i, k, j, i, l, k } : new[] { i, j, k, i, k, l });
        }
    }

    void Planks()
    {
        var still = new BridgePose();
        for (int k = 0; k < bridge.planks; k++)
        {
            if (k == bridge.gone || k == bridge.gone + 1) continue;
            float along = (k + 0.5f) * RopeBridge.PlankEvery, skew = (U(k, 1) - 0.5f) * 0.12f, off = (U(k, 2) - 0.5f) * 0.09f, half = RopeBridge.HalfWide + 0.1f + 0.1f * (U(k, 3) - 0.4f), deep = RopeBridge.PlankDeep * (0.8f + 0.35f * U(k, 4)) * 0.5f, tilt = (U(k, 5) - 0.5f) * 0.05f;
            if (k == bridge.gone + 2) (skew, tilt) = (0.3f, 0.16f);
            float snapped = U(k, 6) < 0.05f ? 0.35f : 1f;
            Box((x, y, z) =>
            {
                float side = off + (x > 0f ? x * snapped : x) * half;
                return bridge.Place(still, along + z * deep + skew * side, side, y * 0.021f + tilt * side + 0.03f * (U(k, 7) - 0.5f));
            }, along, Split, U(k, 8), k * 0.37f);
        }
    }

    void Tube(IReadOnlyList<Vector3> at, System.Func<int, float> along, float thick, float kind, float tone, int around = 6)
    {
        int first = shape.at.Count;
        float run = 0f;
        for (int k = 0; k < at.Count; k++)
        {
            if (k > 0) run += (at[k] - at[k - 1]).magnitude;
            var way = (at[Mathf.Min(k + 1, at.Count - 1)] - at[Mathf.Max(k - 1, 0)]).normalized;
            var side = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var up = Vector3.Cross(side, way);
            for (int c = 0; c <= around; c++)
            {
                float turn = c * 2f * Mathf.PI / around;
                var n = side * Mathf.Cos(turn) + up * Mathf.Sin(turn);
                Corner(at[k] + n * thick, n, along(k), run, c / (float)around, kind, tone);
            }
        }
        for (int k = 0; k + 1 < at.Count; k++)
            for (int c = 0; c < around; c++)
            {
                int i = first + k * (around + 1) + c, j = i + 1, l = i + around + 1, m = l + 1;
                shape.tris.AddRange(new[] { i, j, l, j, m, l });
            }
    }

    void Cable(float side, float up, float thick)
    {
        var at = new List<Vector3>();
        int parts = Mathf.CeilToInt(bridge.length / 0.7f);
        for (int k = 0; k <= parts; k++) at.Add(bridge.Place(new BridgePose(), bridge.length * k / parts, side, up));
        Tube(at, k => bridge.length * k / parts, thick, Laid, 0.5f);
    }

    void Hangers()
    {
        var still = new BridgePose();
        for (int k = 2; k < bridge.planks - 1; k += 4)
            foreach (float side in new[] { -1f, 1f })
            {
                float along = (k + 0.5f) * RopeBridge.PlankEvery;
                if (U(k, 21 + (int)side) < 0.07f) continue;
                Tube(new[] { bridge.Place(still, along, side * RopeBridge.HalfWide * 0.9f, -0.08f), bridge.Place(still, along + 0.06f, side * (RopeBridge.HalfWide + 0.13f), 0.45f), bridge.Place(still, along, side * RopeBridge.RailWide, RopeBridge.RailHigh + 0.02f) }, _ => along, RopeThick * 0.55f, Laid, U(k, 9), 4);
                foreach (float up in new[] { -0.05f, RopeBridge.RailHigh })
                {
                    float at = up < 0f ? side * RopeBridge.HalfWide * 0.86f : side * RopeBridge.RailWide;
                    Tube(new[] { bridge.Place(still, along - 0.045f, at, up), bridge.Place(still, along + 0.045f, at, up) }, _ => along, RopeThick * 1.7f, Laid, 0.2f + 0.5f * U(k, 10), 6);
                }
            }
    }

    void Posts(float along, float outward)
    {
        var still = new BridgePose();
        var way = new Vector3(bridge.way.x, 0f, bridge.way.y) * outward;
        var across = new Vector3(bridge.across.x, 0f, bridge.across.y);
        foreach (float side in new[] { -1f, 1f })
        {
            var foot = bridge.Place(still, along, side * (RopeBridge.RailWide + 0.05f), 0f) + way * 0.12f;
            var bed = new Vector3(foot.x, rock.TopAt(foot.x, foot.z) - 0.4f, foot.z);
            var head = foot + Vector3.up * 1.42f + way * 0.16f + across * (side * 0.04f);
            Tube(new[] { bed, Vector3.Lerp(bed, head, 0.5f) + across * 0.02f, head, head + Vector3.up * 0.01f }, _ => -1f, 0.115f, Barked, U((int)along, 11 + (int)side), 9);
            Tube(new[] { head, head + Vector3.up * 0.035f }, _ => -1f, 0.02f, Barked, 0.9f, 9);
            var stake = foot + way * 2.5f + across * (side * 1.1f);
            stake.y = rock.TopAt(stake.x, stake.z);
            Tube(new[] { bridge.Place(still, along, side * RopeBridge.RailWide, RopeBridge.RailHigh), head - Vector3.up * 0.3f, stake + Vector3.up * 0.16f }, _ => -1f, RopeThick, Laid, 0.5f);
            Tube(new[] { bridge.Place(still, along, side * RopeBridge.HalfWide * 0.86f, -0.05f), bed + Vector3.up * 0.5f, stake + Vector3.up * 0.1f + across * (side * 0.05f) }, _ => -1f, RopeThick * 1.1f, Laid, 0.5f);
            Tube(new[] { stake - Vector3.up * 0.3f, stake + Vector3.up * 0.38f + way * 0.18f }, _ => -1f, 0.07f, Barked, 0.3f, 7);
            for (int turn = 0; turn < 4; turn++)
            {
                float y = RopeBridge.RailHigh + 0.02f + turn * 0.055f;
                var ring = new Vector3[8];
                for (int c = 0; c < 8; c++)
                {
                    float r = c * 2f * Mathf.PI / 7f;
                    ring[c] = Vector3.Lerp(bed, head, (y + foot.y - bed.y) / (head.y - bed.y)) + (across * Mathf.Cos(r) + way * Mathf.Sin(r)) * 0.125f;
                }
                Tube(ring, _ => -1f, RopeThick * 0.8f, Laid, 0.4f + 0.1f * turn, 5);
            }
            for (int k = 0; k < 7; k++)
            {
                float r = k * 0.9f + U(k, 12);
                var at = foot + (across * Mathf.Cos(r) + way * Mathf.Sin(r)) * (0.26f + 0.12f * U(k, 13));
                at.y = rock.TopAt(at.x, at.z) + 0.05f;
                Lump(at, new Vector3(0.17f, 0.12f, 0.14f) * (0.7f + 0.7f * U(k, 14)), k + (int)(side * 10f), Rough, U(k, 15));
            }
            if (side < 0f) Two(Vector3.Lerp(bed, head, 0.66f) + way * 0.13f + across * 0.17f, across, way);
        }
    }

    void Two(Vector3 at, Vector3 across, Vector3 way)
    {
        Box((x, y, z) => at + across * (x * 0.24f) + Vector3.up * (y * 0.16f) + way * (z * 0.018f), -1f, Split, 0.85f, 5f);
        foreach (float side in new[] { -0.1f, 0.1f })
        {
            var man = at + across * side + way * 0.021f;
            Box((x, y, z) => man + across * (x * 0.016f) + Vector3.up * (y * 0.055f - 0.015f) + way * (z * 0.004f), -1f, Ochre, 0.5f, 0f);
            Box((x, y, z) => man + across * (x * 0.028f) + Vector3.up * (y * 0.026f + 0.085f) + way * (z * 0.004f), -1f, Ochre, 0.5f, 0f);
            Box((x, y, z) => man + across * (x * 0.05f) + Vector3.up * (y * 0.011f + 0.02f) + way * (z * 0.004f), -1f, Ochre, 0.5f, 0f);
            foreach (float leg in new[] { -1f, 1f })
                Box((x, y, z) => man + across * (x * 0.011f + leg * (0.022f - y * 0.014f)) + Vector3.up * (y * 0.032f - 0.09f) + way * (z * 0.004f), -1f, Ochre, 0.5f, 0f);
        }
    }

    void Lump(Vector3 at, Vector3 size, int salt, float kind, float tone)
    {
        const int rows = 6, cols = 9;
        int first = shape.at.Count;
        for (int r = 0; r <= rows; r++)
            for (int c = 0; c <= cols; c++)
            {
                float up = Mathf.PI * r / rows, turn = 2f * Mathf.PI * (c % cols) / cols;
                var n = new Vector3(Mathf.Sin(up) * Mathf.Cos(turn), Mathf.Cos(up), Mathf.Sin(up) * Mathf.Sin(turn));
                float lump = 1f + 0.28f * GorgeNoise.At(n.x * 1.3f + salt, n.y * 1.3f, n.z * 1.3f, 17);
                Corner(at + new Vector3(n.x * size.x, n.y * size.y, n.z * size.z) * lump, new Vector3(n.x / size.x, n.y / size.y, n.z / size.z).normalized, -1f, c / (float)cols, r / (float)rows, kind, tone);
            }
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                int i = first + r * (cols + 1) + c, j = i + 1, k = i + cols + 1, l = k + 1;
                shape.tris.AddRange(new[] { i, j, k, j, l, k });
            }
    }

    public Vector3 OnSlab(float u, float v, float over = 0f)
    {
        var side = new Vector3(-slabWay.z, 0f, slabWay.x);
        float bow = 0.1f * GorgeNoise.At(u * 1.7f + 3f, v * 1.9f, 0f, seed + 160) - 0.16f * (u * u + v * v * 0.5f);
        var up = Vector3.up * 0.93f - slabWay * 0.36f;
        return slab + side * (u * SlabWide * 0.5f) + up * ((v + 1f) * SlabHigh * 0.5f + 0.1f) + slabWay * (0.35f + bow + over);
    }

    float Hewn(float u, float v) => 0.03f * GorgeNoise.At(u * 2.6f, v * 2.6f, 5f, seed + 164) + 0.012f * GorgeNoise.At(u * 7f, v * 6f, 2f, seed + 162);

    Vector3 OnPeck(float u, float v) => OnSlab(u, v, Hewn(u, v) + 0.014f);

    void RestingStones()
    {
        var along = new Vector3(-slabWay.z, 0f, slabWay.x);
        for (int k = 0; k < 3; k++)
        {
            var under = slab + slabWay * 1.42f + along * (1.15f * (k - 1) - 0.1f);
            under.y = rock.TopAt(under.x, under.z, slab.y + 1.5f) + 0.02f;
            Lump(under, new Vector3(Mathf.Lerp(0.42f, 0.8f, Mathf.Abs(along.x)), Shelf, Mathf.Lerp(0.42f, 0.8f, Mathf.Abs(along.z))), 80 + k, Rough, 0.12f);
        }
    }

    void Slab(GorgeLine line)
    {
        const int across = 26, tall = 18;
        int first = shape.at.Count;
        Vector3 Edge(float u, float v)
        {
            float r = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)), round = 1f - 0.1f * u * u * v * v + 0.11f * GorgeNoise.At(u * 1.9f, v * 1.9f, 4f, seed + 161) + 0.05f * GorgeNoise.Block(u * 6f, v * 5f, 1f, 1f, 0.2f, seed + 163);
            return OnSlab(u * round, v * round, r > 0.999f ? -0.55f : (r > 0.95f ? -0.03f : 0f) + Hewn(u, v));
        }
        for (int j = 0; j <= tall; j++)
            for (int i = 0; i <= across; i++)
            {
                float u = 2f * i / across - 1f, v = 2f * j / tall - 1f;
                var n = Vector3.Cross(Edge(u + 0.03f, v) - Edge(u - 0.03f, v), Edge(u, v + 0.03f) - Edge(u, v - 0.03f)).normalized;
                if (Vector3.Dot(n, slabWay) < 0f) n = -n;
                Corner(Edge(u, v), n, -1f, u * SlabWide * 0.5f, v * SlabHigh * 0.5f, Rough, 0.72f);
            }
        for (int j = 0; j < tall; j++)
            for (int i = 0; i < across; i++)
            {
                int k = first + j * (across + 1) + i;
                shape.tris.AddRange(new[] { k, k + 1, k + across + 1, k + 1, k + across + 2, k + across + 1 });
            }
        Peck(0f, 0f, 0.05f, 0, true);
        int n0 = 1;
        foreach (var (toward, wide) in line.given.neighbours)
        {
            var p = toward / MapReaches;
            if (p.magnitude > 1f) continue;
            float u = p.x * SlabHigh / SlabWide * 1.45f, v = p.y * 0.93f;
            if (u * u + v * v * 1.25f > 0.72f) continue;
            Peck(u, v, Mathf.Clamp(wide / 11000f, 0.016f, 0.075f), n0++, false);
        }
        RestingStones();
        for (int k = 0; k < 5; k++)
        {
            float turn = -0.9f + 0.42f * k + 0.2f * U(k, 31);
            var side = new Vector3(-slabWay.z, 0f, slabWay.x);
            var at = slab + slabWay * (1.25f + 0.35f * U(k, 32)) + side * (turn * 1.5f);
            at.y = rock.TopAt(at.x, at.z, slab.y + 1.5f) + Shelf * 0.8f;
            Little(at, (slabWay * -1f + side * (U(k, 33) - 0.5f) * 1.2f).normalized, 0.17f + 0.08f * U(k, 34), U(k, 35));
        }
        var hearth = slab + slabWay * 3.6f + new Vector3(-slabWay.z, 0f, slabWay.x) * 2.2f;
        for (int k = 0; k < 9; k++)
        {
            float turn = k * 2f * Mathf.PI / 9f;
            var at = hearth + new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * 0.46f;
            at.y = rock.TopAt(at.x, at.z, slab.y + 1.5f) + 0.05f;
            Lump(at, new Vector3(0.15f, 0.11f, 0.13f) * (0.8f + 0.5f * U(k, 36)), 40 + k, Rough, 0.3f * U(k, 37));
        }
        hearth.y = rock.TopAt(hearth.x, hearth.z, slab.y + 1.5f);
        Lump(hearth, new Vector3(0.4f, 0.05f, 0.4f), 61, Burnt, 0.2f);
        for (int k = 0; k < 5; k++)
        {
            float turn = k * 1.31f;
            var way = new Vector3(Mathf.Cos(turn), 0.16f, Mathf.Sin(turn));
            Tube(new[] { hearth + Vector3.up * 0.07f - way * 0.05f, hearth + Vector3.up * 0.07f + way * (0.24f + 0.1f * U(k, 38)) }, _ => -1f, 0.024f, Burnt, 0.6f * U(k, 39), 5);
        }
    }

    void Peck(float u, float v, float round, int salt, bool ringed)
    {
        const int around = 14;
        float x = 2f / SlabWide, y = 2f / SlabHigh;
        int middle = Corner(OnPeck(u, v), slabWay, -1f, u * 9f, v * 9f, Pecked, 1f), first = middle + 1;
        for (int c = 0; c < around; c++)
        {
            float turn = c * 2f * Mathf.PI / around, r = round * (1f + 0.22f * GorgeNoise.At(Mathf.Cos(turn) * 1.5f + salt, Mathf.Sin(turn) * 1.5f, 1f, 19));
            Corner(OnPeck(u + Mathf.Cos(turn) * r * x, v + Mathf.Sin(turn) * r * y), slabWay, -1f, u * 9f + Mathf.Cos(turn), v * 9f + Mathf.Sin(turn), Pecked, 0.6f);
        }
        for (int c = 0; c < around; c++) shape.tris.AddRange(new[] { middle, first + c, first + (c + 1) % around });
        if (!ringed) return;
        for (int ring = 0; ring < 2; ring++)
        {
            float inner = 0.11f + 0.075f * ring, outer = inner + 0.024f;
            int from = shape.at.Count;
            for (int c = 0; c <= 36; c++)
            {
                float turn = c * 2f * Mathf.PI / 36f, wild = 0.012f * GorgeNoise.At(Mathf.Cos(turn) * 3f, Mathf.Sin(turn) * 3f, ring, 23);
                foreach (float r in new[] { inner + wild, outer + wild }) Corner(OnPeck(u + Mathf.Cos(turn) * r * x, v + Mathf.Sin(turn) * r * y), slabWay, -1f, turn * 4f, r * 30f, Pecked, 0.8f);
            }
            for (int c = 0; c < 36; c++) shape.tris.AddRange(new[] { from + 2 * c, from + 2 * c + 1, from + 2 * c + 2, from + 2 * c + 1, from + 2 * c + 3, from + 2 * c + 2 });
        }
    }

    void Little(Vector3 foot, Vector3 way, float half, float tone)
    {
        const int parts = 8, ribs = 6;
        var side = Vector3.Cross(Vector3.up, way);
        int first = shape.at.Count;
        for (int skin = 0; skin < 2; skin++)
            for (int k = 0; k <= parts; k++)
                for (int r = 0; r <= ribs; r++)
                {
                    float t = 2f * k / parts - 1f, wide = half * 0.36f * (1f - t * t * t * t) + 0.004f, turn = Mathf.PI * r / ribs, thin = skin == 0 ? 1f : 0.76f;
                    float x = Mathf.Cos(turn) * wide * thin, y = -Mathf.Sin(turn) * half * 0.34f * thin * (1f - 0.35f * t * t) + half * 0.18f * t * t * (skin == 0 ? 1f : 0.97f);
                    var n = (side * Mathf.Cos(turn) - Vector3.up * Mathf.Sin(turn)) * (skin == 0 ? 1f : -1f);
                    Corner(foot + Vector3.up * (half * 0.35f + y) + way * (t * half) + side * x, n, -1f, t * half, r * 0.03f, Carved, tone);
                }
        for (int skin = 0; skin < 2; skin++)
            for (int k = 0; k < parts; k++)
                for (int r = 0; r < ribs; r++)
                {
                    int i = first + skin * (parts + 1) * (ribs + 1) + k * (ribs + 1) + r;
                    shape.tris.AddRange(new[] { i, i + 1, i + ribs + 1, i + 1, i + ribs + 2, i + ribs + 1 });
                }
        Tube(new[] { foot + Vector3.up * (half * 0.1f), foot + Vector3.up * (half * 1.25f) }, _ => -1f, half * 0.035f, Carved, tone, 5);
    }
}
