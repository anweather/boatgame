using UnityEngine;

// Where lashed hulls and their beams sit, the same in play (Boat.Lash) and in the core (CoreBoat.Lash): the gap a spar
// spans, the beams spread along the shorter hull resting on the higher gunwale, and the village canoe's outrigger (B200,
// D9), a float lashed out to port on two booms.
public static class LashPlan
{
    public const float BeamMass = 18f, Reach = 3.5f, Clearance = 0.4f;
    public const int MostBeams = 4;
    public const int OutriggerBooms = 2;
    public const float OutriggerOut = 2f;

    static readonly float[] Places = { 0.6f, -0.6f, 0.2f, -0.2f };

    public static Vector3 OutriggerAt(BoatDesign canoe) => new Vector3(-OutriggerOut, 0f, 0f);

    public static float Gap(BoatDesign keep, BoatDesign join) => keep.beam * 0.5f + join.beam * 0.5f + Clearance;

    public static float Farthest(BoatDesign keep, BoatDesign join) => keep.beam * 0.5f + join.beam * 0.5f + Reach;

    public static Vector3 Placed(BoatDesign keep, BoatDesign join, Vector3 local)
    {
        float side = local.x < 0f ? -1f : 1f;
        return new Vector3(side * Mathf.Max(Mathf.Abs(local.x), Gap(keep, join)), 0f, Mathf.Clamp(local.z, -keep.length * 0.3f, keep.length * 0.3f));
    }

    public static Vector3 BeamAt(BoatDesign root, BoatDesign other, Vector3 otherAt, int n)
    {
        float half = Mathf.Min(root.length, other.length) * 0.5f;
        float z = otherAt.z + Places[Mathf.Min(n, Places.Length - 1)] * half;
        float top = Mathf.Max(Gunwale(root, z), Gunwale(other, z - otherAt.z)) + 0.06f;
        return new Vector3(otherAt.x * 0.5f, top, z);
    }

    public static float Gunwale(BoatDesign d, float z)
    {
        float u = Mathf.Clamp(z / (d.length * 0.5f), -1f, 1f);
        return d.sheer * u * u;
    }
}
