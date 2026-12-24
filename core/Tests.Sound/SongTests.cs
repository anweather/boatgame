// The old song and its clips (#1628): the tune's own rules (sixteen bars, its scale, the home note on the last word alone, the one note heard once), the words the notes carry, every voice on its notes and never a machine's even pitch, four rowers who do not start together, and each clip as long as it says, at the top level, never silent or broken, the same every time, and asked for only behind -song.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

[NonParallelizable]
public class SongTests
{
    [Test]
    public void TheTuneIsSixteenBarsOfItsScaleAndGoesHomeOnceOnTheLastWord()
    {
        var all = OldSong.Lines.SelectMany(l => l).ToArray();
        var sung = all.Where(n => !n.Silent).ToArray();
        Assert.AreEqual(OldSong.Bars * OldSong.EighthsPerBar, all.Sum(n => n.eighths));
        foreach (var n in sung) CollectionAssert.Contains(OldSong.Scale, n.degree % OldSong.Highest, n.word);
        Assert.AreEqual(1, sung.Count(n => n.degree == OldSong.Turn));
        Assert.AreEqual("side", sung.Single(n => n.degree == OldSong.Turn).word);
        Assert.AreEqual(1, sung.Count(n => n.degree == 0));
        Assert.AreEqual(0, sung.Last().degree);
        Assert.AreEqual("home.", sung.Last().word);
        Assert.LessOrEqual(sung.Max(n => n.degree) - sung.Min(n => n.degree), 12);
    }

    [Test]
    public void TheNotesCarryTheSongsWords()
    {
        for (int l = 0; l < OldSong.Lines.Length; l++)
        {
            string carried = string.Join(" ", OldSong.Lines[l].Where(n => n.word != "" && n.word != "-").Select(n => n.word)).Replace("- ", "");
            Assert.AreEqual(OldSong.Words[l].TrimEnd('.'), carried.TrimEnd('.'));
        }
    }

    [Test]
    public void AHumFollowsTheTuneAndIsNeverQuiteStill()
    {
        var notes = OldSong.Timed(2.3f, 0.5f, 0, 2, 0.2f, 0.03f, 71u);
        var who = SongRecipes.Mender;
        var a = SungVoice.Sing(who, notes, 21f);
        CollectionAssert.AreEqual(a, SungVoice.Sing(who, notes, 21f));
        var off = new System.Collections.Generic.List<double>();
        foreach (var n in notes)
        {
            if (n.lasts < 0.45f) continue;
            double hz = Hz(a, n.at + 0.6f * n.lasts, who.home * Math.Pow(2.0, n.note.degree / 12.0));
            off.Add(1200.0 * Math.Log(hz / who.home, 2.0) - 100.0 * n.note.degree);
        }
        Assert.Greater(off.Count, 8);
        foreach (double cents in off) Assert.Less(Math.Abs(cents), 60.0);
        Assert.Greater(off.Max() - off.Min(), 5.0);
    }

    static double Hz(float[] x, float at, double near)
    {
        int from = (int)(at * Noise.Rate) - 700, best = 0;
        double most = double.MinValue;
        double Alike(int lag)
        {
            double sum = 0.0;
            for (int i = 0; i < 1400; i++) sum += x[from + i] * (double)x[from + i + lag];
            return sum;
        }
        for (int lag = (int)(Noise.Rate / near / 1.12); lag <= (int)(Noise.Rate / near * 1.12) + 1; lag++)
            if (Alike(lag) > most)
            {
                most = Alike(lag);
                best = lag;
            }
        double a = Alike(best - 1), c = Alike(best + 1);
        return Noise.Rate / (best + 0.5 * (a - c) / (a - 2.0 * most + c));
    }

    [Test]
    public void FourRowersNeverStartTogether()
    {
        var starts = SongRecipes.RowerLate.OrderBy(t => t).ToArray();
        Assert.AreEqual(SongRecipes.Rowers, starts.Length);
        for (int i = 1; i < starts.Length; i++) Assert.GreaterOrEqual(starts[i] - starts[i - 1], 0.02f - 1e-6f);
        CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, SongRecipes.RowerJoins);
    }

    [Test]
    public void EveryClipIsAsLongAsItSaysAndNeverBroken()
    {
        foreach (var r in SongRecipes.All) Whole(r);
    }

    [Test]
    public void NoMadeLineOfTheOldSongIsTooLoudForItsClip()
    {
        for (int line = 0; line < 4; line++)
        {
            var made = new List<(string what, SungLine line)> { ("the fire", new SungLine { line = line, how = SungAs.TheFire }), ("a breath", new SungLine { line = line, how = SungAs.BreathOnly }) };
            foreach (int seed in new[] { 1631, 1662, 1693, 1724, 1755 })
                foreach (bool old in new[] { false, true })
                    foreach (var how in new[] { SungAs.Alone, SungAs.Hummed })
                        made.Add(($"{how} {seed}{(old ? " old" : "")}", new SungLine { line = line, how = how, mouth = HumMouth.Of(seed, seed % 2 == 0, seed == 1693, old), old = old, child = seed == 1693 }));
            foreach (var (what, one) in made)
            {
                float peak = SungLines.PeakOf(SungLines.Of(one));
                TestContext.Out?.WriteLine($"line {line}, {what}: {peak:0.00}");
                Assert.LessOrEqual(peak, SungLines.Peak + 1e-4f, $"line {line}, {what}");
                Assert.Greater(peak, 0.02f, $"line {line}, {what}, is heard");
            }
        }
    }

    static void Whole(SoundRecipe r)
    {
        var a = r.Once();
        Assert.AreEqual((int)(r.seconds * Noise.Rate), a.Length, r.name);
        Assert.IsFalse(a.Any(v => float.IsNaN(v) || float.IsInfinity(v)), r.name);
        Assert.AreEqual(Noise.Top, a.Max(v => Math.Abs(v)), 1e-4f, r.name);
        Assert.Less(Math.Abs(a[a.Length - 1]), 0.05f, r.name + " ends before its voice does");
    }

    [Test]
    public void TheSongIsAskedForOnlyBehindItsSwitch()
    {
        bool was = NewSounds.Song;
        try
        {
            NewSounds.Song = false;
            Assert.IsEmpty(SongRecipes.Played);
            Assert.IsEmpty(StormHeard.Played);
            Assert.IsFalse(AskedRecipes.Played.Any(p => p.group == SongRecipes.Group));
            int before = AskedRecipes.Played.Length;
            NewSounds.Song = true;
            Assert.AreEqual(before + SongRecipes.All.Length, AskedRecipes.Played.Length);
            Assert.AreEqual(SongRecipes.All.Length, SongRecipes.All.Select(r => r.name).Distinct().Count());
        }
        finally
        {
            NewSounds.Song = was;
        }
    }
}
