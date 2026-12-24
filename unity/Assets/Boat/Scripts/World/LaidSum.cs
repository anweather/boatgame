// The lamps' light on one corner by their groups while it is summed: a few groups are held apart, what more there is goes with the brightest, and at the end the two brightest are kept, the rest with the second, so that a lid that goes down or a street gone dark takes its own light with it.
using UnityEngine;

public sealed class LaidSum
{
    const int Held = 6;

    readonly int[] group = new int[Held];
    readonly Vector3[] light = new Vector3[Held];
    public readonly int[] stack = new int[RayTree.Deepest];
    int count;
    public Vector3 way;

    public void Clear()
    {
        count = 0;
        way = Vector3.zero;
    }

    public void Add(int of, Vector3 lit)
    {
        if (lit.x + lit.y + lit.z <= 0f) return;
        for (int i = 0; i < count; i++)
            if (group[i] == of)
            {
                light[i] += lit;
                return;
            }
        if (count == Held)
        {
            int most = Brightest(-1);
            light[most] += lit;
            return;
        }
        (group[count], light[count]) = (of, lit);
        count++;
    }

    int Brightest(int but)
    {
        int best = -1;
        for (int i = 0; i < count; i++)
            if (i != but && (best < 0 || LaidLight.Bright(light[i]) > LaidLight.Bright(light[best]))) best = i;
        return best;
    }

    public Laid Two()
    {
        var laid = new Laid();
        if (count == 0) return laid;
        int one = Brightest(-1), two = Brightest(one);
        (laid.first, laid.firstGroup) = (light[one], group[one]);
        if (two >= 0) (laid.second, laid.secondGroup) = (light[two], group[two]);
        for (int i = 0; i < count; i++)
            if (i != one && i != two) laid.second += light[i];
        float whole = LaidLight.Bright(laid.Lamps);
        laid.way = whole > 0f ? way / whole : Vector3.zero;
        return laid;
    }
}
