using System.Collections.Generic;

// What people do at a supper out of doors (#595), rows beside the town's own (ActsInTown), on the ground and on a bench: soup from a bowl with a spoon, the bowl tipped to the mouth with both hands, the bowl held low while one listens or talks, whoever cooks stirring the pot over the fire; and, once the bowls are empty, a talk by the fire. Now gives whoever eats another of them every Turn seconds by the world's clock and the person, the same on every machine; from Eaten on nobody has a bowl. A name is On(deed, posture).
public enum SupperDeed { Sups, Tips, Listens, Tells, Ladles }

public static class ActsAtSupper
{
    public const float Turn = 9f, Eaten = 19.7f;
    const string Starts = "at supper: ";
    const int Salt = 5950;

    static readonly Posture[] sits = { Posture.Floor, Posture.Seat };

    static string Name(SupperDeed deed, Posture posture) => Starts + deed + ", " + posture;

    public static PersonAct On(SupperDeed deed, Posture posture) => PersonActs.Of(Name(deed, posture));

    public static bool Is(PersonAct a) => a != null && a.name.StartsWith(Starts, System.StringComparison.Ordinal);

    public static IEnumerable<PersonAct> Rows()
    {
        yield return new PersonAct { name = Name(SupperDeed.Ladles, Posture.Stand), posture = Posture.Stand, hands = HandJob.Ladle, thing = PersonThing.Spoon, seconds = 4.4f, look = FaceShape.Smile, much = 0.2f, atWork = true };
        foreach (var on in sits)
        {
            yield return new PersonAct { name = Name(SupperDeed.Sups, on), posture = on, hands = HandJob.Sup, thing = PersonThing.SmallSpoon, other = PersonThing.Bowl, seconds = 3.6f, look = FaceShape.SayMm, much = 0.25f };
            yield return new PersonAct { name = Name(SupperDeed.Tips, on), posture = on, hands = HandJob.BowlUp, thing = PersonThing.Bowl, seconds = 6f, look = FaceShape.SayMm, much = 0.2f };
            yield return new PersonAct { name = Name(SupperDeed.Listens, on), posture = on, hands = HandJob.BowlLow, other = PersonThing.Bowl, seconds = 7f, look = FaceShape.Smile, much = 0.35f };
            yield return new PersonAct { name = Name(SupperDeed.Tells, on), posture = on, hands = HandJob.BowlTells, other = PersonThing.Bowl, seconds = 5f, look = FaceShape.Smile, much = 0.4f, speaks = true };
        }
    }

    static readonly string[] after = { "hands in the lap", "talking", "nodding", "talking", "hands on the knees" };

    public static PersonAct Now(PersonAct act, int who, double world, float hour)
    {
        if (!Is(act) || act.posture == Posture.Stand) return act;
        double turns = world / Turn + Seeded.Unit(who, 1, Salt);
        float u = Seeded.Unit(who, (int)System.Math.Floor(turns), Salt + 1);
        if (hour >= Eaten || hour < 12f) return PersonActs.Of(after[(int)(u * after.Length) % after.Length] + ", " + PersonActs.Word(act.posture));
        return On(u < 0.5f ? SupperDeed.Sups : u < 0.66f ? SupperDeed.Tips : u < 0.84f ? SupperDeed.Listens : SupperDeed.Tells, act.posture);
    }
}
