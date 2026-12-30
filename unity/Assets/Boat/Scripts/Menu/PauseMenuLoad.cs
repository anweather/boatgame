using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The save put back into the world: the clock, the weather, the raft, the boats, the loose things and the crew where they were (SaveGame, PauseMenu).
public partial class PauseMenu
{
    string loadAskedOf;

    void AskLoad(string name)
    {
        if (loadAskedOf == name && GameClock.RealFrameTime - loadAsked < 3f) { loadAsked = -10f; LoadNow(name); }
        else
        {
            loadAskedOf = name;
            loadAsked = GameClock.RealFrameTime;
            Say("Load: press again");
        }
    }

    public void LoadNow() => LoadNow(null);

    void LoadNow(string name)
    {
        if (loading || !SavesHere) return;
        writing.Finish(WritingWaitedFor);
        var save = KeptSaves.Read(Store, SaveName, Format, name, out string said);
        if (save == null) { Say(said ?? SaveGame.NothingSaved); return; }
        Peers.Net.TakeBoatsBack();
        Show(false);
        if (said != null) Say(said);
        keeping = true;
        friendsWorld = false;
        Debug.Log("SAVE loaded" + (said != null ? ": " + said : ""));
        halfBack = false;
        StartCoroutine(StepsGuarded.Of(Loading(save), LoadFailed));
    }

    static Boat BoatUnder(SaveGame.CrewPlace at, Boat raft) =>
        at.onShip && OwnRafts.Instance != null && OwnRafts.Instance.ship != null && !OwnRafts.Instance.ship.Stowed ? OwnRafts.Instance.ship : at.ownRaft >= 0 && OwnRafts.Instance != null ? OwnRafts.Instance.Laid(at.ownRaft) : BoatOf(at.boat) ?? raft;

    bool halfBack;

    void LoadFailed(System.Exception e)
    {
        Debug.LogException(e);
        halfBack = true;
        if (ArrivingDark > 0f) StartCoroutine(Lifting());
        LoadDone();
        notice = SaveGame.CameBackInPart;
        Say(notice);
        Show(true);
    }

    void LoadDone()
    {
        if (!loading) return;
        loading = false;
        keepingTime.Saved();
        Peers.Net.LetBoatsGo();
    }

    static void LetEveryLashingGo()
    {
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
        {
            if (!b.remote && b.Lashing.Lashed.Count > 0) b.Lashing.LetAllGo();
            if (!b.remote) BoatRope.CastOff(b, "let go for the load");
        }
    }

    static void LoadBoats(SaveGame save)
    {
        if (save.canoeLaid && CanoeYard.Instance != null && OwnRafts.Instance != null && CanoeYard.Instance.LaunchNow() is Boat canoe && !canoe.remote)
        {
            OwnRafts.Instance.Lay(canoe.Root, save.canoeAt, save.canoeTurn);
            if (save.CanoeKeptWhole)
            {
                canoe.Afloat.Flood(save.canoeWater);
                if (canoe.Anchor != null && save.canoeAnchorOut > 0f) canoe.Anchor.Restore(save.canoeAnchorStone, save.canoeAnchorOut, save.canoeAnchorOnBed);
                canoe.Afloat.ShowTie(OwnRafts.PostNumbered(save.canoeTiedTo), save.canoeTieLength);
            }
        }
        foreach (var l in save.lashings)
        {
            var keep = BoatOf(l.keep);
            var join = BoatOf(l.join);
            if (keep == null || join == null || keep.remote) continue;
            if (join.TryGetComponent(out LashedAtStart outrigger) && outrigger.to == keep) join.transform.position = keep.transform.TransformPoint(LashPlan.OutriggerAt(keep.design));
            if (!BoatLashing.Restore(keep, join, l.beams)) Debug.Log($"SAVE the {join.name} could not be lashed back to the {keep.name}");
        }
    }

    static void BesideMe(IMate o)
    {
        var me = Sailor.Mine;
        if (me == null) return;
        if (me.boat != null) o.PutBack(me.boat, me.Feet + new Vector3(0.8f, 0f, 0f), me.Yaw);
        else o.PutBack(null, me.transform.position + me.transform.right * 1.2f, me.Yaw);
    }

    public const float OpenWaterUnder = 1f;

    public static (Vector3 at, Quaternion turned) OnTheSeaNow(Boat raft, Vector3 at, Quaternion turned)
    {
        var sea = SeaInScene.Handed;
        var islands = Islands.Instance;
        if (!sea.Here || CavesHere.Awaited(at)) return (at, turned);
        float ground = islands != null ? islands.HeightAt(new Vector2(at.x, at.z)) : float.NegativeInfinity;
        if (ground > sea.HeightAt(at) - OpenWaterUnder) return (at, turned);
        var afloat = raft.Afloat.Floating(sea, at);
        return (afloat, raft.Afloat.Level(sea, afloat, turned));
    }

    static void LiftOntoTheHome(SaveGame save)
    {
        if (Islands.Instance == null) return;
        var old = OldWorld.For(save.version, Islands.Instance.seed, IslandWorld.Current);
        if (old != null) Debug.Log("SAVE from before the forest island moved: " + save.Lifted(old.Person, old.Afloat) + " places carried over");
        var lift = HomeLift.For(Islands.Instance.seed, save.homeGrown, IslandWorld.Current);
        if (lift == null) return;
        int moved = save.Lifted(lift.Onto);
        Debug.Log("SAVE made on the smaller home island: " + moved + " places lifted onto the ground");
    }

    IEnumerator Loading(SaveGame save)
    {
        loading = true;
        var cast = Castaway.Instance;
        if (cast != null && save.castaway != null && save.castaway.begun && !cast.Begun) cast.Begin();
        while (cast != null && cast.Begun && cast.Waiting) yield return null;
        yield return AtTheCity(save);
        if (ArrivingDark > 0f) StartCoroutine(Lifting());
        LiftOntoTheHome(save);
        var pace = PaceSettings.Of(save.pace, save.weather);
        if (pace.Given) Pace.UseOfAnotherWorld(pace);
        var landing = new List<Vector2> { LeapPlanned.Flat(save.feet) };
        if (save.raftThere) landing.Add(LeapPlanned.Flat(save.raftAt));
        foreach (var c in save.crew) landing.Add(LeapPlanned.Flat(c.aboard ? c.feet : c.standing));
        var (shift, behind) = NightWaits.Loaded(NightWaits.Wanted, FirstDayWaits.Loaded(Sky.FirstDayWaiting, save.hourShift, save.firstDayWaits), save.nightWaits);
        yield return LeapPlanned.Until(LeapPlanned.Plan(save.world, landing, new[] { landing[0] }, shift), "loading a save");
        GameClock.MoveWorldTo(save.world);
        if (theSky.Here) (theSky.InScene.HourShift, theSky.InScene.DayWaits, theSky.InScene.NightWaits) = (shift, 0f, behind);
        NightWaits.Kept.Read(NightWaits.Written(behind));
        if (save.ChartKept) CrewChart.Load(save.chart);
        ChancesInPlay.Load(save.chance, GameClock.World);
        ChancesInPlay.Freaks.Load(save.freakWaves);
        if (save.RoguesKept) FreakWaves.RaiseAgain(save.rogues);
        HandsLearnt.Mine.Take(save.HandsKnown);
        WordsKept.Loaded = save.spoken;
        AsksKept.Loaded = save.asks;
        SongKept.Loaded = save.song;
        NewHomeKept.Loaded = save.newHome;
        AboardKept.Loaded = save.carried;
        RuinKept.Loaded = save.ruin;
        WingHeld.Loaded = save.wings;
        Shared.Between.loaded = save.between;
        SeaLionKept.Now.loaded = save.seaLion;
        HensKept.Now.loaded = save.hens;
        LastBoatKept.Now.loaded = save.lastBoat;
        FairPlace.Opened();
        ShoresKept.Loaded = save.shores;
        FarTownsKept.Loaded = save.farTowns;
        Shared.Bridges.loaded = save.bridges;
        ChafedSheets.Load(save.chafedLines);
        if (!IceBreaks.Read(save.IceKept ? save.ice : "")) Debug.Log("SAVE the broken ice would not read: none kept");
        else if (save.IceKept && save.ice.Length > 0) Debug.Log($"SAVE the broken ice read: {IceBreaks.Bites.Count} bites, {IceBreaks.Shatters.Count} shattered");
        if (cast != null && cast.Begun && save.castaway != null && save.castaway.begun) cast.Load(save.castaway);
        LetEveryLashingGo();
        var raft = Raft();
        if (raft != null && save.raftThere && !raft.Stowed && !raft.remote)
        {
            var (raftAt, raftTurn) = OnTheSeaNow(raft, save.raftAt, save.raftTurn);
            if (cast != null && cast.Begun) cast.Place(raftAt, raftTurn);
            else
            {
                raft.Body.position = raftAt;
                raft.Body.rotation = raftTurn;
                raft.transform.SetPositionAndRotation(raftAt, raftTurn);
                raft.Sharing.Shared?.Jump(raftAt, raftTurn);
                if (!raft.Body.isKinematic) raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
                raft.Gear.TakeInAnchors();
                raft.Afloat.Jumped();
            }
            raft.Sharing.ShowMast(save.mastBroken);
            raft.Rig.Fit((SailCloth)save.raftCloth);
            raft.Gear.Spare(!save.spareGone);
            if (raft.Sail != null) { raft.Sail.set = save.sailSet; raft.Sail.sheet = save.sheet; }
            if (raft.Rudder != null) raft.Rudder.set = raft.Rudder.angle = save.rudder;
            if (raft.Anchor != null && save.anchorOut > 0f) raft.Anchor.Restore(save.anchorStone, save.anchorOut, save.anchorOnBed);
            raft.Afloat.Flood(save.raftWater);
            raft.Afloat.ShowTie(save.tiedTo == OwnRafts.TiedToHerMooring ? null : OwnRafts.PostNumbered(save.tiedTo), save.tieLength);
            raft.OnSand.LayAsSaved(save.raftSand, save.raftAt, save.raftTurn);
        }
        if (VillageMast.Instance != null) VillageMast.Instance.Load(save.newMastUsed, save.newMastMoved, save.newMastAt, save.newMastTurn);
        foreach (var why in PatchThings.Load(name => save.PatchesOf(name) is { } p ? new PatchThings.Saved(p.thing, p.state, p.dials) : null)) Debug.Log("SAVE patches read as new, " + why);
        Debug.Log($"SAVE patches read for {PatchThings.All.Count} things");
        if (Sandcastles.Instance != null) Sandcastles.Instance.Clear();
        if (Loom.Instance != null) Loom.Instance.Load(save.loomSince, save.loomWoven);
        if (CanoeYard.Instance != null) CanoeYard.Instance.Load(save.canoeLogs, save.canoeLumps, save.canoeLogsAt == SaveGame.NoTime ? double.NaN : save.canoeLogsAt, save.canoeLumpsAt == SaveGame.NoTime ? double.NaN : save.canoeLumpsAt);
        if (OwnRafts.Instance != null) OwnRafts.Instance.Load(save.ownRafts, save.BoatsSaved);
        if (OwnRafts.Instance != null) OwnRafts.Instance.LoadShip(save);
        if (raft != null && !raft.Stowed && save.tiedTo == OwnRafts.TiedToHerMooring && OwnRafts.Instance != null && OwnRafts.Instance.ShipMooring != null) raft.Afloat.ShowTie(OwnRafts.Instance.ShipMooring, save.tieLength);
        LoadBoats(save);
        BoatRailPeg.Load(save.railPegs);
        if (LooseThings.Instance != null) LooseThings.Instance.Load(save.loose, save.pulls, raft != null && !raft.Stowed ? raft : null, save.TorchesSaved, save.MouldsSaved, save.TimberSaved, BoatOf, save.PolesSaved);
        yield return null;

        var s = Sailor.Mine;
        if (s != null)
        {
            var own = OwnRafts.Instance != null ? OwnRafts.Instance.Laid(save.aboardOwn) : null;
            var ship = OwnRafts.Instance != null && save.aboardShip && OwnRafts.Instance.ship != null && !OwnRafts.Instance.ship.Stowed ? OwnRafts.Instance.ship : null;
            if (ship != null) { s.Strand(ship.transform.position, save.yaw); s.Board(ship, ship.transform.TransformPoint(save.feet), save.yaw); }
            else if (own != null) { s.Strand(own.transform.position, save.yaw); s.Board(own, own.transform.TransformPoint(save.feet), save.yaw); }
            else if (save.aboard && raft != null && !raft.Stowed) { s.Strand(raft.transform.position, save.yaw); s.Board(raft, raft.transform.TransformPoint(save.feet), save.yaw); }
            else if (BoatOf(save.aboardBoat) is Boat other) { s.Strand(other.transform.position, save.yaw); s.Board(other, other.transform.TransformPoint(save.feet), save.yaw); }
            else
            {
                s.Strand(save.standing, save.yaw);
                StartCoroutine(OnceTheLandStands(save.standing, save.yaw));
            }
        }
        crewToCome.Expect(save.crew);
        if (Peers.Net.Hosting && save.crew.Count > 0)
        {
            yield return GameClock.WaitReal(1.5f);
            foreach (var c in Crews.Shared)
            {
                if (!Crews.Alive(c) || c is not IMate o || o.IsOwner) continue;
                var at = crewToCome.Come(o.IsCrewPlace);
                if (at == null)
                {
                    Debug.Log($"LOAD crew {o.CrewId}: no place saved for them (saved: {string.Join(", ", save.crew.ConvertAll(k => k.id))}), put beside the host");
                    BesideMe(o);
                    continue;
                }
                Debug.Log($"LOAD crew {o.CrewId}: put back where {at.id} was saved{MenuWords.WhereSaved(at.aboard, at.onShip, at.ownRaft)}");
                o.PutBack(at.aboard ? BoatUnder(at, raft) : null, at.aboard ? at.feet : at.standing, at.yaw);
                settled[o] = Settled;
            }
        }
        if (!KeepsItself) crewToCome.Expect(null);
        CrewChart.GiveTheOldTrack();
        LoadDone();
    }
}
