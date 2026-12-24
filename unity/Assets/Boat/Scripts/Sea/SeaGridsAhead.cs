using System;
using System.Threading.Tasks;
using UnityEngine;

// The sea's grid for a new height of the eye, made on a worker (#1647): the deck's has 188 thousand corners, and the frame in which an eye climbed past a step used to wait for its new one. Until it is there the sea keeps the grid it has, and the spacing its waves are drawn by with it. Asked for at once (the sea's first, or outside play) it is made by whoever asks.
public sealed class SeaGridsAhead
{
    public sealed class Grid
    {
        public Vector3[] positions, normals;
        public int[] triangles;
    }

    readonly Func<float, float, Grid> make;
    Task<Grid> making;
    float reachMade, heightMade;

    public SeaGridsAhead(Func<float, float, Grid> make) => this.make = make;

    public static Grid Of(float fine, float fineHalf, float reach, float growth, float height)
    {
        var (positions, triangles, normals) = SeaRings.Grid(SeaRings.Stops(fine, fineHalf, reach, growth, height));
        return new Grid { positions = positions, triangles = triangles, normals = normals };
    }

    public bool Ready(float reach, float height, bool atOnce, out Grid grid)
    {
        grid = null;
        if (atOnce)
        {
            grid = make(reach, height);
            return true;
        }
        if (making != null && !making.IsCompleted) return false;
        if (making == null || reachMade != reach || heightMade != height)
        {
            (reachMade, heightMade) = (reach, height);
            making = LowWork.Run(() => make(reach, height));
            return false;
        }
        var done = making;
        making = null;
        grid = done.GetAwaiter().GetResult();
        return true;
    }
}
