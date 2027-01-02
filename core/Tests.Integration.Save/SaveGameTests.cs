using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The save as a plain snapshot (B173): a save of each version from 1 to 26 (the water aboard and the sea anchor from 18, B331; every boat from 19, B335; the game that wrote it from 20, B337; the chance moment from 21, B289; the patches from 22, X17; the crew's chart from 23, H12; the islands' seed and whether a great city was laid from 24, C75; whether the home island was the grown one from 25, C160; the ice the players broke from 26, W07), written as the code of its day wrote it (the old format, kept here as the fields each version had), loads to the same snapshot through SaveGame as through the old PauseMenu.Parse (kept here too), and to the game it held; and a save goes through the stores whole, its backup kept, written byte for byte as the old PauseMenu.Write wrote it.
public class SaveGameTests
{
    static readonly ISaveFormat Json = new SaveJson();

    sealed class Node
    {
        public readonly List<(string key, object value)> fields = new();

        public Node Add(string key, object value)
        {
            fields.Add((key, value));
            return this;
        }
    }

    static Node V3(Vector3 v) => new Node().Add("x", v.x).Add("y", v.y).Add("z", v.z);

    static Node V2(Vector2 v) => new Node().Add("x", v.x).Add("y", v.y);

    static Node Q(Quaternion q) => new Node().Add("x", q.x).Add("y", q.y).Add("z", q.z).Add("w", q.w);

    static void Pretty(StringBuilder r, object value, int depth)
    {
        string pad = new string(' ', depth * 4), inner = new string(' ', depth * 4 + 4);
        switch (value)
        {
            case bool b: r.Append(b ? "true" : "false"); break;
            case int i: r.Append(i); break;
            case long l: r.Append(l); break;
            case float f: r.Append(SaveJson.Number(f)); break;
            case double d: r.Append(SaveJson.Number(d)); break;
            case string s: r.Append('"').Append(s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n")).Append('"'); break;
            case object[] a:
                if (a.Length == 0) { r.Append("[]"); break; }
                r.Append("[\n");
                for (int i = 0; i < a.Length; i++)
                {
                    r.Append(inner);
                    Pretty(r, a[i], depth + 1);
                    r.Append(i + 1 < a.Length ? ",\n" : "\n");
                }
                r.Append(pad).Append(']');
                break;
            case Node n:
                r.Append("{\n");
                for (int i = 0; i < n.fields.Count; i++)
                {
                    r.Append(inner).Append('"').Append(n.fields[i].key).Append("\": ");
                    Pretty(r, n.fields[i].value, depth + 1);
                    r.Append(i + 1 < n.fields.Count ? ",\n" : "\n");
                }
                r.Append(pad).Append('}');
                break;
        }
    }

    static string Text(Node n)
    {
        var r = new StringBuilder();
        Pretty(r, n, 0);
        return r.ToString();
    }

    const string IceText = "1;b,-105952,30,24,2400.5,77";
    const double FreakMet = 1712.5;
    const double FreakStormed = 905.25;
    const double World = 1234.5, GustAt = 1300.25, LoomSince = 1100.75, PulledAt = 900.5, CanoeLogsAt = 1200.25, CanoeLumpsAt = 1210.75;
    const string When = "2026-11-20T09:15:00";
    const long ChancePlace = 3L;
    const int BitesHarmless = 4;
    const double ChanceBegan = 1220.5;
    const double ChanceSettles = 1265.0;
    const string ShipPatches = "AQGEegAAAAAAAAAA_patches-as-PatchPack-writes-them";
    const string CrewChart = "chart 2\ncrew 120.5 0 0 0\nspan 2 100 -50 0 1 2040\ntrack\n";
    const string ThePegs = "41 Raft";
    const string BroughtThere = "towns 1\ncame 0 1 12 12 0 0\nlaid 0 0 2 2 12 12 ann\n";
    const string ShoresTold = "shores 1\ntold 1 3 9 0 0 4000 100 4 1 0 downs smoke from farm chimneys\nthing 4 1 3 9 2000 50 12 \n";
    const string HerStory = "1;GREYLAG;bells,knot;0;0;";
    const string AsksSaid = "asks 3\nday 2\nplace 1 311 0 0\npurse 'ann 21\njobs 1 2 0\n";
    const double GotAt = 1234.5;
    const long Island = 528280977412L;
    static readonly Vector3 RaftAt = new(101.5f, 0.25f, -42.75f), Feet = new(0.3f, 0.02f, -0.4f), Standing = new(5f, 1f, 6f);
    static readonly Vector3 AnchorStone = new(9f, -3f, 10f), CrewStanding = new(11f, 1f, 12f), CrewFeet = new(0.2f, 0.02f, 0.6f), NewMastAt = new(20f, 1f, 30f);
    static readonly Vector3[] PartAt = { new(7f, 0.5f, 8f), new(7.5f, 0.5f, 8.5f) };
    static readonly Vector3[] LooseAt = { new(3f, 0.4f, -2f), new(-1.25f, 2.1f, 4f), new(0.5f, 0.1f, 0.75f) };
    static readonly Quaternion RaftTurn = new(0f, 0.3420201f, 0f, 0.9396926f), NewMastTurn = new(0f, 0.7071068f, 0f, 0.7071068f);
    static readonly Quaternion[] PartTurn = { new(0.1f, 0.2f, 0.3f, 0.9273618f), new(0f, 0f, 0f, 1f) };
    static readonly Vector2 GustPlace = new(12.5f, -7f);
    const int LiesUp = 2;
    static readonly Vector3 OwnRaftAt = new(310.5f, 0.25f, -42f);
    static readonly Vector3 ShipAt = new(120.25f, 0.5f, 380.75f);
    static readonly Vector3 ShipCone = new(150.5f, -2f, 410.25f);
    static readonly Vector3 CanoeAt = new(-310.5f, 0.25f, 520.75f);
    static readonly int[] LooseKinds = { 2, 3, 5 };

    static PaceSettings Pace()
    {
        var p = PaceSettings.Default;
        p.dayMinutes = 10f;
        p.weatherPace = 2f;
        p.weatherStart = 1234.5;
        p[Storms.StormDays] = 2.5f;
        p[Storms.StormMinutes] = 5f;
        p[Storms.SignMinutes] = 8f;
        p[Storms.QuietDays] = 0.5f;
        p[WorldRadius.Km] = WorldShapes.EarthKm;
        return p;
    }

    static Node OldPace(int version)
    {
        var p = Pace();
        var n = new Node().Add("dayMinutes", p.dayMinutes).Add("startHour", p.startHour).Add("weatherPace", p.weatherPace).Add("weatherStart", p.weatherStart);
        if (version < 8)
            foreach (var s in new[] { Storms.StormDays, Storms.StormMinutes, Storms.SignMinutes, Storms.QuietDays }) n.Add(s.name, p[s]);
        return n;
    }

    static string OldSave(int version)
    {
        var castaway = new Node().Add("begun", true).Add("done", true).Add("storm", true).Add("mast", true);
        if (version >= 4) castaway.Add("breeze", true);
        if (version >= 5) castaway.Add("gusted", true).Add("gustHad", true).Add("gustAt", GustAt).Add("gustPlace", V2(GustPlace));
        castaway.Add("logs", 4).Add("partAt", new object[] { V3(PartAt[0]), V3(PartAt[1]) }).Add("partTurn", new object[] { Q(PartTurn[0]), Q(PartTurn[1]) }).Add("partLaid", new object[] { true, false });
        var n = new Node().Add("version", version).Add("when", When).Add("world", World).Add("hourShift", 1.25f).Add("raftThere", true)
            .Add("raftAt", V3(RaftAt)).Add("raftTurn", Q(RaftTurn)).Add("sailSet", 0.5f).Add("sheet", 60f).Add("aboard", true)
            .Add("feet", V3(Feet)).Add("standing", V3(Standing)).Add("yaw", 33.5f).Add("castaway", castaway);
        if (version >= 2)
        {
            var mate = new Node().Add("id", "abc").Add("aboard", true).Add("feet", V3(CrewFeet)).Add("standing", V3(CrewStanding)).Add("yaw", 90f);
            if (version >= 15) mate.Add("ownRaft", 2);
            if (version >= 17) mate.Add("onShip", true);
            if (version >= 19) mate.Add("boat", "Village canoe");
            n.Add("anchorOut", 12.5f).Add("anchorStone", V3(AnchorStone)).Add("anchorOnBed", true).Add("crew", new object[] { mate });
        }
        if (version >= 3) n.Add("tiedTo", 2).Add("tieLength", 3.5f);
        if (version >= 4) n.Add("pace", OldPace(version));
        if (version >= 8)
        {
            var kept = new List<object>();
            foreach (var k in Pace().Kept()) kept.Add(new Node().Add("name", k.name).Add("value", k.value));
            n.Add("weather", kept.ToArray());
        }
        if (version >= 5)
            n.Add("mastBroken", true).Add("spareGone", true).Add("newMastUsed", true).Add("newMastMoved", true)
                .Add("newMastAt", V3(NewMastAt)).Add("newMastTurn", Q(NewMastTurn));
        if (version >= 6)
        {
            var loose = new List<object>();
            for (int i = 0; i < LooseKinds.Length; i++)
            {
                var l = new Node().Add("kind", version >= 10 && i == 2 ? 7 : LooseKinds[i]).Add("state", i).Add("slot", i == 1 ? 5 : -1);
                if (version >= 7) l.Add("moved", i != 2);
                l.Add("at", V3(LooseAt[i])).Add("turn", Q(PartTurn[i % 2]));
                if (version >= 9) l.Add("flame", 0.25f * i);
                if (version >= 19) l.Add("boat", i == 1 ? "Village canoe" : "");
                if (version >= 38) l.Add("gotAt", GotAt + i);
                if (version >= 46) l.Add("wet", i == 1);
                if (version >= 54) l.Add("takenUp", TakenUp);
                loose.Add(l);
            }
            n.Add("loose", loose.ToArray()).Add("pulls", new object[] { new Node().Add("island", Island).Add("stand", 3).Add("at", PulledAt) });
        }
        if (version >= 7) n.Add("raftCloth", 1).Add("loomSince", LoomSince).Add("loomWoven", 5);
        if (version >= 12) n.Add("canoeLogs", 2).Add("canoeLumps", 3).Add("canoeLogsAt", CanoeLogsAt).Add("canoeLumpsAt", CanoeLumpsAt);
        if (version >= 13)
        {
            var own = new Node().Add("owner", "client 1").Add("raft", 1).Add("at", V3(OwnRaftAt)).Add("turn", Q(PartTurn[0]));
            if (version >= 16) own.Add("tiedTo", 3).Add("tieLength", 4.5f);
            if (version >= 18) own.Add("water", 0.25f);
            if (version >= 19) own.Add("cloth", 1).Add("mastBroken", true).Add("sailSet", 0.75f).Add("sheet", 30f).Add("rudder", -8f).Add("anchorOut", 6.5f).Add("anchorStone", V3(AnchorStone)).Add("anchorOnBed", true);
            if (version >= 45) own.Add("sand", LiesUp);
            n.Add("ownRafts", new object[] { own });
        }
        if (version >= 14) n.Add("rudder", 12.5f);
        if (version >= 15) n.Add("aboardOwn", 1);
        if (version >= 17)
            n.Add("shipLaid", true).Add("shipAt", V3(ShipAt)).Add("shipTurn", Q(PartTurn[1])).Add("shipSets", new object[] { 1f, 0.5f, 0f })
                .Add("shipSheets", new object[] { 45f, 60f, 38f }).Add("shipTiedTo", 4).Add("shipTieLength", 6.5f).Add("aboardShip", true);
        if (version >= 18) n.Add("raftWater", 0.5f).Add("shipWater", 20f).Add("shipConeOut", 36f).Add("shipCone", V3(ShipCone));
        if (version >= 19)
            n.Add("canoeLaid", true).Add("canoeAt", V3(CanoeAt)).Add("canoeTurn", Q(PartTurn[0])).Add("shipAnchorOut", 9.5f).Add("shipAnchorStone", V3(AnchorStone)).Add("shipAnchorOnBed", true)
                .Add("lashings", new object[] { new Node().Add("keep", "Own raft 1").Add("join", "Own raft 2").Add("beams", 2) }).Add("aboardBoat", "Village canoe");
        if (version >= 20) n.Add("game", "0.0.12");
        if (version >= 21)
        {
            var waiting = new Node().Add("kind", (int)ChanceKind.ChafedLine).Add("place", ChancePlace).Add("began", ChanceBegan);
            if (version >= 33) waiting.Add("settles", ChanceSettles);
            var chance = new Node().Add("waiting", waiting).Add("quietUntil", ChanceBegan + ChanceBook.Gap);
            if (version >= 31) chance.Add("bitesHarmless", BitesHarmless);
            n.Add("chance", chance);
        }
        if (version >= 22)
            n.Add("patches", new object[] { new Node().Add("thing", "the ship").Add("state", ShipPatches).Add("dials", new object[] { new Node().Add("name", "catches").Add("value", 2f) }) });
        if (version >= 23) n.Add("chart", CrewChart);
        if (version >= 24) n.Add("islandsSeed", 13).Add("cityLaid", true);
        if (version >= 25) n.Add("homeGrown", true);
        if (version >= 26) n.Add("ice", IceText);
        if (version >= 27) n.Add("freakWaves", new object[] { version >= 35 ? new Node().Add("boat", "Ship").Add("at", FreakMet).Add("stormed", FreakStormed).Add("sign", FreakSign) : version >= 33 ? new Node().Add("boat", "Ship").Add("at", FreakMet).Add("stormed", FreakStormed) : new Node().Add("boat", "Ship").Add("at", FreakMet) });
        if (version >= 28) n.Add("shipBattened", true);
        if (version >= 29) n.Add("shipHoled", ShipHoled);
        if (version >= 30) n.Add("canoeTiedTo", CanoeTiedTo).Add("canoeTieLength", CanoeTieLength).Add("canoeWater", CanoeWater).Add("canoeAnchorOut", CanoeAnchorOut).Add("canoeAnchorStone", V3(CanoeAnchorStone)).Add("canoeAnchorOnBed", true);
        if (version >= 32) n.Add("chafedLines", new object[] { new Node().Add("boat", "Ship").Add("mast", 1).Add("chafe", ChafeWorn).Add("parted", true).Add("knots", 2) });
        if (version >= 34)
        {
            n.Add("iceAboard", new object[] { new Node().Add("boat", "Ship").Add("bay", "lower deck").Add("size", V3(IceSize)).Add("worn", IceWorn).Add("rounded", IceRounded).Add("wrap", 1).Add("wraps", 9).Add("covered", true) });
            n.Add("iceTaken", new object[] { new Node().Add("piece", IcePiece).Add("blocks", 2) });
        }
        if (version >= 35) n.Add("rogues", RoguesRunning);
        if (version >= 36) n.Add("shipStory", HerStory);
        if (version >= 37) n.Add("handsLearnt", 1);
        if (version >= 38) n.Add("asks", AsksSaid);
        if (version >= 39) n.Add("spoken", SpokenLines);
        if (version >= 40) n.Add("song", TheSong);
        if (version >= 41) n.Add("newHome", TheNewHome);
        if (version >= 42) n.Add("carried", TheCarried);
        if (version >= 43) n.Add("ruin", TheRuin);
        if (version >= 44) n.Add("shores", ShoresTold);
        if (version >= 45) n.Add("farTowns", BroughtThere);
        if (version >= 47) n.Add("railPegs", ThePegs);
        if (version >= 45) n.Add("raftSand", LiesUp);
        if (version >= 46) n.Add("firstDayWaits", true);
        if (version >= 47) n.Add("wings", TheWings);
        if (version >= 48) n.Add("between", TheCoal);
        if (version >= 49) n.Add("bridges", TheBridges);
        if (version >= 50) n.Add("seaLion", TheSeaLion);
        if (version >= 51) n.Add("hens", TheHens);
        if (version >= 52) n.Add("along", TheAlong);
        if (version >= 53) n.Add("lastBoat", TheLastBoat);
        if (version >= 53) n.Add("nightWaits", TheNightWaits);
        if (version >= 54) n.Add("wall", TheWall);
        if (version >= 55) n.Add("hoursHad", TheHours);
        if (version >= 56) n.Add("dam", TheLake);
        return Text(n);
    }

    static SaveGame Expected(int version)
    {
        var e = new SaveGame
        {
            version = version,
            when = When,
            world = World,
            hourShift = 1.25f,
            raftThere = true,
            raftAt = RaftAt,
            raftTurn = RaftTurn,
            sailSet = 0.5f,
            sheet = 60f,
            aboard = true,
            feet = Feet,
            standing = Standing,
            yaw = 33.5f,
            castaway = new SaveGame.Beginning { begun = true, done = true, storm = true, mast = true, logs = 4, partAt = PartAt, partTurn = PartTurn, partLaid = new[] { true, false } },
        };
        if (version >= 4) e.castaway.breeze = true;
        if (version >= 5)
        {
            e.castaway.gusted = e.castaway.gustHad = true;
            e.castaway.gustAt = GustAt;
            e.castaway.gustPlace = GustPlace;
        }
        if (version >= 2)
        {
            e.anchorOut = 12.5f;
            e.anchorStone = AnchorStone;
            e.anchorOnBed = true;
            e.crew.Add(new SaveGame.CrewPlace { id = "abc", aboard = true, feet = CrewFeet, standing = CrewStanding, yaw = 90f, ownRaft = version >= 15 ? 2 : -1, onShip = version >= 17 });
        }
        if (version >= 3)
        {
            e.tiedTo = 2;
            e.tieLength = 3.5f;
        }
        if (version >= 4)
        {
            var p = Pace();
            if (version < 8)
            {
                var only = new PaceSettings { dayMinutes = p.dayMinutes, startHour = p.startHour, weatherPace = p.weatherPace, weatherStart = p.weatherStart };
                foreach (var s in Storms.Weather.Settings) only[s] = p[s];
                p = only;
            }
            e.pace = p.Record;
            e.weather = p.Kept();
        }
        if (version >= 5)
        {
            e.mastBroken = e.spareGone = e.newMastUsed = e.newMastMoved = true;
            e.newMastAt = NewMastAt;
            e.newMastTurn = NewMastTurn;
        }
        if (version >= 6)
        {
            for (int i = 0; i < LooseKinds.Length; i++)
                e.loose.Add(new LooseSaved { kind = version >= 10 && i == 2 ? 7 : LooseKinds[i], state = i, slot = i == 1 ? 5 : -1, moved = version < 7 || i != 2, at = LooseAt[i], turn = PartTurn[i % 2], flame = version >= 9 ? 0.25f * i : 0f, gotAt = version >= 38 ? GotAt + i : 0.0, wet = version >= 46 && i == 1, takenUp = version >= 54 ? TakenUp : "" });
            e.pulls.Add(new FlaxPull { island = Island, stand = 3, at = PulledAt });
        }
        if (version >= 7)
        {
            e.raftCloth = 1;
            e.loomWoven = 5;
        }
        if (version >= 12)
        {
            e.canoeLogs = 2;
            e.canoeLumps = 3;
            e.canoeLogsAt = CanoeLogsAt;
            e.canoeLumpsAt = CanoeLumpsAt;
        }
        if (version >= 13) e.ownRafts.Add(new SaveGame.OwnRaft { owner = "client 1", raft = 1, at = OwnRaftAt, turn = PartTurn[0], tiedTo = version >= 16 ? 3 : -1, tieLength = version >= 16 ? 4.5f : 0f, water = version >= 18 ? 0.25f : 0f });
        if (version >= 19)
        {
            var o = e.ownRafts[0];
            o.cloth = 1;
            o.mastBroken = true;
            o.sailSet = 0.75f;
            o.sheet = 30f;
            o.rudder = -8f;
            o.anchorOut = 6.5f;
            o.anchorStone = AnchorStone;
            o.anchorOnBed = true;
            e.crew[0].boat = "Village canoe";
            e.loose[1].boat = "Village canoe";
            e.canoeLaid = true;
            e.canoeAt = CanoeAt;
            e.canoeTurn = PartTurn[0];
            e.shipAnchorOut = 9.5f;
            e.shipAnchorStone = AnchorStone;
            e.shipAnchorOnBed = true;
            e.lashings.Add(new SaveGame.Lashing { keep = "Own raft 1", join = "Own raft 2", beams = 2 });
            e.aboardBoat = "Village canoe";
        }
        if (version >= 14) e.rudder = 12.5f;
        if (version >= 15) e.aboardOwn = 1;
        if (version >= 17)
        {
            e.shipLaid = e.aboardShip = true;
            e.shipAt = ShipAt;
            e.shipTurn = PartTurn[1];
            e.shipSets.AddRange(new[] { 1f, 0.5f, 0f });
            e.shipSheets.AddRange(new[] { 45f, 60f, 38f });
            e.shipTiedTo = 4;
            e.shipTieLength = 6.5f;
        }
        if (version >= 18)
        {
            e.raftWater = 0.5f;
            e.shipWater = 20f;
            e.shipConeOut = 36f;
            e.shipCone = ShipCone;
        }
        if (version >= 20) e.game = "0.0.12";
        if (version >= 21) e.chance = new ChanceShared { waiting = new ChanceMoment { kind = (int)ChanceKind.ChafedLine, place = ChancePlace, began = ChanceBegan, settles = version >= 33 ? ChanceSettles : 0.0 }, quietUntil = ChanceBegan + ChanceBook.Gap, bitesHarmless = version >= 31 ? BitesHarmless : 0 };
        if (version >= 22) e.patches.Add(new SaveGame.PatchesSaved { thing = "the ship", state = ShipPatches, dials = { new PaceRecord.Named { name = "catches", value = 2f } } });
        if (version >= 23) e.chart = CrewChart;
        if (version >= 24)
        {
            e.islandsSeed = 13;
            e.cityLaid = true;
        }
        if (version >= 25) e.homeGrown = true;
        if (version >= 26) e.ice = IceText;
        if (version >= 27) e.freakWaves = new List<FreakWaves.Met> { new FreakWaves.Met { boat = "Ship", at = FreakMet, stormed = version >= 33 ? FreakStormed : 0.0, sign = version >= 35 ? FreakSign : 0f } };
        if (version >= 28) e.shipBattened = true;
        if (version >= 29) e.shipHoled = ShipHoled;
        if (version >= 30)
        {
            e.canoeTiedTo = CanoeTiedTo;
            e.canoeTieLength = CanoeTieLength;
            e.canoeWater = CanoeWater;
            e.canoeAnchorOut = CanoeAnchorOut;
            e.canoeAnchorStone = CanoeAnchorStone;
            e.canoeAnchorOnBed = true;
        }
        if (version >= 32) e.chafedLines = new List<ChafeSaved> { new ChafeSaved { boat = "Ship", mast = 1, chafe = ChafeWorn, parted = true, knots = 2 } };
        if (version >= 34)
        {
            e.iceAboard = new List<IceSaved> { new IceSaved { boat = "Ship", bay = "lower deck", size = IceSize, worn = IceWorn, rounded = IceRounded, wrap = 1, wraps = 9, covered = true } };
            e.iceTaken = new List<IceTakenSaved> { new IceTakenSaved { piece = IcePiece, blocks = 2 } };
        }
        if (version >= 35) e.rogues = RoguesRunning;
        if (version >= 36) e.shipStory = HerStory;
        if (version >= 37) e.handsLearnt = 1;
        if (version >= 38) e.asks = AsksSaid;
        if (version >= 39) e.spoken = SpokenLines;
        if (version >= 40) e.song = TheSong;
        if (version >= 41) e.newHome = TheNewHome;
        if (version >= 42) e.carried = TheCarried;
        if (version >= 43) e.ruin = TheRuin;
        if (version >= 44) e.shores = ShoresTold;
        if (version >= 45) e.farTowns = BroughtThere;
        if (version >= 47) e.railPegs = ThePegs;
        if (version >= 45) e.raftSand = e.ownRafts[0].sand = LiesUp;
        if (version >= 46) e.firstDayWaits = true;
        if (version >= 47) e.wings = TheWings;
        if (version >= 48) e.between = TheCoal;
        if (version >= 49) e.bridges = TheBridges;
        if (version >= 50) e.seaLion = TheSeaLion;
        if (version >= 51) e.hens = TheHens;
        if (version >= 52) e.along = TheAlong;
        if (version >= 53) e.lastBoat = TheLastBoat;
        if (version >= 53) e.nightWaits = TheNightWaits;
        if (version >= 54) e.wall = TheWall;
        if (version >= 55) e.hoursHad = TheHours;
        if (version >= 56) e.dam = TheLake;
        e.loomSince = version >= 7 ? LoomSince : World;
        return Loaded(e);
    }

    static SaveGame OldParse(string json, out string problem)
    {
        problem = null;
        SaveGame save;
        try { save = string.IsNullOrWhiteSpace(json) ? null : Json.Read(json); }
        catch (System.Exception) { save = null; }
        if (save == null || save.version <= 0) { problem = "The save will not read"; return null; }
        if (save.version > SaveGame.Version) { problem = "Saved by a newer version"; return null; }
        save.crew ??= new List<SaveGame.CrewPlace>();
        save.loose ??= new List<LooseSaved>();
        save.pulls ??= new List<FlaxPull>();
        save.ownRafts ??= new List<SaveGame.OwnRaft>();
        save.shipSets ??= new List<float>();
        save.shipSheets ??= new List<float>();
        save.patches ??= new List<SaveGame.PatchesSaved>();
        save.chart ??= "";
        if (save.version < 7) save.loomSince = save.world;
        var pace = new PaceSettings { dayMinutes = save.pace.dayMinutes, startHour = save.pace.startHour, weatherPace = save.pace.weatherPace, weatherStart = save.pace.weatherStart }.WithKept(save.weather);
        if (save.version < 8) pace = PaceSettings.FromJson(PaceSettings.Inside(json, "pace"), pace, out _, true);
        if (pace.KindGiven(Storms.Weather) && !json.Contains("worldRadiusKm")) pace[WorldRadius.Km] = WorldShapes.EarthKm;
        save.pace = pace.Record;
        save.weather = pace.Kept();
        return save;
    }

    static PaceSettings PaceOf(SaveGame save) => PaceSettings.Of(save.pace, save.weather);

    static SaveGame Loaded(SaveGame save)
    {
        var pace = PaceOf(save);
        save.pace = pace.Record;
        save.weather = pace.Kept();
        return save;
    }

    static string OldBackupOf(string path) => Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + ".bak");

    static void OldWrite(string path, SaveGame save)
    {
        string tmp = path + ".tmp";
        File.WriteAllText(tmp, Json.Write(save));
        if (File.Exists(path))
        {
            if (OldParse(File.ReadAllText(path), out _) != null) File.Copy(path, OldBackupOf(path), true);
            File.Delete(path);
        }
        File.Move(tmp, path);
    }

    static string Hash(string text)
    {
        using var sha = SHA256.Create();
        var h = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
        var r = new StringBuilder();
        for (int i = 0; i < 6; i++) r.Append(h[i].ToString("x2"));
        return r.ToString();
    }

    [Test]
    public void TheNewHomesDeedsAreKeptWordForWord()
    {
        const string deeds = TheNewHome;
        var kept = SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, newHome = deeds }), Json, out _);
        Assert.AreEqual(deeds, kept.newHome);
        Assert.IsTrue(RisingDeeds.TryRead(kept.newHome, out var read));
        Assert.AreEqual(deeds, read.Text);
    }

    const string TheNewHome = "rising1;0;-1;5000:-1;6200.25:4,7400:1";

    const string TheCarried = "aboard1;0,0,2,2,2,1:100.25:160.5,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0;0,0,77.25,1,9;1,0,1234.5;42000,300,50.5;-1,41000.5,20,1,0";
    const string TheHours = "812.25:0,1100.5:6.5", TheWall = "1 9 2 40.5 1 0 -1 -1 -1 -1", TakenUp = "3 1 9000 -40 mangrove me", TheNightWaits = "-3.25", TheLastBoat = "1 1 3 1 1 0 1000.5 1700 1100 1101 1 2 3 4 1.3 0 0", TheAlong = "along 1\nspoken keo-rock-1 3\n", TheHens = "1 2 0 1 1000.5 1240.1", TheSong = "song1;2 3@17;;-1;0;0;4;1", TheRuin = "v1:030333300", TheBridges = "bridges 1|0.4,1,0,120.5|1,0,0,-1", TheWings = "4 -1 -4210.5 0.25 311 -1.25 9|0 -1 0 0 0 0 0", TheCoal = "1|0 1 1 139 1.8 261.3 139 1.8 261.3", TheSeaLion = "1 3 77 3 1000.1 1240.1 0 8.8 0 8.8 0 8.8 0 -10.2 0 7 0 3.1 0 11 0 -1 -1 0 0|-1 4.5 0.3 9.25";
    const string TheLake = "dam 1 26.4 0.5 1.2 71 0";

    [Test]
    public void TheOldSongIsKeptAndACrewWithNoneOfItHasTheSaveItHadBefore()
    {
        var kept = SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, song = TheSong }), Json, out _);
        Assert.AreEqual(TheSong, kept.song);
        StringAssert.Contains(TheSong, Json.Write(kept));
        string whole = SaveJson.Text(new SaveGame { world = 5.0 }), plain = Json.Write(new SaveGame { world = 5.0 });
        StringAssert.DoesNotContain("song", plain);
        StringAssert.DoesNotContain("newHome", plain);
        StringAssert.DoesNotContain("carried", plain);
        Assert.AreEqual(TheCarried, SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, carried = TheCarried }), Json, out _).carried);
        Assert.AreEqual(whole.Length, plain.Length + System.Text.RegularExpressions.Regex.Matches(whole, ",\\s*\"(song|newHome|carried|shores|farTowns|railPegs|bridges|dam|ruin|wings|between|seaLion|hens|along|lastBoat|nightWaits|wall|hoursHad|takenUp)\":\\s*\"\"").Cast<System.Text.RegularExpressions.Match>().Sum(m => m.Length));
        StringAssert.DoesNotContain("wings", plain);
        StringAssert.DoesNotContain("between", plain);
        StringAssert.DoesNotContain("seaLion", plain);
        StringAssert.DoesNotContain("hens", plain);
        StringAssert.DoesNotContain("along", plain);
        Assert.AreEqual("along 1\n", SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, along = "along 1\n" }), Json, out _).along);
        StringAssert.DoesNotContain("lastBoat", plain);
        StringAssert.DoesNotContain("nightWaits", plain);
        StringAssert.DoesNotContain("wall", plain);
        StringAssert.DoesNotContain("hoursHad", plain);
        StringAssert.DoesNotContain("takenUp", Json.Write(new SaveGame { world = 5.0, loose = { new LooseSaved { kind = 13 } } }));
        Assert.AreEqual(TheWall, SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, wall = TheWall }), Json, out _).wall);
        Assert.AreEqual(TakenUp, SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, loose = { new LooseSaved { kind = 13, takenUp = TakenUp } } }), Json, out _).loose[0].takenUp);
        Assert.AreEqual(TheHens, SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, hens = TheHens }), Json, out _).hens);
        Assert.AreEqual(TheLastBoat, SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, lastBoat = TheLastBoat }), Json, out _).lastBoat);
        Assert.AreEqual(TheSeaLion, SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, seaLion = TheSeaLion }), Json, out _).seaLion);
        Assert.AreEqual(TheWings, SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, wings = TheWings }), Json, out _).wings);
        Assert.AreEqual("", SaveGame.Parse(plain, Json, out _).song, "an older save's crew has heard nothing");
        Assert.AreEqual(plain, Json.Write(SaveGame.Parse(plain, Json, out _)));
    }

    [Test]
    public void TheRuinIsKeptAndACrewWhoseStormNeverCameHasTheSaveItHadBefore()
    {
        var kept = SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, ruin = TheRuin }), Json, out _);
        Assert.AreEqual(TheRuin, kept.ruin);
        StringAssert.Contains(TheRuin, SaveGame.WithNoRuin(Json.Write(kept)));
        string none = Json.Write(new SaveGame { world = 5.0 }), plain = SaveGame.WithNoRuin(none);
        StringAssert.DoesNotContain("ruin\"", plain);
        Assert.AreEqual("", SaveGame.Parse(plain, Json, out _).ruin, "an older save's home stands");
        Assert.AreEqual(none, Json.Write(SaveGame.Parse(plain, Json, out _)));
    }

    [Test]
    public void WhatWasBroughtToTheFarTownsIsKeptAndLeavesNoLineWhenNothingWas()
    {
        var book = new CityBook();
        book.There(FarTown.Peak, 12.0);
        book.Lay(FarTown.Peak, Brought.Fish, 12.0, "ann");
        var kept = SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, farTowns = CityBookText.Of(book) }), Json, out _);
        var read = new CityBook();
        Assert.AreEqual(CityBookText.ReadAs.Read, CityBookText.Into(read, kept.farTowns));
        Assert.AreEqual(1, read.OnRack(FarTown.Peak, Brought.Fish, 12.5));
        string plain = SaveGame.WithNoSong(Json.Write(new SaveGame { world = 5.0 }));
        StringAssert.DoesNotContain("farTowns", plain);
        Assert.AreEqual("", SaveGame.Parse(plain, Json, out _).farTowns, "an older save has been nowhere");
    }

    [Test]
    public void ThePegInTheRaftsRailIsKeptAndASaveWithNoneSaysNothingOfIt()
    {
        string pegs = RailPegPlan.Text(new[] { ("Raft", 41), ("Own raft 2", 7) });
        var kept = SaveGame.Parse(Json.Write(new SaveGame { world = 5.0, railPegs = pegs }), Json, out _);
        Assert.AreEqual((41, 7), (RailPegPlan.CutOf(kept.railPegs, "Raft"), RailPegPlan.CutOf(kept.railPegs, "Own raft 2")));
        string plain = Json.Write(new SaveGame { world = 5.0 });
        StringAssert.DoesNotContain("railPegs", SaveGame.WithNoSong(plain));
        Assert.AreEqual(0, RailPegPlan.CutOf(SaveGame.Parse(SaveGame.WithNoSong(plain), Json, out _).railPegs, "Raft"));
    }

    [Test]
    public void ThePegTheCoalAndTheMarksAreKeptInOneSaveAndOneWithNoneOfThemSaysNothingOfThem()
    {
        const int PlantedPole = 50;
        var save = new SaveGame { world = 5.0, railPegs = ThePegs, between = TheCoal };
        save.loose.Add(new LooseSaved { kind = PlantedPole, state = 5, at = new Vector3(3f, 2f, 1f), turn = Quaternion.identity });
        var kept = SaveGame.Parse(Json.Write(save), Json, out _);
        Assert.AreEqual((ThePegs, TheCoal, 1), (kept.railPegs, kept.between, kept.loose.Count));
        Assert.AreEqual((PlantedPole, 5, 3f), (kept.loose[0].kind, kept.loose[0].state, kept.loose[0].at.x));
        string none = Json.Write(new SaveGame { world = 5.0 });
        foreach (string word in new[] { "railPegs", "between" }) StringAssert.DoesNotContain(word, none);
    }

    [Test]
    public void TheCrewsChartIsAFieldOfTheSaveAndAnOlderSavesIsANewChart()
    {
        var older = SaveGame.Parse(OldSave(22), Json, out _);
        Assert.IsFalse(older.ChartKept);
        Assert.AreEqual("", older.chart);
        Assert.AreEqual(ChartSaved.Read.Empty, ChartSaved.Parse(older.chart, 1, null, out var fresh));
        Assert.AreEqual(0, fresh.islands.Count);
        Assert.AreEqual(-1, fresh.span.step);
        var today = SaveGame.Parse(OldSave(SaveGame.Version), Json, out _);
        Assert.IsTrue(today.ChartKept);
        Assert.AreEqual(CrewChart, today.chart);
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(today.chart, 1, null, out var kept));
        Assert.AreEqual(2, kept.span.step);
        Assert.AreEqual(2040f, kept.span.daySail);
        var again = SaveGame.Parse(Json.Write(today), Json, out _);
        Assert.AreEqual(CrewChart, again.chart, "the chart goes through the save's text whole");
    }

    const float ShipHoled = 3f;
    const int CanoeTiedTo = 1000004;
    const float CanoeTieLength = 4.5f, CanoeWater = 0.12f, CanoeAnchorOut = 6.5f;
    static readonly Vector3 CanoeAnchorStone = new(210.5f, -3.25f, 118f);

    [Test]
    public void TheCanoesLineAnchorAndWaterAreKeptAndAnOlderSaveHasHerUntiedDryAndWithNoAnchorOut()
    {
        var older = SaveGame.Parse(OldSave(29), Json, out _);
        Assert.IsFalse(older.CanoeKeptWhole);
        Assert.AreEqual(-1, older.canoeTiedTo);
        Assert.AreEqual(0f, older.canoeAnchorOut);
        Assert.AreEqual(0f, older.canoeWater);
        var today = SaveGame.Parse(OldSave(SaveGame.Version), Json, out _);
        Assert.IsTrue(today.CanoeKeptWhole);
        var again = SaveGame.Parse(Json.Write(today), Json, out _);
        Assert.AreEqual(CanoeTiedTo, again.canoeTiedTo);
        Assert.AreEqual(CanoeTieLength, again.canoeTieLength);
        Assert.AreEqual(CanoeWater, again.canoeWater);
        Assert.AreEqual(CanoeAnchorOut, again.canoeAnchorOut);
        Assert.AreEqual(CanoeAnchorStone, again.canoeAnchorStone);
        Assert.IsTrue(again.canoeAnchorOnBed);
    }

    static readonly Vector3 IceSize = new Vector3(2f, 1f, 2f);
    const double IceWorn = 0.125;
    const float IceRounded = 0.25f;
    const long IcePiece = (1L << 40) | (77L << 20) | 5L;

    [Test]
    public void TheIceAboardIsKeptAndAnOlderSaveHasNone()
    {
        var older = SaveGame.Parse(OldSave(33), Json, out _);
        Assert.IsFalse(older.IceAboardKept);
        Assert.IsEmpty(older.iceAboard);
        Assert.IsEmpty(older.iceTaken);
        var again = SaveGame.Parse(Json.Write(SaveGame.Parse(OldSave(SaveGame.Version), Json, out _)), Json, out _);
        Assert.IsTrue(again.IceAboardKept);
        Assert.AreEqual(IceSize, again.iceAboard[0].size);
        Assert.AreEqual(IceWorn, again.iceAboard[0].worn);
        Assert.AreEqual(9, again.iceAboard[0].wraps);
        Assert.AreEqual(IcePiece, again.iceTaken[0].piece);
        Assert.AreEqual(2, again.iceTaken[0].blocks);
    }

    [TestCase(35, "", "", "")]
    [TestCase(36, HerStory, "", "")]
    [TestCase(38, HerStory, AsksSaid, "")]
    [TestCase(39, HerStory, AsksSaid, SpokenLines)]
    public void TheShipsStoryTheAsksAndTheWordsAreKeptEachFromItsOwnNumberOn(int version, string story, string asks, string spoken)
    {
        var older = SaveGame.Parse(OldSave(version), Json, out _);
        Assert.AreEqual((story != "", story, asks, spoken), (older.ShipStoryKept, older.shipStory, older.asks, older.spoken));
        var again = SaveGame.Parse(Json.Write(SaveGame.Parse(OldSave(SaveGame.Version), Json, out _)), Json, out _);
        Assert.AreEqual((true, HerStory, AsksSaid, SpokenLines), (again.ShipStoryKept, again.shipStory, again.asks, again.spoken));
    }

    const float ChafeWorn = 0.75f, FreakSign = 1.25f;
    const string RoguesRunning = "120.5 8.25 -40 0.6 0 0.8 24690 -31 2064385", SpokenLines = "spoken 1\ndeed back 4\nsaid home/6#00ab12 3\n";

    [Test]
    public void TheChafedSheetsAreKeptAndAnOlderSavesAreAllWhole()
    {
        var older = SaveGame.Parse(OldSave(31), Json, out _);
        Assert.IsFalse(older.ChafeKept);
        Assert.IsEmpty(older.chafedLines);
        var today = SaveGame.Parse(OldSave(SaveGame.Version), Json, out _);
        Assert.IsTrue(today.ChafeKept);
        var again = SaveGame.Parse(Json.Write(today), Json, out _);
        Assert.AreEqual(1, again.chafedLines.Count);
        var kept = again.chafedLines[0];
        Assert.AreEqual("Ship", kept.boat);
        Assert.AreEqual(1, kept.mast);
        Assert.AreEqual(ChafeWorn, kept.chafe);
        Assert.IsTrue(kept.parted);
        Assert.AreEqual(2, kept.knots);
    }

    [Test]
    public void TheShipsReefHoleIsKeptAndAnOlderSaveHasHerWhole()
    {
        var older = SaveGame.Parse(OldSave(28), Json, out _);
        Assert.IsFalse(older.HoledKept);
        Assert.AreEqual(0f, older.shipHoled);
        var today = SaveGame.Parse(OldSave(SaveGame.Version), Json, out _);
        Assert.IsTrue(today.HoledKept);
        Assert.AreEqual(ShipHoled, today.shipHoled);
        var again = SaveGame.Parse(Json.Write(today), Json, out _);
        Assert.AreEqual(ShipHoled, again.shipHoled, "the hole goes through the save's text");
    }

    [Test]
    public void ASaveAtACityKeepsTheIslandsSeedAndAnOlderSaveLeavesTheWorldsSeedAlone()
    {
        var older = SaveGame.Parse(OldSave(23), Json, out _);
        Assert.IsFalse(older.SeedKept);
        Assert.IsFalse(older.cityLaid);
        var today = SaveGame.Parse(OldSave(SaveGame.Version), Json, out _);
        Assert.IsTrue(today.SeedKept);
        Assert.AreEqual(13, today.islandsSeed);
        Assert.IsTrue(today.cityLaid);
        var again = SaveGame.Parse(Json.Write(today), Json, out _);
        Assert.AreEqual(13, again.islandsSeed);
        Assert.IsTrue(again.cityLaid);
    }

    static readonly HashSet<Type> Whole = new() { typeof(Vector2), typeof(Vector3), typeof(Quaternion) };
    static readonly HashSet<string> LoadedElsewhere = new() { "version" };

    static object Blank(Type type) => type.IsValueType ? Activator.CreateInstance(type) : null;

    static object Fresh(Type type) => type.IsValueType ? Activator.CreateInstance(type) : type.GetConstructor(Type.EmptyTypes) != null ? Activator.CreateInstance(type) : null;

    static Type ItemOf(Type type) => type.IsArray ? type.GetElementType() : type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>) ? type.GetGenericArguments()[0] : null;

    static bool Unread(object value, object made) => value == null || Equals(value, made) || value is string s && s.Length == 0;

    static void StillAtDefault(Type type, List<object> values, List<object> made, string path, List<string> unset)
    {
        if (type.IsPrimitive || type.IsEnum || type == typeof(string) || Whole.Contains(type))
        {
            bool any = false;
            for (int i = 0; i < values.Count; i++) any |= !Unread(values[i], made[i]);
            if (!any) unset.Add(path);
            return;
        }
        if (ItemOf(type) is Type item)
        {
            var items = new List<object>();
            foreach (var v in values)
                if (v is IEnumerable e)
                    foreach (var x in e) items.Add(x);
            if (items.Count == 0) unset.Add(path + " (no items)");
            else StillAtDefault(item, items, items.ConvertAll(_ => Blank(item)), path + "[]", unset);
            return;
        }
        var present = values.FindAll(v => v != null);
        if (present.Count == 0)
        {
            unset.Add(path);
            return;
        }
        var fresh = Fresh(type);
        foreach (var f in type.GetFields(BindingFlags.Instance | BindingFlags.Public))
        {
            if (f.IsNotSerialized || f.IsInitOnly) continue;
            string at = path.Length == 0 ? f.Name : path + "." + f.Name;
            if (LoadedElsewhere.Contains(at)) continue;
            StillAtDefault(f.FieldType, present.ConvertAll(v => f.GetValue(v)), present.ConvertAll(_ => fresh == null ? Blank(f.FieldType) : f.GetValue(fresh)), at, unset);
        }
    }

    [Test]
    public void TodaysSaveGivesEveryFieldAValueNotItsDefault()
    {
        var unset = new List<string>();
        StillAtDefault(typeof(SaveGame), new List<object> { Expected(SaveGame.Version) }, new List<object> { new SaveGame() }, "", unset);
        Assert.IsEmpty(unset, "a field of the save the fixture leaves at its default, so a field that stopped loading would pass: " + string.Join(", ", unset));
    }

    [Test]
    public void EveryVersionLoadsToTheSameSnapshot()
    {
        for (int v = 1; v <= SaveGame.Version; v++)
        {
            string old = OldSave(v);
            var read = SaveGame.Parse(old, Json, out string problem);
            Assert.IsNull(problem, $"v{v}");
            var pace = PaceOf(read);
            Loaded(read);
            var before = OldParse(old, out string oldProblem);
            Assert.IsNull(oldProblem, $"v{v}");
            string snapshot = Json.Write(read);
            Assert.AreEqual(Json.Write(before), snapshot, $"v{v}: SaveGame loads it as the old PauseMenu.Parse did");
            Assert.AreEqual(Json.Write(Expected(v)), snapshot, $"v{v}: the game it held");
            Assert.AreEqual(v, read.version);
            Assert.AreEqual(v >= 9, read.TorchesSaved, $"v{v}");
            Assert.AreEqual(v >= 47, read.LampSaved, $"v{v}: the camp's lamp stays where it hangs");
            Assert.AreEqual(v >= 10, read.MouldsSaved, $"v{v}");
            Assert.AreEqual(v >= 11, read.TimberSaved, $"v{v}");
            if (v == SaveGame.Version) Assert.AreEqual(old, snapshot, "today's save reads and writes back the same text");
            TestContext.Out?.WriteLine($"v{v,-2} text {old.Length,5} chars {Hash(old)}  snapshot {snapshot.Length,5} chars {Hash(snapshot)}  loomSince {read.loomSince}  stormDays {pace[Storms.StormDays]}  loose {read.loose.Count}  crew {read.crew.Count}");
        }
    }

    [TestCase(46, "0.0.14, as it was given out")]
    [TestCase(50, "the first play build")]
    [TestCase(51, "the second play build")]
    public void ASaveOfABuildSomebodyHasOpensInThisOneWithNobodyAlongAndNoNightBehind(int version, string build)
    {
        var read = SaveGame.Parse(OldSave(version), Json, out string problem);
        Assert.IsNull(problem, build);
        Assert.AreEqual(("", "", ""), (read.along, read.lastBoat, read.nightWaits), build);
        Assert.AreEqual(version >= 51 ? TheHens : "", read.hens, build);
        Assert.AreEqual(version >= 50 ? TheSeaLion : "", read.seaLion, build);
        Assert.AreEqual(version >= 49 ? TheBridges : "", read.bridges, build);
        Assert.IsNull(SaveGame.Parse(System.Text.RegularExpressions.Regex.Replace(Json.Write(read), "\"version\":\\s*\\d+", "\"version\":" + (SaveGame.Version + 1)), Json, out problem), build);
        Assert.AreEqual(SaveGame.Newer, problem);
    }

    [Test]
    public void OldUpgradesHold()
    {
        var v1 = SaveGame.Parse("{\"version\":1,\"world\":5.0,\"castaway\":{\"begun\":true,\"done\":true,\"logs\":6}}", Json, out string problem);
        Assert.IsNull(problem);
        Assert.IsFalse(v1.castaway.breeze, "a save from before the breeze has none");
        Assert.AreEqual(5.0, v1.loomSince, "an older save's rack begins weaving when loaded");
        Assert.AreEqual(-1, v1.tiedTo);
        Assert.IsNotNull(v1.crew);
        Assert.IsFalse(PaceOf(v1).Given);
        var v7 = SaveGame.Parse(OldSave(7), Json, out _);
        Assert.AreEqual(2.5f, PaceOf(v7)[Storms.StormDays], "a save from before v8 kept its storms by their names");
        Assert.IsFalse(v7.loose[2].moved, "from v7 a loose thing kept whether it was moved");
        Assert.AreEqual(0f, v7.loose[2].flame);
        var v6 = SaveGame.Parse(OldSave(6), Json, out _);
        Assert.IsTrue(v6.loose.TrueForAll(l => l.moved), "before v7 every loose thing was moved");
    }

    [Test]
    public void ANewerOrBrokenSaveIsRefused()
    {
        Assert.IsNull(SaveGame.Parse("{\"version\":" + (SaveGame.Version + 1) + ",\"world\":5.0}", Json, out string problem));
        Assert.AreEqual(SaveGame.Newer, problem);
        foreach (string bad in new[] { "", "   ", "{", "{\"version\":0}", "[1,2]", "not json", OldSave(10).Substring(0, OldSave(10).Length / 2) })
        {
            Assert.IsNull(SaveGame.Parse(bad, Json, out problem), bad);
            Assert.AreEqual(SaveGame.WillNotRead, problem);
        }
    }

    [Test]
    public void ASaveGoesThroughTheMemoryStoreWhole()
    {
        var store = new MemorySaveStore();
        Assert.IsFalse(SaveGame.Saved(store, "save.json"));
        Assert.IsNull(SaveGame.Read(store, "save.json", Json, out string said));
        Assert.AreEqual(SaveGame.NothingSaved, said);
        var first = Expected(10);
        first.world = 100.0;
        SaveGame.Write(store, "save.json", first, Json);
        Assert.IsTrue(SaveGame.Saved(store, "save.json"));
        Assert.IsFalse(store.Has("save.bak"), "nothing to back up the first time");
        var second = Expected(10);
        second.world = 200.0;
        SaveGame.Write(store, "save.json", second, Json);
        CollectionAssert.AreEquivalent(new[] { "save.json", "save.bak", "save.from-v10.json" }, store.Texts.Keys, "nothing left half written, and the older version's save kept beside them");
        Assert.AreEqual(Json.Write(first), store.Text("save.bak"), "the last good one is kept");
        var read = SaveGame.Read(store, "save.json", Json, out said);
        Assert.IsNull(said);
        Assert.AreEqual(Json.Write(second), Json.Write(read), "read back, it is the same snapshot");
        store.Put("save.json", store.Text("save.json").Substring(0, 200));
        read = SaveGame.Read(store, "save.json", Json, out said);
        Assert.AreEqual(SaveGame.Broken, said);
        Assert.AreEqual(100.0, read.world, "a broken save gives way to the one before");
        SaveGame.Write(store, "save.json", second, Json);
        Assert.AreEqual(Json.Write(first), store.Text("save.bak"), "a broken save is not kept as the backup");
        store.Put("save.json", "{\"version\":" + (SaveGame.Version + 1) + "}");
        Assert.IsNull(SaveGame.Read(store, "save.json", Json, out said), "a newer save is not given way to its backup");
        Assert.AreEqual(SaveGame.Newer, said);
        foreach (int v in new[] { 1, 5, 8, 10 })
        {
            var old = new MemorySaveStore();
            old.Put("save.json", OldSave(v));
            var loaded = Loaded(SaveGame.Read(old, "save.json", Json, out _));
            SaveGame.Write(old, "save.json", loaded, Json);
            Assert.AreEqual(OldSave(v), old.Text("save.bak"), $"v{v} kept as it was");
            Assert.AreEqual(Json.Write(Expected(v)), old.Text("save.json"), $"v{v} written again as today's save of the same game");
        }
    }

    [Test]
    public void ASaveThatWillNotReadIsSetAsideNeverDeleted()
    {
        var store = new MemorySaveStore();
        string newer = OldSave(SaveGame.Version).Replace("\"version\": " + SaveGame.Version, "\"version\": " + (SaveGame.Version + 1)).Replace("\"game\": \"0.0.12\"", "\"game\": \"0.0.13\"");
        store.Put("save.json", newer);
        Assert.AreEqual("Your save is from Boat 0.0.13, newer than this one (0.0.12). Start Boat again to update and play it. If you save here, a new game is saved and yours is kept beside it as save.newer.json.", SaveGame.Refused(store, "save.json", Json, "0.0.12"));
        var mine = Expected(SaveGame.Version);
        SaveGame.Write(store, "save.json", mine, Json);
        Assert.AreEqual(newer, store.Text("save.newer.json"), "the newer save is kept, character for character");
        Assert.AreEqual(Json.Write(mine), store.Text("save.json"));
        Assert.IsNull(SaveGame.Refused(store, "save.json", Json, "0.0.12"));
        store.Put("save.json", "{ not a save");
        Assert.AreEqual(SaveGame.WillNotRead + ", so this is a new game. If you save, the old one is kept beside it as save.unread.json.", SaveGame.Refused(store, "save.json", Json, "0.0.12"));
        SaveGame.Write(store, "save.json", mine, Json);
        Assert.AreEqual("{ not a save", store.Text("save.unread.json"));
        store.Put("save.json", newer.Replace("0.0.13", "0.0.14"));
        SaveGame.Write(store, "save.json", mine, Json);
        Assert.AreEqual(newer, store.Text("save.newer.json"), "a save set aside is never written over");
        Assert.AreEqual(newer.Replace("0.0.13", "0.0.14"), store.Text("save.newer.2.json"));
        store.Put("save.bak", newer);
        SaveGame.Write(store, "save.json", mine, Json);
        Assert.AreEqual(newer, store.Text("save.newer.bak"), "a newer backup is set aside too, not written over");
        CollectionAssert.AreEquivalent(new[] { "save.json", "save.bak", "save.newer.json", "save.newer.2.json", "save.unread.json", "save.newer.bak" }, store.Texts.Keys);

        string dir = Path.Combine(Path.GetTempPath(), "boat-save-aside-" + System.Guid.NewGuid().ToString("N").Substring(0, 8));
        Directory.CreateDirectory(dir);
        try
        {
            var files = new FileSaveStore(dir);
            File.WriteAllText(files.PathOf("save.json"), newer);
            byte[] before = File.ReadAllBytes(files.PathOf("save.json"));
            SaveGame.Write(files, "save.json", mine, Json);
            CollectionAssert.AreEqual(before, File.ReadAllBytes(files.PathOf("save.newer.json")), "on disk, byte for byte");
            Assert.AreEqual("0.0.13", SaveGame.WrittenBy(File.ReadAllText(files.PathOf("save.newer.json")), Json));
            Assert.AreEqual("0.0.12", SaveGame.Read(files, "save.json", Json, out _).game);
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    [Test]
    public void TheFileStoreWritesAsTheOldMenuDid()
    {
        string dir = Path.Combine(Path.GetTempPath(), "boat-save-core-" + System.Guid.NewGuid().ToString("N").Substring(0, 8));
        string oldDir = dir + "-old";
        Directory.CreateDirectory(dir);
        Directory.CreateDirectory(oldDir);
        try
        {
            var store = new FileSaveStore(dir);
            string oldPath = Path.Combine(oldDir, "save.json");
            for (int v = 1; v <= SaveGame.Version; v++)
            {
                var save = Loaded(SaveGame.Parse(OldSave(v), Json, out _));
                OldWrite(oldPath, save);
                SaveGame.Write(store, "save.json", save, Json);
                CollectionAssert.AreEqual(File.ReadAllBytes(oldPath), File.ReadAllBytes(store.PathOf("save.json")), $"v{v}: byte for byte");
                Assert.AreEqual(File.Exists(OldBackupOf(oldPath)), store.Has("save.bak"));
                if (store.Has("save.bak")) CollectionAssert.AreEqual(File.ReadAllBytes(OldBackupOf(oldPath)), File.ReadAllBytes(store.PathOf("save.bak")), $"v{v}: its backup too");
                Assert.AreEqual(Json.Write(save), Json.Write(Loaded(SaveGame.Read(store, "save.json", Json, out _))));
            }
            Assert.AreEqual(OldBackupOf(oldPath), Path.Combine(oldDir, SaveGame.BackupOf("save.json")));
            Assert.IsFalse(File.Exists(store.PathOf("save.json.tmp")));
            TestContext.Out?.WriteLine($"file store: save.json {new FileInfo(store.PathOf("save.json")).Length} bytes {Hash(File.ReadAllText(store.PathOf("save.json")))}");
        }
        finally
        {
            Directory.Delete(dir, true);
            Directory.Delete(oldDir, true);
        }
    }

    [Test]
    public void NumbersAreWrittenAsUnityWritesThem()
    {
        var cases = new (double v, string text)[]
        {
            (0.0, "0.0"), (1.0, "1.0"), (-3.0, "-3.0"), (1234.5, "1234.5"), (0.1f, "0.10000000149011612"), (0.5f, "0.5"),
            (1e-7f, "1.0000000116860974e-7"), (1e21, "1e21"), (1e20, "100000000000000000000.0"), (123456789.0, "123456789.0"),
            (0.000123, "0.000123"), (1.5e-7, "1.5e-7"), (-0.25, "-0.25"), (1e9f, "1000000000.0"), (3.4028234663852886e38, "3.4028234663852887e38"),
            (0.3f, "0.30000001192092898"), (0.34202012f, "0.3420201241970062"),
        };
        foreach (var (v, text) in cases) Assert.AreEqual(text, SaveJson.Number(v), v.ToString("R"));
        var unity = new (ulong bits, string text)[]
        {
            (0xAB7E2AAFDBE964C8UL, "-3.44802101949664e-99"), (0x40CDB09C60000000UL, "15201.2216796875"), (0x448778B7C0000000UL, "1.3855159872218932e22"),
            (0x936270C28CCF151DUL, "-2.67463831558847e-215"), (0x43942A29A0000000UL, "363254899237978100.0"), (0x6F51760BBE8FF670UL, "1.654583715601353e228"),
            (0x7B464BB55F8B5BE4UL, "6.630827368762066e285"), (0x918251BE5CC58B39UL, "-2.474584984676343e-224"),
        };
        foreach (var (bits, text) in unity) Assert.AreEqual(text, SaveJson.Number(System.BitConverter.Int64BitsToDouble(unchecked((long)bits))), bits.ToString("X16"));
    }

    [Test, Category("Smoke")]
    public void GrisusPowersOfTenAreRapidJsons()
    {
        Assert.AreEqual((0xfa8fd5a0081c0288UL, -1220), Grisu.CachedPower(0));
        Assert.AreEqual((0x9c40000000000000UL, -50), Grisu.CachedPower(44));
        Assert.AreEqual((0xaf87023b9bf0ee6bUL, 1066), Grisu.CachedPower(86));
    }

    [Test]
    public void ASaveMadeAt600KmLoadsAt600Km()
    {
        Assert.AreEqual(2000f, WorldShapes.NewGameKm, "a new game's world bends as one of 2,000 km (F01)");
        Assert.AreEqual(WorldShapes.NewGameKm, PaceSettings.Default[WorldRadius.Km], "a new game's pace");
        var store = new MemorySaveStore();
        var made = Expected(SaveGame.Version);
        var p = PaceOf(made);
        p[WorldRadius.Km] = 600f;
        made.weather = p.Kept();
        SaveGame.Write(store, "save.json", made, Json);
        var read = SaveGame.Read(store, "save.json", Json, out string said);
        Assert.IsNull(said);
        Assert.AreEqual(600f, PaceOf(read)[WorldRadius.Km], "the radius it was made with");
        p[WorldRadius.Km] = WorldShapes.NewGameKm;
        made.weather = p.Kept();
        SaveGame.Write(store, "save.json", made, Json);
        Assert.AreEqual(2000f, PaceOf(SaveGame.Read(store, "save.json", Json, out said))[WorldRadius.Km]);
    }
    static float GroundAt(Vector2 at)
    {
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, at, 50f, near);
        float ground = -100f;
        foreach (var p in near) ground = Mathf.Max(ground, p.Height(at));
        return ground;
    }

    [Test]
    public void ASaveFrom0011WithTheShipAtHerOldPileReadsAsNoWaterNoConeAndIsLaidAgainAtHerBerth()
    {
        var text = File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "save-0.0.11-ship-at-pile.json"));
        var save = SaveGame.Parse(text, Json, out string problem);
        Assert.IsNull(problem);
        Assert.AreEqual(17, save.version);
        Assert.AreEqual(-2, save.shipTiedTo, "tied to her mooring");
        Assert.AreEqual(0f, save.shipWater);
        Assert.AreEqual(0f, save.shipConeOut);
        Assert.AreEqual(0f, save.raftWater);
        var d = BoatDesign.Ship;
        var home = IslandPlan.Home(1);
        var pier = OwnRaftPlan.ShipPier(home.dockFrom, home.villageWay, home.dockLength, 2.6f, d.length, d.beam, ShipPlan.Draft, GroundAt, 0f);
        var at = new Vector2(save.shipAt.x, save.shipAt.z);
        TestContext.Out?.WriteLine($"0.0.11's ship {(at - pier.berth.at).magnitude:0.0} m from her berth");
        Assert.IsTrue(OwnRaftPlan.LaidAgainAtBerth(at, pier.berth.at), "at the old pile she is laid again at her berth");
        Assert.IsFalse(OwnRaftPlan.LaidAgainAtBerth(pier.berth.at + new Vector2(1f, 1f), pier.berth.at), "swung a metre or two at her berth she stays where she was saved");
    }
}
