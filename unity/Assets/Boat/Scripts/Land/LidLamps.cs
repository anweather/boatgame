using UnityEngine;

// The lidded lamps' keeper (brief 331, -a-lamp-with-a-lid, off: no lamp stands on the dock; with a far town, whose people give one, the keeper runs all the same): where the two of the village stand till somebody takes one, which hand is on a lid (the empty one, closed on nothing else, while the other holds the lamp), what the water and a fire do to the flame, the nearest open one's light on the ground and on the eye's sight of the dark, and the winks other machines tell of.
public sealed class LidLamps : MonoBehaviour
{
    public const string Flag = "-a-lamp-with-a-lid";
    public const int FirstId = 70, Places = 2;
    public const float HeldUp = -0.34f, FlameWithin = 0.8f;

    public static readonly bool On = CommandLine.Has(Flag), Kept = On || FarTownsKept.Asked;
    public static readonly Vector3 Carried = new(0.28f, HeldUp, 0.42f);

    static readonly Vector3?[] places = new Vector3?[Places];

    public static void SetPlace(int i, Vector3 at) => places[i] = at;

    public static bool Placed(int i) => On && places[i] != null;

    public static Vector3 PlaceAt(int i) => places[i] ?? default;

    public static void Wake(System.Func<Material> farLook)
    {
        if (!Kept) return;
        var go = new GameObject("Lidded lamps");
        DontDestroyOnLoad(go);
        go.AddComponent<LidLamps>();
        go.AddComponent<LidLampsFar>().FarLook = farLook;
    }

    public static void Heard(long packed)
    {
        var (id, at, open) = WinkLine.Read(packed);
        foreach (var lamp in LidLamp.All)
            if (lamp.Thing != null && lamp.Thing.Id == id) lamp.Hear(at, open);
    }

    public static bool HeldBy(int who, out LidLamp held)
    {
        held = null;
        foreach (var lamp in LidLamp.All)
            if (lamp.Thing != null && lamp.Thing.State == LooseState.Held && lamp.Thing.Who == who) held = lamp;
        return held != null;
    }

    public static bool HandOnLid(int who, int hand, out Vector3 on)
    {
        on = default;
        if (!HeldBy(who, out var lamp) || lamp.Thing.Hand == hand || !lamp.HandOnTheLid) return false;
        on = lamp.LidHandle;
        return true;
    }

    public static void Hands(LooseThings things, ILandCrew s, Transform eye)
    {
        if (!Kept) return;
        for (int h = 0; h < 2; h++)
        {
            var held = things.InHand(h);
            if (held == null || !held.IsLidLamp || !held.TryGetComponent(out LidLamp lamp)) continue;
            int other = 1 - h;
            bool empty = things.InHand(other) == null && !s.Holds(other);
            if (!empty || !s.Down(other)) lamp.Gripped = false;
            else if (s.Closed(other) && !s.Reaching && s.LookedAt == null) lamp.Gripped = true;
            lamp.Hand(lamp.Gripped, LampLid.LooksAt(eye.position, eye.forward, held.transform.position), GameClock.FrameTookSeconds);
            if (lamp.Gripped) s.Laden[other] = true;
        }
    }

    void Update()
    {
        using var cost = Cost.Of("LidLamps.Update");
        bool keeper = LooseThings.Keeper;
        foreach (var lamp in LidLamp.All)
        {
            var x = lamp.Thing;
            if (x == null) continue;
            bool myHand = LooseThings.Instance != null && (LooseThings.Instance.InHand(0) == x || LooseThings.Instance.InHand(1) == x);
            if (lamp.Mine && !myHand)
            {
                if (x.State == LooseState.Held) lamp.Theirs();
                lamp.Gripped = false;
                if (x.State != LooseState.Held) lamp.Hand(false, false, GameClock.FrameTookSeconds);
            }
            if (keeper) Burns(lamp, x);
        }
    }

    static void Burns(LidLamp lamp, Loose x)
    {
        var sky = SkyInScene.Handed;
        var sea = SeaInScene.Handed;
        if (!x.Moved && sky.Here) lamp.Rests(Torches.LitByTheVillage(sky.Hour));
        var at = lamp.FlameAt;
        var village = Village.Instance;
        bool fire = village != null && village.Lit && Torches.Near(at, village.Hearth, Torches.FireWithin);
        if (lamp.Flame <= 0f)
        {
            foreach (var torch in Torch.All) fire |= torch.Flame >= Torches.LightsFrom && Torches.Near(at, torch.Head, FlameWithin);
            foreach (var other in LidLamp.All) fire |= other != lamp && other.Shows && lamp.LidUp && Torches.Near(at, other.FlameAt, FlameWithin);
        }
        lamp.Flame = LampLid.Burns(lamp.Flame, at.y, sea.Here && !SwumPlace.DryAt(at) ? sea.HeightAt(at) : float.NegativeInfinity, fire);
    }

    public static bool Sees(bool was, Vector3 from, Vector3 flame, Sky sky) => LampSeen.Sees(was, LampSeen.Reaches(LampSeen.Candles, (flame - from).magnitude, sky.AirHere), LampSeen.Needs(0f, 0f, false));

    public static bool LitGround(int slot, Vector3 eye, float torchFar)
    {
        LidLamp best = null;
        foreach (var lamp in LidLamp.All)
        {
            float far = (lamp.FlameAt - eye).sqrMagnitude;
            if (!lamp.Shows || far >= torchFar) continue;
            torchFar = far;
            best = lamp;
        }
        if (best == null) return false;
        FireLights.Hold(slot, best.FlameAt, LidLamp.GroundReach, LidLamp.Light, LidLamp.GroundBright * best.Bright);
        return true;
    }
}
