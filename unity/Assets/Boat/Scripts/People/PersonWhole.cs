using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A near body in as few pieces as it can be drawn in (#149): the Mac measured that a person was dear on the processor because they were seven pieces, each drawn again for every shadow. Here they are two and a hat: the head, which alone has the face's shapes, and the rest, which has only the one for sitting; all of it in one look, its colours squares of a small picture painted for each person (Squares), so dyed cloth and skin need no look of their own. It is drawn as one mesh (#607, Together), one with the hat on, one with it off, and one with no head for whose eye is in it (Shown). Near bodies cast no shadow themselves: the crowd's figure casts it for them.
public sealed class PersonWhole
{
    public enum Piece { Head, Rest, Hat }

    public sealed class Part
    {
        public Vector3[] points, normals;
        public int[] squares, triangles;
        public byte[] bones, weights;
        public readonly Dictionary<string, Vector3[]> shapes = new();
    }

    public enum Shown { Bare, Hatted, Headless }

    static readonly Piece[][] shown = { new[] { Piece.Head, Piece.Rest }, new[] { Piece.Head, Piece.Rest, Piece.Hat }, new[] { Piece.Rest } };

    public readonly PersonShape shape;
    public readonly Part[] parts = new Part[3];

    public Part Of(Shown how) => Together(shown[(int)how]);

    public PersonWhole(PersonShape shape)
    {
        this.shape = shape;
        var of = new Piece[shape.Triangles];
        for (int f = 0; f < of.Length; f++) of[f] = PieceOf(f);
        var corner = shape.CornerNormals(shape.points);
        for (int k = 0; k < parts.Length; k++) parts[k] = Made((Piece)k, of, corner);
    }

    public Part Together(params Piece[] some)
    {
        var from = System.Array.ConvertAll(some, k => parts[(int)k]);
        var all = new Part { points = from.SelectMany(p => p.points).ToArray(), normals = from.SelectMany(p => p.normals).ToArray(), squares = from.SelectMany(p => p.squares).ToArray(), bones = from.SelectMany(p => p.bones).ToArray(), weights = from.SelectMany(p => p.weights).ToArray() };
        var triangles = new List<int>();
        int first = 0;
        foreach (var p in from)
        {
            foreach (int v in p.triangles) triangles.Add(first + v);
            foreach (var (name, moved) in p.shapes)
            {
                if (!all.shapes.TryGetValue(name, out var whole)) all.shapes[name] = whole = new Vector3[all.points.Length];
                moved.CopyTo(whole, first);
            }
            first += p.points.Length;
        }
        all.triangles = triangles.ToArray();
        return all;
    }

    Piece PieceOf(int f)
    {
        if (shape.parts[f] is PersonPiece.Hat or PersonPiece.Band) return Piece.Hat;
        for (int c = f * 3; c < f * 3 + 3; c++)
            if (shape.bones[shape.corners[c] * 4] is not (PersonBones.Head or PersonBones.Neck)) return Piece.Rest;
        return shape.parts[f] is PersonPiece.Upper or PersonPiece.Lower or PersonPiece.Dye ? Piece.Rest : Piece.Head;
    }

    Part Made(Piece piece, Piece[] of, Vector3[] corner)
    {
        var at = new Dictionary<(int, int, int), int>();
        var from = new List<int>();
        var normals = new List<Vector3>();
        var squares = new List<int>();
        var triangles = new List<int>();
        for (int c = 0; c < shape.corners.Length; c++)
        {
            int f = c / 3;
            if (of[f] != piece) continue;
            var key = (shape.corners[c], shape.planes[f], shape.squares[f]);
            if (!at.TryGetValue(key, out int v))
            {
                at[key] = v = from.Count;
                from.Add(shape.corners[c]);
                normals.Add(corner[c]);
                squares.Add(shape.squares[f]);
            }
            triangles.Add(v);
        }
        var p = new Part { points = new Vector3[from.Count], normals = normals.ToArray(), squares = squares.ToArray(), triangles = triangles.ToArray(), bones = new byte[from.Count * 4], weights = new byte[from.Count * 4] };
        for (int v = 0; v < from.Count; v++)
        {
            p.points[v] = shape.points[from[v]];
            System.Array.Copy(shape.bones, from[v] * 4, p.bones, v * 4, 4);
            System.Array.Copy(shape.weights, from[v] * 4, p.weights, v * 4, 4);
        }
        foreach (var kv in shape.shapes)
        {
            if (piece == Piece.Rest && kv.Key != PersonShape.Seated) continue;
            var whole = new Vector3[shape.points.Length];
            shape.Moved(whole, kv.Key, 1f);
            var moved = new Vector3[from.Count];
            bool any = false;
            for (int v = 0; v < moved.Length; v++)
            {
                moved[v] = whole[from[v]];
                any |= moved[v].sqrMagnitude > 1e-8f;
            }
            if (any) p.shapes[kv.Key] = moved;
        }
        return p;
    }
}
