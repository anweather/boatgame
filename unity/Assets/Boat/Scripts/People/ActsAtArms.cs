using System.Collections.Generic;

// What the people at arms of a walled town are seen doing (#1824), rows beside PersonActs' own and kept out of its list, so that no other place bakes them: a guard at a wall with a spear, the eyes going along the horizon, and an archer who nocks, draws and looses an arrow every six seconds.
public static class ActsAtArms
{
    public const string Guarding = "on guard", Loosing = "loosing an arrow";
    public const float LoosesEvery = 6f;

    public static List<PersonAct> Rows() => new()
    {
        new PersonAct { name = Guarding, posture = Posture.Stand, hands = HandJob.Guard, thing = PersonThing.Spear, seconds = 7f, look = FaceShape.Listening, much = 0.2f, atWork = true },
        new PersonAct { name = Loosing, posture = Posture.Stand, hands = HandJob.Loose, other = PersonThing.Bow, seconds = LoosesEvery, look = FaceShape.Squint, much = 0.4f, atWork = true },
    };
}
