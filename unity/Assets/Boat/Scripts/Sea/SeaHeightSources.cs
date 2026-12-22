using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Water added to the sea for a while by something that is not a wave of the wave set (D41's ring wave, X23's rogue wave): each source gives its height and its water's motion at a place and a moment of the world's clock, the sea's samples (SeaSampler, so every hull floats on it) add them to the waves', and a source that is over leaves by itself; where two meet their heights add. A source drawn as a ring hands the sea's shader its ring (SeaRingWaves.hlsl, at most MostDrawn at once: its middle, crests, a rogue's sector, the depth it dies under and the steepness it breaks over); the rest is felt but not drawn. The breaking: the sources' steepness at a place adds as their heights do, and where a source that can break (BreaksOver over 0, the rogue) stands there, the sum past its BreaksOver breaks, harder the steeper (BreakingAt, which the sea adds to its own breaking crests, B286); a source that cannot break alone (a meteor's ring) still steepens one that can. How a source's break comes aboard a deck (DeckBreak, X23's steeper wall: the rogue's numbers in strikes.json): the water a metre of gunwale facing it takes in a second, how far over a gunwale it reaches, its surge's share of its crests' speed and how high its spray is thrown; the sea takes the heavier of that and its own crests' while one that can break is in it. Rise leaves the sources out: the height they add at a place, for a resting boat's guard (Boat.SeaRisesAtMost). A hull's many samples take every source's height and flow at once (AddTo, B378), each source reading what lies under a place once a sample.
public interface ISeaHeightSource
{
    bool Over(double world);
    float HeightAt(Vector3 at, double world);
    Vector3 FlowAt(Vector3 at, double world);
    bool DrawnRing(double world, out Vector4 place, out Vector4 crest, out Vector4 way, out Vector4 more, out float white);
    float SteepnessAt(Vector3 at, double world);
    float BreaksOver { get; }
    Vector3 CrestVelocity { get; }
    DeckBreak Deck { get; }
    void AddAt(Vector3 at, double world, ref SeaSourceSample sample);
    bool Misses(Vector3 least, Vector3 most, double world);
}

public struct SeaSourceSample
{
    public float height;
    public Vector3 flow;
    public bool groundKnown;
    public float ground;
}

public readonly struct DeckBreak
{
    public readonly float Inflow, Reach, Surge, Spray;

    public DeckBreak(float inflow, float reach, float surge, float spray)
    {
        Inflow = inflow;
        Reach = reach;
        Surge = surge;
        Spray = spray;
    }
}

public static class SeaHeightSources
{
    public const int MostDrawn = 4;

    static List<ISeaHeightSource> sources = new();
    public const float BreakBand = 0.25f;

    static readonly Vector4[] places = new Vector4[MostDrawn], crests = new Vector4[MostDrawn], ways = new Vector4[MostDrawn], mores = new Vector4[MostDrawn], whites = new Vector4[MostDrawn];
    static readonly int placesId = Shader.PropertyToID("_SeaRingPlaces"), crestsId = Shader.PropertyToID("_SeaRingCrests"), waysId = Shader.PropertyToID("_SeaRingWays"), moresId = Shader.PropertyToID("_SeaRingMore"), whitesId = Shader.PropertyToID("_SeaRingWhite"), countId = Shader.PropertyToID("_SeaRingCount");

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

    public static void AddTo(Vector3[] places, int n, double world, float[] height, Vector3[] velocity)
    {
        var now = sources;
        if (now.Count == 0 || n <= 0) return;
        var least = places[0];
        var most = places[0];
        for (int i = 1; i < n; i++)
        {
            least = Vector3.Min(least, places[i]);
            most = Vector3.Max(most, places[i]);
        }
        ulong reaching = now.Count > 64 ? ulong.MaxValue : 0UL;
        for (int s = 0; s < now.Count && s < 64; s++)
            if (!now[s].Misses(least, most, world)) reaching |= 1UL << s;
        if (reaching == 0UL) return;
        for (int i = 0; i < n; i++)
        {
            var sample = new SeaSourceSample();
            for (int s = 0; s < now.Count; s++)
                if (s >= 64 || (reaching & (1UL << s)) != 0UL) now[s].AddAt(places[i], world, ref sample);
            height[i] += sample.height;
            velocity[i] += sample.flow;
        }
    }

    public static Vector3 FlowAt(Vector3 at, double world)
    {
        var now = sources;
        var sum = Vector3.zero;
        for (int i = 0; i < now.Count; i++) sum += now[i].FlowAt(at, world);
        return sum;
    }

    public static bool CanBreak
    {
        get
        {
            var now = sources;
            for (int i = 0; i < now.Count; i++)
                if (now[i].BreaksOver > 0f) return true;
            return false;
        }
    }

    public static float BreakingAt(Vector3 at, double world)
    {
        var now = sources;
        float steep = 0f, over = 0f;
        for (int i = 0; i < now.Count; i++)
        {
            float s = now[i].SteepnessAt(at, world);
            if (s <= 0f) continue;
            steep += s;
            if (now[i].BreaksOver > 0f && (over <= 0f || now[i].BreaksOver < over)) over = now[i].BreaksOver;
        }
        return over > 0f ? Mathf.Clamp01((steep - over) / (over * BreakBand)) : 0f;
    }

    public static Vector3 CrestVelocity
    {
        get
        {
            var now = sources;
            for (int i = 0; i < now.Count; i++)
                if (now[i].BreaksOver > 0f) return now[i].CrestVelocity;
            return Vector3.zero;
        }
    }

    public static DeckBreak Deck
    {
        get
        {
            var now = sources;
            for (int i = 0; i < now.Count; i++)
                if (now[i].BreaksOver > 0f) return now[i].Deck;
            return default;
        }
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

    static readonly List<(bool breaks, Vector4 place)> live = new();
    static readonly List<(Vector4 place, Vector4 crest, Vector4 way, Vector4 more, Vector4 white)> drawable = new();

    public static List<int> RingsToDraw(IReadOnlyList<(bool breaks, Vector4 place)> rings, Vector2 eye, int most)
    {
        var order = new List<int>();
        for (int i = 0; i < rings.Count; i++) order.Add(i);
        float Front(int i)
        {
            var p = rings[i].place;
            return Mathf.Max(0f, Mathf.Abs((eye - new Vector2(p.x, p.y)).magnitude - p.z) - p.w);
        }
        order.Sort((a, b) => rings[a].breaks != rings[b].breaks ? (rings[a].breaks ? -1 : 1) : Front(a).CompareTo(Front(b)));
        if (order.Count > most) order.RemoveRange(most, order.Count - most);
        return order;
    }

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
