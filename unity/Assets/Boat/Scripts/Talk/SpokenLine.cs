using System.Collections.Generic;

// One line of somebody's own words (#1567), read from the compendium's text (docs/design/cities/<id>/says.txt for a city, docs/design/cities/home/says/ for each of home's twenty-four and of the first landfall's twelve): the words, and by the plain tags before the colon what must be so for it to be said: the part of the day, the weather, who is speaking, what the crew has done ("+hut"; within a few days, or "since" for good) and what it has not ("-found-lamp"), whether it is said once ever, whether it is one everybody knows they say, whether it is the first thing asked of a stranger who comes to one of a town's edges (stranger: at no other time), and a word it gives the crew to carry (">blue-mat"). A line tagged first-wood or first-resin is the first thing said to a crew that has never talked and still lacks that for a canoe (CrewLacks), and is said at no other time; a line tagged with a good ("?resin*2") is what they lack and how many, one tagged paid what they say as they pay for it, both said of a job from their own hand only. A line that names a part of the day and no weather is not said in rain or storm; {4} is the name of the town's fifth person.
public enum CrewLacks { Nothing, Wood, Resin, Mast, Sitting, Night }

public enum SpokenPart { Dawn, Work, Noon, Evening, Night }

public sealed class SpokenLine
{
    public const string Any = "any", Day = "day", Dry = "dry", After = "after", Hello = "hello", Bye = "bye", Stranger = "stranger", Once = "once", Often = "often", Since = "since", Old = "old", Child = "child", Paid = "paid", FirstWood = "first-wood", FirstMast = "first-mast", FirstSea = "first-sea", FirstNight = "first-night", FirstResin = "first-resin";

    public int index;
    public string words;
    public bool hello, bye, stranger, once, often, since, old, child, after, paid;
    public CrewLacks first;
    public string lacks;
    public int lacking;
    public Job? job;
    public readonly HashSet<SpokenPart> parts = new();
    public readonly HashSet<TalkSign> signs = new();
    public readonly List<string> done = new(), never = new(), gives = new();

    public bool OfAJob => paid || lacks != null;

    public bool NamesWeather => signs.Count > 0 || after;

    public static SpokenLine Read(string text, int index)
    {
        int colon = text.IndexOf(':');
        if (colon < 0) throw new System.FormatException($"no tags before \"{text}\"");
        var line = new SpokenLine { index = index, words = text.Substring(colon + 1).Trim() };
        foreach (var tag in text.Substring(0, colon).Split(' '))
            if (tag.Length > 0 && !line.Take(tag)) throw new System.FormatException($"\"{tag}\" is no tag: \"{text}\"");
        return line;
    }

    bool Take(string tag)
    {
        if (tag[0] == '+') done.Add(tag.Substring(1));
        else if (tag[0] == '-') never.Add(tag.Substring(1));
        else if (tag[0] == '>') gives.Add(tag.Substring(1));
        else if (tag[0] == '?')
        {
            int times = tag.IndexOf('*');
            lacks = times < 0 ? tag.Substring(1) : tag.Substring(1, times - 1);
            lacking = times < 0 ? 1 : int.Parse(tag.Substring(times + 1), System.Globalization.CultureInfo.InvariantCulture);
        }
        else
            switch (tag)
            {
                case Any: break;
                case Hello: hello = true; break;
                case Bye: bye = true; break;
                case Stranger: stranger = true; break;
                case Once: once = true; break;
                case Often: often = true; break;
                case Since: since = true; break;
                case Old: old = true; break;
                case Child: child = true; break;
                case FirstWood: first = CrewLacks.Wood; break;
                case FirstResin: first = CrewLacks.Resin; break;
                case FirstMast: first = CrewLacks.Mast; break;
                case FirstSea: first = CrewLacks.Sitting; break;
                case FirstNight: first = CrewLacks.Night; break;
                case After: after = true; break;
                case Paid: paid = true; break;
                case Dry: signs.Add(TalkSign.Fair); signs.Add(TalkSign.Calm); break;
                case "wind": signs.Add(TalkSign.WindRising); break;
                case "storm": signs.Add(TalkSign.Storm); break;
                case "fog": signs.Add(TalkSign.Fog); break;
                case "calm": signs.Add(TalkSign.Calm); break;
                case "rain": signs.Add(TalkSign.Rain); break;
                case Day: parts.Add(SpokenPart.Dawn); parts.Add(SpokenPart.Work); parts.Add(SpokenPart.Noon); break;
                case "dawn": parts.Add(SpokenPart.Dawn); break;
                case "work": parts.Add(SpokenPart.Work); break;
                case "noon": parts.Add(SpokenPart.Noon); break;
                case "evening": parts.Add(SpokenPart.Evening); break;
                case "night": parts.Add(SpokenPart.Night); break;
                default:
                    if (!System.Enum.TryParse(tag, true, out Job j) || j.ToString().ToLowerInvariant() != tag) return false;
                    job = j;
                    break;
            }
        return true;
    }

    public bool SaidBy(AgeBand age, Job its, bool theirOwn) => theirOwn || child == (age == AgeBand.Child) && (!old || age == AgeBand.Old) && (job == null || job == its);

    public bool Fits(SpokenWhen now) =>
        (parts.Count == 0 || parts.Contains(now.part)) &&
        (signs.Count == 0 || signs.Contains(now.sign)) &&
        (!after || now.after) &&
        (parts.Count == 0 || NamesWeather || now.sign != TalkSign.Rain && now.sign != TalkSign.Storm);
}

public struct SpokenWhen
{
    public const float Dawn = 4.5f, Morning = 7f, NoonFrom = 11.5f, NoonTo = 14.5f, Evening = 17.25f, Night = 20f;

    public SpokenPart part;
    public TalkSign sign;
    public bool after;
    public int evening;

    public static SpokenPart PartAt(float hour) =>
        hour < Dawn || hour >= Night ? SpokenPart.Night :
        hour < Morning ? SpokenPart.Dawn :
        hour >= Evening ? SpokenPart.Evening :
        hour >= NoonFrom && hour < NoonTo ? SpokenPart.Noon : SpokenPart.Work;

    public static SpokenWhen At(double day, float hour, TalkSign sign, SpokenBook book, string cast = null)
    {
        int evening = (int)System.Math.Floor(day) - (hour < Dawn ? 1 : 0);
        bool calm = sign == TalkSign.Fair || sign == TalkSign.Calm || sign == TalkSign.Fog;
        return new SpokenWhen { part = PartAt(hour), sign = sign, evening = evening, after = calm && book != null && book.Since(CrewWatched.At(cast, SpokenBook.StormHere), evening) <= 1 };
    }
}
