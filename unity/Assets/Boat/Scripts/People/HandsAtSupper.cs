using UnityEngine;

// The hands of whoever eats from a bowl (#595), as HandsInTown has them for work: the bowl on the left palm before the breast and a spoon that goes down into it and up to the mouth, or the bowl kept low over the lap, the right hand on the knee or, for whoever tells something, out before them; and the cook's ladle from the hand into the pot, wherever the hand goes round (Ladle).
public static class HandsAtSupper
{
    public static bool Lays(HandJob job) => job is HandJob.Ladle or HandJob.Sup or HandJob.BowlLow or HandJob.BowlTells;

    public const float CookOff = 0.66f;

    public static (Vector3 at, Quaternion turn) Ladle(PersonPose p)
    {
        var palm = PersonThings.Palm(p, 1, 0.012f);
        return (palm, Quaternion.LookRotation(palm - new Vector3(0f, SupperThings.PotHigh + 0.05f, CookOff), Vector3.forward));
    }

    static void Bows(PersonPose p, float down)
    {
        p.Turn(PersonBones.Neck, PersonTurns.About(Vector3.right, down * 0.4f));
        p.Turn(PersonBones.Head, PersonTurns.About(Vector3.right, down * 0.6f));
        p.Solve();
    }

    public static void Lay(PersonPose p, PersonAct a, float t)
    {
        float k = p.frame.share, share = Mathf.Repeat(t / a.seconds, 1f), turn = share * 2f * Mathf.PI;
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z) * k;
        if (a.hands == HandJob.Sup)
        {
            float up = PersonTurns.Soft((share - 0.2f) / 0.25f) * PersonTurns.Soft((0.86f - share) / 0.25f);
            Bows(p, 0.3f - 0.12f * up);
            Vector3 chest = p.MarkAt(BodyMark.Chest, 1), belly = p.MarkAt(BodyMark.Belly, 1), mouth = p.MarkAt(BodyMark.Mouth, 1), bowl = Vector3.Lerp(belly, chest, 0.55f) + V(-0.035f, 0f, 0.235f);
            PersonHands.Put(p, 0, bowl, new Vector3(0.72f, 0.05f, 0.65f), Vector3.up, 0.24f, -1f, new Vector3(-0.8f, -0.8f, -0.1f));
            PersonHands.Put(p, 1, Vector3.Lerp(bowl + V(0.115f, 0.135f, -0.02f), mouth + V(0.115f, -0.015f, 0.085f), up), Vector3.Lerp(new Vector3(-0.72f, -0.62f, 0.15f), new Vector3(-0.92f, 0.12f, -0.3f), up), Vector3.Lerp(new Vector3(-0.3f, -0.4f, -0.85f), new Vector3(-0.2f, -0.45f, -0.85f), up), 0.8f, 0.012f * k, new Vector3(0.85f, -0.6f, -0.1f));
            return;
        }
        if (a.hands == HandJob.Ladle)
        {
            p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.right, 0.1f));
            p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.right, 0.12f));
            Bows(p, 0.32f + 0.06f * Mathf.Sin(turn));
            PersonHands.Put(p, 1, new Vector3(0.06f + 0.035f * Mathf.Cos(turn * 2f), 1.02f, CookOff - 0.09f + 0.035f * Mathf.Sin(turn * 2f)), new Vector3(-0.8f, -0.25f, 0.45f), new Vector3(-0.35f, -0.75f, 0.2f), 1f, 0.012f * k, new Vector3(0.8f, -0.5f, -0.2f));
            PersonHands.Put(p, 0, p.at[PersonBones.Thigh(0)] + V(-0.075f, 0.13f, 0.045f), new Vector3(0.55f, -0.35f, 0.6f), new Vector3(1f, 0f, -0.35f), 0.3f, -1f, new Vector3(-1f, 0f, -0.5f));
            return;
        }
        Bows(p, a.hands == HandJob.BowlTells ? 0.02f : 0.06f + 0.05f * Mathf.Sin(turn));
        var lap = PersonHands.LapOf(p);
        PersonHands.Put(p, 0, lap + V(-0.05f, 0.075f, 0.06f), new Vector3(0.7f, 0f, 0.7f), Vector3.up, 0.24f);
        if (a.hands == HandJob.BowlLow)
        {
            PersonHands.OnKnee(p, 1, 0.7f);
            return;
        }
        var breast = p.MarkAt(BodyMark.Chest, 1);
        PersonHands.Put(p, 1, breast + V(0.17f + 0.03f * Mathf.Sin(turn), -0.1f + 0.05f * Mathf.Sin(turn * 2f), 0.26f + 0.03f * Mathf.Cos(turn)), new Vector3(-0.15f, 0.3f, 1f), new Vector3(-0.45f, 0.85f, 0f), 0.16f, -1f, new Vector3(0.8f, -1f, 0f));
    }
}
