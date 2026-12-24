// Where whoever goes too deep into the lake of the city in the cave is set back (HollowInWorld): on the last of the city's own ways they stood on, never on a rock at the foot of a wall they fell down, from which the water would only bring them back to that rock (brief 436).
using UnityEngine;

public sealed class HollowFooting
{
    public const float Aside = 0.6f, Level = 1.2f;

    public Vector3 Last { get; private set; }

    public HollowFooting(Vector3 begins) => Last = begins;

    public void Begins(Vector3 at) => Last = at;

    public static bool Sunk(Vector3 at) => at.y < HollowPlan.Lake - HollowLaying.WadesTo;

    public static bool OnAWay(Vector3 at)
    {
        foreach (var w in HollowPlan.Ways)
            for (int k = 1; k < w.at.Length; k++)
            {
                Vector3 a = w.at[k - 1], along = w.at[k] - a;
                float t = Mathf.Clamp01(((at.x - a.x) * along.x + (at.z - a.z) * along.z) / Mathf.Max(1e-6f, along.x * along.x + along.z * along.z));
                var on = a + along * t;
                float off = Mathf.Sqrt((at.x - on.x) * (at.x - on.x) + (at.z - on.z) * (at.z - on.z));
                if (off < w.wide * 0.5f + Aside && Mathf.Abs(at.y - on.y) < Level) return true;
            }
        return false;
    }

    public bool SetsBack(Vector3 at, bool rests)
    {
        if (Sunk(at)) return true;
        if (rests && at.y > HollowPlan.Lake && OnAWay(at)) Last = at;
        return false;
    }
}
