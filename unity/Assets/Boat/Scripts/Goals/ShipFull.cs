// When a crew's ship counts as lost (D67): she has been full of water for GoneAfter seconds on end, and what was not made fast has gone to the bottom under her; it goes once, and again only after she has been bailed below half and filled anew. A sea that slops her full for a moment takes nothing.
public sealed class ShipFull
{
    public const float GoneAfter = 20f, BailedBelow = 0.5f;

    float full;
    bool gone;

    public bool Loses(bool swamped, float fill, float dt)
    {
        if (fill < BailedBelow) gone = false;
        full = swamped ? full + dt : 0f;
        if (gone || full < GoneAfter) return false;
        gone = true;
        return true;
    }
}
