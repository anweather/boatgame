// The trial's shark that warns (E1321): fixed steps from the moment it notices a swimmer (a look pass at a distance, a display, a fast close pass), no chance in any of them, ended at any time by a swimmer who gets far enough off or, in the second rule, who has plainly been swimming away.
using UnityEngine;

public enum SharkDoing { Lurks, Looks, Displays, Passes, Leaves }

public sealed class WarningRules
{
    public string name;
    public float notice = 25f, lookAt = 7f, lookFor = 6f, stays = 10f, displayFor = 5f, ends = 15f, awayFor = 0f, passWithin = 1.5f;
}

public sealed class WarningTrial
{
    public readonly WarningRules rules;
    public SharkDoing doing = SharkDoing.Lurks;
    public Vector3 at, going;
    public float since, display, awaySince;

    public WarningTrial(WarningRules rules, Vector3 at, Vector3 going)
    {
        this.rules = rules;
        this.at = at;
        this.going = going;
    }

    void Turn(SharkDoing to)
    {
        doing = to;
        since = 0f;
    }

    public void Step(Vector3 swimmer, Vector3 swims, FishKind kind, float dt)
    {
        since += dt;
        var to = swimmer - at;
        float off = to.magnitude;
        var toward = to / Mathf.Max(off, 0.01f);
        bool leaving = Vector3.Dot(swims, toward) > 0.5f;
        awaySince = leaving ? awaySince + dt : 0f;
        bool ended = off > rules.ends || rules.awayFor > 0f && awaySince >= rules.awayFor;
        var want = going;
        float pace = kind.cruise;
        var round = Vector3.Cross(Vector3.up, toward);
        switch (doing)
        {
            case SharkDoing.Lurks:
                if (off < rules.notice) Turn(SharkDoing.Looks);
                break;
            case SharkDoing.Looks:
                want = off > rules.lookAt + 1f ? toward * 1f : round + toward * ((off - rules.lookAt) * 0.4f);
                pace = off > rules.lookAt + 1f ? kind.cruise * 1.5f : kind.cruise;
                if (off > rules.lookAt + 1f) since = 0f;
                if (since > rules.lookFor) Turn(off < rules.stays && awaySince < 1f ? SharkDoing.Displays : SharkDoing.Leaves);
                break;
            case SharkDoing.Displays:
                want = round + toward * ((off - rules.lookAt) * 0.4f);
                pace = kind.cruise * 0.7f;
                if (ended) Turn(SharkDoing.Leaves);
                else if (since > rules.displayFor) Turn(SharkDoing.Passes);
                break;
            case SharkDoing.Passes:
                want = since < 0.1f || off > rules.passWithin + 1.5f && Vector3.Dot(going, toward) > 0f ? toward + round * (rules.passWithin / Mathf.Max(off, 1f)) : going;
                pace = kind.burst;
                if (since > 4f) Turn(SharkDoing.Leaves);
                break;
            case SharkDoing.Leaves:
                want = -toward;
                break;
        }
        going += Vector3.ClampMagnitude(want.normalized * pace - going, (doing == SharkDoing.Passes ? 8f : 2f) * dt);
        at += going * dt;
        display = Mathf.MoveTowards(display, doing == SharkDoing.Displays ? 1f : 0f, dt / 0.8f);
    }

    public FishPose Pose(float beat, float clock) => new()
    {
        beat = beat,
        strength = Mathf.Lerp(0.8f, 1.6f, display),
        finsDown = display * 1.15f,
        hunch = display * 0.55f,
        headSwing = display * 1.1f * Mathf.Sin(clock * 3.5f),
    };
}
