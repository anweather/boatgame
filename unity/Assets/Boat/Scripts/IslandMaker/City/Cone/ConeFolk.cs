using System.Collections.Generic;
using UnityEngine;

// Where the people of the cone's landing quarter are and what they do by day, of a morning and of an evening, each by its place on the mountain: a radius from the crater's middle, metres east of the stair, how high over the floor, the way they face (0 uphill, 180 to the sea), a pose, a height, a cloth.
public static class ConeFolk
{
    const string Red = CityLooks.FlameDeep, Gold = CityLooks.Saffron, Blue = CityLooks.Indigo, Pale = CityLooks.Linen, Rose = CityLooks.Madder, Green = CityLooks.LeafDeep, Black = CityLooks.DarkWood;
    const PersonPose Stand = PersonPose.Stand, Walk = PersonPose.Walk, Seat = PersonPose.Sit, Floor = PersonPose.Floor, Squat = PersonPose.Squat, Work = PersonPose.Reach, Carry = PersonPose.Carry, Wave = PersonPose.Wave;

    static readonly (float r, float s, float up, float turn, PersonPose pose, float tall, string cloth, string what)[] Always =
    {
        (309f, 1.6f, 0f, 170f, Stand, 1.72f, Blue, "a sailor on the mole"), (304.5f, -1.8f, 0f, 350f, Carry, 1.66f, Red, "carrying a basket ashore"), (294f, 13.2f, 0f, 60f, Work, 1.75f, Gold, "at the sheer legs"),
        (292.6f, -2f, 0f, 5f, Walk, 1.7f, Pale, "going up from the quay"), (283f, 1.4f, 0f, 8f, Walk, 1.62f, Red, "a stair climber"), (284.2f, 2.3f, 0f, 190f, Carry, 1.68f, Gold, "coming down with bread"),
        (282.4f, 8.8f, 0f, 230f, Stand, 1.6f, Rose, "the goat leader"), (290.5f, -33f, 0f, 30f, Squat, 1.7f, Blue, "mending a net"), (291f, -29.2f, 0f, 140f, Squat, 1.1f, Gold, "a child with a float"), (297.5f, -37f, 0.1f, 200f, Work, 1.74f, Pale, "at a hull on the sand"),
        (275f, 0.8f, 0f, 0f, Walk, 1.72f, Black, "on the stair"), (271.2f, -1.4f, 0f, 180f, Walk, 1.58f, Gold, "on the stair"), (262f, 12.4f, 0f, 20f, Carry, 1.75f, Pale, "carrying glass"), (257.6f, 9.7f, 0f, 60f, Work, 1.78f, Red, "a blower at the bench"), (258.2f, 20f, 0f, 300f, Squat, 1.7f, Gold, "a blower at the bench"),
        (256.2f, 15f, 0f, 0f, Stand, 1.74f, Black, "at the furnace's mouth"), (253.3f, 45.5f, 0f, 200f, Squat, 1.66f, Rose, "at the wheel"), (253.3f, 48.4f, 0f, 160f, Squat, 1.6f, Pale, "at the wheel"), (260f, 29.8f, 0f, 120f, Work, 1.8f, Black, "the smith"),
        (260.6f, -48f, 0f, 60f, Walk, 1.1f, Red, "a child on the green"), (258.4f, -51.4f, 0f, 200f, Wave, 1.05f, Gold, "a child on the green"),
        (240.4f, -26.2f, 0f, 10f, Stand, 1.63f, Red, "buying glass"), (236.6f, -20.6f, 0f, 180f, Stand, 1.7f, Pale, "a stallkeeper"), (240.8f, -19.6f, 0f, 330f, Work, 1.6f, Gold, "choosing a jar"), (233.6f, -17f, 0f, 80f, Walk, 1.72f, Blue, "crossing the market"), (234.4f, -23f, 0f, 260f, Walk, 1.15f, Rose, "running"), (233f, -28.4f, 0f, 200f, Stand, 1.68f, Black, "a fish seller's buyer"),
        (226.8f, -21f, 0f, 0f, Stand, 1.65f, Gold, "a stallkeeper"), (231f, -9.9f, 0f, 60f, Work, 1.61f, Pale, "filling a jar"), (233.6f, -7.2f, 0f, 260f, Carry, 1.64f, Rose, "with water"), (237f, 2f, 0f, 0f, Walk, 1.74f, Blue, "going up"), (233f, 19.2f, 0.36f, 230f, Seat, 1.6f, Pale, "under the tree"), (236.4f, 18.8f, 0.36f, 300f, Seat, 1.55f, Black, "under the tree"),
        (232.4f, 22.7f, 0.36f, 140f, Seat, 1.66f, Red, "under the tree"), (224f, 15.8f, 0f, 200f, Stand, 1.7f, Pale, "Tolik at his door"), (235.2f, -40.3f, 0.3f, 90f, Seat, 1.7f, Black, "a knapper"), (236.4f, -37.8f, 0.3f, 250f, Seat, 1.68f, Gold, "a knapper"), (230f, 30f, 0f, 100f, Walk, 1.64f, Red, "with a list"),
        (208f, -3f, 0f, 90f, Walk, 1.68f, Gold, "on Spring Street"), (209.6f, 12f, 0f, 270f, Walk, 1.6f, Pale, "on Spring Street"), (207.4f, 20.6f, 0f, 0f, Squat, 1.12f, Blue, "a child with marbles"), (208.2f, 27f, 0f, 60f, Work, 1.66f, Rose, "at the basin"), (208f, -30f, 0f, 90f, Walk, 1.7f, Pale, "coming from the bath"), (209.2f, -20.6f, 0f, 0f, Walk, 1.63f, Red, "at the Needle"),
        (201.4f, -19.7f, 0f, 0f, Walk, 1.67f, Blue, "on the Needle"), (186.8f, -19.5f, 0f, 180f, Carry, 1.6f, Gold, "on the Needle"),
        (190.8f, 9.2f, 0f, 20f, Stand, 1.72f, Red, "looking up"), (191.2f, 12.6f, 0f, 350f, Stand, 1.1f, Gold, "a child looking up"), (186f, 14.2f, 0f, 200f, Stand, 1.64f, Pale, "reading the vane"), (191.6f, -8f, 0f, 270f, Walk, 1.7f, Black, "on Lookup Street"), (192.4f, 23f, 0f, 90f, Carry, 1.62f, Rose, "on Lookup Street"), (189.6f, -52f, 0f, 120f, Work, 1.05f, Blue, "a child at play"), (188f, -55.6f, 1.05f, 180f, Stand, 1.12f, Red, "king of the pumice"),
        (177.6f, -6f, 0f, 80f, Walk, 1.66f, Pale, "on Lamp Street"), (176.4f, 43f, 0f, 40f, Walk, 1.08f, Gold, "a child at play"), (174.6f, 48.6f, 0f, 260f, Wave, 1.14f, Rose, "a child at play"), (171.8f, 46f, 0.32f, 180f, Seat, 1.6f, Black, "minding them"), (163f, -3f, 0f, 180f, Stand, 1.7f, Gold, "at the top of the street"), (164f, 12f, 0f, 200f, Stand, 1.66f, Red, "a fire-keeper"),
        (142f, 1f, 0f, 0f, Walk, 1.7f, Red, "climbing"), (110f, -1f, 0f, 180f, Walk, 1.72f, Black, "coming down"), (124.5f, -4.4f, 0.34f, 90f, Seat, 1.6f, Pale, "getting their breath"), (92.8f, -2.4f, 0f, 0f, Stand, 1.74f, Red, "a fire-keeper at the door"),
        (75.6f, -4.6f, 7.4f, 90f, Stand, 1.72f, Red, "a fire-keeper feeding the fire"), (72f, 5.2f, 7.4f, 270f, Work, 1.66f, Red, "a fire-keeper"), (84f, 4f, 7.4f, 200f, Stand, 1.68f, Pale, "looking out"),
        (80.8f, 2.2f, 0.02f, 30f, Stand, 1.7f, Pale, "in the hall"), (72.4f, -5.4f, 0.02f, 60f, Stand, 1.62f, Red, "in the hall"),
    };

    static readonly (float r, float s, float up, float turn, PersonPose pose, float tall, string cloth, string what)[] AtDusk =
    {
        (226.2f, 8.6f, 0f, 170f, Stand, 1.7f, Red, "outside the inn"), (227.4f, 9.6f, 0f, 220f, Stand, 1.64f, Pale, "outside the inn"), (227.2f, 13.2f, 0f, 90f, Stand, 1.75f, Blue, "outside the inn"), (227.6f, 14.8f, 0f, 270f, Stand, 1.6f, Gold, "outside the inn"), (226f, 17.8f, 0f, 190f, Stand, 1.68f, Rose, "outside the inn"),
        (268.4f, 0.6f, 0f, 0f, Work, 1.68f, Gold, "the lamplighter"), (243f, -1.6f, 0f, 180f, Walk, 1.7f, Pale, "home from the works"), (244.6f, 1.2f, 0f, 175f, Walk, 1.66f, Rose, "going down"),
    };

    public static IEnumerable<PlacePerson> At(PlaceHour hour)
    {
        var place = PlaceList.Find(ConeLanding.Key);
        var all = new List<(float r, float s, float up, float turn, PersonPose pose, float tall, string cloth, string what)>(Always);
        if (hour == PlaceHour.Dusk) all.AddRange(AtDusk);
        for (int n = 0; n < all.Count; n++)
        {
            var f = all[n];
            var at = ConeLandingGround.At(f.r, f.s);
            float floor = Mathf.Max(place.Plan.DeckAt(at), Mathf.Max(place.Ground.Water, place.Ground.Height(at.x, at.y))), uphill = FishingQuarter.Bearing(-ConeLandingGround.Out(f.r, f.s));
            yield return new PlacePerson(new Vector3(at.x, floor + f.up, at.y), uphill + f.turn, f.pose, n, f.tall, KitMesh.ColourOf(f.cloth), f.what.Contains("old"));
        }
        return people;
    }
}
