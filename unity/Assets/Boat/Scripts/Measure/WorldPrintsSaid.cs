using UnityEngine;

// A built game saying what world it makes (-world-prints <seeds>, 1,2,3,13): each world's prints (WorldPrint), whole and by its parts, a WORLD PRINT line each, every number too when a folder is named for them (-world-prints-trace), worked out before the first scene from nothing kept, and the game ends. tools/measure/land/world-prints.mjs sets two builds' beside each other and beside the kept ones.
public static class WorldPrintsSaid
{
    public const string Flag = "-world-prints", Trace = "-world-prints-trace";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Say()
    {
        if (CommandLine.After(Flag) is not { } seeds) return;
        HomeVillageLaid.Fill();
        string trace = CommandLine.After(Trace);
        foreach (string word in seeds.Split(','))
        {
            int seed = int.Parse(word, System.Globalization.CultureInfo.InvariantCulture);
            var before = IslandWorld.Use(new IslandWorld(IslandWorld.Current.Options));
            foreach (var (name, of) in new (string, System.Func<int, string, PrintSum>)[] { ("sites", WorldPrint.Sites), ("home", WorldPrint.Home), ("village", WorldPrint.Village), ("isle", WorldPrint.Isle), ("city", WorldPrint.City) })
            {
                var sum = of(seed, trace == null ? null : System.IO.Path.Combine(trace, $"{seed}-{name}"));
                foreach (var (part, print) in sum.Parts) Debug.Log($"WORLD PART {seed} {name}, {part}: {print}");
                Debug.Log($"WORLD PRINT {seed} {name}: {sum.Said}");
            }
            IslandWorld.Use(before);
        }
        Debug.Log("WORLD PRINTS said");
        Application.Quit();
    }
}
