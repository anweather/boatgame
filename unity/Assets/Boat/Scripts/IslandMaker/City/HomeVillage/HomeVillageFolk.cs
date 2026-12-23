using System.Collections.Generic;
using UnityEngine;

// Where the home village's twenty-four people are and what they are doing at three times of a day (the morning, the day, the evening round the fire), each one of a household of the plan: a place in the village's own frame (u across, v to the sea), how high over the ground they are, the way they face, a pose, how tall they are and the colour they wear. Plain places for the game's own people to take; the kit bench draws them as simple figures.
public readonly struct VillageFolk
{
    public readonly int hut;
    public readonly Vector2 at;
    public readonly float up, turn, tall;
    public readonly PersonPose pose;
    public readonly string cloth, what;

    public bool Old => hut is HomeVillageData.Elders or HomeVillageData.NetMender || what.Contains("mother");

    public VillageFolk(int hut, float u, float v, float up, float turn, PersonPose pose, float tall, string cloth, string what)
    {
        this.hut = hut;
        at = new Vector2(u, v);
        this.up = up;
        this.turn = turn;
        this.pose = pose;
        this.tall = tall;
        this.cloth = cloth;
        this.what = what;
    }
}

public static class HomeVillageFolk
{
    const string Gold = CityLooks.Saffron, Blue = CityLooks.Indigo, Pale = CityLooks.Linen, Red = CityLooks.FlameDeep, Mat = CityLooks.Pandanus, Green = CityLooks.LeafDeep;
    const int Growers = HomeVillageData.Kept, Weavers = HomeVillageData.Weaver, Mender = HomeVillageData.NetMender, Fishers = HomeVillageData.FisherFamily, Young = HomeVillageData.FisherPair, Wrights = HomeVillageData.Boatwright, Elderly = HomeVillageData.Elders, Reefers = HomeVillageData.ReefFamily;

    static readonly VillageFolk[] Day =
    {
        new(Weavers, 0.1f, -5.6f, 0.28f, 180f, PersonPose.Stand, 1.64f, Gold, "the weaver at the loom in the sail house"),
        new(Weavers, 2.1f, -5.2f, 0.28f, 250f, PersonPose.Floor, 1.56f, Pale, "the weaver's mother splitting leaf beside it"),
        new(Mender, -11.6f, 3.4f, 0.4f, 60f, PersonPose.Sit, 1.6f, Pale, "the net-mender on a stool at the frame"),
        new(Growers, 3.4f, -18.7f, 0f, 200f, PersonPose.Squat, 1.66f, Green, "a grower in the taro"),
        new(Growers, 0.9f, 12.6f, 0f, 170f, PersonPose.Carry, 1.68f, Gold, "a grower carrying a basket up the sail walk"),
        new(Growers, 2.2f, -14.2f, 0f, 250f, PersonPose.Squat, 1.5f, Red, "the grandmother filling a gourd at the spring"),
        new(Growers, -13.14f, -12.34f, 0.86f, 90f, PersonPose.Sit, 1.1f, Red, "a child on the swing"),
        new(Growers, -13.9f, -12.34f, 0f, 90f, PersonPose.Reach, 1.2f, Blue, "another pushing it"),
        new(Fishers, -16.4f, 11.6f, 0f, 320f, PersonPose.Reach, 1.7f, Blue, "a fisher hanging split fish"),
        new(Fishers, -19f, 5.2f, 0f, 20f, PersonPose.Walk, 1.6f, Red, "a fisher coming up Net Lane"),
        new(Fishers, -11.7f, -1.3f, 0.6f, 77f, PersonPose.Walk, 1.05f, Gold, "a child walking the beam on the green"),
        new(Fishers, 0.6f, 53.2f, 0f, 20f, PersonPose.Wave, 1.15f, Gold, "a child waving on the dock's head"),
        new(Fishers, -1.4f, 53.4f, 0f, 350f, PersonPose.Wave, 0.98f, Blue, "the smallest one waving too"),
        new(Young, -4.6f, 44.2f, -0.55f, 90f, PersonPose.Sit, 1.72f, Pale, "a young fisher in the canoe at the dock"),
        new(Young, -0.7f, 46.4f, 0f, 265f, PersonPose.Stand, 1.68f, Blue, "the other handing down a basket"),
        new(Wrights, 22.8f, 33.6f, 0f, 60f, PersonPose.Squat, 1.74f, Mat, "the boatwright at a hull in the shed"),
        new(Wrights, 16.2f, 30.4f, 0f, 200f, PersonPose.Carry, 1.63f, Red, "the boatwright's partner with a bundle"),
        new(Wrights, 15.4f, 33.4f, 0f, 30f, PersonPose.Squat, 1f, Gold, "their child sailing a toy canoe in a pool"),
        new(Elderly, 14.6f, -20f, 0.42f, 335f, PersonPose.Sit, 1.62f, Pale, "the old couple on their bench"),
        new(Elderly, 15.5f, -20f, 0.42f, 335f, PersonPose.Sit, 1.55f, Red, "looking out to sea"),
        new(Reefers, 10.4f, 9.4f, 0f, 130f, PersonPose.Squat, 1.6f, Pale, "a reef fisher cooking in the yard"),
        new(Reefers, 4.9f, 21.2f, 0f, 270f, PersonPose.Stand, 1.6f, Gold, "the other minding the stall"),
        new(Reefers, 10.6f, 5.3f, 0f, 200f, PersonPose.Squat, 1.2f, Blue, "a child launching a toy canoe in the dust"),
        new(Reefers, 17.6f, 7.2f, 0f, 120f, PersonPose.Reach, 1.08f, Red, "a child building the leaf den"),
    };

    static readonly VillageFolk[] Evening =
    {
        new(Weavers, -1.84f, 1.84f, 0.4f, 135f, PersonPose.Sit, 1.64f, Gold, "the weaver on a log"),
        new(Weavers, -2.2f, 1.3f, 0.4f, 125f, PersonPose.Sit, 1.56f, Pale, "the weaver's mother"),
        new(Mender, 1.8f, 1.85f, 0.4f, 225f, PersonPose.Sit, 1.6f, Pale, "the net-mender telling a story"),
        new(Growers, 0.7f, -1.7f, 0f, 340f, PersonPose.Squat, 1.66f, Green, "a grower turning fish at the fire"),
        new(Growers, 2.3f, 1.35f, 0.4f, 240f, PersonPose.Sit, 1.68f, Gold, "a grower"),
        new(Growers, 1.85f, -1.8f, 0.4f, 315f, PersonPose.Sit, 1.5f, Red, "the grandmother"),
        new(Growers, 2.35f, 0.05f, 0f, 270f, PersonPose.Floor, 1.1f, Red, "a child on the ground"),
        new(Growers, 2.1f, 0.75f, 0f, 250f, PersonPose.Floor, 1.2f, Blue, "and another"),
        new(Fishers, -1.85f, -1.85f, 0.4f, 45f, PersonPose.Sit, 1.7f, Blue, "a fisher"),
        new(Fishers, -2.3f, -1.35f, 0.4f, 60f, PersonPose.Sit, 1.6f, Red, "a fisher"),
        new(Fishers, -2.4f, 0.1f, 0f, 90f, PersonPose.Floor, 1.05f, Gold, "a child"),
        new(Fishers, -3.4f, 3.3f, 0f, 140f, PersonPose.Walk, 1.15f, Gold, "a child running round"),
        new(Fishers, -2.1f, 0.65f, 0f, 100f, PersonPose.Floor, 0.98f, Blue, "the smallest, nearly asleep"),
        new(Young, -0.7f, 24.2f, 0f, 180f, PersonPose.Walk, 1.72f, Pale, "a young fisher coming up with the catch"),
        new(Young, 0.5f, 25f, 0f, 182f, PersonPose.Carry, 1.68f, Blue, "the other behind"),
        new(Wrights, 3.7f, 3.1f, 0f, 230f, PersonPose.Stand, 1.74f, Mat, "the boatwright standing with a cup"),
        new(Wrights, 4.4f, 2.5f, 0f, 240f, PersonPose.Stand, 1.63f, Red, "and partner"),
        new(Wrights, 1.5f, 3.4f, 0f, 200f, PersonPose.Walk, 1f, Gold, "their child"),
        new(Elderly, 5.2f, 0.4f, 0.45f, 270f, PersonPose.Sit, 1.62f, Pale, "the old couple on the bench"),
        new(Elderly, 5.2f, -0.4f, 0.45f, 270f, PersonPose.Sit, 1.55f, Red, "side by side"),
        new(Reefers, -0.3f, 2.9f, 0f, 175f, PersonPose.Floor, 1.7f, Pale, "a reef fisher"),
        new(Reefers, 0.5f, 2.75f, 0f, 190f, PersonPose.Floor, 1.6f, Gold, "a reef fisher"),
        new(Reefers, 0.1f, 53.1f, 0f, 10f, PersonPose.Reach, 1.2f, Blue, "a child lighting the lamp on the dock's head"),
        new(Reefers, 0.2f, 2.25f, 0f, 180f, PersonPose.Floor, 1.08f, Red, "a child in a lap"),
    };

    static readonly VillageFolk[] Morning =
    {
        new(Fishers, -1.1f, 41.5f, 0f, 10f, PersonPose.Carry, 1.7f, Blue, "a fisher going down to the boats"),
        new(Fishers, -18.9f, 2.6f, 0f, 190f, PersonPose.Stand, 1.6f, Red, "a fisher in the lane"),
        new(Young, -4.6f, 44.2f, -0.55f, 90f, PersonPose.Sit, 1.72f, Pale, "a young fisher in the canoe already"),
        new(Growers, -0.8f, 1.2f, 0f, 160f, PersonPose.Squat, 1.66f, Green, "a grower blowing up the fire"),
        new(Elderly, 0.6f, 14.8f, 0f, 200f, PersonPose.Stand, 1.62f, Pale, "one of the old couple sweeping the walk"),
        new(Weavers, 3.9f, 9.7f, 0f, 200f, PersonPose.Reach, 1.64f, Gold, "the weaver hanging out wet mats"),
    };

    public static IReadOnlyList<VillageFolk> At(PlaceHour hour) => hour switch { PlaceHour.Dawn => Morning, PlaceHour.Dusk => Evening, _ => Day };
}
