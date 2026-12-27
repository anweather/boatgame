using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The village's people carried over the sea (#1627, S07; #1631), as one text for the save and for a friend's machine: of each of the twenty-four whether they wait at the old village, are on their way aboard, sit in the ship, are on their way ashore, stand on its sand or have been handed to the new home (HandsOver: when nobody who came is left aboard; Handed says once which households), and since when; whether they live by day, by night or below; who has the fire's pot; what was last pointed at; and the way they go ashore. One machine decides (Step, told what is seen, CarrySeen) and every machine makes the same people of the same text (AboardAlive). A raised hand brings a household: each is given a moment to be at the gangway that nobody else has, so two households called at once go up it one behind the other. Whoever has not been asked waits.
public enum CarriedAt { Ashore, Boarding, Aboard, Landing, Landed, Home }

public struct CarriedOne
{
    public CarriedAt where;
    public double at, gate;
}

public struct LandedBy
{
    public bool there;
    public int side;
    public Vector2 shore, inland, foot, bow;
}

public struct CarrySeen
{
    public double world;
    public float hour;
    public int day, gangway, singers;
    public bool heavy, lively, newHome;
    public Vector2 foot, bow;
    public LandedBy land;
    public List<int> raisedTo;
    public Vector2? sighted;
    public PotSeen pot;
    public System.Func<int, float> toTheGangway, toTheirPlace, toTheSide, toTheShore, toTheBeach;
}

public sealed class PeopleCarried
{
    public const string First = "aboard1";
    public const float GetsUp = 1.4f, PicksUp = 2.2f, Follows = 0.7f, GangwayApart = 1.5f, PairApart = 0.8f, UpTheGangway = 3.6f, LadderApart = 4.6f, DownTheSide = 5.5f, WeatherStays = 40f, HeavyFor = 6f, NightFrom = 20.6f, DayFrom = 5.9f, WatchHours = 3f, SightEvery = 90f, Settles = 1.4f, RunsBack = 2.3f, FetchShare = 0.72f, FetchTakes = 2.6f, Moves = 0.9f, MovesApart = 1.5f, Passing = 3f, ShoreStays = 1200f;

    public readonly CarriedOne[] people = new CarriedOne[CarryPlan.People];
    public bool begun, lively;
    public int singers, sailedOn = -1, fire = CarryPlan.BringsTheFire, fireFrom = -1;
    public DeckHours now, was;
    public double gathered = -1e6, fireAt = -1e6, sightAt = -1e6;
    public Vector2 sight;
    public LandedBy land;
    public PotAboard pot = EmberPot.On ? new PotAboard() : null;

    public int Handed { get; private set; }

    double heavySince = double.PositiveInfinity, calmSince;

    static string Fine(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);

    static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public string Text() => TextAlone() + (begun && pot != null ? PotPart + pot.Text : "");

    const string PotPart = ";pot:";

    public bool Bears(int who) => fire == who && pot is not { embers: { Out: true } };

    public string TextAlone()
    {
        if (!begun) return "";
        var each = new string[people.Length];
        for (int i = 0; i < each.Length; i++) each[i] = people[i].where is not (CarriedAt.Ashore or CarriedAt.Aboard) ? $"{(int)people[i].where}:{N(people[i].at)}:{N(people[i].gate)}" : ((int)people[i].where).ToString();
        return string.Join(";", First, string.Join(",", each), $"{(int)now},{(int)was},{N(gathered)},{(lively ? 1 : 0)},{sailedOn}", $"{fire},{fireFrom},{N(fireAt)}", $"{N(sight.x)},{N(sight.y)},{N(sightAt)}", land.there ? $"{land.side},{N(land.shore.x)},{N(land.shore.y)},{Fine(land.inland.x)},{Fine(land.inland.y)},{N(land.foot.x)},{N(land.foot.y)},{N(land.bow.x)},{N(land.bow.y)}" : "") + (singers > 0 ? ";" + singers : "");
    }

    public static bool TryRead(string text, out PeopleCarried read)
    {
        read = new PeopleCarried();
        if (string.IsNullOrEmpty(text)) return true;
        int potAt = text.IndexOf(PotPart, System.StringComparison.Ordinal);
        PotAboard carried = null;
        if (potAt >= 0)
        {
            if (!PotAboard.TryRead(text.Substring(potAt + PotPart.Length), out carried)) return false;
            text = text.Substring(0, potAt);
        }
        var parts = text.Split(';');
        var fresh = new PeopleCarried { begun = true };
        bool good = parts.Length is 6 or 7 && parts[0] == First;
        double D(string s)
        {
            good &= double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && !double.IsNaN(v) && !double.IsInfinity(v);
            return v;
        }
        int I(string s, int from, int to)
        {
            good &= int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) && v >= from && v <= to;
            return Mathf.Clamp(v, from, to);
        }
        if (!good) return false;
        var each = parts[1].Split(',');
        string[] days = parts[2].Split(','), pot = parts[3].Split(','), seen = parts[4].Split(','), way = parts[5].Split(',');
        if (each.Length != CarryPlan.People || days.Length != 5 || pot.Length != 3 || seen.Length != 3 || way.Length is not (5 or 9) && parts[5].Length > 0) return false;
        for (int i = 0; i < each.Length; i++)
        {
            var o = each[i].Split(':');
            fresh.people[i].where = (CarriedAt)I(o[0], 0, 5);
            if (o.Length == 3) (fresh.people[i].at, fresh.people[i].gate) = (D(o[1]), D(o[2]));
            else good &= o.Length == 1;
        }
        (fresh.now, fresh.was, fresh.gathered, fresh.lively, fresh.sailedOn) = ((DeckHours)I(days[0], 0, 2), (DeckHours)I(days[1], 0, 2), D(days[2]), I(days[3], 0, 1) == 1, I(days[4], -1, int.MaxValue));
        (fresh.fire, fresh.fireFrom, fresh.fireAt) = (I(pot[0], carried != null ? -1 : 0, CarryPlan.People - 1), I(pot[1], -1, CarryPlan.People - 1), D(pot[2]));
        (fresh.sight, fresh.sightAt) = (new Vector2((float)D(seen[0]), (float)D(seen[1])), D(seen[2]));
        if (parts[5].Length > 0) fresh.land = new LandedBy { there = true, side = I(way[0], -1, 1), shore = new Vector2((float)D(way[1]), (float)D(way[2])), inland = new Vector2((float)D(way[3]), (float)D(way[4])), foot = way.Length == 9 ? new Vector2((float)D(way[5]), (float)D(way[6])) : default, bow = way.Length == 9 ? new Vector2((float)D(way[7]), (float)D(way[8])) : default };
        if (parts.Length == 7) fresh.singers = I(parts[6], 1, CarryPlan.Singers);
        if (!good) return false;
        if (carried != null || EmberPot.On) fresh.pot = carried ?? new PotAboard();
        else fresh.fire = Mathf.Max(0, fresh.fire);
        read = fresh;
        return true;
    }

    public int Count(CarriedAt where)
    {
        int n = 0;
        foreach (var p in people) n += p.where == where ? 1 : 0;
        return n;
    }

    public CarriedOne Of(int who)
    {
        if (!CarryPlan.Guest(who)) return people[who];
        var with = people[CarryPlan.Sings];
        int k = who - CarryPlan.People + 1;
        float apart = with.where == CarriedAt.Boarding ? GangwayApart * k : with.where == CarriedAt.Home ? 0f : LadderApart * k;
        return new CarriedOne { where = with.where, at = with.where is CarriedAt.Landed or CarriedAt.Home ? with.at + LadderApart * k : with.at, gate = with.gate + apart };
    }

    public bool Comes(int who) => who < CarryPlan.People + singers;

    float Tail(int who, CarriedAt where) => who == CarryPlan.Sings ? singers * (where == CarriedAt.Boarding ? GangwayApart : LadderApart) : 0f;

    const float GuestsSettle = 14f;

    public bool InTheShip(int i) => i >= 0 && people[i].where == CarriedAt.Aboard;

    public bool Settled(double world) => world > gathered + MovesTake;

    public const float MovesTake = CarryPlan.Everybody * MovesApart + 44f;

    public static float Pace(int who)
    {
        foreach (var (giver, old) in CarryPlan.Arms)
            if (who == giver || who == old) return 0.68f;
        return CarryPlan.AgeOf(who) == AgeBand.Old ? 0.75f : CarryPlan.HouseholdOf(who) == CarryPlan.HouseholdOf(CarryPlan.OldOne) ? 0.95f : 1.05f;
    }

    static bool Pair(int a, int b)
    {
        foreach (var (giver, old) in CarryPlan.Arms)
            if (a == giver && b == old || a == old && b == giver) return true;
        return (a, b) == CarryPlan.PotBetween || (b, a) == CarryPlan.PotBetween;
    }

    public static int Leads(int who)
    {
        foreach (var (giver, old) in CarryPlan.Arms)
            if (who == giver) return old;
        return who == CarryPlan.PotBetween.left ? CarryPlan.PotBetween.right : -1;
    }

    static double Fetches(int who, float metres) => who == CarryPlan.ForgetsSomething ? 2.0 * FetchShare * metres / RunsBack + FetchTakes : 0.0;

    static int Follower(int who)
    {
        for (int k = 0; k < CarryPlan.People; k++)
            if (Leads(k) == who) return k;
        return -1;
    }

    double Slot(int who, double from, float apart, CarriedAt where)
    {
        for (int tries = 0; tries < 400; tries++)
        {
            double pushed = from;
            for (int k = 0; k < people.Length; k++)
            {
                if (k == who || people[k].where != where) continue;
                double room = Pair(who, k) && where == CarriedAt.Boarding ? PairApart : apart;
                if (people[k].gate + Tail(k, where) - pushed > 1e-3 - room && pushed + Tail(who, where) - people[k].gate > 1e-3 - room) pushed = people[k].gate + Tail(k, where) + room;
                if (where == CarriedAt.Boarding && Follower(who) >= 0 && !Pair(who, k) && System.Math.Abs(people[k].gate - pushed - PairApart) < room - 1e-3) pushed = people[k].gate + room;
            }
            if (pushed == from) return from;
            from = pushed;
        }
        return from;
    }

    void Asked(int household, CarrySeen s)
    {
        var order = new List<int>(CarryPlan.Households[household]);
        order.RemoveAll(i => people[i].where != CarriedAt.Ashore);
        if (s.toTheBeach != null && order.Exists(i => s.world < people[i].at + s.toTheBeach(i) / Pace(i))) return;
        order.Sort((a, b) => Order(a) != Order(b) ? Order(a).CompareTo(Order(b)) : a.CompareTo(b));
        foreach (int i in order.ToArray())
        {
            int lead = Leads(i);
            if (lead < 0 || !order.Contains(lead)) continue;
            order.Remove(i);
            order.Insert(order.IndexOf(lead) + 1, i);
        }
        int n = 0;
        foreach (int i in order)
        {
            float metres = s.toTheGangway(i);
            double natural = s.world + GetsUp + PicksUp + n++ * Follows + metres / Pace(i) + Fetches(i, metres);
            int lead = Leads(i);
            if (lead >= 0 && people[lead].where == CarriedAt.Boarding && people[lead].at == s.world) natural = people[lead].gate + PairApart;
            double gate = Slot(i, natural, GangwayApart, CarriedAt.Boarding);
            people[i] = new CarriedOne { where = CarriedAt.Boarding, at = s.world, gate = gate };
        }
    }

    float Waits(int who, CarriedAt where) => who == CarryPlan.Sings && singers > 0 ? Tail(who, where) + GuestsSettle : 0f;

    static int Order(int who) => who == CarryPlan.BringsTheFire ? 0 : who == CarryPlan.ForgetsSomething ? 2 : 1;

    public double AboardAt(int who, CarrySeen s) => people[who].gate + UpTheGangway + s.toTheirPlace(who) / Moves + Settles;

    public double AshoreAt(int who, CarrySeen s) => people[who].gate + DownTheSide + s.toTheShore(who) + Settles;

    void Lands(int household, CarrySeen s)
    {
        if (fire == CarryPlan.BringsTheFire || InTheShip(fire))
        {
            if (fire != CarryPlan.BringsTheFire && InTheShip(CarryPlan.BringsTheFire)) Pass(CarryPlan.BringsTheFire, s.world);
            int first = CarryPlan.HouseholdOf(CarryPlan.BringsTheFire);
            if (household != first && InTheShip(CarryPlan.BringsTheFire)) Lands(first, s);
        }
        var order = new List<int>(CarryPlan.Households[household]);
        order.RemoveAll(i => !InTheShip(i));
        order.Sort((a, b) => Landing(a) != Landing(b) ? Landing(a).CompareTo(Landing(b)) : a.CompareTo(b));
        int n = 0;
        foreach (int i in order)
        {
            double begins = s.world + (System.Math.Max(0.0, fireAt + Passing - s.world));
            double natural = begins + GetsUp + PicksUp + n++ * Follows + s.toTheSide(i) / Moves;
            double gate = i == CarryPlan.OldOne && people[CarryPlan.GivesTheArm].where == CarriedAt.Landing ? people[CarryPlan.GivesTheArm].gate : Slot(i, natural, LadderApart, CarriedAt.Landing);
            people[i] = new CarriedOne { where = CarriedAt.Landing, at = s.world, gate = gate };
        }
    }

    static int Landing(int who) => who == CarryPlan.BringsTheFire ? 0 : who == CarryPlan.GivesTheArm ? 1 : who == CarryPlan.OldOne ? 2 : 3;

    public void WithoutThePot()
    {
        pot = null;
        if (fire < 0) fire = CarryPlan.BringsTheFire;
    }

    public void PotTo(int to, double world) => Pass(to, world);

    void Pass(int to, double world) => (fireFrom, fire, fireAt) = (fire, to, world);

    public bool Step(CarrySeen s)
    {
        if (!begun) return false;
        string before = Text();
        Handed = 0;
        if (people[CarryPlan.Sings].where == CarriedAt.Ashore) singers = s.singers;
        if (s.gangway != 0 && s.raisedTo != null)
            foreach (int who in s.raisedTo)
                if (who >= 0 && people[who].where == CarriedAt.Ashore) Asked(CarryPlan.HouseholdOf(who), s);
        for (int i = 0; i < people.Length; i++)
        {
            if (people[i].where == CarriedAt.Boarding)
            {
                if (s.gangway == 0 && s.world < people[i].gate + UpTheGangway * 0.5f) people[i] = default;
                else if (s.world >= AboardAt(i, s) + Waits(i, CarriedAt.Boarding)) people[i] = new CarriedOne { where = CarriedAt.Aboard };
            }
            else if (people[i].where == CarriedAt.Landing && s.world >= AshoreAt(i, s) + Waits(i, CarriedAt.Landing)) people[i] = new CarriedOne { where = CarriedAt.Landed, at = AshoreAt(i, s) - Settles, gate = people[i].gate };
        }
        if (sailedOn < 0 && s.gangway == 0 && Count(CarriedAt.Aboard) > 0) sailedOn = s.day;
        if (Count(CarriedAt.Landing) == 0) Land(s);
        if (land.there && s.land.there && s.raisedTo != null)
            foreach (int who in s.raisedTo)
                if (who >= 0 && InTheShip(who) && Settled(s.world)) Lands(CarryPlan.HouseholdOf(who), s);
        Weather(s);
        Fire(s);
        if (pot != null && s.pot != null) pot.Step(this, s.pot);
        if (s.sighted is { } at && s.world > sightAt + SightEvery && now == DeckHours.Day && Settled(s.world) && Count(CarriedAt.Aboard) > 0) (sight, sightAt) = (at, s.world);
        HandsOver(s);
        Rounded();
        return Text() != before;
    }

    void Land(CarrySeen s)
    {
        var by = s.land;
        double last = double.NegativeInfinity;
        foreach (var p in people)
            if (p.where == CarriedAt.Home) last = System.Math.Max(last, p.gate);
        if (Count(CarriedAt.Landed) == 0 && s.world > last + ShoreStays) land = by;
        else if (by.there) land.side = by.side;
    }

    void HandsOver(CarrySeen s)
    {
        if (!s.newHome || Count(CarriedAt.Landed) == 0 || Count(CarriedAt.Boarding) + Count(CarriedAt.Aboard) + Count(CarriedAt.Landing) > 0) return;
        (land.foot, land.bow) = (s.foot, s.bow);
        for (int i = 0; i < people.Length; i++)
        {
            if (people[i].where != CarriedAt.Landed) continue;
            people[i].where = CarriedAt.Home;
            people[i].gate = System.Math.Floor(s.world * 100.0) / 100.0;
            Handed |= 1 << HomeCast.All[i].hut;
        }
    }

    void Rounded()
    {
        static double R(double v) => System.Math.Round(v, 2);
        for (int i = 0; i < people.Length; i++) (people[i].at, people[i].gate) = (R(people[i].at), R(people[i].gate));
        static Vector2 At(Vector2 v, int digits) => new((float)System.Math.Round((double)v.x, digits), (float)System.Math.Round((double)v.y, digits));
        (land.shore, land.inland, land.foot, land.bow) = (At(land.shore, 2), At(land.inland, 4), At(land.foot, 2), At(land.bow, 2));
        (gathered, fireAt, sightAt) = (R(gathered), R(fireAt), R(sightAt));
    }

    void Weather(CarrySeen s)
    {
        if (!s.heavy) heavySince = double.PositiveInfinity;
        else if (double.IsPositiveInfinity(heavySince)) heavySince = s.world;
        if (s.heavy) calmSince = s.world;
        lively = s.lively;
        bool below = now == DeckHours.Below ? s.world < calmSince + WeatherStays : s.world >= heavySince + HeavyFor;
        var wants = below ? DeckHours.Below : s.hour >= NightFrom || s.hour < DayFrom ? DeckHours.Night : DeckHours.Day;
        if (wants == now) return;
        if (Count(CarriedAt.Boarding) + Count(CarriedAt.Aboard) + Count(CarriedAt.Landing) == 0)
        {
            (was, now, gathered) = (wants, wants, s.world - MovesTake - 1.0);
            return;
        }
        if (!Settled(s.world) || Count(CarriedAt.Boarding) + Count(CarriedAt.Landing) > 0 && !below) return;
        (was, now, gathered) = (now, wants, s.world);
    }

    void Fire(CarrySeen s)
    {
        if (s.world < fireAt + Passing + 4.0 || !Settled(s.world)) return;
        int next = CarryPlan.FireKeepers[(int)(s.hour / WatchHours) % CarryPlan.FireKeepers.Length];
        if (next == fire || !InTheShip(next) || !InTheShip(fire) || Count(CarriedAt.Landing) > 0) return;
        if (pot != null && s.pot != null && pot.Offers(this, s.world, s.pot.crew)) return;
        if (Beside(fire, next)) Pass(next, s.world);
        else if (InTheShip(CarryPlan.BringsTheFire)) Pass(CarryPlan.BringsTheFire, s.world);
    }

    public bool Beside(int a, int b) => (CarryPlan.SeatOf(a, now).at - CarryPlan.SeatOf(b, now).at).magnitude < 1f;

    public void BeginsAgain() => (heavySince, calmSince) = (double.PositiveInfinity, 0.0);

    public void GoDown(double world, int guests)
    {
        AllOf(CarriedAt.Ashore, world);
        if (pot != null) pot = new PotAboard();
        singers = guests;
        double at = System.Math.Floor(world * 100.0) / 100.0;
        for (int i = 0; i < people.Length; i++) people[i].at = at;
        BeginsAgain();
    }

    public double WentDownAt => begun ? people[CarryPlan.Sings].at : double.NegativeInfinity;

    public void AllOf(CarriedAt where, double world)
    {
        begun = true;
        for (int i = 0; i < people.Length; i++) people[i] = new CarriedOne { where = where, at = world - 600.0, gate = world - 600.0 };
    }
}
