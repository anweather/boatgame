using System.Collections.Generic;

// The chapters a recording of the shaders' forms is kept in (FormsRecorded), in the order the game makes them ready (WarmAhead): home first (its views, then a walk played by a script, then home in every weather), then what is seen from far off within ten minutes of a new game, then what is met later, each great city of the world stood in among it (played by a script too, CitiesTried). Each names the bench's views it is recorded in (BenchViews); a great city's are its kilometres and hours, and one in another weather is the view, @, the weather's word (WeathersNamed) and the hour.
public static class FormChapters
{
    public const string Played = "played", Walk = "walk", Weather = "weather", Cities = "cities";
    public const int PlayedAt = 90;

    public static readonly FormChapter[] All =
    {
        new FormChapter("home", new[] { "wreck-beach", "surf", "aboard-fair", "fair-sea", "island", "island-ashore", "home-noon", "dock-noon", "beach-walk", "beach-down", "gathering-noon", "village-weather", "under-way" }),
        new FormChapter(Walk, new string[0]),
        new FormChapter(Weather, new[]
        {
            "dock-noon@fair-h6.5", "dock-noon@wind-h6.5", "dock-noon@rain-h6.5", "dock-noon@storm-h6.5", "dock-noon@seen-h6.5", "dock-noon@fog-h6.5",
            "dock-noon@still-h12", "dock-noon@wind-h12", "dock-noon@rain-h12", "dock-noon@storm-h12", "dock-noon@seen-h12", "dock-noon@fog-h12",
            "dock-noon@fair-h18.1", "dock-noon@wind-h18.1", "dock-noon@rain-h18.1", "dock-noon@storm-h18.1", "dock-noon@seen-h18.1",
            "dock-noon@fair-h21", "dock-noon@wind-h21", "dock-noon@rain-h21", "dock-noon@storm-h21", "dock-noon@seen-h21", "dock-noon@fog-h21",
            "wreck-beach@wind-h12", "wreck-beach@rain-h12", "wreck-beach@storm-h12", "wreck-beach@wind-h18.1", "wreck-beach@storm-h21",
            "aboard-fair@still-h12", "aboard-fair@wind-h12", "aboard-fair@rain-h12", "aboard-fair@storm-h12", "aboard-fair@fair-h18.1", "aboard-fair@wind-h21", "aboard-fair@storm-h21",
        }),
        new FormChapter("far", new[] { "city-15km-h12", "city-8km-h12", "city-5km-h15.5", "forest-sea", "sea-from-250", "storm-far", "glass" }),
        new FormChapter("dusk", new[] { "sunset", "gathering-dusk", "nest-sunset", "city-8km-h18.3" }),
        new FormChapter("storm", new[] { "deck", "storm-near", "great-storm", "hurricane", "the-storm", "cliff-storm", "fog-sea", "fog-island" }),
        new FormChapter("night", new[] { "village-night", "dock-night", "torch-night", "midnight-sea", "glass-night", "fog-night", "city-8km-h22" }),
        new FormChapter("near-village", new[] { "near-isle", "near-isle-ashore" }),
        new FormChapter("city", new[] { "city-2.4km-h12", "city-1km-h12", "city-0.4km-h12", "city-1km-h18.3", "city-1km-h22" }),
        new FormChapter(Cities, new string[0]),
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

    public static int Named(string chapter)
    {
        for (int i = 0; i < All.Length; i++)
            if (All[i].name == chapter) return i;
        return -1;
    }

    public static bool InWeather(string view, out string place, out string weather, out float hour)
    {
        place = weather = null;
        hour = 0f;
        int at = view.IndexOf('@');
        if (at < 0) return false;
        int h = view.IndexOf('-', at);
        if (h < 0) return false;
        place = view.Substring(0, at);
        weather = view.Substring(at + 1, h - at - 1);
        return float.TryParse(view.Substring(h + 2), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out hour);
    }

    public static List<string> Views(string only = null)
    {
        var all = new List<string>();
        for (int i = 0; i < All.Length; i++)
            if (only == null || ("," + only + ",").Contains("," + All[i].name + ","))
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
