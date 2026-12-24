using System;
using System.Collections.Generic;

// Everything new in one game (-all-new): the parts written behind switches of their own, each switch added to the command line as if it had been typed, so that every part reads it as it always did; -not and a part's name leaves that one out (-all-new -not beach talk), also one of the looks -all-looks turns on (AllLooks), and a switch typed with its own number keeps it. Without -all-new the command line is what was typed.
public static class AllNew
{
    public const string Flag = "-all-new", Without = "-not";

    const string WeatherPart = "village-weather";

    public static readonly NewPart[] Parts =
    {
        new("all-looks", "the new looks of the sky and the sea"),
        new("slow-sun", "the slow sun at dusk and dawn"),
        new("beach", "the beach and the shallows"),
        new("cay-made", "the island one wakes on, with the camp somebody left"),
        new("raft-made", "the raft made a home"),
        new("ship-made", "the crew's ship as a home"),
        new("ship-on-the-slip", "the crew's ship growing on the city's slip, and her launch"),
        new("home-village-made", "the home village as made"),
        new("trodden-ground", "the ground trodden at each well, fire, door and landing"),
        new("home-planted", "home's hill and woods planted as six places"),
        new("people", "the people"),
        new("talk", "the village speaks when a hand is raised"),
        new("hand-first", "somebody at the dock raises a hand first and holds it until you raise yours"),
        new("hand-shown", "the ring shows a mouse button held, until one thing has been carried"),
        new("helm-shown", "the steering oar's mark shows how far over it lies, and the oars are shown when the mast is gone"),
        new("sail-tucked", "the raft's sail tucked up at the middle of its foot, so that one sees ahead under it"),
        new("first-squall-warns", "the first squall told by a small gust before it, the light, the hanging sail and a ribbon on the mast"),
        new("oars-where-to", "a gamepad's left stick says where to row, and the hands do the rest"),
        new("wind-shadow", "the lee of a high island"),
        new("trade", "the ask board, the stall and the coins"),
        new("made-islands", "the made islands"),
        new("broken-cliffs", "the islands' cliffs in broken rock"),
        new("evening-door-rock", "the Evening Door in broken rock"),
        new("worn-gorges", "the gorges worn, with their pools, cave, way and rope bridge"),
        new("new-home", "the new home rising inside the Evening Door"),
        new("near-isle", "the near isle, its village and its twelve people"),
        new("island-plants", "the ordinary islands planted as places of their own"),
        new("song", "the old song and the great storm's sounds, which nothing in play asks for yet"),
        new("island-homes", "the farmsteads, hamlets and small villages of the ordinary islands lived in"),
        new("animals-ashore", "twelve kinds of animal on the planted islands"),
        new("whales", "a whale met half way across"),
        new(WeatherPart, "the villages in all weathers: rain, fog, before a storm, by ear, and nobody through anybody"),
        new("village-animals", "the animals of the home village and of the nine peoples' farms"),
        new("town-nights", "each great city's own night from the sea"),
        new("somebody-knows", "somebody always knows a shore not walked, and something lies half way"),
        new("everybody-aboard", "the village's people carried over the sea in the ship"),
        new("storm-over-home", "the great storm over home and the village after it"),
        new("town-hands", "what hands can do in a town (a town is asked for with -town)"),
        new("deck-voice", "a call heard along the deck of one's own boat"),
        new("legends", "the giant bird's shadow and the tracks that glow"),
        new("dinosaurs", "the island of dinosaurs"),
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
        var all = new List<string>(given);
        foreach (string name in VillageWeatherTurnsOn)
            if (!Typed(given, FlagOf(name)) && !left.Contains(FlagOf(name))) all.Add(FlagOf(name));
        return all.ToArray();
    }

    public static string Said(string[] given)
    {
        var on = new List<string>();
        var off = new List<string>();
        foreach (var p in Parts) (Typed(given, p.flag) ? on : off).Add($"{p.what} ({p.flag})");
        if (on.Count == 0) return null;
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
