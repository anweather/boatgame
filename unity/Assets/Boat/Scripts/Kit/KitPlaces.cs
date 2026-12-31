using System.Collections.Generic;
using UnityEngine;

// Where each corner of a building kit's skin lies on its paint's picture, and which lamps and rooms light it, by its look alone: plain numbers, so a skin is made ready on a worker (KitPacked) or on the drawing thread (KitDrawn) alike.
public static class KitPlaces
{
    public const float PlaitMetres = 0.6f;

    public static List<Vector2> Of(KitMesh.Skin k)
    {
        if (k.look == CityLooks.Missing) return Checked(k);
        if (Plaited(k.look)) return Metred(k, PlaitMetres);
        var uvs = new List<Vector2>();
        for (int i = 0; k.Painted && i < k.vertices.Count; i++) uvs.Add(k.UvOf(i));
        return uvs;
    }

    public static bool Plaited(string look) => KitMesh.Outdoors(look) is CityLooks.Plait or CityLooks.OldPlait;

    public static List<Vector2> Metred(KitMesh.Skin k, float metres)
    {
        var uvs = new List<Vector2>(k.vertices.Count);
        if (k.vertices.Count == 0) return uvs;
        var first = k.vertices[0];
        var origin = new Vector3(Mathf.Floor(first.x / metres), Mathf.Floor(first.y / metres), Mathf.Floor(first.z / metres)) * metres;
        for (int i = 0; i < k.vertices.Count; i++)
        {
            var p = k.vertices[i] - origin;
            var n = k.normals[i];
            var along = new Vector3(-n.z, 0f, n.x);
            uvs.Add(Mathf.Abs(n.y) > 0.7f || along.sqrMagnitude < 1e-6f ? new Vector2(p.x, p.z) / metres : new Vector2(Vector3.Dot(p, along.normalized), p.y) / metres);
        }
        return uvs;
    }

    public static List<Vector2> Checked(KitMesh.Skin k)
    {
        int n = k.vertices.Count;
        var face = new int[n];
        for (int i = 0; i < n; i++) face[i] = i;
        int Root(int i)
        {
            while (face[i] != i) i = face[i] = face[face[i]];
            return i;
        }
        for (int t = 0; t + 2 < k.triangles.Count; t += 3)
        {
            int a = Root(k.triangles[t]);
            face[Root(k.triangles[t + 1])] = a;
            face[Root(k.triangles[t + 2])] = a;
        }
        var flat = new Vector2[n];
        var least = new Dictionary<int, Vector2>();
        for (int i = 0; i < n; i++)
        {
            var p = k.vertices[i];
            var d = k.normals[i];
            float x = Mathf.Abs(d.x), y = Mathf.Abs(d.y), z = Mathf.Abs(d.z);
            flat[i] = y >= x && y >= z ? new Vector2(p.x, p.z) : x >= z ? new Vector2(p.z, p.y) : new Vector2(p.x, p.y);
            int r = Root(i);
            least[r] = least.TryGetValue(r, out var l) ? Vector2.Min(l, flat[i]) : flat[i];
        }
        var uvs = new List<Vector2>(n);
        float period = Swatches.MissingCheck * 2f;
        for (int i = 0; i < n; i++) uvs.Add((flat[i] - least[Root(i)]) / period + new Vector2(0.75f, 0.75f));
        return uvs;
    }

    public const uint IndoorNear = 1u << 8, IndoorFar = 1u << 9, IndoorFarthest = 1u << 10, UnlitByLamps = 1u << 1, Washed = 1u << 11, Sheltered = 1u << 12;

    public static bool IsWashed(string look) => look is CityLooks.Limewash or CityLooks.OldLimewash or CityLooks.Cob;

    public static uint IndoorLayer(string look)
    {
        float shade = KitMesh.ShadeOf(look);
        return UnlitByLamps | (shade >= KitMesh.NearShade ? IndoorNear : shade >= KitMesh.FarShade ? IndoorFar : IndoorFarthest);
    }

    public static uint Layers(string look, uint was)
    {
        if (look.EndsWith(KitMesh.Indoors)) return IndoorLayer(look);
        if (IsWashed(look)) return was | Washed;
        return look == CityLooks.Lining || KitMesh.IsSheltered(look) ? was | Sheltered : was;
    }
}
