using UnityEngine;

// What the water about a boat wets of her patches (B465): the sea outside soaks what it can reach, her hull's own patches and anything at or over the ship's main deck, open over her side where a wave comes aboard, never the floors and walls inside her watertight hull; the water in her bilge soaks what lies under its level. PatchesShown in play and BoatFire in the core both soak through it.
public sealed class BoatSoak
{
    public const float InsideBelow = ShipPlan.MainDeck - 0.05f;

    readonly PatchWeather weather;
    readonly bool[] reached;

    public BoatSoak(PatchWeather weather, Patches set, bool ship)
    {
        this.weather = weather;
        reached = new bool[set.Count];
        for (int i = 0; i < set.Count; i++) reached[i] = !ship || SeaReaches(set, i);
    }

    public static bool SeaReaches(Patches set, int i) =>
        BoatPatches.RoleOf(set.SkinOf(i)).part == BoatPatches.Part.Hull || set.PlaceOf(i).y >= InsideBelow;

    public bool Reaches(int i) => reached[i];

    public static float BilgeLevel(Bilge bilge) =>
        bilge == null || bilge.Water <= 1e-5f ? float.NegativeInfinity : bilge.Floored ? bilge.FloorY + bilge.Depth : bilge.Surface.height;

    public void Soak(System.Func<Vector3, float> seaAt, float bilgeLevel, float spray = -1f)
    {
        weather.SoakUnder(seaAt, spray, reached);
        if (!float.IsNegativeInfinity(bilgeLevel)) weather.SoakUnderLevel(bilgeLevel);
    }
}
