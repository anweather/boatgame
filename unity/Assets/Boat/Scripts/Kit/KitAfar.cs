using System;
using System.Collections.Generic;
using UnityEngine;

// A building seen from afar, made from the building itself (#1766): a cheap shape (AfarShape) painted with what throws back what the whole building throws back there, wherever the sun stands, found by looking at both from all round, mostly from the level of the sea. Each face is one tone of a table everything shares (Tones) or, given a sheet, has its own part of a picture (AfarSheet); either way all that is seen from afar is one look and one draw. How it is used and measured: unity/docs/building-kit.md, "Houses from afar".
public static class KitAfar
{
    public const string Look = "kit.afar";
    public const int Dots = 112;
    const float LeastSquare = 0.05f, Finest = 200f;
    static readonly (float up, int around, float share)[] seenFrom = { (1f, 10, 1f), (9f, 7, 0.5f), (32f, 5, 0.5f) };

    public static KitMesh.Skin Baked(KitMesh mesh, AfarShape shape, AfarSheet sheet = null)
    {
        var whole = new AfarWhole(mesh);
        var pictures = sheet == null ? null : shape.charts.ConvertAll(c => new AfarPicture(c));
        var told = Looked(whole, shape, pictures);
        var facings = Facings(shape);
        return sheet == null ? Toned(shape, told, facings) : Pictured(shape, told, facings, pictures, sheet);
    }

    static AfarTold[] Looked(AfarWhole whole, AfarShape shape, List<AfarPicture> pictures)
    {
        var told = new AfarTold[shape.faces.Count];
        for (int f = 0; f < told.Length; f++) told[f] = new AfarTold();
        var far = new AfarSolid(shape);
        foreach (var (up, around, share) in seenFrom)
            for (int k = 0; k < around; k++)
            {
                var toward = AfarLight.Way(360f * (k + 0.25f) / around, up);
                AfarView near = new AfarView(toward, whole.lo, whole.hi, Dots).Draw(whole.solid), cheap = new AfarView(toward, whole.lo, whole.hi, Dots).Draw(far);
                Compared(near, cheap, (t, shares, u, on) =>
                {
                    int f = far.owner[u / 3];
                    float square = Mathf.Max(LeastSquare, Vector3.Dot(toward, shape.faces[f].Way)), counts = share * square * square;
                    var seen = whole.At(t, shares);
                    told[f].Add(seen, toward, counts);
                    pictures?[shape.faces[f].chart].Told(on).Add(seen, toward, counts);
                }, whole.solid, far);
            }
        return told;
    }

    static void Compared(AfarView near, AfarView cheap, Action<int, Vector3, int, Vector2> both, AfarSolid whole, AfarSolid far)
    {
        for (int dot = 0; dot < near.hit.Length; dot++)
        {
            int t = near.hit[dot], u = cheap.hit[dot];
            if (t == AfarView.Nothing || u == AfarView.Nothing) continue;
            both(t, near.Shares(dot, whole.Corners(t)), u, far.On(u, cheap.Shares(dot, far.Corners(u))));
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

    static KitMesh.Skin Toned(AfarShape shape, AfarTold[] told, Vector3[][] facings)
    {
        var skin = new KitMesh.Skin(Look);
        var all = new AfarTold();
        foreach (var t in told) all.Add(t);
        if (!all.Known) return skin;
        for (int f = 0; f < told.Length; f++)
        {
            var tone = Tones.At((told[f].Known ? told[f] : all).Answer(facings[f]));
            Lay(skin, shape.faces[f], facings[f], _ => tone);
        }
        return skin;
    }

    static KitMesh.Skin Pictured(AfarShape shape, AfarTold[] told, Vector3[][] facings, List<AfarPicture> pictures, AfarSheet sheet)
    {
        var skin = new KitMesh.Skin(AfarSheet.Look);
        for (int f = 0; f < told.Length;)
        {
            int chart = shape.faces[f].chart, first = f, from = skin.vertices.Count;
            var all = new AfarTold();
            for (; f < told.Length && shape.faces[f].chart == chart; f++)
            {
                var face = shape.faces[f];
                var own = facings[f];
                pictures[chart].Painted(face.on, i => own[i]);
                all.Add(told[f]);
                Lay(skin, face, own, i => face.on[i] + new Vector2(AfarSheet.Gutter, AfarSheet.Gutter));
            }
            var (wide, high, dots) = pictures[chart].Whole(all, facings[first][0]);
            sheet.Take(skin, from, skin.vertices.Count, wide, high, dots);
        }
        return skin;
    }
}
