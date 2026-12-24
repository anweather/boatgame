// The great shadow's picture on the sun (RocCookie) made on a worker (its host's to give: begins), the first of it before the shadow comes: asked each frame from Ahead seconds before a passing begins, it begins another picture as soon as the last is done and hands over the last one finished, so no frame works one out. AtOnce (a scripted run) makes it where it is asked, so the run is the same each time.
using System;
using UnityEngine;

public sealed class RocCookieAhead
{
    public const double Ahead = 3.0;

    readonly Action<Action> begins;
    byte[] made = new byte[RocCookie.Size * RocCookie.Size], shown = new byte[RocCookie.Size * RocCookie.Size];
    RocPassing madeFor;
    bool making;
    volatile bool done;

    public RocCookieAhead(Action<Action> begins) => this.begins = begins;

    public byte[] Cells => shown;

    public static bool Due(RocPassing p, double now) => p != null && now > p.begins - Ahead && now < p.ends;

    public bool Look(RocPassing p, double world, float seenAt, Vector3 right, Vector3 up, bool atOnce)
    {
        if (atOnce)
        {
            RocCookie.Fill(p, world, seenAt, right, up, shown);
            return true;
        }
        bool fresh = making && done && madeFor == p;
        if (making && !done) return false;
        if (fresh)
        {
            var was = shown;
            shown = made;
            made = was;
        }
        var into = made;
        madeFor = p;
        making = true;
        done = false;
        begins(() =>
        {
            RocCookie.Fill(p, world, seenAt, right, up, into);
            done = true;
        });
        return fresh;
    }
}
