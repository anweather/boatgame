using System.Collections.Generic;
using UnityEngine;

// What somebody has laid on an island's land and hands to its plan with its ground (IslandPlan.laid; the near isle, #1571): its village's trodden ground as the land's shader reads it, its palms where they were planted or left standing, the places nothing wild may grow, and whether a reef lies round it that keeps the open sea's waves out of its lagoon; everything in the island's own frame, worked out the first time it is asked for.
public interface ILaidLand
{
    VillageGroundMap Trodden { get; }

    IReadOnlyList<PalmGroves.Palm> Palms(int worldSeed);

    bool Bare(Vector2 local);
    bool Grassless(Vector2 local) => Bare(local);

    bool Reefed { get; }
}
