using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// The charms a hand holds (X22; the user, 2026-11-30: "You pull something off it and you get a copy of the charm. That way two people could meteor."): it lays the charm boards (CharmShelf) once their places are there, the home one when the village is built and the ship's in her cabin, and takes the charm the look rests on, within arm's reach, into a free hand that closes: off a shelf a fresh copy (each player her own, made on her own copy of the game), or a charm lying where it was let go. Each kind's look and copy are named here by CharmShelfPlan.Kinds (Stone, Copy); a kind with no copy yet (Gives) has its peg and symbol but hands out nothing, and closing a hand on it does nothing else. One charm a hand; a hand that took one this frame does nothing else with that close. Not saved: a charm let go fades or sinks (CharmShelfPlan), and the shelves hand out more.
[DefaultExecutionOrder(990)]
public class CharmHands : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float TakenWithin = 0.6f, LookedWithinDegrees = 12f;

    public static CharmHands Instance { get; private set; }

    public static readonly List<ICharm> Lying = new List<ICharm>();

    static readonly ICharm[] held = new ICharm[2];

    public CharmShelf Home { get; private set; }
    public CharmShelf Cabin { get; private set; }
    public CharmShelf LookedShelf { get; private set; }
    public int LookedSlot { get; private set; } = -1;
    public ICharm LookedCharm { get; private set; }
    public int Copies { get; private set; }

    public const float RumbleFor = 0.12f;

    public static readonly Dictionary<int, CharmGlow> SeenGathers = new Dictionary<int, CharmGlow>();

    public static int GathersSeen { get; private set; }

    static float rumbleUntil = -1f;
    static Texture2D disc;

    public static Texture2D Disc => disc != null ? disc : disc = Round(64);

    public static bool LookingAtOne => Instance != null && (Instance.LookedShelf != null || Instance.LookedCharm != null);

    public static ICharm Held(int hand) => held[hand];

    public static bool HandFree(ILandCrew s, int hand) => held[hand] == null && !s.Holds(hand) && !(LooseThings.Instance != null && LooseThings.Instance.InHand(hand) != null);

    public static void Hold(int hand, ICharm charm) => held[hand] = charm;

    public static void Release(int hand, ICharm charm)
    {
        if (hand >= 0 && held[hand] == charm) held[hand] = null;
    }

    public static GameObject Stone(string kind, string name)
    {
        var look = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        look.name = name;
        Destroy(look.GetComponent<Collider>());
        look.transform.localScale = new Vector3(CharmShelfPlan.StoneSize, CharmShelfPlan.StoneSize * 0.8f, CharmShelfPlan.StoneSize);
        var r = look.GetComponent<MeshRenderer>();
        r.sharedMaterial = kind switch
        {
            "meteor" => MeteorLooks.CharmMaterial,
            "wave" => MeteorLooks.WaveCharmMaterial,
            "lightning" => MeteorLooks.BoltCharmMaterial,
            "iceberg" => MeteorLooks.BergCharmMaterial,
            _ => throw new System.ArgumentException("no look for the charm " + kind),
        };
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return look;
    }

    public static void Rumble(CharmCasting.Stage stage)
    {
        var pad = Gamepad.current;
        if (pad == null) return;
        float low = stage switch { CharmCasting.Stage.Begun => 0.15f, CharmCasting.Stage.Half => 0.35f, CharmCasting.Stage.Full => 0.7f, _ => 0f };
        pad.SetMotorSpeeds(low, low * 0.7f);
        rumbleUntil = low > 0f ? GameClock.Time + RumbleFor * (1f + (int)stage * 0.5f) : -1f;
    }

    public static void HeardGather(CharmKind kind, Vector3 hand, int what, int who)
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsOwner && c.Who == who) return;
        SeenGathers.TryGetValue(who, out var glow);
        if (what == Meteors.GatherBegun)
        {
            IShared gatherer = null;
            foreach (var c in Crews.Shared)
                if (Crews.Alive(c) && c.Who == who) gatherer = c;
            if (gatherer == null) return;
            if (glow != null) Destroy(glow.gameObject);
            SeenGathers[who] = CharmGlow.Seen(gatherer, CharmShelfPlan.Kinds[(int)kind], hand);
            GathersSeen++;
            Debug.Log($"CHARM a {CharmShelfPlan.Kinds[(int)kind]} gather by player {who} seen here ({GathersSeen} seen)");
            return;
        }
        if (glow == null) return;
        glow.End(what == Meteors.GatherCast);
        SeenGathers.Remove(who);
        Debug.Log($"CHARM player {who}'s {CharmShelfPlan.Kinds[(int)kind]} gather {(what == Meteors.GatherCast ? "cast" : "let go")} seen here");
    }

    static Texture2D Round(int n)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float r = new Vector2(x + 0.5f - n * 0.5f, y + 0.5f - n * 0.5f).magnitude / (n * 0.5f);
                px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - r) * Mathf.Clamp01(1f - r));
            }
        t.SetPixels32(px);
        t.Apply(false, true);
        return t;
    }

    public static bool Gives(string kind) => kind == "meteor" || kind == "wave" || kind == "lightning" || kind == "iceberg";

    static ICharm Copy(string kind, int hand) => kind switch
    {
        "meteor" => SpellCharm.InHand(hand),
        "wave" => SpellCharm.InHand(hand, "wave"),
        "lightning" => SpellCharm.InHand(hand, "lightning"),
        "iceberg" => SpellCharm.InHand(hand, "iceberg"),
        _ => null,
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Instance != null || !SeaInScene.Handed.Here) return;
        new GameObject("Charm hands").AddComponent<CharmHands>();
    }

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        held[0] = held[1] = null;
        SeenGathers.Clear();
        if (rumbleUntil >= 0f && Gamepad.current != null) Gamepad.current.ResetHaptics();
        rumbleUntil = -1f;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("CharmHands.LateUpdate");
        LayShelves();
        if (rumbleUntil >= 0f && GameClock.Time >= rumbleUntil)
        {
            rumbleUntil = -1f;
            if (Gamepad.current != null) Gamepad.current.ResetHaptics();
        }
        LookedShelf = null;
        LookedSlot = -1;
        LookedCharm = null;
        var s = LandCrew.Mine;
        var view = Camera.main;
        if (s == null || view == null || s.LookedAt != null || s.LooseAt.HasValue) return;
        var eyes = view.transform;
        float best = LookedWithinDegrees, reach = s.ArmsReach + TakenWithin;
        foreach (var shelf in CharmShelf.All)
        {
            if (!shelf.Shown) continue;
            for (int i = 0; i < CharmShelfPlan.Kinds.Length; i++)
                if (Looked(eyes, shelf.SlotAt(i), reach, ref best))
                {
                    LookedShelf = shelf;
                    LookedSlot = i;
                }
        }
        foreach (var c in Lying)
            if (Looked(eyes, c.transform.position, reach, ref best))
            {
                LookedCharm = c;
                LookedShelf = null;
                LookedSlot = -1;
            }
        if (LookedShelf == null && LookedCharm == null) return;
        for (int h = 0; h < 2; h++)
        {
            if (!s.Closed(h) || !HandFree(s, h)) continue;
            if (LookedCharm != null)
            {
                LookedCharm.TakeInto(h);
                Debug.Log($"CHARM a {LookedCharm.Kind} charm picked up in the {(h == 0 ? "left" : "right")} hand");
                LookedCharm = null;
                return;
            }
            var kind = CharmShelfPlan.Kinds[LookedSlot];
            if (!Gives(kind) || Copy(kind, h) == null)
            {
                Debug.Log($"CHARM the {kind} peg on the {LookedShelf.name}: coming");
                return;
            }
            Copies++;
            Debug.Log($"CHARM a {kind} charm taken off the {LookedShelf.name} in the {(h == 0 ? "left" : "right")} hand ({Copies} taken here)");
            return;
        }
    }

    static bool Looked(Transform eyes, Vector3 at, float reach, ref float best)
    {
        var to = at - eyes.position;
        if (to.magnitude > reach) return false;
        float angle = Vector3.Angle(eyes.forward, to);
        if (angle > best) return false;
        best = angle;
        return true;
    }

    void LayShelves()
    {
        var village = Village.Instance;
        if (Home == null && village != null && village.DockHead != Vector3.zero)
        {
            var plan = IslandPlan.Home(village.seed);
            var (foot, front) = CharmShelfPlan.Home(plan.dockFrom, plan.villageWay, village.dockWidth, plan.Height);
            Home = CharmShelf.Make("Charm shelf at home", null, foot, front, null, village.seed);
            Debug.Log($"CHARM the shelf at home stands at {foot}");
        }
        var ship = OwnRafts.Instance != null ? OwnRafts.Instance.ship : null;
        if (Cabin == null && ship != null)
        {
            var (foot, front) = CharmShelfPlan.Cabin(ShipPlan.MainDeck, ShipPlan.CabinEnd - ShipPlan.Wall);
            Cabin = CharmShelf.Make("Charm shelf in the ship's cabin", ship.transform, foot, front, ship, 2);
            Debug.Log($"CHARM the shelf in the ship's cabin stands at {foot} in her frame");
        }
    }
}

public interface ICharm
{
    string Kind { get; }
    int Hand { get; }
    Transform transform { get; }
    void TakeInto(int hand);
}
