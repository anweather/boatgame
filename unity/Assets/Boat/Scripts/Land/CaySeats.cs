using System.Collections.Generic;
using UnityEngine;

// Where one sits on the made cay (#1667): on the trunk of the palm that fell beside the ring where somebody had a fire, three places along it, each on top of the bark and looking at the ring.
public static class CaySeats
{
    public const int First = 5, Every = 3, Many = 3;
    public const float IntoTheBark = 0.9f;

    public static List<LaidSeat> Of(Vector3[] trunk, Vector3 fire, float roundFrom, float roundTo)
    {
        var all = new List<LaidSeat>();
        for (int k = 0; k < Many; k++)
        {
            int i = First + k * Every;
            float round = Mathf.Lerp(roundFrom, roundTo, i / (trunk.Length - 1f));
            var to = fire - trunk[i];
            var at = trunk[i];
            at.y += round * IntoTheBark;
            all.Add(new LaidSeat(at, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, false, 1));
        }
        return all;
    }
}
