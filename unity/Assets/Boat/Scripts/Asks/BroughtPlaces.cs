using UnityEngine;

// Where in each of the three far towns a thing is laid down, where its people lay what they give for it (D67), in each town's own metres as its plan has them: the hanging side's corner, the hollow's lake, the bell that hangs under the sea. A thing counts as laid when it lies still, in nobody's hand, within the place's reach.
public readonly struct BroughtPlace
{
    public readonly FarTown town;
    public readonly Brought thing;
    public readonly Vector3 at;
    public readonly float turn, reach;

    public BroughtPlace(FarTown town, Brought thing, Vector3 at, float turn, float reach)
    {
        this.town = town;
        this.thing = thing;
        this.at = at;
        this.turn = turn;
        this.reach = reach;
    }

    public bool Holds(Vector3 p) => Mathf.Abs(p.y - at.y) < BroughtPlaces.UpTo && new Vector2(p.x - at.x, p.z - at.z).sqrMagnitude < reach * reach;
}

public static class BroughtPlaces
{
    public const float UpTo = 2f, StillFor = 0.5f, SeenFrom = 7f;

    public static readonly Vector3 Lip = new(23.4f, 20.05f, 112.4f), LipCloth = new(22.7f, 19.9f, 111.2f), LipBench = new(27.4f, 20.05f, 110.3f);
    public static readonly Vector3 Stage = new(149.6f, 0.75f, -160.2f), Skiff = new(143.4f, 0f, -163.4f), Colour = new(8f, 9.4f, 24f);

    public static Vector3 GatePost(bool underAHill) => underAHill ? new Vector3(184f, 0.6f, -176.8f) : new Vector3(150.6f, 1.6f, -157.4f);

    public static Vector3 GlassAt(int k) => k == 0 ? DeepRock.OnWall(31.5f, -9.8f, 7.4f) : DeepRock.OnWall(34f, DeepRock.Street + 3f, 6f);

    public static readonly BroughtPlace[] All =
    {
        new(FarTown.Peak, Brought.Fish, new(156.8f, 4.04f, 93.1f), 180f, 1.3f),
        new(FarTown.Peak, Brought.Salt, new(153.9f, 4.04f, 93.6f), 180f, 0.8f),
        new(FarTown.Peak, Brought.Timber, new(27.4f, 20.05f, 110.3f), 0f, 2.6f),
        new(FarTown.Hollow, Brought.Timber, new(98.2f, 1.35f, -73.8f), 40f, 2.6f),
        new(FarTown.Hollow, Brought.Nut, new(28.6f, 3f, 31.6f), 0f, 1.3f),
        new(FarTown.Hollow, Brought.Flax, new(28.6f, 3f, 31.6f), 0f, 1.3f),
        new(FarTown.Hollow, Brought.Cloth, new(28.6f, 3f, 31.6f), 0f, 1.3f),
        new(FarTown.Deep, Brought.Flame, new(0f, 0.34f, 0.55f), 0f, 0.5f),
    };

    public static BroughtPlace Of(FarTown town, Brought thing)
    {
        foreach (var p in All)
            if (p.town == town && p.thing == thing) return p;
        return default;
    }

    public static bool Welcomes(BroughtPlace place, Vector3 carried) => place.reach > 0f && Mathf.Abs(carried.y - place.at.y) < UpTo && (carried - place.at).sqrMagnitude < SeenFrom * SeenFrom;

    public static BroughtPlace? For(FarTown town, Brought thing, Vector3 at)
    {
        foreach (var p in All)
            if (p.town == town && p.thing == thing && p.Holds(at)) return p;
        return null;
    }

    public static (Vector3 at, float yaw) GivesAt(FarTown town, TownGift gift) => (town, gift) switch
    {
        (FarTown.Peak, _) => (new Vector3(154.7f, 4.14f, 92.3f), 180f),
        (FarTown.Hollow, TownGift.LidLamp) => (new Vector3(97.3f, 1.56f, -72.4f), 40f),
        (FarTown.Hollow, _) => (new Vector3(27.2f, 3.1f, 31.2f), 0f),
        _ => (new Vector3(0f, 0.5f, -0.6f), 0f),
    };
}
