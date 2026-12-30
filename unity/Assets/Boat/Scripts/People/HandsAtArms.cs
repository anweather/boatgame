using UnityEngine;

// How a guard and an archer hold themselves (#1824, ActsAtArms), as PersonHands has it for a village's people: the right hand on a spear set down beside the foot and the head turning slowly; or the whole body turned side on, the bow raised, the string drawn to the cheek, held and let go.
public static class HandsAtArms
{
    static Quaternion About(float x, float y, float z) => Quaternion.Euler(x, y, z);

    static float Ease(float from, float to, float x) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((x - from) / (to - from)));

    public static bool Lays(HandJob job) => job is HandJob.Guard or HandJob.Loose;

    public static void Lay(PersonPose p, PersonAct a, float t)
    {
        float u = Mathf.Repeat(t / a.seconds, 1f);
        if (a.hands == HandJob.Guard) Guards(p, u);
        else Looses(p, u);
    }

    static void Guards(PersonPose p, float u)
    {
        float k = p.frame.share, w = 2f * Mathf.PI * u;
        p.turned[PersonBones.Chest] = About(0.7f * Mathf.Sin(w), 0f, 0f) * p.turned[PersonBones.Chest];
        p.turned[PersonBones.Head] = About(0f, 24f * Mathf.Sin(w) * Mathf.Abs(Mathf.Sin(w)), 0f) * p.turned[PersonBones.Head];
        p.Solve();
        PersonHands.Put(p, 1, p.at[PersonBones.UpperArm(1)] + new Vector3(0.12f, -0.14f, 0.3f) * k, new Vector3(-0.9f, 0.1f, 0.35f), new Vector3(-0.35f, 0f, -0.9f), 1.1f, 0.018f, new Vector3(1f, -0.6f, -0.3f));
        PersonHands.Put(p, 0, p.at[PersonBones.UpperArm(0)] + new Vector3(-0.1f, -0.52f, 0.05f) * k, new Vector3(-0.1f, -1f, 0.12f), new Vector3(1f, 0f, 0f), 0.3f, -1f, new Vector3(-0.5f, 0f, -1f));
    }

    static void Looses(PersonPose p, float u)
    {
        float k = p.frame.share, nocks = Ease(0.05f, 0.2f, u) - Ease(0.9f, 1f, u), raised = Ease(0.22f, 0.36f, u) - Ease(0.72f, 0.88f, u), drawn = Ease(0.34f, 0.5f, u) - Ease(0.6f, 0.615f, u);
        p.turned[PersonBones.Hips] = About(0f, 62f, 0f) * p.turned[PersonBones.Hips];
        p.turned[PersonBones.Neck] = About(0f, -26f, 0f) * p.turned[PersonBones.Neck];
        p.turned[PersonBones.Head] = About(0f, -30f, 0f) * p.turned[PersonBones.Head];
        p.Solve();
        Vector3 bow = Vector3.Lerp(new Vector3(-0.05f, 1.02f, 0.42f), new Vector3(-0.02f, 1.44f, 0.72f), raised) * k, rest = Vector3.Lerp(new Vector3(0.24f, 0.86f, 0.05f) * k, bow + new Vector3(0.05f, 0f, -0.16f) * k, nocks), full = new Vector3(0.06f, 1.47f, 0.06f) * k;
        PersonHands.Put(p, 0, bow, new Vector3(0.75f, 0.1f, 0.6f), new Vector3(0.6f, 0f, -0.8f), 1.1f, 0.016f, new Vector3(-0.6f, -0.7f, 0f));
        PersonHands.Put(p, 1, Vector3.Lerp(rest, full, drawn), new Vector3(-0.75f, 0.05f, 0.65f), new Vector3(-0.5f, 0.1f, -0.85f), 0.7f * nocks + 0.3f, -1f, new Vector3(0.6f, 0.25f, -1f));
    }
}
