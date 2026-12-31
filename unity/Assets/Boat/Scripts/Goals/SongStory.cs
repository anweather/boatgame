// One crew's whole story of the old song (docs/design/studies/ship-to-the-door.md), behind SongPieces.Flag, off: which lines it has (SongHeard), who sits on their bundle by its gangway, who came home with it and on which day, whether it has stood at the Evening Door, how often it has been home since the song was whole, which evening the village last sang and how much of it, and when the great storm was given its beginning (RuinBegins). The machine that decides changes it and hands the others its Text, which is the save's too; an older save has none and reads as a crew that has heard nothing.
using System.Collections.Generic;
using System.Globalization;

public sealed class SongStory
{
    public const string First = "song1";
    public const int Nobody = -1;
    const char Between = ';';

    public readonly List<SongKeeper> keepers;
    readonly SortedDictionary<int, int> homeOn = new();
    readonly HashSet<int> livesHere = new();
    readonly SortedSet<int> newAtTheFire = new();

    public SongHeard Heard { get; private set; }
    public int Waits { get; private set; } = Nobody;
    public bool SeenTheDoor { get; private set; }
    public int CallsWithItWhole { get; private set; }
    public int SungOn { get; private set; } = Nobody;
    public int SungLines { get; private set; }
    public double StormGivenAt { get; private set; }

    public SongStory(List<SongKeeper> keepers)
    {
        this.keepers = keepers;
        Heard = new SongHeard(keepers);
    }

    public IReadOnlyDictionary<int, int> HomeOn => homeOn;

    public int HomeTurns { get; private set; }

    public IEnumerable<int> Came => homeOn.Keys;

    public int CameOn(int place) => homeOn[place];

    public bool LivesAtHome(int place) => livesHere.Contains(place);

    public bool SingsAt(int place) => Heard.Wanted(place) != null;

    public SongKeeper? HeardThrough(int place)
    {
        if (Heard.Wanted(place) is not { } k) return null;
        if (k.comesHome) Waits = place;
        else Heard.Heard(place);
        return k;
    }

    public bool BundleAboard(int place)
    {
        if (Heard.Wanted(place) is not { comesHome: true }) return false;
        Heard.Heard(place);
        if (Waits == place) Waits = Nobody;
        return true;
    }

    public bool BundleAshore(int place)
    {
        if (!Heard.StaysBehind(place)) return false;
        Waits = place;
        return true;
    }

    public void CrewLeft() => Waits = Nobody;

    void Lives(int place, int day)
    {
        homeOn[place] = day;
        livesHere.Add(place);
    }

    public List<int> LandsAtHome(int day)
    {
        var came = new List<int>(Heard.Aboard.Values);
        Heard.CameHome();
        foreach (int place in came)
        {
            Lives(place, day);
            HomeTurns++;
            newAtTheFire.Add(place);
        }
        if (Heard.Whole) CallsWithItWhole++;
        return came;
    }

    public void Knows(int lines)
    {
        if (lines <= 1) return;
        for (int line = 0; line < SongPieces.Lines; line++)
        {
            if (lines.ToString(CultureInfo.InvariantCulture).Contains((char)('1' + line))) LearnsAtHome(line);
        }
    }

    public int NextUnknown()
    {
        for (int line = 0; line < SongPieces.Lines; line++)
            if (!Heard.Knows(line)) return line;
        return SongPieces.Lines;
    }

    public void LearnsAtHome(int line)
    {
        foreach (var k in keepers)
        {
            if (k.line != line) continue;
            Heard.Heard(k.place);
            Heard.CameHome();
            if (k.comesHome) Lives(k.place, 0);
            HomeTurns++;
            return;
        }
    }

    public int Chapters => Heard.Known + homeOn.Count + (SeenTheDoor ? 1 : 0) + (StormGivenAt > 0.0 ? 1 : 0);

    public void LandsAtTheDoor() => SeenTheDoor = true;

    public int VoiceOf(int line)
    {
        foreach (var k in keepers)
            if (k.line == line && (k.comesHome ? homeOn.ContainsKey(k.place) : Heard.Knows(line))) return k.place;
        return Nobody;
    }

    public bool SingsTonight(int evening) => evening != SungOn || Heard.Known > SungLines;

    public void Sang(int evening)
    {
        SungOn = evening;
        SungLines = Heard.Known;
    }

    public IReadOnlyCollection<int> NotYetHeardAtTheFire() => new List<int>(newAtTheFire);

    public void SangAtTheFire(int place) => newAtTheFire.Remove(place);

    public void StormIsGiven(double world)
    {
        if (StormGivenAt <= 0.0) StormGivenAt = world;
    }

    static string Say(int v) => v.ToString(CultureInfo.InvariantCulture);

    public string Text()
    {
        var home = new List<string>();
        foreach (var h in homeOn) home.Add($"{Say(h.Key)}@{Say(h.Value)}{(newAtTheFire.Contains(h.Key) ? "@new" : "")}");
        return string.Join(Between.ToString(), First, Heard.Text(), string.Join(" ", home), Say(Waits), SeenTheDoor ? "1" : "0", Say(CallsWithItWhole), Say(SungOn), Say(SungLines), StormGivenAt.ToString("R", CultureInfo.InvariantCulture));
    }

    public static bool TryRead(string text, List<SongKeeper> keepers, out SongStory story)
    {
        story = new SongStory(keepers);
        if (string.IsNullOrEmpty(text)) return true;
        var parts = text.Split(Between);
        if (parts.Length != 9 || parts[0] != First || !Number(parts[3], out int waits) || !Number(parts[5], out int calls) || !Number(parts[6], out int sungOn) || !Number(parts[7], out int sungLines) || !double.TryParse(parts[8], NumberStyles.Float, CultureInfo.InvariantCulture, out double given)) return false;
        var read = new SongStory(keepers) { Heard = SongHeard.Read(parts[1], keepers), Waits = waits, SeenTheDoor = parts[4] == "1", CallsWithItWhole = calls, SungOn = sungOn, SungLines = sungLines, StormGivenAt = given };
        foreach (var part in parts[2].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
        {
            var at = part.Split('@');
            if (at.Length is not (2 or 3) || !Number(at[0], out int place) || !Number(at[1], out int day)) return false;
            read.Lives(place, day);
            if (at.Length == 3) read.newAtTheFire.Add(place);
        }
        story = read;
        return true;
    }

    static bool Number(string text, out int v) => int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out v);
}
