using System.Linq;
using UnityEngine;

// The clover knot of three loops with one saffron tail, and a shell hung from it on three cords: what somebody left on the made starting cay (Land/CayCamp) and what hangs at the first landfall's stall (NearVillageWorks), drawn by the same lines so a crew can know the one by the other. Nobody in the game says so.
public static class CloverKnot
{
    public const string Cord = CityLooks.OldRope, Tail = CityLooks.Saffron;
    public const float Thick = 0.17f;

    public static Vector3[] Line(int parts = 48)
    {
        var line = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++)
        {
            float t = 2f * Mathf.PI * i / parts;
            line[i] = new Vector3(Mathf.Sin(t) + 2f * Mathf.Sin(2f * t), Mathf.Cos(t) - 2f * Mathf.Cos(2f * t), -Mathf.Sin(3f * t) * 0.55f) / 3f;
        }
        return line;
    }

    public static void Tie(Grown g, Vector3 at, Quaternion facing, float round, string cord = Cord, string tail = Tail)
    {
        g.Tube(Line().Select(p => at + facing * (p * round)).ToArray(), _ => round * Thick * 0.5f, 5, (_, _) => cord, null, false);
        foreach (float s in new[] { -1f, 1f })
            g.Tube(new[] { at + facing * new Vector3(s * 0.1f * round, -0.3f * round, 0f), at + facing * new Vector3(s * 0.3f * round, -1.3f * round, 0.1f * round), at + facing * new Vector3(s * 0.22f * round, -2.1f * round, 0f) }, _ => round * Thick * 0.42f, 4, (_, _) => s < 0f ? tail : cord);
    }

    public static void ThreeCords(Grown g, Vector3 from, Vector3 shell, float round, float thick, string cord = Cord)
    {
        for (int k = 0; k < 3; k++) RigShapes.Line(g, from, shell + Quaternion.Euler(0f, 120f * k, 0f) * Vector3.forward * round, 0f, thick, 1, cord, 3);
    }
}
