using System;
using System.Collections.Generic;
using UnityEngine;

// A building seen from afar, made from the building itself (#1766): a cheap shape (AfarShape) painted with what throws back what the whole building throws back there, wherever the sun stands, found by looking at both from all round, mostly from the level of the sea. Each face is one tone of a table everything shares (Tones) or, given a sheet, has its own part of a picture (AfarSheet); either way all that is seen from afar is one look and one draw. How it is used and measured: unity/docs/building-kit.md, "Houses from afar".
public static class KitAfar
{
    public const string Look = "kit.afar";
    public const int Dots = 112;
    const float LeastSquare = 0.05f, ToneSquare = 5f, Finest = 200f;
    public const int QuickDots = 56;
    static readonly (float up, int around, float share)[] seenFrom = { (1f, 10, 1f), (9f, 7, 0.5f), (32f, 5, 0.5f) }, seenQuickly = { (3f, 8, 1f), (32f, 4, 0.5f) };

    public static KitMesh.Skin Pictured(AfarWhole whole, AfarShape shape, AfarSheet sheet)
    {
        var pictures = shape.charts.ConvertAll(c => new AfarPicture(c));
        Looked(whole, shape, seenFrom, Dots, look =>
        {
            for (int dot = 0; dot < look.near.Count; dot++)
                if (look.Both(dot, out int t, out int u))
                {
                    var (face, square) = look.Face(u);
                    pictures[face.chart].Told(look.far.On(u, look.cheap.Shares(dot, look.far.Corners(u)))).Add(whole.At(t, look.near.Shares(dot, whole.solid.Corners(t))), look.toward, look.share * square * square);
                }
        });
        return Pictured(shape, Facings(shape), pictures, sheet);
    }

    public static KitMesh.Skin Toned(AfarWhole whole, AfarShape shape) => Toned(shape, Tonings(whole, shape));

    public static Toning[] Tonings(AfarWhole whole, AfarShape shape)
    {
        var told = new AfarTold[shape.faces.Count];
        for (int f = 0; f < told.Length; f++) told[f] = new AfarTold(AfarLight.Suns);
        Looked(whole, shape, seenQuickly, QuickDots, look =>
        {
            var gleam = AfarGleam.Toward(look.toward);
            for (int dot = 0; dot < look.near.Count; dot++)
            {
                if (!look.Both(dot, out int t, out int u)) continue;
                int first = dot, f = look.far.owner[u / 3];
                while (dot + 1 < look.near.Count && look.near.hit[dot + 1] == t && look.cheap.hit[dot + 1] == u) dot++;
                told[f].Add(whole.At(t, look.near.Shares((first + dot) / 2, whole.solid.Corners(t))), look.toward, (dot - first + 1) * look.share * Mathf.Pow(look.Face(u).square, ToneSquare), gleam);
            }
        });
        return Tonings(shape, told);
    }

    internal sealed class Compared
    {
        public AfarView near, cheap;
        public AfarSolid far;
        public AfarShape shape;
        public Vector3 toward;
        public float share;

        public bool Both(int dot, out int t, out int u)
        {
            t = near.hit[dot];
            u = cheap.hit[dot];
            return t != AfarView.Nothing && u != AfarView.Nothing;
        }

        public (AfarShape.Face face, float square) Face(int u)
        {
            var face = shape.faces[far.owner[u / 3]];
            return (face, Mathf.Max(LeastSquare, Vector3.Dot(toward, face.Way)));
        }
    }

    internal static void Looked(AfarWhole whole, AfarShape shape, (float up, int around, float share)[] from, int dots, Action<Compared> look, AfarRoom room = null) => Looked(whole, shape, Array.ConvertAll(from, f => (f.up, f.around, 0.25f, f.share)), dots, look, room);

    internal static void Looked(AfarWhole whole, AfarShape shape, (float up, int around, float turned, float share)[] from, int dots, Action<Compared> look, AfarRoom room = null)
    {
        var far = new AfarSolid(shape);
        foreach (var (up, around, turned, share) in from)
            for (int k = 0; k < around; k++)
            {
                var toward = AfarLight.Way(360f * (k + turned) / around, up);
                look(new Compared { near = whole.From(toward, dots, room), cheap = new AfarView(toward, whole.lo, whole.hi, dots, room).Draw(far), far = far, shape = shape, toward = toward, share = share });
            }
    }

    static Vector3[][] Facings(AfarShape shape)
    {
        static (int, int, int) Cell(Vector3 p) => (Mathf.RoundToInt(p.x * Finest), Mathf.RoundToInt(p.y * Finest), Mathf.RoundToInt(p.z * Finest));
        var shared = new Dictionary<(int, (int, int, int)), Vector3>();
        foreach (var face in shape.faces)
            foreach (var p in face.at)
            {
                if (face.soft == AfarShape.Hard) continue;
                shared.TryGetValue((face.soft, Cell(p)), out var sum);
                shared[(face.soft, Cell(p))] = sum + face.Way;
            }
        return shape.faces.ConvertAll(face => Array.ConvertAll(face.at, p => face.soft != AfarShape.Hard && shared[(face.soft, Cell(p))] is { sqrMagnitude: > 1e-6f } sum ? sum.normalized : face.Way)).ToArray();
    }

    static void Lay(KitMesh.Skin skin, AfarShape.Face face, Vector3[] facings, Func<int, Vector2> uv)
    {
        int first = skin.vertices.Count;
        for (int i = 0; i < face.at.Length; i++)
        {
            skin.vertices.Add(face.at[i]);
            skin.normals.Add(facings[i]);
            skin.uvs.Add(uv(i));
        }
        for (int i = 1; i + 1 < face.at.Length; i++)
        {
            skin.triangles.Add(first);
            skin.triangles.Add(first + i);
            skin.triangles.Add(first + i + 1);
        }
    }

    public readonly struct Toning
    {
        public readonly byte bend;
        public readonly ushort u, v;

        public Toning(byte bend, ushort u, ushort v) => (this.bend, this.u, this.v) = (bend, u, v);

        public Toning(int bend, Vector2 at) : this((byte)bend, (ushort)Mathf.RoundToInt(at.x * ushort.MaxValue), (ushort)Mathf.RoundToInt(at.y * ushort.MaxValue)) { }

        public Vector2 At => new(u / (float)ushort.MaxValue, v / (float)ushort.MaxValue);
    }

    static Toning[] Tonings(AfarShape shape, AfarTold[] told)
    {
        var all = new AfarTold(AfarLight.Suns);
        foreach (var t in told) all.Add(t);
        var tones = new Toning[all.Known ? told.Length : 0];
        for (int f = 0; f < tones.Length; f++)
        {
            var (bend, colour) = (told[f].Known ? told[f] : all).Rounded(shape.faces[f]);
            tones[f] = new Toning(bend, Tones.At(colour));
        }
        return tones;
    }

    public static KitMesh.Skin Bare(AfarShape shape, string look, Predicate<int> which)
    {
        var skin = new KitMesh.Skin(look);
        for (int f = 0; f < shape.faces.Count; f++)
            if (which(f)) Lay(skin, shape.faces[f], Array.ConvertAll(shape.faces[f].at, _ => shape.faces[f].Way), _ => Vector2.zero);
        skin.uvs.Clear();
        return skin;
    }

    public static KitMesh.Skin Toned(AfarShape shape, Toning[] tones, Predicate<int> but = null)
    {
        var skin = new KitMesh.Skin(Look);
        for (int f = 0; f < tones.Length; f++)
        {
            if (but != null && but(f)) continue;
            var at = tones[f].At;
            Lay(skin, shape.faces[f], AfarTold.Bent(shape.faces[f], tones[f].bend, out _), _ => at);
        }
        return skin;
    }

    internal static KitMesh.Skin Pictured(AfarShape shape, Vector3[][] facings, List<AfarPicture> pictures, AfarSheet sheet, bool painted = false)
    {
        var skin = new KitMesh.Skin(AfarSheet.Look);
        for (int f = 0; f < shape.faces.Count;)
        {
            int chart = shape.faces[f].chart, first = f, from = skin.vertices.Count;
            for (; f < shape.faces.Count && shape.faces[f].chart == chart; f++)
            {
                var face = shape.faces[f];
                var own = facings[f];
                if (!painted) pictures[chart].Painted(face.on, i => own[i]);
                Lay(skin, face, own, i => face.on[i] + new Vector2(AfarSheet.Gutter, AfarSheet.Gutter));
            }
            var (wide, high, dots) = pictures[chart].Whole(facings[first][0]);
            sheet.Take(skin, from, skin.vertices.Count, wide, high, dots);
        }
        return skin;
    }
}
