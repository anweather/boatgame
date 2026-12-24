// How the one who ties herself on holds herself, and the children who watch and run with the water (-hold-the-rope, brief 389): an act on their own bones (LiveBody), eased from the one before, and then what no act has: where each hand is and what it is shut on, the whole body leaned out or hanging, a face. What she does when is RopeFolk's.
using UnityEngine;

public sealed class RopeBody
{
    public const float Eases = 0.35f, HandsIn = 2.8f, TipsAtMost = 2.6f, Follows = 8f;

    public struct Asked
    {
        public Vector3 at;
        public float yaw, turns, gone, feels;
        public PersonAct act;
        public Vector3? looks, left, right, along;
        public bool speaks, still;
        public FaceShape mood;
        public Vector3 pivot;
        public float tips, shut;
    }

    public readonly LiveBody live;
    readonly float[] holds = new float[2];
    readonly Vector3[] hand = new Vector3[2];
    readonly float[] shuts = new float[2];
    PersonAct act, was;
    float actTime, wasTime, share = 1f, clock, metres;
    Vector3? along;
    bool begun;

    public float yaw, tips;
    Vector3 pivot = Vector3.up;

    public RopeBody(LivePerson who, PersonActing acting, int seed) => live = new LiveBody(who, acting, seed) { makesWay = true };

    public Vector3 InWorld(Vector3 own) => live.Now.at + live.Now.Turned * own;

    public Vector3 Palm(int side) => InWorld(live.pose.PalmAt(side));

    public Vector3 Waist(float up = 0.92f) => InWorld(live.pose.at[PersonBones.Hips] + Vector3.up * (up - 0.92f + 0.05f));

    public Vector3 Eyes => InWorld(live.pose.EyesAt);

    public static (Vector3 fingers, Vector3 palm) Fist(int side, Vector3 rod)
    {
        var palm = Vector3.ProjectOnPlane(new Vector3(side == 0 ? 0.95f : -0.95f, 0.25f, 0f), rod).normalized;
        return (side == 0 ? Vector3.Cross(palm, rod) : Vector3.Cross(rod, palm), palm);
    }

    static float Turn(float from, float to) => Mathf.DeltaAngle(from * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad;

    void Does(PersonAct next)
    {
        if (next == act) return;
        if (next == was && share < 1f)
        {
            (was, wasTime, act, actTime, share) = (act, actTime, was, wasTime, 1f - share);
            return;
        }
        (was, wasTime, share) = (act, actTime, act == null ? 1f : 0f);
        (act, actTime) = (next, 0f);
    }

    public void Step(in Asked a, float dt)
    {
        clock += dt;
        if (!begun) (yaw, begun) = (a.yaw, true);
        yaw += Turn(yaw, a.yaw) * (1f - Mathf.Exp(-dt * a.turns));
        Does(a.act);
        share = Mathf.Min(1f, share + dt / Eases);
        bool walks = a.act.posture == Posture.Go && !a.still;
        metres += a.gone;
        actTime = a.still ? 0.3f : walks ? metres / (VillageLife.StrideMetres * live.who.frame.share) * a.act.seconds : actTime + dt;
        if (share < 1f && was != null && was.posture != Posture.Go) wasTime += dt;
        Vector3 at = a.at;
        Quaternion turned = Quaternion.Euler(0f, yaw * Mathf.Rad2Deg, 0f), tipped = default;
        tips = Mathf.MoveTowards(tips, a.tips, TipsAtMost * dt);
        if (a.tips != 0f) pivot = Vector3.MoveTowards(pivot, a.pivot - a.at, 3f * dt);
        if (tips != 0f)
        {
            var by = Quaternion.AngleAxis(tips * Mathf.Rad2Deg, Vector3.right);
            at += pivot - by * pivot;
            tipped = by * turned;
        }
        var now = new LiveNow
        {
            seen = true, at = at, turn = yaw * Mathf.Rad2Deg, tipped = tipped, act = act, actTime = actTime, seat = PersonActing.SeatHigh, was = was ?? act, wasTime = wasTime, wasSeat = PersonActing.SeatHigh, share = share, looks = a.looks,
            walks = walks, pace = dt > 0f ? a.gone / dt : 0f, mood = a.mood, feels = a.feels, speaks = a.speaks,
        };
        live.Step(now, clock, dt);
        along = a.along;
        Reaches(0, a.left, a.shut, dt);
        Reaches(1, a.right, a.shut, dt);
    }

    void Reaches(int side, Vector3? to, float shut, float dt)
    {
        var n = live.Now;
        if (to is { } wanted)
        {
            hand[side] = holds[side] < 0.02f ? wanted : Vector3.Lerp(hand[side], wanted, 1f - Mathf.Exp(-Follows * dt));
            shuts[side] = shut;
        }
        holds[side] = Mathf.MoveTowards(holds[side], to.HasValue ? 1f : 0f, dt * HandsIn);
        float w = PersonTurns.Soft(holds[side]);
        if (w <= 0.01f) return;
        var p = live.pose;
        var into = Quaternion.Inverse(n.Turned);
        float x = side == 0 ? -1f : 1f;
        Vector3 from = p.PalmAt(side), at = Vector3.Lerp(from, into * (hand[side] - n.at), w), shoulder = p.at[PersonBones.UpperArm(side)], arm = (at - shoulder).normalized;
        if (along is { } bar && w > 0.5f)
        {
            var rod = into * bar.normalized;
            var (fingers, palm) = Fist(side, rod);
            PersonHands.Put(p, side, at, fingers, palm, 1.2f, 0.014f);
            return;
        }
        PersonHands.Put(p, side, at, Vector3.Lerp(arm, new Vector3(-x * 0.35f, 0.1f, 0.9f), 0.4f), new Vector3(-x, -0.45f, 0.1f), Mathf.Lerp(0.3f, shuts[side], w));
    }
}
