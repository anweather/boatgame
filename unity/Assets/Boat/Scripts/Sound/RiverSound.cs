using System.Threading.Tasks;
using UnityEngine;

// A river in the ear (#1756, -river-to-follow): the four loops of RiverRecipes, each made on another thread the first time it is near, placed and as loud as RiverHeard says, dulled while the ground lies between. With no river raised it asks nothing. WorldSound calls it.
public sealed class RiverSound
{
    const float Follows = 0.35f, AsksEvery = 0.2f, Clear = 20000f, Dulled = 950f, From = 0.01f;

    readonly Voice[] voices = new Voice[RiverHeard.Kinds];
    readonly Task<float[]>[] made = new Task<float[]>[RiverHeard.Kinds];
    readonly AudioLowPassFilter[] dulls = new AudioLowPassFilter[RiverHeard.Kinds];
    readonly RiverEar[] heard = new RiverEar[RiverHeard.Kinds];
    float nextAsk;
    int asks, calls = -1, splashes = -1;
    AudioClip whistle, plop;
    bool any;

    public void Hear(Vector3 ear, Transform under, Vector2 wind = default)
    {
        if (!any && !RiverHeard.Any) return;
        using var cost = Cost.Of("RiverSound.Hear");
        any = true;
        Living();
        if (GameClock.Reached(nextAsk))
        {
            nextAsk = GameClock.Next(AsksEvery / RiverHeard.Kinds);
            asks = (asks + 1) % RiverHeard.Kinds;
            heard[asks] = RiverHeard.Hear(ear, asks, wind);
        }
        float k = 1f - Mathf.Exp(-GameClock.Step / Follows);
        for (int kind = 0; kind < voices.Length; kind++)
        {
            var here = heard[kind];
            if (voices[kind] == null && !Begun(kind, here, under)) continue;
            var source = voices[kind].source;
            source.volume = Mathf.Lerp(source.volume, here.loud * Truly.Share(kind is RiverHeard.Fall or RiverHeard.Roar ? "Falls" : "Stream"), k);
            dulls[kind].cutoffFrequency = Mathf.Lerp(dulls[kind].cutoffFrequency, Mathf.Lerp(Dulled, Clear, here.open * here.open), k);
            if (here.loud > 0f) source.transform.position = Vector3.Lerp(source.transform.position, here.at, k);
        }
    }

    bool Begun(int kind, in RiverEar here, Transform under)
    {
        if (here.loud < From) return false;
        made[kind] ??= LowWork.Run(() => RiverRecipes.Of(kind).Looped());
        if (made[kind].IsFaulted)
        {
            Debug.LogException(made[kind].Exception);
            made[kind] = new TaskCompletionSource<float[]>().Task;
        }
        if (!made[kind].IsCompletedSuccessfully) return false;
        var voice = Voices.Loop(kind is RiverHeard.Fall or RiverHeard.Roar ? "Falls" : "Stream", Noise.Clip(RiverRecipes.Of(kind).name, made[kind].Result), under, true, 4f, kind == RiverHeard.Roar ? 2200f : 300f);
        voice.fall = _ => 1f;
        voice.source.rolloffMode = AudioRolloffMode.Custom;
        voice.source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, AnimationCurve.Constant(0f, 1f, 1f));
        voice.source.volume = 0f;
        voice.source.transform.position = here.at;
        dulls[kind] = voice.source.gameObject.AddComponent<AudioLowPassFilter>();
        dulls[kind].cutoffFrequency = Dulled;
        voices[kind] = voice;
        Debug.Log($"RIVER HEARD {RiverRecipes.Of(kind).name}, {here.loud:0.00} loud");
        return true;
    }

    void Living()
    {
        if (RiverHeard.LifeAwake(out var centre) is not { } life) return;
        bool first = calls < 0;
        if (first) (whistle, plop) = (Noise.Once(RiverRecipes.Whistle), Noise.Once(RiverRecipes.Plop));
        if (!first && life.calls != calls) Voices.Play("Birds", whistle, life.heardAt + centre, 0.5f, 1f, 5f, 90f);
        if (!first && life.splashes != splashes) Voices.Play("Landing", plop, life.heardAt + centre, 0.35f, 1f, 2f, 30f);
        (calls, splashes) = (life.calls, life.splashes);
    }

    public void Forget()
    {
        foreach (var clip in new[] { whistle, plop })
            if (clip != null) Object.Destroy(clip);
        calls = splashes = -1;
        for (int kind = 0; kind < voices.Length; kind++)
        {
            if (voices[kind] == null) continue;
            if (voices[kind].source != null && voices[kind].source.clip != null) Object.Destroy(voices[kind].source.clip);
            Voices.Forget(voices[kind]);
            (voices[kind], made[kind]) = (null, null);
        }
    }
}
