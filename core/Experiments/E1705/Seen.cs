// Experiment #1705, how soon a crew sees her again: they come back to the sand they left her on and walk along the shore toward her, and this is how far they go before the head of her mast, her sail loose under it, stands clear of the land between.
using UnityEngine;

public static class Seen
{
    const float MastHead = 3.4f, Eyes = 1.6f, Clear = 0.3f;

    public static float WalkBefore(Isle isle, Vector2 left, RaftRound went)
    {
        var shore = RaftRound.ShoreOf(isle.plan, 0f);
        int from = Nearest(shore, left), to = Nearest(shore, went.Ends);
        var head = Up(isle, went.Ends, MastHead);
        float best = float.MaxValue;
        for (int turns = -1; turns <= 1; turns += 2)
        {
            float gone = 0f;
            int n = shore.Length;
            for (int k = from; ; k = (k + turns + n) % n)
            {
                if (InSight(isle, Up(isle, shore[k].edge - shore[k].way * 3f, Eyes), head)) break;
                if (k == to) break;
                gone += (shore[(k + turns + n) % n].edge - shore[k].edge).magnitude;
            }
            best = Mathf.Min(best, gone);
        }
        return best;
    }

    public static bool InSight(Isle isle, Vector2 from, Vector2 raft) => InSight(isle, Up(isle, from, Eyes), Up(isle, raft, MastHead));

    static Vector3 Up(Isle isle, Vector2 p, float by) => new(p.x, Mathf.Max(isle.Height(p), 0f) + by, p.y);

    static bool InSight(Isle isle, Vector3 eye, Vector3 head)
    {
        for (int i = 1; i < 60; i++)
        {
            var p = Vector3.Lerp(eye, head, i / 60f);
            if (isle.Height(new Vector2(p.x, p.z)) + Clear > p.y) return false;
        }
        return true;
    }

    static int Nearest(RaftRound.Shore[] shore, Vector2 p)
    {
        int best = 0;
        for (int k = 1; k < shore.Length; k++)
            if ((shore[k].edge - p).sqrMagnitude < (shore[best].edge - p).sqrMagnitude) best = k;
        return best;
    }
}
