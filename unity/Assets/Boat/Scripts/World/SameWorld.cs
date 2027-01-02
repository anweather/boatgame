using System;
using System.Collections.Generic;
using System.Linq;

// What two players must have started the same to stand in one world: the one list that sorts every switch of the command line (CommandLine.Switches and AllNew.Parts). Same: what changes the world, its people, what things do or where they stand, compared when a friend joins (Net/NetVersion). TheHosts: what the one who joins is given by the host while they play. Picture and MyOwn: what changes only this machine's picture, sound, settings or start. Shorthand: what only stands for others. A switch owned by the measurers or the network (ToolOwners) is a tool's, given to both by the tool. A new switch goes in one of them; SameWorldTests fails until it does. The rest is how the difference is told in plain words, and the command line of a game started again as the host's was: the islands are made before the scene is there and each switch is read once, so a running game cannot take the host's.
public readonly struct SharedSwitch
{
    public readonly string flag, what;
    public readonly bool takesValue;

    public SharedSwitch(string name, string what, bool takesValue = false)
    {
        flag = "-" + name;
        this.what = what;
        this.takesValue = takesValue;
    }
}

public static class SameWorld
{
    public static readonly SharedSwitch[] Same =
    {
        new("cay-made", "the new island to wake on"),
        new("first-lamp", "the lamp at the camp on the island to wake on"),
        new("people", "the people"),
        new("talk", "the people's talk"),
        new("home-village-made", "the new home village"),
        new("chalk-houses", "the chalk city's houses in their own shape"),
        new("city-houses-whole", "seven cities' houses in their own shape"),
        new("home-planted", "home's own woods"),
        new("trade", "the asks and the stall"),
        new("asks-that-send", "the asks to go and see an island"),
        new("near-isle", "the near isle and its village"),
        new("near-village-made", "the near village made again"), new("valley-coast", "the valley isle's bays and capes"),
        new("island-homes", "the farms and villages on the other islands"),
        new("island-plants", "the other islands' own woods"),
        new("old-land", "the other islands' hills worn by thousands of years of water"),
        new("trails-to-views", "the trails to a view, their seats and the wrecks on the reefs"), new("animals-ashore", "the animals"), new("sea-lion", "the sea lions, and the one that lies on your oars"),
        new("broken-cliffs", "the broken cliffs"), new("steps-of-what-lies", "the steps in the steep paths"), new("ledges-pass", "the pass through broken ledges"),
        new("cliffs-in-layers", "the cliffs in the layers of their own rock"), new("cliff-feet", "the blocks at the cliffs' feet"), new("no-columns", "the cliffs without columns", true), new("city-rock", "the cliff city's own rock", true), new("city-on-its-hill", "the cliff city's walls and yards", true), new("real-heaps", "the heaps of blocks under the cliffs", true),
        new("evening-door-rock", "the Evening Door"),
        new("pool-isles", "the islands of pools"),
        new("spire-isles", "the islands of spires"), new("castle-isle", "the island with the Japanese castle"), new("dam-isle", "the island with the dam and its lake"),
        new("stem-isles", "the islands on a stem"),
        new("cut-isles", "the islands cut in two"),
        new("raft-made", "the raft as a home"),
        new("ship-made", "the ship as a home"),
        new("ship-on-the-slip", "the ship growing on the slip"),
        new("river-to-follow", "the valley isle's river and its beaches"), new("great-fall", "a great fall on one far island"), new("worn-valley", "the valley isle's mountains and what grows there"), new("valley-rock-flows", "the valley isle's rock in flows"), new("valley-rock-plain", "the valley isle's rock without columns"),
        new("worn-gorges", "the gorges and their rope bridges"),
        new("village-animals", "the villages' animals"),
        new("new-home", "the new home on the Evening Door"),
        new("everybody-aboard", "the village's voyage in the ship"),
        new("storm-over-home", "the great storm over home"),
        new("village-weather", "the villages in all weathers"),
        new("song-in-pieces", "the old song's keepers", true),
        new("whales", "the whale half way"),
        new("find-the-way", "the peg in the raft's rail and the streams' signs"),
        new("legends", "the giant bird and the glowing tracks"),
        new("no-arrow-at-sea", "no arrow on the chart out of sight of known land", true),
        new("dinosaurs", "the island of dinosaurs"),
        new("town-hands", "what hands can do in a town"),
        new("town", "a town in the sea", true),
        new("town-start", "a start in a town, and its evening's weather"),
        new("town-storm", "the storm held beside a town", true),
        new("the-way-up", "the harbour and the baskets up to the city above the clouds"),
        new("cap-town", "the town in the caps"),
        new("sleeping-hill", "the sleeping hills", true),
        new("hollow", "the city in the cave"),
        new("the-deep", "the city under the sea"),
        new("the-chair", "the chair in the Light"),
        new("hold-the-rope", "the rope in the city above the clouds"),
        new("hollow-ways", "the two ways to the city in the cave"),
        new("the-third-note", "the third note of the city under the sea"),
        new("land-first", "the great cities made land first, and their islands"),
        new("castle-town", "the castle town and its island"),
        new("life-first", "what grew on a city's island before its city"),
        new("gravel-streams", "the streams' beds and the brooks in their notches"), new("dirt-stays", "what the water carried off the great cities' islands, on land and in the sea"),
        new("city", "a city by itself"),
        new("city-at", "another city", true),
        new("paved-streets", "the ground of the great cities' streets"), new("squares-lived-in", "the great cities' squares and who is there"),
        new("aboard", "a start aboard the raft"),
        new("no-cities", "no great cities"),
        new("no-cliffs", "no cliffs"),
        new("no-rocks", "no rocks"),
        new("no-flax", "no flax"),
        new("no-shrine", "no old shrine"),
        new("true-size", "how many birds sit on a cliff, what sets them loose, and how high a tree on a rim stands"),
        new("wind-shadow", "still air behind the high islands"),
        new("storm-line", "storms in a line"),
        new("storm-line-only", "only storms in a line"),
        new("sea-drift", "a sea that drifts"),
        new("chance-bag", "chances dealt in turn"),
        new("glow-held", "a rarer glow on the mast"),
        new("beach-fire", "fires on the beach"),
        new("between-two", "things thrown and handed over, the hot coal and the long mast at home"),
        new("fire-in-a-pot", "the village's fire in the crew's hands"),
        new("hurry-ashore", "hurrying with a friend ashore"),
        new("a-lamp-with-a-lid", "the lamps with a lid"),
        new("deck-voice", "voices carrying along a deck"),
        new("people-make-way", "people who step aside"),
        new("a-ship-that-stops", "a ship the oars can turn"),
        new("somebody-knows", "the shores people tell of, and what lies half way"),
        new("three-cities", "where the three cities nobody has seen stand", true),
        new("hear-of-the-cities", "the first signs of the three far cities"), new("sea-on-the-way", "the rocks and the birds along the ways over the sea"), new("plank-walks", "the plank walks along sheer cliffs, their stairs and their fog bells"),
        new("hand-first", "somebody who raises a hand first"), new("first-hour", "what home says and shows in the first hour"), new("three-hours", "the second shore home tells of, its questions, and what comes of a thing brought home"), new("somebody-comes", "who of the villages comes along on the raft"), new("our-shelf", "the crew's own wall at home and what lies about to be kept on it"), new("first-evening", "the hens that are out in the dark on the first evening at home"), new("last-boat", "the old man who is late with his canoe on a later evening at home"),
        new("sit-together", "time that runs by when all sit"),
        new("leading-marks", "the marks one carries and plants"),
        new("left-safe", "lost rafts found on the shore"),
        new("pulled-up", "a raft that lies up on the sand"),
        new("first-squall-warns", "the first squall's signs"),
        new("first-day-waits", "the first day that waits for the raft"),
        new("undrawn", "the marks for what no city has drawn yet"),
    };
    public static readonly string[] TheHosts =
    {
        "made-islands", "slow-sun", "storms-at-home", "day-minutes", "start-hour", "weather-pace", "weather-start", "storm-in", "calm-in", "fog-in", "<weather setting>",
        "gust-spares-lowered", "torch-rain-out", "storm-village", "storm-deed", "new-home-bare", "new-home-day",
    };

    public static readonly string[] Picture =
    {
        "torn-falls", "all-looks", "afterglow", "beach", "bolt-forked", "cirrus-combed", "city-clothes", "high-clouds", "clear-evening", "cloud-fluff", "cloud-gold", "cloud-rim", "cloud-sea", "clouds-light", "cut-leaves", "dark-nights", "dark-places", "evening-light", "far-sights", "fish-flick",
        "after-the-rain", "foam-torn", "fog-drifts", "ground-underfoot", "home-fall", "leaf-light", "woods-at-dusk", "low-haze", "many-stars", "moon-silver", "running-sand", "sea-blue", "sea-glow", "shade-kept", "shade-light", "sky-deep", "sky-flat", "sky-openness", "soft-flames", "song", "sound-2", "sound-3", "ears", "ears-voices", "storm-on-the-sea", "sunset-blue", "town-nights",
        "trodden-ground", "under-clear", "city-all-at-once", "under-teal", "towns-in-the-rain", "town-sound", "no-boat-standins", "no-cliff-birds", "no-falls", "no-fire-shadows", "no-glow", "no-grass", "no-grass-map", "people-shade-whole", "shade-all-day", "tree-cards-whole", "village-whole", "no-green-flash", "no-ground-shade", "no-hills-hide", "no-night-lights", "no-skyline",
        "no-small-standins", "plants-apart", "no-stripes", "clouds-at-once", "trees-held", "no-tree-pictures", "no-tree-standins", "no-village-standins", "no-windows",
    };

    public static readonly string[] MyOwn =
    {
        "hand-shown", "helm-shown", "oars-where-to", "sail-tucked", "one-body", "cap-town-start", "door-start", "sail-in", "sail-in-at-once", "sail-in-ship", "sail-in-bay", "new-game", "in-the-air", "started-new", "save-folder", "detail", "screen-fullscreen", "screen-width", "settings-window",
        "gc-slice", "gc-every", "low-threads", "pso-started-again", "no-depth-first", "no-island-cache", "keep-first-islands", "paint-files", "notice-picture", "picture-grows", "picture-follows", "update-line", "keeps-itself", "city-heap", "city-weigh", "warm-ahead", "take-texts", "nobody-set-back", "the-deep-start", "city-above-the-clouds", "city-in-the-cave", "city-under-the-sea", "town-stand", "spire-start", "stem-start", "castle-start", "dam-start", "castle-town-start", "valley-start", "great-fall-start", "plank-walk-start", "pool-start",
    };

    public static readonly string[] Shorthand = { "all-new", "not", "nothing-new" }, ToolOwners = { "measure", "net" };

    public const string MadeIslands = "-made-islands";
    public const int MostSaid = 600, NamesSaid = 3;
    const string Joins = "\n#", Nothing = "nothing";
    public static int PlacesOf(string flag, string owner = null)
    {
        string name = flag.StartsWith("-") ? flag.Substring(1) : flag;
        int n = Same.Count(s => s.flag == "-" + name);
        foreach (var list in new[] { TheHosts, Picture, MyOwn, Shorthand }) n += list.Count(x => x == name);
        return n + (ToolOwners.Contains(owner) ? 1 : 0);
    }

    static bool Plain(string value) => !string.IsNullOrEmpty(value) && value.Length <= 40 && value[0] != '-' && value.All(c => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '_' or '.' or ':' or '@' or '-');

    static readonly SharedSwitch[] Starts = Same.Append(new SharedSwitch("made-islands", "the made islands")).ToArray();

    static List<(SharedSwitch of, string value)> Read(string[] given, SharedSwitch[] of = null)
    {
        var on = new List<(SharedSwitch, string)>();
        foreach (var s in of ?? Same)
        {
            int at = Array.IndexOf(given, s.flag);
            if (at < 0) continue;
            string value = s.takesValue && at + 1 < given.Length && Plain(given[at + 1]) ? given[at + 1] : "";
            on.Add((s, value));
        }
        return on;
    }

    static string Text(IEnumerable<(SharedSwitch of, string value)> on) => string.Join(" ", on.Select(s => s.value.Length > 0 ? s.of.flag + " " + s.value : s.of.flag));

    static string[] Words(string text) => (text ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

    public static string Of(string[] given) => Text(Read(given));

    public static string Sent(string[] given) => InShort(Started(given, true));

    public static string Read(string text) => Of(AllNew.Given(Words(text)));

    public static string Started(string[] given, bool madeIslands) => Text(Read(given.Where(g => g != MadeIslands).Concat(madeIslands ? new[] { MadeIslands } : new string[0]).ToArray(), Starts));

    static string StartedBy(string text) => Text(Read(AllNew.Given(Words(text)), Starts));

    public static string HowToType(string started)
    {
        string how = InShort(started);
        if (how.Length == 0) return AllNew.Nothing;
        return Array.IndexOf(Words(how), AllNew.Flag) == 0 ? how.Substring(AllNew.Flag.Length).TrimStart() : AllNew.Nothing + " " + how;
    }

    public static string InShort(string started)
    {
        string plain = StartedBy(started);
        if (plain.Length == 0) return "";
        var on = new HashSet<string>(Words(plain));
        bool Missing(string flag) => !on.Contains(flag) && Array.FindIndex(Starts, s => s.flag == flag) >= 0;
        var left = AllNew.Parts.Select(p => p.flag).Where(Missing).ToList();
        left.AddRange(AllNew.Given(AllBut(left)).Where(Missing).ToList());
        var brought = new HashSet<string>(AllNew.Given(AllBut(left)));
        string rest = Text(Read(Words(plain), Starts).Where(s => s.value.Length > 0 || !brought.Contains(s.of.flag)));
        string all = string.Join(" ", AllBut(left)) + (rest.Length > 0 ? " " + rest : "");
        return all.Length < plain.Length ? all : plain;
    }

    static string[] AllBut(List<string> left)
    {
        var words = new List<string> { AllNew.Flag };
        if (left.Count > 0) words.Add(AllNew.Without);
        words.AddRange(left.Select(flag => flag.Substring(1)));
        return words.ToArray();
    }

    static string Named(List<string> names)
    {
        if (names.Count == 1) return names[0];
        if (names.Count <= NamesSaid) return string.Join(", ", names.Take(names.Count - 1)) + " and " + names[names.Count - 1];
        return string.Join(", ", names.Take(NamesSaid - 1)) + " and " + (names.Count - NamesSaid + 1) + " other things";
    }

    static List<string> Only(string here, string there)
    {
        var others = Read(Words(there)).Select(s => (s.of.flag, s.value)).ToList();
        return Read(Words(here)).Where(s => !others.Contains((s.of.flag, s.value))).Select(s => s.value.Length > 0 ? s.of.what + " (" + s.value + ")" : s.of.what).ToList();
    }

    public static string Differs(string hosts, string mine)
    {
        hosts = Read(hosts);
        mine = Read(mine);
        if (hosts == mine) return null;
        var theirs = Only(hosts, mine);
        var ours = Only(mine, hosts);
        return ours.Count == 0 ? $"You would not see the same world: your friend's game has {Named(theirs)}, and yours has not."
            : theirs.Count == 0 ? $"You would not see the same world: your game has {Named(ours)}, and your friend's has not."
            : $"You would not see the same world: your friend's game has {Named(theirs)}, and yours has {Named(ours)}.";
    }

    public static string Refusal(string hosts, string mine)
    {
        string differs = Differs(hosts, mine);
        if (differs == null) return null;
        string how = InShort(hosts), typed = HowToType(hosts);
        string join = " To join, choose \"" + StartAgain + "\" below", choose = differs + join, hosted = Joins + (how.Length > 0 ? how : Nothing);
        string whole = choose + (typed.Length > 0 ? ", or start Boat yourself with " + typed : ", or start Boat yourself with nothing after its name") + "." + hosted, brief = choose + "." + hosted, briefest = OtherStart + join + "." + hosted;
        return whole.Length <= MostSaid ? whole : brief.Length <= MostSaid ? brief : briefest.Length <= MostSaid ? briefest : differs;
    }

    public const string StartAgain = "Start again like your friend's", OtherStart = "You would not see the same world: your friend's game was started another way.";

    public static (string said, string hosts) Told(string reason)
    {
        int at = (reason ?? "").IndexOf(Joins, StringComparison.Ordinal);
        return at < 0 ? (reason, null) : (reason.Substring(0, at), StartedBy(reason.Substring(at + Joins.Length)));
    }

    public static List<string> StartedLike(string[] given, string hosts, string joining, bool byAddress)
    {
        var valued = new HashSet<string>(Same.Where(s => s.takesValue).Select(s => s.flag)) { "-join-code", "-join-address" };
        var goes = new HashSet<string>(Same.Select(s => s.flag)) { AllNew.Flag, AllNew.Nothing, MadeIslands, "-join-code", "-join-address", "-host-local", "-host-online", "-new-game", "-started-new" };
        var args = new List<string>();
        for (int i = 1; i < given.Length; i++)
        {
            if (!goes.Contains(given[i])) args.Add(given[i]);
            else if (valued.Contains(given[i]) && i + 1 < given.Length && !given[i + 1].StartsWith("-")) i++;
        }
        args.AddRange(Words(StartedBy(hosts)).Prepend(AllNew.Nothing));
        if (Plain(joining)) args.AddRange(new[] { byAddress ? "-join-address" : "-join-code", joining });
        return args;
    }
}
