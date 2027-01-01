using System.Collections.Generic;
using UnityEngine;

// A save as plain numbers (B16, B173): the world's clock and hour, the raft and its rig, its anchor and tie, the raft's building (Beginning), the loose things and the pulled flax, the loom, the pace, where you are and each of the crew, and each player's own raft with its owner (B182, version 13), the raft's rudder where its tiller was left (B191, version 14), which own raft you and each of the crew are aboard (B184, version 15), the dock post each own raft is tied to (B226, version 16), and the ship: whether it is laid, where, each mast's sail and sheet, its tie, and who is aboard it (B257, version 17), and the water aboard the raft, each own raft and the ship, and the ship's sea anchor streamed, its line out and the cone's place (B331, version 18), and every boat (B335, version 19): the canoe's place, each own raft's cloth, mast, sail, rudder and anchor, the ship's anchor, which boats are lashed to which, which boat you, each of the crew and each loose thing is aboard (by `PauseMenu.BoatKey`), and the version of the game that wrote it (B337, version 20), and the chance moment waiting and the budget's quiet (B289, version 21), and each boat's and building's patches, wet, scorched and burning, by its name (X17, version 22: PatchPack's text with the thing's dials beside it; an older save's are all dry and unburnt), and the crew's chart (H12, version 23: ChartSaved's text; an older save's is empty, a new chart), and whether the home island was the grown one (C160, version 25; every older save was made on today's), and the ice the players broke, the bites out of the ice wall and the drifting ice shattered (W07, version 26: IceBreaks' text; an older save's is none), and each boat's chafed sheets, worn, parted and knotted (B512, version 31: ChafeSaved; an older save's are all whole), and when a chance moment waiting settles and each boat's time in a great storm since her last freak wave (B490, version 33; an older save's settle by their kind and count from none), and the ice each boat carries and the drifting pieces blocks were cut from (W24, version 34: IceSaved, IceTakenSaved; an older save's is none), and the sign each boat's freak wave was foretold by and the rogue waves running in the water (#1582, version 35; an older save's are none), and what has become of the crew's ship, her name, her keepsakes, and her last night (#1655, version 36: ShipStory's text; an older save's is a new ship), and which hands the player has learnt (version 37: HandsLearnt's bits; an older save's are both, once a log has been laid or there was no raft to build), and the crew's asks, coins, what they have earned and the ship's pieces paid for (#1560, version 38: AsksSaved's text; an older save's is a new start), and what the villagers have said and what of the crew they know (#1567, version 39: SpokenBook's text; an older save's is empty), with every place it holds of a body in the world that Lifted can move onto the ground. How a raft lies on the sand is kept too (#1705, version 45), and whether a parcel is wet (#1728) and whether the first day was still waiting (both version 47: on 24 December 2026 there were two kinds of 46, each with one of the two, and what a save lacks is a dry parcel and a day that does not wait), and where the wings of the city above the clouds lie (brief 412, version 47: WingKeeping's text, empty while both hang on their rack; nobody is kept in the air). It knows its version (a newer one is refused, an older one is brought up to today's), it is written whole or not at all to a store (a new name, then put in place, the last good one kept as the backup, one that will not read set aside under a name that says why and never deleted) and read back from it, the backup taken if the save will not read.
[System.Serializable]
public class SaveGame
{
    public const int Version = 56;
    public const string Newer = "This save is from a newer Boat. Start Boat again to update.";
    public const string WillNotRead = "Your save could not be read";
    public const string NothingSaved = "Nothing saved yet.";
    public const string Broken = "Your last save was damaged, so the one before it was loaded.";
    public const string SavedNow = "Saved.";
    public const string CameBackInPart = "That evening did not come back whole. Nothing is saved over it: load it again, or start Boat again.";

    public static string NotWritten(string folder) =>
        $"Not saved: the game could not write to its folder ({folder}). Close anything using it, check the disk has room, and save again.";

    public const string NotSavedElse = "Not saved: something went wrong while saving. Your last save is kept as it was; try again.";

    public static string NotSaved(System.Exception e, string folder) =>
        e is System.IO.IOException || e is System.UnauthorizedAccessException || e is System.Security.SecurityException ? NotWritten(folder) : NotSavedElse;

    public static string NotKept(string folder) =>
        $"The game could not keep itself just now: it could not write to its folder ({folder}). Check the disk has room; it goes on trying.";

    public const string AsideNewer = "newer", AsideUnread = "unread";

    public int version = Version;
    public string when;
    public double world;
    public float hourShift;
    public bool raftThere;
    public Vector3 raftAt;
    public Quaternion raftTurn;
    public float sailSet, sheet;
    public bool aboard;
    public Vector3 feet, standing;
    public float yaw;
    public Beginning castaway;
    public float anchorOut;
    public Vector3 anchorStone;
    public bool anchorOnBed;
    public List<CrewPlace> crew = new();
    public int tiedTo = -1;
    public float tieLength;
    public PaceRecord pace;
    public List<PaceRecord.Named> weather = new();
    public bool mastBroken, spareGone;
    public bool newMastUsed, newMastMoved;
    public Vector3 newMastAt;
    public Quaternion newMastTurn;
    public List<LooseSaved> loose = new();
    public List<FlaxPull> pulls = new();
    public int raftCloth;
    public double loomSince;
    public int loomWoven;
    public int canoeLogs, canoeLumps;
    public const double NoTime = -1.0;
    public double canoeLogsAt = NoTime, canoeLumpsAt = NoTime;
    public List<OwnRaft> ownRafts = new();
    public float rudder;
    public int aboardOwn = -1;
    public bool shipLaid;
    public Vector3 shipAt;
    public Quaternion shipTurn;
    public List<float> shipSets = new();
    public List<float> shipSheets = new();
    public int shipTiedTo = -1;
    public float shipTieLength;
    public bool aboardShip;
    public float raftWater;
    public float shipWater;
    public float shipConeOut;
    public Vector3 shipCone;
    public bool canoeLaid;
    public Vector3 canoeAt;
    public Quaternion canoeTurn;
    public float shipAnchorOut;
    public Vector3 shipAnchorStone;
    public bool shipAnchorOnBed;
    public List<Lashing> lashings = new();
    public string aboardBoat = "";
    public string game;
    public ChanceShared chance;
    public List<PatchesSaved> patches = new();
    public string chart = "";
    public int islandsSeed;
    public bool cityLaid;
    public bool homeGrown;
    public string ice = "";
    public List<FreakWaves.Met> freakWaves = new();
    public bool shipBattened;
    public float shipHoled;
    public int canoeTiedTo = -1;
    public float canoeTieLength, canoeWater, canoeAnchorOut;
    public Vector3 canoeAnchorStone;
    public bool canoeAnchorOnBed;
    public List<ChafeSaved> chafedLines = new();
    public List<IceSaved> iceAboard = new();
    public List<IceTakenSaved> iceTaken = new();
    public string rogues = "";
    public string shipStory = "";
    public int handsLearnt;
    public string asks = "";
    public string spoken = "";
    public string song = "";
    public string newHome = "";
    public string carried = "";
    public string ruin = "";
    public string shores = "";
    public string farTowns = "";
    public string railPegs = "";
    public int raftSand;
    public bool firstDayWaits;
    public string wings = "";
    public string between = "";
    public string bridges = "";
    public string seaLion = "", hens = "", along = "", lastBoat = "", nightWaits = "", wall = "", hoursHad = "", dam = "";

    [System.Serializable]
    public class Beginning
    {
        public bool begun, done, storm, mast;
        public bool breeze;
        public bool gusted, gustHad;
        public double gustAt;
        public Vector2 gustPlace;
        public int logs;
        public Vector3[] partAt;
        public Quaternion[] partTurn;
        public bool[] partLaid;
    }

    [System.Serializable]
    public class OwnRaft
    {
        public string owner;
        public int raft;
        public Vector3 at;
        public Quaternion turn;
        public int tiedTo = -1;
        public float tieLength;
        public float water;
        public int cloth;
        public bool mastBroken;
        public float sailSet, sheet, rudder;
        public float anchorOut;
        public Vector3 anchorStone;
        public bool anchorOnBed;
        public int sand;
    }

    [System.Serializable]
    public class Lashing
    {
        public string keep, join;
        public int beams;
    }

    [System.Serializable]
    public class PatchesSaved
    {
        public string thing;
        public string state;
        public List<PaceRecord.Named> dials = new();
    }

    public PatchesSaved PatchesOf(string thing) => patches.Find(p => p.thing == thing);

    [System.Serializable]
    public class CrewPlace
    {
        public string id;
        public bool aboard;
        public Vector3 feet, standing;
        public float yaw;
        public int ownRaft = -1;
        public bool onShip;
        public string boat = "";
    }

    public bool TorchesSaved => version >= 9;

    public bool MouldsSaved => version >= 10;

    public bool TimberSaved => version >= 11;

    public bool PolesSaved => version >= 35;

    public bool LampSaved => version >= 47;

    public bool BoatsSaved => version >= 19;

    public bool ChartKept => version >= 23;
    public bool SeedKept => version >= 24 && islandsSeed != 0;
    public bool HomeShapeKept => version >= 25;
    public bool IceKept => version >= 26;
    public bool FreakWavesKept => version >= 27;
    public bool HatchKept => version >= 28;
    public bool HoledKept => version >= 29;
    public bool CanoeKeptWhole => version >= 30;
    public bool ChafeKept => version >= 32;
    public bool IceAboardKept => version >= 34;
    public bool RoguesKept => version >= 35;
    public bool ShipStoryKept => version >= 36 || shipStory.Length > 0;

    public const int LaidAtTheStart = 2, BothHands = 3;

    public int HandsKnown => version >= 37 ? handsLearnt : castaway is { begun: true, done: false } && castaway.logs <= LaidAtTheStart ? 0 : BothHands;

    public int Lifted(System.Func<Vector3, Vector3> onto) => Lifted(onto, onto);

    public int Lifted(System.Func<Vector3, Vector3> onto, System.Func<Vector3, Vector3> afloat)
    {
        int moved = 0;
        Vector3 By(System.Func<Vector3, Vector3> way, Vector3 at)
        {
            var to = way(at);
            if (to != at) moved++;
            return to;
        }
        Vector3 Lift(Vector3 at) => By(onto, at);
        Vector3 Boat(Vector3 at) => By(afloat, at);
        if (raftThere) raftAt = Boat(raftAt);
        if (anchorOut > 0f) anchorStone = Boat(anchorStone);
        standing = Lift(standing);
        if (castaway?.partAt != null)
            for (int i = 0; i < castaway.partAt.Length; i++) castaway.partAt[i] = Lift(castaway.partAt[i]);
        foreach (var c in crew)
            if (!c.aboard) c.standing = Lift(c.standing);
        if (newMastMoved) newMastAt = Lift(newMastAt);
        foreach (var l in loose)
        {
            if (l.state == LooseSaved.Aboard) continue;
            var at = Lift(l.at);
            if (at != l.at) l.moved = true;
            l.at = at;
        }
        foreach (var r in ownRafts)
        {
            r.at = Boat(r.at);
            if (r.anchorOut > 0f) r.anchorStone = Boat(r.anchorStone);
        }
        if (shipLaid) shipAt = Boat(shipAt);
        if (shipConeOut > 0f) shipCone = Boat(shipCone);
        if (shipAnchorOut > 0f) shipAnchorStone = Boat(shipAnchorStone);
        if (canoeLaid) canoeAt = Boat(canoeAt);
        if (canoeLaid && canoeAnchorOut > 0f) canoeAnchorStone = Boat(canoeAnchorStone);
        return moved;
    }

    public static SaveGame Parse(string json, ISaveFormat format, out string problem)
    {
        problem = null;
        SaveGame save;
        try { save = string.IsNullOrWhiteSpace(json) ? null : format.Read(json); }
        catch (System.Exception) { save = null; }
        if (save == null || save.version <= 0) { problem = WillNotRead; return null; }
        if (save.version > Version) { problem = Newer; return null; }
        return save.Upgraded(json);
    }

    SaveGame Upgraded(string json)
    {
        crew ??= new List<CrewPlace>();
        loose ??= new List<LooseSaved>();
        pulls ??= new List<FlaxPull>();
        ownRafts ??= new List<OwnRaft>();
        shipSets ??= new List<float>();
        shipSheets ??= new List<float>();
        patches ??= new List<PatchesSaved>();
        foreach (var p in patches) p.dials ??= new List<PaceRecord.Named>();
        lashings ??= new List<Lashing>();
        aboardBoat ??= "";
        chart ??= "";
        ice ??= "";
        freakWaves ??= new List<FreakWaves.Met>();
        chafedLines ??= new List<ChafeSaved>();
        iceAboard ??= new List<IceSaved>();
        iceTaken ??= new List<IceTakenSaved>();
        rogues ??= "";
        spoken ??= "";
        shipStory ??= "";
        asks ??= "";
        song ??= "";
        newHome ??= "";
        carried ??= "";
        ruin ??= "";
        wings ??= "";
        between ??= "";
        (seaLion, hens, along, lastBoat, nightWaits, wall, hoursHad) = (seaLion ?? "", hens ?? "", along ?? "", lastBoat ?? "", nightWaits ?? "", wall ?? "", hoursHad ?? "");
        shores ??= "";
        farTowns ??= "";
        railPegs ??= "";
        bridges ??= "";
        dam ??= "";
        foreach (var c in crew) c.boat ??= "";
        foreach (var l in loose) l.boat ??= "";
        foreach (var l in loose) l.takenUp ??= "";
        if (version < 7) loomSince = world;
        weather ??= new List<PaceRecord.Named>();
        if (version < 8) weather.AddRange(PaceRecord.NamedIn(PaceRecord.Inside(json, "pace")));
        return this;
    }

    public static string WithNoSong(string json) => System.Text.RegularExpressions.Regex.Replace(json, ",\\s*\"(song|newHome|carried|shores|farTowns|railPegs|bridges|dam|wings|between|seaLion|hens|along|lastBoat|nightWaits|wall|hoursHad|takenUp)\":\\s*\"\"", "");

    public static string WithNoRuin(string json) => System.Text.RegularExpressions.Regex.Replace(json, ",\\s*\"ruin\":\\s*\"\"", "");

    public static string BackupOf(string name)
    {
        int dot = name.LastIndexOf('.');
        return (dot > 0 ? name.Substring(0, dot) : name) + ".bak";
    }

    public static void Write(ISaveStore store, string name, SaveGame save, ISaveFormat format)
    {
        string tmp = name + ".tmp";
        store.Put(tmp, format.Write(save));
        if (store.Has(name))
        {
            if (Parse(store.Text(name), format, out string problem) is { } before)
            {
                string kept = KeptFrom(name, before);
                if (before.version < Version && !store.Has(kept)) store.Copy(name, kept);
                string bak = BackupOf(name);
                if (store.Has(bak) && Parse(store.Text(bak), format, out string bakProblem) == null) store.Move(bak, Aside(store, bak, bakProblem));
                store.Copy(name, bak);
                store.Remove(name);
            }
            else store.Move(name, Aside(store, name, problem));
        }
        store.Move(tmp, name);
    }

    public static string KeptFrom(string name, SaveGame older)
    {
        string by = string.IsNullOrEmpty(older.game) ? "v" + older.version : older.game;
        foreach (char c in "\\/:*?\"<>|") by = by.Replace(c, '-');
        int dot = name.LastIndexOf('.');
        return dot > 0 ? name.Substring(0, dot) + ".from-" + by + name.Substring(dot) : name + ".from-" + by;
    }

    public static string AsideOf(string name, string problem, int n = 1)
    {
        string why = (problem == Newer ? AsideNewer : AsideUnread) + (n > 1 ? "." + n : "");
        int dot = name.LastIndexOf('.');
        return dot > 0 ? name.Substring(0, dot) + "." + why + name.Substring(dot) : name + "." + why;
    }

    public static string Aside(ISaveStore store, string name, string problem)
    {
        int n = 1;
        while (store.Has(AsideOf(name, problem, n))) n++;
        return AsideOf(name, problem, n);
    }

    public static string WrittenBy(string json, ISaveFormat format)
    {
        try { return string.IsNullOrWhiteSpace(json) ? null : format.Read(json)?.game; }
        catch (System.Exception) { return null; }
    }

    public static string TextOf(ISaveStore store, string name)
    {
        try { return store.Has(name) ? store.Text(name) : null; }
        catch (System.Exception e) when (e is System.IO.IOException or System.UnauthorizedAccessException) { return null; }
    }

    public static string Refused(ISaveStore store, string name, ISaveFormat format, string running)
    {
        if (!store.Has(name)) return null;
        string text = TextOf(store, name);
        if (Parse(text, format, out string problem) != null) return null;
        string kept = AsideOf(name, problem);
        if (problem != Newer) return WillNotRead + ", so this is a new game. If you save, the old one is kept beside it as " + kept + ".";
        string by = WrittenBy(text, format);
        string here = string.IsNullOrEmpty(running) ? "this one" : "this one (" + running + ")";
        string from = string.IsNullOrEmpty(by) ? "a newer Boat than " + here : "Boat " + by + ", newer than " + here;
        return "Your save is from " + from + ". Start Boat again to update and play it. If you save here, a new game is saved and yours is kept beside it as " + kept + ".";
    }

    public static SaveGame Read(ISaveStore store, string name, ISaveFormat format, out string said)
    {
        said = null;
        var save = store.Has(name) ? Parse(store.Text(name), format, out said) : null;
        if (save != null || said == Newer) return save;
        string bak = BackupOf(name);
        var before = store.Has(bak) ? Parse(store.Text(bak), format, out _) : null;
        if (before != null) { said = Broken; return before; }
        said ??= NothingSaved;
        return null;
    }

    public static bool Saved(ISaveStore store, string name) => store.Has(name) || store.Has(BackupOf(name));
}
