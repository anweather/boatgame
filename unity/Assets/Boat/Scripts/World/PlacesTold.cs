using UnityEngine;

// What an island is called, that somebody has said it aloud (D50, #1567), and what somebody on a seat with a view has seen from there (D36: where it is, and whether it is an island): filled by the crew's chart, asked by whoever gives people their words. With no chart there is no name, and nothing is kept.
public static class PlacesTold
{
    public static System.Func<Vector2, string> NameOf;
    public static System.Action<Vector2, string> Named;
    public static System.Action<Vector2, SeenFar> Seen;
}

public enum SeenFar { Mast, Smoke, Isle }
