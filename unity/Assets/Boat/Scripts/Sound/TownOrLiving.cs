using UnityEngine;

// Who sounds what where a town's own recordings (TownSound) and its people's living (LivingSound) are both to be heard (-ears): the living has the hands, the single voices, the children, the beasts and the nights, each from somebody or something that is there; the town keeps what no person makes, and the crowd of its market and inn.
public static class TownOrLiving
{
    static readonly string[] theLiving = { "voices", "children", "quern", "boards", "adze", "cups", "loom", "crickets", "dawn", "night", "drops" };

    public static bool BringsItself(string clip) => System.Array.IndexOf(theLiving, clip) >= 0;

    public static bool At(Vector3 place, float within)
    {
        for (int k = 0; k < Living.Here.Count; k++)
            if ((Living.Here[k].Middle - place).magnitude < within + Living.Here[k].Reach) return true;
        return false;
    }
}
