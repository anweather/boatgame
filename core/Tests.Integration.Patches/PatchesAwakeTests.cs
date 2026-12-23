// A step walks only the patches awake (#1674): the ship wetted, heated, lit, doused, pitched, broken and dried by a fixed scatter has the same hash after every step as one whose every patch is walked, whoever follows her is told of each patch whose look changed, and at peace nothing of her changes at all.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PatchesAwakeTests
{
    static void WalkThemAll(Patches set)
    {
        set.Dials = new PatchDials(2f, 1f, 1f);
        set.Dials = PatchDials.One;
    }

    static (Wetness, bool, bool, float, bool, bool, bool, bool, bool) Look(Patches set, int i) =>
        (set.WetnessOf(i), set.Open(i), set.Caught(i), set.BurntShare(i), set.Scorched(i), set.Glows(i), set.Burning(i), set.Smokes(i), set.Broken(i));

    static void Happen(Patches set, int step)
    {
        float U(int k) => Seeded.Unit(1, step, k);
        int i = (int)(U(1) * set.Count), many = 1 + (int)(U(2) * 30f);
        for (int k = 0; k < many; k++)
        {
            int p = (i + k * 3) % set.Count;
            switch ((int)(U(3) * 9f))
            {
                case 0: set.Wet(p, Wetness.Damp); break;
                case 1: set.Wet(p, Wetness.Soaked); break;
                case 2: set.Heat(p, U(4) * 60f); break;
                case 3: set.Light(p); break;
                case 4: set.Douse(p); break;
                case 5: set.Pitch(p); break;
                case 6: if (k < 3) set.Break(p); break;
                case 7: if (k == 0) set.Put(p, set.StateOf((p + 500) % set.Count)); break;
            }
        }
    }

    [Test]
    public void TheShipIsTheSameAsIfEveryPatchWereWalkedAndEveryChangeOfLookIsTold()
    {
        Patches awake = BoatPatches.Ship(), all = BoatPatches.Ship();
        var follows = awake.Follow();
        var taken = new List<int>();
        var looks = new (Wetness, bool, bool, float, bool, bool, bool, bool, bool)[awake.Count];
        for (int i = 0; i < looks.Length; i++) looks[i] = Look(awake, i);
        Assert.That(follows.Take(taken).Count, Is.EqualTo(awake.Count), "all at first");
        int told = 0, changed = 0, mostBurning = 0;
        for (int step = 0; step < 1200; step++)
        {
            if (step % 3 == 0 && step < 900)
            {
                Happen(awake, step);
                Happen(all, step);
            }
            float drying = step % 200 < 100 ? 0f : 1f;
            WalkThemAll(all);
            awake.Step(drying);
            all.Step(drying);
            mostBurning = Mathf.Max(mostBurning, awake.BurningCount);
            Assert.That(awake.BurningCount, Is.EqualTo(all.BurningCount), $"step {step}");
            if (step % 4 != 3) continue;
            Assert.That(awake.Hash(), Is.EqualTo(all.Hash()), $"step {step}");
            var said = new HashSet<int>(follows.Take(taken));
            told += said.Count;
            for (int i = 0; i < looks.Length; i++)
            {
                var now = Look(awake, i);
                if (now.Equals(looks[i])) continue;
                looks[i] = now;
                changed++;
                Assert.That(said.Contains(i), $"patch {i} changed by step {step} and was not told");
            }
        }
        TestContext.Out?.WriteLine($"{awake.Count} patches, up to {mostBurning} burning: the same hash 300 times; {changed} changes of look, {told} told, {awake.Count * 300} looked at before");
        Assert.That(mostBurning, Is.GreaterThan(20));
    }

    [Test]
    public void AtPeaceNothingIsToldAndADialsTurnTellsAll()
    {
        var set = BoatPatches.Ship();
        var follows = set.Follow();
        var taken = new List<int>();
        follows.Take(taken);
        for (int s = 0; s < 40; s++) set.Step(1f);
        Assert.That(follows.Take(taken), Is.Empty);
        set.Heat(77, 1f);
        Assert.That(follows.Take(taken), Is.EqualTo(new[] { 77 }));
        set.Dials = new PatchDials(2f, 1f, 1f);
        Assert.That(follows.Take(taken).Count, Is.EqualTo(set.Count));
    }
}
