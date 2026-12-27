// The sign that one's microphone is open (MicShell): a shell whose halves stand apart while friends hear and lie shut while muted, told apart at the size it is drawn, still, clear as it changes and faint after; and what the menu says before the microphone opens.
using System.Text;
using NUnit.Framework;

public class MicShellTests
{
    static string Drawn(bool open, int n = 26)
    {
        var s = new StringBuilder();
        for (int y = n - 1; y >= 0; y--)
        {
            for (int x = 0; x < n; x++) s.Append(" .:*#"[(int)System.Math.Round(MicShell.Covers(open, (x + 0.5f) / n, (y + 0.5f) / n) * 4f)], 2);
            s.Append('\n');
        }
        return s.ToString();
    }

    [Test]
    public void OpenAndShutAreToldApartAtTheSizeTheyAreDrawn()
    {
        TestContext.Out.WriteLine(Drawn(true) + "\n" + Drawn(false));
        const int n = 26;
        float differs = 0f, open = 0f, shut = 0f, gap = 0f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float a = MicShell.Covers(true, (x + 0.5f) / n, (y + 0.5f) / n), b = MicShell.Covers(false, (x + 0.5f) / n, (y + 0.5f) / n);
                Assert.That(a, Is.InRange(0f, 1f));
                Assert.That(b, Is.InRange(0f, 1f));
                differs += System.Math.Abs(a - b);
                open += a;
                shut += b;
                if (x is 12 or 13 && y > 14) gap += a;
                if (x is 0 or n - 1 || y is 0 or n - 1) Assert.Less(a + b, 0.6f, "it stands clear of its square's edge");
            }
        Assert.Greater(differs / (open + shut), 0.4f);
        Assert.Less(gap, 0.5f, "the halves stand apart at the top");
    }

    [Test]
    public void ItIsClearAsItChangesThenFaintAndNeverBlinks()
    {
        foreach (bool open in new[] { true, false })
        {
            float was = MicShell.Alpha(open, 0f);
            Assert.AreEqual(MicShell.Clear, was);
            for (float t = 0f; t < 60f; t += 0.1f)
            {
                float now = MicShell.Alpha(open, t);
                Assert.LessOrEqual(now, was);
                Assert.Greater(now, 0.2f, "there to be seen as long as it is so");
                was = now;
            }
        }
        Assert.Greater(MicShell.Alpha(true, 60f), MicShell.Alpha(false, 60f));
    }

    [Test]
    public void TheMenuSaysItBeforeOnePresses()
    {
        StringAssert.Contains("opens your microphone", MenuWords.BeforeTheMicrophone(false));
        StringAssert.Contains("<b>M</b> mutes you", MenuWords.BeforeTheMicrophone(false));
        StringAssert.Contains("stays muted", MenuWords.BeforeTheMicrophone(true));
        Assert.AreEqual("Your microphone: open", MenuWords.MicrophoneRow(false));
        Assert.AreEqual("Your microphone: muted", MenuWords.MicrophoneRow(true));
    }
}
