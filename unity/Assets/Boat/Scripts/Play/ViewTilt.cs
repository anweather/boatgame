using UnityEngine;

// The tilt the eyes are seen to have over where they look (#466): a deck's share of its boat's tilt, a swimmer's or a flier's roll; when what one stands on or how one rides it changes, the tilt seen is kept and goes to the new one by the one ease (SailorSums.RollSeen), so no way on or off a boat turns the view in one frame.
public struct ViewTilt
{
    public const int OffAllBoats = 0;

    Quaternion seen, left;
    float roll;
    int stoodOn;
    bool begun;

    public static int Aboard(int boat, bool seated) => boat * 2 + (seated ? 1 : 2);

    public Quaternion Turned(int on, Quaternion deck, float rollWanted, Quaternion look, float dt)
    {
        roll = on == OffAllBoats ? SailorSums.RollSeen(roll, rollWanted, dt) : 0f;
        var wanted = deck * look * Quaternion.Euler(0f, 0f, roll) * Quaternion.Inverse(look);
        if (!begun) left = Quaternion.identity;
        else if (on != stoodOn) left = seen * Quaternion.Inverse(wanted);
        begun = true;
        stoodOn = on;
        left = Eased(left, dt);
        seen = left * wanted;
        return seen * look;
    }

    static Quaternion Eased(Quaternion left, float dt)
    {
        float degrees = Degrees(left);
        return degrees < 1e-3f ? Quaternion.identity : Quaternion.Slerp(Quaternion.identity, left, SailorSums.RollSeen(degrees, 0f, dt) / degrees);
    }

    public static float Degrees(Quaternion by) => 2f * Mathf.Rad2Deg * Mathf.Atan2(new Vector3(by.x, by.y, by.z).magnitude, Mathf.Abs(by.w));
}
