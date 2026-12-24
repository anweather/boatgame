using System.Collections.Generic;
using UnityEngine;

// What people and the river left in the two ways, as plain shapes in the hall's metres (HollowShapes, the town's own maker and looks): a rope wherever one climbs by a rope and rungs of worn wood where the rock has none, torches that lie unlit with a bit of dry grass, cairns, the old one's bones, the strung line over the loud arm with a raft's planks in it, the horns one ties to, the wreck in the bay and driftwood in the cove. A flame of theirs there is none: whoever goes in carries it.
public static class WaysThings
{
    static Vector3 Down(PassageRock rock, Vector3 p, float from = 0.9f)
    {
        for (float y = p.y + from; y > p.y - 2.5f; y -= 0.02f)
            if (rock.Air(p.x, y, p.z) < 0.01f) return new Vector3(p.x, y, p.z);
        return p;
    }

    public static HollowShapes Made(HollowWays ways)
    {
        var s = new HollowShapes();
        var rock = ways.rock;
        int salt = 700;
        void At(Vector3 p, float turn, System.Action draw)
        {
            s.salt = ++salt;
            s.In(HollowFrame.Turned(HollowWays.ToHall(p), turn), draw);
        }
        foreach (var m in rock.net.marks)
        {
            var on = Down(rock, m.at);
            float turn = 360f * GorgeNoise.Hash(salt, 3, 1, 9);
            if (m.mark == CaveMark.Torches) At(on, turn, () => Torches(s));
            else if (m.mark == CaveMark.Cairn) At(on, turn, () => Cairn(s));
            else if (m.mark == CaveMark.LooseStones) At(on, turn, () => Loose(s));
            else if (m.mark == CaveMark.Bones) At(on, turn, () => Bones(s));
        }
        foreach (var h in rock.net.holds) Climb(s, rock, h);
        Line(s, HollowWays.ToHall(BlackRiver.LineFrom), HollowWays.ToHall(BlackRiver.LineTo));
        foreach (var l in BlackRiver.Landings)
        {
            var foot = Down(rock, l.horn, 0.3f);
            At(foot, 40f, () => s.Stone("block", new Vector3(0f, 0.22f, 0f), new Vector3(0.16f, 0.34f, 0.15f), 0.4f, 0.12f));
        }
        var wreck = Down(rock, new Vector3(89.6f, 3.6f, -99.4f), 1.5f);
        At(wreck, 150f, () => Wreck(s));
        for (int i = 0; i < 9; i++)
        {
            var p = Down(rock, new Vector3(-95f + 5f * i + 4f * GorgeNoise.Hash(i, 1, 0, 88), 4.2f, (i % 2 == 0 ? -122f : -74f) + 5f * GorgeNoise.Hash(i, 2, 0, 88)), 3f);
            if (p.y > 3.6f && p.y < 7f) At(p, 360f * GorgeNoise.Hash(i, 3, 0, 88), () => s.Pole("grey plank", new Vector3(-0.9f, 0.08f, 0f), new Vector3(1.1f, 0.14f, 0.2f), 0.09f, 0.05f));
        }
        return s;
    }

    static void Torches(HollowShapes s)
    {
        for (int i = 0; i < 3; i++)
        {
            float x = 0.09f * i - 0.1f, z = 0.03f * i;
            s.Pole("pole", new Vector3(x, 0.05f + 0.02f * i, z - 0.35f), new Vector3(x + 0.05f, 0.06f + 0.02f * i, z + 0.3f), 0.018f, 0.02f, 6);
            s.Pole("dark plank", new Vector3(x + 0.05f, 0.06f + 0.02f * i, z + 0.27f), new Vector3(x + 0.06f, 0.065f + 0.02f * i, z + 0.46f), 0.036f, 0.03f, 7);
        }
        s.Pole("straw", new Vector3(-0.25f, 0.05f, 0f), new Vector3(-0.2f, 0.06f, 0.3f), 0.05f, 0.03f, 6);
    }

    static void Cairn(HollowShapes s)
    {
        float up = 0f;
        for (int i = 0; i < 5; i++)
        {
            float half = 0.17f - 0.026f * i, high = 0.055f - 0.005f * i;
            s.Stone("block", new Vector3(s.Any(-0.02f, 0.02f), up + high, s.Any(-0.02f, 0.02f)), new Vector3(half, high, half * 0.8f), s.Any(0f, 3f), 0.05f);
            up += high * 1.85f;
        }
    }

    static void Loose(HollowShapes s)
    {
        for (int i = 0; i < 6; i++) s.Stone("rubble", new Vector3(s.Any(-0.45f, 0.45f), 0.05f, s.Any(-0.45f, 0.45f)), Vector3.one * s.Any(0.05f, 0.11f), s.Any(0f, 3f), s.Any(-0.3f, 0.3f));
    }

    static void Bones(HollowShapes s)
    {
        s.Stone("white", new Vector3(0f, 0.1f, 0.62f), new Vector3(0.075f, 0.09f, 0.1f), 0f, 0.1f, 0.05f, 2);
        s.Pole("white", new Vector3(0f, 0.07f, 0.5f), new Vector3(0.03f, 0.05f, -0.05f), 0.018f, 0.022f, 6);
        for (int i = 0; i < 6; i++)
            foreach (float side in new[] { -1f, 1f })
            {
                float z = 0.42f - 0.055f * i;
                s.Pole("white", new Vector3(0f, 0.07f, z), new Vector3(side * 0.13f, 0.09f, z - 0.03f), 0.007f, 0.006f, 5);
                s.Pole("white", new Vector3(side * 0.13f, 0.09f, z - 0.03f), new Vector3(side * 0.12f, 0.02f, z - 0.06f), 0.006f, 0.005f, 5);
            }
        foreach (float side in new[] { -1f, 1f })
        {
            s.Pole("white", new Vector3(side * 0.08f, 0.04f, -0.08f), new Vector3(side * 0.16f, 0.05f, -0.5f), 0.018f, 0.014f, 6);
            s.Pole("white", new Vector3(side * 0.16f, 0.05f, -0.5f), new Vector3(side * 0.1f, 0.03f, -0.9f), 0.013f, 0.011f, 6);
            s.Pole("white", new Vector3(side * 0.15f, 0.07f, 0.44f), new Vector3(side * 0.3f, 0.03f, 0.18f), 0.011f, 0.01f, 6);
        }
        s.Hung("undyed", new Vector3(-0.2f, 0.12f, 0.3f), new Vector3(0.2f, 0.12f, 0.25f), 0.09f);
    }

    static void Climb(HollowShapes s, PassageRock rock, CaveHold h)
    {
        s.salt = 900 + (int)(h.from.x * 3f);
        Vector3 from = HollowWays.ToHall(h.from), to = HollowWays.ToHall(h.to), out_ = HollowWays.TurnedToHall(h.outward);
        if (h.rope || h.fromAbove)
        {
            var on = out_ * 0.1f;
            int parts = 8;
            for (int i = 0; i < parts; i++)
            {
                Vector3 a = Vector3.Lerp(from, to, (float)i / parts) + on, b = Vector3.Lerp(from, to, (i + 1f) / parts) + on;
                s.Pole("rope", a, b, 0.017f, 0.017f, 6);
                s.Pole("rope", b - Vector3.up * 0.03f, b + Vector3.up * 0.03f, 0.034f, 0.03f, 6);
            }
        }
    }

    static void Line(HollowShapes s, Vector3 a, Vector3 b)
    {
        s.salt = 960;
        Vector3 On(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (0.35f * 4f * t * (1f - t));
        const int parts = 14;
        for (int i = 0; i < parts; i++) s.Pole("rope", On((float)i / parts), On((i + 1f) / parts), 0.016f, 0.016f, 6);
        foreach (float t in new[] { 0.37f, 0.44f, 0.63f })
        {
            var hangs = On(t);
            s.Pole("rope", hangs, hangs + Vector3.down * 0.3f, 0.01f, 0.01f, 5);
            s.Beam("grey plank", hangs + new Vector3(-0.35f, -0.36f, 0.12f), hangs + new Vector3(0.4f, -0.5f, -0.1f), 0.14f, 0.05f);
        }
    }

    static void Wreck(HollowShapes s)
    {
        for (int i = 0; i < 6; i++) s.Pole("grey plank", new Vector3(-0.95f + 0.36f * i, 0.16f + 0.05f * i, -1.7f + 0.12f * i), new Vector3(-0.85f + 0.36f * i, 0.3f + 0.06f * i, 1.3f - 0.35f * (i % 3)), 0.16f, 0.14f, 8);
        s.Beam("dark plank", new Vector3(-1.1f, 0.36f, -0.9f), new Vector3(1.1f, 0.62f, -0.8f), 0.13f, 0.1f);
        s.Pole("grey plank", new Vector3(0.3f, 0.5f, 0.9f), new Vector3(1.9f, 0.1f, 2.4f), 0.07f, 0.05f, 7);
        s.Hung("undyed", new Vector3(0.5f, 0.62f, 1.1f), new Vector3(1.6f, 0.32f, 2.1f), 0.3f);
        s.Hung("rope", new Vector3(-1f, 0.42f, -0.85f), new Vector3(-0.3f, 0.45f, -0.8f), 0.1f);
    }
}
