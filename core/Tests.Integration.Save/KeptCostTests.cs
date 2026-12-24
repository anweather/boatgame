using System.Collections.Generic;
using System.Diagnostics;
using NUnit.Framework;
using UnityEngine;

// What the making of a save costs the frame's thread with a grown world (#1730): 300 loose things, a raft and the ship with her patches wet, twenty huts, a whole chart, 40 asks and a story half told. Gathering is all that stays on the frame; the text, the reading back of the last save and the file, which the menu's Save does there too, are the worker's when the game keeps itself. The processor's time in the core, not in Unity.
[NonParallelizable]
public class KeptCostTests
{
    const int Seed = 1, Asks = 40;
    static readonly ISaveFormat Json = new SaveJson();

    static double CpuMs() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static double Each(System.Action work, int times)
    {
        for (int k = 0; k < 40; k++) work();
        double before = CpuMs();
        for (int k = 0; k < times; k++) work();
        return (CpuMs() - before) / times;
    }

    static CrewAsks Grown()
    {
        var goods = new[] { "coconut", "timber", "flax" };
        var asks = new CrewAsks(Seed, new HomeSea(new[] { new AskPlace(HomeSea.Home, Vector2.zero, goods, new[] { "cod" }), new AskPlace(2, new Vector2(2000f, 0f), goods, new[] { "cod" }) }));
        asks.Advance(60.0);
        var first = asks.board[0];
        for (int k = asks.journal.asks.Count; k < Asks; k++)
            asks.journal.asks.Add(new Ask { id = $"home/{k}", archetype = first.archetype, words = first.words, by = first.by, giver = first.giver, offered = k, until = 1e6, state = AskState.Taken, steps = first.steps, reward = first.reward });
        return asks;
    }

    static Patches Wet(int wide, int long_, bool wet)
    {
        var set = new Patches();
        set.AddGrid("deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * 0.25f, Vector3.forward * 0.25f, wide, long_);
        set.Finish();
        for (int i = 0; wet && i < set.Count; i += 3) set.Wet(i, Wetness.Soaked);
        return set;
    }

    [Test]
    public void GatheringAGrownWorldIsUnderTwoMillisecondsAndTheRestIsTheWorkers()
    {
        var chart = Chart.Whole(Seed);
        var asks = Grown();
        var story = new KnownWords();
        var patches = new List<(string name, Patches set)> { ("ship", Wet(200, 100, true)), ("raft", Wet(20, 20, true)) };
        for (int k = 0; k < 20; k++) patches.Add(("hut " + k, Wet(30, 20, k % 4 == 0)));

        var stills = new List<(string name, Patches still, List<PaceRecord.Named> dials)>();

        SaveGame Gathered()
        {
            var save = new SaveGame { game = "0.0.14", when = "2026-12-24T12:00:00", chart = ChartSaved.Write(chart), asks = AsksSaved.Write(asks), spoken = story.Text(), pace = PaceSettings.Default.Record, weather = PaceSettings.Default.Kept() };
            for (int k = 0; k < 300; k++) save.loose.Add(new LooseSaved { kind = k % 9, at = new Vector3(k * 1.37f, 2.1f, k * 0.71f), turn = Quaternion.Euler(0f, k, 0f), boat = k % 3 == 0 ? "Ship" : "", gotAt = k * 3.3 });
            save.ownRafts.Add(new SaveGame.OwnRaft { owner = "Wren", at = Vector3.one });
            save.ownRafts.Add(new SaveGame.OwnRaft { owner = "Ash", at = Vector3.one });
            stills.Clear();
            foreach (var (name, set) in patches) stills.Add((name, set.Still(), set.DialsRecord()));
            return save;
        }

        SaveGame Patched(SaveGame save)
        {
            save.patches.Clear();
            foreach (var (name, still, dials) in stills) save.patches.Add(new SaveGame.PatchesSaved { thing = name, state = PatchPack.SaveText(still), dials = dials });
            return save;
        }

        var one = Patched(Gathered());
        string text = Json.Write(one);
        var store = new MemorySaveStore();
        double gather = Each(() => Gathered(), 200);
        double written = Each(() => Json.Write(Patched(one)), 30);
        double asBefore = Each(() => SaveGame.Write(store, "save.json", Patched(one), Json), 20);
        double kept = Each(() => KeptSaves.Keep(store, text), 100);
        TestContext.Out?.WriteLine($"a save of {text.Length:N0} characters: gathered in {gather:0.00} ms (the chart {Each(() => ChartSaved.Write(chart), 200):0.00}, {Asks} asks {Each(() => AsksSaved.Write(asks), 400):0.00}, the patches of {patches.Count} things as they are {Each(() => { foreach (var p in patches) p.set.Still(); }, 200):0.00} and as text {Each(() => { foreach (var p in patches) PatchPack.SaveText(p.set); }, 100):0.00}, their dials {Each(() => { foreach (var p in patches) p.set.DialsRecord(); }, 400):0.00}, the pace {Each(() => PaceSettings.Default.Kept(), 400):0.00}, what was said {Each(() => story.Text(), 400):0.00}); its text {written:0.0} ms; the menu's whole Save after the gathering {asBefore:0.0} ms; a kept one's turn of the names {kept:0.00} ms");
        Assert.Less(gather, 2.0, "what stays on the frame's thread");
        Assert.AreEqual(300, KeptSaves.Read(store, "save.json", Json, out _).loose.Count);
    }

    sealed class KnownWords
    {
        readonly SortedDictionary<string, double> said = new();

        public KnownWords()
        {
            for (int k = 0; k < 200; k++) said["a line somebody said " + k] = k * 61.7;
        }

        public string Text()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var (line, at) in said) sb.Append(line).Append(';').Append(at.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
            return sb.ToString();
        }
    }
}
