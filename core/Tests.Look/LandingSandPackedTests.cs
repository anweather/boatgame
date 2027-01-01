// The sand one lands on as the card holds it (660): every size of its four packed pictures is near what was drawn, its last two, the pebbles and what lives in the sand, are the very same, all of it is under 18 MB, the second start reads it from the disk, and the packer keeps what blocks can keep.
using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

[NonParallelizable]
public class LandingSandPackedTests
{
    static readonly Lazy<byte[][]> whole = new(LandingSand.Levels), packed = new(() => LandingSandPacked.Of(whole.Value));

    [Test]
    public void ItIsNearWhatWasDrawnInEverySizeAndWhatLivesInItIsTheSame()
    {
        var seen = LandingSandPacked.Seen(packed.Value);
        Assert.That(packed.Value.Sum(l => (long)l.Length), Is.LessThan(18_000_000));
        for (int level = 0; level < seen.Length; level++)
        {
            int one = LandingSandPacked.Whole(level);
            Assert.IsTrue(seen[level].AsSpan(LandingSand.Shingle * one).SequenceEqual(whole.Value[level].AsSpan(LandingSand.Shingle * one)), $"what lives in the sand, size {level}");
            for (int picture = 0; picture < LandingSandPacked.Pictures; picture++)
            {
                double off = 0;
                for (int k = picture * one; k < (picture + 1) * one; k++) off += (seen[level][k] - whole.Value[level][k]) * (double)(seen[level][k] - whole.Value[level][k]);
                Assert.That(Math.Sqrt(off / one), Is.LessThan(picture is LandingSand.Strand or LandingSand.Ripples ? 12 : 6), $"picture {picture}, size {level}");
            }
        }
    }

    [Test]
    public void ThePebblesAndWhatLivesInTheSandAreReadOnlyFromTheWholePictures()
    {
        string at = Path.GetDirectoryName(typeof(LandingSandPackedTests).Assembly.Location);
        while (!Directory.Exists(Path.Combine(at, "unity", "Assets"))) at = Path.GetDirectoryName(at);
        var files = Directory.GetFiles(Path.Combine(at, "unity/Assets/Boat/Scripts"), "*.hlsl", SearchOption.AllDirectories).Concat(Directory.GetFiles(Path.Combine(at, "unity/Assets/Boat/Scripts"), "*.shader", SearchOption.AllDirectories));
        var reads = files.SelectMany(f => System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(f), @"Beach(\w+)\([^;]*?Laid(Shingle|Life),").Select(m => (file: Path.GetFileName(f), by: m.Groups[1].Value))).ToArray();
        Assert.That(reads.Length, Is.GreaterThanOrEqualTo(5));
        foreach (var (file, by) in reads) Assert.AreEqual("Whole", by, $"{file} reads a picture the packed ones have not");
    }

    [Test]
    public void AFlatBlockAndASlopeAreKeptToAStep()
    {
        var flat = Enumerable.Range(0, 64).Select(k => (byte)(new[] { 128, 7, 255, 90 }[k % 4])).ToArray();
        Assert.That(FineBlocks.Unpacked(FineBlocks.Packed(flat, 4, 4), 4, 4).Zip(flat, (a, b) => Math.Abs(a - b)).Max(), Is.LessThanOrEqualTo(1));
        var slope = Enumerable.Range(0, 64).Select(k => (byte)(40 + k / 4 * 10)).ToArray();
        Assert.That(FineBlocks.Unpacked(FineBlocks.Packed(slope, 4, 4), 4, 4).Zip(slope, (a, b) => Math.Abs(a - b)).Max(), Is.LessThanOrEqualTo(3));
    }

    [Test]
    public void TheSecondStartReadsTheSameAndHalfAFileIsNotTaken()
    {
        var before = (RockKept.Folder, RockKept.Shipped);
        string folder = Path.Combine(Path.GetTempPath(), "sand-packed-" + Guid.NewGuid().ToString("N"));
        try
        {
            (RockKept.Folder, RockKept.Shipped) = (folder, null);
            WorkKept.CodeFrom(() => "one build");
            var first = LandingSandPacked.Levels();
            string file = Directory.GetFiles(folder).Single();
            var written = File.GetLastWriteTimeUtc(file);
            var again = LandingSandPacked.Levels();
            for (int level = 0; level < first.Length; level++) Assert.IsTrue(first[level].AsSpan().SequenceEqual(again[level]), $"size {level}");
            Assert.AreEqual(written, File.GetLastWriteTimeUtc(file));
            File.WriteAllBytes(file, File.ReadAllBytes(file).Take(5000).ToArray());
            Assert.IsTrue(LandingSandPacked.Levels()[0].AsSpan().SequenceEqual(first[0]));
        }
        finally
        {
            (RockKept.Folder, RockKept.Shipped) = before;
            WorkKept.CodeFrom(null);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }

    [Test]
    public void AStartWithOtherSwitchesReadsTheSameFile()
    {
        var before = (RockKept.Folder, RockKept.Shipped);
        string folder = Path.Combine(Path.GetTempPath(), "sand-packed-" + Guid.NewGuid().ToString("N"));
        try
        {
            (RockKept.Folder, RockKept.Shipped) = (folder, null);
            WorkKept.CodeFrom(() => "one build");
            LandingSandPacked.Levels();
            WorkKept.CodeFrom(() => "one build\n-start-hour 23");
            LandingSandPacked.Levels();
            Assert.AreEqual(1, Directory.GetFiles(folder).Length);
        }
        finally
        {
            (RockKept.Folder, RockKept.Shipped) = before;
            WorkKept.CodeFrom(null);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
