using System.Collections.Generic;

// What the home village's people say to whoever stands by them round an ordinary storm (#1706, StormsAtHome): each at their own deed (HomeStormDeeds), from so many seconds before the first gust to so many, or after the wind is gone, once a storm. They ask only for what a hand can do: a canoe's rope and its stern (HomeStormGrips), one's own things brought up off the low sand (StormTakes), and to come and sit it out in the sail house beside those who do (HomeStormFolk). Plain.
public static class StormSays
{
    public const float Within = 4.5f;

    public enum When { Before, Blowing, After }

    public readonly struct Line
    {
        public readonly int who;
        public readonly When when;
        public readonly float from, to;
        public readonly bool low;
        public readonly string words;

        public Line(int who, When when, float from, float to, string words, bool low = false)
        {
            (this.who, this.when, this.from, this.to, this.words, this.low) = (who, when, from, to, words, low);
        }
    }

    public static readonly IReadOnlyList<Line> Lines = new[]
    {
        new Line(HomeCast.Kal, When.Before, 600f, 480f, "Is that yours, on the sand? Bring it up. The sea walks tonight.", true),
        new Line(HomeCast.Kal, When.Before, 600f, 480f, "Wind tonight! In before dark!"),
        new Line(HomeCast.Moralik, When.Before, 566f, 400f, "Take the rope. Pull when I pull."),
        new Line(HomeCast.Rar, When.Before, 540f, 400f, "One more on this rope. Come."),
        new Line(HomeCast.Zenogok, When.Before, 566f, 400f, "Here, the stern. Push when he pulls."),
        new Line(HomeCast.Niloth, When.Before, 540f, 400f, "Push low, here by me."),
        new Line(HomeCast.Sukir, When.Before, 505f, 250f, "What lies low goes tonight. What is up stays.", true),
        new Line(HomeCast.Kas, When.Before, 96f, 40f, "The sail goes to the sail house. You too. There is a mat."),
        new Line(HomeCast.Famer, When.Before, 136f, 100f, "That is the last word. In, now."),
        new Line(HomeCast.Niloth, When.Before, 200f, 20f, "Go in. I wait here for the boat."),
        new Line(HomeCast.Ratasen, When.Blowing, 0f, 600f, "Sit. There is taro, and it is only wind."),
        new Line(HomeCast.Sano, When.Blowing, 40f, 600f, "Hear that? That is my roof, holding."),
        new Line(HomeCast.Kas, When.Blowing, 90f, 600f, "It comes, it shouts, it goes. The houses stay."),
        new Line(HomeCast.Nel, When.After, 80f, 300f, "What the sea took it put down again. Look along the sand."),
        new Line(HomeCast.Pogok, When.After, 90f, 200f, "I saw it all from the door! Nothing fell!"),
        new Line(HomeCast.Zenogok, When.After, 165f, 330f, "Now back to the water. Push."),
    };

    static bool Is(in Line l, HomeStorm storm) => l.when switch
    {
        When.Before => storm.Before <= l.from && storm.Before >= l.to,
        When.Blowing => storm.Blows && storm.since >= l.from && storm.since <= l.to,
        _ => storm.After >= l.from && storm.After <= l.to,
    };

    public static int Next(int who, HomeStorm storm, bool liesLow, ICollection<int> said)
    {
        for (int i = 0; i < Lines.Count; i++)
        {
            var l = Lines[i];
            if (l.who == who && (!l.low || liesLow) && !said.Contains(i) && Is(l, storm)) return i;
        }
        return -1;
    }
}
