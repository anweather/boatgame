using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

// A town's own sounds as the game hears them (-town-sound): the same as the walk page's at sixty places and hours, never more than twelve, no stroke the same twice running, the market loud at dusk and nearly still by night, a wall dulls and a door lets through, and the clips the plain file names are there and small.
public class TownHearingTests
{
    static readonly string Kept = Path.Combine(Root(), "unity", "Assets", "Resources", "TownSound");
    static readonly TownSounds Town = TownSounds.Read(File.ReadAllText(Path.Combine(Kept, "cap-landing.json")));
    static readonly Dictionary<string, object> Twin = (Dictionary<string, object>)PlainJson.Read(File.ReadAllText(Path.Combine(Root(), "core", "Tests.Sound", "town-hearing.json")));
    static readonly TownShape Shape = Shaped();
    static readonly double[] InMarket = { 294.0, 9.4, 189.0 }, OnQuay = { 299.6, 3.0, 108.5 };

    static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "core", "Tests.Sound"))) d = d.Parent;
        return d.FullName;
    }

    static List<object> L(object v) => (List<object>)v;

    static double[] D(object v) => L(v).Select(Convert.ToDouble).ToArray();

    static TownShape Shaped()
    {
        var o = (Dictionary<string, object>)Twin["shape"];
        var s = new TownShape();
        foreach (Dictionary<string, object> r in L(o["rooms"])) s.rooms.Add(new TownShape.Room(D(r["at"]), D(r["size"]), D(r["turn"])[0], D(r["turn"])[1], L(r["doors"]).Select(D).ToArray()));
        foreach (var c in L(o["canopies"])) s.canopies.Add(D(c));
        return s;
    }

    static List<TownVoice> At(double[] ear, double hour, double clock = 40000.0) => TownHearing.Heard(Town, Shape, ear, new TownNow { clock = clock, hour = hour });

    static double Loudest(List<TownVoice> heard, string clip) => heard.Where(h => h.clip == clip).Select(h => h.loud).DefaultIfEmpty(0.0).Max();

    [Test]
    public void ThePageAndTheGameHearTheSame()
    {
        int voices = 0;
        foreach (Dictionary<string, object> row in L(Twin["rows"]))
        {
            var heard = TownHearing.Heard(Town, Shape, D(row["ear"]), new TownNow { clock = (double)row["clock"], hour = (double)row["hour"], wet = (double)row["wet"] });
            var page = L(row["heard"]).Select(L).ToList();
            Assert.AreEqual(string.Join(", ", page.Select(p => (string)p[0])), string.Join(", ", heard.Select(h => h.Key)));
            for (int i = 0; i < page.Count; i++)
            {
                var h = heard[i];
                Assert.AreEqual((string)page[i][1], h.clip);
                var ours = new[] { h.loud, h.dull, h.wet, h.take, h.pitch, h.at[0], h.at[1], h.at[2] };
                for (int k = 0; k < ours.Length; k++) Assert.AreEqual((double)page[i][k + 2], ours[k], 1e-6, $"{h.Key}: {k}");
                voices++;
            }
        }
        Assert.Greater(voices, 200);
    }

    [Test]
    public void NeverMoreThanTwelveAndTheLoudestFirst()
    {
        for (int i = 0; i < 200; i++)
        {
            var heard = At(InMarket, 18.6, 40000.0 + 0.7 * i);
            Assert.LessOrEqual(heard.Count, TownHearing.Most);
            for (int k = 1; k < heard.Count; k++) Assert.LessOrEqual(heard[k].loud, heard[k - 1].loud);
        }
    }

    [Test]
    public void NoStrokeIsTheSameTwiceRunning()
    {
        for (int i = 0; i < Town.sounds.Count; i++)
        {
            var s = Town.sounds[i];
            if (s.walks != null || Town.clips[s.clip].Loops || Town.clips[s.clip].takes.Length < 2) continue;
            var struck = TownHearing.Strokes(Town, i, 0, 1000.0, 5000.0, new TownNow { hour = s.hours == null ? 12.0 : s.hours.OrderByDescending(h => h[1]).First()[0], wet = 1.0 });
            Assert.Greater(struck.Count, 5, s.name);
            for (int k = 1; k < struck.Count; k++)
                if (struck[k].k == struck[k - 1].k + 1) Assert.AreNotEqual(struck[k].take, struck[k - 1].take, s.name);
        }
    }

    [Test]
    public void TheMarketIsLoudAtDuskLowByDayAndStillAtNight()
    {
        double dusk = Loudest(At(InMarket, 18.6), "market"), noon = Loudest(At(InMarket, 11.5), "market"), quay = Loudest(At(OnQuay, 18.6), "market");
        Assert.Greater(dusk, 3.0 * noon);
        Assert.Greater(noon, 0.05);
        Assert.Greater(dusk, 6.0 * quay);
        Assert.AreEqual(0.0, Loudest(At(InMarket, 2.0), "market"));
        Assert.Less(At(InMarket, 2.0).Max(h => h.loud), 0.2);
    }

    [Test]
    public void AWallDullsAndADoorLetsThrough()
    {
        var room = Shape.rooms.OrderBy(r => Math.Abs(r.at[0] - 274.4) + Math.Abs(r.at[1] - 7.9) + Math.Abs(r.at[2] - 203.1)).First();
        double[] back = { room.at[0] - 2.0, room.at[1] + 1.6, room.at[2] }, door = { room.doors[0][0] - 0.6, room.at[1] + 1.6, room.doors[0][2] }, market = { 294.0, 9.4, 191.0 };
        Assert.Greater(TownHearing.Dulled(Shape, back, market), 0.6);
        Assert.Less(TownHearing.Dulled(Shape, door, market), 0.45);
        Assert.AreEqual(0.0, TownHearing.Dulled(Shape, InMarket, market));
        Assert.Less(TownHearing.Cutoff(TownHearing.Dulled(Shape, back, market)), 2000.0);
    }

    [Test]
    public void TheClipsAreThereAndUnderThreeMegabytes()
    {
        long all = 0;
        foreach (var s in Town.sounds) Assert.IsTrue(Town.clips.ContainsKey(s.clip), s.name);
        foreach (var c in Town.clips.Values) all += new FileInfo(Path.Combine(Kept, c.file)).Length;
        Assert.Less(all, 3000000);
    }

    [Test]
    public void AFaultInAFileSaysWhere()
    {
        Assert.Throws<FormatException>(() => PlainJson.Read("{\"a\": [1, 2}"));
        Assert.AreEqual("\u00e9\n", ((List<object>)PlainJson.Read("[\"\\u00e9\\n\", null, true]"))[0]);
    }
}
