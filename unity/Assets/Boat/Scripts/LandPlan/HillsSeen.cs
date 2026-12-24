// What an island's hills hide from the player's eye now (#1647): BehindHills made again on a worker as the eye moves, kept only while it holds for where the eye is, so what is not known to be hidden is drawn. The coarse ground drawn far off hides by its own heights, and while the one ground gives way to the other nothing is hidden. Version changes whenever the answer may have.
using System;
using System.Threading.Tasks;
using UnityEngine;

public sealed class HillsSeen
{
    public const string OffFlag = "-no-hills-hide";
    public static bool Off = CommandLine.Has(OffFlag);
    public const float HandsOver = 0.12f;

    public readonly HillGround near, far;
    readonly Vector3 centre;
    readonly float nearTo;
    BehindHills now;
    Task<BehindHills> asking;
    bool askedNear, nowNear;

    public int Version { get; private set; } = 1;

    public HillsSeen(HillGround near, HillGround far, Vector3 centre, float nearTo)
    {
        this.near = near;
        this.far = far;
        this.centre = centre;
        this.nearTo = nearTo;
    }

    public static HillGround Every(int every, float[] heights, int n, float step, float half, Func<int, int, bool> hole)
    {
        int m = (n - 1) / every + 1;
        var some = new float[m * m];
        for (int k = 0; k < some.Length; k++) some[k] = heights[k / m * every * n + k % m * every];
        return new HillGround(some, m, step * every, half, hole == null ? null : (i, j) =>
        {
            for (int c = 0; c < every * every; c++)
                if (hole(i * every + c % every, j * every + c / every)) return true;
            return false;
        });
    }

    bool? NearDrawn(Vector3 eye) => eye.magnitude < nearTo * (1f - HandsOver) ? true : eye.magnitude > nearTo * (1f + HandsOver) ? false : null;

    public void Look(Vector3 world, bool atOnce)
    {
        var eye = world - centre;
        var ground = Off ? null : NearDrawn(eye);
        if (asking != null && (asking.IsCompleted || atOnce))
        {
            var made = asking.IsFaulted ? null : asking.Result;
            asking = null;
            if (made != null)
            {
                now = made;
                nowNear = askedNear;
                Version++;
            }
        }
        if (now != null && (ground != nowNear || !now.Holds(eye)))
        {
            now = null;
            Version++;
        }
        if (ground is not { } isNear || asking != null || now != null && !now.Moved(eye)) return;
        askedNear = isNear;
        var of = isNear ? near : far;
        if (atOnce)
        {
            now = new BehindHills(of, eye);
            nowNear = isNear;
            Version++;
        }
        else asking = LowWork.Run(() => new BehindHills(of, eye));
    }

    public bool Hides(Vector3 lo, Vector3 hi) => now != null && now.Hides(lo - centre, hi - centre);
}

public sealed class HiddenBoxes
{
    bool[] hidden = Array.Empty<bool>();
    int version;

    public bool Look(HillsSeen hills, int count)
    {
        int v = hills?.Version ?? 0;
        if (v == version && hidden.Length == count) return false;
        version = v;
        if (hidden.Length != count) hidden = new bool[count];
        return true;
    }

    public void Look(HillsSeen hills, int count, Func<int, (Vector3 lo, Vector3 hi)> boxOf)
    {
        if (!Look(hills, count)) return;
        for (int k = 0; k < count; k++)
        {
            var (lo, hi) = boxOf(k);
            hidden[k] = hills != null && hills.Hides(lo, hi);
        }
    }

    public bool this[int k]
    {
        get => hidden[k];
        set => hidden[k] = value;
    }
}
