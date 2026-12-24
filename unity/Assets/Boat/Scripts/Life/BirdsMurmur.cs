using UnityEngine;

// The thousand voices of a bird mountain heard as one murmur (what one hears; K43), by the hour and by its hush: there all day from the sea on, thin by night, gone in the few seconds the birds need to fall silent, one ledge after another, and nothing at all while they lie flat: what is left then is the wind, which was there all the time, and that is how a player notices. After it the voices come back slowly, from the first bird on. Only a colony grown to a crowd (Colony.crowd) murmurs so.
public static class BirdsMurmur
{
    public const float Loud = 0.72f, Near = 260f, Far = 1500f, FallsSilentIn = 3.2f, ComesBackIn = 26f, ByNight = 0.16f, WakesFrom = 4.8f, AwakeBy = 6.2f, SettlesFrom = 18.6f, SettledBy = 20.6f;

    public static float Awake(float hour) => Mathf.Lerp(ByNight, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(WakesFrom, AwakeBy, hour)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(SettlesFrom, SettledBy, hour))));

    public static float Voices(ColonyHush? hush, double clock)
    {
        if (hush is not { } h || clock < h.silent) return 1f;
        if (clock < h.rises) return 1f - Mathf.SmoothStep(0f, 1f, (float)(clock - h.silent) / FallsSilentIn);
        float back = Mathf.Clamp01((float)(clock - h.rises) / ComesBackIn);
        return back * back;
    }

    public static float Now(float hour, ColonyHush? hush, double clock, float storm) => Loud * Awake(hour) * Voices(hush, clock) * (1f - 0.7f * Mathf.Clamp01(storm));

    public static Vector3 From(Vector3 roost, Vector3 ear)
    {
        var to = new Vector2(ear.x - roost.x, ear.z - roost.z);
        float spread = Mathf.Min(to.magnitude * 0.6f, 60f);
        var off = to.sqrMagnitude > 1f ? to.normalized * spread : Vector2.zero;
        return new Vector3(roost.x + off.x, roost.y, roost.z + off.y);
    }
}
