using UnityEngine;

// Where a villager's hands go in the acts of the crossing (#1631, ActsAboard), as PersonHands has it for a village's: round the fire's pot, over the head with it, out to a neighbour, on the rail, flat on the deck as she heels, along a line, under the knees of somebody borne on the back.
public static class HandsAboard
{
    public const float OutToTheRudder = 0.29f, RudderHigh = 0.16f, RudderBack = -0.09f;

    public const float HaulsFor = 2.2f, SwingHigh = 1.12f, SwingOut = 0.5f, ArmsApart = 0.66f, BendsOver = 0.5f, GivesAhead = 0.4f, TrailsLean = 0.7f, TrailsOut = 0.44f, TrailsDown = -0.42f;

    static readonly Vector3 HaulsFrom = new(0.08f, 0.17f, 0.44f), HaulsTo = new(0.08f, 0.14f, 0.4f);

    public static float Hauls(float t) => PersonTurns.Soft((t - 0.45f) / 0.7f);

    public static float HaulsFromTheEdge(float t) => Mathf.Lerp(0.59f, 0.87f, Hauls(t));

    public static Vector3 HaulsAt(float t, float share) => Vector3.Lerp(HaulsFrom, HaulsTo, Hauls(t)) * share;

    public const float RisesFrom = 0.3f, RisesFor = 0.75f;

    static readonly Vector3 armsUp = new(0.04f, 0.38f, 0.34f), armsAhead = new(0.05f, 0.47f, 0.13f);

    public static float Rises(float t) => PersonTurns.Soft((t - RisesFrom) / RisesFor);

    public static Vector3 HauledArm(float t) => Vector3.Lerp(armsUp, armsAhead, Rises(t));

    static void Legs(PersonPose p, float k, float bent, float swing, float apart)
    {
        for (int s = 0; s < 2; s++)
        {
            var hip = p.at[PersonBones.Thigh(s)];
            float kick = Mathf.Sin(swing + s * Mathf.PI);
            p.Leg(s, hip + new Vector3(Side(s) * apart * k, -(0.97f - bent - 0.04f * kick) * p.frame.LegLength(0), (0.13f * kick - 0.4f * bent) * k), new Vector3(Side(s) * 0.2f, 0f, 1f), PersonTurns.About(Vector3.right, 0.9f));
        }
    }

    static float Side(int s) => s == 0 ? -1f : 1f;

    public static void Lay(PersonPose p, PersonAct a, float t)
    {
        float k = p.frame.share, turn = t / Mathf.Max(0.1f, a.seconds) * 2f * Mathf.PI;
        Vector3 belly = p.MarkAt(BodyMark.Belly, 1), chest = p.MarkAt(BodyMark.Chest, 1), mouth = p.MarkAt(BodyMark.Mouth, 1), crown = p.MarkAt(BodyMark.Crown, 1), lap = PersonHands.LapOf(p);
        bool stands = a.posture is Posture.Stand or Posture.Go;
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z) * k;
        void Round(Vector3 middle, float half)
        {
            for (int s = 0; s < 2; s++) PersonHands.Put(p, s, middle + V(Side(s) * half, 0f, 0f), new Vector3(-Side(s) * 0.2f, 0f, 0.95f), new Vector3(-Side(s), 0.25f, 0f), 0.3f);
        }
        void Low(int s) => PersonHands.Put(p, s, p.at[PersonBones.Thigh(s)] + V(Side(s) * 0.12f, -0.04f, 0.04f), new Vector3(0f, -1f, 0.15f), new Vector3(-Side(s), 0f, 0f), 0.35f);
        switch (a.hands)
        {
            case HandJob.Pot:
                Round(stands ? belly + V(0f, 0.08f, 0.2f) : a.posture == Posture.KneesUp ? chest + V(0f, -0.04f, 0.2f) : lap + V(0f, 0.12f, 0.06f), 0.105f);
                break;
            case HandJob.PotClose:
                Round(mouth + V(0f, -0.17f, 0.17f), 0.105f);
                break;
            case HandJob.BlowsLow:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, new Vector3(Side(s) * 0.17f * k, 0.13f * k, mouth.z + 0.16f * k), new Vector3(-Side(s) * 0.4f, -0.2f, 0.9f), new Vector3(-Side(s), 0.15f, 0f), 0.3f);
                break;
            case HandJob.PotHigh:
                Round(crown + V(0f, 0.16f, 0.1f), 0.105f);
                break;
            case HandJob.PassLeft:
            case HandJob.PassRight:
            {
                float x = a.hands == HandJob.PassLeft ? -1f : 1f;
                p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.up, x * 0.35f));
                p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.up, x * 0.25f));
                p.Solve();
                var at = p.MarkAt(BodyMark.Chest, 1) + V(x * 0.3f, -0.08f, 0.2f);
                PersonHands.Put(p, 0, at + V(-0.09f, 0f, 0.03f), new Vector3(x * 0.6f + 0.2f, 0f, 0.7f), new Vector3(1f, 0.25f, 0f), 0.25f);
                PersonHands.Put(p, 1, at + V(0.09f, 0f, 0.03f), new Vector3(x * 0.6f - 0.2f, 0f, 0.7f), new Vector3(-1f, 0.25f, 0f), 0.25f);
                break;
            }
            case HandJob.BowlUp:
            {
                float u = PersonTurns.Soft((Mathf.Repeat(t, a.seconds) - 1.6f) / 0.9f) * PersonTurns.Soft((a.seconds - 1.6f - Mathf.Repeat(t, a.seconds)) / 0.9f);
                Round(Vector3.Lerp(lap + V(0f, 0.14f, 0.06f), mouth + V(0f, -0.05f, 0.09f), u), 0.075f);
                break;
            }
            case HandJob.Steady:
                for (int s = 0; s < 2; s++)
                {
                    float floor = a.posture == Posture.Seat ? p.at[PersonBones.Thigh(s)].y - 0.06f * k : 0.03f * k;
                    PersonHands.Put(p, s, new Vector3(p.at[PersonBones.Thigh(s)].x + Side(s) * 0.2f * k, floor, p.at[PersonBones.Hips].z + (s == 0 ? 0.02f : -0.08f) * k), new Vector3(Side(s) * 0.5f, 0f, 0.6f), Vector3.down, 0.1f, -1f, new Vector3(Side(s), 0.2f, -0.6f));
                }
                break;
            case HandJob.Rail:
            case HandJob.RailHard:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, new Vector3(Side(s) * (a.hands == HandJob.Rail ? 0.16f : 0.3f) * k, Mathf.Min(1.02f, 0.8f * p.frame.height), 0.43f), new Vector3(-Side(s) * 0.7f, 0f, 0.7f), Vector3.down, a.hands == HandJob.Rail ? 0.4f : 1f);
                break;
            case HandJob.Point:
                if (stands) Low(0);
                else PersonHands.OnKnee(p, 0);
                PersonHands.Put(p, 1, p.at[PersonBones.UpperArm(1)] + V(-0.02f, 0.09f + 0.012f * Mathf.Sin(turn), 0.68f), new Vector3(-0.08f, 0.12f, 1f), new Vector3(-0.8f, -0.6f, 0f), 0.35f, -1f, new Vector3(0.25f, -1f, 0f));
                break;
            case HandJob.Swims:
                Legs(p, k, 0.06f, turn * 2f, 0.05f);
                for (int s = 0; s < 2; s++)
                {
                    float stroke = turn + s * Mathf.PI, reach = Mathf.Cos(stroke), lift = Mathf.Sin(stroke);
                    PersonHands.Put(p, s, p.at[PersonBones.UpperArm(s)] + V(Side(s) * (0.05f + 0.07f * (1f - reach)), 0.12f + 0.27f * reach, 0.31f + 0.1f * reach + 0.05f * lift), new Vector3(-Side(s) * 0.1f, 0.85f, 0.5f), new Vector3(0f, -0.5f, 0.85f), 0.12f, -1f, new Vector3(Side(s), -0.4f, -0.2f));
                }
                break;
            case HandJob.HangsOn:
                Legs(p, k, 0.1f, turn, 0.07f);
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, p.at[PersonBones.UpperArm(s)] + V(-Side(s) * 0.02f, 0.02f + 0.012f * Mathf.Sin(turn), 0.38f), new Vector3(-Side(s) * 0.35f, 0f, 0.95f), Vector3.down, 0.3f, -1f, new Vector3(Side(s), -0.7f, -0.1f));
                break;
            case HandJob.Hauled:
                Legs(p, k, 0.16f, turn * 2f, 0.06f);
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, p.at[PersonBones.UpperArm(s)] + V(-Side(s) * HauledArm(t).x, HauledArm(t).y, HauledArm(t).z), new Vector3(-Side(s) * 0.1f, 0.5f, 0.86f), new Vector3(Side(s) * 0.4f, -0.8f, 0.3f), 0.75f, -1f, new Vector3(Side(s), -0.6f, 0f));
                break;
            case HandJob.HaulsIn:
                p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.right, BendsOver));
                p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.right, BendsOver * 0.6f));
                p.Turn(PersonBones.Head, PersonTurns.About(Vector3.right, -BendsOver));
                p.Solve();
                for (int s = 0; s < 2; s++)
                {
                    var at = HaulsAt(t, k);
                    PersonHands.Put(p, s, new Vector3(Side(s) * at.x, at.y, at.z), new Vector3(-Side(s) * 0.25f, -0.55f, 0.8f), new Vector3(-Side(s) * 0.9f, -0.3f, 0f), 0.85f, -1f, new Vector3(Side(s), 0.2f, -0.5f));
                }
                break;
            case HandJob.ByTheArms:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, p.at[PersonBones.UpperArm(s)] + V(s == 1 ? 0.09f : -0.02f, -0.17f + 0.006f * Mathf.Sin(turn), ArmsApart - 0.24f), new Vector3(s == 1 ? -0.25f : 0.25f, 0.15f, 0.95f), new Vector3(s == 1 ? -0.95f : -0.9f, -0.1f, 0.2f), 0.6f, -1f, new Vector3(Side(s) * 0.7f, -1f, 0f));
                break;
            case HandJob.Gives:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, chest + V(Side(s) * 0.15f, -0.13f + 0.005f * Mathf.Sin(turn), GivesAhead), new Vector3(-Side(s) * 0.35f, 0.05f, 0.95f), new Vector3(-Side(s) * 0.8f, 0.6f, 0f), 0.3f, -1f, new Vector3(Side(s) * 0.6f, -1f, 0f));
                break;
            case HandJob.Swings:
                for (int s = 0; s < 2; s++)
                {
                    PersonHands.Put(p, s, new Vector3(Side(s) * 0.115f, SwingHigh * p.frame.height / 1.7f, SwingOut * k), new Vector3(-Side(s) * 0.15f, 0.3f, 0.95f), new Vector3(-Side(s), 0f, 0.1f), 0.25f, -1f, new Vector3(Side(s), -0.7f, -0.1f));
                    float step = Mathf.Max(0f, Mathf.Sin(turn + s * Mathf.PI));
                    p.Leg(s, new Vector3(Side(s) * 0.13f * k, p.frame.Ankle(s) + 0.05f * step * k, (s == 0 ? 0.06f : -0.1f) * k), new Vector3(Side(s) * 0.3f, 0.1f, 1f), PersonTurns.About(Vector3.up, Side(s) * 0.3f));
                }
                break;
            case HandJob.Swung:
                Legs(p, k, 0.08f, turn, 0.12f);
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, p.at[PersonBones.UpperArm(s)] + V(Side(s) * 0.02f, 0.06f, 0.36f), new Vector3(-Side(s) * 0.2f, 0.1f, 0.95f), Vector3.down, 0.35f, -1f, new Vector3(Side(s), -0.6f, 0f));
                break;
            case HandJob.Pulls:
            {
                float u = PersonTurns.Soft((Mathf.Repeat(t, a.seconds) - 0.9f) / 1.1f) * PersonTurns.Soft((a.seconds - Mathf.Repeat(t, a.seconds)) / 0.5f);
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, V(Side(s) * 0.03f, 0.12f + 0.07f * s + 0.33f * u, 0.52f - 0.1f * u), new Vector3(-Side(s) * 0.8f, -0.1f, 0.55f), new Vector3(-Side(s) * 0.4f, 0f, -0.9f), 1f);
                break;
            }
            case HandJob.OnTheRudder:
                p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.forward, -0.24f));
                p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.up, 0.2f));
                p.Solve();
                PersonHands.OnKnee(p, 0);
                PersonHands.Put(p, 1, new Vector3(OutToTheRudder, RudderHigh, RudderBack + 0.012f * Mathf.Sin(turn)), new Vector3(0.7f, -0.1f, 0.6f), Vector3.down, 0.6f, -1f, new Vector3(0.5f, -1f, -0.2f));
                break;
            case HandJob.Trails:
                p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.forward, -TrailsLean));
                p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.forward, -TrailsLean * 0.6f));
                p.Turn(PersonBones.Head, PersonTurns.About(Vector3.forward, TrailsLean * 0.5f) * PersonTurns.About(Vector3.up, 0.5f));
                p.Solve();
                PersonHands.OnKnee(p, 0);
                PersonHands.Put(p, 1, new Vector3(TrailsOut * k, TrailsDown, (0.08f + 0.03f * Mathf.Sin(turn)) * k), new Vector3(0.25f, -0.8f, -0.5f), new Vector3(-0.3f, 0f, 1f), 0.15f, -1f, new Vector3(0.6f, 0.4f, -0.6f));
                break;
            case HandJob.Curl:
                PersonHands.Put(p, 1, mouth + V(0.05f, -0.03f, 0.02f), new Vector3(-0.2f, 0.9f, -0.2f), new Vector3(-0.9f, 0f, -0.3f), 0.3f, -1f, new Vector3(0.2f, -0.6f, 0.8f));
                PersonHands.Put(p, 0, chest + V(0.02f, -0.06f, 0.17f), new Vector3(0.7f, 0.3f, 0.3f), new Vector3(0f, -0.2f, -1f), 0.5f, -1f, new Vector3(-0.3f, -0.6f, 0.8f));
                break;
            case HandJob.Asleep:
            {
                var knees = (p.at[PersonBones.Shin(0)] + p.at[PersonBones.Shin(1)]) * 0.5f;
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, knees + V(Side(s) * 0.02f, -0.1f + 0.05f * s, 0.12f), new Vector3(-Side(s), -0.35f, 0.1f), Vector3.back, 0.45f, -1f, new Vector3(Side(s), -0.7f, -0.2f));
                break;
            }
            case HandJob.Nods:
            case HandJob.LeansAsleep:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, lap + V(Side(s) * 0.035f, s * 0.026f, 0f), new Vector3(-Side(s), -0.12f, 0.35f), new Vector3(0f, -1f, -0.15f), 0.32f);
                break;
            case HandJob.Hug:
                PersonHands.Put(p, 0, belly + V(0.02f, 0.09f, 0.18f), new Vector3(1f, 0.1f, 0.1f), Vector3.back, 0.35f, -1f, new Vector3(-1f, -0.5f, 0f));
                PersonHands.Put(p, 1, belly + V(-0.01f, 0.19f, 0.18f), new Vector3(-1f, 0.1f, 0.1f), Vector3.back, 0.35f, -1f, new Vector3(1f, -0.5f, 0f));
                break;
            case HandJob.HangLeft:
            case HandJob.HangRight:
            {
                int s = a.hands == HandJob.HangLeft ? 0 : 1;
                PersonHands.Put(p, s, p.at[PersonBones.UpperArm(s)] + V(Side(s) * 0.15f, -0.52f, 0.03f), new Vector3(Side(s) * 0.15f, -0.9f, 0.2f), new Vector3(-Side(s), 0f, 0f), 1.1f);
                break;
            }
            case HandJob.GivesArm:
                PersonHands.Put(p, 0, belly + V(-0.2f, 0.06f, 0.24f), new Vector3(0.1f, 0.1f, 1f), new Vector3(1f, 0.2f, 0f), 0.6f);
                break;
            case HandJob.TakesArm:
                PersonHands.Put(p, 1, belly + V(0.3f, 0.08f, 0.16f), new Vector3(0.75f, 0f, 0.5f), Vector3.down, 0.8f);
                break;
            case HandJob.Bears:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, p.at[PersonBones.Hips] + V(Side(s) * 0.24f, 0.04f, 0.02f), new Vector3(Side(s) * 0.3f, 0f, -0.9f), Vector3.up, 0.4f, -1f, new Vector3(Side(s), -0.3f, -0.9f));
                break;
            case HandJob.Neck:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, chest + V(-Side(s) * 0.05f, 0.06f + 0.03f * s, 0.44f), new Vector3(-Side(s) * 0.8f, -0.3f, 0.3f), Vector3.back, 0.4f, -1f, new Vector3(Side(s), -0.3f, 0.4f));
                break;
            case HandJob.Wade:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, chest + V(Side(s) * (0.34f + 0.03f * Mathf.Sin(turn + s)), -0.05f + 0.05f * Mathf.Sin(turn + 2f * s), 0.12f), new Vector3(Side(s) * 0.6f, 0f, 0.7f), Vector3.down, 0.2f, -1f, new Vector3(Side(s), -0.5f, -0.3f));
                break;
            case HandJob.Line:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, new Vector3(0.05f * k, chest.y + 0.06f * k, chest.z + (0.34f + 0.13f * Mathf.Sin(turn + s * Mathf.PI)) * k), new Vector3(-Side(s) * 0.8f, 0f, 0.3f), Vector3.down, 1.1f);
                break;
            case HandJob.Load:
                PersonHands.Put(p, 1, crown + V(0.17f, 0.1f, 0.02f), new Vector3(-0.25f, 0.95f, 0.1f), new Vector3(-1f, -0.2f, 0f), 0.22f, -1f, new Vector3(1f, 0.1f, 0.15f));
                PersonHands.Put(p, 0, new Vector3(0f, chest.y + 0.05f * k, chest.z + (0.32f + 0.1f * Mathf.Sin(turn)) * k), new Vector3(0.8f, 0f, 0.3f), Vector3.down, 1.1f);
                break;
            case HandJob.Rungs:
                for (int s = 0; s < 2; s++) PersonHands.Put(p, s, chest + V(Side(s) * 0.12f, 0.16f + 0.13f * Mathf.Sin(turn + s * Mathf.PI), 0.27f), new Vector3(-Side(s) * 0.3f, 0.5f, 0.8f), Vector3.down, 1.1f);
                for (int s = 0; s < 2; s++) p.Leg(s, new Vector3(Side(s) * 0.09f * k, p.frame.Ankle(s) + (0.17f - 0.17f * Mathf.Sin(turn + s * Mathf.PI)) * k, 0.16f * k), new Vector3(Side(s) * 0.25f, 0.2f, 1f), PersonTurns.About(Vector3.right, -0.1f));
                break;
        }
    }
}
