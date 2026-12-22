using UnityEngine;

// What hangs inside a village hut, as plain sums (D6, R47, from Village): its rafters from the wall's top to the thatch's peak, the fishing net on its stick hung from one, its cords and rows, and the bundle of flax leaves hung from another, each leaf's lean and length from the world's seed.
public static class HutInside
{
    public const int Rafters = 8;

    public static void Rafter(HutPlan.Hut h, int k, out Vector3 foot, out Vector3 knee, out Vector3 top)
    {
        var at = h.middle;
        var way = Quaternion.Euler(0f, h.doorTo + (k + 0.5f) * 360f / Rafters, 0f) * Vector3.forward;
        float mid = h.RoofReach * 0.5f;
        foot = at + way * (h.r - 0.08f);
        foot.y = VillageLights.RoofAt(h, h.r - 0.08f) - 0.1f;
        knee = at + way * mid;
        knee.y = VillageLights.RoofAt(h, mid) - 0.12f;
        top = at + way * 0.15f;
        top.y = VillageLights.RoofAt(h, 0.15f) - 0.15f;
    }

    public static void Net(HutPlan.Hut h, Vector3 netAt, out Vector3 stick, out Vector3 along)
    {
        var at = h.middle;
        var outward = netAt - new Vector3(at.x, netAt.y, at.z);
        along = Vector3.Cross(Vector3.up, outward).normalized;
        stick = netAt + Vector3.down * 0.3f;
    }

    public static void NetCord(Vector3 stick, Vector3 along, int k, out Vector3 from, out Vector3 to)
    {
        from = stick + along * (-0.42f + k * 0.14f);
        float sag = 0.06f * Mathf.Sin(k / 6f * Mathf.PI);
        to = from + Vector3.down * (0.75f + sag);
    }

    public static void NetRow(Vector3 stick, Vector3 along, int k, out Vector3 from, out Vector3 to)
    {
        var row = stick + Vector3.down * (k * 0.14f);
        from = row - along * 0.42f;
        to = row + along * 0.42f;
    }

    public static Vector3 FlaxLeaf(int seed, int i, int k, Vector3 tie)
    {
        float turn = k * 40f + i * 13f, spread = 0.04f + 0.05f * Hash(seed, i * 11 + k + 200), length = 0.65f + 0.2f * Hash(seed, i * 11 + k + 220);
        var lean = Quaternion.Euler(0f, turn, 0f) * Vector3.forward * spread;
        return tie + lean * 2f + Vector3.down * length;
    }

    static float Hash(int seed, int i) => Seeded.Sine(seed * 131 + i);
}
