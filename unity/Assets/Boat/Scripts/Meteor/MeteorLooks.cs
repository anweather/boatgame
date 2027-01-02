using UnityEngine;

// How a meteor's strike is drawn (D41, D24): the rock, a glowing ball with a light and a tail of flame specks, falling; where it lands in the sea a column of white water thrown up as high as the splash and falling back, and steam rising over the burst for the steam's seconds; on land or a deck a flash of fire and a puff of dust over the burst. The village's own flame and smoke shaders (Village.flame, Village.smoke, which the scene keeps in a build), else found by name. A lightning charm's (X24): the small black cloud over the aim with its hum, the glow on what it will take (St Elmo's fire on a masthead, a blue shimmer on the water), and the splinters and steam of wet wood burst. The ice wall's calving (W05): chips of ice trickling down its face and the white cloud of spray and powder a falling slab throws up. Each burst leaves by itself when done.
public static class MeteorLooks
{
    public const float RockSize = 1.4f, TailSpeed = 6f, SplashDepth = 0.6f;

    static readonly AnimationCurve CloudThins = new(new Keyframe(0f, 1f), new Keyframe(1f, 0.1f)), CloudGrows = new(new Keyframe(0f, 0.6f), new Keyframe(1f, 2.4f));
    static readonly AnimationCurve SteamThins = new(new Keyframe(0f, 1f), new Keyframe(1f, 0.05f)), SteamGrows = new(new Keyframe(0f, 0.5f), new Keyframe(1f, 1.8f));

    static Material flame, smoke;

    static Shader Named(bool isFlame)
    {
        var village = Village.Instance;
        var kept = village != null ? (isFlame ? village.flame : village.smoke) : null;
        return kept != null ? kept : Shader.Find(isFlame ? "Boat/Flame" : "Boat/Smoke");
    }

    static Material Flame
    {
        get
        {
            if (flame != null) return flame;
            flame = new Material(Named(true)) { name = "Meteor flame", hideFlags = HideFlags.DontSave };
            flame.SetFloat("_Round", 1f);
            return flame;
        }
    }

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

    public static Material BoltCharmMaterial
    {
        get
        {
            if (boltCharm != null) return boltCharm;
            boltCharm = new Material(Flame) { name = "Lightning charm", hideFlags = HideFlags.DontSave };
            boltCharm.SetColor("_Tint", new Color(1f, 0.95f, 0.45f, 1f));
            return boltCharm;
        }
    }

    static Material boltCharm, bergCharm, darkCloud, elmo;

    public static Material BergCharmMaterial
    {
        get
        {
            if (bergCharm != null) return bergCharm;
            bergCharm = new Material(Flame) { name = "Iceberg charm", hideFlags = HideFlags.DontSave };
            bergCharm.SetColor("_Tint", new Color(0.8f, 0.95f, 1f, 1f));
            return bergCharm;
        }
    }

    public static Color CharmColour(string kind) => CharmHeld.Colour(kind);

    static readonly System.Collections.Generic.Dictionary<string, Material> glows = new();

    public static Material GlowMaterial(string kind)
    {
        if (glows.TryGetValue(kind, out var made) && made != null) return made;
        made = new Material(Flame) { name = "Charm glow, " + kind, hideFlags = HideFlags.DontSave };
        var c = CharmColour(kind);
        made.SetColor("_Tint", new Color(c.r, c.g, c.b, 0.5f));
        glows[kind] = made;
        return made;
    }

    static Material DarkCloud
    {
        get
        {
            if (darkCloud != null) return darkCloud;
            darkCloud = new Material(Smoke) { name = "Lightning cloud", hideFlags = HideFlags.DontSave };
            return darkCloud;
        }
    }

    static Material Elmo
    {
        get
        {
            if (elmo != null) return elmo;
            elmo = new Material(Flame) { name = "St Elmo's fire", hideFlags = HideFlags.DontSave };
            elmo.SetColor("_Tint", new Color(0.45f, 0.7f, 1f, 1f));
            return elmo;
        }
    }

    public const float CloudOver = 110f, CloudRadius = 26f;

    public static GameObject Cloud(Vector3 over, float seconds)
    {
        using var cost = Cost.Of("MeteorLooks.Cloud");
        var holder = Holder("Lightning cloud", new Vector3(over.x, over.y + CloudOver, over.z), seconds + 6f);
        var cloud = Specks(holder, DarkCloud, 900);
        var main = cloud.main;
        main.duration = seconds + 0.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(3.5f, 6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 3f);
        main.startSize = new ParticleSystem.MinMaxCurve(8f, 18f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.09f, 0.09f, 0.11f, 0.9f), new Color(0.3f, 0.3f, 0.34f, 0.8f));
        var emission = cloud.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.8f, 0.6f), new Keyframe(1f, 0f)));
        emission.rateOverTimeMultiplier = 200f;
        var shape = cloud.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = CloudRadius * 0.8f;
        shape.scale = new Vector3(1f, 0.35f, 1f);
        var grows = cloud.sizeOverLifetime;
        grows.enabled = true;
        grows.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.4f), new Keyframe(0.3f, 1f), new Keyframe(1f, 1.3f)));
        Fades(cloud, new Color(0.08f, 0.08f, 0.1f), new Color(0.2f, 0.2f, 0.24f));
        cloud.Play();
        var hum = holder.AddComponent<AudioSource>();
        hum.clip = Hum;
        hum.loop = true;
        hum.spatialBlend = 1f;
        hum.minDistance = 30f;
        hum.maxDistance = 600f;
        hum.volume = 0.35f * NewSounds.Unlifted;
        hum.Play();
        return holder;
    }

    public static GameObject Glow(bool onWater)
    {
        using var cost = Cost.Of("MeteorLooks.Glow");
        var glow = new GameObject(onWater ? "Lightning shimmer" : "St Elmo's fire");
        var specks = Specks(glow, Elmo, 300);
        var main = specks.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, onWater ? 0.6f : 1.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(onWater ? 0.6f : 0.25f, onWater ? 1.6f : 0.6f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.6f, 0.8f, 1f), new Color(0.35f, 0.55f, 1f));
        var emission = specks.emission;
        emission.rateOverTime = onWater ? 120f : 70f;
        var shape = specks.shape;
        shape.shapeType = onWater ? ParticleSystemShapeType.Circle : ParticleSystemShapeType.Sphere;
        shape.radius = onWater ? 6f : 0.25f;
        shape.rotation = onWater ? new Vector3(-90f, 0f, 0f) : Vector3.zero;
        Fades(specks, new Color(0.8f, 0.9f, 1f), new Color(0.3f, 0.5f, 1f));
        specks.Play();
        var light = glow.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(0.5f, 0.7f, 1f);
        light.range = onWater ? 18f : 9f;
        light.intensity = onWater ? 3f : 4f;
        light.shadows = LightShadows.None;
        return glow;
    }

    public static AudioSource HumOn(GameObject at, float volume)
    {
        var hum = at.AddComponent<AudioSource>();
        hum.clip = Hum;
        hum.loop = true;
        hum.spatialBlend = 1f;
        hum.minDistance = 4f;
        hum.maxDistance = 120f;
        hum.volume = volume * NewSounds.Unlifted;
        hum.Play();
        return hum;
    }

    public static void Splinters(Vector3 at, Vector3 down, float seconds)
    {
        var holder = Holder("Lightning splinters", at, seconds + 2f);
        var bits = Specks(holder, Smoke, 400);
        var main = bits.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(seconds * 0.5f, seconds);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 9f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.3f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.42f, 0.3f, 0.18f, 1f), new Color(0.9f, 0.9f, 0.92f, 0.8f));
        main.gravityModifier = 0.8f;
        var emission = bits.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 260) });
        var shape = bits.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.4f;
        Fades(bits, new Color(0.6f, 0.45f, 0.3f), new Color(0.9f, 0.9f, 0.9f));
        bits.Play();
        Steam(at, 0.6f, 3f);
    }

    static AudioClip hum;
    static System.Threading.Tasks.Task<float[]> humAhead;

    public const int HumRate = 22050;

    public static void ReadyHum()
    {
        if (hum != null || humAhead != null) return;
        humAhead = LowWork.Run(HumSamples);
    }

    public static float[] HumSamples()
    {
        var data = new float[HumRate * 2];
        for (int i = 0; i < data.Length; i++)
        {
            float t = i / (float)HumRate;
            float buzz = Mathf.Sin(2f * Mathf.PI * 100f * t) * 0.5f + Mathf.Sin(2f * Mathf.PI * 200f * t) * 0.3f + Mathf.Sin(2f * Mathf.PI * 300f * t) * 0.15f;
            data[i] = buzz * (0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 4f * t)) * 0.6f;
        }
        return data;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void HumAgain()
    {
        AudioSettings.OnAudioConfigurationChanged -= HumLost;
        AudioSettings.OnAudioConfigurationChanged += HumLost;
    }

    static void HumLost(bool byTheSpeakers) => hum = null;

    static AudioClip Hum
    {
        get
        {
            if (hum != null) return hum;
            using var cost = Cost.Of("MeteorLooks.Hum");
            var ahead = humAhead;
            humAhead = null;
            var data = ahead != null && ahead.IsCompleted && !ahead.IsFaulted && ahead.Result != null ? ahead.Result : HumSamples();
            hum = AudioClip.Create("Lightning hum", data.Length, 1, HumRate, false);
            hum.hideFlags = HideFlags.DontSave;
            hum.SetData(data, 0);
            return hum;
        }
    }

    public static Shader SprayShader;

    static Material spray;

    static Material Spray => spray != null ? spray : spray = new Material(SprayShader != null ? SprayShader : Shader.Find("Boat/IceSpray")) { name = "Ice spray", hideFlags = HideFlags.DontSave };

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
        using var cost = Cost.Of("MeteorLooks.Splash");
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

    public static void Chips(Vector3 from, float width, float seconds)
    {
        using var cost = Cost.Of("MeteorLooks.Chips");
        var holder = Holder("Ice chips", from, seconds + 8f);
        var chips = Specks(holder, Smoke, 300);
        var main = chips.main;
        main.duration = seconds;
        main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 2.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 2.2f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.96f, 0.98f, 1f, 1f), new Color(0.75f, 0.88f, 0.95f, 0.9f));
        main.gravityModifier = 1f;
        var emission = chips.emission;
        emission.rateOverTime = 40f;
        var shape = chips.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(width, 1f, 1f);
        shape.rotation = new Vector3(90f, 0f, 0f);
        Fades(chips, Color.white, new Color(0.85f, 0.92f, 0.96f));
        chips.Play();
    }

    public static void IceBurst(Vector3 at, float radius, float height, float seconds)
    {
        using var cost = Cost.Of("MeteorLooks.IceBurst");
        var holder = Holder("Ice burst", at, seconds + 2f);
        var burst = Specks(holder, Spray, 2200);
        var main = burst.main;
        float up = Mathf.Sqrt(2f * 9.81f * height);
        main.startLifetime = new ParticleSystem.MinMaxCurve(seconds * 0.55f, seconds);
        main.startSpeed = new ParticleSystem.MinMaxCurve(up * 0.6f, up * 1.1f);
        main.startSize = new ParticleSystem.MinMaxCurve(4f + 0.06f * height, 6f + 0.18f * height);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 1f), new Color(0.93f, 0.95f, 0.97f, 0.95f));
        main.gravityModifier = 1f;
        var emission = burst.emission;
        main.duration = 1.6f;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.15f)));
        emission.rateOverTimeMultiplier = 500f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1000), new ParticleSystem.Burst(0.25f, 400) });
        var shape = burst.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 32f;
        shape.radius = Mathf.Max(radius, 2f);
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var drag = burst.limitVelocityOverLifetime;
        drag.enabled = true;
        drag.drag = 0.06f;
        drag.multiplyDragByParticleSize = false;
        drag.multiplyDragByParticleVelocity = false;
        var grows = burst.sizeOverLifetime;
        grows.enabled = true;
        grows.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.7f), new Keyframe(1f, 1.8f)));
        Fades(burst, Color.white, new Color(0.88f, 0.92f, 0.96f));
        burst.Play();
        Wake.Splash(at, radius * 1.5f, SplashDepth * 2f);
    }

    public static void Dome(Vector3 at, float radius, float height, float seconds)
    {
        using var cost = Cost.Of("MeteorLooks.Dome");
        var holder = Holder("Churned dome", at, seconds + 4f);
        var dome = Specks(holder, Spray, 900);
        var main = dome.main;
        float up = Mathf.Sqrt(2f * 9.81f * height);
        main.startLifetime = new ParticleSystem.MinMaxCurve(seconds * 0.5f, seconds);
        main.startSpeed = new ParticleSystem.MinMaxCurve(up * 0.3f, up * 0.8f);
        main.startSize = new ParticleSystem.MinMaxCurve(radius * 0.3f, radius * 0.6f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 1f), new Color(0.88f, 0.93f, 0.94f, 0.95f));
        main.gravityModifier = 0.9f;
        var emission = dome.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 500), new ParticleSystem.Burst(0.6f, 250), new ParticleSystem.Burst(1.4f, 150) });
        var shape = dome.shape;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = radius;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var spreads = dome.velocityOverLifetime;
        spreads.enabled = true;
        spreads.radial = new ParticleSystem.MinMaxCurve(radius * 0.25f);
        var grows = dome.sizeOverLifetime;
        grows.enabled = true;
        grows.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.8f), new Keyframe(1f, 1.6f)));
        Fades(dome, Color.white, new Color(0.8f, 0.9f, 0.92f));
        dome.Play();
        Wake.Splash(at, radius * 2f, SplashDepth * 2f);
    }

    public static void IceCloud(Vector3 at, float width, float height, float seconds, int most = 900)
    {
        using var cost = Cost.Of("MeteorLooks.IceCloud");
        var holder = Holder("Ice cloud", at, seconds + 14f);
        var cloud = Specks(holder, Spray, most);
        var main = cloud.main;
        main.duration = seconds;
        float up = Mathf.Sqrt(2f * 9.81f * height);
        main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 12f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(up * 0.25f, up * 0.7f);
        main.startSize = new ParticleSystem.MinMaxCurve(5f + 0.05f * width, 10f + 0.12f * width);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.85f), new Color(0.9f, 0.93f, 0.96f, 0.65f));
        main.gravityModifier = 0.25f;
        var emission = cloud.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(1f, CloudThins);
        emission.rateOverTimeMultiplier = most / Mathf.Max(seconds, 0.5f);
        var shape = cloud.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(width, 2f, 6f);
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var drag = cloud.limitVelocityOverLifetime;
        drag.enabled = true;
        drag.drag = 0.6f;
        var grows = cloud.sizeOverLifetime;
        grows.enabled = true;
        grows.size = new ParticleSystem.MinMaxCurve(1f, CloudGrows);
        Fades(cloud, Color.white, new Color(0.88f, 0.92f, 0.96f));
        cloud.Play();
    }

    public static void Steam(Vector3 at, float radius, float seconds)
    {
        using var cost = Cost.Of("MeteorLooks.Steam");
        var holder = Holder("Meteor steam", at, seconds + 8f);
        var steam = Specks(holder, Smoke, 600);
        var main = steam.main;
        main.duration = seconds;
        main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(2.5f, 5f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.55f), new Color(0.9f, 0.92f, 0.95f, 0.35f));
        var emission = steam.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(1f, SteamThins);
        emission.rateOverTimeMultiplier = 40f;
        var shape = steam.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = radius;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var grows = steam.sizeOverLifetime;
        grows.enabled = true;
        grows.size = new ParticleSystem.MinMaxCurve(1f, SteamGrows);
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
