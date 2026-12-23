// A stream seen from an eye with no Unity (experiment #1151): the island's own drawn ground (the grid, its fine skin, the cut rock), its stones and the stream's ribbon rasterised with a depth buffer, the water coloured by the same sums as FallsWater.shader's stream (its streaks, foam, reflection and sun), the ground by plain sun and sky. No shadows, trees or haze: it shows the water's shape and white, not the game's light.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Look
{
    public const int Fine = 2;
    static readonly Vector3 Sun = new Vector3(0.45f, 0.75f, 0.35f).normalized;
    static readonly Color SunLight = new Color(1.25f, 1.17f, 1.02f), SkyLight = new Color(0.42f, 0.52f, 0.66f);

    struct Corner
    {
        public Vector3 p, n;
        public Color c;
        public float across, along, white, travel, alpha, stepped;
    }

    readonly List<Corner[]> solids = new(), waters = new();
    readonly RaisedIsland island;

    public Look(RaisedIsland island, Vector3 round, float reach)
    {
        this.island = island;
        Ground(round, reach);
        Stones(round, reach);
        Stream(round, reach);
    }

    public float GroundAt(Vector2 xz) => SteppedStreams.Drawn(island.fine, xz - island.plan.centre, WaterfallStep.Drawn(island, xz));

    public void Figure(Vector3 foot)
    {
        void Box(Vector3 low, Vector3 high, Color c)
        {
            Vector3 P(int k) => foot + new Vector3((k & 1) == 0 ? low.x : high.x, (k & 2) == 0 ? low.y : high.y, (k & 4) == 0 ? low.z : high.z);
            foreach (var (a, b, d, e, n) in new[]
            {
                (0, 1, 2, 3, Vector3.back), (4, 5, 6, 7, Vector3.forward), (0, 2, 4, 6, Vector3.left), (1, 3, 5, 7, Vector3.right), (2, 3, 6, 7, Vector3.up),
            })
            {
                Solid(P(a), P(b), P(d), n, n, n, c, c, c);
                Solid(P(b), P(e), P(d), n, n, n, c, c, c);
            }
        }
        Box(new Vector3(-0.2f, -0.2f, -0.13f), new Vector3(0.2f, 0.85f, 0.13f), new Color(0.12f, 0.16f, 0.3f));
        Box(new Vector3(-0.26f, 0.85f, -0.15f), new Vector3(0.26f, 1.5f, 0.15f), new Color(0.75f, 0.2f, 0.1f));
        Box(new Vector3(-0.11f, 1.54f, -0.11f), new Vector3(0.11f, 1.8f, 0.11f), new Color(0.6f, 0.42f, 0.3f));
    }

    Vector3 World(Vector3 local) => new Vector3(local.x + island.plan.centre.x, local.y, local.z + island.plan.centre.y);

    static bool Within(Vector3 a, Vector3 round, float reach) => new Vector2(a.x - round.x, a.z - round.z).magnitude < reach;

    Color Tint(float high, float upright, float earth)
    {
        var grass = new Color(0.13f, 0.2f, 0.055f);
        var soil = new Color(0.2f, 0.135f, 0.085f);
        var sand = island.plan.tall != null ? new Color(0.07f, 0.068f, 0.075f) : new Color(0.55f, 0.47f, 0.33f);
        var c = Color.Lerp(grass, soil, Mathf.Clamp01(Mathf.Max(earth, (0.8f - upright) / 0.15f)));
        return Color.Lerp(sand, c, Mathf.Clamp01((high - 1.3f) / 0.7f));
    }

    void Solid(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Color ca, Color cb, Color cc) =>
        solids.Add(new[] { new Corner { p = a, n = na, c = ca }, new Corner { p = b, n = nb, c = cb }, new Corner { p = c, n = nc, c = cc } });

    void Ground(Vector3 round, float reach)
    {
        int n = island.n;
        float half = island.plan.half, step = island.step;
        var rock = CliffsStep.RockOf(island);
        int ci = Mathf.FloorToInt((round.x - island.plan.centre.x + half) / step), cj = Mathf.FloorToInt((round.z - island.plan.centre.y + half) / step), r = Mathf.CeilToInt(reach / step);
        for (int j = Mathf.Max(0, cj - r); j < Mathf.Min(n - 1, cj + r); j++)
            for (int i = Mathf.Max(0, ci - r); i < Mathf.Min(n - 1, ci + r); i++)
            {
                if (island.fine != null && island.fine.Holds(i, j) || rock != null && rock.Holds(i, j)) continue;
                int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                Quad(a, b, c);
                Quad(b, d, c);
            }
        void Quad(int a, int b, int c) => Solid(World(island.verts[a]), World(island.verts[b]), World(island.verts[c]), island.normals[a], island.normals[b], island.normals[c],
            Tint(island.verts[a].y, island.normals[a].y, 0f), Tint(island.verts[b].y, island.normals[b].y, 0f), Tint(island.verts[c].y, island.normals[c].y, 0f));
        if (island.fine != null)
        {
            var f = island.fine;
            for (int t = 0; t < f.tris.Length; t += 3)
            {
                int a = f.tris[t], b = f.tris[t + 1], c = f.tris[t + 2];
                if (!Within(World(f.verts[a]), round, reach)) continue;
                Solid(World(f.verts[a]), World(f.verts[b]), World(f.verts[c]), f.normals[a], f.normals[b], f.normals[c],
                    Tint(f.verts[a].y, f.normals[a].y, f.earth[a]), Tint(f.verts[b].y, f.normals[b].y, f.earth[b]), Tint(f.verts[c].y, f.normals[c].y, f.earth[c]));
            }
        }
        if (rock == null) return;
        foreach (var key in rock.Chunks(ForestRock.Near))
        {
            if (!Within(World(rock.Middle(key)), round, reach + 30f)) continue;
            var piece = rock.Mesh(key);
            if (piece == null || piece.Empty) continue;
            var grey = new Color(0.16f, 0.15f, 0.145f);
            for (int t = 0; t < piece.tris.Length; t += 3)
            {
                Vector3 a = World(piece.verts[piece.tris[t]]), b = World(piece.verts[piece.tris[t + 1]]), c = World(piece.verts[piece.tris[t + 2]]);
                var up = Vector3.Cross(b - a, c - a).normalized;
                Solid(a, b, c, up, up, up, grey, grey, grey);
            }
        }
    }

    void Stones(Vector3 round, float reach)
    {
        var small = new Color(0.2f, 0.19f, 0.18f);
        if (island.Of<PathStonesStep.Made>().pieces is { } pieces)
            foreach (var piece in pieces)
                for (int t = 0; t < piece.tris.Length; t += 3)
                {
                    int a = piece.tris[t], b = piece.tris[t + 1], c = piece.tris[t + 2];
                    var tint = piece.colors[a].b > 0.5f ? new Color(0.12f, 0.08f, 0.05f) : small;
                    if (Within(World(piece.verts[a]), round, Mathf.Min(reach, 40f))) Solid(World(piece.verts[a]), World(piece.verts[b]), World(piece.verts[c]), piece.normals[a], piece.normals[b], piece.normals[c], tint, tint, tint);
                }
        var rocks = island.Of<RocksStep.Made>().rocks;
        if (rocks == null) return;
        var stone = new Color(0.17f, 0.165f, 0.16f);
        for (int t = 0; t < rocks.tris.Length; t += 3)
        {
            Vector3 a = World(rocks.verts[rocks.tris[t]]), b = World(rocks.verts[rocks.tris[t + 1]]), c = World(rocks.verts[rocks.tris[t + 2]]);
            if (!Within(a, round, reach)) continue;
            var up = Vector3.Cross(b - a, c - a).normalized;
            Solid(a, b, c, up, up, up, stone, stone, stone);
        }
    }

    void Stream(Vector3 round, float reach)
    {
        var s = island.Of<WaterfallStep.Made>().shape.stream;
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            if (!Within(World(s.at[s.tris[t]]), round, reach)) continue;
            Vector3 a = s.at[s.tris[t]], b = s.at[s.tris[t + 1]], c = s.at[s.tris[t + 2]];
            var up = Vector3.Cross(b - a, c - a).normalized;
            if (up.y < 0f) up = -up;
            var tri = new Corner[3];
            for (int k = 0; k < 3; k++)
            {
                int v = s.tris[t + k];
                tri[k] = new Corner { p = World(s.at[v]), n = up, across = s.uv[v].x, along = s.uv[v].y, white = s.more[v].x, travel = s.more[v].y, stepped = s.more[v].w, alpha = s.tint[v].a };
            }
            waters.Add(tri);
        }
    }

    static float Fract(float x) => x - Mathf.Floor(x);

    static float Hash(float x, float y) => Fract((float)Math.Sin(x * 127.1 + y * 311.7) * 43758.5453f);

    static float Noise(float x, float y)
    {
        float ix = Mathf.Floor(x), iy = Mathf.Floor(y), fx = x - ix, fy = y - iy;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        return Mathf.Lerp(Mathf.Lerp(Hash(ix, iy), Hash(ix + 1f, iy), fx), Mathf.Lerp(Hash(ix, iy + 1f), Hash(ix + 1f, iy + 1f), fx), fy);
    }

    static Color Sky(Vector3 way)
    {
        float up = Mathf.Clamp01(way.y);
        return Color.Lerp(new Color(0.62f, 0.7f, 0.78f), new Color(0.24f, 0.4f, 0.66f), Mathf.Pow(up, 0.6f));
    }

    static Color Lit(Color albedo, Vector3 n)
    {
        float sun = 0.35f + 0.4f * Mathf.Clamp01(Mathf.Abs(Vector3.Dot(n, Sun)));
        return new Color(albedo.r * (SkyLight.r * 1.1f + SunLight.r * sun), albedo.g * (SkyLight.g * 1.1f + SunLight.g * sun), albedo.b * (SkyLight.b * 1.1f + SunLight.b * sun));
    }

    static Color Water(Corner c, Vector3 view, float clock, out float a)
    {
        float facing = Mathf.Clamp01(-view.y), glance = Mathf.Pow(1f - facing, 4f);
        var n = Vector3.up;
        float run = (c.stepped > 0.5f ? c.travel : c.along) - clock * 1.6f, w = c.white;
        float streaks = Noise(c.across * 2.5f, run * 0.5f) * Noise(c.across * 5f + 7f, run * 1.3f);
        float foam = Mathf.Clamp01(streaks * ((c.stepped > 0.5f ? 0.25f + 2.5f * w : 0.35f + 2.4f * w)) - 0.1f + 0.45f * w * w);
        if (c.stepped > 0.5f)
        {
            float qa = c.across * 2.2f, qr = run * 1.1f, h0 = Noise(qa, qr), rough = 0.16f + 0.5f * w;
            n = (c.n + new Vector3((h0 - Noise(qa + 0.3f, qr)) * rough, 0f, (h0 - Noise(qa, qr + 0.3f)) * rough)).normalized;
        }
        var sky = new Color(SkyLight.r * 1.15f, SkyLight.g * 1.15f, SkyLight.b * 1.15f);
        var deep = new Color(0.012f * (sky.r + SunLight.r * 0.3f), 0.022f * (sky.g + SunLight.g * 0.3f), 0.02f * (sky.b + SunLight.b * 0.3f));
        var bounced = view - 2f * Vector3.Dot(view, n) * n;
        float fresnel = 0.03f + 0.97f * Mathf.Pow(1f - Mathf.Clamp01(-Vector3.Dot(view, n)), 5f), f = Mathf.Clamp01(fresnel * 0.8f);
        var up = Sky(bounced);
        float glint = Mathf.Pow(Mathf.Clamp01(Vector3.Dot(bounced, Sun)), 180f) * 1.5f;
        var water = new Color(Mathf.Lerp(deep.r, up.r * 0.7f, f) + SunLight.r * glint, Mathf.Lerp(deep.g, up.g * 0.7f, f) + SunLight.g * glint, Mathf.Lerp(deep.b, up.b * 0.7f, f) + SunLight.b * glint);
        a = c.alpha * Mathf.Lerp(0.9f + 0.08f * glance, 0.97f, foam);
        return Color.Lerp(water, Lit(new Color(0.9f, 0.93f, 0.94f), Vector3.up), foam);
    }

    public Picture Draw(Vector3 eye, Vector3 at, float fov, int wide, int high, float clock)
    {
        int w = wide * Fine, h = high * Fine;
        var ahead = (at - eye).normalized;
        var right = Vector3.Cross(Vector3.up, ahead).normalized;
        var up = Vector3.Cross(ahead, right);
        float focal = h * 0.5f / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
        var depth = new float[w * h];
        var colour = new Color[w * h];
        const int band = 24;
        Parallel.For(0, (h + band - 1) / band, b =>
        {
            int y0 = b * band, y1 = Math.Min(h, y0 + band);
            for (int y = y0; y < y1; y++)
                for (int x = 0; x < w; x++)
                {
                    var way = (ahead + right * ((x + 0.5f - w * 0.5f) / focal) - up * ((y + 0.5f - h * 0.5f) / focal)).normalized;
                    depth[y * w + x] = float.MaxValue;
                    colour[y * w + x] = Sky(way);
                    if (way.y >= -1e-3f) continue;
                    float far = eye.y / -way.y;
                    depth[y * w + x] = far * Vector3.Dot(way, ahead);
                    colour[y * w + x] = Color.Lerp(new Color(0.05f, 0.14f, 0.2f), new Color(0.5f, 0.6f, 0.7f), Mathf.Pow(1f + way.y, 8f) * 0.7f);
                }
            foreach (var t in solids) Fill(t, true, y0, y1);
            foreach (var t in waters) Fill(t, false, y0, y1);
        });
        void Fill(Corner[] t, bool solid, int y0, int y1)
        {
            Span<Vector3> v = stackalloc Vector3[3];
            for (int k = 0; k < 3; k++)
            {
                var off = t[k].p - eye;
                v[k] = new Vector3(Vector3.Dot(off, right), Vector3.Dot(off, up), Vector3.Dot(off, ahead));
            }
            Span<Vector3> poly = stackalloc Vector3[4], shares = stackalloc Vector3[4];
            int count = 0;
            const float near = 0.12f;
            for (int k = 0; k < 3; k++)
            {
                int m = (k + 1) % 3;
                var e = new Vector3(k == 0 ? 1f : 0f, k == 1 ? 1f : 0f, k == 2 ? 1f : 0f);
                var g = new Vector3(m == 0 ? 1f : 0f, m == 1 ? 1f : 0f, m == 2 ? 1f : 0f);
                if (v[k].z >= near) { poly[count] = v[k]; shares[count++] = e; }
                if (v[k].z >= near == v[m].z >= near) continue;
                float u = (near - v[k].z) / (v[m].z - v[k].z);
                poly[count] = Vector3.Lerp(v[k], v[m], u);
                shares[count++] = Vector3.Lerp(e, g, u);
            }
            for (int k = 1; k + 1 < count; k++) Part(t, solid, poly[0], poly[k], poly[k + 1], shares[0], shares[k], shares[k + 1], y0, y1);
        }
        void Part(Corner[] t, bool solid, Vector3 a, Vector3 b, Vector3 c, Vector3 sa, Vector3 sb, Vector3 sc, int y0, int y1)
        {
            float ax = a.x / a.z * focal + w * 0.5f, ay = h * 0.5f - a.y / a.z * focal, bx = b.x / b.z * focal + w * 0.5f, by = h * 0.5f - b.y / b.z * focal, cx = c.x / c.z * focal + w * 0.5f, cy = h * 0.5f - c.y / c.z * focal;
            float area = (bx - ax) * (cy - ay) - (cx - ax) * (by - ay);
            if (Mathf.Abs(area) < 1e-6f) return;
            int top = Mathf.Max(y0, Mathf.FloorToInt(Mathf.Min(ay, Mathf.Min(by, cy)))), low = Mathf.Min(y1 - 1, Mathf.CeilToInt(Mathf.Max(ay, Mathf.Max(by, cy))));
            int left = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(ax, Mathf.Min(bx, cx)))), last = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(ax, Mathf.Max(bx, cx))));
            for (int y = top; y <= low; y++)
                for (int x = left; x <= last; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float u = ((bx - px) * (cy - py) - (cx - px) * (by - py)) / area, s = ((cx - px) * (ay - py) - (ax - px) * (cy - py)) / area, r = 1f - u - s;
                    if (u < 0f || s < 0f || r < 0f) continue;
                    float iz = u / a.z + s / b.z + r / c.z, z = 1f / iz;
                    int k = y * w + x;
                    if (z >= depth[k]) continue;
                    var share = (sa * (u / a.z) + sb * (s / b.z) + sc * (r / c.z)) * z;
                    Corner m = default;
                    m.n = (t[0].n * share.x + t[1].n * share.y + t[2].n * share.z).normalized;
                    if (solid)
                    {
                        depth[k] = z;
                        var tint = new Color(t[0].c.r * share.x + t[1].c.r * share.y + t[2].c.r * share.z, t[0].c.g * share.x + t[1].c.g * share.y + t[2].c.g * share.z, t[0].c.b * share.x + t[1].c.b * share.y + t[2].c.b * share.z);
                        var at0 = t[0].p * share.x + t[1].p * share.y + t[2].p * share.z;
                        float grain = 0.82f + 0.36f * Noise(at0.x * 3.1f + at0.y, at0.z * 3.1f) * Noise(at0.x * 0.7f, at0.z * 0.7f + at0.y) * 2f, light = Mathf.Clamp01(Vector3.Dot(m.n, Sun));
                        colour[k] = new Color(tint.r * grain * (SkyLight.r * (0.6f + 0.4f * m.n.y) + SunLight.r * light), tint.g * grain * (SkyLight.g * (0.6f + 0.4f * m.n.y) + SunLight.g * light), tint.b * grain * (SkyLight.b * (0.6f + 0.4f * m.n.y) + SunLight.b * light));
                        continue;
                    }
                    m.across = t[0].across * share.x + t[1].across * share.y + t[2].across * share.z;
                    m.along = t[0].along * share.x + t[1].along * share.y + t[2].along * share.z;
                    m.white = t[0].white * share.x + t[1].white * share.y + t[2].white * share.z;
                    m.travel = t[0].travel * share.x + t[1].travel * share.y + t[2].travel * share.z;
                    m.alpha = t[0].alpha * share.x + t[1].alpha * share.y + t[2].alpha * share.z;
                    m.stepped = t[0].stepped;
                    var p = t[0].p * share.x + t[1].p * share.y + t[2].p * share.z;
                    var water = Water(m, (p - eye).normalized, clock, out float alpha);
                    if (m.stepped > 0.5f && alpha > 0.02f) depth[k] = z;
                    colour[k] = Color.Lerp(colour[k], water, alpha);
                }
        }
        var pic = new Picture(wide, high);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                float r = 0f, g = 0f, bl = 0f;
                for (int j = 0; j < Fine; j++)
                    for (int i = 0; i < Fine; i++)
                    {
                        var c = colour[(y * Fine + j) * w + x * Fine + i];
                        r += Shown(c.r);
                        g += Shown(c.g);
                        bl += Shown(c.b);
                    }
                float each = 1f / (Fine * Fine);
                pic.Set(x, y, r * each, g * each, bl * each);
            }
        return pic;
    }

    static float Shown(float linear) => Mathf.Pow(Mathf.Clamp01(1f - Mathf.Exp(-linear * 1.35f)), 1f / 2.2f);
}
