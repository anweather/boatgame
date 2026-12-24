// Each city's day as its people keep it (K31), the numbers of the days.md in each city's compendium folder (docs/design/cities/<id>/days.md): when they wake and sleep, the hours of work, of the market and of the noon rest, who goes out at dusk and where, their customs (the cone's climb to the fire before dawn, the stilt city's pots at first light, the birds coming home to the cliff at dusk), who keeps watch all night (the hulks' tar-watch, the bone city's counters), and for the giant's back the hour when everything stops. Hours are of the 20-minute game day (GameDay), 0 to 24; a sleep past midnight is written past 24, and a span that crosses midnight (work from 19 to 3, a market at midnight) ends before it begins (DaySpan.Crosses), so a whole city may keep the night (C111: one that sleeps by day wakes after it sleeps). The city's day also says when its lights burn (C111, the study docs/design/studies/city-kind/, round 5): its windows and lamps lit from lit.from to lit.to, its homes far off going dark between lightsOut.from and lightsOut.to; every city has the bone city's hours until its own night is made. Villages holds a village's own day (#1556, the starting village's, docs/design/cities/home/days.md): its work and its evening lie out of doors (outOfDoors: rain empties the fire's round, a storm sends everyone home) and no child is sent to a well (fetchesWater).
public enum AgeBand
{
    Child,
    Grown,
    Old,
}

public sealed class DaySpan
{
    public readonly float from, to;

    public DaySpan(float from, float to)
    {
        this.from = from;
        this.to = to;
    }

    public bool Crosses => to < from;

    public float End => Crosses ? to + 24f : to;
}

public sealed class DayCustom
{
    public string why, where;
    public Doing doing = Doing.Great;
    public float from, to, share = 1f;
    public Job[] jobs;
    public AgeBand[] bands;

    public bool For(Person p) => (jobs == null || System.Array.IndexOf(jobs, p.job) >= 0) && (bands == null || System.Array.IndexOf(bands, p.age) >= 0);
}

public sealed class NightWatch
{
    public Job job;
    public float share = 1f;
    public string where, why = "watch";
    public float from, to, sleepFrom, sleepTo;
}

public sealed class CityDay
{
    public const int StillSalt = 7331;

    public string id;
    public float wake, sleep;
    public DaySpan[] work, market;
    public DaySpan rest;
    public bool restSleeps;
    public float oldWorkTo = 12f;
    public float duskFrom, duskTo, duskShare;
    public string duskWhere = "inn";
    public DayCustom[] customs = new DayCustom[0];
    public NightWatch[] watches = new NightWatch[0];
    public bool still, outOfDoors, fetchesWater = true;
    public float stillEarliest, stillLatest, stillHours = 1f, packHours = 0.5f;
    public DaySpan lit = new(17.6f, 6.4f), lightsOut = new(21f, 23.6f);

    public bool SleepsByDay => sleep < wake;

    public float StillFrom(int seed, float slotHours)
    {
        float h = stillEarliest + Seeded.Unit(seed, StillSalt, 1) * (stillLatest - stillEarliest);
        return (float)System.Math.Floor(h / slotHours) * slotHours;
    }
}

public static class CityDays
{
    static DaySpan S(float a, float b) => new DaySpan(a, b);

    public static readonly CityDay[] All =
    {
        new CityDay
        {
            id = "chalk", wake = 5.5f, sleep = 21f, work = new[] { S(6.5f, 12f), S(13f, 18f) }, market = new[] { S(9.5f, 12f) },
            duskFrom = 18.5f, duskTo = 21f, duskShare = 0.35f,
        },
        new CityDay
        {
            id = "cone", wake = 4.5f, sleep = 20.5f, work = new[] { S(7f, 12f), S(15f, 19.5f) }, market = new[] { S(8f, 12f) }, rest = S(12f, 15f),
            duskFrom = 19.5f, duskTo = 20.5f, duskShare = 0.2f,
            customs = new[]
            {
                new DayCustom { why = "climb", where = "great", from = 4.5f, to = 6.5f, jobs = new[] { Job.Elder } },
                new DayCustom { why = "climb", where = "great", from = 4.5f, to = 6.5f, share = 0.1f, bands = new[] { AgeBand.Grown } },
                new DayCustom { why = "call", where = "outside", doing = Doing.Errand, from = 6f, to = 6.5f, share = 0.5f, bands = new[] { AgeBand.Child } },
            },
        },
        new CityDay
        {
            id = "salt", wake = 4.5f, sleep = 23f, work = new[] { S(5f, 10.5f), S(15.5f, 19.5f) }, market = new[] { S(5f, 8f), S(17f, 19f) }, rest = S(11f, 15f), restSleeps = true,
            duskFrom = 20f, duskTo = 22.5f, duskShare = 0.3f,
            watches = new[] { new NightWatch { job = Job.Fisher, share = 0.15f, where = "salting house", from = 19f, to = 4f, sleepFrom = 5f, sleepTo = 12f } },
        },
        new CityDay
        {
            id = "bone", wake = 8f, sleep = 23.5f, work = new[] { S(9f, 13f), S(14f, 18f) }, market = new[] { S(10f, 13f) },
            duskFrom = 18.5f, duskTo = 22f, duskShare = 0.5f, duskWhere = "great",
            watches = new[] { new NightWatch { job = Job.Elder, share = 0.5f, where = "great", why = "listen", from = 21f, to = 7f, sleepFrom = 8f, sleepTo = 15f } },
            lit = S(17.6f, 6.4f), lightsOut = S(21f, 23.6f),
        },
        new CityDay
        {
            id = "giant", wake = 5.5f, sleep = 20.5f, work = new[] { S(6f, 12f), S(13f, 18f) }, market = new[] { S(6f, 18.5f) },
            duskFrom = 18.5f, duskTo = 20.5f, duskShare = 0.25f,
            still = true, stillEarliest = 13f, stillLatest = 16f, stillHours = 1f, packHours = 0.5f,
        },
        new CityDay
        {
            id = "stilt", wake = 5f, sleep = 20.5f, work = new[] { S(7.5f, 12f), S(15f, 18f) }, market = new[] { S(9f, 12f) }, rest = S(12f, 15f), restSleeps = true,
            duskFrom = 18.5f, duskTo = 20.5f, duskShare = 0.2f,
            customs = new[]
            {
                new DayCustom { why = "pots", where = "quay", doing = Doing.Work, from = 5f, to = 7.5f, jobs = new[] { Job.Fisher, Job.Grower } },
                new DayCustom { why = "lamps", where = "outside", doing = Doing.Errand, from = 18f, to = 19f, jobs = new[] { Job.Elder } },
            },
        },
        new CityDay
        {
            id = "cap", wake = 6f, sleep = 24.5f, work = new[] { S(7f, 12f), S(15f, 18f) }, market = new[] { S(18f, 23.5f) }, rest = S(12f, 15f),
            duskFrom = 21f, duskTo = 24f, duskShare = 0.3f,
            customs = new[]
            {
                new DayCustom { why = "bridges", where = "outside", doing = Doing.Work, from = 18f, to = 19.5f, jobs = new[] { Job.Boatwright } },
                new DayCustom { why = "rings", where = "fields", doing = Doing.Work, from = 6f, to = 7.5f, share = 0.5f, jobs = new[] { Job.Elder } },
            },
        },
        new CityDay
        {
            id = "rookery", wake = 4.5f, sleep = 20f, work = new[] { S(5f, 10f), S(10.5f, 17f) }, market = new[] { S(6.5f, 10f) },
            duskFrom = 19f, duskTo = 20f, duskShare = 0.15f,
            customs = new[] { new DayCustom { why = "birds", where = "outside", doing = Doing.Gather, from = 17.5f, to = 19f } },
        },
        new CityDay
        {
            id = "hulks", wake = 5f, sleep = 20f, work = new[] { S(6f, 12f), S(13f, 17.5f) }, market = new[] { S(5.5f, 17.5f) },
            duskFrom = 17.5f, duskTo = 19.5f, duskShare = 0.3f,
            watches = new[] { new NightWatch { job = Job.Elder, share = 0.6f, where = "tar boiler", from = 19f, to = 6f, sleepFrom = 7f, sleepTo = 14f } },
        },
    };

    public static readonly CityDay[] Villages =
    {
        new CityDay
        {
            id = "home", wake = 5f, sleep = 21.5f, work = new[] { S(7f, 11.5f), S(14.5f, 17.25f) }, market = new DaySpan[0], rest = S(11.5f, 14.5f), oldWorkTo = 11f,
            duskFrom = 18f, duskTo = 20.5f, duskShare = 1f, duskWhere = "great", outOfDoors = true, fetchesWater = false,
            customs = new[]
            {
                new DayCustom { why = "dawn", where = "work", doing = Doing.Work, from = 5.5f, to = 7f, jobs = new[] { Job.Fisher }, bands = new[] { AgeBand.Grown } },
                new DayCustom { why = "shade", where = "loom", doing = Doing.Rest, from = 12f, to = 14f, share = 0.6f, bands = new[] { AgeBand.Old } },
                new DayCustom { why = "gather", where = "great", from = 18f, to = 19.5f, bands = new[] { AgeBand.Child } },
            },
        },
        new CityDay
        {
            id = "near", wake = 5.5f, sleep = 21.8f, work = new[] { S(6.5f, 11.8f), S(14f, 17f) }, market = new DaySpan[0], rest = S(12f, 13.8f), oldWorkTo = 16.6f,
            duskFrom = 17.6f, duskTo = 21.5f, duskShare = 1f, duskWhere = "great", outOfDoors = true, fetchesWater = false,
        },
    };

    public static CityDay Of(string voice)
    {
        var v = CityVoice.Of(voice);
        string id = v != null ? v.id : voice;
        foreach (var d in All)
            if (d.id == id) return d;
        foreach (var d in Villages)
            if (d.id == id) return d;
        return All[0];
    }
}
