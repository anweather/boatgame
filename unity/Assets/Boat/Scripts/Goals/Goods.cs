using System.Collections.Generic;

// The goods there are (D25): what each is worth in coins where it is common, its weight, whether it spoils and in how many minutes of play (K17: a fresh fish keeps GameDay.FreshFishMinutes, about an hour and a half, unless salted, and the village salts it), and whether it is a fish, a beast's or a thing raised from the bottom. A good not listed is worth its default; a biome's goods (Biomes) name what an island has; a food is what a settlement's people eat (K22), and its fish are food there too. A stock of what spoils, counted by the game's day, loses each day the share a day is of its keeping (LeftAfterADay).
public sealed class GoodKind
{
    public string id;
    public int value = 4;
    public float kg = 1f, spoilsAfterMinutes;
    public bool fish, beast, raised, food;
}

public static class Goods
{
    public const int Default = 4;
    public const float FreshFishMinutes = GameDay.FreshFishMinutes;

    static readonly GoodKind[] Listed =
    {
        new GoodKind { id = "flax", value = 3, kg = 8f },
        new GoodKind { id = "coconut", value = 1, kg = 1.5f, food = true },
        new GoodKind { id = "timber", value = 12, kg = 60f },
        new GoodKind { id = "resin", value = 6, kg = 2f },
        new GoodKind { id = "salt", value = 5, kg = 5f },
        new GoodKind { id = "pearl", value = 40, kg = 0.01f },
        new GoodKind { id = "ambergris", value = 120, kg = 2f },
        new GoodKind { id = "amethyst", value = 30, kg = 0.5f },
        new GoodKind { id = "lens", value = 60, kg = 0.2f },
        new GoodKind { id = "lodestone", value = 45, kg = 3f },
        new GoodKind { id = "glow moss", value = 8, kg = 0.5f, spoilsAfterMinutes = 270f },
        new GoodKind { id = "lantern cap", value = 9, kg = 1f, spoilsAfterMinutes = 180f },
        new GoodKind { id = "guano", value = 2, kg = 20f },
        new GoodKind { id = "walrus ivory", value = 35, kg = 4f, beast = true },
        new GoodKind { id = "deer hide", value = 10, kg = 6f, beast = true },
        new GoodKind { id = "goat hide", value = 6, kg = 4f, beast = true },
        new GoodKind { id = "seal oil", value = 14, kg = 8f, beast = true },
        new GoodKind { id = "whale oil", value = 12, kg = 8f },
        new GoodKind { id = "giant's scale", value = 10, kg = 3f },
        new GoodKind { id = "barnacle pearl", value = 25, kg = 0.02f },
        new GoodKind { id = "fish", value = 4, kg = 1.3f, spoilsAfterMinutes = FreshFishMinutes, fish = true },
        new GoodKind { id = "parrotfish", value = 3, kg = 2f, spoilsAfterMinutes = FreshFishMinutes, fish = true },
        new GoodKind { id = "reef snapper", value = 4, kg = 3f, spoilsAfterMinutes = FreshFishMinutes, fish = true },
        new GoodKind { id = "tuna", value = 12, kg = 20f, spoilsAfterMinutes = FreshFishMinutes, fish = true },
        new GoodKind { id = "cod", value = 6, kg = 6f, spoilsAfterMinutes = FreshFishMinutes, fish = true },
        new GoodKind { id = "salted fish", value = 9, kg = 3f, food = true },
        new GoodKind { id = "sailcloth", value = 16, kg = 4f },
        new GoodKind { id = "grain", kg = 5f, food = true },
        new GoodKind { id = "cheese", kg = 2f, food = true },
        new GoodKind { id = "honey", kg = 1f, food = true },
        new GoodKind { id = "bread", value = 2, kg = 0.8f, food = true },
        new GoodKind { id = "fruit", value = 1, kg = 0.5f, food = true },
        new GoodKind { id = "cup", value = 2, kg = 0.3f },
        new GoodKind { id = "lamp", value = 7, kg = 1f },
        new GoodKind { id = "net float", value = 3, kg = 0.5f },
        new GoodKind { id = "basket", value = 3, kg = 0.8f },
        new GoodKind { id = "rope", value = 6, kg = 3f },
        new GoodKind { id = "seabird egg", kg = 0.1f, food = true },
        new GoodKind { id = "puffin egg", kg = 0.1f, food = true },
        new GoodKind { id = "mud crab", kg = 1f, food = true, spoilsAfterMinutes = FreshFishMinutes },
        new GoodKind { id = "samphire", kg = 0.5f, food = true, spoilsAfterMinutes = 180f },
        new GoodKind { id = "spore flour", kg = 2f, food = true },
        new GoodKind { id = "brine shrimp", kg = 0.5f, food = true, spoilsAfterMinutes = FreshFishMinutes },
        new GoodKind { id = "bronze bell", value = 80, kg = 30f, raised = true },
        new GoodKind { id = "old anchor", value = 25, kg = 40f, raised = true },
        new GoodKind { id = "giant clam", value = 18, kg = 15f, raised = true },
        new GoodKind { id = "parcel", value = 0, kg = 5f },
        new GoodKind { id = MarketRun.Load, value = 0, kg = 0f },
        new GoodKind { id = "passenger", value = 0, kg = 70f },
        new GoodKind { id = "fresh water", value = 1, kg = 10f },
        new GoodKind { id = "spiced cider", value = 10, kg = 4f },
        new GoodKind { id = "felted wool", value = 12, kg = 2f },
        new GoodKind { id = "carved horn", value = 16, kg = 1f },
        new GoodKind { id = "black honey", value = 11, kg = 1f },
        new GoodKind { id = "dyed cord", value = 9, kg = 1f },
        new GoodKind { id = IceTrade.Good, value = 2, kg = 20f, spoilsAfterMinutes = IceTrade.IceHouseMinutes },
        new GoodKind { id = IceTrade.Straw, value = 1, kg = IceStack.BaleMass },
        new GoodKind { id = IceTrade.Sawdust, value = 1, kg = IceStack.SackMass },
    };

    static Dictionary<string, GoodKind> byId;

    public static GoodKind Of(string id)
    {
        if (byId == null)
        {
            byId = new Dictionary<string, GoodKind>(System.StringComparer.Ordinal);
            foreach (var g in Listed) byId[g.id] = g;
        }
        return byId.TryGetValue(id, out var k) ? k : new GoodKind { id = id, value = Default };
    }

    public static int Value(string id) => Of(id).value;

    public static bool Food(string id) => Of(id).food || Of(id).fish;

    public static bool Spoils(string id) => Of(id).spoilsAfterMinutes > 0f;

    public static double KeepsSeconds(string id, double otherwise) => Spoils(id) ? Of(id).spoilsAfterMinutes * 60.0 : otherwise;

    public static bool Spoiled(string id, double gotAt, double now) => Spoils(id) && (now - gotAt) / 60.0 > Of(id).spoilsAfterMinutes;

    public static float KeepsMinutes(string id, bool fish) => Spoils(id) ? Of(id).spoilsAfterMinutes : fish ? FreshFishMinutes : 0f;

    public static int LeftAfterADay(int count, float keepsMinutes)
    {
        if (count <= 0 || keepsMinutes <= 0f) return count;
        int lost = (int)System.Math.Ceiling(count * (double)GameDay.Minutes / keepsMinutes);
        return System.Math.Max(0, count - lost);
    }
}
