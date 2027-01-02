using System.Collections.Generic;
using UnityEngine;

// The squares of worked ground that give way to an island's broken rock (brief 671): the ground's fine skin (FineGround) keeps the hill as it was before the rock was cut into it, so where the rock lies more than Hangs under it the skin was a sheet of turf in the air, up to 10 m clear of the cliff in the cone city of world 1. Such a square is left to the rock, which is drawn and solid in it already, unless a street lies in it or within the skin's own Blend of it: a street's floor is its skin.
public static class SkinOffTheRock
{
    public const float Hangs = 1f;
    const int Looks = 5;

    public static void GivesWay(List<FineArea> areas, IWorkedLand worked, System.Func<Vector2, float> ground, Vector2 centre, float half, float step, IBrokenRock rock)
    {
        if (areas == null || worked == null || rock == null) return;
        areas.RemoveAll(a =>
        {
            var local = a.centre - centre;
            int i = Mathf.FloorToInt((local.x + half) / step), j = Mathf.FloorToInt((local.y + half) / step);
            return Mathf.Max(a.wide, a.deep) < step && rock.Hole(i, j) && !worked.StreetWithin(local, step * 0.70711f + FineGround.Blend) && Hanging(new Vector2(i, j) * step - Vector2.one * half, p => ground(centre + p), step, rock);
        });
    }

    public static void GivesWay(List<FineArea> areas, IWorkedLand worked, IslandPlan plan, float step, IBrokenRock rock) => GivesWay(areas, worked, p => plan.DrawnFine(p, out _, out _), plan.centre, plan.half, step, rock);

    public static bool Hanging(Vector2 low, System.Func<Vector2, float> ground, float step, IBrokenRock rock)
    {
        for (int k = 0; k < Looks * Looks; k++)
        {
            var p = low + new Vector2(k % Looks + 0.5f, k / Looks + 0.5f) * (step / Looks);
            if (ground(p) - rock.TopAt(p.x, p.y) > Hangs) return true;
        }
        return false;
    }
}
