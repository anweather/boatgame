using System;
using System.Collections.Generic;

// The sign each kind of shore gives a crew at sea, as somebody may promise it (Talk's Tales) and as it is drawn (Boat.Crossing): what it looks like, the hours it shows, how many kilometres off it is seen, and the words for it. A kind's signs are its biome's own (Biome.signs); a smell or a taste in the water has no row, for nobody may promise what cannot be seen. After them stands what the land itself looks like from the deck, which every shore has by day. Promised gives the first that shows both at the hour it is told and at some hour of the way a crew leaving now has it in sight, so no green glow is promised at noon and no bird at dawn; else the first that shows by day on that way; and where the whole way would be dark, the same with a word to wait for the light. Smoke is promised only where somebody lives. AnotherLandWithin is how many kilometres farther than the nearest an island may lie and be told of or asked for before it, being a kind of land the crew has not stood on (-asks-that-send).
public enum ShoreLook { Land, Smoke, Cloud, Dust, Birds, Plume, Steam, Glow, Glints, Spouts }

public sealed class ShoreSign
{
    public readonly string sign, seen, shortly;
    public readonly ShoreLook look;
    public readonly float from, to, km;

    public ShoreSign(string sign, ShoreLook look, float from, float to, float km, string seen, string shortly)
    {
        this.sign = sign;
        this.look = look;
        this.from = from;
        this.to = to;
        this.km = km;
        this.seen = seen;
        this.shortly = shortly;
    }

    public bool Shows(float hour)
    {
        hour = ((hour % 24f) + 24f) % 24f;
        return from <= to ? hour >= from && hour < to : hour >= from || hour < to;
    }
}

public static class ShoreSigns
{
    public const float AnotherLandWithin = 1.5f;
    public const float DayFrom = 6f, DayTo = 18.5f, LandKm = 4f, Close = 1f, Noon = 12f;
    public const string Lived = "smoke from farm chimneys", Isle = " isle";

    public static readonly ShoreSign[] All =
    {
        new(Lived, ShoreLook.Smoke, 5.5f, 19f, 8f, "smoke, thin and straight, and bent at the top", "Smoke"),
        new("a still cloud", ShoreLook.Cloud, 11f, 17f, 12f, "a cloud that does not move", "A cloud, standing still"),
        new("cloud clinging to the peaks all day", ShoreLook.Cloud, 11f, 17f, 12f, "a cloud that has caught on something", "Cloud, caught"),
        new("cloud on the tops", ShoreLook.Cloud, 11f, 17f, 12f, "one cloud that will not leave the hill", "Cloud, over a hill"),
        new("dust on the wind", ShoreLook.Dust, 8f, 18f, 8f, "a brown smear on the sky, all to one side", "Dust"),
        new("a plume over the horizon", ShoreLook.Plume, 5.5f, 19f, 12f, "a dark feather, standing on the sea", "Black smoke, tall"),
        new("steam on the horizon", ShoreLook.Steam, 5.5f, 19f, 8f, "white steam that goes up and is gone", "Steam"),
        new("every bird at sea flies here at dusk", ShoreLook.Birds, 16f, 19.2f, 12f, "every bird going the same way", "Birds, follow them"),
        new("noddies at dusk", ShoreLook.Birds, 16f, 19.2f, 8f, "dark birds going home low, one behind the other", "Birds, low"),
        new("puffins carrying fish", ShoreLook.Birds, 6f, 19.2f, 8f, "small fat birds with their mouths full, all going one way", "Birds with fish"),
        new("a green glow under the clouds at night", ShoreLook.Glow, 19.5f, 4.5f, 12f, "a green light, low, where there is no lamp", "Green light, low"),
        new("spores glowing on the water at night", ShoreLook.Glow, 19.5f, 4.5f, 8f, "a pale light lying on the water", "The sea, lit"),
        new("pink light under the clouds", ShoreLook.Glow, 16.5f, 19.2f, 12f, "the sky gone pink underneath", "Pink sky"),
        new("ice blink on the clouds", ShoreLook.Glow, 7f, 18f, 12f, "a white light under the clouds", "White under the cloud"),
        new("flashes of sun off the land", ShoreLook.Glints, 8f, 17f, 12f, "the sun winking at you from the wrong side", "Flashes"),
        new("violet glints at sunrise", ShoreLook.Glints, 5.8f, 8f, 8f, "small violet sparks, low down", "Violet sparks"),
        new("blowholes spouting", ShoreLook.Spouts, 6f, 18.5f, 4f, "the shore breathing out, white, over and over", "Spray, straight up"),
        new("a slow spout at dawn", ShoreLook.Spouts, 5f, 8f, 8f, "one slow breath, taller than a mast", "One big spout"),
    };

    static readonly Dictionary<string, ShoreSign> bySign = Read();

    static readonly (string kinds, ShoreSign seen)[] lands =
    {
        ("palms isle", Land("palm heads, before there is any ground under them", "Palms")),
        ("downs isle", Land("green hills, round as loaves", "Green hills")),
        ("jungle isle", Land("a dark green mountain with its top wet", "Green and steep")),
        ("thorn isle", Land("red ground with nothing on it", "Red ground")),
        ("mangrove isle", Land("trees standing in the sea", "Trees in the sea")),
        ("pines isle", Land("a black edge, toothed like a comb", "Pines")),
        ("moor isle", Land("a long brown back", "Brown, long")),
        ("ice isle", Land("white, where there should be green", "White land")),
        ("cone isle", Land("one hill, too even to be a hill", "One cone")),
        ("organ isle", Land("a grey wall, ruled up and down", "Grey wall, lined")),
        ("bamboo isle", Land("a pale green coast that never stands still", "Pale, and moving")),
        ("fungus isle", Land("a low wood with round heads", "Round heads")),
        ("salt isle", Land("a white line, too bright to look at long", "White line")),
        ("whalefall isle", Land("ribs, on a beach, against the sky", "Ribs")),
        ("glass isle", Land("a shore as black as a wet stone", "Black shore")),
        ("rust isle", Land("a red coast with a red foot in the water", "Red, and red water")),
        ("dryreef isle", Land("white cliffs, flat on the top", "White cliffs")),
        ("geode isle", Land("a grey shell, cracked open", "Cracked rock")),
        ("giant isle", Land("a long back, lying down", "A back")),
        ("ashgarden isle", Land("grey ground, and red flowers on it", "Grey, red on it")),
        ("glowmoss isle", Land("woods so dark they look like a hole", "Dark wood")),
        ("birdmount isle", Land("a mountain painted white by its birds", "White top")),
    };

    static readonly ShoreSign plain = Land("a dark line that is not a cloud", "Land");

    static ShoreSign Land(string seen, string shortly) => new("the land", ShoreLook.Land, DayFrom, DayTo, LandKm, seen, shortly);

    static Dictionary<string, ShoreSign> Read()
    {
        var all = new Dictionary<string, ShoreSign>();
        foreach (var s in All) all[s.sign] = s;
        return all;
    }

    public static ShoreSign Named(string signOrLand)
    {
        if (Of(signOrLand) is { } sign) return sign;
        foreach (var (_, land) in lands)
            if (land.seen == signOrLand) return land;
        return null;
    }

    public static int NumberOf(ShoreSign land) => Math.Max(0, Array.FindIndex(lands, l => l.seen == land));

    public static ShoreSign Of(string sign) => sign != null && bySign.TryGetValue(sign, out var s) ? s : null;

    public static string[] Seen(string[] signs, Func<bool> cloudStands)
    {
        bool Cloud(string sign) => Of(sign)?.look == ShoreLook.Cloud;
        return !Array.Exists(signs, Cloud) || cloudStands() ? signs : Array.FindAll(signs, s => !Cloud(s));
    }

    public static ShoreSign LandOf(string biome)
    {
        foreach (var (kinds, seen) in lands)
            if (biome != null && kinds == biome + Isle) return seen;
        return plain;
    }

    public static List<ShoreSign> Given(string biome, string[] signs, bool lived)
    {
        var all = new List<ShoreSign>();
        foreach (var s in signs)
            if (Of(s) is { } row && (row.look != ShoreLook.Smoke || lived)) all.Add(row);
        if (lived && !all.Contains(bySign[Lived])) all.Add(bySign[Lived]);
        all.Add(LandOf(biome));
        return all;
    }

    public static bool ShowsOnTheWay(ShoreSign s, float told, float km, float hoursAKm)
    {
        float from = told + Math.Max(0f, km - s.km) * hoursAKm, until = told + Math.Max(0f, km - Close) * hoursAKm;
        if (until - from >= 24f) return true;
        for (float h = from; h < until; h += 0.5f)
            if (s.Shows(h)) return true;
        return s.Shows(until);
    }

    public static ShoreSign Promised(string biome, string[] signs, bool lived, float told, float km, float hoursAKm, out bool waits)
    {
        waits = false;
        var given = Given(biome, signs, lived);
        foreach (var s in given)
            if (s.Shows(told) && ShowsOnTheWay(s, told, km, hoursAKm)) return s;
        foreach (var s in given)
            if (s.Shows(Noon) && ShowsOnTheWay(s, told, km, hoursAKm)) return s;
        waits = true;
        foreach (var s in given)
            if (s.Shows(Noon)) return s;
        return given[given.Count - 1];
    }
}
