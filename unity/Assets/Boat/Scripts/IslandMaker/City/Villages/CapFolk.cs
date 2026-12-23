using UnityEngine;

// The town in the caps' people as its own play files know them (CapStroll, CapCompany, CapFolkMade), read off the people any place says (PlacePerson).
public enum CapHour { Dawn, Noon, Dusk }

public enum CapPose { Stand, Walk, Carry, Sit, Work, Play }

public readonly struct CapFolk
{
    public readonly Vector3 at;
    public readonly float turn;
    public readonly CapPose pose;
    public readonly bool child;
    public readonly int number;

    public CapFolk(Vector3 at, float turn, CapPose pose, bool child, int number)
    {
        this.at = at;
        this.turn = turn;
        this.pose = pose;
        this.child = child;
        this.number = number;
    }

    public static CapFolk Of(PlacePerson p) => new(p.at, p.turn, p.pose switch
    {
        PlacePose.Walk => CapPose.Walk,
        PlacePose.Carry => CapPose.Carry,
        PlacePose.Sit => CapPose.Sit,
        PlacePose.Work => CapPose.Work,
        PlacePose.Play => CapPose.Play,
        _ => CapPose.Stand,
    }, p.Young, p.number);
}
