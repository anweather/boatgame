using System.Collections.Generic;
using UnityEngine;

// A wood that belongs to its animals (K44): on an island whose grant is wild (PlantedIsland.wild) whoever lives there is asked, once its rocks stand and before anything is planted, what must be left clear for them, and shown the planting afterwards to change what they have eaten, leaned on and pushed over. Who that is hands itself in (Settles); with nobody handed in the wood is planted as any other.
public interface IWildWood
{
    void Clear(PlantedIsland planted);
    void Grown(List<PlantedPiece> pieces, System.Func<Vector2, float> height);
}

public static class WildWoods
{
    public static System.Func<IslandPlan, int, List<Vector3>, IWildWood> Settles;
}
