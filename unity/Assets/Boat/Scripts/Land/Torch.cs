using System.Collections.Generic;
using UnityEngine;

// A torch as it looks (B83, GLOSSARY: torch): a stick with a dark wrapped head, and while it burns a flame of specks at the head that leans with the wind and a light on the ground and the water round it at night, both as big as the flame is (Flame, 1 burning well, 0 out). The keeper of the loose things (LooseThings) decides the flame by Torches' rules; every machine draws it the same.
public class Torch : MonoBehaviour
{
    public static readonly List<Torch> All = new();

    public float Flame { get; set; }
    public float Rain { get; set; }
    public double RainNext { get; set; }
    public Loose Thing { get; private set; }

    Light glow;
    ParticleSystem flames;
    bool burning;
    int index;
    float drawn = 1f;

    public Vector3 Head => Torches.HeadOf(transform.position, transform.rotation);

    public bool Burning => Flame > 0f;

    public float Bright => Flame * Flicker((float)(GameClock.Now % 1000.0), index);

    public static float Flicker(float t, int i) => 0.82f + 0.12f * Mathf.Sin(t * 13f + i * 2f) + 0.07f * Mathf.Sin(t * 27.1f + i) + 0.05f * Mathf.Sin(t * 6.1f + i * 0.7f);

    public static Torch Make(Loose thing, Material flame, Material wood, Material wrap, uint seed)
    {
        var t = thing.gameObject.AddComponent<Torch>();
        t.Thing = thing;
        t.index = thing.Id;
        var stick = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stick.name = "Stick";
        DestroyImmediate(stick.GetComponent<Collider>());
        stick.transform.SetParent(t.transform, false);
        stick.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        stick.transform.localScale = new Vector3(Torches.Thick, Torches.Length * 0.5f, Torches.Thick);
        if (wood != null) stick.GetComponent<MeshRenderer>().sharedMaterial = wood;
        var head = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        head.name = "Head";
        DestroyImmediate(head.GetComponent<Collider>());
        head.transform.SetParent(t.transform, false);
        head.transform.localPosition = Vector3.forward * (Torches.Length * 0.5f - Torches.HeadLong * 0.5f);
        head.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        head.transform.localScale = new Vector3(Torches.HeadThick, Torches.HeadLong * 0.5f, Torches.HeadThick);
        var headLook = head.GetComponent<MeshRenderer>();
        if (BuildingKit.Of(KitLook.Sealed) is { } soaked) headLook.sharedMaterial = soaked;
        else
        {
            if (wrap != null) headLook.sharedMaterial = wrap;
            headLook.material.color = new Color(0.12f, 0.09f, 0.07f);
        }
        var fire = new GameObject("Flame");
        fire.transform.SetParent(t.transform, false);
        fire.transform.localPosition = Vector3.forward * (Torches.Length * 0.5f);
        t.glow = fire.AddComponent<Light>();
        t.glow.type = LightType.Point;
        t.glow.color = new Color(1f, 0.56f, 0.22f);
        t.glow.range = 22f * Mathf.Sqrt(Torches.Size);
        t.glow.shadows = LightShadows.None;
        t.glow.enabled = false;
        t.flames = fire.AddComponent<ParticleSystem>();
        t.flames.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        t.flames.useAutoRandomSeed = false;
        t.flames.randomSeed = seed;
        var main = t.flames.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.26f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.62f, 0.2f), new Color(1f, 0.35f, 0.08f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 50;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        var emission = t.flames.emission;
        emission.rateOverTime = 40f;
        var shape = t.flames.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = Torches.HeadThick * 0.5f;
        var fade = t.flames.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.9f, 0.6f), 0f), new GradientColorKey(new Color(1f, 0.45f, 0.12f), 0.45f), new GradientColorKey(new Color(0.5f, 0.1f, 0.03f), 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0.7f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var shrink = t.flames.sizeOverLifetime;
        shrink.enabled = true;
        shrink.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.7f), new Keyframe(0.25f, 1f), new Keyframe(1f, 0.15f)));
        var carried = t.flames.velocityOverLifetime;
        carried.enabled = true;
        carried.space = ParticleSystemSimulationSpace.World;
        var r = fire.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = flame;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        All.Add(t);
        return t;
    }

    void OnDestroy() => All.Remove(this);

    void Update()
    {
        using var cost = Cost.Of("Torch.Update");
        bool now = Flame > 0f;
        if (now != burning)
        {
            burning = now;
            if (now) flames.Play();
            else flames.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        float hour = Sky.Instance != null ? Sky.Instance.hour : 12f;
        glow.enabled = now && Torches.LitByTheVillage(hour);
        if (!now) return;
        float bright = Bright;
        glow.intensity = (Thing != null && Thing.State == LooseState.Stood && Torches.OnAPost(Thing.Slot) ? Torches.PostLamp : Torches.Lamp) * bright;
        glow.range = 22f * Mathf.Sqrt(Torches.Size) * Mathf.Lerp(0.4f, 1f, Flame);
        if (Mathf.Abs(Flame - drawn) > 0.01f)
        {
            drawn = Flame;
            float size = Mathf.Lerp(0.25f, 1f, Flame), speed = Mathf.Lerp(0.4f, 1f, Flame);
            var main = flames.main;
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f * size, 0.26f * size);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f * speed, 1f * speed);
        }
        var emission = flames.emission;
        emission.rateOverTimeMultiplier = 40f * Mathf.Lerp(0.3f, 1f, Flame);
        var wind = Sea.Instance != null ? Vector3.ClampMagnitude(Sea.Instance.WindAt(Head) * 0.15f, 0.9f) : Vector3.zero;
        var carried = flames.velocityOverLifetime;
        carried.x = new ParticleSystem.MinMaxCurve(wind.x);
        carried.y = new ParticleSystem.MinMaxCurve(0.3f);
        carried.z = new ParticleSystem.MinMaxCurve(wind.z);
    }
}
