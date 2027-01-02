using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

// The menu (Esc, or a gamepad's Start): go on, play together (host, join, leave: what used to be
// under the debug panel), save, load, and leave the game. It is the one place the game puts words on
// the screen. Alone, the world stands still while it is open; in a session it goes on (it is everyone's).
// With a mouse, click; with keys or a pad, up and down and Enter or the south button; the east button
// goes back. A friend's join code is put in on a wheel of its letters (a code has only twenty: the
// stick points at one, the south button takes it; the mouse points and clicks; a keyboard just types).
//
// The save (B16) is a SaveGame (Save/): the menu makes it from the world and puts the world back from it,
// kept with FileSaveStore beside the game's data in Unity's JSON. It is the host's to save and load, and it
// is written on leaving once a save has been made or loaded. Every few minutes the game keeps itself beside it
// (PauseMenuKeeping), and Load says what there is.
public partial class PauseMenu : MonoBehaviour
{
    public static bool Open
    {
        get => MenuRows.Open;
        private set => MenuRows.Open = value;
    }

    public const string SaveName = KeptSaves.Own;
    public static string SaveFile => Path.Combine(GameFolder.Path, SaveName);
    public static ISaveStore Store => new FileSaveStore(GameFolder.Path);
    public static readonly ISaveFormat Format = new UnitySaveJson();

    const float RepeatsAfter = 0.4f, RepeatsEach = 0.12f, PressedAgainWithin = 3f, SaidFor = 4f;

    enum Page { Main, Together, Keys, Code, Settings, Debug, Advanced, Load }

    void Awake()
    {
        useGUILayout = Open;
        Settings.Load();
        SettingsApplied.Apply();
    }

    string notice, updateLine;

    public string Notice => notice;

    public bool LoadingSave => loading;

    public string Said => said;

    public const string CodeLetters = "BCDFGHJKLMNPQRTW6789";
    public const int CodeLength = 6;
    int aimed = -1;
    GUIStyle letter, letterOn, slots;
    Page page;
    int chosen;
    string joinCode = "", said;
    float saidAt = -10f;
    GUIStyle title, item, itemOn, note, field;
    readonly List<(string label, System.Action act)> items = new();
    bool loading;
    bool keeping;
    float loadAsked = -10f;

    int heldWay;
    float nextRepeat;
    static bool byPad;

    public static bool ByPad => byPad;

    Rect chosenAt;
    Texture2D ring;

    public void Toggle()
    {
        if (Open && page != Page.Main) page = Page.Main;
        else Show(!Open);
        chosen = 0;
    }

    public void Move(int way)
    {
        if (items.Count > 0) chosen = (chosen + way + items.Count) % items.Count;
    }

    public void Take()
    {
        if (chosen < items.Count) items[chosen].act();
    }

    public void Side(int way)
    {
        if (page == Page.Settings && chosen < rows.Count && way != 0) Nudge(rows[chosen], way);
        if ((page == Page.Debug || page == Page.Advanced) && debugRows != null && chosen < debugRows.Count && way != 0) debugRows[chosen].side?.Invoke(way);
    }

    static bool InAFriendsNow => Crew && Shared.Crew;

    void InAFriendsWorld()
    {
        friendsWorld = true;
        KeptText.NothingToLoad();
        SeaLionKept.Now.loaded = HensKept.Now.loaded = LastBoatKept.Now.loaded = PassengersKept.Now.loaded = ShelfKept.Now.loaded = WingHeld.Loaded = Shared.Bridges.loaded = Shared.Dam.loaded = null;
    }

    bool heldAlone;

    void Update()
    {
        using var cost = Cost.Of("PauseMenu.Update");
        if (InAFriendsNow) InAFriendsWorld();
        KeepItself();
        PutTheCrewBack();
        var kb = Keyboard.current;
        var pad = Gamepad.current;
        var mouse = Mouse.current;
        if (pad != null && Touched(pad)) byPad = true;
        if (mouse != null && (mouse.delta.ReadValue().sqrMagnitude > 4f || mouse.leftButton.wasPressedThisFrame)) byPad = false;
        if (Open) Cursor.visible = !byPad;
        bool toggle = kb != null && kb.escapeKey.wasPressedThisFrame || pad != null && pad.startButton.wasPressedThisFrame;
        if (toggle) Toggle();
        if (!Open) return;
        FollowTheSession();
        if (pad != null && pad.buttonEast.wasPressedThisFrame) Back();
        if (page == Page.Code)
        {
            CodeInput(kb, pad);
            return;
        }
        bool typing = GUI.GetNameOfFocusedControl() == "code";
        MoveHeld(Along(kb, pad, typing));
        Side(Sideways(kb, pad, typing));
        bool take = kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) || pad != null && pad.buttonSouth.wasPressedThisFrame;
        if (take) Take();
    }

    static bool Touched(Gamepad pad) => pad.wasUpdatedThisFrame && (pad.leftStick.ReadValue().magnitude > 0.3f || pad.dpad.ReadValue().sqrMagnitude > 0.1f || pad.leftTrigger.ReadValue() > 0.4f || pad.rightTrigger.ReadValue() > 0.4f
        || pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame || pad.startButton.wasPressedThisFrame);

    static int Along(Keyboard kb, Gamepad pad, bool typing)
    {
        if (kb != null && (kb.downArrowKey.isPressed || kb.sKey.isPressed && !typing) || pad != null && (pad.dpad.down.isPressed || pad.leftStick.down.isPressed)) return 1;
        return kb != null && (kb.upArrowKey.isPressed || kb.wKey.isPressed && !typing) || pad != null && (pad.dpad.up.isPressed || pad.leftStick.up.isPressed) ? -1 : 0;
    }

    static int Sideways(Keyboard kb, Gamepad pad, bool typing)
    {
        if (pad != null && (pad.dpad.left.wasPressedThisFrame || pad.leftStick.left.wasPressedThisFrame)) return -1;
        if (pad != null && (pad.dpad.right.wasPressedThisFrame || pad.leftStick.right.wasPressedThisFrame)) return 1;
        if (kb != null && (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame && !typing)) return -1;
        return kb != null && (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame && !typing) ? 1 : 0;
    }

    void MoveHeld(int held)
    {
        float now = GameClock.RealFrameTime;
        if (held != heldWay)
        {
            heldWay = held;
            nextRepeat = now + RepeatsAfter;
            if (held != 0) Move(held);
        }
        else if (held != 0 && now >= nextRepeat)
        {
            nextRepeat = now + RepeatsEach;
            Move(held);
        }
    }

    public void Back()
    {
        if (page == Page.Code) page = Page.Together;
        else if (page == Page.Advanced) page = Page.Debug;
        else if (page != Page.Main) page = Page.Main;
        else Show(false);
        chosen = 0;
    }

    public static bool Alone => Peers.Session == null || !Peers.Net.Together;

    public void FollowTheSession()
    {
        if (!Open || Alone == heldAlone) return;
        heldAlone = Alone;
        GameClock.Hold(heldAlone);
    }

    public void Show(bool open)
    {
        Open = open;
        if (open) LookForSaves();
        useGUILayout = open;
        page = Page.Main;
        aimed = -1;
        heldAlone = Alone;
        GameClock.Hold(open && heldAlone);
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }

    void OnDisable()
    {
        Application.quitting -= Leaving;
        if (Open) Show(false);
        LoadDone();
    }

    void Ring()
    {
        if (!byPad || chosenAt.width <= 0f) return;
        if (ring == null) ring = ScreenMarks.Ring();
        float size = 22f;
        GUI.DrawTexture(new Rect(chosenAt.x - size - 8f, chosenAt.y + (chosenAt.height - size) * 0.5f, size, size), ring);
    }

    void Say(string words)
    {
        said = words;
        saidAt = GameClock.RealFrameTime;
    }

    void OnGUI()
    {
        using var cost = Cost.Of("PauseMenu.OnGUI");
        DrawArriving();
        if (!Open) return;
        if (title == null) MakeStyles();
        ScreenMarks.Fill(ScreenMarks.Whole, new Color(0f, 0f, 0f, 0.6f));
        GUI.color = Color.white;
        if (page == Page.Code)
        {
            DrawCode();
            return;
        }
        items.Clear();
        const float wide = 420f;
        float x = (Screen.width - wide) * 0.5f, y = Mathf.Max(40f, Screen.height * 0.5f - 250f);
        GUILayout.BeginArea(new Rect(x, y, wide, Screen.height - y - 20f));
        GUILayout.Label(page == Page.Main ? "Boat" : page == Page.Together ? "Play together" : page.ToString(), title);
        GUILayout.Space(14f);
        DrawPage();
        GUILayout.EndArea();
    }

    void DrawPage()
    {
        switch (page)
        {
            case Page.Settings:
                DrawSettings();
                break;
            case Page.Debug:
            case Page.Advanced:
                DrawDebug();
                break;
            default:
                DrawList();
                break;
        }
    }

    void DrawList()
    {
        var net = Peers.Session;
        bool together = !Alone, crew = Crew;
        if (page == Page.Main) AddMain(together, crew);
        else if (page == Page.Keys) AddKeys();
        else if (page == Page.Load) AddLoad();
        else AddTogether(net, together, crew);
        DrawItems();
        if (page == Page.Main && crew) GUILayout.Label(MenuWords.HostSaves, note);
        if (page == Page.Together && net != null && !together) DrawCodeTyped();
        Ring();
        GUILayout.Space(16f);
        DrawSaid();
    }

    void MakeStyles()
    {
        title = new GUIStyle(GUI.skin.label) { fontSize = 30, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        item = new GUIStyle(GUI.skin.button) { fontSize = 18, fixedHeight = 40 };
        itemOn = new GUIStyle(item) { fontStyle = FontStyle.Bold };
        itemOn.normal.textColor = itemOn.hover.textColor = new Color(1f, 0.92f, 0.7f);
        note = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter, wordWrap = true, richText = true };
        field = new GUIStyle(GUI.skin.textField) { fontSize = 18, alignment = TextAnchor.MiddleCenter, fixedHeight = 36 };
    }

    void GoTo(Page to)
    {
        page = to;
        chosen = 0;
    }

    void AddBack() => items.Add(("Back", () => GoTo(Page.Main)));

    static string PressAgain(string label, float asked) => GameClock.RealFrameTime - asked < PressedAgainWithin ? label + ": press again" : label;

    static string Moves() => Keyboard.current is { } kb ? MenuWords.Moving(kb.wKey.displayName, kb.aKey.displayName, kb.sKey.displayName, kb.dKey.displayName) : MenuWords.Moving(null, null, null, null);

    void AddKeys()
    {
        GUILayout.Label(MenuWords.Keys(byPad, Moves()), note);
        GUILayout.Space(10f);
        AddBack();
    }

    void AddMain(bool together, bool crew)
    {
        if (notice != null) GUILayout.Label("<b>" + notice + "</b>", note);
        if (notKept != null) GUILayout.Label("<b>" + notKept + "</b>", note);
        items.Add(("Resume", () => Show(false)));
        items.Add(("Play together", () => GoTo(Page.Together)));
        if (!crew && SavesHere) items.Add(("Save", SaveNow));
        if (!crew && SavesHere && saves.Count == 1) items.Add((PressAgain(KeptSaves.OneRow(saves[0].words), loadAsked), () => AskLoad(saves[0].name)));
        if (!crew && SavesHere && saves.Count > 1) items.Add(("Load", () => GoTo(Page.Load)));
        if (!together && SavesHere) items.Add((PressAgain("New game", newAsked), AskNewGame));
        items.Add(("Settings", () => GoTo(Page.Settings)));
        items.Add(("Keys", () => GoTo(Page.Keys)));
        items.Add(("Debug", () => GoTo(Page.Debug)));
        items.Add(("Quit", QuitNow));
    }

    void AddLoad()
    {
        foreach (var (name, words) in saves) items.Add((PressAgain(words, loadAskedOf == name ? loadAsked : -10f), () => AskLoad(name)));
        AddBack();
    }

    void DrawItems()
    {
        if (chosen >= items.Count) chosen = Mathf.Max(0, items.Count - 1);
        for (int i = 0; i < items.Count; i++)
        {
            if (GUILayout.Button(items[i].label, i == chosen ? itemOn : item))
            {
                chosen = i;
                items[i].act();
                break;
            }
            if (i == chosen) chosenAt = GUILayoutUtility.GetLastRect();
        }
    }

    void DrawSaid()
    {
        if (GameClock.RealFrameTime - saidAt < SaidFor) GUILayout.Label("<b>" + said + "</b>", note);
    }
}
