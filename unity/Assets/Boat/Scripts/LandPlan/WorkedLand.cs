using System.Collections.Generic;
using UnityEngine;

// Laid land (ILaidLand) whose ground has been cut and filled more sharply than the island's grid can draw: the areas its fine skin is laid over (FineGround), given for wherever the island stands. The places of the ordinary islands (HomesLand) are the first.
public interface IWorkedLand
{
    List<FineArea> Fine(Vector2 centre);
}
