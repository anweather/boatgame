using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The towns' paint for the walk page: a recipe with painted skins is laid by the kit's own thinner (KitThin), which carries each corner's place on its painting through every level, in place of the page's; its fourth level is its hand rails, which stop a body. The body meets the near level as it is drawn, but for what gives way to it (Gives, as TownFooting says): the town's own footing lies up to 6 cm off, and shut half the giant's doors to this page's body. Sheet writes a town's paintings side by side on one picture at half their size, each with Pad dots of itself again on every side, and says where each lies. `seen` says how a look's colour is told, from 1, as the game draws it (a plank shows its texture's dark corner), to 0, as it is said to be. A look with no painting of its own can borrow one (`borrow=look,painting,metres across,metres up,how much[,walls (not on what lies level)]`): the page lays it by the metre and takes from it only what is light and dark, on the look's own colour.
public static class Paint
{
    const int Pad = 8, Half = 2, Wide = 1040;
    const float NearFrom = 5.6f, PlainFrom = 24f, FarFrom = 49f;

    public static float seen = 1f, nearer = 1f, plainer = 1f;
    static readonly (string of, float by)[] corners = { ("(lapped|stood)(white|red|ochre)", 0.356f), ("(lapped|stood)tar", 0.1f), ("(lapped|stood)(worn|old)|stiltboards(pale)?|quayboards|shelfboards|driftboards|marketboards", 0.535f), ("logwall.*|homestrands", 0.91f) };

    public static Color Coloured(string name)
    {
        if (name.EndsWith(KitMesh.Afar)) return Coloured(name.Substring(0, name.Length - KitMesh.Afar.Length));
        var own = KitPaintings.Seen(name).linear;
        float by = corners.Where(c => System.Text.RegularExpressions.Regex.IsMatch(name, "^kit\\.(" + c.of + ")$")).Select(c => c.by).DefaultIfEmpty(KitMesh.ColourOf(name).linear.g is var said && said > 1e-4f ? own.g / said : 1f).First();
        float more = Mathf.Pow(by, seen - 1f);
        return new Color(Mathf.Min(1f, own.r * more), Mathf.Min(1f, own.g * more), Mathf.Min(1f, own.b * more), 1f).gamma;
    }

    static bool Painted(string look) => KitPaintings.Of(look) != null;

    public static bool Has(KitRecipe r) => r.thatches.Count == 0 && (r.near.Any(s => Painted(s.look)) || r.grown.Any(g => Painted(g.look)) || r.within.Any(s => Painted(s.look)));

    public static Soup[] Levels(KitRecipe r, bool mirrored, float looser)
    {
        var thin = new KitThin(r, false);
        var near = new KitThinning(NearFrom * nearer * Mathf.Sqrt(looser), 3f, false, true, 2f, 0.4f);
        var plain = new KitThinning(PlainFrom, 3.5f * plainer * Mathf.Sqrt(looser), false, false, 10f * plainer * Mathf.Sqrt(looser), 0.8f * plainer * Mathf.Sqrt(looser));
        var far = new KitThinning(FarFrom, 5.5f * Mathf.Sqrt(looser), true, false, 18f * Mathf.Sqrt(looser), Mathf.Sqrt(looser));
        var first = thin.At(near, new KitShapes());
        var second = thin.At(plain, new KitShapes());
        var third = new KitThin(r, true).At(far, new KitShapes());
        return new[] { SoupOf(r, mirrored, first), SoupOf(r, mirrored, second, true), SoupOf(r, mirrored, third, true, true), Rails(r, mirrored) };
    }

    static void Put(Soup s, KitRecipe r, bool mirrored, KitMesh.Skin k, bool roomed = false)
    {
        if (k.triangles.Count == 0) return;
        bool own = k.Painted && Painted(k.look), within = (roomed || k.look.EndsWith(KitMesh.Indoors)) && !Program.GlowsOf.Any(g => k.look.StartsWith(g.look));
        IReadOnlyList<Vector3> v = k.vertices, n = k.normals;
        if (!within && !Program.GlowsOf.Any(g => k.look.StartsWith(g.look)))
        {
            List<int> inner = new(), outer = new();
            for (int i = 0; i < k.triangles.Count; i += 3)
            {
                Vector3 a = v[k.triangles[i]], b = v[k.triangles[i + 1]], c = v[k.triangles[i + 2]], middle = (a + b + c) / 3f, way = Vector3.Cross(b - a, c - a).normalized;
                bool lies = r.rooms.Any(o => o.walled && KitMesh.Indoor(o, middle, way)) || r.storeys.Any(o => o.faces && KitMesh.Indoor(o, middle, way));
                (lies ? inner : outer).AddRange(new[] { k.triangles[i], k.triangles[i + 1], k.triangles[i + 2] });
            }
            Laid(s, r, mirrored, k, inner, own, true);
            Laid(s, r, mirrored, k, outer, own, false);
        }
        else Laid(s, r, mirrored, k, k.triangles, own, within);
    }

    static void Laid(Soup s, KitRecipe r, bool mirrored, KitMesh.Skin k, List<int> triangles, bool own, bool within)
    {
        IReadOnlyList<Vector3> v = k.vertices, n = k.normals;
        IReadOnlyList<int> t = triangles;
        if (mirrored)
        {
            v = k.vertices.Select(p => new Vector3(r.frontage - p.x, p.y, p.z)).ToList();
            n = k.normals.Select(p => new Vector3(-p.x, p.y, p.z)).ToList();
            t = triangles.Select((_, i) => triangles[i % 3 == 0 ? i : i % 3 == 1 ? i + 1 : i - 1]).ToList();
        }
        s.Add(v, n, t, Program.Look(KitMesh.Outdoors(k.look)), within ? Soup.Indoors : (byte)0, own ? k.UvOf : null);
    }

    static Soup SoupOf(KitRecipe r, bool mirrored, KitThinned made, bool plainly = false, bool shut = false)
    {
        var s = new Soup();
        foreach (var o in made.outside)
            foreach (var k in o.skins.all) Put(s, r, mirrored, k);
        foreach (var k in made.rooms.all) Put(s, r, mirrored, k, true);
        if (shut)
            foreach (var k in made.shut.all) Put(s, r, mirrored, k);
        return plainly ? s.Where(t => (s.kinds[t] & Soup.Indoors) == 0) : s;
    }

    static Soup Rails(KitRecipe r, bool mirrored)
    {
        var s = new Soup();
        int look = Program.Look(TownFooting.Stuff);
        Vector3 At(Vector3 p) => mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p;
        foreach (var (from, to, high) in r.rails)
        {
            Vector3 a = At(from), b = At(to), up = Vector3.up * high;
            s.Add(a, b, b + up, look, 0);
            s.Add(a, b + up, a + up, look, 0);
        }
        return s;
    }

    public static int[] Gives(Dictionary<string, int> looks) => looks.Where(l => l.Key.Contains('.') && TownFooting.As(l.Key) == null).Select(l => l.Value).OrderBy(i => i).ToArray();

    public static object Sheet(string folder, Dictionary<string, int> looks, IEnumerable<string> borrowed)
    {
        var paintings = new List<KitPainting>();
        var lies = new Dictionary<int, object>();
        int Of(KitPainting p)
        {
            int i = paintings.FindIndex(q => q.name == p.name);
            if (i >= 0) return i;
            paintings.Add(p);
            return paintings.Count - 1;
        }
        foreach (var (name, i) in looks.OrderBy(l => l.Value))
            if (KitPaintings.Of(name) is { } own) lies[i] = new { look = i, painting = Of(own) };
        foreach (string one in borrowed)
        {
            var f = one.Split(',');
            float N(int k) => float.Parse(f[k], System.Globalization.CultureInfo.InvariantCulture);
            var from = KitPaintings.Of("kit." + f[1]) ?? throw new ArgumentException($"no painting {f[1]}");
            foreach (var (name, i) in looks.Where(l => System.Text.RegularExpressions.Regex.IsMatch(l.Key, "^(" + f[0] + ")$")))
                if (!lies.ContainsKey(i) || f.Contains("along")) lies[i] = new { look = i, painting = Of(KitPaintings.Of(name) ?? from), across = N(2), up = N(3), walls = f.Contains("walls"), along = f.Contains("along"), much = f.Length > 4 && float.TryParse(f[4], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float much) ? much : 1f };
        }
        string file = Path.Combine(folder, "sheet.rgb");
        if (File.Exists(file)) File.Delete(file);
        if (paintings.Count == 0) return null;
        var at = new (int x, int y)[paintings.Count];
        int left = 0, top = 0, high = 0;
        foreach (int i in Enumerable.Range(0, paintings.Count).OrderByDescending(i => paintings[i].height).ThenByDescending(i => paintings[i].width))
        {
            int w = paintings[i].width / Half + 2 * Pad, h = paintings[i].height / Half + 2 * Pad;
            if (left + w > Wide) (left, top, high) = (0, top + high, 0);
            at[i] = (left + Pad, top + Pad);
            left += w;
            high = Math.Max(high, h);
        }
        int deep = top + high;
        var all = new byte[Wide * deep * 3];
        var means = new float[paintings.Count][];
        Parallel.For(0, paintings.Count, i =>
        {
            var p = paintings[i];
            var own = p.Pixels();
            int w = p.width / Half, h = p.height / Half;
            var small = new Vector3[w * h];
            var sum = Vector3.zero;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var c = Vector3.zero;
                    for (int k = 0; k < Half * Half; k++)
                    {
                        var l = own[(y * Half + k / Half) * p.width + x * Half + k % Half].linear;
                        c += new Vector3(l.r, l.g, l.b) / (Half * Half);
                    }
                    small[y * w + x] = c;
                    sum += c / h;
                }
            sum /= w;
            means[i] = new[] { sum.x, sum.y, sum.z };
            for (int y = -Pad; y < h + Pad; y++)
                for (int x = -Pad; x < w + Pad; x++)
                {
                    var c = small[(y + h) % h * w + (x + w) % w];
                    var g = new Color(c.x, c.y, c.z, 1f).gamma;
                    int to = ((at[i].y + y) * Wide + at[i].x + x) * 3;
                    all[to] = (byte)Mathf.Clamp(Mathf.RoundToInt(g.r * 255f), 0, 255);
                    all[to + 1] = (byte)Mathf.Clamp(Mathf.RoundToInt(g.g * 255f), 0, 255);
                    all[to + 2] = (byte)Mathf.Clamp(Mathf.RoundToInt(g.b * 255f), 0, 255);
                }
        });
        File.WriteAllBytes(file, all);
        return new { wide = Wide, deep, paintings = paintings.Select((p, i) => new { p.name, x = at[i].x, y = at[i].y, wide = p.width / Half, deep = p.height / Half, mean = means[i] }).ToArray(), looks = lies.Values.ToArray() };
    }
}
