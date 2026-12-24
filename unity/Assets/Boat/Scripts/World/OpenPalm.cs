using UnityEngine;

// How a hand holds a purse open (#1563), the same for the player's own body, a friend's on another machine and the picture bench: the palm before the breast, below the eyes and a little to its own side, the fingers ahead, and turned to who should read it: looked down into it leans to its own eyes, held out with the eyes level it leans toward whoever stands before it. Where the wrist is follows from the palm.
public static class OpenPalm
{
    public const float WristBehind = 0.085f, Shown = 0.42f, Kept = -0.12f, LevelTo = 12f, DownFrom = 42f;
    public static readonly Vector3 FromEyes = new(0.1f, -0.44f, 0.4f);

    static float Side(int hand) => hand == 0 ? -1f : 1f;

    public static Vector3 Up(float lookDown, Vector3 ahead) => (Vector3.up + ahead * Mathf.Lerp(Shown, Kept, Mathf.InverseLerp(LevelTo, DownFrom, lookDown))).normalized;

    public static Vector3 Fingers(int hand, Quaternion body, Vector3 up) => Vector3.ProjectOnPlane(body * new Vector3(-Side(hand) * 0.12f, 0f, 1f), up).normalized;

    public static Vector3 Wrist(int hand, Vector3 eyes, Quaternion body, float lookDown)
    {
        var palm = eyes + body * new Vector3(FromEyes.x * Side(hand), FromEyes.y, FromEyes.z);
        return palm - Fingers(hand, body, Up(lookDown, body * Vector3.forward)) * WristBehind;
    }

    public static Quaternion Turned(Vector3 along, Vector3 facing, Vector3 fingers, Vector3 up) =>
        Quaternion.LookRotation(fingers, up) * Quaternion.Inverse(Quaternion.LookRotation(Vector3.ProjectOnPlane(along, facing).normalized, facing));
}
