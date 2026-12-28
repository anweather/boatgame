// The mountain as the sea bench draws it for one eye (brief 312, tools/peak-bench): its ground fine near the eye and coarse far off, the wood, the way with its steps and cords, the lift, the falls, the nets, the harbour and people for size, in the form E1625's LandDrawn writes. Stand-ins: the ground's shading is the bench's, houses and people are plain shapes.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public sealed class PeakDrawn
{
    public const float Side = 6144f;
    const int Cells = 1024, Bed = 512;
    const float Ground = 0f, Leaf = 1f, Plain = 2f, Falling = 3f;

    readonly Vector2 centre, flat;
    readonly Vector3 eye;
    readonly float yaw, pitch;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();
    readonly CloudPeakWay way = CloudPeakWay.Made;

    static readonly Color Wood = new Color(0.5f, 0.46f, 0.4f).linear, Rope = new Color(0.62f, 0.52f, 0.36f).linear, Cloth = new Color(0.86f, 0.82f, 0.72f).linear, Blue = new Color(0.1f, 0.2f, 0.5f).linear, Thatch = new Color(0.42f, 0.36f, 0.26f).linear;

    public PeakDrawn(Vector2 centre, Vector3 eye, float yaw, float pitch)
    {
        this.centre = centre;
        this.eye = eye;
        this.yaw = yaw;
        this.pitch = pitch;
        flat = new Vector2(eye.x, eye.z);
        Grounds();
        bool far = flat.magnitude > 5200f;
        if (far) return;
        Falls();
        Grows();
        Way();
        Lift();
        Landings();
        Nets();
        Harbour();
    }

    int Vertex(Vector3 p, Vector3 n, float a, float kind)
    {
        int at = vertices.Count / 8;
        foreach (float f in new[] { p.x + centre.x, p.y, p.z + centre.y, n.x, n.y, n.z, a, kind }) vertices.Add(f);
        return at;
    }

    void Face(int a, int b, int c)
    {
        triangles.Add((uint)a);
        triangles.Add((uint)b);
        triangles.Add((uint)c);
    }

    static float Packed(Color c)
    {
        int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    public static float Woods(Vector2 p, float h)
    {
        float slope = CloudPeakGround.Slope(p, 10f);
        return CloudPeakGround.Eased(3f, 14f, h) * (1f - CloudPeakGround.Eased(1500f, 1800f, h + 90f * CloudPeakGround.Rough(p, 160f, 2, 41))) * (1f - CloudPeakGround.Eased(1.8f, 2.7f, slope + 0.3f * CloudPeakGround.Rough(p, 60f, 2, 42)));
    }

    float Drawn(Vector2 p, float step)
    {
        float h = way.Ground(p), off = way.Off(p, out _), rough = CloudPeakGround.Eased(1.4f, 6f, off);
        if (h < 0f) return h;
        float slope = CloudPeakGround.Slope(p, 8f), stony = CloudPeakGround.Eased(0.8f, 1.7f, slope);
        h += rough * stony * (step < 4f ? 2.2f : 5f) * CloudPeakGround.Rough(p, step < 4f ? 9f : 44f, 3, 21) * CloudPeakGround.Eased(4f, 30f, h);
        if (step < 1f) h += rough * 0.09f * CloudPeakGround.Rough(p, 1.6f, 2, 23);
        if (step > 4f) h += rough * Woods(p, h) * (9f + 5f * CloudPeakGround.Noise(p / 17f, 25) + 3f * CloudPeakGround.Noise(p / 7f, 26));
        return h;
    }

    void Grounds()
    {
        float most = Side * 0.5f - 24f;
        bool far = flat.magnitude > 5200f;
        var rings = far ? new[] { (0f, 1e6f, 10f, 0f) } : new[] { (0f, 22f, 0.3f, 0f), (21.5f, 90f, 1.2f, 0.03f), (88f, 520f, 4f, 0.2f), (514f, 1e6f, 12f, 1f) };
        foreach (var (from, to, step, under) in rings)
        {
            int i0 = Mathf.CeilToInt(Mathf.Max(-most, flat.x - to) / step), i1 = Mathf.FloorToInt(Mathf.Min(most, flat.x + to) / step), j0 = Mathf.CeilToInt(Mathf.Max(-most, flat.y - to) / step), j1 = Mathf.FloorToInt(Mathf.Min(most, flat.y + to) / step);
            if (i1 <= i0 || j1 <= j0) continue;
            int wide = i1 - i0 + 1, deep = j1 - j0 + 1;
            var h = new float[wide * deep];
            Parallel.For(0, deep, j =>
            {
                for (int i = 0; i < wide; i++) h[j * wide + i] = Drawn(new Vector2((i0 + i) * step, (j0 + j) * step), step) - under;
            });
            var index = new int[wide * deep];
            Array.Fill(index, -1);
            int At(int i, int j)
            {
                int k = j * wide + i;
                if (index[k] >= 0) return index[k];
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, wide - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, deep - 1);
                var n = new Vector3(-(h[j * wide + r] - h[j * wide + l]) / ((r - l) * step), 1f, -(h[u * wide + i] - h[d * wide + i]) / ((u - d) * step)).normalized;
                return index[k] = Vertex(new Vector3((i0 + i) * step, h[k], (j0 + j) * step), n, 0f, Ground);
            }
            for (int j = 0; j < deep - 1; j++)
                for (int i = 0; i < wide - 1; i++)
                {
                    int k = j * wide + i;
                    if (Mathf.Max(Mathf.Max(h[k], h[k + 1]), Mathf.Max(h[k + wide], h[k + wide + 1])) < -14f) continue;
                    float off = (new Vector2((i0 + i + 0.5f) * step, (j0 + j + 0.5f) * step) - flat).magnitude;
                    if (off < from || off > to) continue;
                    int a = At(i, j), b = At(i + 1, j), c = At(i, j + 1), e = At(i + 1, j + 1);
                    if (Mathf.Abs(h[k] - h[k + wide + 1]) < Mathf.Abs(h[k + 1] - h[k + wide]))
                    {
                        Face(a, e, b);
                        Face(a, c, e);
                    }
                    else
                    {
                        Face(a, c, b);
                        Face(b, c, e);
                    }
                }
        }
    }

    void Put(Solid s, Vector3 foot, float high, float turn, Color tint)
    {
        float c = Mathf.Cos(turn), n = Mathf.Sin(turn);
        int first = vertices.Count / 8;
        for (int k = 0; k < s.at.Length; k++)
        {
            var v = s.at[k];
            var m = s.normal[k];
            var col = s.colour[k];
            Vertex(foot + new Vector3(v.x * c + v.z * n, v.y, v.z * c - v.x * n) * high, new Vector3(m.x * c + m.z * n, m.y, m.z * c - m.x * n), Packed(new Color(col.r * tint.r, col.g * tint.g, col.b * tint.b)), s.leaf[k] ? Leaf : Plain);
        }
        foreach (int t in s.tris) triangles.Add((uint)(first + t));
    }

    void Grows()
    {
        const float Apart = 6.2f, Under = 1.7f;
        const float reach = 620f;
        int n = Mathf.CeilToInt(reach / Apart), ei = Mathf.RoundToInt(flat.x / Apart), ej = Mathf.RoundToInt(flat.y / Apart);
        for (int j = ej - n; j <= ej + n; j++)
            for (int i = ei - n; i <= ei + n; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1000 + k);
                var p = new Vector2(i + 0.8f * U(0), j + 0.8f * U(1)) * Apart;
                float off = (p - flat).magnitude, h = way.Ground(p), wayOff = way.Off(p, out _);
                if (off > reach || off < 2.4f || wayOff < 2.9f || h < 4f || InTheHarbour(p)) continue;
                float lift = LiftOff(p);
                if (lift < (h > 700f ? 46f : 9f) && (h < 790f || h > 1480f && h < 1540f || h > 2200f) || lift < 9f || U(2) > Woods(p, h) * 0.9f) continue;
                float moss = CloudPeakGround.Eased(1000f, 1300f, h);
                var plant = moss > 0.5f ? (U(3) < 0.55f ? Plant.Dome : Plant.Spreading) : U(3) < 0.5f ? Plant.Broadleaf : U(3) < 0.72f ? Plant.Dome : U(3) < 0.88f ? Plant.Tiers : Plant.Spreading;
                float high = (plant == Plant.Broadleaf ? Mathf.Lerp(13f, 24f, U(4)) : Mathf.Lerp(7f, 13f, U(4))) * Mathf.Lerp(1f, 0.42f, moss), tone = 0.75f + 0.5f * U(5);
                var tint = Color.Lerp(plant == Plant.Broadleaf ? new Color(3.4f, 3.5f, 2.6f) : new Color(1.7f, 1.8f, 1.4f), new Color(2.6f, 2.4f, 1.3f), moss) * tone;
                Put(Shapes.Of(plant, plant is Plant.Tiers or Plant.Spreading ? (U(6) < 0.6f ? 0 : 1) : 0, off < 45f ? 0 : off < 170f ? 1 : 2), new Vector3(p.x, h - 0.5f, p.y), high, U(7) * 6.283f, tint);
            }
        int m = Mathf.CeilToInt(46f / Under);
        ei = Mathf.RoundToInt(flat.x / Under);
        ej = Mathf.RoundToInt(flat.y / Under);
        for (int j = ej - m; j <= ej + m; j++)
            for (int i = ei - m; i <= ei + m; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1100 + k);
                var p = new Vector2(i + 0.9f * U(0), j + 0.9f * U(1)) * Under;
                float off = (p - flat).magnitude, h = way.Ground(p);
                if (off < 1.6f || off > 46f || way.Off(p, out _) < 1.7f || h < 4f || InTheHarbour(p)) continue;
                float wood = Woods(p, h);
                if (U(2) > 0.12f * (h < 2000f ? 1f : 0.4f) + 0.6f * wood) continue;
                var plant = wood > 0.3f && U(3) < 0.7f ? Plant.Fern : U(3) < 0.85f ? Plant.Tuft : Plant.Bush;
                float high = plant == Plant.Fern ? 0.45f + 0.8f * U(4) : 0.35f + 0.5f * U(4);
                Put(Shapes.Of(plant, 0, off < 18f ? 0 : 1), new Vector3(p.x, h - 0.06f, p.y), high, U(6) * 6.283f, new Color(1.7f, 1.8f, 1.35f) * (0.75f + 0.5f * U(7)));
            }
    }

    void Box(Vector3 middle, Vector3 along, Vector3 up, Vector3 across, Color colour)
    {
        float packed = Packed(colour);
        void Side(Vector3 n, Vector3 a, Vector3 b)
        {
            var way = n.normalized;
            int first = Vertex(middle + n - a - b, way, packed, Plain);
            Vertex(middle + n + a - b, way, packed, Plain);
            Vertex(middle + n + a + b, way, packed, Plain);
            Vertex(middle + n - a + b, way, packed, Plain);
            Face(first, first + 1, first + 2);
            Face(first, first + 2, first + 3);
        }
        Side(along, up, across);
        Side(-along, up, across);
        Side(up, along, across);
        Side(-up, along, across);
        Side(across, along, up);
        Side(-across, along, up);
    }

    void Beam(Vector3 from, Vector3 to, float thick, Color colour)
    {
        var along = (to - from) * 0.5f;
        var middle = from + along;
        float least = (middle - eye).magnitude;
        int cuts = along.magnitude > 60f ? 24 : 1;
        if (cuts > 1)
        {
            for (int k = 0; k < cuts; k++) Beam(Vector3.Lerp(from, to, k / (float)cuts), Vector3.Lerp(from, to, (k + 1f) / cuts), thick, colour);
            return;
        }
        thick = Mathf.Max(thick, least * 0.0007f) * 0.5f;
        var way2 = along.normalized;
        var side = Vector3.Cross(Mathf.Abs(way2.y) > 0.95f ? Vector3.right : Vector3.up, way2).normalized;
        Box(middle, along, Vector3.Cross(way2, side) * thick, side * thick, colour);
    }

    void Hung(Vector3 a, Vector3 b, float sag, float thick, Color colour)
    {
        const int Cuts = 8;
        var last = a;
        for (int k = 1; k <= Cuts; k++)
        {
            float t = k / (float)Cuts;
            var p = Vector3.Lerp(a, b, t) - Vector3.up * (4f * sag * t * (1f - t));
            Beam(last, p, thick, colour);
            last = p;
        }
    }

    void Way()
    {
        for (int i = 0; i + 1 < way.line.Count; i++)
        {
            Vector3 a = way.line[i], b = way.line[i + 1];
            float off = (a - eye).magnitude;
            if (off > 260f) continue;
            var d = b - a;
            var on = new Vector3(d.x, 0f, d.z).normalized;
            var side = new Vector3(on.z, 0f, -on.x);
            int steps = off < 70f ? 7 : 3;
            for (int k = 0; k < steps; k++)
            {
                var at = Vector3.Lerp(a, b, (k + 0.5f) / steps);
                float u = Shaping.Unit(i, k, 77);
                Box(at + Vector3.up * 0.02f, on * (off < 70f ? 0.16f : 0.3f), Vector3.up * 0.1f, side * (1.05f + 0.15f * u), new Color(0.42f, 0.37f, 0.29f) * (0.7f + 0.5f * u));
            }
            if (way.stages[i] < CloudPeakWay.Stage.GreyHour || i % 2 != 0) continue;
            var post = a + side * 1.35f;
            post.y = way.Ground(new Vector2(post.x, post.z)) - 0.2f;
            Beam(post, post + Vector3.up * 1.5f, 0.11f, Wood * 0.7f);
            if (i + 2 >= way.line.Count) continue;
            Vector3 c = way.line[i + 2], e = way.line[Mathf.Min(i + 3, way.line.Count - 1)] - c;
            var on2 = new Vector3(e.x, 0f, e.z).normalized;
            var next = c + new Vector3(on2.z, 0f, -on2.x) * 1.35f;
            next.y = way.Ground(new Vector2(next.x, next.z)) - 0.2f;
            Hung(post + Vector3.up * 1.3f, next + Vector3.up * 1.3f, 0.22f, 0.035f, Rope);
            if (i % 8 == 0) Box(post + Vector3.up * 1.05f, Vector3.right * 0.05f, Vector3.up * 0.14f, Vector3.forward * 0.05f, Blue);
        }
    }

    public static Vector3 LiftFoot(int pitch) => LiftAt(CloudPeakGround.LedgeHeights[pitch], 6f);

    public static Vector3 LiftHead(int pitch) => LiftAt(CloudPeakGround.LedgeHeights[pitch + 1], -7f) + Vector3.up * 5f;

    static Vector3 LiftAt(float height, float outward)
    {
        var way = CloudPeakGround.Compass(CloudPeakGround.LiftBearing);
        float r = (height < 10f ? CloudPeakGround.ShelfInner : CloudPeakGround.RadiusAt(CloudPeakGround.LiftBearing, height - 1.5f)) + outward;
        return new Vector3(way.x * r, height, way.y * r);
    }

    static float LiftOff(Vector2 p)
    {
        var way = CloudPeakGround.Compass(CloudPeakGround.LiftBearing);
        return Vector2.Dot(p, way) < 0f ? 999f : Mathf.Abs(p.x * way.y - p.y * way.x);
    }

    void Lift()
    {
        var out2 = CloudPeakGround.Compass(CloudPeakGround.LiftBearing);
        Vector3 out3 = new(out2.x, 0f, out2.y), side = new(out2.y, 0f, -out2.x);
        for (int k = 0; k < 3; k++)
        {
            Vector3 foot = LiftFoot(k) + out3 * 10f + Vector3.up * 1.5f, head = LiftHead(k) + out3 * 14f;
            foreach (float s in new[] { -2.4f, 2.4f })
            {
                Beam(foot + side * s, head + side * s, 0.09f, Rope);
                Beam(foot + side * s * 1.35f, head + side * s * 1.35f, 0.05f, Rope);
                Beam(head + side * s - out3 * 16f, head + side * s + out3 * 1.5f, 0.5f, Wood);
                Beam(head + side * s - out3 * 15f - Vector3.up * 5f, head + side * s - out3 * 3f, 0.35f, Wood);
            }
            Beam(head - side * 3.6f, head + side * 3.6f, 0.4f, Wood);
            float up = k == 2 ? 0.62f : 0.35f;
            Basket(Vector3.Lerp(foot, head, up) + side * 2.4f, out3, side);
            var barrel = Vector3.Lerp(foot, head, 1f - up) - side * 2.4f;
            Turned(barrel - Vector3.up * 2.4f, new[] { (0f, 0.42f), (0.55f, 0.56f), (1.1f, 0.42f), (1.1f, 0.02f) }, Wood * 0.8f);
        }
    }

    void Landings()
    {
        var out2 = CloudPeakGround.Compass(CloudPeakGround.LiftBearing);
        Vector3 out3 = new(out2.x, 0f, out2.y), side = new(out2.y, 0f, -out2.x);
        for (int k = 1; k < 3; k++)
        {
            var at = LiftFoot(k) - out3 * 13f;
            at.y = CloudPeakGround.LedgeHeights[k];
            Turned(at - side * 9f, new[] { (-0.3f, 2.1f), (1.9f, 2.2f), (1.9f, 2f), (1.72f, 1.95f), (1.72f, 0.02f) }, Wood * 0.7f);
            House(at - side * 19f - out3 * 2f, Quaternion.Euler(0f, CloudPeakGround.LiftBearing, 0f), 2.6f, 3.4f);
            for (int s = 0; s < 14; s++) Box(at + out3 * (s * 0.62f + 0.5f) + Vector3.up * 0.08f, out3 * 0.29f, Vector3.up * 0.07f, side * 4.2f, Wood * (0.7f + 0.3f * Shaping.Unit(s, k, 88)));
            var hub = at + out3 * 5f + Vector3.up * 3.6f + side * 0f;
            for (int s = 0; s < 16; s++)
            {
                float a = s * Mathf.PI / 8f, b = a + Mathf.PI / 8f;
                Vector3 On(float x) => hub + (side * Mathf.Cos(x) + Vector3.up * Mathf.Sin(x)) * 2.3f;
                Beam(On(a), On(b), 0.26f, Wood * 0.9f);
                if (s % 2 == 0) Beam(hub, On(a), 0.13f, Wood * 0.7f);
            }
            foreach (float s in new[] { -2.7f, 2.7f }) Beam(at + out3 * 5f + side * s, hub + side * s * 0.1f, 0.28f, Wood * 0.6f);
            for (int s = 0; s < 3; s++) Person(at + side * (3.4f - 3.1f * s) + out3 * (2f + 2.2f * s) + Vector3.up * 0.12f, s + k);
        }
    }

    void Basket(Vector3 hook, Vector3 out3, Vector3 side)
    {
        var floor = hook - Vector3.up * 3f;
        if ((floor - eye).magnitude < 2.5f) return;
        Box(floor, out3 * 0.8f, Vector3.up * 0.06f, side * 0.8f, Wood);
        foreach (float a in new[] { -1f, 1f })
        {
            Box(floor + out3 * 0.8f * a + Vector3.up * 0.55f, out3 * 0.05f, Vector3.up * 0.5f, side * 0.8f, Thatch);
            Box(floor + side * 0.8f * a + Vector3.up * 0.55f, side * 0.05f, Vector3.up * 0.5f, out3 * 0.8f, Thatch);
            foreach (float b in new[] { -1f, 1f }) Beam(floor + out3 * 0.8f * a + side * 0.8f * b, hook, 0.05f, Rope);
        }
        Person(floor + side * 0.3f, 0);
        Person(floor - side * 0.35f + out3 * 0.2f, 1);
    }

    void Nets()
    {
        for (int i = 20; i + 6 < way.line.Count; i += 11)
        {
            var a = way.line[i];
            if (a.y < 1790f || a.y > 2080f || (a - eye).magnitude > 420f) continue;
            var d = way.line[i + 5] - a;
            var out2 = new Vector2(a.x, a.z).normalized;
            Vector3 along = new Vector3(d.x, 0f, d.z).normalized, foot = a + new Vector3(out2.x, 0f, out2.y) * 9f;
            foot.y = way.Ground(new Vector2(foot.x, foot.z)) - 0.5f;
            var other = foot + along * 14f;
            other.y = way.Ground(new Vector2(other.x, other.z)) - 0.5f;
            Vector3 topA = foot + Vector3.up * 12f, topB = other + Vector3.up * 12f;
            Beam(foot, topA, 0.2f, Wood * 0.8f);
            Beam(other, topB, 0.2f, Wood * 0.8f);
            for (int k = 0; k <= 26; k++) Hung(Vector3.Lerp(foot, topA, 0.2f + 0.78f * k / 26f), Vector3.Lerp(other, topB, 0.2f + 0.78f * k / 26f), 0.35f, 0.012f, Cloth * 0.8f);
            for (int k = 1; k < 34; k++) Beam(Vector3.Lerp(foot, other, k / 34f) + Vector3.up * 2.2f, Vector3.Lerp(topA, topB, k / 34f) - Vector3.up * 0.6f, 0.012f, Cloth * 0.8f);
            Hung(foot + Vector3.up * 2f, other + Vector3.up * 1.7f, 0.1f, 0.16f, Thatch);
        }
    }

    static bool InTheHarbour(Vector2 p)
    {
        float off = LiftOff(p), r = p.magnitude;
        return off < 95f && r > CloudPeakGround.ShelfInner + 4f;
    }

    void Falls()
    {
        foreach (var (bearing, from, wide) in new[] { (318f, 2050f, 9f), (301f, 1700f, 13f), (337.5f, 1240f, 5f), (292f, 1100f, 7f), (326f, 900f, 4f) })
        {
            var way2 = CloudPeakGround.Compass(bearing);
            Vector3 side = new(way2.y, 0f, -way2.x), out3 = new(way2.x, 0f, way2.y);
            int before = -1;
            for (float h = from; h > 6f; h -= 8f)
            {
                float r = CloudPeakGround.RadiusAt(bearing, h) + 9f, t = (from - h) / from, w = wide * (0.5f + 1.3f * t) * (0.75f + 0.6f * Shaping.Noise(h / 60f, bearing, 603));
                int first = vertices.Count / 8;
                for (int i = 0; i <= 4; i++)
                {
                    float u = i / 4f - 0.5f;
                    Vertex(new Vector3(way2.x * r, h, way2.y * r) + side * (u * w + 16f * Shaping.Noise(h / 210f, bearing, 601) + 3f * Shaping.Noise(h / 40f, bearing, 602)), (out3 + Vector3.up * 0.3f).normalized, 0.98f * Mathf.Abs(2f * u), Falling);
                }
                if (before >= 0)
                    for (int i = 0; i < 4; i++)
                    {
                        Face(before + i, first + i, before + i + 1);
                        Face(before + i + 1, first + i, first + i + 1);
                    }
                before = first;
            }
        }
    }

    void Harbour()
    {
        var out2 = CloudPeakGround.Compass(CloudPeakGround.LiftBearing);
        Vector3 out3 = new(out2.x, 0f, out2.y), side = new(out2.y, 0f, -out2.x), quay = out3 * (CloudPeakGround.BayShore + 4f) + Vector3.up * 1.5f;
        if ((quay - eye).magnitude > 4200f) return;
        for (int k = 0; k < 26; k++) Box(quay + out3 * (k * 1.6f - 16f), out3 * 0.76f, Vector3.up * 0.08f, side * 2.6f, Wood * (0.65f + 0.35f * Shaping.Unit(k, 3, 81)));
        for (int k = 0; k < 7; k++)
            foreach (float s in new[] { -2.3f, 2.3f }) Beam(quay + out3 * (k * 6f - 14f) + side * s - Vector3.up * 6f, quay + out3 * (k * 6f - 14f) + side * s + Vector3.up * 0.9f, 0.3f, Wood * 0.6f);
        for (int k = 0; k < 9; k++)
        {
            float u = Shaping.Unit(k, 5, 82), along = (k - 4f) * 17f + 6f * u, r = 1405f + 30f * Shaping.Unit(k, 6, 82) - (k % 2) * 26f;
            if (Mathf.Abs(along) < 7f) along += 12f;
            var at = out3 * r + side * along;
            at.y = Mathf.Max(way.Ground(new Vector2(at.x, at.z)), 1.5f);
            House(at, Quaternion.Euler(0f, CloudPeakGround.LiftBearing + 40f * (u - 0.5f), 0f), 3.2f + u, 4.4f + 2f * u);
        }
        foreach (var (along, off, turn) in new[] { (5f, 8f, 8f), (-6f, 14f, 170f), (9f, 30f, 40f) }) Boat(quay + side * along + out3 * off, turn);
        for (int k = 0; k < 6; k++) Person(quay + out3 * (-12f + 5.3f * k) + side * (1.6f - 3f * Shaping.Unit(k, 9, 82)) + Vector3.up * 0.08f, k);
    }

    void House(Vector3 at, Quaternion turn, float wide, float deep)
    {
        Vector3 r = turn * Vector3.right, f = turn * Vector3.forward;
        foreach (float a in new[] { -1f, 1f })
            foreach (float b in new[] { -1f, 1f }) Beam(at + r * wide * a * 0.9f + f * deep * b * 0.9f - Vector3.up * 1.5f, at + r * wide * a * 0.9f + f * deep * b * 0.9f + Vector3.up * 2.2f, 0.3f, Wood * 0.6f);
        Box(at + Vector3.up * 2.4f, r * wide, Vector3.up * 1.3f, f * deep, Wood * 0.75f);
        Box(at + Vector3.up * 2.3f + f * (deep + 0.02f), r * 0.6f, Vector3.up * 1f, f * 0.03f, Wood * 0.12f);
        foreach (float a in new[] { -1f, 1f })
        {
            var slope = (r * a * wide * 1.3f - Vector3.up * 2.6f) * 0.5f;
            Box(at + Vector3.up * 6.1f + slope, slope, Vector3.Cross(slope.normalized, f) * 0.18f, f * deep * 1.2f, Thatch * 0.8f);
        }
    }

    void Boat(Vector3 at, float turn)
    {
        at.y = 0.25f;
        var q = Quaternion.Euler(0f, CloudPeakGround.LiftBearing + turn, 0f);
        Vector3 f = q * Vector3.forward, r = q * Vector3.right;
        for (int k = -4; k <= 4; k++)
        {
            float w = 0.95f * Mathf.Sqrt(1f - k * k / 22f);
            foreach (float s in new[] { -1f, 1f }) Box(at + f * k * 0.75f + r * w * s + Vector3.up * (0.1f + 0.02f * k * k), f * 0.4f, Vector3.up * 0.42f, r * 0.06f, Wood * 0.6f);
            Box(at + f * k * 0.75f - Vector3.up * 0.12f, f * 0.4f, Vector3.up * 0.05f, r * w, Wood * 0.5f);
        }
        Beam(at, at + Vector3.up * 6.2f, 0.14f, Wood);
        Beam(at + Vector3.up * 5.6f - r * 0.2f + f * 1.6f, at + Vector3.up * 5.6f - f * 1.8f, 0.3f, Cloth);
    }

    void Turned(Vector3 at, (float up, float round)[] rings, Color colour)
    {
        const int Round = 10;
        int before = -1;
        foreach (var (up, round) in rings)
        {
            int first = vertices.Count / 8;
            for (int k = 0; k <= Round; k++)
            {
                float a = k * 2f * Mathf.PI / Round;
                var way2 = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a) * 0.75f);
                Vertex(at + way2 * round + Vector3.up * up, way2.normalized, Packed(colour), Plain);
            }
            if (before >= 0)
                for (int k = 0; k < Round; k++)
                {
                    Face(before + k, first + k, before + k + 1);
                    Face(before + k + 1, first + k, first + k + 1);
                }
            before = first;
        }
    }

    void Person(Vector3 at, int which)
    {
        if ((at - eye).magnitude < 1.2f) return;
        Color skin = new Color(0.5f, 0.32f, 0.21f).linear, cloth = which % 3 == 1 ? Blue : Cloth * (0.7f + 0.1f * (which % 3));
        Turned(at, new[] { (0f, 0.2f), (0.55f, 0.24f), (0.95f, 0.19f), (1.35f, 0.24f), (1.47f, 0.08f) }, cloth);
        Turned(at, new[] { (1.44f, 0.06f), (1.55f, 0.1f), (1.67f, 0.1f), (1.75f, 0.03f) }, skin);
        Turned(at, new[] { (1.62f, 0.14f), (1.7f, 0.12f), (1.78f, 0.02f) }, new Color(0.05f, 0.04f, 0.03f));
    }

    public void Write(string folder)
    {
        Directory.CreateDirectory(folder);
        Raw(Path.Combine(folder, "land-vertices.bin"), vertices.ToArray());
        var bytes = new byte[triangles.Count * 4];
        Buffer.BlockCopy(triangles.ToArray(), 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), bytes);
        Pictures(folder);
        var beds = new float[Bed * Bed];
        float cell = Side / Bed;
        Parallel.For(0, Bed, j =>
        {
            for (int i = 0; i < Bed; i++) beds[j * Bed + i] = CloudPeakGround.Natural(new Vector2((i + 0.5f) * cell - Side * 0.5f, (j + 0.5f) * cell - Side * 0.5f));
        });
        var (cells, ways) = ShoreField.Make(beds, Bed, cell, true);
        Raw(Path.Combine(folder, "bed.f32"), Laid(cells));
        Raw(Path.Combine(folder, "ways.f32"), Laid(ways));
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {triangles.Count}, \"cells\": {Cells}, \"mips\": 5, \"bed\": {Bed}, \"top\": 2650, \"corner\": [{N(centre.x - Side * 0.5f)}, {N(centre.y - Side * 0.5f)}], \"side\": {N(Side)}, \"x\": {N(centre.x + eye.x)}, \"z\": {N(centre.y + eye.z)}, \"eye\": {N(eye.y)}, \"yaw\": {N(yaw)}, \"pitch\": {N(pitch)}, \"stone\": [0.4, 0.345, 0.25, 0.14], \"stoneDark\": [0.17, 0.155, 0.135, 1], \"fire\": [0, 0, 0, 0] }}\n");
    }

    void Pictures(string folder)
    {
        var soft = new float[Cells * Cells * 4];
        var cover = new float[Cells * Cells * 4];
        Parallel.For(0, Cells, j =>
        {
            for (int i = 0; i < Cells; i++)
            {
                var p = new Vector2((i + 0.5f) / Cells - 0.5f, (j + 0.5f) / Cells - 0.5f) * Side;
                float h = CloudPeakGround.Natural(p), slope = CloudPeakGround.Slope(p, 8f), wood = Woods(p, h), mottle = CloudPeakGround.Rough(p, 90f, 3, 31), moss = CloudPeakGround.Eased(950f, 1350f, h);
                var green = Color.Lerp(new Color(0.075f, 0.12f, 0.036f), new Color(0.13f, 0.155f, 0.036f), moss);
                green = Color.Lerp(green, new Color(0.15f, 0.14f, 0.06f), (1f - wood) * CloudPeakGround.Eased(1500f, 2000f, h));
                green *= 1f + 0.35f * mottle;
                float sand = h < 3f && h > -2f ? 1f : 0f;
                green = Color.Lerp(green, new Color(0.12f, 0.11f, 0.095f), sand);
                int k = (j * Cells + i) * 4;
                soft[k] = green.r;
                soft[k + 1] = green.g;
                soft[k + 2] = green.b;
                soft[k + 3] = Mathf.Lerp(0.95f, 0.55f, wood);
                cover[k] = CloudPeakGround.Eased(0.95f, 1.75f, slope + 0.35f * mottle + 0.25f * CloudPeakGround.Eased(1700f, 2200f, h)) * (1f - 0.75f * wood);
                cover[k + 1] = sand;
                cover[k + 2] = 1f - wood;
                cover[k + 3] = 0f;
            }
        });
        Halved(Path.Combine(folder, "soft.f32"), soft);
        Halved(Path.Combine(folder, "cover.f32"), cover);
    }

    public static void Halved(string file, float[] top)
    {
        using var f = File.Create(file);
        int n = Cells;
        for (int m = 0; m < 5; m++)
        {
            var bytes = new byte[top.Length * 4];
            Buffer.BlockCopy(top, 0, bytes, 0, bytes.Length);
            f.Write(bytes);
            int half = n / 2;
            var next = new float[half * half * 4];
            for (int j = 0; j < half; j++)
                for (int i = 0; i < half; i++)
                    for (int c = 0; c < 4; c++) next[(j * half + i) * 4 + c] = 0.25f * (top[(2 * j * n + 2 * i) * 4 + c] + top[(2 * j * n + 2 * i + 1) * 4 + c] + top[((2 * j + 1) * n + 2 * i) * 4 + c] + top[((2 * j + 1) * n + 2 * i + 1) * 4 + c]);
            top = next;
            n = half;
        }
    }

    public static float[] Laid(Unity.Mathematics.float4[] v)
    {
        var f = new float[v.Length * 4];
        for (int k = 0; k < v.Length; k++) (f[k * 4], f[k * 4 + 1], f[k * 4 + 2], f[k * 4 + 3]) = (v[k].x, v[k].y, v[k].z, v[k].w);
        return f;
    }

    public static void Raw(string file, float[] data)
    {
        var bytes = new byte[data.Length * 4L];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(file, bytes);
    }
}
