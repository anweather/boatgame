// A whole settlement on its worked test ground as one thing for the bench to picture from an eye in it: its buildings, walls, fences, racks and works by the game's own drawing (QuarterPieces.Village: whole near the eye, plain past it), the ground as the core works it (its heights, looks and palette laid as coloured faces, fine near the eye and coarser out), the grass blades and scattered stones round the eye, and the water as a plane. Stand-ins, no game code: the ground's shading (one colour a face, no ground shader), the stones (boxes), the trees (a trunk and cards of leaves) and the water (a glossy face with a few standing ripples, how deep it lies under each point beside it).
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
        public readonly List<float> deeps = new(), shuts = new();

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

    public const float WholeAtLeast = 75f;
    const float StonesTo = 90f, BladesTo = 42f;
    const int Shades = 32;

    readonly ITestGround ground;
    readonly bool hulks;
    readonly HulkSwell swell;
    readonly SettlementPlan plan;
    readonly Dictionary<string, Plain> plain = new();
    public readonly List<KitMesh> built = new();
    public Vector3 lo, hi;

    public readonly List<(Vector3 at, float reach)> canopies = new();
    public readonly List<(Vector3 at, float size, string look)> lamps = new();

    public readonly List<(Vector3 at, float size)> smokes = new();
    public readonly List<(KitStorey room, Vector3 corner, Quaternion turn, float mirrored)> rooms = new();
    readonly bool home;
    readonly string key;

    public IEnumerable<Plain> Plains => plain.Values;

    public float WaterLevel => ground.Water;

    void Lit(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        foreach (var l in r.storeys) rooms.Add((l, corner, turn, mirrored ? r.frontage : float.NaN));
        Vector3 W(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var c in r.canopies) canopies.Add((W(c.at), c.reach));
        foreach (var g in r.glows.Where(g => g.look == CityLooks.SmokeHole)) smokes.Add((W(g.at), g.size.x));
        foreach (var g in r.glows.Where(g => g.look != CityLooks.SmokeHole)) lamps.Add((W(g.at), Mathf.Max(g.size.x, g.size.z), g.look));
    }

    public Scene(string key, Vector2 eye, Vector2 at, float reach, float wholeTo = WholeAtLeast, bool home = false)
    {
        this.home = home;
        this.key = key;
        plan = TestGroundVillages.Plan(key);
        ground = TestGrounds.Use(key);
        hulks = HulkLanding.Has(key);
        swell = hulks ? HulkLanding.SwellOf(key) : HulkSwell.Calm;
        SettlementPlan Part(Func<Vector2, bool> holds)
        {
            var p = new SettlementPlan(key);
            p.buildings.AddRange(plan.buildings.Where(b => holds(b.at)));
            p.bounds.AddRange(plan.bounds.Where(b => holds(b.line[0])));
            p.gates.AddRange(plan.gates.Where(g => holds(g.at)));
            p.racks.AddRange(plan.racks.Where(r => holds(r.from)));
            p.boats.AddRange(plan.boats.Where(b => holds(b.at)));
            p.things.AddRange(plan.things.Where(t => holds(t.at)));
            p.pieces.AddRange(plan.pieces.Where(t => holds(new Vector2(t.corner.x, t.corner.z))));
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
        foreach (var b in plan.buildings.Where(b => b.kit != null))
        {
            var (corner, turn) = QuarterPieces.Stood(b, key);
            Lit(QuarterPieces.Kinds(b), corner, turn, b.mirrored);
        }
        foreach (var (recipe, corner, turn) in plan.pieces) Lit(recipe, corner, Quaternion.Euler(0f, turn, 0f), false);
        Ground(eye);
        Water(eye);
        Scattered(eye);
        Blades(eye);
        Glows(eye, reach);
    }

    void Glows(Vector2 eye, float reach)
    {
        var lamps = Skin("lamp glow", "", new Color(1f, 0.8f, 0.52f), 0f, true);
        var panes = Skin("window glow", "", new Color(1f, 0.76f, 0.44f), 0f, true);
        void Lit(KitRecipe r, Vector3 corner, Quaternion turn, float mirror)
        {
            foreach (var g in r.glows.Where(g => g.look != CityLooks.SmokeHole))
            {
                var at = g.at;
                if (!float.IsNaN(mirror)) at.x = mirror - at.x;
                at = corner + turn * at;
                if (Vector2.Distance(eye, new Vector2(at.x, at.z)) > reach) continue;
                if (g.shape != SolidShape.Box) Ball(lamps, at, g.size * 0.62f, 8);
                else if (!hulks)
                {
                    Vector3 up = Vector3.up * (g.size.y * 0.5f), side = turn * (g.size.x > g.size.z ? Vector3.right * (g.size.x * 0.5f) : Vector3.forward * (g.size.z * 0.5f)), n = Vector3.Cross(side, up).normalized;
                    panes.Face(at - side - up, at + side - up, at + side + up, n, n, n);
                    panes.Face(at - side - up, at + side + up, at - side + up, n, n, n);
                }
            }
        }
        foreach (var (recipe, corner, turn) in plan.pieces) Lit(recipe, corner, Quaternion.Euler(0f, turn, 0f), float.NaN);
        foreach (var h in plan.buildings.Where(b => b.kit != null))
        {
            var (corner, turn) = QuarterPieces.Stood(h, key);
            Lit(QuarterPieces.Kinds(h), corner, turn, h.mirrored ? h.wide : float.NaN);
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

    void Ground(Vector2 eye)
    {
        var rings = new (float from, float to, float step, float under)[] { (0f, 11f, 0.12f, 0f), (10.8f, 34f, 0.35f, 0.01f), (33f, 120f, 1f, 0.03f), (118f, 420f, 3f, 0.1f), (416f, 1500f, 8f, 0.4f) }.Take(home ? 3 : 5);
        foreach (var (from, to, step, under) in rings)
        {
            int i0 = Mathf.Max(0, Mathf.FloorToInt((eye.x - to) / step)), i1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((eye.x + to) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((eye.y - to) / step)), j1 = Mathf.Min(Mathf.FloorToInt(ground.Size / step) - 1, Mathf.CeilToInt((eye.y + to) / step));
            if (i1 < i0 || j1 < j0) continue;
            var heights = new float[i1 - i0 + 4, j1 - j0 + 4];
            _ = ground.Height(eye.x, eye.y);
            System.Threading.Tasks.Parallel.For(0, heights.GetLength(0), i =>
            {
                for (int j = 0; j < heights.GetLength(1); j++) heights[i, j] = ground.Height(Mathf.Clamp((i0 + i - 1) * step, 0f, ground.Size), Mathf.Clamp((j0 + j - 1) * step, 0f, ground.Size));
            });
            var colours = new Color[i1 - i0 + 1, j1 - j0 + 1];
            bool Laid(int i, int j)
            {
                float d = Vector2.Distance(eye, new Vector2((i + 0.5f) * step, (j + 0.5f) * step));
                return d >= from && d <= to && Mathf.Max(heights[i - i0 + 1, j - j0 + 1], heights[i - i0 + 2, j - j0 + 2]) > ground.Water - 1.5f;
            }
            System.Threading.Tasks.Parallel.For(i0, i1 + 1, i =>
            {
                for (int j = j0; j <= j1; j++)
                {
                    if (!Laid(i, j)) continue;
                    float x = (i + 0.5f) * step, z = (j + 0.5f) * step;
                    bool flats = ground.Palette.wet.g <= ground.Palette.wet.r && ground.Height(x, z) < ground.Water + 0.7f;
                    float jog = flats ? 0f : Mathf.Min(0.45f, step * 1.5f);
                    var c = ground.Palette.Of(TestGrounds.LookAt(ground, x + jog * TestGround.Hash(i, j, 9105), z + jog * TestGround.Hash(i, j, 9107)));
                    float grain = 1f + 0.1f * TestGround.Noise(x / 3f, z / 3f, 9101) + 0.08f * TestGround.Noise(x / 0.35f, z / 0.35f, 9102) + (flats ? 0.012f : 0.05f) * TestGround.Hash(i, j, 9103);
                    colours[i - i0, j - j0] = new Color(c.r * grain, c.g * grain, c.b * grain);
                }
            });
            Vector3 P(int i, int j) => new(i * step, heights[i - i0 + 1, j - j0 + 1] - under, j * step);
            Vector3 N(int i, int j)
            {
                int a = i - i0 + 1, b = j - j0 + 1;
                float dx = heights[Mathf.Min(a + 1, heights.GetLength(0) - 1), b] - heights[a - 1, b], dz = heights[a, Mathf.Min(b + 1, heights.GetLength(1) - 1)] - heights[a, b - 1];
                return new Vector3(-dx, 2f * step, -dz).normalized;
            }
            for (int i = i0; i <= i1; i++)
                for (int j = j0; j <= j1; j++)
                {
                    if (!Laid(i, j)) continue;
                    bool gleams = ground.Palette.wet.g <= ground.Palette.wet.r && heights[i - i0 + 1, j - j0 + 1] < ground.Water + 0.32f + 0.2f * TestGround.Noise(i * step / 2.5f, j * step / 2.5f, 9111);
                    var s = Shade(gleams ? "wet ground" : "ground", "Earth", colours[i - i0, j - j0], gleams ? 0.62f : 0.05f);
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                }
        }
    }

    void Water(Vector2 eye)
    {
        var open = Skin("water", "", hulks ? new Color(0.13f, 0.215f, 0.225f) : new Color(0.17f, 0.25f, 0.28f), 0.9f);
        foreach (var (from, to, step) in new[] { (0f, 66f, 0.5f), (57f, 1400f, 5f) }.Take(home ? 1 : 2))
        {
            int n = Mathf.CeilToInt(to / step), ox = Mathf.FloorToInt(eye.x / step), oz = Mathf.FloorToInt(eye.y / step);
            Vector3 P(int i, int j) => new(i * step, ground.Water + swell.At(j * step) - (step > 1f ? 0.03f : 0f), j * step);
            Vector3 N(int i, int j)
            {
                float x = i * step, z = j * step, d = Vector2.Distance(eye, new Vector2(x, z)), calm = 0.024f / (1f + d / 60f) * Mathf.Clamp01(1.4f - d / 180f);
                float a = Mathf.Cos(x * 1.9f + z * 0.7f + 2f * TestGround.Noise(x / 6f, z / 6f, 9201)), b = Mathf.Cos(z * 2.3f - x * 0.6f + 2f * TestGround.Noise(x / 5f, z / 5f, 9203));
                return new Vector3(a * calm, 1f, b * calm - (swell.At(z + 0.5f) - swell.At(z - 0.5f))).normalized;
            }
            for (int i = ox - n; i <= ox + n; i++)
                for (int j = oz - n; j <= oz + n; j++)
                {
                    float x = (i + 0.5f) * step, z = (j + 0.5f) * step, d = Vector2.Distance(eye, new Vector2(x, z));
                    if (d < from || d > to) continue;
                    if (x > 0f && z > 0f && x < ground.Size && z < ground.Size && step < 1f && ground.Height(x, z) > ground.Water + 0.6f) continue;
                    var s = open;
                    s.Face(P(i, j), P(i + 1, j), P(i + 1, j + 1), N(i, j), N(i + 1, j), N(i + 1, j + 1));
                    s.Face(P(i, j), P(i + 1, j + 1), P(i, j + 1), N(i, j), N(i + 1, j + 1), N(i, j + 1));
                    for (int k = s.deeps.Count; k < s.vertices.Count; k++) { s.deeps.Add(Deep(s.vertices[k].x, s.vertices[k].z)); s.shuts.Add(hulks ? HulkLanding.Shut(new Vector2(s.vertices[k].x, s.vertices[k].z)) : 0f); }
                }
        }
    }

    float Deep(float x, float z) => x < 0f || z < 0f || x > ground.Size || z > ground.Size ? 9f : ground.Water - ground.Height(x, z);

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

    static float Of(float lo, float hi, int k, TestTree t, int salt) => Mathf.Lerp(lo, hi, 0.5f + 0.5f * TestGround.Hash(k, Mathf.RoundToInt(t.foot.x * 11f + t.foot.z * 5f), salt));

    public static void Tapered(Plain s, Vector3 a, Vector3 b, float ra, float rb, int sides)
    {
        var y = (b - a).normalized;
        var x = Vector3.Cross(y, Mathf.Abs(y.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var z = Vector3.Cross(x, y);
        for (int i = 0; i < sides; i++)
        {
            float p = 6.2832f * i / sides, q = 6.2832f * (i + 1f) / sides;
            Vector3 np = x * Mathf.Cos(p) + z * Mathf.Sin(p), nq = x * Mathf.Cos(q) + z * Mathf.Sin(q);
            s.Face(a + np * ra, b + np * rb, b + nq * rb, np, np, nq);
            s.Face(a + np * ra, b + nq * rb, a + nq * ra, np, nq, nq);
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

    public float FloorAt(float x, float z) => x < 0f || z < 0f || x > ground.Size || z > ground.Size ? ground.Water : Mathf.Max(ground.Water, ground.Height(x, z));
}
