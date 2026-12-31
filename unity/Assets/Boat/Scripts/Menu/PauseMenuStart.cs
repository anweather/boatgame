using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The menu at the game's start and end: the start's notice, a saved game continued on launch, a new game started over the save, and quitting (PauseMenu).
public partial class PauseMenu
{
    IEnumerator Start()
    {
        var args = CommandLine.Given;
        var start = StartNotice.Of(Store, SaveName, Format, Application.version, args, MarksTheRun(args));
        notice = start.Text;
        updateLine = start.Update;
        if (!start.SaveRefused) MakeTheSavedCityAhead();
        if (start.SaveRefused) Debug.Log("SAVE refused at the start: " + start.Refused);
        if (start.Update != null) Debug.Log("UPDATE the launcher's line at the start: " + start.Update);
        if (System.Array.IndexOf(args, StartedNew) >= 0) keeping = true;
        continuing = !start.SaveRefused && ContinuesOnLaunch(args);
        if (!continuing) SavedStart.Over();
        if (continuing) StartCoroutine(Continuing());
        if (start.OpensTheMenu(args))
        {
            float waited = 0f;
            while (waited < 60f && (waited < 6f || GroundHere.Now != null && !GroundHere.Now.Standing))
            {
                waited += GameClock.FrameTookSeconds;
                yield return null;
            }
            if (!Open) Show(true);
            string picture = StartNotice.PictureAsked(args);
            if (picture != null)
            {
                yield return GameClock.WaitReal(4f);
                ScreenCapture.CaptureScreenshot(picture);
                Debug.Log("SAVE the start's notice pictured in " + picture);
            }
        }
        if (Application.isEditor) yield break;
        yield return GameClock.WaitReal(3f);
        Debug.Log($"SETTINGS the screen is {Screen.width}x{Screen.height} {Screen.fullScreenMode}");
    }

    void OnEnable() => Application.quitting += Leaving;

    void Leaving()
    {
        if (InPlay.AsItIsLeft) SaveNow();
        writing.Finish(WritingWaitedFor);
        UnmarksTheRun();
    }

    public const string FriendsWorldNotSaved = WorldToSave.FriendsWorld;

    bool friendsWorld, left;

    WorldToSave InPlay => new()
    {
        friends = friendsWorld || Crew, waitsToGoOn = continuing, loading = loading || halfBack, savesHere = SavesHere,
        asked = keeping, keptItself = keptItself, ownThere = SaveGame.Saved(Store, SaveName), leftAlready = left,
    };

    void SaveBeforeGoing()
    {
        if (InPlay.AsItIsLeft) SaveNow();
    }

    public bool FriendsWorld => friendsWorld;

    static bool Crew => Peers.Session != null && Peers.Net.Together && !Peers.Net.Hosting;

    public const string NewGame = OpensAtTheSave.NewGame, StartedNew = OpensAtTheSave.StartedNew;

    public static bool SavesHere => Castaway.Instance != null;

    bool ContinuesOnLaunch(string[] args) => !Application.isEditor && SavesHere && !Crew && System.Array.IndexOf(args, NewGame) < 0 && System.Array.IndexOf(args, StartedNew) < 0 && KeptSaves.Any(Store, SaveName);

    IEnumerator Continuing()
    {
        bool there = SavedStart.Now != null;
        if (there) DarkUntilThere();
        while (there && (Sailor.Mine == null || Castaway.Instance is not { Begun: true, Waiting: false })) yield return null;
        float waited = 0f;
        while (!there && waited < 60f && (waited < 1f || Sailor.Mine == null || GroundHere.Now != null && !GroundHere.Now.Standing))
        {
            waited += GameClock.FrameTookSeconds;
            yield return null;
        }
        continuing = false;
        if (Crew)
        {
            Debug.Log("SAVE not continued: in a friend's game by now");
            if (there) NotThereAfterAll();
            yield break;
        }
        Debug.Log("SAVE continued on launch");
        LoadNow();
        if (there && !loading) NotThereAfterAll();
    }

    float newAsked = -10f;

    void AskNewGame()
    {
        if (!KeptSaves.Any(Store, SaveName) || GameClock.RealFrameTime - newAsked < 3f) StartNew();
        else
        {
            newAsked = GameClock.RealFrameTime;
            Say("New game: press again to start over your saved game");
        }
    }

    void StartNew()
    {
        if (Application.isEditor)
        {
            Say("A new game starts from a build, not the Editor");
            return;
        }
        KeepWhatWasBefore();
        var args = new List<string>();
        var given = CommandLine.Given;
        for (int i = 1; i < given.Length; i++)
            if (given[i] != NewGame && given[i] != StartedNew) args.Add(given[i]);
        args.Add(StartedNew);
        Debug.Log("SAVE a new game asked: starting again over the saved one");
        StartAgain(args);
    }

    void KeepWhatWasBefore()
    {
        writing.Finish(WritingWaitedFor);
        try { Debug.Log("SAVE the game before the new one " + (KeptSaves.SetBefore(Store, SaveName, Format) ? "is kept beside it" : "needs no keeping")); }
        catch (System.Exception e) { Debug.LogWarning("SAVE the game before the new one could not be kept: " + e.Message); }
    }

    void StartLike(string hosts, string joining)
    {
        if (Application.isEditor)
        {
            Say("A game starts again from a build, not the Editor");
            return;
        }
        SaveBeforeGoing();
        var args = SameWorld.StartedLike(CommandLine.Given, hosts, joining, MenuWords.IsAddress(joining));
        Debug.Log("START again as the friend's game was started: " + string.Join(" ", args));
        StartAgain(args);
    }

    void StartAgain(List<string> args)
    {
        System.Diagnostics.Process.Start(CommandLine.Given[0], string.Join(" ", args.ConvertAll(a => a.Contains(" ") ? "\"" + a + "\"" : a)));
        left = true;
        Application.Quit();
    }

    public void QuitNow()
    {
        if (InPlay.ByQuit) SaveNow();
        left = true;
        Application.Quit();
    }
}
