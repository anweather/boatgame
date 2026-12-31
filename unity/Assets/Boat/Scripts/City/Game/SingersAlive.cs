using System.Collections.Generic;
using UnityEngine;

// The five of the old song, one a city, as living people wherever they are (behind -song-in-pieces), worked out from what is told (SongTold), the clock, the quay they are at and the deck their bundle lies on, so every machine has them in the same place: by day standing about their quay, from dusk sitting there and singing the line they have; then walking to the gangway to sit on their bundle; over the side after it when a hand has carried it aboard, and sitting on it at sea; and at home the days of HomeGuests, at the village's fire with everybody (FireSung). In the city nearest home it is the shipwright, who scrapes at a hull while they sing and never sits down on anything.
public sealed class SingerStand
{
    public Vector3 seat, gangway;
    public float seatTurn, gangwayTurn;
}

public struct SingerDeck
{
    public bool there;
    public Vector3 top;
    public float turn;
}

public sealed class SingersAlive : LiveVillage
{
    public const float Sits = 0.4f, Walks = 1.1f, ActsFor = 17f, Changes = 0.9f, DayFrom = 6.8f, SettlesDown = 1.2f;

    static readonly string[] sitting = { "hands on the knees", "hands in the lap", "chin in hand", "hands on the knees" }, standing = { "hands on the hips", "listening", "shading the eyes", "listening" };

    public readonly List<SongCity> cities;
    public readonly List<CitySinger> singers = new();
    public readonly HomeVillageAlive home;
    public FireSung Fire { get; private set; }
    public readonly DaySky sky;
    readonly int seed;
    readonly CameHome settled = new();

    public SingersAlive(HomeVillageAlive home, List<SongCity> cities, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, int seed, DaySky sky = null)
    {
        this.home = home;
        this.cities = cities;
        this.seed = seed;
        this.sky = sky;
        secondsAnHour = home.secondsAnHour;
        middle = home.middle;
        hats = new bool[cities.Count];
        var people = new List<LivePerson>();
        foreach (var c in cities)
        {
            var s = Singers.Of(c.kind);
            singers.Add(s);
            var row = PersonKin.Another(PersonKin.Dressed(PersonKin.Named(rows, s.body), s.upper, s.lower, s.dye), 1628 + s.name[0]);
            people.Add(new LivePerson { index = people.Count, name = s.name, row = row, frame = frames[row.model] });
        }
        life = new VillageLife(seed, people);
        Fire = new FireSung(life, FireSung.FlamesOf(home.plan), seed);
    }

    public int IndexOf(int place)
    {
        for (int i = 0; i < cities.Count; i++)
            if (cities[i].place == place) return i;
        return -1;
    }

    public static List<int> InOrder(SongStory story)
    {
        var came = new List<int>();
        CameHome.InOrder(story, came);
        return came;
    }

    public List<GuestPlace> Places { get; private set; } = new();

    public void Settles(SongTold told, int day, System.Func<int, Vector2?> cameFrom, StormOverHome storm = null, HomeStormDay hours = null)
    {
        var came = settled.Of(told.story);
        bool blown = storm != null && hours != null && HomeStormLife.Touches(storm.ruin, hours);
        int ruined = blown ? storm.ruin.people.Count : -1;
        if (settled.Same(day, ruined)) return;
        settled.Keep(day, ruined);
        Settles(told, day, came, cameFrom, storm, hours, blown);
    }

    void Settles(SongTold told, int day, List<int> came, System.Func<int, Vector2?> cameFrom, StormOverHome storm, HomeStormDay hours, bool blown)
    {
        Places = HomeGuests.Places(home, came.ConvertAll(p => cities[IndexOf(p)].kind));
        for (int k = 0; k < came.Count; k++)
        {
            int i = IndexOf(came[k]);
            var one = new LivePerson { index = i, name = life.people[i].name, row = life.people[i].row, frame = life.people[i].frame };
            float at = float.NegativeInfinity;
            Vector2? from = null;
            if (told.moments.TryGetValue(came[k], out var m) && m.does == SingerDoes.ComesAshore && told.story.HomeOn[came[k]] == day)
            {
                at = (float)(m.at - DayBegan(m.at));
                from = cameFrom?.Invoke(came[k]) ?? home.plan.site.DockHead;
            }
            HomeGuests.Stays(home, Places[k], one, sky, at, from);
            var stays = new List<LiveStay>(one.stays);
            if (blown && HomeStormLife.GuestIn(storm.ruin, Places[k].hut, Places.GetRange(0, k).FindAll(p => p.hut == Places[k].hut).Count) is { } sheltered)
                stays = HomeStormLife.Guest(home, storm.morning, hours, CarryPlan.People + k, sheltered, HomeGuests.ByTheFire(home.plan, Places[k]), stays);
            life.Instead(life.people[i], stays);
        }
    }

    public List<(int hut, HomeAge age)> Sheltered(SongStory story)
    {
        var came = InOrder(story);
        var places = HomeGuests.Places(home, came.ConvertAll(p => cities[IndexOf(p)].kind));
        var all = new List<(int, HomeAge)>();
        for (int k = 0; k < came.Count; k++) all.Add((places[k].hut, singers[IndexOf(came[k])].age switch { AgeBand.Child => HomeAge.Child, AgeBand.Old => HomeAge.Old, _ => HomeAge.Grown }));
        return all;
    }

    public System.Func<double, double> DayBegan = _ => 0.0;

    static bool Aboard(SongStory story, int place)
    {
        foreach (int p in story.Heard.PlacesAboard)
            if (p == place) return true;
        return false;
    }

    public bool AtHome(int i, SongTold told) => told.story.LivesAtHome(cities[i].place);

    public bool OnTheQuay(int i, SongTold told, float hour) => !AtHome(i, told) && !Aboard(told.story, cities[i].place) && told.story.Waits != cities[i].place && (QuaySong.At(hour) || hour >= DayFrom && hour < QuaySong.From);

    int LineOf(int i, SongTold told) => SongPieces.LineOf(told.story.keepers, cities[i].place);

    public float SungSince(int i, SongTold told, double world) => told.moments.TryGetValue(cities[i].place, out var m) && m.does == SingerDoes.SingsOnTheQuay ? (float)(world - m.at) : -1f;

    public bool Sings(int i, SongTold told, double world, float hour) => OnTheQuay(i, told, hour) && QuaySong.At(hour) && SungSince(i, told, world) >= 0f;

    public float? Voice(int i, float t, double world, float hour, SongTold told)
    {
        if (AtHome(i, told)) return Fire.Voice(i, t);
        return Sings(i, told, world, hour) ? QuaySong.Mouth(LineOf(i, told), SungSince(i, told, world)) : null;
    }

    public LiveNow Now(int i, float t, double world, float hour, SongTold told, SingerStand stand, SingerDeck deck, Vector3? crew)
    {
        int place = cities[i].place;
        var story = told.story;
        if (AtHome(i, told)) return Fire.Now(i, life.Now(life.people[i], Fire.Own(i, t)), t, crew);
        float since = told.moments.TryGetValue(place, out var m) ? (float)(world - m.at) : float.PositiveInfinity;
        if (Aboard(story, place))
        {
            if (!deck.there) return default;
            return stand != null && since < Seconds(stand.gangway, deck.top) ? Walk(stand.gangway, deck.top, since) : Rests(i, t, deck.top - Vector3.up * Sits, deck.turn, sitting, since - (stand != null ? Seconds(stand.gangway, deck.top) : 0f));
        }
        if (stand == null) return default;
        if (story.Waits == place)
        {
            float walk = Seconds(stand.seat, stand.gangway);
            return since < walk ? Walk(stand.seat, stand.gangway, since) : Rests(i, t, stand.gangway, stand.gangwayTurn, sitting, since - walk);
        }
        if (!OnTheQuay(i, told, hour)) return default;
        if (story.Heard.KeeperAt(place) is { comesHome: false }) return Works(i, t, stand);
        return QuaySong.At(hour) ? Rests(i, t, stand.seat, stand.seatTurn, sitting, (hour - QuaySong.From) * secondsAnHour) : Rests(i, t, stand.seat, stand.seatTurn, standing, float.PositiveInfinity);
    }

    static float Seconds(Vector3 from, Vector3 to) => (to - from).magnitude / Walks;

    static LiveNow Walk(Vector3 from, Vector3 to, float since)
    {
        var act = PersonActs.Of("walking");
        float gone = since * Walks, far = Mathf.Max(0.01f, (to - from).magnitude);
        return new LiveNow { seen = true, walks = true, pace = Walks, share = 1f, act = act, actTime = gone / VillageLife.StrideMetres * act.seconds, at = Vector3.Lerp(from, to, gone / far), turn = Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg, seat = PersonActing.SeatHigh };
    }

    LiveNow Works(int i, float t, SingerStand stand)
    {
        var act = VillageLife.ActFor("scraping a hull", Posture.Stand);
        return new LiveNow { seen = true, share = 1f, act = act, actTime = t, at = stand.seat, turn = stand.seatTurn, seat = PersonActing.SeatHigh };
    }

    LiveNow Rests(int i, float t, Vector3 at, float turn, string[] acts, float since)
    {
        var posture = acts == sitting ? Posture.Seat : Posture.Stand;
        int beat = Mathf.FloorToInt(t / ActsFor + Seeded.Unit(seed, i, 16282));
        float into = (t / ActsFor + Seeded.Unit(seed, i, 16282) - beat) * ActsFor;
        PersonAct Of(int b) => VillageLife.ActFor(acts[Mathf.Min(acts.Length - 1, (int)(Seeded.Unit(seed, i, b, 16283) * acts.Length))], posture);
        var n = new LiveNow { seen = true, share = 1f, act = Of(beat), actTime = t + 7f * i, at = at, turn = turn, seat = Sits };
        if (into < Changes && Of(beat - 1) != n.act) (n.was, n.wasTime, n.wasSeat, n.share) = (Of(beat - 1), n.actTime, Sits, into / Changes);
        if (posture == Posture.Seat && since < SettlesDown) (n.was, n.wasTime, n.wasSeat, n.share) = (VillageLife.ActFor("listening", Posture.Stand), t, Sits, Mathf.Clamp01(since / SettlesDown));
        return n;
    }
}
