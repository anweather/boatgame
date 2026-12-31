using System.Collections.Generic;
using UnityEngine;

// A wood that belongs to its animals (K44): on an island where nobody lives but them (PlantedIsland.wild) whoever does is made once its rocks stand and before anything is planted, says what must be left clear for them, and is shown the planting afterwards to change what they have eaten, leaned on and pushed over. With nobody there the wood is planted as any other.
public interface IWildWood
{
    void Clear(PlantedIsland planted);
    bool Bare(Vector2 at);
    bool Refuses(PlantedPiece piece) => Bare(piece.Local);
    void Grown(List<PlantedPiece> pieces, System.Func<Vector2, float> height);
}
