using UnityEngine;

// A boat handed to another machine eased, not jumped (B229, D19): the machine that ran her and now shows a copy keeps her going as she went (her way and speed at the handover) while the copy's stream, which comes in from behind her, catches up; the gap is taken up into an offset that dies away over Settle seconds, so no frame moves her more than a few centimetres past her going. A jump of over Teleport metres (a boat laid somewhere) is never eased.
public sealed class HandoverEase
{
    public const float For = 2f, Settle = 0.6f, Teleport = 20f, Gone = 0.001f;

    Vector3 offset, going, lastRaw;
    float left;

    public bool Easing => left > 0f || offset.sqrMagnitude > Gone * Gone;

    public Vector3 Offset => offset;

    public void Begin(Vector3 shown, Vector3 goingThen)
    {
        lastRaw = shown - offset;
        going = new Vector3(goingThen.x, 0f, goingThen.z);
        left = For;
    }

    public void Stop()
    {
        offset = Vector3.zero;
        left = 0f;
    }

    public Vector3 Step(Vector3 raw, float dt)
    {
        if (!Easing || dt <= 0f)
        {
            lastRaw = raw;
            return raw + offset;
        }
        var moved = raw - lastRaw;
        lastRaw = raw;
        if (moved.magnitude > Teleport)
        {
            Stop();
            return raw;
        }
        if (left > 0f)
        {
            var past = moved - going * dt;
            offset -= new Vector3(past.x, 0f, past.z);
            left -= dt;
        }
        offset *= Mathf.Exp(-dt / Settle);
        if (left <= 0f && offset.sqrMagnitude <= Gone * Gone) offset = Vector3.zero;
        return raw + offset;
    }
}
