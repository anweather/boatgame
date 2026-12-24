// The sums of words in the air (D50): a capital is 2.6 to 5 in a hundred of the picture's height at any distance and setting; its letters are 7 to 1 against anything from black to white; a special moment comes on a cloth once in ten minutes and never two at once; each people's cloth is its own, as easy to read as its letters, and unrolls in pulls without going back; and each people has its own open letters with the licence beside them.
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class WordsInAirTests
{
    [Test]
    public void ACapitalIsNeverTooSmallNorTooLarge()
    {
        foreach (float degrees in new[] { 60f, 76f, 100f })
            for (int size = 0; size < WordsLaid.Sizes.Length; size++)
                for (float metres = 0.3f; metres < 15f; metres += 0.1f)
                    Assert.That(WordsLaid.CapitalAt(metres, Mathf.Tan(degrees * 0.5f * Mathf.Deg2Rad), size), Is.InRange(WordsLaid.CapitalLeast - 1e-6f, WordsLaid.CapitalMost + 1e-6f));
    }

    [Test]
    public void LettersAreSevenToOneAgainstAnyLight()
    {
        float letter = WordsLaid.LightOf(new Color(1f, 0.965f, 0.878f) * WordsLaid.Said);
        for (int glow = 0; glow < WordsLaid.Contrast.Length; glow++)
            for (float behind = 0f; behind <= 1f; behind += 0.01f)
                Assert.GreaterOrEqual(WordsLaid.Against(letter, behind * (1f - WordsLaid.Needs(behind, letter, glow))), 7f, $"{behind} at {glow}");
    }

    [Test]
    public void ASpecialMomentIsRare()
    {
        SpecialMoments.Forget();
        Assert.IsFalse(SpecialMoments.Begins(SpecialMoment.None, 0.0));
        Assert.IsTrue(SpecialMoments.Begins(SpecialMoments.Of(TalkKind.Ask), 100.0));
        Assert.IsFalse(SpecialMoments.Begins(SpecialMoment.ShipNamed, 5000.0), "never two at once");
        SpecialMoments.Ends();
        Assert.IsFalse(SpecialMoments.Begins(SpecialMoment.ShipNamed, 100.0 + SpecialMoments.Apart - 1.0));
        Assert.IsTrue(SpecialMoments.Begins(SpecialMoment.ShipNamed, 100.0 + SpecialMoments.Apart));
        foreach (TalkKind kind in System.Enum.GetValues(typeof(TalkKind))) Assert.AreEqual(kind == TalkKind.Ask, SpecialMoments.Of(kind) != SpecialMoment.None, $"{kind}");
        SpecialMoments.Forget();
    }

    [Test]
    public void EachPeoplesClothIsItsOwnAndEasyToRead()
    {
        Assert.AreEqual(10, WordsCloth.Peoples.Distinct().Count());
        Assert.AreEqual(10, WordsCloth.Peoples.Select(p => WordsCloth.Of(p).figure).Distinct().Count());
        foreach (string p in WordsCloth.Peoples)
        {
            Assert.AreEqual(p, CityVoice.Of(p)?.id, "a cloth and letters for each voice");
            var w = WordsCloth.Of(p);
            foreach (var under in new[] { w.ground, w.thread }) Assert.GreaterOrEqual(WordsLaid.Against(WordsLaid.LightOf(w.letters), WordsLaid.LightOf(under) * 1.15f), 7f, p);
            var dots = WordsCloth.Woven(p, 12f, 6f, out int wide, out int high);
            Assert.AreEqual(wide * high, dots.Length);
            Assert.Greater(dots.Distinct().Count(), 4, p);
            for (int i = (int)(WordsCloth.Hem * WordsCloth.Dots); i < wide - WordsCloth.Hem * WordsCloth.Dots; i++) Assert.That(dots[high / 2 * wide + i], Is.EqualTo(w.ground).Or.EqualTo(w.thread), "plain behind the words");
        }
    }

    [Test]
    public void AClothUnrollsAndNeverGoesBack()
    {
        float was = 0f;
        for (float t = 0f; t < 3f; t += 0.05f)
        {
            float open = WordsCloth.Open(t);
            Assert.GreaterOrEqual(open, was - 1e-6f);
            was = open;
        }
        Assert.AreEqual(1f, WordsCloth.Open(WordsCloth.Unrolls + 0.05f), 1e-4f);
        Assert.AreEqual(0f, WordsCloth.OpenAt(9f, 0f), 1e-6f);
    }

    [Test]
    public void EachPeopleHasItsOwnLettersWithTheirLicence()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Resources"))) d = d.Parent;
        string folder = Path.Combine(d.FullName, "unity", "Assets", "Resources", "Lettering");
        foreach (string p in WordsCloth.Peoples)
        {
            Assert.IsTrue(File.Exists(Path.Combine(folder, p + ".ttf")), p);
            Assert.That(File.ReadAllText(Path.Combine(folder, p + "-OFL.txt")), Does.Contain("SIL OPEN FONT LICENSE Version 1.1"));
        }
    }
}
