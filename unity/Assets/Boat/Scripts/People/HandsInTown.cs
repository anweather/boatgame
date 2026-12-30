using UnityEngine;

// Where the hands of a great city's people go in the acts of the town (#562, ActsInTown), as PersonHands has it for a village's: the right hand round a staff that stands beside the foot, or shut on what hangs from it, the other left to the walk; or both under a load before the belly.
public static class HandsInTown
{
    public static bool Lays(HandJob job) => job is HandJob.Staff or HandJob.Pail or HandJob.Tote;

    static float Side(int s) => s == 0 ? -1f : 1f;

    public static void Lay(PersonPose p, PersonAct a, float t)
    {
        float k = p.frame.share, turn = t / a.seconds * 2f * Mathf.PI;
        bool goes = a.posture == Posture.Go;
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z) * k;
        if (!goes)
        {
            p.Turn(PersonBones.Head, PersonTurns.About(Vector3.up, 0.3f * Mathf.Sin(turn) * Mathf.Abs(Mathf.Sin(turn))));
            p.Solve();
        }
        void Hangs(int s, float shut) => PersonHands.Put(p, s, p.at[PersonBones.UpperArm(s)] + V(Side(s) * 0.1f, -0.53f, 0.04f), new Vector3(Side(s) * 0.05f, -1f, 0.12f), new Vector3(-Side(s), 0f, -0.1f), shut, -1f, new Vector3(Side(s) * 0.6f, 0f, -1f));
        switch (a.hands)
        {
            case HandJob.Staff:
                PersonHands.Put(p, 1, p.at[PersonBones.UpperArm(1)] + V(0.13f, -0.2f, 0.27f + (goes ? 0.05f * Mathf.Sin(turn) : 0f)), new Vector3(-0.9f, 0.1f, 0.35f), new Vector3(-0.35f, 0f, -0.9f), 1.1f, 0.018f, new Vector3(1f, -0.6f, -0.3f));
                if (!goes) Hangs(0, 0.35f);
                break;
            case HandJob.Pail:
                Hangs(1, 1.1f);
                if (!goes) PersonHands.Put(p, 0, p.at[PersonBones.Thigh(0)] + V(-0.075f, 0.13f, 0.045f), new Vector3(0.55f, -0.35f, 0.6f), new Vector3(1f, 0f, -0.35f), 0.3f, -1f, new Vector3(-1f, 0f, -0.5f));
                break;
            default:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, p.MarkAt(BodyMark.Belly, 1) + V(Side(s) * 0.17f, 0.01f, 0.2f), new Vector3(-Side(s) * 0.35f, 0f, 0.9f), new Vector3(-Side(s) * 0.6f, 0.8f, 0f), 0.3f, -1f, new Vector3(Side(s), -0.7f, -0.4f));
                break;
        }
    }
}
