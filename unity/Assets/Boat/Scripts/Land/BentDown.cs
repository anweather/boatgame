using UnityEngine;

// A player bent down to something at the water by themselves (-somebody-comes: whoever holds out a hand to one who fell in): whoever knows of it says whose two hands are where and how far they are given to it, and the player's own body and a friend's of them, on every machine, goes to its knees there, leans over and has its hands there, the eyes going down with it and coming up again; the look stays the player's own. A hand that holds something else keeps it.
public static class BentDown
{
    public readonly struct Bend
    {
        public readonly Vector3 left, right, inboard;
        public readonly float share;

        public Bend(Vector3 left, Vector3 right, Vector3 inboard, float share) => (this.left, this.right, this.inboard, this.share) = (left, right, inboard, share);

        public Vector3 Hand(int i) => i == 0 ? left : right;
    }

    public const float EyesBack = 0.42f, EyesOver = 0.56f, MostAlong = 1.5f, MostDown = 0.5f;

    public static System.Func<int, Bend?> Of;

    public static Bend? Asked(int who) => Of?.Invoke(who) is { share: > 0f } bend ? bend : null;

    public static Vector3 Moves(Vector3 eyes, Bend? bent)
    {
        if (bent is not { } b) return Vector3.zero;
        var middle = (b.left + b.right) * 0.5f;
        var along = middle + b.inboard * EyesBack - eyes;
        along.y = 0f;
        return (Vector3.ClampMagnitude(along, MostAlong) + Vector3.up * Mathf.Clamp(middle.y + EyesOver - eyes.y, -MostDown, 0f)) * b.share;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => Of = null;
}
