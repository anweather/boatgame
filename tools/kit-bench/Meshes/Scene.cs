// A whole settlement on its worked test ground as one thing for the bench to picture from an eye in it: its buildings, walls, fences, racks and works by the game's own drawing (QuarterPieces.Village: whole near the eye, plain past it), the ground as the core works it (its heights, fine near the eye and coarser out, under a painting of its looks and palette a ring), the grass blades and scattered stones round the eye, and the water as a plane. Stand-ins, no game code: the ground's shading (a painting a ring, no ground shader), the stones (boxes), the trees (a trunk and cards of leaves) and the water (a glossy face with a few standing ripples).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Scene
{
    public sealed class Plain
    {
        public string look, paint;
        public Color colour;
        public float smoothness = -1f;
        public bool twoSided;
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<int> triangles = new();
        public GroundPainting painted;

        public void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc)
        {
            int at = vertices.Count;
            bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a), na) < 0f;
            vertices.Add(a);
            vertices.Add(turned ? c : b);
            vertices.Add(turned ? b : c);
            normals.Add(na);
            normals.Add(turned ? nc : nb);
            normals.Add(turned ? nb : nc);
            for (int i = 0; i < 3; i++) triangles.Add(at + i);
        }
    }

    public sealed class GroundPainting
    {
        public string name;
        public Vector2 from;
        public float across;
        public int size;
        public Color[] pixels;

        public Vector2 At(Vector3 p) => new((p.x - from.x) / across, (p.z - from.y) / across);
    }

    public const float WholeAtLeast = 75f;
    const float StonesTo = 90f, BladesTo = 42f;
    const int Shades = 32;

    readonly ITestGround ground;
    readonly Dictionary<string, Plain> plain = new();
    public readonly List<KitMesh> built = new();
    public Vector3 lo, hi;

    public readonly List<(Vector3 at, float reach)> canopies = new();
    public readonly List<(Vector3 at, float size, string look)> lamps = new();

    public readonly List<(KitStorey room, Vector3 corner, Quaternion turn, float mirrored)> rooms = new();
    readonly bool home;
    readonly float time;
    readonly bool hovers;

    public IEnumerable<Plain> Plains => plain.Values;

    void Lit(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        foreach (var l in r.storeys) rooms.Add((l, corner, turn, mirrored ? r.frontage : float.NaN));
        Vector3 W(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var c in r.canopies) canopies.Add((W(c.at), c.reach));
        foreach (var g in r.glows) lamps.Add((W(g.at), Mathf.Max(g.size.x, g.size.z), g.look));
    }

    public Scene(string key, Vector2 eye, Vector2 at, float reach, float wholeTo = WholeAtLeast, bool home = false, int hour = 0, float time = 0f, bool hovers = false)
    {
        this.home = home;
        this.hovers = hovers;
        this.time = key == GiantLanding.Key ? time : 0f;
        var plan = TestGroundVillages.Plan(key);
        ground = TestGrounds.Use(key);
        SettlementPlan Part(Func<Vector2, bool> holds)
        {
            var p = new SettlementPlan(key);
            p.buildings.AddRange(plan.buildings.Where(b => holds(b.at)));
            p.bounds.AddRange(plan.bounds.Where(b => holds(b.line[0])));
            p.gates.AddRange(plan.gates.Where(g => holds(g.at)));
            p.racks.AddRange(plan.racks.Where(r => holds(r.from)));
            p.boats.AddRange(plan.boats.Where(b => holds(b.at)));
            p.things.AddRange(plan.things.Where(t => holds(t.at)));
            p.pieces.AddRange(plan.pieces.Where(t => holds(new Vector2(t.corner.x, t.corner.z))).Select(t => this.time > 0f && t.recipe.type == "the shut eye" ? (GiantLandingWorks.Eye(q => ground.Height(q.x, q.y), GiantBreath.EyeOpen(this.time), GiantBreath.EyeLooksAt(this.time)), t.corner, t.turn) : t));
            return p;
        }
        float Off(Vector2 p) => Vector2.Distance(p, eye);
        built.Add(QuarterPieces.Village(Part(p => Off(p) <= wholeTo), ground.Height));
        var mid = new KitLevel(0f, 0f, QuarterPieces.Furniture, QuarterPieces.Yards, false);
        built.Add(KitMesh.LaidAs(mid, () => QuarterPieces.Village(Part(p => Off(p) > wholeTo && Off(p) <= reach), ground.Height)));
        var middle = Vector2.Lerp(eye, at, 0.5f);
        float half = Mathf.Min(reach, 40f + Vector2.Distance(eye, at));
        lo = new Vector3(middle.x - half, -4f, middle.y - half);
        hi = new Vector3(middle.x + half, 45f, middle.y + half);
        foreach (var b in plan.buildings) _ = TestGrounds.LookAt(ground, b.at.x, b.at.y);
        foreach (var b in plan.buildings.Where(b => b.kit != null)) Lit(QuarterPieces.Kinds(b), new Vector3(CottageDress.Corner(b).x, b.floor, CottageDress.Corner(b).y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        foreach (var (recipe, corner, turn) in plan.pieces) Lit(recipe, corner, Quaternion.Euler(0f, turn, 0f), false);
        Ground(eye, (at - eye).normalized);
        Water(eye);
        Scattered(eye);
        Blades(eye);
        if (hour > 0 && key == GiantLanding.Key) People(eye, new GiantTown(TestGroundVillages.Giant, plan).Folk((GiantHour)(hour - 1)));
        if (this.time > 0f) Alive();
    }

    void Alive()
    {
        var well = GiantLandingGround.Blowhole;
        float drawn = GiantBreath.Drawn(time), sunk = GiantBreath.WellDrop(time);
        var foot = new Vector3(well.x, ground.Height(well.x, well.y) + 1.4f, well.y);
        int salt = 0;
        foreach (var (at, size, mist) in GiantBreath.Spout(GiantBreath.SinceSpout(time)))
            if (mist) Leaves(Skin("the spout's mist", "", new Color(0.9f, 0.95f, 0.98f), 0.2f, true), foot + at, Vector3.one * size * 1.9f, 26, 0.035f + 0.05f * size, 97 * ++salt);
            else Ball(Skin("the spout's water", "", new Color(0.88f, 0.94f, 0.97f), 0.3f), foot + at, new Vector3(size, size * 3f, size), 6);
        var near = lamps.Select((l, k) => (l.at, sway: GiantBreath.LampSways(l.at.x, l.at.z, time, k))).ToList();
        var cells = near.GroupBy(l => (Mathf.FloorToInt(l.at.x), Mathf.FloorToInt(l.at.z))).ToDictionary(g => g.Key, g => g.ToList());
        var lift = new Dictionary<(int, int), float>();
        float Lift(Vector3 v)
        {
            float x = v.x * 0.5f, z = v.z * 0.5f;
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
            float At(int a, int b) => lift.TryGetValue((a, b), out float l) ? l : lift[(a, b)] = GiantBreath.Lift(a * 2f, b * 2f, time);
            return Mathf.Lerp(Mathf.Lerp(At(i, j), At(i + 1, j), x - i), Mathf.Lerp(At(i, j + 1), At(i + 1, j + 1), x - i), z - j);
        }
        Vector3 Moved(Vector3 v, string look)
        {
            var off = new Vector2(v.x, v.z) - well;
            float far = off.magnitude, over = v.y - foot.y;
            if (drawn != 0f && far is > 1f and < 15f && over > 0.4f && look is not null && !look.StartsWith("giant.thicket") && !look.StartsWith("giant.scale")) v += new Vector3(off.x, 0f, off.y) / far * (drawn * 0.42f * Mathf.Clamp01(over / 3f) * Mathf.Sin(Mathf.PI * Mathf.Clamp01((far - 1f) / 13f)));
            if (sunk > 0f && far < 3.5f && look == CityLooks.Slate && over < 0f) v.y -= sunk;
            if (look != null && (look.StartsWith(GiantGrowth.Pearl) || look.StartsWith(CityLooks.PearlLit)))
                for (int a = -1; a <= 1; a++)
                    for (int b = -1; b <= 1; b++)
                        if (cells.TryGetValue((Mathf.FloorToInt(v.x) + a, Mathf.FloorToInt(v.z) + b), out var here))
                            foreach (var (at, sway) in here)
                                if (Vector3.Distance(at, v) < 0.42f)
                                {
                                    v += new Vector3(sway.x, 0f, sway.y) * 0.75f;
                                    a = b = 2;
                                    break;
                                }
            return v + Vector3.up * Lift(v);
        }
        foreach (var m in built)
            foreach (var k in m.skins)
                for (int i = 0; i < k.vertices.Count; i++) k.vertices[i] = Moved(k.vertices[i], k.look);
        foreach (var p in plain.Values.Where(p => p.look != "water" && !p.look.StartsWith("the spout")))
            for (int i = 0; i < p.vertices.Count; i++) p.vertices[i] += Vector3.up * Lift(p.vertices[i]);
        for (int k = 0; k < lamps.Count; k++) lamps[k] = (lamps[k].at + new Vector3(near[k].sway.x * 0.75f, Lift(lamps[k].at), near[k].sway.y * 0.75f), lamps[k].size, lamps[k].look);
    }

    void People(Vector2 eye, List<GiantFolk> folk)
    {
        foreach (var f in folk)
        {
            if (Vector2.Distance(new Vector2(f.at.x, f.at.z), eye) < 2.2f) continue;
            foreach (var g in Rider.Of(f).grown)
            {
                var s = Skin("folk " + g.look, "", Rider.Colours[g.look], 0.12f);
                var turn = Quaternion.Euler(0f, f.turn, 0f);
                for (int i = 0; i < g.triangles.Count; i += 3)
                {
                    int a = g.triangles[i], b = g.triangles[i + 1], c = g.triangles[i + 2];
                    s.Face(f.at + turn * g.vertices[a], f.at + turn * g.vertices[b], f.at + turn * g.vertices[c], turn * g.normals[a], turn * g.normals[b], turn * g.normals[c]);
                }
            }
        }
    }

    Plain Skin(string look, string paint, Color colour, float smoothness, bool twoSided = false)
    {
        if (!plain.TryGetValue(look, out var p)) plain[look] = p = new Plain { look = look, paint = paint, colour = colour, smoothness = smoothness, twoSided = twoSided };
        return p;
    }

    Plain Shade(string what, string paint, Color c, float smoothness, bool twoSided = false)
    {
        int R(float v) => Mathf.RoundToInt(Mathf.Clamp01(v) * Shades * 2f);
        int r = R(c.r), g = R(c.g), b = R(c.b);
        return Skin($"{what} {r} {g} {b}", paint, new Color(r / (Shades * 2f), g / (Shades * 2f), b / (Shades * 2f)), smoothness, twoSided);
    }

    GroundPainting Painting(string name, Vector2 eye, Vector2 way, float from, float to, int size)
    {
        float x0 = Mathf.Max(0f, eye.x - to), z0 = Mathf.Max(0f, eye.y - to), across = Mathf.Max(Mathf.Min(ground.Size, eye.x + to) - x0, Mathf.Min(ground.Size, eye.y + to) - z0), step = across / size;
        var p = new GroundPainting { name = name, from = new Vector2(x0, z0), across = across, size = size, pixels = new Color[size * size] };
        var bed = ground.Palette.bed;
        System.Threading.Tasks.Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                float x = x0 + (i + 0.5f) * step, z = z0 + (j + 0.5f) * step;
                var off = new Vector2(x, z) - eye;
                float d = off.magnitude;
                p.pixels[j * size + i] = bed;
                if (d < from - 3f * step || d > to + 3f * step || d > 6f && Vector2.Dot(off, way) < 0.1f * d || ground.Height(x, z) < ground.Water - 1.5f) continue;
                var c = ground.Palette.Of(TestGrounds.LookAt(ground, x, z));
                float grain = 1f + 0.07f * TestGround.Noise(x / 3f, z / 3f, 9101) + 0.07f * TestGround.Noise(x / 0.35f, z / 0.35f, 9102) + 0.05f * TestGround.Noise(x / 0.09f, z / 0.09f, 9104);
                p.pixels[j * size + i] = new Color(c.r * grain, c.g * grain, c.b * grain);
            }
        });
        return p;
    }

    void Ground(Vector2 eye, Vector2 way)
    {
        var rings = new (float from, float to, float step, float under, int size)[] { (0f, 11f, 0.12f, 0f, 1024), (10.8f, 34f, 0.35f, 0.01f, 1536), (33f, 120f, 1f, 0.03f, 1536), (118f, 1200f, 3f, 0.1f, 1536) }.Take(home ? 3 : 4).ToArray();
        _ = ground.Height(eye.x, eye.y);
        _ = TestGrounds.LookAt(ground, eye.x, eye.y);
        for (int ring = 0; ring < rings.Length; ring++)
        {
            var (from, to, step, under, size) = rings[ring];
            int i0 = Mathf.Max(0, Mathf.FloorToInt((eye.x - to) / step)), i1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((eye.x + to) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((eye.y - to) / step)), j1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((eye.y + to) / step));
            if (i1 < i0 || j1 < j0) continue;
            var heights = new float[i1 - i0 + 4, j1 - j0 + 4];
            System.Threading.Tasks.Parallel.For(0, heights.GetLength(0), i =>
            {
                for (int j = 0; j < heights.GetLength(1); j++) heights[i, j] = ground.Height(Mathf.Clamp((i0 + i - 1) * step, 0f, ground.Size), Mathf.Clamp((j0 + j - 1) * step, 0f, ground.Size));
            });
            bool Laid(int i, int j)
            {
                float d = Vector2.Distance(eye, new Vector2((i + 0.5f) * step, (j + 0.5f) * step));
                return d >= from && d <= to && Mathf.Max(heights[i - i0 + 1, j - j0 + 1], heights[i - i0 + 2, j - j0 + 2]) > ground.Water - 1.5f;
            }
            Vector3 P(int i, int j) => new(i * step, heights[i - i0 + 1, j - j0 + 1] - under, j * step);
            Vector3 N(int i, int j)
            {
                int a = i - i0 + 1, b = j - j0 + 1;
                float dx = heights[Mathf.Min(a + 1, heights.GetLength(0) - 1), b] - heights[a - 1, b], dz = heights[a, Mathf.Min(b + 1, heights.GetLength(1) - 1)] - heights[a, b - 1];
                return new Vector3(-dx, 2f * step, -dz).normalized;
            }
            var s = Skin($"ground {ring}", "Earth", Color.white, 0.05f);
            s.painted = Painting($"ground{ring}", eye, way, from, to, size);
            for (int i = i0; i <= i1; i++)
                for (int j = j0; j <= j1; j++)
                {
                    if (!Laid(i, j)) continue;
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                }
        }
    }

    void Water(Vector2 eye)
    {
        var s = Skin("water", "", new Color(0.17f, 0.25f, 0.28f), 0.9f);
        foreach (var (from, to, step) in new[] { (0f, 60f, 0.5f), (50f, 1400f, 5f) }.Take(home ? 0 : 2))
        {
            int n = Mathf.CeilToInt(to / step), ox = Mathf.FloorToInt(eye.x / step), oz = Mathf.FloorToInt(eye.y / step);
            Vector3 P(int i, int j) => new(i * step, ground.Water - (step > 1f ? 0.03f : 0f), j * step);
            Vector3 N(int i, int j)
            {
                float x = i * step, z = j * step, d = Vector2.Distance(eye, new Vector2(x, z)), calm = 0.035f / (1f + d / 60f) * Mathf.Clamp01(1.4f - d / 180f);
                float a = Mathf.Cos(x * 1.9f + z * 0.7f + 2f * TestGround.Noise(x / 6f, z / 6f, 9201)), b = Mathf.Cos(z * 2.3f - x * 0.6f + 2f * TestGround.Noise(x / 5f, z / 5f, 9203));
                return new Vector3(a * calm, 1f, b * calm).normalized;
            }
            for (int i = ox - n; i <= ox + n; i++)
                for (int j = oz - n; j <= oz + n; j++)
                {
                    float x = (i + 0.5f) * step, z = (j + 0.5f) * step, d = Vector2.Distance(eye, new Vector2(x, z));
                    if (d < from || d > to) continue;
                    if (x > 0f && z > 0f && x < ground.Size && z < ground.Size && step < 1f && ground.Height(x, z) > ground.Water + 0.6f) continue;
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                }
        }
    }

    void Scattered(Vector2 eye)
    {
        var scatter = ground.Scatter();
        var r = new KitRecipe("plain", "scatter", BuildingRole.Street, true, 1f, 1f, 1);
        string[] looks = { CityLooks.Damp, CityLooks.Dulled, CityLooks.Rubble };
        int n = 0;
        foreach (var s in scatter.stones)
        {
            float d = Vector2.Distance(eye, new Vector2(s.at.x, s.at.z));
            if (d > (s.laid ? 220f : StonesTo) || (!s.laid && s.size < 0.05f + d * 0.002f)) continue;
            n++;
            string look = looks[Mathf.Clamp((int)(s.tone * 3f), 0, 2)];
            float deep = s.deep > 0f ? s.deep : 0.85f;
            r.near.Add(new KitSolid(s.laid ? SolidShape.Box : SolidShape.Dome, look, -1, s.at + Vector3.up * (s.laid ? 0f : s.size * s.flat * 0.25f), new Vector3(s.size, s.size * s.flat, s.size * deep), Quaternion.Euler(s.tilt, s.turn, 0f), 0));
        }
        var mesh = new KitMesh();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        built.Add(mesh);
        foreach (var t in scatter.trees)
        {
            float far = Vector2.Distance(eye, new Vector2(t.foot.x, t.foot.z));
            if (far > (home ? 80f : 700f) || t.kind is TestTreeKind.Log or TestTreeKind.Mat) continue;
            Tree(t, far);
        }
    }

    void Ball(Plain s, Vector3 at, Vector3 size, int sides)
    {
        Vector3 On(int i, int j)
        {
            float a = 2f * Mathf.PI * i / sides, u = Mathf.PI * j / (sides / 2) - Mathf.PI * 0.5f;
            return new Vector3(Mathf.Cos(a) * Mathf.Cos(u), Mathf.Sin(u), Mathf.Sin(a) * Mathf.Cos(u));
        }
        for (int i = 0; i < sides; i++)
            for (int j = 0; j < sides / 2; j++)
            {
                Vector3 a = On(i, j), b = On(i + 1, j), c = On(i + 1, j + 1), d = On(i, j + 1);
                Vector3 W(Vector3 v) => at + Vector3.Scale(v * (0.85f + 0.2f * TestGround.Hash(Mathf.RoundToInt(v.x * 9f + at.x * 7f), Mathf.RoundToInt(v.y * 9f + v.z * 23f + at.z * 7f), 9301)), size);
                if (j > 0) s.Face(W(a), W(b), W(c), a, b, c);
                if (j < sides / 2 - 1) s.Face(W(a), W(c), W(d), a, c, d);
            }
    }

    void Leaves(Plain s, Vector3 at, Vector3 size, int count, float leaf, int salt)
    {
        for (int k = 0; k < count; k++)
        {
            float U(int n) => 0.5f + 0.5f * TestGround.Hash(salt + k * 5 + n, Mathf.RoundToInt(at.x * 13f + at.z * 7f), 9303);
            float a = 2f * Mathf.PI * U(0), y = 2f * U(1) - 1f, r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), deep = 0.62f + 0.42f * U(2);
            var way = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
            var p = at + Vector3.Scale(way, size) * deep;
            var turn = Quaternion.Euler(360f * U(3), 360f * U(4), 77f * k);
            Vector3 u = turn * Vector3.right * leaf, v = turn * Vector3.forward * (leaf * 0.7f), n = (way + Vector3.up * 0.4f).normalized;
            s.Face(p - u, p + v, p + u, n, n, n);
            s.Face(p - u, p + u, p - v, n, n, n);
        }
    }

    void Tree(TestTree t, float far)
    {
        float tone = 0.85f + 0.5f * t.tone;
        bool conifer = t.kind == TestTreeKind.Conifer;
        var green = conifer ? new Color(0.13f * tone, 0.2f * tone, 0.1f * tone) : new Color(0.27f * tone, 0.36f * tone, 0.13f * tone);
        var leaves = Shade("leaf", "", green, 0.05f, true);
        int most = far < 60f ? 1800 : far < 160f ? 260 : 40;
        float leaf = t.crown * (far < 60f ? 0.017f : far < 160f ? 0.045f : 0.13f);
        if (t.kind == TestTreeKind.Shrub)
        {
            Leaves(leaves, t.foot + Vector3.up * (t.height * 0.4f), new Vector3(t.crown * 0.5f, t.height * 0.55f, t.crown * 0.5f), most / 2, leaf * 1.4f, 3);
            return;
        }
        if (far < 160f) Ball(Skin("bark", "", new Color(0.62f, 0.6f, 0.55f), 0.05f), t.foot + Vector3.up * (t.height * 0.4f), new Vector3(Mathf.Max(0.05f, t.girth * 0.5f), t.height * 0.5f, Mathf.Max(0.05f, t.girth * 0.5f)), 6);
        if (t.kind == TestTreeKind.Snag) return;
        for (int k = 0; k < 4; k++)
        {
            float a = 2.4f * k + t.turn, up = conifer ? 0.3f + 0.19f * k : 0.48f + 0.13f * k, wide = t.crown * 0.5f * (conifer ? 1f - 0.22f * k : k == 0 || k == 3 ? 0.62f : 0.85f);
            var off = conifer ? Vector3.zero : new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (t.crown * 0.17f);
            Leaves(leaves, t.foot + Vector3.up * (t.height * up) + off, new Vector3(wide, t.height * 0.16f, wide), most / 4, leaf, 1000 * k);
        }
    }

    void Blades(Vector2 eye)
    {
        var palette = ground.Palette;
        foreach (var b in TestGroundBlades.Around(eye, BladesTo))
        {
            float a = b.turn * Mathf.Deg2Rad;
            Vector3 side = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), lean = new Vector3(-side.z, 0f, side.x) * (b.high * b.lean);
            var c = Color.Lerp(palette.dry, palette.lush, b.lush);
            float light = 1.15f + 0.25f * TestGround.Hash(Mathf.RoundToInt(b.foot.x * 31f), Mathf.RoundToInt(b.foot.z * 31f), 9401);
            var s = Shade("blade", "", new Color(c.r * light, c.g * light, c.b * light), 0.1f, true);
            Vector3 up = Vector3.up;
            s.Face(b.foot - side * b.wide * 0.5f, b.foot + side * b.wide * 0.5f, b.foot + lean + up * b.high, up, up, up);
        }
    }

    public float FloorAt(float x, float z) => x < 0f || z < 0f || x > ground.Size || z > ground.Size ? ground.Water : Mathf.Max(ground.Water, ground.Height(x, z)) + (time > 0f && !hovers ? GiantBreath.Lift(x, z, time) : 0f);
}
