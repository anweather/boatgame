using System.Collections.Generic;
using UnityEngine;

// Down at the sand (B216, D7, GLOSSARY: down at the sand): resting (crouched or sitting) on sand and looking down at it within reach, the player kneels to it and the sticks move the hands instead of the feet and the eyes, as the tiller makes the stick steer: the move keys (the left stick) the left hand and the look (the mouse, the right stick) the right, each within its reach of where it rests in front of the knees, the view held. The hands (the triggers, the mouse buttons) close to take a handful and open to pour it (SandHands); standing up (the rest key to lie and sit again, or a jump) gives the sticks back. The hands' places and whether each is closed are shared (NetSailor), so every machine digs the same sand from them.
public partial class Sailor
{
    public const float SandLooksDown = 35f, SandReach = 0.25f, SandHandsMove = 0.8f, SandAimBy = 0.01f, SandOver = 0.03f;

    public bool Digging { get; private set; }
    public readonly SandHands Sand = new();
    public Vector2 SandOffset(int i) => sandHand[i];
    public bool SandShut(int i) => sandShut[i];
    public Vector3 SandHand(int i) => sandAt[i];

    public static readonly Vector2[] SandHome = { new(-0.17f, 0.36f), new(0.17f, 0.36f) };

    readonly Vector2[] sandHand = new Vector2[2];
    readonly Vector3[] sandAt = new Vector3[2];
    readonly bool[] sandShut = new bool[2];
    readonly Vector2[] sandFlat = new Vector2[2];
    static readonly List<SandPatchPlan.Stamp> sandStamps = new();

    public void TestAim(Vector2 aim) => scripted.aim = aim;

    bool DigAtSand(Vector2 move, Vector2 look, bool[] hand)
    {
        var things = LooseThings.Instance;
        bool free = SailorDeeds.HandsFreeForSand(Pose, Swimming, Diving, InAir, HangingOn != null, Carrying, Holding[0] != null || Holding[1] != null, Laden[0] || Laden[1], things != null && (things.InHand(0) != null || things.InHand(1) != null));
        bool can = free && PurseHand < 0 && !PurseReach && (Digging || pitch >= SandLooksDown && SandAhead(transform.position, Quaternion.Euler(0f, BodyYaw, 0f)));
        if (!can)
        {
            if (Digging) Sand.Reset();
            Digging = false;
            return false;
        }
        if (!Digging)
        {
            sandHand[0] = SandHome[0];
            sandHand[1] = SandHome[1];
            Sand.Reset();
            Digging = true;
        }
        sandHand[0] = SandHands.Moved(sandHand[0], SandHome[0], move * (SandHandsMove * GameClock.Step), SandReach);
        sandHand[1] = SandHands.Moved(sandHand[1], SandHome[1], look * SandAimBy, SandReach);
        sandShut[0] = hand[0];
        sandShut[1] = hand[1];
        PlaceSandHands(transform.position, Quaternion.Euler(0f, BodyYaw, 0f), sandHand, sandAt, sandFlat);
        var patch = SandPatch.Instance;
        if (patch != null && patch.Live)
        {
            Sand.Step(sandFlat, sandShut, GameClock.Step, patch.Corner, sandStamps);
            foreach (var s in sandStamps) patch.Touch(s);
            sandStamps.Clear();
        }
        return true;
    }

    Vector3 DigsAt(int i, Vector3 eyes)
    {
        if (robot == null) return sandAt[i];
        var body = Quaternion.Euler(0f, BodyYaw, 0f);
        return OwnReach(i, eyes, body, robot.DigsAt(i, sandAt[i], body, sandShut[i]));
    }

    static bool SandAhead(Vector3 feet, Quaternion body)
    {
        var isles = Islands.Instance;
        if (isles == null) return false;
        var p = SailorDeeds.SandAheadAt(feet, body, SandHome);
        var flat = new Vector2(p.x, p.z);
        var part = isles.GroundPartAt(flat);
        if (part == null) return false;
        float y = isles.HeightAt(flat);
        return SailorDeeds.SandLevel(y, feet.y) && SailorDeeds.SandEnough(LandLook.SandOn(isles.PlanAt(flat), new Vector2(p.x - part.transform.position.x, p.z - part.transform.position.z), y, 0.95f));
    }

    public static void PlaceSandHands(Vector3 feet, Quaternion body, Vector2[] offsets, Vector3[] at, Vector2[] flat)
    {
        var isles = Islands.Instance;
        for (int i = 0; i < 2; i++)
        {
            var p = SailorDeeds.SandHandAt(feet, body, offsets[i]);
            flat[i] = new Vector2(p.x, p.z);
            p.y = (isles != null ? isles.HeightAt(flat[i]) : feet.y) + SandOver;
            at[i] = p;
        }
    }
}
