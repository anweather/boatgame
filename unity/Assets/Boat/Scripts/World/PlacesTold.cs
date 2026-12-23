using UnityEngine;

// What an island is called, and that somebody has said it aloud (D50, #1567): filled by the crew's chart, asked by whoever gives people their words. With no chart there is no name, and nothing is kept.
public static class PlacesTold
{
    public static System.Func<Vector2, string> NameOf;
    public static System.Action<Vector2, string> Named;
}
