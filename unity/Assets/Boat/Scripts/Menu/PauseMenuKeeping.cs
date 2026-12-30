using System.Collections.Generic;
using UnityEngine;

// The game keeping itself every few minutes (#1730, -keeps-itself): when, by KeepingTime and the quiet of the moment here; what, gathered on this frame as the menu's Save gathers it; the text and the file made on a worker (KeptWriting) beside the player's own save; no word but one line in the menu when it cannot be written. The mark of a run that has not ended (RunMark) and the log of one that stopped by itself, and the crew put back where they were kept as each joins again (CrewToCome).
public partial class PauseMenu
{
    static readonly bool KeepsItself = CommandLine.Has("-keeps-itself");

    const int WritingWaitedFor = 5000;
    const float Settled = -1f;

    readonly KeepingTime keepingTime = new();
    readonly KeptWriting writing = new();
    readonly CrewToCome crewToCome = new();
    readonly Dictionary<IMate, float> settled = new();
    List<(string name, string words)> saves = new();
    System.Func<bool> quietHere;
    string notKept;
    bool continuing, keptItself;
    double writtenFrom;

    void LookForSaves()
    {
        try { saves = KeptSaves.Rows(KeptSaves.All(Store, SaveName), GameClock.WallNow); }
        catch (System.Exception e)
        {
            saves = new();
            Debug.LogWarning("SAVES could not be looked for: " + e.Message);
        }
    }

    bool MayKeep => SavesHere && !loading && !halfBack && !continuing && !friendsWorld && !Crew && !writing.Busy && Sailor.Mine != null;

    void KeepItself()
    {
        if (!KeepsItself) return;
        Rehearse();
        if (writing.Ended(out var failed)) WasKept(failed);
        quietHere ??= QuietHere;
        bool askedFor = keepingTime.Asked;
        if (!keepingTime.Step(GameClock.Held ? 0f : GameClock.FrameTookSeconds, MayKeep, quietHere, KeepSoon.Asked)) return;
        try
        {
            double from = GameClock.WorkerSeconds;
            string chart = CrewChart.TextNow();
            double drawn = GameClock.WorkerSeconds;
            var save = Gathered(KeptText.Asks.Saved, chart);
            double gathered = GameClock.WorkerSeconds;
            var patches = StillOfEveryThing();
            double all = GameClock.WorkerSeconds;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "KEPT gathered in {0:0.00} ms{3} (the chart {4:0.00}, the world {5:0.00}, what is wet and burnt {6:0.00}), {1} loose things, {2} of the crew",
                (all - from) * 1000.0, save.loose.Count, save.crew.Count, askedFor ? " after " + KeepSoon.Why : "", (drawn - from) * 1000.0, (gathered - drawn) * 1000.0, (all - gathered) * 1000.0));
            writtenFrom = GameClock.WorkerSeconds;
            writing.Begin(Store, () => Format.Write(Patched(save, patches)));
        }
        catch (System.Exception e)
        {
            WasKept(e);
        }
    }

    bool rehearsed;

    void Rehearse()
    {
        if (rehearsed || !FrameShare.Now.InTheDark || Sailor.Mine == null || !SavesHere) return;
        rehearsed = true;
        try
        {
            _ = Gathered(KeptText.Asks.Saved, CrewChart.TextNow());
            _ = StillOfEveryThing();
        }
        catch (System.Exception e) { Debug.LogWarning("KEPT could not be rehearsed: " + e.Message); }
    }

    void WasKept(System.Exception failed)
    {
        if (failed == null) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "KEPT written {0:0} ms later, by a worker", (GameClock.WorkerSeconds - writtenFrom) * 1000.0));
        else if (notKept == null) Debug.LogWarning("KEPT not: " + failed);
        keptItself |= failed == null;
        notKept = failed == null ? null : SaveGame.NotKept(GameFolder.Path);
        if (Open) LookForSaves();
    }

    bool QuietHere()
    {
        var me = Sailor.Mine;
        var at = me.transform.position;
        var sky = theSky.InScene;
        var wash = WashUp.Instance;
        return new QuietMoment
        {
            inTheAir = me.InAir,
            knockedDown = me.Knocked.Down || me.Shock.Down,
            sliding = me.Sliding,
            washingUp = wash != null && (wash.Washing || wash.Dark > 0f),
            overboardFar = wash != null && wash.Adrift > 0f || AMateIsAdrift(),
            underWater = me.Diving,
            freakWaveComing = ChancesInPlay.Book is { IsWaiting: true } book && book.Waiting.Kind == ChanceKind.BigSea,
            landRaised = GroundHere.Now != null && !GroundHere.Now.Standing,
            waveOver = theSea.Here ? theSea.InScene.BreakingAt(at) : 0f,
            squall = sky != null ? WeatherCells.Squall(World.Of(theSky.PlaceHere), sky.Systems) : 0f,
            sinceGust = sky != null ? GameClock.World - sky.gustStrikes : double.NaN,
            gustWarned = Sky.GustWarns,
            gustHolds = Sky.GustHolds,
        }.Quiet;
    }

    static bool AMateIsAdrift()
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && !c.IsOwner && c.InWater && WashUp.NearestBoat(c.Feet) > WashUp.BoatWithin) return true;
        return false;
    }

    void PutTheCrewBack()
    {
        if (loading || continuing || !Peers.Net.Hosting || Sailor.Mine == null) return;
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || c is not IMate o || o.IsOwner || !o.IsSpawned) continue;
            if (!settled.TryGetValue(o, out float since)) settled[o] = since = 0f;
            if (since == Settled)
            {
                crewToCome.Saw(o.CrewId, o.Feet);
                continue;
            }
            if (!CrewToCome.Heard(o.Feet, o.OnBoat != null)) continue;
            settled[o] = since + GameClock.FrameTookSeconds;
            if (since < CrewToCome.SettlesFor) continue;
            settled[o] = Settled;
            var at = crewToCome.Come(o.IsCrewPlace);
            if (at == null)
            {
                ComesToMe(o);
                continue;
            }
            var on = at.aboard ? BoatUnder(at, Raft()) : null;
            bool there = !at.aboard || on != null && !on.Stowed;
            var place = there && at.aboard ? on.transform.TransformPoint(at.feet) : at.standing;
            bool near = there && CrewToCome.StillNear(place, Sailor.Mine.transform.position);
            Debug.Log($"KEPT crew {o.CrewId} is here again: {(near ? "put back where they were kept" + MenuWords.WhereSaved(at.aboard, at.onShip, at.ownRaft) : "their place is far from here by now, so they stay by the host")}");
            if (near) o.PutBack(on, at.aboard ? at.feet : at.standing, at.yaw);
            else ComesToMe(o);
        }
    }

    void ComesToMe(IMate o)
    {
        if (!crewToCome.ComesToTheHost(o.CrewId, o.Feet, o.OnBoat != null && o.OnBoat.Stowed, Sailor.Mine.transform.position)) return;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CREW {0} joined at ({1:0}, {2:0}), where their own game had them: put beside the host", o.CrewId, o.Feet.x, o.Feet.z));
        BesideMe(o);
    }

    static string MarkOf(System.Diagnostics.Process run) => RunMark.Of(run.Id, run.StartTime.Ticks, run.ProcessName);

    static string Mine
    {
        get
        {
            using var me = System.Diagnostics.Process.GetCurrentProcess();
            return MarkOf(me);
        }
    }

    static bool Runs(int process, string mark)
    {
        try
        {
            using var other = System.Diagnostics.Process.GetProcessById(process);
            return !other.HasExited && MarkOf(other) == mark;
        }
        catch (System.Exception)
        {
            return false;
        }
    }

    static bool Marks => KeepsItself && !Application.isEditor;

    string MarksTheRun(string[] args)
    {
        if (!Marks) return null;
        try
        {
            string mine = Mine;
            another = RunMark.Another(Store, mine, Runs);
            if (another != null) StartCoroutine(TwoAtOnce(another));
            bool stopped = RunMark.Left(Store, mine, Runs);
            RunMark.Begin(Store, mine);
            if (!stopped) return null;
            KeepTheLog();
            var on = ContinuesOnLaunch(args) ? KeptSaves.Read(Store, SaveName, Format, out _) : null;
            string says = RunMark.Says(on != null ? KeptSaves.AtSaid(on.when) : null, GameClock.WallNow);
            Debug.Log("RUN the one before did not end: " + says);
            return says;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("RUN not marked: " + e.Message);
            return null;
        }
    }

    string another;

    System.Collections.IEnumerator TwoAtOnce(string other)
    {
        yield return GameClock.WaitReal(RunMark.GoesWithin);
        if (!RunMark.StillThere(other, Runs)) yield break;
        notice = string.IsNullOrEmpty(notice) ? RunMark.Twice : RunMark.Twice + "\n" + notice;
        Debug.Log("RUN another copy of the game is open: " + other);
        if (!Open) Show(true);
    }

    static void KeepTheLog()
    {
        string log = Application.consoleLogPath, notes = PlaytestNote.Folder;
        var now = GameClock.WallNow;
        LowWork.Run(() =>
        {
            try { Debug.Log("RUN its log is kept in " + (RunMark.KeepLog(log, notes, now) ?? "no place: there is none")); }
            catch (System.Exception e) { Debug.LogWarning("RUN its log could not be kept: " + e.Message); }
        });
    }

    static void UnmarksTheRun()
    {
        if (!Marks) return;
        try { RunMark.End(Store, Mine); }
        catch (System.Exception e) { Debug.LogWarning("RUN its mark could not be taken away: " + e.Message); }
    }
}
