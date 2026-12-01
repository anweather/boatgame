using System.Collections.Generic;
using UnityEngine;

// Water added to the sea for a while by something that is not a wave of the wave set (D41's ring wave first): each source gives its height and its water's motion at a place and a moment of the world's clock, the sea's samples (SeaSampler, so every hull floats on it) add them to the waves', and a source that is over leaves by itself. A source drawn as a ring hands the sea's shader its ring (SeaRingWaves.hlsl, at most MostDrawn at once); the rest is felt but not drawn.
public interface ISeaHeightSource
{
    bool Over(double world);
    float HeightAt(Vector3 at, double world);
    Vector3 FlowAt(Vector3 at, double world);
    bool DrawnRing(double world, out Vector4 place, out Vector4 crest);
}

public static class SeaHeightSources
{
    public const int MostDrawn = 4;

    static List<ISeaHeightSource> sources = new();
    static readonly Vector4[] places = new Vector4[MostDrawn], crests = new Vector4[MostDrawn];
    static readonly int placesId = Shader.PropertyToID("_SeaRingPlaces"), crestsId = Shader.PropertyToID("_SeaRingCrests"), countId = Shader.PropertyToID("_SeaRingCount");

    public static int Count => sources.Count;

    public static void Add(ISeaHeightSource source)
    {
        if (sources.Contains(source)) return;
        var next = new List<ISeaHeightSource>(sources) { source };
        sources = next;
    }

    public static void Remove(ISeaHeightSource source)
    {
        if (!sources.Contains(source)) return;
        var next = new List<ISeaHeightSource>(sources);
        next.Remove(source);
        sources = next;
    }

    public static void Clear() => sources = new List<ISeaHeightSource>();

    public static float HeightAt(Vector3 at, double world)
    {
        var now = sources;
        float sum = 0f;
        for (int i = 0; i < now.Count; i++) sum += now[i].HeightAt(at, world);
        return sum;
    }

    public static Vector3 FlowAt(Vector3 at, double world)
    {
        var now = sources;
        var sum = Vector3.zero;
        for (int i = 0; i < now.Count; i++) sum += now[i].FlowAt(at, world);
        return sum;
    }

    public static int DropOver(double world)
    {
        var now = sources;
        List<ISeaHeightSource> kept = null;
        for (int i = 0; i < now.Count; i++)
        {
            if (!now[i].Over(world)) continue;
            kept ??= new List<ISeaHeightSource>(now);
            kept.Remove(now[i]);
        }
        if (kept == null) return 0;
        int dropped = now.Count - kept.Count;
        sources = kept;
        return dropped;
    }

    public static int Draw(double world)
    {
        var now = sources;
        int n = 0;
        for (int i = 0; i < now.Count && n < MostDrawn; i++)
            if (now[i].DrawnRing(world, out places[n], out crests[n])) n++;
        for (int i = n; i < MostDrawn; i++) places[i] = crests[i] = Vector4.zero;
        Shader.SetGlobalVectorArray(placesId, places);
        Shader.SetGlobalVectorArray(crestsId, crests);
        Shader.SetGlobalFloat(countId, n);
        return n;
    }
}
