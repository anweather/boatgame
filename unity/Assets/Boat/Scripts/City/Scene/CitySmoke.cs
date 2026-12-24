using UnityEngine;

// The try-works smoke of a great city (C53: the guide's "black smoke leaning off the tail end where the try-works boil"), what the city shows from the sea: from each such chimney's sooted top (ChimneyTop), in the village fire's smoke shader, leaning downwind; since C54 grey-brown and thin at the chimney, spreading, paling and fading as it rises, as a black column read as a mass over the street. Its puffs drift apart across the wind (SmokeFan), so that from downwind, looking along it, it is a wide thin veil and not a round disc, and from the side it is as it was.
public static class CitySmoke
{
    const string SmokesFrom = "try-works";
    const float SmokeLife = 50f, SmokeRise = 3.2f, SmokeWide = 34f, SmokeRate = 5f, SmokeLean = 3.6f, SmokeFan = 2.8f;
    const int SmokeMost = 360;
    static readonly Color SmokeBrown = new(0.3f, 0.26f, 0.21f), SmokeGrey = new(0.46f, 0.44f, 0.41f), SmokePale = new(0.62f, 0.61f, 0.59f);

    public static Vector3 ChimneyTop(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        var fwd = turn * Vector3.forward;
        var front = new Vector2(-fwd.x, -fwd.z);
        float best = float.MinValue;
        var at = Vector3.zero;
        foreach (var sd in r.near)
        {
            if (sd.look != CityScene.Soot) continue;
            float top = sd.at.y + sd.size.y * 0.5f;
            if (top <= best) continue;
            best = top;
            at = sd.at;
        }
        if (best == float.MinValue) return new Vector3(float.NaN, 0f, 0f);
        var p = KitOnGround.Placed(r, corner, front, mirrored, at.x, at.z);
        return new Vector3(p.x, corner.y + best, p.y);
    }

    public static int Lay(Transform root, Shader smoke, CityBlocks blocks, CityPlan plan, int seed)
    {
        if (smoke == null || blocks == null) return 0;
        int n = 0;
        foreach (var k in blocks.kits)
        {
            if (k.recipe.type != SmokesFrom) continue;
            var top = ChimneyTop(k.recipe, k.corner, k.turn, k.mirrored);
            if (float.IsNaN(top.x)) continue;
            var go = new GameObject("Smoke of the " + SmokesFrom);
            go.transform.SetParent(root, false);
            go.transform.localPosition = top;
            Rising(go, smoke, (uint)(seed * 7919 + n), plan.wind);
            n++;
        }
        Debug.Log("CITY smoke: " + n + " from the " + SmokesFrom + "' chimneys");
        return n;
    }

    static void Rising(GameObject go, Shader smoke, uint randomSeed, Vector2 wind)
    {
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = randomSeed;
        var main = ps.main;
        main.startLifetime = SmokeLife;
        main.startSpeed = new ParticleSystem.MinMaxCurve(SmokeRise * 0.85f, SmokeRise * 1.1f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.9f, 1.4f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
        main.startColor = Color.white;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = SmokeMost;
        main.prewarm = true;
        var emission = ps.emission;
        emission.rateOverTime = SmokeRate;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 6f;
        shape.radius = 0.25f;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(SmokeWide, new AnimationCurve(new Keyframe(0f, 0.025f), new Keyframe(0.08f, 0.07f), new Keyframe(0.35f, 0.35f), new Keyframe(1f, 1f)));
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(SmokeBrown, 0f), new GradientColorKey(SmokeGrey, 0.25f), new GradientColorKey(SmokePale, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.42f, 0.02f), new GradientAlphaKey(0.32f, 0.2f), new GradientAlphaKey(0.16f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var carried = ps.velocityOverLifetime;
        carried.enabled = true;
        carried.space = ParticleSystemSimulationSpace.Local;
        if (wind.sqrMagnitude > 1e-6f) go.transform.localRotation = Quaternion.LookRotation(new Vector3(-wind.x, 0f, -wind.y), Vector3.up);
        var rise = new AnimationCurve(new Keyframe(0f, 0.25f), new Keyframe(0.25f, 0.85f), new Keyframe(1f, 1f));
        carried.x = new ParticleSystem.MinMaxCurve(SmokeFan, Fanned(-1f), Fanned(1f));
        carried.y = new ParticleSystem.MinMaxCurve(0f, rise, rise);
        carried.z = new ParticleSystem.MinMaxCurve(wind.sqrMagnitude > 1e-6f ? SmokeLean : 0f, rise, rise);
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = new Material(smoke) { hideFlags = HideFlags.DontSave };
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.sortMode = ParticleSystemSortMode.Distance;
        ps.Play();
    }

    static AnimationCurve Fanned(float side) => new(new Keyframe(0f, 0f), new Keyframe(0.25f, 0.45f * side), new Keyframe(1f, side));
}
