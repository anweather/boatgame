using UnityEngine;

// Knocked down (D24, B296): a blow that changes a sailor's speed by KnocksAt or more puts them down: they lie (Rest's lying pose), their hands let go and hold nothing, and they neither move nor jump until up; a crewmate's hand held on them for HelpTakes helps them up, alone they come to after ComesToAfter, and down in the water with no boat near (alone) they wash up ashore as when a boat is lost; with a boat near they float limp, to be pulled aboard or to come to swimming. A knock may be longer than ComesToAfter (Knock(seconds): the lightning's, a fall from a mast), and a second knock while down lengthens it. A lightning charm's charge (X24, Shocked) gates the frame's intent the same way (Gate with the sailor's Shocked): knocked down limp, jolted with its hands open. No health, no number shown: the fall and the getting up are the sign. Plain C#, built in the core.
public enum KnockEnd { None, Down, HelpedUp, CameTo, WashedUp }

public sealed class KnockedDown
{
    public const float KnocksAt = 4f;
    public const float HelpTakes = 2f;
    public const float ComesToAfter = 30f;
    const float Within = 1e-4f;

    public bool Down { get; private set; }

    public float DownFor { get; private set; }

    public float Helped { get; private set; }

    public float ComesTo { get; private set; } = ComesToAfter;

    public static bool Knocks(float speedChange) => speedChange >= KnocksAt;

    public bool Blow(float speedChange) => Knocks(speedChange) && Knock();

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
