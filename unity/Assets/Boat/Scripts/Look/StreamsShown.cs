using System.Collections.Generic;
using UnityEngine;

// The gravel along an island's streams handed to the shaders (#1819, -gravel-streams): GravelFine's map as the few textures Shaders/StreamBanks.hlsl reads, one island's at a time, and of a material the copy that draws a stream (On), made once and kept.
public static class StreamsShown
{
    const string Word = "GRAVEL_STREAMS";

    static readonly int DotsId = Shader.PropertyToID("_StreamDots"), AtId = Shader.PropertyToID("_StreamAt"), LinesId = Shader.PropertyToID("_StreamLines"), TurfId = Shader.PropertyToID("_StreamTurf");
    static readonly int RectId = Shader.PropertyToID("_StreamRect"), SizeId = Shader.PropertyToID("_StreamSize"), GravelId = Shader.PropertyToID("_StreamGravel");
    static readonly Dictionary<Material, Material> copies = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Begins() => copies.Clear();

    public static Material On(Material of)
    {
        if (copies.TryGetValue(of, out var known) && known != null) return known;
        var copy = new Material(of) { name = of.name + ", by a stream", hideFlags = HideFlags.DontSave };
        copy.EnableKeyword(Word);
        return copies[of] = copy;
    }

    public static void Off(Material copy) => copy.DisableKeyword(Word);

    public static void Hand(Texture2D dots, Texture2D turf, Texture2D at, Texture2D lines, Vector4 rect, Vector4 size, Color gravel)
    {
        Shader.SetGlobalTexture(DotsId, dots);
        Shader.SetGlobalTexture(TurfId, turf);
        Shader.SetGlobalTexture(AtId, at);
        Shader.SetGlobalTexture(LinesId, lines);
        Shader.SetGlobalVector(RectId, rect);
        Shader.SetGlobalVector(SizeId, size);
        Shader.SetGlobalVector(GravelId, gravel);
    }
}
