using System.Collections.Generic;
using UnityEngine;

// One pitch of the lift in play, for a whole crew: the machine is CloudPeakLift, here is what hands do to it. The basket stands latched at an end until an open hand closes on its brake: then the bar shuts, and water runs into the barrel at the head, or out of it at the foot. No hand on the brake lets it run, as fast as the fan on the wheel allows; one hand slows it to an easy pace if one hand is strong enough; both hands of one rider stop it; what several riders hold adds up. Who comes in too fast breaks the barrel, and the landing's people put up another. With nobody in it the basket goes to whoever waits at its other end, quickly where nobody sees it, and stops over anybody who stands under it. The machine that decides steps it and tells it as numbers; the others go on between two tellings by its pace.
public struct BasketOne
{
    public int who, basket, hands;
    public Vector3 feet;
}

public enum BasketStage { Waits, Fills, Runs, Comes, Mends }

public sealed class BasketRide
{
    public const float Brisk = 7f, Pours = 110f, MendsFor = 40f, NearAnEnd = 45f, Fetches = 14f, FetchGently = 2.2f, FetchGathers = 1.2f, Unseen = 70f, Under = 3.4f, UnderOff = 2f, Eases = 0.25f, LongStep = 0.05f, WarnsAt = 110f, Snap = 12f, Catches = 0.35f;
    public const int Numbers = 8;

    public readonly PeakPitch pitch;
    public readonly CloudPeakLift lift;
    public BasketStage stage;
    public float since, felt;
    public int hands;
    public bool up;
    public CloudPeakLift.End ended = CloudPeakLift.End.Stands;
    bool stops, opened, parted;

    public BasketRide(PeakPitch pitch)
    {
        this.pitch = pitch;
        lift = pitch.Machine();
        up = true;
    }

    public bool AtFoot => lift.climbed <= 0f;
    public bool AtHead => lift.climbed >= lift.length;
    public bool Moves => stage is BasketStage.Runs or BasketStage.Comes;
    public bool Shut => stage is BasketStage.Fills or BasketStage.Runs or BasketStage.Comes;
    public float Left => up ? lift.length - lift.climbed : lift.climbed;
    public bool Warns => stage == BasketStage.Runs && Left < WarnsAt && Mathf.Abs(lift.pace) > lift.bumpsFrom;
    public Vector3 Basket => pitch.BasketAt(lift.climbed);
    public Vector3 Barrel => pitch.BarrelAt(lift.climbed);

    public float WaterForPace(int people, float pace)
    {
        var (kept, were) = (lift.water, lift.riders);
        (lift.riders, lift.water) = (people, 0f);
        for (int k = 0; k < 6; k++) lift.water = Mathf.Max(0f, lift.BasketSide - lift.barrel + (lift.Rubs + lift.fanDrag * pace * pace) / (CloudPeakLift.Gravity * lift.Steep));
        float asked = Mathf.Min(lift.water, lift.barrelHolds);
        (lift.water, lift.riders) = (kept, were);
        return asked;
    }

    void Turns(BasketStage to)
    {
        stage = to;
        since = 0f;
    }

    public void Step(float dt, int index, IReadOnlyList<BasketOne> crew)
    {
        int riders = 0;
        (hands, stops) = (0, false);
        foreach (var o in crew)
        {
            if (o.basket != index) continue;
            riders++;
            hands += o.hands;
            stops |= o.hands >= 2;
        }
        lift.riders = riders;
        since += dt;
        int n = Mathf.Max(1, Mathf.CeilToInt(dt / LongStep));
        for (int i = 0; i < n; i++) Goes(dt / n, crew);
    }

    void Goes(float dt, IReadOnlyList<BasketOne> crew)
    {
        switch (stage)
        {
            case BasketStage.Waits:
                lift.pace = 0f;
                opened |= hands == 0;
                if (lift.riders > 0 && hands > 0 && opened) Begins();
                else if (lift.riders == 0 && Wanted(crew)) Fetched(false);
                break;
            case BasketStage.Fills:
                if (lift.riders == 0) Latches(CloudPeakLift.End.Stands);
                else Pour(dt);
                break;
            case BasketStage.Runs:
                if (lift.riders == 0) Leaves(crew);
                else Runs(dt);
                break;
            case BasketStage.Comes:
                if (lift.riders > 0 && parted) Turns(BasketStage.Runs);
                else Comes(dt, crew);
                break;
            case BasketStage.Mends:
                if (since > MendsFor) Latches(CloudPeakLift.End.Stands);
                break;
        }
    }

    void Begins()
    {
        up = AtFoot;
        Turns(BasketStage.Fills);
    }

    void Pour(float dt)
    {
        float to = up ? WaterForPace(lift.riders, Brisk) : 0f;
        lift.water = Mathf.MoveTowards(lift.water, to, Pours * dt);
        if (Mathf.Abs(lift.water - to) < 0.01f) Turns(BasketStage.Runs);
    }

    public float Gripped()
    {
        if (hands == 0) return 0f;
        if (stops) return 1f;
        float most = lift.BrakeOf(hands);
        return Mathf.Clamp01(lift.GripFor(lift.easyPace, Eases) * lift.brakeTwoHands / most);
    }

    void Runs(float dt)
    {
        float before = lift.climbed;
        var end = lift.Step(Gripped(), hands, dt);
        if (lift.climbed != before) up = lift.climbed > before;
        if (end is CloudPeakLift.End.Running or CloudPeakLift.End.Stands) return;
        Latches(end);
        if (end == CloudPeakLift.End.StovesTheBarrel) Turns(BasketStage.Mends);
    }

    void Latches(CloudPeakLift.End end)
    {
        ended = end;
        lift.pace = 0f;
        lift.water = 0f;
        opened = hands == 0;
        Turns(BasketStage.Waits);
    }

    static float Off(Vector3 a, Vector3 b) => (a - b).magnitude;

    static bool Near(IReadOnlyList<BasketOne> crew, Vector3 at, float within)
    {
        foreach (var o in crew)
            if (Off(o.feet, at) < within) return true;
        return false;
    }

    public bool? askedAtFoot;

    bool Wanted(IReadOnlyList<BasketOne> crew)
    {
        bool here = Near(crew, Basket, NearAnEnd), there = Near(crew, AtFoot ? pitch.head : pitch.foot, NearAnEnd);
        if (here || !there && !(askedAtFoot is { } foot && foot != AtFoot)) return false;
        up = AtFoot;
        return true;
    }

    void Leaves(IReadOnlyList<BasketOne> crew)
    {
        up = !Near(crew, pitch.foot, NearAnEnd) && (Near(crew, pitch.head, NearAnEnd) || up);
        Fetched(true);
    }

    void Fetched(bool halfWay)
    {
        parted = halfWay;
        Turns(BasketStage.Comes);
    }

    bool SomebodyUnder(IReadOnlyList<BasketOne> crew)
    {
        foreach (var o in crew)
            if (new Vector2(o.feet.x - pitch.foot.x, o.feet.z - pitch.foot.z).magnitude < UnderOff && o.feet.y < Basket.y - 1f && o.feet.y > pitch.foot.y - 2f) return true;
        return false;
    }

    void Comes(float dt, IReadOnlyList<BasketOne> crew)
    {
        bool seen = Near(crew, Basket, Unseen), under = !up && lift.climbed < Under * 2f && SomebodyUnder(crew);
        float left = under ? Mathf.Max(0f, lift.climbed - Under) : Left, most = seen ? FetchGently * 2f : Fetches;
        float pace = Mathf.Min(most, Mathf.Sqrt(2f * FetchGathers * left) * 0.8f + (under ? 0f : 0.3f));
        lift.pace = Mathf.MoveTowards(lift.pace, up ? pace : -pace, FetchGathers * 2f * dt);
        lift.climbed = Mathf.Clamp(lift.climbed + lift.pace * dt, 0f, lift.length);
        if (up ? AtHead : AtFoot) Latches(CloudPeakLift.End.Lands);
    }

    public void Told(List<float> into) => into.AddRange(new[] { (float)stage, lift.climbed, lift.pace, lift.water, since, lift.riders, hands + (up ? 100 : 0) + (stops ? 1000 : 0), (float)ended });

    public void Hears(float[] t, int at)
    {
        stage = (BasketStage)Mathf.Clamp((int)t[at], 0, (int)BasketStage.Mends);
        float to = Mathf.Clamp(t[at + 1], 0f, lift.length);
        felt = Mathf.Abs(to - lift.climbed) > Snap || !Moves ? 0f : to - lift.climbed;
        if (felt == 0f) lift.climbed = to;
        (lift.pace, lift.water, since, lift.riders) = (t[at + 2], t[at + 3], t[at + 4], (int)t[at + 5]);
        int bits = (int)t[at + 6];
        (stops, up, hands) = (bits >= 1000, bits % 1000 >= 100, bits % 100);
        ended = (CloudPeakLift.End)(int)t[at + 7];
    }

    public void Follows(float dt)
    {
        since += dt;
        if (!Moves) return;
        float share = 1f - Mathf.Exp(-dt / Catches), eased = felt * share;
        felt -= eased;
        lift.climbed = Mathf.Clamp(lift.climbed + lift.pace * dt + eased, 0f, lift.length);
    }
}

public sealed class BasketRides
{
    public const int Format = 1;

    public readonly BasketRide[] all;

    public BasketRides(PeakPitch[] pitches = null)
    {
        pitches ??= PeakPitch.All;
        all = new BasketRide[pitches.Length];
        for (int i = 0; i < all.Length; i++) all[i] = new BasketRide(pitches[i]);
    }

    static Vector3 Landing(Vector2 middle, float high) => new(middle.x, PeakMountain.Sea + high, middle.y);

    static readonly Vector3[] landings = { Landing(PeakSeats.HarbourCorner + new Vector2(114f, 53.5f), 1.8f), Landing(PeakSeats.Low, PeakSeats.LowHigh), Landing(PeakSeats.High, PeakSeats.HighHigh), PeakHanging.Again };

    public Vector3? NearestLanding(Vector3 feet)
    {
        for (int i = 0; i < all.Length; i++)
            if (all[i].pitch.Rides(feet, all[i].lift.climbed) != null) return landings[all[i].lift.climbed * 2f > all[i].lift.length ? i + 1 : i];
        return null;
    }

    public int In(Vector3 feet)
    {
        for (int i = 0; i < all.Length; i++)
            if (all[i].pitch.Holds(all[i].lift.climbed, feet)) return i;
        return -1;
    }

    public void Step(float dt, IReadOnlyList<BasketOne> crew)
    {
        for (int i = 0; i < all.Length; i++) all[i].askedAtFoot = null;
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].stage != BasketStage.Runs || all[i].lift.riders == 0) continue;
            int next = all[i].up ? i + 1 : i - 1;
            if (next >= 0 && next < all.Length) all[next].askedAtFoot = all[i].up;
        }
        for (int i = 0; i < all.Length; i++) all[i].Step(dt, i, crew);
    }

    public void Follows(float dt)
    {
        foreach (var r in all) r.Follows(dt);
    }

    public bool Busy
    {
        get
        {
            foreach (var r in all)
                if (r.Shut) return true;
            return false;
        }
    }

    public float[] Told()
    {
        var t = new List<float> { Format };
        foreach (var r in all) r.Told(t);
        return t.ToArray();
    }

    public bool Hears(float[] t)
    {
        if (t == null || t.Length != 1 + all.Length * BasketRide.Numbers || (int)t[0] != Format) return false;
        foreach (float v in t)
            if (float.IsNaN(v) || float.IsInfinity(v)) return false;
        for (int i = 0; i < all.Length; i++) all[i].Hears(t, 1 + i * BasketRide.Numbers);
        return true;
    }
}
