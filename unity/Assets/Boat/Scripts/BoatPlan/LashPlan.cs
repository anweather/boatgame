using UnityEngine;

// Where lashed hulls and their beams sit, the same in play (Boat.Lash) and in the core (CoreBoat.Lash): the gap a spar
// spans, the beams spread along the shorter hull resting on the higher gunwale, and the village canoe's outrigger (B200,
// D9), a float lashed out to port on two booms; and how strong a beam is, by the hull it holds out and how far (B340: a canoe's at a pair of canoes' gap, more for a heavier hull or a wider span, so two lashed rafts hold as two canoes do).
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
        return new Vector3(side * Mathf.Max(Mathf.Abs(local.x), Gap(keep, join)), FloatsAt(join) - FloatsAt(keep), Mathf.Clamp(local.z, -keep.length * 0.3f, keep.length * 0.3f));
    }

    static readonly System.Collections.Generic.Dictionary<string, float> floats = new System.Collections.Generic.Dictionary<string, float>();

    public static float FloatsAt(BoatDesign d)
    {
        string key = d.name + "/" + d.length + "/" + d.beam + "/" + d.depth + "/" + d.mass;
        lock (floats)
        {
            if (floats.TryGetValue(key, out float at)) return at;
            var (verts, tris) = HullPlan.Shell(d);
            float min = float.MaxValue, max = float.MinValue;
            foreach (var v in verts)
            {
                min = Mathf.Min(min, v.z);
                max = Mathf.Max(max, v.z);
            }
            var water = new HullWater();
            water.Load(verts.ToArray(), tris.ToArray(), max - min);
            at = water.Afloat(d.mass);
            floats[key] = at;
            return at;
        }
    }

    public const float RopedOver = 20f, RopeSlack = 0.3f, RopePeriod = 6f, RopeDamping = 0.7f, RopePartsAt = 0.5f, RopeTurn = 0.6f;

    public static bool Roped(BoatDesign keep, BoatDesign join) => keep.mass >= RopedOver * join.mass;

    public static Vector3 RopePull(Vector3 stretch, Vector3 closing, float mass)
    {
        stretch.y = 0f;
        closing.y = 0f;
        float out_ = stretch.magnitude;
        if (out_ <= RopeSlack) return Vector3.zero;
        var along = stretch / out_;
        float w = 2f * Mathf.PI / RopePeriod;
        float pull = mass * w * w * (out_ - RopeSlack) + 2f * RopeDamping * mass * w * Mathf.Max(0f, Vector3.Dot(closing, along));
        return -along * pull;
    }

    public static bool RopeParts(Vector3 pull, float mass) => pull.magnitude > RopePartsAt * mass * 9.81f;

    static readonly float CanoePair = PairLoad(BoatDesign.Canoe, Gap(BoatDesign.Canoe, BoatDesign.Canoe));

    static float PairLoad(BoatDesign other, float span) => other.mass * span;

    public static float Strength(float canoesBeam, BoatDesign other, float span) => canoesBeam * Mathf.Max(1f, PairLoad(other, Mathf.Abs(span)) / CanoePair);

    public static Vector3 BeamAt(BoatDesign root, BoatDesign other, Vector3 otherAt, int n)
    {
        float half = Mathf.Min(root.length, other.length) * 0.5f;
        float z = otherAt.z + Places[Mathf.Min(n, Places.Length - 1)] * half;
        float top = Mathf.Max(Gunwale(root, z), otherAt.y + Gunwale(other, z - otherAt.z)) + 0.06f;
        return new Vector3(otherAt.x * 0.5f, top, z);
    }

    public static float Gunwale(BoatDesign d, float z)
    {
        float u = Mathf.Clamp(z / (d.length * 0.5f), -1f, 1f);
        return d.sheer * u * u;
    }
}
