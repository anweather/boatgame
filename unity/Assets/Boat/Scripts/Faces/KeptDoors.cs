using System.Collections.Generic;
using UnityEngine;

// The doors of a great city swung by a hand while this machine has no city laid there with its doors made (C80): each kept by the city's middle and its doorway's number with the door's state it was swung under, the last swing of a doorway kept, and handed over once that city's doors are made here (Take), so a crew member's push reaches the host while the host is elsewhere. And who is handed what a friend's hand did to a town's small goods and bells (TownSaid).
public sealed class KeptDoors
{
    public const float SameCityWithin = 50f, ToldAgainEvery = 5f;

    public struct Kept
    {
        public Vector2 city;
        public int doorway;
        public bool open;
        public int under;
    }

    readonly List<Kept> kept = new();
    double toldAt = double.NegativeInfinity;

    public int Count => kept.Count;

    public static bool SameCity(Vector2 a, Vector2 b) => (a - b).sqrMagnitude <= SameCityWithin * SameCityWithin;

    public void Keep(Vector2 city, int doorway, bool open, int under)
    {
        var k = new Kept { city = city, doorway = doorway, open = open, under = under };
        for (int i = 0; i < kept.Count; i++)
            if (kept[i].doorway == doorway && SameCity(kept[i].city, city))
            {
                kept[i] = k;
                return;
            }
        kept.Add(k);
    }

    public bool Holds(Vector2 city, int doorway, out bool open)
    {
        foreach (var k in kept)
            if (k.doorway == doorway && SameCity(k.city, city))
            {
                open = k.open;
                return true;
            }
        open = false;
        return false;
    }

    public List<Kept> Take(Vector2 city)
    {
        var taken = new List<Kept>();
        for (int i = 0; i < kept.Count; i++)
            if (SameCity(kept[i].city, city))
            {
                taken.Add(kept[i]);
                kept.RemoveAt(i--);
            }
        return taken;
    }

    public int TellAgain(double now, System.Action<Kept> tell)
    {
        if (now - toldAt < ToldAgainEvery && now >= toldAt) return 0;
        toldAt = now;
        foreach (var k in kept) tell(k);
        return kept.Count;
    }
}

public sealed class TownSaid
{
    public System.Action<Vector2, int[], double, Vector3, float> did;
}
