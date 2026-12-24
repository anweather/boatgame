using System.Collections.Generic;
using UnityEngine;
using static BoneTownBackbone;
using static BoneTownGround;
using static BoneTownPlaces;
using static BoneTownQuay;
using static BoneTownYards;

// What stands in the bone town that is no building, each a building kit recipe with the place it is laid at: the quay and the jaws one sails in between, the fish landing; the Old One, one whale's backbone for a street from the quay to his skull, his ribs standing up either side of it and closing overhead as they climb; the hides and sails stretched across the lanes, the market's stalls about their fire, the wells, the children's greens, the lamps, the rib wall round the land side with its towers and gates, the yards behind the houses, the works' stacks and racks and boats, the rye gardens and the people. Nothing loose is laid in a way, before a door or in a building (Free); what is small is drawn only from near.
public static class BoneTownWorks
{
    public const string Paving = "the Old One's backbone", Steps = "steps", People = "the people";

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Of(GroundWorks ground)
    {
        var l = new BoneLaying(ground);
        Quay(l);
        SeaGate(l);
        Backbone(l);
        OldOnesRibs(l);
        Overhead(l);
        Earthwork(l);
        Footings(l);
        DoorSteps(l);
        BoneTownPlaces.Market(l);
        Wells(l);
        Greens(l);
        Works(l);
        Boats(l);
        TownWall(l);
        Lamps(l);
        Listening(l);
        Cargo(l);
        Hearths(l);
        Yards(l);
        Gardens(l);
        Fronts(l);
        Edges(l);
        BoneTownQuay.Birds(l);
        return l.pieces;
    }
}
