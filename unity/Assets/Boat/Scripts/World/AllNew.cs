using System;
using System.Collections.Generic;
using System.Linq;

// Everything new in one game, the normal game of a player's build since D66 (Started): -not and a part's name leaves that one out, -nothing-new gives the game of before, which the tools that compare ask for; the Editor and the core's tests have the game of before unless -all-new is typed. The parts written behind switches of their own, each switch added to the command line as if it had been typed, so that every part reads it as it always did; A build made for the start files of a play build (ForPlay, tools/make/build.mjs --played) has no shader without AlwaysInPlay and the looks, so there no word typed takes one away. -not leaves out several by name (-not beach talk), also one of the sky's and the sea's looks, on with no switch (AllLooks), and a switch typed with its own number keeps it.
public static class AllNew
{
    public const string Flag = "-all-new", Without = "-not", Nothing = "-nothing-new";

#if UNITY_5_3_OR_NEWER && !UNITY_EDITOR
    public const bool TheNormalGame = true;
#else
    public const bool TheNormalGame = false;
#endif

#if BOAT_PLAYED
    public const bool ForPlay = true;
#else
    public const bool ForPlay = false;
#endif
    public static readonly string[] AlwaysInPlay = { "low-haze", "many-stars", "dark-nights", "no-stripes", "clear-evening", "high-clouds" };
    const string WeatherPart = "village-weather";

    public static readonly NewPart[] Parts =
    {
        new("slow-sun", "the slow sun at dusk and dawn"),
        new("beach", "the beach and the shallows"),
        new("cay-made", "the island one wakes on, with the camp somebody left"),
        new("raft-made", "the raft made a home"),
        new("first-lamp", "the lamp at the old camp of the island one wakes on, for the raft's pole"),
        new("dark-nights", "a night with no moon as dark as its sky, and eyes that get used to it"),
        new("pulled-up", "a raft heaved up the sand stays, and one left half in the water is found further round the shore"),
        new("left-safe", "a raft lost off an island washes up on it"),
        new("sit-together", "time runs by when everybody sits, wherever each one is"),
        new("ship-made", "the crew's ship as a home"),
        new("ship-on-the-slip", "the crew's ship growing on the city's slip, and her launch"),
        new("home-village-made", "the home village as made"),
        new("trodden-ground", "the ground trodden at each well, fire, door and landing"),
        new("cut-leaves", "leaves with a drawn edge at home and on every other island"),
        new("home-fall", "home's waterfall over its ledges, its pool and its streams"),
        new("ground-underfoot", "what lies on the ground near the eye: needles, leaves, moss, gravel, mud, and a few loose things"),
        new("soft-flames", "soft flames on the huts' hearths"),
        new("home-planted", "home's hill and woods planted as six places"),
        new("people", "the people"),
        new("talk", "the village speaks when a hand is raised"),
        new("wind-shadow", "the lee of a high island"),
        new("hand-first", "somebody at the dock raises a hand first and holds it until you raise yours"),
        new("hand-shown", "a log is carried where one sees it and goes in from two steps farther, and the raft's empty places stay marked"),
        new("helm-shown", "the steering oar's mark shows how far over it lies, and the oars are shown when the mast is gone"),
        new("sail-tucked", "the raft's sail tucked up at the middle of its foot, so that one sees ahead under it"),
        new("first-day-waits", "the first day waits past noon until the raft is under way"),
        new("first-squall-warns", "the first squall told by a small gust before it, the light, the hanging sail and a ribbon on the mast"),
        new("oars-where-to", "a gamepad's left stick says where to row, and the hands do the rest"),
        new("trade", "the ask board, the stall and the coins"),
        new("made-islands", "the made islands"),
        new("broken-cliffs", "the islands' cliffs in broken rock"),
        new("cliffs-in-layers", "each island's cliffs in the layers of its own rock"),
        new("evening-door-rock", "the Evening Door in broken rock"), new("city-rock", "the cliff city's face broken in its own pale stone"), new("real-heaps", "the heaps under the islands' cliffs, blocks of many sizes on grit"), new("city-houses-whole", "the houses of seven great cities in their own shape and stuff"), new("chalk-houses", "the chalk city's houses in their own shape, of flint and straw"),
        new("worn-gorges", "the gorges worn, with their pools, cave, way and rope bridge"),
        new("new-home", "the new home rising inside the Evening Door"),
        new("near-isle", "the near isle, its village and its twelve people"),
        new("island-plants", "the ordinary islands planted as places of their own"),
        new("far-sights", "smoke over far villages and cones, birds over far bird mountains"),
        new("song", "the old song and the great storm's sounds, which nothing in play asks for yet"),
        new("island-homes", "the farmsteads, hamlets and small villages of the ordinary islands lived in"),
        new("trails-to-views", "trails that lead to a seat with a view, and the view gives away where to go next"),
        new("animals-ashore", "twelve kinds of animal on the planted islands"),
        new("whales", "a whale met half way across"),
        new(WeatherPart, "the villages in all weathers: rain, fog, before a storm, by ear, and nobody through anybody"),
        new("village-animals", "the animals of the home village and of the nine peoples' farms"),
        new("town-nights", "each great city's own night from the sea"),
        new("everybody-aboard", "the village's people carried over the sea in the ship"),
        new("storm-over-home", "the great storm over home and the village after it"),
        new("somebody-knows", "somebody always knows a shore not walked, and something lies half way"),
        new("storms-at-home", "an ordinary storm over home every few evenings"),
        new("town-hands", "what hands can do in a town (a town is asked for with -town)"),
        new("deck-voice", "a call heard along the deck of one's own boat"),
        new("legends", "the giant bird's shadow and the tracks that glow"),
        new("dinosaurs", "the island of dinosaurs"),
        new("ears", "the new sound: the sea, wind, rain and fire from real recordings, each thing as loud as it truly is, and nothing round twice, dulled by walls and woods, with the boat, the towns and the hands heard"),
        new("storm-on-the-sea", "the sea before and under a storm: slate water, the wind's dark line, the grey-green light under a great one"),
        new("running-sand", "dry sand that runs at the ankles when it blows"),
        new("low-haze", "haze that lies low over the sea, so that a high mountain's head stands clear"),
        new("after-the-rain", "an island after rain: thin white falls in its cliffs, brown streams over the beach and brown water off their mouths"),
        new("many-stars", "the night's stars as unlike as real ones, and the evening star"),
        new("no-arrow-at-sea", "no arrow on the chart out of sight of the land it knows"),
        new("keeps-itself", "the game kept every few minutes by itself, and a start after a crash that says so"),
        new("warm-ahead", "the shaders' forms made ready before they are first drawn, where the build has this machine's recording"),
        new("song-in-pieces", "the old song, kept by people in five cities, and the fire that falls silent"),
    };

    public static readonly string[] VillageWeatherTurnsOn = { "people-make-way", "towns-in-the-rain", "town-sound", "trodden-ground" };

    static bool Typed(string[] args, string flag) => Array.IndexOf(args, flag) >= 0;

    static string FlagOf(string name) => name.StartsWith("-") ? name : "-" + name;

    public static List<string> LeftOut(string[] args)
    {
        var names = new List<string>();
        for (int i = 0; i < args.Length; i++)
            if (args[i] == Without)
                for (int k = i + 1; k < args.Length && args[k].Length > 0 && args[k][0] != '-'; k++) names.Add(FlagOf(args[k]));
        return names;
    }

    static bool SettledInPlay(string w) => AlwaysInPlay.Select(FlagOf).Concat(AllLooks.Every).Append(AllLooks.Flag).Contains(FlagOf(w));
    public static string[] Started(string[] typed, bool normal = TheNormalGame, bool forPlay = ForPlay)
    {
        if (forPlay) typed = typed.Where((w, i) => !SettledInPlay(w) && !(i > 0 && typed[i - 1].StartsWith("-") && SettledInPlay(typed[i - 1]) && w.Length > 0 && "0123456789.".IndexOf(w[0]) >= 0)).Concat(AlwaysInPlay.Select(FlagOf)).ToArray();
        bool nothing = Typed(typed, Nothing), all = Typed(typed, Flag);
        if (nothing ? !all : all || !normal) return Given(typed);
        return Given(typed.Where(w => w != Flag).Concat(nothing ? new string[0] : new[] { Flag }).ToArray());
    }

    public static string[] Given(string[] typed)
    {
        if (!Typed(typed, Flag)) return Weathered(typed, typed);
        var left = LeftOut(typed);
        var all = new List<string>(typed);
        foreach (var p in Parts)
            if (!Typed(typed, p.flag) && !left.Contains(p.flag)) all.Add(p.flag);
        return Weathered(all.ToArray(), typed);
    }

    static string[] Weathered(string[] given, string[] typed)
    {
        if (!Typed(given, FlagOf(WeatherPart))) return given;
        var left = LeftOut(typed);
        return given.Concat(VillageWeatherTurnsOn.Select(FlagOf).Where(f => !Typed(given, f) && !left.Contains(f))).ToArray();
    }

    public const string AsPlayed = "the game as played", OfBefore = "the game of before";

    public static string GameOf(string[] given)
    {
        if (!Typed(given, Flag)) return OfBefore;
        var left = LeftOut(given);
        return left.Count == 0 ? AsPlayed : $"{AsPlayed} without {string.Join(" ", left)}";
    }

    public static string Said(string[] given)
    {
        var on = new List<string>();
        var off = new List<string>();
        foreach (var p in Parts) (Typed(given, p.flag) ? on : off).Add($"{p.what} ({p.flag})");
        if (on.Count == 0) return Typed(given, Nothing) ? $"NEW PARTS none: the game of before ({Nothing})" : null;
        string said = $"NEW PARTS on: {string.Join(", ", on)}; off: {(off.Count > 0 ? string.Join(", ", off) : "none")}";
        if (!Typed(given, Flag)) return said;
        var others = LeftOut(given).FindAll(n => Array.FindIndex(Parts, p => p.flag == n) < 0);
        var unknown = others.FindAll(n => Array.FindIndex(CommandLine.Switches, w => w.name == n) < 0);
        var looks = others.FindAll(n => !unknown.Contains(n));
        if (looks.Count > 0) said += $"; looks left out: {string.Join(", ", looks)}";
        if (unknown.Count > 0) said += $"; {Without} names no part: {string.Join(", ", unknown)}";
        return said;
    }
}

public readonly struct NewPart
{
    public readonly string flag, what;

    public NewPart(string name, string what)
    {
        flag = "-" + name;
        this.what = what;
    }
}
