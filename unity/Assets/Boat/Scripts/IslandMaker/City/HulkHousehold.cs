using System;
using System.Collections.Generic;

// Who lives in each hull of the hulk landing (docs/design/studies/city-from-ground/quarters/hulks/inside/README.md; the guide docs/design/cities/hulks/people.md): how many grown and children, where each grown one works (one or the other, the first place that is there, by HulkTown), the work lying half done at home, the one thing that is only theirs, and the cloth their beds are covered with. By hand, one a hull of the plan, by its name.
public enum HulkTrade { Lamps, Oars, Sails, Chandlery, Charts, Carving, Nets, Casks, Bells, Salvage, Rope, Cooking, Lanterns, Caulking, Blocks, Knots, Ledger, Ferry, Captain, Ale, Log, Eels, Twine, Rags, Pump, Oakum, Crab, Mussels, Fire, Driftwood, Lashing, Berths }

public sealed class HulkHousehold
{
    public const string Home = "home";

    public readonly string home, own, cover, second;
    public readonly string[] works;
    public readonly int grown, children;
    public readonly HulkTrade trade;

    HulkHousehold(string home, int grown, int children, HulkTrade trade, string works, string own, string cover, string second)
    {
        this.home = home;
        this.grown = grown;
        this.children = children;
        this.trade = trade;
        this.works = works.Split('|');
        this.own = own;
        this.cover = cover;
        this.second = second;
    }

    public int People => grown + children;

    const string Red = CityLooks.Madder, Blue = CityLooks.Woad, Pale = CityLooks.Linen, Dun = CityLooks.Cloth, Tan = CityLooks.TanSail, Grey = CityLooks.OldSail;

    public static readonly HulkHousehold[] All =
    {
        new("the inn", 2, 1, HulkTrade.Ale, "the inn|the inn", "a shark's jaw", Red, Tan),
        new("the berth reeve's stern", 2, 1, HulkTrade.Berths, "the quay|the flagship", "a slate of every berth", Blue, Pale),
        new("the lamp trimmer's hull", 1, 2, HulkTrade.Lamps, "the streets>home", "a lamp kept for a drowned ship", Tan, Blue),
        new("the oar maker's hull", 2, 1, HulkTrade.Oars, "home|the market", "a steering oar with notches for his children", Dun, Red),
        new("the sail patcher's hull", 2, 2, HulkTrade.Sails, "the sail loft|home", "a quilt of every ship's sail", Grey, Tan),
        new("the wreck finder's stern", 2, 0, HulkTrade.Charts, "the breakers' float>the quay|the market", "a chart of wrecks", Blue, Red),
        new("the chandler's hull", 2, 1, HulkTrade.Chandlery, "home|the market", "a row of brass sounding leads", Tan, Pale),
        new("the ferrywoman's stern", 1, 2, HulkTrade.Ferry, "the quay", "a red oar", Red, Blue),
        new("the figure carver's stern", 2, 1, HulkTrade.Carving, "home|home", "a figurehead with no face yet", Pale, Red),
        new("the lasher's hull", 2, 2, HulkTrade.Lashing, "the streets>home|the rope walk", "a board of forty knots", Dun, Tan),
        new("the net mother's stern", 2, 3, HulkTrade.Nets, "home|the net loft", "a cradle made of a boat", Blue, Pale),
        new("the cooper's hull", 2, 2, HulkTrade.Casks, "home|the smokehouse", "a cask bed", Tan, Red),
        new("the bell ringer's hull", 1, 0, HulkTrade.Bells, "the watch>the flagship", "a cracked ship's bell", Grey, Blue),
        new("the pilot's stern", 2, 1, HulkTrade.Charts, "the quay|the watch>the flagship", "a compass in a box", Blue, Tan),
        new("the salvage seller's hull", 2, 1, HulkTrade.Salvage, "home|the breakers' float>the market", "a mermaid off a prow", Red, Dun),
        new("the block maker's stern", 1, 1, HulkTrade.Blocks, "home", "a tackle that lifts the bed", Dun, Blue),
        new("the rope walker's hull", 2, 2, HulkTrade.Rope, "the rope walk|the rope walk", "a rope he made at ten years old", Tan, Pale),
        new("the rope seller's hull", 2, 0, HulkTrade.Rope, "home|the market", "a parrot's perch", Pale, Red),
        new("the knot judge's stern", 1, 0, HulkTrade.Knots, "the flagship", "a rope with every knot of a year", Red, Pale),
        new("the wreck broker's stern", 2, 1, HulkTrade.Ledger, "the breakers' float>the flagship|the market", "scales for silver", Blue, Red),
        new("the old captain's stern", 1, 0, HulkTrade.Captain, "home", "a wheel off his last ship", Blue, Dun),
        new("the cook's hull", 2, 2, HulkTrade.Cooking, "home|the market", "a pot you could bathe in", Red, Tan),
        new("the lantern maker's hull", 2, 1, HulkTrade.Lanterns, "home|the market", "a lantern shaped like a fish", Tan, Blue),
        new("the caulker's hull", 2, 2, HulkTrade.Caulking, "the tar boiler|the breakers' float>the tar boiler", "his father's mallet", Grey, Red),
        new("the ferry boys' half hull", 2, 0, HulkTrade.Ferry, "the quay|the quay", "a race pennant", Dun, Grey),
        new("the widow's half hull", 1, 0, HulkTrade.Log, "the washing raft>home", "a ship's log, kept every day", Blue, Pale),
        new("the eel woman's half hull", 1, 1, HulkTrade.Eels, "the smokehouse", "a jar with an old eel", Grey, Tan),
        new("the twins' half hull", 2, 0, HulkTrade.Twine, "the net loft|the rope walk", "two of everything", Tan, Tan),
        new("the rag sorter's half hull", 1, 2, HulkTrade.Rags, "the washing raft>the market", "a doll from a wreck", Red, Dun),
        new("the old pumper's half hull", 1, 0, HulkTrade.Pump, "home", "a chair by the pump", Grey, Dun),
        new("the oakum pickers' half hull", 2, 1, HulkTrade.Oakum, "the breakers' float>home|home", "a mountain of oakum", Dun, Grey),
        new("the crab man's half hull", 1, 1, HulkTrade.Crab, "the quay", "a crab's claw as long as an arm", Tan, Red),
        new("the pump mender's half hull", 2, 1, HulkTrade.Pump, "the streets>the quay|the tar boiler", "a brass pump that has never leaked", Dun, Blue),
        new("the mussel woman's half hull", 1, 2, HulkTrade.Mussels, "the quay", "a curtain of shells", Blue, Grey),
        new("the ferryman's half hull", 2, 5, HulkTrade.Ferry, "the quay|the washing raft>the market", "five little oars", Red, Blue),
        new("the fire watcher's half hull", 1, 0, HulkTrade.Fire, "the tar boiler", "an axe for the lashings", Red, Grey),
        new("the bilge boys' half hull", 3, 0, HulkTrade.Pump, "the streets>the quay|the breakers' float>the quay|the smokehouse", "a chess set of bolts", Grey, Dun),
        new("the driftwood man's half hull", 1, 1, HulkTrade.Driftwood, "the island", "a chair of white driftwood", Dun, Pale),
    };

    static readonly Dictionary<string, string> formerly = new() { ["the rope walker's hull"] = "the head pumper's hull", ["the cook's hull"] = "the fish hull", ["the caulker's hull"] = "the hatch keeper's hull", ["the pump mender's half hull"] = "the pump mender's hull" };

    public const char Another = '#';

    public static HulkHousehold Of(string named)
    {
        string home = named.Split(Another)[0];
        return Array.Find(All, h => h.home == home || formerly.TryGetValue(h.home, out var was) && was == home);
    }
}
