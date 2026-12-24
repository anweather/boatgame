using UnityEngine;

// What an island is called, that somebody has said it aloud (D50, #1567), what somebody on a seat with a view has seen from there, or was told of by a thing they found (D36: where it is, and what), and which places the chart has now (Charted: as it is when asked, to be read on any thread): filled by the crew's chart, asked by whoever gives people their words. With no chart there is no name, and nothing is kept.
public static class PlacesTold
{
    public static System.Func<Vector2, string> NameOf;
    public static System.Action<Vector2, string> Named;
    public static System.Action<Vector2, SeenFar> Seen;
    public static System.Func<Vector2, bool> NameKnown;
    public static System.Func<System.Func<Vector2, bool>> Charted;
}

public enum SeenFar { Mast, Smoke, Isle, Whirl }
