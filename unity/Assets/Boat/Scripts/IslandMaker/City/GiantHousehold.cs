using System;
using System.Collections.Generic;
using System.Linq;

// Who lives in each home of the giant landing (docs/design/studies/city-from-ground/quarters/giant/inside.md; the guide docs/design/cities/giant/people.md): how many grown and children, where the grown work (the first place named that is there, as the giant's town counts its walks), the work they do at home, how their room is laid (GiantLay), the one thing that is only theirs, and the dye of their covers. By hand, one a building of the plan, by its name.
public enum GiantWork { Breath, ScaleMend, Ropewalk, Cook, Oldest, Weave, Drums, Lashing, Sorting, Pearls, Nets, Goats, Oil, Diving, Tally, Baskets, Dyeing, Pilot, BoatLash, Fish, Watch, Selling, Water, Barnacles, Mending }

public enum GiantLay { Along, Across, Round, Long, Loft }

public sealed class GiantHousehold
{
    public const string Home = "home";

    public readonly string home, own, cover, second;
    public readonly int grown, children;
    public readonly string[] works;
    public readonly GiantWork work;
    public readonly GiantLay lay;

    public GiantHousehold(string home, int children, string works, GiantWork work, GiantLay lay, string own, string cover, string second)
    {
        this.home = home;
        this.children = children;
        this.works = works.Split('|');
        grown = this.works.Length;
        this.work = work;
        this.lay = lay;
        this.own = own;
        this.cover = cover;
        this.second = second;
    }

    public int People => grown + children;

    const string Red = CityLooks.DulseWeave, Pale = CityLooks.Bleached, Green = CityLooks.DriedWeed, Dark = CityLooks.OldWeed, Blue = CityLooks.Woad, White = CityLooks.Linen, Plain = CityLooks.Cloth, Rust = CityLooks.Madder;

    public static readonly GiantHousehold[] All =
    {
        new("the ropewalker's house", 1, "the rope walk>home|the rope walk>home", GiantWork.Ropewalk, GiantLay.Long, "a knot as big as a child", Rust, Pale),
        new("the knot maker's house", 1, "home|the market", GiantWork.Lashing, GiantLay.Along, "a wall of knots, each with a name", Red, White),
        new("the scale mender's house", 2, "the scale yard>home|the scale yard>home", GiantWork.ScaleMend, GiantLay.Across, "a scale that fits nothing", Blue, Pale),
        new("the drum maker's house", 0, "home", GiantWork.Drums, GiantLay.Round, "the drum that cracked at the last turning", Rust, Dark),
        new("the weed weaver's house", 2, "home|the market", GiantWork.Weave, GiantLay.Along, "a cloth begun by a grandmother", Red, Blue),
        new("the girth-keeper's house", 1, "the girths|the girths", GiantWork.Lashing, GiantLay.Across, "a boot worn through at the heel", Green, Rust),
        new("the scale-gatherer's house", 1, "the girths>home|the scale yard>home", GiantWork.Sorting, GiantLay.Long, "the first scale ever found", Pale, Red),
        new("the oldest rider's house", 0, "home", GiantWork.Oldest, GiantLay.Round, "the cord of the last turning", White, Rust),
        new("the pearl picker's house", 1, "the shore|the market", GiantWork.Pearls, GiantLay.Along, "a black pearl", Blue, White),
        new("the net mender's house", 2, "home|the fish landing>the quay", GiantWork.Nets, GiantLay.Across, "a glass float from far off", Plain, Blue),
        new("the goat herd's house", 2, "the back|the market", GiantWork.Goats, GiantLay.Long, "a bell goat's horns", White, Green),
        new("the oil seller's house", 0, "the market|home", GiantWork.Oil, GiantLay.Along, "a lamp that has never gone out", Rust, Red),
        new("the twins' house", 0, "the rope walk>the market|the rope walk>the market", GiantWork.Mending, GiantLay.Round, "two of everything", Red, Blue),
        new("the diver's house", 1, "the shore|the shore", GiantWork.Diving, GiantLay.Across, "a stone to sink with", Blue, Pale),
        new("the far reeve's house", 1, "the girths|the brow house", GiantWork.Tally, GiantLay.Along, "a board of all the houses", Green, White),
        new("the basket maker's house", 2, "home|the market", GiantWork.Baskets, GiantLay.Round, "a basket too big for the door", Pale, Rust),
        new("the cord dyer's house", 1, "the scale yard>home|the market", GiantWork.Dyeing, GiantLay.Across, "a red nobody can make again", Red, Rust),
        new("the last house", 2, "the back|the back", GiantWork.Goats, GiantLay.Along, "a lamp set to be seen from the bare back", Dark, Red),
        new("the pilot's house", 1, "the quay|the market", GiantWork.Pilot, GiantLay.Long, "a chart that is always a little wrong", Blue, Rust),
        new("the boat lasher's house", 2, "the boat yard>the quay|the boat yard>the quay", GiantWork.BoatLash, GiantLay.Along, "a boat small enough to hold", Plain, Red),
        new("the fishmonger's house", 1, "the market|the fish landing>the quay", GiantWork.Fish, GiantLay.Across, "the biggest jaw", White, Blue),
        new("the harbour watch's house", 1, "the quay|the brow house", GiantWork.Watch, GiantLay.Round, "a horn of shell", Rust, Blue),
        new("the pearl seller's house", 0, "the market|the market", GiantWork.Pearls, GiantLay.Long, "a curtain of seed pearls", White, Red),
        new("the blowhole cook's house", 1, "the market|home", GiantWork.Cook, GiantLay.Across, "a pot that whistles before the spout", Rust, White),
        new("the scale seller's house", 1, "the market|the scale yard>the market", GiantWork.Selling, GiantLay.Along, "a coat of small scales", Green, Blue),
        new("the breath-counter's house", 0, "the brow house|home", GiantWork.Breath, GiantLay.Round, "a year of breaths", White, Red),
        new("the big family's house", 4, "the fish landing>the quay|the boat yard>the quay", GiantWork.Nets, GiantLay.Loft, "a line of small shirts", Red, Pale),
        new("the barnacle breaker's hut", 1, "the shore|the market", GiantWork.Barnacles, GiantLay.Along, "a hammer with three handles", Plain, Rust),
        new("the ferry boy's hut", 0, "the quay", GiantWork.BoatLash, GiantLay.Along, "an oar cut with names", Blue, Plain),
        new("the widow's hut", 0, "the market", GiantWork.Mending, GiantLay.Across, "a second hammock, made up", White, Dark),
        new("the cord picker's hut", 1, "the rope walk>home", GiantWork.Lashing, GiantLay.Along, "a ball of ends", Green, Red),
        new("the water carrier's hut", 1, "the market|the market", GiantWork.Water, GiantLay.Across, "a yoke worn to two shoulders", Plain, Blue),
        new("the scale washer's hut", 1, "the scale yard>home|the scale yard>home", GiantWork.Sorting, GiantLay.Across, "a scale for a looking glass", Pale, Blue),
        new("the weed cutter's hut", 2, "the back|the scale yard>home", GiantWork.Weave, GiantLay.Along, "a doll of plaited weed", Dark, Rust),
        new("the goat boy's hut", 0, "the back", GiantWork.Goats, GiantLay.Along, "a kid that thinks it lives here", Green, White),
        new("the inn", 1, "the inn|the inn", GiantWork.Cook, GiantLay.Along, "a cup for whoever left it", Red, White),
    };

    static readonly Dictionary<string, GiantHousehold> byHome = All.ToDictionary(h => h.home);

    public static GiantHousehold Of(string home) => byHome.TryGetValue(home, out var h) ? h : CountryGiant.HomeOf(home);
}
