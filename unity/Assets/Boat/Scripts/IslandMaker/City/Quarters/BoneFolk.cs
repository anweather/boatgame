using System.Collections.Generic;
using UnityEngine;

// The bone town's people as the study's pictures show them, stand-ins and no game code's: where each stands, which way they look and what they do (BoneFolk.All), and the figure itself in hides and a hood, soft, a grown one or a child, standing, walking, carrying, sitting, bent to work or at play.
public enum BonePose { Stand, Walk, Carry, Sit, Work, Play }

public readonly struct BonePerson
{
    public readonly Vector2 at;
    public readonly float turn, level;
    public readonly BonePose pose;
    public readonly bool child;
    public readonly int number;

    public BonePerson(float x, float z, float turn, BonePose pose, int number, bool child = false, float level = float.NaN)
    {
        at = new Vector2(x, z);
        this.turn = turn;
        this.pose = pose;
        this.number = number;
        this.child = child;
        this.level = level;
    }
}

public static class BoneFolk
{
    static float U(int n, int salt) => BoneSkin.U(n, salt, 9301);

    static IEnumerable<BonePerson> Along(string name, params (float at, float side, bool up, BonePose pose, bool child)[] people)
    {
        var way = BoneLandingWays.Of(name);
        int n = name.Length * 31;
        foreach (var (at, side, up, pose, child) in people)
        {
            var p = way.At(at, out var along, out _);
            var q = p + new Vector2(along.y, -along.x) * (side * way.half);
            yield return new BonePerson(q.x, q.y, Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg + (up ? 0f : 180f), pose, n++, child);
        }
    }

    static readonly System.Lazy<BonePerson[]> all = new(() =>
    {
        const BonePose S = BonePose.Stand, W = BonePose.Walk, C = BonePose.Carry, T = BonePose.Sit, K = BonePose.Work, P = BonePose.Play;
        var l = new List<BonePerson>();
        l.AddRange(Along(BoneLandingWays.Spine, (9f, 0.4f, true, W, false), (22f, -0.5f, false, C, false), (31f, 0.35f, true, W, false), (32.2f, 0.7f, true, W, true), (44f, -0.4f, false, W, false), (55f, 0.3f, true, C, false), (56.5f, -0.6f, true, S, false), (70f, 0.5f, false, W, false), (81f, -0.2f, true, W, false)));
        l.AddRange(Along(BoneLandingWays.Comb, (21f, 0.3f, true, W, false), (33f, -0.3f, false, C, false), (41f, 0.3f, true, W, false), (42f, -0.5f, true, W, true), (58f, 0.4f, false, W, false)));
        l.AddRange(Along(BoneLandingWays.Newa, (24f, 0.4f, true, C, false), (38f, -0.4f, false, W, false), (52f, 0.2f, true, W, false), (70f, 0.3f, false, W, false)));
        l.AddRange(Along(BoneLandingWays.Well, (9f, 0.3f, true, W, false), (24f, -0.4f, false, W, false)));
        l.AddRange(Along(BoneLandingWays.Stair, (12f, 0.4f, true, W, false), (23f, -0.4f, false, W, false), (31f, 0.2f, true, W, false)));
        l.AddRange(Along(BoneLandingWays.Pos, (20f, 0.3f, false, C, false), (52f, -0.3f, true, W, false)));
        l.AddRange(Along(BoneLandingWays.Strand, (24f, 0.3f, true, C, false), (47f, -0.4f, false, W, false)));
        l.AddRange(Along(BoneLandingWays.Needle, (16f, 0.1f, true, W, false)));
        l.AddRange(Along(BoneLandingWays.Road, (14f, 0.3f, true, W, false)));
        l.AddRange(new BonePerson[]
        {
            new(266.4f, 187.6f, 160f, S, 201), new(270.6f, 187.8f, 190f, S, 202), new(269.6f, 188f, 150f, S, 203, true), new(275.6f, 187.8f, 185f, S, 204), new(262.4f, 193.8f, 80f, S, 205), new(266.6f, 196.6f, 40f, W, 206), new(277.4f, 197.2f, 20f, S, 207), new(281.4f, 190.8f, 100f, S, 208), new(273.6f, 196.4f, 230f, K, 209),
            new(224f, 278.6f, 10f, K, 210), new(236f, 280.6f, 0f, S, 211), new(214f, 279f, 90f, C, 212), new(247.6f, 279.6f, 250f, W, 213), new(231.4f, 277f, 180f, S, 214), new(232.6f, 276.4f, 260f, S, 215),
            new(170.6f, 285f, 90f, K, 216, false, 1.95f), new(169.2f, 290f, 0f, S, 217, false, 1.95f), new(151.6f, 276.2f, 0f, K, 218), new(147.6f, 275.4f, 40f, K, 219), new(180.4f, 268f, 200f, C, 220),
            new(199.6f, 224.6f, 40f, P, 221, true), new(194.6f, 223.4f, 200f, P, 222, true), new(197.6f, 218.4f, 120f, P, 223, true), new(200.8f, 218f, 300f, P, 224, true), new(203f, 223f, 260f, S, 225),
            new(222.4f, 171.4f, 280f, K, 226), new(218.6f, 173.4f, 120f, S, 227), new(224.4f, 173.4f, 230f, S, 228),
            new(216f, 116f, 150f, W, 229), new(209f, 109f, 90f, S, 230), new(206.6f, 113.6f, 60f, W, 231), new(253f, 126.4f, 0f, S, 232), new(327f, 244f, 0f, P, 233, true), new(324f, 248f, 120f, P, 234, true),
        });
        int beds = 0;
        foreach (var g in BoneLanding.Gardens)
        {
            int k = beds++;
            float turn = g.turn * Mathf.Deg2Rad, off = g.wide * (k % 2 == 0 ? 0.22f : -0.28f), row = -g.deep * 0.5f + 1.25f;
            l.Add(new BonePerson(g.x + Mathf.Cos(turn) * off + Mathf.Sin(turn) * row, g.z - Mathf.Sin(turn) * off + Mathf.Cos(turn) * row, g.turn + 40f * k, k % 3 == 2 ? C : K, 270 + k, k == 4));
        }
        l.AddRange(new BonePerson[] { new(217f, 113f, 130f, W, 280), new(218.1f, 113.9f, 132f, W, 281, true), new(220.6f, 111.4f, 120f, W, 282), new(224f, 116.6f, 230f, S, 283), new(222.9f, 115.8f, 60f, S, 284), new(214.6f, 107.4f, 40f, C, 285) });
        foreach (var (x, z) in BoneTownWorks.YardFires)
            l.AddRange(new BonePerson[] { new(x - 0.2f, z + 1.15f, 175f, K, 240 + (int)x), new(x + 1.25f, z - 0.3f, 285f, S, 241 + (int)x, true), new(x + 1.9f, z + 1.6f, 200f, P, 242 + (int)x, true) });
        l.AddRange(new BonePerson[] { new(165.6f, 252.6f, 195f, W, 258), new(166.6f, 253.6f, 200f, W, 259, true), new(164f, 247.4f, 20f, C, 260), new(233.2f, 274f, 160f, K, 261), new(223.4f, 272f, 230f, S, 262), new(183.2f, 271.6f, 270f, C, 263), new(174f, 270.2f, 95f, W, 264), new(261.6f, 189f, 30f, K, 250), new(265.8f, 198.4f, 190f, K, 251), new(275.4f, 198.9f, 200f, S, 252), new(274.6f, 188.9f, 10f, S, 253), new(261.4f, 194.4f, 92f, K, 254), new(265.2f, 195.4f, 10f, S, 255), new(264.4f, 191.6f, 220f, S, 256) });
        var hall = BoneLanding.Houses[System.Array.FindIndex(BoneLanding.Houses, h => h.kit == BoneLandingKit.RibHall)];
        float floor = BoneLandingWays.HallFloor.height;
        for (int i = 0; i < 26; i++)
        {
            if (U(i, 5) < 0.3f) continue;
            int side = i % 2 == 0 ? 1 : -1, row = i / 2 % 7;
            float x = side * (i < 14 ? 3.75f : 6.45f), z = 14.5f + 5.6f * row + (i < 14 ? 0f : 0.5f) + 1.2f * (U(i, 7) - 0.5f);
            var p = hall.at + hall.Across * x + hall.Front * (hall.deep * 0.5f - z);
            l.Add(new BonePerson(p.x, p.y, FishingQuarter.Bearing(-hall.Across * side), T, 300 + i, U(i, 9) < 0.14f, floor + 0.05f));
        }
        var ear = hall.at + hall.Front * (hall.deep * 0.5f - (BoneGreat.HallFirst + BoneGreat.HallStep * (BoneGreat.Pairs - 1) - 1.5f + 0.72f));
        l.Add(new BonePerson(ear.x, ear.y, hall.bearing, T, 340, false, floor + 0.05f));
        var skull = BoneLanding.Houses[System.Array.FindIndex(BoneLanding.Houses, h => h.kit == BoneLandingKit.Skull)];
        foreach (var (x, z, turn, up) in new[] { (-3.6f, 17f, -40f, BoneGreat.Gallery), (3.9f, 17.2f, 30f, BoneGreat.Gallery), (1.6f, 20.8f, 180f, 0f) })
        {
            var p = skull.at + skull.Across * x + skull.Front * (skull.deep * 0.5f - z + BoneGreat.Beak);
            l.Add(new BonePerson(p.x, p.y, skull.bearing + turn, S, 350 + (int)z, false, BoneLandingWays.SkullFloorAt + up));
        }
        return l.ToArray();
    });

    public static BonePerson[] All => all.Value;

    static readonly string[] coats = { CityLooks.Hide, CityLooks.DarkHide, CityLooks.PaleHide, CityLooks.OldOchre, CityLooks.Woad, CityLooks.Hide, CityLooks.Ochre }, furs = { CityLooks.Fur, CityLooks.PaleHide, CityLooks.Linen }, skins = { CityLooks.Cob, CityLooks.Smoked, CityLooks.OchreBoard };

    public static KitRecipe Drawn(BonePerson f)
    {
        var r = BoneParts.Piece(BoneTownWorks.People, f.number);
        r.nearOnly = true;
        var g = new Grown(r);
        int n = f.number;
        float s = f.child ? 0.6f + 0.14f * U(n, 1) : 0.95f + 0.09f * U(n, 1), wide = s * (f.child ? 1.12f : 1f + 0.16f * U(n, 2)), head = f.child ? 0.135f : 0.118f;
        string coat = coats[(int)(U(n, 4) * 6.99f)], fur = furs[(int)(U(n, 5) * 2.99f)], skin = skins[(int)(U(n, 6) * 2.99f)], leg = CityLooks.DarkHide;
        bool sits = f.pose == BonePose.Sit, bent = f.pose == BonePose.Work;
        float hip = sits ? 0.5f : 0.84f * s, lean = bent ? 0.32f * s : f.pose == BonePose.Walk ? 0.05f * s : 0.01f, tall = hip + (bent ? 0.5f : 0.56f) * s, stride = f.pose switch { BonePose.Walk => 0.24f * s, BonePose.Carry => 0.16f * s, BonePose.Play => 0.2f * s, _ => 0.03f };
        Vector3 hips = new(0f, hip, 0f), chest = new(0f, tall, lean);
        foreach (float side in new[] { -1f, 1f })
        {
            float x = side * 0.095f * wide, ahead = side * stride;
            var knee = sits ? new Vector3(x * 1.2f, hip + 0.02f, 0.4f * s) : new Vector3(x, hip * 0.52f, ahead * 0.65f + 0.05f * s);
            var foot = sits ? new Vector3(x * 1.2f, 0.08f, 0.44f * s) : new Vector3(x, 0.06f * s + (ahead < 0f ? 0.05f * s : 0f), ahead);
            g.Tube(new[] { hips + new Vector3(x, 0f, 0f), knee, foot }, t => (0.095f - 0.025f * t) * wide, 7, (_, _) => leg);
            g.Tube(new[] { foot - new Vector3(0f, 0.005f, 0.07f * s), foot + new Vector3(0f, -0.01f, 0.15f * s) }, _ => 0.06f * s, 6, (_, _) => CityLooks.Fur);
        }
        float hem = sits ? hip - 0.06f * s : hip - 0.3f * s;
        g.Tube(new[] { new Vector3(0f, hem, sits ? 0.12f * s : 0f), new Vector3(0f, hem + 0.07f * s, sits ? 0.1f * s : 0f), hips + Vector3.up * 0.05f * s, Vector3.Lerp(hips, chest, 0.7f), chest, chest + new Vector3(0f, 0.08f * s, 0.01f) }, t => (t < 0.3f ? Mathf.Lerp(0.24f, 0.185f, t / 0.3f) : t > 0.9f ? 0.1f : 0.19f) * wide, 11, (_, j) => j == 1 ? fur : coat, (a, _) => 1f - 0.2f * Mathf.Abs(Mathf.Sin(a)));
        var skull = chest + new Vector3(0f, 0.22f * s, 0.03f * s + (bent ? 0.06f * s : 0f));
        void Ball(Vector3 at, float size, string look, float deep = 1f) => g.Sheet(9, 6, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 9f, u = Mathf.PI * (j / 6f - 0.5f);
            return at + new Vector3(Mathf.Cos(a) * Mathf.Cos(u), Mathf.Sin(u) * 1.1f, Mathf.Sin(a) * Mathf.Cos(u) * deep) * size;
        }, (_, _) => look, true);
        Ball(skull + new Vector3(0f, 0f, 0.03f), head * 0.95f, skin);
        bool hooded = f.pose != BonePose.Carry && U(n, 8) < 0.7f;
        Ball(skull + new Vector3(0f, 0.03f, -0.035f), head * (hooded ? 1.24f : 1.08f), hooded ? coat : U(n, 9) < 0.3f ? CityLooks.BoneGrey : CityLooks.Soot);
        if (hooded) g.Tube(Ring(skull + new Vector3(0f, 0.02f, 0.055f), head * 1.02f), _ => 0.035f * s, 5, (_, _) => fur, null, false);
        foreach (float side in new[] { -1f, 1f })
        {
            var shoulder = chest + new Vector3(side * 0.17f * wide, -0.01f, 0f);
            var hand = f.pose switch
            {
                BonePose.Carry => chest + new Vector3(side * 0.16f * s, -0.16f * s, 0.32f * s),
                BonePose.Work => chest + new Vector3(side * 0.12f * s, -0.4f * s, 0.34f * s),
                BonePose.Sit => new Vector3(side * 0.12f * s, hip + 0.14f * s, 0.3f * s),
                BonePose.Play => shoulder + new Vector3(side * 0.34f * s, 0.26f * s, 0.05f),
                BonePose.Walk => shoulder + new Vector3(side * 0.05f, -0.46f * s, -side * 0.18f * s),
                _ => U(n, 12) < 0.45f && side > 0f ? chest + new Vector3(0.2f * s, -0.1f * s, 0.32f * s) : shoulder + new Vector3(side * 0.06f, -0.48f * s, 0.04f),
            };
            var elbow = Vector3.Lerp(shoulder, hand, 0.5f) + new Vector3(side * 0.08f * s, -0.02f, -0.06f * s);
            g.Tube(new[] { shoulder, elbow, hand }, t => (0.075f - 0.012f * t) * wide, 7, (_, j) => j >= 3 ? fur : coat);
            Ball(hand, 0.05f * s, CityLooks.DarkHide);
        }
        if (f.pose == BonePose.Carry)
        {
            if (n % 2 == 0) BoneParts.Basket(r, chest + new Vector3(0f, -0.28f * s, 0.36f * s), 0.42f, 0.28f, n, BoneParts.SplitFish);
            else BoneSkin.Drum(r, chest + new Vector3(0f, -0.3f * s, 0.36f * s), 0.36f, 0.34f, n, CityLooks.BoneHoney, false, 1.05f);
        }
        return r;
    }

    static List<Vector3> Ring(Vector3 at, float reach)
    {
        var l = new List<Vector3>();
        for (int k = 0; k <= 9; k++) l.Add(at + new Vector3(Mathf.Cos(0.698f * k) * reach, Mathf.Sin(0.698f * k) * reach * 1.12f, 0f));
        return l;
    }
}
