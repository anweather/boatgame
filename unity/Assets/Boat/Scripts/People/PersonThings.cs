using System.Collections.Generic;
using UnityEngine;

// The small things a villager has in the hands, on the head or over the knees (a cup, a basket, a net, a jar, a broom), each a few flat faces in plain colours made once, and where each goes on a body: in the fist that holds it, between the two hands, on the crown, over the lap. A child's is smaller.
public sealed class HeldShape
{
    public readonly List<Vector3> points = new(), normals = new();
    public readonly List<Color32> colours = new();

    public int Triangles => points.Count / 3;

    public void Face(Vector3 a, Vector3 b, Vector3 c, Color32 colour)
    {
        var n = Vector3.Cross(b - a, c - a).normalized;
        foreach (var p in new[] { a, b, c })
        {
            points.Add(p);
            normals.Add(n);
            colours.Add(colour);
        }
    }

    public void Smooth(Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Color32 colour)
    {
        points.AddRange(new[] { a, b, c });
        normals.AddRange(new[] { na, nb, nc });
        colours.AddRange(new[] { colour, colour, colour });
    }

    public HeldShape Tube(Vector3 a, Vector3 b, float ra, float rb, int sides, Color32 colour, bool capA = true, bool capB = true, bool inside = false)
    {
        var way = (b - a).normalized;
        var x = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
        var y = Vector3.Cross(way, x);
        Vector3 On(Vector3 c, float r, int i)
        {
            float w = 2f * Mathf.PI * i / sides;
            return c + (x * Mathf.Cos(w) + y * Mathf.Sin(w)) * r;
        }
        for (int i = 0; i < sides; i++)
        {
            Vector3 a0 = On(a, ra, i), a1 = On(a, ra, i + 1), b0 = On(b, rb, i), b1 = On(b, rb, i + 1);
            if (inside)
            {
                Face(a0, b0, b1, colour);
                Face(a0, b1, a1, colour);
                continue;
            }
            Face(a0, b1, b0, colour);
            Face(a0, a1, b1, colour);
            if (capA) Face(a, a1, a0, colour);
            if (capB) Face(b, b0, b1, colour);
        }
        return this;
    }

    public HeldShape Bowl(Vector3 foot, float low, float high, float tall, int sides, Color32 outer, Color32 inner, Color32 fill, float full = 0.7f)
    {
        Tube(foot, foot + Vector3.up * tall, low, high, sides, outer, true, false);
        Tube(foot + Vector3.up * tall, foot + Vector3.up * tall * full, high, Mathf.Lerp(low, high, full) * 0.94f, sides, inner, false, false, true);
        return Tube(foot + Vector3.up * tall * (full - 0.01f), foot + Vector3.up * tall * full, Mathf.Lerp(low, high, full) * 0.93f, Mathf.Lerp(low, high, full) * 0.93f, sides, fill, false, true);
    }

    public HeldShape Ball(Vector3 at, Vector3 size, Color32 colour, int sides = 7)
    {
        int rows = 4;
        Vector3 On(int i, int j)
        {
            float w = 2f * Mathf.PI * i / sides, u = Mathf.PI * j / rows - Mathf.PI * 0.5f;
            return at + new Vector3(Mathf.Cos(w) * Mathf.Cos(u) * size.x, Mathf.Sin(u) * size.y, Mathf.Sin(w) * Mathf.Cos(u) * size.z);
        }
        for (int j = 0; j < rows; j++)
            for (int i = 0; i < sides; i++)
            {
                if (j > 0) Face(On(i, j), On(i + 1, j + 1), On(i + 1, j), colour);
                if (j < rows - 1) Face(On(i, j), On(i, j + 1), On(i + 1, j + 1), colour);
            }
        return this;
    }
}

public static class PersonThings
{
    internal static readonly Color32 wood = new(133, 97, 66, 255), pale = new(184, 148, 102, 255), dark = new(92, 66, 46, 255), straw = new(196, 160, 92, 255), leaf = new(120, 140, 66, 255), hemp = new(178, 153, 107, 255), clay = new(168, 100, 66, 255), water = new(96, 142, 150, 255), fish = new(164, 172, 170, 255), iron = new(84, 86, 88, 255), food = new(214, 184, 120, 255), shell = new(226, 216, 196, 255), fruit = new(206, 128, 44, 255), ember = new(226, 92, 34, 255), sail = new(206, 188, 150, 255), glow = new(255, 196, 96, 255), flame = new(255, 226, 150, 255);

    public static readonly Color32[] Colours = { wood, pale, dark, straw, leaf, hemp, clay, water, fish, iron, food, shell, fruit, ember, sail, flame };

    static readonly Dictionary<PersonThing, HeldShape> made = new();

    public static HeldShape Of(PersonThing t)
    {
        lock (made)
        {
            if (!made.TryGetValue(t, out var s)) made[t] = s = Make(t);
            return s;
        }
    }

    public static HeldShape StoolOf(float high) => new HeldShape().Tube(Vector3.up * (high - 0.05f), Vector3.up * high, 0.17f, 0.165f, 9, wood).Tube(new Vector3(-0.08f, 0f, -0.08f), new Vector3(-0.06f, high - 0.05f, -0.06f), 0.022f, 0.022f, 5, dark).Tube(new Vector3(0.08f, 0f, -0.08f), new Vector3(0.06f, high - 0.05f, -0.06f), 0.022f, 0.022f, 5, dark).Tube(new Vector3(0f, 0f, 0.1f), new Vector3(0f, high - 0.05f, 0.08f), 0.022f, 0.022f, 5, dark);

    static HeldShape Make(PersonThing t)
    {
        var s = new HeldShape();
        Vector3 up = Vector3.up, right = Vector3.right, ahead = Vector3.forward;
        switch (t)
        {
            case PersonThing.Lamp:
                s.Tube(up * -0.02f, up * -0.13f, 0.004f, 0.004f, 5, dark);
                s.Bowl(up * -0.3f, 0.05f, 0.062f, 0.13f, 8, glow, glow, glow, 0.95f);
                return s.Tube(up * -0.17f, up * -0.13f, 0.068f, 0.02f, 8, dark);
            case PersonThing.CanoePaddle: return PaddlingHands.Make(s, pale, wood);
            case >= PersonThing.Rake: return ThingsInTown.Make(s, t);
            case PersonThing.Spear or PersonThing.Bow or PersonThing.Kettle or PersonThing.Quiver: return ThingsAtArms.Make(s, t, pale, dark, fish, sail);
            case PersonThing.Blanket: return Blanket(s, onTheBack);
            case PersonThing.BlanketOnTheSide: return Blanket(s, onTheSide);
            case PersonThing.Cup: return s.Bowl(up * -0.06f, 0.038f, 0.048f, 0.135f, 8, straw, dark, water, 0.8f);
            case PersonThing.Plate: return s.Tube(up * 0.008f, up * 0.014f, 0.115f, 0.125f, 8, leaf).Ball(new Vector3(0.02f, 0.025f, 0f), new Vector3(0.05f, 0.022f, 0.035f), food).Ball(new Vector3(-0.045f, 0.022f, 0.025f), new Vector3(0.03f, 0.018f, 0.03f), shell);
            case PersonThing.Basket:
                s.Bowl(Vector3.zero, 0.075f, 0.115f, 0.1f, 11, straw, pale, dark, 0.25f);
                for (int i = 0; i < 11; i++)
                {
                    float w = 2f * Mathf.PI * (i + 0.5f) / 11f;
                    var o = new Vector3(Mathf.Cos(w), 0f, Mathf.Sin(w));
                    s.Tube(o * 0.112f + up * 0.095f, o * (0.15f + 0.02f * (i % 3)) + up * (0.17f + 0.018f * (i * 5 % 4)), 0.006f, 0.002f, 3, i % 2 == 0 ? straw : leaf);
                }
                return s;
            case PersonThing.Stick: return s.Tube(ahead * -0.1f, ahead * 0.36f, 0.015f, 0.011f, 6, pale);
            case PersonThing.Knife: return s.Tube(ahead * -0.045f, ahead * 0.05f, 0.012f, 0.012f, 6, dark).Tube(ahead * 0.05f, ahead * 0.14f, 0.011f, 0.002f, 4, shell);
            case PersonThing.Cord: return s.Tube(up * 0.05f, up * -0.15f, 0.007f, 0.005f, 5, hemp).Ball(up * -0.18f, new Vector3(0.05f, 0.03f, 0.05f), hemp);
            case PersonThing.Jar:
                s.Tube(Vector3.zero, up * 0.03f, 0.075f, 0.09f, 10, straw);
                s.Tube(up * 0.02f, up * 0.13f, 0.07f, 0.155f, 10, clay, true, false);
                s.Tube(up * 0.13f, up * 0.25f, 0.155f, 0.075f, 10, clay, false, false);
                return s.Bowl(up * 0.25f, 0.07f, 0.09f, 0.045f, 10, clay, dark, water, 0.6f);
            case PersonThing.Gourd: return s.Ball(Vector3.zero, new Vector3(0.095f, 0.09f, 0.095f), fruit, 9).Tube(up * 0.07f, up * 0.16f, 0.035f, 0.024f, 7, fruit);
            case PersonThing.Net: return s;
            case PersonThing.Needle: return s.Tube(ahead * -0.05f, ahead * 0.11f, 0.006f, 0.003f, 4, pale);
            case PersonThing.Spoon: return s.Tube(ahead * 0.16f, ahead * -0.5f, 0.013f, 0.013f, 6, pale).Ball(ahead * -0.53f, new Vector3(0.04f, 0.025f, 0.052f), pale);
            case PersonThing.Mallet: return s.Tube(ahead * -0.07f, ahead * 0.24f, 0.015f, 0.015f, 6, pale).Tube(ahead * 0.24f - right * 0.085f, ahead * 0.24f + right * 0.085f, 0.046f, 0.046f, 8, wood);
            case PersonThing.Broom:
                s.Tube(ahead * 0.12f, ahead * -1.16f, 0.015f, 0.015f, 6, pale);
                for (int i = 0; i < 7; i++) s.Tube(ahead * -1.1f, ahead * -1.38f + right * ((i - 3) * 0.032f), 0.017f, 0.011f, 4, straw);
                return s;
            case PersonThing.Bowl: return s.Bowl(up * -0.01f, 0.04f, 0.078f, 0.055f, 9, wood, dark, food, 0.75f);
            case PersonThing.SmallSpoon: return s.Tube(ahead * -0.05f, ahead * 0.13f, 0.006f, 0.006f, 5, pale).Ball(ahead * 0.145f, new Vector3(0.016f, 0.008f, 0.02f), pale);
            case PersonThing.Fish:
                s.Tube(ahead * -0.04f, ahead * 0.34f, 0.007f, 0.004f, 5, pale);
                s.Tube(ahead * 0.2f - up * 0.004f, ahead * 0.13f, 0.022f, 0.04f, 6, fish).Tube(ahead * 0.2f, ahead * 0.31f, 0.022f, 0.004f, 6, fish).Tube(ahead * 0.13f, ahead * 0.085f, 0.04f, 0.012f, 6, fish);
                return s;
            case PersonThing.FullBasket:
                s.Bowl(up * -0.13f, 0.11f, 0.165f, 0.2f, 11, straw, pale, dark, 0.8f);
                for (int i = 0; i < 9; i++)
                {
                    float w = i * 2.4f, r = 0.013f * i;
                    s.Ball(new Vector3(Mathf.Cos(w) * r, 0.055f, Mathf.Sin(w) * r), Vector3.one * 0.04f, i % 3 == 0 ? leaf : i % 3 == 1 ? fruit : food, 5);
                }
                return s;
            case PersonThing.Log: return s.Tube(ahead * -0.95f, ahead * 0.8f, 0.075f, 0.07f, 8, wood);
            case PersonThing.Toy: return s.Tube(ahead * -0.14f, ahead * -0.02f, 0.006f, 0.03f, 5, wood).Tube(ahead * -0.02f, ahead * 0.14f, 0.03f, 0.006f, 5, wood).Tube(Vector3.zero, up * 0.14f, 0.004f, 0.004f, 4, pale).Tube(up * 0.05f, up * 0.13f - ahead * 0.05f, 0.03f, 0.004f, 3, shell);
            case PersonThing.Scraper: return s.Tube(ahead * -0.05f, ahead * 0.13f, 0.015f, 0.015f, 6, pale).Tube(ahead * 0.13f, ahead * 0.17f, 0.045f, 0.05f, 4, iron);
            case PersonThing.Leaf: return s.Tube(right * -0.3f, right * 0.3f, 0.014f, 0.014f, 6, wood).Tube(up * -0.62f, Vector3.zero, 0.3f, 0.3f, 4, straw);
            case PersonThing.Nut: return s.Ball(Vector3.zero, new Vector3(0.06f, 0.055f, 0.06f), dark).Bowl(up * -0.13f, 0.08f, 0.13f, 0.07f, 9, wood, dark, shell, 0.6f);
            case PersonThing.FirePot:
                s.Bowl(up * -0.1f, 0.075f, 0.12f, 0.17f, 10, clay, dark, dark, 0.6f);
                for (int i = 0; i < 6; i++) s.Ball(new Vector3(0.055f * Mathf.Cos(i * 2.4f), 0.01f + 0.012f * (i % 2), 0.055f * Mathf.Sin(i * 2.4f)), Vector3.one * 0.03f, i % 3 == 0 ? dark : ember, 5);
                return s.Tube(up * 0.052f, up * 0.07f, 0.122f, 0.124f, 10, hemp, false, false);
            case PersonThing.CookPot:
                s.Bowl(new Vector3(0.26f, -0.34f, 0f), 0.11f, 0.17f, 0.2f, 11, iron, dark, dark, 0.2f);
                for (int i = 0; i < 2; i++) s.Tube(new Vector3(0.26f + (i == 0 ? -0.16f : 0.16f), -0.15f, 0f), new Vector3(i == 0 ? 0.02f : 0.5f, 0f, 0f), 0.009f, 0.009f, 5, hemp);
                return s.Tube(new Vector3(-0.05f, 0f, 0f), new Vector3(0.57f, 0f, 0f), 0.014f, 0.014f, 6, pale);
            case PersonThing.NetRoll:
                s.Tube(ahead * -0.5f, ahead * 0.5f, 0.1f, 0.12f, 8, hemp);
                for (int i = 0; i < 5; i++) s.Tube(ahead * (-0.42f + 0.2f * i), ahead * (-0.39f + 0.2f * i), 0.122f, 0.124f, 8, i % 2 == 0 ? dark : hemp);
                for (int i = 0; i < 6; i++) s.Ball(new Vector3(0.1f * Mathf.Cos(i * 2.1f), 0.1f * Mathf.Sin(i * 2.1f), -0.4f + 0.16f * i), Vector3.one * 0.035f, pale, 5);
                return s;
            case PersonThing.SailRoll:
                s.Tube(ahead * -0.95f, ahead * 0.85f, 0.11f, 0.13f, 9, sail);
                for (int i = 0; i < 6; i++) s.Tube(ahead * (-0.84f + 0.31f * i), ahead * (-0.81f + 0.31f * i), 0.135f, 0.137f, 9, hemp);
                return s;
            case PersonThing.Chest:
                foreach (float x in new[] { -1f, 1f })
                    foreach (float z in new[] { -1f, 1f }) s.Tube(new Vector3(x * 0.25f, -0.15f, z * 0.15f), new Vector3(x * 0.25f, 0.13f, z * 0.15f), 0.02f, 0.02f, 4, dark);
                for (int i = 0; i < 3; i++) s.Tube(new Vector3(-0.25f, -0.09f + 0.09f * i, 0f), new Vector3(0.25f, -0.09f + 0.09f * i, 0f), 0.19f, 0.19f, 4, i == 1 ? pale : wood);
                return s;
            case PersonThing.Comb:
                s.Tube(right * -0.26f, right * 0.26f, 0.018f, 0.018f, 6, wood).Tube(right * -0.26f + up * 0.12f, right * 0.26f + up * 0.12f, 0.014f, 0.014f, 6, wood);
                for (int i = 0; i < 15; i++) s.Tube(right * (-0.24f + 0.034f * i), right * (-0.24f + 0.034f * i) + up * 0.12f, 0.004f, 0.004f, 3, pale, false, false);
                return s;
            case PersonThing.BirdBasket:
                s.Bowl(up * -0.13f, 0.1f, 0.15f, 0.15f, 11, straw, pale, dark, 0.5f);
                for (int i = 0; i < 9; i++)
                {
                    float w = 2f * Mathf.PI * i / 9f;
                    var o = new Vector3(Mathf.Cos(w), 0f, Mathf.Sin(w));
                    s.Tube(o * 0.148f + up * 0.02f, o * 0.1f + up * 0.17f, 0.006f, 0.006f, 3, straw, false, false).Tube(o * 0.1f + up * 0.17f, up * 0.21f, 0.006f, 0.006f, 3, straw, false, false);
                }
                return s.Ball(up * 0.03f, new Vector3(0.055f, 0.05f, 0.085f), shell, 7).Ball(new Vector3(0f, 0.09f, 0.075f), Vector3.one * 0.032f, shell, 6).Tube(new Vector3(0f, 0.088f, 0.1f), new Vector3(0f, 0.082f, 0.125f), 0.008f, 0.001f, 4, fruit);
            case PersonThing.SailSpread:
            {
                const int across = 12, along = 8;
                Vector3 On(int i, int j)
                {
                    float u = i / (float)across - 0.5f, v = j / (float)along - 0.5f, edge = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) * 2f;
                    return new Vector3(u * (2.55f + 0.12f * Mathf.Sin(j * 1.9f)), edge > 0.98f ? 0f : 0.022f + 0.02f * Mathf.Sin(i * 1.7f + j * 0.9f) * Mathf.Cos(j * 1.3f), v * (1.62f + 0.1f * Mathf.Sin(i * 1.4f)));
                }
                for (int i = 0; i < across; i++)
                    for (int j = 0; j < along; j++)
                    {
                        var colour = i % 4 == 3 ? pale : sail;
                        s.Face(On(i, j), On(i, j + 1), On(i + 1, j + 1), colour);
                        s.Face(On(i, j), On(i + 1, j + 1), On(i + 1, j), colour);
                    }
                return s;
            }
            case PersonThing.Bundle:
                s.Ball(Vector3.zero, new Vector3(0.21f, 0.14f, 0.15f), straw, 9).Tube(new Vector3(0f, -0.142f, 0f), new Vector3(0f, 0.142f, 0f), 0.02f, 0.02f, 4, hemp);
                return s.Ball(up * 0.15f, new Vector3(0.045f, 0.035f, 0.045f), hemp, 6).Tube(new Vector3(-0.07f, 0f, 0f), new Vector3(-0.05f, 0f, 0f), 0.143f, 0.146f, 9, leaf, false, false);
            case PersonThing.MatRoll:
                s.Tube(right * -0.26f, right * 0.26f, 0.13f, 0.13f, 7, shell).Tube(right * -0.3f + up * 0.05f, right * 0.22f + up * 0.06f, 0.1f, 0.1f, 6, straw);
                return s.Tube(right * -0.1f, right * -0.07f, 0.14f, 0.14f, 7, hemp).Tube(right * 0.1f, right * 0.13f, 0.14f, 0.14f, 7, hemp);
            case PersonThing.Frond:
                s.Tube(up * -0.5f, up * 1.1f, 0.018f, 0.008f, 4, leaf);
                for (int i = 0; i < 12; i++)
                    foreach (float e in new[] { -1f, 1f })
                    {
                        Vector3 a = up * (-0.3f + 0.11f * i), b = a + up * 0.07f, tip = a + new Vector3(e * (0.34f - 0.012f * i), 0.18f, -0.06f);
                        s.Face(a, b, tip, leaf);
                        s.Face(a, tip, b, leaf);
                    }
                return s;
            case PersonThing.Lantern: return s.Tube(Vector3.zero, up * -0.16f, 0.004f, 0.004f, 3, hemp).Ball(up * -0.29f, new Vector3(0.12f, 0.13f, 0.12f), fruit, 9).Ball(up * -0.27f, new Vector3(0.125f, 0.05f, 0.125f), flame, 9);
            default: return s;
        }
    }

    public static Quaternion InFist(PersonPose p, int side)
    {
        int thumbward = 23 + side, outer = 35 + side;
        var hand = p.whole[PersonBones.Hand(side)];
        var along = hand * (p.frame.joints[thumbward] - p.frame.joints[outer]).normalized;
        var palm = hand * p.frame.faces[side];
        return Quaternion.LookRotation(Vector3.ProjectOnPlane(along, palm).normalized, palm);
    }

    public static Vector3 Palm(PersonPose p, int side, float round) => p.BarAt(side, round * p.frame.share);

    public static (Vector3 at, Quaternion turn) At(PersonThing t, PersonPose p, PersonAct a, bool other)
    {
        if (t == PersonThing.Broom && a.move == "Sweep") return ThingsInTown.Broom(p);
        if (a.hands == HandJob.Ladle) return HandsAtSupper.Ladle(p);
        float k = p.frame.share;
        var level = Quaternion.identity;
        if (a.hands == HandJob.Load || a.hands == HandJob.Jar && t == PersonThing.CookPot) return (p.MarkAt(BodyMark.Crown, 1) + (t == PersonThing.CookPot ? new Vector3(-0.26f, 0.35f, 0f) : new Vector3(0f, t is PersonThing.NetRoll or PersonThing.SailRoll ? 0.11f : t == PersonThing.Chest ? 0.17f : 0.13f, 0f)) * k, t is PersonThing.NetRoll or PersonThing.SailRoll ? PersonTurns.About(Vector3.up, 1.4f) : level);
        switch (t)
        {
            case PersonThing.CanoePaddle: return PaddlingHands.Held(p);
            case >= PersonThing.Rake: return ThingsInTown.At(t, p, a, other);
            case PersonThing.Spear or PersonThing.Bow or PersonThing.Kettle or PersonThing.Quiver: return ThingsAtArms.At(t, p);
            case PersonThing.Cup:
            {
                var palm = p.whole[PersonBones.Hand(1)] * p.frame.points[1];
                return (Palm(p, 1, 0.044f), Quaternion.FromToRotation(Vector3.ProjectOnPlane(palm, Vector3.right).normalized, Vector3.forward) is var tilt ? Quaternion.Inverse(tilt) : level);
            }
            case PersonThing.Bowl when a.hands is HandJob.BowlUp or HandJob.PassLeft or HandJob.PassRight: return ((p.PalmAt(0) + p.PalmAt(1)) * 0.5f - Vector3.up * 0.03f * k, level);
            case PersonThing.Lamp: return (Palm(p, 1, 0.012f), level);
            case PersonThing.Plate:
            case PersonThing.Bowl: return (p.PalmAt(0) + Vector3.up * 0.012f * k, level);
            case PersonThing.Basket: return (PersonHands.LapOf(p) + new Vector3(0f, 0.005f, 0.02f) * k, level);
            case PersonThing.Jar: return (p.MarkAt(BodyMark.Crown, 1) - Vector3.up * 0.008f, PersonTurns.Mix(level, p.whole[PersonBones.Head], 0.35f));
            case PersonThing.Gourd:
            case PersonThing.FullBasket:
            case PersonThing.MatRoll:
            case PersonThing.Nut: return ((p.PalmAt(0) + p.PalmAt(1)) * 0.5f, level);
            case PersonThing.FirePot:
            case PersonThing.BirdBasket:
            case PersonThing.Bundle:
            case PersonThing.Chest:
            case PersonThing.Comb: return ((p.PalmAt(0) + p.PalmAt(1)) * 0.5f, level);
            case PersonThing.CookPot: return (p.PalmAt(1), level);
            case PersonThing.Lantern: return (Palm(p, 1, 0.012f), level);
            case PersonThing.Frond:
            case PersonThing.Leaf: return ((Palm(p, 0, 0.014f) + Palm(p, 1, 0.014f)) * 0.5f, level);
            case PersonThing.Cord: return (Palm(p, 0, 0.006f), level);
            case PersonThing.Net: return (Vector3.zero, level);
            case PersonThing.NetRoll:
            case PersonThing.SailRoll:
            case PersonThing.Log: return (p.at[PersonBones.UpperArm(1)] + new Vector3(-0.03f, 0.115f, 0.02f) * k, PersonTurns.About(Vector3.right, -0.08f) * PersonTurns.About(Vector3.up, -0.05f));
            case PersonThing.Toy: return (p.PalmAt(1) + p.PalmFacing(1) * 0.03f * k, level);
            case PersonThing.SmallSpoon:
            case PersonThing.Scraper: return (Palm(p, 1, 0.012f), Quaternion.LookRotation(p.whole[PersonBones.Hand(1)] * p.frame.points[1], Vector3.up));
            case PersonThing.Fish when a.hands == HandJob.Hang: return (Palm(p, 1, 0.008f), Quaternion.LookRotation(Vector3.down, Vector3.forward));
            case PersonThing.Fish:
            case PersonThing.Stick when a.hands == HandJob.Dig: return (Palm(p, 1, 0.012f), Quaternion.LookRotation(new Vector3(-0.15f, t == PersonThing.Fish ? 0.12f : -0.75f, 1f), Vector3.up));
            default:
            {
                int side = other ? 0 : 1;
                return (Palm(p, side, 0.013f), InFist(p, side));
            }
        }
    }

    public static PersonThing BlanketOver(PersonAct a) => a.hands == HandJob.None ? PersonThing.Blanket : PersonThing.BlanketOnTheSide;

    public const float BlanketFrom = -0.36f;

    static readonly (float along, float left, float right, float[] high)[] onTheBack =
    {
        (-0.36f, -0.39f, 0.38f, new[] { 0.24f, 0.26f, 0.31f, 0.32f, 0.32f, 0.27f, 0.12f }),
        (-0.21f, -0.34f, 0.35f, new[] { 0.17f, 0.26f, 0.33f, 0.37f, 0.34f, 0.30f, 0.27f }),
        (-0.07f, -0.35f, 0.32f, new[] { 0.13f, 0.26f, 0.32f, 0.35f, 0.33f, 0.26f, 0.18f }),
        (0.08f, -0.35f, 0.33f, new[] { 0.16f, 0.27f, 0.34f, 0.37f, 0.30f, 0.30f, 0.16f }),
        (0.22f, -0.32f, 0.30f, new[] { 0.21f, 0.28f, 0.32f, 0.33f, 0.28f, 0.28f, 0.21f }),
        (0.37f, -0.28f, 0.24f, new[] { 0.24f, 0.36f, 0.37f, 0.36f, 0.31f, 0.32f, 0.19f }),
        (0.52f, -0.28f, 0.23f, new[] { 0.24f, 0.29f, 0.35f, 0.35f, 0.29f, 0.26f, 0.12f }),
        (0.66f, -0.27f, 0.23f, new[] { 0.22f, 0.29f, 0.39f, 0.40f, 0.31f, 0.27f, 0.12f }),
        (0.81f, -0.28f, 0.22f, new[] { 0.21f, 0.27f, 0.30f, 0.27f, 0.24f, 0.24f, 0.13f }),
        (0.95f, -0.29f, 0.20f, new[] { 0.27f, 0.32f, 0.25f, 0.20f, 0.22f, 0.29f, 0.21f }),
        (1.10f, -0.28f, 0.20f, new[] { 0.13f, 0.31f, 0.22f, 0.19f, 0.21f, 0.24f, 0.10f }),
        (1.19f, -0.28f, 0.20f, new[] { 0.01f, 0.01f, 0.01f, 0.01f, 0.01f, 0.01f, 0.01f }),
    };

    static readonly (float along, float left, float right, float[] high)[] onTheSide =
    {
        (-0.36f, -0.44f, 0.36f, new[] { 0.22f, 0.28f, 0.41f, 0.44f, 0.44f, 0.41f, 0.28f }),
        (-0.24f, -0.44f, 0.33f, new[] { 0.13f, 0.31f, 0.37f, 0.45f, 0.42f, 0.37f, 0.36f }),
        (-0.12f, -0.28f, 0.32f, new[] { 0.12f, 0.29f, 0.41f, 0.40f, 0.41f, 0.29f, 0.22f }),
        (-0.00f, -0.36f, 0.31f, new[] { 0.09f, 0.23f, 0.44f, 0.40f, 0.40f, 0.29f, 0.15f }),
        (0.12f, -0.47f, 0.29f, new[] { 0.12f, 0.20f, 0.31f, 0.38f, 0.45f, 0.35f, 0.15f }),
        (0.24f, -0.49f, 0.14f, new[] { 0.13f, 0.22f, 0.26f, 0.31f, 0.33f, 0.25f, 0.10f }),
        (0.35f, -0.47f, 0.02f, new[] { 0.08f, 0.21f, 0.21f, 0.28f, 0.29f, 0.21f, 0.08f }),
        (0.47f, -0.40f, 0.02f, new[] { 0.08f, 0.20f, 0.21f, 0.23f, 0.32f, 0.24f, 0.10f }),
        (0.59f, -0.39f, 0.03f, new[] { 0.08f, 0.20f, 0.23f, 0.24f, 0.31f, 0.23f, 0.14f }),
        (0.71f, -0.40f, -0.02f, new[] { 0.16f, 0.26f, 0.27f, 0.28f, 0.24f, 0.21f, 0.09f }),
        (0.83f, -0.32f, -0.02f, new[] { 0.12f, 0.29f, 0.32f, 0.28f, 0.23f, 0.18f, 0.07f }),
        (0.92f, -0.32f, -0.02f, new[] { 0.01f, 0.01f, 0.01f, 0.01f, 0.01f, 0.01f, 0.01f }),
    };

    const float HemOut = 0.09f, HemHigh = 0.012f;

    static HeldShape Blanket(HeldShape s, (float along, float left, float right, float[] high)[] rows)
    {
        int across = rows[0].high.Length + 2;
        var on = new Vector3[rows.Length, across];
        var faces = new Vector3[rows.Length, across];
        for (int i = 0; i < rows.Length; i++)
            for (int j = 0; j < across; j++)
            {
                var (along, left, right, high) = rows[i];
                bool hem = j == 0 || j == across - 1;
                float wide = HemOut + 0.025f * Mathf.Sin(i * 1.9f + j * 2.3f);
                on[i, j] = hem ? new Vector3(j == 0 ? left - wide : right + wide, HemHigh, along) : new Vector3(Mathf.Lerp(left, right, (j - 1f) / (across - 3f)), high[j - 1], along);
            }
        for (int i = 0; i < rows.Length; i++)
            for (int j = 0; j < across; j++)
            {
                Vector3 way = on[Mathf.Min(i + 1, rows.Length - 1), j] - on[Mathf.Max(i - 1, 0), j], aside = on[i, Mathf.Min(j + 1, across - 1)] - on[i, Mathf.Max(j - 1, 0)];
                faces[i, j] = Vector3.Cross(way, aside).normalized;
            }
        for (int i = 0; i + 1 < rows.Length; i++)
            for (int j = 0; j + 1 < across; j++)
            {
                var colour = i == 0 ? sail : i % 3 == 0 ? clay : hemp;
                s.Smooth(on[i, j], on[i + 1, j], on[i + 1, j + 1], faces[i, j], faces[i + 1, j], faces[i + 1, j + 1], colour);
                s.Smooth(on[i, j], on[i + 1, j + 1], on[i, j + 1], faces[i, j], faces[i + 1, j + 1], faces[i, j + 1], colour);
            }
        return s;
    }

    public static HeldShape NetOver(PersonPose p)
    {
        const int across = 13;
        var s = new HeldShape();
        float k = p.frame.share;
        Vector3 left = p.PalmAt(0), right = p.PalmAt(1), knee = (p.at[PersonBones.Shin(0)] + p.at[PersonBones.Shin(1)]) * 0.5f, middle = (left + right) * 0.5f + Vector3.down * 0.015f;
        var rows = new Vector3[8][];
        for (int r = 0; r < rows.Length; r++) rows[r] = new Vector3[across];
        for (int i = 0; i < across; i++)
        {
            float u = i / (across - 1f), x = Mathf.Lerp(-0.26f, 0.26f, u) * k, jog = 0.02f * (i % 2);
            var hands = u < 0.33f ? left + new Vector3(-0.1f * (1f - u / 0.33f), 0f, 0f) * k : u < 0.66f ? Vector3.Lerp(left, middle, (u - 0.33f) / 0.33f) : Vector3.Lerp(middle, right, (u - 0.66f) / 0.34f);
            var lap = new Vector3(x, knee.y + 0.095f * k, knee.z - 0.16f * k);
            var over = new Vector3(x * 1.15f, knee.y + (0.075f - jog) * k, knee.z + 0.05f * k);
            var shin = new Vector3(x * 1.25f, knee.y * 0.55f, knee.z + 0.13f * k);
            var foot = new Vector3(x * 1.4f + jog, 0.02f, knee.z + (0.2f + 0.05f * (i % 3)) * k);
            rows[0][i] = hands;
            rows[1][i] = hands * 0.45f + lap * 0.55f - Vector3.up * 0.02f;
            rows[2][i] = lap;
            rows[3][i] = over;
            rows[4][i] = (over + shin) * 0.5f + Vector3.forward * 0.02f;
            rows[5][i] = shin;
            rows[6][i] = (shin + foot) * 0.5f;
            rows[7][i] = foot;
        }
        for (int r = 0; r < rows.Length - 1; r++)
            for (int i = 0; i < across; i++)
                for (int d = -1; d <= 1; d += 2)
                    if (i + d >= 0 && i + d < across) s.Tube(rows[r][i], rows[r + 1][i + d], 0.0032f, 0.0032f, 3, hemp, false, false);
        return s;
    }
}
