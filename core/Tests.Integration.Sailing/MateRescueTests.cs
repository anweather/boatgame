// A mate over the ship's side and their friends aboard (#1693, MateRescue), sailed whole on the core's sea in a fresh and a strong wind: rowed straight back at once she is lost to them; the sail down, the wheel hard over and then the oars bring her beside them. The long tests hold the bars: one friend alone saves at least half in either wind, whether they act after 2, 5, 10 or 20 seconds, two save more, and her hull runs nobody over.
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

public class MateRescueTests
{
    static readonly float[] Afters = { 2f, 5f, 10f, 20f }, Courses = { 70f, 90f, 110f, 130f, 150f, 170f };

    static MateFallen Of(RescueHands how, float wind, float after, float off, bool mended = true) => new() { how = how, wind = wind, after = after, off = off, calls = mended, course = mended };

    static MateEnded[] All(RescueHands how, float wind)
    {
        var falls = (from after in Afters from off in Courses select Of(how, wind, after, off)).ToArray();
        var ends = new MateEnded[falls.Length];
        Parallel.For(0, falls.Length, i => ends[i] = new MateRescue(falls[i]).Play());
        return ends;
    }

    [Test]
    public void SailDownWheelOverThenTheOarsBringsHerBesideThem()
    {
        var e = new MateRescue(Of(RescueHands.HardOverThenOars, 2f, 5f, 90f)).Play();
        Assert.IsTrue(e.aboard, "aboard again");
        Assert.Less(e.seconds, 180f);
        Assert.IsFalse(e.struck, e.hit);
    }

    [Test]
    public void RowedStraightBackAtOnceSheIsTooLate() => Assert.IsTrue(new MateRescue(Of(RescueHands.RowedStraightBack, 2f, 10f, 110f, false)).Play().lost);

    [Test, Category("Long")]
    public void OneFriendAloneSavesHalfInAFreshAndInAStrongWindAndTwoSaveMore()
    {
        foreach (float wind in new[] { 2f, 3f })
        {
            var alone = All(RescueHands.HardOverThenOars, wind);
            var both = All(RescueHands.TwoFriends, wind);
            Assert.GreaterOrEqual(alone.Count(e => e.aboard) * 2, alone.Length, $"one friend, wind {wind}");
            Assert.GreaterOrEqual(both.Count(e => e.aboard), alone.Count(e => e.aboard) + 3, $"two friends, wind {wind}");
            foreach (var e in alone.Concat(both)) Assert.IsFalse(e.struck, e.hit);
        }
    }
}
