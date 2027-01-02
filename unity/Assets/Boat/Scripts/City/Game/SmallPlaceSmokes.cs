using System.Collections.Generic;
using UnityEngine;

// The thin smokes of a small place's homes (SmallPlace.smokes), one from each hearth, seen by day from three kilometres off, before its island is raised near: one particle system and one draw for a whole place, a few slow puffs a home that the wind leans over, thicker when the fires are made up in the morning and at dusk (Drawn), in the village's own smoke (FireLooks.Smoke), which the dark all but hides.
public sealed class SmallPlaceSmokes : MonoBehaviour
{
    public const float Lasts = 13f, PuffsAHome = 1.5f, Rises = 1.7f, Carried = 0.55f, CarriedMost = 3f, From = 0.5f, Spreads = 12f, WindEvery = 5f;

    readonly List<Vector3> hearths = new();
    ParticleSystem smoke;
    Material look;
    float owed, nextWind;
    int turn;
    Vector2 at;

    public static SmallPlaceSmokes Over(Transform root, IEnumerable<Vector3> hearths, Vector2 at)
    {
        var go = new GameObject("Smokes of the homes");
        go.transform.SetParent(root, false);
        var made = go.AddComponent<SmallPlaceSmokes>();
        made.hearths.AddRange(hearths);
        made.at = at;
        return made;
    }

    public static float Drawn(float hour) => hour is > 5f and < 8.5f or > 16f and < 20.5f ? 1f : hour is > 8.5f and < 16f ? 0.65f : 0.25f;

    void Make()
    {
        look = new Material(FireLooks.Smoke) { name = "A home's smoke", hideFlags = HideFlags.DontSave };
        smoke = gameObject.AddComponent<ParticleSystem>();
        smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = smoke.main;
        main.playOnAwake = false;
        main.startLifetime = Lasts;
        main.startSpeed = 0f;
        main.startSize = From;
        main.startColor = new Color(0.82f, 0.82f, 0.81f, 1f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = Mathf.CeilToInt(hearths.Count * PuffsAHome * Lasts * 1.2f) + 4;
        var emission = smoke.emission;
        emission.enabled = false;
        var shape = smoke.shape;
        shape.enabled = false;
        var grow = smoke.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(Spreads, new AnimationCurve(new Keyframe(0f, 0.14f), new Keyframe(0.3f, 0.5f), new Keyframe(1f, 1f)));
        var fade = smoke.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(0.6f, 0.58f, 0.56f), 0f), new GradientColorKey(new Color(0.86f, 0.86f, 0.85f), 0.3f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.26f, 0.05f), new GradientAlphaKey(0.13f, 0.4f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var renderer = smoke.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = look;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        smoke.Play();
        Lean();
    }

    static readonly AnimationCurve CarriedOver = new(new Keyframe(0f, 0.15f), new Keyframe(0.4f, 0.8f), new Keyframe(1f, 1f)), RisesOver = new(new Keyframe(0f, 1f), new Keyframe(0.5f, 0.6f), new Keyframe(1f, 0.25f));

    void Lean()
    {
        nextWind = GameClock.Next(WindEvery);
        var sea = SeaInScene.Handed;
        var wind = sea.Here ? Vector3.ClampMagnitude(sea.WindAt(transform.position) * Carried, CarriedMost) : Vector3.zero;
        var carried = smoke.velocityOverLifetime;
        carried.enabled = true;
        carried.space = ParticleSystemSimulationSpace.World;
        carried.x = new ParticleSystem.MinMaxCurve(wind.x, CarriedOver);
        carried.y = new ParticleSystem.MinMaxCurve(Rises, RisesOver);
        carried.z = new ParticleSystem.MinMaxCurve(wind.z, CarriedOver);
    }

    void Update()
    {
        using var cost = Cost.Of("SmallPlaceSmokes.Update");
        if (hearths.Count == 0 || FireLooks.Smoke == null) return;
        if (smoke == null) Make();
        if (GameClock.Reached(nextWind)) Lean();
        var sky = SkyInScene.Handed;
        float hour = sky.Here ? sky.HourAt(GameClock.World, at) : 12f;
        owed += Mathf.Min(GameClock.Step, 0.25f) * hearths.Count * PuffsAHome * Drawn(hour);
        for (; owed >= 1f; owed -= 1f, turn++) smoke.Emit(new ParticleSystem.EmitParams { position = transform.TransformPoint(hearths[turn % hearths.Count]), rotation = 47f * turn }, 1);
    }

    void OnDestroy()
    {
        if (look != null) Destroy(look);
    }
}
