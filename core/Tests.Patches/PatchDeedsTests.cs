using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The patches' rules a caller meets (D38, X11 to X19, Patches/CLAUDE.md): grip underfoot whole on a dry deck, the soaked share soaked and halfway damp, and the slide past a deck's slip; drying 1 in full sun and a fresh breeze and 0.15 at night in a calm; only a dry patch is lit, soaking a burning one puts it out and wetting never dries; a broken patch is open and takes no heat, never burning, smoking or glowing; a scorch stays; no patch catches under seven eighths of its material's heat and the front is ragged; fire does not creep down a strip one patch wide and goes down a wider skin slowly; the rules are never changed in place; a skin's dials are in the record only when not 1; the shapes' sizes.
public class PatchDeedsTests
{
    const float Size = 0.25f;

    static (Patches set, Patches.Skin deck) Deck(int n, PatchMaterial m = null)
    {
        var set = new Patches();
        var deck = set.AddGrid("deck", m ?? PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, n, n);
        set.Finish();
        return (set, deck);
    }

    static float Catch => PatchMaterial.Plank.catchHeat;

    [Test]
    public void GripIsWholeDryTheSoakedShareSoakedAndHalfwayDamp()
    {
        var rules = PatchRules.Default;
        float soaked = rules[PatchRule.SoakedGrip];
        Assert.AreEqual(1f, PatchGrip.Of(Wetness.Dry, rules));
        Assert.AreEqual(soaked, PatchGrip.Of(Wetness.Soaked, rules), 1e-6f);
        Assert.AreEqual((1f + soaked) * 0.5f, PatchGrip.Of(Wetness.Damp, rules), 1e-6f);
        var off = rules.With(PatchRule.SoakedGrip, 1f);
        Assert.AreEqual(1f, PatchGrip.Of(Wetness.Soaked, off), "1 is the grip off");
        Assert.AreEqual(1f, PatchGrip.Of(Wetness.Damp, off));
    }

    [Test]
    public void TheGripUnderfootIsThePatchsAndADrysWhereThereIsNone()
    {
        var (set, deck) = Deck(8);
        for (int i = 0; i < set.Count; i++) set.Wet(i, Wetness.Soaked);
        float soaked = set.Rules[PatchRule.SoakedGrip];
        Assert.AreEqual(soaked, PatchGrip.GripUnder(set, new Vector3(1f, 0f, 1f)), 1e-6f);
        Assert.AreEqual(1f, PatchGrip.GripUnder(set, new Vector3(10f, 0f, 10f)), "off the deck");
        Assert.AreEqual(1f, PatchGrip.GripUnder(set, new Vector3(1f, 2f, 1f)), "high over it");
    }

    [Test]
    public void ASailorSlidesNineTimesTheExcessPastTheSlipAtMostThreeAndAHalf()
    {
        Assert.AreEqual(0f, PatchGrip.SlideSpeed(0.2f, 0.3f));
        Assert.AreEqual(0f, PatchGrip.SlideSpeed(0.3f, 0.3f));
        Assert.AreEqual(0.9f, PatchGrip.SlideSpeed(0.4f, 0.3f), 1e-5f);
        Assert.AreEqual(3.5f, PatchGrip.SlideSpeed(1f, 0f), 1e-6f);
        float slip = 0.3f;
        Assert.AreEqual(0f, PatchGrip.Slid(15f, slip, 1f, 1f), "a dry deck heeled fifteen degrees holds");
        Assert.Greater(PatchGrip.Slid(15f, slip, PatchRules.Default[PatchRule.SoakedGrip], 1f), 0f, "a soaked one does not");
        Assert.AreEqual(2f * PatchGrip.Slid(30f, slip, 1f, 1f), PatchGrip.Slid(30f, slip, 1f, 2f), 1e-5f);
    }

    [Test]
    public void DryingIsOneInFullSunAndAFreshBreezeAndLeastAtNightInACalm()
    {
        float fresh = PatchRules.Default[PatchRule.FreshWind];
        Assert.AreEqual(1f, Patches.Drying(1f, fresh), 1e-5f);
        Assert.AreEqual(0.15f, Patches.Drying(0f, 0f), 1e-5f);
        Assert.AreEqual(1f, Patches.Drying(3f, fresh * 4f), 1e-5f, "no more than full sun and a fresh breeze");
        Assert.Greater(Patches.Drying(0.5f, 0f), Patches.Drying(0f, 0f));
        Assert.Greater(Patches.Drying(0f, fresh * 0.5f), Patches.Drying(0f, 0f));
    }

    [Test]
    public void OnlyADryPatchIsLit()
    {
        var (set, _) = Deck(3);
        set.Wet(0, Wetness.Damp);
        set.Wet(1, Wetness.Soaked);
        Assert.IsFalse(set.Light(0), "damp");
        Assert.IsFalse(set.Light(1), "soaked");
        Assert.IsTrue(set.Light(2));
        Assert.IsTrue(set.Burning(2));
        Assert.IsFalse(set.Light(2), "already burning");
    }

    [Test]
    public void SoakingABurningPatchPutsItOutAndWettingNeverDries()
    {
        var (set, _) = Deck(3);
        Assert.IsTrue(set.Light(4));
        set.Wet(4, Wetness.Soaked);
        Assert.IsFalse(set.Burning(4));
        Assert.AreEqual(Wetness.Soaked, set.WetnessOf(4));
        set.Wet(4, Wetness.Damp);
        Assert.AreEqual(Wetness.Soaked, set.WetnessOf(4), "wetting raises a step, never lowers one");
        Assert.IsTrue(set.Light(0));
        set.Douse(0);
        Assert.IsFalse(set.Burning(0));
        Assert.AreEqual(Wetness.Soaked, set.WetnessOf(0));
        Assert.AreEqual(0, set.BurningCount);
    }

    [Test]
    public void ABrokenPatchIsOpenAndTakesNoHeatNeverBurningSmokingOrGlowing()
    {
        var (set, deck) = Deck(3);
        int middle = deck.At(1, 1);
        Assert.IsTrue(set.Break(middle));
        Assert.IsTrue(set.Open(middle));
        Assert.IsFalse(set.Light(middle));
        for (int c = 0; c < 3; c++)
            for (int r = 0; r < 3; r++)
                if (deck.At(c, r) != middle) set.Light(deck.At(c, r));
        for (int s = 0; s < 4 * 60; s++)
        {
            set.Step(0f);
            Assert.AreEqual(0f, set.HeatOf(middle), $"step {s}: the fire round it gives it no heat");
            Assert.IsFalse(set.Burning(middle));
            Assert.IsFalse(set.Smokes(middle));
            Assert.IsFalse(set.Glows(middle));
        }
        set.Heat(middle, Catch * 3f);
        set.Step(0f);
        Assert.IsFalse(set.Burning(middle));
        Assert.IsFalse(set.Smokes(middle));
        Assert.IsFalse(set.Glows(middle));
        Assert.IsFalse(set.CouldCatch(middle));
    }

    [Test]
    public void AScorchStaysWhenThePatchHasCooled()
    {
        var (set, _) = Deck(1);
        set.Heat(0, Catch * (PatchRules.Default[PatchRule.ScorchedAt] + 0.06f));
        set.Step(0f);
        Assert.IsFalse(set.Burning(0));
        Assert.IsTrue(set.Scorched(0));
        for (int s = 0; s < 4 * 600; s++) set.Step(0f);
        Assert.Less(set.HeatOf(0), Catch * PatchRules.Default[PatchRule.SmokesAt]);
        Assert.IsTrue(set.Scorched(0), "scorched for good");
    }

    [Test]
    public void NoPatchCatchesUnderSevenEighthsOfItsMaterialsHeatAndTheFrontIsRagged()
    {
        static int CaughtAt(float share)
        {
            var (set, _) = Deck(16);
            for (int i = 0; i < set.Count; i++) set.Heat(i, Catch * share);
            set.Step(0f);
            return set.CountOf(set.Caught);
        }
        Assert.AreEqual(0, CaughtAt(0.86f), "none under seven eighths");
        int ragged = CaughtAt(0.94f);
        Assert.Greater(ragged, 0, "a ragged front");
        Assert.Less(ragged, 256);
    }

    [Test]
    public void FireDoesNotCreepDownAStripOnePatchWide()
    {
        var set = new Patches();
        var strip = PatchShapes.Strip(set, "post", PatchMaterial.Plank, Vector3.zero, Vector3.up * 3f);
        set.Finish();
        int top = strip.first + strip.Count - 1;
        Assert.Less(set.PlaceOf(strip.first).y, set.PlaceOf(top).y);
        Assert.IsTrue(set.Light(top));
        for (int s = 0; s < 4 * 600; s++) set.Step(0f);
        Assert.AreEqual(1, set.CountOf(set.Caught), "only the patch lit");
    }

    [Test]
    public void FireGoesDownAWiderSkinSlowlyAndUpItQuickly()
    {
        static float RowCaught(bool fromTop)
        {
            var set = new Patches();
            var wall = set.AddGrid("wall", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.up * Size, 8, 8);
            set.Finish();
            int lit = fromTop ? 7 : 0, next = fromTop ? 5 : 2;
            for (int c = 0; c < 8; c++) set.Light(wall.At(c, lit));
            for (int s = 0; s < 4 * 900; s++)
            {
                set.Step(0f);
                if (Enumerable.Range(0, 8).Any(c => set.Caught(wall.At(c, next)))) return (float)set.Seconds;
            }
            return float.PositiveInfinity;
        }
        float down = RowCaught(true), up = RowCaught(false);
        Assert.Less(down, float.PositiveInfinity, "it goes down a wide skin");
        Assert.Less(up, down, "up quicker than down");
    }

    [Test]
    public void TheRulesAreNeverChangedInPlace()
    {
        var rules = PatchRules.Default;
        float pace = rules[PatchRule.FirePace];
        var faster = rules.With(PatchRule.FirePace, pace * 2f);
        Assert.AreNotSame(rules, faster);
        Assert.AreEqual(pace, PatchRules.Default[PatchRule.FirePace]);
        Assert.AreEqual(pace * 2f, faster[PatchRule.FirePace]);
        var canvas = rules.With("canvas", "burnSeconds", 1f);
        Assert.AreEqual(PatchMaterial.Canvas.burnSeconds, PatchRules.Default.Of(PatchMaterial.Canvas).burnSeconds);
        Assert.AreEqual(1f, canvas.Of(PatchMaterial.Canvas).burnSeconds);
    }

    [Test]
    public void ASkinsDialsAreInTheRecordOnlyWhenNotOne()
    {
        var set = new Patches();
        var hull = set.AddGrid("hull", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, 2, 2);
        set.AddGrid("sail", PatchMaterial.Canvas, Vector3.up * 3f, Vector3.right * 0.5f, Vector3.up * 0.5f, 2, 2);
        set.Finish();
        var bare = set.DialsRecord().Select(n => n.name).ToList();
        Assert.That(bare, Is.EquivalentTo(new[] { "catches", "spreads", "dries" }), "the thing's own always");
        set.SetDials(hull, PatchDials.Flammable(2f));
        var record = set.DialsRecord();
        Assert.That(record.Select(n => n.name), Has.Member("hull/catches"));
        Assert.That(record.Select(n => n.name).Where(n => n.StartsWith("sail/")), Is.Empty);
        Assert.AreEqual(2f, record.First(n => n.name == "hull/spreads").value);
    }

    [Test]
    public void APatchIsAQuarterMetreOnWoodAndHalfAMetreOnASail()
    {
        Assert.AreEqual(0.25f, PatchShapes.SizeOf(PatchMaterial.Plank));
        Assert.AreEqual(0.25f, PatchShapes.SizeOf(PatchMaterial.MastTimber));
        Assert.AreEqual(0.5f, PatchShapes.SizeOf(PatchMaterial.Canvas));
        Assert.AreEqual(0.45f, PatchShapes.Touch);
        var set = new Patches();
        var thin = PatchShapes.Mast(set, "pole", Vector3.zero, 2f, 0.1f);
        var thick = PatchShapes.Mast(set, "mast", Vector3.right * 3f, 2f, 0.5f);
        set.Finish();
        Assert.AreEqual(1, thin.cols, "a thin mast is one strip");
        Assert.GreaterOrEqual(thick.cols, 3, "a ring round a mast");
        Assert.IsTrue(thick.wraps);
    }
}
