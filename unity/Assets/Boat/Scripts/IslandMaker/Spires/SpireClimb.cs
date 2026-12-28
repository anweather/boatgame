using System.Collections.Generic;
using UnityEngine;

// The climb to the nest of a middle island of spires (brief 427), as lines a body goes by its own two hands (ClimbLine, LadderWalk): up the rope that hangs from the needle to the side of a perch of boards let into its face, from there out under the long rope hand over hand to the nest, and back. And what one sees only from up there: an arrow of pale stones laid on open ground, that points to the island with the city. Metres from the island's middle.
public sealed class SpireClimb
{
    public const float PerchOut = 1.15f, PerchHalf = 1f, NestHalf = 1.35f, NestUnder = 0.2f, ArrowLong = 18f, ArrowNear = 22f, ArrowFar = 110f, ArrowClear = 13f;

    public readonly Vector3 perch, nest;
    public readonly ClimbLine up, over;
    public readonly Vector2? arrow;

    SpireClimb(SpireIsle isle)
    {
        var rope = isle.rope;
        Vector3 away = new Vector3(rope.Flat.x, 0f, rope.Flat.y).normalized, end = isle.way.Top;
        perch = rope.near + away * PerchOut + Vector3.down * ClimbLine.HangsUnder;
        nest = rope.far + Vector3.down * NestUnder;
        var foot = new Vector3(end.x, isle.Land(new Vector2(end.x, end.z)), end.z);
        var side = new Vector3(away.z, 0f, -away.x);
        if (Vector3.Dot(foot - perch, side) < 0f) side = -side;
        up = new ClimbLine(foot - side * 0.35f, perch + side * PerchHalf * 0.8f, -side, 0.7f, foot, perch);
        Vector3 from = perch + Vector3.up * ClimbLine.HangsUnder, to = nest + Vector3.up * ClimbLine.HangsUnder;
        over = ClimbLine.Over(from, to - away * 0.4f, SpireRope.Sags, perch, nest - away * 0.4f);
        arrow = ArrowOf(isle, nest + Vector3.up * 1.65f);
    }

    public static SpireClimb Of(SpireIsle isle) => isle.rope == null || isle.way == null ? null : new SpireClimb(isle);

    public IReadOnlyList<ClimbLine> Lines => new[] { up, over };

    static Vector2? ArrowOf(SpireIsle isle, Vector3 eye)
    {
        Vector2? best = null;
        float flattest = 0.75f;
        var nest = new Vector2(eye.x, eye.z);
        for (int k = 0; k < 48; k++)
            for (float d = ArrowNear; d < ArrowFar; d += 8f)
            {
                var at = nest + IslandShape.Compass(7.5f * k) * d;
                if (!SpireWay.Clear(isle, at, ArrowLong * 0.6f)) continue;
                float slope = Steepest(isle, at) + 0.003f * d;
                if (slope < flattest && WholeSeen(isle, eye, at)) (flattest, best) = (slope, at);
            }
        return best;
    }

    static float Steepest(SpireIsle isle, Vector2 at)
    {
        float most = 0f, land = isle.Land(at);
        for (int k = 0; k < 8; k++) most = Mathf.Max(most, Mathf.Abs(isle.Land(at + IslandShape.Compass(45f * k) * (0.5f * ArrowLong)) - land) / (0.5f * ArrowLong));
        return most;
    }

    static bool WholeSeen(SpireIsle isle, Vector3 eye, Vector2 at)
    {
        for (int k = 0; k < 8; k++)
            if (!SeenFrom(isle, eye, at + IslandShape.Compass(45f * k) * (0.5f * ArrowLong))) return false;
        return SeenFrom(isle, eye, at);
    }

    static bool SeenFrom(SpireIsle isle, Vector3 eye, Vector2 at)
    {
        var to = new Vector3(at.x, isle.Land(at) + 0.5f, at.y);
        for (int k = 1; k < 48; k++)
        {
            var p = Vector3.Lerp(eye, to, k / 48f);
            if (isle.Spires(p, true) > -0.15f && (p - eye).magnitude > 0.8f || isle.Land(new Vector2(p.x, p.z)) > p.y) return false;
        }
        return true;
    }
}
