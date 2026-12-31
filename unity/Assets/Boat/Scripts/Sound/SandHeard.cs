using System.Threading.Tasks;
using UnityEngine;

// Dry sand heard running past the feet (#1731, -running-sand): the thin whisper dry grass has in the wind (WoodRecipes.Grass, no recording of its own), low and just upwind of the ears, as loud as the gust over them moves the sand (RunningSand.Hiss) and only where they stand over dry sand; its loop is made on another thread the first time it blows hard enough. WorldSound calls it.
public sealed class SandHeard
{
    const float Upwind = 3f, Near = 4f, Far = 18f, Follows = 0.3f, EarHigh = 1.6f, HeardUpTo = 5f;

    Voice voice;
    Task<float[]> made;

    public void Hear(Vector3 ear, Sea sea, Transform under)
    {
        if (sea == null) return;
        var wind = sea.weather.Wind;
        float want = RunningSand.Hiss(wind.magnitude * sea.Gust(ear), DryUnder(ear)) * HumsHeard.Room;
        if (voice == null)
        {
            if (want <= 0f) return;
            made ??= LowWork.Run(() => WoodRecipes.Grass.Looped());
            if (!made.IsCompletedSuccessfully) return;
            voice = Voices.Loop("Wind", Noise.Clip("Sand running", made.Result), under, true, Near, Far);
            voice.source.volume = 0f;
        }
        voice.source.transform.position = ear - wind.normalized * Upwind + Vector3.down * EarHigh;
        voice.source.volume = Mathf.Lerp(voice.source.volume, want, 1f - Mathf.Exp(-GameClock.Step / Follows));
    }

    static float DryUnder(Vector3 ear)
    {
        var isles = GroundHere.Now;
        var xz = new Vector2(ear.x, ear.z);
        var plan = isles != null ? isles.PlanAt(xz) : null;
        if (plan == null) return 0f;
        float ground = plan.Height(xz);
        var local = xz - plan.centre;
        if (ground < LandLook.HighWaterAt(local) || ear.y - ground > HeardUpTo) return 0f;
        return LandLook.SandOn(plan, local, ground, 1f);
    }

    public void Forget()
    {
        if (voice == null) return;
        if (voice.source != null && voice.source.clip != null) Object.Destroy(voice.source.clip);
        Voices.Forget(voice);
        voice = null;
        made = null;
    }
}
