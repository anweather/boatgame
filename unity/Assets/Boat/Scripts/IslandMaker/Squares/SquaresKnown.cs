using System.Collections.Generic;
using UnityEngine;

// What others are told of the squares lived in (#1790) without knowing how they are made or drawn: each as it was laid, and the oblongs of its things that a body goes round. The people's town and the street furniture read it.
public sealed class SquaresKnown
{
    public const float Beyond = 2.5f, RoomForAPost = 0.6f;
    public const string Post = "lamp post";

    static readonly HashSet<string> GiveWay = new() { "stall", "raft stall", "bench", "well-head", "trough", "censer" };

    public readonly List<SquareLaid> squares = new();
    public readonly List<(string kind, SquareOblong on)> inTheWay = new();

    public bool Holds(string kind, Vector2 at)
    {
        if (kind == Post) return squares.Exists(q => q.things.Exists(t => t.on.Off(at) < RoomForAPost) || q.room.Exists(r => r.Off(at) < RoomForAPost));
        if (!GiveWay.Contains(kind)) return false;
        foreach (var q in squares)
            if ((at - q.site.at).magnitude < q.site.radius + Beyond) return true;
        return false;
    }
}
