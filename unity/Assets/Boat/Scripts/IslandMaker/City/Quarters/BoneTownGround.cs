using System.Linq;
using UnityEngine;
using static BoneTownParts;
using static BoneTownWorks;

// Where the bone town meets its ground: walls that hold a cut or a bank, the houses' footings and door steps, the ways' edges and the town's wall with its gates.
public static class BoneTownGround
{
    public static void Earthwork(BoneLaying l)
    {
        foreach (var w in l.ground.walls)
        {
            if (w.Length < 0.6f || w.Highest < 0.45f) continue;
            var d = (w.to - w.from) / w.Length;
            int n = Mathf.Max(1, Mathf.CeilToInt(w.Length / 2.6f));
            for (int k = 0; k < n; k++)
            {
                Vector2 a = Vector2.Lerp(w.from, w.to, k / (float)n) + w.outward * 0.44f, b = Vector2.Lerp(w.from, w.to, (k + 1f) / n) + w.outward * 0.44f, mid = (a + b) * 0.5f;
                bool cut = false;
                for (float t = 0f; t <= 1f; t += 0.2f)
                {
                    var q = Vector2.Lerp(a, b, t);
                    cut |= BoneLandingWays.All.Any(o => o.Off(q, out _, out _) < o.half + 0.12f) || BoneLanding.Houses.Any(h => Vector2.Distance(q, h.Door + h.Front * 0.4f) < 1f || BoneLaying.ToHouse(h, q) < -0.25f && h.kit is not BoneLandingKit.Skull);
                }
                if (cut) continue;
                float low = Mathf.Min(l.High(a + w.outward * 0.5f), Mathf.Min(l.High(b + w.outward * 0.5f), l.High(mid + w.outward * 0.7f)));
                if (w.top - low < 0.4f) continue;
                l.Put("a wall of vertebrae", a.x, a.y, 0f, (r, seed) =>
                {
                    Vector3 to = new(b.x - a.x, 0f, b.y - a.y);
                    bool turned = Vector3.Dot(Vector3.Cross(to, Vector3.up), new Vector3(w.outward.x, 0f, w.outward.y)) < 0f;
                    BoneSkin.Wall(r, turned ? to : Vector3.zero, turned ? Vector3.zero : to, low - w.top - 0.2f, 0.16f, seed, 0.5f, 0.5f);
                }, level: w.top);
            }
        }
    }

    public static void Footings(BoneLaying l)
    {
        foreach (var h in BoneLanding.Houses.Where(h => h.kit is BoneLandingKit.RibHouse or BoneLandingKit.KelpHut))
        {
            float floor = BoneLanding.FloorOf(h), w = h.wide * 0.5f + 0.36f, d = h.deep * 0.5f;
            foreach (var (a, b, out_) in new[] { (h.at + h.Across * w - h.Front * (d + 0.6f), h.at + h.Across * w + h.Front * (d - 0.4f), h.Across), (h.at - h.Across * w - h.Front * (d + 0.6f), h.at - h.Across * w + h.Front * (d - 0.4f), -h.Across), (h.at - h.Across * w - h.Front * (d + 0.72f), h.at + h.Across * w - h.Front * (d + 0.72f), -h.Front) })
            {
                int n = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(a, b) / 1.6f));
                for (int k = 0; k < n; k++)
                {
                    Vector2 p = Vector2.Lerp(a, b, k / (float)n), q = Vector2.Lerp(a, b, (k + 1f) / n), mid = (p + q) * 0.5f;
                    float low = Mathf.Min(l.High(p + out_ * 0.45f), Mathf.Min(l.High(q + out_ * 0.45f), l.High(mid + out_ * 0.45f)));
                    if (floor - low < 0.34f || floor - low > 3.5f) continue;
                    if (new[] { p, q, mid }.Any(o => BoneLandingWays.All.Any(v => v.Off(o + out_ * 0.2f, out _, out _) < v.half) || BoneLanding.Houses.Any(e => e.name != h.name && BoneLaying.ToHouse(e, o) < 0.12f))) continue;
                    l.Put("a house's footing", p.x, p.y, 0f, (r, seed) =>
                    {
                        Vector3 to = new(q.x - p.x, 0f, q.y - p.y);
                        bool turned = Vector3.Dot(Vector3.Cross(to, Vector3.up), new Vector3(out_.x, 0f, out_.y)) < 0f;
                        BoneSkin.Wall(r, turned ? to : Vector3.zero, turned ? Vector3.zero : to, low - floor - 0.25f, 0.12f, seed, 0.46f, 0.44f);
                    }, level: floor);
                }
            }
        }
    }

    public static void DoorSteps(BoneLaying l)
    {
        foreach (var h in BoneLanding.Houses.Where(h => h.kit is BoneLandingKit.RibHouse or BoneLandingKit.KelpHut or BoneLandingKit.Vault))
        {
            float floor = BoneLanding.FloorOf(h);
            var out_ = h.Door + h.Front * 0.75f;
            float fall = floor - l.High(out_);
            if (Mathf.Abs(fall) < 0.24f) continue;
            int n = Mathf.CeilToInt(Mathf.Abs(fall) / 0.2f);
            l.Put(Steps, h.Door.x, h.Door.y, Heading(h.Front), (r, seed) =>
            {
                for (int i = 0; i < n; i++)
                {
                    float y = -fall * (i + 1f) / (n + 1f), deep = 0.3f;
                    BoneParts.Slab(r, i % 2 == 0 ? BoneSkin.Grey : BoneSkin.Honey, new Vector3(0f, y - 0.3f, 0.32f + deep * i), new Vector3(1.4f, 0.6f, deep + 0.06f), Quaternion.identity, KitPart.Stair);
                }
            }, level: floor, up: 0.02f);
        }
    }

    static readonly Vector2[] wallWest = { new(111f, 304f), new(113f, 288f), new(118f, 262f), new(127f, 234f), new(138f, 206f), new(152f, 184f), new(166f, 162f), new(175f, 142f), new(177f, 124f), new(178f, 106f), new(192f, 84f), new(212f, 60f), new(238f, 40f), new(268f, 32f), new(296f, 42f), new(313f, 66f), new(322f, 94f), new(338f, 122f), new(353f, 146f), new(357f, 176f), new(352f, 206f), new(350f, 232f), new(352f, 256f), new(351f, 282f), new(350f, 303f) };
    public static readonly (float at, string name)[] WallGates = { (0.093f, "the tail gate"), (0.735f, "the hill gate") };

    public static void TownWall(BoneLaying l)
    {
        var line = SettlementSums.Curve(wallWest, 5);
        var along = new float[line.Length];
        for (int i = 1; i < line.Length; i++) along[i] = along[i - 1] + Vector2.Distance(line[i - 1], line[i]);
        float whole = along[^1];
        Vector2 At(float s, out Vector2 way)
        {
            int i = 1;
            while (i < line.Length - 1 && along[i] < s) i++;
            way = (line[i] - line[i - 1]).normalized;
            return Vector2.Lerp(line[i - 1], line[i], (s - along[i - 1]) / Mathf.Max(1e-3f, along[i] - along[i - 1]));
        }
        const float each = 6f;
        int n = Mathf.RoundToInt(whole / each);
        for (int k = 0; k < n; k++)
        {
            float s0 = whole * k / n, s1 = whole * (k + 1f) / n;
            if (WallGates.Any(g => Mathf.Abs((s0 + s1) * 0.5f - g.at * whole) < each)) continue;
            Vector2 a = At(s0, out _), b = At(s1, out _);
            if (l.High(a) < 0.2f && l.High(b) < 0.2f) continue;
            RibWallPiece(l, a, b);
        }
        foreach (var (at, name) in WallGates)
        {
            var p = At(at * whole, out var way);
            WallGate(l, name, p, way);
        }
        foreach (var (at, coast) in new[] { (0.006f, true), (0.994f, true), (0.22f, false), (0.37f, false), (0.52f, false), (0.63f, false), (0.86f, false) })
        {
            var p = At(at * whole, out var way);
            WallTower(l, coast, p, way);
        }
    }

    static void RibWallPiece(BoneLaying l, Vector2 a, Vector2 b)
    {
        float base_ = l.High(a), fall = l.High(b) - base_;
        for (float t = 0.2f; t < 1f; t += 0.2f) l.taken.Add((Vector2.Lerp(a, b, t), 1f));
        l.Put("the rib wall", a.x, a.y, 0f, (r, seed) =>
        {
            Vector3 to = new(b.x - a.x, fall, b.y - a.y);
            var flat = new Vector3(to.x, 0f, to.z).normalized;
            var out_ = Vector3.Cross(flat, Vector3.up);
            var turn = Quaternion.LookRotation(to.normalized, Vector3.up);
            BoneParts.Slab(r, BoneSkin.Grey, to * 0.5f + Vector3.up * 0.35f, new Vector3(0.95f, 1.7f, to.magnitude + 0.2f), turn, KitPart.Wall);
            for (int j = 0; j < 4; j++)
            {
                var foot = to * ((j + 0.5f) / 4f);
                float high = 3.4f + 0.9f * U(seed, j, 9161);
                BoneSkin.Rib(r, new[] { foot + Vector3.up * 0.2f, foot + Vector3.up * high * 0.45f - out_ * 0.55f, foot + Vector3.up * high * 0.8f - out_ * 0.5f, foot + Vector3.up * high - out_ * 0.05f }, 0.19f, 0.07f, seed + j, null, 0.2f, 6, 6);
            }
            r.Begin(KitPart.Screen, BoneParts.Baleen);
            BoneParts.Slab(r, BoneParts.Baleen, to * 0.5f + Vector3.up * 1.75f - out_ * 0.25f, new Vector3(0.08f, 1.3f, to.magnitude), turn);
        });
    }

    static void WallGate(BoneLaying l, string name, Vector2 p, Vector2 way)
    {
        l.taken.Add((p, 5f));
        l.Put(name, p.x, p.y, Heading(Right(way)), (r, seed) =>
        {
            foreach (int s in new[] { -1, 1 })
            {
                BoneSkin.Drum(r, new Vector3(s * 4.2f, -0.6f, 0f), 2.6f, 2.2f, seed + s, BoneSkin.Grey);
                BoneSkin.Drum(r, new Vector3(s * 4.2f, 1.6f, 0f), 2.3f, 1.9f, seed + s + 3);
                BoneSkin.Rib(r, new[] { new Vector3(s * 3.6f, 0f, 0f), new Vector3(s * 4f, 3f, 0f), new Vector3(s * 2.6f, 6f, 0f), new Vector3(-s * 0.5f, 7.6f, 0.1f * s), new Vector3(-s * 2f, 9f, 0.1f * s) }, 0.5f, 0.16f, seed + s, BoneSkin.Ivory, 0.1f, 8, 12);
                BoneSkin.Lamp(r, new Vector3(s * 2.6f, 4.7f, 0f), 0.9f, seed, 1.8f, false, 0.55f);
            }
        });
    }

    static void WallTower(BoneLaying l, bool coast, Vector2 p, Vector2 way)
    {
        l.taken.Add((p, 3.5f));
        l.Put(coast ? "coastal tower" : "watchtower", p.x, p.y, Heading(Right(way)), (r, seed) =>
        {
            float wide = coast ? 4.6f : 2.9f, high = coast ? 6.8f : 3.6f, deck = coast ? high : 7f;
            int rows = Mathf.RoundToInt(high / 1.15f);
            for (int k = 0; k < rows; k++) BoneSkin.Drum(r, new Vector3(0.12f * KitNoise.Hash(seed, k, 9171), -0.8f + (high + 0.8f) * k / rows, 0f), wide * (1f - 0.02f * k), (high + 0.8f) / rows, seed + k, k == 0 ? BoneSkin.Moss : null, false, 0.92f);
            if (!coast)
                foreach (var (x, z) in new[] { (-1f, -1f), (1f, -1f), (1f, 1f), (-1f, 1f) }) BoneSkin.Rib(r, new[] { new Vector3(x * 1.1f, high - 0.6f, z * 1.1f), new Vector3(x * 1.5f, high + 1.6f, z * 1.5f), new Vector3(x * 1.4f, deck, z * 1.4f) }, 0.2f, 0.14f, seed);
            BoneParts.Slab(r, BoneSkin.Honey, new Vector3(0f, deck + 0.05f, 0f), new Vector3(wide * 1.18f, 0.2f, wide * 1.18f), Quaternion.Euler(0f, 12f, 0f), KitPart.Decking);
            for (int k = 0; k < 12; k++)
            {
                float a = 0.5236f * k, reach = wide * 0.6f;
                BoneSkin.Rib(r, new[] { new Vector3(Mathf.Cos(a) * reach, deck, Mathf.Sin(a) * reach), new Vector3(Mathf.Cos(a) * reach * 1.12f, deck + 1.35f, Mathf.Sin(a) * reach * 1.12f) }, 0.08f, 0.04f, seed + k, null, 0f, 5, 2);
            }
            foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(s * wide * 0.5f, deck, 0f), new Vector3(s * wide * 0.52f, deck + 2f, 0f), new Vector3(s * 0.2f, deck + 3.6f, 0f), new Vector3(-s * 0.9f, deck + 4.6f, 0f) }, 0.24f, 0.08f, seed + s, BoneSkin.Ivory);
            BoneSkin.Lamp(r, new Vector3(0f, deck + 3.4f, 0f), 1.2f, seed, 2.6f, false, 0.6f);
        });
    }

    public static void Edges(BoneLaying l)
    {
        void Run(params (float x, float z)[] points)
        {
            for (int i = 1; i < points.Length; i++) Fence(l, new Vector2(points[i - 1].x, points[i - 1].z), new Vector2(points[i].x, points[i].z), 0.95f);
        }
        Run((216f, 126.5f), (225f, 132f), (237f, 135.4f), (250f, 131f), (265f, 126.4f), (279f, 125.4f));
        Run((324f, 184.6f), (340f, 171f), (340.2f, 154f), (326f, 141f), (306f, 134.4f), (296f, 128.6f));
        Run((286f, 186f), (298f, 187f), (310f, 183f));
        Run((189f, 229f), (197f, 230.4f), (205f, 229f));
        Run((189f, 213.4f), (197f, 212.6f), (205f, 213f));
        foreach (var (x, z, turn) in new[] { (246f, 131f, -14f), (256f, 128.6f, -18f), (270f, 125f, -4f), (207f, 104f, 60f) }) l.Loose("jawbone bench", x, z, turn, 0.8f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 0f, 2.6f, seed));
        foreach (var (x, z, turn, high) in new[] { (170f, 178f, 60f, 6f), (236f, 148f, 80f, 5f), (300f, 160f, 80f, 4.6f), (185f, 172f, 75f, 5.4f) })
            for (int i = 0; i < 6; i++)
            {
                var o = Quaternion.Euler(0f, turn, 0f) * new Vector3(0f, 0f, 2.4f * i);
                var p = new Vector2(x + o.x, z + o.z);
                int k = i;
                l.Loose("bones of the hill", p.x, p.y, turn, 0.5f, (r, seed) =>
                {
                    float h = high * (0.55f + 0.5f * Mathf.Sin(Mathf.PI * (k + 0.6f) / 6f));
                    BoneSkin.Rib(r, new[] { new Vector3(-0.1f, -0.8f, 0f), new Vector3(-0.2f, h * 0.4f, 0f), new Vector3(h * 0.12f, h * 0.75f, 0.15f), new Vector3(h * 0.4f, h, 0.3f) }, 0.32f, 0.11f, seed, null, 0.35f, 7, 8);
                }, false, false, 1);
            }
    }
}
