using UnityEngine;

// The wind that blows most at a place (#1745, GLOSSARY: prevailing wind), fixed by the world's seed: the way it comes from, as long as it is steady (from Slackest in the slack between two belts to 1 inside one). It is the wind belts' own wind (WindBands, which Sky's WindBelts blows by), measured against the weather itself over home, the forest island and the Evening Door in eight worlds, 100 moments each: at the nineteen places where the wind is steady its mean came from within 27 degrees of it, while the weather's steering (WeatherSteering), which says how the storms drift, pointed anywhere; at the other five, four of them the Door, the wind swings, and most of its single winds still come from there. What the wind has shaped over years reads this and not the weather's steering.
public static class PrevailingWind
{
    public const float Slackest = 0.6f;

    public static Vector2 From(int worldSeed, Vector2 at)
    {
        var bands = new WindBands(worldSeed, WindBands.WidthKm);
        float trade = WindBands.TradeShare(at), ice = WindBands.IceShare(at);
        var way = Vector2.Lerp(-WindBands.Toward(bands.Trade(at) ? WindBands.TradeFrom : WindBands.ReturnFrom), -WindBands.Toward(WindBands.TradeWindFrom), trade);
        way = Vector2.Lerp(way, -WindBands.Toward(WindBands.IceWindFrom), ice);
        float steady = Mathf.Max(Mathf.SmoothStep(0f, 1f, bands.FromEdge(at) / WindBands.Slack), Mathf.Max(trade, ice));
        return way.normalized * Mathf.Lerp(Slackest, 1f, steady);
    }
}
