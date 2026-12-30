using UnityEngine;

// A gathering's fire that is not the home village's own (the near village's, the new home's, a small place's), burning as that one does: its light, its flames and its licks, and while it is the one near the eye the village fire's place on the ground's light, which only one fire has (FireHeld: the nearest one's, and the village leaves it alone then).
public sealed class GatheringFire
{
    readonly Light light;
    readonly ParticleSystem[] burning;
    readonly float size;
    readonly int flickers;
    bool holds;

    public Light Light => light;

    public GatheringFire(Village by, Transform under, Vector3 at, float size, int flickers)
    {
        (this.size, this.flickers) = (size, flickers);
        (light, burning) = by.BurnsAs(under, at, size);
    }

    public void Burns(bool lit, bool flares)
    {
        light.enabled = lit;
        foreach (var ps in burning)
        {
            if (ps == null || flares == ps.isEmitting) continue;
            if (flares) ps.Play();
            else ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    public void Grows(float to)
    {
        foreach (var ps in burning)
        {
            if (ps == null) continue;
            var main = ps.main;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            ps.transform.localScale = Vector3.one * to;
        }
    }

    public void Shines(bool near, float bright = 1f, float reaches = 1f)
    {
        holds = FireHeld.By(this, near, Camera.main is { } eye ? (eye.transform.position - light.transform.position).magnitude : 0f);
        if (!near) return;
        if (!light.enabled)
        {
            if (holds) FireLights.Drop(FireLights.VillageFire);
            return;
        }
        var how = BonfireLight.WholeGathering;
        float shines = size * how.bright * bright;
        light.intensity = shines * VillageLights.Flicker((float)(GameClock.Now % 1000.0), flickers);
        if (!holds) return;
        FireLights.Hold(FireLights.VillageFire, light.transform.position, how.reach * Mathf.Sqrt(size * reaches), light.color, shines, how.wide);
        FireLights.ShadowFrom(FireLights.VillageFire, light);
    }

    public bool LetsGo()
    {
        if (!holds) return false;
        holds = FireHeld.By(this, false);
        return true;
    }

    public void Out()
    {
        LetsGo();
        Object.Destroy(light.gameObject);
        foreach (var ps in burning)
            if (ps != null) Object.Destroy(ps.gameObject);
    }
}
