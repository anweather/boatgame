using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The save written from the world: the raft, the boats, the loose things, the crew's places and every other part kept (SaveGame, PauseMenu).
public partial class PauseMenu
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public void SaveNow()
    {
        string refused = InPlay.Refused;
        if (refused != null)
        {
            Say(refused);
            Debug.Log("SAVE not written. " + refused);
            return;
        }
        try
        {
            var save = Gathered(AsksKept.Saved, CrewChart.SaveText());
            Patched(save, StillOfEveryThing());
            SaveGame.Write(Store, SaveName, save, Format);
            notice = updateLine;
            notKept = null;
            keeping = true;
            keepingTime.Saved();
            LookForSaves();
            Say(SaveGame.SavedNow);
            Debug.Log("SAVE written, " + save.crew.Count + " of the crew");
        }
        catch (System.Exception e)
        {
            Say(SaveGame.NotSaved(e, GameFolder.Path));
            Debug.LogWarning("SAVE not written: " + e);
        }
    }

    System.DateTime? newestSave;
    bool newestKnown;

    string Dated()
    {
        if (!newestKnown) newestSave = KeptSaves.Newest(Store, SaveName);
        newestKnown = true;
        newestSave = KeptSaves.After(newestSave, GameClock.WallNow);
        return newestSave.Value.ToString("s", System.Globalization.CultureInfo.InvariantCulture);
    }

    SaveGame Gathered(string asks, string chart)
    {
        using var cost = Cost.Of("PauseMenu.Gathered");
        var s = Sailor.Mine;
        var cast = Castaway.Instance;
        var sky = theSky.InScene;
        var raft = Raft();
        var save = new SaveGame
        {
            game = Application.version, when = Dated(), world = GameClock.World, hourShift = sky != null ? sky.HourShift : 0f, nightWaits = sky != null ? NightWaits.Written(sky.NightWaits) : "", firstDayWaits = sky != null && FirstDayWaits.Waiting(Sky.FirstDayWaiting, sky.HourShift), pace = Pace.Settings.Record, weather = Pace.Settings.Kept(),
            raftThere = raft != null && !raft.Stowed,
            castaway = cast != null ? cast.Save() : null,
            chart = chart,
            islandsSeed = Islands.Instance != null ? Islands.Instance.seed : 0,
            cityLaid = CitiesInWorld.Instance != null && CitiesInWorld.Instance.LaidHere,
            homeGrown = true,
            ice = IceBreaks.Text(),
            chance = ChancesInPlay.Saved,
            freakWaves = ChancesInPlay.Freaks.Saved(),
            rogues = FreakWaves.Running(),
            handsLearnt = HandsLearnt.Mine.Bits,
            spoken = WordsKept.Saved,
            asks = asks,
            song = SongKept.Saved,
            newHome = NewHomeKept.Saved,
            carried = AboardKept.Saved,
            ruin = RuinKept.Saved,
            wings = WingHeld.Saved,
            between = Shared.Between.loaded ?? Shared.Between.text?.Invoke() ?? "",
            seaLion = SeaLionKept.Now.Saved,
            hens = HensKept.Now.Saved,
            lastBoat = LastBoatKept.Now.Saved,
            shores = ShoresKept.Saved,
            farTowns = FarTownsKept.Saved,
            railPegs = BoatRailPeg.Saved(),
            bridges = Shared.Bridges.Saved,
            chafedLines = ChafedSheets.Lines.Saved(),
        };
        if (raft != null)
        {
            save.raftAt = raft.transform.position;
            save.raftTurn = raft.transform.rotation;
            if (raft.Sail != null) { save.sailSet = raft.Sail.set; save.sheet = raft.Sail.sheet; }
            if (raft.Rudder != null) save.rudder = raft.Rudder.set;
            save.mastBroken = raft.Rig.NeedsAMast;
            save.raftCloth = (int)raft.Rig.Cloth;
            save.spareGone = !raft.Gear.HasSpare;
        }
        var mast = VillageMast.Instance;
        if (mast != null)
        {
            save.newMastUsed = mast.Used;
            save.newMastMoved = mast.Moved;
            save.newMastAt = mast.transform.position;
            save.newMastTurn = mast.Turn;
        }
        if (LooseThings.Instance != null)
        {
            save.loose = LooseThings.Instance.Save(raft, b => BoatKey((Boat)b));
            save.pulls = new List<FlaxPull>(Flax.Pulls);
        }
        if (Loom.Instance != null)
        {
            save.loomSince = Loom.Instance.Since;
            save.loomWoven = Loom.Instance.Woven;
        }
        if (CanoeYard.Instance != null)
        {
            var yard = CanoeYard.Instance;
            save.canoeLogs = yard.LogsIn;
            save.canoeLumps = yard.LumpsIn;
            save.canoeLogsAt = double.IsNaN(yard.LogsAt) ? SaveGame.NoTime : yard.LogsAt;
            save.canoeLumpsAt = double.IsNaN(yard.LumpsAt) ? SaveGame.NoTime : yard.LumpsAt;
        }
        if (OwnRafts.Instance != null) save.ownRafts = OwnRafts.Instance.Saved();
        if (OwnRafts.Instance != null) OwnRafts.Instance.SaveShip(save);
        if (raft != null)
        {
            save.tiedTo = OwnRafts.PostNumber(raft.Afloat.TiedTo);
            save.tieLength = raft.Afloat.TieLength;
        }
        if (raft != null) save.raftSand = raft.OnSand.Told;
        if (raft != null && raft.Bilge != null) save.raftWater = raft.Bilge.Water;
        if (raft != null && raft.Anchor != null)
        {
            save.anchorOut = raft.Anchor.Out;
            save.anchorStone = raft.Anchor.Stone;
            save.anchorOnBed = raft.Anchor.OnBed;
        }
        if (s != null)
        {
            save.aboard = s.Aboard && s.boat == raft;
            save.aboardOwn = OwnRafts.Aboard(s.boat);
            save.aboardShip = s.boat != null && OwnRafts.Instance != null && s.boat == OwnRafts.Instance.ship;
            save.aboardBoat = s.Aboard ? BoatKey(s.boat) : "";
            save.feet = s.Feet;
            save.standing = FairPlace.Of(Shared.Me, s.transform.position);
            save.yaw = s.Yaw;
        }
        if (Peers.Net.Hosting)
            foreach (var c in Crews.Shared)
            {
                if (!Crews.Alive(c) || c is not IMate o || o.IsOwner) continue;
                int own = o.InWater ? -1 : OwnRafts.Aboard(o.OnBoat);
                bool onShip = !o.InWater && o.OnBoat != null && OwnRafts.Instance != null && o.OnBoat == OwnRafts.Instance.ship;
                string other = !o.InWater && o.OnBoat != null ? BoatKey(o.OnBoat) : "";
                bool aboard = (raft != null && o.OnBoat == raft || own >= 0 || onShip || other.Length > 0) && !o.InWater;
                save.crew.Add(new SaveGame.CrewPlace { id = CrewId(o), aboard = aboard, feet = aboard ? o.Place : Vector3.zero, standing = aboard ? Vector3.zero : FairPlace.Of(o.Who, o.Feet), yaw = o.LookYaw, ownRaft = own, onShip = onShip, boat = other });
            }
        SaveBoats(save);
        crewToCome.Into(save);
        return save;
    }

    static List<(string name, Patches still, List<PaceRecord.Named> dials)> StillOfEveryThing()
    {
        var all = new List<(string name, Patches still, List<PaceRecord.Named> dials)>();
        foreach (var t in PatchThings.All) all.Add((t.name, t.set.Still(), t.set.DialsRecord()));
        return all;
    }

    static SaveGame Patched(SaveGame save, List<(string name, Patches still, List<PaceRecord.Named> dials)> things)
    {
        foreach (var (name, still, dials) in things) save.patches.Add(new SaveGame.PatchesSaved { thing = name, state = PatchPack.SaveText(still), dials = dials });
        return save;
    }

    static string CrewId(IMate o) => o.CrewId;

    public static string BoatKey(Boat b) => b != null && !b.Stowed ? b.name : "";

    public static Boat BoatOf(string key)
    {
        if (string.IsNullOrEmpty(key)) return null;
        foreach (var b in Every<Boat>.All)
            if (b != null && b.name == key && !b.Stowed) return b;
        return null;
    }

    static Boat Canoe()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.name == CanoeYard.CanoeName) return b;
        return null;
    }

    static void SaveBoats(SaveGame save)
    {
        var canoe = Canoe();
        save.canoeLaid = canoe != null && !canoe.Stowed && (!canoe.remote || Shared.Keeper);
        if (save.canoeLaid)
        {
            save.canoeAt = canoe.Root.transform.position;
            save.canoeTurn = canoe.Root.transform.rotation;
            save.canoeTiedTo = OwnRafts.PostNumber(canoe.Afloat.TiedTo);
            save.canoeTieLength = canoe.Afloat.TieLength;
            save.canoeWater = canoe.Bilge != null ? canoe.Bilge.Water : 0f;
            save.canoeAnchorOut = canoe.Anchor != null && !canoe.Gear.ConeOnLine ? canoe.Anchor.Out : 0f;
            save.canoeAnchorStone = canoe.Anchor != null ? canoe.Anchor.Stone : Vector3.zero;
            save.canoeAnchorOnBed = canoe.Anchor != null && canoe.Anchor.OnBed;
        }
        save.lashings.Clear();
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || b.LashedTo != null) continue;
            foreach (var l in b.Lashing.Lashed) save.lashings.Add(new SaveGame.Lashing { keep = b.name, join = l.name, beams = b.Lashing.BeamsTo(l) });
            if (BoatRope.RopedTo(b) is { } keeper) save.lashings.Add(new SaveGame.Lashing { keep = keeper.name, join = b.name, beams = 1 });
        }
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft) return b;
        return null;
    }
}
