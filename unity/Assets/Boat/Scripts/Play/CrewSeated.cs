using System.Collections.Generic;
using UnityEngine;

// The whole crew as one who hurries them sees it (#1667, -sit-together), on the host or alone: of each player whether their own machine says they ask for time to pass (SittingTogether, Net's rest code), where they are, and what their machine finds of the boats it runs (Voyage, VoyageWatch); a storm looked for where each of them sits; and SitTogether, which decides. Hurrying sets the pace it gives.
public sealed class CrewSeated
{
    public const float OnePlace = 500f, NoticesAdrift = 1000f;

    readonly SitTogether rule;
    readonly PassingTime passing;
    readonly ISky theSky;
    readonly List<Vector3> feet = new();
    readonly List<Vector2> places = new();
    bool stormSigns;
    System.Threading.Tasks.Task<bool> asking;
    Voyage voyage = Voyage.None;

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
        rule.Seats(players, Resting, voyage.underway ? 1 : 0, realSeconds);
        Why = rule.AtSea ? voyage.why : Hurry.Why.None;
        Top = rule.AtSea ? voyage.top : Hurry.Top;
        Boat = SittingTogether.Watched ?? me.boat;
        return rule.StepPassage(players, Resting, Why, rule.AtSea ? Ashore(false) : PassingTime.Why.None, voyage.landAhead, Top, realSeconds);
    }

    public void StepAshore(int players, bool adriftHeard)
    {
        var sky = theSky;
        double world = GameClock.World;
        float dt = GameClock.Step;
        double to = rule.StepAshore(players, Resting, InBed, voyage.underway ? 1 : 0, Ashore(adriftHeard), dt, float.NaN, world - dt, PassingTime.NextLight(world - dt, Pace.Settings, sky.NightShift, Sky.FirstDayWaiting));
        if (to > world) GameClock.MoveAhead(to - world);
    }

    PassingTime.Why Ashore(bool adriftHeard) =>
        adriftHeard || Adrift() ? PassingTime.Why.Adrift : StormComes() ? PassingTime.Why.Sign : GamePost.AnyPlaying ? PassingTime.Why.Playing : PassingTime.Why.None;

    void Musters(Sailor me)
    {
        feet.Clear();
        Resting = InBed = 0;
        voyage = SittingTogether.Voyage;
        Counts(SittingTogether.Asks, me.Pose, me.transform.position, me.boat);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && c is IMate mate)
            {
                Counts(SitWords.Asks(c.RestCode), Rest.PoseOf(c.RestCode), c.Feet, mate.OnBoat);
                voyage = Voyage.Both(voyage, Voyage.From(mate.VoyageTold));
            }
    }

    void Counts(bool asks, Rest.Pose pose, Vector3 at, Boat on)
    {
        feet.Add(at);
        if (asks) Resting++;
        if (asks && on == null && Sailor.InBed(at, pose)) InBed++;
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
            asking = null;
            if (!passing.Held) stormSigns = false;
            return stormSigns;
        }
        if (asking is { IsCompleted: true })
        {
            if (asking.IsFaulted) Debug.LogException(asking.Exception);
            else stormSigns = asking.Result;
            asking = null;
        }
        double world = GameClock.World;
        if (!PassingTime.LooksNow(world - GameClock.Step, world)) return stormSigns;
        places.Clear();
        foreach (var f in feet)
        {
            var at = new Vector2(f.x, f.z);
            if (!places.Exists(p => World.Distance(p, at) < OnePlace)) places.Add(at);
        }
        int seed = GroundHere.Seed;
        if (asking is { IsCompleted: false }) return stormSigns;
        var (asks, pace, shift) = (places.ToArray(), Pace.Settings, theSky.Here ? theSky.HourShift : 0f);
        asking = LowWork.Run(() => System.Array.Exists(asks, p => PassingTime.StormSigns(seed, p, world, pace, shift)));
        return stormSigns;
    }
}
