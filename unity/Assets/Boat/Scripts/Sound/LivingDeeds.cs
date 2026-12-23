using System.Collections.Generic;

// What each deed and each thing of a lived-in place sounds like (-ears), as plain data: the clip, how often a stroke falls and how unevenly, the bouts and rests hands truly work in, how far off it is heard, how loud, and at which hours; a row for one town is that town's alone, and no two towns have the same three.
public sealed class LivingRow
{
    public string town, on, clip;
    public float every = 1f, loose = 0.3f, works, rests, near = 1.5f, far = 40f, loud = 0.5f, high = 1f, spread = 0.05f, wet = 1f, phase = -1f;
    public float[] hours;
    public bool thing, own;

    public bool Heard(float hour) => Share(hour) > 0f;

    public float Share(float hour)
    {
        if (hours == null) return 1f;
        for (int i = 0; i + 1 < hours.Length; i += 2)
        {
            float from = hours[i], to = hours[i + 1], h = hour;
            if (to < from && h < to) h += 24f;
            if (to < from) to += 24f;
            if (h >= from && h < to) return 1f;
        }
        return 0f;
    }
}

public static class LivingDeeds
{
    public const string Any = null;

    static LivingRow Hand(string deed, string clip, float every, float works, float rests, float loud, float far, float loose = 0.12f, float high = 1f, float spread = 0.05f) =>
        new() { on = deed, clip = clip, every = every, works = works, rests = rests, loud = loud, far = far, loose = loose, high = high, spread = spread };

    static LivingRow Thing(string town, string what, string clip, float every, float loud, float near, float far, float[] hours = null, float works = 0f, float rests = 0f, float loose = 0.8f, float wet = 1f, bool own = false, float high = 1f) =>
        new() { town = town, on = what, clip = clip, every = every, loud = loud, near = near, far = far, hours = hours, works = works, rests = rests, loose = loose, wet = wet, thing = true, own = own, high = high };

    static LivingRow Trade(string town, string trade, string clip, float every, float works, float rests, float loud, float far, float loose = 0.12f, bool own = true) =>
        new() { town = town, on = trade, clip = clip, every = every, works = works, rests = rests, loud = loud, far = far, loose = loose, own = own };

    public static readonly LivingRow[] Hands =
    {
        Hand("hammering", "mallet", 0.82f, 9f, 13f, 0.8f, 70f, 0.1f),
        Hand("scraping a hull", "scrape", 2.6f, 16f, 9f, 0.42f, 30f, 0.2f),
        Hand("whittling", "whittle", 2.9f, 12f, 8f, 0.2f, 12f, 0.35f),
        Hand("weaving at the loom", "loom", 3.4f, 24f, 11f, 0.4f, 26f, 0.12f),
        Hand("weaving", "loom", 3.4f, 24f, 11f, 0.4f, 26f, 0.12f),
        Hand("grating a nut", "grate", 2.4f, 14f, 9f, 0.32f, 20f, 0.2f),
        Hand("digging", "dig", 3.1f, 15f, 14f, 0.42f, 26f, 0.25f),
        Hand("sweeping", "sweep", 2.7f, 20f, 10f, 0.32f, 22f, 0.15f),
        Hand("mending a net", "shells", 6.5f, 0f, 0f, 0.2f, 13f, 0.7f),
        Hand("plaiting a basket", "plait", 3.3f, 18f, 7f, 0.22f, 12f, 0.4f),
        Hand("picking fruit", "plait", 7f, 0f, 0f, 0.26f, 18f, 0.7f, 1.2f),
        Hand("hanging mats", "plait", 4.2f, 0f, 0f, 0.3f, 16f, 0.6f, 0.86f),
        Hand("twisting cord", "plait", 4.4f, 16f, 8f, 0.18f, 10f, 0.4f, 1.15f),
        Hand("baking", "dough", 3.1f, 18f, 12f, 0.36f, 26f, 0.2f),
        Hand("stirring a pot", "ladle", 3.6f, 14f, 12f, 0.32f, 18f, 0.3f),
        Hand("filling a gourd", "pour", 5.2f, 0f, 0f, 0.36f, 20f, 0.3f),
        Hand("turning fish", "fish", 5.8f, 0f, 0f, 0.26f, 15f, 0.6f),
        Hand("hanging fish", "fish", 6.4f, 0f, 0f, 0.24f, 15f, 0.6f, 0.9f),
        Hand("eating", "cups", 11f, 0f, 0f, 0.2f, 13f, 0.9f),
        Hand("drinking", "cups", 13f, 0f, 0f, 0.2f, 13f, 0.9f, 1.08f),
        Hand("hopping", "childrun", 3.2f, 8f, 5f, 0.3f, 22f, 0.4f),
        Hand("chasing", "childrun", 2.9f, 11f, 6f, 0.34f, 26f, 0.3f),
        Hand("clapping", "clap", 2.6f, 5f, 11f, 0.2f, 26f, 0.05f),
        Hand("playing", "children", 9f, 0f, 0f, 0.42f, 60f, 0.9f),
        Hand("playing with a canoe", "laughc", 31f, 0f, 0f, 0.26f, 26f, 0.9f),
        Hand("on a swing", "laughc", 17f, 0f, 0f, 0.34f, 32f, 0.9f),
        Hand("cheering", "laughs", 9f, 0f, 0f, 0.4f, 40f, 0.8f),
        Hand("holding a child", "baby", 29f, 0f, 0f, 0.26f, 20f, 0.9f),
        Hand("feeding a child", "baby", 21f, 0f, 0f, 0.24f, 18f, 0.9f),
        Hand("dozing", "snore", 4.6f, 40f, 30f, 0.16f, 9f, 0.08f),
        Hand("asleep", "snore", 4.6f, 60f, 45f, 0.2f, 11f, 0.08f),
    };

    static readonly float[] Day = { 6.5f, 18f }, Works = { 7f, 11.5f, 14.5f, 17.5f }, Dusk = { 17f, 20.4f }, Night = { 19.2f, 5.2f }, Late = { 21f, 5.5f };

    public static readonly LivingRow[] Things =
    {
        Thing(Any, "pot", "simmer", 5.6f, 0.2f, 1.2f, 14f, new[] { 16.6f, 19.6f }, loose: 0.1f),
        Thing(Any, "pot", "lid", 31f, 0.36f, 1.4f, 26f, new[] { 16.8f, 20.2f }),
        Thing(Any, "pot", "chop", 4.4f, 0.34f, 1.4f, 26f, new[] { 16.2f, 18.1f }, 13f, 21f, 0.15f),
        Thing(Any, "yard", "mallet", 0.8f, 0.8f, 1.6f, 95f, new[] { 7.1f, 11.4f, 14.6f, 17.45f }, 8f, 12f, 0.1f),
        Thing(Any, "yard", "saw", 2.7f, 0.42f, 1.6f, 60f, new[] { 8f, 11f, 15f, 16.6f }, 14f, 47f, 0.1f),
        Thing(Any, "home", "cough", 210f, 0.3f, 1.4f, 24f, new[] { 20.5f, 7f }),
        Thing(Any, "home", "snore", 4.8f, 0.42f, 1.6f, 24f, new[] { 21.7f, 5f }, 55f, 110f, 0.07f),
        Thing(Any, "home", "baby", 380f, 0.32f, 1.6f, 38f, new[] { 19f, 6.8f }),
        Thing(Any, "home", "laughs", 170f, 0.5f, 2f, 52f, new[] { 17.6f, 21.6f }),
        Thing(Any, "home", "lid", 120f, 0.42f, 1.6f, 34f, new[] { 16.6f, 20.4f }),
        Thing(Any, "home", "sweep", 2.8f, 0.3f, 1.5f, 24f, new[] { 6.2f, 7.4f }, 17f, 60f, 0.15f),
        Thing(Any, "home", "pound", 1.5f, 0.42f, 2f, 48f, new[] { 6f, 7.2f, 16f, 17.6f }, 14f, 90f, 0.07f),
        Thing(Any, "market", "cups", 6f, 0.3f, 1.8f, 28f, Day),
        Thing(Any, "market", "laughs", 34f, 0.4f, 2f, 55f, new[] { 8f, 12.5f, 17.5f, 21f }),
        Thing(Any, "market", "pour", 23f, 0.34f, 1.6f, 26f, Day),
        Thing(Any, "inn", "cups", 5f, 0.36f, 1.8f, 30f, new[] { 17.5f, 23f }),
        Thing(Any, "inn", "laughs", 21f, 0.44f, 2f, 55f, new[] { 18f, 23f }),
        Thing(Any, "well", "pour", 16f, 0.42f, 1.7f, 34f, new[] { 6f, 11f, 16f, 19f }),
        Thing(Any, "bakery", "dough", 3.1f, 0.42f, 1.6f, 28f, new[] { 4f, 9f }, 20f, 12f, 0.2f),

        Thing("bone", "try-works", "bone-try", 6.5f, 0.6f, 3f, 110f, new[] { 7f, 18f }, loose: 0.05f, own: true),
        Thing("bone", "home", "bone-baleen", 47f, 0.34f, 2f, 40f, own: true),
        Thing("cap", "home", "cap-drip", 19f, 0.34f, 2f, 38f, own: true),
        Thing("cone", "market", "cone-knap", 2.1f, 0.5f, 2f, 85f, new[] { 7f, 11.8f, 14.8f, 18f }, 15f, 10f, 0.5f, own: true),
        Thing("giant", "home", "giant-rope", 41f, 0.42f, 2.2f, 48f, own: true),
        Thing("hulks", "home", "hulks-hull", 33f, 0.46f, 2.6f, 55f, own: true),
        Thing("stilt", "home", "stilt-knock", 27f, 0.4f, 2.2f, 48f, own: true),
        Thing("rookery", "home", "rookery-birds", 60f, 0.4f, 6f, 60f, new[] { 4.5f, 20.2f }, own: true),
        Thing("salt", "home", "salt-crust", 71f, 0.34f, 1.8f, 34f, new[] { 5f, 21.5f }, own: true),
        Thing("bone", "great", "bone-baleen", 8f, 0.5f, 3f, 130f, null, own: true),
        Trade("bone", "comb carver", "bone-rasp", 3f, 15f, 9f, 0.42f, 38f),
        Trade("bone", "baleen weaver", "bone-baleen", 5f, 0f, 0f, 0.36f, 34f, 0.6f),
        Thing("cap", "spore mill", "cap-quern", 5.6f, 0.6f, 2.2f, 120f, Works, loose: 0.02f, own: true),
        Thing("cap", "well", "cap-drip", 3.7f, 0.5f, 1.6f, 60f, null, loose: 0.7f, own: true),
        Thing("cap", "bridge", "cap-boards", 13f, 0.42f, 3f, 70f, new[] { 6f, 22f }, own: true),
        Trade("cap", "spore miller", "cap-quern", 5.6f, 0f, 0f, 0.36f, 40f, 0.02f),
        Thing("chalk", "field", "chalk-sheep", 9f, 0.44f, 8f, 260f, new[] { 5.5f, 20f }, own: true),
        Thing("chalk", "great", "chalk-bell", 5f, 0.7f, 12f, 520f, new[] { 9.5f, 9.8f, 11.9f, 12.1f }, loose: 0.03f, own: true),
        Thing("chalk", "windmill", "chalk-mill", 7f, 0.44f, 5f, 130f, null, loose: 0.1f, own: true),
        Trade("chalk", "shepherd", "chalk-sheep", 12f, 0f, 0f, 0.4f, 160f, 0.8f),
        Trade("cone", "knapper", "cone-knap", 1.7f, 13f, 8f, 0.5f, 60f, 0.4f),
        Thing("cone", "forge", "cone-forge", 2.6f, 0.7f, 3f, 240f, new[] { 6.5f, 12f }, 14f, 26f, 0.05f, own: true),
        Thing("cone", "bath house", "cone-steam", 9f, 0.5f, 3f, 110f, null, own: true),
        Thing("giant", "quay", "giant-rope", 7f, 0.6f, 3f, 150f, null, loose: 0.5f, own: true),
        Thing("giant", "great", "giant-breath", 14f, 0.42f, 10f, 220f, null, loose: 0.04f, own: true),
        Trade("giant", "scale-gatherer", "giant-scales", 5f, 0f, 0f, 0.42f, 48f, 0.6f),
        Trade("giant", "goatherd", "goats", 11f, 0f, 0f, 0.42f, 110f, 0.8f, false),
        Thing("hulks", "great", "hulks-hull", 6.5f, 0.65f, 5f, 160f, null, loose: 0.6f, own: true),
        Thing("hulks", "quay", "hulks-pump", 7f, 0.5f, 2.5f, 80f, new[] { 5f, 21f }, 26f, 30f, 0.03f, own: true),
        Trade("hulks", "pump hand", "hulks-pump", 7f, 26f, 30f, 0.46f, 70f, 0.03f),
        Trade("hulks", "hull-warper", "hulks-caulk", 0.9f, 9f, 11f, 0.6f, 100f, 0.12f),
        Trade("hulks", "lasher", "hulks-caulk", 1.1f, 7f, 15f, 0.5f, 80f, 0.15f),
        Thing("rookery", "face", "rookery-birds", 10f, 0.6f, 25f, 420f, new[] { 4.5f, 20.2f }, loose: 0.05f, own: true),
        Thing("rookery", "lift", "rookery-windlass", 6f, 0.5f, 2.5f, 80f, new[] { 5.5f, 19.5f }, 20f, 34f, 0.05f, own: true),
        Trade("rookery", "lift-keeper", "rookery-windlass", 6f, 20f, 34f, 0.5f, 80f, 0.05f),
        Trade("rookery", "turf-cutter", "rookery-turf", 3.4f, 14f, 10f, 0.42f, 44f, 0.2f),
        Thing("salt", "well", "salt-sweep", 8f, 0.46f, 2f, 70f, new[] { 4.5f, 10f, 16f, 19.5f }, loose: 0.4f, own: true),
        Trade("salt", "pan-raker", "salt-rake", 2.5f, 17f, 8f, 0.42f, 50f, 0.12f),
        Trade("salt", "crust-cutter", "salt-crust", 2.2f, 14f, 9f, 0.46f, 46f, 0.2f),
        Trade("salt", "water carrier", "salt-crust", 2.8f, 0f, 0f, 0.36f, 30f, 0.1f),
        Thing("stilt", "quay", "stilt-knock", 4.6f, 0.5f, 2.5f, 80f, null, loose: 0.8f, own: true),
        Trade("stilt", "bark-beater", "stilt-beat", 1.25f, 12f, 9f, 0.56f, 90f, 0.06f),
        Trade("stilt", "pot hauler", "stilt-pot", 9f, 0f, 0f, 0.42f, 44f, 0.5f),
        Trade("stilt", "crab-picker", "stilt-pot", 12f, 0f, 0f, 0.36f, 36f, 0.6f),
    };

    public static readonly (string word, string deed)[] Like =
    {
        ("canoe builder", "hammering"), ("canoe-builder", "hammering"), ("shipwright", "hammering"), ("framer", "hammering"), ("rib-stander", "hammering"), ("hull-binder", "hammering"), ("stilt driver", "hammering"), ("boat-lowerer", "scraping a hull"),
        ("band loom", "weaving"), ("treenails", "hammering"), ("smith", "hammering"), ("wreck-picker", "hammering"), ("knapper", "whittling"), ("bone carver", "whittling"), ("pumice cutter", "scraping a hull"), ("tar-watch", "stirring a pot"), ("try-boiler", "stirring a pot"), ("glassmaker", "stirring a pot"),
        ("baker", "baking"), ("bakery", "baking"), ("fishmonger", "turning fish"), ("salted fish", "turning fish"), ("pearl-picker", "mending a net"), ("pot-setter", "plaiting a basket"), ("wool grader", "hanging mats"), ("baleen maker", "plaiting a basket"), ("guano digger", "digging"), ("spore farmer", "digging"), ("boatwright", "hammering"),
        ("weaver", "weaving"), ("rope maker", "twisting cord"), ("net-knotter", "mending a net"), ("net-keeper", "mending a net"), ("netter", "mending a net"), ("pool-netter", "mending a net"), ("sailcloth patcher", "hanging mats"), ("girth-keeper", "twisting cord"), ("bridge-binder", "twisting cord"),
        ("cook", "stirring a pot"), ("galley cook", "stirring a pot"), ("tryer", "stirring a pot"), ("curer", "turning fish"), ("smoker", "turning fish"), ("salter", "turning fish"), ("fisher", "mending a net"), ("grower", "digging"), ("ash gardener", "digging"), ("weed grower", "digging"), ("deck gardener", "digging"), ("date grower", "digging"),
        ("kelp grower", "hanging mats"), ("moss scraper", "scraping a hull"), ("tanner", "scraping a hull"), ("dyer", "stirring a pot"), ("down-sorter", "plaiting a basket"), ("mat", "plaiting a basket"), ("basket", "plaiting a basket"), ("net", "mending a net"), ("cup", "drinking"),
    };

    static readonly Dictionary<string, LivingRow[]> rows = new();

    public static string DeedOf(string word)
    {
        foreach (var (w, deed) in Like)
            if (w == word) return deed;
        return word;
    }

    public static IReadOnlyList<LivingRow> RowsOf(string town, string deed, bool thing)
    {
        string key = town + (thing ? "|" : ":") + deed;
        lock (rows)
        {
            if (rows.TryGetValue(key, out var had)) return had;
            var found = new List<LivingRow>();
            foreach (var r in Things)
                if (r.thing == thing && r.on == deed && (r.town == null || r.town == town)) found.Add(r);
            if (!thing && found.Count == 0)
                foreach (var r in Hands)
                    if (r.on == DeedOf(deed)) found.Add(r);
            return rows[key] = found.ToArray();
        }
    }

    public static IEnumerable<string> OwnOf(string town)
    {
        var all = new List<string>();
        foreach (var r in Things)
            if (r.town == town && r.own && !all.Contains(r.clip)) all.Add(r.clip);
        return all;
    }
}
