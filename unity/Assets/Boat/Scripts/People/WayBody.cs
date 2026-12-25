using UnityEngine;

// What making way does to a whole body (#149, PeopleMakeWay, LiveBody): the walk eased out to a stand as somebody waits and into short steps as somebody who stood gives way, a sitter's feet drawn in, and the signs: a nod, a hand raised, a look back from the waist, a hand laid on the child beside them, a lamp lifted to see a face by. It is laid over whatever the person was at, and what the hands carry stays carried.
public sealed class WayBody
{
    public const float SignIn = 0.35f, FeetBack = 0.2f, Waist = 0.7f, StepShare = 0.8f, BackLook = 1f;

    readonly PersonActing acting;
    readonly PersonPose other;
    readonly Quaternion[] wholes = new Quaternion[PersonBones.Count];
    static readonly PersonAct stands = PersonActs.Of("listening, standing"), steps = PersonActs.Of("walking"), greets = PersonActs.Of("greeting, standing"), lamp = PersonActs.Of("a lamp lifted, standing");

    public WayBody(PersonFrame frame, PersonActing acting)
    {
        this.acting = acting;
        other = new PersonPose(frame);
        var greet = acting.MoveOf(greets);
        greeting = g => g is LimbGroup.RightArm or LimbGroup.LeftArm && greet.Owns(g);
    }

    public static LiveNow Now(VillageLife life, LivePerson who, float t, in WayAside aside) => Laid(life.Now(who, t - aside.behind), aside, who.frame);

    public static LiveNow Laid(LiveNow n, in WayAside aside, PersonFrame frame)
    {
        if (!n.seen || !aside.on) return n;
        n.at = aside.at;
        n.turn = aside.turn;
        n.actTime = Phase(n, aside, frame);
        return n;
    }

    static float Phase(in LiveNow n, in WayAside aside, PersonFrame frame) => n.actTime + (n.walks ? aside.steps / (VillageLife.StrideMetres * frame.share) * n.act.seconds : 0f);

    public static float Sign(in WayAside a) => a.sign == WaySign.None ? 0f : PersonTurns.Soft(Mathf.Min(a.signSince, a.signFor - a.signSince) / SignIn);

    static bool Low(LimbGroup g) => g is LimbGroup.Hips or LimbGroup.Legs;

    void Mixed(PersonPose p, float share, System.Func<LimbGroup, bool> of)
    {
        if (share <= 0f) return;
        for (int b = 0; b < PersonBones.Count; b++) wholes[b] = of(PersonBones.Groups[b]) ? PersonTurns.Mix(p.whole[b], other.whole[b], share) : p.whole[b];
        bool low = of(LimbGroup.Legs);
        var hips = low ? Vector3.Lerp(p.hips, other.hips, share) : p.hips;
        p.FromWhole(wholes, hips);
    }

    static readonly System.Func<LimbGroup, bool> legs = Low, all = _ => true, rightArm = g => g == LimbGroup.RightArm;
    readonly System.Func<LimbGroup, bool> greeting;

    public void Lay(PersonPose p, in LiveNow n, in WayAside a, PersonFrame frame, Vector3? child)
    {
        if (!a.on) return;
        bool upright = n.walks || n.act.posture is Posture.Stand;
        if (n.walks && a.stride < 1f && (a.steps != 0f || a.behind != 0f || a.waits))
        {
            bool full = n.act.thing == PersonThing.None;
            acting.Lay(other, n.act.thing == PersonThing.Jar ? PersonActs.Of("a jar on the head, standing") : stands, 0f);
            Mixed(p, 1f - a.stride, full ? all : legs);
        }
        else if (!n.walks && upright && a.stride > 0.02f)
        {
            float turns = a.steps / (VillageLife.StrideMetres * frame.share) * steps.seconds;
            acting.Lay(other, steps, Mathf.Repeat(turns, steps.seconds));
            Mixed(p, a.stride * StepShare, legs);
        }
        if (a.feetIn > 0f && n.act.Seated)
            for (int s = 0; s < 2; s++)
            {
                int foot = PersonBones.Foot(s), shin = PersonBones.Shin(s);
                p.Leg(s, p.at[foot] + new Vector3(0f, 0.012f * Mathf.Sin(Mathf.PI * a.feetIn), -FeetBack * a.feetIn * frame.share), p.at[shin] - (p.at[PersonBones.Thigh(s)] + p.at[foot]) * 0.5f, p.whole[foot]);
            }
        float w = Sign(a);
        if (w <= 0f) return;
        bool rightFree = n.act.thing is PersonThing.None && upright;
        switch (a.sign)
        {
            case WaySign.Greet when rightFree:
                acting.Lay(other, greets, a.signSince);
                Mixed(p, w, greeting);
                break;
            case WaySign.Lamp when rightFree:
                acting.Lay(other, lamp, a.signSince);
                Mixed(p, w, rightArm);
                break;
            case WaySign.LookBack:
                var to = Quaternion.Euler(0f, -n.turn, 0f) * (a.looks - n.at);
                float round = Mathf.Clamp(Mathf.Atan2(to.x, to.z), -BackLook, BackLook) * Waist * w;
                p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.up, round * 0.5f));
                p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.up, round * 0.5f));
                p.Solve();
                break;
            case WaySign.ChildHand when upright && child is { } crown:
                var on = Quaternion.Euler(0f, -n.turn, 0f) * (crown - n.at);
                int side = on.x < 0f ? 0 : 1;
                if (n.act.thing != PersonThing.None && side == 1) break;
                var palm = Vector3.Lerp(p.PalmAt(side), on + Vector3.up * 0.03f, w);
                PersonHands.Put(p, side, palm, Vector3.Lerp(Vector3.down, new Vector3(on.x, 0.05f, on.z).normalized, w), Vector3.Lerp(new Vector3(side == 0 ? 1f : -1f, 0f, 0f), Vector3.down, w), 0.2f);
                break;
        }
        if (a.sign is WaySign.Nod or WaySign.Greet)
        {
            float dip = Mathf.Sin(Mathf.PI * Mathf.Clamp01((a.signSince - 0.25f) / 0.6f)) * (a.sign == WaySign.Nod ? 0.3f : 0.16f);
            p.Turn(PersonBones.Head, PersonTurns.About(Vector3.right, dip));
            p.Turn(PersonBones.Neck, PersonTurns.About(Vector3.right, dip * 0.4f));
            p.Solve();
        }
    }
}
