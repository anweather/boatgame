using UnityEngine;

// Something on a boat a hand can take hold of (D7): the tiller, an oar, the sheet, the halyard, the
// bucket, a spare spar. What a sailor holds decides what their controls do; there is no job menu. Each handle is held
// by one hand at a time.
public class Handle : MonoBehaviour
{
    public Grip grip;
    [Tooltip("For an oar: -1 port, 1 starboard.")]
    public int side;
    [Tooltip("Carried about in the hand (the bucket), rather than fixed to the boat.")]
    public bool carried;
    [Tooltip("For a tiller: it is a motor's, with its throttle.")]
    public bool motor;
    [Tooltip("For an oar: a canoe's paddle, held in the hand over the side.")]
    public bool paddle;

    ICrew heldBy;

    public ICrew HeldBy
    {
        get => Crews.Alive(heldBy) ? heldBy : null;
        set => heldBy = value;
    }

    public Vector3 Rest { get; set; }

    public Vector3? Aim { get; set; }

    public Boat Boat { get; set; }

    bool Wheel => Boat != null && Boat.design.wheel;

    bool SailsFrom => Boat != null && WheelOrders.SailsFrom(Boat.design);

    public const float StillSetFrom = 0.05f;

    public bool SailStillSet => Boat != null && Boat.Step != null && WheelOrders.MostSet(Boat.Step.Sails) > StillSetFrom;

    string StillSet => SailStillSet ? "; her sail is still set: furl it at her helm (hold S there)" : "";

    public Vector3 Sway()
    {
        if (Boat == null || grip != Grip.Oar) return Vector3.zero;
        var (a, _, _) = Boat.Gear.GripLine(this);
        var (ra, _, _) = Boat.Gear.GripLine(this, true);
        var d = a - ra;
        d.y = 0f;
        return d * Grips.Sway;
    }

    public Vector3 HandAt(Vector3 shoulder, float reach = Grips.Reach, bool atRest = false, bool ropeToTheHand = false)
    {
        if (Boat == null) return transform.position;
        if (grip == Grip.Tiller && Boat.design.wheel) return Boat.Gear.WheelHeld(shoulder);
        var (a, b, worked) = Boat.Gear.GripLine(this, atRest);
        return Grips.Hand(Grips.Of(grip), a, b, shoulder, worked, reach, ropeToTheHand);
    }

    public Vector3 HandOf(Vector3 shoulder, float reach, float gives)
    {
        if (Boat == null || grip == Grip.Tiller && Boat.design.wheel) return HandAt(shoulder, reach);
        var (a, b, worked) = Boat.Gear.GripLine(this);
        return Grips.HandOf(Grips.Of(grip), a, b, shoulder, worked, reach, gives);
    }

    public Vector3 Along
    {
        get
        {
            if (Boat == null || carried) return Vector3.zero;
            var (a, b, _) = Boat.Gear.GripLine(this);
            return Grips.Runs(a, b, Boat.transform.up);
        }
    }

    public string Label => grip switch
    {
        Grip.Oar => (side < 0 ? "port " : "starboard ") + (paddle ? "paddle" : "oar"),
        Grip.Sheet => "sheet",
        Grip.Halyard => "halyard",
        Grip.Bucket => "bucket",
        Grip.Spar => "spare spar",
        Grip.Horn => "speaking horn",
        Grip.Anchor => "anchor line",
        Grip.Painter => "painter",
        Grip.Peg => "autopilot peg",
        Grip.RailPeg => "rail peg",
        Grip.Hatch => "hatch cover",
        Grip.HarpoonGun => "harpoon gun",
        Grip.Rowing => paddle ? "paddling place" : "rowing place",
        _ => Wheel ? "wheel" : "tiller",
    };

    public string Use => grip switch
    {
        Grip.Tiller when Wheel => "A/D steer (the wheel stays where you leave it), hold W for more sail / S for less, all the way back furls her, and S held on backs her oars (with A/D one side against the other); rowing ahead is at her oar place; let go and her crew hold her course",
        Grip.Tiller when SailsFrom => (Boat.design.crewedOars ? "hold S on once she is furled and her crew back water; " : "") + "A/D move the tiller (it stays where you leave it), hold W for more sail / S for less, all the way back furls her; let go and she holds her course",
        Grip.Tiller => motor ? "A/D move the tiller (it stays where you leave it), W/S the motor ahead / astern" : "A/D move the tiller (it stays where you leave it)",
        Grip.Oar => (paddle ? "W/S paddle (a paddle in each hand: A/D turn)" : "W/S row (an oar in each hand: A/D turn)") + StillSet,
        Grip.Sheet => "W ease out / S haul in",
        Grip.Halyard => "W raise / S lower the sail",
        Grip.Bucket when Boat != null && Boat.design.awash => "W/S throw water from it on a fire near you",
        Grip.Bucket => "W/S bail",
        Grip.Spar => "let go on a boat alongside to lash it on, or on a broken mast's step",
        Grip.Horn => "in hand, your voice carries several times as far",
        Grip.Anchor => "W let the anchor go and its line out / S haul it in",
        Grip.Painter => "let go looking at a post on the dock to make the boat fast; take it again to cast off",
        Grip.Rowing => "her oar place: W row ahead harder / S back water, A/D pull one side harder to turn (her crew row it where she has them); let go to leave" + StillSet,
        Grip.Peg => "take it to lash the tiller: the boat holds this heading; take it again, or the tiller, to free it",
        Grip.RailPeg => "look at a star, the low sun or a cloud and let go: it stands in the rail under it, and the bow is right while it stays there; take it out again to set it anew",
        Grip.Hatch => "take it to batten the hatch down: green water runs off her deck and little goes below; take it again to open it",
        Grip.HarpoonGun => "look to aim it; close the other hand to fire, again to cut the line; held while it is empty, it is wound and loaded in about 10 s",
        _ => "",
    };
}
