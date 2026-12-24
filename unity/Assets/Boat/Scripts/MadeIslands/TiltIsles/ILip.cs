using UnityEngine;

// An edge that ends in the air, as the wind on it (LipWind), what is thrown over it and what one hears at it ask it (brief 441): how far a place lies behind the lip (before it: less than nought), which way is out, how high the lip stands there, and how high the ground is.
public interface ILip
{
    float Behind(Vector2 p);
    Vector2 Outward(Vector2 p);
    float LipOver(Vector2 p);
    float TopAt(Vector2 p);
}
