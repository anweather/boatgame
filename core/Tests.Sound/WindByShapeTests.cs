using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

// The wind where one stands, from the place's shape alone, on the peak's rough boxes (tools/peak-by-ear/shape.json): still behind the homes, blowing on the plank street, more at the Lip, most on the bridge between two pinnacles; turned round it leaves the street in the mountain's lee; open country has the open wind and a closed room next to none; and a town's sounds that come with the wind, the drop or the height come as they say, and are as they were for a town that says none of it.
public class WindByShapeTests
{
    static readonly double[] West = { -1.0, 0.0, 0.0 }, East = { 1.0, 0.0, 0.0 };
    static readonly Dictionary<string, object> Kept = (Dictionary<string, object>)PlainJson.Read(File.ReadAllText(Path.Combine(Root(), "tools", "peak-by-ear", "shape.json")));
    static readonly double[][][] Solid = ((Dictionary<string, object>)Kept["solid"]).Values.Select(b => ((List<object>)b).Select(D).ToArray()).ToArray();

    static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "core", "Tests.Sound"))) d = d.Parent;
        return d.FullName;
    }

    static double[] D(object v) => ((List<object>)v).Select(Convert.ToDouble).ToArray();

    static double Reach(double[][][] solid, double[] from, double[] way, double most)
    {
        double best = most;
        foreach (var b in solid)
        {
            double enter = 0.0, leave = most;
            for (int i = 0; i < 3 && enter <= leave; i++)
            {
                if (Math.Abs(way[i]) < 1e-9)
                {
                    if (from[i] < b[0][i] || from[i] > b[1][i]) leave = -1.0;
                    continue;
                }
                double s = (b[0][i] - from[i]) / way[i], t = (b[1][i] - from[i]) / way[i];
                enter = Math.Max(enter, Math.Min(s, t));
                leave = Math.Min(leave, Math.Max(s, t));
            }
            if (enter <= leave) best = Math.Min(best, enter);
        }
        return best;
    }

    static WindStood At(string key, double[] from)
    {
        var place = ((List<object>)Kept["places"]).Cast<Dictionary<string, object>>().First(p => (string)p["key"] == key);
        return WindByShape.At(D(place["at"]), from, (p, way, most) => Reach(Solid, p, way, most));
    }

    [Test]
    public void TheShapeAloneSaysWhereItBlows()
    {
        double homes = At("homes", West).speed, street = At("street", West).speed, lip = At("lip", West).speed, bridge = At("bridge", West).speed;
        TestContext.Progress.WriteLine($"homes {homes:0.00}, street {street:0.00}, lip {lip:0.00}, bridge {bridge:0.00}, lift {At("lift", West).speed:0.00}");
        Assert.Less(homes, 0.35);
        Assert.Greater(street, homes * 2.0);
        Assert.Greater(lip, street * 1.2);
        Assert.Greater(bridge, lip);
    }

    [Test]
    public void AtNightItComesDownOffTheMountainAndTheStreetLiesInItsLee()
    {
        Assert.Less(At("street", East).speed, 0.2);
        Assert.Greater(At("bridge", East).speed, 0.6);
    }

    [Test]
    public void OnlyTheEdgeHasTheDropRoundOnesFeet()
    {
        Assert.Greater(At("bridge", West).over, 0.45);
        Assert.Greater(At("lip", West).over, At("homes", West).over);
    }

    [Test]
    public void OpenCountryHasTheOpenWindAndAClosedRoomNextToNone()
    {
        double[] ear = { 0.0, 1.6, 0.0 };
        double Ground(double[] p, double[] way, double most) => way[1] < 0.0 ? Math.Min(most, p[1] / -way[1]) : most;
        Assert.AreEqual(1.0, WindByShape.At(ear, West, Ground).speed, 0.01);
        Assert.Less(WindByShape.At(ear, West, (p, way, most) => Math.Min(most, 2.0)).speed, 0.1);
    }

    static TownSounds One(Action<TownSounds.Sound> how)
    {
        var t = new TownSounds { town = "one", seed = 5 };
        t.clips["air"] = new TownSounds.Clip { loopFrom = 0.1, loopLong = 9.0 };
        var s = new TownSounds.Sound { name = "air", clip = "air", place = "round", level = 0.5 };
        how(s);
        t.sounds.Add(s);
        return t;
    }

    static double Loud(TownSounds town, double height, TownNow now) => TownHearing.Heard(town, new TownShape(), new[] { 0.0, height, 0.0 }, now).Select(v => v.loud).DefaultIfEmpty(0.0).Max();

    [Test]
    public void ASoundOfTheWindComesWithItAndFromWhereItBlows()
    {
        var town = One(s => s.air = new[] { 0.2, 1.0 });
        Assert.AreEqual(0.0, Loud(town, 0.0, new TownNow { air = 0.1 }));
        Assert.AreEqual(0.25, Loud(town, 0.0, new TownNow { air = 0.6 }), 1e-9);
        var from = TownHearing.Heard(town, new TownShape(), new[] { 3.0, 1.0, 4.0 }, new TownNow { air = 1.0, from = West })[0].at;
        Assert.AreEqual(3.0 - TownHearing.WindOff, from[0], 1e-9);
        var lee = One(s => s.air = new[] { 0.5, 0.1 });
        Assert.AreEqual(0.5, Loud(lee, 0.0, new TownNow { air = 0.05 }), 1e-9);
        Assert.AreEqual(0.0, Loud(lee, 0.0, new TownNow { air = 0.7 }));
    }

    [Test]
    public void ASoundOfAHeightIsHeardOnlyThere()
    {
        var town = One(s => s.high = new[] { new[] { 100.0, 0.0 }, new[] { 200.0, 1.0 }, new[] { 300.0, 0.0 } });
        Assert.AreEqual(0.0, Loud(town, 50.0, new TownNow()));
        Assert.AreEqual(0.25, Loud(town, 150.0, new TownNow()), 1e-9);
        Assert.AreEqual(0.5, Loud(town, 200.0, new TownNow()), 1e-9);
        Assert.AreEqual(0.0, Loud(town, 400.0, new TownNow()));
    }

    [Test]
    public void ASoundOfTheDropNeedsOne()
    {
        var town = One(s => s.over = true);
        Assert.AreEqual(0.0, Loud(town, 0.0, new TownNow()));
        Assert.AreEqual(0.35, Loud(town, 0.0, new TownNow { over = 0.7 }), 1e-9);
    }

    [Test]
    public void DropsScatteredRoundOneFallOnEverySideAsFarAsTheySay()
    {
        var town = One(s => (s.clip, s.scattered, s.every, s.loose) = ("drops", 2.0, 0.5, 0.9));
        town.clips["drops"] = new TownSounds.Clip { takes = new[] { new[] { 0.0, 0.3 }, new[] { 0.3, 0.3 } } };
        var ear = new[] { 10.0, 1.6, 20.0 };
        var at = Enumerable.Range(0, 400).SelectMany(i => TownHearing.Heard(town, new TownShape(), ear, new TownNow { clock = 900.0 + 0.3 * i })).Select(v => new[] { v.at[0] - 10.0, v.at[2] - 20.0 }).ToList();
        Assert.IsTrue(at.All(p => Math.Sqrt(p[0] * p[0] + p[1] * p[1]) is >= 2.0 and <= 5.0));
        Assert.IsTrue(new[] { at.Any(p => p[0] < -1.0), at.Any(p => p[0] > 1.0), at.Any(p => p[1] < -1.0), at.Any(p => p[1] > 1.0) }.All(b => b));
    }

    [Test]
    public void ATownThatSaysNothingOfTheWindIsAsItWas()
    {
        var town = One(s => { });
        Assert.AreEqual(Loud(town, 0.0, new TownNow()), Loud(town, 900.0, new TownNow { air = 1.3, over = 1.0, from = East }));
    }
}
