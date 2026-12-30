using System.Collections.Generic;
using UnityEngine;

// The marks of the asks somebody has in hand, for the crew's chart (#1568, #1569): each the token's picture in a few strokes, at the island it sends them to, from when it is taken until it is paid, given up or out of time. An island nobody has seen has its bird at the sheet's edge, the way it flies from home, and never its place. Every machine makes them of the same two texts, so every sheet shows the same.
public static class AskMarks
{
    public static List<AskedMark> Of(CrewAsks asks)
    {
        var marks = new List<AskedMark>();
        if (asks?.sending == null) return marks;
        foreach (var ask in asks.journal.asks)
        {
            if (!HungAsk.Owed(ask) || asks.sending.Marked(ask) is not { } at) continue;
            marks.Add(new AskedMark(at.island, at.from, at.bearing, at.island == 0L, Picture(SendsOut.Is(ask) ? ask.archetype : ask.steps[ask.steps.Count - 1].what)));
        }
        return marks;
    }

    static Vector2[][] Picture(string what) => what switch
    {
        FindAsk.Kind => new[] { Line(-1f, 0.1f, -0.55f, 0.55f, -0.1f, 0.15f, 0f, -0.1f, 0.1f, 0.15f, 0.55f, 0.55f, 1f, 0.1f) },
        ChartAsk.Kind => new[] { Line(-0.85f, -0.7f, -0.85f, 0.7f, 0.85f, 0.7f, 0.85f, -0.7f, -0.85f, -0.7f), Line(-0.4f, -0.15f, -0.25f, 0.3f, 0.2f, 0.35f, 0.45f, 0f, 0.15f, -0.35f, -0.4f, -0.15f) },
        AskPlaces.FlaxGood => new[] { Line(0f, -0.9f, -0.75f, 0.8f), Line(0f, -0.9f, -0.25f, 1f), Line(0f, -0.9f, 0.25f, 1f), Line(0f, -0.9f, 0.75f, 0.8f), Line(-0.35f, -0.35f, 0.35f, -0.35f) },
        AskPlaces.ResinGood => new[] { Line(0f, 1f, -0.45f, 0.1f, -0.55f, -0.35f, -0.3f, -0.8f, 0.3f, -0.8f, 0.55f, -0.35f, 0.45f, 0.1f, 0f, 1f) },
        _ => new[] { Line(-0.8f, -0.6f, -0.8f, 0.6f, 0.8f, 0.6f, 0.8f, -0.6f, -0.8f, -0.6f), Line(0f, -0.6f, 0f, 0.6f), Line(-0.8f, 0f, 0.8f, 0f) },
    };

    static Vector2[] Line(params float[] xy)
    {
        var line = new Vector2[xy.Length / 2];
        for (int k = 0; k < line.Length; k++) line[k] = new Vector2(xy[k * 2], xy[k * 2 + 1]);
        return line;
    }
}
