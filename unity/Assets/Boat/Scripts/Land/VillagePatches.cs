using System.Collections.Generic;
using UnityEngine;

// The village's buildings wet, lit and burnt (X18, D38): each hut and the dock cut into patches (BuildingPatches), stepped by the rain, the sun and the wind where it stands, heated by any lit torch held or lying against it, their flames, smoke and steam drawn as the ship's are, and a hut whose thatch has burnt through left as its frame, its roof gone; the village fire and the huts' hearths stay kept fires outside the patches.
public class VillagePatches : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float MassWide = 0.9f, MassHigh = 1.3f, MassLife = 1.2f;
    public const int FlamesMost = 300;
    public const float TorchReach = 0.6f, ThatchGoneAt = VillagePatchesPlan.ThatchGoneAt, PanelCharredAt = VillagePatchesPlan.PanelCharredAt, ChecksCharEvery = 1f, CharOut = VillagePatchesPlan.CharOut, EmitsEvery = 0.1f, WindFull = 8f;
    public const int StepsAFrame = 8, MassesAtOnce = 20, SmokesAtOnce = 50;

    public static VillagePatches Instance { get; private set; }

    public sealed class Building
    {
        public string name;
        public Patches set;
        public PatchWeather weather;
        public PatchFire fire;
        public Transform frame;
        public Vector3 middle, roofAt;
        public float reach, owed, torchOwed, columnOwed;
        public Patches.Skin thatch, wall;
        public bool roofGone, isHut;
        public HutPlan.Hut hut;
        public bool[] charred;
        public Mesh charMesh, scorchMesh;
        public float charChecked;
        public int scorchShown = -1;
        public string kept;
        public HostPatchShare share;

        public Vector3 Local(Vector3 world) => frame != null ? frame.InverseTransformPoint(world) : world;

        public Vector3 World(Vector3 local) => frame != null ? frame.TransformPoint(local) : local;

        public int Burnt(Patches.Skin skin) => set.CountOf(i => set.BurntShare(i) >= 1f, skin);
    }

    readonly List<Building> buildings = new();
    ParticleSystem flames, smoke, column;
    bool columnAsked;
    Light glow;
    float nextEmit;
    int next, stride;
    bool keeper, asked, shared;

    public IReadOnlyList<Building> Buildings => buildings;

    public int Burning
    {
        get
        {
            int n = 0;
            foreach (var b in buildings) n += b.set.BurningCount;
            return n;
        }
    }

    public bool Held { get; set; }

    public const string Smokehouse = "the smokehouse";

    public static VillagePatches Make(Transform village, IReadOnlyList<HutPlan.Hut> huts, Transform dock, float walkWidth, float walkLength, float headWidth, float headDepth, HutPlan.Hut? smokehouse = null)
    {
        var go = new GameObject("Village patches");
        go.transform.SetParent(village, false);
        var v = go.AddComponent<VillagePatches>();
        for (int i = 0; i < huts.Count; i++) v.AddHut($"hut {i}", huts[i]);
        if (smokehouse is { } sh) v.AddHut(Smokehouse, sh);
        if (dock != null)
            v.Add("the dock", BuildingPatches.Dock(walkWidth, walkLength, headWidth, headDepth), dock, dock.TransformPoint(new Vector3(0f, 0f, (walkLength + headDepth) * 0.5f)), (walkLength + headDepth) * 0.5f + headWidth);
        v.Sparks();
        int count = 0;
        foreach (var b in v.buildings) count += b.set.Count;
        Debug.Log($"PATCHES the village: {v.buildings.Count} buildings, {count} patches");
        return v;
    }

    void AddHut(string name, HutPlan.Hut h)
    {
        var b = Add(name, BuildingPatches.Hut(h), null, h.middle, h.RoofReach + 0.5f);
        b.roofAt = h.middle + Vector3.up * h.eaves;
        b.isHut = true;
        b.hut = h;
        b.charred = new bool[HutPlan.Panels(h.r)];
    }

    public static string KeptAs(string building) => "the village's " + building;

    Building Add(string name, Patches set, Transform frame, Vector3 middle, float reach)
    {
        var weather = new PatchWeather(set);
        var b = new Building { name = name, set = set, weather = weather, fire = new PatchFire(weather), frame = frame, middle = middle, reach = reach, kept = KeptAs(name) };
        foreach (var s in set.Skins)
        {
            if (s.material.name == PatchMaterial.Thatch.name) b.thatch = s;
            if (s.material.name == PatchMaterial.Wattle.name) b.wall = s;
        }
        buildings.Add(b);
        PatchThings.Keep(b.kept, set, message => Taken(b, message), () => Asked(b), () => Show(b, true));
        return b;
    }

    public void AskAgain() => asked = false;

    public Building Of(string name) => buildings.Find(b => b.name == name);

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    void OnDestroy()
    {
        foreach (var b in buildings)
            if (PatchThings.Of(b.kept)?.set == b.set) PatchThings.Forget(b.kept);
    }

    void Taken(Building b, byte[] message)
    {
        if (b.share == null || b.share.WorksThemOut) return;
        try
        {
            b.share.Take(message);
            Show(b, false);
        }
        catch (System.FormatException e)
        {
            Debug.LogWarning($"PATCHES {b.name}: the host's patches would not read ({e.Message}); asking again");
            asked = false;
        }
    }

    void Asked(Building b)
    {
        if (b.share == null || !b.share.WorksThemOut) return;
        var whole = b.share.ForJoiner();
        if (whole != null && Shared.Together && Shared.Joined) Shared.Send.ThingPatches(b.kept, whole);
    }

    void Share()
    {
        if (!shared || keeper != Shared.Keeper)
        {
            shared = true;
            keeper = Shared.Keeper;
            foreach (var b in buildings) b.share = new HostPatchShare(b.set, keeper);
            asked = false;
        }
        if (keeper)
        {
            if (!Held) Step();
            if (!Shared.Together || !Shared.Joined) return;
            foreach (var b in buildings)
            {
                var due = b.share.Due();
                if (due != null) Shared.Send.ThingPatches(b.kept, due);
            }
        }
        else if (!asked && Shared.Crew)
        {
            asked = true;
            foreach (var b in buildings) Shared.Send.ThingPatchesAsk(b.kept);
        }
    }

    public Building Nearest(Vector3 world)
    {
        Building best = null;
        float bd = float.MaxValue;
        foreach (var b in buildings)
        {
            float d = (b.middle - world).sqrMagnitude;
            if (d < bd)
            {
                bd = d;
                best = b;
            }
        }
        return best;
    }

    public int Light(Vector3 world, float reach)
    {
        var b = Nearest(world);
        if (b == null) return 0;
        var hit = b.fire.Within(b.Local(world), reach);
        foreach (int i in hit) b.set.Light(i);
        return hit.Count;
    }

    public void Wet(Wetness to)
    {
        foreach (var b in buildings)
            for (int i = 0; i < b.set.Count; i++) b.set.Wet(i, to);
    }

    public void Douse()
    {
        foreach (var b in buildings)
            for (int i = 0; i < b.set.Count; i++) b.set.Douse(i);
    }

    void Update()
    {
        using var cost = Cost.Of("VillagePatches.Update");
        Share();
        if (GameClock.Reached(nextEmit))
        {
            nextEmit = GameClock.Next(EmitsEvery);
            Emit();
        }
    }

    void Step()
    {
        float dt = GameClock.Step;
        foreach (var b in buildings)
        {
            b.owed += dt;
            b.torchOwed += dt;
        }
        int most = StepsAFrame;
        for (int k = 0; k < buildings.Count && most > 0; k++)
        {
            var b = buildings[(next + k) % buildings.Count];
            float step = b.set.StepSeconds;
            while (b.owed >= step && most-- > 0)
            {
                b.owed -= step;
                Torches(b);
                StepOne(b);
            }
            if (b.owed > step * 16f) b.owed = 0f;
        }
        next = (next + 1) % Mathf.Max(1, buildings.Count);
    }

    void Torches(Building b)
    {
        float near = b.reach + TorchReach;
        foreach (var t in Torch.All)
        {
            if (t == null || !t.Burning) continue;
            var head = t.Head;
            if ((head - b.middle).sqrMagnitude > near * near) continue;
            foreach (int i in b.fire.Within(b.Local(head), TorchReach)) b.fire.HoldFlame(i);
        }
    }

    void StepOne(Building b)
    {
        using var cost = Cost.Of("VillagePatches.FireStep");
        var sky = theSky;
        var sea = theSea;
        float rain = 0f, sun = 0f, wind = 0f;
        if (sky.Here)
        {
            var l = sky.WeatherAt(new Vector2(b.middle.x, b.middle.z));
            rain = Mathf.Max(l.Rain, l.rainSheet);
            sun = sky.Hour > 6f && sky.Hour < 18f ? Mathf.Clamp01(sky.SunThroughHere) : 0f;
        }
        if (sea.Here) wind = Mathf.Clamp01(sea.WindAt(b.middle).magnitude / WindFull);
        b.fire.Step(rain, sun, wind);
        Show(b, false);
    }

    public static bool RoofBurntThrough(Building b) => VillagePatchesPlan.RoofGone(b.set, b.thatch);

    void Show(Building b, bool afresh)
    {
        bool gone = RoofBurntThrough(b);
        if (gone != b.roofGone)
        {
            b.roofGone = gone;
            if (BuildingKit.Instance != null)
            {
                if (gone) BuildingKit.Instance.Unroof(b.roofAt);
                else BuildingKit.Instance.Reroof(b.roofAt);
            }
            Debug.Log(gone ? $"PATCHES {b.name}: its thatch burnt through, the roof gone" : $"PATCHES {b.name}: its roof whole again");
        }
        bool due = afresh || b.set.Seconds - b.charChecked >= ChecksCharEvery || b.set.Seconds < b.charChecked;
        if (!due) return;
        b.charChecked = (float)b.set.Seconds;
        if (b.isHut && b.wall != null)
        {
            if (afresh) System.Array.Clear(b.charred, 0, b.charred.Length);
            if (Char(b) || afresh) DrawChar(b);
        }
        else if (!b.isHut)
        {
            if (afresh) b.scorchShown = -1;
            Scorch(b);
        }
    }

    public const float ScorchUp = VillagePatchesPlan.ScorchUp, ScorchedShare = VillagePatchesPlan.ScorchedShare;

    public static int Scorches(Patches set) => VillagePatchesPlan.Scorches(set);

    void Scorch(Building b)
    {
        int n = Scorches(b.set);
        if (n == b.scorchShown) return;
        b.scorchShown = n;
        var set = b.set;
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var colours = new List<Color>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();
        VillagePatchesPlan.Scorch(set, verts, normals, colours, uvs, tris);
        if (b.scorchMesh == null)
        {
            b.scorchMesh = new Mesh { name = $"Scorched {b.name}", hideFlags = HideFlags.DontSave };
            var go = new GameObject($"Scorched {b.name}");
            go.transform.SetParent(b.frame != null ? b.frame : transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = b.scorchMesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = BuildingKit.Of(KitLook.Tarred);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        b.scorchMesh.Clear();
        b.scorchMesh.SetVertices(verts);
        b.scorchMesh.SetNormals(normals);
        b.scorchMesh.SetColors(colours);
        b.scorchMesh.SetUVs(0, uvs);
        b.scorchMesh.SetTriangles(tris, 0);
        b.scorchMesh.RecalculateBounds();
    }

    public static int PanelOf(HutPlan.Hut h, Vector3 at, int panels) => VillagePatchesPlan.PanelOf(h, at, panels);

    static bool Char(Building b) => VillagePatchesPlan.Char(b.charred, b.wall, b.hut, b.set);

    void DrawChar(Building b)
    {
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var colours = new List<Color>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();
        VillagePatchesPlan.CharFaces(b.hut, b.charred, verts, normals, colours, uvs, tris);
        if (b.charMesh == null)
        {
            b.charMesh = new Mesh { name = $"Charred {b.name}", hideFlags = HideFlags.DontSave };
            var go = new GameObject($"Charred {b.name}");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = b.charMesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = BuildingKit.Of(KitLook.Tarred);
        }
        b.charMesh.Clear();
        b.charMesh.SetVertices(verts);
        b.charMesh.SetNormals(normals);
        b.charMesh.SetColors(colours);
        b.charMesh.SetUVs(0, uvs);
        b.charMesh.SetTriangles(tris, 0);
        b.charMesh.RecalculateBounds();
    }

    void Sparks()
    {
        var flameMaterial = Village.Instance != null ? Village.Instance.FlameMaterial : null;
        flames = Particles("Village flames", FireOption.For(flameMaterial, "ship"), FlamesMost, 0.1f);
        FireOption.Streams(flames.GetComponent<ParticleSystemRenderer>());
        FireOption.Masses(flames);
        var shader = Shader.Find("Boat/Smoke");
        smoke = Particles("Village smoke", shader != null ? new Material(shader) { hideFlags = HideFlags.DontSave } : null, 600, 2.4f);
        var lightGo = new GameObject("Village fire's light");
        lightGo.transform.SetParent(transform, false);
        glow = lightGo.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.56f, 0.22f);
        glow.shadows = LightShadows.None;
        glow.enabled = false;
    }

    ParticleSystem Particles(string name, Material material, int most, float grows)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(name.Length * 7919 + 5);
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = most;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        var shape = ps.shape;
        shape.enabled = false;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0.6f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1f), new Keyframe(1f, grows)));
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ps.Play();
        return ps;
    }

    void Emit()
    {
        using var cost = Cost.Of("VillagePatches.Emit");
        int total = Burning, burning = 0, smoking = 0;
        var middle = Vector3.zero;
        var ep = new ParticleSystem.EmitParams();
        int flameStride = Mathf.Max(1, total / MassesAtOnce);
        int smokeLeft = SmokesAtOnce;
        foreach (var b in buildings)
        {
            var set = b.set;
            Column(b);
            if (set.BurningCount == 0 && !AnySmoke(set)) continue;
            for (int i = 0; i < set.Count; i++)
            {
                bool burns = set.Burning(i);
                if (burns)
                {
                    burning++;
                    var w = b.World(set.PlaceOf(i));
                    middle += w;
                    if ((burning + stride) % flameStride != 0) continue;
                    uint h = (uint)(i * 2654435761u) ^ (uint)(stride * 40503);
                    float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f, k = ((h >> 20) & 1023) / 1023f;
                    ep.position = w + new Vector3(u - 0.5f, 0.05f, v - 0.5f) * 0.3f;
                    ep.velocity = Vector3.up * (0.25f + 0.2f * k) + (theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(w) * 0.05f, 0.4f) : Vector3.zero);
                    ep.startSize3D = new Vector3(MassWide * (0.8f + 0.4f * u), MassHigh * (0.8f + 0.4f * k), 1f);
                    ep.startLifetime = MassLife * (0.85f + 0.3f * v);
                    ep.startColor = Color.white;
                    flames.Emit(ep, 1);
                    continue;
                }
                if (smokeLeft <= 0) continue;
                bool steams = set.Steams(i);
                if (!steams && !set.Smokes(i)) continue;
                if (((i + stride) & 7) != 0) continue;
                smokeLeft--;
                smoking++;
                ep.position = b.World(set.PlaceOf(i)) + Vector3.up * 0.3f;
                ep.velocity = Vector3.up * 1.1f + (theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(ep.position) * 0.25f, 2f) : Vector3.zero);
                ep.startSize = steams ? 0.5f : 1.1f;
                ep.startLifetime = steams ? 1.6f : 6f;
                ep.startColor = steams ? new Color(0.95f, 0.95f, 0.95f, 0.6f) : new Color(0.3f, 0.28f, 0.26f, 0.85f);
                smoke.Emit(ep, 1);
            }
        }
        stride++;
        glow.enabled = burning > 0;
        if (burning > 0)
        {
            glow.transform.position = middle / burning + Vector3.up * 1.2f;
            glow.intensity = Mathf.Min(1f + burning * 0.01f, 4f);
            glow.range = Mathf.Min(6f + burning * 0.03f, 18f);
        }
    }

    public const float ColumnPuffsLeast = 4f, ColumnPuffsMost = 12f, ColumnPuffsAPatch = 0.05f, ColumnAbove = 1.2f, ColumnSize = 2f, ColumnSizeMost = 3.4f;

    public int ColumnPuffs { get; private set; }

    void Column(Building b)
    {
        int burning = b.set.BurningCount;
        if (burning == 0)
        {
            b.columnOwed = 0f;
            return;
        }
        if (!columnAsked)
        {
            columnAsked = true;
            if (Village.Instance != null) column = Village.Instance.BuildingSmoke();
        }
        if (column == null) return;
        var high = Vector3.zero;
        var sum = Vector3.zero;
        float top = float.MinValue;
        for (int i = 0; i < b.set.Count; i++)
        {
            if (!b.set.Burning(i)) continue;
            var w = b.World(b.set.PlaceOf(i));
            sum += w;
            if (w.y > top)
            {
                top = w.y;
                high = w;
            }
        }
        var middle = sum / burning;
        b.columnOwed += Mathf.Min(ColumnPuffsMost, ColumnPuffsLeast + burning * ColumnPuffsAPatch) * EmitsEvery;
        var ep = new ParticleSystem.EmitParams();
        while (b.columnOwed >= 1f)
        {
            b.columnOwed -= 1f;
            uint h = (uint)(ColumnPuffs * 2654435761u) ^ 0x9e37u;
            float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f;
            var at = new Vector3(Mathf.Lerp(middle.x, high.x, 0.5f), top + ColumnAbove, Mathf.Lerp(middle.z, high.z, 0.5f));
            ep.position = at + new Vector3(u - 0.5f, 0f, v - 0.5f) * Mathf.Min(b.reach, 2f);
            ep.startSize = Mathf.Min(ColumnSizeMost, ColumnSize * (0.85f + 0.3f * u) * (1f + Mathf.Sqrt(burning) * 0.04f));
            ep.startColor = Color.white;
            column.Emit(ep, 1);
            ColumnPuffs++;
        }
    }

    static bool AnySmoke(Patches set) => VillagePatchesPlan.AnySmoke(set);
}
