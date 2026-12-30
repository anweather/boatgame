using UnityEngine;

// Where a pair of leading marks can stand behind a gap in a reef (#1782): of the lines through the gap that carry a raft's draft from the open sea to the sand, the one with the deepest water under it whose beach has room for a low mark just above the water and a tall one behind it, on higher ground and not hidden. The ground's height is asked, and nothing else is known of the island; none is given where no such line runs.
public sealed class LeadingPlace
{
    public const float Outside = 120f, Turned = 40f, TurnStep = 8f, Step = 2f, Deep = 1f, StoneOver = 0.7f, StoneTop = 0.7f, PoleTop = 3.2f, PoleRises = 0.6f, BackLeast = 24f, BackMost = 72f, BackStep = 6f, Farthest = 420f, Steepest = 0.45f;

    public LeadingLine line;
    public float least, shore;

    public static LeadingPlace Behind(System.Func<Vector2, float> height, Vector2 gap, Vector2 inward, System.Func<Vector2, bool> taken = null)
    {
        LeadingPlace best = null;
        inward.Normalize();
        for (float turn = -Turned; turn <= Turned; turn += TurnStep)
        {
            float a = turn * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
            var way = new Vector2(inward.x * c - inward.y * s, inward.x * s + inward.y * c);
            var found = Along(height, gap, way, taken);
            if (found != null && (best == null || found.Worth(turn) > best.worth)) best = found;
        }
        return best;
    }

    float worth;

    float Worth(float turn) => worth = Mathf.Min(least, 2.5f) - Mathf.Abs(turn) * 0.02f - shore * 0.002f + line.Between * 0.015f;

    static LeadingPlace Along(System.Func<Vector2, float> height, Vector2 gap, Vector2 way, System.Func<Vector2, bool> taken)
    {
        float least = float.MaxValue, t = -Outside;
        for (; t < Farthest; t += Step)
        {
            float h = height(gap + way * t);
            if (h > -Deep && Shelves(height, gap, way, t)) break;
            least = Mathf.Min(least, -h);
            if (least < Deep) return null;
        }
        if (t >= Farthest || t < Step) return null;
        float shore = t;
        while (shore < Farthest && height(gap + way * shore) < StoneOver) shore += Step * 0.5f;
        var stone = gap + way * shore;
        if (shore >= Farthest || !Stands(height, stone) || taken != null && taken(stone)) return null;
        float low = height(stone);
        for (float back = BackMost; back >= BackLeast; back -= BackStep)
        {
            var pole = stone + way * back;
            if (!Stands(height, pole) || taken != null && taken(pole) || height(pole) < low + PoleRises || Hidden(height, stone, pole)) continue;
            return new LeadingPlace { line = new LeadingLine(stone, pole), least = least, shore = shore };
        }
        return null;
    }

    static bool Shelves(System.Func<Vector2, float> height, Vector2 gap, Vector2 way, float t)
    {
        for (float on = 0f; on <= 40f; on += 4f)
        {
            float h = height(gap + way * (t + on));
            if (h > StoneOver) return true;
            if (h < -Deep - 0.3f) return false;
        }
        return false;
    }

    static bool Stands(System.Func<Vector2, float> height, Vector2 at)
    {
        float across = height(at + Vector2.right) - height(at - Vector2.right), along = height(at + Vector2.up) - height(at - Vector2.up);
        return height(at) > StoneOver - 0.1f && new Vector2(across, along).magnitude * 0.5f < Steepest;
    }

    static bool Hidden(System.Func<Vector2, float> height, Vector2 stone, Vector2 pole)
    {
        float top = height(pole) + PoleTop, from = 1.6f, away = 150f + (stone - pole).magnitude;
        var sea = stone + (stone - pole).normalized * 150f;
        for (float t = 144f; t < away - 1f; t += 4f)
            if (height(Vector2.Lerp(sea, pole, t / away)) > Mathf.Lerp(from, top - 0.6f, t / away)) return true;
        return false;
    }
}
