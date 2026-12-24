using System.Collections.Generic;
using UnityEngine;

// How near a person must be to be drawn as what, and what that costs, counted (#149): the whole body with its face, two pieces and a hat, to Near metres and for the nearest few only; the baked figure, a draw a build however many wear it, to Baked metres, which casts the whole ones' shadows too; past that the plain shapes the cities' people already have, to where people stop being drawn. At low detail (Low...) two are whole, from nearer, and the plain shapes begin sooner. A place's cost is worked out here from where its people stand, and held by tests (CrowdCostTests).
public enum CrowdLevel { Whole, Baked, Plain, None }

public struct CrowdBill
{
    public int whole, baked, plain, draws, shadowDraws, vertices, triangles, bones, builds;
    public long bytes;
}

public static class CrowdCost
{
    public const float Near = 11f, Baked = 45f, Shown = 150f;
    public const int MostWhole = 10;
    public const float LowNear = 5f, LowBaked = 30f, LowShades = 14f;
    public const int LowMostWhole = 2;
    public const int WholeDraws = 2, HatDraws = 1, WholeBones = PersonBones.Count, PlainDraws = 3, PlainVertices = 120, PlainTriangles = 60, PlainVariants = 8;

    public static List<CrowdLevel> Levels(IReadOnlyList<float> metres, bool low = false)
    {
        float near = low ? LowNear : Near, baked = low ? LowBaked : Baked;
        int most = low ? LowMostWhole : MostWhole;
        var order = new List<int>();
        for (int i = 0; i < metres.Count; i++) order.Add(i);
        order.Sort((a, b) => metres[a] != metres[b] ? metres[a].CompareTo(metres[b]) : a.CompareTo(b));
        var levels = new CrowdLevel[metres.Count];
        for (int k = 0; k < order.Count; k++)
        {
            float m = metres[order[k]];
            levels[order[k]] = m > Shown ? CrowdLevel.None : m > baked ? CrowdLevel.Plain : m <= near && k < most ? CrowdLevel.Whole : CrowdLevel.Baked;
        }
        return new List<CrowdLevel>(levels);
    }

    public static CrowdBill Bill(IReadOnlyList<float> metres, IReadOnlyList<string> builds, IReadOnlyDictionary<string, CrowdMesh> meshes, int wholeVertices, int wholeTriangles, int bytesABuild, int things)
    {
        var levels = Levels(metres);
        var used = new HashSet<string>();
        var under = new HashSet<string>();
        var all = new HashSet<string>(builds);
        var bill = new CrowdBill();
        for (int i = 0; i < levels.Count; i++)
        {
            var mesh = meshes[builds[i]];
            switch (levels[i])
            {
                case CrowdLevel.Whole:
                    bill.whole++;
                    under.Add(builds[i]);
                    bill.bones += WholeBones;
                    bill.vertices += wholeVertices;
                    bill.triangles += wholeTriangles;
                    break;
                case CrowdLevel.Baked:
                    bill.baked++;
                    used.Add(builds[i]);
                    bill.vertices += mesh.Vertices;
                    bill.triangles += mesh.Triangles;
                    break;
                case CrowdLevel.Plain:
                    bill.plain++;
                    bill.vertices += PlainVertices;
                    bill.triangles += PlainTriangles;
                    break;
            }
        }
        bill.builds = all.Count;
        int plainDraws = bill.plain == 0 ? 0 : Mathf.Min(bill.plain, PlainVariants) * PlainDraws;
        bill.draws = bill.whole * (WholeDraws + HatDraws) + used.Count + (bill.baked > 0 ? things : 0) + plainDraws;
        bill.shadowDraws = used.Count + under.Count;
        bill.bytes = (long)all.Count * bytesABuild;
        return bill;
    }
}
