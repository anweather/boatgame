using UnityEngine;

// What the furniture kit's furniture is made of: its stuffs and wear by short names, and a run of planks laid side by side.
public static class ThingWood
{
    public const ThingStuff Wood = ThingStuff.Wood, NewWood = ThingStuff.NewWood, Log = ThingStuff.Log, Pole = ThingStuff.Pole, Rope = ThingStuff.Rope, Twine = ThingStuff.Twine, Iron = ThingStuff.Iron, Withy = ThingStuff.Withy;
    public const float Seat = ThingBody.Seat, TableTop = ThingBody.Table;

    public static Vector3 V(float x, float y, float z) => ThingBuild.V(x, y, z);

    public static void Planks(ThingBuild b, string name, ThingStuff stuff, Vector3 lo, Vector3 hi, int count, int axis, int newAt = -1)
    {
        for (int k = 0; k < count; k++)
        {
            float t0 = (float)k / count, t1 = (k + 1f) / count;
            var a = lo;
            var z = hi;
            a[axis] = Mathf.Lerp(lo[axis], hi[axis], t0) + 0.003f;
            z[axis] = Mathf.Lerp(lo[axis], hi[axis], t1) - 0.003f;
            if (k == newAt) b.Mend(m => m.Box(name, NewWood, a, z));
            else b.Box(name, stuff, a, z);
        }
    }
}
