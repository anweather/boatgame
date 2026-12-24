using System.Collections.Generic;
using UnityEngine;

// The city's rock opened where the two ways come out into its hall (-hollow-ways): of its kept cubes near a mouth every triangle that lies wholly in a way's air, or where the ways' finer rock takes its place, is left out, as it is drawn near and far and as it is stood on; and where the city stands under a sleeping hill, what the sea has cut away (UnderAHill, HollowSeaward).
public static class CityOpened
{
    public const float Near = 60f;

    public static int Open(HollowWays ways, IReadOnlyList<HollowRockPiece> rock)
    {
        var near = new List<HollowRockPiece>();
        foreach (var p in rock)
            foreach (var (at, _) in HollowWays.Mouths)
                if ((HollowWays.ToHall(at) - p.foot).magnitude < Near && !near.Contains(p)) near.Add(p);
        var gone = new int[near.Count];
        LowWork.For(0, near.Count, i =>
        {
            foreach (var part in new[] { near[i].near, near[i].far, near[i].bed }) gone[i] += Open(ways, near[i].foot, part);
        });
        int all = 0;
        foreach (int g in gone) all += g;
        return all;
    }

    public static int UnderAHill(IReadOnlyList<HollowRockPiece> rock, System.Func<float, float, float> ground)
    {
        var gone = new int[rock.Count];
        LowWork.For(0, rock.Count, i =>
        {
            foreach (var part in new[] { rock[i].near, rock[i].far, rock[i].bed }) gone[i] += Without(rock[i].foot, part, (a, b, c) => HollowSeaward.Gone((a + b + c) / 3f, ground));
        });
        int all = 0;
        foreach (int g in gone) all += g;
        return all;
    }

    static int Open(HollowWays ways, Vector3 foot, HollowSkinPart part) => Without(foot, part, ways.OpensTheCity);

    static int Without(Vector3 foot, HollowSkinPart part, System.Func<Vector3, Vector3, Vector3, bool> gives)
    {
        var kept = new List<int>(part.tris.Length);
        for (int t = 0; t < part.tris.Length; t += 3)
        {
            if (gives(part.at[part.tris[t]] + foot, part.at[part.tris[t + 1]] + foot, part.at[part.tris[t + 2]] + foot)) continue;
            for (int c = 0; c < 3; c++) kept.Add(part.tris[t + c]);
        }
        int gone = (part.tris.Length - kept.Count) / 3;
        part.tris = kept.ToArray();
        return gone;
    }
}
