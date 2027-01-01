using System.Collections.Generic;
using UnityEngine;

// A plant's or a stone's shape ready for the card (brief 638): its colours held to the gloss they may have, its second corners' numbers and its box, worked out wherever it is made, a worker mostly, so that the thread that draws only hands the lists over.
public sealed class ShapeReady
{
    public readonly ForestShapes.Shape shape;
    public readonly List<Color> colours;
    public readonly List<Vector4> second;
    public readonly Vector3 low, high;

    public ShapeReady(ForestShapes.Shape shape, float glossiest)
    {
        this.shape = shape;
        colours = shape.colors.ConvertAll(c => new Color(c.r, c.g, c.b, Mathf.Min(c.a, glossiest)));
        second = shape.Second();
        if (shape.verts.Count == 0) return;
        low = high = shape.verts[0];
        foreach (var v in shape.verts) (low, high) = (Vector3.Min(low, v), Vector3.Max(high, v));
    }
}
