using UnityEngine;

// What the hands of a great city's people do about the rain (#578), as HandsInTown has it for their work: a cloak swung from before the belly over the head and drawn to at the neck, a palm held out from under the eaves to feel if it still falls, arms folded to wait, the face turned up to look at the sky, a board or a basket held over the head on the run, a hood held shut, a cloth spread over a counter.
public static class HandsInRain
{
    public const float Dons = 0.86f;

    public static bool Lays(HandJob job) => job is HandJob.Dons or HandJob.PalmOut or HandJob.Folded or HandJob.SkyUp or HandJob.Over or HandJob.HoldsHood or HandJob.Spreads;

    public static float DonSeconds(PersonAct act) => act.seconds * Dons;

    static float Side(int s) => s == 0 ? -1f : 1f;

    static Vector3 Through(Vector3[] way, float[] at, float t)
    {
        int i = 0;
        while (i + 2 < at.Length && t > at[i + 1]) i++;
        return Vector3.Lerp(way[i], way[i + 1], PersonTurns.Soft((t - at[i]) / (at[i + 1] - at[i])));
    }

    static readonly float[] donned = { 0f, 0.2f, 0.42f, 0.6f, 0.82f, 1f };

    static void Nod(PersonPose p, float down, float round)
    {
        p.Turn(PersonBones.Neck, PersonTurns.About(Vector3.right, down * 0.4f));
        p.Turn(PersonBones.Head, PersonTurns.About(Vector3.up, round) * PersonTurns.About(Vector3.right, down * 0.6f));
        p.Solve();
    }

    static void Swings(PersonPose p, PersonAct a, float t)
    {
        float k = p.frame.share;
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z) * k;
        float u = Mathf.Clamp01(t / DonSeconds(a));
        Nod(p, 0.42f * Mathf.Sin(Mathf.PI * Mathf.Clamp01((u - 0.12f) / 0.6f)), 0f);
        Vector3 belly = p.MarkAt(BodyMark.Belly, 1), crown = p.MarkAt(BodyMark.Crown, 1), neck = p.at[PersonBones.Neck];
        for (int s = 0; s < 2; s++)
        {
            float x = Side(s);
            var at = Through(new[] { belly + V(x * 0.09f, 0.06f, 0.19f), belly + V(x * 0.26f, 0.2f, 0.24f), crown + V(x * 0.27f, 0.1f, 0.06f), neck + V(x * 0.21f, 0.09f, 0.04f), neck + V(x * 0.05f, -0.075f, 0.115f), p.at[PersonBones.UpperArm(s)] + V(x * 0.07f, -0.5f, 0.06f) }, donned, u);
            float up = PersonTurns.Soft((u - 0.2f) / 0.2f) * PersonTurns.Soft((0.78f - u) / 0.2f), down = PersonTurns.Soft((u - 0.82f) / 0.16f);
            var fingers = Vector3.Lerp(Vector3.Lerp(new Vector3(-x * 0.5f, 0.1f, 0.8f), new Vector3(-x * 0.35f, 0.9f, 0.1f), up), new Vector3(x * 0.05f, -1f, 0.12f), down);
            var palm = Vector3.Lerp(new Vector3(-x * 0.8f, 0f, -0.4f), new Vector3(-x, 0f, -0.1f), down);
            PersonHands.Put(p, s, at, fingers, palm, Mathf.Lerp(0.95f, 0.3f, down), -1f, new Vector3(x, -0.35f, -0.25f));
        }
    }

    public static void Lay(PersonPose p, PersonAct a, float t)
    {
        float k = p.frame.share, turn = t / a.seconds * 2f * Mathf.PI;
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z) * k;
        void Hangs(int s, float shut) => PersonHands.Put(p, s, p.at[PersonBones.UpperArm(s)] + V(Side(s) * 0.07f, -0.53f, 0.03f), new Vector3(Side(s) * 0.05f, -1f, 0.12f), new Vector3(-Side(s), 0f, -0.1f), shut, -1f, new Vector3(Side(s) * 0.6f, 0f, -1f));
        void Nods(float down, float round = 0f) => Nod(p, down, round);
        switch (a.hands)
        {
            case HandJob.Dons:
                Swings(p, a, t);
                break;
            case HandJob.PalmOut:
            {
                float held = 0.02f * Mathf.Sin(turn * 2f), looks = PersonTurns.Soft(0.5f + 1.4f * Mathf.Sin(turn));
                Nods(Mathf.Lerp(0.16f, -0.36f, looks), 0.12f * Mathf.Sin(turn));
                var chest = p.MarkAt(BodyMark.Chest, 1);
                Hangs(0, 0.3f);
                PersonHands.Put(p, 1, chest + V(0.12f, -0.07f + held, 0.42f), new Vector3(-0.12f, 0.12f, 1f), new Vector3(0f, 1f, -0.1f), 0.06f, -1f, new Vector3(0.7f, -1f, 0f));
                break;
            }
            case HandJob.Folded:
            {
                Nods(0.04f + 0.05f * Mathf.Sin(turn), 0.34f * Mathf.Sin(turn) * Mathf.Abs(Mathf.Sin(turn)));
                Vector3 chest = p.MarkAt(BodyMark.Chest, 1), belly = p.MarkAt(BodyMark.Belly, 1), middle = Vector3.Lerp(belly, chest, 0.52f);
                PersonHands.Put(p, 0, middle + V(0.105f, 0.02f, 0.085f), new Vector3(1f, 0.12f, -0.15f), new Vector3(0f, 0f, -1f), 0.32f, -1f, new Vector3(-1f, -0.7f, 0.25f));
                PersonHands.Put(p, 1, middle + V(-0.105f, -0.02f, 0.12f), new Vector3(-1f, 0.08f, -0.2f), new Vector3(0f, 0f, -1f), 0.32f, -1f, new Vector3(1f, -0.7f, 0.25f));
                break;
            }
            case HandJob.SkyUp:
            {
                float looks = PersonTurns.Soft(0.7f + 1.1f * Mathf.Sin(turn));
                Nods(Mathf.Lerp(0.02f, -0.5f, looks), 0.25f * Mathf.Sin(turn + 1f));
                PersonHands.Put(p, 0, p.at[PersonBones.Thigh(0)] + V(-0.075f, 0.13f, 0.045f), new Vector3(0.55f, -0.35f, 0.6f), new Vector3(1f, 0f, -0.35f), 0.3f, -1f, new Vector3(-1f, 0f, -0.5f));
                Hangs(1, 0.35f);
                break;
            }
            case HandJob.Over:
            {
                Nods(0.14f);
                var crown = p.MarkAt(BodyMark.Crown, 1);
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, crown + V(Side(s) * 0.2f, 0.085f + 0.012f * Mathf.Sin(turn * 2f), 0.05f), new Vector3(-Side(s) * 0.25f, 0.75f, 0.5f), new Vector3(-Side(s) * 0.4f, 0.8f, -0.2f), 0.25f, -1f, new Vector3(Side(s), -0.15f, 0.35f));
                break;
            }
            case HandJob.HoldsHood:
            {
                Nods(0.3f);
                PersonHands.Put(p, 1, p.at[PersonBones.Neck] + V(0.03f, -0.045f, 0.125f), new Vector3(-0.75f, 0.55f, 0.1f), new Vector3(-0.2f, 0f, -1f), 0.85f, -1f, new Vector3(0.75f, -1f, 0.2f));
                break;
            }
            default:
            {
                float u = 0.5f - 0.5f * Mathf.Cos(turn);
                Nods(0.3f);
                var belly = p.MarkAt(BodyMark.Belly, 1);
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, belly + V(Side(s) * Mathf.Lerp(0.14f, 0.36f, u), 0.07f + 0.13f * Mathf.Sin(Mathf.PI * u), Mathf.Lerp(0.24f, 0.36f, u)), new Vector3(Side(s) * 0.15f, -0.15f, 1f), new Vector3(-Side(s) * 0.2f, -1f, 0f), 0.35f);
                break;
            }
        }
    }
}
