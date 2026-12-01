using UnityEngine;

// How a meteor's strike is drawn (D41, D24): the rock, a glowing ball with a light and a tail of flame specks, falling; where it lands in the sea a column of white water thrown up as high as the splash and falling back, and steam rising over the burst for the steam's seconds; on land or a deck a flash of fire and a puff of dust over the burst. The village's own flame and smoke shaders (Village.flame, Village.smoke, which the scene keeps in a build), else found by name. Each burst leaves by itself when done.
public static class MeteorLooks
{
    public const float RockSize = 1.4f, TailSpeed = 6f, SplashDepth = 0.6f;

    static Material flame, smoke;

    static Shader Named(bool isFlame)
    {
        var village = Village.Instance;
        var kept = village != null ? (isFlame ? village.flame : village.smoke) : null;
        return kept != null ? kept : Shader.Find(isFlame ? "Boat/Flame" : "Boat/Smoke");
    }

    static Material Flame => flame != null ? flame : flame = new Material(Named(true)) { name = "Meteor flame", hideFlags = HideFlags.DontSave };

    static Material charm;

    public static Material CharmMaterial
    {
        get
        {
            if (charm != null) return charm;
            charm = new Material(Flame) { name = "Meteor charm", hideFlags = HideFlags.DontSave };
            charm.SetColor("_Tint", new Color(1f, 0.42f, 0.1f, 1f));
            return charm;
        }
    }

    public static Material WaveCharmMaterial
    {
        get
        {
            if (waveCharm != null) return waveCharm;
            waveCharm = new Material(Flame) { name = "Wave charm", hideFlags = HideFlags.DontSave };
            waveCharm.SetColor("_Tint", new Color(0.2f, 0.55f, 1f, 1f));
            return waveCharm;
        }
    }

    static Material waveCharm;

    static Material Smoke => smoke != null ? smoke : smoke = new Material(Named(false)) { name = "Meteor steam", hideFlags = HideFlags.DontSave };

    public static GameObject Rock(Transform under)
    {
        var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rock.name = "Meteor";
        Object.Destroy(rock.GetComponent<Collider>());
        rock.transform.SetParent(under, false);
        rock.transform.localScale = Vector3.one * RockSize;
        var drawn = rock.GetComponent<MeshRenderer>();
        drawn.sharedMaterial = CharmMaterial;
        drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var glow = rock.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.55f, 0.2f);
        glow.range = 80f;
        glow.intensity = 6f;
        glow.shadows = LightShadows.None;
        var tail = Specks(rock, Flame, 400);
        var main = tail.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 2f);
        main.startSize = new ParticleSystem.MinMaxCurve(1.2f, 2.6f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.75f, 0.3f), new Color(1f, 0.35f, 0.08f));
        var emission = tail.emission;
        emission.rateOverTime = 260f;
        var shape = tail.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = RockSize * 0.4f;
        Fades(tail, new Color(1f, 0.9f, 0.6f), new Color(0.45f, 0.12f, 0.04f));
        tail.Play();
        return rock;
    }

    public static void Splash(Vector3 at, float radius, float height, float seconds)
    {
        var holder = Holder("Meteor splash", at, seconds + 1f);
        var column = Specks(holder, Smoke, 1500);
        var main = column.main;
        float up = Mathf.Sqrt(2f * 9.81f * height);
        main.startLifetime = new ParticleSystem.MinMaxCurve(seconds * 0.6f, seconds);
        main.startSpeed = new ParticleSystem.MinMaxCurve(up * 0.6f, up);
        main.startSize = new ParticleSystem.MinMaxCurve(0.6f, 1.6f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.95f, 0.97f, 1f, 0.95f), new Color(0.8f, 0.88f, 0.92f, 0.8f));
        main.gravityModifier = 1f;
        var emission = column.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 900) });
        var shape = column.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 18f;
        shape.radius = radius * 0.5f;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        Fades(column, Color.white, new Color(0.85f, 0.9f, 0.95f));
        column.Play();
        Wake.Splash(at, radius, SplashDepth);
    }

    public static void Steam(Vector3 at, float radius, float seconds)
    {
        var holder = Holder("Meteor steam", at, seconds + 8f);
        var steam = Specks(holder, Smoke, 600);
        var main = steam.main;
        main.duration = seconds;
        main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(2.5f, 5f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.55f), new Color(0.9f, 0.92f, 0.95f, 0.35f));
        var emission = steam.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.05f)));
        emission.rateOverTimeMultiplier = 40f;
        var shape = steam.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = radius;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var grows = steam.sizeOverLifetime;
        grows.enabled = true;
        grows.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 1.8f)));
        Fades(steam, Color.white, new Color(0.9f, 0.92f, 0.95f));
        steam.Play();
    }

    public static void Burst(Vector3 at, float radius)
    {
        var holder = Holder("Meteor burst", at, 6f);
        var fire = Specks(holder, Flame, 800);
        var main = fire.main;
        main.duration = 0.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1.2f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(radius * 0.8f, radius * 1.6f);
        main.startSize = new ParticleSystem.MinMaxCurve(1.2f, 2.8f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.8f, 0.35f), new Color(1f, 0.35f, 0.08f));
        var emission = fire.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 500) });
        var shape = fire.shape;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = 0.5f;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        Fades(fire, new Color(1f, 0.9f, 0.6f), new Color(0.3f, 0.08f, 0.02f));
        fire.Play();
        var flash = new GameObject("Flash");
        flash.transform.SetParent(holder.transform, false);
        var light = flash.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.6f, 0.25f);
        light.range = radius * 12f;
        light.intensity = 12f;
        light.shadows = LightShadows.None;
        Object.Destroy(flash, 0.6f);
    }

    static GameObject Holder(string name, Vector3 at, float lasts)
    {
        var holder = new GameObject(name);
        holder.transform.position = at;
        Object.Destroy(holder, lasts);
        return holder;
    }

    static ParticleSystem Specks(GameObject on, Material material, int most)
    {
        var specks = on.AddComponent<ParticleSystem>();
        specks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        specks.useAutoRandomSeed = false;
        specks.randomSeed = 41;
        var main = specks.main;
        main.loop = false;
        main.duration = 1f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = most;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        var drawn = on.GetComponent<ParticleSystemRenderer>();
        drawn.sharedMaterial = material;
        drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return specks;
    }

    static void Fades(ParticleSystem specks, Color from, Color to)
    {
        var fade = specks.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(from, 0f), new GradientColorKey(to, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(0.6f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
    }
}
