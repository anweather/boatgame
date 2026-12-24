using System.Collections.Generic;
using UnityEngine;

// How somebody of the city under the sea answers a raised hand, where nobody speaks: a raised hand is half of their own greeting, so they give the whole of it, both hands open; and for as long as one's own stays up they go on in signs, an act of the body with a feeling on the skin, each of a kind of person their own, fit for the hour and for the great water overhead, none twice from one person in an evening, and when they have no more they hang there and look. What each means is written here for the reading page and is shown to no player. Plain rules; DeepFolk does what they say.
public sealed class DeepHands
{
    public enum When { Any, Day, Dusk, Storm }

    public readonly struct Sign
    {
        public readonly string who, act, means;
        public readonly DeepFeeling feels;
        public readonly When when;
        public readonly float lasts, up;

        public Sign(string who, string act, DeepFeeling feels, string means, When when = When.Any, float lasts = 4f, float up = float.NaN)
        {
            (this.who, this.act, this.feels, this.means, this.when, this.lasts, this.up) = (who, act, feels, means, when, lasts, up);
        }
    }

    public const string Everybody = "", Points = "pointing the way, standing", Shrugs = "shrugging, standing", Hears = "listening", Lights = "glad, all of it", Heart = "a hand on the breastbone", Over = "upside down, not noticing", Leans = "sitting in a current", Darts = "darting", Shakes = "shaking out a cloth";
    public const float AnswersTo = 9f, LooksWithin = 32f, KeepsTo = 11f, GreetsFor = 3f, DuskFrom = 0.4f, Room = 0.05f;

    public static readonly Sign[] All =
    {
        new(Everybody, Heart, DeepFeeling.Calm, "Breathe first. Slowly, there is enough."), new(Everybody, Shrugs, DeepFeeling.Joke, "You stay one colour. How do they find you?"),
        new(Everybody, Hears, DeepFeeling.Afraid, "The big water is moving. Stay down here with us.", When.Storm), new(Everybody, Heart, DeepFeeling.Calm, "The lamps are tired. So are we.", When.Dusk, 5f),
        new(Everybody, Lights, DeepFeeling.Glad, "Again. Do the hand again."),
        new("herder", Points, DeepFeeling.Angry, "One of mine went up there, and came back with a hook in it."), new("herder", Hears, DeepFeeling.Calm, "That grinding is them, eating the stone.", When.Day), new("herder", Shakes, DeepFeeling.Joke, "You have fish in your cloth. No, now you have not."),
        new("gossip-round", Shrugs, DeepFeeling.Joke, "You are dry inside? And you just live with that?"), new("gossip-round", Hears, DeepFeeling.Glad, "Two houses off, somebody is being told off."), new("gossip-round", Points, DeepFeeling.Joke, "Not that one. The one behind him."),
        new("gossip-long", Hears, DeepFeeling.Calm, "She talks. I only stand near."), new("gossip-long", Shakes, DeepFeeling.Joke, "This is what your skin does. Nothing at all."), new("gossip-long", Points, DeepFeeling.Calm, "Ask my sister. She knew it yesterday."),
        new("child", Over, DeepFeeling.Joke, "What are you holding up? Oh, a hand."), new("child", Darts, DeepFeeling.Glad, "Catch me.", When.Any, 1.8f), new("child", Lights, DeepFeeling.Joke, "Do that thing with your teeth."),
        new("elder", Points, DeepFeeling.Glad, "The first of you came from up there, in half a tree.", When.Any, 4f, 1f), new("elder", Heart, DeepFeeling.Glad, "I have kept his stick."), new("elder", Leans, DeepFeeling.Calm, "Sit with me. The water does the going."),
        new("deepling", Points, DeepFeeling.Afraid, "They say it goes out, up there. Who lights it again?", When.Any, 4f, 1f), new("deepling", Hears, DeepFeeling.Calm, "It is louder up here. You should hear below."), new("deepling", Over, DeepFeeling.Calm, "This is the right way. You are the other one."),
        new("grower", Points, DeepFeeling.Glad, "That one is thirty. Come back when it has a roof."), new("grower", Hears, DeepFeeling.Calm, "Hush. The wall is awake."), new("grower", Shrugs, DeepFeeling.Joke, "You live in a dead tree? And it lets you?"),
        new("keeper", DeepFolk.Bell, DeepFeeling.Calm, "Here is air. I carried it down for you."), new("keeper", Points, DeepFeeling.Joke, "Your bell leans. It is not my bell."), new("keeper", Heart, DeepFeeling.Calm, "Eleven trips today. Feel."),
        new("father", Hears, DeepFeeling.Afraid, "Where is she? I had her a moment ago."), new("father", Shrugs, DeepFeeling.Calm, "She has my spots. She has nobody's sense."), new("father", Heart, DeepFeeling.Glad, "She held my ear all night. It is still warm."),
        new("small", Darts, DeepFeeling.Glad, "Up-man!", When.Any, 1.8f), new("small", Lights, DeepFeeling.Glad, "Again."), new("small", DeepFolk.Still, DeepFeeling.Joke, "I am asleep. Look, I am tied."),
    };

    readonly HashSet<(int evening, int person, int sign)> said = new();
    int evening = int.MinValue, now = -1;
    float left;
    bool up;

    public DeepPerson Whom { get; private set; }

    public Sign? Says => Whom != null && now >= 0 ? All[now] : null;

    public bool Greets => Whom != null && now == Greeting;

    const int Greeting = -1, Quiet = -2;

    public static bool Fits(Sign s, float h, bool storm) => s.when switch { When.Day => Mathf.Abs(h) < DuskFrom, When.Dusk => Mathf.Abs(h) >= DuskFrom, When.Storm => storm, _ => true };

    public static DeepPerson Meant(IEnumerable<DeepPerson> about, Vector3 eye, Vector3 way, System.Func<DeepPerson, bool> may)
    {
        DeepPerson best = null;
        float least = float.PositiveInfinity;
        foreach (var p in about)
        {
            var to = p.now.at + Vector3.up - eye;
            float far = to.magnitude, off = Vector3.Angle(way, to), score = far / AnswersTo + off / LooksWithin;
            if (p.asleep || p.away || far > AnswersTo || off > LooksWithin || score >= least || !may(p)) continue;
            (best, least) = (p, score);
        }
        return best;
    }

    public void Goes(bool raised, int evening, float h, bool storm, string kind, float dt)
    {
        if (this.evening != evening)
        {
            said.Clear();
            this.evening = evening;
        }
        left -= dt;
        if (Whom == null || left > 0f) return;
        if (!raised)
        {
            Whom = null;
            return;
        }
        now = Next(kind, h, storm);
        if (now < 0)
        {
            (now, left) = (Quiet, GreetsFor);
            return;
        }
        said.Add((evening, Whom.number, now));
        left = All[now].lasts;
    }

    public bool Raised(bool raised)
    {
        bool begins = raised && !up;
        up = raised;
        return begins && Whom == null;
    }

    public void Answers(DeepPerson p) => (Whom, now, left) = (p, Greeting, GreetsFor);

    public void LetsGo() => (Whom, now) = (null, Greeting);

    int Next(string kind, float h, bool storm)
    {
        int own = -1, all = -1, first = -1;
        for (int i = 0; i < All.Length; i++)
        {
            var s = All[i];
            if (s.who != Everybody && s.who != kind || said.Contains((evening, Whom.number, i)) || !Fits(s, h, storm)) continue;
            if (s.when is When.Storm or When.Dusk && first < 0) first = i;
            float u = Seeded.Unit(Whom.number, i, evening, 415);
            if (s.who == kind && (own < 0 || u < Seeded.Unit(Whom.number, own, evening, 415))) own = i;
            if (s.who == Everybody && (all < 0 || u < Seeded.Unit(Whom.number, all, evening, 415))) all = i;
        }
        return first >= 0 ? first : own >= 0 ? own : all;
    }
}
