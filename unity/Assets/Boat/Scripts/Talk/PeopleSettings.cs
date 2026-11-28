using System.Collections.Generic;

// Every number a settlement's people and their days use (K31), as fields, so play, the tests and the tool can each set their own: the day's grain, how fast people stroll (two thirds of the player's pace), how long they may walk in a day, and how near they stand to one another, households, friends and cares, how often a household shops and a child fetches water, who goes out at dusk, what each job may work at and what it uses, when a need is unmet, and what the asks a need makes pay.
public sealed class PeopleSettings
{
    public float slotHours = 0.25f, leastStayHours = 0.25f, leastSleepHours = 5f, lateBedHours = 0.5f;
    public float playerMetresASecond = 3.2f, strollShare = 2f / 3f, duskWalkMostHours = 0.75f, noonWalkMostHours = 0.5f, tradeChoiceMetres = 60f, tradeFarMetres = 80f;
    public float mostWalkHours = 3f, straightWalkMetres = 25f;
    public int mostThrift = 4, watchLeast = 2, mostAtAWorkplace = 8;
    public float spreadMetres = 150f;
    public float spotSpreadMetres = 7f, homeSpreadMetres = 2f, outsideSpreadMetres = 4f, outsideMetres = 12f, doorMetres = 45f, playMetres = 150f, playMarginMetres = 1.5f, playWalkMostHours = 0.5f;
    public int friendsLeast = 1, friendsMost = 2, caresLeast = 2, caresMost = 3, friendHomes = 6;
    public int shopEveryDays = 2, wellEveryDays = 2;
    public float marketHours = 1.5f, errandHours = 0.5f, visitHours = 1f, oldMarketHours = 1f, shortSeekHours = 1f;
    public float oldMarketShare = 0.4f, childPlayShare = 0.8f;
    public float owedShare = 0.02f, keeperOwedShare = 0.3f;
    public int owedLeast = 5, owedMost = 40;
    public int shortMilli = 500, foodDays = 1;
    public int askLeast = 3, askMost = 10, asksADay = 3, askDays = 2;
    public double daySeconds = GameDay.Seconds;

    public readonly Dictionary<Job, TalkZone[]> jobZones = new()
    {
        [Job.Fisher] = new[] { TalkZone.Waterfront, TalkZone.Market, TalkZone.Craft },
        [Job.Grower] = new[] { TalkZone.Garden, TalkZone.Craft, TalkZone.Store, TalkZone.Market, TalkZone.Waterfront },
        [Job.Weaver] = new[] { TalkZone.Craft, TalkZone.Civic, TalkZone.Market, TalkZone.Store },
        [Job.Boatwright] = new[] { TalkZone.Waterfront, TalkZone.Craft, TalkZone.Store },
        [Job.Gatherer] = new[] { TalkZone.Craft, TalkZone.Store, TalkZone.Garden, TalkZone.Waterfront, TalkZone.Market },
        [Job.Cook] = new[] { TalkZone.Market, TalkZone.Waterfront, TalkZone.Craft },
        [Job.Elder] = new[] { TalkZone.Civic, TalkZone.Market, TalkZone.Waterfront, TalkZone.Craft, TalkZone.Garden },
        [Job.Child] = new TalkZone[0],
    };

    public readonly Dictionary<Job, string[]> jobUses = new()
    {
        [Job.Fisher] = new[] { "salt" },
        [Job.Weaver] = new[] { "flax" },
        [Job.Boatwright] = new[] { "resin", "timber" },
        [Job.Cook] = new[] { "salt" },
    };

    public static readonly PeopleSettings Default = new();

    public int Slots => (int)System.Math.Round(24f / slotHours);

    public float WalkMetresASecond => playerMetresASecond * strollShare;

    public float MetresAnHour => (float)(WalkMetresASecond * daySeconds / 24.0);

    public bool Fits(Job job, TalkZone zone) => jobZones.TryGetValue(job, out var z) && System.Array.IndexOf(z, zone) >= 0;

    public string[] Uses(Job job) => jobUses.TryGetValue(job, out var u) ? u : new string[0];
}
