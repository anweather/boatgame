using System;
using UnityEngine;

// Who in a far town opens both hands instead of holding one out (D67): of the people who stand upright, those within Beside of a place where something is laid down, but for the ones who hold a hand out at the town's edges (TownTold.Edge). Asked once as the town's people are made, so the two hands are a shape of their own like the one.
public static class HandsOpened
{
    public const float Beside = 8.5f;

    static bool KeepsAnEdge(TownTold told, int number)
    {
        foreach (var e in told.edges)
            if (Array.IndexOf(e.who, number) >= 0) return true;
        return false;
    }

    public static bool Both(FarTown town, TownTold told, in PlacePerson p)
    {
        if (KeepsAnEdge(told, told.ids(p, false))) return false;
        foreach (var place in BroughtPlaces.All)
            if (place.town == town && Mathf.Abs(place.at.y - p.at.y) < BroughtPlaces.UpTo && (place.at - p.at).sqrMagnitude < Beside * Beside) return true;
        return false;
    }

    public static Func<PlacePerson, PlacePerson> In(FarTown town, TownTold told) => told == null ? null : p =>
    {
        var one = told.handOut != null ? told.handOut(p) : p;
        return Both(town, told, p) ? new PlacePerson(one.at, one.turn, PlacePose.BothOut, one.number, one.tall, one.cloth, one.old, one.dress) : one;
    };
}
