using UnityEngine;

// How somebody is hauled out of the water over a boat's side (-somebody-comes, PassengerAlive), in her own frame, from the seconds since a hand had them: drawn up along her outermost log till the chest lies on it, slid over it on the belly with the log under them all the way, and set down on her where they sit. Their two wrists are held from the first moment until the chest is on the log and they slide by themselves; whoever hauls has their hands there, a villager of the bench and a player alike (BentDown).
public static class HaulOver
{
    public const float LogTop = 0.03f, Belly = 0.085f, Chest = 0.68f, Knees = 0.26f, Hangs = 12f, Prone = 76f, RisesIn = 0.3f, SlidesFrom = 0.9f, SlidesFor = 0.75f, SitsFrom = 1.6f, SitsFor = 0.6f, HeldTo = 1.2f, LetsGoFor = 0.4f, TakesFor = 0.45f;

    public static (Vector3 feet, Quaternion turned) At(float since, Vector3 hanging, float side, float edge, float along, Vector3 seat, float tall)
    {
        float rises = HandsAboard.Rises(since), slides = PersonTurns.Soft((since - SlidesFrom) / SlidesFor), sits = PersonTurns.Soft((since - SitsFrom) / SitsFor);
        var log = new Vector3(side * edge, PassengerAlive.RaftHigh + LogTop, along);
        var turned = Quaternion.Euler(0f, side < 0f ? 90f : -90f, 0f) * Quaternion.Euler(Mathf.Lerp(Hangs, Prone, rises * rises) * (1f - sits), 0f, 0f);
        float touches = Mathf.Lerp(Mathf.Lerp(Mathf.Clamp((log.y - hanging.y) / tall, Chest, 1f), Chest, rises), Knees, slides);
        var over = log - turned * new Vector3(0f, touches * tall, Belly * tall);
        return (Vector3.Lerp(Vector3.Lerp(hanging, over, PersonTurns.Soft(since / RisesIn)), seat, sits), turned);
    }

    public static Vector3 Wrist(PersonFrame of, Vector3 feet, Quaternion turned, int hand, float since)
    {
        var arm = HandsAboard.HauledArm(since);
        return feet + turned * (of.joints[PersonBones.UpperArm(hand)] + new Vector3(hand == 0 ? arm.x : -arm.x, arm.y, arm.z) * of.share);
    }

    public static float Held(float since) => PersonTurns.Soft(since / TakesFor) * PersonTurns.Soft((HeldTo + LetsGoFor - since) / LetsGoFor);
}
