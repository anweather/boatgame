using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The stairs of a city hung in a face (#1794): a ledge is far higher over the next than it lies behind it, so along every gallery, crossEvery apart, a stair is cut to one above it, each in a room of its own (StairRooms), and no two within crossApart of each other.
public static class LedgeStairs
{
    public const float Near = 5f;

    public static void Climb(SideStreets streets)
    {
        var level = streets.level;
        var asked = level.Recipe.streets;
        var rows = level.ways.Where(w => w.terrace).ToList();
        var made = new List<Vector2>();
        foreach (var w in rows)
        {
            var over = rows.Where(o => o != w && High(o) > High(w) + level.Recipe.terraces.storey * 0.5f).ToList();
            for (float along = asked.crossEvery * 0.5f; along < w.Length; along += asked.crossEvery)
            {
                float at = along;
                var up = StairRooms.Between(streets, new List<FreshWay> { w }, over, mid => !made.Exists(m => (m - mid).magnitude < asked.crossApart), (_, k) => Mathf.Abs(Gone(w, k) - at) < Near);
                if (up == null) continue;
                level.ways.Add(up);
                made.Add((up.Flat(0) + up.Flat(up.line.Count - 1)) * 0.5f);
            }
        }
    }

    static float High(FreshWay w) => w.line.Points.Average(p => p.y);

    static float Gone(FreshWay w, int at)
    {
        float gone = 0f;
        for (int k = 1; k <= at; k++) gone += (w.Flat(k) - w.Flat(k - 1)).magnitude;
        return gone;
    }
}
