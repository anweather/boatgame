using UnityEngine;

// Where one is set down on the greatest sleeping hill to look at it (brief 407), in metres from its middle: on the gentlest beach nearest the city's cape, on the bar of the river's cove, at the edge of the hole in the roof, on the back over the southern sea.
public static class SleepingHillStands
{
    public const float CavesReach = 620f, CoveYaw = 45f, HoleYaw = 118f;
    public static readonly Vector2 Cove = HillCape.OnIsland(HillCape.BarX + 3f, HillCape.CoveZ - 4f), Hole = HillCape.Pins[0].at + new Vector2(-12f, 4f);

    public static Vector2 Beach(SleepingHill hill)
    {
        var best = Vector2.zero;
        float least = float.MaxValue;
        for (int k = 0; k < 360; k++)
        {
            float a = k * Mathf.PI / 180f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            for (float r = hill.reach; r > 200f; r -= 6f)
            {
                var p = hill.middle + way * r;
                float inland = hill.Inland(p);
                if (inland < 12f) continue;
                float dear = (p - HillCape.Hall).magnitude + 4000f * hill.CliffShare(p);
                if (inland < 40f && hill.Height(p) < 3f && dear < least) (least, best) = (dear, p);
                break;
            }
        }
        return best;
    }

    public static float BeachYaw(SleepingHill hill)
    {
        var to = hill.middle - Beach(hill);
        return Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg;
    }

    public static Vector2 Back(SleepingHill hill)
    {
        var way = (HillCape.Hall - hill.middle).normalized;
        for (float r = hill.reach; r > 0f; r -= 10f)
            if (hill.Height(hill.middle + way * r) > 0.88f * hill.peak && hill.Slope(hill.middle + way * r, 2f) < 0.4f) return hill.middle + way * r;
        return hill.middle;
    }
}
