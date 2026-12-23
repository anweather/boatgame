using System.Collections.Generic;
using UnityEngine;

// The people of the white salt city's quarter as plain places and poses, at noon and at dusk (docs/design/studies/city-from-ground/quarters/salt/): where each stands, which way they face, what they do and what they wear. Noon is empty in the sun and full in the shade, as the guide has it; the rakers and carriers come out in the low light.
public static class SaltFolk
{
    public enum Pose { Stand, Walk, Carry, Rake, Sit, Bend, Climb, Point, Play }

    public enum Hour { Always, Day, Late }

    public readonly struct One
    {
        public readonly PlacePerson person;
        public readonly Hour hour;
        public readonly string what;
        public readonly bool onAFloor;

        public One(PlacePerson person, string what, Hour hour, bool onAFloor)
        {
            this.person = person;
            this.what = what;
            this.hour = hour;
            this.onAFloor = onAFloor;
        }
    }

    static PersonPose Posed(Pose pose) => pose switch
    {
        Pose.Walk => PersonPose.Walk,
        Pose.Carry => PersonPose.Carry,
        Pose.Rake => PersonPose.Work,
        Pose.Sit => PersonPose.Sit,
        Pose.Bend => PersonPose.Work,
        Pose.Climb => PersonPose.Reach,
        Pose.Point => PersonPose.Wave,
        Pose.Play => PersonPose.Play,
        _ => PersonPose.Stand,
    };

    static readonly string[] Robes = { CityLooks.Linen, SaltParts.Pink, SaltParts.Bush, SaltParts.Deep, CityLooks.OldLimewash, SaltParts.Rose };

    public static IEnumerable<PlacePerson> At(PlaceHour hour)
    {
        foreach (var f in SaltGround.Plan.folk)
            if (f.hour == Hour.Always || f.hour == Hour.Day == (hour == PlaceHour.Noon)) yield return f.person;
    }

    public static IEnumerable<One> Of(SaltQuarterPlan p)
    {
        int n = 0;
        One O(float x, float y, float z, float turn, Pose pose, string what, Hour hour = Hour.Always, float tall = 0f)
        {
            n++;
            float u = SaltParts.U(n, 3, 8701);
            return new One(new PlacePerson(new Vector3(x, y, z), turn, Posed(pose), n, tall > 0f ? tall : 1.56f + 0.22f * u, KitMesh.ColourOf(Robes[(int)(SaltParts.U(n, 5, 8701) * 5.99f)]), dress: PersonDress.Robe), what, hour, pose is not (Pose.Rake or Pose.Climb));
        }
        const float l = SaltQuarter.Land, q = SaltQuarter.Quayside, low = SaltQuarter.Low + 0.05f, skim = SaltQuarter.Skim + 0.05f;
        yield return O(243f, q, 88f, 175f, Pose.Point, "waves a boat in");
        yield return O(252.6f, q, 74f, 30f, Pose.Carry, "a carrier from the barge");
        yield return O(249f, q, 77.4f, -60f, Pose.Walk, "a sailor");
        yield return O(262f, q, 69.4f, 200f, Pose.Bend, "loads barrels");
        yield return O(233.4f, q, 78f, 100f, Pose.Stand, "the salter at the door");
        yield return O(234.4f, q, 79.2f, -120f, Pose.Stand, "a fisher with a catch");
        yield return O(238.4f, 1.55f, 108f, 0f, Pose.Carry, "a carrier");
        yield return O(241.8f, 1.52f, 128f, 182f, Pose.Walk, "a stranger");
        yield return O(236.8f, l, 146.2f, 160f, Pose.Stand, "the gate keeper");
        yield return O(238f, l, 172f, 4f, Pose.Carry, "a water carrier");
        yield return O(242.6f, l, 186f, 184f, Pose.Walk, "going home");
        yield return O(243.4f, l, 187.2f, 186f, Pose.Walk, "a child going home", tall: 1.12f);
        yield return O(229.6f, l, 213.2f, 90f, Pose.Stand, "the dyer");
        yield return O(230.8f, l, 224f, -80f, Pose.Stand, "buys salt");
        yield return O(232.4f, l, 225f, -100f, Pose.Carry, "buys salt");
        yield return O(230.4f, l, 233f, -60f, Pose.Stand, "tries a date");
        yield return O(242.2f, l, 230.4f, 60f, Pose.Walk, "crosses the market");
        yield return O(237f, l, 219f, 160f, Pose.Stand, "talks");
        yield return O(238f, l, 217.9f, -30f, Pose.Stand, "talks");
        yield return O(246.4f, l, 213.4f, 90f, Pose.Carry, "from the cistern");
        yield return O(250f, l, 210.6f, 200f, Pose.Sit, "sits by the inn");
        yield return O(259.6f, l, 226f, 90f, Pose.Stand, "looks over the brine");
        foreach (var (x, z, turn, pose) in new[] { (232.2f, 212.4f, -80f, Pose.Stand), (235.4f, 216.8f, 190f, Pose.Stand), (236.6f, 216.2f, 200f, Pose.Carry), (233.4f, 226f, 10f, Pose.Bend), (248.4f, 229.4f, 20f, Pose.Stand), (252.6f, 230.6f, 10f, Pose.Stand), (243.6f, 215f, 180f, Pose.Walk), (256.6f, 235f, 80f, Pose.Carry), (229.4f, 221.6f, 170f, Pose.Walk) }) yield return O(x, l, z, turn, pose, "at market");
        foreach (var (x, z, turn, pose) in new[] { (240.4f, 212f, 100f, Pose.Stand), (241.6f, 211.4f, -80f, Pose.Stand), (246f, 217f, 140f, Pose.Walk), (239f, 227f, 40f, Pose.Stand), (252.6f, 208.8f, 180f, Pose.Sit), (255.4f, 208.4f, 160f, Pose.Stand), (256.6f, 207.6f, -90f, Pose.Stand), (234f, 221f, 90f, Pose.Walk), (243f, 235f, 200f, Pose.Walk), (260.4f, 218f, 100f, Pose.Stand), (260.8f, 219.4f, 80f, Pose.Stand) }) yield return O(x, l, z, turn, pose, "the evening market", Hour.Late);
        foreach (var (x, z, turn, pose) in new[] { (238.6f, 178f, 0f, Pose.Walk), (239.8f, 178.6f, 4f, Pose.Walk), (236.6f, 197f, 90f, Pose.Stand), (237.8f, 197.4f, -100f, Pose.Stand), (244.1f, 187.1f, -90f, Pose.Sit) }) yield return O(x, l, z, turn, pose, "in the White Way", Hour.Late);
        yield return O(284f, skim, 226f, 92f, Pose.Walk, "walks on the sky");
        yield return O(286.2f, skim, 226.2f, 92f, Pose.Walk, "a child walks on the sky", tall: 1.18f);
        yield return O(309f, skim, 226f, -88f, Pose.Carry, "carries cones to market");
        yield return O(276f, l, 206f, 90f, Pose.Walk, "along the mirror");
        yield return O(299f, l, 207.6f, 10f, Pose.Stand, "watches the water");
        yield return O(268f, l, 257f, 90f, Pose.Carry, "salt for the store");
        yield return O(277f, l, 258f, 90f, Pose.Carry, "salt for the store");
        yield return O(301f, l, 256f, -90f, Pose.Walk, "empty baskets");
        yield return O(240.8f, l, 264f, 2f, Pose.Walk, "up to the hill");
        yield return O(238f, l, 288f, 178f, Pose.Carry, "down from the hill");
        yield return O(221.3f, l, 170.4f, 0f, Pose.Walk, "in the cool lane");
        yield return O(219.6f, l, 194f, 90f, Pose.Sit, "shells beans on a step");
        yield return O(253f, l, 306f, 0f, Pose.Bend, "fills a basket");
        yield return O(247.6f, l, 304.6f, 200f, Pose.Carry, "a full basket");
        yield return O(232.4f, l, 305f, 30f, Pose.Point, "counts baskets");
        yield return O(222f, l, 308f, 40f, Pose.Bend, "fills a basket");
        foreach (var (name, foot, head) in SaltQuarterWorks.HillLadders)
        {
            float t = 0.35f + 0.3f * SaltParts.U(n, 9, 8701);
            var at = Vector3.Lerp(foot, head, t);
            var way = head - foot;
            yield return O(at.x, at.y, at.z, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, Pose.Climb, name);
        }
        foreach (var (x, y, z, turn, pose) in SaltQuarterWorks.HillHands) yield return O(x, y, z, turn, pose, "digs salt on the hill");
        foreach (var (x, z, turn) in new[] { (258f, 281f, 40f), (272f, 288f, -30f), (284f, 274f, 120f), (292f, 290f, 200f) }) yield return O(x, -0.1f, z, turn, Pose.Rake, "rakes the cones", Hour.Late);
        foreach (var (x, z, turn) in new[] { (190f, 190f, 40f), (196f, 230f, 100f), (163f, 224f, -20f), (206f, 291f, 80f) }) yield return O(x, -0.1f, z, turn, Pose.Rake, "rakes a pan", Hour.Late);
        yield return O(186f, low, 205.7f, -90f, Pose.Walk, "out to the pans", Hour.Late);
        yield return O(219f, l, 271f, 80f, Pose.Walk, "in the row");
        yield return O(212.6f, l, 273.2f, -100f, Pose.Stand, "a neighbour");
        yield return O(211.4f, l, 272.2f, 60f, Pose.Stand, "a neighbour");
        yield return O(224.4f, l, 272.6f, 170f, Pose.Play, "a child in the row", tall: 1.05f);
        yield return O(194f, l + 0.1f, 269.4f, 10f, Pose.Play, "slides down the salt", tall: 1.1f);
        yield return O(189f, l + 0.1f, 270.6f, 30f, Pose.Play, "waits a turn", tall: 1.0f);
        yield return O(197.4f, l + 0.1f, 274.4f, -110f, Pose.Sit, "minds the children");
        yield return O(310.8f, l + 0.24f, 169f, 0f, Pose.Play, "hops the squares", tall: 1.15f);
        yield return O(319f, l + 0.12f, 178.6f, 210f, Pose.Play, "on the swing side", tall: 1.05f);
        yield return O(322.4f, l + 0.12f, 170f, -80f, Pose.Stand, "watches the children");
        yield return O(305.4f, l, 176.6f, -90f, Pose.Bend, "at the trough");
        yield return O(180f, l, 304.8f, -90f, Pose.Carry, "fuel for the fire");
        yield return O(170.2f, l, 306.6f, 0f, Pose.Bend, "feeds the boiling fire");
        yield return O(341f, l, 253.4f, 120f, Pose.Carry, "into the store");
        yield return O(356f, l, 256f, 10f, Pose.Point, "the barn's keeper");
        yield return O(279f, l, 368f, 0f, Pose.Walk, "out to the dunes");
        yield return O(189f, SaltGround.DikeTop, 153f, 90f, Pose.Walk, "the watch");
        yield return O(389f, SaltGround.DikeTop, 236f, 0f, Pose.Walk, "the watch");
        yield return O(297.35f, l - 0.12f, 189.85f, 0f, Pose.Sit, "an elder on the cushions");
        yield return O(299.1f, l, 191.3f, 180f, Pose.Bend, "grinds at the mortars");
        yield return O(296.7f, l, 191.9f, 20f, Pose.Play, "a child on the rug", tall: 1.0f);
        yield return O(181.6f, l, 310.6f, -90f, Pose.Rake, "turns the drying salt");
        var store = p.Named("the great salt store");
        Vector3 S(Vector3 v) => CottageDress.World(store, v);
        var c = SaltStore.Middle;
        foreach (var (v, turn, pose, what) in new[]
        {
            (c + new Vector3(-6.6f, 0f, -8.6f), 200f, Pose.Point, "the weigher calls the weight"), (c + new Vector3(-10.6f, 0f, 0.7f), 160f, Pose.Bend, "fills the great pan"), (c + new Vector3(2f, 0f, -10.6f), 0f, Pose.Carry, "brings salt in"),
            (c + new Vector3(-1.2f, 2.35f, -5.55f), 0f, Pose.Carry, "up the plank"), (c + new Vector3(5f, 0f, -13f), 90f, Pose.Stand, "waits to be paid"), (c + new Vector3(0.6f, 0f, -17f), 180f, Pose.Walk, "going out"),
            (new Vector3(c.x - 3f, SaltStore.One, c.z - SaltStore.HalfTwo - 2.6f), 100f, Pose.Carry, "up to the second terrace"), (new Vector3(c.x + 13f, SaltStore.One, c.z - SaltStore.HalfTwo - 3f), 180f, Pose.Stand, "rests on the terrace"),
            (new Vector3(c.x - 6f, SaltStore.Two, c.z - SaltStore.HalfThree - 3f), 180f, Pose.Stand, "dries cones"),
        })
        {
            var at = S(v);
            yield return O(at.x, at.y, at.z, turn + store.Turn, pose, what);
        }
        foreach (var (name, x, z, turn, pose, what) in new[]
        {
            ("the salting house", 2.3f, 5.6f, 95f, Pose.Bend, "packs fish in salt"), ("the salting house", 5.4f, 9.4f, 10f, Pose.Carry, "carries a full basket"), ("the salting house", 2.3f, 11.2f, 80f, Pose.Bend, "packs fish in salt"), ("the salting house", 7.2f, 6.6f, 100f, Pose.Bend, "fills a barrel"),
            ("the boiling house", 2.2f, 6.2f, 85f, Pose.Rake, "draws the salt from the pan"), ("the boiling house", 5.4f, 2.9f, 10f, Pose.Bend, "feeds the fire"),
            ("the glass house", 3.4f, 2.7f, 30f, Pose.Point, "turns the glass"), ("the glass house", 7.6f, 3.2f, -40f, Pose.Stand, "waits with the next pipe"),
            ("the inn", 4.2f, 1.6f, 40f, Pose.Stand, "the keeper of the inn"), ("the inn", 8.6f, 1.7f, 120f, Pose.Stand, "a guest"), ("the inn", 7.4f, 1.9f, 80f, Pose.Stand, "a guest"),
            ("the sweet cistern", 5.6f, 2.0f, 0f, Pose.Stand, "comes for water"), ("the sweet cistern", 8.4f, 3.6f, -50f, Pose.Bend, "fills a jar"),
            ("the salter's", 4.8f, 2.2f, 180f, Pose.Stand, "the salter"), ("the glass seller's", 6f, 2.2f, 180f, Pose.Stand, "the glass seller"),
        })
        {
            var b = p.Named(name);
            var at = CottageDress.World(b, new Vector3(b.mirrored ? b.wide - x : x, 0f, z));
            yield return O(at.x, at.y, at.z, b.Turn + (b.mirrored ? -turn : turn), pose, what);
        }
        foreach (var (b, _, people) in p.buildings)
        {
            if (people <= 0) continue;
            float pick = SaltParts.U(b.seed, 1, 8703);
            if (b.kit == SaltQuarterKit.House && pick < 0.75f)
            {
                var plan = new SaltQuarterKit.CourtPlan(b);
                var at = plan.Pool + new Vector3(-1.35f, 0f, 0.55f);
                var world = CottageDress.World(b, new Vector3(b.mirrored ? b.wide - at.x : at.x, 0f, at.z));
                yield return O(world.x, world.y, world.z, b.Turn + 90f + 40f * pick, pick < 0.35f ? Pose.Sit : Pose.Stand, "in the court");
                if (pick < 0.3f) 
                {
                    var by = plan.Pool + new Vector3(0.5f, 0f, 1.3f);
                    var child = CottageDress.World(b, new Vector3(b.mirrored ? b.wide - by.x : by.x, 0f, by.z));
                    yield return O(child.x, child.y, child.z, b.Turn + 200f, Pose.Play, "a child in the court", tall: 0.98f);
                }
            }
        }
    }
}
