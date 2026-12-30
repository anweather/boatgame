using UnityEngine;

// The arms held up by an empty hand (B252, the user), whatever the other hand holds; while something is aimed at, the trigger is the hand that takes it, and only an arm above the head stays (24 December: beside every villager lies something that can be taken, and a wave there was dropped); above the head or out to the side is a raised hand, a wave (Raised). The arms: each arm by its own side's buttons (B319, the user: the left trigger and bumper the left arm, the right ones the right arm), out in front from the trigger, above the head from the bumper, out to the side from both. A hand that holds its purse open (#1563) is no arm held up. Plain C#, built in the core.
public enum FreePose
{
    None,
    Ahead,
    Above,
    Aside,
}

public readonly struct ArmPoses
{
    public readonly FreePose left, right;

    public ArmPoses(FreePose left, FreePose right)
    {
        this.left = left;
        this.right = right;
    }

    public static ArmPoses Both(FreePose pose) => new(pose, pose);

    public FreePose Of(int i) => i == 0 ? left : right;

    public bool Has(FreePose pose) => left == pose || right == pose;

    public bool BothAre(FreePose pose) => left == pose && right == pose;

    public static bool IsRaised(FreePose pose) => pose is FreePose.Above or FreePose.Aside;

    public bool Raised => IsRaised(left) || IsRaised(right);

    public bool Any => left != FreePose.None || right != FreePose.None;
}

public static class FreeHands
{
    public const float Reach = 0.62f;
    public const int AheadBit = 0x800000, AboveBit = 0x1000000, LeftAheadBit = 0x2000000, LeftAboveBit = 0x4000000, LeftPurseBit = 0x8000000, PurseBit = 0x10000000, LeftBowlBit = 0x20000000, BowlBit = 0x40000000;

    public static FreePose From(bool front, bool up) => front && up ? FreePose.Aside : front ? FreePose.Ahead : up ? FreePose.Above : FreePose.None;

    public static ArmPoses From(bool leftFront, bool leftUp, bool rightFront, bool rightUp) => new(From(leftFront, leftUp), From(rightFront, rightUp));

    static FreePose Open(FreePose pose, bool empty, bool aimedAtSomething) => empty && (!aimedAtSomething || pose == FreePose.Above) ? pose : FreePose.None;

    public static ArmPoses Open(ArmPoses poses, bool leftEmpty, bool rightEmpty, bool aimedAtSomething) => new(Open(poses.left, leftEmpty, aimedAtSomething), Open(poses.right, rightEmpty, aimedAtSomething));

    public static ArmPoses OnlyRaised(ArmPoses poses) => new(poses.left == FreePose.Above ? FreePose.Above : FreePose.None, poses.right == FreePose.Above ? FreePose.Above : FreePose.None);

    public static ArmPoses Without(ArmPoses poses, int hand) => hand == 0 ? new(FreePose.None, poses.right) : hand == 1 ? new(poses.left, FreePose.None) : poses;

    public static int PurseBits(int hand) => hand == 0 ? LeftPurseBit : hand == 1 ? PurseBit : 0;

    public static int PurseIn(int bits) => (bits & LeftPurseBit) != 0 ? 0 : (bits & PurseBit) != 0 ? 1 : -1;

    public static int BowlBits(int hand) => hand == 0 ? LeftBowlBit : hand == 1 ? BowlBit : 0;

    public static int BowlIn(int bits) => (bits & LeftBowlBit) != 0 ? 0 : (bits & BowlBit) != 0 ? 1 : -1;

    static int Bits(FreePose pose, int ahead, int above) => pose == FreePose.Ahead ? ahead : pose == FreePose.Above ? above : pose == FreePose.Aside ? ahead | above : 0;

    public static int Bits(ArmPoses poses) => Bits(poses.left, LeftAheadBit, LeftAboveBit) | Bits(poses.right, AheadBit, AboveBit);

    public static ArmPoses FromBits(int bits) => From((bits & LeftAheadBit) != 0, (bits & LeftAboveBit) != 0, (bits & AheadBit) != 0, (bits & AboveBit) != 0);

    public static Vector3? Hand(FreePose pose, int i, Vector3 shoulder, Quaternion body, Quaternion look, float reach = Reach)
    {
        float side = i == 0 ? -1f : 1f;
        Vector3 way;
        switch (pose)
        {
            case FreePose.Ahead: return shoulder + look * Vector3.forward * reach;
            case FreePose.Above: way = new Vector3(side * 0.15f, 1f, 0.08f); break;
            case FreePose.Aside: way = new Vector3(side, 0.05f, 0.05f); break;
            default: return null;
        }
        return shoulder + body * way.normalized * reach;
    }
}
