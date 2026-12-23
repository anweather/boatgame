// No chunk of broken rock changes its fineness at a stroke (#1660): for half a second the old skin and the new are both drawn, each in its own share of the screen's dots (Look/StandIn.hlsl: the dither a dot has, the same for both; the new skin takes the dots below the share, the old those above), so no dot is left empty, none is drawn by both and only a few change in any one frame. A chunk stays whole and held while a fade is on it, and one that a fade holds is not changed again until it ends.
using System.Collections.Generic;
using UnityEngine;

public sealed class RockFade
{
    public const float Seconds = 0.5f;
    public static readonly Vector2 Whole = new(0f, 1f);

    sealed class One
    {
        public CliffKey top;
        public double began;
        public CliffKey[] coming, going;
    }

    readonly RockChunks chunks;
    readonly List<One> fading = new();
    readonly HashSet<CliffKey> held = new();

    public RockFade(RockChunks chunks) => this.chunks = chunks;

    public int Count => fading.Count;

    public int Drawn => held.Count;

    public bool Holds(CliffKey key) => held.Contains(key);

    public bool Touches(CliffKey top)
    {
        foreach (var one in fading)
            if (one.top.level <= top.level ? chunks.Holds(one.top, top) : chunks.Holds(top, one.top)) return true;
        return false;
    }

    public void Begin(CliffKey top, List<CliffKey> coming, List<CliffKey> going, double now)
    {
        var one = new One { top = top, began = now, coming = coming.ToArray(), going = going.ToArray() };
        fading.Add(one);
        foreach (var key in one.coming) held.Add(key);
        foreach (var key in one.going) held.Add(key);
    }

    public static float ShareAt(double since) => Mathf.Clamp01((float)(since / Seconds));

    public static Vector2 Coming(float share) => share >= 1f ? Whole : new Vector2(0f, share);

    public static Vector2 Going(float share) => new(share, 1f);

    public void Step(double now, List<(CliffKey key, Vector2 band)> bands, List<CliffKey> gone)
    {
        bands.Clear();
        gone.Clear();
        for (int k = fading.Count - 1; k >= 0; k--)
        {
            var one = fading[k];
            float share = ShareAt(now - one.began);
            foreach (var key in one.coming) bands.Add((key, Coming(share)));
            if (share < 1f)
            {
                foreach (var key in one.going) bands.Add((key, Going(share)));
                continue;
            }
            foreach (var key in one.coming) held.Remove(key);
            foreach (var key in one.going)
            {
                held.Remove(key);
                gone.Add(key);
            }
            fading.RemoveAt(k);
        }
    }

    public static float Dither(int x, int y)
    {
        float inner = x * 0.06711056f + y * 0.00583715f, outer = 52.9829189f * (inner - Mathf.Floor(inner));
        return outer - Mathf.Floor(outer);
    }

    public static bool Takes(Vector2 band, float dither) => dither >= band.x && (band.y >= 1f || dither < band.y);
}
