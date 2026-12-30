using System.Collections.Generic;
using UnityEngine;

// What stands against the sky at sea besides stone (-sea-on-the-way), as corners the rocks' shader paints (Shaders/SeaRock.shader): a seal, a wreck's mast over the water, a fisher's boat, each its building kit's shape made one piece whatever looks it was of, so that each is one draw, and marked as wet hide, as wood or as of its own colour, the first two of which take the light of the sky behind them along their edge.
public static class SeaThings
{
    public const byte Hide = 140, Wood = SeaRockMade.Bark, Own = SeatedAt.OwnColour;
    public const float MastFrom = -1.2f;

    static (byte white, byte tone, byte kind, byte open) Of(string look, byte usual)
    {
        var c = KitMesh.ColourOf(look);
        if (usual == Own) return ((byte)(255f * c.r), (byte)(255f * c.g), Own, (byte)(255f * c.b));
        float bright = 0.3f * c.r + 0.6f * c.g + 0.1f * c.b;
        return usual == Hide ? ((byte)(look == CityLooks.HidePale ? 230 : 0), (byte)(255f * Mathf.Clamp01(bright * 1.6f)), Hide, (byte)235) : ((byte)0, (byte)(255f * Mathf.Clamp01(bright * 1.5f)), Wood, (byte)235);
    }

    static float Top(KitMesh.Skin skin, int t) => Mathf.Max(skin.vertices[skin.triangles[t]].y, Mathf.Max(skin.vertices[skin.triangles[t + 1]].y, skin.vertices[skin.triangles[t + 2]].y));

    public static CliffPiece.Part Whole(KitMesh mesh, byte kind, float from = float.NegativeInfinity)
    {
        var corners = new List<CliffPiece.Corner>();
        var tris = new List<int>();
        foreach (var skin in mesh.skins)
        {
            var (white, tone, of, open) = Of(skin.look, kind);
            var place = new Dictionary<int, int>();
            int Corner(int v)
            {
                if (place.TryGetValue(v, out int k)) return k;
                corners.Add(new CliffPiece.Corner { at = skin.vertices[v], way = CliffPiece.Packed(skin.normals[v].normalized), look = new Color32(white, tone, of, open) });
                return place[v] = corners.Count - 1;
            }
            for (int t = 0; t < skin.triangles.Count; t += 3)
                if (Top(skin, t) >= from) tris.AddRange(new[] { Corner(skin.triangles[t]), Corner(skin.triangles[t + 1]), Corner(skin.triangles[t + 2]) });
        }
        return new CliffPiece.Part { corners = corners.ToArray(), tris = tris.ToArray(), curtain = tris.Count };
    }

    public static KitMesh Under(KitMesh mesh, float from)
    {
        foreach (var skin in mesh.skins)
            for (int t = skin.triangles.Count - 3; t >= 0; t -= 3)
                if (Top(skin, t) >= from) skin.triangles.RemoveRange(t, 3);
        return mesh;
    }

    public static CliffPiece.Part Seal(int seed, bool up) => Whole(KitMesh.Of(HalfWayShapes.Seal(seed, up ? 1f : 0.1f)), Hide);

    public static CliffPiece.Part Fisher(int seed) => Whole(KitMesh.Of(FisherAtNight.Boat(seed)), Own);

    public static CliffPiece.Part Mast(int seed) => Whole(KitMesh.Of(HalfWayShapes.Wreck(seed)), Wood, MastFrom);
}
