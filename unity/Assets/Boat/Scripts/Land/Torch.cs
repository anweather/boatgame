using System.Collections.Generic;
using UnityEngine;

// A torch as it looks (B83, GLOSSARY: torch): a stick with a dark wrapped head, and while it burns a flame of tongues at the head that leans with the wind and flickers, a few sparks and a thin smoke over it (X33), and a light on the ground and the water round it at night, both as big as the flame is (Flame, 1 burning well, 0 out). The keeper of the loose things (LooseThings) decides the flame by Torches' rules; every machine draws it the same.
public class Torch : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static readonly List<Torch> All = new();

    public float Flame { get; set; }
    public float Rain { get; set; }
    public double RainNext { get; set; }
    public Loose Thing { get; private set; }

    Light glow;
    ParticleSystem flames, sparks, wisps;
    static Material sparkLook, wispLook;
    bool burning;
    int index;

    public Vector3 Head => Torches.HeadOf(transform.position, transform.rotation);

    public bool Burning => Flame > 0f;

    public float Bright => Flame * Flicker((float)(GameClock.Now % 1000.0), index);

    public static float Flicker(float t, int i) => 0.82f + 0.12f * Mathf.Sin(t * 13f + i * 2f) + 0.07f * Mathf.Sin(t * 27.1f + i) + 0.05f * Mathf.Sin(t * 6.1f + i * 0.7f);

    public static Torch Make(Loose thing, Material flame, uint seed)
    {
        var t = thing.gameObject.AddComponent<Torch>();
        t.Thing = thing;
        t.index = thing.Id;
        var tt = t.transform;
        BuildingKit.Beam(tt, tt.TransformPoint(Vector3.back * (Torches.Length * 0.5f)), tt.TransformPoint(Vector3.forward * (Torches.Length * 0.5f)), Torches.Thick, name: "Stick");
        BuildingKit.Beam(tt, tt.TransformPoint(Vector3.forward * (Torches.Length * 0.5f - Torches.HeadLong)), tt.TransformPoint(Vector3.forward * (Torches.Length * 0.5f)), Torches.HeadThick, look: KitLook.Sealed, name: "Head");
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
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.25f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.62f, 0.2f), new Color(1f, 0.35f, 0.08f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 50;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        var emission = t.flames.emission;
        emission.rateOverTime = FlamesRate;
        var shape = t.flames.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = Torches.HeadThick * 0.3f;
        var fade = t.flames.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.9f, 0.6f), 0f), new GradientColorKey(new Color(1f, 0.45f, 0.12f), 0.45f), new GradientColorKey(new Color(0.5f, 0.1f, 0.03f), 1f) },
            FlameLife.Fades);
        fade.color = g;
        var shrink = t.flames.sizeOverLifetime;
        shrink.enabled = true;
        shrink.size = FlameLife.Size;
        var carried = t.flames.velocityOverLifetime;
        carried.enabled = true;
        carried.space = ParticleSystemSimulationSpace.World;
        var r = fire.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = flame;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.12f;
        r.lengthScale = 2f;
        if (FireOption.Big)
        {
            FireOption.Torch(t.flames);
            r.sharedMaterial = FireOption.For(flame, "torch");
        }
        t.sparks = Sparks(fire.transform, seed);
        t.wisps = Wisps(fire.transform, seed);
        All.Add(t);
        return t;
    }

    public static readonly Color NightSmoke = new(0.32f, 0.3f, 0.28f, 0.5f), DaySmoke = new(0.08f, 0.07f, 0.065f, 0.9f);

    public const float FlamesRate = 34f, SparksRate = 2.5f, WispsRate = 5f, DaySmokes = 2.4f, SmokeAbove = 0.45f, Lean = 0.12f, FlameAbove = 0.1f, LeanMost = 0.8f, Rise = 0.9f;

    static ParticleSystem Part(string name, Transform head, uint seed, int most)
    {
        var go = new GameObject(name);
        go.transform.SetParent(head, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = seed;
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = most;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.playOnAwake = false;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = Torches.HeadThick * 0.3f;
        var carried = ps.velocityOverLifetime;
        carried.enabled = true;
        carried.space = ParticleSystemSimulationSpace.World;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return ps;
    }

    static ParticleSystem Sparks(Transform head, uint seed)
    {
        var ps = Part("Sparks", head, seed * 31u + 5u, 12);
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.4f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.03f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.8f, 0.4f), new Color(1f, 0.5f, 0.15f));
        main.gravityModifier = -0.04f;
        var emission = ps.emission;
        emission.rateOverTime = SparksRate;
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.9f;
        noise.frequency = 1.4f;
        noise.scrollSpeed = 0.7f;
        noise.quality = ParticleSystemNoiseQuality.Low;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.85f, 0.5f), 0f), new GradientColorKey(new Color(1f, 0.4f, 0.1f), 0.6f), new GradientColorKey(new Color(0.6f, 0.12f, 0.03f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.5f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.04f;
        r.lengthScale = 2f;
        if (sparkLook == null && FireLooks.Flame != null)
        {
            sparkLook = new Material(FireLooks.Flame) { hideFlags = HideFlags.DontSave };
            sparkLook.SetFloat("_Round", 1f);
        }
        r.sharedMaterial = sparkLook;
        return ps;
    }

    static ParticleSystem Wisps(Transform head, uint seed)
    {
        var ps = Part("Smoke", head, seed * 17u + 3u, 24);
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.2f);
        main.startColor = NightSmoke;
        var emission = ps.emission;
        emission.rateOverTime = WispsRate;
        var shape = ps.shape;
        shape.position = Vector3.forward * SmokeAbove;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(1f, 4.5f)));
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.8f, 0.15f), new GradientAlphaKey(0.3f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        if (wispLook == null && FireLooks.Smoke != null) wispLook = new Material(FireLooks.Smoke) { hideFlags = HideFlags.DontSave };
        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = wispLook;
        return ps;
    }

    void OnDestroy() => All.Remove(this);

    void Update()
    {
        using var cost = Cost.Of("Torch.Update");
        bool now = Flame > 0f;
        if (now != burning)
        {
            burning = now;
            if (now)
            {
                flames.Play();
                sparks.Play();
                wisps.Play();
            }
            else
            {
                flames.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                sparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                wisps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
        float hour = theSky.Here ? theSky.Hour : 12f;
        glow.enabled = now && Torches.LitByTheVillage(hour);
        if (!now) return;
        flames.transform.position = Head + Vector3.up * FlameAbove;
        float bright = Bright;
        glow.intensity = (Thing != null && Thing.State == LooseState.Stood && Torches.OnAPost(Thing.Slot) ? Torches.PostLamp : Torches.Lamp) * bright;
        glow.range = 22f * Mathf.Sqrt(Torches.Size) * Mathf.Lerp(0.4f, 1f, Flame);
        var emission = flames.emission;
        emission.rateOverTimeMultiplier = (FireOption.Big ? FireOption.TorchRate : FlamesRate) * Mathf.Lerp(0.3f, 1f, Flame);
        var flick = flames.main;
        float sized = Mathf.Lerp(0.25f, 1f, Flame) * (0.55f + 0.6f * bright / Mathf.Max(Flame, 0.01f));
        if (FireOption.Big) sized *= FireOption.TorchSize;
        if (FireOption.Big)
        {
            flick.startSizeX = new ParticleSystem.MinMaxCurve(0.15f * sized * FireOption.TorchWide, 0.25f * sized * FireOption.TorchWide);
            flick.startSizeY = new ParticleSystem.MinMaxCurve(0.2f * sized * FireOption.TorchHigh, 0.3f * sized * FireOption.TorchHigh);
        }
        else flick.startSize = new ParticleSystem.MinMaxCurve(0.15f * sized, 0.25f * sized);
        var wind = theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(Head) * Lean, LeanMost) : Vector3.zero;
        if (FireOption.Big) Carry(flames, wind * FireOption.TorchLean, 0f);
        else Carry(flames, wind, Rise * Mathf.Lerp(0.5f, 1f, Flame));
        Carry(wisps, wind * 1.5f, 0.2f);
        float daylight = Torches.Daylight(hour);
        var smoke = wisps.main;
        smoke.startColor = Color.Lerp(NightSmoke, DaySmoke, daylight);
        var smoking = wisps.emission;
        smoking.rateOverTimeMultiplier = WispsRate * Mathf.Lerp(1f, DaySmokes, daylight) * Mathf.Lerp(0.3f, 1f, Flame);
        Carry(sparks, wind, 0f);
    }

    static void Carry(ParticleSystem ps, Vector3 wind, float up)
    {
        var carried = ps.velocityOverLifetime;
        carried.x = new ParticleSystem.MinMaxCurve(wind.x);
        carried.y = new ParticleSystem.MinMaxCurve(up);
        carried.z = new ParticleSystem.MinMaxCurve(wind.z);
    }
}
