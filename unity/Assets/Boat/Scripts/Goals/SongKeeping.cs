using System.Collections.Generic;

// What the one machine that decides makes of the old song (behind -song-in-pieces), from what it sees of the crew a few times a second and nothing else (SongSeen): a line heard through on a quay at dusk; the singer who then comes to sit on their bundle by the gangway, and goes aboard when a hand has carried it there; a crew that sails without them, and one that comes home; when the village sings at its fire, and that it breaks off for rain or an empty beach; the Evening Door stood on; and what a singer says when a hand is raised to them, the next city always named from where they are, the quay, the deck or home. Every change goes into the story and what is told (SongTold), never anywhere else.
public enum BundleIs { Nowhere, OnTheQuay, InAHand, Aboard }

public struct SongSeen
{
    public double world;
    public float hour;
    public float? quayHour;
    public int day, evening, atTheFire, quay, listener, raisedTo, raisedBy;
    public bool ashoreAtHome, byTheVillage, farFromHome, wet, atTheDoor, inEar;
    public BundleIs bundle;
}

public sealed class SongKeeping
{
    public const float FireFrom = 18.6f, FireTo = 19.95f, WalksSeconds = 9f, SaysAgain = 4f, SaysFor = 30f;
    public const int LeastAtTheFire = 8, Nowhere = -1, AtHome = 0;

    public readonly SongTold told;
    readonly System.Func<int, int, float> metresBetween;
    readonly Dictionary<int, int> asked = new();
    double earFrom = double.PositiveInfinity;
    bool away, wasAshore, looked;
    int ashoreSince = -1;

    public SongStory Story => told.story;

    public SongKeeping(SongTold told, System.Func<int, int, float> metresBetween)
    {
        this.told = told;
        this.metresBetween = metresBetween;
        foreach (int place in Story.Heard.Aboard.Values) Already(place, SingerDoes.GoesAboard);
        if (Story.Waits != SongStory.Nobody) Already(Story.Waits, SingerDoes.SitsByTheGangway);
    }

    void Already(int place, SingerDoes does)
    {
        if (!told.moments.ContainsKey(place)) Does(place, does, 0.0);
    }

    public int NextFrom(int place) => Story.Heard.Next(place, metresBetween);

    void Does(int place, SingerDoes does, double at) => told.moments[place] = new SingerMoment(does, at);

    void Says(int place, int to, SingerSays says, int about, double at) => told.said[place] = new SingerWords(place, to, says, about, at);

    public bool Step(SongSeen s)
    {
        bool changed = Home(s) | Quay(s) | Fire(s) | Raised(s);
        changed |= Storm(s);
        if (!s.atTheDoor || Story.SeenTheDoor) return changed;
        Story.LandsAtTheDoor();
        return true;
    }

    bool Storm(SongSeen s)
    {
        if (Story.StormGivenAt > 0.0 || ashoreSince < 0 || !s.ashoreAtHome || !RuinBegins.Now(Story)) return false;
        bool sung = Story.SungOn == s.evening && !Story.SingsTonight(s.evening) && told.fire == null;
        if (!(sung || s.hour >= FireTo || s.evening > ashoreSince)) return false;
        Story.StormIsGiven(s.world);
        return true;
    }

    bool Home(SongSeen s)
    {
        if (s.farFromHome || !looked && !s.ashoreAtHome) away = true;
        if (!looked && s.ashoreAtHome) ashoreSince = s.evening;
        looked = true;
        bool lands = s.ashoreAtHome && (!wasAshore && away || Story.Heard.Aboard.Count > 0);
        wasAshore = s.ashoreAtHome;
        if (!lands) return false;
        away = false;
        foreach (int place in Story.LandsAtHome(s.day)) Does(place, SingerDoes.ComesAshore, s.world);
        ashoreSince = s.evening;
        return true;
    }

    bool Quay(SongSeen s)
    {
        if (s.quay < 0)
        {
            earFrom = double.PositiveInfinity;
            return Story.Waits != SongStory.Nobody && s.bundle != BundleIs.InAHand && SailedWithoutThem();
        }
        if (IsAboard(s.quay))
        {
            if (s.bundle != BundleIs.OnTheQuay || !Story.BundleAshore(s.quay)) return false;
            Does(s.quay, SingerDoes.SitsByTheGangway, s.world);
            return true;
        }
        if (Story.Waits == s.quay)
        {
            if (s.bundle == BundleIs.Aboard && Story.BundleAboard(s.quay))
            {
                Does(s.quay, SingerDoes.GoesAboard, s.world);
                Names(s, WalksSeconds);
                return true;
            }
            return false;
        }
        if (Story.Heard.KeeperAt(s.quay) is not { } k || Story.LivesAtHome(s.quay) || !QuaySong.At(s.quayHour ?? s.hour)) return false;
        if (!told.moments.TryGetValue(s.quay, out var began) || began.does != SingerDoes.SingsOnTheQuay || s.world - began.at > 3600.0)
        {
            Does(s.quay, SingerDoes.SingsOnTheQuay, s.world);
            return true;
        }
        return Story.Heard.Wanted(s.quay) != null && Listens(s, k, began.at);
    }

    bool Listens(SongSeen s, SongKeeper k, double began)
    {
        if (!s.inEar)
        {
            earFrom = double.PositiveInfinity;
            return false;
        }
        if (double.IsPositiveInfinity(earFrom)) earFrom = s.world;
        var round = QuaySong.Now(k.line, (float)(s.world - began));
        if (round.sung || began + round.round * QuaySong.Round(k.line) + FireSong.Breath < earFrom) return false;
        Story.HeardThrough(s.quay);
        earFrom = double.PositiveInfinity;
        if (k.comesHome)
        {
            Does(s.quay, SingerDoes.SitsByTheGangway, s.world);
            Says(s.quay, s.listener, SingerSays.Asks, 0, s.world);
        }
        else Names(s, 0.0);
        return true;
    }

    void Names(SongSeen s, double after)
    {
        int next = NextFrom(s.quay);
        if (next >= 0) Says(s.quay, s.listener, SingerSays.Next, next, s.world + after);
    }

    bool IsAboard(int place)
    {
        foreach (int p in Story.Heard.Aboard.Values)
            if (p == place) return true;
        return false;
    }

    bool SailedWithoutThem()
    {
        told.moments.Remove(Story.Waits);
        Story.CrewLeft();
        return true;
    }

    bool Fire(SongSeen s)
    {
        if (told.fire != null)
        {
            bool over = s.world > told.fireAt + told.fire.Seconds;
            if (!over && !s.wet && s.byTheVillage) return false;
            if (over) Story.Sang(s.evening);
            told.fire = null;
            if (over) FirstWords(s);
            return true;
        }
        if (s.wet || !s.byTheVillage || !s.ashoreAtHome || s.atTheFire < LeastAtTheFire || s.hour < FireFrom || s.hour >= FireTo || !Story.SingsTonight(s.evening) || StillWalking(s.world)) return false;
        told.fire = new FireSong(Known(), Fresh());
        told.fireAt = s.world;
        return true;
    }

    bool StillWalking(double now)
    {
        foreach (var m in told.moments.Values)
            if (m.does == SingerDoes.ComesAshore && now < m.at + SettlesAtHome) return true;
        return false;
    }

    public const double SettlesAtHome = 75.0;

    int Known()
    {
        int known = FireSong.With(0, SongPieces.VillageLine);
        for (int l = 0; l < SongPieces.Lines; l++)
            if (Story.Heard.Knows(l)) known = FireSong.With(known, l);
        return known;
    }

    int Fresh()
    {
        int fresh = 0;
        foreach (int place in Story.NotYetHeardAtTheFire()) fresh = FireSong.With(fresh, SongPieces.LineOf(Story.keepers, place));
        return fresh;
    }

    void FirstWords(SongSeen s)
    {
        int next = NextFrom(AtHome);
        foreach (int place in Story.NotYetHeardAtTheFire())
        {
            Story.SangAtTheFire(place);
            Says(place, s.listener, SingerSays.AtTheFire, next, s.world + 2.0);
            next = Nowhere;
        }
    }

    bool Raised(SongSeen s)
    {
        if (s.raisedTo < 0 || told.said.TryGetValue(s.raisedTo, out var last) && s.world < last.at + SaysAgain) return false;
        asked.TryGetValue(s.raisedTo, out int times);
        asked[s.raisedTo] = times + 1;
        var (says, about) = Answer(s.raisedTo, times, s);
        Says(s.raisedTo, s.raisedBy, says, about, s.world);
        return true;
    }

    (SingerSays says, int about) Answer(int place, int times, SongSeen s)
    {
        bool home = Story.LivesAtHome(place);
        int next = NextFrom(home ? AtHome : place);
        if (home) return times % 3 == 2 && next >= 0 ? (SingerSays.Next, next) : (SingerSays.AtHome, times);
        if (IsAboard(place)) return (times % 3) switch { 1 when next >= 0 => (SingerSays.WayThere, next), 2 => (SingerSays.Called, 0), _ => (SingerSays.Aboard, times / 2) };
        if (Story.Waits == place) return (times % 3) switch { 0 => (SingerSays.Waits, 0), 1 => (SingerSays.Called, 0), _ => (SingerSays.Asks, 0) };
        bool stays = Story.Heard.KeeperAt(place) is { comesHome: false };
        if (stays && Story.Heard.Knows(SongPieces.LineOf(Story.keepers, place))) return next < 0 || times % 2 == 0 ? (SingerSays.Stays, 0) : (SingerSays.Next, next);
        return (SingerSays.Market, 0);
    }
}
