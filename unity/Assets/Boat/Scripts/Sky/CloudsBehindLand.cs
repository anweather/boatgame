using UnityEngine.Rendering;

// Where the clouds are not worked out, for land or a wall stands before them (#1779): a card that draws the full clouds draws them after the solid things, right before the sky, when their depth is this frame's at every detail, and leaves out each dot with no sky within a tile of it (CloudPass.shader, Open).
// Not on Metal, where the trace is a job of its own before anything solid, nor with the light clouds, which may have no depth to read. -clouds-everywhere works them all out, to measure one way against the other.
public static class CloudsBehindLand
{
    public const string Flag = "-clouds-everywhere";
    public const int Tile = 4;

    static readonly bool everywhere = CommandLine.Has(Flag);

    public static bool LeftOut(GraphicsDeviceType card, bool light, bool playing) => playing && !everywhere && !light && card != GraphicsDeviceType.Metal;

    public static int Tiles(int dots) => (dots + Tile - 1) / Tile;
}
