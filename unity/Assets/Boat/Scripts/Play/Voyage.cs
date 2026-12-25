using UnityEngine;

// What one machine says of the crew's boats it runs while everybody sits (#1667): whether any is under way, the first reason to stop, how fast she may go and how far ahead land is. Only the machine that runs a boat feels her strike, tip or fill, so each tells of its own and the host takes them together (Both). It travels as four numbers.
public struct Voyage
{
    public const float FarAway = 1e6f;

    public bool underway;
    public Hurry.Why why;
    public float top, landAhead;

    public static Voyage None => new() { top = Hurry.OpenSea, landAhead = FarAway };

    public static Voyage Both(Voyage a, Voyage b)
    {
        if (!a.underway) return b;
        if (!b.underway) return a;
        return new Voyage { underway = true, why = Hurry.StopsFor(a.why) ? a.why : b.why, top = Mathf.Min(a.top, b.top), landAhead = Mathf.Min(a.landAhead, b.landAhead) };
    }

    public Vector4 Packed() => new(underway ? 1f : 0f, (int)why, top, Mathf.Round(Mathf.Min(landAhead, FarAway) / 10f) * 10f);

    public static Voyage From(Vector4 told) => told.x < 0.5f ? None : new Voyage { underway = true, why = (Hurry.Why)Mathf.RoundToInt(told.y), top = told.z, landAhead = told.w };
}
