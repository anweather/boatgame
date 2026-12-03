using UnityEngine;

// The bell at the village dock's end (B255): struck with an empty hand (look at it, close a hand: D7), it brings a new raft alongside the berth by the dock's head, tied to the berth's post (OwnRafts.Strike), when the berth is empty; while a raft lies there it sounds flat and brings nothing. In fog it is how home is found (B67, the user, 2026-11-25): while fog lies over the village and a crew is at sea it rings by itself, a stroke each six seconds on the game clock on every machine alike, and in fog every stroke, rung by itself or struck, carries far. In a race to the bell (G3, GamePost) a strike carries the striker and the shared clock's stamp to the host, a racer's strike brings no raft and is one toll, and the winner is tolled home three times (Tolls). The host (or a lone player) decides; a crew member's stroke goes to the host (NetWorld.StrikeRpc) and every machine hears the bell (NetWorld.BellRungRpc). Its look is the building kit's (D18): a post, a crossbar and a hanging wooden bell.
public class DockBell : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float Reach = 1.6f, Round = 0.35f, BellLevel = 0.7f, Near = 3f, Far = 150f;
    public const float FogRingsEvery = 6f, FogFrom = 0.5f, AtSea = 150f, FogLevel = 1f, FogNear = 300f, FogFar = 1200f;

    public static DockBell Instance { get; private set; }

    public Vector3 Bell { get; set; }

    bool pointed, wasClosed;
    long fogStroke = -1;

    public int Rung { get; private set; }
    public int Flat { get; private set; }
    public int Tolled { get; private set; }
    public const float TollEvery = 0.8f;
    int tollsOwed;
    float nextToll;
    public int RungInFog { get; private set; }

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    bool LookedAt(Transform eye, float reach)
    {
        var to = Bell - eye.position;
        float t = Vector3.Dot(to, eye.forward);
        if (t < 0f || t > reach) return false;
        return (eye.position + eye.forward * t - Bell).magnitude < Round;
    }

    void Update()
    {
        using var cost = Cost.Of("DockBell.Update");
        RingInFog();
        if (tollsOwed > 0 && GameClock.Reached(nextToll))
        {
            tollsOwed--;
            nextToll = GameClock.Next(TollEvery);
            bool fog = InFog;
            Sounds.Once("Bell: rung", Bell, fog ? FogLevel : BellLevel, 1f, fog ? FogNear : Near, fog ? FogFar : Far);
        }
        var s = Crews.Here;
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        var cam = Camera.main;
        if (s == null || cam == null) return;
        bool afoot = !s.Aboard && !s.Hanging && !s.Diving && !s.Swimming;
        bool empty = s.HandsEmpty;
        bool closed = s.HandClosed;
        if (afoot && empty && LookedAt(cam.transform, s.ArmsReach + Reach))
        {
            s.LooseAt = Bell;
            pointed = true;
            if (closed && !wasClosed) Strike();
        }
        wasClosed = closed;
    }

    public bool InFog => theSky.Here && theSky.InScene.FogAt(new Vector2(Bell.x, Bell.z)) >= FogFrom;

    public bool CrewAtSea()
    {
        var me = Crews.Here;
        if (me != null && (me.Aboard || me.Swimming) && Out(me.transform.position)) return true;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && (c.Deck != null || c.InWater) && Out(c.Feet)) return true;
        return false;
    }

    bool Out(Vector3 at) => new Vector2(at.x - Bell.x, at.z - Bell.z).magnitude > AtSea;

    void RingInFog()
    {
        long stroke = (long)System.Math.Floor(GameClock.World / FogRingsEvery);
        if (stroke == fogStroke) return;
        bool first = fogStroke < 0;
        fogStroke = stroke;
        if (first || !InFog || !CrewAtSea()) return;
        RungInFog++;
        Sounds.Once("Bell: rung", Bell, FogLevel, 1f, FogNear, FogFar);
    }

    public void Strike()
    {
        double stamp = GameClock.Now;
        if (Shared.Crew)
        {
            Shared.Send.Strike(stamp);
            return;
        }
        StruckHere(Shared.Me, stamp);
    }

    public void StruckHere() => StruckHere(Shared.Me, GameClock.Now);

    public void StruckHere(int player, double stamp)
    {
        var post = GamePost.RaceOn;
        var kind = post != null ? post.Race.Strike(player, stamp) : BellStrike.Plain;
        if (kind != BellStrike.Plain)
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "BELL struck in the race by player {0} at {1:0.000} s of the shared clock: {2}", player, stamp, kind));
            if (kind == BellStrike.Again) return;
            if (Shared.Together) Shared.Send.BellTolls(1);
            else Toll(1);
            return;
        }
        bool brought = LandFaces.Boats != null && LandFaces.Boats.BellBrings();
        if (Shared.Together) Shared.Send.BellRung(brought);
        else Sound(brought);
    }

    public void Tolls(int tolls)
    {
        if (Shared.Together) Shared.Send.BellTolls(tolls);
        else Toll(tolls);
    }

    public void Toll(int tolls)
    {
        tollsOwed += tolls;
        Tolled += tolls;
        Debug.Log("BELL tolls " + tolls);
    }

    public void Sound(bool brought)
    {
        if (brought) Rung++;
        else Flat++;
        bool fog = InFog;
        Sounds.Once(brought ? "Bell: rung" : "Bell: flat", Bell, fog ? FogLevel : BellLevel, 1f, fog ? FogNear : Near, fog ? FogFar : Far);
        Debug.Log(brought ? "BELL rung: a raft comes to the berth" : "BELL flat: the berth is taken");
    }
}
