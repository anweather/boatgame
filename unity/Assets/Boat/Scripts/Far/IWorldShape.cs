using UnityEngine;

// The world's shape as the drawing sees it (B175, unity/docs/islands-and-land.md "The world's radius"): how far a point at a distance from the eye and a height is drawn below (or above) where a flat world would put it, the horizon from a height and how far below level it is seen (its dip, as a slope, from an eye no lower than WorldShapes.LowestEye: Air.hlsl's HorizonDip is the same), and the map's wrap (World). The boats, the waves and the physics stay flat; only the drawing and how far things are seen follow it. SphereWorld is a ball of any radius, FlatWorld none; WorldShapes gives the one the pace's dial asks for.
public interface IWorldShape
{
    float Radius { get; }
    float Drop(float distance, float height);
    float Horizon(float height);
    float HorizonDip(float height);
    float Wrap(float x);
    Vector2 Offset(Vector2 from, Vector2 to);
    Vector4 ForShaders { get; }
}
