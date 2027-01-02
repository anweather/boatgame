using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

// The shaders' forms made ready ahead where Unity knows no pipeline states (Direct3D 11; WarmAhead has the other machines): the lists of the tour (FormList, StreamingAssets/FirstMet), a file a place, in WarmOrder's order. Behind the dark screen the nearest place's and every dear one, timed to the end of the drawing thread's work, so that the machine's own pace is known; a start with no dark screen of its own (in the cave, under the sea, a game that goes on) is kept dark here for them, ShutFor at most; once one plays the rest, a few a frame as WarmPace allows, and never one that would hold a frame longer than WarmOrder.HoldsAtMost. unity/docs/first-met.md.
public sealed class WarmByName : MonoBehaviour
{
    const int MostAtOnce = 4, MostInTheDark = 64, OverAll = -1000;
    const string InADarkPlace = "DARK_PLACES";
    const float ShutFor = StartHold.FormsFor, AskedAgainPast = 400f;

    readonly FormsHere here = new();
    readonly WarmPace pace = new();
    WarmOrder order;
    Vector2 stood;
    List<ListedForm> batch;
    GUIStyle words;
    GraphicsStateCollection making;
    RenderTexture dot;
    Texture2D read;
    double held, darkMs;
    int inTheDark;
    bool shut;
    float shutFrom = float.NaN;

    static bool WakesInTheDark => Castaway.Instance is { Begun: true, Waiting: true };

    bool Dark => shut || WakesInTheDark || Castaway.Instance is { Hold: { HiddenElsewhere: true } };

    static string Say(string words, params object[] with) => "WARM AHEAD " + string.Format(CultureInfo.InvariantCulture, words, with);

    static double Since(long from) => (GameClock.Ticks - from) * 1000.0 / GameClock.TicksASecond;

    public static void Begin(string folder)
    {
        var files = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.forms.txt") : new string[0];
        if (files.Length == 0)
        {
            Debug.Log(Say("nothing: no recording for {0} is kept with this build (node tools/measure/play/forms-tour.mjs)", WarmAhead.Kind));
            return;
        }
        System.Array.Sort(files, System.StringComparer.Ordinal);
        long from = GameClock.Ticks;
        var lists = new List<FormList>();
        foreach (string f in files) lists.Add(FormList.Read(Path.GetFileName(f).Replace(".forms.txt", ""), File.ReadAllText(f), WarmAhead.Kind));
        var go = new GameObject("Warm by name");
        DontDestroyOnLoad(go);
        go.AddComponent<WarmByName>().From(lists);
        Debug.Log(Say("{0} places read in {1:0.0} ms, recorded on {2}", lists.Count, Since(from), lists[0].card));
        FramePhases.Now.Install(true);
    }

    List<FormList> lists;

    void From(List<FormList> read) => lists = read;

    void Stands()
    {
        var at = IslandPlan.Focus;
        if (order != null && (at - stood).sqrMagnitude < AskedAgainPast * AskedAgainPast) return;
        stood = at;
        int world = Islands.Instance != null ? Islands.Instance.seed : GroundHere.FirstSeed;
        double Off(FormList l) => WarmOrder.Off(l, world, at.x, at.y);
        if (order == null) order = new WarmOrder(lists, Off, here.Has, InADarkPlace);
        else order.Stand(Off);
    }

    void OnDestroy()
    {
        if (making != null) Destroy(making);
        if (dot != null) Destroy(dot);
        if (read != null) Destroy(read);
    }

    void Update()
    {
        using var cost = Cost.Of("WarmByName.Update");
        if (Islands.Instance == null || float.IsNaN(shutFrom) && Opens()) return;
        Stands();
        Shuts();
        bool dark = Dark;
        if (batch != null) Followed();
        else if (!dark) pace.Quiet(FramePhases.Now.Ms);
        if (dark) InTheDark();
        else if (order.Done(false)) Ends();
        else Beside();
        if (Castaway.Instance is { } start) (start.Hold.FormsInHand, start.Hold.FormsAreNew) = (!GameClock.Scripted && enabled && order.WantsTheDark, order.New);
    }

    bool Opens()
    {
        (shutFrom, shut) = (GameClock.RealSeconds, !GameClock.Scripted && !GameClock.FramesFixed && !WakesInTheDark);
        useGUILayout = false;
        return true;
    }

    void Shuts()
    {
        shut &= order.WantsTheDark && GameClock.RealSeconds - shutFrom < (order.New && !WakesInTheDark ? StartHold.FormsForTheFirstTime : ShutFor);
    }

    void OnGUI()
    {
        using var cost = Cost.Of("WarmByName.OnGUI");
        if (!shut || Event.current.type != EventType.Repaint) return;
        GUI.depth = OverAll;
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        if (order is { New: true }) GUI.Label(new Rect(0, 0, Screen.width, Screen.height), StartHold.FirstTime, words ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Screen.height / 45 });
    }

    void InTheDark()
    {
        var next = order.Next(true, order.New ? WarmOrder.NewFrameMs : WarmOrder.DarkFrameMs, MostInTheDark);
        if (next.Count == 0) return;
        Waited();
        long from = GameClock.Ticks;
        Make(next);
        Waited();
        double ms = Since(from);
        order.Took(next, ms);
        darkMs += ms;
        inTheDark += next.Count;
    }

    void Beside()
    {
        int most = pace.Next(WarmPace.FrameMs, MostAtOnce);
        if (most == 0) return;
        var next = order.Next(false, WarmPace.FrameMs, most);
        if (next.Count == 0) return;
        long from = GameClock.Ticks;
        Make(next);
        held = Since(from);
        batch = next;
    }

    void Followed()
    {
        double ms = System.Math.Max(held, pace.Beyond(FramePhases.Now.Ms));
        pace.Took(ms, batch.Count, WarmPace.FrameMs);
        order.Took(batch, ms, false);
        batch = null;
    }

    void Make(List<ListedForm> forms)
    {
        if (making != null) Destroy(making);
        making = new GraphicsStateCollection();
        foreach (var f in forms) here.Add(making, f.form);
        making.WarmUp().Complete();
    }

    void Waited()
    {
        if (dot == null)
        {
            dot = new RenderTexture(1, 1, 0) { hideFlags = HideFlags.DontSave };
            read = new Texture2D(1, 1, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave };
        }
        var was = RenderTexture.active;
        RenderTexture.active = dot;
        read.ReadPixels(new Rect(0, 0, 1, 1), 0, 0, false);
        RenderTexture.active = was;
    }

    void Ends()
    {
        Debug.Log(Say("done {0:0} s after the start: {1} of {2} forms made ready, {3} of them behind the dark in {4:0} ms; the longest a batch held a frame since {5:0.0} ms, {6} over their time; {7} dear ones left to be met, {8} this build has no more; this machine takes {9:0.00} times what the recording's took",
            GameClock.RealSeconds, order.Made, order.All, inTheDark, darkMs, pace.Longest, pace.Over, order.DearLeft, order.Gone, order.Factor));
        enabled = false;
    }
}
