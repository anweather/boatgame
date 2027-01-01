using System.Collections.Generic;
using UnityEngine;

// A city's small tiles seen from far off drawn a few tiles at a time (691): four tiles of furniture, or the walls and cuts of a square of 64 m, are one mesh a look once every one of them stands where it is shown whole and unfading, and part again before the first of them comes to a line where it would change. Between the two lines nothing of a tile changes, so the picture is the same drawn either way. A set is joined only where that saves a draw for every 40 kilobytes it holds a second time (Pays). Plain sums: which sets are gathered from where, and the joined meshes.
public sealed class GatheredSets
{
    public const float Clear = 40f, Again = 20f, Apart = 100f, Walls = 64f;
    public const int Least = 2, Furniture = 2, BytesADraw = 40000;

    public sealed class Set
    {
        public readonly float from, to;
        public readonly List<Vector3> middles = new();
        public List<PackedMesh> packed = new();
        public bool gathered;

        public Set(float from, float to) => (this.from, this.to) = (from, to);
    }

    public readonly Dictionary<(bool walls, int size, int x, int z), Set> all = new();

    public Set Of(bool walls, int size, int x, int z, float from, float to)
    {
        var key = (walls, size, x, z);
        return all.TryGetValue(key, out var known) ? known : all[key] = new Set(from, to);
    }

    public Set OfWalls(Vector3 at) => Of(true, 0, Mathf.FloorToInt(at.x / Walls), Mathf.FloorToInt(at.z / Walls), EarthworksLaid.PaintedTo, StandIns.CityBlockTo);

    public Set OfFurniture(Vector3 at, int size, float to) => Of(false, size, Mathf.FloorToInt(at.x / (CityFurniture.Tile * Furniture)), Mathf.FloorToInt(at.z / (CityFurniture.Tile * Furniture)), Apart, to);

    public static bool Gathers(Set s, Vector3 eye)
    {
        float room = s.gathered ? Again : Clear;
        foreach (var m in s.middles)
        {
            float away = (m - eye).magnitude;
            if (away < s.from + room || away > s.to - room) return false;
        }
        return s.middles.Count >= Least;
    }

    public static bool Pays(Set s)
    {
        if (s.middles.Count < Least) return false;
        long bytes = 0;
        int parts = 0;
        var looks = new HashSet<(PaintedBy, string, string, KitTogether.Key)>();
        foreach (var m in s.packed)
        {
            bytes += m.Bytes;
            parts += m.parts.Length;
            foreach (var p in m.parts) looks.Add((p.paint.by, p.paint.look, p.paint.grain?.name, p.paint.key));
        }
        return bytes <= (parts - looks.Count) * (long)BytesADraw;
    }

    public static List<PackedMesh> Joined(IReadOnlyList<PackedMesh> of)
    {
        var made = new List<PackedMesh>();
        var by = new Dictionary<(uint, bool, bool), List<PackedMesh>>();
        foreach (var m in of)
        {
            var key = (m.layers, m.burns, m.placed != null);
            if (!by.TryGetValue(key, out var its)) by[key] = its = new List<PackedMesh>();
            its.Add(m);
        }
        foreach (var its in by.Values) made.Add(One(its));
        return made;
    }

    static bool Alike(KitPaintAsk a, KitPaintAsk b) => a.by == b.by && a.look == b.look && a.grain?.name == b.grain?.name && a.key.Equals(b.key);

    sealed class Paint
    {
        public KitPaintAsk ask;
        public readonly List<(PackedMesh mesh, PackedMesh.Part part, int first)> parts = new();

        public Paint(KitPaintAsk of) => ask = new KitPaintAsk { by = of.by, look = of.look, grain = of.grain, key = of.key, looks = of.looks == null ? null : new List<string>() };

        public void Take(PackedMesh mesh, PackedMesh.Part part, int first)
        {
            parts.Add((mesh, part, first));
            if (part.paint.looks == null) return;
            foreach (string look in part.paint.looks)
                if (!ask.looks.Contains(look)) ask.looks.Add(look);
        }
    }

    static PackedMesh One(List<PackedMesh> of)
    {
        int corners = 0, indices = 0;
        var paints = new List<Paint>();
        foreach (var m in of)
        {
            foreach (var part in m.parts)
            {
                var paint = paints.Find(p => Alike(p.ask, part.paint));
                if (paint == null) paints.Add(paint = new Paint(part.paint));
                paint.Take(m, part, corners);
                indices += part.count;
            }
            corners += m.Corners;
        }
        paints.Sort(static (a, b) => KitPacked.Order(a.ask).CompareTo(KitPacked.Order(b.ask)));
        var made = new PackedMesh { name = of[0].name + ", gathered", layers = of[0].layers, burns = of[0].burns, parts = new PackedMesh.Part[paints.Count] };
        Corners(made, of, corners);
        if (corners <= KitPacked.MostOfFew) made.few = new ushort[indices];
        else made.many = new int[indices];
        int index = 0;
        for (int k = 0; k < paints.Count; k++) made.parts[k] = Part(made, paints[k], ref index);
        return made;
    }

    static void Corners(PackedMesh made, List<PackedMesh> of, int corners)
    {
        if (of[0].placed != null) made.placed = new PackedMesh.Placed[corners];
        else made.plain = new PackedMesh.Plain[corners];
        (made.least, made.most) = (of[0].least, of[0].most);
        int at = 0;
        foreach (var m in of)
        {
            if (m.placed != null) m.placed.CopyTo(made.placed, at);
            else m.plain.CopyTo(made.plain, at);
            at += m.Corners;
            (made.least, made.most) = (Vector3.Min(made.least, m.least), Vector3.Max(made.most, m.most));
        }
    }

    static PackedMesh.Part Part(PackedMesh made, Paint paint, ref int index)
    {
        int from = index;
        Vector3 least = paint.parts[0].part.least, most = paint.parts[0].part.most;
        foreach (var (m, part, first) in paint.parts)
        {
            for (int i = part.from; i < part.from + part.count; i++)
            {
                int corner = first + (m.few != null ? m.few[i] : m.many[i]);
                if (made.few != null) made.few[index++] = (ushort)corner;
                else made.many[index++] = corner;
            }
            (least, most) = (Vector3.Min(least, part.least), Vector3.Max(most, part.most));
        }
        return new PackedMesh.Part(from, index - from, paint.ask, least, most);
    }
}
