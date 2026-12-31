using UnityEngine;

// What a hand does with an animal (#246, D7: no new button, only an empty hand closing on it): a crab lifted from behind its claws, or its nip from the front; the goat with a rope's end round its neck led by it; an egg taken from under a goose, who comes after you for it. One is a few plain facts, who and since when, and all it does follows from them and from where the crew has been, so taking and letting go are all that is ever sent.
public enum AshoreDeed
{
    None,
    Lifted,
    Nipped,
    Led,
    Egg,
}

public struct AshoreTold
{
    public long island;
    public int herd, which, who;
    public AshoreDeed deed;
    public bool take;
    public Vector2 at;
    public double clock;
}

public sealed class AshoreHeld
{
    public const float Rope_ = 1.9f, CrossFor = 24f, CrossTo = 11f, LiftWithin = 0.45f, LedWithin = 1.15f, EggWithin = 0.6f, WalksBack = 1.1f, ScuttlesBack = 0.7f, PecksFrom = 1f;

    public int herd, k, who;
    public AshoreDeed deed;
    public double since, let = double.PositiveInfinity, missed = double.NegativeInfinity;
    public Vector2 at;

    public bool Holds => double.IsPositiveInfinity(let);

    public static AshoreDeed Close(AshoreHerd herd, int k, in AshorePose pose, Vector3 hand)
    {
        var from = hand - pose.at;
        float flat = new Vector2(from.x, from.z).magnitude;
        if (pose.gone) return AshoreDeed.None;
        switch (herd.kind)
        {
            case AshoreKind.Crab:
                if (flat > LiftWithin || Mathf.Abs(from.y) > 0.6f) return AshoreDeed.None;
                return Vector3.Dot(new Vector3(from.x, 0f, from.z).normalized, pose.Ahead) > 0.25f && flat > 0.04f ? AshoreDeed.Nipped : AshoreDeed.Lifted;
            case AshoreKind.Goat:
                return herd is WalkingHerd goats && goats.roped == k && flat < LedWithin && Mathf.Abs(from.y) < 1.4f ? AshoreDeed.Led : AshoreDeed.None;
            case AshoreKind.Goose:
                return herd is WalkingHerd geese && geese.nests && k == 0 && geese.eggs > 0 && flat < EggWithin && Mathf.Abs(from.y) < 0.8f ? AshoreDeed.Egg : AshoreDeed.None;
            default: return AshoreDeed.None;
        }
    }

    public void LetGo(double clock, Vector2 where)
    {
        let = clock;
        at = where;
    }

    float BackIn(float speed, Vector3 to) => Mathf.Max(1f, (new Vector2(to.x, to.z) - at).magnitude / speed);

    float back = float.PositiveInfinity;

    public bool returned;

    public bool Over(double clock) => deed == AshoreDeed.Egg ? !Holds && (returned || clock - since > CrossFor + 6f) : deed == AshoreDeed.Nipped ? clock - since > 2f : !Holds && clock - let > back;

    public static bool Cross(double seconds) => seconds > 0.4 && seconds < CrossFor;

    public void Change(ref AshorePose pose, AshoreHerd h, int which, in AshoreNow now, AshoreTrack crew, Vector3?[] hands, AshoreGround ground)
    {
        float t = (float)(now.clock - since);
        switch (deed)
        {
            case AshoreDeed.Lifted when Holds:
                pose.gone = false;
                if (hands[who] is not { } hand) return;
                pose.at = hand + Vector3.down * 0.05f;
                pose.up = Vector3.up;
                pose.go = 0.8f;
                pose.stride = (float)(now.clock * 1.7 % 1000.0);
                pose.own = 0.9f;
                pose.rest = 0f;
                if (crew.Behind(who, now.clock, 0.4f, out _, out var facing)) pose.facing = Mathf.Atan2(facing.x, facing.y);
                return;
            case AshoreDeed.Nipped:
                pose.own = 1f;
                return;
            case AshoreDeed.Led when Holds:
            {
                if (!crew.Behind(who, now.clock, Rope_, out var p, out var way) || !crew.Behind(who, now.clock - 0.3, Rope_, out var before, out _)) return;
                float speed = (p - before).magnitude / 0.3f;
                pose.gone = false;
                pose.at = new Vector3(p.x, ground.Height(p), p.y);
                pose.up = ground.Up(p);
                pose.facing = Mathf.Atan2(way.x, way.y);
                pose.go = Mathf.Clamp01(speed / 0.6f) + PlantFields.Step(1.8f, 3.6f, speed);
                pose.stride = Vector2.Dot(p, way) / AshoreShapes.StrideOf(h.kind, speed > 2.6f);
                pose.rest = 0f;
                pose.bow = speed < 0.1f && now.clock % 11.0 > 5.0 ? 0.9f : -0.15f;
                return;
            }
            case AshoreDeed.Lifted:
            case AshoreDeed.Led:
            {
                var to = pose.at;
                float speed = deed == AshoreDeed.Led ? WalksBack : ScuttlesBack, takes = BackIn(speed, to);
                back = takes + 1f;
                float part = Mathf.Clamp01((float)(now.clock - let) / takes);
                if (part >= 1f) return;
                var p = Vector2.Lerp(at, new Vector2(to.x, to.z), part);
                var going = new Vector2(to.x, to.z) - at;
                pose.gone = false;
                pose.at = new Vector3(p.x, ground.Height(p), p.y);
                pose.up = ground.Up(p);
                pose.facing = Mathf.Atan2(going.x, going.y) + (deed == AshoreDeed.Lifted ? Mathf.PI * 0.5f : 0f);
                pose.go = 1f;
                pose.rest = 0f;
                pose.stride = going.magnitude * part / AshoreShapes.StrideOf(h.kind, false);
                return;
            }
            case AshoreDeed.Egg:
            {
                if (h is not WalkingHerd geese || !crew.Behind(who, now.clock, 0f, out var thief, out _)) return;
                float after = PlantFields.Step(0.4f, 3.6f, t) * (1f - PlantFields.Step(CrossFor - 6f, CrossFor, t));
                var to = Vector2.ClampMagnitude(thief - geese.nest, CrossTo + PecksFrom);
                to -= Vector2.ClampMagnitude(to, PecksFrom);
                var p = geese.nest + to * after;
                pose.at = new Vector3(p.x, ground.Height(p), p.y);
                pose.up = ground.Up(p);
                pose.facing = Mathf.Atan2(thief.x - p.x, thief.y - p.y);
                pose.go = after > 0.02f && after < 0.98f || (to.magnitude < CrossTo - 0.1f && t > 0.4f && t < CrossFor) ? 1f : 0f;
                pose.stride = (p.x + p.y) / AshoreShapes.StrideOf(h.kind, false);
                pose.rest = 1f - PlantFields.Step(0f, 0.5f, t) * (1f - PlantFields.Step(CrossFor, CrossFor + 2f, t));
                pose.own = Cross(t) ? 1f : 0.4f;
                pose.bow = 0f;
                return;
            }
        }
    }

    static readonly Color Hemp = new(0.36f, 0.26f, 0.14f, 0f);

    public static void Rope(AshoreBody body, in AshorePose pose, AshoreHeld by, Vector3?[] hands, double clock)
    {
        var neck = pose.at + pose.Ahead * (0.42f * pose.size) + Vector3.up * ((0.82f - 0.35f * Mathf.Max(0f, pose.bow) - 0.4f * pose.rest) * pose.size);
        var side = new Vector3(pose.Ahead.z, 0f, -pose.Ahead.x);
        AshoreShapes.Collar(body, neck, pose.Ahead, 0.105f * pose.size, Hemp);
        bool led = by != null && by.deed == AshoreDeed.Led && by.Holds && hands[by.who].HasValue;
        var end = led ? hands[by.who].Value : new Vector3(neck.x, pose.at.y, neck.z) + side * 0.14f + Vector3.up * 0.02f;
        AshoreShapes.Line(body, neck, end, led ? 0.22f : 0.02f, 0.008f, Hemp);
        if (!led) AshoreShapes.Line(body, end, end - pose.Ahead * 0.5f + side * 0.12f, 0f, 0.008f, Hemp);
    }
}
