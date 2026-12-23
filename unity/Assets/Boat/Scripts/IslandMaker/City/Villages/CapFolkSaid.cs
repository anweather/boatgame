using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the town in the caps in the words its drawing in play knows (CapHour, CapPose, CapFolk), said from the one list of people every place has (PlacePerson, CapTown.Folk): so CapFolkMade, CapStroll and CapCompany stand as they are beside the list of places.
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
}

public static class CapFolkSaid
{
    const float ChildTall = 1.45f;

    static CapPose Of(PersonPose p) => p switch { PersonPose.Walk => CapPose.Walk, PersonPose.Carry => CapPose.Carry, PersonPose.Sit => CapPose.Sit, PersonPose.Work => CapPose.Work, PersonPose.Play => CapPose.Play, _ => CapPose.Stand };

    public static List<CapFolk> Folk(this CapTown town, CapHour hour, SettlementPlan plan) => town.Folk((PlaceHour)(int)hour, plan).Select(p => new CapFolk(p.at, p.turn, Of(p.pose), p.tall < ChildTall, p.number)).ToList();
}

public static partial class CapLanding
{
    public static CapLandingPlan Plan => CapLandingDrawn.Plan;

    public static float HeightAt(float x, float z) => CapLandingGround.HeightAt(x, z);
}
