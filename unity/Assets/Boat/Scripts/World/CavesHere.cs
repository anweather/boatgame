// A cave with water and air of its own (the two ways to the city in the cave, -hollow-ways): where it lies the sea answers with the cave's water in place of its own, so that a hull, an oar or a thing afloat asks the one sea it always asked and is carried by a river underground as by any current; and its air in place of the wind, so that a flame leans in the draught. Nobody gives one unless its switch is on, and then the sea asks one empty hand.
using UnityEngine;

public interface ICaveHere
{
    bool Holds(Vector3 at);
    bool Water(Vector3 at, out float level, out Vector3 flow);
    Vector3 Air(Vector3 at);
}

public static class CavesHere
{
    static ICaveHere here;

    public static ICaveHere Given => here;

    public static void Give(ICaveHere cave) => here = cave;

    public static void Take(ICaveHere cave)
    {
        if (here == cave) here = null;
    }

    public static ICaveHere At(Vector3 at) => here != null && here.Holds(at) ? here : null;

    public static bool Water(Vector3 at, out float level, out Vector3 flow)
    {
        level = 0f;
        flow = Vector3.zero;
        return here != null && here.Holds(at) && here.Water(at, out level, out flow);
    }

    public static void Over(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        if (here == null) return;
        for (int i = 0; i < n; i++)
            if (Water(places[i], out float level, out var flow)) (height[i], velocity[i]) = (level, flow);
    }

    public static void Unbroken(Vector3[] places, int n, float[] breaking)
    {
        if (here == null) return;
        for (int i = 0; i < n; i++)
            if (here.Holds(places[i])) breaking[i] = 0f;
    }
}
