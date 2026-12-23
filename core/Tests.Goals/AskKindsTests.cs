// What each kind of ask earns the crew played by the core (#218): the rows add up to the tally of every ask together, no kind is paid or lapses more often than it is taken, a kept copy stays as it was, the kinds far over or under the rate they are meant to earn and those never offered or taken are named; and the table of them the pacing tables print.
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;

public class AskKindsTests
{
    static void Paid(AskKinds kinds, string kind, AskBoat boat, int coins, double minutes, double meant)
    {
        var row = kinds.Of(kind);
        int b = (int)boat;
        row.offered[b]++;
        row.taken[b]++;
        row.paid[b]++;
        row.coins[b] += coins;
        row.minutes[b] += minutes;
        row.meant[b] += meant;
    }

    [Test]
    public void TheKindsFarFromTheirRateAreNamed()
    {
        var kinds = new AskKinds();
        Paid(kinds, "catch", AskBoat.Raft, 30, 10.0, 10.0);
        Paid(kinds, "fetch", AskBoat.Canoe, 10, 10.0, 10.0);
        Paid(kinds, "supply", AskBoat.Raft, 4, 10.0, 10.0);
        Paid(kinds, "carry", AskBoat.Ship, 40, 10.0, 40.0);
        Paid(kinds, "weather", AskBoat.Ship, 30, 0.0, 0.0);
        kinds.Of("race").offered[0]++;
        CollectionAssert.AreEqual(new[] { "catch" }, kinds.OverMeant());
        CollectionAssert.AreEqual(new[] { "supply" }, kinds.UnderMeant());
        CollectionAssert.AreEqual(new[] { "weather" }, kinds.PaidForNoWay());
        CollectionAssert.AreEqual(new[] { "race" }, kinds.NeverTaken());
        CollectionAssert.AreEquivalent(new[] { "ferry", "find", "chart", "raise", "hunt", "sound", "gather", "market" }, kinds.NeverOffered());
        Assert.AreEqual(180.0, kinds.Of("catch").AnHour(AskBoat.Raft).Value, 1e-9);
        Assert.IsNull(kinds.Of("catch").AnHour(AskBoat.Ship));
    }

    [Test]
    public void ACopyStaysAsItWasAndTwoRunsAddTogether()
    {
        var kinds = new AskKinds();
        Paid(kinds, "catch", AskBoat.Raft, 30, 10.0, 10.0);
        var kept = kinds.Copy();
        Paid(kinds, "catch", AskBoat.Raft, 10, 10.0, 10.0);
        Assert.AreEqual(30, kept.Of("catch").AllEarned);
        kept.Add(kinds);
        Assert.AreEqual(70, kept.Of("catch").AllEarned);
        Assert.AreEqual(3, kept.Of("catch").paid[0]);
        Assert.AreEqual(140.0, kept.Of("catch").AllAnHour.Value, 1e-9);
    }
}

public partial class PlayedCrewTests
{
    static int All(CrewTally t, System.Func<AskKindRow, int[]> of) => t.kinds.Rows.Values.Sum(r => AskKindRow.Sum(of(r)));

    static long AllOf(CrewTally t, System.Func<AskKindRow, long[]> of) => t.kinds.Rows.Values.Sum(r => AskKindRow.Sum(of(r)));

    [Test]
    public void TheKindsOfAsksAddUpToTheTally()
    {
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var r = Play(seed, CrewPlays.Everything, 40);
            var t = r.c.tally;
            string who = $"seed {seed}";
            Assert.Greater(t.jobs, 0, who);
            Assert.AreEqual(t.jobs, All(t, x => x.paid), who);
            Assert.AreEqual(t.taken, All(t, x => x.taken), who);
            Assert.AreEqual(t.dropped, All(t, x => x.givenUp), who);
            Assert.AreEqual(t.askCoins, AllOf(t, x => x.coins), who);
            Assert.AreEqual(t.inKind, AllOf(t, x => x.goods), who);
            for (int b = 0; b < AskKindRow.Boats; b++) Assert.AreEqual(t.eraJobs[b], t.kinds.Rows.Values.Sum(x => x.paid[b]), $"{who}, {(AskBoat)b}");
            foreach (var kv in t.kinds.Rows)
            {
                var row = kv.Value;
                Assert.LessOrEqual(AskKindRow.Sum(row.taken), AskKindRow.Sum(row.offered), $"{who}, {kv.Key}");
                Assert.LessOrEqual(AskKindRow.Sum(row.paid) + AskKindRow.Sum(row.lapsed), AskKindRow.Sum(row.taken), $"{who}, {kv.Key}");
                if (kv.Key != "fetch") Assert.AreEqual(0, AskKindRow.Sum(row.handed), $"{who}, {kv.Key}: only a fetch hands over the crew's own goods");
            }
            var at40 = Snap(r, "everything", seed);
            Assert.AreNotSame(t.kinds, at40.t.kinds);
            TestContext.Out?.WriteLine(Kinds("everything", new List<Row> { at40 }));
        }
    }

    static string Num(double? n) => n.HasValue ? $"{n.Value:0}" : "-";

    static string Named(List<string> kinds) => kinds.Count == 0 ? "none" : string.Join(", ", kinds);

    static string Kinds(string who, List<Row> rows)
    {
        var all = new AskKinds();
        foreach (var r in rows) all.Add(r.t.kinds);
        double earned = System.Math.Max(1L, all.Rows.Values.Sum(r => r.AllEarned));
        double hours = rows.Sum(r => r.hours);
        string Times(string kind) => $"{kind} {all.Of(kind).AgainstMeant:0.0}";
        var sb = new StringBuilder($"What each kind of ask earned, {who}, {rows[0].hours:0} hours of play, seeds {string.Join(", ", rows.Select(r => r.seed))} together (bronze an hour of the minutes the crew's scoring said the ask added to its way, on the world's clock; times its rate is against a bronze a minute, {AskPace.Default.farRate:0} for work only the ship can do):\n");
        sb.Append("| kind | read on a board | taken | paid | given up | lapsed | coins | goods | its own goods handed over | minutes added | bronze an hour: raft | canoe | ship | all | times its rate | the same less its own goods | bronze an hour of play | % of the asks' pay |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var kv in all.Rows.OrderByDescending(x => x.Value.AllEarned))
        {
            var r = kv.Value;
            sb.Append($"| {kv.Key} | {AskKindRow.Sum(r.offered)} | {AskKindRow.Sum(r.taken)} | {AskKindRow.Sum(r.paid)} | {AskKindRow.Sum(r.givenUp)} | {AskKindRow.Sum(r.lapsed)} | {AskKindRow.Sum(r.coins)} | {AskKindRow.Sum(r.goods)} | {AskKindRow.Sum(r.handed)} | {AskKindRow.Sum(r.minutes):0}");
            for (int b = 0; b < AskKindRow.Boats; b++) sb.Append($" | {Num(r.AnHour((AskBoat)b))}{(r.paid[b] > 0 ? $" ({r.paid[b]})" : "")}");
            sb.Append($" | {Num(r.AllAnHour)} | {(r.AgainstMeant.HasValue ? $"{r.AgainstMeant:0.0}" : "-")} | {(r.KeptAgainstMeant.HasValue ? $"{r.KeptAgainstMeant:0.0}" : "-")} | {r.AllEarned / hours:0.0} | {r.AllEarned * 100.0 / earned:0.0} |\n");
        }
        sb.Append($"Over twice the rate they are meant to earn: {Named(all.OverMeant().ConvertAll(Times))}. Under half of it: {Named(all.UnderMeant().ConvertAll(Times))}. Paid for no minutes added: {Named(all.PaidForNoWay())}. Never offered: {Named(all.NeverOffered())}. Offered, never taken: {Named(all.NeverTaken())}.\n");
        return sb.ToString();
    }
}
