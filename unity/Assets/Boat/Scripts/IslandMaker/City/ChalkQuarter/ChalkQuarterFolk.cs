using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where the chalk quarter's people are and what they do in the morning, by day and in the evening, and what the shipwrights do at each of the ship's five states: a place, the way they face, a pose, how tall they are and what they wear. Plain places for the game's own people to take; the kit bench draws them as simple figures.
public static class ChalkQuarterFolk
{
    const string Blue = ChalkParts.Blue, Pale = ChalkParts.PaleBlue, Wool = ChalkParts.Wool, Grey = ChalkParts.GreyOak, Gold = ChalkParts.Gold, Linen = ChalkParts.Linen, Rust = CityLooks.OchreBoard;

    sealed class Crowd
    {
        public readonly List<PlacePerson> all = new();
        readonly ChalkQuarterPlan plan = ChalkQuarter.Plan;
        int n;

        float Tall(float given) => given > 0f ? given : 1.56f + 0.24f * ChalkParts.U(41, n, 9201);

        public void On(string way, float s, float left, float facing, PersonPose pose, string cloth, string what, float tall = 0f, float up = 0f)
        {
            var (at, along, _) = plan.Way(way).At(s);
            var p = at + new Vector2(-along.y, along.x) * left;
            At(p.x, p.y, Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg + facing, pose, cloth, what, tall, up);
        }

        public void At(float x, float z, float turn, PersonPose pose, string cloth, string what, float tall = 0f, float up = 0f)
        {
            n++;
            all.Add(new PlacePerson(new Vector3(x, ChalkQuarter.HeightAt(x, z) + up, z), turn, pose, n, Tall(tall), KitMesh.ColourOf(cloth), what.Contains("old")));
        }

        public void Yard(float u, float v, float facing, PersonPose pose, string cloth, string what, float up = 0f)
        {
            n++;
            var p = ChalkQuarterGround.OnSlip(u, v);
            all.Add(new PlacePerson(new Vector3(p.x, ChalkQuarterGround.SlipLevel(u) + up, p.y), Mathf.Atan2(ChalkQuarterGround.SlipUp.x, ChalkQuarterGround.SlipUp.y) * Mathf.Rad2Deg + facing, pose, n, Tall(0f), KitMesh.ColourOf(cloth), what.Contains("old")));
        }

        public void In(string building, float x, float y, float z, float facing, PersonPose pose, string cloth, string what, float tall = 0f)
        {
            n++;
            var b = plan.Named(building);
            var corner = CottageDress.Corner(b);
            var turn = Quaternion.Euler(0f, b.Turn, 0f);
            all.Add(new PlacePerson(new Vector3(corner.x, b.floor, corner.y) + turn * new Vector3(b.mirrored ? b.wide - x : x, y, z), b.Turn + (b.mirrored ? -facing : facing), pose, n, Tall(tall), KitMesh.ColourOf(cloth), what.Contains("old")));
        }
    }

    static void AtHome(Crowd c, bool evening)
    {
        string[] wear = { Wool, Blue, Rust, Pale, Gold, Grey, Linen };
        foreach (var h in ChalkQuarter.Plan.buildings.Where(h => h.people > 0))
        {
            var b = h.building;
            var r = SettlementKinds.Make(b, CottageDress.Below(b, ChalkQuarter.HeightAt));
            bool inn = b.household.use == "inn";
            int want = inn ? evening ? 9 : 2 : evening ? Mathf.Max(1, h.people - 1) : h.people >= 4 ? 2 : h.people >= 3 ? 1 : b.seed % 2, n = 0;
            foreach (var q in r.rests.Where(q => !q.lying && q.at.y < 1f))
                for (int k = 0; k < Mathf.Max(1, q.takes) && n < want; k++)
                {
                    float off = q.takes > 1 ? (k - 0.5f * (q.takes - 1)) * 0.62f : 0f, a = q.facing * Mathf.Deg2Rad;
                    c.In(b.household.name, q.at.x + Mathf.Cos(a) * off, q.at.y, q.at.z - Mathf.Sin(a) * off, q.facing, PersonPose.Sit, wear[(b.seed + n * 3) % wear.Length], inn ? "at the inn's fire" : $"at home at {b.household.name}", !inn && n >= 2 ? 1.05f + 0.12f * (n % 3) : 0f);
                    n++;
                }
        }
    }

    static void Shipwrights(Crowd c, int state)
    {
        void Aboard(float s, float side, float up, float facing, PersonPose pose, string cloth, string what) => c.Yard(ChalkShip.Foot + s, -side, facing, pose, cloth, what, up);
        float staged = ChalkShip.StageUp(state, 0);
        c.Yard(13.8f, 30.4f, 100f, PersonPose.Reach, Wool, "the top sawyer on the pit", 2f);
        c.Yard(13.6f, 32.6f, 280f, PersonPose.Reach, Grey, "the bottom sawyer under it");
        c.Yard(60.4f, 9.8f, 120f, PersonPose.Stand, Blue, "the master framer by the yard's board");
        c.Yard(32.4f, 23.8f, 200f, PersonPose.Squat, Rust, "the steam-box man at his fire");
        c.Yard(41.5f, 5.6f, 60f, PersonPose.Reach, Wool, "one on the capstan's bar");
        c.Yard(43.6f, 6.4f, 200f, PersonPose.Reach, Pale, "another on the bar");
        switch (state)
        {
            case 1:
                foreach (var (s, e, f) in new[] { (4f, -1.6f, 90f), (12f, 1.6f, 270f), (20f, -1.6f, 90f) }) Aboard(s, e, 0f, f, PersonPose.Squat, Grey, "trimming the keel's scarf with an adze");
                Aboard(8f, 2.4f, 0f, 300f, PersonPose.Reach, Wool, "guiding the next length down from the legs");
                Aboard(2.6f, 2.2f, 0f, 250f, PersonPose.Stand, Blue, "sighting along her keel");
                break;
            case 2:
                Aboard(6f, -4.4f, staged, 90f, PersonPose.Reach, Wool, "fairing a ribband on the staging");
                Aboard(13f, -4.7f, staged, 90f, PersonPose.Reach, Grey, "driving a trenail");
                Aboard(18f, -4.6f, staged, 60f, PersonPose.Stand, Rust, "handing up pegs");
                Aboard(10f, 4.8f, staged, 270f, PersonPose.Reach, Pale, "holding the new rib's head");
                Aboard(9f, 0.4f, ChalkShip.Blocks + 0.75f, 0f, PersonPose.Reach, Wool, "setting the rib on the keel");
                c.Yard(46f, 12f, 250f, PersonPose.Squat, Grey, "adzing the next rib on the ground");
                c.Yard(48.4f, 15.6f, 160f, PersonPose.Squat, Wool, "chalking its line");
                break;
            case 3:
                for (int k = 0; k < 4; k++) Aboard(5.5f + 4.4f * k, -4.8f, staged, 90f, k % 2 == 0 ? PersonPose.Reach : PersonPose.Squat, k % 2 == 0 ? Wool : Grey, "caulking a seam");
                Aboard(16f, -6.8f, 0f, 60f, PersonPose.Carry, Rust, "carrying hot tar up from the tar house");
                Aboard(12f, 4.8f, staged, 270f, PersonPose.Reach, Pale, "clamping the last strake");
                break;
            case 4:
                Aboard(8f, -1.4f, 6.4f, 30f, PersonPose.Reach, Wool, "stepping the mizzen");
                Aboard(14f, 1.6f, 5.8f, 320f, PersonPose.Stand, Blue, "calling the capstan's pace");
                Aboard(18f, -1.5f, 5.6f, 0f, PersonPose.Squat, Grey, "laying deck boards");
                c.Yard(48f, 11.2f, 90f, PersonPose.Squat, Rust, "rounding a spar on its trestles");
                break;
            default:
                Aboard(2f, -1f, 8.6f, 180f, PersonPose.Wave, Blue, "waving from the wheel deck");
                Aboard(14f, 1.6f, 5.8f, 40f, PersonPose.Stand, Wool, "her crew looking up at the sails");
                Aboard(15f, -1.2f, 5.8f, 300f, PersonPose.Stand, Rust, "and pointing");
                Aboard(-2.6f, 1.6f, 0f, 0f, PersonPose.Reach, Linen, "the letterer at her name");
                foreach (var (s, e) in new[] { (-6f, -5f), (-3f, -6.4f), (4f, -7.6f), (9f, -8.2f), (24f, -7f), (27f, -6f) }) Aboard(s, e, 0f, 70f, s > 8f ? PersonPose.Wave : PersonPose.Stand, s > 5f ? Pale : Gold, "townspeople come down to see her go");
                break;
        }
    }

    static void ByDay(Crowd c, int state)
    {
        Shipwrights(c, state);
        AtHome(c, false);
        const string fleece = ChalkQuarter.Fleece, climb = ChalkQuarter.Climb;
        c.At(294.6f, 219.4f, 150f, PersonPose.Stand, Blue, "the harbour keeper looking who comes in");
        c.At(309.4f, 217.6f, 200f, PersonPose.Reach, Wool, "a quay hand at the crane's wheel");
        c.At(321.4f, 217.6f, 100f, PersonPose.Carry, Grey, "a porter with a load");
        c.At(286.4f, 217.4f, 280f, PersonPose.Walk, Rust, "a sailor walking along the quay");
        c.At(275.6f, 217f, 180f, PersonPose.Squat, Pale, "the fishwife over her baskets");
        c.At(279.2f, 220.4f, 0f, PersonPose.Sit, Wool, "an old man at the inn's table", 0f, 0.47f);
        c.At(280.2f, 221.95f, 180f, PersonPose.Sit, Gold, "his friend across it", 0f, 0.47f);
        c.At(258.6f, 215.6f, 320f, PersonPose.Reach, Blue, "a net maker at the drying nets");
        c.On(fleece, 9f, 1.2f, 0f, PersonPose.Walk, Gold, "a woman going up to market");
        c.On(fleece, 10f, 0.4f, 0f, PersonPose.Walk, Pale, "with her child", 1.05f);
        c.On(fleece, 17.4f, -1f, 184f, PersonPose.Carry, Grey, "a porter coming down with a fleece");
        c.On(fleece, 22f, -2.7f, 270f, PersonPose.Stand, Wool, "a buyer at the baker's sill");
        c.On(fleece, 28.4f, 1.9f, 80f, PersonPose.Stand, Rust, "one at the cooper's");
        c.On(fleece, 34f, -0.4f, 4f, PersonPose.Walk, Blue, "a weaver with work under her arm");
        c.On(fleece, 45f, -1.9f, 200f, PersonPose.Stand, Pale, "two who have met");
        c.On(fleece, 45.6f, -1f, 30f, PersonPose.Stand, Gold, "and stopped to talk");
        c.On(fleece, 55f, 0.8f, 182f, PersonPose.Walk, Grey, "the carter coming down");
        foreach (var (x, z, t, p, k, w) in new[]
        {
            (276.4f, 305.2f, 60f, PersonPose.Stand, Blue, "a cheese seller behind the stall"), (278.6f, 307.4f, 235f, PersonPose.Stand, Wool, "buying cheese"), (274f, 312.6f, 115f, PersonPose.Reach, Gold, "the shepherd at the fold"), (281.2f, 313.8f, 340f, PersonPose.Reach, Pale, "drawing water"), (282.6f, 312.8f, 300f, PersonPose.Stand, Grey, "waiting for the bucket"),
            (290f, 311.6f, 200f, PersonPose.Walk, Rust, "crossing the market"), (293f, 311.8f, 90f, PersonPose.Stand, Blue, "the wool grader at his table"), (295.2f, 313.2f, 230f, PersonPose.Stand, Wool, "a seller watching the scales"), (284.8f, 318.2f, 20f, PersonPose.Stand, Gold, "looking at gloves"), (290.6f, 304.6f, 350f, PersonPose.Walk, Pale, "with a full basket"),
            (283.4f, 302.6f, 40f, PersonPose.Stand, Wool, "in a crowd by the stone"), (284.6f, 303.4f, 220f, PersonPose.Stand, Grey, "hearing the news"), (283f, 304f, 130f, PersonPose.Stand, Rust, "and telling it"),
        }) c.At(x, z, t, p, k, w);
        c.On(climb, 15f, 0.6f, 2f, PersonPose.Walk, Blue, "the shipmaster going home");
        c.On(climb, 30f, -1f, 178f, PersonPose.Carry, Wool, "a girl with a basket on her head", 1.5f);
        c.On(climb, 44f, 1.1f, 0f, PersonPose.Walk, Rust, "a sailor climbing to the hall");
        c.On(climb, 62f, -0.6f, 182f, PersonPose.Walk, Gold, "a merchant coming down");
        c.On(ChalkQuarter.Thread, 24f, 0.1f, 184f, PersonPose.Walk, Wool, "the thread seller in her lane");
        c.On(ChalkQuarter.Thread, 31f, -0.2f, 0f, PersonPose.Walk, Blue, "a boy running up it", 1.2f);
        c.On(ChalkQuarter.Rows, 22f, 0.4f, 180f, PersonPose.Walk, Grey, "the sawyer going down to work");
        c.On(ChalkQuarter.Rows, 30f, -1f, 60f, PersonPose.Squat, Pale, "a child with chalk on the stones", 1.05f);
        c.On(ChalkQuarter.Cloth, 18f, 0.4f, 0f, PersonPose.Walk, Wool, "a spinner with her wool");
        c.On(ChalkQuarter.Cloth, 60f, -1.6f, 250f, PersonPose.Stand, Gold, "the shearer's wife at the wall");
        var green = ChalkQuarter.Plan.Square(ChalkQuarter.ClothGreen).at;
        c.At(green.x - 4.4f, green.y - 4.4f, 115f, PersonPose.Sit, Blue, "a child on the seesaw", 1.1f, 0.8f);
        c.At(green.x - 1.6f, green.y - 5.7f, 295f, PersonPose.Sit, Gold, "and one at its other end", 1.15f, 0.42f);
        c.At(green.x + 4.6f, green.y - 3f, 280f, PersonPose.Sit, Wool, "the midwife minding them", 0f, 0.47f);
        c.At(green.x - 4.4f, green.y + 5.6f, 40f, PersonPose.Walk, Pale, "one in the maze", 1f);
        c.At(green.x - 2f, green.y + 1f, 200f, PersonPose.Walk, Rust, "one running", 1.2f);
        var chips = ChalkQuarter.Plan.Square(ChalkQuarter.RowsGreen).at;
        c.At(chips.x + 2.4f, chips.y - 0.8f, 40f, PersonPose.Stand, Blue, "a shipwright's girl at the toy ship", 1.15f);
        c.At(chips.x, chips.y + 4.6f, 180f, PersonPose.Sit, Wool, "a grandfather on the bench", 0f, 0.47f);
        c.At(347f, 424f, 80f, PersonPose.Walk, Blue, "a seller at the hall yard");
        c.At(353.6f, 422.6f, 60f, PersonPose.Reach, Grey, "unloading the cart");
        c.At(341.6f, 427.6f, 200f, PersonPose.Reach, Gold, "the shepherd at the yard's fold");
        c.At(359.4f, 428.6f, 255f, PersonPose.Stand, Wool, "the hall's door keeper");
        c.On(ChalkQuarter.CutStair, 30f, 0.2f, 180f, PersonPose.Walk, Rust, "the watchman coming down the Cut Stair");
        c.On(ChalkQuarter.HorsePath, 40f, 0.1f, 0f, PersonPose.Walk, Linen, "a scourer going up to the horse");
        c.At(ChalkHorse.At.x + 30f, ChalkHorse.At.y + 36f, 200f, PersonPose.Squat, Linen, "a scourer scraping the horse white");
        c.At(ChalkHorse.At.x + 24f, ChalkHorse.At.y + 30f, 160f, PersonPose.Squat, Wool, "and another");
        c.In(ChalkQuarter.TheHall, 8.1f, 0f, 13.2f, 90f, PersonPose.Stand, Blue, "a grader at the wool");
        c.In(ChalkQuarter.TheHall, 12.6f, 0f, 14.4f, 270f, PersonPose.Reach, Wool, "another across the way");
        c.In(ChalkQuarter.TheHall, 10.2f, 0f, 21.4f, 180f, PersonPose.Walk, Gold, "a seller walking up the nave");
        c.In(ChalkQuarter.TheHall, 9f, 0f, 30.4f, 200f, PersonPose.Stand, Grey, "one warming at the fire");
        c.In(ChalkQuarter.TheHall, 6.2f, 6.5f, 5.4f, 0f, PersonPose.Stand, Pale, "the bell keeper on the gallery");
        c.In(ChalkQuarter.TheLooms, 2.4f, 0.47f, 2.1f, 180f, PersonPose.Sit, Pale, "a weaver at her loom");
        c.In(ChalkQuarter.TheLooms, 4.1f, 0.47f, 6.75f, 0f, PersonPose.Sit, Gold, "a weaver at the back loom");
        c.In(ChalkQuarter.TheDyes, 3.2f, 0f, 1.9f, 270f, PersonPose.Reach, Wool, "the dyer stirring the blue");
        c.In(ChalkQuarter.TheLoft, 15f, ChalkYardKit.LoftUp + 0.46f, 2.2f, 180f, PersonPose.Sit, Blue, "the mould maker at the bench");
        c.In(ChalkQuarter.TheLoft, 7.6f, ChalkYardKit.LoftUp, 4.4f, 30f, PersonPose.Squat, Wool, "drawing a rib on the white floor");
        c.In("the baker's", 2.5f, 0f, 2.9f, 270f, PersonPose.Reach, Linen, "the baker at the oven");
        c.In(ChalkQuarter.TheSmithy, 5.4f, 0f, 3f, 0f, PersonPose.Reach, Grey, "the smith at the anvil");
        c.In(ChalkQuarter.TheTar, 2.4f, 0f, 3.6f, 60f, PersonPose.Reach, Rust, "stirring the tar");
    }

    static void InTheEvening(Crowd c, int state)
    {
        AtHome(c, true);
        c.Yard(60.4f, 9.8f, 230f, PersonPose.Stand, Blue, "the master framer looking at the day's work");
        if (state == 5) Shipwrights(c, state);
        foreach (var (x, z, t, k) in new[] { (279f, 220.4f, 0f, Wool), (280.2f, 220.4f, 0f, Gold), (279.4f, 221.95f, 180f, Blue), (283.6f, 220.4f, 0f, Rust), (284.6f, 220.4f, 0f, Pale), (284f, 221.95f, 180f, Grey) }) c.At(x, z, t, PersonPose.Sit, k, "at the inn's tables", 0f, 0.47f);
        c.At(288.6f, 221.6f, 240f, PersonPose.Stand, Wool, "with a cup, standing");
        c.At(289.4f, 220.8f, 300f, PersonPose.Stand, Blue, "listening");
        c.At(301.4f, 219.6f, 190f, PersonPose.Stand, Gold, "two looking at the lamps on the water");
        c.At(302.2f, 219.6f, 170f, PersonPose.Stand, Pale, "side by side");
        const string fleece = ChalkQuarter.Fleece, climb = ChalkQuarter.Climb;
        c.On(fleece, 9f, -0.8f, 180f, PersonPose.Walk, Rust, "a shipwright going down to the inn");
        c.On(fleece, 10f, 0.2f, 180f, PersonPose.Walk, Grey, "and another");
        c.On(fleece, 24f, 0.6f, 0f, PersonPose.Walk, Blue, "one going home");
        c.On(fleece, 33f, -2.5f, 260f, PersonPose.Reach, Wool, "the lamp lighter");
        c.On(fleece, 43f, 1f, 4f, PersonPose.Carry, Gold, "with the evening's bread");
        c.At(288f, 306.6f, 160f, PersonPose.Walk, Pale, "crossing the empty market");
        c.At(281.4f, 313.6f, 330f, PersonPose.Reach, Wool, "drawing the last water");
        c.At(290f, 312.2f, 30f, PersonPose.Stand, Blue, "closing the market house");
        c.On(climb, 14f, 0.8f, 0f, PersonPose.Walk, Gold, "going up home");
        c.On(climb, 41f, -0.8f, 182f, PersonPose.Walk, Grey, "coming down");
        c.On(ChalkQuarter.Thread, 14f, 0f, 2f, PersonPose.Walk, Blue, "going home by the lane");
        c.On(ChalkQuarter.Rows, 26f, -0.6f, 90f, PersonPose.Stand, Rust, "at a door talking");
        c.On(ChalkQuarter.Rows, 26.6f, 0.4f, 260f, PersonPose.Stand, Wool, "to a neighbour");
        c.On(ChalkQuarter.Cloth, 40f, 0f, 0f, PersonPose.Walk, Pale, "calling the children in");
        c.On(ChalkQuarter.Cloth, 42f, 1f, 180f, PersonPose.Walk, Gold, "a child coming", 1.1f);
        c.At(349f, 424f, 250f, PersonPose.Walk, Wool, "the hall's door keeper going home");
        c.In(ChalkQuarter.TheHall, 9f, 0f, 30.4f, 200f, PersonPose.Stand, Grey, "one still at the hall's fire");
        c.In(ChalkQuarter.TheHall, 12.2f, 0f, 29f, 230f, PersonPose.Stand, Blue, "and another");
    }

    static void InTheMorning(Crowd c)
    {
        c.On(ChalkQuarter.YardLane, 20f, 0.4f, 0f, PersonPose.Walk, Wool, "shipwrights going to the yard");
        c.On(ChalkQuarter.YardLane, 22f, -0.6f, 0f, PersonPose.Walk, Grey, "with their tools");
        c.On(ChalkQuarter.Rows, 14f, 0f, 180f, PersonPose.Walk, Rust, "one behind");
        c.On(ChalkQuarter.Fleece, 30f, 0.8f, 180f, PersonPose.Walk, Blue, "one coming down the street");
        c.At(281.2f, 313.8f, 340f, PersonPose.Reach, Pale, "drawing the first water");
        c.At(275.6f, 217f, 180f, PersonPose.Squat, Pale, "the fishwife at the first catch");
    }

    public static IReadOnlyList<PlacePerson> At(PlaceHour hour, int state = ChalkQuarter.Standing)
    {
        var c = new Crowd();
        if (hour == PlaceHour.Dawn) InTheMorning(c);
        else if (hour == PlaceHour.Noon) ByDay(c, state);
        else InTheEvening(c, state);
        return c.all;
    }
}
