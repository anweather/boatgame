using System.Globalization;
using System.Text;
using UnityEngine;

// What the host tells of the third note (brief 390), a line of numbers a friend's machine reads: who waits, sings or sleeps and since which moment of the world's clock, what comes next and when, where the child is, how far the net is up. The same line for whoever joins half way.
public sealed partial class ThirdKeeping
{
    public string Text()
    {
        var b = new StringBuilder();
        void N(double v) => b.Append(b.Length == 0 ? "" : " ").Append(v.ToString("0.###", CultureInfo.InvariantCulture));
        N(Format);
        foreach (var w in all)
        {
            N((int)w.state);
            N((int)w.next);
            N(w.began);
            N(w.Waits ? w.turns : -1.0);
            N(w.day);
        }
        foreach (double v in new[] { came, station, round, judged, net, light, townIn }) N(v);
        return b.ToString();
    }

    public const int Numbers = 1 + Three * 5 + 7;

    public bool Read(string text)
    {
        var w = text.Split(' ');
        var n = new double[w.Length];
        for (int i = 0; i < w.Length; i++) if (!double.TryParse(w[i], NumberStyles.Float, CultureInfo.InvariantCulture, out n[i])) return false;
        if (n.Length != Numbers || (int)n[0] != Format) return false;
        var again = new bool[Three];
        int at = 1;
        for (int i = 0; i < Three; i++, at += 5)
        {
            var a = all[i];
            var (state, began) = ((ThirdState)(int)n[at], n[at + 2]);
            again[i] = a.state != state || System.Math.Abs(a.began - began) > 0.01;
            (a.state, a.next, a.began, a.turns, a.day) = (state, (ThirdState)(int)n[at + 1], began, n[at + 3] < 0.0 ? double.MaxValue : n[at + 3], (int)n[at + 4]);
        }
        (came, station, round, judged) = (Mathf.Clamp((int)n[at], 0, Three), Mathf.Clamp((int)n[at + 1], 0, Three), (int)n[at + 2], (int)n[at + 3]);
        (net, light, townIn) = ((float)n[at + 4], (float)n[at + 5], n[at + 6]);
        for (int i = 0; i < Three; i++) if (again[i]) Again(i);
        return true;
    }
}
