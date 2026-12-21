using Chem;

// A made hillside for #1426's measure: a square of the valley's own ragged grass (ValleyCells' wetness noise, Mid grass, from a corner of the isle's noise) on a plane rising toward the north (or, turned, toward the south) at a set slope.
public sealed class HillSource : IChunkSource
{
    readonly ValleyCells valley;
    readonly int ox, oy;
    public readonly int size;
    public readonly float rise, cellMetres;
    public readonly bool turned;

    public HillSource(ValleyCells valley, int size, float degrees, int ox, int oy, bool turned)
    {
        this.valley = valley;
        this.size = size;
        this.ox = ox;
        this.oy = oy;
        cellMetres = valley.ground.cell;
        this.turned = turned;
        rise = (float)SlopeTrial.RiseOf(degrees);
    }

    public string Version => $"hill:{size}:{rise}:{ox}:{oy}:{turned}";

    public float HeightOf(int x, int y) => (turned ? y : size - y) * cellMetres * rise;

    public void Make(int x, int y, Cell cell)
    {
        cell.T = valley.GrassAt(MadeLook.Mid, x + ox, y + oy);
        cell.Water = 0;
    }
}
