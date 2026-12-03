using NUnit.Framework;
using UnityEngine;

// A chafed line parts (D23, B291): never unfrayed, never once eased; frayed and held hard, near 1 in 4 a minute over many lines; a danger from a fresh breeze up, its sheet hauled hard in 9 m/s loaded hard enough to part once frayed; its wear grows no faster once loaded to its full strength, so a sound line hauled hard takes ten minutes at the least to fray however hard the wind; parted, its sail lets fly, and knotted it sets again.
public class LineChafeTests
{
    const int Seed = 1;

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    static float Hold(LineChafe line, ChanceBook book, ref double now, float load, double seconds, float dt = 0.5f)
    {
        for (double t = 0; t < seconds && !line.Parted; t += dt)
        {
            now += dt;
            line.Step(book, now, dt, load * line.strength);
        }
        return line.Chafe;
    }

    [Test]
    public void ALineNeverPartsUnfrayedNorFrayedAndEased()
    {
        int frayedSeen = 0;
        for (long place = 0; place < 200; place++)
        {
            var book = new ChanceBook(Seed);
            var line = new LineChafe(place, 1000f);
            double now = 100.0 + place;
            float chafe = Hold(line, book, ref now, 0.8f, 700.0);
            Assert.Less(chafe, 1f, "held hard for under its fraying time");
            Assert.IsFalse(line.Frayed || line.Parted || book.IsWaiting, $"line {place}: unfrayed, nothing waits and it holds");
            for (int i = 0; i < 800 && !line.Frayed; i++)
            {
                now += 0.5;
                line.Step(book, now, 0.5f, line.strength);
            }
            if (!line.Frayed) continue;
            frayedSeen++;
            Hold(line, book, ref now, 0.45f, 3600.0);
            Assert.IsFalse(line.Parted, $"line {place}: frayed and eased under half its strength, it holds for an hour");
            Assert.IsFalse(line.Waiting(book), "eased, its moment passes");
        }
        Assert.Greater(frayedSeen, 150, "most frayed by their time at full load");
        Assert.AreEqual(0f, ChanceRule.ChafedLine.Odds(0.49f));
    }

    [Test]
    public void FrayedAndHeldHardItPartsNear1In4AMinute()
    {
        int lines = 3000, parted = 0;
        for (long place = 0; place < lines; place++)
        {
            var book = new ChanceBook(Seed);
            var line = new LineChafe(place, 1000f);
            double now = 50.0 + place * 0.7;
            while (!line.Waiting(book) && !line.Parted)
            {
                now += 1.0;
                line.Step(book, now, 1f, 0.75f * line.strength);
            }
            double began = book.IsWaiting ? book.Waiting.began : now;
            long last = ChanceBook.FirstTick(new ChanceMoment { kind = (int)ChanceKind.ChafedLine, place = place, began = began }) + 11;
            while (!line.Parted && now < last * ChanceBook.Tick)
            {
                now = System.Math.Min(now + 0.25, last * ChanceBook.Tick);
                line.Step(book, now, 0.25f, 0.75f * line.strength);
            }
            if (line.Parted) parted++;
        }
        float rate = parted / (float)lines;
        TestContext.Out?.WriteLine($"{lines} lines frayed and held at three quarters of their strength: {parted} parted in their first minute ({rate:0.000})");
        Assert.AreEqual(0.25f, rate, 0.03f, "near 1 in 4 a minute");
    }

    static float HauledHard(float wind, bool mastHolds = false)
    {
        var design = BoatDesign.Raft;
        if (mastHolds) design.mastStrength = 1e9f;
        var raft = new CoreBoat(design, new OpenSea(new SeaWaves()), Vector3.zero) { wind = new Vector3(wind, 0f, 0f) };
        raft.crew.Add(new Hand { Place = Vector3.zero });
        raft.LayOnSea();
        raft.step.Sails[0].sheet = 60f;
        for (int i = 0; i < 400; i++) raft.Tick();
        return raft.step.Sails[0].Force.magnitude;
    }

    [Test]
    public void FromAFreshBreezeUpAFrayedLineHauledHardMayPartAndASoundOneNever()
    {
        float strength = LineChafe.StrengthOf(BoatDesign.Raft), mast = BoatDesign.Raft.MastStrength / BoatDesign.Raft.MastArm;
        foreach (float wind in new[] { 6f, 9f, 13f, 17f })
        {
            float pull = HauledHard(wind), load = pull / strength;
            TestContext.Out?.WriteLine($"the raft's sheet hauled hard in {wind:0} m/s: {pull:0} N, {load:0.00} of its {strength:0} N ({pull / mast:0.00} of the mast's {mast:0} N, before), frayed {ChanceRule.ChafedLine.Odds(load):0.00} a minute that it parts");
        }
        float fresh = HauledHard(LineChafe.FreshBreeze) / strength;
        Assert.That(fresh, Is.InRange(0.6f, 0.9f), "a fresh breeze, hauled hard: loaded hard");
        Assert.That(ChanceRule.ChafedLine.Odds(fresh), Is.InRange(0.2f, 0.3f), "about 1 in 4 a minute once frayed");
        Assert.AreEqual(0f, ChanceRule.ChafedLine.Odds(HauledHard(6f) / strength), "a light wind: none");
        var book = new ChanceBook(Seed);
        var line = new LineChafe(7, strength);
        double now = 0.0;
        float seconds = 0f;
        while (!line.Frayed)
        {
            Assert.IsFalse(line.Parted || book.IsWaiting, "sound, it never parts and nothing waits");
            now += 1.0;
            seconds += 1f;
            line.Step(book, now, 1f, fresh * strength);
        }
        TestContext.Out?.WriteLine($"hauled hard in a fresh breeze it frays in {seconds / 60f:0} minutes");
        Hold(line, book, ref now, fresh, 7200.0);
        Assert.IsTrue(line.Parted, "frayed and hauled hard in a fresh breeze, in the end it parts");
    }

    static float FraysInBefore(float load) => load > LineChafe.ChafesFrom ? LineChafe.FraysAfter * (1f - LineChafe.ChafesFrom) / (load - LineChafe.ChafesFrom) : float.PositiveInfinity;

    [Test]
    public void HauledHardItTakesTenMinutesAtTheLeastToFrayHoweverHardTheWind()
    {
        float strength = LineChafe.StrengthOf(BoatDesign.Raft);
        TestContext.Out?.WriteLine("the raft's sheet hauled hard, her mast made to hold so the 25 m/s line is the sail's whole pull (her own mast breaks in it):");
        TestContext.Out?.WriteLine("| wind | the sheet's load | frays in, before | frays in, now (stepped) |");
        TestContext.Out?.WriteLine("|---|---|---|---|");
        foreach (float wind in new[] { 9f, 13f, 17f, 25f })
        {
            float load = HauledHard(wind, mastHolds: true) / strength;
            var book = new ChanceBook(Seed);
            var line = new LineChafe(11, strength);
            double now = 0.0;
            float seconds = 0f;
            while (!line.Frayed && seconds < 7200f)
            {
                now += 1.0;
                seconds += 1f;
                line.Step(book, now, 1f, load * strength);
            }
            TestContext.Out?.WriteLine($"| {wind:0} m/s | {load:0.00} | {FraysInBefore(load) / 60f:0.0} min | {seconds / 60f:0.0} min |");
            Assert.GreaterOrEqual(seconds, LineChafe.FraysAfter, $"{wind:0} m/s: ten minutes at the least");
            if (!float.IsPositiveInfinity(LineChafe.FraysIn(load))) Assert.AreEqual(LineChafe.FraysIn(load), seconds, 1.01f, "stepped as reckoned");
        }
        Assert.AreEqual(LineChafe.FraysAfter, LineChafe.FraysIn(1f), 1e-2f);
        Assert.AreEqual(LineChafe.FraysAfter, LineChafe.FraysIn(5f), 1e-2f, "beyond its strength, no faster");
        Assert.AreEqual(FraysInBefore(0.74f), LineChafe.FraysIn(0.74f), 1e-2f, "under its strength, as before");
    }

    [Test]
    public void PartedTheSailLetsFlyAndKnottedItSetsAgain()
    {
        var raft = new CoreBoat(BoatDesign.Raft, new OpenSea(new SeaWaves()), Vector3.zero) { wind = new Vector3(9f, 0f, 0f) };
        raft.crew.Add(new Hand { Place = Vector3.zero });
        raft.LayOnSea();
        var sail = raft.step.Sails[0];
        sail.sheet = 60f;
        var line = new LineChafe(0, LineChafe.StrengthOf(raft.design));
        for (int i = 0; i < 400; i++) raft.Tick();
        float set = sail.Force.magnitude;
        Assert.Greater(set, 50f, "the sail drives");
        sail.SheetParted = true;
        for (int i = 0; i < 4; i++) raft.Tick();
        Assert.AreEqual(0f, sail.Force.magnitude, "parted: it flogs and pushes nothing");
        Assert.IsFalse(line.Knot(), "a whole line needs no knot");
        var book = new ChanceBook(Seed);
        double now = 0.0;
        Hold(line, book, ref now, 0.9f, 7200.0);
        Assert.IsTrue(line.Parted, "frayed and held hard, in the end it parts");
        Assert.IsTrue(line.Knot());
        Assert.AreEqual(LineChafe.KnotTakes, line.Shortened, 1e-6f, "knotted, a little shorter");
        Assert.IsFalse(line.Frayed, "the frayed part cut out");
        sail.SheetParted = line.Parted;
        for (int i = 0; i < 400; i++) raft.Tick();
        TestContext.Out?.WriteLine($"the raft's sail in a 9 m/s beam wind: {set:0} N set ({line.Load(set):P0} of its sheet's {line.strength:0} N), 0 parted, {sail.Force.magnitude:0} N knotted");
        Assert.Greater(sail.Force.magnitude, 0.5f * set, "knotted, the sail sets again");
    }
}
