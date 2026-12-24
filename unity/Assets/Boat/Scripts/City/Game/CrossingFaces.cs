using UnityEngine;

// What the village's people feel as they are carried over the sea and set down (#1631), a look for each of them at each part of the way, laid over what their hands are doing (LiveNow.mood, LiveBody): heavy on the old beach; worried on the plank, but for a child or two; easy by noon; moved at dusk; worried when she rolls; asleep nothing at all; and on the new sand whatever each of them is.
public enum CrossingPart { OldBeach, Plank, Aboard, Dusk, Rough, Ashore, FirstEvening }

public static class CrossingFaces
{
    static readonly (FaceShape look, float much)[] beach =
    {
        (FaceShape.Worry, 0.5f), (FaceShape.Sad, 0.45f), (FaceShape.Sad, 0.6f), (FaceShape.Worry, 0.4f), (FaceShape.Afraid, 0.35f), (FaceShape.Sad, 0.55f), (FaceShape.Moved, 0.5f), (FaceShape.Tired, 0.5f),
        (FaceShape.Tired, 0.4f), (FaceShape.Worry, 0.5f), (FaceShape.Tired, 0.5f), (FaceShape.BrowUp, 0.4f), (FaceShape.Sad, 0.4f), (FaceShape.Worry, 0.35f), (FaceShape.Tired, 0.35f),
        (FaceShape.Sad, 0.5f), (FaceShape.Worry, 0.45f), (FaceShape.BrowUp, 0.3f), (FaceShape.Sad, 0.5f), (FaceShape.Tired, 0.5f), (FaceShape.Tired, 0.4f), (FaceShape.Sad, 0.4f), (FaceShape.Afraid, 0.3f), (FaceShape.Worry, 0.4f),
    };

    static readonly (FaceShape look, float much)[] ashore =
    {
        (FaceShape.Moved, 0.7f), (FaceShape.Smile, 0.35f), (FaceShape.Moved, 0.9f), (FaceShape.Laugh, 0.45f), (FaceShape.Surprise, 0.5f), (FaceShape.Sad, 0.4f), (FaceShape.Moved, 0.75f), (FaceShape.Tired, 0.6f),
        (FaceShape.Proud, 0.6f), (FaceShape.Worry, 0.35f), (FaceShape.Smile, 0.5f), (FaceShape.Laugh, 0.6f), (FaceShape.Surprise, 0.45f), (FaceShape.Smile, 0.6f), (FaceShape.Smile, 0.5f),
        (FaceShape.Proud, 0.5f), (FaceShape.Smile, 0.4f), (FaceShape.Laugh, 0.5f), (FaceShape.Sad, 0.45f), (FaceShape.Moved, 0.6f), (FaceShape.Tired, 0.45f), (FaceShape.Smile, 0.45f), (FaceShape.Surprise, 0.6f), (FaceShape.Smile, 0.55f),
    };

    static float Own(int who) => 0.8f + 0.4f * Seeded.Unit(1631, who, 24, 7703);

    static bool Child(int who) => CarryPlan.AgeOf(who) == AgeBand.Child;

    public static (FaceShape look, float much) Of(int who, CrossingPart part) => CarryPlan.Guest(who) ? part is CrossingPart.Plank or CrossingPart.Rough ? (FaceShape.Worry, 0.4f) : part is CrossingPart.Aboard or CrossingPart.Ashore ? (FaceShape.Smile, 0.45f) : (FaceShape.Moved, 0.4f) : part switch
    {
        CrossingPart.OldBeach => beach[who],
        CrossingPart.Plank => who == HomeCast.Kal || who == HomeCast.Pono ? (FaceShape.Smile, 0.5f) : who == HomeCast.Moralik ? (FaceShape.Proud, 0.3f) : (Child(who) ? FaceShape.Afraid : FaceShape.Worry, (Child(who) ? 0.4f : 0.6f) * Own(who)),
        CrossingPart.Aboard => who == HomeCast.Nek || who == HomeCast.Neth ? (FaceShape.Tired, 0.3f) : (FaceShape.Smile, (Child(who) ? 0.55f : 0.36f) * Own(who)),
        CrossingPart.Dusk => who == CarryPlan.Sings ? (FaceShape.Moved, 0.5f) : (who % 4 == 1 ? FaceShape.Sad : FaceShape.Moved, 0.42f * Own(who)),
        CrossingPart.Rough => who == HomeCast.Niloth || who == HomeCast.Kal ? (FaceShape.Smile, 0.4f) : (FaceShape.Worry, 0.6f * Own(who)),
        CrossingPart.Ashore => ashore[who],
        _ => (ashore[who].look is FaceShape.Laugh or FaceShape.Surprise ? FaceShape.Smile : ashore[who].look, ashore[who].much * 0.75f),
    };

    static bool Asleep(PersonAct a) => a.look == FaceShape.Blink;

    public static void Lay(ref LiveNow n, int who, CrossingPart part)
    {
        if (!n.seen || n.act == null || Asleep(n.act)) return;
        (n.mood, n.feels) = Of(who, part);
    }
}
