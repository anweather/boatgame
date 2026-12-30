using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The patches sent and saved (X17): the ship's whole set packed and unpacked gives the host's hash and steps on with it; a guest taking what changed four times a second, and one joining a minute into a fire, have the host's hash at every send and at 30, 60 and 120 s, the rules and the dials with it; a pack for another cut is refused; the save's text loads to the same hash, and a save with none or a broken one loads all dry and unburnt; the tables of bytes and times are PatchPackCostTests (Editor/Tests, timed, so in the Editor's folder).
public class PatchPackTests
{
    [Test]
    public void TheShipsWholeSetUnpacksToTheHostsHashAndStepsOnWithIt()
    {
        var host = BoatPatches.Ship();
        var fire = PatchPackCostTests.ShipAlight(host, 500);
        Assert.GreaterOrEqual(host.BurningCount, 500);
        var lower = PatchPackCostTests.Named(host, "lower deck");
        for (int i = lower.first; i < lower.first + 200; i++) host.Wet(i, i % 2 == 0 ? Wetness.Damp : Wetness.Soaked);
        fire.SpillPitch(host.PlaceOf(lower.first + 400), false);
        host.SetDials(lower, PatchDials.Flammable(1.5f));
        host.Rules = host.Rules.With(PatchRule.FirePace, 1.25f).With(PatchMaterial.Plank.name, "burnSeconds", 50f);
        var guest = BoatPatches.Ship();
        var taken = PatchPack.Take(guest, PatchPack.Whole(host));
        Assert.IsTrue(taken.whole);
        Assert.AreEqual(host.Hash(), guest.Hash(), "the joiner's patches are the host's");
        Assert.AreEqual(host.BurningCount, guest.BurningCount);
        Assert.AreEqual(host.Steps, guest.Steps);
        Assert.AreEqual(host.Seconds, guest.Seconds);
        Assert.AreEqual(host.Rules, guest.Rules, "the rules came with it");
        Assert.AreEqual(host.DialsOf(lower), guest.DialsOf(lower), "and the dials");
        for (int s = 0; s < 4 * 30; s++)
        {
            host.Step(0.6f);
            guest.Step(0.6f);
        }
        Assert.AreEqual(host.Hash(), guest.Hash(), "stepped on by both for 30 s, the same");
        TestContext.Out?.WriteLine($"the ship with {host.BurningCount} burning after 30 s more, the same hash on both: {host.Hash():x16}");
    }

    [Test]
    public void ASetsSaveWithoutItsClockIsTheSameAfterItStepsOnUnchanged()
    {
        var set = BoatPatches.Ship();
        var lower = PatchPackCostTests.Named(set, "lower deck");
        set.Wet(lower.first, Wetness.Soaked);
        string before = PatchPack.SaveText(set);
        set.Settle(set.Steps + 2, set.Seconds + 0.5);
        string after = PatchPack.SaveText(set);
        Assert.AreNotEqual(before, after, "its clock is in the save");
        Assert.AreEqual(PatchPack.WithoutClock(before), PatchPack.WithoutClock(after));
        set.Wet(lower.first + 1, Wetness.Soaked);
        Assert.AreNotEqual(PatchPack.WithoutClock(before), PatchPack.WithoutClock(PatchPack.SaveText(set)), "a patch changed is still seen");
        Assert.IsNull(PatchPack.Load(BoatPatches.Ship(), PatchPack.WithoutClock(after)), "and it still loads");
    }

    sealed class Run
    {
        public readonly Patches host = BoatPatches.Ship(), guest = BoatPatches.Ship();
        public readonly PatchFire fire;
        public readonly HostPatchShare sends, takes;
        public Patches joiner;
        public HostPatchShare joinerTakes;
        public long bytes;
        public int messages;

        public Run()
        {
            fire = new PatchFire(new PatchWeather(host));
            sends = new HostPatchShare(host, true);
            takes = new HostPatchShare(guest, false);
        }

        public void Send()
        {
            var m = sends.Due();
            if (m == null) return;
            bytes += m.Length;
            messages++;
            takes.Take(m);
            joinerTakes?.Take(m);
        }

        public void Join()
        {
            joiner = BoatPatches.Ship();
            joinerTakes = new HostPatchShare(joiner, false);
            joinerTakes.Take(sends.ForJoiner());
        }

        public void JoinSentToEveryone()
        {
            joiner = BoatPatches.Ship();
            joinerTakes = new HostPatchShare(joiner, false);
            var whole = sends.ForJoiner();
            takes.Take(whole);
            joinerTakes.Take(whole);
        }
    }

    [Test]
    public void AWholeSetSentToEveryCrewMemberIsNotFollowedByTheChangesItAlreadyHolds()
    {
        var run = new Run();
        var host = run.host;
        int lit = PatchPackCostTests.MastFoot(host);
        for (int s = 1; s <= 4 * 20; s++)
        {
            run.fire.HoldFlame(lit);
            run.fire.Step(new PatchAir(0f, 0.8f, Vector3.right * 4f));
            run.Send();
        }
        Assert.AreEqual(host.Hash(), run.guest.Hash(), "the guest has the host's patches before the join");
        run.fire.HoldFlame(lit);
        run.JoinSentToEveryone();
        run.Send();
        Assert.AreEqual(host.Hash(), run.guest.Hash(), "the guest already there has the host's patches after the join");
        Assert.AreEqual(host.Hash(), run.joiner.Hash(), "the one who joined has the host's patches");
        for (int s = 1; s <= 4 * 30; s++)
        {
            run.fire.HoldFlame(lit);
            run.fire.Step(new PatchAir(0f, 0.8f, Vector3.right * 4f));
            run.Send();
        }
        Assert.Greater(host.BurningCount, 0, "a fire burns");
        Assert.AreEqual(host.Hash(), run.guest.Hash(), "30 s on, the guest has the host's patches");
        Assert.AreEqual(host.Hash(), run.joiner.Hash(), "30 s on, the one who joined has them");
    }

    [Test]
    public void AfterTheHostLoadsAnOlderSaveTheNextSendBringsTheGuestToIt()
    {
        var host = BoatPatches.Dugout();
        var guest = BoatPatches.Dugout();
        var sends = new HostPatchShare(host, true);
        var takes = new HostPatchShare(guest, false);
        int lit = host.Count / 2;
        string saved = null;
        host.Light(lit);
        for (int s = 1; s <= 4 * 120; s++)
        {
            host.Step(0.5f);
            if (sends.Due() is { } m) takes.Take(m);
            if (s == 4 * 30) saved = PatchPack.SaveText(host);
        }
        Assert.AreEqual(host.Hash(), guest.Hash(), "before the load the guest has the host's patches");
        Assert.IsNull(PatchPack.Load(host, saved));
        host.Light(lit + 1);
        host.Step(0.5f);
        byte[] due = null;
        for (int s = 0; s < 4 && due == null; s++)
        {
            due = sends.Due();
            if (due == null) host.Step(0.5f);
        }
        Assert.IsNotNull(due, "within one send after the load the host sends");
        takes.Take(due);
        Assert.AreEqual(host.Hash(), guest.Hash(), "and the guest has the loaded patches");
        Assert.AreEqual(host.Seconds, guest.Seconds, "on the loaded clock");
        PatchPack.Clear(host);
        due = sends.Due();
        Assert.IsNotNull(due, "a load of a save with none sends at once");
        takes.Take(due);
        Assert.AreEqual(host.Hash(), guest.Hash(), "and the guest's patches are all dry");
    }

    [Test]
    public void AGuestAndOneWhoJoinsAMinuteInHaveTheHostsPatchesAtEverySend()
    {
        var run = new Run();
        Assert.IsFalse(run.takes.WorksThemOut);
        Assert.IsTrue(run.sends.WorksThemOut);
        var host = run.host;
        int lit = PatchPackCostTests.MastFoot(host);
        var main = PatchPackCostTests.Named(host, "main deck");
        var checks = new Dictionary<int, ulong>();
        int agreed = 0;
        for (int s = 1; s <= 4 * 120; s++)
        {
            if (s <= 4 * 30) run.fire.HoldFlame(lit);
            if (s == 4 * 90) run.fire.weather.Bucket(host.PlaceOf(lit));
            if (s == 4 * 30) host.Rules = host.Rules.With(PatchRule.FirePace, 1.5f);
            if (s == 4 * 45) host.SetDials(main, PatchDials.Flammable(1.25f));
            if (s == 4 * 60) run.Join();
            run.fire.Step(new PatchAir(s > 4 * 90 && s < 4 * 100 ? 0.5f : 0f, 0.8f, Vector3.right * 4f));
            run.Send();
            if (s % 4 == 0)
            {
                Assert.AreEqual(host.Hash(), run.guest.Hash(), $"at {s / 4} s the guest has the host's patches");
                if (run.joiner != null) Assert.AreEqual(host.Hash(), run.joiner.Hash(), $"at {s / 4} s one who joined at 60 s has them");
                agreed++;
            }
            if (s == 4 * 30 || s == 4 * 60 || s == 4 * 120) checks[s / 4] = host.Hash();
        }
        Assert.AreEqual(host.Rules, run.guest.Rules);
        Assert.AreEqual(host.Rules, run.joiner.Rules);
        Assert.AreEqual(PatchDials.Flammable(1.25f), run.guest.DialsOf(main));
        Assert.Greater(host.CountOf(host.Caught), 50, "the fire took");
        Assert.AreEqual(host.BurningCount, run.guest.BurningCount);
        TestContext.Out?.WriteLine($"the host, the guest and one who joined at 60 s agreed at all {agreed} seconds; host's hash at 30 s {checks[30]:x16}, 60 s {checks[60]:x16}, 120 s {checks[120]:x16}; {run.messages} messages, {run.bytes} bytes");
    }

    [Test]
    public void NothingChangedSendsNothingAndAGuestSendsNothing()
    {
        var run = new Run();
        for (int s = 0; s < 8; s++)
        {
            run.host.Step(0f);
            run.Send();
        }
        Assert.AreEqual(0, run.messages, "a dry ship in a calm night changes nothing");
        Assert.IsNull(run.takes.Due(), "a guest works nothing out and sends nothing");
        Assert.IsNull(run.takes.ForJoiner());
    }

    [Test]
    public void ABrokenPatchGoesInTheChangesTheWholeSetAndTheSave()
    {
        var host = BoatPatches.Ship();
        var guest = BoatPatches.Ship();
        var before = host.Hash();
        var since = PatchPack.Snapshot(host);
        var mast = MastLightning.MastSkin(host, 0);
        for (int i = mast.End - 12; i < mast.End; i++)
        {
            host.Wet(i, Wetness.Soaked);
            host.Break(i);
        }
        Assert.AreNotEqual(before, host.Hash(), "broken is in the hash");
        PatchPack.Take(guest, PatchPack.Changes(host, since));
        Assert.AreEqual(host.Hash(), guest.Hash(), "the changes carry it");
        Assert.IsTrue(guest.Broken(mast.End - 1));
        Assert.IsFalse(guest.Broken(mast.End - 13));
        var joiner = BoatPatches.Ship();
        PatchPack.Take(joiner, PatchPack.Whole(host));
        Assert.AreEqual(host.Hash(), joiner.Hash(), "the whole set carries it");
        var loaded = BoatPatches.Ship();
        Assert.IsNull(PatchPack.Load(loaded, PatchPack.SaveText(host)));
        Assert.AreEqual(host.Hash(), loaded.Hash(), "the save carries it");
        var mended = PatchPack.Snapshot(guest);
        Assert.IsFalse(guest.Light(mast.End - 1), "a broken patch never lights");
        Assert.IsFalse(PatchPack.AnyChange(guest, mended));
    }

    [Test]
    public void APackForAnotherCutOrBrokenIsRefused()
    {
        var raft = BoatPatches.Raft();
        var ship = BoatPatches.Ship();
        Assert.Throws<System.FormatException>(() => PatchPack.Take(ship, PatchPack.Whole(raft)));
        var whole = PatchPack.Whole(ship);
        Assert.Throws<System.FormatException>(() => PatchPack.Take(ship, whole.Take(whole.Length - 1).ToArray()));
        var other = (byte[])whole.Clone();
        other[0] = PatchPack.Version + 1;
        Assert.Throws<System.FormatException>(() => PatchPack.Take(ship, other));
    }

    [Test]
    public void TheSavesTextLoadsToTheSameHashAndASaveWithNoneIsAllDry()
    {
        var json = new SaveJson();
        var ship = BoatPatches.Ship();
        var hut = BuildingPatches.Hut(HutPlan.Of(1, Vector3.zero, 30f, 0));
        PatchPackCostTests.ShipAlight(ship, 300);
        PatchPackCostTests.SoakDecks(ship);
        for (int s = 0; s < 20; s++) ship.Step(Patches.Drying(1f, 9f));
        ship.SetDials(PatchPackCostTests.Named(ship, "lower deck"), new PatchDials(0.5f, 1f, 2f));
        hut.Light(hut.Count / 2);
        for (int s = 0; s < 40; s++) hut.Step(0f);
        var save = new SaveGame();
        save.patches.Add(new SaveGame.PatchesSaved { thing = "the ship", state = PatchPack.SaveText(ship), dials = ship.DialsRecord() });
        save.patches.Add(new SaveGame.PatchesSaved { thing = "a hut", state = PatchPack.SaveText(hut), dials = hut.DialsRecord() });
        string text = json.Write(save);
        var read = SaveGame.Parse(text, json, out string problem);
        Assert.IsNull(problem);
        var ship2 = BoatPatches.Ship();
        var hut2 = BuildingPatches.Hut(HutPlan.Of(1, Vector3.zero, 30f, 0));
        var savedShip = read.PatchesOf("the ship");
        ship2.UseDials(savedShip.dials);
        Assert.IsNull(PatchPack.Load(ship2, savedShip.state));
        Assert.IsNull(PatchPack.Load(hut2, read.PatchesOf("a hut").state));
        Assert.AreEqual(ship.Hash(), ship2.Hash(), "the ship loads as she was saved");
        Assert.AreEqual(hut.Hash(), hut2.Hash(), "and the hut");
        Assert.AreEqual(ship.DialsOf(PatchPackCostTests.Named(ship, "lower deck")), ship2.DialsOf(PatchPackCostTests.Named(ship2, "lower deck")), "with her dials");
        var fresh = BoatPatches.Ship().Hash();
        var old = SaveGame.Parse("{\"version\":17,\"world\":5.0}", json, out problem);
        Assert.IsNull(problem);
        Assert.IsNull(old.PatchesOf("the ship"));
        var loaded = BoatPatches.Ship();
        PatchPackCostTests.ShipAlight(loaded, 10);
        Assert.IsNull(PatchPack.Load(loaded, old.PatchesOf("the ship")?.state));
        Assert.AreEqual(fresh, loaded.Hash(), "a save from before the patches loads all dry and unburnt");
        Assert.AreEqual(0, loaded.BurningCount);
        PatchPackCostTests.ShipAlight(loaded, 10);
        Assert.IsNotNull(PatchPack.Load(loaded, PatchPack.SaveText(BoatPatches.Raft())), "a raft's patches are not the ship's");
        Assert.AreEqual(fresh, loaded.Hash(), "and leave her all dry");
        Assert.IsNotNull(PatchPack.Load(loaded, "not*patches"));
        TestContext.Out?.WriteLine($"the save's text: the ship's {savedShip.state.Length} characters, the hut's {read.PatchesOf("a hut").state.Length}; the whole save {text.Length}");
    }
}
