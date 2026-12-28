using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

// The wings of sailcloth of the city above the clouds in play (brief 412; -town peak-hanging, PlaceWings): taken off their rack with both hands, carried, folded where there is no room and open on the boards of the Lip, hung back, or leapt with. The rules are plain (World/WingCarry, WingFlight, WingDay, WingKeeping); here the hands, the ground, the rock and the trees, the sea and the sky are asked, the machine that keeps the world decides who has which wing and tells the others, and whoever is caught in the nets is set back by the rack. Drawn by WingsDrawn, the white of a cloud by WingWhite.
public sealed class WingsInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.5f, TellsEvery = 5f, RockRound = 0.9f, RockFrom = 0.6f, TreeRound = 1.6f, FlapsEvery = 0.55f, Beyond = 40f;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public readonly WingKeeping keeping = new();
    public readonly WingCarry carry = new();
    public PlaceWings Place { get; private set; }

    readonly WingDay day = new();
    readonly OverTheEdge nets = new(0f);
    readonly RaycastHit[] hits = new RaycastHit[16];
    WingWhite white;
    PlaceMountain mountain;
    Vector2 middle;
    float half, nextLook, nextWeather, nextTold, nextFlap;
    bool pointed;
    int me;
    string arrived;
    Vector3 caught;

    public float Dark => nets.Dark;
    public bool Falls => nets.Falls;

    public void Begin(PlaceWings place, PlaceMountain of, Vector2 middle, float half, KitMesh[] shapes)
    {
        (Place, mountain, this.middle, this.half) = (place, of, middle, half);
        day.wall = Flat(transform.position) + place.wall;
        (day.intoWall, day.ground) = (place.intoWall, Ground);
        if (of != null) (day.mountain, day.reach) = (middle + of.off, of.reach);
        gameObject.AddComponent<WingsDrawn>().Begin(this, shapes);
        white = gameObject.AddComponent<WingWhite>();
        WingHeld.Text = () => keeping.Saved;
        WingHeld.Told += Arrives;
        WingHeld.Asked = Decides;
        WingHeld.Stands = Kept;
    }

    void OnDestroy()
    {
        WingHeld.Told -= Arrives;
        if (WingHeld.Asked == Decides) WingHeld.Reset();
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    void Arrives(string text) => arrived = text;

    Vector3 Kept(int who, Vector3 at)
    {
        int i = keeping.Of(who);
        return i >= 0 && keeping.wings[i].lies == WingLies.Aloft || who == Shared.Me && (WingHeld.Aloft || nets.Falls) ? transform.position + Place.stand : at;
    }

    static int Today => (int)System.Math.Floor(GameClock.World / GameDay.Seconds);

    float Storm => theSky.Here ? theSky.StormAt(middle) : 0f;

    void Decides(int who, WingHeld.Deed deed, int wing, Vector3 at, float yaw)
    {
        bool done = deed switch
        {
            WingHeld.Deed.Take => keeping.Take(wing, who, Storm),
            WingHeld.Deed.PutBack => keeping.PutBack(who),
            WingHeld.Deed.Leap => keeping.Leaps(who),
            WingHeld.Deed.ComeDown => keeping.ComesDown(who, (WingComesDown)wing, at, yaw, Today),
            _ => keeping.LaysDown(who, at, yaw, Today),
        };
        if (!done) return;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "WING {0} by {1} at {2:0.0} {3:0.0} {4:0.0}: {5}", deed, who, at.x, at.y, at.z, keeping.Text));
        Tells();
    }

    void Tells()
    {
        nextTold = GameClock.Next(TellsEvery);
        if (Shared.Together && Shared.Keeper) Shared.Send.WingsText(keeping.Text);
    }

    void Does(WingHeld.Deed deed, int wing, Vector3 at, float yaw)
    {
        if (Shared.Crew) Shared.Send.WingAsked((int)deed, wing, at, yaw);
        else Decides(Shared.Me, deed, wing, at, yaw);
    }

    void Update()
    {
        using var cost = Cost.Of("WingsInPlay.Update");
        if (Place == null) return;
        Reads();
        var s = LandCrew.Mine;
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        if (s == null) return;
        int mine = keeping.Of(Shared.Me);
        WingHeld.Carries = mine >= 0 && keeping.wings[mine].lies == WingLies.Carried && WingHeld.Mine == null;
        if (nets.Falls) Netted(s);
        else if (WingHeld.Mine != null) Flown(s);
        else Afoot(s);
        white.At(WingHeld.Aloft ? WingHeld.Mine.Within : 0f);
    }

    void Reads()
    {
        if (me != Shared.Me) keeping.Becomes(me, me = Shared.Me);
        if (WingHeld.Loaded != null)
        {
            keeping.Hears(WingHeld.Loaded);
            (WingHeld.Loaded, WingHeld.Mine) = (null, null);
            Tells();
        }
        if (arrived != null && Shared.Crew) keeping.Hears(arrived);
        arrived = null;
        if (!Shared.Keeper || !GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        bool any = keeping.Morning(Today);
        foreach (var w in keeping.wings) if (w.who != WingKeeping.Nobody && !Here(w.who)) any |= keeping.Goes(w.who);
        if (any || GameClock.Reached(nextTold)) Tells();
    }

    static bool Here(int who) => who == Shared.Me || Crews.Shared.Any(c => Crews.Alive(c) && c.IsSpawned && c.Who == who);

    void Afoot(ILandCrew s)
    {
        var feet = s.transform.position - transform.position;
        carry.Goes(GameClock.Step, feet.y < Place.low.y - PlaceWings.Town || Place.Opens(feet));
        bool both = WingCarry.BothClose(s.Down(0), s.Down(1), s.Closed(0), s.Closed(1));
        if (!WingHeld.Carries)
        {
            carry.Shuts();
            Reaches(s, both);
            return;
        }
        float under = Under(s.transform.position);
        if (s.Aboard || s.Swimming) Does(!s.Swimming && Ground(s.transform.position.x, s.transform.position.z) > theSea.Level ? WingHeld.Deed.LayDown : WingHeld.Deed.ComeDown, (int)WingComesDown.Plunged, s.transform.position, s.Yaw);
        else if (WingCarry.Leaps(true, false, false, under)) Leaps(s);
        else if (Strays(feet)) Does(WingHeld.Deed.PutBack, 0, default, 0f);
        else if (WingCarry.Asks(both, true, -1, Place.AtTheRack(feet)) is { } asks && (asks != WingHeld.Deed.LayDown || !Place.Allowed(feet))) Does(asks, 0, s.transform.position, s.Yaw);
    }

    bool Strays(Vector3 feet) => feet.y > Place.low.y - PlaceWings.Town && !Place.Allowed(feet);

    void Reaches(ILandCrew s, bool both)
    {
        if (s.Aboard || s.Carrying != 0 || s.Laden[0] || s.Laden[1] || Camera.main is not { } eye) return;
        int found = -1;
        float nearest = float.MaxValue;
        for (int i = 0; i < WingKeeping.Wings; i++)
        {
            var w = keeping.wings[i];
            if (w.lies != WingLies.Whole && (w.lies != WingLies.OnTheRack || WingKeeping.Lashed(Storm))) continue;
            var grip = Grip(i);
            float far = (grip - eye.transform.position).sqrMagnitude;
            if (far > nearest || !WingCarry.Reaches(eye.transform.position, eye.transform.forward, grip)) continue;
            (found, nearest) = (i, far);
        }
        if (found < 0) return;
        s.LooseAt = Grip(found);
        pointed = true;
        if (WingCarry.Asks(both, false, found, false) == WingHeld.Deed.Take) Does(WingHeld.Deed.Take, found, s.transform.position, s.Yaw);
    }

    Vector3 Grip(int i) => keeping.wings[i].lies == WingLies.Whole ? keeping.wings[i].at + Vector3.up * 0.6f : transform.position + Place.Peg(i) + Vector3.up * 0.1f;

    float Under(Vector3 feet)
    {
        int n = Physics.RaycastNonAlloc(feet + Vector3.up * 0.5f, Vector3.down, hits, WingCarry.RoomUnder + 1f, ~0, QueryTriggerInteraction.Ignore);
        float under = theSea.Here ? feet.y - theSea.Level : float.MaxValue;
        for (int i = 0; i < n; i++) under = Mathf.Min(under, hits[i].distance - 0.5f);
        return under;
    }

    void Leaps(ILandCrew s)
    {
        Weather();
        float faces = s.Yaw * Mathf.Deg2Rad, pace = Mathf.Clamp(Vector3.Dot(went, new Vector3(Mathf.Sin(faces), 0f, Mathf.Cos(faces))), 0f, ClothWing.RunMost);
        WingHeld.Mine = new WingFlight(s.transform.position, faces, pace, day.Air)
        {
            surface = Surface, water = (x, z) => Ground(x, z) < theSea.Level, trees = p => SolidTrunks.Near(p, TreeRound) > 0, rock = Rock, clear = WingDay.Sees(day.hour),
        };
        WingHeld.Carries = false;
        Does(WingHeld.Deed.Leap, 0, s.transform.position, s.Yaw);
    }

    Vector3 went, wasAt;

    void LateUpdate()
    {
        using var cost = Cost.Of("WingsInPlay.LateUpdate");
        if (LandCrew.Mine is not { } s || GameClock.Step <= 0f) return;
        went = Vector3.Lerp(went, (s.transform.position - wasAt) / GameClock.Step, 1f - Mathf.Exp(-GameClock.Step / 0.12f));
        wasAt = s.transform.position;
    }

    float Surface(float x, float z) => Mathf.Max(Ground(x, z), theSea.Here ? theSea.HeightAt(new Vector3(x, 0f, z)) : 0f);

    float Ground(float x, float z)
    {
        var p = new Vector2(x, z);
        var off = p - middle;
        if (Mathf.Abs(off.x) < half + Beyond && Mathf.Abs(off.y) < half + Beyond) return float.MinValue;
        float isles = Islands.Instance != null ? Islands.Instance.HeightAt(p) : -100f;
        return mountain != null && (off - mountain.off).magnitude < mountain.reach ? Mathf.Max(isles, mountain.high(off - mountain.off)) : isles;
    }

    bool Rock(Vector3 from, Vector3 to)
    {
        if (WingHeld.Mine is { Aloft: < RockFrom }) return false;
        var way = to - from;
        int n = Physics.SphereCastNonAlloc(from, RockRound, way.normalized, hits, way.magnitude, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++) if (hits[i].rigidbody == null) return true;
        return false;
    }

    void Weather()
    {
        var sea = theSea.Weather;
        (day.wind, day.sea) = (sea.windToward.normalized * sea.WindSpeed, theSea.Level);
        if (!theSky.Here) return;
        var here = theSky.WeatherAt(WingHeld.Mine != null ? Flat(WingHeld.Mine.At) : middle);
        (day.hour, day.floor, day.seed, day.humidity, day.overcast) = (theSky.Hour, theSky.CloudBase - theSea.Level, theSky.Seed, here.humidity, here.overcast);
        day.storm = theSky.StormAt(WingHeld.Mine != null ? Flat(WingHeld.Mine.At) : middle);
    }

    void Flown(ILandCrew s)
    {
        var w = WingHeld.Mine;
        if (GameClock.Reached(nextWeather))
        {
            nextWeather = GameClock.Next(LooksEvery);
            Weather();
            day.Into(w.air);
            w.clear = WingDay.Sees(day.hour);
        }
        float flutters = w.wing.Flutters;
        if (flutters > 0.15f && GameClock.Reached(nextFlap))
        {
            nextFlap = GameClock.Next(FlapsEvery);
            Sounds.Once("Sail: flap", w.At + Vector3.up, Mathf.Clamp01(flutters), 1.15f, 2f, 40f);
        }
        if (w.Flies) return;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "WING came down: {0} after {1:0} s at {2:0} {3:0.0} {4:0}", w.Ended, w.Aloft, w.Feet.x, w.Feet.y, w.Feet.z));
        WingHeld.Mine = null;
        Does(WingHeld.Deed.ComeDown, (int)w.Ended, w.Feet, w.wing.heading * Mathf.Rad2Deg);
        if (w.Ended != WingComesDown.InTheNets) return;
        caught = w.Feet;
        nets.Step(true, GameClock.FrameTookSeconds);
        s.Strand(caught, s.Yaw);
    }

    void Netted(ILandCrew s)
    {
        if (nets.Step(false, GameClock.FrameTookSeconds))
        {
            caught = default;
            s.Strand(transform.position + Place.stand, Place.Yaw);
            Debug.Log("WING out of the nets, set back by the rack");
        }
        else if (caught != default) s.Strand(caught, s.Yaw);
    }
}
