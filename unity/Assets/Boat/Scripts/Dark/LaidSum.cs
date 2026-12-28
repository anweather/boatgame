// The lamps' light on one corner by their groups while it is summed: a few groups are held apart, what more there is goes with the brightest, and at the end two are kept: the two brightest, or, where many mix (the far rock of a hall), the brightest if it leads and all the others as everybody's (group nought, as bright as the groups are together), so that a lid that goes down or a street gone dark takes its own light with it and leaves no patches on the far rock. A lamp's own group is one or more.
using UnityEngine;

public sealed class LaidSum
{
    public const int Everybodys = 0;
    public const float Mixed = 0.08f, Leads = 0.55f;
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

    public LaidOne Two()
    {
        var laid = new LaidOne();
        if (count == 0) return laid;
        int one = Brightest(-1), two = Brightest(one);
        var all = Vector3.zero;
        for (int i = 0; i < count; i++) all += light[i];
        (laid.first, laid.firstGroup) = (light[one], group[one]);
        if (two >= 0) (laid.second, laid.secondGroup) = (light[two], group[two]);
        if (LaidLight.Bright(all - laid.Lamps) > Mixed * LaidLight.Bright(all)) (laid.second, laid.secondGroup) = (all - laid.first, Everybodys);
        else if (count > 2) laid.second = all - laid.first;
        if (laid.secondGroup == Everybodys && LaidLight.Bright(laid.first) < Leads * LaidLight.Bright(all)) (laid.first, laid.firstGroup, laid.second) = (all, Everybodys, Vector3.zero);
        float whole = LaidLight.Bright(laid.Lamps);
        laid.way = whole > 0f ? way / whole : Vector3.zero;
        return laid;
    }
}
