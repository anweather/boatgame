using UnityEngine;

// The room a ship's berth must leave (C164, out of KitRecipe): the hulks' ship's beam, its depth with the keel and rail kept clear, and its length; every city's slip and shipyard asks it.
public static class ShipBerth
{
    public static Vector3 Needs => new Vector3(HulkKit.Ship.beam, HulkKit.Ship.depth + KitRecipe.ShipKeel + KitRecipe.ShipRail, HulkKit.Ship.length);
}
