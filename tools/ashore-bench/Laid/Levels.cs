// How like itself every plant stays as its forms change (450): each form of each kind drawn small from eight sides and from above at the size a 1080-line picture shows it where it takes over, set beside the nearest form at the same size: how much of its cover, its outline and its colour is kept. Usage: ashorelaid levels <sheet.ppm> [--plain] [--only name,name] [--low].
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Levels
{
    const float Dots = 935f;
    const int Sides = 9;

    public sealed class Form
    {
        public string name;
        public int level;
        public ForestShapes.Shape shape, whole;
        public float from, to, cover, outline, colour, patches, off;
        public Vector3 size;
        public int sheet;
        public Form last, next;
    }

    static readonly Dictionary<int, Color[]> pictures = new();

    static Color[] Picture(int sheet) => pictures[sheet];

    static readonly Vector3 sun = new Vector3(0.5f, 0.75f, 0.35f).normalized;

    public sealed class Drawn
    {
        public int wide, high;
        public Vector4[] dots;
    }

    [ThreadStatic] static float[] keptDepth;
    [ThreadStatic] static Vector4[] keptDots;

    public static Drawn Draw(ForestShapes.Shape s, Vector3 size, int sheet, float turn, float down, float perMetre, Vector3 low, Vector3 high, bool alike = true)
    {
        int fine = Mathf.Clamp(Mathf.CeilToInt(110f / Mathf.Max(1f, (high.y - low.y) * perMetre)), 1, 10);
        float per = perMetre * fine, reach = Mathf.Max(Mathf.Max(-low.x, high.x), Mathf.Max(-low.z, high.z)) * 1.42f;
        Vector3 right = new(Mathf.Cos(turn), 0f, -Mathf.Sin(turn)), ahead = new(Mathf.Sin(turn) * Mathf.Cos(down), -Mathf.Sin(down), Mathf.Cos(turn) * Mathf.Cos(down)), up = Vector3.Cross(ahead, right);
        float bottom = low.y * Mathf.Cos(down) - reach * Mathf.Sin(down), top = high.y * Mathf.Cos(down) + reach * Mathf.Sin(down);
        int w = Mathf.CeilToInt(2f * reach * perMetre + 2f), h = Mathf.CeilToInt((top - bottom) * perMetre + 2f), W = w * fine, H = h * fine;
        if (keptDepth == null || keptDepth.Length < W * H) (keptDepth, keptDots) = (new float[W * H], new Vector4[W * H]);
        var (depth, dots) = (keptDepth, keptDots);
        Array.Fill(depth, float.MaxValue, 0, W * H);
        Array.Clear(dots, 0, W * H);
        var at = new Vector3[3];
        var picture = s.Cut ? Picture(sheet) : null;
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            for (int k = 0; k < 3; k++)
            {
                var p = Vector3.Scale(s.verts[s.tris[t + k]], size);
                at[k] = new Vector3((Vector3.Dot(p, right) + reach) * per + fine, (Vector3.Dot(p, up) - bottom) * per + fine, Vector3.Dot(p, ahead));
            }
            float area = (at[1].x - at[0].x) * (at[2].y - at[0].y) - (at[2].x - at[0].x) * (at[1].y - at[0].y);
            if (Mathf.Abs(area) < 1e-6f) continue;
            bool leaf = t >= s.CutFrom && s.Cut;
            float gone = 0f, side = 1f;
            if (!alike)
            {
                Vector3 p = Vector3.Scale(s.verts[s.tris[t]], size), q = Vector3.Scale(s.verts[s.tris[t + 1]], size), r = Vector3.Scale(s.verts[s.tris[t + 2]], size);
                side = Vector3.Dot(Vector3.Cross(q - p, r - p), ahead) < 0f ? 1f : -1f;
            }
            if (leaf)
            {
                float across = 0f, along = 0f;
                for (int k = 0; k < 3; k++) (across, along) = (across + Mathf.Repeat(s.cut[s.tris[t + k]].x, 1f) / 3f, along + Mathf.Repeat(s.cut[s.tris[t + k]].y, 1f) / 3f);
                int cell = Mathf.FloorToInt(across * CutLeaves.Across) + CutLeaves.Across * Mathf.FloorToInt(along * CutLeaves.Down);
                bool alone = cell >= (sheet >= 100 ? IslandLeaves.AloneFrom : CutLeaves.AloneOn(sheet));
                Vector3 p = Vector3.Scale(s.verts[s.tris[t]], size), q = Vector3.Scale(s.verts[s.tris[t + 1]], size), r = Vector3.Scale(s.verts[s.tris[t + 2]], size);
                float facing = Mathf.Abs(Vector3.Dot(Vector3.Cross(q - p, r - p).normalized, ahead)), soft = Mathf.Clamp01((facing - 0.2f) / 0.32f);
                gone = alone ? 0f : 0.5f * (1f - soft * soft * (3f - 2f * soft));
            }
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(at[0].x, Mathf.Min(at[1].x, at[2].x)))), x1 = Mathf.Min(W - 1, Mathf.CeilToInt(Mathf.Max(at[0].x, Mathf.Max(at[1].x, at[2].x))));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(at[0].y, Mathf.Min(at[1].y, at[2].y)))), y1 = Mathf.Min(H - 1, Mathf.CeilToInt(Mathf.Max(at[0].y, Mathf.Max(at[1].y, at[2].y))));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float b = ((px - at[0].x) * (at[2].y - at[0].y) - (at[2].x - at[0].x) * (py - at[0].y)) / area, c = ((at[1].x - at[0].x) * (py - at[0].y) - (px - at[0].x) * (at[1].y - at[0].y)) / area, a = 1f - b - c;
                    if (a < 0f || b < 0f || c < 0f) continue;
                    float z = a * at[0].z + b * at[1].z + c * at[2].z;
                    int o = y * W + x;
                    if (z >= depth[o]) continue;
                    int i = s.tris[t], j = s.tris[t + 1], l = s.tris[t + 2];
                    Color p0 = s.colors[i], p1 = s.colors[j], p2 = s.colors[l], col = new Color(p0.r * a + p1.r * b + p2.r * c, p0.g * a + p1.g * b + p2.g * c, p0.b * a + p1.b * b + p2.b * c, 0f);
                    float open = 1f;
                    if (leaf)
                    {
                        float Part(float v) => v - Mathf.Floor(v);
                        float u = Part(s.cut[i].x) * a + Part(s.cut[j].x) * b + Part(s.cut[l].x) * c, v2 = Part(s.cut[i].y) * a + Part(s.cut[j].y) * b + Part(s.cut[l].y) * c;
                        var dot = picture[Mathf.Clamp((int)(v2 * SprayPaint.High), 0, SprayPaint.High - 1) * SprayPaint.Wide + Mathf.Clamp((int)(u * SprayPaint.Wide), 0, SprayPaint.Wide - 1)];
                        if (dot.a - gone < 0.5f) continue;
                        col = new Color(col.r * dot.r, col.g * dot.g, col.b * dot.b, 0f);
                        open = 0.35f + 0.65f * (Mathf.Floor(s.cut[i].x) * a + Mathf.Floor(s.cut[j].x) * b + Mathf.Floor(s.cut[l].x) * c) / CutLeaves.Steps;
                    }
                    var n = s.normals[i] * a + s.normals[j] * b + s.normals[l] * c;
                    n = new Vector3(n.x / size.x, n.y / size.y, n.z / size.z).normalized * side;
                    float lit = 0.75f * Mathf.Max(0f, Vector3.Dot(n, sun)) + 0.35f * open * (0.65f + 0.35f * n.y);
                    depth[o] = z;
                    dots[o] = new Vector4(col.r * lit, col.g * lit, col.b * lit, 1f);
                }
        }
        var made = new Drawn { wide = w, high = h, dots = new Vector4[w * h] };
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++) 
            {
                var d = dots[y * W + x];
                int o = y / fine * w + x / fine;
                float e = 1f / (fine * fine);
                made.dots[o] = new Vector4(made.dots[o].x + d.x * e, made.dots[o].y + d.y * e, made.dots[o].z + d.z * e, made.dots[o].w + d.w * e);
            }
        return made;
    }

    static (Vector3, Vector3) Box(ForestShapes.Shape s, Vector3 size)
    {
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        foreach (var v in s.verts) (lo, hi) = (Vector3.Min(lo, Vector3.Scale(v, size)), Vector3.Max(hi, Vector3.Scale(v, size)));
        return (lo, hi);
    }

    static (float turn, float down) Way(int k) => k < Sides ? (k * 2f * Mathf.PI / Sides + 0.2f, 0.12f) : (k * 2.1f, k == Sides ? 0.8f : 1.35f);

    public static void Weigh(Form f)
    {
        var (lo, hi) = Box(f.whole, f.size);
        var (lo2, hi2) = Box(f.shape, f.size);
        (lo, hi) = (Vector3.Min(lo, lo2), Vector3.Max(hi, hi2));
        float per = PerMetre(f, hi.y - lo.y), cover = 0f, covered = 0f, both = 0f, either = 0f, off = 0f, told = 0f, meant = 0f;
        Vector3 a = Vector3.zero, b = Vector3.zero;
        for (int k = 0; k < Sides + 2; k++)
        {
            var (turn, down) = Way(k);
            var x = Draw(f.whole, f.size, f.sheet, turn, down, per, lo, hi, Alike(f));
            var y = Draw(f.shape, f.size, f.sheet, turn, down, per, lo, hi);
            for (int i = 0; i < x.dots.Length; i++)
            {
                Vector4 p = x.dots[i], q = y.dots[i];
                covered += p.w;
                cover += q.w;
                both += Mathf.Min(p.w, q.w);
                either += Mathf.Max(p.w, q.w);
                a += new Vector3(p.x, p.y, p.z);
                b += new Vector3(q.x, q.y, q.z);
                off += Mathf.Abs(p.w - q.w);
                float inside = Mathf.Min(p.w, q.w);
                if (inside < 0.5f) continue;
                told += Mathf.Abs(Light(p) - Light(q)) * inside;
                meant += inside;
            }
        }
        f.cover = cover / covered;
        f.patches = 255f * told / Mathf.Max(meant, 1e-4f);
        f.outline = both / either;
        a /= Mathf.Max(covered, 1e-4f);
        b /= Mathf.Max(cover, 1e-4f);
        float Seen(float v) => Mathf.Pow(Mathf.Max(v, 0f), 1f / 2.2f);
        f.colour = new Vector3(Seen(a.x) - Seen(b.x), Seen(a.y) - Seen(b.y), Seen(a.z) - Seen(b.z)).magnitude * 255f;
        f.off = 1f - f.outline + f.colour / 60f;
    }

    static float Light(Vector4 p) => Mathf.Pow(Mathf.Max(0.2126f * p.x + 0.7152f * p.y + 0.0722f * p.z, 0f) / p.w, 1f / 2.2f);

    static Vector3 Seen(Vector3 c) => new(Mathf.Pow(Mathf.Max(c.x, 0f), 1f / 2.2f), Mathf.Pow(Mathf.Max(c.y, 0f), 1f / 2.2f), Mathf.Pow(Mathf.Max(c.z, 0f), 1f / 2.2f));

    sealed class Views
    {
        readonly Form form;
        readonly Vector3 lo, hi;
        readonly float per;
        readonly Drawn[] whole;
        readonly Vector3 mean;
        readonly float covered;

        public Views(Form f)
        {
            form = f;
            (lo, hi) = Box(f.whole, f.size);
            var room = (hi - lo) * 0.12f;
            (lo, hi) = (lo - room, hi + room);
            per = PerMetre(f, hi.y - lo.y);
            whole = Enumerable.Range(0, Sides + 2).Select(k => Draw(f.whole, f.size, f.sheet, Way(k).turn, Way(k).down, per, lo, hi, Alike(f))).ToArray();
            foreach (var d in whole)
                foreach (var p in d.dots)
                {
                    covered += p.w;
                    mean += new Vector3(p.x, p.y, p.z);
                }
            mean /= Mathf.Max(covered, 1e-4f);
        }

        public (float off, float cover, float outline, float colour, Vector3 mend) Of(ForestShapes.Shape shape)
        {
            float cover = 0f, both = 0f, either = 0f, worst = 1f;
            var seen = Vector3.zero;
            for (int k = 0; k < whole.Length; k++)
            {
                float bothHere = 0f, eitherHere = 0f;
                var y = Draw(shape, form.size, form.sheet, Way(k).turn, Way(k).down, per, lo, hi);
                for (int i = 0; i < y.dots.Length; i++)
                {
                    Vector4 p = whole[k].dots[i], q = y.dots[i];
                    cover += q.w;
                    bothHere += Mathf.Min(p.w, q.w);
                    eitherHere += Mathf.Max(p.w, q.w);
                    seen += new Vector3(q.x, q.y, q.z);
                }
                both += bothHere;
                either += eitherHere;
                worst = Mathf.Min(worst, bothHere / Mathf.Max(eitherHere, 1e-4f));
            }
            seen /= Mathf.Max(cover, 1e-4f);
            float outline = both / either, colour = (Seen(mean) - Seen(seen)).magnitude * 255f;
            return (1f - 0.5f * (outline + worst) + colour / 60f + 0.35f * Mathf.Abs(cover / covered - 1f), cover / covered, outline, colour, new Vector3(mean.x / Mathf.Max(seen.x, 1e-5f), mean.y / Mathf.Max(seen.y, 1e-5f), mean.z / Mathf.Max(seen.z, 1e-5f)));
        }
    }

    static bool Alike(Form f) => !f.name.StartsWith("plant") && !f.name.StartsWith("forest");

    static float PerMetre(Form f, float high) => Mathf.Min(Dots / f.from, 110f / Mathf.Max(high, 0.05f));

    static float Top(ForestShapes.Shape s) => s.verts.Max(v => v.y);

    static int Budget(Form f)
    {
        int most = f.name.StartsWith("plant") ? PlantTris : Mathf.Max(f.shape.Tris, f.to >= 1400f ? 26 : f.name.StartsWith("flora") ? Mathf.Min(32, f.whole.Tris / 5 - 1) : f.to >= 400f ? 20 : 0);
        return f.level == 2 ? Mathf.Min(most, f.last.shape.Tris) : most;
    }

    static ForestShapes.Shape FarOf(Form f, PlantAfar.Recipe recipe) =>
        f.sheet < 100 ? PlantAfar.Of(f.whole, f.shape, recipe) : LeafedWood.Kept((LeafSheet)(f.sheet - 100), f.shape, plain => PlantAfar.Of(LeafedWood.Without((LeafSheet)(f.sheet - 100), f.whole), plain, recipe));

    static (PlantAfar.Recipe recipe, float off, ForestShapes.Shape shape) Fitted(Form f, Views views)
    {
        (PlantAfar.Recipe, float off, ForestShapes.Shape) best = (default, float.MaxValue, null);
        float before = f.name.StartsWith("plant") ? float.MaxValue : Scene.AreaOf(f.shape);
        int most = Budget(f), least = f.next == null ? 0 : Budget(f.next);
        var tried = new List<(int leaves, int limbs)>();
        foreach (int limbs in f.to >= 1400f ? new[] { PlantAfar.PlainWood, 0, 3, 7, PlantAfar.Straight, PlantAfar.Straight + 3, PlantAfar.Straight + 4 } : new[] { PlantAfar.PlainWood, 0, 3, 7 })
        {
            var bare = FarOf(f, new PlantAfar.Recipe(0, limbs, 0, 1f, Color.white));
            int leaves = (most - bare.Tris) / 2;
            if (leaves >= 2 && !tried.Contains((leaves, limbs))) tried.Add((leaves, limbs));
        }
        void Try(int leaves, int limbs, int seed, float grow)
        {
            var mend = Color.white;
            for (int round = 0; round < 2; round++)
            {
                var recipe = new PlantAfar.Recipe(leaves, limbs, seed, grow, mend);
                var made = FarOf(f, recipe);
                if (made.Tris == 0 || made.Tris < least || made.Tris > most || Top(made) < LeastHigh * Top(f.whole)) return;
                var got = views.Of(made);
                if (limbs == PlantAfar.PlainWood) got.off += OldTrunk;
                got.off += Paid * Mathf.Max(0f, Scene.AreaOf(made) / before - 1f);
                if (got.off < best.off) best = (recipe, got.off, made);
                mend = new Color(R(mend.r * got.mend.x), R(mend.g * got.mend.y), R(mend.b * got.mend.z));
            }
        }
        float R(float v) => Mathf.Round(Mathf.Clamp(v, 0.45f, 1.9f) * 100f) / 100f;
        foreach (var (leaves, limbs) in tried)
            foreach (float grow in new[] { 0.55f, 0.75f, 0.95f, 1.15f }) Try(leaves, limbs, 1, grow);
        if (best.Item3 == null) return best;
        for (int seed = 2; seed < (f.to >= 1400f ? 14 : 7); seed++) Try(best.Item1.leaves, best.Item1.limbs, seed, best.Item1.grow);
        foreach (float grow in new[] { 0.9f, 1.1f }) Try(best.Item1.leaves, best.Item1.limbs, best.Item1.seed, R(best.Item1.grow * grow));
        return best;
    }

    const float Better = 0.88f;
    const float OldTrunk = 0.08f, Paid = 0.35f, LeastHigh = 0.85f;
    const int PlantTris = 40;

    static void Fit(string file, List<Form> all)
    {
        var kept = new (string line, string said)[all.Count];
        var fitted = new ForestShapes.Shape[all.Count];
        Parallel.For(0, all.Count, i =>
        {
            var f = all[i];
            if (f.level == 0 || f.name.StartsWith("plant Thicket")) return;
            if (CutLeaves.On && !f.whole.Cut && !f.name.StartsWith("leafed")) return;
            var views = new Views(f);
            float was = f.name.StartsWith("plant") ? 9f : views.Of(f.shape).off;
            if (was < 0.5f && !f.whole.Cut) return;
            var (r, off, shape) = Fitted(f, views);
            string key = $"{f.name} {f.level}{(f.whole.Cut && !f.name.StartsWith("leafed") ? PlantAfarKept.CutWord : "")}";
            if (shape == null || off > was * Better)
            {
                if (key.EndsWith(PlantAfarKept.CutWord)) kept[i] = ($"        [\"{key}\"] = default,", null);
                return;
            }
            kept[i] = (FormattableString.Invariant($"        [\"{key}\"] = new({r.leaves}, {r.limbs}, {r.seed}, {r.grow:0.##}f, new({r.mend.r:0.##}f, {r.mend.g:0.##}f, {r.mend.b:0.##}f)),"), $"{f.name}\t{f.level}\t{f.shape.Tris}\t{shape.Tris}\t{was:0.00}\t{off:0.00}");
            fitted[i] = shape;
        });
        for (int i = 0; i < all.Count; i++) all[i].shape = fitted[i] ?? all[i].shape;
        File.WriteAllLines(file, kept.Where(k => k.line != null).Select(k => k.line));
        foreach (var k in kept.Where(k => k.said != null)) Console.WriteLine(k.said);
    }

    static readonly Dictionary<FloraKind, Vector3> sizes = new()
    {
        [FloraKind.Naupaka] = new(2.2f, 1.2f, 2.2f), [FloraKind.TreeHeliotrope] = new(7f, 5.4f, 7f), [FloraKind.TropicalAlmond] = new(8.5f, 9.5f, 8.5f), [FloraKind.BeachMahogany] = new(11f, 9f, 11f),
        [FloraKind.Breadfruit] = new(9f, 12f, 9f), [FloraKind.Ti] = new(1.6f, 2.3f, 1.6f), [FloraKind.Croton] = new(1.6f, 1.5f, 1.6f), [FloraKind.RedHibiscus] = new(2.8f, 2.6f, 2.8f), [FloraKind.Frangipani] = new(5f, 4f, 5f),
        [FloraKind.Banana] = new(3.6f, 4f, 3.6f), [FloraKind.BirdsNestFern] = new(1.6f, 0.8f, 1.6f), [FloraKind.Ginger] = new(1.8f, 2.2f, 1.8f), [FloraKind.Heliconia] = new(2f, 2.4f, 2f), [FloraKind.BeachHibiscus] = new(9f, 4.5f, 9f),
        [FloraKind.DwarfOhia] = new(1.4f, 1.4f, 1.4f), [FloraKind.Amau] = new(1.4f, 1f, 1.4f), [FloraKind.Lichen] = new(0.8f, 0.05f, 0.8f),
    };

    static IEnumerable<Form> Forms(string name, Vector3 size, int sheet, params (ForestShapes.Shape shape, float to)[] levels)
    {
        Form before = null;
        for (int l = 0; l < levels.Length; l++)
        {
            var form = new Form { name = name, level = l, size = size, sheet = sheet, whole = levels[0].shape, shape = levels[l].shape, from = l == 0 ? Mathf.Min(levels[0].to, 60f) : levels[l - 1].to, to = levels[l].to, last = before };
            if (before != null) before.next = form;
            before = form;
            yield return form;
        }
    }

    public static List<Form> All(string[] only)
    {
        bool Asked(string name) => only == null || only.Any(o => name.StartsWith(o, StringComparison.OrdinalIgnoreCase));
        var all = new List<Form>();
        foreach (var k in FloraStand.Kinds)
            for (int s = 0; s < FloraStand.ShapesOf(k); s++)
                if (Asked("flora " + k))
                {
                    var whole = FloraStand.Make(k, s, true);
                    all.AddRange(Forms($"flora {k} {s}", sizes[k], whole.cutSheet, (whole, FloraStand.WholeTo(k)), (FloraStand.Make(k, s, false), FloraStand.FarTo(k))));
                }
        PlantStand.Prepare();
        foreach (var (k, size) in new[] { (PlantStand.Kind.Bush, new Vector3(1.6f, 1.2f, 1.6f)), (PlantStand.Kind.FloweringBush, new Vector3(1.8f, 1.4f, 1.8f)), (PlantStand.Kind.Screwpine, new Vector3(3f, 3.4f, 3f)) })
            if (Asked("plant " + k)) all.AddRange(Forms($"plant {k} 0", size, 0, (Stands.ShapeOf(k), PlantStand.WholeTo), (PlantStand.Afar(k, Stands.ShapeOf(k)), PlantStand.AfarTo)));
        if (Asked("plant Thicket"))
        {
            var thicket = Stands.ShapeOf(PlantStand.Kind.Thicket);
            all.AddRange(Forms("plant Thicket 0", new Vector3(2.6f, 1.6f, 2.6f), 0, (thicket, PlantStand.WholeTo), (PlantStand.Middle(thicket), PlantStand.MiddleTo), (PlantStand.Afar(PlantStand.Kind.Thicket, thicket), PlantStand.AfarTo)));
        }
        foreach (ForestTrees.Kind k in Enum.GetValues(typeof(ForestTrees.Kind)))
            if (Asked("forest " + k)) all.AddRange(Forms("forest " + k, Vector3.one, 0, (ForestShapes.Of(k, true), ForestTrees.Low(k) ? TreeLevels.ShrubWholeTo : TreeLevels.ForestWholeTo), (ForestShapes.Of(k, false), ForestTrees.Low(k) ? TreeLevels.LowGrowthTo : 2500f)));
        foreach (IslandPlant k in Enum.GetValues(typeof(IslandPlant)))
            for (int s = 0; s < IslandPlantShapes.ShapesOf(k); s++)
            {
                int slot = IslandPlantStand.Slot(k, s);
                var to = IslandPlantShapes.LevelsOf(k);
                if (Asked("own " + k))
                {
                    var own = IslandPlantStand.ShapesOf(slot);
                    all.AddRange(Forms($"own {k} {s}", Vector3.one, own[0].cutSheet, (own[0], to.whole), (own[1], to.low), (own[2], to.far)));
                }
                if (CutLeaves.On)
                    foreach (LeafSheet sheet in Enum.GetValues(typeof(LeafSheet)))
                        if (Asked("leafed " + k) && IslandPlantStand.LeafedOf(slot, sheet) is { } cut) all.AddRange(Forms($"leafed {k} {s} {sheet}", Vector3.one, 100 + (int)sheet, (cut[0], to.whole), (cut[1], to.low), (cut[2], IslandPlantShapes.LeafedTo(to))));
            }
        return all;
    }

    public static void Said(string[] args)
    {
        CutLeaves.On = !args.Contains("--plain");
        TreeLevels.Off = args.Contains("--fit") || args.Contains("--was");
        int at = Array.IndexOf(args, "--only"), part = Array.IndexOf(args, "--part");
        var all = All(at < 0 ? null : args[at + 1].Split(','));
        if (part > 0)
        {
            int nth = int.Parse(args[part + 1]), of = int.Parse(args[part + 2]);
            all = all.GroupBy(f => f.name).Where((_, i) => i % of == nth).SelectMany(g => g).ToList();
        }
        foreach (int sheet in all.Where(f => f.shape.Cut || f.whole.Cut).Select(f => f.sheet).Distinct()) pictures[sheet] = sheet >= 100 ? IslandSprayPaint.Sheet((LeafSheet)(sheet - 100))[0] : SprayPaint.Sheet(sheet)[0];
        int fit = Array.IndexOf(args, "--fit");
        if (fit > 0)
        {
            Fit(args[fit + 1], all);
            Sheet(args[1], all);
            return;
        }
        Parallel.ForEach(all.Where(f => f.level > 0), Weigh);
        Console.WriteLine("form\tlevel\tfrom m\tto m\ttriangles\tof\tcover\toutline\tcolour\tpatches\toff");
        foreach (var f in all.Where(f => f.level > 0).OrderByDescending(f => f.off)) Console.WriteLine($"{f.name}\t{f.level}\t{f.from:0}\t{f.to:0}\t{f.shape.Tris}\t{f.whole.Tris}\t{f.cover:0.00}\t{f.outline:0.00}\t{f.colour:0}\t{f.patches:0.0}\t{f.off:0.00}");
        if (args.Length > 1 && !args[1].StartsWith("--")) Sheet(args[1], all);
    }

    static void Sheet(string file, List<Form> all)
    {
        const int Cell = 260, Across = 9;
        var kinds = all.GroupBy(f => f.name).ToList();
        int rows = (kinds.Count + Across / 3 - 1) / (Across / 3), W = Across * Cell, H = rows * Cell;
        var into = new Color[W * H];
        Array.Fill(into, new Color(0.3f, 0.42f, 0.6f));
        Parallel.For(0, kinds.Count, k =>
        {
            foreach (var f in kinds[k])
            {
                var (lo, hi) = Box(f.whole, f.size);
                float reach = Mathf.Max(Mathf.Max(-lo.x, hi.x), Mathf.Max(-lo.z, hi.z)) * 1.42f, per = (Cell - 14) / Mathf.Max(2f * reach, (hi.y - lo.y) + reach * 0.6f);
                var d = Draw(f.shape, f.size, f.sheet, 0.6f, 0.2f, per, lo, hi, f.level > 0 || Alike(f));
                int x0 = (k % (Across / 3) * 3 + f.level) * Cell + (Cell - d.wide) / 2, y0 = k / (Across / 3) * Cell + Cell - 6;
                for (int y = 0; y < d.high; y++)
                    for (int x = 0; x < d.wide; x++)
                    {
                        int X = x0 + x, Y = y0 - y;
                        if (X < 0 || X >= W || Y < 0 || Y >= H) continue;
                        var p = d.dots[y * d.wide + x];
                        var c = into[Y * W + X];
                        into[Y * W + X] = new Color(c.r * (1f - p.w) + p.x * 2.2f, c.g * (1f - p.w) + p.y * 2.2f, c.b * (1f - p.w) + p.z * 2.2f);
                    }
            }
        });
        using var o = new BufferedStream(File.Create(file));
        o.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {W} {H} 255\n"));
        foreach (var c in into)
            foreach (float v in new[] { c.r, c.g, c.b }) o.WriteByte((byte)(255f * Mathf.Pow(Mathf.Clamp01(v), 1f / 2.2f)));
        foreach (var (g, i) in kinds.Select((g, i) => (g, i))) Console.WriteLine($"# row {i / (Across / 3)} place {i % (Across / 3)}: {g.Key}");
    }
}
