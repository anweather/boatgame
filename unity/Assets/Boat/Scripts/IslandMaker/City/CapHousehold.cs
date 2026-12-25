using System;
using System.Collections.Generic;
using System.Linq;

// Who lives in each home of the cap landing (docs/design/studies/city-from-ground/quarters/cap/inside/homes.md; the guide docs/design/cities/cap/people.md): how many grown and children, the work they do at home, the one thing that is only theirs, and the dye of their covers. By hand, one a building of the plan, by its name.
public enum CapWork { Net, Rope, EelTraps, Crab, Charts, Oars, Quern, Oven, Sieves, Boards, Dyeing, Loom, Tally, Snails, MossJars, Baskets, Ink, Lanterns, Stores, Spinning, Smoking, Digging, Rags, Listening, Gate }

public sealed class CapHousehold
{
    public readonly string home, own, cover, second;
    public readonly int grown, children;
    public readonly CapWork work;

    public CapHousehold(string home, int grown, int children, CapWork work, string own, string cover, string second)
    {
        this.home = home;
        this.grown = grown;
        this.children = children;
        this.work = work;
        this.own = own;
        this.cover = cover;
        this.second = second;
    }

    public int People => grown + children;

    const string Purple = CapGrowth.Dye, Faded = CapGrowth.Dye + KitMesh.Worn, Red = CityLooks.Madder, Blue = CityLooks.Woad, Pale = CityLooks.Linen, Plain = CityLooks.Cloth, Straw = CityLooks.Plait;

    public static readonly CapHousehold[] All =
    {
        new("the harbour keeper's house", 2, 2, CapWork.Charts, "a ship's bell", Blue, Pale),
        new("the rope mender's house", 2, 1, CapWork.Rope, "a rope ladder rolled up", Straw, Red),
        new("the eel catcher's house", 1, 1, CapWork.EelTraps, "a stuffed eel", Purple, Straw),
        new("the net maker's house", 2, 1, CapWork.Net, "glass floats", Blue, Straw),
        new("the pilot's house", 2, 1, CapWork.Charts, "a carved boat", Pale, Blue),
        new("the crab woman's house", 1, 0, CapWork.Crab, "a great claw", Red, Pale),
        new("the flour seller's house", 2, 3, CapWork.Quern, "a pair of scales", Pale, Purple),
        new("the miller's house", 2, 0, CapWork.Quern, "a worn millstone", Plain, Red),
        new("the bridge walker's house", 1, 2, CapWork.Boards, "a mallet on a peg", Red, Straw),
        new("the sieve maker's house", 2, 0, CapWork.Sieves, "a drum", Purple, Pale),
        new("the dyer's house", 2, 1, CapWork.Dyeing, "a wall of samples", Purple, Red),
        new("the cloth seller's house", 2, 1, CapWork.Loom, "a coat on a stand", Red, Blue),
        new("the old dyer's house", 1, 0, CapWork.Dyeing, "a first cloth", Faded, Pale),
        new("the ring keeper's house", 1, 1, CapWork.Tally, "a ring of stones", Pale, Purple),
        new("the snail herd's house", 2, 1, CapWork.Snails, "a snail in a box", Straw, Purple),
        new("the moss scraper's house", 2, 1, CapWork.MossJars, "a moss garden", Blue, Pale),
        new("the store keeper's house", 2, 2, CapWork.Stores, "an iron-bound chest", Red, Plain),
        new("the counter's house", 2, 1, CapWork.Tally, "a hanging of days", Purple, Straw),
        new("the weaver's house", 2, 0, CapWork.Loom, "a small loom for a child", Blue, Red),
        new("the gatherer's house", 2, 1, CapWork.Baskets, "a giant's puffball", Red, Straw),
        new("the grandmother's house", 1, 3, CapWork.Spinning, "a row of small shoes", Purple, Pale),
        new("the young couple's house", 2, 0, CapWork.Boards, "an empty cradle", Pale, Red),
        new("the harbour master's house", 2, 2, CapWork.Charts, "a globe of cap flesh", Purple, Blue),
        new("the night listener's house", 1, 0, CapWork.Listening, "a centipede's leg", Faded, Straw),
        new("the lamp feeder's house", 2, 1, CapWork.MossJars, "a lamp shaped like a cat", Straw, Blue),
        new("the eel house", 2, 1, CapWork.EelTraps, "a tank with one old eel", Blue, Red),
        new("the lantern seller's house", 2, 1, CapWork.Lanterns, "a lantern as tall as a child", Red, Purple),
        new("the baker's house", 2, 2, CapWork.Oven, "a loaf like a queen cap", Pale, Red),
        new("the ink maker's house", 2, 0, CapWork.Ink, "a blotted screen", Plain, Blue),
        new("the queen's gatekeeper's house", 2, 0, CapWork.Gate, "a purple robe", Purple, Pale),
        new("the boat carver's house", 2, 1, CapWork.Boards, "a hull no longer than a hand", Red, Straw),
        new("the hull scraper's house", 2, 1, CapWork.Oars, "a barnacle as big as a head", Blue, Plain),
        new("the rope walker's house", 2, 1, CapWork.Rope, "a knot board", Straw, Blue),
        new("the vat keeper's house", 2, 1, CapWork.Dyeing, "three small purple hands", Purple, Straw),
        new("the stone keeper's house", 2, 1, CapWork.Tally, "a standing stone in little", Pale, Red),
        new("the spore sower's house", 2, 1, CapWork.MossJars, "a print of every cap", Plain, Purple),
        new("the puffball farmer's house", 2, 1, CapWork.Baskets, "a scarecrow's coat", Red, Pale),
        new("the net dryer's house", 2, 1, CapWork.Net, "a bottle with a note in it", Blue, Red),
        new("the trap maker's house", 2, 1, CapWork.EelTraps, "a trap for a giant", Straw, Purple),
        new("the tide watcher's house", 2, 0, CapWork.Charts, "a post notched by the tide", Pale, Straw),
        new("the lantern maker's house", 2, 1, CapWork.Lanterns, "a street of little lanterns", Purple, Red),
        new("the lantern trimmer's house", 2, 1, CapWork.Lanterns, "a moth on a pin", Faded, Blue),
        new("the ferryman's hut", 1, 0, CapWork.Oars, "a jar of foreign coins", Blue, Straw),
        new("the digger's hut", 1, 1, CapWork.Digging, "a root like a man", Straw, Red),
        new("the widow's hut", 1, 0, CapWork.Spinning, "a second cup", Faded, Pale),
        new("the rag picker's hut", 1, 0, CapWork.Rags, "a flag nobody knows", Red, Blue),
        new("the eel smoker's hut", 2, 0, CapWork.Smoking, "a smoked glass", Plain, Red),
        new("the brothers' hut", 2, 0, CapWork.Digging, "a game half played", Straw, Blue),
        new("the puffball picker's hut", 1, 0, CapWork.Baskets, "a tame beetle's cage", Pale, Straw),
        new("the root cutter's hut", 1, 0, CapWork.Digging, "a carved stool", Red, Plain),
        new("the ferry girl's hut", 1, 0, CapWork.Oars, "a string of shells", Purple, Blue),
        new("the old digger's hut", 1, 0, CapWork.Smoking, "a pipe rack, never lit", Faded, Straw),
    };

    static readonly Dictionary<string, CapHousehold> byHome = All.ToDictionary(h => h.home);

    public static CapHousehold Of(string home) => byHome.TryGetValue(home, out var h) ? h : CountryCaps.HomeOf(home);
}
