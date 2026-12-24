// The second half of the played voyage (PlayedVoyage): the five cities of the old song. She calls at a city by day, somebody sings on its quay at dusk, a bundle is carried aboard and its owner comes after it, home hears the line at the fire and says which city is next; all decided by SongKeeping from what a crew does (SongSeen), with the village's own people at the fire (HomeVillageAlive) and the day's own rain (VillageSky). Whoever says a line is held to be where the crew is, and nobody to be in two places.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed partial class PlayedVoyage
{
    public const float SongStep = 0.5f, EmptyHours = 24f;

    public SongKeeping song;
    public SongSeen seen = new() { quay = SongKeeping.Nowhere, raisedTo = SongKeeping.Nowhere };
    public readonly List<string> told = new();
    readonly HashSet<(int, double)> heard = new();
    readonly Dictionary<int, HomeVillageAlive> days = new();
    readonly Dictionary<int, VillageSky> skies = new();
    static PeopleRows rows;
    static IReadOnlyDictionary<string, PersonFrame> frames;
    Vector2 stands = World.HomeCentre;
    int fires;

    public List<SongKeeper> Keepers => SongPieces.Of(sea.cities.Select(c => (c.place, c.FromHome)));

    float Between(int a, int b) => SongCities.Between(sea.cities, a, b);

    static string Under(params string[] path) => Path.Combine(new[] { IslandsKeptInTheCore.Root(), "unity", "Assets" }.Concat(path).ToArray());

    public static PeopleRows Rows => rows ??= new PeopleRows(File.ReadAllText(Under("Boat", "People", "people.txt")), File.ReadAllText(Under("Boat", "People", "parts.txt")));

    public static IReadOnlyDictionary<string, PersonFrame> Frames => frames ??= PersonFrame.Read(File.ReadAllText(Under("Boat", "People", "bodies.txt")));

    public float HourHere => weather.HourAt(world, 0f, stands);

    void OpensTheSong()
    {
        song = new SongKeeping(new SongTold(new SongStory(Keepers)), Between);
        if (sea.cities.Count != 5) Fault($"the song has {sea.cities.Count} cities, not five");
        for (int line = 0; line < SongPieces.Lines; line++)
            if (!Keepers.Exists(k => k.line == line)) Fault($"nobody keeps the line \"{SongPieces.Words[line]}\"");
    }

    int TalkDay => (int)TalkSettings.Default.Day(world, World.HomeCentre);

    HomeVillageAlive Village(int day)
    {
        if (!days.TryGetValue(day, out var alive)) days[day] = alive = HomeVillageAlive.Of(sea.home, Rows, Frames, day);
        return alive;
    }

    VillageSky SkyOf(int day)
    {
        if (!skies.TryGetValue(day, out var sky)) skies[day] = sky = VillageSky.Of(seed, World.HomeCentre, day, TalkSettings.Default, weather);
        return sky;
    }

    void Sings()
    {
        if (song == null) return;
        seen.world = world;
        seen.hour = HourHere;
        seen.day = seen.evening = TalkDay;
        seen.listener = 0;
        (seen.atTheFire, seen.wet) = (0, false);
        if (seen.byTheVillage && seen.hour is > 18f and < 21f)
        {
            var alive = Village(TalkDay);
            float t = alive.SecondsAt(seen.hour);
            seen.atTheFire = alive.life.people.Count(p => p.StayAt(t) is { Walks: false } s && s.post.place == "fire");
            seen.wet = SkyOf(TalkDay).Wet(t);
        }
        if (seen.byTheVillage || seen.farFromHome) Watched();
        bool sang = song.told.fire != null;
        song.Step(seen);
        if (sang && song.told.fire == null && song.Story.SungOn == TalkDay) fires++;
        foreach (var s in song.told.said.Values)
            if (s.at <= world && heard.Add((s.place, s.at))) Speaks(s);
    }

    public const string TheFirstCanoes = "That is where they set out for, the first ones.";
    public readonly SpokenBook spoken = new();

    void Watched() => CrewWatched.Step(spoken, CrewToldAtHome.Also(new CrewSeen { anyHome = seen.byTheVillage, hasABoat = true, hasASail = true }, book, ship, song?.Story, TalkDay), TalkDay);

    public bool MaySay(string words) => folk.people.Exists(p => Array.Exists(OwnWords.Of(p), l => l.words.Contains(words) && l.done.TrueForAll(spoken.Has)));

    void Speaks(SingerWords s)
    {
        var story = song.Story;
        bool home = story.LivesAtHome(s.place), aboard = story.Heard.Aboard.Values.Contains(s.place), hereToo = home ? seen.byTheVillage : aboard || seen.quay == s.place;
        string who = sea.Name(s.place);
        var singer = Singers.Of(sea.cities.Find(c => c.place == s.place).kind);
        if (!hereToo) Fault($"{singer.name} of {who} says {s.says} and is not there");
        if (home && aboard) Fault($"{singer.name} of {who} is at home and aboard");
        if (s.says == SingerSays.Next && s.about == s.place) Fault($"{singer.name} names their own city");
        told.Add($"{singer.name} of {who}: {s.says}{(s.about > 0 && s.says is SingerSays.Next or SingerSays.AtTheFire or SingerSays.WayThere ? " " + sea.Name(s.about) : "")}");
        Say(told[^1]);
    }

    void AtTheQuayOf(int place)
    {
        stands = sea.cities.Find(c => c.place == place).centre;
        (seen.quay, seen.inEar, seen.ashoreAtHome, seen.byTheVillage, seen.farFromHome, seen.atTheDoor, seen.bundle) = (place, false, false, false, true, false, BundleIs.Nowhere);
        Sings();
    }

    void AtHome()
    {
        stands = World.HomeCentre;
        (seen.quay, seen.inEar, seen.ashoreAtHome, seen.byTheVillage, seen.farFromHome, seen.atTheDoor, seen.bundle) = (SongKeeping.Nowhere, false, true, true, false, false, BundleIs.Nowhere);
        Sings();
    }

    void AtSea()
    {
        (seen.quay, seen.inEar, seen.ashoreAtHome, seen.byTheVillage, seen.farFromHome, seen.atTheDoor) = (SongKeeping.Nowhere, false, false, false, true, false);
        Sings();
    }

    double NextHere(float from, float to)
    {
        double at = world;
        for (int k = 0; k < 4000; k++, at += 5.0)
            if (weather.HourAt(at, 0f, stands) is var h && h >= from && h < to) return at;
        throw new InvalidOperationException($"it is never {from}");
    }

    bool HearsAt(int place)
    {
        var keeper = song.Story.Heard.KeeperAt(place);
        AtTheQuayOf(place);
        for (int evening = 0; evening < 3; evening++)
        {
            SitsUntil(NextHere(QuaySong.From + 0.05f, QuaySong.To - 2f), "the singer on the quay at dusk");
            seen.inEar = true;
            double until = world + 600.0;
            while (world < until && !song.Story.Heard.Knows(keeper.Value.line) && song.Story.Waits != place) Listens();
            seen.inEar = false;
            if (song.Story.Heard.Knows(keeper.Value.line) || song.Story.Waits == place) break;
        }
        if (!keeper.Value.comesHome)
        {
            if (!song.Story.Heard.Knows(keeper.Value.line)) Fault($"{sea.Name(place)}'s line is never heard");
            SavesHere();
            return faults.Count == 0;
        }
        if (song.Story.Waits != place)
        {
            Fault($"the singer of {sea.Name(place)} never asks to come");
            return false;
        }
        seen.bundle = BundleIs.OnTheQuay;
        Hands("talking", 20f);
        SavesHere();
        seen.bundle = BundleIs.InAHand;
        Hands("carrying a bundle aboard", Carries);
        seen.bundle = BundleIs.Aboard;
        Hands("talking", 20f);
        if (!song.Story.Heard.Aboard.Values.Contains(place)) Fault($"the bundle of {sea.Name(place)} lies aboard and nobody comes after it");
        SavesHere();
        return faults.Count == 0;
    }

    void Listens() => Runs("listening to a song", SongStep, SongStep);

    void AskedTheWay(int who)
    {
        seen.raisedTo = who;
        Runs("talking", 6.0, 6.0);
        seen.raisedTo = SongKeeping.Nowhere;
    }

    bool HeardAtTheFire()
    {
        int before = fires;
        for (int evening = 0; evening < 4 && fires == before; evening++)
        {
            SitsUntil(NextHere(SongKeeping.FireFrom, SongKeeping.FireTo - 0.6f), "the evening's song at the fire");
            double until = NextHere(SongKeeping.FireTo, 24f);
            while (world < until && fires == before) Listens();
        }
        if (fires == before) Fault("four evenings by the fire and nobody sings");
        double said = world + 12.0;
        while (world < said) Listens();
        return faults.Count == 0;
    }

    public void SailsForTheSong()
    {
        if (faults.Count > 0) return;
        Begins("the shipwright's line");
        OpensTheSong();
        int place = Asks.yard.city;
        if (!HearsAt(place)) return;
        int next = NextTold(place);
        AtSea();
        if (!Sails(Enumerable.Reverse(sea.ToCity(place).wayFromDock), AskBoat.Ship, "home, the first time in her")) return;
        AtHome();
        if (!HeardAtTheFire()) return;
        for (int voyage = 1; next >= 0 && !song.Story.Heard.Whole && voyage < 6; voyage++)
        {
            Begins("the song, " + sea.cities.Find(c => c.place == next).name);
            var way = sea.ToCity(next).wayFromDock;
            if (way.Count < 2)
            {
                Fault($"there is no way by sea to {sea.Name(next)}");
                return;
            }
            Hands("stores aboard", 240f);
            AtSea();
            if (!Sails(way, AskBoat.Ship, "to " + sea.Name(next))) return;
            ship.CallAt(CityKinds.Find(sea.cities.Find(c => c.place == next).kind).keepsake);
            if (!HearsAt(next)) return;
            AtSea();
            if (!Sails(Enumerable.Reverse(way), AskBoat.Ship, "home with a guest")) return;
            AtHome();
            if (!song.Story.LivesAtHome(next)) Fault($"the singer of {sea.Name(next)} came home and does not live there");
            if (!HeardAtTheFire()) return;
            next = NextTold(next);
        }
        if (!song.Story.Heard.Whole) Fault("the song is never whole");
    }

    int NextTold(int by)
    {
        var words = song.told.said.TryGetValue(by, out var s) ? s : default;
        if (words.says is SingerSays.Next or SingerSays.AtTheFire && words.about > 0) return words.about;
        if (song.Story.Heard.Whole) return -1;
        for (int k = 0; k < 4; k++)
        {
            AskedTheWay(by);
            if (song.told.said.TryGetValue(by, out s) && s.says is SingerSays.Next or SingerSays.WayThere && s.about > 0) return s.about;
        }
        Fault($"nobody says which city is next after {sea.Name(by)}");
        return -1;
    }
}
