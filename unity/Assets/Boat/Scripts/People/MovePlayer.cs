using System.Collections.Generic;
using UnityEngine;

// Plays moves one after another on one person (making/move.py's blend and making/stage.py's plan): a new one fades in over the last, the weight going first: hips and feet over the first seven tenths, the back a little after, the arms last. Each has its own pace and may start anywhere in it. What the hands must meet is asked of it once the body is laid.
public sealed class MovePlayer
{
    sealed class Playing
    {
        public PersonMove move;
        public float since, from, fade, pace;

        public float Time => since * pace + from;
    }

    readonly List<Playing> on = new();
    readonly Stack<Playing> spare = new();
    readonly MoveNow one = new();

    public MoveNow Now { get; } = new();

    public PersonMove Move => on.Count > 0 ? on[on.Count - 1].move : null;

    public float Time => on.Count > 0 ? on[on.Count - 1].Time : 0f;

    public bool Done => on.Count == 0 || !Move.loops && Time >= Move.seconds;

    public float Settled => on.Count == 0 ? 1f : In(on[on.Count - 1]);

    static float In(Playing p) => p.fade > 0f ? Mathf.Clamp01(p.since / p.fade) : 1f;

    public void Play(PersonMove move, float fade = 0.35f, float from = 0f, float pace = 1f, float late = 0f)
    {
        if (move == null) return;
        var next = spare.Count > 0 ? spare.Pop() : new Playing();
        (next.move, next.fade, next.from, next.pace, next.since) = (move, on.Count == 0 ? 0f : fade, from, pace, late);
        on.Add(next);
    }

    void Ended(int first)
    {
        for (int i = 0; i < first; i++) spare.Push(on[i]);
        on.RemoveRange(0, first);
    }

    public void Only(PersonMove move, float at)
    {
        Ended(on.Count);
        Play(move, 0f, at);
        Step(0f);
    }

    public void Step(float dt)
    {
        foreach (var p in on) p.since += dt;
        for (int i = on.Count - 1; i > 0; i--)
            if (In(on[i]) >= 1f)
            {
                Ended(i);
                break;
            }
        for (int i = 0; i < on.Count; i++)
        {
            on[i].move.At(on[i].Time, one);
            if (i == 0) Now.Take(one);
            else Blend(Now, one, In(on[i]));
        }
    }

    public static float Share(LimbGroup g, float u) => g switch
    {
        LimbGroup.LeftArm or LimbGroup.RightArm => PersonTurns.Soft((u - 0.3f) / 0.7f),
        LimbGroup.Trunk or LimbGroup.Head => PersonTurns.Soft((u - 0.12f) / 0.8f),
        _ => PersonTurns.Soft(u / 0.72f),
    };

    static void Blend(MoveNow a, MoveNow c, float u)
    {
        if (u <= 0f) return;
        for (int b = 0; b < PersonBones.Count; b++) a.whole[b] = PersonTurns.Mix(a.whole[b], c.whole[b], Share(PersonBones.Groups[b], u));
        for (int b = 0; b < PersonBones.Count; b++)
        {
            int up = PersonBones.Parents[b];
            a.turned[b] = up < 0 ? a.whole[b] : PersonTurns.Undone(a.whole[up]) * a.whole[b];
        }
        float w = PersonTurns.Soft(u / 0.72f);
        a.hips = Vector3.Lerp(a.hips, c.hips, w);
        a.gaze = Vector2.Lerp(a.gaze, c.gaze, w);
        for (int i = 0; i < a.face.Length; i++) a.face[i] = Mathf.Lerp(a.face[i], c.face[i], w);
    }

    public bool Meets(PersonPose p, int hand, out Vector3 wrist, out float share)
    {
        wrist = default;
        share = 0f;
        foreach (var playing in on)
        {
            float u = playing == on[0] && on.Count > 1 ? 1f - Share(LimbGroup.LeftArm, In(on[1])) : Share(LimbGroup.LeftArm, In(playing));
            foreach (var m in playing.move.meetings)
            {
                if (m.hand != hand) continue;
                var off = m.Place(playing.move.FrameAt(playing.Time), out float s) * p.frame.share;
                s *= u;
                if (s <= share) continue;
                share = s;
                wrist = AnchorAt(p, m.on, hand, out var turn) + turn * off;
                if (m.palm) wrist -= p.whole[PersonBones.Hand(hand)] * p.frame.palm[hand];
            }
        }
        return share > 0.001f;
    }

    public static Vector3 AnchorAt(PersonPose p, MeetsAt on, int hand, out Quaternion turn)
    {
        turn = Quaternion.identity;
        if (on == MeetsAt.World) return Vector3.zero;
        if (on == MeetsAt.Knee) return p.at[PersonBones.Shin(hand)];
        turn = p.whole[PersonBones.Hips];
        if (on == MeetsAt.Hip) return p.at[PersonBones.Thigh(hand)];
        var mark = on switch { MeetsAt.Belly => BodyMark.Belly, MeetsAt.Chest => BodyMark.Chest, MeetsAt.Mouth => BodyMark.Mouth, MeetsAt.Eye => BodyMark.Eye, MeetsAt.Ear => BodyMark.Ear, _ => BodyMark.Brow };
        turn = p.whole[p.frame.markOn[(int)mark]];
        return p.MarkAt(mark, hand);
    }

    public void Reach(PersonPose p, bool left, bool right)
    {
        for (int s = 0; s < 2; s++)
        {
            if (!(s == 0 ? left : right) || !Meets(p, s, out var wrist, out float share)) continue;
            int hand = PersonBones.Hand(s);
            p.Limb(PersonBones.UpperArm(s), PersonBones.LowerArm(s), hand, Vector3.Lerp(p.at[hand], wrist, share), p.Bend(PersonBones.UpperArm(s), PersonBones.LowerArm(s), hand));
        }
    }
}
