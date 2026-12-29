using System.Collections.Generic;
using UnityEngine;

// What stands by itself on an island that had its life before its city (#1807, ILivingGround.Stood), put before any rule is tried, so everything else keeps off it and grows in its shade.
public sealed partial class IslandPlanting
{
    const float BesideAWay = 0.6f;

    void Standing(List<LivingStood> stood)
    {
        foreach (var s in stood)
        {
            if (!s.old && (planted.FromAWay(s.at) < s.stem + BesideAWay || planted.FromARound(s.at) < s.stem)) continue;
            pieces.Add(new PlantedPiece { kind = s.kind, shape = s.shape, at = new Vector3(s.at.x, Height(s.at) - s.sunk, s.at.y), size = s.size, high = s.high, turn = s.turn, stem = s.stem, up = Vector3.up });
            if (s.stem <= 0f) continue;
            Take(s.at, s.stem + Mathf.Min(s.crown * 0.4f, 3f));
            if (s.crown > 0f) shade.Add(new PalmPlan.Standing { foot = s.at, crown = s.at, footReach = s.stem * 2f, crownReach = s.crown });
        }
    }
}
