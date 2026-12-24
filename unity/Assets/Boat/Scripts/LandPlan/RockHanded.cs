// A rock a place brings with it, handed to whoever raises the isle it stands on (-town, the city above the clouds; the islands of spires, as many as a world has: Beside): made from the isle's heights when that isle is raised, with the colours it is painted in; an isle whose ground is another's is answered with nothing. The rock is drawn, streamed and stood on as a worn gorge is (BrokenCliffsStep), and painted by the gorge's own shader; one that says it lies in beds (IBeddedRock) has them and its joints laid over that, and its town's lamps on it.
using System;
using System.Threading;

public sealed class RockHanded
{
    public delegate IBrokenRock Raised(float[] heights, int n, float step, float half);

    public readonly IMadeGround ground;
    public readonly Raised rock;
    public readonly CliffLook look;

    static RockHanded held;
    static Func<IMadeGround, RockHanded> beside;

    public RockHanded(IMadeGround ground, Raised rock, CliffLook look) => (this.ground, this.rock, this.look) = (ground, rock, look);

    public static void HandIn(RockHanded rock) => Volatile.Write(ref held, rock);

    public static void Beside(Func<IMadeGround, RockHanded> others) => Volatile.Write(ref beside, others);

    public static bool Any => Volatile.Read(ref held) != null || Volatile.Read(ref beside) != null;

    public static RockHanded Of(IslandPlan plan)
    {
        if (plan.made == null) return null;
        return Volatile.Read(ref held) is { } h && plan.made == h.ground ? h : Volatile.Read(ref beside)?.Invoke(plan.made);
    }
}

public interface IBeddedRock
{
}
