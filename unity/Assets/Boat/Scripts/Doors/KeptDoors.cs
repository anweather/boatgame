using System.Collections.Generic;
using UnityEngine;

// The doors of a great city swung by a hand while this machine has no city laid there with its doors made (C80): each kept by the city's middle and its doorway's number with the door's state it was swung under, the last swing of a doorway kept, and handed over once that city's doors are made here (Take), so a crew member's push reaches the host while the host is elsewhere. Whoever has a city's doors on this machine is Held, and is told instead. No door swung in one world stands so in another: on joining a friend and on opening a save of one's own every swing is forgotten (AnotherWorld), those kept and those of the city that is laid.
public interface ISharedDoors
{
    bool Holds(Vector2 city);
    void AskedHere(int doorway, bool open, int under);
    void Shown(int doorway, bool open, int under);
    void AnotherWorld();
}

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
        kept.RemoveAll(k => k.doorway == doorway && SameCity(k.city, city));
        kept.Add(new Kept { city = city, doorway = doorway, open = open, under = under });
    }

    public bool Holds(Vector2 city, int doorway, out bool open)
    {
        int i = kept.FindIndex(k => k.doorway == doorway && SameCity(k.city, city));
        open = i >= 0 && kept[i].open;
        return i >= 0;
    }

    public List<Kept> Take(Vector2 city)
    {
        var taken = kept.FindAll(k => SameCity(k.city, city));
        kept.RemoveAll(k => SameCity(k.city, city));
        return taken;
    }

    public ISharedDoors Held;

    public bool KeepsWhatIsAsked(Vector2 city, int doorway, bool open, int under)
    {
        if (Held != null && Held.Holds(city))
        {
            Held.AskedHere(doorway, open, under);
            return false;
        }
        Keep(city, doorway, open, under);
        return true;
    }

    public void Shown(Vector2 city, int doorway, bool open, int under)
    {
        if (Held != null && Held.Holds(city)) Held.Shown(doorway, open, under);
        else Keep(city, doorway, open, under);
    }

    public void AnotherWorld()
    {
        kept.Clear();
        Held?.AnotherWorld();
    }

    public int TellAgain(double now, System.Action<Kept> tell)
    {
        if (now - toldAt < ToldAgainEvery && now >= toldAt) return 0;
        toldAt = now;
        foreach (var k in kept) tell(k);
        return kept.Count;
    }
}
