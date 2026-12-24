using System.Collections.Generic;
using UnityEngine;

// The ways down to the sea from a wall's end (C55): how far one goes before it meets the water or is stopped, down a sea cliff of up to RockMost onto the rock at its foot; how slantwise it meets the water, and whether it runs along the shore.
public static class CityWallShore
{
    public const float ShoreTurn = 5f, ShoreTurnMost = 90f, ShoreTurnCost = 1f, CliffAcross = 15f, RockMost = 8f, CliffFoot = 2f, ApproachBack = 5f, ShoreFall = 0.5f;

    internal static IEnumerable<(Vector2 way, float cost)> Turned(Vector2 on)
    {
        for (float turn = 0f; turn <= ShoreTurnMost; turn += ShoreTurn)
            foreach (float sign in turn == 0f ? new[] { 1f } : new[] { 1f, -1f })
                yield return ((Vector2)(Quaternion.Euler(0f, 0f, turn * sign) * (Vector3)on), 1f + ShoreTurnCost * (1f - Mathf.Cos(turn * Mathf.Deg2Rad)));
    }

    public static bool AlongTheShore(IslandShape shape, List<Vector2> line, float sea)
    {
        for (int k = 1; k < line.Count; k++)
        {
            var a = line[k - 1];
            float len = (line[k] - a).magnitude;
            var d = (line[k] - a) / Mathf.Max(len, 1e-3f);
            for (float t = 0f; t < len; t += 1f)
            {
                var p = a + d * t;
                if (CityWallWater.FromWater(shape, p, sea, CityWallWater.ShoreClear + 1f) >= CityWallWater.ShoreClear) continue;
                if (Mathf.Abs(CityWallWater.FromWater(shape, p - d * 0.5f, sea, CityWallWater.ShoreClear + 1f) - CityWallWater.FromWater(shape, p + d * 0.5f, sea, CityWallWater.ShoreClear + 1f)) < ShoreFall) return true;
            }
        }
        return false;
    }

    public static float Oblique(IslandShape shape, Vector2 end, Vector2 way, float reach, float sea)
    {
        float back = Mathf.Min(ApproachBack, reach);
        return back - Mathf.Min(back, CityWallWater.FromWater(shape, end + way * (reach - back), sea, back + CityWallWater.ShoreStep));
    }

    internal static float Down(CityWallSite site, CityWallRun run, Vector2 end, Vector2 way, bool terraces, out string stop, out int steps)
    {
        steps = 0;
        float cliffTop = -1f, cliffHigh = 0f, above = site.shape.Height(end);
        for (float t = CityWallWater.ShoreStep; t <= CityWallWater.ShoreReach; t += CityWallWater.ShoreStep)
        {
            var p = end + way * t;
            float h = site.shape.Height(p, out _, out bool lake);
            if (!lake && h < site.sea) return ToTheWater(t - CityWallWater.ShoreStep, cliffTop >= 0f ? cliffHigh - site.sea : 0f, out stop);
            var ground = site.shape.GroundAt(p);
            stop = lake ? "a lake" : StoppedAt(site, run, ground, end + way * (t - CityWallWater.ShoreStep), p, t > CityWallWater.ShoreStep);
            if (stop != null) return -1f;
            if (ground == IslandGround.Cliff)
            {
                float top = cliffTop < 0f ? t : cliffTop;
                if (t - top > CliffAcross) return Stopped("a cliff", out stop);
                if (cliffTop < 0f)
                {
                    cliffTop = t;
                    cliffHigh = h;
                }
                cliffHigh = Mathf.Max(cliffHigh, h);
                continue;
            }
            if (cliffTop >= 0f && h > site.sea + CliffFoot)
            {
                if (!terraces || h >= above - CliffFoot || cliffHigh - h > RockMost) return Stopped("a cliff", out stop);
                steps++;
                cliffTop = -1f;
            }
            if (cliffTop < 0f) above = h;
        }
        return Stopped("no water within reach", out stop);
    }

    static float ToTheWater(float dry, float cliff, out string stop)
    {
        stop = "";
        if (cliff > RockMost) return Stopped($"a sea cliff {cliff:0} m high", out stop);
        return dry < CityWalls.Step ? Stopped("the waterfront", out stop) : dry;
    }

    static float Stopped(string by, out string stop)
    {
        stop = by;
        return -1f;
    }

    static string StoppedAt(CityWallSite site, CityWallRun run, IslandGround ground, Vector2 from, Vector2 p, bool past)
    {
        if (ground == IslandGround.River) return "a stream";
        if (site.built.TooNear(p)) return "the built ground";
        if (site.NearTheWaterfront(p)) return "the waterfront";
        return past && site.Crosses(run, from, p) ? "another run" : null;
    }
}
