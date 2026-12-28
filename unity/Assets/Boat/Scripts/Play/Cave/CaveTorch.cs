using UnityEngine;

// A torch in a cave: eleven minutes of fire, its last one dying so that one sees the end coming, lighting three to five metres. Its flame leans with the air of the place and away from the way the hand moves, flutters where air comes through a crack, goes out in water and is lit again from another. It says where its light is, how bright and how far.
public sealed class CaveTorch
{
    public const float Burns = 660f, Dies = 75f, Near = 3.2f, Far = 5f, Head = 0.42f, LeansMost = 0.85f;

    public float left = Burns, bright = 1f, reach = Far, flutter;
    public bool lit = true;
    public Vector3 lean, at;
    public int seed;
    float clock;

    public Vector3 Flame => at + Vector3.up * 0.09f + lean * 0.1f;

    public void Step(float dt, Vector3 to, Vector3 air, bool wet)
    {
        var moved = dt > 0f ? (to - at) / dt : Vector3.zero;
        if (moved.magnitude > 8f) moved = Vector3.zero;
        at = to;
        clock += dt;
        if (wet) lit = false;
        if (lit) left = Mathf.Max(0f, left - dt);
        if (left <= 0f) lit = false;
        var wind = air - moved;
        float blows = wind.magnitude;
        var want = blows > 1e-4f ? wind / blows * (LeansMost * (1f - Mathf.Exp(-blows * 1.3f))) : Vector3.zero;
        lean += (want - lean) * (1f - Mathf.Exp(-dt * 7f));
        flutter += (Mathf.Clamp01(air.magnitude * 0.8f) - flutter) * (1f - Mathf.Exp(-dt * 3f));
        float dying = Mathf.Clamp01(left / Dies), deep = 0.05f + 0.16f * flutter + 0.2f * (1f - dying);
        bright = lit ? (0.25f + 0.75f * Mathf.Sqrt(dying)) * (1f - deep * Flicker()) : 0f;
        reach = lit ? Mathf.Lerp(Near, Far, bright) : 0f;
    }

    float Flicker()
    {
        float t = clock + seed * 17.3f;
        return 0.5f + 0.22f * Mathf.Sin(t * 9.1f) + 0.16f * Mathf.Sin(t * 14.7f + 1.3f) + 0.12f * Mathf.Sin(t * 23.9f + 4.1f);
    }

    public bool LitFrom(CaveTorch other)
    {
        if (lit || !other.lit || left <= 0f || (other.Flame - Flame).magnitude > 0.35f) return false;
        lit = true;
        return true;
    }
}
