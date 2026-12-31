using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

// A building kit's skins made ready for the graphics card on a worker: those lit alike joined into one mesh with a part a paint, its corners in the order Unity lays them, its bounds known and its colours' places taken in the tables (TintPlaces), so that the drawing thread only hands it over (PackedDrawn). The corners, their order in each part and the paint of each are what KitDrawn and EvenDrawn draw of the same skins, to the bit.
public sealed class PackedMesh
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Plain
    {
        public Vector3 at, normal;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Placed
    {
        public Vector3 at, normal;
        public Vector2 uv;
    }

    public readonly struct Part
    {
        public readonly int from, count;
        public readonly KitPaintAsk paint;
        public readonly Vector3 least, most;

        public Part(int from, int count, KitPaintAsk paint, Vector3 least, Vector3 most) => (this.from, this.count, this.paint, this.least, this.most) = (from, count, paint, least, most);
    }

    public string name;
    public Plain[] plain;
    public Placed[] placed;
    public ushort[] few;
    public int[] many;
    public Part[] parts;
    public Vector3 least, most;
    public uint layers;
    public bool burns;

    public int Corners => placed != null ? placed.Length : plain.Length;

    public long Bytes => (placed != null ? placed.Length * 32L : plain.Length * 24L) + (few != null ? few.Length * 2L : many.Length * 4L);
}

public enum PaintedBy
{
    Look,
    Grain,
    Even,
    Shared,
    Together,
    Palette,
    Given,
}

public sealed class KitPaintAsk
{
    public PaintedBy by;
    public string look;
    public KitPainting grain;
    public KitTogether.Key key;
    public List<string> looks;
}

public sealed class PackedSolid
{
    public Vector3[] at;
    public int[] triangles;
    public Vector3 least, most;
}

public static class KitPacked
{
    public const int MostCorners = 40000, MostOfFew = 65000;

    public sealed class Piece
    {
        public KitPaintAsk paint;
        public readonly List<KitMesh.Skin> skins = new();
        public readonly List<Vector2> tints = new();
        public List<Vector2> uvs;
        public uint layers = 1u;
        public bool burns, placed;

        public int Corners
        {
            get
            {
                int n = 0;
                foreach (var k in skins) n += k.vertices.Count;
                return n;
            }
        }
    }

    public static List<Piece> Even(IEnumerable<KitMesh.Skin> skins)
    {
        var pieces = new List<Piece>();
        foreach (var group in KitTogether.Shared(skins)) pieces.Add(group.Count == 1 ? One(group[0], true) : Shared(group));
        return pieces;
    }

    public static List<Piece> Homely(IEnumerable<KitMesh.Skin> skins)
    {
        var laid = new List<KitMesh.Skin>();
        foreach (var k in skins) laid.Add(HomeGrain.Laid(k));
        var pieces = new List<Piece>();
        foreach (var group in KitTogether.Of(laid, RainyTowns.On)) pieces.Add(group.skins.Count == 1 ? One(group.skins[0], false) : Together(group));
        return pieces;
    }

    static bool Apart(string look) => KitPaintings.Of(look) != null || System.Array.IndexOf(CityLooks.CutSheets, look) >= 0;

    public static List<Piece> Paletted(KitMesh mesh, bool even = false)
    {
        var pieces = new List<Piece>();
        var plain = new Piece { placed = true, paint = new KitPaintAsk { by = PaintedBy.Palette, looks = new List<string>() } };
        foreach (var k in mesh.skins)
        {
            if (k.vertices.Count == 0) continue;
            if (k.Painted && k.grain != null || Apart(k.look) && !(even && KitEven.Is(k)))
            {
                pieces.Add(One(HomeGrain.Laid(k), false));
                continue;
            }
            plain.skins.Add(k);
            bool own = k.look == KitAfar.Look;
            if (!own) plain.paint.looks.Add(k.look);
            plain.tints.Add(own ? new Vector2(float.NaN, 0f) : new Vector2(KitTints.PaletteU(k.look), KitTints.PaletteV));
        }
        if (plain.skins.Count > 0) pieces.Add(plain);
        return pieces;
    }

    public static List<Piece> Given(KitMesh.Skin k, string look) => k.vertices.Count == 0 ? new List<Piece>() : new List<Piece> { new() { paint = new KitPaintAsk { by = PaintedBy.Given, look = look }, skins = { k }, uvs = k.uvs, placed = true } };

    static Piece One(KitMesh.Skin k, bool even)
    {
        bool plainly = even && !(k.Painted && k.grain != null) && KitEven.Is(k);
        bool grained = !plainly && k.Painted && k.grain != null;
        var uvs = KitPlaces.Of(k);
        return new Piece
        {
            paint = new KitPaintAsk { by = plainly ? PaintedBy.Even : grained ? PaintedBy.Grain : PaintedBy.Look, look = grained ? k.look : KitTogether.DrawnIn(k.look), grain = grained ? k.grain : null },
            skins = { k },
            uvs = uvs.Count > 0 ? uvs : null,
            placed = uvs.Count > 0,
            layers = KitPlaces.Layers(k.look, 1u),
            burns = FlamePaint.Is(k.look),
        };
    }

    static Piece Tinted(List<KitMesh.Skin> skins, KitPaintAsk paint, TintPlaces tints)
    {
        var piece = new Piece { paint = paint, placed = true, layers = KitPlaces.Layers(skins[0].look, 1u) };
        paint.looks = new List<string>();
        foreach (var k in skins)
        {
            piece.skins.Add(k);
            paint.looks.Add(k.look);
            piece.tints.Add(new Vector2((tints.Of(KitMesh.Outdoors(k.look)) + 0.5f) / KitTints.Most, 0.5f));
        }
        return piece;
    }

    static Piece Shared(List<KitMesh.Skin> skins)
    {
        string shared = KitTogether.DrawnIn(KitTogether.SharedAs(skins[0].look));
        return Tinted(skins, new KitPaintAsk { by = PaintedBy.Shared, look = shared }, KitTints.Of(shared));
    }

    static Piece Together(KitTogether.Group group) => Tinted(group.skins, new KitPaintAsk { by = PaintedBy.Together, key = group.key }, KitTints.Of(group.key));

    public static int Order(KitPaintAsk paint) => paint.look != null ? ShadeRuns.Order(paint.look) : ShadeRuns.OrderOfPaint(paint.key.paint);

    public static List<PackedMesh> Meshes(string name, List<Piece> pieces, int mostCorners = MostCorners)
    {
        var made = new List<PackedMesh>();
        var open = new Dictionary<(uint, bool, bool), (List<Piece> pieces, int corners)>();
        foreach (var p in System.Linq.Enumerable.OrderBy(pieces, static p => Order(p.paint)))
        {
            int corners = p.Corners;
            if (corners == 0) continue;
            var key = (p.layers, p.burns, p.placed);
            if (open.TryGetValue(key, out var into) && into.corners + corners > mostCorners)
            {
                made.Add(Mesh(name, into.pieces, into.corners));
                into = default;
            }
            into.pieces ??= new List<Piece>();
            into.pieces.Add(p);
            open[key] = (into.pieces, into.corners + corners);
        }
        foreach (var (held, corners) in open.Values) made.Add(Mesh(name, held, corners));
        return made;
    }

    static PackedMesh Mesh(string name, List<Piece> pieces, int corners)
    {
        int indices = 0;
        foreach (var p in pieces)
            foreach (var k in p.skins) indices += k.triangles.Count;
        var made = new PackedMesh { name = name, layers = pieces[0].layers, burns = pieces[0].burns, parts = new PackedMesh.Part[pieces.Count] };
        if (pieces[0].placed) made.placed = new PackedMesh.Placed[corners];
        else made.plain = new PackedMesh.Plain[corners];
        if (corners <= MostOfFew) made.few = new ushort[indices];
        else made.many = new int[indices];
        made.least = Vector3.one * float.MaxValue;
        made.most = Vector3.one * float.MinValue;
        int at = 0, index = 0;
        for (int i = 0; i < pieces.Count; i++)
        {
            var p = pieces[i];
            int from = index;
            Vector3 least = Vector3.one * float.MaxValue, most = Vector3.one * float.MinValue;
            for (int s = 0; s < p.skins.Count; s++)
            {
                Corners(made, p, s, at, ref least, ref most);
                Indices(made, p.skins[s].triangles, at, ref index);
                at += p.skins[s].vertices.Count;
            }
            made.parts[i] = new PackedMesh.Part(from, index - from, p.paint, least, most);
            made.least = Vector3.Min(made.least, least);
            made.most = Vector3.Max(made.most, most);
        }
        return made;
    }

    static void Corners(PackedMesh made, Piece p, int s, int at, ref Vector3 least, ref Vector3 most)
    {
        var k = p.skins[s];
        bool tinted = p.uvs == null && p.placed && !float.IsNaN(p.tints[s].x);
        for (int c = 0; c < k.vertices.Count; c++)
        {
            var v = k.vertices[c];
            least = Vector3.Min(least, v);
            most = Vector3.Max(most, v);
            if (made.placed == null) made.plain[at + c] = new PackedMesh.Plain { at = v, normal = k.normals[c] };
            else made.placed[at + c] = new PackedMesh.Placed { at = v, normal = k.normals[c], uv = tinted ? p.tints[s] : Uv(p, k, c) };
        }
    }

    static void Indices(PackedMesh made, List<int> triangles, int at, ref int index)
    {
        foreach (int t in triangles)
        {
            if (made.few != null) made.few[index++] = (ushort)(at + t);
            else made.many[index++] = at + t;
        }
    }

    static Vector2 Uv(Piece p, KitMesh.Skin k, int c) => p.uvs == null ? k.uvs[c] : c < p.uvs.Count ? p.uvs[c] : Vector2.zero;

    public static PackedSolid Solid(IEnumerable<KitMesh.Skin> skins)
    {
        int corners = 0, indices = 0;
        foreach (var k in skins)
        {
            corners += k.vertices.Count;
            indices += k.triangles.Count;
        }
        if (corners == 0) return null;
        var made = new PackedSolid { at = new Vector3[corners], triangles = new int[indices], least = Vector3.one * float.MaxValue, most = Vector3.one * float.MinValue };
        int at = 0, index = 0;
        foreach (var group in KitTogether.Shared(skins))
            foreach (var k in group)
            {
                int first = at;
                foreach (var v in k.vertices)
                {
                    made.at[at++] = v;
                    made.least = Vector3.Min(made.least, v);
                    made.most = Vector3.Max(made.most, v);
                }
                foreach (int t in k.triangles) made.triangles[index++] = first + t;
            }
        return made;
    }
}
