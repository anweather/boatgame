using System.Collections.Generic;
using UnityEngine;

// A boat's stowage, her room for cargo (W24, D57; not her hold, the water she takes before she is full): the bays ice is stowed in. The ship has one below, on her lower deck between two rowing places, clear of the masts, the hatch and the ways past, and one on her main deck between the masts; an open boat has her bottom amidships, where the melt lies in the bilge; the raft has her logs, which let it through. A hull nobody rides (a float) has none.
public static class Stowage
{
    public const string BelowBay = "lower deck", DeckBay = "main deck", BottomBay = "bottom", LogsBay = "logs";

    public const float OpenAcross = 0.6f, OpenUp = 0.8f, OpenAlong = 0.22f, RaftAcross = 0.5f, RaftUp = 0.5f, RaftAlong = 0.25f, RaftAft = -0.3f;

    public static readonly Vector3 BelowRoom = new Vector3(3.2f, 1.6f, 1.5f), DeckRoom = new Vector3(2.4f, 0.9f, 2.4f);

    public const float BelowAt = 3.65f, DeckAt = 3.75f;

    public static List<IceBay> Of(BoatDesign d)
    {
        var bays = new List<IceBay>();
        if (d.levels)
        {
            bays.Add(new IceBay(BelowBay, new Vector3(0f, ShipPlan.LowerDeck, BelowAt), BelowRoom, true, true));
            bays.Add(new IceBay(DeckBay, new Vector3(0f, ShipPlan.MainDeck, DeckAt), DeckRoom, false, false));
        }
        else if (d.awash)
        {
            if (d.rowers > 0) bays.Add(new IceBay(LogsBay, new Vector3(0f, 0f, RaftAft), new Vector3(d.beam * RaftAcross, RaftUp, d.length * RaftAlong), false, false));
        }
        else
        {
            var room = new Vector3(d.beam * OpenAcross, d.depth * OpenUp, d.length * OpenAlong);
            bays.Add(new IceBay(BottomBay, new Vector3(0f, -d.depth * OpenUp, 0f), room, false, !d.shedsWater));
        }
        return bays;
    }
}
