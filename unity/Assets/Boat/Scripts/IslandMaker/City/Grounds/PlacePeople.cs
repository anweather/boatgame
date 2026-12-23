using System.Collections.Generic;
using UnityEngine;

// The people of a place at an hour of its day, as any place says them (Place.folk) and the kit bench draws them (tools/kit-bench/Meshes/People.cs): where each stands or sits (the ground or the floor under the feet; the seat's top for one who sits; the water's face for one who swims), which way, how tall, at what, in what colour of cloth, and a number that picks what is not said.
public enum PlaceHour { Dawn, Noon, Dusk }

public enum PersonPose { Stand, Walk, Carry, Sit, Floor, Squat, Work, Reach, Wave, Play, Pole, Give, Run, Swing, Swim, Mend }

public enum PersonDress { Light, Robe, Coat }

public readonly struct PlacePerson
{
    public const float Grown = 1.7f, Child = 1.3f;

    public readonly Vector3 at;
    public readonly float turn, tall;
    public readonly PersonPose pose;
    public readonly int number;
    public readonly Color? cloth;
    public readonly bool old;
    public readonly PersonDress dress;

    public PlacePerson(Vector3 at, float turn, PersonPose pose, int number, float tall = Grown, Color? cloth = null, bool old = false, PersonDress dress = PersonDress.Light)
    {
        this.at = at;
        this.turn = turn;
        this.pose = pose;
        this.number = number;
        this.tall = tall;
        this.cloth = cloth;
        this.old = old;
        this.dress = dress;
    }

    public bool Young => tall < Child;

    public static bool Seated(PersonPose pose) => pose is PersonPose.Sit or PersonPose.Swing or PersonPose.Mend;
}
