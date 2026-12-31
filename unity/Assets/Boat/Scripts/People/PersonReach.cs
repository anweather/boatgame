using UnityEngine;

// A person's right hand brought to a thing that rests somewhere (-our-shelf, ShelfReach): to a peg over the head, a board before the breast or the ground at the feet, the body leant or bent as far as the arm is short and the heels lifted for what hangs high, and as much of it as is asked (much, 0 to 1) over whatever the body did. The place is in the body's own frame.
public static class PersonReach
{
    public const float LeansMost = 0.75f, BendsMost = 1.35f, Heels = 0.075f, LeanStep = 0.09f, Shut = 0.55f;

    static void Leans(PersonPose p, float by)
    {
        p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.right, by * 0.55f));
        p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.right, by * 0.45f));
        p.Turn(PersonBones.Neck, PersonTurns.About(Vector3.right, -by * 0.5f));
        p.Solve();
    }

    static float Far(PersonPose p, Vector3 to) => (to - p.at[PersonBones.UpperArm(1)]).magnitude - p.frame.ArmLength(1) - p.frame.palm[1].magnitude * 0.8f;

    public static void Lay(PersonPose p, Vector3 to, float much, float shut = Shut)
    {
        if (much <= 0f) return;
        var was = p.Kept();
        var hips = p.hips;
        var shoulder = p.at[PersonBones.UpperArm(1)];
        bool high = to.y > shoulder.y + 0.1f;
        if (high && Far(p, to) > 0f)
        {
            p.hips += Vector3.up * Mathf.Min(Heels, Far(p, to));
            p.Solve();
        }
        float most = to.y < p.at[PersonBones.Hips].y ? BendsMost : LeansMost;
        for (float by = 0f; by < most && Far(p, to) > 0f; by += LeanStep) Leans(p, LeanStep);
        var way = (to - p.at[PersonBones.UpperArm(1)]).normalized;
        PersonHands.Put(p, 1, to, way, high ? new Vector3(-0.55f, -0.25f, 0.8f) : new Vector3(-0.7f, -0.6f, 0.1f), shut);
        if (much >= 1f) return;
        for (int b = 0; b < was.Length; b++) p.turned[b] = PersonTurns.Mix(was[b], p.turned[b], much);
        p.hips = Vector3.Lerp(hips, p.hips, much);
        p.Solve();
    }
}
