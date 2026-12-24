using UnityEngine;

// The rain on what is near the ears (-ears, #1430): from the same rays, how loud it patters on thatch overhead, on a deck, on a sail or an awning, on leaves, on sand and earth, on still water and on one's own hat, each by how near it is and how much of the round it fills; and the drip after, from what is overhead or beside, as long as it was soaked.
public sealed class RainOn
{
    public enum On { Thatch, Deck, Sail, Leaves, Sand, Water, Hat, Drip }

    public const int Count = 8;
    public const float Level = 0.9f, Soaks = 40f, DripsFor = 100f, HatAt = 0.55f, Around = 0.65f, DripLevel = 0.4f;

    public readonly float[] loud = new float[Count];
    public readonly Vector2[] from = new Vector2[Count];
    public float Soaked { get; private set; }

    static int Of(Stuff stuff) => stuff switch
    {
        Stuff.Thatch => (int)On.Thatch,
        Stuff.Wood or Stuff.Stone => (int)On.Deck,
        Stuff.Cloth => (int)On.Sail,
        Stuff.Leaves => (int)On.Leaves,
        Stuff.Sand or Stuff.Earth => (int)On.Sand,
        Stuff.Water => (int)On.Water,
        _ => -1,
    };

    public void Hear(EarHit[] hits, EarPlace place, float falling, float dt)
    {
        System.Array.Clear(loud, 0, Count);
        System.Array.Clear(from, 0, Count);
        for (int i = 0; i < EarRays.Count; i++)
        {
            int on = Of(hits[i].stuff);
            if (on < 0) continue;
            var way = EarRays.Ways[i];
            bool under = way.y < 0f && place.inside > 0.5f;
            if (under) continue;
            float near = EarRays.Shares[i] * 2.6f / (1f + hits[i].far * hits[i].far / 9f);
            if (way.y > 0f && way.y < 0.2f && on != (int)On.Leaves) near *= 0.25f;
            loud[on] += near;
            from[on] += new Vector2(way.x, way.z) * near;
        }
        float over = 0f;
        for (int k = 0; k < Count; k++)
        {
            from[k] = loud[k] > 0f ? from[k] / loud[k] : Vector2.zero;
            if (k is (int)On.Thatch or (int)On.Sail or (int)On.Leaves) over = Mathf.Max(over, loud[k]);
            loud[k] = Mathf.Sqrt(Mathf.Clamp01(loud[k]));
        }
        loud[(int)On.Hat] = HatAt * (1f - Mathf.Clamp01(place.roofed * 1.4f));
        float fall = Mathf.Pow(Mathf.Clamp01(falling), 0.6f);
        for (int k = 0; k < (int)On.Drip; k++) loud[k] *= fall * Level;
        Soaked = falling > 0.03f ? Mathf.MoveTowards(Soaked, 1f, dt * (0.3f + falling) / Soaks) : Mathf.Max(0f, Soaked - dt / DripsFor);
        loud[(int)On.Drip] = DripLevel * Mathf.Sqrt(Mathf.Clamp01(over * 1.5f)) * Mathf.Pow(Soaked, 1.5f) * (1f - 0.8f * Mathf.Clamp01(falling * 4f));
    }

    static readonly float[] pitches = { 0.72f, 0.95f, 1f, 1f, 0.9f, 1f, 1.12f, 1f }, tops = { 2100f, 9000f, 6500f, 10000f, 3800f, 12000f, 5200f, 6000f };

    public static float PitchOf(On on) => pitches[(int)on];

    public static float HzOf(On on) => tops[(int)on];

    public static float BedShare(EarPlace place) => Mathf.Lerp(0.7f, 1f, place.inside);
}
