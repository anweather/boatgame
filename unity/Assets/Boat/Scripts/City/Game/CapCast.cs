using System.Collections.Generic;

// Who is who in the town in the caps (#149): each of its fifty-two households, by the names and the numbers of its own list (IslandMaker/City/CapHousehold on feature/cap-town-walk), given people of the forty by name, chosen by hand and rule for their work, their age and their family, always the same ones. Where one of the forty is somebody in more than one household they are made their own person (PersonKin.Another: the face, the skin and the height moved a little by the house), dressed in the dyes of that house; children look like their parents.
public sealed class CapFamily
{
    public readonly string home, upper, lower;
    public readonly string[] grown, children;

    public CapFamily(string home, string grown, string children, string upper, string lower)
    {
        this.home = home;
        this.grown = grown.Split(", ");
        this.children = children.Length == 0 ? new string[0] : children.Split(", ");
        this.upper = upper;
        this.lower = lower;
    }
}

public static class CapCast
{
    const string Purple = "6e4a82", Faded = "93809c", Red = "a34a38", Blue = "41628a", Pale = "d6cab0", Plain = "a08a68", Straw = "c3a35c";

    public static readonly CapFamily[] All =
    {
        new("the harbour keeper's house", "Pilot, Carpenter", "ten Boy, ten Girl", Blue, Pale),
        new("the rope mender's house", "ten Sailor, Fisher", "Child 1", Straw, Red),
        new("the eel catcher's house", "ten Fisher", "Child 2", Purple, Straw),
        new("the net maker's house", "Fisher, Singer", "Child 3", Blue, Straw),
        new("the pilot's house", "Trader, Ferry hand", "Child 4", Pale, Blue),
        new("the crab woman's house", "Fisher", "", Red, Pale),
        new("the flour seller's house", "Cook, Sled maker", "Child 5, Child 6, ten Boy", Pale, Purple),
        new("the miller's house", "Baker, Boatwright", "", Plain, Red),
        new("the bridge walker's house", "Smith", "ten Girl, Child 1", Red, Straw),
        new("the sieve maker's house", "Weaver, Herder", "", Purple, Pale),
        new("the dyer's house", "ten Weaver, Diver", "Child 2", Purple, Red),
        new("the cloth seller's house", "Sailmaker, Ice cutter", "Child 3", Red, Blue),
        new("the old dyer's house", "Lore keeper", "", Faded, Pale),
        new("the ring keeper's house", "Lore keeper", "Child 4", Pale, Purple),
        new("the snail herd's house", "Grower, Salt maker", "Child 5", Straw, Purple),
        new("the moss scraper's house", "Healer, ten Cook", "Child 6", Blue, Pale),
        new("the store keeper's house", "Trader, ten Second sailor", "ten Boy, ten Girl", Red, Plain),
        new("the counter's house", "Salt maker, ten Grower", "Child 1", Purple, Straw),
        new("the weaver's house", "Weaver, Diver", "", Blue, Red),
        new("the gatherer's house", "ten Grower, Boatwright", "Child 2", Red, Straw),
        new("the grandmother's house", "ten Old woman", "Child 3, Child 4, Child 5", Purple, Pale),
        new("the young couple's house", "ten Second sailor, Carpenter", "", Pale, Red),
        new("the harbour master's house", "Pilot, Cooper", "Child 6, ten Boy", Purple, Blue),
        new("the night listener's house", "Lore keeper", "", Faded, Straw),
        new("the lamp feeder's house", "Healer, Ice cutter", "ten Girl", Straw, Blue),
        new("the eel house", "ten Fisher, ten Second sailor", "Child 1", Blue, Red),
        new("the lantern seller's house", "Carpenter, Sailmaker", "Child 2", Red, Purple),
        new("the baker's house", "ten Cook, Pilot", "Child 3, Child 4", Pale, Red),
        new("the ink maker's house", "Singer, Grower", "", Plain, Blue),
        new("the queen's gatekeeper's house", "Ice cutter, Sled maker", "", Purple, Pale),
        new("the boat carver's house", "Smith, Baker", "Child 5, Child 6", Straw, Blue),
        new("the hull scraper's house", "Smith, ten Weaver", "ten Boy, ten Girl", Plain, Red),
        new("the rope walker's house", "Ferry hand, ten Sailor", "Child 1", Blue, Pale),
        new("the vat keeper's house", "Singer, Grower", "Child 2, Child 3", Purple, Straw),
        new("the stone keeper's house", "Salt maker, Ferry hand", "Child 4", Pale, Red),
        new("the spore sower's house", "ten Grower, Cook", "Child 5, Child 6", Straw, Purple),
        new("the puffball farmer's house", "Grower, Herder", "ten Boy, ten Girl", Red, Pale),
        new("the net dryer's house", "Fisher, ten Sailor", "Child 1, Child 2", Blue, Plain),
        new("the trap maker's house", "Diver, Healer", "Child 3, Child 4", Pale, Straw),
        new("the tide watcher's house", "Lamp keeper, ten Old man", "", Blue, Purple),
        new("the lantern maker's house", "ten Second sailor, ten Fisher", "Child 5, Child 6", Straw, Red),
        new("the lantern trimmer's house", "Carpenter, ten Weaver", "ten Boy", Purple, Pale),
        new("the ferryman's hut", "Trader", "", Blue, Straw),
        new("the digger's hut", "Boatwright", "ten Girl", Straw, Red),
        new("the widow's hut", "Lamp keeper", "", Faded, Pale),
        new("the rag picker's hut", "Rope maker", "", Red, Blue),
        new("the eel smoker's hut", "Cook, Weaver", "", Plain, Red),
        new("the brothers' hut", "Diver, Smith", "", Straw, Blue),
        new("the puffball picker's hut", "Salt maker", "", Pale, Straw),
        new("the root cutter's hut", "Smith", "", Red, Plain),
        new("the ferry girl's hut", "Ferry hand", "", Purple, Blue),
        new("the old digger's hut", "ten Old man", "", Faded, Straw),
    };

    public static List<(string home, PersonRow row)> Rows(PeopleRows rows, int seed)
    {
        var got = new List<(string, PersonRow)>();
        for (int h = 0; h < All.Length; h++)
        {
            var f = All[h];
            var parents = new List<PersonRow>();
            for (int i = 0; i < f.grown.Length; i++) parents.Add(PersonKin.Another(PersonKin.Dressed(PersonKin.Named(rows, f.grown[i]), i == 0 ? f.upper : f.lower, i == 0 ? f.lower : Pale, Purple), seed * 31 + h * 8 + i));
            foreach (var p in parents) got.Add((f.home, p));
            for (int i = 0; i < f.children.Length; i++)
            {
                var own = PersonKin.Dressed(PersonKin.Named(rows, f.children[i]), i % 2 == 0 ? f.lower : f.upper, Plain, Purple);
                got.Add((f.home, PersonKin.ChildOf(own, parents[0], parents[parents.Count - 1], seed * 31 + h * 8 + 4 + i)));
            }
        }
        return got;
    }
}
