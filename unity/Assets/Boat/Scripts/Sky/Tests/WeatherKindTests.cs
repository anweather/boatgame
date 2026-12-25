using NUnit.Framework;
using UnityEngine;

// A kind of weather is one pattern (W01): a kind made here in the tests alone (Squalls, added to the list for these tests and taken out after) gets its settings in pace.json's text, on the command line, in weather.mjs's flags and tables and in a save with no other file changed; and the kinds moved onto the pattern keep what they did (their settings, names and signs, and no storm comes bare at the six B50 places).
[NonParallelizable, NUnit.Framework.Property("Alone", "adds a kind of weather to the list every weather fixture reads (WeatherKinds.Add)")]
public class WeatherKindTests
{
    const int Seed = 1;

    public sealed class Squalls : WeatherKind
    {
        public static readonly WeatherSetting Every = new("testSquallDays", 2f, 0.1f, 10f, "days between squalls", "squall every {0:0.#} d", 0.5f);
        public static readonly WeatherSetting Strength = new("testSquallStrength", 0.8f, 0f, 1f, "how strong a squall is", "squalls {0:0.##}", 0.1f);

        const float Lasts = 180f, Warns = 60f;

        static readonly WeatherSign[] signs = { new("a dark line on the water", 1f, 0.5f, true, true) };

        public override string Name => "test-squalls";

        public override int Order => 1000;

        public override WeatherSetting[] Settings => new[] { Every, Strength };

        public override WeatherSign[] Signs => signs;

        public override float Lead(PaceSettings pace) => Warns;

        static double Into(int seed, double world, PaceSettings pace)
        {
            double period = pace[Every] * pace.DaySeconds;
            return ((world + seed * 0.5 * period) % period + period) % period;
        }

        public override float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s) =>
            Into(seed, world, pace) < Lasts ? pace[Strength] : 0f;

        public override SignLevels ReadSigns(int seed, Vector2 place, double arrives, PaceSettings pace, WeatherCells.Systems s) =>
            (at, into) => into[0] = arrives - at <= Warns ? 1f : 0f;
    }

    static readonly Squalls kind = new();

    static void With(System.Action body)
    {
        WeatherKinds.Add(kind);
        try { body(); }
        finally { WeatherKinds.Remove(kind); }
    }

    [Test]
    public void ItIsListedWithItsDefaults()
    {
        With(() =>
        {
            Assert.AreSame(typeof(Squalls), WeatherKinds.Named("test-squalls").GetType());
            Assert.AreEqual(2f, PaceSettings.Default[Squalls.Every]);
            Assert.AreEqual(0.8f, PaceSettings.Default[Squalls.Strength]);
            Assert.AreEqual("-test-squall-days", Squalls.Every.Flag);
            var p = PaceSettings.Default;
            p[Squalls.Strength] = 7f;
            Assert.AreEqual(1f, p.Fit()[Squalls.Strength], "fitted to its range");
            Assert.AreNotEqual(PaceSettings.Default, p, "a change to it is a change to the pace the host sends");
        });
    }

    [Test]
    public void PaceJsonKeepsIt()
    {
        With(() =>
        {
            var p = PaceSettings.Default;
            p[Squalls.Every] = 3.5f;
            string text = p.ToJson();
            StringAssert.Contains("\"testSquallDays\": 3.5", text);
            var read = PaceSettings.FromJson(text, PaceSettings.Default, out bool any);
            Assert.IsTrue(any);
            Assert.AreEqual(p, read);
            var before = PaceSettings.FromJson("{\"dayMinutes\": 10.0, \"stormDays\": 3.0}", PaceSettings.Default, out _);
            Assert.AreEqual(2f, before[Squalls.Every], "a pace.json from before it: the default");
            Assert.AreEqual(3f, before[Storms.StormDays]);
        });
    }

    [Test]
    public void TheCommandLineSetsIt()
    {
        With(() =>
        {
            var p = PaceSettings.FromFlags(new[] { "-tour", "x", "-test-squall-days", "4", "-storm-days", "2.5", "-day-minutes", "12" }, "-", PaceSettings.Default, out bool any);
            Assert.IsTrue(any);
            Assert.AreEqual(4f, p[Squalls.Every]);
            Assert.AreEqual(2.5f, p[Storms.StormDays]);
            Assert.AreEqual(12f, p.dayMinutes);
        });
    }

    [Test]
    public void TheWeatherToolHasIt()
    {
        With(() =>
        {
            string said = "the default pace";
            var p = WeatherTables.Flagged(PaceSettings.Default, "--test-squall-strength 0.4", ref said);
            Assert.AreEqual(0.4f, p[Squalls.Strength], 1e-6f);
            StringAssert.Contains("changed by the flags", said);
            StringAssert.Contains("test-squalls|", WeatherTables.Kinds());
            StringAssert.Contains("testSquallDays -test-squall-days 2", WeatherTables.Kinds());
            var v = Ask("kind", "test-squalls", "village", "6", "1", "--test-squall-days", "1").Split('|');
            Assert.AreEqual("test-squalls", v[0]);
            Assert.AreEqual(6, int.Parse(v[7]), "a squall each day for 6 days");
            Assert.AreEqual("0", v[14], "none bare");
            Assert.AreEqual("0", v[15], "none out of order");
            Assert.That(double.Parse(v[16], System.Globalization.CultureInfo.InvariantCulture), Is.InRange(56.0, 60.0), "its sign a minute before");
            var weak = Ask("kind", "test-squalls", "village", "6", "0", "--test-squall-days", "1", "--test-squall-strength", "0.3").Split('|');
            Assert.AreEqual(0, int.Parse(weak[7]), "too weak to count");
        });
    }

    static string Ask(params string[] words) =>
        WeatherTables.Answer(words, Seed, PaceSettings.Default, "the default pace", Sky.DefaultLatitude, Sky.DefaultCloudBase, Sky.DefaultCloudTop, 0f, 0.0, null);

    [Test]
    public void TheKindsMovedOntoThePatternKeepTheirSettings()
    {
        With(() =>
        {
            var names = new System.Collections.Generic.List<string>();
            foreach (var k in WeatherKinds.All) names.Add(k.Name);
            CollectionAssert.IsSubsetOf(new[] { "storms", "stormy-seas", "home-waters", "breezes" }, names);
            Assert.Less(names.IndexOf("breezes"), names.IndexOf("test-squalls"), "one added comes after, so none moves");
            var d = PaceSettings.Default;
            Assert.AreEqual(2.25f, d[Storms.StormDays]);
            Assert.AreEqual(15f, d[Storms.SignMinutes]);
            Assert.AreEqual(0.2f, d[Storms.GreatShare]);
            Assert.AreEqual(56f, d[Storms.SeasKm]);
            Assert.AreEqual(6f, d[Storms.HomeKm]);
            Assert.AreEqual(0f, d[Storms.HomeShare]);
            Assert.AreEqual(3f, d[LandAndSeaBreeze.LandBreeze]);
            Assert.AreEqual(5.5f, d[LandAndSeaBreeze.LandBreezeMost]);
            Assert.AreEqual("-sea-breeze-from", LandAndSeaBreeze.SeaBreezeFrom.Flag);
            Assert.AreEqual("-seas-wide-km", Storms.SeasWideKm.Flag);
            var signs = Storms.Weather.Signs;
            Assert.AreEqual(new[] { "cirrus", "high veil", "grey veil", "towers" }, System.Array.ConvertAll(signs, x => x.name));
            for (int i = 1; i < signs.Length; i++) Assert.Less(signs[i].lead, signs[i - 1].lead, "in order, each nearer the storm");
        });
    }

#if !UNITY_EDITOR
    [Test, Category("Long")]
    public void NoStormComesBareAtTheSixPlaces()
    {
        foreach (var place in new[] { "village", "wreck", "crossing", "across20", "across40", "across60" })
        {
            var v = Ask("kind", "storms", place, "180", "0").Split('|');
            Assert.AreEqual("0", v[14], $"bare storms at {place}");
            Assert.AreEqual("0", v[15], $"storms with their signs out of order at {place}");
        }
    }
#endif

#if UNITY_EDITOR
    [Test]
    public void ASaveKeepsIt()
    {
        With(() =>
        {
            var p = PaceSettings.Default;
            p[Squalls.Every] = 6f;
            var save = new SaveGame { world = 500.0, pace = p.Record, weather = p.Kept() };
            string json = JsonUtility.ToJson(save);
            StringAssert.Contains("testSquallDays", json);
            var read = SaveGame.Parse(json, new UnitySaveJson(), out string problem);
            Assert.IsNull(problem);
            Assert.AreEqual(p, PaceSettings.Of(read.pace, read.weather));
            var older = SaveGame.Parse("{\"version\":7,\"world\":500.0,\"pace\":{\"dayMinutes\":10.0,\"startHour\":7.0,\"weatherPace\":2.0,\"weatherStart\":1234.5,\"stormDays\":2.5,\"stormMinutes\":5.0,\"signMinutes\":8.0,\"quietDays\":0.5}}", new UnitySaveJson(), out problem);
            Assert.IsNull(problem);
            Assert.AreEqual(2.5f, PaceSettings.Of(older.pace, older.weather)[Storms.StormDays], "a save from before kept its storms by their names");
            Assert.AreEqual(10f, older.pace.dayMinutes);
            Assert.IsFalse(PaceSettings.Of(older.pace, older.weather).KindGiven(kind), "and has none of a kind it did not know");
        });
    }
#endif
}
