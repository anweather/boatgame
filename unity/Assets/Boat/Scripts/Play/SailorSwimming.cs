using UnityEngine;

public partial class Sailor
{
    void SwimStep(Vector2 move, float dt, float water, float depth, Vector3 flow, Vector3 steady, Vector3 step)
    {
        at += SailorDeeds.Drifted(flow, steady, carried, dt, Under);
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
            var push = SailorDeeds.PushedOff(off, gap, HullClear);
            at += SailorDeeds.Flat(push);
            if (push.y < 0f) Under += -push.y;
        }
        floatAt = SailorSums.Floated(floatAt, water, dt, swimCalm, headAbove);
        float down = SailorSums.SwimDown(pitch, move.y, swimSpeed, Under, Breath, Sinking);
        Under = Mathf.Clamp(Under + down * dt, 0f, SailorSums.UnderAtMost(deepest, depth));
        if (testDepth is { } held)
        {
            Under = Mathf.Clamp(held, 0f, SailorSums.UnderAtMost(deepest, depth));
            Breath = 1f;
        }
        if (Under > 0.05f)
        {
            float eyeNow = floatAt + headAbove - Under;
            int over = Physics.RaycastNonAlloc(new Vector3(at.x, eyeNow, at.z), Vector3.up, hits, 3f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < over; i++)
                if (hits[i].rigidbody == null && hits[i].distance < 0.4f) Under += SailorDeeds.RoofPush(hits[i].distance);
        }
        Breath = SailorSums.Breathed(Breath, Under, dt, breathFor);
        if (Under > 0f) at -= SailorDeeds.DivedBack(step, pitch, move.y);
        at.y = SailorDeeds.SwimmingY(floatAt, headAbove, Under, standHeight);
        stroke += SailorSums.Stroked(Under, moving, dt);
    }

    readonly Vector3[] feetSwimming = new Vector3[2];

    void PoseSwimming(Vector3 head, Quaternion facing, Quaternion turned, bool dived, Vector3[] hand)
    {
            var lie = SailorSums.SwimLie(dived, pitch, yaw, turned);
            var feet = feetSwimming;
            var hips = SailorSums.SwimPose(head, lie, dived, stroke, moving, hand, feet);
            if (arms != null)
            {
                arms.Pose(head, lie, hand[0], hand[1], facing);
                arms.Stand(head, lie, hips, feet[0], feet[1], SailorSums.SwimKnees(lie, dived));
            }
    }
}
