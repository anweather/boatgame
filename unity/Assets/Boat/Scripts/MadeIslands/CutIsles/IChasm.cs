using UnityEngine;

// A gap between two walls that leads the wind along itself, as CutWind asks it (brief 421): which way it runs, how far to either end of its middle, its middle line, how wide it is there over the water, and how far a place on the top lies behind its rim. The cut through an island is one; the gaps between needles (brief 427) may be others.
public interface IChasm
{
    int Seed { get; }
    Vector2 Along { get; }
    float LongHalf { get; }
    (float u, float v) In(Vector2 p);
    Vector2 At(float u, float v);
    float Mid(float v);
    float HalfOver(float v);
    float BehindTheRim(Vector2 p);
}
