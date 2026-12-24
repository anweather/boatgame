using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of a farmstead, a hamlet or a small village by the clock (HomesFolk.At: the hour of the day, and whether a sail is coming in): at dawn at the well, the peat and the geese; by day at the boats, the racks, the beds, the stall and their own trade, the children where the odd thing is, the old on a bench; in the evening round the common fire or at the door; after nine indoors. When a sail comes in the children run down to the landing and one who is grown goes after them and lifts a hand. After noon each takes up another of the works (Turned). Rows says of each who they are, whose home is theirs and what they are at, for whoever makes their day of it (City/Game/HomesAlive). Each stands on free ground, near what they are at.
public readonly struct HomesOne
{
    public readonly int who, age;
    public readonly HomesHouse home;
    public readonly PlacePerson at;
    public readonly string what;
    public readonly Vector2 faces;

    public HomesOne(int who, int age, HomesHouse home, PlacePerson at, string what, Vector2 faces)
    {
        this.who = who;
        this.age = age;
        this.home = home;
        this.at = at;
        this.what = what;
        this.faces = faces;
    }
}

public static class HomesFolk
{
    public const string Bench = "a bench", Door = "the door", Landing = "the landing", Fire = "the common fire", Goose = "a goose", Play = "the play", Bed = "a bed";

    public const float Dawn = 6.5f, Noon = 12.5f, Dusk = 19f, Abed = 21f, Turned = 13f;

    sealed class Placing
    {
        public HomesLaid laid;
        public HomesHouse home;
        public readonly List<HomesOne> all = new();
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

        public void Stand(Vector2? where, Vector2 faces, PlacePose pose, int age, string what, float up = float.NaN)
        {
            number++;
            if (where is not { } p) return;
            held.Add(p);
            int n = laid.home.Seed * 13 + number * 7;
            float tall = age < 0 ? 0.95f + 0.32f * HomesHands.U(n, 1, 9961) : 1.58f + 0.2f * HomesHands.U(n, 2, 9961);
            var cloth = KitMesh.ColourOf(laid.hand.Cloths[HomesHands.Pick(n, 3, 9961, laid.hand.Cloths.Length)]);
            all.Add(new HomesOne(number - 1, age, home, new PlacePerson(new Vector3(p.x, float.IsNaN(up) ? Up(p) : up, p.y), HomesLaying.Heading(faces - p), pose, n, tall, cloth, age > 0, laid.hand.Dress), what, faces));
        }
    }

    static IEnumerable<(Vector2 at, float reach, string what, float turn)> Spots(HomesLaid laid, params string[] whats) => laid.spots.Where(s => whats.Contains(s.what));

    public static IEnumerable<PlacePerson> At(HomesLaid laid, float hour, bool sail) => Rows(laid, hour, sail).Select(r => r.at);

    public static IReadOnlyList<HomesOne> Rows(HomesLaid laid, float hour, bool sail)
    {
        laid.Plan();
        if (hour >= Abed || hour < 5f) return Array.Empty<HomesOne>();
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
                p.Stand(at, at - IslandShape.Compass(b.turn), age > 0 && hour < 17f ? PlacePose.Mend : PlacePose.Sit, age, Bench, laid.level(b.at) + 0.5f);
                return;
            }
            var door = own.Door(laid.hand);
            p.Stand(p.By(door + own.front * 0.9f + own.Across * 1.1f, 0f, age), door + own.front * 9f, PlacePose.Stand, age, Door);
        }
        var posts = Posts(laid, hour);
        int turned = hour is >= Turned and < 17f && posts.Count > 1 ? posts.Count / 2 : 0, post = 0, run = 0, most = laid.home.kind == HomesKind.Farmstead ? 2 : laid.home.kind == HomesKind.Hamlet ? 3 : 5;
        bool met = false;
        var shoreEnd = laid.landing - laid.seaward * 2.6f;
        var lane = laid.byTheShore ? laid.middle : laid.landing - laid.seaward * 20f;
        foreach (var h in homes)
        {
            var door = h.Door(laid.hand);
            p.home = h;
            for (int k = 0; k < h.lot.old; k++) Sit(h, 1);
            for (int k = 0; k < h.lot.children; k++)
            {
                if (sail && run < most)
                {
                    float s = run == 0 ? 0.03f : 0.12f * run + 0.05f;
                    var at = Vector2.Lerp(shoreEnd, lane, s) + new Vector2(-laid.seaward.y, laid.seaward.x) * (run % 2 == 0 ? 0.7f : -0.8f);
                    p.Stand(p.By(at, 0f, run), laid.landing + laid.seaward * 60f, run++ % 3 == 1 ? PlacePose.Wave : PlacePose.Run, -1, Landing);
                    continue;
                }
                if (hour >= 17f)
                {
                    var fire = Spots(laid, "the common fire").Select(s => (Vector2?)s.at).FirstOrDefault() ?? door + h.front * 3f;
                    p.Stand(p.By(fire, 1.9f, k + h.seed % 7), fire, PlacePose.Floor, -1, Fire);
                }
                else if (hour < 8f)
                {
                    var goose = Spots(laid, "a goose").Select(s => (Vector2?)s.at).FirstOrDefault() ?? door + h.front * 2f;
                    p.Stand(p.By(goose, 1.2f, k), goose, PlacePose.Stand, -1, Goose);
                }
                else
                {
                    var toy = laid.odd != null && laid.odd.place != HomesPlace.Height ? laid.oddAt : laid.middle;
                    p.Stand(p.By(toy, 2.4f, k + h.seed % 11), toy, (k + h.seed) % 2 == 0 ? PlacePose.Play : PlacePose.Squat, -1, Play);
                }
            }
            for (int k = 0; k < h.lot.grown; k++)
            {
                if (sail && !met)
                {
                    met = true;
                    p.Stand(p.By(shoreEnd + (lane - shoreEnd).normalized * 2.4f, 0f, 3), laid.landing + laid.seaward * 60f, PlacePose.Wave, 0, Landing);
                    continue;
                }
                if (hour >= 17f && HomesHands.U(h.seed, k, 9963) < 0.72f && laid.home.kind != HomesKind.Farmstead)
                {
                    if (HomesHands.U(h.seed, k, 9965) < 0.55f) Sit(h, 0);
                    else
                    {
                        var fire = Spots(laid, "the common fire").Select(s => s.at).DefaultIfEmpty(laid.middle).First();
                        p.Stand(p.By(fire, 2.2f, h.seed % 9 + k), fire, PlacePose.Stand, 0, Fire);
                    }
                    continue;
                }
                if (post < posts.Count)
                {
                    var (at, off, pose, what) = posts[(post++ + turned) % posts.Count];
                    p.Stand(p.By(at, off, k + h.seed % 5, 0.35f), at, pose, 0, what);
                    continue;
                }
                p.Stand(p.By(door + h.front * 1.5f, 0f, k), door + h.front * 12f, k == 0 ? PlacePose.Stand : PlacePose.Work, 0, Door);
            }
        }
        return p.all;
    }

    static List<(Vector2 at, float off, PlacePose pose, string what)> Posts(HomesLaid laid, float hour)
    {
        var l = new List<(Vector2 at, float off, PlacePose pose, string what)>();
        void Add(string what, float off, PlacePose pose, int most = 1)
        {
            foreach (var s in Spots(laid, what).Take(most)) l.Add((s.at, s.reach + off, pose, what));
        }
        if (hour < 8f)
        {
            Add("the well", 0.35f, PlacePose.Work);
            Add("the well", 2.6f, PlacePose.Carry);
            Add("a peat stack", 0.35f, PlacePose.Squat, 2);
            Add("a boat", 0.2f, PlacePose.Work, 2);
        }
        else if (hour >= 17f)
        {
            Add("the stall", 0.4f, PlacePose.Work);
            Add("a boat", 0.2f, PlacePose.Work);
            Add("the well", 1.8f, PlacePose.Carry);
            return l;
        }
        Add("the stall", 0.4f, PlacePose.Give);
        Add("the fold", 0.35f, PlacePose.Work);
        Add("the hives", 0.6f, PlacePose.Work);
        foreach (var b in laid.beds.Take(2)) l.Add((b.Spot(b.wide * 0.18f, b.deep * 0.5f + 0.2f), 0.5f, PlacePose.Work, Bed));
        Add("a fish rack", 0.15f, PlacePose.Reach, 2);
        Add("a boat", 0.15f, PlacePose.Work, 2);
        Add("nets", 0.35f, PlacePose.Squat, 2);
        Add("the well", 0.4f, PlacePose.Work);
        Add("hides", 0.4f, PlacePose.Work);
        Add("a boat being made", 0.4f, PlacePose.Work);
        Add("a kelp rack", 0.2f, PlacePose.Reach, 2);
        Add("the well", 3.4f, PlacePose.Carry);
        Add("a drying line", 0.2f, PlacePose.Reach, 3);
        Add("a peat stack", 0.4f, PlacePose.Squat, 3);
        return l;
    }
}
