using UnityEngine;

// A far town as it stands in the played world, for what a crew brings there (D67): which one, where its own metres lie in the scene and how they are turned, whether it is laid out yet, and how near one must be to be there.
public abstract class FarStand
{
    public readonly FarTown town;

    protected FarStand(FarTown town) => this.town = town;

    public abstract bool Laid { get; }
    public abstract Vector3 Foot { get; }
    public virtual Quaternion Turn => Quaternion.identity;
    public virtual bool Moves => false;
    public virtual bool UnderAHill => false;
    public abstract bool Holds(Vector3 feet);
    protected virtual System.Collections.Generic.IReadOnlyList<TownPerson> Folk(float hour) => System.Array.Empty<TownPerson>();

    public Vector3? Somebody(Vector3 near, float within, float hour)
    {
        Vector3? best = null;
        var own = Own(near);
        foreach (var p in Folk(hour))
        {
            float off = (p.who.at - own).magnitude;
            if (p.Walks || p.who.Young || off >= within) continue;
            (best, within) = (World(p.who.at), off);
        }
        return best;
    }

    public Vector3 World(Vector3 own) => Foot + Turn * own;

    public Vector3 Own(Vector3 world) => Quaternion.Inverse(Turn) * (world - Foot);

    public static FarStand[] Asked()
    {
        var all = new System.Collections.Generic.List<FarStand>();
        if (TownInWorld.Asked == PeakHanging.Key) all.Add(new PeakStand());
        if (HollowInWorld.On) all.Add(new HollowStand());
        if (DeepInWorld.Asked) all.Add(new DeepStand());
        return all.ToArray();
    }
}

public sealed class PeakStand : FarStand
{
    const float Reach = 170f, Below = 60f;
    static readonly Vector3 Middle = new(100f, 10f, 92f);

    public PeakStand() : base(FarTown.Peak) { }

    public override bool Laid => TownInWorld.Instance != null && TownInWorld.Instance.Laid;
    public override Vector3 Foot => TownInWorld.Instance.Corner;
    protected override System.Collections.Generic.IReadOnlyList<TownPerson> Folk(float hour) => TownInWorld.Folk(hour);

    public override bool Holds(Vector3 feet)
    {
        var p = Own(feet) - Middle;
        return Mathf.Abs(p.y) < Below && new Vector2(p.x, p.z).sqrMagnitude < Reach * Reach;
    }
}

public sealed class HollowStand : FarStand
{
    public HollowStand() : base(FarTown.Hollow) { }

    public override bool Laid => HollowInWorld.Instance != null && HollowInWorld.Instance.Laid;
    public override Vector3 Foot => HollowLaying.Middle;
    public override bool UnderAHill => HillInWorld.Stands;
    protected override System.Collections.Generic.IReadOnlyList<TownPerson> Folk(float hour) => HollowInWorld.Instance.Folk(hour);
    public override bool Holds(Vector3 feet) => Own(feet).sqrMagnitude < HollowLaying.Reach * HollowLaying.Reach;
}

public sealed class DeepStand : FarStand
{
    public DeepStand() : base(FarTown.Deep) { }

    static DeepInWorld There => DeepInWorld.Instance;

    public override bool Laid => There != null && There.Laid && There.Body != null;
    public override Vector3 Foot => There.Lies.World(There.Body.ride.at);
    public override Quaternion Turn => Quaternion.Euler(0f, DeepTurned.Half, 0f);
    public override bool Moves => true;
    public override bool Holds(Vector3 feet) => There.Body.Holds(feet + Vector3.up * DeepInWorld.EyeHigh);

    public bool AtTheTown => There.Body.ride.along >= 1f;

    public Vector3 InTown(Vector3 own) => There.Lies.World(own);
}
