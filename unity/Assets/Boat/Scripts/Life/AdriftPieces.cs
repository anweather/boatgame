// The small things adrift on the open sea (#1127, #1324, toward W19): each kind's name, how high it stands over the water and its colour; and one piece as the rules hand it to the drawing: its kind, its place in the world, its length, its width and the compass bearing it lies along, with the sea's slope as the way up for it (Up) and the little it is lifted with distance (Lift, a fifth of a screen's pixel), so the sea's mesh, coarser farther off, does not bury it. LandLitter and SlackWeedField say where they are.
using UnityEngine;

public sealed class AdriftKind
{
    public readonly int id;
    public readonly string name;
    public readonly float top;
    public readonly Color colour;

    AdriftKind(int id, string name, float top, Color colour)
    {
        this.id = id;
        this.name = name;
        this.top = top;
        this.colour = colour;
    }

    public static readonly AdriftKind Frond = new(0, "frond", 0.08f, new Color(0.62f, 0.55f, 0.34f));
    public static readonly AdriftKind Coconut = new(1, "coconut", 0.12f, new Color(0.28f, 0.2f, 0.1f));
    public static readonly AdriftKind Branch = new(2, "branch", 0.4f, new Color(0.3f, 0.27f, 0.18f));
    public static readonly AdriftKind Leaves = new(3, "leaves", 0.02f, new Color(0.22f, 0.36f, 0.14f));
    public static readonly AdriftKind Weed = new(4, "weed", 0.06f, new Color(0.66f, 0.5f, 0.16f));
    public static readonly AdriftKind Plank = new(5, "plank", 0.1f, new Color(0.45f, 0.36f, 0.26f));

    public static readonly AdriftKind[] All = { Frond, Coconut, Branch, Leaves, Weed, Plank };
}

public struct AdriftPiece
{
    public AdriftKind kind;
    public Vector2 at;
    public float length, width, turn;

    public Vector2 Along => new(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));

    public const float LiftAway = 0.0002f, LiftMost = 0.25f;

    public static float Lift(float away) => Mathf.Min(LiftMost, LiftAway * away);

    public static Vector3 Up(float here, float east, float north, float apart) => new Vector3((here - east) / apart, 1f, (here - north) / apart).normalized;
}
