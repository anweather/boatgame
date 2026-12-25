using NUnit.Framework;
using UnityEngine;

// A forked bolt's shape (experiment #1533, BoltShape): the same bolt from the same seed, its main channel from head to foot, three to six branches leaving it in its upper two thirds, each dimmer than the main channel and ending in the air above the foot.
public class BoltShapeTests
{
    static readonly Vector3 Head = new(120f, 1650f, -300f), Foot = new(310f, 0f, -80f);

    readonly Vector3[] main = new Vector3[BoltShape.MainPoints];
    readonly Vector3[][] branches = BoltShape.NewBranches();
    readonly float[] brightness = new float[BoltShape.MostBranches];

    int Make(int seed, int key, long spell) => BoltShape.Make(seed, key, spell, Head, Foot, main, branches, brightness);

    static System.Collections.Generic.IEnumerable<(int seed, int key, long spell)> Strikes()
    {
        for (int seed = 1; seed <= 4; seed++)
            for (int key = -7; key < 60; key += 9)
                for (long spell = 0; spell < 40; spell += 3)
                    yield return (seed, key, spell);
    }

    [Test]
    public void TheSameSeedGivesTheSameBolt()
    {
        int count = Make(1, 9999, 17);
        var firstMain = (Vector3[])main.Clone();
        var firstTips = new Vector3[count];
        for (int b = 0; b < count; b++) firstTips[b] = branches[b][BoltShape.BranchPoints - 1];
        var firstBright = (float[])brightness.Clone();
        Assert.That(Make(1, 9999, 17), Is.EqualTo(count));
        Assert.That(main, Is.EqualTo(firstMain));
        for (int b = 0; b < count; b++) Assert.That(branches[b][BoltShape.BranchPoints - 1], Is.EqualTo(firstTips[b]));
        Assert.That(brightness, Is.EqualTo(firstBright));
        Make(1, 9999, 18);
        Assert.That(main, Is.Not.EqualTo(firstMain));
    }

    [Test]
    public void TheMainChannelRunsFromHeadToFoot()
    {
        foreach (var (seed, key, spell) in Strikes())
        {
            Make(seed, key, spell);
            Assert.That(main[0], Is.EqualTo(Head));
            Assert.That(main[BoltShape.MainPoints - 1], Is.EqualTo(Foot));
            for (int i = 1; i < BoltShape.MainPoints; i++) Assert.That(main[i].y, Is.LessThan(main[i - 1].y));
        }
    }

    [Test]
    public void TheMainChannelIsJaggedNotStraight()
    {
        Make(1, 9999, 17);
        float most = 0f;
        for (int i = 0; i < BoltShape.MainPoints; i++)
        {
            var straight = Vector3.Lerp(Head, Foot, i / (BoltShape.MainPoints - 1f));
            most = Mathf.Max(most, (main[i] - straight).magnitude);
        }
        Assert.That(most, Is.GreaterThan(0.02f * (Head.y - Foot.y)));
    }

    [Test]
    public void ThreeToSixBranches()
    {
        var seen = new System.Collections.Generic.HashSet<int>();
        foreach (var (seed, key, spell) in Strikes())
        {
            int count = Make(seed, key, spell);
            Assert.That(count, Is.InRange(BoltShape.FewestBranches, BoltShape.MostBranches));
            seen.Add(count);
        }
        Assert.That(seen, Is.EquivalentTo(new[] { 3, 4, 5, 6 }));
    }

    [Test]
    public void BranchesLeaveInTheUpperTwoThirdsAndEndInTheAir()
    {
        float height = Head.y - Foot.y;
        foreach (var (seed, key, spell) in Strikes())
        {
            int count = Make(seed, key, spell);
            for (int b = 0; b < count; b++)
            {
                var line = branches[b];
                Assert.That(line[0].y, Is.GreaterThanOrEqualTo(Foot.y + height / 3f));
                Assert.That(line[0].y, Is.LessThan(Head.y));
                Assert.That(System.Array.IndexOf(main, line[0]), Is.GreaterThan(0));
                for (int i = 0; i < line.Length; i++) Assert.That(line[i].y, Is.GreaterThan(Foot.y + 0.05f * height));
                Assert.That(line[line.Length - 1].y, Is.LessThan(line[0].y));
            }
        }
    }

    [Test]
    public void EachBranchIsDimmerThanTheMainChannel()
    {
        foreach (var (seed, key, spell) in Strikes())
        {
            int count = Make(seed, key, spell);
            for (int b = 0; b < count; b++) Assert.That(brightness[b], Is.InRange(BoltShape.DimmestBranch - 0.01f, BoltShape.BrightestBranch).And.LessThan(1f));
        }
    }

    [Test]
    public void BranchesLowerDownAreShorterOnTheWhole()
    {
        float high = 0f, low = 0f;
        int highs = 0, lows = 0;
        float middle = Head.y - (Head.y - Foot.y) / 3f;
        foreach (var (seed, key, spell) in Strikes())
        {
            int count = Make(seed, key, spell);
            for (int b = 0; b < count; b++)
            {
                float length = (branches[b][BoltShape.BranchPoints - 1] - branches[b][0]).magnitude;
                if (branches[b][0].y > middle) { high += length; highs++; }
                else { low += length; lows++; }
            }
        }
        Assert.That(low / lows, Is.LessThan(high / highs));
    }

    [Test]
    public void TodaysBoltWandersFromHeadToFootMostAtItsMiddle()
    {
        var path = BoltShape.Wandered(1, 5, 12, Head, Foot, 130f, 1f, new Vector3[18]);
        Assert.That(Vector3.Distance(path[0], Head), Is.LessThan(1e-3f));
        Assert.That(Vector3.Distance(path[17], Foot), Is.LessThan(1e-3f));
        for (int i = 0; i < path.Length; i++)
        {
            float t = i / 17f, aside = Vector3.Distance(path[i], Vector3.Lerp(Head, Foot, t));
            Assert.That(aside, Is.LessThanOrEqualTo(Mathf.Sin(t * Mathf.PI) * 130f * 0.71f + 1e-3f));
        }
        Assert.That(BoltShape.Wandered(1, 5, 12, Head, Foot, 130f, 1f, new Vector3[18]), Is.EqualTo(path));
    }
}
