using System.Collections.Generic;
using UnityEngine;

// The whole crew as one who hurries them sees it (#1667, -sit-together), on the host or alone: of each player whether their own machine says they ask for time to pass (SittingTogether, Net's rest code), where they are and on which boat; each boat of theirs under way looked after by a HurryBoat of its own, a storm looked for where each of them sits; and SitTogether, which decides. Hurrying sets the pace it gives.
public sealed class CrewSeated
{
    public const float OnePlace = 500f, NoticesAdrift = 1000f;

    readonly SitTogether rule;
    readonly PassingTime passing;
    readonly ISky theSky;
    readonly Dictionary<Boat, HurryBoat> looks = new();
    readonly List<Boat> boats = new(), gone = new();
    readonly List<Vector3> feet = new();
    readonly List<Vector2> places = new();
    bool stormSigns;
    int underway, ashore;

    public Hurry.Why Why { get; private set; }
    public float Top { get; private set; } = Hurry.Top;
    public Boat Boat { get; private set; }
    public int Resting { get; private set; }
    public int InBed { get; private set; }

    public CrewSeated(Hurry hurry, PassingTime passing, ISky sky)
    {
        rule = new SitTogether(hurry, passing);
        this.passing = passing;
        theSky = sky;
    }

    public bool Step(Sailor me, int players, float realSeconds)
    {
        Musters(me);
        rule.Seats(players, Resting, underway, realSeconds);
        Why = Hurry.Why.None;
        Top = Hurry.OpenSea;
        float landAhead = float.PositiveInfinity;
        if (rule.Passage)
            foreach (var b in boats)
            {
                var l = LooksOf(b);
                var why = l.Why(b);
                if (Hurry.StopsFor(why) && !Hurry.StopsFor(Why)) (Why, Boat) = (why, b);
                Top = Mathf.Min(Top, l.TopWhileOneWaits(b, ashore));
                landAhead = Mathf.Min(landAhead, l.LandAhead);
            }
        else
        {
            Top = Hurry.Top;
            foreach (var l in looks.Values) l.Rests();
        }
        return rule.StepPassage(players, Resting, Why, rule.Passage ? Ashore(false) : PassingTime.Why.None, landAhead, Top, realSeconds);
    }

    public void StepAshore(int players, bool adriftHeard)
    {
        var sky = theSky;
        float shift = sky.Here ? sky.HourShift : 0f;
        double world = GameClock.World;
        float dt = GameClock.Step;
        double to = rule.StepAshore(players, Resting, InBed, underway, Ashore(adriftHeard), dt, float.NaN, world - dt, PassingTime.NextLight(world - dt, Pace.Settings, shift));
        if (to > world) GameClock.MoveAhead(to - world);
    }

    PassingTime.Why Ashore(bool adriftHeard) =>
        adriftHeard || Adrift() ? PassingTime.Why.Adrift : StormComes() ? PassingTime.Why.Sign : GamePost.AnyPlaying ? PassingTime.Why.Playing : PassingTime.Why.None;

    void Musters(Sailor me)
    {
        boats.Clear();
        feet.Clear();
        Resting = InBed = underway = ashore = 0;
        Boat = me.boat;
        Counts(SittingTogether.Asks, me.Pose, me.transform.position, me.boat);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && c is IMate mate) Counts(SitWords.Asks(c.RestCode), Rest.PoseOf(c.RestCode), c.Feet, mate.OnBoat);
        gone.Clear();
        foreach (var b in looks.Keys)
            if (b == null || !boats.Contains(b)) gone.Add(b);
        foreach (var b in gone) looks.Remove(b);
        underway = boats.Count;
        if (underway > 0 && (Boat == null || !boats.Contains(Boat.Root))) Boat = boats[0];
    }

    void Counts(bool asks, Rest.Pose pose, Vector3 at, Boat on)
    {
        feet.Add(at);
        if (asks) Resting++;
        if (asks && on == null && Sailor.InBed(at, pose)) InBed++;
        if (on == null || !SitTogether.UnderWay(on.Afloat.TiedTo != null, on.Afloat.Aground && !rule.Passage, on.Anchor != null && on.Anchor.Holding, HurryBoat.Speed(on))) ashore++;
        else if (!boats.Contains(on.Root)) boats.Add(on.Root);
    }

    HurryBoat LooksOf(Boat b)
    {
        if (!looks.TryGetValue(b, out var l)) looks[b] = l = new HurryBoat(theSky);
        return l;
    }

    bool Adrift()
    {
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || !b.Gear.StoneSays.Adrift) continue;
            foreach (var f in feet)
                if (World.Distance(new Vector2(f.x, f.z), new Vector2(b.transform.position.x, b.transform.position.z)) < NoticesAdrift) return true;
        }
        return false;
    }

    bool StormComes()
    {
        if (!rule.Runs)
        {
            if (!passing.Held) stormSigns = false;
            return stormSigns;
        }
        double world = GameClock.World;
        if (!PassingTime.LooksNow(world - GameClock.Step, world)) return stormSigns;
        places.Clear();
        foreach (var f in feet)
        {
            var at = new Vector2(f.x, f.z);
            if (!places.Exists(p => World.Distance(p, at) < OnePlace)) places.Add(at);
        }
        int seed = Islands.Instance != null ? Islands.Instance.seed : 1;
        stormSigns = places.Exists(p => PassingTime.StormSigns(seed, p, world, Pace.Settings, theSky.Here ? theSky.HourShift : 0f));
        return stormSigns;
    }
}
