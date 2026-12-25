// The .NET build against the Editor (T08): each question in editor-numbers.txt (written by `node tools/measure/weather/weather.mjs kept` in the open Editor) asked again here, out of Unity, must have the Editor's answer, number for number: the storms counted at the B50 places, the stormy seas, the home waters, the weather ahead and the sea at 100 places and times: the same waves, the places and times to the bit, and the heights within 2 cm and the velocities within 3 cm/s (the Editor's Mono works a float sum at double precision, so its last bits differ: the largest difference measured 4.6 mm and 1.7 cm/s, and 1.2 cm in the biggest great storm's 10 m sea, B141).
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

public class EditorNumbersTests
{
    public static IEnumerable<TestCaseData> Questions()
    {
        var file = Path.Combine(TestContext.CurrentContext.TestDirectory, "editor-numbers.txt");
        string[] ask = null;
        var answer = new List<string>();
        foreach (var line in File.ReadAllText(file).Replace("\r\n", "\n").Split('\n'))
        {
            if (line.StartsWith("> "))
            {
                if (ask != null) yield return Case(ask, answer);
                ask = line.Substring(2).Split(' ');
                answer.Clear();
            }
            else if (ask != null) answer.Add(line);
        }
        if (ask != null) yield return Case(ask, answer);
    }

    static readonly HashSet<string> LongQuestions = new HashSet<string>
    {
        "fog village 30 1",
        "fog across60 30 1",
        "ahead crossing 3 --reach 3.9 --storm-in 600",
        "waves 100",
        "count seas 30 1 1",
    };

    static TestCaseData Case(string[] ask, List<string> answer)
    {
        var question = string.Join(" ", ask);
        var data = new TestCaseData((object)ask, string.Join("\n", answer).TrimEnd()).SetName("TheEditorsAnswerTo(" + question + ")");
        return LongQuestions.Contains(question) ? data.SetCategory("Long") : data;
    }

    [TestCaseSource(nameof(Questions))]
    public void TheEditorsAnswer(string[] ask, string editors)
    {
        var ours = Program.Run(ask).Replace("\r\n", "\n").TrimEnd();
        if (ours == editors) return;
        if (ask[0] == "waves")
        {
            TheSameSea(editors.Split('\n'), ours.Split('\n'));
            return;
        }
        var a = editors.Split('\n');
        var b = ours.Split('\n');
        for (int i = 0; i < System.Math.Max(a.Length, b.Length); i++)
        {
            string x = i < a.Length ? a[i] : "(none)", y = i < b.Length ? b[i] : "(none)";
            if (x != y) Assert.Fail($"line {i + 1} differs from the Editor's:\n  the Editor's:     {x}\n  the .NET build's: {y}");
        }
    }

    static readonly float[] SeaWithin = { 0f, 0f, 1e-4f, 0.02f, 0.03f, 0.03f, 0.03f, 0.02f, 1e-4f };

    static void TheSameSea(string[] editors, string[] ours)
    {
        Assert.AreEqual(editors.Length, ours.Length, "how many samples");
        for (int i = 0; i < editors.Length; i++)
        {
            var a = editors[i].Split(' ');
            var b = ours[i].Split(' ');
            Assert.AreEqual(a[0], b[0], "the sample");
            Assert.AreEqual(a[10], b[10], $"sample {a[0]}: the time");
            Assert.AreEqual(a[11] + " " + a[12], b[11] + " " + b[12], $"sample {a[0]}: the waves drawn and floated on");
            for (int k = 0; k < SeaWithin.Length; k++)
            {
                float x = Float(a[1 + k]), y = Float(b[1 + k]);
                Assert.That(System.Math.Abs(x - y), Is.LessThanOrEqualTo(SeaWithin[k]), $"sample {a[0]}, column {k + 1}: the Editor's {x}, the .NET build's {y}");
            }
        }
    }

    static float Float(string hex) => System.BitConverter.Int32BitsToSingle(int.Parse(hex, System.Globalization.NumberStyles.HexNumber));

    [Test, Category("Smoke")]
    public void EveryTableIsAsked()
    {
        var kinds = new HashSet<string>();
        foreach (var q in Questions()) kinds.Add(((string[])q.Arguments[0])[0]);
        Assert.That(kinds, Is.SupersetOf(new[] { "count", "home", "ahead", "waves" }));
    }
}
