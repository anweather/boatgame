// A city's doors through the day (C62, CityDoors) on the little town of CrowdTests with a store added: a store always locked and barred; a shop open only while one who works there is at work in it, else barred; the inn never locked (C69), open while one works in it, else shut with its cord out; a home unlocked while one of its people is in and awake, locked when all are out (barred) or asleep (its cord in), opened by each of its people passing through it; nothing but the seed and the clock, so a second making gives the same doors.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityDoorsTests
{
    const int Day = 3;

    static (Folk folk, CityDoors doors) Made(int seed = 1)
    {
        var t = CrowdTests.Little(seed);
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Store, name = "the store", at = new Vector2(-30f, 8f), door = new Vector2(-30f, 5f), building = "store" });
        var folk = new Folk(t);
        return (folk, new CityDoors(folk));
    }

    static float[] Hours => Enumerable.Range(0, 96).Select(i => i * 0.25f + 0.1f).ToArray();

    [Test]
    public void AStoreIsAlwaysLockedAndBarred()
    {
        var (_, doors) = Made();
        var store = doors.doors.Single(d => d.keeping == DoorKeeping.Store);
        foreach (float h in Hours)
        {
            var now = doors.At(store, Day, h);
            Assert.That(now.state == DoorState.Locked && now.sign == LockSign.Bar, Is.True, $"{h}: {now}");
        }
    }

    [Test]
    public void AShopStandsOpenOnlyWhileOneWhoWorksThereIsAtWorkInIt()
    {
        var (folk, doors) = Made();
        var shops = doors.doors.Where(d => d.keeping == DoorKeeping.Shop).ToList();
        Assert.That(shops.Count, Is.EqualTo(1));
        int open = 0;
        foreach (var d in shops)
        {
            Assert.That(d.people.Count, Is.GreaterThan(0), d.spot.name);
            foreach (float h in Hours)
            {
                bool working = d.people.Any(p => CityDoors.AtWorkIn(folk.Day(p, Day).PartAt(h), d.spot));
                var now = doors.At(d, Day, h);
                Assert.That(now.state == DoorState.Open, Is.EqualTo(working), $"{d.spot.name} at {h}: {now}");
                if (!working) Assert.That(now.sign, Is.EqualTo(LockSign.Bar));
                if (working) open++;
            }
            Assert.That(doors.At(d, Day, 3f).Locked, Is.True, $"{d.spot.name} in the night");
        }
        Assert.That(open, Is.GreaterThan(0));
    }

    [Test]
    public void TheInnNeverLocksAndStandsOpenWhileOneWhoWorksThereIsAtWorkInIt()
    {
        var (folk, doors) = Made();
        var inn = doors.doors.Single(d => d.keeping == DoorKeeping.Inn);
        Assert.That(inn.people.Count, Is.GreaterThan(0));
        foreach (float h in Hours)
        {
            bool working = inn.people.Any(p => CityDoors.AtWorkIn(folk.Day(p, Day).PartAt(h), inn.spot));
            var now = doors.At(inn, Day, h);
            Assert.That(now.Locked, Is.False, $"the inn at {h}: {now}");
            Assert.That(now.state == DoorState.Open, Is.EqualTo(working), $"the inn at {h}: {now}");
            Assert.That(now.sign, Is.EqualTo(LockSign.CordOut), $"the inn at {h}: {now}");
        }
    }

    [Test]
    public void TheInnIsEmptyOnlyWhileNeitherItsKeeperNorAGuestIsInIt()
    {
        var (folk, doors) = Made();
        var inn = doors.doors.Single(d => d.keeping == DoorKeeping.Inn);
        int empty = 0, kept = 0;
        foreach (float h in Hours)
        {
            bool someone = folk.people.Any(p => folk.Day(p, Day).PartAt(h) is { } part && part.spot == inn.spot && !part.Walking);
            Assert.That(doors.AnyoneIn(inn, Day, h), Is.EqualTo(someone), $"the inn at {h}");
            if (someone) kept++;
            else empty++;
        }
        TestContext.Out?.WriteLine($"the inn over the day: someone in at {kept} hours, empty at {empty}");
        Assert.That(empty, Is.GreaterThan(0));
        Assert.That(kept, Is.GreaterThan(0));
        Assert.That(doors.doors.Where(d => d.keeping == DoorKeeping.Home).All(d => doors.AnyoneIn(d, Day, 2f)), Is.True);
    }

    [Test]
    public void AHomeIsUnlockedOnlyWhileOneOfItsPeopleIsInAndAwake()
    {
        var (folk, doors) = Made();
        var homes = doors.doors.Where(d => d.keeping == DoorKeeping.Home).ToList();
        Assert.That(homes.Count, Is.EqualTo(8));
        int barred = 0, cordIn = 0, shut = 0;
        foreach (var d in homes)
            foreach (float h in Hours)
            {
                var now = doors.At(d, Day, h);
                var days = d.people.Select(p => (p, day: folk.Day(p, Day))).ToList();
                bool awake = days.Any(x => doors.AwakeIn(x.day.PartAt(h), x.p)), passing = days.Any(x => doors.Passing(x.day, x.p, h));
                bool asleep = days.Any(x => x.day.PartAt(h).doing == Doing.Asleep && doors.InHome(x.day.PartAt(h), x.p));
                Assert.That(now.Locked, Is.EqualTo(!awake && !passing), $"home at {d.door} at {h}: {now}");
                if (now.Locked) Assert.That(now.sign, Is.EqualTo(asleep ? LockSign.CordIn : LockSign.Bar));
                if (now.state == DoorState.Shut) shut++;
                if (now.sign == LockSign.Bar) barred++;
                if (now.sign == LockSign.CordIn) cordIn++;
            }
        Assert.That(shut, Is.GreaterThan(0));
        Assert.That(barred, Is.GreaterThan(0));
        Assert.That(cordIn, Is.GreaterThan(0));
        foreach (var d in homes) Assert.That(doors.At(d, Day, 3f).sign, Is.EqualTo(LockSign.CordIn), $"home at {d.door} in the night");
    }

    [Test]
    public void ItsPeopleOpenTheirDoorPassingThroughIt()
    {
        var (folk, doors) = Made();
        int seen = 0;
        foreach (var d in doors.doors.Where(d => d.keeping == DoorKeeping.Home))
            foreach (var p in d.people)
            {
                var day = folk.Day(p, Day);
                for (int k = 1; k < day.parts.Count; k++)
                {
                    var w = day.parts[k];
                    if (!w.Walking || !doors.InHome(day.parts[k - 1], p)) continue;
                    Assert.That(doors.At(d, Day, w.from).state, Is.EqualTo(DoorState.Open), $"{p} leaving at {w.from}");
                    float later = w.from + CityDoors.PassHours * 3f;
                    bool passing = d.people.Any(o => doors.Passing(folk.Day(o, Day), o, later));
                    Assert.That(doors.At(d, Day, later).state == DoorState.Open, Is.EqualTo(passing), $"{p} gone at {w.from}");
                    seen++;
                }
            }
        Assert.That(seen, Is.GreaterThan(0));
    }

    [Test]
    public void TheSameSeedAndClockGiveTheSameDoors()
    {
        var (_, a) = Made(7);
        var (_, b) = Made(7);
        Assert.That(a.doors.Count, Is.EqualTo(b.doors.Count));
        for (int i = 0; i < a.doors.Count; i++)
            foreach (float h in Hours)
                Assert.That(a.At(a.doors[i], Day, h), Is.EqualTo(b.At(b.doors[i], Day, h)));
    }

    [Test]
    public void ABuildingWithNoLeafHasNoDoorToLockAndOneKeptAsAStoreIsAStore()
    {
        var t = CrowdTests.Little();
        t.spots.Find(s => s.kind == TalkSpotKind.Shop).building = "fishmonger";
        var doors = new CityDoors(new Folk(t), b => b != "fishmonger");
        Assert.That(doors.doors.Any(d => d.keeping == DoorKeeping.Shop), Is.False);
        var kept = new CityDoors(new Folk(t), null, b => b == "fishmonger");
        Assert.That(kept.doors.Single(d => d.building == "fishmonger").keeping, Is.EqualTo(DoorKeeping.Store));
    }
}
