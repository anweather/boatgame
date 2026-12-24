// What people say of the first signs of the three cities (Goals' CitiesHeard), at home and on the island half way: each somebody's own opinion, and each of them wrong or only half of it. Nobody names a city, says that there is one, or tells the crew to go; {c} is where the water runs from at the place the net lay, by the sun, which is a fisher's own business and the only way that is ever told; said only once the crew's ship floats, for crews who went after it by raft lost hours of their ship (docs/design/studies/how-one-hears-of-the-cities/). Two short sentences at most, as everybody speaks. Within sight of a city nobody is there to speak.
public static class CityHeardWords
{
    const string Way = "{c}";

    static readonly string[] star =
    {
        "That low one is a ship at anchor. A lazy one.",
        "The others go round. That one has a bad foot.",
        "It goes out at midnight. Stars tire, like the rest of us.",
        "It comes with the kite wind. Every year some fool's rag blows in with it, blue as a plum.",
        "From the beach it's gone. So it's the hill that makes it.",
    };

    static readonly string[] tail =
    {
        "Finer than my wedding cloth. Some rich man is short a sleeve.",
        "Nobody dyes a blue like that. It's a piece of old sky.",
        "A stick, a string, a rag. Somebody fishes for birds.",
    };

    static readonly string[] fish =
    {
        "No eyes, look. It lost them in a fight.",
        "White as a root. It's been ill, don't eat it.",
        "The water there comes from {c}. Salt like that takes the eyes.",
    };

    static readonly string[] knot =
    {
        "I left that net torn. My wife did it, and won't say.",
        "That's none of our knots. The boy has been showing off.",
        "The water there comes from {c}. The sea tore it, and was sorry.",
    };

    static readonly string[] tied =
    {
        "They wanted my salt, and paid in rope. They tie their houses down, so I say they steal them.",
        "My brother went up with them for a week. He'll have drowned.",
        "I laughed at their basket, and they sent me home. A well with nothing in it, I say.",
    };

    static readonly string[] lamp =
    {
        "Two sacks of onions, that lamp. The lid is for moths.",
        "They bought all my wood and wouldn't say for where. Smugglers, by the lamps.",
        "My girl went with them. She sends salt, so she lives by a beach.",
    };

    static readonly string[] silk =
    {
        "Eleven years, and it hasn't rotted. It's spider, I think.",
        "I dropped my ring out there. It hung on the anchor next day, in a bow, so the crew was joking.",
        "They took my knife and left three fish. Otters, they say here.",
    };

    static readonly string[] none = { };

    static readonly string[] sides = { "where shadows point at noon", "where the sun comes up", "where the sun stands at noon", "where the sun goes down" };

    public static string From(float bearing) => sides[UnityEngine.Mathf.RoundToInt(UnityEngine.Mathf.Repeat(bearing, 360f) / 90f) % 4];

    public static string[] Of(HeardAs thing) => thing switch
    {
        HeardAs.LowStar => star,
        HeardAs.KiteTail => tail,
        HeardAs.EyelessFish => fish,
        HeardAs.StrangeKnot => knot,
        HeardAs.TiedHouse => tied,
        HeardAs.LampWithALid => lamp,
        HeardAs.SilkenNet => silk,
        _ => none,
    };

    public static string Say(HeardSign sign, int turn, bool shipFloats)
    {
        var said = Of(sign.thing);
        if (said.Length == 0) return null;
        int lines = shipFloats || !said[said.Length - 1].Contains(Way) ? said.Length : said.Length - 1;
        return said[(turn % lines + lines) % lines].Replace(Way, From(sign.runsFrom));
    }
}
