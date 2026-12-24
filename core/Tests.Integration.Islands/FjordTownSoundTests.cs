using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The fjord town's homes heard (Resources/TownSound/fjord-town.json, laid by tools/sound/town.mjs from fjord-spots): every fire, tall clock and warm room of its own plan has its sound where it stands, a fire is heard in its own room and not from the next house, and when the homes are laid again this fails until the sounds are.
public class FjordTownSoundTests
{
    static readonly Lazy<TownSounds> town = new(() => TownSounds.Read(File.ReadAllText(Path.Combine(IslandsKeptInTheCore.Root(), "unity", "Assets", "Resources", "TownSound", "fjord-town.json"))));

    static int Of(string name) => town.Value.sounds.FindIndex(s => s.name == name);

    static double[] P(Vector3 v) => new double[] { v.x, v.y, v.z };

    [Test]
    public void EverySoundStandsWhereItsThingStands()
    {
        foreach (var (name, what) in new[] { ("the stoves", FjordFolk.Fire), ("a tall clock", FjordFolk.Clock), ("the boards give", FjordFolk.Room), ("wind at the boards", FjordFolk.Room) })
        {
            var at = town.Value.sounds[Of(name)].at;
            var stands = FjordFolk.Heard().Where(h => h.what == what).ToList();
            Assert.AreEqual(stands.Count, at.Length, name);
            for (int i = 0; i < at.Length; i++) Assert.Less(Vector3.Distance(stands[i].at, new Vector3((float)at[i][0], (float)at[i][1], (float)at[i][2])), 0.05f, $"{name}, {stands[i].home}");
        }
    }

    [Test]
    public void EveryHomesFireIsHeardInItAndHardlyFromTheStreet()
    {
        int fire = Of("the stoves");
        foreach (var h in FjordFolk.Heard().Where(h => h.what == FjordFolk.Fire))
        {
            var shape = new TownShape();
            shape.rooms.Add(new TownShape.Room(P(h.at - Vector3.up), new[] { 2.5, 2.6, 2.5 }, 0.0, 1.0, Array.Empty<double[]>()));
            var now = new TownNow { clock = 3.0, hour = 19.0 };
            double Loud(Vector3 ear) => TownHearing.Heard(town.Value, shape, P(ear), now).Where(v => v.sound == fire).Select(v => v.loud).DefaultIfEmpty(0.0).Max();
            double within = Loud(h.at + new Vector3(1.5f, 0.6f, 0f)), without = Loud(h.at + new Vector3(12f, 0.6f, 0f));
            Assert.Greater(within, 0.25, h.home);
            Assert.Less(without, within * 0.35, h.home);
        }
    }

    [Test]
    public void AClockTicksOnlyWhereOneStands()
    {
        var clocks = FjordFolk.Heard().Where(h => h.what == FjordFolk.Clock).Select(h => h.home).ToList();
        CollectionAssert.AreEquivalent(FjordHousehold.All.Where(h => h.own == "a clock taller than a man").Select(h => h.home), clocks);
        Assert.Greater(clocks.Count, 0);
    }
}
