using UnityEngine;

public partial class Sailor
{
    bool WalkStep(float dt, float water, float depth, float nextGround)
    {
        bool onGround = at.y <= nextGround + 0.03f;
        if (onGround && jumped && depth < 0.5f)
        {
            rise = jumpSpeed;
            var facing = fly.sqrMagnitude > 0.01f ? fly : Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            if (Ahead(at, facing, null, false, out var to, out var deck) == Beyond.Boat)
                fly = JumpFor(at, to, deck.Root.Body.GetPointVelocity(to));
            JumpedFrom = at;
            JumpTop = at.y;
        }
        if (!onGround || rise > 0f)
        {
            rise = SailorSums.Fallen(rise, dt);
            at.y += rise * dt;
        }
        if (at.y <= nextGround)
        {
            at.y = nextGround;
            rise = 0f;
        }
        InAir = at.y > nextGround + 0.03f;
        JumpTop = Mathf.Max(JumpTop, at.y);
        if (InAir) TestTrail?.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}s feet {1:0.00} {2:0.00} {3:0.00}, ground {4:0.00}, water {5:0.00}; ", GameClock.Time, at.x, at.y, at.z, nextGround, water));
        if (InAir && rise <= 0f)
        {
            var deck = BoatUnder(at + Vector3.up * 1.2f, 1.3f, out var on);
            if (deck != null && on.y >= at.y)
            {
                Board(deck, on);
                return true;
            }
        }
        floatAt = water;
        Under = 0f;
        Breath = Mathf.Clamp01(Breath + dt / 3f);
        return false;
    }

    readonly Vector3[] feetAfoot = new Vector3[2];

    void PoseWalking(Vector3 head, Quaternion facing, Quaternion turned, Vector3[] hand)
    {
            for (int i = 0; i < 2; i++) hand[i] = Digging ? sandAt[i] : HeldOn(i, head, turned) ?? SailorSums.HandAhead(head, facing, i);
            var feet = feetAfoot;
            var hips = SailorSums.WalkPose(head, transform.position, turned, stroke, moving, feet);
            if (arms != null)
            {
                arms.Pose(head, turned, hand[0], hand[1], facing);
                arms.Stand(head, turned, hips, feet[0], feet[1], turned * Vector3.forward);
            }
    }
}
