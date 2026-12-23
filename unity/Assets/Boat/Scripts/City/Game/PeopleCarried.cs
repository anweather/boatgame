using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The village's people carried over the sea (#1627, S07; #1631), as one text for the save and for a friend's machine: of each of the twenty-four whether they wait at the old village, are on their way aboard, sit in the ship, are on their way ashore, are on the new shore, go up to the camp or are home there, and since when; whether they live by day, by night or below; who has the fire's pot; what was last pointed at; and the way they go ashore. One machine decides (Step, told what is seen, CarrySeen) and every machine makes the same people of the same text (AboardAlive). A raised hand brings a household: each is given a moment to be at the gangway that nobody else has, so two households called at once go up it one behind the other. Whoever has not been asked waits.
public enum CarriedAt { Ashore, Boarding, Aboard, Landing, Landed, GoingUp, Home }

public struct CarriedOne
{
    public CarriedAt where;
    public double at, gate;
}

public struct LandedBy
{
    public bool there;
    public int side;
    public Vector2 shore, inland;
}

public struct CarrySeen
{
    public double world;
    public float hour;
    public int day, gangway;
    public bool heavy, lively;
    public LandedBy land;
    public List<int> raisedTo;
    public Vector2? sighted;
    public System.Func<int, float> toTheGangway, toTheirPlace, toTheSide, toTheShore, upToTheFire, roundTheFire;
}

public sealed class PeopleCarried
{
    public const string First = "aboard1";
    public const float LooksAbout = 25f, FireApart = 1.2f, WaitsForTheRest = 120f;
    public const float GetsUp = 1.4f, PicksUp = 2.2f, Follows = 0.7f, GangwayApart = 1.5f, PairApart = 0.8f, UpTheGangway = 3.6f, LadderApart = 4.6f, DownTheSide = 5.5f, WeatherStays = 40f, HeavyFor = 6f, NightFrom = 20.6f, DayFrom = 5.9f, WatchHours = 3f, SightEvery = 90f, Settles = 1.4f, RunsBack = 2.3f, FetchShare = 0.72f, FetchTakes = 2.6f, Moves = 0.9f, MovesApart = 1.5f, Passing = 3f;

    public readonly CarriedOne[] people = new CarriedOne[CarryPlan.People];
    public bool begun, lively;
    public int sailedOn = -1, fire = CarryPlan.BringsTheFire, fireFrom = -1;
    public DeckHours now, was;
    public double gathered = -1e6, fireAt = -1e6, sightAt = -1e6;
    public Vector2 sight;
    public LandedBy land;

    public int comesHome;

    double heavySince = double.PositiveInfinity, calmSince;

    static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public string Text()
    {
        if (!begun) return "";
        var each = new string[people.Length];
        for (int i = 0; i < each.Length; i++) each[i] = people[i].where is CarriedAt.Boarding or CarriedAt.Landing or CarriedAt.Landed or CarriedAt.GoingUp or CarriedAt.Home ? $"{(int)people[i].where}:{N(people[i].at)}:{N(people[i].gate)}" : ((int)people[i].where).ToString();
        return string.Join(";", First, string.Join(",", each), $"{(int)now},{(int)was},{N(gathered)},{(lively ? 1 : 0)},{sailedOn}", $"{fire},{fireFrom},{N(fireAt)}", $"{N(sight.x)},{N(sight.y)},{N(sightAt)}", land.there ? $"{land.side},{N(land.shore.x)},{N(land.shore.y)},{N(land.inland.x)},{N(land.inland.y)}" : "");
    }

    public static bool TryRead(string text, out PeopleCarried read)
    {
        read = new PeopleCarried();
        if (string.IsNullOrEmpty(text)) return true;
        var parts = text.Split(';');
        var fresh = new PeopleCarried { begun = true };
        bool good = parts.Length == 6 && parts[0] == First;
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
        if (each.Length != CarryPlan.People || days.Length != 5 || pot.Length != 3 || seen.Length != 3 || way.Length != 5 && parts[5].Length > 0) return false;
        for (int i = 0; i < each.Length; i++)
        {
            var o = each[i].Split(':');
            fresh.people[i].where = (CarriedAt)I(o[0], 0, 6);
            if (o.Length == 3) (fresh.people[i].at, fresh.people[i].gate) = (D(o[1]), D(o[2]));
            else good &= o.Length == 1;
        }
        (fresh.now, fresh.was, fresh.gathered, fresh.lively, fresh.sailedOn) = ((DeckHours)I(days[0], 0, 2), (DeckHours)I(days[1], 0, 2), D(days[2]), I(days[3], 0, 1) == 1, I(days[4], -1, int.MaxValue));
        (fresh.fire, fresh.fireFrom, fresh.fireAt) = (I(pot[0], 0, CarryPlan.People - 1), I(pot[1], -1, CarryPlan.People - 1), D(pot[2]));
        (fresh.sight, fresh.sightAt) = (new Vector2((float)D(seen[0]), (float)D(seen[1])), D(seen[2]));
        if (parts[5].Length > 0) fresh.land = new LandedBy { there = true, side = I(way[0], -1, 1), shore = new Vector2((float)D(way[1]), (float)D(way[2])), inland = new Vector2((float)D(way[3]), (float)D(way[4])) };
        if (!good) return false;
        read = fresh;
        return true;
    }

    public int Count(CarriedAt where)
    {
        int n = 0;
        foreach (var p in people) n += p.where == where ? 1 : 0;
        return n;
    }

    public bool InTheShip(int i) => people[i].where == CarriedAt.Aboard;

    public bool Settled(double world) => world > gathered + MovesTake;

    public const float MovesTake = CarryPlan.People * MovesApart + 34f;

    public static float Pace(int who)
    {
        foreach (var (giver, old) in CarryPlan.Arms)
            if (who == giver || who == old) return 0.68f;
        return CarryPlan.AgeOf(who) == AgeBand.Old ? 0.75f : CarryPlan.HouseholdOf(who) == CarryPlan.HouseholdOf(CarryPlan.OldOne) ? 0.95f : 1.05f;
    }

    public static float PaceUp(int who)
    {
        float least = float.PositiveInfinity;
        foreach (int i in CarryPlan.Households[CarryPlan.HouseholdOf(who)]) least = Mathf.Min(least, Pace(i));
        return least;
    }

    public static float LetsGo(int who) => Leads(who) >= 0 ? 1.4f : 0f;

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
                if (System.Math.Abs(people[k].gate - pushed) < room - 1e-3) pushed = people[k].gate + room;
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

    void Pass(int to, double world) => (fireFrom, fire, fireAt) = (fire, to, world);

    public bool Step(CarrySeen s)
    {
        if (!begun) return false;
        string before = Text();
        comesHome = 0;
        if (s.gangway != 0 && s.raisedTo != null)
            foreach (int who in s.raisedTo)
                if (who >= 0 && people[who].where == CarriedAt.Ashore) Asked(CarryPlan.HouseholdOf(who), s);
        for (int i = 0; i < people.Length; i++)
        {
            if (people[i].where == CarriedAt.Boarding)
            {
                if (s.gangway == 0 && s.world < people[i].gate + UpTheGangway * 0.5f) people[i] = default;
                else if (s.world >= AboardAt(i, s)) people[i] = new CarriedOne { where = CarriedAt.Aboard };
            }
            else if (people[i].where == CarriedAt.Landing && s.world >= AshoreAt(i, s)) people[i] = new CarriedOne { where = CarriedAt.Landed, at = AshoreAt(i, s) - Settles, gate = people[i].gate };
        }
        if (sailedOn < 0 && s.gangway == 0 && Count(CarriedAt.Aboard) > 0) sailedOn = s.day;
        if (Count(CarriedAt.Landing) == 0) Land(s.land);
        if (land.there && s.land.there && s.raisedTo != null)
            foreach (int who in s.raisedTo)
                if (who >= 0 && InTheShip(who) && Settled(s.world)) Lands(CarryPlan.HouseholdOf(who), s);
        if (s.upToTheFire != null) UpTheBeach(s);
        Weather(s);
        Fire(s);
        if (s.sighted is { } at && s.world > sightAt + SightEvery && now == DeckHours.Day && Settled(s.world) && Count(CarriedAt.Aboard) > 0) (sight, sightAt) = (at, s.world);
        Rounded();
        return Text() != before;
    }

    void Land(LandedBy by)
    {
        if (Count(CarriedAt.Landed) + Count(CarriedAt.GoingUp) == 0) land = by;
        else if (by.there) land.side = by.side;
    }

    bool AllAt(int household, CarriedAt where) => System.Array.TrueForAll(CarryPlan.Households[household], i => people[i].where == where);

    public double AtTheFireAt(int who, CarrySeen s) => people[who].gate + s.roundTheFire(who) / PaceUp(who) + LetsGo(who) + Settles;

    void UpTheBeach(CarrySeen s)
    {
        for (int h = 0; h < CarryPlan.Households.Length; h++)
        {
            if (!AllAt(h, CarriedAt.Landed)) continue;
            var who = CarryPlan.Households[h];
            double last = double.NegativeInfinity, natural = double.NegativeInfinity;
            foreach (int i in who) last = System.Math.Max(last, people[i].at);
            if (s.world < last + LooksAbout) continue;
            foreach (int i in who) natural = System.Math.Max(natural, s.world + GetsUp + PicksUp + s.upToTheFire(i) / PaceUp(i));
            foreach (var p in people)
                if (p.where == CarriedAt.GoingUp) natural = System.Math.Max(natural, p.gate + FireApart);
            var order = new List<int>(who);
            order.Sort((a, b) => s.upToTheFire(a) != s.upToTheFire(b) ? s.upToTheFire(a).CompareTo(s.upToTheFire(b)) : a.CompareTo(b));
            foreach (int i in order)
            {
                if (Leads(i) >= 0) continue;
                (people[i].where, people[i].gate) = (CarriedAt.GoingUp, natural);
                foreach (int beside in who)
                    if (Leads(beside) == i) (people[beside].where, people[beside].gate) = (CarriedAt.GoingUp, natural);
                natural += FireApart;
            }
        }
        ComesHome(s);
    }

    void ComesHome(CarrySeen s)
    {
        if (Count(CarriedAt.GoingUp) == 0 || Count(CarriedAt.Landing) > 0) return;
        double last = double.NegativeInfinity;
        for (int i = 0; i < people.Length; i++)
            if (people[i].where == CarriedAt.GoingUp) last = System.Math.Max(last, AtTheFireAt(i, s));
        bool more = Count(CarriedAt.Aboard) > 0;
        for (int h = 0; h < CarryPlan.Households.Length; h++) more |= AllAt(h, CarriedAt.Landed);
        if (s.world < last + (more ? WaitsForTheRest : 0f)) return;
        for (int i = 0; i < people.Length; i++)
        {
            if (people[i].where != CarriedAt.GoingUp) continue;
            people[i].where = CarriedAt.Home;
            comesHome |= 1 << HomeCast.All[i].hut;
        }
    }

    void Rounded()
    {
        static double R(double v) => System.Math.Round(v, 2);
        for (int i = 0; i < people.Length; i++) (people[i].at, people[i].gate) = (R(people[i].at), R(people[i].gate));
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
        if (Count(CarriedAt.Aboard) == 0)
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
        if (Beside(fire, next)) Pass(next, s.world);
        else if (InTheShip(CarryPlan.BringsTheFire)) Pass(CarryPlan.BringsTheFire, s.world);
    }

    public bool Beside(int a, int b) => (CarryPlan.SeatOf(a, now).at - CarryPlan.SeatOf(b, now).at).magnitude < 1f;

    public void BeginsAgain() => (heavySince, calmSince) = (double.PositiveInfinity, 0.0);

    public void AllOf(CarriedAt where, double world)
    {
        begun = true;
        for (int i = 0; i < people.Length; i++) people[i] = new CarriedOne { where = where, at = world - 600.0, gate = world - 600.0 };
    }
}
