using System.Collections.Generic;

// What the animals people keep are heard in (#99), as plain data: each voice's file and how many takes it has in Resources/BeastSound (cut by tools/sound/beasts.py from free recordings) and which take the next one is, never the same twice running. A sound with no recording here is made (YardRecipes).
public sealed class BeastTake
{
    public string name, file;
    public int takes;
}

public static class BeastTakes
{
    public const string Folder = "BeastSound/", Group = "Animals";

    static BeastTake Of(string name, string file, int takes) => new() { name = name, file = file, takes = takes };

    public static readonly BeastTake[] All =
    {
        Of("Dog: bark", "dog-bark", 3),
        Of("Dog: shake", "dog-shake", 2),
        Of("Hen: talk", "hen-talk", 5),
        Of("Hen: squawk", "hen-squawk", 2),
        Of("Cock: crow", "cock-crow", 3),
        Of("Goat: bleat", "goat-bleat", 3),
        Of("Pig: grunt", "pig-grunt", 5),
        Of("Cat: mew", "cat-mew", 2),
    };

    static readonly Dictionary<string, BeastTake> byName = ByName();

    static Dictionary<string, BeastTake> ByName()
    {
        var all = new Dictionary<string, BeastTake>();
        foreach (var t in All) all[t.name] = t;
        return all;
    }

    public static BeastTake Find(string name) => byName.TryGetValue(name, out var t) ? t : null;

    public static string FileOf(BeastTake t, int take) => t.file + "-" + take;

    public static int TakeOf(BeastTake t, int count) => t.takes < 2 ? 0 : t.takes == 2 ? count % 2 : (count + count / t.takes) % t.takes;
}
