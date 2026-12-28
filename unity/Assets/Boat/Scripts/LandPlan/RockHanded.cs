// A rock a place brings with it, handed to whoever raises the isle it stands on (-town, the city above the clouds; the islands of spires, as many as a world has: Beside; the islands of pools: Pooled): made from the isle's heights when that isle is raised, with the colours it is painted in; an isle whose ground is another's is answered with nothing. The rock is drawn, streamed and stood on as a worn gorge is (BrokenCliffsStep), and painted by the gorge's own shader; one that says it lies in beds (IBeddedRock) has them and its joints laid over that, and its town's lamps on it. One that stands higher than a height map can say brings its own shape for the far view (far).
using System;
using System.Threading;
using UnityEngine;

public sealed class RockHanded
{
    public delegate IBrokenRock Raised(float[] heights, int n, float step, float half);

    public readonly IMadeGround ground;
    public readonly Raised rock;
    public readonly CliffLook look;

    public Func<FarRock> far;

    sealed class All
    {
        public RockHanded town;
        public Func<IMadeGround, RockHanded> beside;
    }

    static All held = new();

    public RockHanded(IMadeGround ground, Raised rock, CliffLook look) => (this.ground, this.rock, this.look) = (ground, rock, look);

    public static void HandIn(RockHanded rock) => held = new All { town = rock, beside = held.beside };

    public static void Beside(Func<IMadeGround, RockHanded> others) => held = new All { town = held.town, beside = others };

    public static void AlsoBeside(Func<IMadeGround, RockHanded> more)
    {
        var before = held.beside;
        held = new All { town = held.town, beside = before == null ? more : ground => more(ground) ?? before(ground) };
    }

    public static bool Any => Volatile.Read(ref held) is { } all && (all.town != null || all.beside != null);

    public static RockHanded Of(IslandPlan plan)
    {
        if (plan.made == null) return null;
        var all = Volatile.Read(ref held);
        return all.town != null && plan.made == all.town.ground ? all.town : all.beside?.Invoke(plan.made);
    }
}

public sealed class FarRock
{
    public Vector3[] at, ways;
    public Color[] colours;
    public int[] tris;
    public Func<Vector2, float> bare;
}

public interface IBeddedRock
{
}

public interface ISeaLitRock : IBeddedRock
{
}

public interface IAiryRock
{
    float Ceiling(Vector3 local);
    BlownFalls.Piece Falls();
    System.Collections.Generic.List<CliffBirds.Bird> Birds();
}
