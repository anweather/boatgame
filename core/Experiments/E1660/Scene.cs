// An island before and after its cliffs break, drawn by the ray tracer of #1661 (#1660): the grid with its hole, the skin fine near the eye and coarser away, stones, trees as plain cones, and what each hit is painted. Eyes are found on the ground as it is today, so both pictures share them.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Scene
{
    const int GroundMark = 0, TreeMark = 1, StoneMark = 2, SkinFrom = 1000;

    public readonly BrokenCliffsIsle isle;
    public readonly BrokenCliffs broken;
    public readonly RockKind kind;
    public readonly Color tint;
    readonly List<StoneFace> faces = new();
    public Rays rays;
    public int stones, triangles;

    public Scene(BrokenCliffsIsle isle, BrokenCliffs broken, RockKind kind)
    {
        this.isle = isle;
        this.broken = broken;
        this.kind = kind;
        tint = isle.biome.Look(IslandGround.Cliff).colour;
    }

    public void Lay(Vector3 middle, float finest, float fineWithin)
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        var marks = new List<int>();
        int n = isle.n, q = n - 1;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) at.Add(new Vector3(i * isle.step - isle.half, isle.heights[j * n + i], j * isle.step - isle.half));
        for (int k = 0; k < q * q; k++)
        {
            if (broken != null && broken.hole[k]) continue;
            int a = k / q * n + k % q;
            if (Mathf.Max(Mathf.Max(isle.heights[a], isle.heights[a + 1]), Mathf.Max(isle.heights[a + n], isle.heights[a + n + 1])) < -25f) continue;
            tris.AddRange(new[] { a, a + n, a + 1, a + 1, a + n, a + n + 1 });
            marks.Add(GroundMark);
            marks.Add(GroundMark);
        }
        foreach (var t in isle.trees) if (Clear(t.foot)) Tree(at, tris, marks, t.foot, t.height);
        foreach (var t in isle.palms) if (Clear(t.foot)) Tree(at, tris, marks, t.foot, t.height);
        faces.Clear();
        if (broken != null)
        {
            var asked = new List<(float cell, int x, int y, int z)>();
            void Ask(float cell, int x, int y, int z)
            {
                float size = BrokenSkin.Size(cell);
                var c = new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * size;
                if (cell > finest && (c - middle).magnitude - size * 0.87f < fineWithin * cell * 0.5f / finest)
                {
                    for (int k = 0; k < 8; k++) Ask(cell * 0.5f, 2 * x + (k & 1), 2 * y + (k >> 1 & 1), 2 * z + (k >> 2));
                    return;
                }
                asked.Add((cell, x, y, z));
            }
            foreach (var (x, y, z) in BrokenSkin.Chunks(broken, 4f)) Ask(4f, x, y, z);
            var made = new BrokenSkin[asked.Count];
            Parallel.For(0, made.Length, k => made[k] = BrokenSkin.Made(broken, asked[k].cell, asked[k].x, asked[k].y, asked[k].z));
            foreach (var s in made)
            {
                int from = at.Count;
                at.AddRange(s.at);
                foreach (int t in s.tris) tris.Add(from + t);
                foreach (var f in s.faces)
                {
                    marks.Add(SkinFrom + faces.Count);
                    faces.Add(f);
                }
            }
            triangles = faces.Count;
            foreach (bool small in new[] { false, true })
            {
                float within = small ? 90f : 700f;
                foreach (var stone in CliffStones.Near(broken, middle.x - within, middle.z - within, middle.x + within, middle.z + within, small))
                {
                    int from = at.Count, mark = StoneMark + (stones++ % 900);
                    var rock = CliffStones.Cut[stone.shape];
                    foreach (var r in rock.rings)
                    {
                        from = at.Count;
                        foreach (var p in r) at.Add(stone.Place(p));
                        for (int k = 1; k + 1 < r.Length; k++)
                        {
                            tris.AddRange(new[] { from, from + k, from + k + 1 });
                            marks.Add(mark);
                        }
                    }
                }
            }
        }
        rays = new Rays(at, tris, marks);
    }

    public Eye[] eyes = Array.Empty<Eye>();

    bool Clear(Vector3 tree)
    {
        foreach (var e in eyes)
            for (int k = 0; k < 6; k++)
            {
                var on = e.at + (e.look - e.at).normalized * (k * 5f);
                if (Mathf.Abs(on.x - tree.x) < 6f && Mathf.Abs(on.z - tree.z) < 6f) return false;
            }
        return true;
    }

    readonly BrokenCliffs.Seen seen = new();

    void Tree(List<Vector3> at, List<int> tris, List<int> marks, Vector3 foot, float tall)
    {
        int from = at.Count;
        Cone(at, tris, marks, foot, tall);
        if (broken == null) return;
        if (CliffTrees.Now(broken, foot, seen, out var now, out var up) == TreeNow.Stands) return;
        var side = Vector3.Cross(up, Vector3.forward).normalized;
        var ahead = Vector3.Cross(side, up);
        for (int k = from; k < at.Count; k++)
        {
            var p = at[k] - foot;
            at[k] = now + side * p.x + up * p.y + ahead * p.z;
        }
    }

    static void Cone(List<Vector3> at, List<int> tris, List<int> marks, Vector3 foot, float tall)
    {
        int from = at.Count;
        const int Sides = 7;
        at.Add(foot + Vector3.up * tall);
        at.Add(foot + Vector3.up * tall * 0.18f);
        for (int k = 0; k < Sides; k++) at.Add(foot + new Vector3(Mathf.Cos(k * 6.2832f / Sides) * tall * 0.2f, tall * 0.25f, Mathf.Sin(k * 6.2832f / Sides) * tall * 0.2f));
        for (int k = 0; k < Sides; k++)
        {
            int a = from + 2 + k, b = from + 2 + (k + 1) % Sides;
            tris.AddRange(new[] { from, a, b, from + 1, b, a });
            marks.Add(TreeMark);
            marks.Add(TreeMark);
        }
        for (int k = 0; k < 3; k++) at.Add(foot + new Vector3(Mathf.Cos(k * 2.0944f) * tall * 0.02f, -0.5f, Mathf.Sin(k * 2.0944f) * tall * 0.02f));
        for (int k = 0; k < 3; k++)
        {
            tris.AddRange(new[] { from + 1, from + 2 + Sides + k, from + 2 + Sides + (k + 1) % 3 });
            marks.Add(TreeMark);
        }
    }

    static Glow Mix(Glow a, Glow b, float t) => Glow.Lerp(a, b, t);

    static float N(float x, float y, int salt) => Shaping.Noise(x, y, salt);

    static Glow Linear(Color c) => new(Mathf.Pow(c.r, 2.2f), Mathf.Pow(c.g, 2.2f), Mathf.Pow(c.b, 2.2f));

    public bool grey, why;

    public Glow Paint(int mark, Vector3 at, Vector3 n, float far)
    {
        if (why && mark >= SkinFrom)
        {
            float sp = broken.Spare(at.x, at.z).Holds(at.y);
            var w = faces[mark - SkinFrom];
            broken.At(at - n * 0.15f, new BrokenCliffs.Seen(), out var place);
            bool worn = place.piece != null && place.piece.Leaf(place.leaf).worn;
            return w.side == RockSide.Ground ? broken.Heap(at.x, at.z) > broken.Drawn(at.x, at.z) - 0.6f ? new Glow(0.1f, 0.1f, 0.5f) : sp > 0.5f ? new Glow(0.8f, 0.1f, 0.05f) : new Glow(0.1f, 0.5f, 0.1f) : w.side == RockSide.Heap ? new Glow(0.5f, 0.4f, 0.1f) : sp > 0.05f ? new Glow(0.6f, 0.1f, 0.1f) : w.scar ? new Glow(0.5f, 0.5f, 0.5f) : worn ? new Glow(0.1f, 0.3f, 0.6f) : new Glow(0.5f, 0.1f, 0.5f);
        }
        if (grey) return new Glow(0.3f, 0.3f, 0.3f);
        float grain = far < 160f ? 0.5f * N((at.x + at.y) / 0.22f, (at.z - at.y) / 0.22f, 71) + 0.7f * N((at.x + at.y) / 0.9f, (at.z + at.y * 0.4f) / 0.8f, 72) : 0f, broad = N((at.x + 0.6f * at.z) / 14f, (at.y + 0.5f * at.z) / 11f, 73);
        if (mark >= StoneMark && mark < SkinFrom)
        {
            var c = Linear(tint);
            float bright = Mathf.Max(0.05f, (c.r + c.g + c.b) / 3f);
            Glow of = c * Mathf.Clamp(0.95f, 0.08f / bright, 0.45f / bright);
            of = of * (0.55f + 0.9f * Seeded.Unit(isle.seed, 16660, mark) + 0.2f * grain);
            return at.y < CliffTide.WetTo ? Tide(of, at, n, broad, of * 0.6f) : Mix(of, Linear(isle.biome.Look(IslandGround.Mid).colour) * 0.5f, Mathf.Clamp01((n.y - 0.8f) * 4f) * Mathf.Clamp01(broad + 0.2f));
        }
        if (mark == TreeMark) return Linear(isle.biome.Look(IslandGround.Low).colour) * (0.45f + 0.1f * broad);
        var cliff = Linear(tint);
        if (mark == GroundMark || faces[mark - SkinFrom].side == RockSide.Ground && n.y > 0.7f)
        {
            var g = isle.GroundAt(new Vector2(at.x, at.z), at.y, n.y, out float sand);
            if (g == IslandGround.Cliff && mark != GroundMark) g = IslandGround.Mid;
            if (n.y < 0.7f && at.y > 0f) g = IslandGround.Cliff;
            var c = sand > 0f && n.y > 0.8f ? Linear(isle.biome.Look(IslandGround.Beach).colour) : Linear(isle.biome.Look(g).colour);
            return c * (0.62f + 0.14f * grain + 0.12f * broad);
        }
        var f = faces[mark - SkinFrom];
        float light = Mathf.Max(0.05f, (cliff.r + cliff.g + cliff.b) / 3f), was = (kind.old.r + kind.old.g + kind.old.b) / 3f;
        var toned = cliff * Mathf.Clamp(0.9f, 0.07f / light, 0.42f / light);
        Glow old = Mix(toned * 1.3f, new Glow(1f, 0.98f, 0.93f) * (light * 1.6f), 0.3f), stain = toned * 0.5f, fresh = toned * 0.5f, softly = new Glow(toned.r * 1.12f, toned.g * 0.86f, toned.b * 0.7f);
        if (f.side == RockSide.Heap)
        {
            var fill = Mix(old, fresh, f.young / 8f) * (0.6f + 0.09f * f.tone + 0.2f * grain);
            float green = f.young > 0 ? 0f : Mathf.Clamp01((at.y - 2.2f) / 2f + broad + 0.5f * grain) * Mathf.Clamp01((n.y - 0.55f) * 4f) * (f.tone > 5 ? 0.15f : 0.85f);
            return Mix(Tide(fill, at, n, broad, stain), Linear(isle.biome.Look(IslandGround.Mid).colour) * 0.5f, green);
        }
        float run = N((at.x + at.z) / 2.1f, at.y / 34f, 74) + 0.6f * N((at.x + at.z) / 0.7f, at.y / 15f, 75);
        float young = f.scar ? f.young / 4f : 0f;
        var rock = Mix(old, softly, f.soft ? 0.5f + 0.3f * broad : 0f) * (0.8f + 0.28f * f.tone / 7f + 0.14f * broad + 0.16f * grain);
        rock = Mix(rock, stain, Mathf.Clamp01(0.32f + 0.75f * run + 0.3f * broad) * Mathf.Clamp01(1f - Mathf.Abs(n.y)) * 0.72f * (1f - young));
        rock = Mix(rock, fresh * (0.9f + 0.18f * grain + 0.07f * broad), young * 0.8f);
        float grass = Mathf.Clamp01((n.y - 0.66f + 0.13f * broad + 0.1f * grain) * 6f) * Mathf.Clamp01((at.y - 4f) / 5f) * (1f - 0.9f * young);
        rock = Mix(rock, Linear(isle.biome.Look(IslandGround.High).colour) * (0.55f + 0.2f * grain), grass * 0.85f);
        return Tide(rock, at, n, broad, stain);
    }

    static Glow Tide(Glow rock, Vector3 at, Vector3 n, float broad, Glow stain)
    {
        float wet = CliffTide.Wet(at), weed = CliffTide.Weed(at, n);
        return Mix(Mix(rock, stain * 0.55f, wet * 0.85f), new Glow(0.03f, 0.036f, 0.01f), weed);
    }

    public static (Vector3 foot, Vector3 face, Vector3 outward, float tall) Face(BrokenCliffsIsle isle, BrokenCliffs broken)
    {
        int n = isle.n;
        float most = 0f;
        (Vector3, Vector3, Vector3, float) best = default;
        float H(Vector2 p) => broken.Drawn(p.x, p.y);
        for (int j = 2; j < n - 2; j++)
            for (int i = 2; i < n - 2; i++)
            {
                if (!broken.hole[j * (n - 1) + i]) continue;
                var p = new Vector2(i * isle.step - isle.half, j * isle.step - isle.half);
                var g = new Vector2(H(p + new Vector2(4f, 0f)) - H(p - new Vector2(4f, 0f)), H(p + new Vector2(0f, 4f)) - H(p - new Vector2(0f, 4f)));
                if (g.magnitude < 10f) continue;
                var o = -g.normalized;
                var foot = p;
                for (int k = 0; k < 40 && H(foot) > 0.3f && H(foot + o * 2f) < H(foot) - 1.2f; k++) foot += o * 2f;
                var top = p;
                for (int k = 0; k < 60 && H(top - o * 2f) > H(top) + 1.2f; k++) top -= o * 2f;
                float tall = H(top) - Mathf.Max(0f, H(foot)), sea = 0f;
                for (int k = 1; k <= 30; k++) if (H(foot + o * (k * 5f)) < 1.5f) sea++;
                float worth = Mathf.Min(tall, 70f) * (0.3f + sea / 30f) * (H(foot) > -0.5f && H(foot) < 3f ? 1.3f : 1f);
                if (worth * 2f <= most) continue;
                bool open = true;
                for (int k = 3; k <= 20 && open; k++) open = H(foot + o * (k * 50f)) < 1.5f;
                if (open) worth *= 2f;
                if (worth <= most) continue;
                most = worth;
                best = (new Vector3(foot.x, Mathf.Max(0f, H(foot)), foot.y), new Vector3(top.x, H(top), top.y), new Vector3(o.x, 0f, o.y), tall);
            }
        return best;
    }

    public static Eye[] Eyes(BrokenCliffs broken, (Vector3 foot, Vector3 face, Vector3 outward, float tall) f)
    {
        var side = new Vector3(-f.outward.z, 0f, f.outward.x);
        Vector3 On(Vector3 p, float up) => new(p.x, Mathf.Max(0f, Mathf.Max(broken.Drawn(p.x, p.z), broken.Heap(p.x, p.z))) + up, p.z);
        var middle = new Vector3(f.foot.x, f.foot.y + f.tall * 0.42f, f.foot.z);
        return new[]
        {
            new Eye("1 km", new Vector3(f.foot.x, 3.2f, f.foot.z) + f.outward * 1000f + side * 90f, middle + Vector3.up * f.tall * 0.3f, 34f),
            new Eye("150 m", On(f.foot + f.outward * 150f + side * 30f, 3.2f), middle, 58f),
            new Eye("foot", On(f.foot + f.outward * Mathf.Clamp(f.tall * 0.4f, 12f, 26f) - side * 20f, 1.65f), f.foot + side * 22f + Vector3.up * Mathf.Min(18f, f.tall * 0.4f), 74f),
            new Eye("top", new Vector3(f.face.x, f.face.y + 7f, f.face.z) - side * 22f + f.outward * 7f, f.foot + side * 16f + f.outward * 1f + Vector3.up * f.tall * 0.45f, 80f),
        };
    }

    public void Draw(Eye eye, bool low, float bearing, string path, int wide)
    {
        new Picture { eye = eye.at, look = eye.look, lens = eye.lens, wide = wide, high = wide * 9 / 16, each = 2, skies = 2, sea = 0f, sunHigh = low ? 15f : 62f, sunFrom = bearing + (low ? 38f : 40f), paint = Paint }.Draw(rays, path);
    }
}
