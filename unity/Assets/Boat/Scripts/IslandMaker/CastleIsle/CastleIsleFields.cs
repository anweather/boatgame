using UnityEngine;

// The rice terraces of the castle island (#1823).
public sealed class CastleIsleFields
{
    public CastleIsleFields(CastleIsleLand land) { }

    public bool Holds(Vector2 p, float round) => false;
}
