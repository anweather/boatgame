using UnityEngine;

// The village's loom (GLOSSARY: loom, B10): an open frame of poles under the shelter that weaves the flax hung on the rack into cloth, one bundle an hour of the world's clock whether or not anyone is there, worked out from the moment it began (Since) and the cloth woven by then; twelve bundles make a woven sail, which lies rolled on the dock's head. While it has flax a small fire smokes beside the shelter. The keeper weaves (in a session the host, Net/NetWorld); the others are shown its numbers.
public class Loom : MonoBehaviour
{
    public const int BundlesASail = 12;
    public const double HoursABundle = 1.0;
    public const float ClothWide = 1.3f, ClothLong = 1.4f, Top = 1.75f;

    public static Loom Instance { get; private set; }

    public double Since { get; private set; }
    public int Woven { get; private set; }
    public int SailsMade { get; private set; }

    public static double SecondsABundle => Pace.DaySeconds / 24.0 * HoursABundle;

    public static int WovenBy(double since, double now, int racked, double secondsABundle)
    {
        if (racked <= 0 || secondsABundle <= 0.0 || now <= since) return 0;
        return (int)System.Math.Min(racked, System.Math.Floor((now - since) / secondsABundle + 1e-6));
    }

    public struct Weaving
    {
        public double since;
        public int woven, taken, sails;
        public bool busy;
    }

    public static Weaving Step(Weaving was, int racked, double now, double secondsABundle)
    {
        var w = was;
        w.taken = 0;
        w.sails = 0;
        if (racked <= 0)
        {
            w.busy = false;
            return w;
        }
        if (!w.busy)
        {
            w.busy = true;
            w.since = now;
            return w;
        }
        int done = WovenBy(w.since, now, racked, secondsABundle);
        if (done <= 0) return w;
        w.taken = done;
        w.woven += done;
        w.since += done * secondsABundle;
        while (w.woven >= BundlesASail)
        {
            w.woven -= BundlesASail;
            w.sails++;
        }
        if (done >= racked) w.busy = false;
        return w;
    }

    public static float Progress(double since, double now, int racked, double secondsABundle)
    {
        if (racked <= 0 || secondsABundle <= 0.0 || now <= since) return 0f;
        double bundles = (now - since) / secondsABundle;
        return (float)System.Math.Min(bundles - System.Math.Floor(bundles + 1e-6), 1.0);
    }

    bool weaving;
    public bool Busy => weaving;
    Transform cloth;
    ParticleSystem smoke;

    public float ClothShare => Mathf.Clamp01((Woven + (weaving ? Progress(Since, GameClock.World, Racked(), SecondsABundle) : 0f)) / BundlesASail);

    public static Loom Make(Vector3 under, Quaternion facing, Material bark, Material cloth, Material stone, Shader smoke, int seed)
    {
        var go = new GameObject("Loom");
        go.transform.SetPositionAndRotation(under + facing * new Vector3(-1f, 0f, -0.45f), facing);
        var loom = go.AddComponent<Loom>();
        for (int side = -1; side <= 1; side += 2)
            Pole(go.transform, bark, new Vector3(side * 0.8f, 0.97f, 0f), new Vector3(0.08f, 0.97f, 0.08f), Quaternion.identity);
        Pole(go.transform, bark, new Vector3(0f, Top + 0.06f, 0f), new Vector3(0.07f, 0.9f, 0.07f), Quaternion.Euler(0f, 0f, 90f));
        Pole(go.transform, bark, new Vector3(0f, Top - ClothLong - 0.05f, 0.02f), new Vector3(0.05f, 0.85f, 0.05f), Quaternion.Euler(0f, 0f, 90f));
        for (int i = 0; i < 9; i++)
            Pole(go.transform, cloth, new Vector3((i / 8f - 0.5f) * ClothWide, Top - ClothLong * 0.5f, 0.03f), new Vector3(0.008f, ClothLong * 0.5f, 0.008f), Quaternion.identity);
        var woven = GameObject.CreatePrimitive(PrimitiveType.Cube);
        woven.name = "Cloth";
        DestroyImmediate(woven.GetComponent<Collider>());
        woven.transform.SetParent(go.transform, false);
        woven.GetComponent<MeshRenderer>().sharedMaterial = cloth;
        loom.cloth = woven.transform;
        loom.Show(0f);
        loom.Hearth(under + facing * new Vector3(3.4f, 0f, 0.5f), bark, stone, smoke, seed);
        return loom;
    }

    static void Pole(Transform loom, Material m, Vector3 local, Vector3 size, Quaternion turn)
    {
        var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "Loom pole";
        DestroyImmediate(pole.GetComponent<Collider>());
        pole.transform.SetParent(loom, false);
        pole.transform.localPosition = local;
        pole.transform.localRotation = turn;
        pole.transform.localScale = size;
        pole.GetComponent<MeshRenderer>().sharedMaterial = m;
    }

    void Hearth(Vector3 at, Material bark, Material stone, Shader shader, int seed)
    {
        var hearth = new GameObject("Loom's fire").transform;
        hearth.SetParent(transform, true);
        hearth.position = at;
        for (int i = 0; i < 6; i++)
        {
            var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Hearth stone";
            DestroyImmediate(rock.GetComponent<Collider>());
            rock.transform.SetParent(hearth, false);
            rock.transform.localPosition = Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * 0.42f + Vector3.up * 0.07f;
            rock.transform.localScale = new Vector3(0.22f, 0.15f, 0.2f);
            if (stone != null) rock.GetComponent<MeshRenderer>().sharedMaterial = stone;
        }
        for (int i = 0; i < 2; i++)
            Pole(hearth, bark, new Vector3(0f, 0.12f, 0f), new Vector3(0.08f, 0.35f, 0.08f), Quaternion.Euler(0f, i * 90f, 80f));
        if (shader == null) return;
        var go = new GameObject("Loom's smoke");
        go.transform.SetParent(hearth, false);
        go.transform.localPosition = Vector3.up * 0.4f;
        smoke = go.AddComponent<ParticleSystem>();
        smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        smoke.useAutoRandomSeed = false;
        smoke.randomSeed = (uint)(seed * 15485863 + 11);
        var main = smoke.main;
        main.startLifetime = 14f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.9f, 1.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
        main.startColor = new Color(0.78f, 0.77f, 0.75f, 1f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 60;
        var emission = smoke.emission;
        emission.rateOverTime = 1.6f;
        var shape = smoke.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 5f;
        shape.radius = 0.1f;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var grow = smoke.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(7f, new AnimationCurve(new Keyframe(0f, 0.08f), new Keyframe(0.4f, 0.5f), new Keyframe(1f, 1f)));
        var fade = smoke.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(0.6f, 0.58f, 0.55f), 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.75f, 0.05f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var carried = smoke.velocityOverLifetime;
        carried.enabled = true;
        carried.space = ParticleSystemSimulationSpace.World;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.sortMode = ParticleSystemSortMode.Distance;
    }

    void OnEnable() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static int Racked() => LooseThings.Instance != null ? LooseThings.Instance.Count(LooseKind.Flax, LooseState.Hung) : 0;

    public void Follow(double since, int woven)
    {
        Since = since;
        Woven = woven;
        weaving = Racked() > 0;
    }

    public void Load(double since, int woven)
    {
        Since = since;
        Woven = Mathf.Clamp(woven, 0, BundlesASail - 1);
        weaving = true;
    }

    void Weave(int racked)
    {
        var w = Step(new Weaving { since = Since, woven = Woven, busy = weaving }, racked, GameClock.World, SecondsABundle);
        Since = w.since;
        Woven = w.woven;
        weaving = w.busy;
        if (w.taken <= 0) return;
        TakeFromRack(w.taken);
        for (int k = 0; k < w.sails; k++) SailDone();
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "LOOM wove {0} bundle(s) by {1:0.0} s of the world's clock: {2} of {3} in the cloth, {4} left on the rack", w.taken, GameClock.World, Woven, BundlesASail, racked - w.taken));
    }

    static void TakeFromRack(int n)
    {
        var things = LooseThings.Instance;
        for (int k = 0; k < n; k++)
        {
            Loose last = null;
            foreach (var x in things.All)
                if (x != null && x.Kind == LooseKind.Flax && x.State == LooseState.Hung && (last == null || x.Slot > last.Slot)) last = x;
            if (last == null) return;
            things.Remove(last);
        }
    }

    void SailDone()
    {
        SailsMade++;
        var village = Village.Instance;
        var things = LooseThings.Instance;
        if (village == null || things == null) return;
        var plan = IslandPlan.Home(village.seed);
        var toSea = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y);
        var across = new Vector3(toSea.z, 0f, -toSea.x);
        int lying = 0;
        foreach (var x in things.All) if (x != null && x.IsSail && x.State == LooseState.Free && !x.Moved) lying++;
        var at = village.DockHead + Vector3.up * (LooseThings.RolledSailThick * 0.5f + 0.01f) + across * (lying * 0.45f - 0.9f);
        var sail = things.MakeRolledSail(SailCloth.Woven, at, Quaternion.LookRotation(across, Vector3.up));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "LOOM a woven sail made, thing {0}, rolled on the dock's head at {1:0.0} s of the world's clock", sail.Id, GameClock.World));
    }

    void Show(float share)
    {
        if (cloth == null) return;
        bool any = share > 0.005f;
        if (cloth.gameObject.activeSelf != any) cloth.gameObject.SetActive(any);
        cloth.localScale = new Vector3(ClothWide, ClothLong * Mathf.Max(share, 0.01f), 0.015f);
        cloth.localPosition = new Vector3(0f, Top - ClothLong * Mathf.Max(share, 0.01f) * 0.5f, 0.03f);
    }

    void Update()
    {
        using var cost = Cost.Of("Loom.Update");
        int racked = Racked();
        if (LooseThings.Keeper) Weave(racked);
        racked = Racked();
        Show(ClothShare);
        if (smoke == null) return;
        bool busy = racked > 0;
        if (busy != smoke.isEmitting)
        {
            if (busy) smoke.Play();
            else smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        if (!busy || Sea.Instance == null) return;
        var wind = Vector3.ClampMagnitude(Sea.Instance.WindAt(smoke.transform.position) * 0.3f, 2.5f);
        var carried = smoke.velocityOverLifetime;
        var rise = new AnimationCurve(new Keyframe(0f, 0.2f), new Keyframe(0.4f, 0.85f), new Keyframe(1f, 1f));
        carried.x = new ParticleSystem.MinMaxCurve(wind.x, rise);
        carried.y = new ParticleSystem.MinMaxCurve(0f, rise);
        carried.z = new ParticleSystem.MinMaxCurve(wind.z, rise);
    }
}
