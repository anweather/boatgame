// Where whoever sails along stepped ashore on a shore told of until the third round, kept to count against (ShoresTried): the nearest dry sand on nine straight lines towards the island's middle, whatever lay between or stood there.
using System;
using UnityEngine;

public static class LandsAsBefore
{
    const float Farthest = 70f, Every = 1f, Dry = 0.25f, Highest = 2.6f, Steepest = 0.75f, AlongFor = 13f, UpFor = 8f, SeesFor = 3f;

    static bool Stands(Func<Vector2, float> ground, Vector2 p, float from) => ground(p) is var high && high > Dry && high < Highest && Mathf.Abs(high - from) < Steepest;

    public static bool Landing(Func<Vector2, float> ground, Vector2 boat, Vector2 middle, WantKind kind, out Vector2 lands, out Vector2 does)
    {
        lands = does = boat;
        var toward = middle - boat;
        if (toward.sqrMagnitude < 1f) return false;
        for (int k = 0; k < 9; k++)
        {
            float a = (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 15f * Mathf.Deg2Rad;
            var way = new Vector2(toward.x * Mathf.Cos(a) + toward.y * Mathf.Sin(a), toward.y * Mathf.Cos(a) - toward.x * Mathf.Sin(a)).normalized;
            for (float d = Every; d < Farthest; d += Every)
            {
                if (ground(boat + way * d) < Dry) continue;
                if (ground(boat + way * d) > Highest) break;
                lands = boat + way * (d + Every);
                if (ground(lands) < Dry) lands = boat + way * d;
                does = Goes(ground, lands, way, kind);
                return true;
            }
        }
        return false;
    }

    static Vector2 Goes(Func<Vector2, float> ground, Vector2 from, Vector2 inland, WantKind kind)
    {
        float most = kind == WantKind.Fetch ? AlongFor : kind == WantKind.Stand ? UpFor : SeesFor;
        var along = new Vector2(inland.y, -inland.x);
        var best = from;
        float gone = 0f;
        foreach (var way in kind == WantKind.Stand ? new[] { inland, (inland + along).normalized, (inland - along).normalized } : new[] { (along + inland * 0.3f).normalized, (inland * 0.3f - along).normalized, inland })
        {
            float d = 0f, high = ground(from);
            for (; d < most && Stands(ground, from + way * (d + Every), high); d += Every) high = ground(from + way * (d + Every));
            if (d > gone) (gone, best) = (d, from + way * d);
        }
        return best;
    }
}
