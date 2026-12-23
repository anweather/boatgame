using System.Linq;
using UnityEngine;

// One of the town in the caps' people on the move: found on one of its ways and walking along it (CapTown.Folk's walkers and carriers), they go to its end and back, keeping to the right, each at the pace their own stride makes; where they stand at any moment, the way they face and how far through a step they are. The rest of the town's people stand where they are put.
public sealed class CapStroll
{
    const float Steps = 1.05f, TurnsIn = 1.6f, Right = 0.42f;

    public readonly CapFolk folk;
    public readonly float pace;
    readonly CapStreet way;
    readonly float length, from, right, cycle;
    readonly bool up;

    CapStroll(CapFolk folk, CapStreet way, float along, bool up)
    {
        this.folk = folk;
        this.way = way;
        this.up = up;
        length = CapLanding.LengthOf(way.line);
        from = up ? along : 2f * length - along;
        cycle = 4f * CapPerson.Stride(folk);
        pace = cycle * Steps;
        right = way.half * (Right + 0.3f * CapGrowth.U(folk.number, 3, 9101));
    }

    public static CapStroll Of(CapFolk f, CapLandingPlan plan)
    {
        if (f.pose != CapPose.Walk && f.pose != CapPose.Carry) return null;
        var p = new Vector2(f.at.x, f.at.z);
        var way = plan.ways.Where(w => w.kind != CapWay.Quay && w.kind != CapWay.Door && CapLanding.LengthOf(w.line) > 14f).OrderBy(w => SettlementSums.Nearest(w.line, p, out _) - w.half).FirstOrDefault();
        if (way == null || SettlementSums.Nearest(way.line, p, out _) > way.half + 0.4f) return null;
        float best = float.MaxValue, along = 0f, run = 0f;
        var heads = Vector2.up;
        for (int i = 1; i < way.line.Length; i++)
        {
            Vector2 a = way.line[i - 1], d = way.line[i] - a;
            float far = d.magnitude, t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1e-6f, d.sqrMagnitude)), off = Vector2.Distance(p, a + d * t);
            if (off < best) (best, along, heads) = (off, run + t * far, d / Mathf.Max(1e-4f, far));
            run += far;
        }
        float turn = f.turn * Mathf.Deg2Rad, with = Vector2.Dot(heads, new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)));
        return Mathf.Abs(with) < 0.6f ? null : new CapStroll(f, way, along, with > 0f);
    }

    public (Vector3 at, float turn, float step) At(float seconds)
    {
        float gone = from + seconds * pace, round = Mathf.Repeat(gone, 2f * length), at = round <= length ? round : 2f * length - round, sign = round <= length ? 1f : -1f;
        float edge = Mathf.Min(at, length - at) / Mathf.Max(0.1f, pace * TurnsIn), side = right * Mathf.Clamp01(edge) * sign;
        var p = CapLanding.At(way.line, at, out _);
        CapLanding.At(way.line, Mathf.Max(0f, at - 0.6f), out var before);
        CapLanding.At(way.line, Mathf.Min(length, at + 0.6f), out var after);
        var heads = ((before + after) * sign).normalized;
        var level = p + new Vector2(heads.y, -heads.x) * (side * sign);
        float turn = Mathf.Atan2(heads.x, heads.y) * Mathf.Rad2Deg;
        if (edge < 0.5f) turn += 90f * (1f - 2f * edge) * (at < length * 0.5f == sign > 0f ? -1f : 1f);
        return (new Vector3(level.x, CapLanding.HeightAt(level.x, level.y), level.y), turn, 2f * Mathf.PI * gone / cycle);
    }
}
