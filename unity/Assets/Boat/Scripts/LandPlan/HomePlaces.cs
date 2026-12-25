// The five places to come upon on the grown home island (#1555, D28's minor sites): the lookout cairn on the summit, the notched stone on the west peak, the spring at the head of the hanging valley over the falls (the only ground in it gentler than 1 in 3), the great old tree in the lowland by the longest stream and the old camp above the far western beach; each found once on the shape every seed's grown home has (GrownHome.Shaped), so on the same ground whatever the seed, with the way it faces, the ground kept clear of what grows and lies there and the ground trodden bare; and the islands the cairn's flat stones point to, which are the seed's own.
using System.Collections.Generic;
using UnityEngine;

public enum HomePlaceKind { LookoutCairn, NotchedStone, Spring, GreatOldTree, OldCamp }

public readonly struct HomePlace
{
    public readonly HomePlaceKind kind;
    public readonly Vector2 local;
    public readonly float turn, reach, clear, trodden;

    public HomePlace(HomePlaceKind kind, Vector2 local, float turn)
    {
        this.kind = kind;
        this.local = local;
        this.turn = turn;
        reach = HomePlaces.Reach(kind);
        clear = HomePlaces.Clear(kind);
        trodden = HomePlaces.Trodden(kind);
    }

    public Vector2 World(IslandPlan plan) => plan.centre + local;
}

public readonly struct HomeSight
{
    public readonly string name;
    public readonly Vector2 centre;

    public HomeSight(string name, Vector2 centre)
    {
        this.name = name;
        this.centre = centre;
    }
}

public sealed class HomePlaces
{
    public const float Steepest = 1f / 3f, SlopeStep = 1.5f, Apart = 150f, FromVillage = 200f, OffKept = 20f;
    public const float TreeFromVillage = 450f, TreeBeside = 30f, TreeStreamFrom = 16f, TreeStreamTo = 75f, TreeStep = 8f, TreeHigh = 25f, TreeSeenFrom = 350f, ForestHigh = 21f, SeaEye = 2.7f;
    public const float SpringReach = 40f, SpringOffStream = 9f;
    public const float CampAshoreFrom = 40f, CampAshoreTo = 85f, CampLow = 4f, CampStep = 6f, CampOffStream = 25f;
    public const float StarHigh = 15f, StarClear = 4f, SkyLook = 700f, EyeHigh = 1.6f, StoneFoot = 1.2f, StarBeside = 1.5f;

    public static readonly HomePlaceKind[] Kinds = (HomePlaceKind[])System.Enum.GetValues(typeof(HomePlaceKind));

    public readonly HomePlace[] all;
    public readonly HomeSight[] sights;
    public readonly Vector3 starEye;

    HomePlaces(GrownHome g, HomePlace[] all, HomeSight[] sights)
    {
        this.all = all;
        this.sights = sights;
        var foot = this[HomePlaceKind.NotchedStone].local - new Vector2(0f, StoneFoot);
        starEye = new Vector3(foot.x, g.Height(g.centre + foot) + EyeHigh, foot.y);
    }

    public HomePlace this[HomePlaceKind kind] => all[(int)kind];

    public static float Reach(HomePlaceKind kind) => kind switch
    {
        HomePlaceKind.LookoutCairn => 3f,
        HomePlaceKind.NotchedStone => 3f,
        HomePlaceKind.Spring => 2.2f,
        HomePlaceKind.GreatOldTree => 7f,
        _ => 4f,
    };

    public static float Clear(HomePlaceKind kind) => kind switch
    {
        HomePlaceKind.LookoutCairn => 7f,
        HomePlaceKind.NotchedStone => 7f,
        HomePlaceKind.Spring => 5f,
        HomePlaceKind.GreatOldTree => 18f,
        _ => 7f,
    };

    public static float Trodden(HomePlaceKind kind) => kind switch
    {
        HomePlaceKind.GreatOldTree => 2f,
        HomePlaceKind.OldCamp => 1.8f,
        _ => 1.5f,
    };

    static readonly System.Lazy<HomePlace[]> Shaped = new(() => Find(GrownHome.OnTheShapedSeed));

    public static HomePlaces Of(GrownHome g) => new(g, Shaped.Value, new[]
    {
        new HomeSight("the forest island", IslandPlan.ForestCentreFrom(g.old)),
        new HomeSight("the valley isle", IslandPlan.ValleyCentre),
        new HomeSight("the wreck cay", g.wreckCentre),
    });

    public static HomePlace[] Find(GrownHome g) => new[]
    {
        Cairn(g),
        Stone(g),
        Spring(g),
        Tree(g),
        Camp(g),
    };

    public static float Slope(System.Func<Vector2, float> height, Vector2 at)
    {
        float dx = height(at + new Vector2(SlopeStep, 0f)) - height(at - new Vector2(SlopeStep, 0f));
        float dz = height(at + new Vector2(0f, SlopeStep)) - height(at - new Vector2(0f, SlopeStep));
        return Mathf.Sqrt(dx * dx + dz * dz) / (2f * SlopeStep);
    }

    public static float SteepestWithin(System.Func<Vector2, float> height, Vector2 at, float reach, float most = float.MaxValue)
    {
        float steepest = Slope(height, at);
        for (int k = 0; k < 16 && steepest <= most; k++)
        {
            float a = k * Mathf.PI / 4f, r = k < 8 ? reach : reach * 0.5f;
            steepest = Mathf.Max(steepest, Slope(height, at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r));
        }
        return steepest;
    }

    public static float SkylineToTheNorth(System.Func<Vector2, float> height, Vector2 at)
    {
        float eye = height(at) + EyeHigh, highest = -90f;
        for (float d = 6f; d <= SkyLook; d += 4f) highest = Mathf.Max(highest, Mathf.Atan2(height(at + new Vector2(0f, d)) - eye, d) * Mathf.Rad2Deg);
        return highest;
    }

    public static float Facing(Vector2 way) => Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);

    static HomePlace Best(GrownHome g, HomePlaceKind kind, IEnumerable<Vector2> tried, System.Func<Vector2, float> worth, System.Func<Vector2, float> turn)
    {
        Vector2? best = null;
        float most = float.MinValue;
        foreach (var at in tried)
        {
            float w = worth(at);
            if (w <= most || !Stands(g, kind, at)) continue;
            most = w;
            best = at;
        }
        if (best == null) throw new System.InvalidOperationException($"no ground on the grown home for the {kind}");
        return new HomePlace(kind, best.Value - g.centre, turn(best.Value));
    }

    static bool Stands(GrownHome g, HomePlaceKind kind, Vector2 at)
    {
        float reach = Reach(kind);
        return (at - g.village).magnitude > FromVillage && g.KeptOutside(at) > reach + OffKept && g.StreamDistance(at) > GrownHome.StreamHalf + reach
            && SteepestWithin(g.Height, at, reach, Steepest) <= Steepest && kind switch
            {
                HomePlaceKind.GreatOldTree => g.Zone(at) == GrownZone.Lowland,
                HomePlaceKind.NotchedStone => SkylineToTheNorth(g.Height, at) < StarHigh - StarClear,
                _ => true,
            };
    }

    static IEnumerable<Vector2> Around(Vector2 middle, float reach, float step)
    {
        for (float x = -reach; x <= reach; x += step)
            for (float z = -reach; z <= reach; z += step) yield return middle + new Vector2(x, z);
    }

    static HomePlace Cairn(GrownHome g) => Best(g, HomePlaceKind.LookoutCairn, Around(g.HighestAt, 24f, 2f), g.Height, _ => 0f);

    static HomePlace Stone(GrownHome g) => Best(g, HomePlaceKind.NotchedStone, Around(g.WestPeak, 60f, 3f), g.Height, _ => 0f);

    static HomePlace Spring(GrownHome g) => Best(g, HomePlaceKind.Spring, Around(g.falls.at[0], SpringReach, 2f), at =>
    {
        float off = g.StreamDistance(at);
        return off > SpringOffStream || g.Height(at) < g.falls.bed[g.fallsLip] ? float.MinValue : (at - g.HighestAt).magnitude;
    }, at => Facing(ToTheStream(g.falls, at)));

    static HomePlace Tree(GrownHome g)
    {
        var stream = g.streams[0];
        foreach (var s in g.streams)
            if (s.Length > stream.Length) stream = s;
        return Best(g, HomePlaceKind.GreatOldTree, Around((stream.low + stream.high) * 0.5f, (stream.high - stream.low).magnitude * 0.5f, TreeStep), at =>
        {
            float off = GrownHome.Nearest(stream, at, out _);
            if (off < TreeStreamFrom || off > TreeStreamTo || (at - g.village).magnitude < TreeFromVillage) return float.MinValue;
            return CrownOverTheForest(g, at, stream.mouth + stream.outward * TreeSeenFrom) - 2f * RisesBeside(g, at);
        }, at => Facing(ToTheStream(stream, at)));
    }

    static float RisesBeside(GrownHome g, Vector2 at)
    {
        float highest = 0f, here = g.Height(at);
        for (int k = 0; k < 12; k++)
        {
            float a = k * Mathf.PI / 6f;
            highest = Mathf.Max(highest, g.Height(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * TreeBeside) - here);
        }
        return highest;
    }

    public static float CrownOverTheForest(GrownHome g, Vector2 at, Vector2 from)
    {
        float top = g.Height(at) + TreeHigh, away = (at - from).magnitude, line = 0f;
        var way = (at - from) / away;
        for (float d = 20f; d < away - Clear(HomePlaceKind.GreatOldTree); d += 8f)
        {
            float ground = g.Shape(from + way * d, out _, out _, out float ashore);
            float high = ground + (ashore > GrownHome.ScrubReach ? ForestHigh : 0f);
            line = Mathf.Max(line, (high - SeaEye) / d);
        }
        return top - SeaEye - line * away;
    }

    static HomePlace Camp(GrownHome g)
    {
        var west = g.World(g.eastEnd + g.length - CampAshoreTo, 0f);
        return Best(g, HomePlaceKind.OldCamp, Around(west, 200f, CampStep), at =>
        {
            g.Shape(at, out _, out _, out float ashore);
            if (ashore < CampAshoreFrom || ashore > CampAshoreTo || g.Height(at) < CampLow || g.StreamDistance(at) < CampOffStream) return float.MinValue;
            return g.Local(at).x - ashore;
        }, _ => Facing(g.along));
    }

    static Vector2 ToTheStream(GrownStream stream, Vector2 at)
    {
        var nearest = stream.at[0];
        foreach (var p in stream.at)
            if ((p - at).sqrMagnitude < (nearest - at).sqrMagnitude) nearest = p;
        return nearest - at;
    }

    public float Outside(Vector2 local, out HomePlace nearest)
    {
        nearest = all[0];
        float least = float.MaxValue;
        foreach (var p in all)
        {
            float d = (local - p.local).magnitude - p.clear;
            if (d >= least) continue;
            least = d;
            nearest = p;
        }
        return least;
    }

    public bool Clears(Vector2 local, float reach) => Outside(local, out _) < reach;

    public bool InTheStarsWay(Vector3 foot, float height)
    {
        float north = foot.z - starEye.z, crown = height * 0.3f + StarBeside;
        if (north < 0f || Mathf.Abs(foot.x - starEye.x) > crown) return false;
        return Mathf.Atan2(foot.y + height - starEye.y, Mathf.Max(0.1f, north - crown)) * Mathf.Rad2Deg > StarHigh - StarClear;
    }

    public float Grown(Vector2 local, float fade)
    {
        float grown = 1f;
        foreach (var p in all) grown = Mathf.Min(grown, Mathf.SmoothStep(0f, 1f, ((local - p.local).magnitude - p.trodden) / fade));
        return grown;
    }

    public WornPath TroddenAt(IslandPlan plan, HomePlaceKind kind)
    {
        var p = this[kind];
        var ground = kind switch
        {
            HomePlaceKind.GreatOldTree or HomePlaceKind.Spring => PathGround.ForestFloor,
            HomePlaceKind.OldCamp => PathGround.DryGrass,
            _ => PathGround.Rock,
        };
        return WornPath.Trodden(p.World(plan), p.trodden, 1f, ground, plan.seed + (int)kind);
    }

    public static void OffThePlaces<T>(IslandPlan plan, List<T> pieces, System.Func<T, Vector2> localOf, System.Func<T, float> reachOf)
    {
        if (plan.Places == null || pieces == null) return;
        pieces.RemoveAll(p => plan.Places.Clears(localOf(p), reachOf(p)));
    }
}
