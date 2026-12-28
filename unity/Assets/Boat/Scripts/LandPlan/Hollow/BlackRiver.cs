// The black river: the way into the mountain on one's own raft, laid into the same rock as the way on foot (HollowWayIn) and in the same metres. From a cove that drinks the sea through a throat, a broad black water, a roof one lies down under, a bay with a wreck, a fork whose louder arm goes over a fall, a race, a hall with no roof one can see, to the lake behind its pillar; from the pool under the fall a way on foot up to the still pool. The sea stands four metres over the lake at high water, and all that falls here falls out of that.
using System.Collections.Generic;
using UnityEngine;

public enum RiverSignKind { Foam, Drift, Sound, Draught, WetMark, Roof, Spray, Rope, Glow }

public sealed class RiverDanger
{
    public string name, way;
    public float at;
}

public sealed class RiverSign
{
    public RiverSignKind kind;
    public string of;
    public float from, till, side;
}

public sealed class RiverLanding
{
    public string name;
    public Vector3 at, horn;
}

public static class BlackRiver
{
    public const float Sea = 4f, Lake = 0.02f, Pool = -5f, Flow = 18f, LoudFlow = 11f, QuietFlow = 7f;
    public const string Main = "the river", Loud = "the loud arm", Quiet = "the quiet arm", FallPool = "the pool under the fall", OnFoot = "the way up from the pool";
    public static readonly Vector3 Begin = new(-85f, Sea, -97.5f), Fork = new(131f, 3.25f, -88f), Lip = new(160f, 2.8f, -50f), LineFrom = new(146.3f, 4.5f, -82.2f), LineTo = new(154f, 4.35f, -58.6f);

    static PassagePoint W(float x, float z, float level, float wide, float deep, float roof) => new(x, level - deep, z, wide, deep + roof) { deep = deep };

    static PassagePoint P(float x, float y, float z, float wide, float high) => new(x, y, z, wide, high);

    public static PassageNet Make()
    {
        var net = HollowWayIn.Make();
        int onFoot = net.halls.Count;
        Cove(net);
        Dark(net);
        ToTheFall(net);
        ToTheLake(net);
        for (int h = onFoot; h < net.halls.Count; h++) net.halls[h].river = true;
        Afoot(net);
        return net;
    }

    static void Cove(PassageNet net)
    {
        var cove = net.Hall("the cove", -112f, -0.5f, -95f, 53f, 46f, 60f, 0.8f);
        cove.skyFrom = 15f;
        cove.fallX = 0.09f;
        Block(net, -74f, 3.6f, -108f, 2.6f, 1.9f, 2.2f, 0.5f, 0.2f);
        Block(net, -71f, 3.9f, -112.5f, 1.7f, 2.2f, 1.5f, -0.4f, -0.2f);
        Block(net, -72f, 3.4f, -80f, 2.2f, 1.7f, 2.8f, 1f, 0.15f);
        Block(net, -76f, 2.9f, -76f, 1.4f, 1.6f, 1.3f, 0.2f, 0.3f);
        Block(net, -90f, 3.1f, -122f, 3f, 2.6f, 2.4f, 0.8f, 0.1f);
        Pools(net, "the cove", -150f, -66f, -150f, -40f, Sea);
    }

    static void Dark(PassageNet net)
    {
        River(net, Main, PassageKind.Tube, Flow, new[]
        {
            W(-138f, -96f, Sea, 74f, 6.4f, 0.4f), W(-118f, -96f, Sea, 56f, 6f, 0.4f), W(-98f, -95.5f, Sea, 36f, 3.6f, 0.4f), W(-84f, -95f, Sea, 22f, 2.4f, 0.4f), W(-73f, -95f, Sea, 13f, 2.4f, 0.6f),
            W(-66f, -95f, 3.98f, 8.8f, 2.4f, 2.2f), W(-60f, -95f, 3.95f, 7.2f, 2.5f, 1.95f), W(-52f, -94.5f, 3.9f, 7.4f, 2.7f, 2.4f), W(-44f, -94f, 3.86f, 8f, 2.7f, 3f), W(-28f, -98f, 3.78f, 8.4f, 2.6f, 3.2f), W(-16f, -108f, 3.72f, 8.2f, 2.6f, 2.9f), W(-8f, -118f, 3.66f, 9f, 2.7f, 2.7f),
            W(2f, -124f, 3.62f, 20f, 2.9f, 1f), W(20f, -127f, 3.6f, 25f, 3f, 1f), W(36f, -125f, 3.59f, 20f, 3f, 1f),
            W(46f, -121f, 3.58f, 10.5f, 3.6f, 1.5f),
        });
        River(net, "the low roof", PassageKind.Crawl, Flow, new[] { W(46f, -121f, 3.58f, 10.5f, 3.6f, 1.5f), W(50.5f, -118.8f, 3.57f, 10f, 3.9f, 0.7f), W(55f, -117f, 3.565f, 9.6f, 4f, 0.52f), W(62f, -115f, 3.56f, 9.4f, 4f, 0.46f), W(68.5f, -113.9f, 3.55f, 9.6f, 3.9f, 0.52f), W(73f, -113f, 3.54f, 10f, 3.6f, 1.3f) });
        River(net, "the bay", PassageKind.Tube, Flow, new[]
        {
            W(73f, -113f, 3.54f, 10f, 3.6f, 1.5f), W(80f, -111.5f, 3.52f, 12f, 3f, 1f), W(88f, -110f, 3.5f, 12f, 2.8f, 1f), W(97f, -106f, 3.46f, 9.4f, 2.7f, 2.4f), W(106f, -100f, 3.4f, 8.4f, 2.7f, 3f), W(115f, -94f, 3.34f, 8.4f, 2.6f, 3f), W(123f, -90f, 3.29f, 9.4f, 2.6f, 2.6f), W(131f, -88f, 3.25f, 11f, 2.6f, 2.2f),
        });
        var glass = net.Hall("the black glass", 20f, 1f, -125.5f, 31f, 15.5f, 13f, 0.35f);
        glass.fallZ = 0.22f;
        Pools(net, "the black glass", -8f, 48f, -143f, -108f, 3.6f);
        var bay = net.Hall("the bay of the wreck", 87f, 2.5f, -106.5f, 14f, 11.5f, 8f, 0.25f);
        bay.fallZ = 0.16f;
        Pools(net, "the bay of the wreck", 74f, 100f, -120f, -94f, 3.51f);
        Block(net, 12f, 3.2f, -114.4f, 1.3f, 0.9f, 1.6f, 0.4f, 0.2f);
        Block(net, 30f, 3f, -137f, 1.7f, 1.3f, 1.2f, 0.9f, 0.1f);
        Drip(net, CaveStoneKind.Column, 7f, 0f, -134f, 1.1f, 13f);
        Drip(net, CaveStoneKind.Column, 33f, 0f, -115.5f, 0.8f, 12f);
        Drip(net, CaveStoneKind.Column, 34.6f, 0f, -114.2f, 0.5f, 12f);
        for (int i = 0; i < 44; i++)
        {
            float x = 2f + 38f * Luck(i, 1), z = -137f + 23f * Luck(i, 2), across = (x - 20f) / 31f, along = (z + 125.5f) / 15.5f, top = 1f + 0.22f * (z + 125.5f) + 13f * (0.2f + 0.8f * Mathf.Sqrt(Mathf.Max(0.03f, 1f - across * across - along * along)));
            Drip(net, CaveStoneKind.Hanging, x, top + 0.5f, z, 0.1f + 0.22f * Luck(i, 3), 0.9f + 2.6f * Luck(i, 4) * Luck(i, 5));
        }
    }

    static void ToTheFall(PassageNet net)
    {
        var fork = net.Hall("the fork of the river", 136f, 1.75f, -86.5f, 12f, 10f, 9f, 0.15f);
        fork.fallX = 0.22f;
        fork.fallZ = 0.03f;
        Block(net, 146.5f, 3.7f, -89.5f, 1.5f, 1.3f, 1.2f, 0.4f, 0.1f);
        Pools(net, "the fork of the river", 122f, 146f, -99f, -75f, 3.24f);
        River(net, Loud, PassageKind.Canyon, LoudFlow, new[] { W(131f, -88f, 3.25f, 9f, 2.6f, 4f), W(137f, -82.5f, 3.22f, 8.4f, 2.5f, 5.5f), W(144f, -77f, 3.17f, 9f, 2.4f, 6.4f), W(150f, -71f, 3.1f, 7f, 2.2f, 6.8f), W(155f, -64f, 3.02f, 6.6f, 1.9f, 7f), W(158f, -57f, 2.92f, 6f, 1.5f, 7f), W(160f, -50f, 2.8f, 5.6f, 1f, 7f), W(161.5f, -45.5f, 2.72f, 6f, 1f, 7f) });
        net.Hall("the hall of the fall", 164f, -7.2f, -36f, 11f, 11.5f, 19f, 0.25f).fallX = 0.3f;
        River(net, FallPool, PassageKind.Tube, 5f, new[] { W(161.5f, -44f, Pool, 9f, 3.2f, 1f), W(162.5f, -37f, Pool, 11f, 3f, 1f), W(163.5f, -30f, Pool, 8f, 2.4f, 1f) });
        Pools(net, "the hall of the fall", 150f, 178f, -50f, -22f, Pool);
        Block(net, 156f, -5.4f, -31f, 1.4f, 1.2f, 1.6f, 0.5f, 0.3f);
    }

    static void ToTheLake(PassageNet net)
    {
        River(net, Quiet, PassageKind.Tube, QuietFlow, new[]
        {
            W(131f, -88f, 3.25f, 9f, 2.6f, 2f), W(137f, -93.5f, 3.22f, 7.4f, 2.5f, 2f), W(143f, -99.5f, 3.19f, 6.4f, 2.5f, 1.9f), W(152f, -104.5f, 3.15f, 6.6f, 2.4f, 2.4f), W(161f, -106f, 3.1f, 7f, 1.9f, 3f),
        });
        River(net, "the race", PassageKind.Canyon, QuietFlow, new[]
        {
            W(161f, -106f, 3.1f, 7f, 1.9f, 4f), W(168f, -103.5f, 3f, 6.4f, 1.05f, 6f), W(176f, -99f, 2.65f, 6.2f, 0.8f, 8f), W(184f, -101f, 2.25f, 6.2f, 0.75f, 9f), W(192f, -104f, 1.85f, 6f, 0.72f, 9f), W(200f, -100.5f, 1.45f, 6.2f, 0.75f, 9f), W(208f, -95.5f, 1.05f, 6f, 0.75f, 9f), W(216f, -92f, 0.7f, 6.6f, 0.9f, 9f), W(223f, -90f, 0.5f, 8f, 1.7f, 10f),
        });
        Block(net, 173.2f, 2.6f, -103.1f, 0.6f, 0.9f, 0.7f, 0.4f, 0.2f);
        Block(net, 182.2f, 2.2f, -97.7f, 0.6f, 0.8f, 0.7f, 1f, 0.1f);
        Block(net, 190.4f, 1.8f, -106.7f, 0.6f, 0.9f, 0.7f, 0.2f, 0.2f);
        Block(net, 201.6f, 1.4f, -96.9f, 0.6f, 0.9f, 0.6f, 0.7f, -0.1f);
        Block(net, 210.6f, 0.9f, -97.5f, 0.6f, 0.8f, 0.7f, 0.1f, 0.2f);
        River(net, "the rain", PassageKind.Tube, QuietFlow, new[] { W(223f, -90f, 0.5f, 8f, 1.7f, 4f), W(232f, -87.5f, 0.45f, 15f, 2.4f, 1f), W(246f, -84.5f, 0.43f, 21f, 2.8f, 1f), W(262f, -82f, 0.42f, 17f, 2.8f, 1f), W(273f, -78f, 0.4f, 8f, 2.6f, 2.4f) });
        var rain = net.Hall("the hall of rain", 248f, -1.9f, -84f, 29f, 21f, 40f, 0.5f);
        rain.fallZ = 0.16f;
        Pools(net, "the hall of rain", 220f, 276f, -106f, -62f, 0.43f);
        Drip(net, CaveStoneKind.Column, 241f, -4f, -95f, 2f, 40f);
        Drip(net, CaveStoneKind.Standing, 256.5f, -1f, -70.5f, 1.3f, 5.5f);
        Drip(net, CaveStoneKind.Standing, 259f, -1f, -69f, 0.8f, 3.6f);
        Block(net, 252f, 0.9f, -67.6f, 1.6f, 1f, 1.4f, 0.3f, 0.15f);
        River(net, "the last water", PassageKind.Tube, QuietFlow, new[] { W(273f, -78f, 0.4f, 8f, 2.6f, 2.4f), W(281f, -73f, 0.34f, 6.4f, 2.5f, 2.2f), W(290f, -65f, 0.27f, 6.2f, 2.5f, 2.3f), W(299f, -55.5f, 0.18f, 6.2f, 2.6f, 2.6f), W(311f, -48f, 0.1f, 6.6f, 2.7f, 3f), W(320f, -42f, 0.05f, 8f, 3f, 3.6f), W(326f, -38.6f, 0.03f, 11f, 3.4f, 5f), W(334f, -34f, Lake, 20f, 4f, 7f) });
        var over = new[] { (-31.3f, -100f, 16f), (-33f, -86f, 18f), (-35.5f, -72f, 17f), (-31f, -58f, 16f), (-22f, -40f, 26f), (-24f, -10f, 30f), (-40f, 22f, 26f) };
        var across = new PassagePoint[over.Length];
        for (int i = 0; i < over.Length; i++)
        {
            var at = OutOfTheHall(over[i].Item1, over[i].Item2);
            across[i] = W(at.x, at.z, Lake, over[i].Item3, 4.4f, 9f);
        }
        River(net, "the lake's water", PassageKind.Tube, 1.4f, across);
        net.Hall("the lake", 354.8f, -5f, 41.5f, 67f, 60f, 34f, 0.3f);
        Pools(net, "the lake", 326f, 440f, -46f, 100f, Lake);
        foreach (var p in new[] { new Vector3(-22f, 7.5f, -72f), new Vector3(-38f, 4.4f, -44f) })
        {
            var at = OutOfTheHall(p.x, p.z);
            Drip(net, CaveStoneKind.Column, at.x, -6f, at.z, p.y, 30f);
        }
    }

    static void Afoot(PassageNet net)
    {
        net.Add(OnFoot, PassageKind.Canyon, false, 1.2f, 0f, new[] { P(171f, -4.3f, -34f, 2.4f, 3f), P(181f, -4.2f, -30f, 1.8f, 2.8f), P(196f, -4.6f, -33f, 1.6f, 3f), P(212f, -5f, -26f, 1.7f, 3.2f), P(232f, -5.4f, -20f, 1.5f, 2.8f), P(247f, -5.6f, -7f, 1.7f, 2.6f), P(253f, -5.7f, 2f, 2f, 2.8f), P(256f, -5.8f, 6f, 2.4f, 3f) });
        net.Hall("the dry hall", 257f, -5.8f, 8f, 9f, 11f, 9f, 0.35f);
        net.Add("the way up under the arch", PassageKind.Tube, false, 1.2f, 0f, new[] { P(261f, -5.6f, 17f, 2.2f, 2.6f), P(270f, -5.4f, 34f, 2f, 2.3f), P(274f, -5.2f, 56f, 1.9f, 2.2f), P(271f, -4.6f, 80f, 1.8f, 2.1f), P(265f, -3.4f, 104f, 1.7f, 2.2f), P(266f, -1.8f, 126f, 1.7f, 2.2f), P(262f, 0.3f, 141f, 1.8f, 2.3f), P(256f, 1.15f, 147.3f, 1.9f, 2.3f), P(250.5f, 1.35f, 147.5f, 2f, 2.4f) });
        Mark(net, CaveMark.Torches, 172.8f, -4.2f, -33f);
        Mark(net, CaveMark.Torches, 256f, -5.6f, 13f);
        Mark(net, CaveMark.Cairn, 176f, -4.2f, -31.4f);
        Mark(net, CaveMark.Cairn, 252f, -5.6f, 1f);
        Mark(net, CaveMark.Cairn, 262f, -5.6f, 15.4f);
    }

    public static readonly RiverLanding[] Landings =
    {
        new() { name = "the shelf of the black glass", at = new Vector3(20f, 3.9f, -112.5f), horn = new Vector3(18.6f, 4.3f, -112.9f) },
        new() { name = "the bay of the wreck", at = new Vector3(88f, 3.9f, -98.5f), horn = new Vector3(85f, 4.2f, -98.6f) },
        new() { name = "the black beach", at = new Vector3(145f, 3.7f, -86.3f), horn = new Vector3(145f, 4.3f, -88.1f) },
        new() { name = "the shore in the rain", at = new Vector3(248f, 0.9f, -66.5f), horn = new Vector3(250.2f, 1.3f, -66.9f) },
    };

    public static readonly string[] RightWay = { Main, "the low roof", "the bay", Quiet, "the race", "the rain", "the last water", "the lake's water" };
    public static readonly string[] Rivers = { Main, "the low roof", "the bay", Loud, Quiet, "the race", "the rain", "the last water", "the lake's water", FallPool };

    public static readonly RiverDanger[] Dangers =
    {
        new() { name = "the mouth", way = Main, at = 78f }, new() { name = "the low roof", way = "the low roof", at = 5.5f }, new() { name = "the fall", way = Loud, at = 49f }, new() { name = "the race", way = "the race", at = 7f }, new() { name = "the last wave", way = "the race", at = 57f },
    };

    public static readonly RiverSign[] Signs =
    {
        new() { kind = RiverSignKind.Foam, of = "the mouth", from = 6f, till = 78f }, new() { kind = RiverSignKind.Drift, of = "the mouth", from = 14f, till = 78f }, new() { kind = RiverSignKind.Sound, of = "the mouth", from = 40f, till = 80f }, new() { kind = RiverSignKind.WetMark, of = "the mouth", from = 60f, till = 80f },
        new() { kind = RiverSignKind.Sound, of = "the low roof", from = -22f, till = 5.5f }, new() { kind = RiverSignKind.Draught, of = "the low roof", from = -14f, till = 10f }, new() { kind = RiverSignKind.WetMark, of = "the low roof", from = -10f, till = 5f }, new() { kind = RiverSignKind.Roof, of = "the low roof", from = -12f, till = 2f },
        new() { kind = RiverSignKind.Sound, of = "the fall", from = -62f, till = 49f }, new() { kind = RiverSignKind.Foam, of = "the fall", from = -14f, till = 47f }, new() { kind = RiverSignKind.Rope, of = "the fall", from = 8f, till = 41f, side = 1f }, new() { kind = RiverSignKind.Spray, of = "the fall", from = 22f, till = 49f },
        new() { kind = RiverSignKind.Sound, of = "the race", from = -26f, till = 60f }, new() { kind = RiverSignKind.Foam, of = "the race", from = -10f, till = 7f }, new() { kind = RiverSignKind.WetMark, of = "the race", from = -8f, till = 30f },
        new() { kind = RiverSignKind.Spray, of = "the last wave", from = 34f, till = 57f }, new() { kind = RiverSignKind.Sound, of = "the last wave", from = 20f, till = 57f },
    };

    public static Vector3 OutOfTheHall(float x, float z)
    {
        float a = x + 108f, b = z + 58f;
        return new Vector3(309.5f + (a + b) * HollowWayIn.Diagonal, 0f, 50f + (b - a) * HollowWayIn.Diagonal);
    }

    static float Luck(int i, int k) => GorgeNoise.Hash(i, k, 0, HollowWayIn.Seed + 333);

    static void River(PassageNet net, string name, PassageKind kind, float flow, PassagePoint[] points) => net.Add(name, kind, name != Loud && name != FallPool, 0.9f, 0f, points).flow = flow;

    static void Pools(PassageNet net, string name, float west, float east, float south, float north, float level) => net.pools.Add(new CavePool { name = name, west = west, east = east, south = south, north = north, level = level, deepest = level - 9f });

    static void Block(PassageNet net, float x, float y, float z, float halfX, float halfY, float halfZ, float turn, float tilt) => net.stones.Add(new CaveStone { kind = CaveStoneKind.Block, at = new Vector3(x, y, z), half = new Vector3(halfX, halfY, halfZ), turn = turn, tilt = tilt });

    static void Drip(PassageNet net, CaveStoneKind kind, float x, float y, float z, float round, float tall) => net.stones.Add(new CaveStone { kind = kind, at = new Vector3(x, y, z), half = new Vector3(round, tall, round) });

    static void Mark(PassageNet net, CaveMark mark, float x, float y, float z) => net.marks.Add(new CaveMarked { mark = mark, at = new Vector3(x, y, z), size = 1f });
}
