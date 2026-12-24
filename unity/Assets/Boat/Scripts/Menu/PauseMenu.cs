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
// is written on leaving once a save has been made or loaded.
public partial class PauseMenu : MonoBehaviour
{
    public static bool Open
    {
        get => MenuRows.Open;
        private set => MenuRows.Open = value;
    }

    public const string SaveName = "save.json";
    public static string SaveFile => Path.Combine(GameFolder.Path, SaveName);
    public static ISaveStore Store => new FileSaveStore(GameFolder.Path);
    public static readonly ISaveFormat Format = new UnitySaveJson();

    enum Page { Main, Together, Keys, Code, Settings, Debug, Advanced }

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

    bool heldAlone;

    void Update()
    {
        using var cost = Cost.Of("PauseMenu.Update");
        if (Crew && Shared.Crew) friendsWorld = true;
        var kb = Keyboard.current;
        var pad = Gamepad.current;
        var mouse = Mouse.current;
        if (pad != null && (pad.wasUpdatedThisFrame && (pad.leftStick.ReadValue().magnitude > 0.3f || pad.dpad.ReadValue().sqrMagnitude > 0.1f || pad.leftTrigger.ReadValue() > 0.4f || pad.rightTrigger.ReadValue() > 0.4f
            || pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame || pad.startButton.wasPressedThisFrame))) byPad = true;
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
        int held = 0;
        if (kb != null && (kb.downArrowKey.isPressed || kb.sKey.isPressed && !typing) || pad != null && (pad.dpad.down.isPressed || pad.leftStick.down.isPressed)) held = 1;
        else if (kb != null && (kb.upArrowKey.isPressed || kb.wKey.isPressed && !typing) || pad != null && (pad.dpad.up.isPressed || pad.leftStick.up.isPressed)) held = -1;
        float now = GameClock.RealFrameTime;
        if (held != heldWay)
        {
            heldWay = held;
            nextRepeat = now + 0.4f;
            if (held != 0) Move(held);
        }
        else if (held != 0 && now >= nextRepeat)
        {
            nextRepeat = now + 0.12f;
            Move(held);
        }
        int side = 0;
        if (kb != null && (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame && !typing)) side = 1;
        if (kb != null && (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame && !typing)) side = -1;
        if (pad != null && (pad.dpad.right.wasPressedThisFrame || pad.leftStick.right.wasPressedThisFrame)) side = 1;
        if (pad != null && (pad.dpad.left.wasPressedThisFrame || pad.leftStick.left.wasPressedThisFrame)) side = -1;
        Side(side);
        bool take = kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) || pad != null && pad.buttonSouth.wasPressedThisFrame;
        if (take) Take();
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
        if (ring == null) ring = HelmHud.Round(64, 0.74f, 0.92f);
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
        if (title == null)
        {
            title = new GUIStyle(GUI.skin.label) { fontSize = 30, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            item = new GUIStyle(GUI.skin.button) { fontSize = 18, fixedHeight = 40 };
            itemOn = new GUIStyle(item) { fontStyle = FontStyle.Bold };
            itemOn.normal.textColor = itemOn.hover.textColor = new Color(1f, 0.92f, 0.7f);
            note = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter, wordWrap = true, richText = true };
            field = new GUIStyle(GUI.skin.textField) { fontSize = 18, alignment = TextAnchor.MiddleCenter, fixedHeight = 36 };
        }
        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        if (page == Page.Code)
        {
            DrawCode();
            return;
        }

        var net = Peers.Session;
        bool together = net != null && Peers.Net.Together;
        bool crew = together && !Peers.Net.Hosting;
        items.Clear();
        const float wide = 420f;
        float x = (Screen.width - wide) * 0.5f, y = Mathf.Max(40f, Screen.height * 0.5f - 250f);
        GUILayout.BeginArea(new Rect(x, y, wide, Screen.height - y - 20f));
        GUILayout.Label(page == Page.Main ? "Boat" : page == Page.Keys ? "Keys" : page == Page.Settings ? "Settings" : page == Page.Debug ? "Debug" : page == Page.Advanced ? "Advanced" : "Play together", title);
        GUILayout.Space(14f);

        if (page == Page.Main)
        {
            if (notice != null) GUILayout.Label("<b>" + notice + "</b>", note);
            items.Add(("Resume", () => Show(false)));
            items.Add(("Play together", () => { page = Page.Together; chosen = 0; }));
            if (!crew && SavesHere) items.Add(("Save", SaveNow));
            if (!crew && SavesHere && SaveGame.Saved(Store, SaveName)) items.Add((GameClock.RealFrameTime - loadAsked < 3f ? "Load: press again" : "Load", AskLoad));
            if (!together && SavesHere) items.Add((GameClock.RealFrameTime - newAsked < 3f ? "New game: press again" : "New game", AskNewGame));
            items.Add(("Settings", () => { page = Page.Settings; chosen = 0; }));
            items.Add(("Keys", () => { page = Page.Keys; chosen = 0; }));
            items.Add(("Debug", () => { page = Page.Debug; chosen = 0; }));
            items.Add(("Quit", QuitNow));
        }
        else if (page == Page.Settings)
        {
            MakeRows();
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(row.name, i == chosen ? itemOn : item, GUILayout.Width(row.toggle ? 300f : 170f))) { chosen = i; if (row.toggle) Nudge(row, 1); }
                if (i == chosen) chosenAt = GUILayoutUtility.GetLastRect();
                GUILayout.Space(12f);
                float was = row.get(), now;
                if (row.toggle) now = GUILayout.Toggle(was > 0.5f, "", GUILayout.Width(40f), GUILayout.Height(40f)) ? 1f : 0f;
                else
                {
                    GUILayout.BeginVertical();
                    GUILayout.Space(16f);
                    now = GUILayout.HorizontalSlider(was, row.min, row.max);
                    GUILayout.EndVertical();
                    GUILayout.Space(8f);
                    GUILayout.Label(row.value != null ? row.value(was) : "", note, GUILayout.Width(90f), GUILayout.Height(40f));
                }
                GUILayout.EndHorizontal();
                if (!Mathf.Approximately(now, was)) { chosen = i; SetRow(row.key, row.step >= 1f ? Mathf.Round(now) : now); }
                items.Add((row.name, () => { if (row.toggle) Nudge(row, 1); }));
            }
            string about = chosen < rows.Count ? rows[chosen].about?.Invoke() : null;
            if (!string.IsNullOrEmpty(about)) GUILayout.Label(about, note);
            GUILayout.Space(10f);
            if (GUILayout.Button("Back", chosen == rows.Count ? itemOn : item)) { page = Page.Main; chosen = 0; }
            if (chosen == rows.Count) chosenAt = GUILayoutUtility.GetLastRect();
            items.Add(("Back", () => { page = Page.Main; chosen = 0; }));
            GUILayout.Space(16f);
            if (GameClock.RealFrameTime - saidAt < 4f) GUILayout.Label("<b>" + said + "</b>", note);
            Ring();
            GUILayout.EndArea();
            return;
        }
        else if (page == Page.Debug || page == Page.Advanced)
        {
            DrawDebug();
            GUILayout.EndArea();
            return;
        }
        else if (page == Page.Keys)
        {
            GUILayout.Label(MenuWords.Keys(byPad), note);
            GUILayout.Space(10f);
            items.Add(("Back", () => { page = Page.Main; chosen = 0; }));
        }
        else
        {
            if (net != null) GUILayout.Label(net.Status, note);
            if (net != null && net.Voice != null && together) GUILayout.Label(net.Voice, note);
            GUILayout.Space(8f);
            if (crew) GUILayout.Label("Players can hurt players: " + (HostRules.PlayersHurtPlayers ? "on" : "off") + " (the host's choice)", note);
            else items.Add(("Players can hurt players: " + (Settings.PlayersHurtPlayers ? "on" : "off"), () => { Settings.PlayersHurtPlayers = !Settings.PlayersHurtPlayers; Settings.Save(); }));
            if (net != null && together) items.Add(("Leave", net.Leave));
            else if (net != null)
            {
                if (net.StartsLike != null) items.Add((SameWorld.StartAgain, () => StartLike(net.StartsLike, net.JoiningTo)));
                items.Add(("Host", net.HostOnline));
                items.Add(("Host on this network", net.Host));
                items.Add((MenuWords.JoinWithCode, () => { page = Page.Code; aimed = -1; }));
            }
            if (net != null && !together && joinCode.Trim().Length > 0)
                items.Add((MenuWords.JoinTyped(joinCode), () =>
                {
                    string to = joinCode.Trim();
                    if (MenuWords.IsAddress(to)) net.Join(to);
                    else { joinCode = to.ToUpperInvariant(); net.JoinOnline(joinCode); }
                }));
            items.Add(("Back", () => { page = Page.Main; chosen = 0; }));
        }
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
        if (page == Page.Main && crew) GUILayout.Label(MenuWords.HostSaves, note);
        if (page == Page.Together && net != null && !together)
        {
            GUILayout.Space(12f);
            GUILayout.Label(MenuWords.TypedBox, note);
            GUI.SetNextControlName("code");
            joinCode = GUILayout.TextField(joinCode, 40, field);
        }
        Ring();
        GUILayout.Space(16f);
        if (GameClock.RealFrameTime - saidAt < 4f) GUILayout.Label("<b>" + said + "</b>", note);
        GUILayout.EndArea();
    }
}
