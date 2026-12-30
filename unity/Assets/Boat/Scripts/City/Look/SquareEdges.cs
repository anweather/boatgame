using System.Collections.Generic;
using UnityEngine;

// The edge stones of a small square of a city laid land first (#1794): a ring of long stones set on edge where the ground beside the square lies lower than it, half sunk, no two alike, with gaps where its streets come in and where a wall or a house stands already; so its paving does not end in the air. One kit recipe a square, in the stuff the city caps its walls with.
public static class SquareEdges
{
    public const string Name = "edge stones";
    public const float Drops = 0.3f, Wide = 0.3f, High = 0.5f, MostHigh = 1.5f, Sunk = 0.35f, Over = 0.12f, WayFree = 0.25f, WallFree = 1.1f, LooksOut = 1.3f, SmallTo = 12.5f, Off = 0.5f;

    public static int Lay(CityPlan plan, CityBlocks blocks, IReadOnlyList<EarthRun> runs, System.Func<Vector2, float> ground)
    {
        if (!plan.wornEdges) return 0;
        var kit = CityThemes.KitOf(plan.theme);
        var looks = kit?.earthwork ?? EarthworkLooks.Plain;
        int stones = 0;
        foreach (var a in plan.areas)
        {
            if (a.radius <= 0f || a.radius > SmallTo || a.form != null || float.IsNegativeInfinity(a.top)) continue;
            float round = a.radius + Off, y = a.top > float.NegativeInfinity ? a.top : ground(a.at);
            var r = new KitRecipe(kit?.id, Name, BuildingRole.Street, true, round * 2f, round * 2f, Mathf.RoundToInt(a.at.x * 7f + a.at.y)) { Bones = BoneForm.Plain, dressed = true };
            r.Begin(KitPart.Footing, looks.step ?? looks.foot ?? looks.coping);
            int laid = 0;
            for (float along = 0f; along < round * Mathf.PI * 2f - 0.3f;)
            {
                float wide = Mathf.Lerp(0.5f, 0.95f, Seeded.Unit(1802, Mathf.RoundToInt(a.at.x + along * 9f), Mathf.RoundToInt(a.at.y))), turn = (along + wide * 0.5f) / round;
                along += wide + 0.02f;
                Vector2 way = new(Mathf.Cos(turn), Mathf.Sin(turn)), p = a.at + way * round;
                float falls = y - ground(p + way * LooksOut), deep = Mathf.Max(High, Mathf.Min(MostHigh, falls + Sunk));
                if (falls < Drops || plan.streets.Exists(s => s.way.Nearest(p, out _) < s.way.halfWidth + WayFree) || Walled(runs, p) || plan.plots.Exists(q => new SquareOblong(q.Building, q.front, q.BuildingWidth, q.BuildingDepth).Off(p) < 0.4f)) continue;
                float own = Seeded.Unit(1803, Mathf.RoundToInt(along * 20f), Mathf.RoundToInt(a.at.x)), top = Over + 0.05f * own;
                r.Add(SolidShape.Box, own > 0.8f && looks.step == null ? looks.old : looks.step ?? looks.foot ?? looks.coping, new Vector3(round - way.x * round, top - deep * 0.5f, round - way.y * round), new Vector3(wide, deep, Wide + 0.06f * own), Quaternion.Euler(0f, -turn * Mathf.Rad2Deg + 90f + (own - 0.5f) * 6f, (own - 0.5f) * 4f));
                laid++;
            }
            if (laid == 0) continue;
            r.Shut("stones along a square's edge: stepped over");
            blocks.kits.Add(new CityBlocks.Laid(r, new Vector3(a.at.x + round, y, a.at.y + round), Quaternion.Euler(0f, 180f, 0f), false));
            stones += laid;
        }
        return stones;
    }

    static bool Walled(IReadOnlyList<EarthRun> runs, Vector2 p)
    {
        foreach (var r in runs)
            foreach (var q in r.line)
                if (new Vector2(q.x - p.x, q.z - p.y).sqrMagnitude < WallFree * WallFree) return true;
        return false;
    }
}
