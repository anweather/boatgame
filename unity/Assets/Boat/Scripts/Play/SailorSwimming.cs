using UnityEngine;

public partial class Sailor
{
    void SwimStep(Vector2 move, float dt, float water, float depth, Vector3 flow, Vector3 step)
    {
        at += new Vector3(flow.x, 0f, flow.z) * (carried * dt * Mathf.Exp(-Under / 3f));
        var skull = at + Vector3.up * standHeight;
        int near = Physics.OverlapSphereNonAlloc(skull, HullClear, overlaps, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < near; i++)
        {
            var hull = overlaps[i];
            if (hull.attachedRigidbody == null || hull.GetComponentInParent<Boat>() == null) continue;
            var off = skull - hull.ClosestPoint(skull);
            float gap = off.magnitude;
            if (gap >= HullClear) continue;
            if (gap < 0.02f) { Under += 2.5f * dt; continue; }
            var push = off / gap * (HullClear - gap);
            at += new Vector3(push.x, 0f, push.z);
            if (push.y < 0f) Under += -push.y;
        }
        floatAt = Mathf.Lerp(floatAt, water, 1f - Mathf.Exp(-dt / Mathf.Lerp(0.1f, 1.1f, swimCalm)));
        floatAt = Mathf.Max(floatAt, water - headAbove + 0.05f);
        float down = Mathf.Sin(pitch * Mathf.Deg2Rad) * move.y * swimSpeed;
        if (Under <= 0f && pitch < 25f) down = 0f;
        if (Breath <= 0f) down = -1.6f;
        else if (Under > 0f) down -= 0.3f;
        if (Sinking) down = 1.2f;
        Under = Mathf.Clamp(Under + down * dt, 0f, Mathf.Min(deepest, Mathf.Max(0f, depth - 0.7f)));
        if (testDepth is { } held)
        {
            Under = Mathf.Clamp(held, 0f, Mathf.Min(deepest, Mathf.Max(0f, depth - 0.7f)));
            Breath = 1f;
        }
        if (Under > 0.05f)
        {
            float eyeNow = floatAt + headAbove - Under;
            int over = Physics.RaycastNonAlloc(new Vector3(at.x, eyeNow, at.z), Vector3.up, hits, 3f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < over; i++)
                if (hits[i].rigidbody == null && hits[i].distance < 0.4f) Under += 0.4f - hits[i].distance;
        }
        Breath = Mathf.Clamp01(Breath + (Under > 0.05f ? -dt / breathFor : dt / 3f));
        if (Under > 0f) at -= step * (1f - Mathf.Cos(pitch * Mathf.Deg2Rad)) * Mathf.Clamp01(move.y);
        at.y = floatAt + headAbove - Under - standHeight;
        stroke += (Under > 0f ? 0.5f : 0.35f) * (1f - moving) * dt;
    }

    readonly Vector3[] feetSwimming = new Vector3[2];

    void PoseSwimming(Vector3 head, Quaternion facing, Quaternion turned, bool dived, Vector3[] hand)
    {
            var lie = dived ? Quaternion.Euler(Mathf.Clamp(pitch, -60f, 75f), yaw, 0f) : turned;
            float beat = Mathf.Repeat(stroke * 0.35f, 1f), size = 0.45f + 0.55f * moving;
            Vector3 reach = new(0.07f, -0.24f, 0.62f), wide = new(0.4f, -0.44f, 0.24f), tucked = new(0.12f, -0.46f, 0.24f), across;
            if (beat < 0.35f) across = Vector3.Lerp(reach, wide, Mathf.SmoothStep(0f, 1f, beat / 0.35f));
            else if (beat < 0.6f) across = Vector3.Lerp(wide, tucked, Mathf.SmoothStep(0f, 1f, (beat - 0.35f) / 0.25f));
            else across = Vector3.Lerp(tucked, reach, Mathf.SmoothStep(0f, 1f, (beat - 0.6f) / 0.4f));
            across = Vector3.Lerp(new Vector3(0.22f, -0.32f, 0.4f), across, size);
            for (int i = 0; i < 2; i++) hand[i] = head + lie * new Vector3(i == 0 ? -across.x : across.x, across.y, across.z);
            float drawn = beat < 0.35f ? 0f : beat < 0.6f ? Mathf.SmoothStep(0f, 1f, (beat - 0.35f) / 0.25f) : 1f - Mathf.SmoothStep(0f, 1f, (beat - 0.6f) / 0.25f);
            drawn *= size;
            var hips = head + lie * (dived ? new Vector3(0f, -0.28f, -0.62f) : new Vector3(0f, -0.62f, -0.38f));
            var back = dived ? new Vector3(0f, -0.05f, -1f) : new Vector3(0f, -0.72f, -0.7f).normalized;
            var feet = feetSwimming;
            for (int i = 0; i < 2; i++)
            {
                float sgn = i == 0 ? -1f : 1f;
                feet[i] = hips + lie * (back * Mathf.Lerp(0.86f, 0.45f, drawn) + new Vector3(sgn * Mathf.Lerp(0.1f, 0.34f, drawn), 0f, 0f));
            }
            if (arms != null)
            {
                arms.Pose(head, lie, hand[0], hand[1], facing);
                arms.Stand(head, lie, hips, feet[0], feet[1], lie * new Vector3(0f, dived ? -1f : -0.3f, dived ? 0.2f : 1f));
            }
    }
}
