using UnityEngine;

// The ship put to sea under the brim of the nearest island on a stem (brief 420): the Debug page's row "Sail under an island on a stem", there only with -stem-isles; -stem-start opens the game so. The ship lies outside the crack, where the hole in the land is overhead.
public sealed class SailUnderTheStem : SailToAnIsland
{
    public const int Rows = 162;
    public const float Outside = 34f;

    protected override bool Starts => StemSwitch.Starts;
    protected override string Told => "SAIL UNDER THE STEM";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (StemSwitch.On) PlaceRow<SailUnderTheStem>(Rows, "Sail under an island on a stem");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (StemSwitch.On) Stand<SailUnderTheStem>("Sail under the stem");
    }

    protected override (Vector3 at, float bearing)? Lies(int worldSeed)
    {
        var isle = StemIslesHanded.Current.Nearest(worldSeed, World.HomeCentre);
        if (isle == null) return null;
        return (isle.MooredInWorld + new Vector3(isle.Shape.crackWay.x, 0f, isle.Shape.crackWay.y) * Outside, isle.Shape.crackBearing + 180f);
    }
}
