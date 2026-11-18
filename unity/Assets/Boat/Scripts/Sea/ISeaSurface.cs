using UnityEngine;

// The sea's surface as a hull asks of it (T14): the height (world y) and the water's velocity at each of the first n places. Sea answers it in the game, SeaWaves on a level (OpenSea) in the core.
public interface ISeaSurface
{
    void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity);
}
