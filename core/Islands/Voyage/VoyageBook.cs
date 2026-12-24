// What the whole voyage writes down as it goes (TheVoyage): each chapter with the hour of play it began and ended at, what is seen and heard first in it, every thing met with its minute, every line somebody said and where they stood, the stretches with nothing met and those with nothing to do, and whatever broke a rule of the story.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public sealed class VoyageChapter
{
    public string name, first, doing;
    public double began, ended = double.NaN, worldBegan, worldEnded;
    public int saves, friends;
    public double worked;

    public double Hours => (ended - began) / 3600.0;
}

public readonly struct VoyageStretch
{
    public readonly double from, minutes;
    public readonly string chapter, doing;

    public VoyageStretch(double from, double minutes, string chapter, string doing) => (this.from, this.minutes, this.chapter, this.doing) = (from, minutes, chapter, doing);
}

public sealed class VoyageBook
{
    public const double IdleMost = 20.0, CountsFrom = 6.0;

    public readonly List<VoyageChapter> chapters = new();
    public readonly List<(double played, string what)> met = new();
    public readonly List<(double played, string who, string where, string said)> lines = new();
    public readonly List<VoyageStretch> quiet = new(), idle = new();
    public readonly List<string> wrong = new();
    double lastMet, idleFrom = double.NaN;
    string doing = "", idling = "";
    double longest;
    readonly SortedDictionary<string, double> since = new(StringComparer.Ordinal);

    public VoyageChapter Now => chapters.Count == 0 ? null : chapters[^1];

    public static string Hour(double played) => string.Format(CultureInfo.InvariantCulture, "{0:0.00}", played / 3600.0);

    readonly System.Diagnostics.Stopwatch works = System.Diagnostics.Stopwatch.StartNew();

    public void Chapter(string name, double played, double world)
    {
        if (Now != null) Now.worked = works.Elapsed.TotalSeconds;
        works.Restart();
        if (Now != null) (Now.ended, Now.worldEnded) = (played, world);
        chapters.Add(new VoyageChapter { name = name, began = played, worldBegan = world });
    }

    public void Ends(double played, double world)
    {
        Quiet(played);
        (Now.ended, Now.worldEnded) = (played, world);
    }

    public void Met(double played, string what)
    {
        Quiet(played);
        met.Add((played, what));
        Now.first ??= what;
        Idled(played);
    }

    void Quiet(double played)
    {
        double minutes = (played - lastMet) / 60.0;
        if (minutes >= CountsFrom)
        {
            string most = since.Count == 0 ? doing : since.OrderByDescending(k => k.Value).First().Key;
            quiet.Add(new VoyageStretch(lastMet, minutes, Now.name, most));
        }
        lastMet = played;
        since.Clear();
    }

    public void Did(double played, double seconds, string what, bool chosen)
    {
        doing = what;
        since[what] = (since.TryGetValue(what, out double had) ? had : 0.0) + seconds;
        if (chosen)
        {
            Idled(played);
            return;
        }
        if (double.IsNaN(idleFrom)) (idleFrom, idling) = (played - seconds, what);
        longest = Math.Max(longest, (played - idleFrom) / 60.0);
    }

    void Idled(double played)
    {
        if (double.IsNaN(idleFrom)) return;
        double minutes = (played - idleFrom) / 60.0;
        if (minutes >= 1.0) idle.Add(new VoyageStretch(idleFrom, minutes, Now.name, idling));
        if (minutes > IdleMost) Wrong(played, $"{minutes:0} minutes with nothing anybody would choose: {idling}");
        idleFrom = double.NaN;
    }

    public void Says(double played, string who, string where, string said) => lines.Add((played, who, where, said));

    public void Wrong(double played, string what)
    {
        string said = $"{Now?.name}, hour {Hour(played)}: {what}";
        if (wrong.Count < 60 && !wrong.Contains(said)) wrong.Add(said);
    }

    public IEnumerable<VoyageStretch> Dullest(int many) => quiet.OrderByDescending(q => q.minutes).Take(many);
}
