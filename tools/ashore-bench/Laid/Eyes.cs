// Where a player stands on the island for the bench's pictures: at the landing looking in, a hundred metres in along the way, in the wood where most stands round, at the top, on the shore of the far side; or x,y+up,z>x,y,z as given.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class Eyes
{
    public const float Up = 1.65f;
    readonly IslandPlan plan;
    readonly IslandGrowth growth;
    readonly RaisedIsland island;
    readonly List<Stand> stands;
    readonly Vector3 sunWay;

    public Eyes(IslandPlan plan, IslandGrowth growth, RaisedIsland island, List<Stand> stands, Vector3 sunWay)
    {
        this.sunWay = sunWay;
        this.plan = plan;
        this.growth = growth;
        this.island = island;
        this.stands = stands;
    }

    public float Ground(Vector2 p) => BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, p);

    (Vector3, Vector3) Standing(Vector2 p, Vector2 toward, float up = Up, float look = 0f)
    {
        var way = (toward - p).normalized;
        p = Clear(p, way);
        float h = Mathf.Max(Ground(p), -0.8f);
        var eye = new Vector3(p.x, h + up, p.y);
        float ahead = Mathf.Max(Ground(p + way * 14f), 0f) + 1.4f;
        return (eye, new Vector3(p.x + way.x * 14f, Mathf.Lerp(eye.y, ahead, 0.7f) + look, p.y + way.y * 14f));
    }

    Dictionary<(int, int), List<Vector2>> about;

    void Things()
    {
        about = new Dictionary<(int, int), List<Vector2>>();
        void Add(Vector2 q)
        {
            var key = (Mathf.FloorToInt(q.x / 4f), Mathf.FloorToInt(q.y / 4f));
            if (!about.TryGetValue(key, out var list)) about[key] = list = new List<Vector2>();
            list.Add(q);
        }
        foreach (var cut in island.Of<RocksStep.Made>().cut?.ConvertAll(c => c.levels[0]) ?? new List<RocksStep.Level>())
            for (int k = 0; k < cut.tris.Length; k += 3)
            {
                Vector3 a = cut.verts[cut.tris[k]], b = cut.verts[cut.tris[k + 1]], c = cut.verts[cut.tris[k + 2]];
                if (Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - Ground(new Vector2(a.x, a.z)) < 0.9f) continue;
                int parts = Mathf.CeilToInt(Mathf.Max((a - b).magnitude, (a - c).magnitude));
                for (int i = 0; i <= parts; i++)
                    for (int j = 0; j <= parts - i; j++)
                    {
                        var q = a + (b - a) * (i / (float)parts) + (c - a) * (j / (float)parts);
                        Add(new Vector2(q.x, q.z));
                    }
            }
        foreach (var s in stands)
        {
            var lo = new Vector3(1e9f, 1e9f, 1e9f);
            var hi = -lo;
            foreach (var v in s.levels[0].shape.verts)
            {
                if (v.y > 2f && s.levels[0].shape.verts[0].y < 1f && s.shadow) continue;
                lo = Vector3.Min(lo, v);
                hi = Vector3.Max(hi, v);
            }
            foreach (var m in s.places)
            {
                if ((hi.y - lo.y) * m.m11 < 0.9f) continue;
                Add(new Vector2(m.m03, m.m23));
                float reach = 0.5f * new Vector2((hi.x - lo.x) * new Vector2(m.m00, m.m20).magnitude, (hi.z - lo.z) * new Vector2(m.m02, m.m22).magnitude).magnitude * 0.7f;
                for (float r = 1.2f; r < reach; r += 1.2f)
                    for (int k = 0; k < 8; k++) Add(new Vector2(m.m03 + Mathf.Cos(k * 0.785f) * r, m.m23 + Mathf.Sin(k * 0.785f) * r));
            }
        }
    }

    public const float Room = 1.6f;

    public bool Free(Vector2 p, float room)
    {
        if (about == null) Things();
        int x = Mathf.FloorToInt(p.x / 4f), y = Mathf.FloorToInt(p.y / 4f);
        for (int i = x - 1; i <= x + 1; i++)
            for (int j = y - 1; j <= y + 1; j++)
                if (about.TryGetValue((i, j), out var list) && list.Any(q => (q - p).sqrMagnitude < room * room)) return false;
        return true;
    }

    public float Steep(Vector2 p) => new Vector2(Ground(p + new Vector2(2f, 0f)) - Ground(p - new Vector2(2f, 0f)), Ground(p + new Vector2(0f, 2f)) - Ground(p - new Vector2(0f, 2f))).magnitude / 4f;

    public Vector2 Freed(Vector2 p)
    {
        for (float r = 0f; r < 20f; r += 0.8f)
            for (int k = 0; k < (r > 0f ? 16 : 1); k++)
            {
                var q = p + new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f)) * r;
                if (Free(q, 1f)) return q;
            }
        return p;
    }

    Vector2 Clear(Vector2 p, Vector2 way)
    {
        for (float r = 0f; r < 30f; r += 1f)
            for (int k = 0; k < (r > 0f ? 16 : 1); k++)
            {
                var q = p + new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f)) * r;
                if (Free(q, Room) && Free(q + way * 2f, Room) && Free(q + way * 4f, 0.8f) && Steep(q) < 0.6f && Ground(q) > -0.5f) return q;
            }
        return p;
    }

    Vector2 Along(float metres, out Vector2 on)
    {
        var points = growth.trail.points;
        float left = metres;
        for (int k = 1; k < points.Count; k++)
        {
            Vector2 a = new(points[k - 1].x, points[k - 1].z), b = new(points[k].x, points[k].z);
            float l = (b - a).magnitude;
            if (left <= l)
            {
                var p = Vector2.Lerp(a, b, left / l);
                on = p + (b - a).normalized * 14f;
                return p;
            }
            left -= l;
        }
        on = growth.trail.view + growth.trail.view.normalized * 14f;
        return growth.trail.view;
    }

    (Vector3, Vector3) Turned(string name)
    {
        var parts = name.Split('@');
        var (eye, _) = Of(parts[0]);
        var way = new Vector2(sunWay.x, sunWay.z).normalized;
        if (parts[1].StartsWith("away", StringComparison.Ordinal)) way = -way;
        float up = parts.Length > 2 ? float.Parse(parts[2], CultureInfo.InvariantCulture) : 0.06f;
        return (eye, eye + new Vector3(way.x, up, way.y) * 14f);
    }

    (Vector3, Vector3) UnderPalms()
    {
        var palms = stands.Where(s => s.name.StartsWith("Palm", StringComparison.Ordinal)).SelectMany(s => s.places).Select(m => new Vector2(m.m03, m.m23)).ToList();
        var way = new Vector2(sunWay.x, sunWay.z).normalized;
        var across = new Vector2(-way.y, way.x);
        float Score(Vector2 p)
        {
            if (Ground(p) < 0.7f || Ground(p) > 4.5f || Steep(p) > 0.3f || !Free(p, 1.2f)) return -1f;
            for (float d = 60f; d < 400f; d += 20f)
                if (Ground(p + way * d) > 3f + d * 0.02f) return -1f;
            float sum = 0f;
            foreach (var q in palms)
            {
                float on = Vector2.Dot(q - p, way), off = Mathf.Abs(Vector2.Dot(q - p, across));
                if (on > 5f && on < 45f && off < 0.7f * on) sum += on < 25f ? 1f : 0.6f;
            }
            return Mathf.Min(sum, 14f);
        }
        var best = palms.Where((_, i) => i % 2 == 0).SelectMany(p => new[] { p - way * 9f, p - way * 14f + across * 4f }).OrderByDescending(Score).First();
        var eye = new Vector3(best.x, Ground(best) + Up, best.y);
        return (eye, eye + new Vector3(way.x, 0.12f, way.y) * 14f);
    }

    public System.Func<string, (Vector3, Vector3)?> also;

    public (Vector3 eye, Vector3 at) Of(string name)
    {
        if (GorgeSwitch.On && name.Length > 1 && name[0] == 'g' && name.Contains('>')) return Of("landing");
        if (also?.Invoke(name) is { } known) return known;
        if (PlankLaid.Is(name)) return PlankLaid.Eye(name, island);
        if (CliffEyes.Is(name)) return CliffEyes.Eye(name, island);
        if (name.Contains('@')) return Turned(name);
        if (name == "palms") return UnderPalms();
        var trail = growth?.trail;
        if (name.Contains('>'))
        {
            var v = name.Split('>').Select(s => s.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray()).ToArray();
            Vector2 a = new(v[0][0], v[0][1]), b = new(v[1][0], v[1][1]);
            return (new Vector3(a.x, Ground(a) + v[0][2], a.y), new Vector3(b.x, Ground(b) + v[1][2], b.y));
        }
        if (name.StartsWith("in", StringComparison.Ordinal))
        {
            var p = Along(float.Parse(name.Substring(2), CultureInfo.InvariantCulture), out var on);
            return Standing(p, on);
        }
        if (name.StartsWith("by", StringComparison.Ordinal) && name.Contains('-')) return By(name.Substring(name.IndexOf('-') + 1), name.StartsWith("by-", StringComparison.Ordinal) ? 6f : float.Parse(name.Substring(2, name.IndexOf('-') - 2), CultureInfo.InvariantCulture));
        if (name.StartsWith("sea", StringComparison.Ordinal) && name.Length > 3 || name.StartsWith("farsea", StringComparison.Ordinal))
        {
            float off = float.Parse(name.Substring(name[0] == 'f' ? 6 : 3), CultureInfo.InvariantCulture);
            var p = trail.landing + trail.landing.normalized * off;
            return (new Vector3(p.x, 2.2f, p.y), new Vector3(0f, Mathf.Max(8f, Ground(Vector2.zero) * 0.5f), 0f));
        }
        switch (name)
        {
            case "landing":
            {
                Along(30f, out var on);
                var shore = trail.landing;
                var back = (trail.landing - on).normalized;
                for (float d = 0f; d < 40f && Ground(shore) > 0.35f; d += 0.5f) shore += back * 0.5f;
                return Standing(shore, on);
            }
            case "back":
            {
                var p = Along(100f, out _);
                return Standing(p, trail.landing);
            }
            case "wood": return Wood();
            case "stage": return Stage();
            case "top": return Standing(trail.view, trail.landing);
            case "crown": return Crown();
            case "far":
            case "weather":
            case "lee":
            {
                var away = name == "far" || plan.planted == null ? -trail.landing.normalized : plan.planted.weatherFrom * (name == "lee" ? -1f : 1f);
                for (int turned = 0; turned < 12; turned++)
                {
                    float a = (turned % 2 == 0 ? 1f : -1f) * (turned + 1) / 2 * 12f * Mathf.Deg2Rad;
                    var out2 = new Vector2(away.x * Mathf.Cos(a) - away.y * Mathf.Sin(a), away.x * Mathf.Sin(a) + away.y * Mathf.Cos(a));
                    for (float d = plan.half; d > 10f; d -= 1f)
                    {
                        if (Ground(out2 * d) <= 0.6f) continue;
                        if (Steep(out2 * (d - 6f)) < 0.35f && Steep(out2 * (d - 16f)) < 0.6f) return Standing(out2 * (d - 3f), out2 * (d - 40f));
                        break;
                    }
                }
                return Standing(trail.view, away * 100f);
            }
            case "road":
            {
                var roads = plan.planted?.lines.Where(l => l.half > PlantedIsland.TroddenHalf && (l.b - l.a).magnitude > 1f).ToList();
                if (roads == null || roads.Count == 0) return Of("in100");
                var on = roads.Where(l => plan.made.GroundAt(l.a + new Vector2((l.b - l.a).y, (l.a - l.b).x).normalized * (l.half + 4f)) != MadeLook.Beach).DefaultIfEmpty(roads[0]).OrderBy(l => Mathf.Abs((l.a - trail.landing).magnitude - 160f)).First();
                var along = (on.b - on.a).normalized;
                return (new Vector3(on.a.x, Ground(on.a) + Up, on.a.y), new Vector3(on.a.x + along.x * 14f, Ground(on.a + along * 14f) + 0.8f, on.a.y + along.y * 14f));
            }
            case "sea":
            {
                var p = trail.landing + trail.landing.normalized * 180f;
                return (new Vector3(p.x, 2.2f, p.y), new Vector3(0f, Mathf.Max(8f, Ground(Vector2.zero) * 0.5f), 0f));
            }
        }
        throw new ArgumentException("no eye named " + name);
    }

    static readonly string[] crowns = { "DesertRose", "IceWindow", "LightningTree 2", "WarmPools", "NailStone", "JawGate", "ShutEye", "RainClam", "GiantCap 3", "LanternTree 2", "WindFlutes", "EggSeat", "Cairn 1" };

    (Vector3, Vector3) Crown()
    {
        var view = growth.trail.view;
        foreach (string crown in crowns)
            foreach (var s in stands.Where(s => s.name.StartsWith(crown, StringComparison.Ordinal)))
                foreach (var m in s.places)
                {
                    var at = new Vector2(m.m03, m.m23);
                    if ((at - view).magnitude > 40f) continue;
                    var eye = Clear(at + (view - at).normalized * Mathf.Min((view - at).magnitude + 2f, 11f), (at - view).normalized);
                    return (new Vector3(eye.x, Ground(eye) + Up, eye.y), new Vector3(at.x, Ground(at) + 1.4f, at.y));
                }
        return Of("top");
    }

    (Vector3, Vector3) Stage()
    {
        var best = Vector2.zero;
        float least = float.MaxValue;
        for (float x = -plan.half + 60f; x < plan.half - 60f; x += 16f)
            for (float y = -plan.half + 60f; y < plan.half - 60f; y += 16f)
            {
                var p = new Vector2(x, y);
                float h = Ground(p), worst = h < 5f ? 100f : 0f;
                for (int k = 0; k < 16 && worst < least; k++)
                {
                    var way = new Vector2(Mathf.Cos(k * 0.3927f), Mathf.Sin(k * 0.3927f));
                    worst = Mathf.Max(worst, Mathf.Max(Mathf.Abs(Ground(p + way * 20f) - h), Mathf.Abs(Ground(p + way * 40f) - h) * 0.6f));
                    if (way.y < -0.3f) worst = Mathf.Max(worst, 0.12f * (Ground(p + way * 110f) - h));
                }
                if (worst >= least) continue;
                least = worst;
                best = p;
            }
        var from = best + new Vector2(0.4f, -0.92f) * 18f;
        return (new Vector3(from.x, Ground(from) + Up, from.y), new Vector3(best.x, Ground(best) + 2f, best.y));
    }

    (Vector3, Vector3) By(string kind, float off)
    {
        var all = stands.Where(s => s.name.StartsWith(kind, StringComparison.OrdinalIgnoreCase)).SelectMany(s => s.places).Select(m => new Vector2(m.m03, m.m23)).ToList();
        if (all.Count == 0) return Of("top");
        var tried = all.Where((_, i) => i % Mathf.Max(1, all.Count / 400) == 0).ToList();
        var best = tried.OrderByDescending(p => all.Count(q => (q - p).sqrMagnitude < 144f) - 0.004f * (p - (growth?.trail.view ?? Vector2.zero)).magnitude).First();
        for (float r = off; r < off + 12f; r += 1.5f)
            for (int k = 0; k < 12; k++)
            {
                var w = new Vector2(Mathf.Sin(k * 0.5236f + 2.4f), Mathf.Cos(k * 0.5236f + 2.4f));
                var p = best + w * r;
                if (!Free(p, 1.2f) || !Free(p - w * 2.5f, 0.9f) || Steep(p) > 0.5f || Ground(p) < 0.4f) continue;
                float h = Ground(p) + Up;
                return (new Vector3(p.x, h, p.y), new Vector3(best.x, Mathf.Lerp(Ground(best) + 1.2f, h, 0.4f), best.y));
            }
        return Standing(best, growth?.trail.view ?? Vector2.zero);
    }

    (Vector3, Vector3) Wood()
    {
        var count = new Dictionary<(int, int), float>();
        foreach (var s in stands)
        {
            float tall = s.levels[0].shape.verts.Max(v => v.y);
            foreach (var m in s.places)
            {
                float high = tall * m.m11;
                if (high < 2.5f) continue;
                var key = (Mathf.FloorToInt(m.m03 / 24f), Mathf.FloorToInt(m.m23 / 24f));
                count[key] = count.TryGetValue(key, out float c) ? c + high : high;
            }
        }
        var middle = growth.trail.points.Count > 0 ? Along(growth.trail.length * 0.4f, out _) : Vector2.zero;
        if (count.Count == 0) return Standing(middle, middle + new Vector2(10f, 6f));
        float Score((int x, int y) k)
        {
            float sum = 0f;
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++) sum += count.TryGetValue((k.x + dx, k.y + dy), out float c) ? c : 0f;
            return sum;
        }
        var best = count.Keys.OrderByDescending(k => Score(k) - 0.02f * (new Vector2(k.Item1 * 24f, k.Item2 * 24f) - middle).magnitude).ThenBy(k => k).First();
        var at = new Vector2((best.Item1 + 0.5f) * 24f, (best.Item2 + 0.5f) * 24f);
        var stood = at;
        var turn = new Vector2(Ground(stood + new Vector2(6f, 0f)) - Ground(stood - new Vector2(6f, 0f)), Ground(stood + new Vector2(0f, 6f)) - Ground(stood - new Vector2(0f, 6f)));
        var across = turn.sqrMagnitude > 1e-4f ? new Vector2(-turn.y, turn.x).normalized : Vector2.right;
        return Standing(stood, stood + across * 10f, Up, 0.5f);
    }
}
