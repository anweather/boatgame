using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A great city's buildings past their near line (#1766, #477), all worked out together off the main thread. Plain (Plain): a building's own large parts, the round ones as slim as they look, each face toned by what the whole building shows there. From far off (Lay): some sixty triangles that keep the building's own outline (AfarFitted), or its box where its recipe says no block, as a stretch of wall whose neighbours must meet it, painted from the whole building, its doorways dark (AfarSketch). The city wears one picture (sheet), and houses of one kind, form, size and age share their shape and their part of it, each let down to its own foot, so a tile is still one draw. What was worked out (Worked) is kept in a file and read the next time the same city, by its print, is laid (CityAfarKept).
public sealed class CityAfar
{
    const float WallDots = 1f, FootHigh = 0.05f, DoorOut = 0.1f, FacesFront = 0.3f;
    const float WallUpright = 0.3f, WallLeast = 0.12f;
    const int Doors = 2, WallsPictured = 2;

    public readonly struct Asked
    {
        public readonly KitRecipe recipe;
        public readonly bool shared;

        public Asked(KitRecipe recipe, bool shared) => (this.recipe, this.shared) = (recipe, shared);
    }

    internal sealed class Form
    {
        public KitRecipe recipe;
        public AfarShape shape;
    }

    public sealed class Made
    {
        public KitMesh.Skin skin;
        public float foot;
        internal KitRecipe recipe;
        internal Form form;
        internal KitAfar.Toning[] tones;
        internal readonly AfarSheet sheet = new();
    }

    public readonly AfarSheet sheet = new();
    public readonly List<Made> made = new();
    public readonly int[] madeOf;
    public readonly KitAfar.Toning[][] tones;
    public readonly long print;
    readonly long[] prints;
    readonly IReadOnlyList<Asked> all;

    public CityAfar(IReadOnlyList<Asked> all)
    {
        this.all = all;
        madeOf = new int[all.Count];
        tones = new KitAfar.Toning[all.Count][];
        prints = new long[all.Count];
        LowWork.For(0, all.Count, i => prints[i] = KitPrint.Of(all[i].recipe));
        print = all.Count;
        for (int i = 0; i < all.Count; i++) print = KitPrint.With(print, all[i].shared ? ~prints[i] : prints[i]);
    }

    public CityAfar(long print, int count)
    {
        this.print = print;
        madeOf = new int[count];
        tones = new KitAfar.Toning[count][];
        Array.Fill(tones, Array.Empty<KitAfar.Toning>());
    }

    List<Form> shapes;

    public CityAfar Worked() => Toned().Shaped();

    public CityAfar Toned()
    {
        var known = new Dictionary<string, int>();
        var forms = new Dictionary<string, Form>();
        shapes = new List<Form>();
        for (int i = 0; i < all.Count; i++)
        {
            var r = all[i].recipe;
            string kind = $"{r.city}|{r.type}|{Mathf.RoundToInt(r.frontage * 100f)}|{Mathf.RoundToInt(r.depth * 100f)}|";
            string form = kind + (all[i].shared ? $"{r.variant.tall}{r.variant.extra}" : $"={prints[i]}"), key = all[i].shared ? $"{form}{r.variant.door}{r.variant.age}{(r.dressed ? $"t{r.tone}" : "")}" : form;
            if (!known.TryGetValue(key, out madeOf[i]))
            {
                if (!forms.TryGetValue(form, out var f)) shapes.Add(forms[form] = f = new Form { recipe = r });
                known[key] = madeOf[i] = made.Count;
                made.Add(new Made { recipe = r, form = f });
            }
            else if (Lowest(r) > Lowest(made[madeOf[i]].recipe)) made[madeOf[i]].recipe = r;
        }
        LowWork.For(0, all.Count, i => tones[i] = Boxed(i) ? null : Toned(all[i].recipe));
        LowWork.For(0, made.Count, i => made[i].tones = made[i].recipe.block.Count == 0 ? Toned(made[i].recipe) : null);
        LowWork.For(0, all.Count, i => tones[i] ??= made[madeOf[i]].tones.Length == Parts(all[i].recipe).faces.Count ? made[madeOf[i]].tones : Toned(all[i].recipe));
        return this;
    }

    public CityAfar Shaped()
    {
        var rooms = new Stack<AfarRoom>();
        void Within(Action<AfarRoom> work)
        {
            AfarRoom room;
            lock (rooms) room = rooms.Count > 0 ? rooms.Pop() : null;
            room ??= new AfarRoom();
            room.looks.Begin();
            work(room);
            lock (rooms) rooms.Push(room);
        }
        LowWork.For(0, shapes.Count, i => Within(room => Shape(shapes[i], room)));
        LowWork.For(0, made.Count, i => Within(room => Paint(made[i], room)));
        foreach (var m in made) sheet.Take(m.sheet);
        sheet.Pack();
        return this;
    }

    bool Boxed(int which) => all[which].shared && all[which].recipe.block.Count == 0;

    static KitAfar.Toning[] Toned(KitRecipe r) => KitAfar.Tonings(Whole(r), Parts(r));

    static float Lowest(KitRecipe r)
    {
        Stands(r, out var lo, out _);
        return lo.y;
    }

    static void Stands(KitRecipe r, out Vector3 lo, out Vector3 hi)
    {
        lo = Vector3.one * float.MaxValue;
        hi = -lo;
        foreach (var s in r.near)
        {
            s.Bounds(out var from, out var to);
            (lo, hi) = (Vector3.Min(lo, from), Vector3.Max(hi, to));
        }
    }

    public static AfarWhole Whole(KitRecipe r)
    {
        var open = new KitMesh { leavesApart = true };
        open.Add(r, Vector3.zero, Quaternion.identity);
        KitDoorDark.Lay(open, r, Vector3.zero);
        return new AfarWhole(open);
    }

    static AfarShape Parts(KitRecipe r)
    {
        var parts = new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true, slim = true };
        parts.Add(r, Vector3.zero, Quaternion.identity);
        return AfarShape.Of(parts);
    }

    static void Shape(Form f, AfarRoom room)
    {
        var whole = Whole(f.recipe);
        if (f.recipe.block.Count > 0)
        {
            f.shape = AfarFitted.Of(f.recipe, whole, AfarFitted.Most - 2 * Doorways(f.recipe).Count, room);
            return;
        }
        f.shape = Box(whole);
    }

    static AfarShape Box(AfarWhole whole)
    {
        var box = new AfarShape(WallDots);
        if (whole.hi.x >= whole.lo.x) box.Upright(whole.lo, whole.hi);
        return box;
    }

    static List<(Vector3 lo, Vector3 hi)> Doorways(KitRecipe r)
    {
        var doors = new List<(Vector3 lo, Vector3 hi)>();
        foreach (var (_, lo, hi) in KitDoorDark.Of(r))
            if (doors.Count < Doors) doors.Add((lo, hi));
        return doors;
    }

    static void Darkened(AfarShape shape, AfarWhole whole, Vector3 lo, Vector3 hi)
    {
        float front = lo.z;
        foreach (var face in shape.faces)
        {
            if (face.Way.z > -FacesFront) continue;
            Vector3 from = face.at[0], to = face.at[0];
            foreach (var p in face.at) (from, to) = (Vector3.Min(from, p), Vector3.Max(to, p));
            if (from.x < hi.x && to.x > lo.x && from.y < hi.y && to.y > lo.y) front = Mathf.Min(front, from.z);
        }
        front = Mathf.Max(front - DoorOut, whole.lo.z - DoorOut);
        shape.Dark(new Vector3(lo.x, lo.y, front), new Vector3(lo.x, hi.y, front), new Vector3(hi.x, hi.y, front), new Vector3(hi.x, lo.y, front));
    }

    static void Paint(Made m, AfarRoom room)
    {
        var whole = Whole(m.recipe);
        m.foot = whole.lo.y;
        var shape = m.recipe.block.Count == 0 ? Box(whole) : m.form.shape.Moved(Quaternion.identity, Vector3.zero);
        if (m.recipe.block.Count > 0)
            foreach (var (lo, hi) in Doorways(m.recipe)) Darkened(shape, whole, lo, hi);
        m.skin = AfarSketch.Of(whole, shape, m.sheet, m.recipe.block.Count == 0, room);
    }

    static void Lay(KitMesh.Skin into, KitMesh.Skin skin, KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored, Func<Vector3, Vector3> own)
    {
        Vector3 Point(Vector3 p)
        {
            p = own(p);
            return corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        }
        Vector3 Way(Vector3 n) => turn * (mirrored ? new Vector3(-n.x, n.y, n.z) : n);
        into.Lay(skin, Point, Way, mirrored);
    }

    static void Room(List<Vector3> of, out Vector3 lo, out Vector3 size)
    {
        lo = of[0];
        var hi = of[0];
        foreach (var p in of) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        size = Vector3.Max(hi - lo, new Vector3(1e-3f, 1e-3f, 1e-3f));
    }

    static bool Wall(AfarShape parts, int face) => Mathf.Abs(parts.faces[face].Way.y) < WallUpright && KitGrain.StuffOf(parts.looks[face]) != null;

    public HashSet<string> WidestWalls(IEnumerable<int> which)
    {
        var wide = new Dictionary<string, float>();
        float walls = 0f;
        foreach (int i in which)
        {
            var parts = Parts(all[i].recipe);
            for (int f = 0; f < parts.faces.Count; f++)
            {
                if (!Wall(parts, f)) continue;
                float area = parts.faces[f].Area;
                walls += area;
                wide[parts.looks[f]] = wide.GetValueOrDefault(parts.looks[f]) + area;
            }
        }
        return wide.Where(w => w.Value >= WallLeast * walls).OrderByDescending(w => w.Value).ThenBy(w => w.Key, StringComparer.Ordinal).Take(WallsPictured).Select(w => w.Key).ToHashSet();
    }

    public void Plain(int which, KitMesh into, Vector3 corner, Quaternion turn, bool mirrored, HashSet<string> pictured = null)
    {
        var r = all[which].recipe;
        var parts = Parts(r);
        bool Pictured(int f) => pictured != null && pictured.Contains(parts.looks[f]) && Wall(parts, f);
        Lay(into.Of(KitAfar.Look), KitAfar.Toned(parts, tones[which], Pictured), r, corner, turn, mirrored, p => p);
        if (pictured == null) return;
        foreach (string look in pictured)
        {
            var walls = KitAfar.Bare(parts, look, f => parts.looks[f] == look && Pictured(f));
            if (walls.triangles.Count > 0) Lay(into.Of(look), walls, r, corner, turn, mirrored, p => p);
        }
    }

    public static void WallsPainted(KitMesh plain, HashSet<string> pictured)
    {
        for (int i = 0; i < plain.skins.Count; i++)
            if (pictured.Contains(plain.skins[i].look)) plain.skins[i] = KitGrain.Laid(plain.skins[i]);
    }

    public void Lay(int which, KitMesh into, Vector3 corner, Quaternion turn, bool mirrored)
    {
        var (r, m) = (all[which].recipe, made[madeOf[which]]);
        if (m.skin.vertices.Count == 0) return;
        if (Boxed(which))
        {
            Room(m.skin.vertices, out var from, out var size);
            Stands(r, out var to, out var top);
            var span = top - to;
            Lay(into.Of(AfarSheet.Look), m.skin, r, corner, turn, mirrored, p => to + Vector3.Scale(p - from, new Vector3(span.x / size.x, span.y / size.y, span.z / size.z)));
            return;
        }
        float foot = Mathf.Min(m.foot, Lowest(r));
        Lay(into.Of(AfarSheet.Look), m.skin, r, corner, turn, mirrored, p => p.y < m.foot + FootHigh ? new Vector3(p.x, foot, p.z) : p);
    }
}
