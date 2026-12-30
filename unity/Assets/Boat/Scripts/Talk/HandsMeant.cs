using System.Collections.Generic;
using UnityEngine;

// Whom a raised hand is for while somebody stands there and asks to come along (-somebody-comes): theirs when it is raised close by them or looking towards them (PassengerVoyage.Meant), and theirs until it is let down, however they have gone aboard by then; so that nobody standing by takes it for a greeting to themselves. A hand raised to somebody else before is that one's.
public sealed class HandsMeant
{
    readonly HashSet<int> theirs = new(), others = new();

    public Vector2? asks;

    public bool For(int player, bool up, Vector2 at, float looks)
    {
        if (!up)
        {
            theirs.Remove(player);
            others.Remove(player);
            return false;
        }
        if (theirs.Contains(player)) return true;
        if (others.Contains(player)) return false;
        bool meant = asks is { } where && PassengerVoyage.IsFor(where, at, looks);
        (meant ? theirs : others).Add(player);
        return meant;
    }

    public void Forget()
    {
        theirs.Clear();
        others.Clear();
        asks = null;
    }
}
