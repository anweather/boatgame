using UnityEngine;

// Knocked down (D24, B296): a blow that changes a sailor's speed by KnocksAt or more puts them down: they lie (Rest's lying pose), their hands let go and hold nothing, and they neither move nor jump until up; a crewmate's hand held on them for HelpTakes helps them up, alone they come to after ComesToAfter, and down in the water they wash up ashore as when a boat is lost. A lightning charm's charge (X24, Shocked) gates the frame's intent the same way (Gate with the sailor's Shocked): knocked down limp, jolted with its hands open. No health, no number shown: the fall and the getting up are the sign. Plain C#, built in the core.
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

    public static bool Knocks(float speedChange) => speedChange >= KnocksAt;

    public bool Blow(float speedChange) => Knocks(speedChange) && Knock();

    public bool Knock()
    {
        if (Down) return false;
        Down = true;
        DownFor = Helped = 0f;
        return true;
    }

    public KnockEnd Step(float dt, bool crewmateHandOn, bool inWater)
    {
        if (!Down) return KnockEnd.None;
        if (inWater) return Up(KnockEnd.WashedUp);
        DownFor += dt;
        Helped = crewmateHandOn ? Helped + dt : 0f;
        if (Helped >= HelpTakes - Within) return Up(KnockEnd.HelpedUp);
        if (DownFor >= ComesToAfter - Within) return Up(KnockEnd.CameTo);
        return KnockEnd.Down;
    }

    KnockEnd Up(KnockEnd how)
    {
        Down = false;
        return how;
    }

    public Rest.Pose Pose(Rest.Pose otherwise) => Down ? Rest.Pose.Lying : otherwise;

    public SailorIntent Gate(SailorIntent i) => Down ? Limp(i) : i;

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
