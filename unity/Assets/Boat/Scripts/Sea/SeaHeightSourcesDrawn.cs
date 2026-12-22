using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The sea's added water drawn (SeaHeightSources): the rings of the sources that have one handed to the sea's shader each frame (SeaRingWaves.hlsl), at most MostDrawn, those that can break first and then the nearest fronts to the eye.
public static partial class SeaHeightSources
{
    static readonly Vector4[] places = new Vector4[MostDrawn], crests = new Vector4[MostDrawn], ways = new Vector4[MostDrawn], mores = new Vector4[MostDrawn], whites = new Vector4[MostDrawn];
    static readonly int placesId = Shader.PropertyToID("_SeaRingPlaces"), crestsId = Shader.PropertyToID("_SeaRingCrests"), waysId = Shader.PropertyToID("_SeaRingWays"), moresId = Shader.PropertyToID("_SeaRingMore"), whitesId = Shader.PropertyToID("_SeaRingWhite"), countId = Shader.PropertyToID("_SeaRingCount");

    static readonly List<(bool breaks, Vector4 place)> live = new();
    static readonly List<(Vector4 place, Vector4 crest, Vector4 way, Vector4 more, Vector4 white)> drawable = new();

    public static int Draw(double world)
    {
        var now = sources;
        live.Clear();
        drawable.Clear();
        for (int i = 0; i < now.Count; i++)
            if (now[i].DrawnRing(world, out var place, out var crest, out var way, out var more, out float white))
            {
                live.Add((now[i].BreaksOver > 0f, place));
                drawable.Add((place, crest, way, more, new Vector4(white, 0f, 0f, 0f)));
            }
        var cam = Camera.main;
        var eye = cam != null ? new Vector2(cam.transform.position.x, cam.transform.position.z) : Vector2.zero;
        int n = 0;
        foreach (int i in live.Count > MostDrawn ? RingsToDraw(live, eye, MostDrawn) : Enumerable.Range(0, live.Count).ToList())
        {
            (places[n], crests[n], ways[n], mores[n], whites[n]) = drawable[i];
            n++;
        }
        for (int i = n; i < MostDrawn; i++) places[i] = crests[i] = ways[i] = mores[i] = whites[i] = Vector4.zero;
        Shader.SetGlobalVectorArray(placesId, places);
        Shader.SetGlobalVectorArray(crestsId, crests);
        Shader.SetGlobalVectorArray(waysId, ways);
        Shader.SetGlobalVectorArray(moresId, mores);
        Shader.SetGlobalVectorArray(whitesId, whites);
        Shader.SetGlobalFloat(countId, n);
        return n;
    }
}
