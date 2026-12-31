using System.Globalization;
using UnityEngine;

// The dam in play (702): the crew's one lake stepped on the world's clock (DamKept), its gate turned by whoever holds the great wheel's rim, told to friends and kept in the save (Shared.Dam); the wheel, the beam, the barge and the small boat stand as it says; whoever swims in the lake or the stream swims at its height and is borne by it (InlandWater); and the horn, the ratchet and the roar are heard.
[RequireComponent(typeof(DamInWorld))]
public sealed class DamInPlay : MonoBehaviour
{
    public const float HoldsFor = 600f, HornEvery = 9f, HornFar = 900f, ClickEvery = 0.02f, RoarEvery = 1.7f, EyesStanding = 1.6f;

    DamInWorld shown;
    DamKept kept;
    string arrived;
    int way, said;
    float nextSay, nextHorn, nextRoar, clicked;
    bool pointed;
    readonly bool[] had = new bool[2];

    public DamKept Kept => kept ??= Made();

    static ILandCrew Me => Crews.Here as ILandCrew;

    static DamKept Made()
    {
        var isle = DamIslesHanded.Whole;
        return new DamKept(isle.stored, isle.StreamNumbers(), DamIsle.BargeLies);
    }

    void Awake()
    {
        shown = GetComponent<DamInWorld>();
        Shared.Dam.text = () => kept?.Text(false) ?? "";
        Shared.Dam.told = text => arrived = text;
        Shared.Dam.asked = (who, drawn) => Kept.Hand(who, drawn, GameClock.RealSeconds);
        InlandWater.ShownBy(Stands);
        CarriedElse.Now.Holds(Grip);
    }

    void OnDestroy()
    {
        (Shared.Dam.text, Shared.Dam.told, Shared.Dam.asked) = (null, null, null);
        InlandWater.ShownNoMore(Stands);
        CarriedElse.Now.Lets(Grip);
        LetsGo(Me);
    }

    bool Stands(Vector3 at, out float level, out Vector3 flow)
    {
        (level, flow) = (-1000f, Vector3.zero);
        var root = shown.Root;
        if (root == null) return false;
        var p = root.InverseTransformPoint(at);
        if (!Kept.Water(p.x, p.y, p.z, out float high, out float east, out float north)) return false;
        (level, flow) = (high + root.position.y, new Vector3(east, 0f, north));
        return true;
    }

    void Update()
    {
        using var cost = Cost.Of("DamInPlay.Update");
        if (Shared.Keeper && Shared.Dam.loaded != null)
        {
            if (!Kept.Hears(Shared.Dam.loaded)) Debug.LogError("DAM the saved lake would not be read: it lies full");
            Shared.Dam.loaded = null;
        }
        if (kept == null && arrived == null && shown.Root == null) return;
        Hand(Me);
        double now = GameClock.RealSeconds;
        if (Shared.Crew)
        {
            if (arrived != null && !Kept.Hears(arrived)) Debug.LogError("DAM what the host told of the lake would not be heard");
        }
        else
        {
            Kept.Hand(Shared.Me, way, now);
            Kept.Decides(now);
        }
        arrived = null;
        Kept.Step(GameClock.World, GameClock.Step);
        if (!Shared.Crew && Shared.Together && Kept.ToTell(now)) Shared.Send.DamText(Kept.Text());
        Stand();
    }

    static bool Afoot(ILandCrew s) => s != null && !s.Aboard && !s.Swimming && !s.Diving && !s.Hanging;

    void LetsGo(ILandCrew s)
    {
        for (int h = 0; h < 2; h++)
        {
            if (had[h]) CarriedElse.Now.Fills(h, false);
            had[h] = false;
        }
        if (!pointed || s == null) return;
        s.LooseAt = null;
        pointed = false;
    }

    void Hand(ILandCrew s)
    {
        bool held = had[0] || had[1];
        int was = way;
        LetsGo(s);
        way = 0;
        var eye = Camera.main;
        if (shown.Wheel != null && eye != null && Afoot(s) && (s.HandsEmpty || held) && s.LooseAt == null && Met(s, eye) is { } met) Takes(s, held && was != 0 ? was : DamWheel.Way(met));
        if (!Shared.Crew || way == said && !(way != 0 && GameClock.Reached(nextSay))) return;
        (said, nextSay) = (way, GameClock.Next((float)DamKept.SaysEvery));
        Shared.Send.DamHand(way);
    }

    Vector2? Met(ILandCrew s, Camera eye)
    {
        var gate = DamIslesHanded.Whole.gate;
        var back = Quaternion.Inverse(Quaternion.Euler(0f, -gate.degrees, 0f));
        var look = Settings.ThirdPerson ? Quaternion.Euler(0f, s.Yaw, 0f) * Vector3.forward : eye.transform.forward;
        var from = Settings.ThirdPerson ? s.transform.position + Vector3.up * EyesStanding : eye.transform.position;
        return DamWheel.Met(back * (from - shown.Root.TransformPoint(gate.wheelAt)), back * look);
    }

    void Takes(ILandCrew s, int side)
    {
        if (side == 0) return;
        s.LooseAt = OnTheRim(side, 1);
        pointed = true;
        for (int h = 0; h < 2; h++)
        {
            if (!s.Down(h)) continue;
            way = side;
            had[h] = true;
            CarriedElse.Now.Fills(h, true);
        }
    }

    Vector3 OnTheRim(int side, int hand)
    {
        var g = DamWheel.Grip(side, hand, Kept.water.opened);
        return shown.Root.TransformPoint(DamIslesHanded.Whole.gate.wheelAt + Quaternion.Euler(0f, -DamIslesHanded.Whole.gate.degrees, 0f) * new Vector3(g.x, g.y, -0.06f));
    }

    CarriedElse.Grip? Grip(int who, int hand)
    {
        if (who >= 0 && who != Shared.Me || !had[hand] || way == 0 || shown.Wheel == null) return null;
        return new CarriedElse.Grip(OnTheRim(way, hand), Vector3.up, 0.075f);
    }

    void Stand()
    {
        if (shown.Root == null || shown.Waters == null) return;
        var isle = DamIslesHanded.Whole;
        var water = kept.water;
        var eye = Camera.main;
        var level = Quaternion.Euler(0f, -isle.gate.degrees, 0f);
        shown.Wheel.localRotation = level * Quaternion.Euler(0f, 0f, DamWheel.Angle(water.opened));
        shown.Beam.localPosition = isle.gate.beamAt + Vector3.up * (water.opened * DamGatehouse.Lifts);
        kept.below.At(kept.below.barge);
        shown.Barge.localPosition = new Vector3(kept.below.x, kept.below.bargeHigh, kept.below.z);
        shown.Barge.localRotation = Quaternion.Euler(0f, Mathf.Atan2(kept.below.wayX, kept.below.wayZ) * Mathf.Rad2Deg + 14f, 5f * Mathf.Clamp01(1f - water.flood * 2f));
        float ground = isle.land.Height(new Vector2(Moored.x, Moored.z));
        shown.Boat.localPosition = new Vector3(Moored.x, Mathf.Max(water.level, ground + 0.16f), Moored.z);
        shown.Boat.localRotation = Quaternion.Euler(0f, 205f, 0f);
        shown.Bed.SetFloat(LevelId, water.level + shown.Root.position.y);
        if (eye == null) return;
        var sea = SeaInScene.Handed;
        shown.Waters.Show(water, eye, sea.Here ? sea.WindAt(shown.Root.position) : Vector3.zero);
        Heard(water, isle);
    }

    static readonly int LevelId = Shader.PropertyToID("_DamLevel");
    public static readonly Vector3 Moored = new(DamSite.Shingle.x - 3.4f, 0f, DamSite.Shingle.y + 2f);

    void Heard(DamWater water, DamIsle isle)
    {
        if (Mathf.Abs(water.opened - clicked) >= ClickEvery)
        {
            clicked = water.opened;
            Sounds.Once("Peg: knock", shown.Wheel.position, 0.5f, 0.7f, 2f, 60f);
        }
        if (water.Horn && GameClock.Reached(nextHorn))
        {
            nextHorn = GameClock.Next(HornEvery);
            Sounds.Once(DamHorn.Name, shown.Wheel.position + Vector3.up * 4f, 1f, 1f, 12f, HornFar);
        }
        if (!GameClock.Reached(nextRoar)) return;
        nextRoar = GameClock.Next(RoarEvery);
        float loud = Mathf.Clamp01((water.over + water.through) / 160f);
        var foot = shown.Root.TransformPoint(new Vector3(DamSite.Pool.x, 5f, DamSite.Pool.y));
        long key = DamSite.Seed;
        if (loud > 0.05f) GorgeHeard.Tell(key, foot);
        else GorgeHeard.Forget(key);
    }

    void OnDisable()
    {
        GorgeHeard.Forget(DamSite.Seed);
        if (kept != null) Debug.Log(string.Format(CultureInfo.InvariantCulture, "DAM the lake stood at {0:0.00}, the gate {1:0.00} open", kept.water.level, kept.water.opened));
    }
}
