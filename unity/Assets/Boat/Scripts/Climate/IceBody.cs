using UnityEngine;

// A body of ice (W10, D57): a block, a stack or a berg as one record, its size in metres (across, up, along), its packing and whether it floats; worn by the melt rule (IceMelt) exactly, each open face back by the same wear, so it lasts by its size and loses weight by its surface: afloat every face wears, lying on a deck or the ground its bottom is kept. Stepped a game minute at a time, or worn in one sum while the wear stays the same; the two agree, and its meltwater is the ice it lost, a kilogram a litre.
public readonly struct IceBody
{
    public readonly Vector3 Size;
    public readonly IceMelt.Packing Packing;
    public readonly bool Afloat;

    public IceBody(Vector3 size, IceMelt.Packing packing = IceMelt.Packing.Bare, bool afloat = false)
    {
        Size = size.x > 0f && size.y > 0f && size.z > 0f ? size : Vector3.zero;
        Packing = packing;
        Afloat = afloat;
    }

    public static IceBody Block(float side, IceMelt.Packing packing = IceMelt.Packing.Bare, bool afloat = false) =>
        new IceBody(new Vector3(side, side, side), packing, afloat);

    public bool Gone => Size.x <= 0f;

    public float Volume => Size.x * Size.y * Size.z;

    public float Mass => Volume * IceMelt.Density;

    public float Surface => Gone ? 0f : 2f * Size.y * (Size.x + Size.z) + Size.x * Size.z * (Afloat ? 2f : 1f);

    float UpWears => Afloat ? 2f : 1f;

    public IceBody Worn(float faceWear)
    {
        float w = Mathf.Max(0f, faceWear);
        return new IceBody(new Vector3(Size.x - 2f * w, Size.y - UpWears * w, Size.z - 2f * w), Packing, Afloat);
    }

    public IceBody After(float faceWearADay, double gameDays) => Worn((float)(faceWearADay * gameDays));

    public float WearToGo => Gone ? 0f : Mathf.Min(Mathf.Min(Size.x, Size.z) * 0.5f, Size.y / UpWears);

    public double Life(float faceWearADay) => faceWearADay <= 0f ? double.PositiveInfinity : WearToGo / (double)faceWearADay;

    public float MeltwaterLitres(IceBody after) => Mathf.Max(0f, Mass - after.Mass);

    public float MeltwaterPerSecond(float faceWearADay) => (float)(Surface * Mathf.Max(0f, faceWearADay) * IceMelt.Density / GameDay.Seconds);

    public IceBody With(IceMelt.Packing packing) => new IceBody(Size, packing, Afloat);

    public IceBody Floating(bool afloat) => new IceBody(Size, Packing, afloat);
}
