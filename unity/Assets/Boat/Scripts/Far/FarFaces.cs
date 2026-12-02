// The far view's faces on what is above it (R19): the islands' seed the far shapes are made for and whether an island is shown near, where its far shape hands over, and the water over the eye, which the sea hands in itself (Underwater) so the air written is the water's when the eye is under it. The game fills the islands' before the first scene loads (Play/SeaFacesFilled); the far view names nothing above itself.
public static class FarFaces
{
    public static IFarIslands Islands { get; set; }
    public static IEyeInWater Water { get; set; }
}

public interface IFarIslands
{
    bool Here { get; }
    int Seed { get; }
    bool ShowsNear(IslandPlan plan);
}

public interface IEyeInWater
{
    bool Showing { get; }
    UnityEngine.Color Level { get; }
    float Density { get; }
}
