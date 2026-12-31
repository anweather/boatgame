using System.Collections.Generic;

// What the people of a great city are seen doing when it rains (#578), rows beside the town's own (ActsInTown): a cloak put on where one stands or on the go (Strides steps of a walk, so that no foot slides), a hand held out from under a roof, arms folded, a look at the sky, somebody running with a board, a basket or a bale over the head, going on with a hand at the hood, a cloth spread over the stall. A name is On(what, thing).
public enum RainDeed { Dons, DonsGoing, DonsSeated, DonsLow, PalmOut, Folded, SkyUp, RunsUnder, Runs, HoodHeld, Spreads }

public static class ActsInRain
{
    public const int Strides = 3;
    public const float RunStride = 1.45f / 1.01f;

    public static readonly PersonThing[] Overs = { PersonThing.Board, PersonThing.TownBasket, PersonThing.Bale };

    static string Name(RainDeed deed, PersonThing thing) => $"in the rain: {deed}, {thing}";

    public static PersonAct On(RainDeed deed, PersonThing thing = PersonThing.None) => PersonActs.Of(Name(deed, thing));

    public static PersonAct Dons(PersonAct over, bool goes) => On(goes ? RainDeed.DonsGoing : over.Seated ? RainDeed.DonsSeated : over.posture is Posture.Floor or Posture.KneesUp ? RainDeed.DonsLow : RainDeed.Dons);

    static PersonAct Row(RainDeed deed, Posture posture, string move, HandJob job, float seconds, PersonThing thing = PersonThing.None, FaceShape look = FaceShape.Listening, float much = 0.25f, float stoops = 0f, float leans = 0f) =>
        new() { name = Name(deed, thing), posture = posture, move = move, hands = job, thing = thing, seconds = seconds, look = look, much = much, stoops = stoops, leans = leans, grounds = posture == Posture.Go };

    public static IEnumerable<PersonAct> Rows()
    {
        foreach (var (deed, posture) in new[] { (RainDeed.Dons, Posture.Stand), (RainDeed.DonsSeated, Posture.Seat), (RainDeed.DonsLow, Posture.Floor) })
        {
            var dons = Row(deed, posture, null, HandJob.Dons, 3.1f, look: FaceShape.Squint);
            dons.once = true;
            yield return dons;
        }
        yield return Row(RainDeed.DonsGoing, Posture.Go, "Walk", HandJob.Dons, 1.12f * Strides, look: FaceShape.Squint);
        yield return Row(RainDeed.PalmOut, Posture.Stand, null, HandJob.PalmOut, 6.5f, look: FaceShape.Smile);
        yield return Row(RainDeed.Folded, Posture.Stand, null, HandJob.Folded, 7f);
        yield return Row(RainDeed.SkyUp, Posture.Stand, null, HandJob.SkyUp, 8f, look: FaceShape.Squint, much: 0.35f);
        foreach (var t in Overs) yield return Row(RainDeed.RunsUnder, Posture.Go, "Chase", HandJob.Over, 0.6f, t, FaceShape.Effort, 0.3f);
        yield return Row(RainDeed.Runs, Posture.Go, "Chase", HandJob.None, 0.6f, look: FaceShape.Squint, much: 0.5f);
        yield return Row(RainDeed.HoodHeld, Posture.Go, "Walk", HandJob.HoldsHood, 1.12f, look: FaceShape.Squint, much: 0.4f, leans: 0.14f);
        yield return Row(RainDeed.Spreads, Posture.Stand, null, HandJob.Spreads, 2.4f, look: FaceShape.Effort, much: 0.1f);
    }
}
