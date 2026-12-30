using UnityEngine;

// The ship put to sea before the ordinary island nearest home whose hills thousands of years of water have shaped (#1770): the Debug page's row "Sail to the nearest worn island", there only with -old-land.
public sealed class SailToWornLand : SailToAnIsland
{
    public const int Rows = 173;
    public const float Least = 220f;

    protected override bool Starts => false;
    protected override string Told => "SAIL TO WORN LAND";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (IslandWorld.Current.OldLand) PlaceRow<SailToWornLand>(Rows, "Sail to the nearest worn island");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (IslandWorld.Current.OldLand) Stand<SailToWornLand>("Sail to worn land");
    }

    protected override (Vector3 at, float bearing)? Lies(int worldSeed)
    {
        if (IslandPlan.Source is not MadeIslands made) return null;
        var all = made.PlacedIn(worldSeed).FindAll(p => p.recipe.Years > 0);
        all.Sort((a, b) => World.Distance(a.centre, World.HomeCentre).CompareTo(World.Distance(b.centre, World.HomeCentre)));
        foreach (var p in all)
            if (Before(made.SettledOf(worldSeed, p).shape, p) is { } lies) return (new Vector3(lies.at.x, 0f, lies.at.y), lies.bearing);
        return null;
    }

    public static (Vector2 at, float bearing)? Before(IslandShape shape, PlacedIsland p)
    {
        float High(Vector2 at) => shape.Height(at - p.centre);
        return OffAShore.ShoreToward(High, p.centre, World.HomeCentre, p.recipe.Reach) is { } shore ? OffAShore.Of(High, shore, Least) : null;
    }
}
