using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The game keeping itself (#1730): when it does (KeepingTime) and what is no moment for it (QuietMoment), and a played hour, waking to the great storm, ended by force at each of its minutes and at each step of a save half written, alone and as a host with two friends, each time started again from what lies in the store.
public class KeepsItselfTests
{
    const string Own = "save.json";
    const float Step = 0.25f;
    static readonly ISaveFormat Json = new SaveJson();
    static readonly DateTime Began = new(2026, 12, 24, 20, 0, 0);
    static readonly Func<bool> Quiet = () => true, Loud = () => false;

    static float Until(KeepingTime time, Func<bool> quiet, int asked = 0, float most = 1000f)
    {
        for (float t = Step; t <= most; t += Step)
            if (time.Step(Step, true, quiet, asked)) return t;
        return float.PositiveInfinity;
    }

    [Test]
    public void EveryFiveMinutesWhenItIsQuietAndAfterEightWhateverHappens()
    {
        var time = new KeepingTime();
        Assert.AreEqual(300f, Until(time, Quiet));
        Assert.AreEqual(300f, Until(time, Quiet), "and again");
        Assert.AreEqual(480f, Until(time, Loud));
        int asked = 0;
        Assert.AreEqual(330f, Until(time, () => ++asked > 120), "the first quiet moment past five minutes");
    }

    [Test]
    public void AtOnceAfterWhatOneWouldHateToLoseButNotTwiceInAMinute()
    {
        var time = new KeepingTime();
        for (float t = 0f; t < 100f; t += Step) Assert.IsFalse(time.Step(Step, true, Quiet, 0));
        Assert.IsTrue(time.Step(Step, true, Quiet, 1), "at once");
        Assert.AreEqual(60f, Until(time, Quiet, 2), "asked again at once: a minute after the last");
        Assert.AreEqual(300f, Until(time, Quiet, 2), "nothing more asked");
        for (float t = 0f; t < 100f; t += Step) time.Step(Step, true, Quiet, 2);
        Assert.AreEqual(60.25f, Until(time, Loud, 3), "it waits a minute at most for its quiet moment");
    }

    [Test]
    public void ASaveOfThePlayersOwnCountsAndWhatMayNotBeKeptIsForgotten()
    {
        var time = new KeepingTime();
        for (float t = 0f; t < 290f; t += Step) time.Step(Step, true, Quiet, 0);
        time.Saved();
        Assert.AreEqual(300f, Until(time, Quiet));
        for (float t = 0f; t < 1000f; t += Step) Assert.IsFalse(time.Step(Step, false, Quiet, 5), "a load, or a friend's world");
        Assert.AreEqual(300f, Until(time, Quiet, 5), "no time passed and nothing asked is left over");
    }

    [Test]
    public void TheMomentIsNotLookedAtUntilItMatters()
    {
        var time = new KeepingTime();
        for (float t = Step; t < 300f; t += Step) time.Step(Step, true, () => throw new InvalidOperationException("looked at"), 0);
    }

    [Test]
    public void WhatIsNoQuietMoment()
    {
        var calm = new QuietMoment { sinceGust = double.NaN, gustWarned = 8f, gustHolds = 4f, waveOver = 0.1f, squall = 0.1f };
        Assert.IsTrue(calm.Quiet);
        var loud = new Dictionary<string, Func<QuietMoment, QuietMoment>>
        {
            ["in the air"] = q => { q.inTheAir = true; return q; },
            ["knocked down"] = q => { q.knockedDown = true; return q; },
            ["sliding off"] = q => { q.sliding = true; return q; },
            ["washing up"] = q => { q.washingUp = true; return q; },
            ["overboard far from a boat"] = q => { q.overboardFar = true; return q; },
            ["under water"] = q => { q.underWater = true; return q; },
            ["a freak wave coming"] = q => { q.freakWaveComing = true; return q; },
            ["land being raised"] = q => { q.landRaised = true; return q; },
            ["a wave over them"] = q => { q.waveOver = 0.5f; return q; },
            ["a squall's hit"] = q => { q.squall = 0.6f; return q; },
            ["the gust about to strike"] = q => { q.sinceGust = -3.0; return q; },
            ["the gust upon them"] = q => { q.sinceGust = 2.0; return q; },
        };
        foreach (var (what, with) in loud) Assert.IsFalse(with(calm).Quiet, what);
        calm.sinceGust = 100.0;
        Assert.IsTrue(calm.Quiet, "the gust gone by");
    }

    sealed class PowerCut : Exception { }

    sealed class Disk : ISaveStore
    {
        public readonly MemorySaveStore on = new();
        public int left = int.MaxValue;

        bool Dies => left-- <= 0;

        void Alive()
        {
            if (Dies) throw new PowerCut();
        }

        public bool Has(string name) => on.Has(name);
        public string Text(string name) => on.Text(name);

        public void Put(string name, string text)
        {
            if (Dies)
            {
                on.Put(name, text.Substring(0, text.Length / 2));
                throw new PowerCut();
            }
            on.Put(name, text);
        }

        public void Copy(string from, string to) { Alive(); on.Copy(from, to); }
        public void Move(string from, string to) { Alive(); on.Move(from, to); }
        public void Remove(string name) { Alive(); on.Remove(name); }
    }

    static readonly (int minute, string what)[] Hated = { (9, "the first shore"), (21, "a job paid"), (22, "a job paid"), (33, "a night slept"), (47, "a piece of the ship") };

    static bool QuietAt(float t)
    {
        float m = t / 60f;
        bool overTheSide = m is > 14.5f and < 16.5f, squall = m is > 26f and < 28f, storm = m is > 50f and < 59.5f, steps = t % 20f < 1f;
        return !(overTheSide || squall || storm || steps);
    }

    static Vector3 HostAt(float t) => new(t * 2f, 0f, 5f);

    static SaveGame Now(float t, bool host)
    {
        var save = new SaveGame { game = "0.0.14", when = Began.AddSeconds(t).ToString("s"), world = t, standing = HostAt(t) };
        if (!host) return save;
        save.crew.Add(new SaveGame.CrewPlace { id = "Wren", standing = HostAt(t) + Vector3.right * 20f });
        save.crew.Add(new SaveGame.CrewPlace { id = "Ash", aboard = true, feet = Vector3.forward, boat = "Raft" });
        return save;
    }

    static float Played(Disk disk, float endsAt, bool host, List<float> kept = null, float from = 0f, CrewToCome toCome = null)
    {
        var time = new KeepingTime();
        int asked = 0, next = 0;
        while (next < Hated.Length && Hated[next].minute * 60f <= from) next++;
        for (float t = from + Step; t <= endsAt; t += Step)
        {
            while (next < Hated.Length && Hated[next].minute * 60f <= t) { asked++; next++; }
            float now = t;
            if (!time.Step(Step, true, () => QuietAt(now), asked)) continue;
            var save = Now(t, host);
            toCome?.Into(save);
            KeptSaves.Keep(disk, Json.Write(save));
            kept?.Add(t);
        }
        return endsAt;
    }

    [Test]
    public void EndedByForceAtAnyMinuteOfAPlayedHour([Values(false, true)] bool host)
    {
        float worst = 0f;
        for (int minute = 1; minute <= 60; minute++)
        {
            var disk = new Disk();
            var kept = new List<float>();
            float ended = Played(disk, minute * 60f, host, kept);
            var again = KeptSaves.Read(disk, Own, Json, out string said);
            if (kept.Count == 0)
            {
                Assert.LessOrEqual(ended, 300f + 1f, "nothing kept yet, five minutes in at the most");
                Assert.AreEqual(SaveGame.NothingSaved, said);
                continue;
            }
            Assert.IsNull(said, $"minute {minute}");
            float lost = ended - (float)again.world;
            worst = Mathf.Max(worst, lost);
            Assert.LessOrEqual(lost, 480f, $"minute {minute}");
            for (float t = (float)again.world + 300f; t <= ended; t += Step) Assert.IsFalse(QuietAt(t), $"minute {minute}: more than five minutes lost and {t:0} s was quiet");
            foreach (var (at, what) in Hated)
                if (minute == at + 2) Assert.GreaterOrEqual(again.world, at * 60f, what + " is not lost");
            Assert.AreEqual(host ? 2 : 0, again.crew.Count);
        }
        TestContext.Out?.WriteLine($"{(host ? "a host" : "alone")}: the most lost {worst:0} s");
    }

    [Test]
    public void ThePowerCutWhileASaveIsHalfWrittenLeavesTheOneBefore([Values(false, true)] bool byThePlayer)
    {
        for (int before = 1; before <= 4; before++)
            for (int cut = 0; cut < 10; cut++)
            {
                var disk = new Disk();
                for (int k = 1; k <= before; k++) Writes(disk, k * 300f, byThePlayer);
                disk.left = cut;
                bool died = false;
                try { Writes(disk, (before + 1) * 300f, byThePlayer); }
                catch (PowerCut) { died = true; }
                disk.left = int.MaxValue;
                var again = KeptSaves.Read(disk, Own, Json, out _);
                Assert.IsNotNull(again, $"{before} before, cut at {cut}");
                Assert.GreaterOrEqual(again.world, before * 300.0, $"{before} before, cut at {cut}");
                if (!died) Assert.AreEqual((before + 1) * 300.0, again.world);
                Writes(disk, (before + 2) * 300f, byThePlayer);
                Assert.AreEqual((before + 2) * 300.0, KeptSaves.Read(disk, Own, Json, out _).world, "and the next one is whole again");
            }
    }

    static void Writes(Disk disk, float t, bool byThePlayer)
    {
        if (byThePlayer) SaveGame.Write(disk, Own, Now(t, false), Json);
        else KeptSaves.Keep(disk, Json.Write(Now(t, false)));
    }

    [Test]
    public void AHostEndedBetweenTwoKeepingsAndAgainBeforeAFriendIsBackFindsEverybodysPlace()
    {
        var disk = new Disk();
        Played(disk, 13f * 60f, true);
        var first = KeptSaves.Read(disk, Own, Json, out _);
        var toCome = new CrewToCome();
        toCome.Expect(first.crew);
        float from = (float)first.world;
        Played(disk, from + 400f, false, null, from, toCome);
        var second = KeptSaves.Read(disk, Own, Json, out _);
        Assert.Greater(second.world, first.world, "kept again while the host was alone");
        Assert.AreEqual(2, second.crew.Count, "with the places of those still to come");
        toCome.Expect(second.crew);
        var wren = toCome.Come(id => id == "Wren");
        Assert.AreEqual(first.crew[0].standing.x, wren.standing.x);
        Assert.IsNull(toCome.Come(id => id == "Wren"), "put back once");
        Assert.IsNull(toCome.Come(id => id == "a stranger"));
        var ash = toCome.Come(id => id == "Ash");
        Assert.IsTrue(ash.aboard);
        Assert.AreEqual("Raft", ash.boat);
        Assert.AreEqual(0, toCome.Count);
        var save = Now(1f, true);
        toCome.Expect(first.crew);
        toCome.Into(save);
        Assert.AreEqual(2, save.crew.Count, "nobody is written twice");
    }

    [Test]
    public void AFriendWhoJoinsFromTheirOwnGameComesToTheHostWhereverTheyStoodInIt()
    {
        var host = new Vector3(120f, 2f, -40f);
        var ownSave = new Vector3(-3100f, 4f, 6900f);
        var toCome = new CrewToCome();
        Assert.IsTrue(toCome.ComesToTheHost("Wren", ownSave, false, host), "ashore seven kilometres off, as their own save left them");
        Assert.IsFalse(toCome.ComesToTheHost("Wren", host + Vector3.right * 30f, false, host), "already here");
        Assert.IsTrue(toCome.ComesToTheHost("Wren", host, true, host), "aboard a ship this world has not launched");
        var ownRaft = new Vector3(2400f, 1f, 0f);
        toCome.Saw("Wren", ownRaft);
        Assert.IsFalse(toCome.ComesToTheHost("Wren", ownRaft + Vector3.forward * 90f, false, host), "the line fell and they are back where they were sailing");
        Assert.IsTrue(toCome.ComesToTheHost("Wren", ownSave, false, host), "their game was started again and stands at its own save");
        Assert.IsTrue(toCome.ComesToTheHost("Ash", ownRaft, false, host), "another friend was never there");
    }

    [Test]
    public void AFriendWhoseGameIsStillStartingIsNotTakenToStandAtTheMiddleOfTheMap()
    {
        var atHome = new Vector3(146f, 3f, 322f);
        Assert.IsFalse(CrewToCome.Heard(Vector3.zero, false), "nothing was told of them yet, and the middle of the map is near the village: they were left on the first island");
        Assert.IsFalse(new CrewToCome().ComesToTheHost("Wren", Vector3.zero, false, atHome));
        Assert.IsTrue(CrewToCome.Heard(new Vector3(840f, 1f, 950f), false));
        Assert.IsTrue(CrewToCome.Heard(Vector3.zero, true));
    }

    [Test]
    public void AFriendPutAshoreIsHeldUntilTheLandStandsOnTheirMachine()
    {
        Assert.IsTrue(CrewToCome.WaitsForTheLand(solidHere: false, landHigh: 6f, waited: 0f), "let go now they would swim under the hill for good");
        Assert.IsFalse(CrewToCome.WaitsForTheLand(solidHere: true, landHigh: 6f, waited: 3f));
        Assert.IsFalse(CrewToCome.WaitsForTheLand(solidHere: false, landHigh: float.NegativeInfinity, waited: 0f), "the host swims at sea");
        Assert.IsFalse(CrewToCome.WaitsForTheLand(solidHere: false, landHigh: -4f, waited: 0f));
        Assert.IsFalse(CrewToCome.WaitsForTheLand(solidHere: false, landHigh: 6f, waited: CrewToCome.LandWaitedFor));
        Assert.IsTrue(CrewToCome.WaitsForTheLand(solidHere: false, landHigh: 126f, waited: CrewToCome.LandWaitedFor, CrewToCome.OwnLandWaitedFor), "a slow machine raises the forest island in more than a minute, and its player waits on the hill they saved on");
        Assert.IsFalse(CrewToCome.WaitsForTheLand(solidHere: false, landHigh: 126f, waited: CrewToCome.OwnLandWaitedFor, CrewToCome.OwnLandWaitedFor));
    }

    [Test]
    public void AFriendIsPutBackOnlyWhereTheHostStillIs()
    {
        Assert.IsTrue(CrewToCome.StillNear(new Vector3(300f, 90f, 0f), Vector3.zero));
        Assert.IsFalse(CrewToCome.StillNear(new Vector3(3000f, 0f, 0f), Vector3.zero));
    }

    static WorldToSave Playing => new() { savesHere = true };

    [Test]
    public void AGameLeftWhileItsSaveIsStillWaitedForIsNotSavedOver()
    {
        var disk = new Disk();
        KeptSaves.Keep(disk, Json.Write(Now(3000f, false)));
        var fresh = Playing;
        fresh.waitsToGoOn = true;
        fresh.ownThere = SaveGame.Saved(disk, Own);
        Assert.IsFalse(fresh.ownThere, "a player who never pressed Save");
        if (fresh.ByQuit) SaveGame.Write(disk, Own, Now(3010f, false), Json);
        Assert.AreEqual(3000.0, KeptSaves.Read(disk, Own, Json, out _).world, "Quit from the menu, or the cross, in the first seconds of the next evening");
        Assert.AreEqual(WorldToSave.StillLoading, fresh.Refused, "nor by the menu's Save");
        Assert.IsFalse(fresh.AsItIsLeft);
        fresh.waitsToGoOn = false;
        fresh.loading = true;
        Assert.AreEqual(WorldToSave.StillLoading, fresh.Refused);
        Assert.IsFalse(fresh.ByQuit);
    }

    [Test]
    public void AFirstEveningLeftByTheWindowsCrossIsSavedAsItIsLeft()
    {
        var world = Playing;
        Assert.IsFalse(world.AsItIsLeft, "a look of a minute leaves no save");
        Assert.IsTrue(world.ByQuit, "but by the menu's Quit it does, as before");
        world.keptItself = true;
        Assert.IsTrue(world.AsItIsLeft, "minutes past the last keeping are not lost");
        world.ownThere = true;
        Assert.IsFalse(world.AsItIsLeft, "a save that was refused at the start is not written over unasked");
        world.asked = true;
        Assert.IsTrue(world.AsItIsLeft);
        world.leftAlready = true;
        Assert.IsFalse(world.AsItIsLeft, "nor twice, nor over the new game that has begun");
        world.leftAlready = false;
        world.friends = true;
        Assert.IsFalse(world.AsItIsLeft);
        Assert.IsFalse(world.ByQuit);
        Assert.AreEqual(WorldToSave.FriendsWorld, world.Refused);
        Assert.AreEqual(WorldToSave.NotSavedHere, new WorldToSave().Refused);
    }
}
