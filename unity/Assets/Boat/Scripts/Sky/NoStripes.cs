// No level stripes in far cloud (#1795, brief 564; off, -no-stripes turns it on): how damp and how overcast the air is gets asked every 2,500 m along a look and runs evenly between. Every look began its askings where it enters the clouds, so what a straight line between two of them misses fell on the same rows of the picture in every frame, and stood there as level streaks. On, each look begins its askings its own share of a stretch earlier, by the shift its steps have, so the misses fall elsewhere in each frame and even out as the frames are gathered. A compiled form of the clouds' trace (Shaders/SkyCommon.hlsl Clouds), only with the sky's looks. docs/research/looks/no-stripes/README.md.
public static class NoStripes
{
    public const string Flag = "-no-stripes", Keyword = "SKY_NO_STRIPES";

    public static readonly bool On = CommandLine.Has(Flag);

    public static bool Drawn(string looks, bool on) => on && (looks == SkyLooks.All || looks == SkyLooks.Mixed);
}
