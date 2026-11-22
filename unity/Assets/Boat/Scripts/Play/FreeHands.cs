using UnityEngine;

// The arms held up with nothing in the hands and nothing aimed at (B252, the user): out in front, above the head or out to the sides, from the hand buttons. Plain C#, built in the core.
public enum FreePose
{
    None,
    Ahead,
    Above,
    Aside,
}

public static class FreeHands
{
    public const float Reach = 0.62f;
    public const int AheadBit = 0x800000, AboveBit = 0x1000000;

    public static FreePose From(bool front, bool up) => front && up ? FreePose.Aside : front ? FreePose.Ahead : up ? FreePose.Above : FreePose.None;

    public static FreePose Open(FreePose pose, bool handsEmpty, bool aimedAtSomething) => handsEmpty && !aimedAtSomething ? pose : FreePose.None;

    public static int Bits(FreePose pose) => pose == FreePose.Ahead ? AheadBit : pose == FreePose.Above ? AboveBit : pose == FreePose.Aside ? AheadBit | AboveBit : 0;

    public static FreePose FromBits(int bits) => From((bits & AheadBit) != 0, (bits & AboveBit) != 0);

    public static Vector3? Hand(FreePose pose, int i, Vector3 shoulder, Quaternion body, float reach = Reach)
    {
        float side = i == 0 ? -1f : 1f;
        Vector3 way;
        switch (pose)
        {
            case FreePose.Ahead: way = new Vector3(side * 0.12f, 0.05f, 1f); break;
            case FreePose.Above: way = new Vector3(side * 0.15f, 1f, 0.08f); break;
            case FreePose.Aside: way = new Vector3(side, 0.05f, 0.05f); break;
            default: return null;
        }
        return shoulder + body * way.normalized * reach;
    }
}
