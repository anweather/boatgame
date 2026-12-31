using System;
using UnityEngine;

// The sea under something that burns, asked once a step and answered for each of its patches (#1592, 660): along a raft between her stern, her middle and her bow, or one height for a loose thing. One is kept for each, so asking makes nothing new.
public sealed class SeaUnder
{
    readonly Func<Vector3, float> along, level;
    Vector3 at, fore;
    float half, stern, middle, bow;

    public SeaUnder() => (along, level) = (AlongAt, _ => middle);

    public Func<Vector3, float> Along(Vector3 at, Vector3 fore, float half, float stern, float middle, float bow)
    {
        (this.at, this.fore, this.half, this.stern, this.middle, this.bow) = (at, fore, half, stern, middle, bow);
        return along;
    }

    public Func<Vector3, float> Level(float sea)
    {
        middle = sea;
        return level;
    }

    float AlongAt(Vector3 p)
    {
        float share = Mathf.Clamp(Vector3.Dot(p - at, fore) / half, -1f, 1f);
        return share >= 0f ? Mathf.Lerp(middle, bow, share) : Mathf.Lerp(middle, stern, -share);
    }
}
