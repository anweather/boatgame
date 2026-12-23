using UnityEngine;

// The one thing of a farmstead's own that a helmsman sees by day when its house stands inland behind its hill (HomesBrow.Lay): its people's mark (HomesHand.Mark), High metres tall, raised on the brow between the house and the shore where most of the water off the landing sees it whole against the sky or the hill, at Eyes metres off and either side of dead ahead, clear of the path up.
public static class HomesBrow
{
    public const string Name = "the mark on the brow";
    public const float High = 10.5f, Room = 2.8f, Beside = 90f, Steepest = 0.55f, EyeHigh = 2.6f, Shown = 0.35f;
    static readonly float[] eyes = { 350f, 900f, 1800f, 3000f }, turns = { -35f, 0f, 35f };

    public static float Seen(HomesLaid laid, Vector2 p)
    {
        float foot = laid.ground.Height(p.x, p.y) + High * Shown;
        int seen = 0;
        foreach (float far in eyes)
            foreach (float turn in turns)
            {
                float a = turn * Mathf.Deg2Rad;
                var way = new Vector2(laid.seaward.x * Mathf.Cos(a) - laid.seaward.y * Mathf.Sin(a), laid.seaward.x * Mathf.Sin(a) + laid.seaward.y * Mathf.Cos(a));
                if (Clear(laid, p, foot, laid.landing + way * far)) seen++;
            }
        return seen / (float)(eyes.Length * turns.Length);
    }

    static bool Clear(HomesLaid laid, Vector2 p, float foot, Vector2 eye)
    {
        float far = Vector2.Distance(p, eye);
        for (float s = 6f; s < far; s += 6f)
        {
            var q = Vector2.Lerp(p, eye, s / far);
            if (q.x < 1f || q.y < 1f || q.x > laid.ground.Size - 1f || q.y > laid.ground.Size - 1f) return true;
            if (laid.ground.Height(q.x, q.y) > Mathf.Lerp(foot, EyeHigh, s / far)) return false;
        }
        return true;
    }

    public static bool Lay(HomesLaying l)
    {
        var laid = l.laid;
        Vector2 a = laid.landing, b = laid.middle, along = (b - a).normalized, across = new(-along.y, along.x);
        float length = Vector2.Distance(a, b), best = 0f;
        Vector2? at = null;
        for (float s = 20f; s < length + 60f; s += 12f)
            for (float side = -Beside; side <= Beside; side += 15f)
            {
                var p = a + along * s + across * side;
                if (!l.Free(p, Room, false, 1.5f) || TestGrounds.Slope(laid.ground, p.x, p.y) > Steepest) continue;
                float seen = Seen(laid, p);
                float score = seen * 10f + 0.02f * laid.ground.Height(p.x, p.y) - 0.01f * Mathf.Abs(side);
                if (seen <= 0f || score <= best) continue;
                best = score;
                at = p;
            }
        if (at is not { } brow) return false;
        laid.brow = brow;
        l.taken.Add((brow, Room, Name, HomesLaying.Heading(laid.seaward)));
        l.Put(Name, brow, HomesLaying.Heading(laid.seaward), laid.hand.Mark);
        return true;
    }
}
