// An opening in a place's wall: where along it, how wide and how high it is left.
public readonly struct PlaceOpening
{
    public readonly float at, wide, sill, high;

    public PlaceOpening(float at, float wide, float high, float sill = 0f)
    {
        this.at = at;
        this.wide = wide;
        this.high = high;
        this.sill = sill;
    }
}
