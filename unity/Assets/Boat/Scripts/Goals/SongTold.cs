using System.Collections.Generic;
using System.Globalization;

// All that one machine must be told of the old song to show what every other shows (behind -song-in-pieces): the crew's story (SongStory, the only part that is saved), the song being sung at the village's fire and when it began, when each singer last went from one thing to the next (SingerDoes: singing on the quay, coming to sit by the gangway, going aboard, coming ashore at home), and what each last said, to whom. A few short lines of text, sent whenever they change and again every few seconds for whoever has just joined; everything else is worked out from them and the shared clock.
public enum SingerDoes { SingsOnTheQuay, SitsByTheGangway, GoesAboard, ComesAshore }

public enum SingerSays { Market, Asks, Called, Waits, Stays, Next, WayThere, Aboard, AtTheFire, AtHome }

public readonly struct SingerMoment
{
    public readonly SingerDoes does;
    public readonly double at;

    public SingerMoment(SingerDoes does, double at)
    {
        this.does = does;
        this.at = at;
    }
}

public readonly struct SingerWords
{
    public readonly int place, to, about;
    public readonly SingerSays says;
    public readonly double at;

    public SingerWords(int place, int to, SingerSays says, int about, double at)
    {
        this.place = place;
        this.to = to;
        this.says = says;
        this.about = about;
        this.at = at;
    }
}

public sealed class SongTold
{
    public const string Fire = "fire", Does = "does", Says = "says";

    public SongStory story;
    public FireSong fire;
    public double fireAt = double.NegativeInfinity;
    public readonly SortedDictionary<int, SingerMoment> moments = new();
    public readonly SortedDictionary<int, SingerWords> said = new();

    public SongTold(SongStory story) => this.story = story;

    static string Say(double v) => v.ToString("R", CultureInfo.InvariantCulture);

    static string Say(int v) => v.ToString(CultureInfo.InvariantCulture);

    public string Text()
    {
        var lines = new List<string> { story.Text() };
        if (fire != null) lines.Add($"{Fire} {Say(fireAt)} {Say(fire.known)} {Say(fire.fresh)}");
        foreach (var m in moments) lines.Add($"{Does} {Say(m.Key)} {Say((int)m.Value.does)} {Say(m.Value.at)}");
        foreach (var s in said.Values) lines.Add($"{Says} {Say(s.place)} {Say(s.to)} {Say((int)s.says)} {Say(s.about)} {Say(s.at)}");
        return string.Join("\n", lines);
    }

    static double Number(string s) => double.Parse(s, CultureInfo.InvariantCulture);

    static int Whole(string s) => int.Parse(s, CultureInfo.InvariantCulture);

    public static bool TryRead(string text, List<SongKeeper> keepers, out SongTold told)
    {
        var lines = (text ?? "").Split('\n');
        told = null;
        if (!SongStory.TryRead(lines[0], keepers, out var story)) return false;
        var read = new SongTold(story);
        try
        {
            for (int k = 1; k < lines.Length; k++)
            {
                var w = lines[k].Split(' ');
                if (w[0] == Fire) (read.fireAt, read.fire) = (Number(w[1]), new FireSong(Whole(w[2]), Whole(w[3])));
                else if (w[0] == Does) read.moments[Whole(w[1])] = new SingerMoment((SingerDoes)Whole(w[2]), Number(w[3]));
                else if (w[0] == Says) read.said[Whole(w[1])] = new SingerWords(Whole(w[1]), Whole(w[2]), (SingerSays)Whole(w[3]), Whole(w[4]), Number(w[5]));
            }
        }
        catch (System.Exception e) when (e is System.FormatException or System.IndexOutOfRangeException or System.OverflowException)
        {
            return false;
        }
        told = read;
        return true;
    }
}
