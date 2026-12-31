using System.Collections.Generic;
using UnityEngine;

// Somebody in a canoe with a paddle (PaddleStroke has the stroke): on a thwart, the feet ahead in her bottom, the upper hand over the paddle's end and the lower shut on its shaft beside the hull, the trunk turning into each stroke and out of it, and the hands passing each other along the shaft when the paddle goes over to the other side; or holding a light up on its pole (LightUp), a hand shut on it. The paddle lies where the stroke has it, the hands are brought to it, and it is kept to the chest both arms hang from, for a near body breathes and looks about after its act is laid. Its acts are not among the village's (PersonActs.All), so nobody's moves are baked for them until somebody is afloat; whoever draws a paddler asks for them by Rows.
public static class PaddlingHands
{
    public const string Paddling = "paddling, on a seat", LightUp = "a light held up on its pole, on a seat";

    public static readonly Vector3 PoleHeldAt = new(0.14f, 0.72f, 0.36f);

    public static List<PersonAct> Rows() => new()
    {
        new PersonAct { name = Paddling, posture = Posture.Seat, hands = HandJob.Paddle, thing = PersonThing.CanoePaddle, seconds = PaddleStroke.Loop, look = FaceShape.Effort, much = 0.15f, atWork = true },
        new PersonAct { name = LightUp, posture = Posture.Seat, hands = HandJob.LightHeld, seconds = PersonActs.Rests, look = FaceShape.Listening, much = 0.35f },
    };

    public static bool Lays(HandJob job) => job is HandJob.Paddle or HandJob.LightHeld;

    public static void Lay(PersonPose p, PersonAct a, float t)
    {
        float k = p.frame.share;
        if (a.hands == HandJob.LightHeld)
        {
            PersonHands.OnKnee(p, 0);
            Holds(p, 1, PoleHeldAt, Vector3.down, 0f, 1f);
            return;
        }
        var now = PaddleStroke.At(t);
        Bends(p, now);
        for (int s = 0; s < 2; s++)
        {
            float low = s == now.right ? 1f - now.change : now.change, pass = Mathf.Sin(Mathf.PI * now.change) * (s == now.right ? 1f : -1f);
            Holds(p, s, now.On(Mathf.Lerp(PaddleStroke.UpperHand, PaddleStroke.LowerHand, low)) * k + new Vector3(0f, 0f, pass * PaddleStroke.Passes * k), now.way, 1f - low, s == 1 ? 1f : -1f);
        }
        Keeps(p, now.grip * k, now.way);
    }

    static void Bends(PersonPose p, PaddleStroke.Now now)
    {
        foreach (var (bone, share) in new[] { (PersonBones.Spine, 0.3f), (PersonBones.Chest, 0.4f), (PersonBones.UpperChest, 0.3f) })
            p.Turn(bone, PersonTurns.About(Vector3.up, now.twist * share) * PersonTurns.About(Vector3.right, now.lean * share));
        p.Turn(PersonBones.Neck, PersonTurns.About(Vector3.up, -now.twist * 0.45f) * PersonTurns.About(Vector3.right, -now.lean * 0.5f));
        p.Turn(PersonBones.Head, PersonTurns.About(Vector3.up, -now.twist * 0.45f) * PersonTurns.About(Vector3.right, -now.lean * 0.4f));
        p.Solve();
    }

    static void Holds(PersonPose p, int side, Vector3 at, Vector3 way, float over, float outward)
    {
        Vector3 palm = Vector3.ProjectOnPlane(new Vector3(outward * -0.35f, 0f, -1f), way).normalized, fingers = Vector3.ProjectOnPlane(new Vector3(-outward, 0f, 0f), way);
        fingers = Vector3.ProjectOnPlane(fingers, palm).normalized;
        Vector3 ahead = Vector3.ProjectOnPlane(Vector3.forward, way).normalized;
        PersonHands.Put(p, side, at, Vector3.Lerp(fingers, ahead, over).normalized, Vector3.Lerp(palm, way, over).normalized, 1.05f, 0.017f * p.frame.share, Vector3.Lerp(new Vector3(outward, -0.35f, -0.35f), new Vector3(outward * 0.7f, -0.6f, 0.7f), over));
    }

    static void Keeps(PersonPose p, Vector3 at, Vector3 way)
    {
        p.Solve();
        var from = Quaternion.Inverse(p.whole[PersonBones.UpperChest]);
        (p.heldAt, p.heldTurn) = (from * (at - p.at[PersonBones.UpperChest]), from * Quaternion.LookRotation(way, Vector3.ProjectOnPlane(Vector3.forward, way).normalized));
    }

    public static (Vector3 at, Quaternion turn) Held(PersonPose p) => (p.at[PersonBones.UpperChest] + p.whole[PersonBones.UpperChest] * p.heldAt, p.whole[PersonBones.UpperChest] * p.heldTurn);

    public static HeldShape Make(HeldShape s, Color32 shaft, Color32 blade)
    {
        Vector3 ahead = Vector3.forward, right = Vector3.right, up = Vector3.up;
        float neck = PaddleStroke.Long - PaddleStroke.Blade;
        s.Tube(right * -0.06f, right * 0.06f, 0.017f, 0.017f, 6, shaft).Tube(Vector3.zero, ahead * (neck + 0.06f), 0.016f, 0.018f, 6, shaft);
        var line = new[] { (0f, 0.018f), (0.1f, 0.075f), (0.28f, 0.09f), (0.42f, 0.07f), (0.5f, 0.012f) };
        for (int i = 0; i + 1 < line.Length; i++)
            foreach (float e in new[] { -1f, 1f })
                foreach (float f in new[] { -1f, 1f })
                {
                    var (za, wa) = line[i];
                    var (zb, wb) = line[i + 1];
                    Vector3 a = ahead * (neck + za), b = ahead * (neck + zb), ridge = up * (0.012f * f);
                    Vector3 a0 = a + ridge, b0 = b + ridge * (i + 2 < line.Length ? 1f : 0.2f), a1 = a + right * (e * wa), b1 = b + right * (e * wb);
                    if (e * f > 0f)
                    {
                        s.Face(a0, b0, b1, blade);
                        s.Face(a0, b1, a1, blade);
                    }
                    else
                    {
                        s.Face(a0, b1, b0, blade);
                        s.Face(a0, a1, b1, blade);
                    }
                }
        return s;
    }
}
