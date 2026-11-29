using UnityEngine;

// W14's proposal, a study and no part of play: the world's steady wind belts, bands lying east to west across the world, each a seeded width with a seeded wave in its edges that goes whole times round, in turn a trade belt (from the east-north-east) and a return belt (from the west-south-west), with a narrow slack at each edge; the belt's wind takes a share of the weather's own wind's place (none in a storm), and every island's land and sea breezes reach farther. Fixed by the seed, read by the sky's signs: the belt's clouds in lines along its wind, the slack's still heaped cloud.
public sealed class WindBelts
{
    public const float TradeFrom = 70f, ReturnFrom = 250f, TradeLevel = 2.2f, ReturnLevel = 1.8f, SlackLevel = 0.6f;
    public const float LeastWidth = 16000f, MostWidth = 22000f, Wave = 3000f, Slack = 1500f, Share = 0.65f, BreezeKm = 6f;

    public readonly int seed;
    public readonly float width, offset, phase;
    public readonly int waves;

    public WindBelts(int seed)
    {
        this.seed = seed;
        width = Mathf.Lerp(LeastWidth, MostWidth, Seeded.Cell(seed, 14, 0, 901));
        offset = Seeded.Cell(seed, 14, 1, 901) * width;
        phase = Seeded.Cell(seed, 14, 2, 901) * Mathf.PI * 2f;
        waves = 2 + Mathf.FloorToInt(Seeded.Cell(seed, 14, 3, 901) * 2.999f);
    }

    public float Edge(float x) => Wave * Mathf.Sin(x / World.Around * Mathf.PI * 2f * waves + phase);

    public float Across(Vector2 at) => (at.y - offset - Edge(at.x)) / width;

    public int Band(Vector2 at) => Mathf.FloorToInt(Across(at));

    public bool Trade(Vector2 at) => (Band(at) & 1) == 0;

    public float FromEdge(Vector2 at)
    {
        float f = Across(at) - Band(at);
        return Mathf.Min(f, 1f - f) * width;
    }

    public static Vector2 Toward(float fromBearing)
    {
        float a = (fromBearing + 180f) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(a), Mathf.Cos(a));
    }

    public float SlackShare(Vector2 at) => 1f - Mathf.SmoothStep(0f, 1f, FromEdge(at) / Slack);

    public Vector2 Wind(Vector2 at)
    {
        bool trade = Trade(at);
        float level = Mathf.Lerp(trade ? TradeLevel : ReturnLevel, SlackLevel, SlackShare(at));
        return Toward(trade ? TradeFrom : ReturnFrom) * LandAndSeaBreeze.Speed(level);
    }

    public static PaceSettings Paced(PaceSettings pace)
    {
        pace[LandAndSeaBreeze.BreezeKm] = BreezeKm;
        return pace;
    }

    public Vector2 WindAt(Vector2 at, double world, PaceSettings paced, WeatherCells.Systems s)
    {
        var m = WeatherAhead.At(seed, at, world, paced, 0f, Sky.DefaultLatitude, s);
        var own = Vector2.Lerp(m.own, Wind(at), Share * LandAndSeaBreeze.Stilled(m.local.storm));
        return LandAndSeaBreeze.Blow(own, m.local.storm, m.breeze, m.still);
    }

    public static Vector2 Today(int seed, Vector2 at, double world, PaceSettings pace, WeatherCells.Systems s) =>
        WeatherAhead.At(seed, at, world, pace, 0f, Sky.DefaultLatitude, s).wind;
}
