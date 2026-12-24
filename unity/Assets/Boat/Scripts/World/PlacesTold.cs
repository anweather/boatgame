using UnityEngine;

// What an island is called, that somebody has said it aloud (D50, #1567), what somebody on a seat with a view has seen from there, or was told of by a thing they found (D36: where it is, and what), and which places the chart has now (ChartHeld.charted: as it is when asked, to be read on any thread): filled by the crew's chart, asked by whoever gives people their words. With no chart there is no name, and nothing is kept.
public static class PlacesTold
{
    public static System.Func<Vector2, string> NameOf;
    public static System.Action<Vector2, string> Named;
    public static ChartHeld Chart;
}

public sealed class ChartHeld
{
    public System.Action<Vector2, SeenFar> seen;
    public System.Func<Vector2, bool> nameKnown;
    public System.Func<System.Func<Vector2, bool>> charted;
}

public enum SeenFar { Mast, Smoke, Isle, Whirl }
