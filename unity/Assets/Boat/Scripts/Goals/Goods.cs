using System.Collections.Generic;

// The goods there are (D25): what each is worth in coins where it is common, its weight, whether it spoils and in how many game hours (a fish rots in a day unless salted, and the village salts it), and whether it is a fish, a beast's or a thing raised from the bottom. A good not listed is worth its default; a biome's goods (Biomes) name what an island has; a food is what a settlement's people eat (K22), and its fish are food there too.
public sealed class GoodKind
{
    public string id;
    public int value = 4;
    public float kg = 1f, spoilsAfterHours;
    public bool fish, beast, raised, food;
}

public static class Goods
{
    public const int Default = 4;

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
        new GoodKind { id = "glow moss", value = 8, kg = 0.5f, spoilsAfterHours = 72f },
        new GoodKind { id = "lantern cap", value = 9, kg = 1f, spoilsAfterHours = 48f },
        new GoodKind { id = "guano", value = 2, kg = 20f },
        new GoodKind { id = "walrus ivory", value = 35, kg = 4f, beast = true },
        new GoodKind { id = "deer hide", value = 10, kg = 6f, beast = true },
        new GoodKind { id = "goat hide", value = 6, kg = 4f, beast = true },
        new GoodKind { id = "seal oil", value = 14, kg = 8f, beast = true },
        new GoodKind { id = "parrotfish", value = 3, kg = 2f, spoilsAfterHours = 24f, fish = true },
        new GoodKind { id = "reef snapper", value = 4, kg = 3f, spoilsAfterHours = 24f, fish = true },
        new GoodKind { id = "tuna", value = 12, kg = 20f, spoilsAfterHours = 24f, fish = true },
        new GoodKind { id = "cod", value = 6, kg = 6f, spoilsAfterHours = 24f, fish = true },
        new GoodKind { id = "salted fish", value = 9, kg = 3f, food = true },
        new GoodKind { id = "sailcloth", value = 16, kg = 4f },
        new GoodKind { id = "grain", kg = 5f, food = true },
        new GoodKind { id = "cheese", kg = 2f, food = true },
        new GoodKind { id = "honey", kg = 1f, food = true },
        new GoodKind { id = "seabird egg", kg = 0.1f, food = true },
        new GoodKind { id = "puffin egg", kg = 0.1f, food = true },
        new GoodKind { id = "mud crab", kg = 1f, food = true, spoilsAfterHours = 24f },
        new GoodKind { id = "samphire", kg = 0.5f, food = true, spoilsAfterHours = 48f },
        new GoodKind { id = "spore flour", kg = 2f, food = true },
        new GoodKind { id = "brine shrimp", kg = 0.5f, food = true, spoilsAfterHours = 24f },
        new GoodKind { id = "bronze bell", value = 80, kg = 30f, raised = true },
        new GoodKind { id = "old anchor", value = 25, kg = 40f, raised = true },
        new GoodKind { id = "giant clam", value = 18, kg = 15f, raised = true },
        new GoodKind { id = "parcel", value = 0, kg = 5f },
        new GoodKind { id = "passenger", value = 0, kg = 70f },
        new GoodKind { id = "fresh water", value = 1, kg = 10f },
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

    public static bool Spoiled(string id, double gotAt, double now) => Of(id).spoilsAfterHours > 0f && (now - gotAt) / 3600.0 > Of(id).spoilsAfterHours;
}
