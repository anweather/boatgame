using System.Collections.Generic;

// What the people of a great city are seen doing with what their city works with (#562), rows beside PersonActs' own and kept out of its list, so that no village bakes them: standing with a tool's foot on the ground, walking with it, with a load on the shoulder, on the head (the load is part of the figure of whoever carries one: CityWardrobe.Build.loaded), in one hand or before the belly. A name is the way it is held and the thing: On(TownHold.Hand, PersonThing.Pail).
public enum TownHold { Standing, Walking, Shoulder, Head, HeadStanding, Hand, HandStanding, Before, BeforeStanding, Raking }

public static class ActsInTown
{
    static readonly PersonThing[] staffs = { PersonThing.Rake, PersonThing.Crook, PersonThing.Staff, PersonThing.LampStaff, PersonThing.Paddle };
    static readonly PersonThing[] shoulders = { PersonThing.Rake, PersonThing.Paddle, PersonThing.Plank, PersonThing.Staff };
    static readonly PersonThing[] heads = { PersonThing.None };
    static readonly PersonThing[] hands = { PersonThing.Pail, PersonThing.Coil, PersonThing.HandLamp, PersonThing.Tool };
    static readonly PersonThing[] befores = { PersonThing.TownBasket, PersonThing.Bale, PersonThing.Tray };

    public static string Name(TownHold held, PersonThing thing) => $"in town: {held}, {thing}";

    public static PersonAct On(TownHold held, PersonThing thing) => PersonActs.Of(Name(held, thing));

    static PersonAct Row(TownHold held, PersonThing thing, Posture posture, string move, HandJob job, float seconds, bool work = false, FaceShape look = FaceShape.Smile) =>
        new() { name = Name(held, thing), posture = posture, move = move, hands = job, thing = thing, seconds = seconds, atWork = work, look = look, much = 0.2f, grounds = posture == Posture.Go };

    public static IEnumerable<PersonAct> Rows()
    {
        foreach (var t in staffs)
        {
            yield return Row(TownHold.Standing, t, Posture.Stand, null, HandJob.Staff, 7f, look: FaceShape.Listening);
            yield return Row(TownHold.Walking, t, Posture.Go, "Walk", HandJob.Staff, 1.12f);
        }
        foreach (var t in shoulders) yield return Row(TownHold.Shoulder, t, Posture.Go, "CarryOnShoulder", HandJob.None, 1.2f);
        foreach (var t in heads)
        {
            yield return Row(TownHold.Head, t, Posture.Go, "Walk", HandJob.Jar, 1.12f);
            yield return Row(TownHold.HeadStanding, t, Posture.Stand, null, HandJob.Jar, 6f);
        }
        foreach (var t in hands)
        {
            yield return Row(TownHold.Hand, t, Posture.Go, "Walk", HandJob.Pail, 1.12f);
            yield return Row(TownHold.HandStanding, t, Posture.Stand, null, HandJob.Pail, 6f, look: FaceShape.Listening);
        }
        foreach (var t in befores)
        {
            yield return Row(TownHold.Before, t, Posture.Go, "Walk", HandJob.Tote, 1.12f);
            yield return Row(TownHold.BeforeStanding, t, Posture.Stand, null, HandJob.Tote, 6f);
        }
        yield return Row(TownHold.Raking, PersonThing.HayRake, Posture.Own, "Sweep", HandJob.None, 3.2f, true, FaceShape.Effort);
    }
}
