using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The patches sent and saved, in bytes and milliseconds (X17): the ship's whole set dry, with her decks soaked and with 500 burning, for one who joins and for the save; a fire grown from 1 to 500 burning patches in two minutes and one left to the file's numbers, what changed sent four times a second, the bytes each second and the time to pack and unpack a send; her soaked decks drying. Timed, so in the Editor's folder; the core runs it too. The patches' own checks: PatchPackTests (core/Tests).
public class PatchPackCostTests
{
    internal static Patches.Skin Named(Patches set, string name) => set.Skins.First(s => s.name == name);

    internal static int Nearest(Patches set, Patches.Skin skin, Vector3 to)
    {
        int best = -1;
        float d = float.MaxValue;
        for (int i = skin.first; i < skin.End; i++)
        {
            float e = (set.PlaceOf(i) - to).sqrMagnitude;
            if (e < d)
            {
                d = e;
                best = i;
            }
        }
        return best;
    }

    internal static int MastFoot(Patches set)
    {
        var m = ShipPlan.MainMast;
        return Nearest(set, Named(set, "main deck"), new Vector3(0f, ShipPlan.MainDeck, m.z - m.diameter * 0.5f - 0.15f));
    }

    internal static void SoakDecks(Patches set)
    {
        foreach (var s in set.Skins.Where(s => s.name.Contains("deck")))
            for (int i = s.first; i < s.End; i++) set.Wet(i, Wetness.Soaked);
    }

    internal static PatchFire ShipAlight(Patches set, int burning, int mostSteps = 4 * 600)
    {
        var fire = new PatchFire(new PatchWeather(set));
        set.Light(MastFoot(set));
        for (int s = 0; s < mostSteps && set.BurningCount < burning; s++) fire.Step(new PatchAir(0f, 0f, Vector3.zero));
        return fire;
    }

    static double Ms(System.Action a, int times)
    {
        a();
        var w = Stopwatch.StartNew();
        for (int k = 0; k < times; k++) a();
        return w.Elapsed.TotalMilliseconds / times;
    }

    [Test]
    public void TheBytesAndTimesSentAndSaved()
    {
        var into = BoatPatches.Ship();
        string Row(string what, Patches set)
        {
            byte[] whole = PatchPack.Whole(set);
            byte[] bare = PatchPack.Whole(set, false, false);
            double pack = Ms(() => PatchPack.Whole(set), 10), unpack = Ms(() => PatchPack.Take(into, whole), 10);
            Assert.AreEqual(set.Hash(), into.Hash(), what);
            return $"| {what} | {set.BurningCount} | {bare.Length:N0} | {whole.Length:N0} | {PatchPack.SaveText(set).Length:N0} | {pack:0.00} | {unpack:0.00} |";
        }
        var dry = BoatPatches.Ship();
        var soaked = BoatPatches.Ship();
        SoakDecks(soaked);
        var alight = BoatPatches.Ship();
        ShipAlight(alight, 500);
        alight.Rules = alight.Rules.With(PatchRule.FirePace, 1.5f);
        alight.SetDials(Named(alight, "main deck"), PatchDials.Flammable(2f));
        TestContext.Out?.WriteLine($"the ship's whole set ({dry.Count:N0} patches) for one who joins and for the save; the rules and dials add {PatchPack.Whole(alight).Length - PatchPack.Whole(alight, false, false).Length} bytes when two numbers and a skin's dials differ from the file's");
        TestContext.Out?.WriteLine("| the ship | burning | bytes | with rules and dials | save's characters | pack, ms | unpack, ms |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|---|---|");
        TestContext.Out?.WriteLine(Row("all dry", dry));
        TestContext.Out?.WriteLine(Row("her decks soaked", soaked));
        TestContext.Out?.WriteLine(Row($"{alight.BurningCount} patches burning", alight));
        Assert.Less(PatchPack.Whole(dry).Length, 200, "a dry ship is next to nothing");

        Grow(true);
        Grow(false);
        var dries = BoatPatches.Ship();
        SoakDecks(dries);
        var dryShare = new HostPatchShare(dries, true);
        var dryGuest = BoatPatches.Ship();
        var dryTakes = new HostPatchShare(dryGuest, false);
        dryTakes.Take(dryShare.ForJoiner());
        dryShare.Due();
        long dryBytes = 0;
        for (int s = 1; s <= 4 * 10; s++)
        {
            dries.Step(Patches.Drying(1f, 9f));
            var m = dryShare.Due();
            if (m == null) continue;
            dryBytes += m.Length;
            dryTakes.Take(m);
        }
        Assert.AreEqual(dries.Hash(), dryGuest.Hash());
        Assert.Less(dryBytes / 10.0, 1000.0, "a deck drying is sent a run at a time, not a patch at a time");
        TestContext.Out?.WriteLine($"her decks soaked and drying in full sun and a fresh breeze: {dryBytes / 10.0:N0} bytes a second (the drying clocks of a run of patches sent as one number)");
    }

    const float HeldBack = 0.1f;

    static void Grow(bool driven)
    {
        var host = BoatPatches.Ship();
        var fire = new PatchFire(new PatchWeather(host));
        var share = new HostPatchShare(host, true);
        var guest = BoatPatches.Ship();
        var takes = new HostPatchShare(guest, false);
        int foot = MastFoot(host);
        var order = Enumerable.Range(0, host.Count).OrderBy(i => (host.PlaceOf(i) - host.PlaceOf(foot)).sqrMagnitude).ToList();
        if (driven) host.Dials = new PatchDials(HeldBack, 1f, 1f);
        host.Light(foot);
        int next = 1;
        long second = 0, most = 0, all = 0, at500 = 0;
        double packMs = 0, unpackMs = 0, packMost = 0, pSecond = 0, uSecond = 0;
        int sends = 0, sSecond = 0;
        var w = new Stopwatch();
        TestContext.Out?.WriteLine("");
        TestContext.Out?.WriteLine(driven
            ? "a fire made to grow from 1 to 500 burning patches in two minutes round the foot of the main mast (lit by hand nearest first, nothing catching by itself, its neighbours warmed as by a fire), what changed sent four times a second:"
            : "a fire lit at the foot of the main mast by the file's numbers, dry, no wind, nobody at it (it has 500 burning in about 35 s), what changed sent four times a second:");
        TestContext.Out?.WriteLine("| at | burning | caught | bytes that second | pack, ms a send | unpack, ms a send |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|---|");
        for (int s = 1; s <= 4 * 120; s++)
        {
            if (driven)
            {
                int want = 1 + 499 * s / (4 * 120);
                while (host.BurningCount < want && next < order.Count)
                    host.Light(order[next++]);
            }
            fire.Step(new PatchAir(0f, 0f, Vector3.zero));
            w.Restart();
            var m = share.Due();
            double p = w.Elapsed.TotalMilliseconds;
            if (m != null)
            {
                w.Restart();
                takes.Take(m);
                double u = w.Elapsed.TotalMilliseconds;
                second += m.Length;
                all += m.Length;
                sends++;
                sSecond++;
                packMs += p;
                unpackMs += u;
                pSecond += p;
                uSecond += u;
                packMost = System.Math.Max(packMost, p);
            }
            if (s % 4 == 0)
            {
                int t = s / 4;
                if (t % 10 == 0 || t == 1)
                    TestContext.Out?.WriteLine($"| {t} s | {host.BurningCount} | {host.CountOf(host.Caught)} | {second:N0} | {(sSecond > 0 ? pSecond / sSecond : 0):0.00} | {(sSecond > 0 ? uSecond / sSecond : 0):0.00} |");
                if (at500 == 0 && host.BurningCount >= 500) at500 = second;
                most = System.Math.Max(most, second);
                second = 0;
                pSecond = uSecond = 0;
                sSecond = 0;
            }
        }
        Assert.AreEqual(host.Hash(), guest.Hash());
        if (driven) Assert.That(host.BurningCount, Is.InRange(450, 520), "the fire grew to about 500");
        TestContext.Out?.WriteLine($"two minutes: {all:N0} bytes in {sends} sends, {all / 120.0:N0} a second on the whole, {most:N0} in the worst second{(at500 > 0 ? $", {at500:N0} in the second it first had 500 burning" : "")}; packing {packMs / sends:0.00} ms a send (at most {packMost:0.00}), unpacking {unpackMs / sends:0.00}");
    }
}
