using UnityEngine;

// The home lane's face (R35, as WaterFaces is the hull's water): where the nearest great city to home is, asked of the world's plan by the islands' plan (HomeLane) and answered by the module that places the islands (MadeIslands' NearestCity, handed to HomeLane.FoundBy by HomeLaneFilled as the game loads), so the islands' plan names nothing of the island maker.
public interface INearestCity
{
    bool Find(int worldSeed, Vector2 home, out Vector2 city);

    void LayTheRest(int worldSeed);
}
