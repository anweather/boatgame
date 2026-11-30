using UnityEngine;

// A strike's ring wave put into the sea (SeaHeightSources): the hulls float on its RingRise and the sea's shader draws its ring.
public sealed class RingInSea : ISeaHeightSource
{
    public readonly RingRise Rise;

    public RingInSea(RingRise rise) => Rise = rise;

    public bool Over(double world) => Rise.Over(world);

    public float HeightAt(Vector3 at, double world) => (float)Rise.HeightAt(at.x, at.z, world);

    public Vector3 FlowAt(Vector3 at, double world)
    {
        if (!Rise.Started(world)) return Vector3.zero;
        var (x, y, z) = Rise.FlowAt(at.x, at.z, world);
        return new Vector3((float)x, (float)y, (float)z);
    }

    public bool DrawnRing(double world, out Vector4 place, out Vector4 crest)
    {
        bool drawn = Rise.Drawn(world, out var p, out var c);
        place = new Vector4((float)p.x, (float)p.z, (float)p.middle, (float)p.halfWidth);
        crest = new Vector4((float)c.height, (float)c.perMetre, (float)c.shift, 0f);
        return drawn;
    }
}
