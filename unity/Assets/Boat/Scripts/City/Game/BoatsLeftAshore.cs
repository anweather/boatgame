using System;
using System.Collections.Generic;
using UnityEngine;

// A village's canoes on its beach when a great wave comes up it (SeaFlood): water high enough lifts one, carries it the way it runs, turned by whichever end floats first, in and then out again, and leaves it lying where it ends, stopped by a house or a tree; small surf does nothing. Then somebody of its own house who is awake walks down, takes the bow and pulls it back to its place, step by step (Pulled). Plain sums of the world's clock from the wave's first moment, so every machine has every canoe in the same place.
public interface IBeach
{
    float Ground(Vector2 p);
    float Offshore(Vector2 p);
    Vector2 Shoreward(Vector2 p);
    bool Free(Vector2 p);
}

public sealed class BoatLeftAshore
{
    public const float Draught = 0.18f, Step = 0.05f, Takes = 0.5f, EndsAt = 0.36f, Moved = 0.6f, Turned = 12f, Keel = 0.02f, Room = 0.9f, MostTurn = 45f, Broadside = 24f;

    public readonly string name;
    public readonly int house;
    public readonly float lng;
    public readonly Vector2 home;
    public readonly float homeTurn;

    public Vector2 At { get; private set; }
    public float Turn { get; private set; }
    public float Level { get; private set; } = float.NegativeInfinity;
    public bool Afloat { get; private set; }
    public float Went { get; private set; }
    Vector2 going;

    public BoatLeftAshore(string name, int house, Vector2 at, float turn, float lng)
    {
        this.name = name;
        this.house = house;
        this.lng = lng;
        home = At = at;
        homeTurn = Turn = turn;
    }

    public bool Astray => (At - home).magnitude > Moved || Mathf.Abs(Mathf.DeltaAngle(Turn, homeTurn)) > Turned;

    static Vector2 Way(float turn) => new(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));

    static float LevelAt(IBeach on, IReadOnlyList<SeaFlood> floods, Vector2 p, double world, out Vector2 flow)
    {
        float offshore = on.Offshore(p), most = 0f;
        flow = Vector2.zero;
        foreach (var f in floods)
        {
            float h = f.HeightAt(p, offshore, world);
            if (h <= most) continue;
            most = h;
            flow = f.FlowAt(p, offshore, on.Shoreward(p), world);
        }
        return most + SeaFlood.Under(offshore);
    }

    public void Float(IBeach on, IReadOnlyList<SeaFlood> floods, double world, float dt)
    {
        var way = Way(Turn);
        Vector2 bow = At + way * (lng * EndsAt), stern = At - way * (lng * EndsAt);
        float atBow = LevelAt(on, floods, bow, world, out var flowBow), atStern = LevelAt(on, floods, stern, world, out var flowStern);
        bool bowUp = atBow - on.Ground(bow) > Draught, sternUp = atStern - on.Ground(stern) > Draught;
        Level = Mathf.Max(atBow, atStern);
        Afloat = bowUp || sternUp;
        if (!Afloat)
        {
            going = Vector2.zero;
            return;
        }
        Vector2 b = bowUp ? flowBow : Vector2.zero, s = sternUp ? flowStern : Vector2.zero, to = (b + s) * 0.5f;
        going = Vector2.Lerp(going, to, 1f - Mathf.Exp(-dt / Takes));
        float spin = Vector2.Dot(new Vector2(way.y, -way.x), b - s) / (2f * EndsAt * lng) * Mathf.Rad2Deg;
        if (bowUp && sternUp) spin += Vector2.Dot(new Vector2(way.y, -way.x), to.normalized) * Vector2.Dot(way, to.normalized) * to.magnitude * Broadside;
        Turn = Mathf.Repeat(Turn + Mathf.Clamp(spin, -MostTurn, MostTurn) * dt, 360f);
        var next = At + going * dt;
        if (!Fits(on, next)) next = Fits(on, new Vector2(next.x, At.y)) ? new Vector2(next.x, At.y) : Fits(on, new Vector2(At.x, next.y)) ? new Vector2(At.x, next.y) : At;
        Went += (next - At).magnitude;
        At = next;
    }

    bool Fits(IBeach on, Vector2 p) => on.Free(p) || !on.Free(At);

    public void Stands(Vector2 at, float turn)
    {
        (At, Turn) = (at, turn);
        going = Vector2.zero;
        Afloat = false;
    }

    public void Home()
    {
        Stands(home, homeTurn);
        Level = float.NegativeInfinity;
    }

    public (Vector3 at, Quaternion turn) Pose(IBeach on, Vector2 at, float turn)
    {
        var way = Way(turn);
        Vector2 a = at + way * (lng * 0.4f), b = at - way * (lng * 0.4f);
        float bow = High(on, a), stern = High(on, b);
        return (new Vector3(at.x, (bow + stern) * 0.5f + Keel, at.y), Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(Mathf.Atan2(stern - bow, lng * 0.8f) * Mathf.Rad2Deg, 0f, 0f));
    }

    float High(IBeach on, Vector2 p) => Mathf.Max(on.Ground(p), Afloat ? Level - Draught : float.NegativeInfinity);

    public (Vector3 at, Quaternion turn) Now(IBeach on) => Pose(on, At, Turn);

    public (Vector3 at, Quaternion turn) AtHome(IBeach on)
    {
        bool was = Afloat;
        Afloat = false;
        var pose = Pose(on, home, homeTurn);
        Afloat = was;
        return pose;
    }
}

public sealed class BoatPull
{
    public const float Pace = 0.45f, Ahead = 0.85f, TurnsOver = 2.5f, Waits = 25f, Beat = 3f;

    public BoatLeftAshore boat;
    public LivePerson who;
    public Vector2 from;
    public float fromTurn, begins, ends;

    public Vector2 On(float t) => Vector2.Lerp(from, boat.home, Mathf.InverseLerp(begins, ends, t));

    public float TurnOn(float t)
    {
        float gone = (On(t) - from).magnitude, left = (boat.home - On(t)).magnitude;
        return Mathf.LerpAngle(Mathf.LerpAngle(fromTurn, Heading, Mathf.Clamp01(gone / TurnsOver)), boat.homeTurn, Mathf.Clamp01(1f - left / TurnsOver));
    }

    float Heading
    {
        get
        {
            var d = boat.home - from;
            float toward = d.sqrMagnitude > 0.01f ? Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg : boat.homeTurn;
            return Mathf.Abs(Mathf.DeltaAngle(toward, boat.homeTurn)) > 90f ? toward + 180f : toward;
        }
    }

    public Vector2 HandsAt(float metres)
    {
        var d = boat.home - from;
        var way = d.sqrMagnitude > 0.01f ? d.normalized : Vector2.up;
        return from + way * (metres + boat.lng * 0.5f + Ahead);
    }

    public float Metres => (boat.home - from).magnitude;
}

public sealed class BoatsLeftAshore : IRemembersTime
{
    readonly IBeach beach;
    readonly List<SeaFlood> floods = new();
    readonly List<BoatPull> pulls = new();
    double now = double.NaN, stilled;
    LiveVillage asked;

    public readonly List<BoatLeftAshore> boats = new();
    public IReadOnlyList<BoatPull> Pulls => pulls;
    public int Lifted { get; private set; }

    public BoatsLeftAshore(IBeach beach)
    {
        this.beach = beach;
        WentBack.Tells(this);
    }

    public void ClockWentBack(double was, double now)
    {
        floods.Clear();
        pulls.Clear();
        foreach (var b in boats) b.Home();
        (this.now, stilled) = (double.NaN, double.NegativeInfinity);
    }

    public bool Quiet => floods.Count == 0 && pulls.Count == 0 && !boats.Exists(b => b.Astray);

    public void Comes(SeaFlood flood)
    {
        if (floods.Exists(f => f.at == flood.at && f.peaks == flood.peaks)) return;
        floods.Add(flood);
        now = double.IsNaN(now) ? flood.Rises : Math.Min(now, flood.Rises);
    }

    public void Water(double world)
    {
        if (floods.Count == 0) return;
        while (now + BoatLeftAshore.Step <= world)
        {
            now += BoatLeftAshore.Step;
            foreach (var b in boats)
            {
                bool was = b.Afloat;
                if (Pulled(b)) continue;
                b.Float(beach, floods, now, BoatLeftAshore.Step);
                if (b.Afloat && !was) Lifted++;
            }
            if (AllOver()) break;
        }
        if (!AllOver()) return;
        floods.Clear();
        stilled = now;
        now = double.NaN;
    }

    bool AllOver()
    {
        foreach (var f in floods)
            if (!f.Over(now)) return false;
        return true;
    }

    bool Pulled(BoatLeftAshore b)
    {
        foreach (var p in pulls)
            if (p.boat == b) return true;
        return false;
    }

    bool PullsOne(LivePerson one)
    {
        foreach (var p in pulls)
            if (p.who == one) return true;
        return false;
    }

    public void Hands(LiveVillage village, float t, double world, Func<BoatLeftAshore, IReadOnlyList<int>> own)
    {
        if (village != asked)
        {
            asked = village;
            foreach (var p in pulls) p.boat.Stands(p.On(t < p.begins ? p.ends : t), p.TurnOn(t < p.begins ? p.ends : t));
            pulls.Clear();
        }
        for (int i = pulls.Count - 1; i >= 0; i--)
        {
            var p = pulls[i];
            if (t >= p.begins) p.boat.Stands(p.On(t), p.TurnOn(t));
            if (t < p.ends) continue;
            p.boat.Home();
            pulls.RemoveAt(i);
        }
        if (floods.Count > 0 || village == null || world < stilled + BoatPull.Waits) return;
        float from = (Mathf.Ceil(t / BoatPull.Beat) + 1f) * BoatPull.Beat;
        foreach (var b in boats)
        {
            if (!b.Astray || Pulled(b)) continue;
            foreach (int who in own(b))
            {
                var one = village.life.people[who];
                if (PullsOne(one)) continue;
                var pull = new BoatPull { boat = b, who = one, from = b.At, fromTurn = b.Turn };
                if (!CanoeHands.Pulls(village, one, from, pull)) continue;
                pulls.Add(pull);
                break;
            }
        }
    }
}
