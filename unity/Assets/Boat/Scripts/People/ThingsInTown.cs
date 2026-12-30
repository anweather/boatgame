using System.Linq;
using UnityEngine;
using static PersonThings;

// What the people of the great cities carry (#562), each made of few faces since a whole street is seen at once: the salt rake, the shepherd's crook, a staff, a lamp on a staff, a paddle; a pail, a coil of rope, a lamp and a mallet in one hand; a plank, a bale, a basket and a tray. Whatever has a foot is made standing up from it. Far: the same for whoever is some way off, never more than Most triangles.
public static class ThingsInTown
{
    public const int Most = 60;
    const float Lifted = 0.05f, StaffTall = 1.55f, HayRakeLong = 1.5f, TeethLong = 0.085f, PaddleTall = 1.62f;

    public static bool HasAFoot(PersonThing t) => t is PersonThing.Rake or PersonThing.Crook or PersonThing.Staff or PersonThing.LampStaff or PersonThing.Paddle;

    public static HeldShape Make(HeldShape s, PersonThing t)
    {
        Vector3 up = Vector3.up, right = Vector3.right, ahead = Vector3.forward;
        switch (t)
        {
            case PersonThing.Rake:
                s.Tube(Vector3.zero, up * 1.85f, 0.016f, 0.015f, 5, pale).Tube(up * 1.85f - right * 0.24f, up * 1.85f + right * 0.24f, 0.022f, 0.022f, 4, wood);
                for (int i = 0; i < 5; i++) Tooth(s, up * 1.85f + right * (0.1f * (i - 2)));
                return s;
            case PersonThing.HayRake:
                s.Tube(Vector3.zero, up * HayRakeLong, 0.015f, 0.014f, 5, pale).Tube(up * HayRakeLong - right * 0.22f, up * HayRakeLong + right * 0.22f, 0.02f, 0.02f, 4, wood);
                for (int i = 0; i < 5; i++) Tooth(s, up * HayRakeLong + right * (0.095f * (i - 2)));
                return s;
            case PersonThing.Crook: return Bent(s.Tube(Vector3.zero, up * 1.5f, 0.016f, 0.015f, 5, wood), new[] { up * 1.5f, new Vector3(0f, 1.64f, 0.02f), new Vector3(0f, 1.7f, 0.1f), new Vector3(0f, 1.62f, 0.17f), new Vector3(0f, 1.54f, 0.14f) }, 0.014f, wood);
            case PersonThing.Staff: return s.Tube(Vector3.zero, up * StaffTall, 0.017f, 0.015f, 6, pale);
            case PersonThing.LampStaff: return s.Tube(Vector3.zero, up * 1.72f, 0.016f, 0.014f, 5, wood).Tube(up * 1.72f, up * 1.9f, 0.05f, 0.06f, 5, flame).Tube(up * 1.9f, up * 1.98f, 0.075f, 0.01f, 5, dark);
            case PersonThing.Paddle: return s.Tube(Vector3.zero, up * 1.1f, 0.016f, 0.016f, 5, pale).Tube(up * 1.1f, up * 1.3f, 0.03f, 0.075f, 4, clay, false, false).Tube(up * 1.3f, up * 1.62f, 0.075f, 0.02f, 4, clay, false, true);
            case PersonThing.Pail: return Bent(s.Tube(up * -0.42f, up * -0.18f, 0.085f, 0.115f, 7, wood, true, false).Tube(up * -0.23f, up * -0.225f, 0.1f, 0.1f, 7, dark, false, true), new[] { new Vector3(-0.11f, -0.19f, 0f), Vector3.zero, new Vector3(0.11f, -0.19f, 0f) }, 0.007f, hemp);
            case PersonThing.Coil:
                return Bent(s, Enumerable.Range(0, 9).Select(i => new Vector3(0f, -0.15f, 0f) + new Vector3(0f, Mathf.Cos(i * Mathf.PI / 4f) * 0.15f, Mathf.Sin(i * Mathf.PI / 4f) * 0.11f)).ToArray(), 0.026f, hemp);
            case PersonThing.HandLamp: return s.Tube(up * -0.02f, up * -0.12f, 0.005f, 0.04f, 3, dark).Tube(up * -0.12f, up * -0.28f, 0.055f, 0.055f, 6, flame, false, false).Tube(up * -0.28f, up * -0.31f, 0.07f, 0.07f, 6, dark).Tube(up * -0.1f, up * -0.13f, 0.03f, 0.075f, 6, dark, false, false);
            case PersonThing.Tool: return s.Tube(ahead * -0.07f, ahead * 0.3f, 0.015f, 0.013f, 5, pale).Tube(ahead * 0.27f - right * 0.09f, ahead * 0.27f + right * 0.09f, 0.038f, 0.038f, 6, iron);
            case PersonThing.Plank: return Box(s, new Vector3(0f, 0.03f, 0.1f), new Vector3(0.13f, 0.03f, 1.15f), pale);
            case PersonThing.Bale: return s.Tube(right * -0.24f + up * 0.11f, right * 0.24f + up * 0.11f, 0.12f, 0.12f, 7, sail).Tube(right * -0.12f + up * 0.11f, right * -0.09f + up * 0.11f, 0.127f, 0.127f, 7, dark, false, false).Tube(right * 0.09f + up * 0.11f, right * 0.12f + up * 0.11f, 0.127f, 0.127f, 7, dark, false, false);
            case PersonThing.Board: return Box(Box(Box(s, Vector3.zero, new Vector3(0.36f, 0.011f, 0.25f), pale), new Vector3(-0.2f, -0.02f, 0f), new Vector3(0.025f, 0.012f, 0.24f), wood), new Vector3(0.2f, -0.02f, 0f), new Vector3(0.025f, 0.012f, 0.24f), wood);
            case PersonThing.TownBasket: return s.Tube(Vector3.zero, up * 0.13f, 0.13f, 0.19f, 7, straw, true, false).Tube(up * 0.09f, up * 0.19f, 0.17f, 0.05f, 6, fruit, false, true);
            default: return Box(s, up * 0.01f, new Vector3(0.23f, 0.012f, 0.15f), wood).Tube(new Vector3(-0.1f, 0.02f, 0f), new Vector3(-0.1f, 0.09f, 0f), 0.05f, 0.05f, 5, fruit).Tube(new Vector3(0.09f, 0.02f, 0.02f), new Vector3(0.09f, 0.08f, 0.02f), 0.06f, 0.045f, 5, clay);
        }
    }

    static void Tooth(HeldShape s, Vector3 at)
    {
        Vector3 a = at + new Vector3(-0.012f, 0f, 0f), b = at + new Vector3(0.012f, 0f, 0f), tip = at + new Vector3(0f, -0.01f, 0.1f);
        s.Face(a, b, tip, wood);
        s.Face(b, a, tip, wood);
    }

    static HeldShape Bent(HeldShape s, Vector3[] line, float round, Color32 colour)
    {
        for (int i = 0; i + 1 < line.Length; i++) s.Tube(line[i], line[i + 1], round, round, 3, colour, false, false);
        return s;
    }

    public static HeldShape Box(HeldShape s, Vector3 at, Vector3 half, Color32 colour)
    {
        for (int axis = 0; axis < 3; axis++)
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 n = Vector3.zero, u = Vector3.zero, v = Vector3.zero;
                n[axis] = side;
                u[(axis + 1) % 3] = half[(axis + 1) % 3];
                v[(axis + 2) % 3] = half[(axis + 2) % 3] * side;
                var c = at + Vector3.Scale(n, half);
                s.Face(c - u - v, c + u - v, c + u + v, colour);
                s.Face(c - u - v, c + u + v, c - u + v, colour);
            }
        return s;
    }

    public static (Vector3 at, Quaternion turn) At(PersonThing t, PersonPose p, PersonAct a, bool other)
    {
        float k = p.frame.share;
        if (a.hands == HandJob.Jar) return (p.MarkAt(BodyMark.Crown, 1) - Vector3.up * (0.012f * k), PersonTurns.Mix(Quaternion.identity, p.whole[PersonBones.Head], 0.35f));
        if (a.hands == HandJob.Over)
        {
            var over = (p.PalmAt(0) + p.PalmAt(1)) * 0.5f;
            return t == PersonThing.TownBasket ? (over + Vector3.up * (0.11f * k), PersonTurns.About(Vector3.right, Mathf.PI)) : (over + Vector3.up * ((t == PersonThing.Bale ? 0.01f : 0.035f) * k), PersonTurns.About(Vector3.right, 0.12f));
        }
        if (a.hands == HandJob.Tote) return ((p.PalmAt(0) + p.PalmAt(1)) * 0.5f + Vector3.up * (0.01f * k), Quaternion.identity);
        if (a.hands == HandJob.Staff)
        {
            var palm = PersonThings.Palm(p, 1, 0.018f);
            float foot = a.posture == Posture.Go ? Lifted : 0f;
            return t == PersonThing.Paddle ? (new Vector3(palm.x, foot + PaddleTall * k, palm.z), PersonTurns.About(Vector3.right, Mathf.PI)) : (new Vector3(palm.x, foot, palm.z), Quaternion.identity);
        }
        if (a.hands == HandJob.Pail) return (PersonThings.Palm(p, 1, 0.012f), t == PersonThing.Tool ? PersonThings.InFist(p, 1) : Quaternion.identity);
        if (a.move == "CarryOnShoulder")
        {
            var on = p.at[PersonBones.UpperArm(1)] + new Vector3(-0.04f, 0.1f, 0.02f) * k;
            if (!HasAFoot(t)) return (on, PersonTurns.About(Vector3.right, -0.08f) * PersonTurns.About(Vector3.up, -0.05f));
            var back = PersonTurns.About(Vector3.right, -1.05f);
            return (on - back * Vector3.up * (0.75f * k), back);
        }
        var (end, way) = ToTheGround(p, HayRakeLong, TeethLong);
        return (end - way * (HayRakeLong * k), Quaternion.LookRotation(Vector3.Cross(Vector3.Cross(way, Vector3.down), way).normalized, way));
    }

    const float BroomEnd = 1.38f, BroomLong = 1.5f;

    public static (Vector3 at, Quaternion turn) Broom(PersonPose p)
    {
        var (end, way) = ToTheGround(p, BroomLong, 0.03f);
        return (end - way * (BroomEnd * p.frame.share), Quaternion.LookRotation(-way, Vector3.up));
    }

    public static (Vector3 end, Vector3 way) ToTheGround(PersonPose p, float longest, float high)
    {
        Vector3 upper = PersonThings.Palm(p, 0, 0.013f), lower = PersonThings.Palm(p, 1, 0.013f), way = (lower - upper).normalized;
        float k = p.frame.share;
        if (way.y > -0.5f) way = new Vector3(way.x, -0.5f, Mathf.Max(way.z, 0.4f)).normalized;
        float most = longest * k - (lower - upper).magnitude;
        if ((lower.y - high * k) / -way.y > most) way = new Vector3(way.x, 0f, way.z).normalized is var level ? level * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((lower.y - high * k) / most, 2f))) + Vector3.down * Mathf.Min(1f, (lower.y - high * k) / most) : way;
        return (lower + way * ((lower.y - high * k) / -way.y), way);
    }

    public static HeldShape Far(PersonThing t)
    {
        var whole = PersonThings.Of(t);
        if (whole.Triangles <= Most) return whole;
        Vector3 up = Vector3.up, ahead = Vector3.forward;
        var s = new HeldShape();
        return t switch
        {
            PersonThing.Broom => s.Tube(ahead * 0.12f, ahead * -1.16f, 0.015f, 0.015f, 4, pale).Tube(ahead * -1.1f, ahead * -1.38f, 0.03f, 0.1f, 5, straw),
            PersonThing.FullBasket or PersonThing.Basket => s.Tube(Vector3.zero, up * 0.13f, 0.1f, 0.15f, 7, straw, true, false).Tube(up * 0.11f, up * 0.12f, 0.14f, 0.1f, 6, dark, false, true),
            PersonThing.Jar => s.Tube(Vector3.zero, up * 0.13f, 0.07f, 0.155f, 7, clay, true, false).Tube(up * 0.13f, up * 0.3f, 0.155f, 0.08f, 7, clay, false, true),
            PersonThing.Cup => s.Tube(up * -0.06f, up * 0.075f, 0.038f, 0.048f, 6, straw),
            PersonThing.Mallet => s.Tube(ahead * -0.07f, ahead * 0.24f, 0.015f, 0.015f, 4, pale).Tube(ahead * 0.24f - Vector3.right * 0.085f, ahead * 0.24f + Vector3.right * 0.085f, 0.046f, 0.046f, 5, wood),
            PersonThing.Plate => s.Tube(up * 0.008f, up * 0.03f, 0.115f, 0.1f, 6, leaf),
            PersonThing.Gourd => s.Ball(Vector3.zero, new Vector3(0.095f, 0.09f, 0.095f), fruit, 6),
            PersonThing.Spoon => s.Tube(ahead * 0.16f, ahead * -0.5f, 0.013f, 0.013f, 4, pale),
            _ => new HeldShape(),
        };
    }
}
