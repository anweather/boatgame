using System.Collections.Generic;
using UnityEngine;

// Who an evening at home is for (-first-evening, -last-boat): anybody of the crew who is there, whoever keeps the world and wherever that one is. The keeper's machine decides for a friend at home while its own player is far off, and needs neither the village drawn nor its own eye near.
public static class EveningWatch
{
    public static bool Within(Vector3 feet, Vector2 middle, float metres) => (new Vector2(feet.x, feet.z) - middle).magnitude < metres;

    public static bool AnyAtHome(IReadOnlyList<BeastCrew> crew, Vector2 middle, float metres)
    {
        for (int k = 0; k < crew.Count; k++)
            if (Within(crew[k].feet, middle, metres)) return true;
        return false;
    }
}
