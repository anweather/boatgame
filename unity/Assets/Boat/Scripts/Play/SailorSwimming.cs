using UnityEngine;

public partial class Sailor
{
    void SwimStep(Vector2 move, float dt, float water, float depth, Vector3 flow, Vector3 steady, Vector3 step)
    {
        var was = own.at;
        OwnSwim.Drifts(Numbers, own, flow, steady, dt);
        CarriedBy = dt > 1e-5f ? CurrentFelt.Eased(CarriedBy, (own.at - was) / dt, true, dt) : CarriedBy;
        var skull = at + Vector3.up * standHeight;
        int near = Physics.OverlapSphereNonAlloc(skull, OwnSwim.HullClear, overlaps, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < near; i++)
            if (overlaps[i].attachedRigidbody != null && overlaps[i].GetComponentInParent<Boat>() != null)
                OwnSwim.PushedOffBy(own, skull - overlaps[i].ClosestPoint(skull), dt);
        float eye = OwnSwim.Sinks(Numbers, own, pitch, move.y, water, depth, Sinking, testDepth ?? -1f, dt);
        if (Under > OwnSwim.Dived)
        {
            int over = Physics.RaycastNonAlloc(new Vector3(at.x, eye, at.z), Vector3.up, hits, 3f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < over; i++)
                if (hits[i].rigidbody == null) OwnSwim.RoofAt(own, hits[i].distance);
        }
        OwnSwim.Settles(Numbers, own, step, pitch, move.y, dt);
    }

    public Vector3 CarriedBy { get; private set; }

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
