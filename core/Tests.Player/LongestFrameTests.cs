// The longest frame of a session (#1647, LongestFrame): the longest is kept with when and what it did, a shorter one after it changes nothing and is never asked what it did, and the line says how many were over a hitch and a stall.
using NUnit.Framework;

public class LongestFrameTests
{
    [Test]
    public void TheLongestIsKeptWithWhatItDid()
    {
        var longest = new LongestFrame();
        int asked = 0;
        string Did(string what)
        {
            asked++;
            return what;
        }
        Assert.That(longest.Said, Does.Contain("none counted"));
        longest.Frame(12.0, 61.0, () => Did("nothing much"));
        longest.Frame(140.5, 75.0, () => Did("{before:140.5_update:120[ValleyChemShown.Make:110]}"));
        longest.Frame(40.0, 80.0, () => Did("a hitch"));
        Assert.That(asked, Is.EqualTo(2), "a frame that is not the longest is not asked");
        Assert.That((longest.Ms, longest.At, longest.Hitches, longest.Stalls), Is.EqualTo((140.5, 75.0, 2, 1)));
        Assert.That(longest.Said, Is.EqualTo("LONGEST FRAME 140.5 ms, 75 s after the start {before:140.5_update:120[ValleyChemShown.Make:110]}; 3 frames counted after the first minute, 2 over 33 ms, 1 over 100"));
    }
}
