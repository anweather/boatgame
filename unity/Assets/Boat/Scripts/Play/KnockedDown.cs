using UnityEngine;

// Knocked down (D24, B296): a blow that changes a sailor's speed by KnocksAt or more puts them down: they lie (Rest's lying pose), their hands let go and hold nothing, and they neither move nor jump until up; a crewmate's hand held on them for HelpTakes helps them up, alone they come to after ComesToAfter (8 s: thirty of nothing was taken for a broken game on the first evening), seen and felt: the eyes shut at the blow, open, fall shut once more and clear (EyesShut), and a hand is lifted before them (Arms); down in the water with no boat near (alone) they wash up ashore as when a boat is lost; with a boat near they float limp, to be pulled aboard or to come to swimming. A knock may be longer than ComesToAfter (Knock(seconds): the lightning's, a fall from a mast), and a second knock while down lengthens it. A lightning charm's charge (X24, Shocked) gates the frame's intent the same way (Gate with the sailor's Shocked): knocked down limp, jolted with its hands open. No health, no number shown: the fall and the getting up are the sign. Plain C#, built in the core.
public enum KnockEnd { None, Down, HelpedUp, CameTo, WashedUp }

public sealed class KnockedDown
{
    public const float KnocksAt = 4f;
    public const float HelpTakes = 2f;
    public const float ComesToAfter = 8f;
    public const float ShutIn = 0.2f, Darkest = 0.92f, HandStirsFor = 3f, ClearFor = 1f;
    const float ShutUntil = 0.3f, PeepsAt = 0.45f, ShutAgainAt = 0.58f, Peep = 0.45f, ShutAgain = 0.8f;
    const float Within = 1e-4f;

    public bool Down { get; private set; }

    public float DownFor { get; private set; }

    public float Helped { get; private set; }

    public float ComesTo { get; private set; } = ComesToAfter;

    public static bool Knocks(float speedChange) => speedChange >= KnocksAt;

    public bool Blow(float speedChange) => Knocks(speedChange) && Knock();

    public float Left => Down ? System.Math.Max(0f, ComesTo - DownFor) : 0f;

    public float EyesShut
    {
        get
        {
            if (!Down) return 0f;
            if (DownFor < ShutIn) return Darkest * DownFor / ShutIn;
            float whole = System.Math.Max(ComesTo - System.Math.Min(ClearFor, ComesTo * 0.25f), ShutIn), at = DownFor / whole;
            if (at < ShutUntil) return Darkest;
            if (at < PeepsAt) return Mathf.Lerp(Darkest, Peep, Mathf.InverseLerp(ShutUntil, PeepsAt, at));
            if (at < ShutAgainAt) return Mathf.Lerp(Peep, ShutAgain, Mathf.InverseLerp(PeepsAt, ShutAgainAt, at));
            return Mathf.Lerp(ShutAgain, 0f, Mathf.InverseLerp(ShutAgainAt, 1f, at));
        }
    }

    public ArmPoses Arms => Down && Left < System.Math.Min(HandStirsFor, ComesTo * 0.4f) ? new ArmPoses(FreePose.None, FreePose.Ahead) : default;

    public bool Knock() => Knock(ComesToAfter);

    public bool Knock(float seconds)
    {
        if (Down)
        {
            ComesTo = System.Math.Max(ComesTo, DownFor + seconds);
            return false;
        }
        Down = true;
        DownFor = Helped = 0f;
        ComesTo = seconds;
        return true;
    }

    public KnockEnd Step(float dt, bool crewmateHandOn, bool inWater) => Step(dt, crewmateHandOn, inWater, false);

    public KnockEnd Step(float dt, bool crewmateHandOn, bool inWater, bool boatNear)
    {
        if (!Down) return KnockEnd.None;
        if (inWater && !boatNear) return Up(KnockEnd.WashedUp);
        DownFor += dt;
        Helped = crewmateHandOn && !inWater ? Helped + dt : 0f;
        if (Helped >= HelpTakes - Within) return Up(KnockEnd.HelpedUp);
        if (DownFor >= ComesTo - Within) return Up(KnockEnd.CameTo);
        return KnockEnd.Down;
    }

    KnockEnd Up(KnockEnd how)
    {
        Down = false;
        return how;
    }

    public Rest.Pose Pose(Rest.Pose otherwise) => Down ? Rest.Pose.Lying : otherwise;

    public Rest.Pose Next(Rest.Pose now, bool pressed, bool walking, bool running, bool free, bool canSit, bool canLie) => Pose(Rest.Next(now, pressed, walking, running, free, canSit, canLie));

    public SailorIntent Gate(SailorIntent i) => Down ? Limp(i) : i;

    public SailorIntent GateWith(SailorIntent i, Shocked s) => Gate(Gate(i, s));

    public static SailorIntent Gate(SailorIntent i, Shocked s)
    {
        if (s.Down) return Limp(i);
        if (!s.HandsOpen) return i;
        i.left = i.right = i.upLeft = i.upRight = false;
        i.take = null;
        return i;
    }

    static SailorIntent Limp(SailorIntent i)
    {
        i.move = Vector2.zero;
        i.left = i.right = i.upLeft = i.upRight = i.jump = i.rest = i.jumpHeld = i.restHeld = i.runHeld = i.runToggled = i.flyToggled = false;
        i.take = null;
        return i;
    }
}
