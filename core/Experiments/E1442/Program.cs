// Experiment #1442: would heat that passes from one burning thing to the next, more strongly downwind, make fire a danger a crew reads? The raft beside the moored ship and two huts side by side on the game's own patches and clock, the share of a burning patch's heat looked for over a wide range against the bar in the README, then the winds and gaps, a raft poled off, the starting village a hut at a time, and what the step costs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

static class Program
{
    static readonly StringBuilder page = new();

    static void Say(string s)
    {
        Console.WriteLine(s);
        page.AppendLine(s);
    }

    static string T(float s) => float.IsNaN(s) ? "never" : s < 60f ? $"{s:0} s" : $"{s / 60f:0.0} min";

    static string Row(Told t) => $"{T(t.lit)} | {T(t.smoke)} | {T(t.caught)} | {(t.Catches ? $"{t.Warning:0} s" : "-")} | {T(t.alight)} | {t.first}";

    static T[] Each<T>(int n, Func<int, T> run)
    {
        var all = new T[n];
        Parallel.For(0, n, i => all[i] = run(i));
        return all;
    }

    static void Scan(float reach, float down, float up)
    {
        float[] shares = { 0.0025f, 0.005f, 0.0075f, 0.01f, 0.015f, 0.02f, 0.03f, 0.05f, 0.1f, 0.2f, 0.4f };
        Say($"\n### The share looked for, reach {reach:0.0#} m, downwind {down:0.0#}, upwind {up:0.0#}, a fresh wind (8 m/s)\n");
        Say("| share | 1. raft to windward: lit, her side smokes, catches, warning, a square metre alight, where | 2. raft to leeward catches | 3. huts 2 m apart: lit, smokes, catches, warning, a square metre alight, where | 4. rained on 12 min catches |");
        Say("|---|---|---|---|---|");
        var runs = Each(shares.Length * 4, k =>
        {
            var d = new CrossDials(reach, shares[k / 4], down, up);
            return (k % 4) switch
            {
                0 => Bench.RaftAndShip(d, 0.5f, Vector3.right * Bench.Fresh),
                1 => Bench.RaftAndShip(d, 0.5f, Vector3.left * Bench.Fresh),
                2 => Bench.Huts(d, 2f, Vector3.right * Bench.Fresh),
                _ => Bench.Huts(d, 2f, Vector3.right * Bench.Fresh, 12.5f),
            };
        });
        for (int i = 0; i < shares.Length; i++)
            Say($"| {shares[i]} | {Row(runs[i * 4]).Replace(" | ", ", ")} | {T(runs[i * 4 + 1].caught)} | {Row(runs[i * 4 + 2]).Replace(" | ", ", ")} | {T(runs[i * 4 + 3].caught)} {runs[i * 4 + 3].first} |");
    }

    static void Grid(string name, Func<float, float, CrossDials> dials, float[] rows, float[] cols, string row, string col, float gap)
    {
        Say($"\n### {name}\n");
        Say($"Each cell: the ship's side catches after, with this much smoke first; the leeward hut catches after, with this much smoke first.\n");
        Say($"| {row} \\ {col} | " + string.Join(" | ", cols) + " |");
        Say("|---|" + string.Concat(cols.Select(_ => "---|")));
        var runs = Each(rows.Length * cols.Length * 2, k =>
        {
            var d = dials(rows[k / 2 / cols.Length], cols[k / 2 % cols.Length]);
            return k % 2 == 0 ? Bench.RaftAndShip(d, 0.5f, Vector3.right * Bench.Fresh, 12f) : Bench.Huts(d, gap, Vector3.right * Bench.Fresh, 0f, 11f);
        });
        string Cell(Told t) => t.Catches ? $"{t.caught:0} s ({t.Warning:0} s)" : "never";
        for (int r = 0; r < rows.Length; r++)
            Say($"| {rows[r]} | " + string.Join(" | ", cols.Select((_, c) => Cell(runs[(r * cols.Length + c) * 2]) + "; " + Cell(runs[(r * cols.Length + c) * 2 + 1]))) + " |");
    }

    static readonly CrossDials Asked = new(1.5f, 0.02f), Limited = new(1.5f, 0.05f, most: 0.035f);
    static readonly float[] Gaps = { 0f, 0.25f, 0.5f, 0.75f, 1f, 1.25f, 1.5f, 2f, 3f };

    static void Table(string name, CrossDials d)
    {
        Say($"\n### {name}: {d}\n\nCatches after the first flame's lantern or torch (the smoke before it).\n");
        Say("| layout, wind level | " + string.Join(" | ", Gaps.Select(g => $"{g} m")) + " |");
        Say("|---|" + string.Concat(Gaps.Select(_ => "---|")));
        string[] layouts = { "raft to windward", "raft to leeward", "leeward hut", "windward hut" };
        int winds = Bench.Winds.Length;
        var runs = Each(4 * winds * Gaps.Length, k =>
        {
            int l = k / (winds * Gaps.Length);
            float wind = Bench.Winds[k / Gaps.Length % winds], gap = Gaps[k % Gaps.Length];
            return l < 2 ? Bench.RaftAndShip(d, gap, (l == 0 ? Vector3.right : Vector3.left) * wind, 10f) : Bench.Huts(d, gap, (l == 2 ? Vector3.right : Vector3.left) * wind, 0f, 11f);
        });
        for (int l = 0; l < 4; l++)
            for (int w = 0; w < winds; w++)
                Say($"| {layouts[l]}, wind {w + 1} | " + string.Join(" | ", Enumerable.Range(0, Gaps.Length).Select(g => runs[(l * winds + w) * Gaps.Length + g]).Select(t => t.Catches ? $"{t.caught:0} s ({t.Warning:0} s)" : float.IsNaN(t.smoke) ? "never" : "smokes, never")) + " |");
    }

    static void PoledOff(string name, CrossDials d)
    {
        float[] after = { 5f, 10f, 15f, 20f, 25f, 30f, 40f, 50f };
        Say($"\n### Poled off, {name}\n\nThe raft 0.5 m to windward, moved 10 m off this long after her side first smokes; does her side catch?\n");
        Say("| wind level | " + string.Join(" | ", after.Select(a => $"{a} s")) + " |\n|---|" + string.Concat(after.Select(_ => "---|")));
        int n = after.Length;
        var runs = Each(Bench.Winds.Length * n, k => Bench.RaftAndShip(d, 0.5f, Vector3.right * Bench.Winds[k / n], 10f, (t, told, raft) =>
        {
            if (t >= told.smoke + after[k % n]) raft.at.x = -30f;
            return !told.Catches;
        }));
        for (int w = 0; w < Bench.Winds.Length; w++) Say($"| {w + 1} | " + string.Join(" | ", Enumerable.Range(0, n).Select(i => runs[w * n + i].Catches ? "catches" : "saved")) + " |");
    }

    static void Drifted(string name, CrossDials d)
    {
        float[] burnt = { 0f, 30f, 60f, 90f, 120f, 180f, 240f, 300f };
        Say($"\n### A raft already burning when it comes alongside, {name}, a fresh wind\n");
        Say("| burning for, before it touches (0.5 m) | her side smokes after | catches after | the smoke before it |\n|---|---|---|---|");
        var runs = Each(burnt.Length, k => Bench.Drifted(d, 0.5f, Vector3.right * Bench.Fresh, burnt[k]));
        for (int i = 0; i < burnt.Length; i++) Say($"| {burnt[i]} s | {T(runs[i].smoke)} | {T(runs[i].caught)} | {(runs[i].Catches ? $"{runs[i].Warning:0} s" : "-")} |");
    }

    static void Village()
    {
        var village = new StartingVillage();
        (string name, Func<List<Standing>> things)[] villages =
        {
            ("The starting village, as play has it", () => village.Things(false)),
            ("The starting village, its long houses burning too (play gives them no patches)", () => village.Things(true)),
            ("The old ring of six huts (HutPlan, before the village was laid again)", () => HutPlan.All(1, Vector3.zero, 30f).Select((h, i) => new Standing($"hut {i}", BuildingPatches.Hut(h))).ToList()),
        };
        foreach (var (title, lay) in villages)
        {
            var things = lay();
            Say($"\n### {title}\n\n| | nearest neighbour | patch to patch |\n|---|---|---|");
            foreach (var a in things)
            {
                var (d, b) = things.Where(x => x != a).Select(x => (StartingVillage.Between(a, x), x)).OrderBy(x => x.Item1).First();
                Say($"| {a.name} | {b.name} | {d:0.0} m |");
            }
            (string name, CrossDials d)[] dials =
            {
                ("the issue's, reach 1.5 m", Asked), ("reach 2 m", new(2f, 0.02f)), ("reach 3 m", new(3f, 0.02f)), ("reach 4 m", new(4f, 0.02f)), ("reach 6 m", new(6f, 0.02f)), ("the limited one, reach 1.5 m", Limited), ("the limited one, reach 4 m", new(4f, 0.05f, most: 0.035f)),
            };
            if (title.StartsWith("The old ring")) dials = new[] { ("the issue's, reach 1.5 m", Asked), ("reach 2 m", new(2f, 0.02f)), ("reach 3 m", new(3f, 0.02f)), ("reach 4 m", new(4f, 0.02f)), ("the limited one, reach 4 m", new CrossDials(4f, 0.05f, most: 0.035f)) };
            float[] winds = { 4f, 13f, 28f };
            int huts = things.Count(t => t.set.Skins.Any(k => k.material.name == PatchMaterial.Thatch.name)), ways = 4;
            Say($"\nEach building lit in turn, the wind from {ways} ways: how many others lose their roof, at most (on the mean).\n\n| numbers | wind 1 | wind 3 | wind 5 |\n|---|---|---|---|");
            int per = winds.Length * huts * ways;
            var lost = Each(dials.Length * per, k =>
            {
                var d = dials[k / per].d;
                int w = k % per / (huts * ways), h = k / ways % huts, way = k % ways;
                var all = lay();
                var wind = Quaternion.Euler(0f, way * 360f / ways, 0f) * Vector3.forward * winds[w];
                var thatch = all[h].set.Skins.First(s => s.material.name == PatchMaterial.Thatch.name);
                for (int i = thatch.first; i < thatch.first + 8; i++) all[h].set.Light(i);
                for (int s = 0; s < 4 * 1200 && all.Any(a => a.set.BurningCount > 0); s++)
                {
                    FireCrossTrial.GiveAll(all, wind, d);
                    foreach (var a in all) a.fire.Step(new PatchAir(0f, Bench.Sun, wind));
                }
                return all.Count(StartingVillage.Lost) - 1;
            });
            for (int i = 0; i < dials.Length; i++)
                Say($"| {dials[i].name} | " + string.Join(" | ", Enumerable.Range(0, winds.Length).Select(w => lost.Skip(i * per + w * huts * ways).Take(huts * ways)).Select(x => $"{x.Max()} ({x.Average():0.0})")) + " |");
        }
    }

    static void Costs()
    {
        Say("\n### What the step costs\n\nThe ship, a raft either side of her, the dock along her bow and six huts 2 m apart in reach of the dock; the processor's time for one patch step (four a second), on the mean.\n\n| burning | patches burning | pairs in reach | the crossing | all the things' own fire step, as today |\n|---|---|---|---|---|");
        foreach (var (name, share) in new[] { ("nothing", 0f), ("one raft", -1f), ("a tenth of everything", 0.1f), ("half of everything", 0.5f) })
        {
            var d = Limited;
            var ship = Bench.Ship();
            var a = Bench.Raft();
            var b = Bench.Raft();
            Bench.Beside(ship, a, 0.5f);
            Bench.Beside(ship, b, 0.5f);
            b.at.x = -b.at.x;
            var things = new List<Standing> { ship, a, b, new("the dock", BuildingPatches.Dock(2.4f, 16.5f, 7f, 2.6f)) { at = new Vector3(-12f, 1f, 16f), turn = Quaternion.Euler(0f, 90f, 0f) } };
            for (int i = 0; i < 6; i++) things.Add(Bench.Hut($"hut {i}", new Vector3(-12f + i * (Bench.AHut.r * 2f + 2f), 1f, 22.5f), 0f));
            foreach (var t in things)
                for (int i = 0; i < t.set.Count; i++)
                    if (share < 0f ? t == a : i % 10 < share * 10f) t.set.Light(i);
            int pairs = 0;
            double Spent(int steps, Action step)
            {
                for (int i = 0; i < 60; i++) step();
                var self = System.Diagnostics.Process.GetCurrentProcess();
                var before = self.TotalProcessorTime;
                for (int i = 0; i < steps; i++) step();
                self.Refresh();
                return (self.TotalProcessorTime - before).TotalMilliseconds / steps;
            }
            double cross = Spent(400, () => pairs = FireCrossTrial.GiveAll(things, Vector3.right * Bench.Fresh, d));
            int burning = things.Sum(t => t.set.BurningCount);
            double today = Spent(100, () => { foreach (var t in things) t.fire.Step(new PatchAir(0f, Bench.Sun, Vector3.right * Bench.Fresh)); });
            Say($"| {name} | {burning} | {pairs} | {cross:0.00} ms | {today:0.00} ms |");
        }
    }

    static void Picture(string folder)
    {
        float[] shares = { 0.005f, 0.0075f, 0.01f, 0.015f, 0.018f, 0.02f, 0.03f, 0.05f, 0.1f, 0.2f, 0.4f };
        int n = shares.Length;
        var runs = Each(n * 3, k => (k / n) switch
        {
            0 => Bench.RaftAndShip(new(1.5f, shares[k % n]), 0.5f, Vector3.right * Bench.Fresh, 12f),
            1 => Bench.Huts(new(1.5f, shares[k % n]), 2f, Vector3.right * Bench.Fresh, 0f, 11f),
            _ => Bench.RaftAndShip(new(1.5f, shares[k % n], most: Limited.most), 0.5f, Vector3.right * Bench.Fresh, 12f),
        });
        float[] Of(int l) => runs.Skip(l * n).Take(n).Select(t => t.Warning).ToArray();
        Chart.Smoke(Path.Combine(folder, "smoke-before-the-catch.png"), shares, new()
        {
            ("SHIP BESIDE A BURNING RAFT, AS THE ISSUE ASKS", (200, 70, 50), Of(0)),
            ("HUT BESIDE A BURNING HUT, AS THE ISSUE ASKS", (60, 90, 170), Of(1)),
            ("SHIP BESIDE A BURNING RAFT, WITH THE LIMIT", (150, 110, 20), Of(2)),
        });
    }

    static void SameEitherWay()
    {
        ulong Fire(bool turned)
        {
            var ship = Bench.Ship();
            var raft = Bench.Raft();
            Bench.Beside(ship, raft, 0.5f);
            Bench.LightRaft(raft);
            Bench.Run(turned ? new[] { raft, ship } : new[] { ship, raft }, ship, Vector3.right * Bench.Fresh, Limited, 3f, each: (_, _) => true);
            return ship.set.Hash() ^ raft.set.Hash() * 31;
        }
        var all = Each(3, k => Fire(k == 1));
        Say($"\n### The same every time\n\nThree minutes of the raft and the ship, twice, and once with the pairs taken the other way round: {string.Join(", ", all.Select(h => h.ToString("x16")))}: {(all.Distinct().Count() == 1 ? "the same" : "NOT the same")}.");
    }

    static void Four()
    {
        Say("\n### The four cases\n\n| numbers | 1. raft to windward: her side smokes, catches (smoke) | 2. raft to leeward | 3. huts 2 m apart: smokes, catches (smoke) | 4. rained on till soaked (12.5 min) | rained on 3 min (damp) |\n|---|---|---|---|---|---|");
        (string name, CrossDials d)[] dials = { ("the issue's, share 0.018", new(1.5f, 0.018f)), ("the issue's, share 0.02", Asked), ("with the limit", Limited) };
        var runs = Each(dials.Length * 5, k =>
        {
            var d = dials[k / 5].d;
            var wind = Vector3.right * Bench.Fresh;
            return (k % 5) switch { 0 => Bench.RaftAndShip(d, 0.5f, wind), 1 => Bench.RaftAndShip(d, 0.5f, -wind), 2 => Bench.Huts(d, 2f, wind), 3 => Bench.Huts(d, 2f, wind, 12.5f), _ => Bench.Huts(d, 2f, wind, 3f) };
        });
        string C(Told t) => $"{T(t.smoke)}, {(t.Catches ? $"{t.caught:0} s ({t.Warning:0} s)" : "never")}";
        for (int i = 0; i < dials.Length; i++) Say($"| {dials[i].name} | " + string.Join(" | ", runs.Skip(i * 5).Take(5).Select(C)) + " |");
    }

    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.FirstOrDefault(Directory.Exists);
        if (folder != null) args = args.Concat(new[] { "four", "scan", "grid", "capped", "asked", "limited", "poled", "drifted", "village", "cost", "same" }).ToArray();
        if (args.Contains("four")) Four();
        if (args.Contains("asked")) Table("The issue's numbers", Asked);
        if (args.Contains("limited")) Table("With the limit", Limited);
        if (args.Contains("poled"))
        {
            PoledOff("the issue's numbers", Asked);
            PoledOff("with the limit", Limited);
        }
        if (args.Contains("drifted"))
        {
            Drifted("the issue's numbers", Asked);
            Drifted("with the limit", Limited);
        }
        if (args.Contains("village")) Village();
        if (args.Contains("cost")) Costs();
        if (args.Contains("scan")) Scan(1.5f, 3f, 0.3f);
        if (args.Contains("grid")) Grid("Reach and share, as the issue describes it", (reach, share) => new CrossDials(reach, share), new[] { 1f, 1.25f, 1.5f, 2f, 3f }, new[] { 0.002f, 0.004f, 0.008f, 0.012f, 0.016f, 0.018f, 0.02f, 0.025f }, "reach", "share", 2f);
        if (args.Contains("capped")) Grid("A limit on what one patch takes a second", (most, share) => new CrossDials(1.5f, share, most: most), new[] { 0.033f, 0.035f, 0.04f, 0.05f, 0.07f, 0.1f }, new[] { 0.02f, 0.03f, 0.05f, 0.1f, 0.2f }, "limit", "share", 2f);
        if (args.Contains("same")) SameEitherWay();
        if (folder == null) return;
        Picture(folder);
        File.WriteAllText(Path.Combine(folder, "numbers.md"), "# The numbers of #1442\n\nMade by `dotnet run -c Release --project core/Experiments/E1442 -- docs/research/experiments/1442-fire-crosses`.\n" + page.ToString().Replace("\r", ""));
    }
}
