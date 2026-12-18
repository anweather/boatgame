using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The patches' rules (D38, X11): a 3 m deck of dry plank lit at a corner burns by the same steps every time, damp slower and smoking first, soaked never; the same start gives one hash on any thread; a bucket's worth on a burning patch and its eight neighbours puts it out; a patch catches within a sixteenth of its material's heat, so neighbours differ by an eighth at most (#1411). The step's cost: PatchCostTests (Editor/Tests, timed, so in the Editor's folder).
public class PatchesTests
{
    const float Side = 3f, Size = 0.25f;
    const ulong Kept600 = 0xb390ce2fa43499e4UL;

    static (Patches set, Patches.Skin deck) Deck(float side = Side, float size = Size, PatchMaterial m = null)
    {
        var set = new Patches();
        int n = Mathf.RoundToInt(side / size);
        var deck = set.AddGrid("deck", m ?? PatchMaterial.Plank, Vector3.zero, Vector3.right * size, Vector3.forward * size, n, n);
        set.Finish();
        return (set, deck);
    }

    static (float quarter, float half, float all, float firstSmoke) Burn(Wetness wetness, float drying = 0f)
    {
        var (set, deck) = Deck();
        for (int i = 0; i < set.Count; i++) set.Wet(i, wetness);
        int corner = deck.At(0, 0);
        float quarter = float.PositiveInfinity, half = float.PositiveInfinity, all = float.PositiveInfinity, smoke = float.PositiveInfinity;
        for (int s = 0; s < 4 * 1800; s++)
        {
            if (s < 4 * 60 && !set.Caught(corner) && !set.Light(corner)) set.Heat(corner, 50f);
            set.Step(drying);
            float t = (float)set.Seconds;
            int caught = set.CountOf(set.Caught);
            if (float.IsPositiveInfinity(smoke) && set.CountOf(i => i != corner && set.Smokes(i)) > 0) smoke = t;
            if (caught * 4 >= set.Count && float.IsPositiveInfinity(quarter)) quarter = t;
            if (caught * 2 >= set.Count && float.IsPositiveInfinity(half)) half = t;
            if (caught == set.Count)
            {
                all = t;
                break;
            }
            if (s > 4 * 60 && set.BurningCount == 0) break;
        }
        return (quarter, half, all, smoke);
    }

    static int CaughtAfterOneStep(float shareOfCatch)
    {
        var (set, _) = Deck(4f, 0.25f);
        for (int i = 0; i < set.Count; i++) set.Heat(i, PatchMaterial.Plank.catchHeat * shareOfCatch);
        set.Step(0f);
        return set.CountOf(set.Caught);
    }

    [Test]
    public void APatchCatchesWithinASixteenthOfItsMaterialsHeatSoNeighboursDifferByAnEighthAtMost()
    {
        Assert.AreEqual(256, CaughtAfterOneStep(1f + 1f / 16f + 0.01f), "heated a sixteenth over plank's catch heat, every patch catches");
        Assert.AreEqual(0, CaughtAfterOneStep(1f - 1f / 16f - 0.01f), "heated a sixteenth under it, none does");
        int some = CaughtAfterOneStep(1.01f);
        Assert.That(some, Is.InRange(64, 192), "heated to plank's own, the front is ragged around it");
    }

    static string S(float t) => float.IsPositiveInfinity(t) ? "never" : $"{t:0} s";

    [Test]
    public void ADryDeckLitAtACornerBurnsAQuarterAHalfAndAllDampSlowerSoakedNever()
    {
        TestContext.Out?.WriteLine($"a {Side:0} m by {Side:0} m deck of plank in {Size:0.00} m patches, lit at a corner, no sun or wind:");
        TestContext.Out?.WriteLine("| the deck | first smoke beside it | a quarter burns | a half | all |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|");
        var by = new Dictionary<Wetness, (float quarter, float half, float all, float smoke)>();
        foreach (Wetness w in new[] { Wetness.Dry, Wetness.Damp, Wetness.Soaked })
        {
            by[w] = Burn(w);
            TestContext.Out?.WriteLine($"| {w} | {S(by[w].smoke)} | {S(by[w].quarter)} | {S(by[w].half)} | {S(by[w].all)} |");
        }
        Assert.Less(by[Wetness.Dry].all, 600f, "dry, all of it burns");
        Assert.Less(by[Wetness.Dry].quarter, by[Wetness.Dry].half);
        Assert.Greater(by[Wetness.Damp].quarter, 1.25f * by[Wetness.Dry].quarter, "damp is slow");
        Assert.Less(by[Wetness.Damp].smoke, by[Wetness.Damp].quarter, "damp smokes before it burns");
        Assert.IsTrue(float.IsPositiveInfinity(by[Wetness.Soaked].quarter), "soaked never burns");
        Assert.IsTrue(float.IsPositiveInfinity(by[Wetness.Soaked].all));
    }

    static Patches Mixed()
    {
        var set = new Patches();
        var deck = set.AddGrid("deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, 40, 40);
        var mast = set.AddGrid("mast", PatchMaterial.MastTimber, new Vector3(5f, 0f, 5f), Vector3.right * 0.3f, Vector3.up * Size, 1, 40);
        var sail = set.AddGrid("sail", PatchMaterial.Canvas, new Vector3(3f, 2f, 5.2f), Vector3.right * 0.5f, Vector3.up * 0.5f, 8, 12);
        set.LinkSkins(mast, deck, 0.4f);
        set.LinkSkins(sail, mast, 0.5f);
        set.Finish();
        for (int c = 0; c < 40; c++)
        {
            set.Wet(deck.At(c, 25), Wetness.Soaked);
            for (int r = 10; r < 18; r++) set.Wet(deck.At(c, r), Wetness.Damp);
        }
        set.Light(deck.At(3, 3));
        set.Light(deck.At(20, 21));
        for (int s = 0; s < 600; s++)
        {
            if (s == 300) set.Douse(deck.At(20, 21));
            set.Step(Patches.Drying(0.6f, 7f));
        }
        return set;
    }

    [Test]
    public void TheSameStartGivesOneHashTwiceAndOnAnotherThread()
    {
        ulong first = Mixed().Hash(), second = Mixed().Hash(), threaded = 0;
        var thread = new System.Threading.Thread(() => threaded = Mixed().Hash());
        thread.Start();
        thread.Join();
        TestContext.Out?.WriteLine($"the mixed deck, mast and sail after 600 steps: {first:x16}, again {second:x16}, on another thread {threaded:x16}");
        Assert.AreEqual(first, second);
        Assert.AreEqual(first, threaded);
        Assert.AreEqual(Kept600, first, "the kept hash: a change to the rules moves it, and is said in the commit");
    }

    [Test]
    public void ABucketOnABurningPatchAndItsEightNeighboursPutsItOut()
    {
        var (set, deck) = Deck();
        int mid = deck.At(6, 6);
        set.Light(mid);
        var nine = new List<int>();
        for (int r = 5; r <= 7; r++)
            for (int c = 5; c <= 7; c++) nine.Add(deck.At(c, r));
        while (set.CountOf(set.Caught) < 2) set.Step(0f);
        float lit = (float)set.Seconds;
        int burningThen = set.BurningCount;
        foreach (int i in nine) set.Douse(i);
        Assert.AreEqual(0, set.BurningCount, "out at once");
        TestContext.Out?.WriteLine($"lit at the middle, {burningThen} burning after {lit:0.0} s; a bucket on it and its eight neighbours: out");
        TestContext.Out?.WriteLine("| the weather | the nine could catch again after | any caught again in 2 h |");
        TestContext.Out?.WriteLine("|---|---|---|");
        foreach (var (name, sun, wind) in new[] { ("overcast, a light air (2 m/s)", 0f, 2f), ("sun and a fresh breeze (9 m/s)", 1f, 9f), ("sun and a gale (17 m/s)", 1f, 17f) })
        {
            var (again, _) = Deck();
            again.Light(mid);
            while (again.CountOf(again.Caught) < 2) again.Step(0f);
            foreach (int i in nine) again.Douse(i);
            float drying = Patches.Drying(sun, wind), from = (float)again.Seconds, could = float.PositiveInfinity;
            for (int s = 0; s < 4 * 7200; s++)
            {
                again.Step(drying);
                if (float.IsPositiveInfinity(could) && nine.TrueForAll(again.CouldCatch)) could = (float)again.Seconds - from;
            }
            int caught = again.CountOf(again.Caught);
            TestContext.Out?.WriteLine($"| {name} | {(could / 60f):0.0} min | {(caught > 0 ? caught + " patches" : "none")} |");
            Assert.AreEqual(0, again.BurningCount, "it stays out");
            Assert.AreEqual(0, again.CountOf(i => !nine.Contains(i) && again.Caught(i)), "nothing beyond the nine caught");
            Assert.AreEqual(PatchMaterial.Plank.soakedDries / drying, could, 0.01f * could, "soaked to damp in its drying time");
        }
    }

    [Test]
    public void HeatGoesUpMoreThanDown()
    {
        Assert.AreEqual(2 * PatchMaterial.WeightOne, Patches.WeightOf(Vector3.zero, Vector3.up * Size, Size));
        Assert.AreEqual(PatchMaterial.WeightOne / 2, Patches.WeightOf(Vector3.zero, Vector3.down * Size, Size));
        Assert.AreEqual(PatchMaterial.WeightOne, Patches.WeightOf(Vector3.zero, Vector3.right * Size, Size));
        var set = new Patches();
        var wall = set.AddGrid("wall", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.up * Size, 1, 21);
        set.Finish();
        set.Light(wall.At(0, 10));
        float up = float.PositiveInfinity, down = float.PositiveInfinity;
        for (int s = 0; s < 4 * 600 && (float.IsPositiveInfinity(up) || float.IsPositiveInfinity(down)); s++)
        {
            set.Step(0f);
            if (float.IsPositiveInfinity(up) && set.Caught(wall.At(0, 15))) up = (float)set.Seconds;
            if (float.IsPositiveInfinity(down) && set.Caught(wall.At(0, 5))) down = (float)set.Seconds;
        }
        TestContext.Out?.WriteLine($"a plank wall lit in its middle: 1.25 m up burns in {S(up)}, 1.25 m down in {S(down)}");
        Assert.Less(up, down, "up faster than down");
    }

    [Test]
    public void ASoakedPatchNeverCatchesAndSteamsAndTheDryWarmedOneSmokesAndScorchesFirst()
    {
        var (set, deck) = Deck(1f);
        int a = deck.At(0, 0), b = deck.At(1, 0);
        set.Wet(b, Wetness.Soaked);
        for (int s = 0; s < 4 * 600; s++)
        {
            set.Heat(b, 40f);
            set.Step(0f);
        }
        Assert.IsFalse(set.Caught(b), "soaked: never, however long it is heated");
        Assert.IsTrue(set.Steams(b));
        var (dry, d) = Deck(1f);
        int p = d.At(0, 0);
        bool smokedFirst = false, scorchedFirst = false;
        for (int s = 0; s < 4 * 600 && !dry.Caught(p); s++)
        {
            dry.Heat(p, 5f);
            dry.Step(0f);
            if (!dry.Caught(p)) { smokedFirst |= dry.Smokes(p); scorchedFirst |= dry.Scorched(p); }
        }
        Assert.IsTrue(dry.Caught(p), "heated, it catches");
        Assert.IsTrue(smokedFirst && scorchedFirst, "smoke and darkening come before the flame");
        Assert.IsFalse(set.Caught(a));
    }

    [Test]
    public void SunAndWindDryAStepAtATime()
    {
        var (set, deck) = Deck(0.5f);
        int i = deck.At(0, 0);
        set.Wet(i, Wetness.Soaked);
        float drying = Patches.Drying(1f, 9f), damp = float.NaN, dry = float.NaN;
        for (int s = 0; s < 4 * 3600 && float.IsNaN(dry); s++)
        {
            set.Step(drying);
            if (float.IsNaN(damp) && set.WetnessOf(i) == Wetness.Damp) damp = (float)set.Seconds;
            if (set.WetnessOf(i) == Wetness.Dry) dry = (float)set.Seconds;
        }
        TestContext.Out?.WriteLine($"a soaked plank in sun and a fresh breeze: damp after {damp / 60f:0.0} min, dry after {dry / 60f:0.0} min");
        Assert.AreEqual(PatchMaterial.Plank.soakedDries, damp, 1f);
        Assert.AreEqual(PatchMaterial.Plank.soakedDries + PatchMaterial.Plank.dampDries, dry, 1f);
    }
}
