using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of a farmstead, a hamlet or a small village by the clock (HomesFolk.At: the hour of the day, and whether a sail is coming in): at dawn at the well, the peat and the geese; by day at the boats, the racks, the beds, the stall and their own trade, the children where the odd thing is, the old on a bench; in the evening round the common fire or at the door; after nine indoors. When a sail comes in the children run down to the landing and one who is grown goes after them and lifts a hand. Each stands on free ground, near what they are at.
public static class HomesFolk
{
    public const float Dawn = 6.5f, Noon = 12.5f, Dusk = 19f, Abed = 21f;

    sealed class Placing
    {
        public HomesLaid laid;
        public readonly List<PlacePerson> all = new();
        public readonly List<Vector2> held = new();
        public int number;

        float Up(Vector2 p) => laid.level(p);

        bool Free(Vector2 p, float room)
        {
            if (Up(p) < 0.25f) return false;
            foreach (var h in laid.houses)
                if (h.Outside(p) < room) return false;
            foreach (var s in laid.spots)
                if (Vector2.Distance(s.at, p) < s.reach * 0.92f + room * 0.6f) return false;
            foreach (var q in held)
                if (Vector2.Distance(q, p) < 0.75f) return false;
            return true;
        }

        public Vector2? By(Vector2 at, float from, int salt, float room = 0.45f)
        {
            for (int k = 0; k < 60; k++)
            {
                float a = (k * 137.5f + salt * 61f) * Mathf.Deg2Rad, off = from + 0.28f * Mathf.Sqrt(k);
                var p = at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * off;
                if (Free(p, room)) return p;
            }
            return null;
        }

        public void Stand(Vector2? where, Vector2 faces, PersonPose pose, int age, float up = float.NaN)
        {
            number++;
            if (where is not { } p) return;
            held.Add(p);
            int n = laid.home.Seed * 13 + number * 7;
            float tall = age < 0 ? 0.95f + 0.32f * HomesHands.U(n, 1, 9961) : 1.58f + 0.2f * HomesHands.U(n, 2, 9961);
            var cloth = KitMesh.ColourOf(laid.hand.Cloths[HomesHands.Pick(n, 3, 9961, laid.hand.Cloths.Length)]);
            all.Add(new PlacePerson(new Vector3(p.x, float.IsNaN(up) ? Up(p) : up, p.y), HomesLaying.Heading(faces - p), pose, n, tall, cloth, age > 0, laid.hand.Dress));
        }
    }

    static IEnumerable<(Vector2 at, float reach, string what, float turn)> Spots(HomesLaid laid, params string[] whats) => laid.spots.Where(s => whats.Contains(s.what));

    public static IEnumerable<PlacePerson> At(HomesLaid laid, float hour, bool sail)
    {
        laid.Plan();
        if (hour >= Abed || hour < 5f) return Array.Empty<PlacePerson>();
        var p = new Placing { laid = laid };
        var homes = laid.Homes.Where(h => h.lot.People > 0).ToList();
        int seed = laid.home.Seed;
        var benches = Spots(laid, "a bench").ToList();
        int sat = 0;
        void Sit(HomesHouse own, int age)
        {
            if (sat < benches.Count * 2)
            {
                var b = benches[sat / 2];
                var way = IslandShape.Compass(b.turn + 90f) * (sat % 2 == 0 ? 0.5f : -0.5f);
                sat++;
                var at = b.at + way;
                p.Stand(at, at - IslandShape.Compass(b.turn), age > 0 && hour < 17f ? PersonPose.Mend : PersonPose.Sit, age, laid.level(b.at) + 0.5f);
                return;
            }
            var door = own.Door(laid.hand);
            p.Stand(p.By(door + own.front * 0.9f + own.Across * 1.1f, 0f, age), door + own.front * 9f, PersonPose.Stand, age);
        }
        var posts = Posts(laid, hour);
        int post = 0, run = 0, most = laid.home.kind == HomesKind.Farmstead ? 2 : laid.home.kind == HomesKind.Hamlet ? 3 : 5;
        bool met = false;
        var shoreEnd = laid.landing - laid.seaward * 2.6f;
        var lane = laid.byTheShore ? laid.middle : laid.landing - laid.seaward * 20f;
        foreach (var h in homes)
        {
            var door = h.Door(laid.hand);
            for (int k = 0; k < h.lot.old; k++) Sit(h, 1);
            for (int k = 0; k < h.lot.children; k++)
            {
                if (sail && run < most)
                {
                    float s = run == 0 ? 0.03f : 0.12f * run + 0.05f;
                    var at = Vector2.Lerp(shoreEnd, lane, s) + new Vector2(-laid.seaward.y, laid.seaward.x) * (run % 2 == 0 ? 0.7f : -0.8f);
                    p.Stand(p.By(at, 0f, run), laid.landing + laid.seaward * 60f, run++ % 3 == 1 ? PersonPose.Wave : PersonPose.Run, -1);
                    continue;
                }
                if (hour >= 17f)
                {
                    var fire = Spots(laid, "the common fire").Select(s => (Vector2?)s.at).FirstOrDefault() ?? door + h.front * 3f;
                    p.Stand(p.By(fire, 1.9f, k + h.seed % 7), fire, PersonPose.Floor, -1);
                }
                else if (hour < 8f)
                {
                    var goose = Spots(laid, "a goose").Select(s => (Vector2?)s.at).FirstOrDefault() ?? door + h.front * 2f;
                    p.Stand(p.By(goose, 1.2f, k), goose, PersonPose.Stand, -1);
                }
                else
                {
                    var toy = laid.odd != null && laid.odd.place != HomesPlace.Height ? laid.oddAt : laid.middle;
                    p.Stand(p.By(toy, 2.4f, k + h.seed % 11), toy, (k + h.seed) % 2 == 0 ? PersonPose.Play : PersonPose.Squat, -1);
                }
            }
            for (int k = 0; k < h.lot.grown; k++)
            {
                if (sail && !met)
                {
                    met = true;
                    p.Stand(p.By(shoreEnd + (lane - shoreEnd).normalized * 2.4f, 0f, 3), laid.landing + laid.seaward * 60f, PersonPose.Wave, 0);
                    continue;
                }
                if (hour >= 17f && HomesHands.U(h.seed, k, 9963) < 0.72f && laid.home.kind != HomesKind.Farmstead)
                {
                    if (HomesHands.U(h.seed, k, 9965) < 0.55f) Sit(h, 0);
                    else
                    {
                        var fire = Spots(laid, "the common fire").Select(s => s.at).DefaultIfEmpty(laid.middle).First();
                        p.Stand(p.By(fire, 2.2f, h.seed % 9 + k), fire, PersonPose.Stand, 0);
                    }
                    continue;
                }
                if (post < posts.Count)
                {
                    var (at, off, pose) = posts[post++];
                    p.Stand(p.By(at, off, k + h.seed % 5, 0.35f), at, pose, 0);
                    continue;
                }
                p.Stand(p.By(door + h.front * 1.5f, 0f, k), door + h.front * 12f, k == 0 ? PersonPose.Stand : PersonPose.Work, 0);
            }
        }
        return p.all;
    }

    static List<(Vector2 at, float off, PersonPose pose)> Posts(HomesLaid laid, float hour)
    {
        var l = new List<(Vector2 at, float off, PersonPose pose)>();
        void Add(string what, float off, PersonPose pose, int most = 1)
        {
            foreach (var s in Spots(laid, what).Take(most)) l.Add((s.at, s.reach + off, pose));
        }
        if (hour < 8f)
        {
            Add("the well", 0.35f, PersonPose.Work);
            Add("the well", 2.6f, PersonPose.Carry);
            Add("a peat stack", 0.35f, PersonPose.Squat, 2);
            Add("a boat", 0.2f, PersonPose.Work, 2);
        }
        else if (hour >= 17f)
        {
            Add("the stall", 0.4f, PersonPose.Work);
            Add("a boat", 0.2f, PersonPose.Work);
            Add("the well", 1.8f, PersonPose.Carry);
            return l;
        }
        Add("the stall", 0.4f, PersonPose.Give);
        Add("the fold", 0.35f, PersonPose.Work);
        Add("the hives", 0.6f, PersonPose.Work);
        foreach (var b in laid.beds.Take(2)) l.Add((b.Spot(b.wide * 0.18f, b.deep * 0.5f + 0.2f), 0.5f, PersonPose.Work));
        Add("a fish rack", 0.15f, PersonPose.Reach, 2);
        Add("a boat", 0.15f, PersonPose.Work, 2);
        Add("nets", 0.35f, PersonPose.Squat, 2);
        Add("the well", 0.4f, PersonPose.Work);
        Add("hides", 0.4f, PersonPose.Work);
        Add("a boat being made", 0.4f, PersonPose.Work);
        Add("a kelp rack", 0.2f, PersonPose.Reach, 2);
        Add("the well", 3.4f, PersonPose.Carry);
        Add("a drying line", 0.2f, PersonPose.Reach, 3);
        Add("a peat stack", 0.4f, PersonPose.Squat, 3);
        return l;
    }
}
