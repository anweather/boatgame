using UnityEngine;

// Room made for a voice (#1567): how loud a murmur is where it leaves the mouth and how it falls off, and how much softer the surf, the wash, the wind and the leaves are for the one player somebody is talking to, gone down in half a second and back in two, so a voice 2.5 m off stands about 10 dB over the surf; a gale, far over both, still drowns it.
public static class HumRoom
{
    public const float Volume = 1f, Near = 1.55f, Far = 14f, SofterDb = 3f, GoesDown = 0.5f, ComesBack = 2f;

    public static float Step(float softened, bool talkedTo, float dt) => Mathf.MoveTowards(softened, talkedTo ? 1f : 0f, dt / (talkedTo ? GoesDown : ComesBack));

    public static float Share(float softened) => NewSounds.Ears ? 1f : Mathf.Pow(10f, -SofterDb * softened / 20f);

    public static float VoiceDb(float volume, float near, float metres) => 20f * Mathf.Log10(volume * (metres <= near ? 1f : near / metres));
}
