using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// What a hurried passage looks at round one boat (out of Hurrying, #1667, so that a crew parted in two boats has each looked after): the reasons she would stop it for (Why), how near land and other boats are and how fast she may go for them (TopFor), and what was seen last, so that a mast that breaks or water that comes aboard is told from what was there before.
public sealed class HurryBoat
{
    readonly ISky theSky;

    public HurryBoat(ISky sky) => theSky = sky;

    public float LandNear { get; private set; } = float.PositiveInfinity;
    public float LandAhead { get; private set; } = float.PositiveInfinity;
    public float BoatNear { get; private set; } = float.PositiveInfinity;

    Hurry.Why signsNear;
    Task<Hurry.Why> looking;
    float bilgeLeast = float.PositiveInfinity, nextLook, nextLand, nextDangers;
    readonly HurryWatch.Breaks breaks = new();
    static readonly List<IslandPlan> near = HurryWatch.Near;
    readonly HurryDangers dangers = new();

    public void Rests() => bilgeLeast = float.PositiveInfinity;

    public float TopWhileOneWaits(Boat boat, int waitingAshore)
    {
        TopFor(boat);
        return HurryAshore.TopFor(true, waitingAshore, LandNear, BoatNear, Speed(boat));
    }

    public Hurry.Why Why(Boat boat)
    {
        var sky = theSky;
        if (sky.Here && sky.GustComing > 0f) return Hurry.Why.Warning;
        if (Signs(boat) == Hurry.Why.Storm) return Hurry.Why.Storm;
        if (boat.Afloat.Aground || GameClock.Time - boat.Afloat.StruckAt < 2f) return Hurry.Why.Touched;
        if (Hurry.Tipped(Vector3.Angle(boat.transform.up, Vector3.up), boat.design.awash)) return Hurry.Why.Tipped;
        var bilge = boat.Bilge;
        if (bilge != null)
        {
            bilgeLeast = Mathf.Min(bilgeLeast, bilge.Water);
            if (bilge.Water - bilgeLeast > Hurry.WaterTroubles(bilge.Hold)) return Hurry.Why.Water;
        }
        if (Broke(boat)) return Hurry.Why.Breaking;
        if (boat.Gear.StoneSays.Adrift) return Hurry.Why.Adrift;
        var ahead = DangerAhead(boat);
        if (ahead != Hurry.Why.None) return ahead;
        if (Hurry.BoatClose(NearestBoat(boat))) return Hurry.Why.Boat;
        return Hurry.Why.None;
    }

    public float TopFor(Boat boat)
    {
        float speed = Speed(boat);
        Looks(boat, speed);
        return Hurry.TopFor(LandNear, BoatNear, speed);
    }

    void Looks(Boat boat, float speed)
    {
        if (!GameClock.Reached(nextLand)) return;
        nextLand = GameClock.Next(HurryWatch.LandEvery);
        var islands = GroundHere.Now;
        int seed = islands != null ? islands.Seed : 1;
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        float far = Hurry.OpenFrom(speed);
        IslandPlan.Near(seed, at, far + 600f, near);
        LandNear = near.Count == 0 ? float.PositiveInfinity : Hurry.LandNear(Highest, at, far);
        BoatNear = NearestBoat(boat);
        if (!SittingTogether.On) return;
        var heading = HurryWatch.Heading(boat.Body.linearVelocity, boat.transform.forward, out _);
        LandAhead = near.Count == 0 ? float.PositiveInfinity : SitTogether.LandAhead(Highest, at, heading);
    }

    public static float Speed(Boat boat) => HurryWatch.FlatSpeed(boat.Body.linearVelocity);

    public static float NearestBoat(Boat boat)
    {
        float nearest = float.PositiveInfinity;
        var root = boat.Root;
        var at = boat.transform.position;
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Root == root || b.Stowed || b.Afloat.TiedTo != null || b.Body == null || !b.isActiveAndEnabled) continue;
            if (HurryWatch.FlatSpeed(b.Body.linearVelocity) < HurryWatch.UnderWay) continue;
            var d = b.transform.position - at;
            nearest = Mathf.Min(nearest, new Vector2(d.x, d.z).magnitude);
        }
        return nearest;
    }

    bool Broke(Boat boat)
    {
        var root = boat.Root;
        int broken = 0, beams = 0;
        foreach (var b in root.Craft)
        {
            if (b.Rig.MastBroken) broken++;
            for (int m = 0; m < b.MastCount; m++) if (b.SailOf(m).SheetParted) broken++;
            beams += b.Lashing.Beams.Count;
        }
        return breaks.Broke(root, broken, beams);
    }

    public Hurry.Why Signs(Boat boat)
    {
        if (looking is { IsCompleted: true })
        {
            if (looking.IsFaulted) Debug.LogException(looking.Exception);
            else signsNear = looking.Result;
            looking = null;
        }
        if (looking != null || !GameClock.Reached(nextLook)) return signsNear;
        nextLook = GameClock.Next(HurryWatch.LooksEvery);
        var sky = theSky;
        var islands = GroundHere.Now;
        int seed = islands != null ? islands.Seed : 1;
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        double world = GameClock.World;
        var pace = Pace.Settings;
        float shift = sky.Here ? sky.HourShift : 0f;
        if (GameClock.Scripted) return signsNear = HurryWatch.Signs(seed, at, world, pace, shift);
        looking = LowWork.Run(() => HurryWatch.Signs(seed, at, world, pace, shift));
        return signsNear;
    }

    Hurry.Why DangerAhead(Boat boat)
    {
        var islands = GroundHere.Now;
        int seed = islands != null ? islands.Seed : 1;
        var heading = HurryWatch.Heading(boat.Body.linearVelocity, boat.transform.forward, out float speed);
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        IslandPlan.Near(seed, at, Hurry.Ahead(speed) + 600f, near);
        if (GameClock.Reached(nextDangers) || dangers.TurnedFrom(heading))
        {
            nextDangers = GameClock.Next(HurryWatch.LandEvery);
            dangers.Look(seed, at, heading, Hurry.Ahead(speed), GameClock.World);
        }
        return dangers.Ahead(near.Count == 0 ? null : Highest, at, heading, speed);
    }

    static float Highest(Vector2 at) => HurryWatch.Highest(at);
}
