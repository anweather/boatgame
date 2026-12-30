using UnityEngine;

// The ship put to sea in the bay before the castle town's quay (#1824): the Debug page's row "Sail to the castle town", there only with -castle-town; -castle-town-start opens the game so. The quay lies ahead, with the walls and the lord's castle over it.
public sealed class SailToTheCastleTown : SailToAnIsland
{
    public const int Rows = 171;
    public const float Off = 300f, Abreast = -38f, ToTheQuay = 270f;

    public static readonly Vector2 InTheBay = new(CastleDocks.Front + Off, Abreast);

    protected override bool Starts => CastleSwitch.Starts;
    protected override string Told => "SAIL TO THE CASTLE TOWN";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (CastleSwitch.On) PlaceRow<SailToTheCastleTown>(Rows, "Sail to the castle town");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (CastleSwitch.On) Stand<SailToTheCastleTown>("Sail to the castle town");
    }

    protected override (Vector3 at, float bearing)? Lies(int worldSeed)
    {
        if (CastleHanded.Current?.Of(worldSeed) is not { } isle) return null;
        var at = isle.centre + InTheBay;
        return (new Vector3(at.x, 0f, at.y), ToTheQuay);
    }
}
