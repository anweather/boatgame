using System.Collections.Generic;
using UnityEngine;

// A bowl for whoever of the crew sits down with a village at its supper (#595): after a moment (Waits) a full one stands on the ground before them, given and not asked for, one an evening to each; it is theirs to take in a hand like any small thing (no key of its own, D7), and is taken in again when they get up and go or when the supper is over. The rule alone; SuppersInWorld draws it and puts it in a hand.
public sealed class BowlGiven
{
    public const float Waits = 2.5f, Beyond = 0.75f, Leaves = 3.5f, Before = 0.5f;

    sealed class Guest
    {
        public float sat;
        public Vector3? at;
        public bool had;
    }

    readonly Dictionary<int, Guest> guests = new();
    int evening = int.MinValue;

    public static bool AtTheMeal(Supper s, Vector3 feet) => Mathf.Abs(feet.y - s.at.y) < 1.2f && new Vector2(feet.x - s.at.x, feet.z - s.at.z).magnitude < s.round + Beyond + (s.kind == SupperKind.Table ? SupperThings.BoardHalf : 0f);

    public static bool Eats(float hour, bool rains) => !rains && SupperFire.Served(hour) && hour < ActsAtSupper.Eaten;

    public Vector3? Step(int who, Vector3 feet, float yaw, bool sits, bool atTheMeal, bool eats, int day, float seconds)
    {
        if (day != evening)
        {
            guests.Clear();
            evening = day;
        }
        if (!guests.TryGetValue(who, out var g)) guests[who] = g = new Guest();
        if (g.at is { } laid)
        {
            if (!eats || (laid - feet).sqrMagnitude > Leaves * Leaves) (g.at, g.had) = (null, true);
            return g.at;
        }
        g.sat = sits && atTheMeal && eats ? g.sat + seconds : 0f;
        if (g.had || g.sat < Waits) return null;
        float a = yaw * Mathf.Deg2Rad;
        g.at = feet + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * Before;
        return g.at;
    }
}
