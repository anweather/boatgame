// What an island's hills hide from the player's eye now (#1647): BehindHills made again on a worker as the eye moves, kept only while it holds for where the eye is, so what is not known to be hidden is drawn. The coarse ground drawn far off hides by its own heights, and while the one ground gives way to the other nothing is hidden. The boxes the drawers ask about (HiddenBoxes) are answered on that same worker and change over with the hills, so a drawer reads an answer and works none out. Version changes whenever the answer may have.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class HillsSeen : IHides
{
    public const string OffFlag = "-no-hills-hide";
    public static readonly bool Off = CommandLine.Has(OffFlag);
    public const float HandsOver = 0.12f;

    public readonly HillGround near, far;
    readonly Vector3 centre;
    readonly float nearTo;
    BehindHills now;
    Task<Answer> asking;
    readonly List<HiddenBoxes> asks = new();

    sealed class Answer
    {
        public BehindHills behind;
        public (HiddenBoxes boxes, bool[] hidden)[] answers;
    }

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
                Take(made);
                nowNear = askedNear;
            }
        }
        if (now != null && (ground != nowNear || !now.Holds(eye)))
        {
            now = null;
            foreach (var boxes in asks) boxes.NoneHidden(this);
            Version++;
        }
        if (ground is not { } isNear || asking != null || now != null && !now.Moved(eye)) return;
        askedNear = isNear;
        var of = isNear ? near : far;
        var asked = new (HiddenBoxes boxes, Vector3[] lo, Vector3[] hi, int count)[asks.Count];
        for (int k = 0; k < asked.Length; k++) asked[k] = asks[k].Lend();
        if (atOnce)
        {
            Take(Asked(of, eye, asked));
            nowNear = isNear;
        }
        else asking = LowWork.Run(() => Asked(of, eye, asked));
    }

    Answer Asked(HillGround of, Vector3 eye, (HiddenBoxes boxes, Vector3[] lo, Vector3[] hi, int count)[] asked)
    {
        var behind = new BehindHills(of, eye);
        var answers = new (HiddenBoxes, bool[])[asked.Length];
        for (int a = 0; a < asked.Length; a++)
        {
            var (boxes, lo, hi, count) = asked[a];
            var hidden = new bool[lo.Length];
            for (int k = 0; k < count; k++) hidden[k] = behind.Hides(lo[k] - centre, hi[k] - centre);
            answers[a] = (boxes, hidden);
        }
        return new Answer { behind = behind, answers = answers };
    }

    void Take(Answer made)
    {
        now = made.behind;
        int answered = 0;
        foreach (var (boxes, hidden) in made.answers)
        {
            boxes.Take(this, hidden);
            answered++;
        }
        for (int k = answered; k < asks.Count; k++) asks[k].AskAll(this);
        Version++;
    }

    public void Asks(HiddenBoxes boxes) => asks.Add(boxes);

    public bool Hides(Vector3 lo, Vector3 hi) => now != null && now.Hides(lo - centre, hi - centre);
}
