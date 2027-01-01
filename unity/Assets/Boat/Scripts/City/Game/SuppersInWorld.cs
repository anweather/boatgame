using System.Collections.Generic;
using UnityEngine;

// A village's suppers in play (#595, with -city-clothes): from an hour before dusk the pot over its fire, the cloth with bread, jug and dish, or the long table are set out where the town's file has them (TownKept.suppers), the fire is lit, throws its light on the faces round it, dies down in the evening and hisses and smokes in the rain (SupperFire, SupperFlames), and whoever of the crew sits down with them is given a bowl (BowlGiven): it stands before them, is taken by closing a hand on it as a town's small goods are, and is set down by opening it. Nothing is made till somebody is near at that hour, and all of it is let go again. Every number is from the clock and the weather, the same for every player; which hand a bowl is in is sent with what else the hands do (IShared.BowlHand, FreeHands.BowlBits), and the others see it there. The things are drawn with what the town's people hold (TownDressed.Lies, #607), so a supper is no draw of its own.
public sealed class SuppersInWorld : MonoBehaviour
{
    const float Within = 70f, LitWithin = 45f, LooksEvery = 0.5f, Reach = 9f, Bright = 3.4f, LightHigh = 0.5f, HissEvery = 1.45f, BowlReach = 1.5f, BowlWithin = 16f, WindLeans = 0.12f, OnPalm = 0.012f;
    const int PoseBits = 3, Sitting = 2;
    static readonly Color firelight = new(1f, 0.56f, 0.22f);

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    sealed class Laid
    {
        public Supper supper;
        public HeldShape before, served;
        public Light light;
        public float nextHiss;
    }

    readonly List<Laid> laid = new();
    readonly SupperFlames flames = new();
    readonly BowlGiven bowls = new();
    SupperFood food;
    IReadOnlyList<Supper> suppers;
    TownDressed town;
    static readonly HeldShape bowl = PersonThings.Of(PersonThing.Bowl);
    float next;
    bool near, pointed;
    int hand = -1;
    Vector3? own;

    public static SuppersInWorld Begin(Transform town, TownKept kept)
    {
        if (!CityWardrobe.On || kept.suppers.Count == 0 || TownDress.Of(kept.key) is not { } city) return null;
        var s = new GameObject("The suppers").AddComponent<SuppersInWorld>();
        s.transform.SetParent(town, false);
        s.town = TownDressed.For(city, s, new List<FolkAsked>());
        (s.food, s.suppers) = (Resources.Load<TextAsset>(SupperFood.File) is { } told ? SupperFood.Of(told.text, city) : default, kept.suppers);
        return s;
    }

    float Hour(Vector3 at) => theSky.Here ? theSky.HourAt(GameClock.World, new Vector2(at.x, at.z)) : 12f;

    void Update()
    {
        using var cost = Cost.Of("SuppersInWorld.Update");
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position;
        float hour = Hour(transform.TransformPoint(suppers[0].at));
        if (GameClock.Reached(next))
        {
            next = GameClock.Next(LooksEvery);
            near = SupperFire.Shown(hour) && Any(eye);
            if (near && laid.Count == 0) Lay();
            if (!near && laid.Count > 0) Gone();
        }
        if (laid.Count == 0) return;
        double world = GameClock.World;
        var rain = RainWatch.Over(transform.TransformPoint(suppers[0].at));
        bool served = SupperFire.Served(hour);
        var burns = SupperFire.At(hour, world, rain);
        flames.Begin();
        EmberBook.Here.Begin(this, GameClock.Now);
        foreach (var one in laid) Shown(one, eye, served, burns, world);
        flames.Draw(gameObject.layer);
        Bowls(cam, hour, rain.At(world));
    }

    bool Any(Vector3 eye)
    {
        foreach (var s in suppers)
            if ((transform.TransformPoint(s.at) - eye).sqrMagnitude < Within * Within) return true;
        return false;
    }

    void Shown(Laid one, Vector3 eye, bool served, in SupperFire burns, double world)
    {
        var at = transform.TransformPoint(one.supper.at);
        float far = (at - eye).magnitude;
        if (one.light != null) one.light.enabled = far < LitWithin && burns.glow > 0.02f;
        if (far > Within) return;
        town.Lies(served ? one.served : one.before, at, transform.rotation * Quaternion.Euler(0f, one.supper.turn, 0f), far < LitWithin);
        if (one.supper.kind != SupperKind.Fire) return;
        EmberBook.Here.Say(this, at, burns.glow);
        var wind = theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(at) * WindLeans, 1f) : Vector3.zero;
        flames.Burn(at + Vector3.up * SupperThings.LogsHigh, burns, world, one.supper.number, new Vector2(wind.x, wind.z), eye);
        one.light.intensity = Bright * burns.glow * (0.9f + 0.1f * Mathf.PerlinNoise((float)(world % 3600.0) * 5f, one.supper.number));
        if (burns.hiss < 0.05f || !GameClock.Reached(one.nextHiss)) return;
        one.nextHiss = GameClock.Next(HissEvery);
        Sounds.Once("Fire: hiss", at, 0.5f * burns.hiss, 1f, 1.5f, 22f);
    }

    void Lay()
    {
        foreach (var s in suppers)
        {
            var one = new Laid { supper = s, before = SupperThings.Of((SupperLaid)(int)s.kind, food, s.number, false), served = SupperThings.Of((SupperLaid)(int)s.kind, food, s.number, true) };
            if (s.kind == SupperKind.Fire)
            {
                one.light = new GameObject("The supper fire's light").AddComponent<Light>();
                one.light.transform.SetParent(transform, false);
                one.light.transform.localPosition = s.at + Vector3.up * LightHigh;
                (one.light.type, one.light.color, one.light.range, one.light.shadows, one.light.intensity) = (LightType.Point, firelight, Reach, LightShadows.None, 0f);
            }
            laid.Add(one);
        }
    }

    void Bowls(Camera cam, float hour, bool rains)
    {
        int day = (int)TalkSettings.Default.Day(GameClock.World);
        bool eats = BowlGiven.Eats(hour, rains);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) Mates(c, eats, day);
        var me = Crews.Here as ILandCrew;
        if (pointed && me != null) me.LooseAt = null;
        pointed = false;
        if (me == null) return;
        own = Given(0, me.transform.position, me.Yaw, me.Sits && !me.Aboard, eats, day);
        if (hand >= 0)
        {
            if (own != null && me.Down(hand))
            {
                Drawn(me.Palm(hand, out var facing), Quaternion.LookRotation(facing, Vector3.up));
                return;
            }
            me.Laden[hand] = false;
            me.BowlHand = hand = -1;
        }
        if (own is not { } at) return;
        Drawn(at, Quaternion.identity);
        var to = at - cam.transform.position;
        if (me.LooseAt != null || to.magnitude > BowlReach || Vector3.Angle(cam.transform.forward, to) > BowlWithin) return;
        (me.LooseAt, pointed) = (at, true);
        for (int h = 0; h < 2 && hand < 0; h++)
            if (me.Closed(h) && !me.Laden[h] && !me.Holds(h)) (hand, me.BowlHand, me.Laden[h]) = (h, h, true);
    }

    void Mates(IShared c, bool eats, int day)
    {
        var given = Given(1000 + c.Who, c.Feet, c.LookYaw, (c.RestCode & PoseBits) == Sitting, eats, day);
        int held = c.BowlHand;
        if (held >= 0) Drawn(c.Palm(held, out var up) + up * OnPalm, Quaternion.identity);
        else if (given is { } stands) Drawn(stands, Quaternion.identity);
    }

    Vector3? Given(int who, Vector3 feet, float yaw, bool sits, bool eats, int day)
    {
        bool at = false;
        var local = transform.InverseTransformPoint(feet);
        foreach (var s in suppers) at |= BowlGiven.AtTheMeal(s, local);
        return bowls.Step(who, feet, yaw, sits, at, eats, day, GameClock.Step);
    }

    void Drawn(Vector3 at, Quaternion turn) => town.Lies(bowl, at, turn, false);

    void Gone()
    {
        foreach (var one in laid)
            if (one.light != null) Destroy(one.light.gameObject);
        laid.Clear();
        if (hand >= 0 && Crews.Here is ILandCrew me) (me.Laden[hand], me.BowlHand) = (false, -1);
        hand = -1;
    }

    void OnDestroy()
    {
        Gone();
        flames.Dispose();
        if (town != null) town.Leaves(this);
    }
}
