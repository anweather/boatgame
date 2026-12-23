using UnityEngine;

// Climbing the ship's rope ladders (B264, D7: a rung is a thing a hand holds), the plan without the engine, in the hull's frame: each ladder's line from its foot on the rail to its head at the mast or under the crow's nest, the climber's feet, eyes and hands at a place along it (on its outboard face, so never in the mast or the sail), the rung each hand holds as it goes hand over hand, which ladder a hand can take from where one stands and looks, and where one steps off at the top (into the crow's nest) and the foot (onto the main deck). Sailor climbs by it; ShipClimbTests (core) prove it.
public static class ShipClimb
{
    public const float Speed = 0.7f, EyesUp = 1.3f, EyesOut = 0.15f, FeetOut = 0.2f, HandsUp = 1.45f, HandApart = 0.2f, Reach = 2f, LooksWithin = 40f, IntoTheNest = 0.5f, NestEdge = 0.9f;

    public static int Count => ShipPlan.Ladders.Length;

    public static ShipPlan.Ladder Of(int i) => ShipPlan.Ladders[i];

    public static Vector3 Foot(int i) => new Vector3(Of(i).foot.x, ShipParts.RailTop(Of(i).foot.z), Of(i).foot.z);

    public static Vector3 Head(int i) => Of(i).head;

    public static float Length(int i) => (Head(i) - Foot(i)).magnitude;

    public static Vector3 Along(int i) => (Head(i) - Foot(i)).normalized;

    public static Vector3 Across(int i)
    {
        var across = Vector3.Cross(Head(i) - Foot(i), Vector3.up).normalized;
        return across.sqrMagnitude < 0.5f ? Vector3.forward : across;
    }

    public static Vector3 Outward(int i)
    {
        var n = Vector3.Cross(Across(i), Along(i)).normalized;
        return n.x * Of(i).side < 0f ? -n : n;
    }

    public const float RopeWide = 0.5f;

    public static ClimbLine Line(int i) => new(Foot(i), Foot(i) + Along(i) * Top(i), Facing(i), RopeWide, StepOffAtFoot(i), ToTheNest(i) ? StepOffAtHead(i) : FeetAt(i, Top(i)));

    public static bool ToTheNest(int i) => Of(i).mast == ShipPlan.MainMast;

    public const float UnderTheHead = 0.25f;

    public const float OverTheRim = 0.4f;

    public static float Top(int i) => ToTheNest(i) ? Length(i) - EyesUp + OverTheRim : Length(i) - EyesUp - UnderTheHead;

    public static Vector3 At(int i, float t) => Foot(i) + Along(i) * Mathf.Clamp(t, 0f, Length(i));

    public static float Held(int i, float t) => Mathf.Clamp(t, 0f, Top(i));

    public static Vector3 FeetAt(int i, float t) => At(i, Held(i, t)) + Outward(i) * FeetOut;

    public static Vector3 EyesAt(int i, float t) => Foot(i) + Along(i) * (Held(i, t) + EyesUp) + Outward(i) * EyesOut;

    public static Vector3 Facing(int i)
    {
        var f = -Outward(i);
        f.y = 0f;
        return f.sqrMagnitude > 1e-4f ? f.normalized : Vector3.forward;
    }

    public static int Rungs(int i) => Mathf.FloorToInt(Length(i) / ShipParts.RungEvery);

    public static Vector3 Rung(int i, int k, float aside) => Foot(i) + Along(i) * (Length(i) * k / Rungs(i)) + Across(i) * aside;

    public static int RungOf(int i, float t, int hand)
    {
        int n = Rungs(i);
        float step = Length(i) / n, up = (Held(i, t) + HandsUp) / step;
        int k = hand == 0 ? 2 * Mathf.FloorToInt(up * 0.5f) : 2 * Mathf.FloorToInt((up - 1f) * 0.5f) + 1;
        int lowest = hand == 0 ? 2 : 1, highest = (n - 1) % 2 == hand % 2 ? n - 1 : n - 2;
        return Mathf.Clamp(k, lowest, highest);
    }

    public static Vector3 HandAt(int i, float t, int hand)
    {
        var right = Vector3.Cross(Vector3.up, Facing(i)).normalized;
        float aside = Vector3.Dot(Across(i), right) >= 0f ? HandApart : -HandApart;
        float side = hand == 0 ? -aside : aside;
        float reach = Held(i, t) + HandsUp, step = Length(i) / Rungs(i);
        if (ToTheNest(i) && reach > Length(i) - step) return Foot(i) + Along(i) * (reach + (hand == 0 ? 0f : -step * 0.5f)) + Across(i) * side;
        return Rung(i, RungOf(i, t, hand), side);
    }

    public static Vector3 HandWithin(int i, float t, int hand, Vector3 shoulder, float reach)
    {
        var want = HandAt(i, t, hand);
        if ((want - shoulder).magnitude <= reach) return want;
        float aside = Vector3.Dot(want - Foot(i), Across(i));
        var best = want;
        float nearest = float.MaxValue;
        for (int pass = 0; pass < 2 && nearest > reach; pass++)
            for (int k = 1; k < Rungs(i); k++)
            {
                if (pass == 0 && k % 2 != (hand == 0 ? 0 : 1)) continue;
                var rung = Rung(i, k, aside);
                float d = (rung - shoulder).magnitude;
                if (d < nearest) { nearest = d; best = rung; }
            }
        return best;
    }

    public static bool Taken(Vector3 eyes, Vector3 look, out int ladder, out float t)
    {
        ladder = -1;
        t = 0f;
        float best = LooksWithin;
        for (int i = 0; i < Count; i++)
        {
            for (float along = 0f; along <= Length(i); along += 0.2f)
            {
                var to = Foot(i) + Along(i) * along - eyes;
                if (to.magnitude > Reach) continue;
                float angle = Vector3.Angle(look, to);
                if (angle >= best) continue;
                best = angle;
                ladder = i;
            }
        }
        if (ladder < 0) return false;
        t = Mathf.Clamp(Vector3.Dot(eyes - Foot(ladder), Along(ladder)) - EyesUp, 0f, Top(ladder));
        return true;
    }

    public static Vector3 StepOffAtFoot(int i) => Of(i).stand;

    public static Vector3 StepOffAtHead(int i)
    {
        var head = Head(i);
        var m = Of(i).mast;
        var flat = new Vector2(head.x, head.z - m.z).normalized * NestEdge;
        return new Vector3(flat.x, ShipPlan.NestFloor, m.z + flat.y);
    }

    public static bool AtTheTop(int i, float t) => t >= Top(i) - 0.02f;

    public static bool AtTheFoot(float t) => t <= 0.02f;
}
