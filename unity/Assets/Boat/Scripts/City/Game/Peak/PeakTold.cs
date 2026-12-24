using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The city above the clouds as its people's talk knows it (TownTold): the thirty-two of its hanging side by the numbers they stand under (PeakFolk), with what they say in docs/design/cities/peak/says/hanging.txt; its places and streets as the walking page has them; the ten edges where a hand is held out to a stranger; its day by cloud and wind; and the weather, for whoever lives over the clouds has the storm under them and no rain at all.
public static class PeakTold
{
    const AgeBand Old = AgeBand.Old, Child = AgeBand.Child;

    public const int Orrel = 0, Tamsa = 1, Hesk = 2, Bram = 3, Yssa = 4, Corm = 5, Mirrit = 6, Pip = 7, Asp = 8, Dessa = 9, Tolm = 10, Hild = 11, Ebba = 12, Vey = 13, Ismer = 14, Fenn = 15, Jory = 16, Sabel = 17, Reader = 18, Ilse = 19, Dorr = 20, Mina = 21, Seld = 22, Lark = 23, Wren = 24, Ruen = 25, Ansa = 26, Garrow = 27, Neve = 28, Osk = 29, Kett = 30, Teo = 31;

    static readonly TownTold.One[] People =
    {
        new("Orrel", Job.Cook, "lift keeper"), new("Tamsa", Job.Weaver, "brake hand"), new("Hesk", Job.Gatherer, "carrier"), new("Bram", Job.Gatherer, "carrier"),
        new("Yssa", Job.Fisher, "net keeper"), new("Corm", Job.Elder, "cloud watcher", Old), new("Mirrit", Job.Boatwright, "kite maker"), new("Pip", Job.Child, "child on a line", Child),
        new("Asp", Job.Child, "child on a line", Child), new("Dessa", Job.Fisher, "net keeper"), new("Tolm", Job.Elder, "rope maker", Old), new("Hild", Job.Grower, "goat keeper"),
        new("Ebba", Job.Elder, "helper", Old), new("Vey", Job.Gatherer, "carrier"), new("Ismer", Job.Elder, "listener", Old), new("Fenn", Job.Fisher, "water keeper"),
        new("Jory", Job.Cook, "step sweeper"), new("Sabel", Job.Gatherer, "carrier"), new("Reader", Job.Elder, "cloud watcher", Old), new("Ilse", Job.Boatwright, "kite maker"),
        new("Dorr", Job.Cook, "buyer"), new("Mina", Job.Weaver, "cloth weaver"), new("Seld", Job.Weaver, "cloud watcher"), new("Lark", Job.Child, "child on a line", Child),
        new("Wren", Job.Child, "child on a line", Child), new("Ruen", Job.Fisher, "net keeper"), new("Ansa", Job.Weaver, "cloth weaver"), new("Garrow", Job.Cook, "brake hand"),
        new("Neve", Job.Fisher, "net keeper"), new("Osk", Job.Grower, "goat keeper"), new("Kett", Job.Weaver, "rope looker"), new("Teo", Job.Child, "child on a line", Child),
    };

    static readonly (TalkSpotKind, Vector2)[] Spots =
    {
        (TalkSpotKind.Market, new(95f, 85f)), (TalkSpotKind.Quay, new(156f, 87f)), (TalkSpotKind.Great, new(29f, 111f)), (TalkSpotKind.Well, new(98.25f, 92.8f)), (TalkSpotKind.Inn, new(87.8f, 93.6f)),
        (TalkSpotKind.Yard, new(98.6f, 63f)), (TalkSpotKind.Gate, new(58f, 103f)),
    };

    static readonly (string, float, Vector2[])[] Streets =
    {
        ("the lift's head", 1.6f, new Vector2[] { new(168f, 92f), new(146.5f, 92.3f) }),
        ("the plank street", 1.35f, new Vector2[] { new(147.5f, 92.3f), new(141.4f, 92.3f), new(136.4f, 92.3f), new(130.6f, 92.3f), new(123.4f, 92.5f), new(112.4f, 92.8f) }),
        ("the market", 1.6f, new Vector2[] { new(113f, 92.6f), new(84f, 92.6f) }),
        ("the hollow", 1.1f, new Vector2[] { new(84.6f, 91.8f), new(80.6f, 94.6f), new(77f, 98.4f), new(66f, 101.6f), new(58.6f, 104.5f) }),
        ("the dark stair", 0.7f, new Vector2[] { new(58.6f, 104.5f), new(48f, 110.5f), new(35.6f, 111.2f) }),
        ("the Lip", 1.6f, new Vector2[] { new(35.6f, 111.2f), new(22.6f, 111.2f) }),
        ("the kite bridge", 0.8f, new Vector2[] { new(97.4f, 92.6f), new(97.4f, 79.4f), new(97.4f, 77.4f), new(98.8f, 67f) }),
        ("the west gallery", 0.9f, new Vector2[] { new(59f, 99.4f), new(56.6f, 95.8f), new(44.4f, 95.2f) }),
    };

    static readonly TownTold.Edge[] Edges =
    {
        new("where the basket stops", new(154f, 4.1f, 86.6f), Orrel, Tamsa), new("the first landing of the plank street", new(134f, 7.4f, 92.3f), Jory), new("the head of the plank street", new(121.5f, 12.1f, 92.4f), Ismer),
        new("the market's rim", new(101.5f, 12.1f, 83.4f), Dorr, Ilse), new("the kite bridge's end", new(98.7f, 17.05f, 65.6f), Mirrit), new("the reader's bridge's end", new(62.4f, 27f, 73f), Reader),
        new("the way out on the Lip", new(32f, 20.1f, 111f), Ansa, Seld), new("the goats' ledge over the cleft", new(123f, 24.1f, 94.4f), Kett), new("the nether row", new(71f, 7.05f, 91.8f), Fenn), new("the hung row", new(145f, 17f, 94f), Vey),
    };

    static readonly TownDay Day = new(new[] { Vey, Sabel },
        new TownStretch("the dark hours", 0f, PlaceHour.Dusk, new[] { Corm, Seld, Reader, Ebba, Vey }),
        new TownStretch("before light, up with the nets", 3.5f, PlaceHour.Dawn, new[] { Yssa, Neve, Mina, Dessa, Fenn, Seld, Reader, Orrel, Tamsa, Kett, Vey, Ebba }),
        new TownStretch("the basket and the market", 6.75f, PlaceHour.Dawn),
        new TownStretch("noon, when they sleep tied", 11.75f, PlaceHour.Noon, null, true),
        new TownStretch("the afternoon", 13.5f, PlaceHour.Noon),
        new TownStretch("the pour and the evening", 16.75f, PlaceHour.Dusk),
        new TownStretch("the night at the Lip", 20.5f, PlaceHour.Dusk, new[] { Corm, Seld, Lark, Ansa, Reader, Ebba, Vey, Ismer, Ruen, Garrow, Tamsa }, true));

    public const float RopeClear = 3.4f;
    public static readonly Vector3 IsmerAside = new(112.4f, 12.1f, 91.9f);

    static bool InTheRopesWay(PlacePerson p) => RopeGround.One(0, p.at, 0f).Off(0f, 0.6f) < RopeClear;

    public static List<TownPerson> ClearOfTheRope(IReadOnlyList<TownPerson> hour) => hour.Where(p => p.Walks || p.who.number == Ismer || !InTheRopesWay(p.who)).Select(p => p.who.number == Ismer ? new TownPerson(new PlacePerson(IsmerAside, p.who.turn, p.who.pose, p.who.number, p.who.tall, p.who.cloth, p.who.old, p.who.dress)) : p).ToList();

    public static TalkSign OverTheClouds(TalkSign atSea) => atSea is TalkSign.Rain or TalkSign.Fog ? TalkSign.Fair : atSea;

    public static readonly TownTold Told = new()
    {
        village = 3, seed = 321, key = PeakHanging.Key, cast = PeopleLines.OverTheClouds, voice = "peak", name = "the city above the clouds", people = People, spots = Spots, streets = Streets, edges = Edges, day = Day,
        lookout = new(24.5f, 20.05f, 111f), lookoutWithin = 2.6f, lookoutDeed = "lip", liftDeed = "basket", fellDeed = "fell", weather = OverTheClouds,
        settings = new TalkSettings { handHolds = true, saysWhereTheyLive = false, ownLines = 3, hereMetres = 14f, reachMetres = 13f, arriveMetres = 14f, shortLegMetres = 9f, markMetres = 24f },
    };
}
