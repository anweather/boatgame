using System.Collections.Generic;

// Who and what stands in the cone's landing quarter: every building with its kind, its terrace, its place along it in metres east of the stair, its size, what it is, who lives in it and at what trade, which way its rooms lie, how its front is made, and the one thing in it that is only theirs. The village of trades is the guide's: glass-blowers and potters low where the smoke goes, knappers and sellers at the market, fire-keepers high.
public enum ConeTrade { None, Fisher, NetMaker, Diver, PumiceGatherer, GlassBlower, BeadMaker, Potter, Smith, Knapper, Baker, SulphurSeller, BottleSeller, Innkeeper, BathKeeper, Weaver, GoatLeader, Caller, Dyer, FernCutter, Mason, Elder, Drummer, Healer, LampLighter, MapDrawer, FireKeeper, Merchant, ShipOwner, VaneMaker, SeedKeeper, KiteMaker }

public enum ConeFront { Full, Loggia, Bay, Balcony }

public readonly struct ConeHome
{
    public readonly string kit, name, own;
    public readonly int terrace, people;
    public readonly float s, wide, deep;
    public readonly ConeTrade trade;
    public readonly ConeFront front;
    public readonly bool flipped;

    public ConeHome(string kit, int terrace, float s, float wide, float deep, string name, ConeTrade trade, int people, ConeFront front, bool flipped, string own)
    {
        this.kit = kit;
        this.terrace = terrace;
        this.s = s;
        this.wide = wide;
        this.deep = deep;
        this.name = name;
        this.trade = trade;
        this.people = people;
        this.front = front;
        this.flipped = flipped;
        this.own = own;
    }
}

public static class ConeLandingData
{
    public const string House = "stair house", Hut = "bubble hut", Works = "furnace vault", Kilns = "kiln house", Store = "drying loft", Bath = "spring domes", Temple = "fire temple", Tower = "plume tower";
    public static readonly string[] Kinds = { House, Hut, Works, Kilns, Store, Bath, Temple, Tower };

    const ConeFront Full = ConeFront.Full, Loggia = ConeFront.Loggia, Bay = ConeFront.Bay, Balcony = ConeFront.Balcony;

    public static readonly ConeHome[] All =
    {
        new(Store, 0, -13.5f, 12.5f, 9f, "the fish loft", ConeTrade.Fisher, 0, Full, false, "a tuna as long as a person, hung by its tail"),
        new(Hut, 0, -30.5f, 5.4f, 6.4f, "Sak the tuna fisher's hut", ConeTrade.Fisher, 2, Full, false, "a tuna's jaw over the bed"),
        new(Hut, 0, -37.5f, 5.2f, 6f, "the net-maker's hut", ConeTrade.NetMaker, 1, Full, true, "a net with one blue float for each year of work"),
        new(Hut, 0, -44.5f, 5.4f, 6.4f, "the diver's hut", ConeTrade.Diver, 3, Full, false, "a ship's drowned bell"),
        new(Store, 0, 13.5f, 12.5f, 9f, "the pumice and glass store", ConeTrade.PumiceGatherer, 0, Full, true, "crates of bottles packed in dry fern"),

        new(Hut, 1, -8.8f, 5.6f, 6.4f, "the pumice gatherers' hut", ConeTrade.PumiceGatherer, 3, Full, false, "a pumice boat a child can carry"),
        new(Hut, 1, -15.8f, 5.4f, 6.2f, "the stokers' hut", ConeTrade.Smith, 2, Full, true, "two pairs of scorched boots"),
        new(Hut, 1, -22.8f, 5.4f, 6.4f, "the fern cutter's hut", ConeTrade.FernCutter, 2, Full, false, "a bed of ferns a metre deep"),
        new(House, 1, -32f, 7.4f, 8.5f, "the potters' house", ConeTrade.Potter, 4, Loggia, false, "the first bowl each child made"),
        new(Works, 1, 15f, 15f, 12f, "the great glasshouse", ConeTrade.GlassBlower, 0, Full, false, "a float too large to carry"),
        new(Works, 1, 30.5f, 9.5f, 10.5f, "the forge", ConeTrade.Smith, 0, Full, true, "an anvil that was a bomb from the crater"),
        new(Kilns, 1, 47f, 14f, 9.5f, "the pottery", ConeTrade.Potter, 0, Full, false, "a jar as tall as the potter"),

        new(House, 2, -34f, 8.4f, 9f, "Man's bakery", ConeTrade.Baker, 3, Full, false, "a loaf baked the day the shop opened"),
        new(House, 2, -25f, 7.2f, 9f, "Suho's blade shop", ConeTrade.Knapper, 2, Bay, true, "a blade nobody may touch"),
        new(House, 2, -9.3f, 10.4f, 9f, "the bottle seller's", ConeTrade.BottleSeller, 3, Loggia, false, "a wall of bottles with the sun behind it"),
        new(House, 2, 12.6f, 16.5f, 9f, "Tolik's inn", ConeTrade.Innkeeper, 3, Loggia, false, "a cup from every ship that came back"),
        new(House, 2, 25.8f, 7.2f, 9f, "Kes's sulphur shop", ConeTrade.SulphurSeller, 1, Balcony, true, "a yellow crystal as large as a head"),

        new(Bath, 3, -37f, 25f, 8.5f, "the hot spring", ConeTrade.BathKeeper, 0, Full, false, "a dome pierced with coloured glass"),
        new(House, 3, -14.4f, 6.4f, 8.5f, "the bath keeper's house", ConeTrade.BathKeeper, 2, Bay, false, "forty sponges on a string"),
        new(House, 3, -7.5f, 6.8f, 8.5f, "the weaver's house", ConeTrade.Weaver, 4, Loggia, true, "a hanging of the stair with every lamp on it"),
        new(House, 3, 7.7f, 7.2f, 8.5f, "the glass-blower's house", ConeTrade.GlassBlower, 5, Bay, false, "a glass whale"),
        new(House, 3, 15.4f, 7.2f, 8.5f, "the bead maker's house", ConeTrade.BeadMaker, 2, Balcony, true, "a curtain of ten thousand beads"),
        new(House, 3, 23.4f, 7.4f, 8.5f, "the goat leader's house", ConeTrade.GoatLeader, 3, Loggia, false, "a kid asleep by the stove"),
        new(House, 3, 39f, 7.2f, 8.5f, "the dyer's house", ConeTrade.Dyer, 2, Full, false, "a cloth in every red there is"),

        new(House, 4, -42f, 7.2f, 8.5f, "the mason's house", ConeTrade.Mason, 4, Balcony, false, "a wall that shows every stone on the mountain"),
        new(House, 4, -34f, 7f, 8.5f, "the callers' house", ConeTrade.Caller, 5, Loggia, true, "seven shell horns, small to large"),
        new(House, 4, -25.8f, 7.6f, 8.5f, "the vane maker's house", ConeTrade.VaneMaker, 2, Bay, false, "a vane that turns indoors"),
        new(House, 4, -14.3f, 6.2f, 8.5f, "the drummer's house", ConeTrade.Drummer, 1, Full, true, "a drum made of a lava bubble"),
        new(House, 4, -7.4f, 7f, 8.5f, "the healer's house", ConeTrade.Healer, 2, Loggia, false, "a cupboard of a hundred small bottles"),
        new(House, 4, 23.4f, 7.6f, 8.5f, "the net loft family's house", ConeTrade.Diver, 5, Loggia, true, "a window made from found glass"),
        new(House, 4, 39.6f, 7.4f, 8.5f, "the seed keeper's house", ConeTrade.SeedKeeper, 2, Balcony, false, "a seed from every island"),
        new(House, 4, 48f, 7.2f, 8.5f, "the kite maker's house", ConeTrade.KiteMaker, 3, Bay, true, "a kite like a petrel"),

        new(House, 5, -40.5f, 7.4f, 8.5f, "the old couple's house", ConeTrade.Elder, 2, Loggia, false, "two chairs worn to two shapes"),
        new(House, 5, -32f, 7.6f, 8.5f, "the lamplighter's house", ConeTrade.LampLighter, 3, Bay, true, "one lamp for every step of the stair"),
        new(House, 5, -24.6f, 6f, 8.5f, "the caller's mother's house", ConeTrade.Elder, 1, Full, false, "a chair at the window, turned to the plume"),
        new(House, 5, -14.4f, 6.4f, 8.5f, "the smith's house", ConeTrade.Smith, 4, Balcony, true, "a toy boat that is all iron"),
        new(House, 5, -7.6f, 6.8f, 8.5f, "the map drawer's house", ConeTrade.MapDrawer, 2, Loggia, false, "the mountain, drawn every year"),
        new(House, 5, 7.8f, 7.4f, 8.5f, "the potter's daughter's house", ConeTrade.Potter, 3, Loggia, true, "a stove shaped like the mountain"),
        new(House, 5, 15.6f, 7.2f, 8.5f, "the knapper's house", ConeTrade.Knapper, 4, Bay, false, "a black mirror"),
        new(House, 5, 24f, 7.6f, 8.5f, "the sail maker's house", ConeTrade.Weaver, 3, Loggia, false, "a sail for a boat not built yet"),

        new(House, 6, -28f, 11f, 9.5f, "the ship owner's house", ConeTrade.ShipOwner, 4, Loggia, false, "a model of a ship that did not come back"),
        new(House, 6, -12.4f, 10.4f, 9.5f, "the glass master's house", ConeTrade.GlassBlower, 4, Bay, true, "a lamp that throws the sea on the ceiling"),
        new(House, 6, 11.6f, 9.6f, 9.5f, "the fire-keepers' house", ConeTrade.FireKeeper, 5, Loggia, false, "thirty years of plumes, a drawing a day"),
        new(House, 6, 25.6f, 11f, 9.5f, "the merchant's house", ConeTrade.Merchant, 4, Bay, true, "scales that weigh a feather"),

        new(Temple, 7, 0f, 36f, 36f, "the fire temple", ConeTrade.FireKeeper, 0, Full, false, "the fire"),
        new(Tower, 7, 17.5f, 5.6f, 5.6f, "the plume tower", ConeTrade.FireKeeper, 0, Full, false, "the day's reading, chalked on black stone"),
    };

    public static IEnumerable<int> Homes
    {
        get
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].people > 0) yield return i;
        }
    }
}
