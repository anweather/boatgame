using System.Collections.Generic;
using UnityEngine;

// What a singer of the old song says, a line or two at a time, each of its own (behind -song-in-pieces): their words (Singers), and the way to the next city as their own city gives any way over the sea, its name, a bearing by the sun, what one passes and the days, true from where they are when they say it: the quay, the deck, or home. Nobody says it twice in a breath and nothing of it is written anywhere.
public static class SongWay
{
    public static string To(CitySinger s, Vector2 from, SongCity to, IReadOnlyList<SongCity> cities, TalkSettings settings)
    {
        var town = new TalkTown { centre = from, voice = s.kind };
        TalkNeighbour there = null;
        foreach (var c in cities)
        {
            var n = new TalkNeighbour { place = c.place, name = c.name, offset = World.Offset(from, c.centre), peopled = true };
            if (n.Km < 2f) continue;
            town.neighbours.Add(n);
            if (c.place == to.place) there = n;
        }
        if (there == null) return null;
        var past = Directions.Past(town, there, settings);
        var frames = s.Voice.wayFar;
        string frame = frames[to.place % frames.Length];
        return TalkWords.Capitalised(TalkWords.Fill(frame, new Dictionary<string, string> { ["place"] = to.name, ["bearing"] = Directions.Sun(there.Bearing), ["past"] = past != null ? ", past " + past.name : "", ["time"] = Directions.Sail(there.Km, settings) }));
    }

    public static List<string> Lines(CitySinger s, SingerWords w, Vector2 from, IReadOnlyList<SongCity> cities, int people, SpokenWhen now, System.Func<string, string> nameOf, TalkSettings settings)
    {
        var all = new List<string>();
        void Say(string words)
        {
            if (!string.IsNullOrEmpty(words)) all.Add(words);
        }
        void Next(bool named)
        {
            foreach (var c in cities)
            {
                if (c.place != w.about) continue;
                if (named) Say(Singers.NextWords(s, c.name));
                Say(To(s, from, c, cities, settings));
            }
        }
        switch (w.says)
        {
            case SingerSays.Market: Say(s.market); break;
            case SingerSays.Asks: Say(s.asks); break;
            case SingerSays.Called: Say(s.called); break;
            case SingerSays.Waits: Say(s.waits); break;
            case SingerSays.Stays: Say(s.stays); break;
            case SingerSays.Next: Next(true); break;
            case SingerSays.WayThere: Next(false); break;
            case SingerSays.Aboard: Say(s.aboard[w.about % s.aboard.Length]); break;
            case SingerSays.AtTheFire:
                Say(Singers.FireWords(s, people));
                Next(true);
                break;
            case SingerSays.AtHome: Say(w.about % 4 == 0 ? Singers.HelloWords(s) : Singers.HomeWords(s, now, w.about, nameOf)); break;
        }
        return all;
    }
}
