using System.Collections.Generic;
using UnityEngine;

// The lamps of the ship made as a home lit from dusk to dawn (ShipMadeShown): a round glow on each, one draw for those outside her, one for each room (drawn only with its room) and one for a mast's own, and a light of Unity's own at the few nearest the eye among those it can see, each fading out as the next comes as near so none jumps; a lamp's light and glow take the colour of its glass (ShipLampLights). The lamps' hours are the raft's and the old look's.
public sealed class ShipLampsShown
{
    sealed class Group
    {
        public int room, mast;
        public readonly List<ShipLaid.Lamp> lamps = new();
        public ParticleSystemRenderer glow;
    }

    const float GlowBefore = 0.3f;
    static Material glowing;

    readonly Boat boat;
    readonly List<ShipLaid.Lamp> lamps = new();
    readonly List<Group> groups = new();
    readonly Light[] lights = new Light[ShipLampLights.Most];
    readonly ShipLampLights nearest = new();
    Transform root;

    public ShipLampsShown(Boat boat) => this.boat = boat;

    public void Under(Transform parent)
    {
        root = KitDrawn.Root(parent, "Lamps");
        groups.Clear();
        for (int i = 0; i < lights.Length; i++)
        {
            var light = new GameObject("Lamp's light").AddComponent<Light>();
            light.transform.SetParent(root, false);
            light.type = LightType.Point;
            light.range = ShipLook.LampReach;
            light.shadows = LightShadows.None;
            light.enabled = false;
            lights[i] = light;
        }
    }

    public void Hang(IReadOnlyList<ShipLaid.Lamp> all)
    {
        foreach (var g in groups) if (g.glow != null) Object.Destroy(g.glow.gameObject);
        groups.Clear();
        lamps.Clear();
        lamps.AddRange(all);
        foreach (var l in lamps)
        {
            var g = groups.Find(o => o.room == l.room && o.mast == l.mast);
            if (g == null) groups.Add(g = new Group { room = l.room, mast = l.mast });
            g.lamps.Add(l);
        }
    }

    void Glow(Group g)
    {
        if (g.glow != null || FireLooks.Flame == null) return;
        if (glowing == null)
        {
            glowing = new Material(FireLooks.Flame) { name = "A ship's lamp's glow", hideFlags = HideFlags.DontSave };
            glowing.SetFloat("_Round", 1f);
            glowing.SetFloat("_TowardEye", GlowBefore);
        }
        var go = new GameObject("Glows");
        go.transform.SetParent(root, false);
        var all = go.AddComponent<ParticleSystem>();
        all.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = all.main;
        main.playOnAwake = false;
        main.startLifetime = float.PositiveInfinity;
        main.startSpeed = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = g.lamps.Count;
        var emission = all.emission;
        emission.enabled = false;
        var shape = all.shape;
        shape.enabled = false;
        foreach (var l in g.lamps) all.Emit(new ParticleSystem.EmitParams { position = l.at, startSize = ShipLampLights.GlowWide(l), startColor = ShipLampLights.Glow(l), startLifetime = float.PositiveInfinity, velocity = Vector3.zero }, 1);
        g.glow = go.GetComponent<ParticleSystemRenderer>();
        g.glow.renderMode = ParticleSystemRenderMode.Billboard;
        g.glow.sharedMaterial = glowing;
        g.glow.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    public void Out()
    {
        foreach (var l in lights) if (l != null && l.enabled) l.enabled = false;
        foreach (var g in groups) if (g.glow != null && g.glow.enabled) g.glow.enabled = false;
    }

    public void Step(Vector3 eye, bool night, bool[] rooms, System.Func<int, bool> fallen)
    {
        if (root == null) return;
        if (!night)
        {
            Out();
            return;
        }
        bool Seen(int room, int mast) => (room < 0 || rooms[room]) && (mast < 0 || !fallen(mast));
        foreach (var g in groups)
        {
            Glow(g);
            if (g.glow != null) g.glow.enabled = Seen(g.room, g.mast);
        }
        nearest.Find(lamps, eye, l => Seen(l.room, l.mast));
        float t = (float)(GameClock.Now % 1000.0);
        for (int i = 0; i < lights.Length; i++)
        {
            var light = lights[i];
            float share = nearest.Share(i);
            light.enabled = share > 0.01f;
            if (!light.enabled) continue;
            var lamp = lamps[nearest.Lamp(i)];
            light.transform.localPosition = ShipLampLights.Shines(lamp);
            light.color = ShipLampLights.Colour(lamp);
            light.intensity = ShipLampLights.Bright(lamp) * share * (0.9f + 0.06f * Mathf.Sin(t * 7.1f + nearest.Lamp(i) * 1.3f) + 0.04f * Mathf.Sin(t * 17.3f + nearest.Lamp(i)));
        }
    }
}
