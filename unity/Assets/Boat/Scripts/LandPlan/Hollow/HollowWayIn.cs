// The way in to the city in the cave, shaped by hand like a piece of music: from a sea cave with the day behind one, by a dive, a grey hall, a crack to go through sideways, a crawl in cold water, a pit, the black hall, a fork of three, a chimney and a crack that breathes, to the ledge over the town; two ways that are wrong and end in something worth having seen, and one that comes back to a place one knows from its other side.
using UnityEngine;

public static class HollowWayIn
{
    public const int Seed = 314;
    public const float ChimneyFoot = 1.3f, ChimneyTop = 14.6f, PerchHigh = 7.8f, LedgeHigh = 30f, Diagonal = 0.70710678f, PitLip = 9f, PitFoot = 2f, BalconyHigh = 6.4f, WaterLevel = 0f;

    public static readonly string[] RightWay = { "sea cave", "the dive", "the shore", "the canyon", "the squeeze", "the crawl", "the pit", "under the pit", "the rill", "the low arch", "the chimney", "the upper chimney", "the breathing crack", "the glow" };

    static readonly string[] Joined = { "sea cave|the mouth", "sea cave|the dive", "the dive|the shore", "the pit|under the pit", "the rill|under the pit", "the low arch|the rill", "the high way|the wide way", "the high way|the way round", "the high way|the low arch", "the high way|the rill", "the rill|the wide way", "the low arch|the wide way", "the chimney|the low arch", "the chimney|the upper chimney", "the breathing crack|the upper chimney", "the breathing crack|the glow", "the breathing crack|the chimney", "the long way|the wide way", "the long way|the low arch", "the long way|the ring", "the long way|the high way", "the long way|the rill", "a blind hole|the rill", "a blind hole|under the pit", "another blind hole|the rill", "another blind hole|under the pit", "a blind hole|another blind hole" };

    public static bool Join(string a, string b)
    {
        foreach (string j in Joined) if (j == a + "|" + b || j == b + "|" + a) return true;
        return false;
    }

    public static Vector3 InTheHall(Vector3 p)
    {
        float x = p.x - 309.5f, z = p.z - 50f;
        return new Vector3(-108f + (x - z) * Diagonal, p.y, -58f + (x + z) * Diagonal);
    }

    static PassagePoint P(float x, float y, float z, float wide, float high) => new(x, y, z, wide, high);

    public static PassageNet Make()
    {
        var net = new PassageNet(Seed);
        Before(net);
        Narrower(net);
        Black(net);
        Wrong(net);
        Onward(net);
        Left(net);
        return net;
    }

    static void Before(PassageNet net)
    {
        net.Add("sea cave", PassageKind.Tube, true, 0f, 0f, new[] { P(0f, 0.2f, -1f, 12f, 8.4f), P(8f, 0.9f, 0.5f, 10f, 6.6f), P(15f, 0.7f, 0f, 8f, 5.4f), P(20f, -0.6f, 0f, 6.4f, 5f), P(23.5f, -2.8f, 0f, 4.6f, 5.6f) });
        net.Add("the mouth", PassageKind.Tube, false, 0f, 0f, new[] { P(-24f, -5f, -4f, 24f, 17f), P(-9f, -1.6f, -2f, 16f, 11f), P(0f, 0.2f, -1f, 12f, 8.4f) });
        net.Add("the dive", PassageKind.Tube, true, 0f, 0f, new[] { P(22.5f, -3f, 0f, 3.2f, 2.4f), P(26f, -3.6f, 0.6f, 2.1f, 1.8f), P(29.5f, -3.4f, 1.6f, 2f, 1.8f), P(32f, -3.1f, 2.2f, 2.4f, 2.2f), P(35f, -3.7f, 1.8f, 1.9f, 1.7f), P(38.5f, -3.5f, 0.8f, 2.1f, 1.9f), P(41.5f, -3f, 0.6f, 3f, 2.6f) });
        net.Hall("the pocket", 31.8f, -2.4f, 2.1f, 1.5f, 1.35f, 3.5f, 0.05f);
        net.Hall("the grey pool", 43f, -3.2f, 0.6f, 4.2f, 3.4f, 7f, 0.1f);
        net.Add("the shore", PassageKind.Tube, true, 0f, 0f, new[] { P(42.5f, -2.9f, 0.6f, 5f, 5f), P(46f, -1.5f, 0.8f, 5f, 5f), P(50f, 0.4f, 1.4f, 5f, 5f), P(53f, 1f, 2.4f, 5f, 5f) });
        net.Hall("the grey hall", 53f, 1f, 2.5f, 12f, 9.5f, 10.5f, 0.4f).fallX = 0.07f;
        net.Add("the slit", PassageKind.Shaft, false, 0f, 0f, new[] { P(51f, 9f, 4f, 2.2f, 2.2f), P(49.5f, 17f, 6f, 1.3f, 1.3f), P(49f, 27f, 6.6f, 1.6f, 1.6f) });
        net.pools.Add(new CavePool { name = "sea", west = -40f, east = 49.5f, south = -20f, north = 20f, level = WaterLevel, deepest = -9f });
        Block(net, 57f, 1.3f, -2.6f, 1.6f, 0.8f, 1.1f, 0.4f, 0.2f);
        Block(net, 57.6f, 1.4f, 9f, 1.2f, 1f, 0.9f, 1.1f, -0.25f);
        Block(net, 50.6f, 0.7f, 6.6f, 1f, 0.6f, 1.4f, 0.2f, 0.15f);
        Block(net, 11.5f, 0.6f, -3.2f, 1.1f, 0.7f, 0.9f, 0.7f, 0.2f);
        Block(net, 5f, 0.6f, 3.6f, 1.4f, 0.8f, 1f, -0.5f, 0.1f);
        Drip(net, CaveStoneKind.Hanging, 55f, 11.2f, 0.5f, 0.5f, 2.6f);
        Drip(net, CaveStoneKind.Hanging, 56.4f, 10.8f, 1.6f, 0.35f, 1.8f);
        Drip(net, CaveStoneKind.Standing, 55f, 1f, 0.5f, 0.5f, 1.3f);
    }

    static void Narrower(PassageNet net)
    {
        net.Add("the canyon", PassageKind.Keyhole, true, 1.4f, 0f, new[] { P(61f, 1.6f, 5f, 1.9f, 6.5f), P(68f, 2.6f, 11f, 1.5f, 6.4f), P(65.5f, 3.4f, 20f, 1.35f, 6f), P(73.5f, 4.4f, 27.5f, 1.25f, 5.6f), P(83f, 5.4f, 23.5f, 1.2f, 5.2f), P(89.5f, 6.5f, 31f, 1.1f, 4.8f), P(84.5f, 7.6f, 40f, 1.05f, 4.4f), P(91f, 8.7f, 47f, 1f, 3.8f), P(96f, 9.1f, 50f, 1.2f, 3f) });
        Wedged(net, "the canyon", 9, 3.3f, 0.35f);
        Wedged(net, "the canyon", 14, 2.9f, 0.5f);
        Wedged(net, "the canyon", 27, 2.7f, 0.3f);
        Wedged(net, "the canyon", 41, 2.5f, 0.42f);
        Wedged(net, "the canyon", 52, 2.35f, 0.28f);
        net.Hall("the first rest", 98f, 9.2f, 51.5f, 3.2f, 3f, 3.6f, 0.12f);
        net.Add("the squeeze", PassageKind.Squeeze, true, 1.4f, 0f, new[] { P(100f, 9.3f, 53f, 0.62f, 2.4f), P(102.5f, 9.4f, 54.6f, 0.45f, 2.3f), P(105.5f, 9.5f, 55.2f, 0.42f, 2.2f), P(108.5f, 9.5f, 57f, 0.46f, 2.3f), P(110.5f, 9.4f, 58.6f, 0.66f, 2.3f) });
        net.Hall("the breath", 112f, 9.35f, 59.6f, 1.9f, 1.8f, 2.7f, 0.05f);
        net.Add("the crawl", PassageKind.Crawl, true, 1.4f, 0.2f, new[] { P(113f, 9.25f, 60.2f, 1.6f, 1.1f), P(116f, 9.2f, 62f, 1.5f, 0.84f), P(119f, 9.17f, 64.6f, 1.3f, 0.78f), P(122.5f, 9.15f, 66f, 1.6f, 1f), P(125.5f, 9.12f, 64.6f, 1.15f, 0.76f), P(128f, 9.08f, 61.6f, 1.3f, 0.78f), P(131f, 9.05f, 60.2f, 1.7f, 1.05f), P(133f, 9f, 59f, 1.8f, 1.5f) });
        net.Hall("the bell", 122.3f, 9.15f, 66.1f, 1.25f, 1.1f, 2f, 0.03f);
        net.Hall("over the pit", 135.2f, 9f, 58.4f, 2.6f, 2.3f, 3.6f, 0.05f);
    }

    static void Black(PassageNet net)
    {
        net.Add("the pit", PassageKind.Shaft, true, 1.4f, 0f, new[] { P(137.4f, 11.2f, 58.2f, 1.9f, 1.9f), P(137.8f, 6f, 58.2f, 2.1f, 2.1f), P(138f, 2f, 58.4f, 2.6f, 2.6f) });
        net.Add("under the pit", PassageKind.Tube, true, 1.4f, 0.06f, new[] { P(138f, 2f, 58.4f, 2.4f, 2.2f), P(142.5f, 1.9f, 60f, 2f, 1.8f), P(147f, 1.75f, 63f, 2.8f, 2.2f), P(151f, 1.7f, 65f, 4.4f, 3.6f) });
        var black = net.Hall("the black hall", 178f, 1.5f, 72f, 34f, 25f, 24f, 0.55f);
        black.fallX = -0.012f;
        net.Add("the rill", PassageKind.Tube, true, 0f, 0.07f, new[] { P(150f, 1.62f, 64.6f, 2.4f, 1.6f), P(158f, 1.35f, 66f, 1.5f, 1.4f), P(167f, 1.3f, 70.5f, 1.4f, 1.4f), P(176f, 1.2f, 70f, 1.4f, 1.4f), P(186f, 1.1f, 75f, 1.5f, 1.4f), P(196f, 0.98f, 77.5f, 1.5f, 1.4f), P(208f, 0.86f, 80f, 1.6f, 1.4f), P(216f, 0.8f, 81.5f, 1.4f, 1.4f) });
        for (int i = 0; i < 190; i++)
        {
            float a = GorgeNoise.Hash(i, 1, 0, Seed + 40), b = GorgeNoise.Hash(i, 2, 0, Seed + 40), size = 0.22f + 1.7f * GorgeNoise.Hash(i, 3, 0, Seed + 40) * GorgeNoise.Hash(i, 4, 0, Seed + 40) * GorgeNoise.Hash(i, 7, 0, Seed + 40);
            float x = 150f + a * 56f, z = 50f + b * 44f;
            if (Mathf.Abs(z - Mathf.Lerp(65f, 79f, (x - 150f) / 58f)) < 2.6f + size || x < 153f && Mathf.Abs(z - 65f) < 14f || x > 158f && x < 169f && z > 85f) continue;
            Block(net, x, black.Floor(x, z) + size * 0.25f, z, size * 1.3f, size * 0.7f, size, GorgeNoise.Hash(i, 5, 0, Seed + 40) * 3f - 1.5f, GorgeNoise.Hash(i, 6, 0, Seed + 40) * 0.7f - 0.35f);
        }
        Drip(net, CaveStoneKind.Column, 171f, 0.8f, 80.5f, 1.5f, 24f);
        Drip(net, CaveStoneKind.Standing, 173.4f, 1.3f, 82f, 0.8f, 3.4f);
        Drip(net, CaveStoneKind.Standing, 168.6f, 1.3f, 78.6f, 0.5f, 1.5f);
        Drip(net, CaveStoneKind.Standing, 186f, 1.2f, 63f, 0.9f, 4.4f);
        Drip(net, CaveStoneKind.Standing, 188f, 1.2f, 61.4f, 0.55f, 2f);
        Block(net, 162f, 1.1f, 91.3f, 1.8f, 1f, 1.1f, 0.3f, 0.12f);
        net.Add("a blind hole", PassageKind.Tube, false, 0f, 0f, new[] { P(151.5f, 1.75f, 59.5f, 3.4f, 2.8f), P(147.5f, 1.8f, 57.2f, 2.6f, 2.2f), P(144.5f, 2f, 54f, 2f, 1.8f), P(143f, 2.5f, 51f, 1.4f, 1.1f) });
        net.Add("another blind hole", PassageKind.Tube, false, 0f, 0f, new[] { P(152f, 1.75f, 71.5f, 3.8f, 3f), P(147.5f, 1.8f, 73f, 2.7f, 2.2f), P(143.5f, 1.9f, 76.5f, 2.1f, 1.9f), P(142f, 2.3f, 80f, 1.3f, 1.2f) });
        net.Hall("the fork", 214f, 1.05f, 83f, 6f, 5.4f, 5.4f, 0.15f);
    }

    static void Wrong(PassageNet net)
    {
        net.Add("the wide way", PassageKind.Canyon, false, 0f, 0f, new[] { P(217f, 1.1f, 86f, 3.2f, 4.2f), P(224f, 1.4f, 93f, 3f, 4f), P(229.5f, 2f, 104f, 2.8f, 4.2f), P(224f, 2.3f, 116f, 2.5f, 3.8f), P(228f, 1.8f, 128f, 2.2f, 3.2f), P(236f, 1.1f, 136f, 1.7f, 2.3f), P(240f, 0.7f, 143f, 1.9f, 2.2f), P(243f, 0.5f, 148f, 2.4f, 2.4f) });
        net.Hall("the still pool", 246f, 0.4f, 152f, 10f, 9f, 5.2f, 0.1f).fallZ = -0.2f;
        net.pools.Add(new CavePool { name = "still", west = 232f, east = 262f, south = 144.5f, north = 166f, level = 0.12f, deepest = -6f });
        for (int i = 0; i < 64; i++)
        {
            float a = GorgeNoise.Hash(i, 1, 0, Seed + 50), b = GorgeNoise.Hash(i, 2, 0, Seed + 50), size = 0.09f + 0.26f * GorgeNoise.Hash(i, 3, 0, Seed + 50);
            float x = 239f + a * 14f, z = 149f + b * 10f, across = (x - 246f) / 10f, along = (z - 152f) / 9f, top = 0.4f - 0.2f * (z - 152f) + 5.2f * (0.2f + 0.8f * Mathf.Sqrt(Mathf.Max(0.05f, 1f - across * across - along * along)));
            Drip(net, i % 9 == 4 ? CaveStoneKind.Column : CaveStoneKind.Hanging, x, i % 9 == 4 ? -1.9f : top + 0.4f, z, size, i % 9 == 4 ? top + 2.4f : 0.5f + size * 6f * b);
        }
        net.Add("the long way", PassageKind.Canyon, false, 0f, 0f, new[] { P(229f, 2f, 104f, 1.9f, 3f), P(238f, 2.3f, 108.5f, 1.6f, 3f), P(247f, 2.2f, 103f, 1.5f, 3.4f), P(256f, 2.8f, 108f, 1.4f, 3f), P(262f, 3.4f, 117f, 1.9f, 3.2f), P(254f, 4.2f, 126f, 1.5f, 3f), P(262f, 4.8f, 135f, 1.4f, 2.8f), P(274f, 5f, 129f, 1.5f, 3.2f), P(273f, 5.2f, 117f, 1.9f, 3.2f), P(282f, 5.4f, 107f, 1.4f, 3f), P(275f, 5.2f, 96f, 1.3f, 2.8f), P(263f, 4.9f, 92f, 1.5f, 3f), P(251f, 4.3f, 95f, 1.4f, 2.6f), P(241f, 3.5f, 90f, 1.5f, 2.4f), P(231f, 2.4f, 88f, 1.4f, 1.9f), P(224.5f, 1.4f, 83.5f, 1.4f, 1.45f), P(218.5f, 1.1f, 83.6f, 1.6f, 1.5f) });
        net.Add("the ring", PassageKind.Canyon, false, 0f, 0f, new[] { P(262f, 3.4f, 117f, 1.9f, 3.2f), P(266f, 4f, 119.5f, 1.4f, 2.8f), P(270f, 4.7f, 119f, 1.4f, 2.8f), P(273f, 5.2f, 117f, 1.9f, 3.2f) });
        Wedged(net, "the long way", 22, 2.4f, 0.3f);
        Wedged(net, "the long way", 74, 2.3f, 0.4f);
        Wedged(net, "the long way", 98, 2.2f, 0.3f);
        Block(net, 217.6f, 1.75f, 85.1f, 0.9f, 0.9f, 0.55f, 0.5f, 0.12f);
        net.Add("the high way", PassageKind.Canyon, false, 0f, 0f, new[] { P(211f, 1.2f, 86.5f, 1.7f, 3f), P(207f, 2.4f, 94f, 1.4f, 3f), P(210f, 4f, 103f, 1.3f, 3.2f), P(206f, 5.4f, 112f, 1.4f, 3f), P(202f, 6.3f, 118f, 2f, 3f), P(199f, 7.2f, 127f, 1.4f, 3.4f), P(205f, 8.4f, 137f, 1.25f, 3f), P(199f, 9.4f, 146f, 1.2f, 2.6f), P(191f, 10f, 149f, 1.3f, 2.2f), P(186f, 10.2f, 154f, 1.7f, 2.3f), P(183f, 10.2f, 157.5f, 2.2f, 2.6f) });
        net.Hall("the old one's hall", 181f, 10.2f, 160f, 7.5f, 7f, 5.5f, 0.15f);
        net.Add("the way round", PassageKind.Tube, false, 0f, 0f, new[] { P(202f, 6.4f, 118f, 1.8f, 1.8f), P(194f, 6.7f, 121f, 1.4f, 1.5f), P(185f, 6.9f, 117f, 1.3f, 1.35f), P(177f, 6.8f, 120f, 1.3f, 1.25f), P(168f, 6.7f, 114f, 1.4f, 1.5f), P(163.5f, 6.6f, 106f, 1.5f, 1.7f), P(163f, BalconyHigh, 99f, 1.8f, 2f), P(163f, BalconyHigh, 96f, 3.6f, 3.6f) });
    }

    static void Onward(PassageNet net)
    {
        net.Add("the low arch", PassageKind.Tube, true, 1.4f, 0.09f, new[] { P(216f, 0.85f, 81f, 1.5f, 1.35f), P(221f, 0.8f, 76f, 1.2f, 1.2f), P(229f, 0.95f, 72.5f, 1.1f, 1.45f), P(236f, 1.05f, 77f, 1.1f, 1.8f), P(243f, 1.1f, 72f, 1.1f, 1.6f), P(241f, 1.15f, 63.5f, 1.2f, 1.85f), P(247f, 1.25f, 57f, 1.2f, 1.9f), P(251.4f, ChimneyFoot, 56f, 1.6f, 2.4f), P(253.3f, ChimneyFoot, 56f, 1.6f, 2.4f) });
        net.Add("the chimney", PassageKind.Shaft, true, 1.4f, 0f, new[] { P(253.2f, ChimneyFoot, 56f, 1.7f, 1.7f), P(253.3f, 5f, 55.7f, 1.35f, 1.35f), P(253.2f, PerchHigh + 2f, 55.6f, 1.6f, 1.6f) });
        net.Hall("the perch", 253.5f, PerchHigh, 57.1f, 1.5f, 1.7f, 2.5f, 0.03f);
        net.Add("the upper chimney", PassageKind.Shaft, true, 1.4f, 0f, new[] { P(253.7f, PerchHigh + 0.2f, 58.1f, 1.7f, 1.7f), P(253.9f, 11f, 58.2f, 1.4f, 1.4f), P(253.8f, ChimneyTop + 2f, 57.9f, 1.8f, 1.8f) });
        Block(net, 252.62f, 4.6f, 55.15f, 0.07f, 1.7f, 0.34f, 0.5f, 0.06f);
        Block(net, 253.75f, 6.2f, 54.95f, 0.3f, 0.07f, 0.26f, 0.2f, 0.12f);
        Block(net, 252.55f, 7.3f, 56.1f, 0.34f, 0.06f, 0.24f, -0.3f, -0.1f);
        Block(net, 254.55f, 11.6f, 58.75f, 0.06f, 1.5f, 0.3f, -0.6f, 0.05f);
        Block(net, 254.5f, 10.1f, 57.5f, 0.28f, 0.07f, 0.26f, 0.7f, 0.1f);
        net.Hall("over the chimney", 255.7f, ChimneyTop, 56.2f, 2.5f, 2.5f, 2.8f, 0.05f);
        net.Add("the breathing crack", PassageKind.Rift, true, 1.4f, 0f, new[] { P(256.8f, 14.65f, 54.6f, 0.9f, 3f), P(261f, 16f, 52f, 0.62f, 4f), P(268f, 18.4f, 53.5f, 0.56f, 4.6f), P(275f, 21f, 49.5f, 0.6f, 4.6f), P(282f, 23.6f, 51f, 0.66f, 4f), P(288f, 25.8f, 46.5f, 0.85f, 3.4f) });
        net.Add("the glow", PassageKind.Canyon, true, 1.4f, 0f, new[] { P(287f, 25.45f, 47.2f, 0.9f, 3.2f), P(293f, 27.6f, 43f, 1.4f, 3f), P(299f, 29.3f, 44.5f, 1.8f, 2.8f), P(305f, LedgeHigh, 49f, 2.2f, 2.5f), P(309.5f, LedgeHigh, 50f, 6.5f, 5.5f), P(312.5f, LedgeHigh, 50f, 11f, 9f) });
        net.Hall("the great hall", 347f, -4f, 50f, 35f, 42f, 76f, 0.4f);
        net.pools.Add(new CavePool { name = "lake", west = 310f, east = 318f, south = 10f, north = 90f, level = 0.02f, deepest = -9f });
    }

    static void Left(PassageNet net)
    {
        net.holds.Add(new CaveHold { name = "the pit", from = new Vector3(138.75f, PitFoot + 1f, 57.5f), to = new Vector3(136.95f, PitLip + 0.35f, 57.5f), outward = new Vector3(0.12f, 0f, 0.99f), over = new Vector3(135.4f, PitLip, 58.4f), under = new Vector3(138.3f, PitFoot, 58.7f), fromAbove = true });
        net.holds.Add(new CaveHold { name = "the balcony", from = new Vector3(163.5f, 2.6f, 94.55f), to = new Vector3(163.4f, BalconyHigh + 0.3f, 94.75f), outward = new Vector3(0f, 0f, -1f), over = new Vector3(163f, BalconyHigh, 97.6f), under = new Vector3(163.4f, 1.6f, 93.2f), rope = true });
        net.holds.Add(new CaveHold { name = "the chimney", from = new Vector3(253.9f, ChimneyFoot + 1f, 55.9f), to = new Vector3(253.9f, PerchHigh + 0.35f, 55.5f), outward = new Vector3(-0.98f, 0f, 0.1f), over = new Vector3(253.5f, PerchHigh, 57.2f), under = new Vector3(252.6f, ChimneyFoot, 56f) });
        net.holds.Add(new CaveHold { name = "the upper chimney", from = new Vector3(253.15f, PerchHigh + 1f, 58.2f), to = new Vector3(253.2f, ChimneyTop + 0.35f, 58f), outward = new Vector3(1f, 0f, 0f), over = new Vector3(255.4f, ChimneyTop, 56.9f), under = new Vector3(253.8f, PerchHigh, 57.9f) });
        Mark(net, CaveMark.Torches, 48.6f, 0.7f, 5f);
        Mark(net, CaveMark.Torches, 111.6f, 9.4f, 60.9f);
        Mark(net, CaveMark.Torches, 152.6f, 1.6f, 67.4f);
        Mark(net, CaveMark.Torches, 212.6f, 1.05f, 79.6f);
        Mark(net, CaveMark.Torches, 201.2f, 6.4f, 119f);
        Mark(net, CaveMark.Torches, 250.6f, 1.3f, 56.7f);
        Mark(net, CaveMark.Bones, 181f, 10.3f, 162.4f);
        Mark(net, CaveMark.Hands, 187.4f, 11.4f, 160f);
        Mark(net, CaveMark.LooseStones, 98.6f, 9.2f, 49.8f);
        Mark(net, CaveMark.LooseStones, 154f, 1.6f, 62.6f);
        Mark(net, CaveMark.LooseStones, 211f, 1.05f, 80.8f);
        Mark(net, CaveMark.LooseStones, 263.2f, 3.5f, 118.2f);
        Mark(net, CaveMark.Torches, 272.6f, 5.3f, 116.2f);
        Mark(net, CaveMark.LooseStones, 203f, 6.4f, 117f);
        for (float x = 154f; x < 210f; x += 5.5f) Mark(net, CaveMark.Cairn, x, 1.4f, Mathf.Lerp(66.6f, 81.6f, (x - 154f) / 55f));
    }

    static void Wedged(PassageNet net, string name, int step, float up, float half)
    {
        var points = net.Named(name).points;
        var p = points[Mathf.Min(step, points.Length - 2)];
        var way = points[Mathf.Min(step, points.Length - 2) + 1].at - p.at;
        Block(net, p.at.x, p.at.y + up, p.at.z, p.wide * 0.5f + 0.5f, half * 0.6f, half, way.x * way.x > way.z * way.z ? 1.4f : 0.2f, 0.18f);
    }

    static void Block(PassageNet net, float x, float y, float z, float halfX, float halfY, float halfZ, float turn, float tilt) => net.stones.Add(new CaveStone { kind = CaveStoneKind.Block, at = new Vector3(x, y, z), half = new Vector3(halfX, halfY, halfZ), turn = turn, tilt = tilt });

    static void Drip(PassageNet net, CaveStoneKind kind, float x, float y, float z, float round, float tall) => net.stones.Add(new CaveStone { kind = kind, at = new Vector3(x, y, z), half = new Vector3(round, tall, round) });

    static void Mark(PassageNet net, CaveMark mark, float x, float y, float z) => net.marks.Add(new CaveMarked { mark = mark, at = new Vector3(x, y, z), size = 1f });
}
