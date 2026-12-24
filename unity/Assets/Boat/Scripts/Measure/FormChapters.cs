using System.Collections.Generic;

// The chapters a recording of the shaders' forms is kept in (FormsRecorded), in the order the game makes them ready (WarmAhead): home first, then what is seen from far off within ten minutes of a new game, then what is met later. Each names the bench's views it is recorded in (BenchViews); a great city's are its kilometres and hours.
public static class FormChapters
{
    public const string Played = "played";
    public const int PlayedAt = 90;

    public static readonly FormChapter[] All =
    {
        new FormChapter("home", new[] { "wreck-beach", "surf", "aboard-fair", "fair-sea", "island", "island-ashore", "home-noon", "dock-noon", "beach-walk", "beach-down", "gathering-noon", "village-weather", "under-way" }),
        new FormChapter("far", new[] { "city-15km-h12", "city-8km-h12", "city-5km-h15.5", "forest-sea", "sea-from-250", "storm-far", "glass" }),
        new FormChapter("dusk", new[] { "sunset", "gathering-dusk", "nest-sunset", "city-8km-h18.3" }),
        new FormChapter("storm", new[] { "deck", "storm-near", "great-storm", "hurricane", "the-storm", "cliff-storm", "fog-sea", "fog-island" }),
        new FormChapter("night", new[] { "village-night", "dock-night", "torch-night", "midnight-sea", "glass-night", "fog-night", "city-8km-h22" }),
        new FormChapter("near-village", new[] { "near-isle", "near-isle-ashore" }),
        new FormChapter("city", new[] { "city-2.4km-h12", "city-1km-h12", "city-0.4km-h12", "city-1km-h18.3", "city-1km-h22" }),
        new FormChapter("under", new[] { "reef-under", "looking-down" }),
        new FormChapter("places", new[] { "forest-under", "falls-pool", "falls-sea", "shrine", "ridge-flank", "cliff-foot", "gorge-pool", "door-bay", "door-arch", "ice-wall", "ice-close", "valley-meadow", "valley-fire" }),
        new FormChapter("ship-and-spells", new[] { "ship-wheel", "ship-side", "ship-fire", "castles", "cast-meteor", "cast-wave", "cast-bolt", "cast-berg" }),
    };

    public static int Of(string view)
    {
        for (int i = 0; i < All.Length; i++)
            for (int k = 0; k < All[i].views.Length; k++)
                if (All[i].views[k] == view) return i;
        return -1;
    }

    public static List<string> Views()
    {
        var all = new List<string>();
        for (int i = 0; i < All.Length; i++)
            for (int k = 0; k < All[i].views.Length; k++) all.Add(All[i].views[k]);
        return all;
    }

    public static string FileOf(int chapter) => chapter < 0 ? PlayedAt + "-" + Played : (chapter < 9 ? "0" : "") + (chapter + 1) + "-" + All[chapter].name;
}

public sealed class FormChapter
{
    public readonly string name;
    public readonly string[] views;

    public FormChapter(string name, string[] views)
    {
        this.name = name;
        this.views = views;
    }
}
