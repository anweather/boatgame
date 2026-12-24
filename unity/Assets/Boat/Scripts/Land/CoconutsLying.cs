using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The coconuts lying under the home island's palms and on the made starting cay in play (#1559, Coconuts), begun by whoever needs them (the trade, -trade): found on a worker, drawn while the eye is within ShownTo of them and nobody has taken them, and one looked at within reach is what an empty hand takes, by the way a lump of resin is gathered (LooseThings.Gather, Haul.NutFirst).
public sealed class CoconutsLying : MonoBehaviour
{
    public const float ShownTo = 60f, LooksEvery = 0.4f, Aim = 0.3f;

    public sealed class Nut : IGathered
    {
        public Vector3 at;
        public GameObject drawn;

        public long Island { get; set; }
        public int Index { get; set; }
        public int Left => Flax.Left(Island, Haul.ResinStand(Index));
    }

    static CoconutsLying here;

    public static IReadOnlyList<Nut> All => here != null ? here.nuts : System.Array.Empty<Nut>();

    readonly List<Nut> nuts = new();
    Task<List<Vector3>> finding;
    int onTheCay;
    long island, cay;
    float nextLook;
    GameObject like;
    readonly ThinShades shades = new();

    public static void Begin(int seed)
    {
        if (here != null) return;
        here = new GameObject("Coconuts lying").AddComponent<CoconutsLying>();
        var plan = IslandPlan.Home(seed);
        here.island = Flax.Island(plan);
        var wreck = IslandPlan.Wreck(seed);
        here.cay = Flax.Island(wreck);
        foreach (var at in Coconuts.OfTheCay(wreck)) here.nuts.Add(new Nut { at = at, Island = here.cay, Index = Haul.NutFirst - Haul.ResinFirst + here.nuts.Count });
        here.onTheCay = here.nuts.Count;
        here.finding = LowWork.OutOfSight(() => Coconuts.Lying(plan, seed));
    }

    void OnDestroy()
    {
        if (here == this) here = null;
    }

    void Update()
    {
        using var cost = Cost.Of("CoconutsLying.Update");
        if (finding is { IsCompleted: true })
        {
            var home = finding.Result;
            for (int k = 0; k < home.Count; k++) nuts.Add(new Nut { at = home[k], Island = island, Index = Haul.NutFirst - Haul.ResinFirst + k });
            finding = null;
            Debug.Log($"NUT {home.Count} coconuts lie within {Coconuts.Reach:0} m of the home village's fire, {onTheCay} on the made cay");
        }
        if (nuts.Count == 0 || !GameClock.Reached(nextLook) || Camera.main == null) return;
        nextLook = GameClock.Next(LooksEvery);
        var eye = Camera.main.transform.position;
        foreach (var nut in nuts)
        {
            bool shown = (nut.at - eye).sqrMagnitude < ShownTo * ShownTo && nut.Left > 0;
            if (shown && nut.drawn == null) Draw(nut);
            if (nut.drawn != null && nut.drawn.activeSelf != shown) nut.drawn.SetActive(shown);
        }
        shades.Look(eye);
    }

    void Draw(Nut nut)
    {
        bool first = like == null;
        nut.drawn = first ? new GameObject("Coconut lying") : Instantiate(like);
        nut.drawn.name = "Coconut lying";
        nut.drawn.transform.SetParent(transform, false);
        nut.drawn.transform.SetPositionAndRotation(nut.at + Vector3.up * (CarriedParts.NutSize * 0.38f), Quaternion.Euler(25f, nut.Index * 77f, nut.Index * 31f));
        if (first) PartsDrawn.Draw((like = nut.drawn).transform, "Nut", CarriedParts.Coconut(CarriedParts.NutSize), BuildingKit.Of(KitLook.Log));
        shades.Take(nut.drawn.GetComponentsInChildren<Renderer>(true));
    }

    public static bool Looked(Transform eye, float reach, out Nut nut, out Vector3 at)
    {
        nut = null;
        at = Vector3.zero;
        if (here == null) return false;
        float best = Aim;
        foreach (var n in here.nuts)
        {
            if (n.drawn == null || !n.drawn.activeSelf || n.Left <= 0) continue;
            var middle = n.drawn.transform.position;
            if (!LooseThings.Toward(eye, middle, middle + Vector3.up * 0.01f, reach, out _, out float off) || off >= best) continue;
            best = off;
            nut = n;
            at = middle;
        }
        return nut != null;
    }
}
