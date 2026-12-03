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
public class PauseMenu : MonoBehaviour
{
    /// <summary>The menu is open (a player's hands and feet are still while it is).</summary>
    public static bool Open { get; private set; }

    public const string SaveName = "save.json";
    public static string SaveFile => Path.Combine(GameFolder.Path, SaveName);
    public static ISaveStore Store => new FileSaveStore(GameFolder.Path);
    public static readonly ISaveFormat Format = new UnitySaveJson();

    enum Page { Main, Together, Keys, Code, Settings, Debug, Advanced }

    // A row of the Settings page: its word, how to read and set its value, its range and a step for the keys
    // and the pad (left and right), and whether it is a two-way toggle.
    sealed class Row
    {
        public string name;
        public System.Func<float> get;
        public System.Action<float> set;
        public float min, max, step;
        public bool toggle;
    }
    readonly List<Row> rows = new();
    Resolution[] sizes;

    void Awake()
    {
        useGUILayout = Open;
        Settings.Load();
        SettingsApplied.Apply();
    }

    string notice;

    public string Notice => notice;

    public bool LoadingSave => loading;

    IEnumerator Start()
    {
        notice = SaveGame.Refused(Store, SaveName, Format, Application.version);
        if (notice == null) MakeTheSavedCityAhead();
        if (notice != null)
        {
            Debug.Log("SAVE refused at the start: " + notice);
            float waited = 0f;
            while (waited < 60f && (waited < 6f || Islands.Instance != null && !Islands.Instance.Ready))
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            if (!Open) Show(true);
            string picture = PictureAsked();
            if (picture != null)
            {
                yield return new WaitForSecondsRealtime(4f);
                ScreenCapture.CaptureScreenshot(picture);
                Debug.Log("SAVE the start's notice pictured in " + picture);
            }
        }
        // (In a build, what the screen came to, a little after: for a test.)
        if (Application.isEditor) yield break;
        yield return new WaitForSecondsRealtime(3f);
        Debug.Log($"SETTINGS the screen is {Screen.width}x{Screen.height} {Screen.fullScreenMode}");
    }

    static string PictureAsked()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-notice-picture");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    int SizeIndex()
    {
        if (sizes == null || sizes.Length == 0) return 0;
        int w = Settings.Width > 0 ? Settings.Width : Display.main.systemWidth, h = Settings.Height > 0 ? Settings.Height : Display.main.systemHeight;
        int best = 0;
        for (int i = 0; i < sizes.Length; i++)
            if (Mathf.Abs(sizes[i].width - w) + Mathf.Abs(sizes[i].height - h) < Mathf.Abs(sizes[best].width - w) + Mathf.Abs(sizes[best].height - h)) best = i;
        return best;
    }

    void SetSize(float index)
    {
        if (sizes == null || sizes.Length == 0) return;
        var r = sizes[Mathf.Clamp(Mathf.RoundToInt(index), 0, sizes.Length - 1)];
        Settings.Width = r.width;
        Settings.Height = r.height;
    }

    void MakeRows()
    {
        if (rows.Count > 0) return;
        // (The screen's sizes, each once, smallest first.)
        var seen = new List<Resolution>();
        foreach (var r in Screen.resolutions)
            if (!seen.Exists(o => o.width == r.width && o.height == r.height)) seen.Add(r);
        sizes = seen.ToArray();
        rows.Add(new Row { name = "Sound", get = () => Settings.Sound, set = v => Settings.Sound = v, min = 0f, max = 1f, step = 0.1f });
        rows.Add(new Row { name = "Voices", get = () => Settings.Voices, set = v => Settings.Voices = v, min = 0f, max = 1f, step = 0.1f });
        rows.Add(new Row { name = "Mouse", get = () => Settings.Mouse, set = v => Settings.Mouse = v, min = 0.25f, max = 3f, step = 0.25f });
        rows.Add(new Row { name = "Pad", get = () => Settings.Pad, set = v => Settings.Pad = v, min = 0.25f, max = 3f, step = 0.25f });
        rows.Add(new Row { name = "Invert", get = () => Settings.InvertY ? 1f : 0f, set = v => Settings.InvertY = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
        rows.Add(new Row { name = "Full screen", get = () => Settings.FullScreen ? 1f : 0f, set = v => Settings.FullScreen = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
        rows.Add(new Row { name = "Size", get = () => SizeIndex(), set = SetSize, min = 0f, max = Mathf.Max(0, sizes.Length - 1), step = 1f });
        rows.Add(new Row { name = "Detail", get = () => Settings.Detail, set = v => Settings.Detail = Mathf.RoundToInt(v), min = 0f, max = 2f, step = 1f });
        rows.Add(new Row { name = "View", get = () => Settings.Fov, set = v => Settings.Fov = Mathf.Round(v), min = 60f, max = 100f, step = 5f });
        rows.Add(new Row { name = "Third person", get = () => Settings.ThirdPerson ? 1f : 0f, set = v => Settings.ThirdPerson = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
    }

    /// <summary>Changes a setting by its row (a test's or the keys'): the value, kept and applied.</summary>
    public void SetRow(string name, float value)
    {
        MakeRows();
        var row = rows.Find(r => r.name == name);
        if (row == null) return;
        row.set(Mathf.Clamp(value, row.min, row.max));
        Settings.Save();
        SettingsApplied.Apply();
    }

    void Nudge(Row row, int dir)
    {
        float v = row.toggle ? (row.get() > 0.5f ? 0f : 1f) : row.get() + dir * row.step;
        SetRow(row.name, v);
    }

    /// <summary>The letters and figures a join code is made of (Relay's), and how long one is.</summary>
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
    bool keeping;       // a save has been made or loaded this run: leaving writes one
    float loadAsked = -10f;

    void OnEnable() => Application.quitting += Leaving;

    // Leaving the game, however it is left: once a save has been made or loaded this run, the latest is kept
    // (alone, or the host). A first-time player who quits in the first minute gets no save they never asked for.
    void Leaving()
    {
        if (keeping && !Crew && !friendsWorld) SaveNow();
    }

    public const string FriendsWorldNotSaved = "Not saved: this world is your friend's. Your own save is kept as it was.";

    bool friendsWorld;

    public bool FriendsWorld => friendsWorld;

    static bool Crew => NetSession.Instance != null && NetSession.Instance.Together && !Unity.Netcode.NetworkManager.Singleton.IsServer;

    /// <summary>The menu's Quit: a save first (alone, or the host), then away.</summary>
    public void QuitNow()
    {
        if (!Crew) SaveNow();
        keeping = false; // (written just now)
        Application.Quit();
    }

    // Held up or down: once at the press, again after 0.4 s, then every 0.12 s (unscaled: alone, the world's
    // time stands still while the menu is open).
    int heldWay;
    float nextRepeat;
    // Which the player is using: a pad (the chosen item has a ring beside it, and no cursor) or a mouse.
    bool byPad;
    Rect chosenAt;
    Texture2D ring;

    /// <summary>Start or Esc: the menu opened, or shut (or back to the main page).</summary>
    public void Toggle()
    {
        if (Open && page != Page.Main) page = Page.Main;
        else Show(!Open);
        chosen = 0;
    }

    /// <summary>Up (-1) or down (1) the list.</summary>
    public void Move(int way)
    {
        if (items.Count > 0) chosen = (chosen + way + items.Count) % items.Count;
    }

    /// <summary>The chosen item taken.</summary>
    public void Take()
    {
        if (chosen < items.Count) items[chosen].act();
    }

    /// <summary>Left (-1) or right (1): on the Settings page, the chosen row's value.</summary>
    public void Side(int way)
    {
        if (page == Page.Settings && chosen < rows.Count && way != 0) Nudge(rows[chosen], way);
        if ((page == Page.Debug || page == Page.Advanced) && debugRows != null && chosen < debugRows.Count && way != 0) debugRows[chosen].side?.Invoke(way);
    }

    void Update()
    {
        using var cost = Cost.Of("PauseMenu.Update");
        if (Crew) friendsWorld = true;
        var kb = Keyboard.current;
        var pad = Gamepad.current;
        var mouse = Mouse.current;
        // (The device in use: the last that did anything.)
        if (pad != null && (pad.wasUpdatedThisFrame && (pad.leftStick.ReadValue().magnitude > 0.3f || pad.dpad.ReadValue().sqrMagnitude > 0.1f
            || pad.buttonSouth.wasPressedThisFrame || pad.buttonEast.wasPressedThisFrame || pad.buttonWest.wasPressedThisFrame || pad.startButton.wasPressedThisFrame))) byPad = true;
        if (mouse != null && (mouse.delta.ReadValue().sqrMagnitude > 4f || mouse.leftButton.wasPressedThisFrame)) byPad = false;
        if (Open) Cursor.visible = !byPad;
        bool toggle = kb != null && kb.escapeKey.wasPressedThisFrame || pad != null && pad.startButton.wasPressedThisFrame;
        if (toggle) Toggle();
        if (!Open) return;
        if (pad != null && pad.buttonEast.wasPressedThisFrame) Back();
        if (page == Page.Code)
        {
            CodeInput(kb, pad);
            return;
        }
        // Up and down (once at the press, then repeating while held), the chosen one taken, and on the Settings
        // page left and right.
        bool typing = GUI.GetNameOfFocusedControl() == "code";
        int held = 0;
        if (kb != null && (kb.downArrowKey.isPressed || kb.sKey.isPressed && !typing) || pad != null && (pad.dpad.down.isPressed || pad.leftStick.down.isPressed)) held = 1;
        else if (kb != null && (kb.upArrowKey.isPressed || kb.wKey.isPressed && !typing) || pad != null && (pad.dpad.up.isPressed || pad.leftStick.up.isPressed)) held = -1;
        float now = Time.unscaledTime;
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

    /// <summary>Back a page; from the first, the menu shuts.</summary>
    public void Back()
    {
        if (page == Page.Code) page = Page.Together;
        else if (page == Page.Advanced) page = Page.Debug;
        else if (page != Page.Main) page = Page.Main;
        else Show(false);
        chosen = 0;
    }

    // ---------- The join code's wheel ----------

    /// <summary>The code as far as it has been put in.</summary>
    public string Code => joinCode;

    /// <summary>Point at one of the wheel's letters (-1: none).</summary>
    public void CodeAim(int index) => aimed = index < 0 ? -1 : index % CodeLetters.Length;

    /// <summary>Take the letter pointed at; with the code whole and nothing pointed at, join by it.</summary>
    public void CodeTake()
    {
        if (aimed >= 0 && joinCode.Length < CodeLength) joinCode += CodeLetters[aimed];
        else if (aimed < 0 && joinCode.Length == CodeLength) CodeJoin();
    }

    /// <summary>Take the last letter off.</summary>
    public void CodeUndo()
    {
        if (joinCode.Length > 0) joinCode = joinCode.Substring(0, joinCode.Length - 1);
    }

    void CodeJoin()
    {
        var net = NetSession.Instance;
        if (net == null || joinCode.Length != CodeLength) return;
        _ = net.JoinOnline(joinCode);
        page = Page.Together;
        chosen = 0;
    }

    void CodeInput(Keyboard kb, Gamepad pad)
    {
        if (pad != null)
        {
            // The stick points at a letter: straight up is the first, and round with the clock.
            var stick = pad.leftStick.ReadValue();
            if (stick.magnitude > 0.55f)
                aimed = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(stick.x, stick.y) * Mathf.Rad2Deg, 360f) / (360f / CodeLetters.Length)) % CodeLetters.Length;
            else if (padAimed) aimed = -1;
            padAimed = stick.magnitude > 0.55f;
            if (pad.dpad.right.wasPressedThisFrame) aimed = (Mathf.Max(aimed, 0) + 1) % CodeLetters.Length;
            if (pad.dpad.left.wasPressedThisFrame) aimed = (Mathf.Max(aimed, 0) + CodeLetters.Length - 1) % CodeLetters.Length;
            if (pad.buttonSouth.wasPressedThisFrame) CodeTake();
            if (pad.buttonWest.wasPressedThisFrame) CodeUndo();
        }
        if (kb != null)
        {
            if (kb.backspaceKey.wasPressedThisFrame) CodeUndo();
            if ((kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) && joinCode.Length == CodeLength) CodeJoin();
        }
    }
    bool padAimed;

    // The wheel: the code's places across the top, its letters in a ring, the one pointed at large in
    // the middle (or, with the code whole, the word to join by it).
    void DrawCode()
    {
        if (letter == null)
        {
            letter = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter };
            letterOn = new GUIStyle(letter) { fontSize = 34, fontStyle = FontStyle.Bold };
            letterOn.normal.textColor = new Color(1f, 0.92f, 0.7f);
            slots = new GUIStyle(GUI.skin.label) { fontSize = 40, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        }
        var e = Event.current;
        var middle = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f + 40f);
        float ring = Mathf.Min(Screen.height * 0.27f, 230f);
        // A keyboard just types (anything a code can hold).
        if (e.type == EventType.KeyDown && e.character != 0)
        {
            char c = char.ToUpperInvariant(e.character);
            if (char.IsLetterOrDigit(c) && joinCode.Length < CodeLength) joinCode += c;
            e.Use();
        }
        // The mouse points: at a letter on the ring, or at the middle.
        if (e.type == EventType.MouseMove || e.type == EventType.MouseDown || e.type == EventType.Repaint && !padAimed && Mouse.current != null && Mouse.current.delta.ReadValue() != Vector2.zero)
        {
            var from = e.mousePosition - middle;
            aimed = from.magnitude > ring * 0.55f && from.magnitude < ring * 1.35f
                ? Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(from.x, -from.y) * Mathf.Rad2Deg, 360f) / (360f / CodeLetters.Length)) % CodeLetters.Length : -1;
        }
        if (e.type == EventType.MouseDown && e.button == 0) { CodeTake(); e.Use(); }
        if (e.type == EventType.MouseDown && e.button == 1) { CodeUndo(); e.Use(); }

        // The code's places.
        string shown = "";
        for (int i = 0; i < CodeLength; i++) shown += (i < joinCode.Length ? joinCode[i] : '_') + (i < CodeLength - 1 ? " " : "");
        GUI.Label(new Rect(0, middle.y - ring - 120f, Screen.width, 56f), shown, slots);
        // The ring.
        for (int i = 0; i < CodeLetters.Length; i++)
        {
            float a = i * (360f / CodeLetters.Length) * Mathf.Deg2Rad;
            var at = middle + new Vector2(Mathf.Sin(a), -Mathf.Cos(a)) * ring;
            GUI.Label(new Rect(at.x - 30f, at.y - 30f, 60f, 60f), CodeLetters[i].ToString(), i == aimed ? letterOn : letter);
        }
        // The middle: what a press will do.
        bool whole = joinCode.Length == CodeLength;
        string will = aimed >= 0 && !whole ? CodeLetters[aimed].ToString() : whole ? "Join" : "";
        GUI.Label(new Rect(middle.x - 120f, middle.y - 40f, 240f, 80f), will, aimed < 0 && whole ? letterOn : slots);
    }

    public void Show(bool open)
    {
        Open = open;
        useGUILayout = open;
        page = Page.Main;
        aimed = -1;
        var net = NetSession.Instance;
        bool alone = net == null || !net.Together;
        GameClock.Hold(open && alone);
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }

    void OnDisable()
    {
        Application.quitting -= Leaving;
        if (Open) Show(false);
    }

    // With a pad in hand, a small ring beside the chosen item (the hands' ring: HelmHud.Round).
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
        saidAt = Time.unscaledTime;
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

        var net = NetSession.Instance;
        bool together = net != null && net.Together;
        bool crew = together && !Unity.Netcode.NetworkManager.Singleton.IsServer;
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
            if (!crew) items.Add(("Save", SaveNow));
            if (!crew && SaveGame.Saved(Store, SaveName)) items.Add((Time.unscaledTime - loadAsked < 3f ? "Load: press again" : "Load", AskLoad));
            items.Add(("Settings", () => { page = Page.Settings; chosen = 0; }));
            items.Add(("Keys", () => { page = Page.Keys; chosen = 0; }));
            items.Add(("Debug", () => { page = Page.Debug; chosen = 0; }));
            items.Add(("Quit", QuitNow));
        }
        else if (page == Page.Settings)
        {
            // One row a setting: its word and a slider, or a toggle. Nothing else.
            MakeRows();
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(row.name, i == chosen ? itemOn : item, GUILayout.Width(150f))) { chosen = i; if (row.toggle) Nudge(row, 1); }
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
                }
                GUILayout.EndHorizontal();
                if (!Mathf.Approximately(now, was)) { chosen = i; SetRow(row.name, row.step >= 1f ? Mathf.Round(now) : now); }
                items.Add((row.name, () => { if (row.toggle) Nudge(row, 1); }));
            }
            GUILayout.Space(10f);
            if (GUILayout.Button("Back", chosen == rows.Count ? itemOn : item)) { page = Page.Main; chosen = 0; }
            if (chosen == rows.Count) chosenAt = GUILayoutUtility.GetLastRect();
            items.Add(("Back", () => { page = Page.Main; chosen = 0; }));
            GUILayout.Space(16f);
            if (Time.unscaledTime - saidAt < 4f) GUILayout.Label("<b>" + said + "</b>", note);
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
            GUILayout.Label("Move  <b>WASD</b>      Run  <b>Shift</b>      Jump  <b>Space</b>      Rest  <b>C</b>\n" +
                "Hands  <b>left and right mouse</b>: hold to take hold\n" +
                "What you hold decides what WASD does\n" +
                "Mute  <b>M</b>      Note a problem  <b>F10</b>      Debug  <b>F2</b>, or the menu's Debug page", note);
            GUILayout.Space(10f);
            items.Add(("Back", () => { page = Page.Main; chosen = 0; }));
        }
        else
        {
            GUILayout.Label(net != null ? net.Status : "no session here", note);
            if (NetVoice.Instance != null && together) GUILayout.Label("Voice: " + NetVoice.Instance.Status, note);
            GUILayout.Space(8f);
            if (net != null && together) items.Add(("Leave", net.Leave));
            else if (net != null)
            {
                items.Add(("Host", () => _ = net.HostOnline()));
                items.Add(("Host on this network", net.Host));
                items.Add(("Join", () => { page = Page.Code; aimed = -1; }));
            }
            // (A friend's address, typed: its Join is one of the list, so a pad reaches it too.)
            if (net != null && !together && joinCode.Trim().Length > 0)
                items.Add(("Join " + joinCode.Trim(), () =>
                {
                    string to = joinCode.Trim();
                    if (to.Contains(".") || to == "localhost") net.Join(to);
                    else { joinCode = to.ToUpperInvariant(); _ = net.JoinOnline(joinCode); }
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
        if (page == Page.Together && net != null && !together)
        {
            GUILayout.Space(12f);
            GUILayout.Label("Address", note);
            GUI.SetNextControlName("code");
            joinCode = GUILayout.TextField(joinCode, 40, field);
        }
        Ring();
        GUILayout.Space(16f);
        if (Time.unscaledTime - saidAt < 4f) GUILayout.Label("<b>" + said + "</b>", note);
        GUILayout.EndArea();
    }

    List<DebugMenu.Row> debugRows;
    public string PageName => page.ToString();
    public string ChosenLabel => chosen < items.Count ? items[chosen].label : "";
    public const int DebugRowsSeen = 11;

    public IReadOnlyList<string> DebugLabels => debugRows != null ? debugRows.ConvertAll(r => r.label) : new List<string>();

    void DebugTake(DebugMenu.Row row)
    {
        if (row.shuts) Show(false);
        if (row.take != null) row.take();
        else row.side?.Invoke(1);
    }

    void DrawDebug()
    {
        debugRows = page == Page.Advanced ? DebugMenu.AdvancedRows() : DebugMenu.Rows(() => { page = Page.Advanced; chosen = 0; });
        int total = debugRows.Count + 1;
        if (chosen >= total) chosen = total - 1;
        int first = Mathf.Clamp(chosen - DebugRowsSeen / 2, 0, Mathf.Max(0, total - DebugRowsSeen));
        for (int i = 0; i < total; i++)
        {
            bool back = i == debugRows.Count;
            var row = back ? null : debugRows[i];
            System.Action act = back ? () => { page = page == Page.Advanced ? Page.Debug : Page.Main; chosen = 0; } : () => DebugTake(row);
            items.Add((back ? "Back" : row.label, act));
            if (i < first || i >= first + DebugRowsSeen) continue;
            GUILayout.BeginHorizontal();
            string shown = back ? "Back" : row.side != null ? "<   " + row.label + "   >" : row.label;
            if (GUILayout.Button(shown, i == chosen ? itemOn : item)) { chosen = i; act(); }
            if (i == chosen) chosenAt = GUILayoutUtility.GetLastRect();
            if (!back && row.side != null)
            {
                if (GUILayout.Button("-", item, GUILayout.Width(40f))) { chosen = i; row.side(-1); }
                if (GUILayout.Button("+", item, GUILayout.Width(40f))) { chosen = i; row.side(1); }
            }
            GUILayout.EndHorizontal();
        }
        GUILayout.Space(8f);
        GUILayout.Label($"{chosen + 1} of {total}", note);
        Ring();
    }

    // ---------- Saving and loading ----------

    public void SaveNow()
    {
        if (friendsWorld || Crew)
        {
            Say(FriendsWorldNotSaved);
            Debug.Log("SAVE not written: the world came from a friend's game");
            return;
        }
        try
        {
            var s = Sailor.Mine;
            var cast = Castaway.Instance;
            var sky = Sky.Instance;
            var raft = Raft();
            var save = new SaveGame
            {
                game = Application.version, when = System.DateTime.Now.ToString("s"), world = GameClock.World, hourShift = sky != null ? sky.HourShift : 0f, pace = Pace.Settings.Record, weather = Pace.Settings.Kept(),
                raftThere = raft != null && !raft.Stowed,
                castaway = cast != null ? cast.Save() : null,
                chart = CrewChart.SaveText(),
                islandsSeed = Islands.Instance != null ? Islands.Instance.seed : 0,
                cityLaid = CitiesInWorld.Instance != null && CitiesInWorld.Instance.LaidHere,
            };
            if (raft != null)
            {
                save.raftAt = raft.transform.position;
                save.raftTurn = raft.transform.rotation;
                if (raft.Sail != null) { save.sailSet = raft.Sail.set; save.sheet = raft.Sail.sheet; }
                if (raft.Rudder != null) save.rudder = raft.Rudder.set;
                save.mastBroken = raft.MastBroken;
                save.raftCloth = (int)raft.Cloth;
                save.spareGone = !raft.HasSpare;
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
                save.canoeLogsAt = double.IsNaN(yard.LogsAt) ? -1.0 : yard.LogsAt;
                save.canoeLumpsAt = double.IsNaN(yard.LumpsAt) ? -1.0 : yard.LumpsAt;
            }
            if (OwnRafts.Instance != null) save.ownRafts = OwnRafts.Instance.Saved();
            if (OwnRafts.Instance != null) OwnRafts.Instance.SaveShip(save);
            if (raft != null)
            {
                save.tiedTo = raft.TiedTo != null ? raft.TiedTo.Index : -1;
                save.tieLength = raft.TieLength;
            }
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
                save.standing = s.transform.position;
                save.yaw = s.Yaw;
            }
            // A session's crew, each where their own machine has them (the host's save).
            var net = Unity.Netcode.NetworkManager.Singleton;
            if (net != null && net.IsServer)
                foreach (var o in NetSailor.All)
                {
                    if (o == null || o.IsOwner) continue;
                    int own = o.InWater ? -1 : OwnRafts.Aboard(o.OnBoat);
                    bool onShip = !o.InWater && o.OnBoat != null && OwnRafts.Instance != null && o.OnBoat == OwnRafts.Instance.ship;
                    string other = !o.InWater && o.OnBoat != null ? BoatKey(o.OnBoat) : "";
                    bool aboard = (raft != null && o.OnBoat == raft || own >= 0 || onShip || other.Length > 0) && !o.InWater;
                    save.crew.Add(new SaveGame.CrewPlace { id = CrewId(o), aboard = aboard, feet = aboard ? o.Place : Vector3.zero, standing = aboard ? Vector3.zero : o.Feet, yaw = o.LookYaw, ownRaft = own, onShip = onShip, boat = other });
                }
            SaveBoats(save);
            SaveGame.Write(Store, SaveName, save, Format);
            notice = null;
            keeping = true;
            Say("Saved");
            Debug.Log("SAVE written, " + save.crew.Count + " of the crew");
        }
        catch (System.Exception e)
        {
            Say("Not saved: " + e.Message);
        }
    }

    static string CrewId(NetSailor o) => !string.IsNullOrEmpty(o.SignInId) ? o.SignInId : o.LastingNumber != 0 ? "player " + o.LastingNumber : "client " + o.OwnerClientId;

    // Load asks once: a second press within three seconds loads (there is no undoing it).
    void AskLoad()
    {
        if (Time.unscaledTime - loadAsked < 3f) { loadAsked = -10f; LoadNow(); }
        else
        {
            loadAsked = Time.unscaledTime;
            Say("Load: press again");
        }
    }

    public void LoadNow()
    {
        if (loading) return;
        var save = SaveGame.Read(Store, SaveName, Format, out string said);
        if (save == null) { Say(said ?? "Nothing saved"); return; }
        Show(false);
        if (said != null) Say(said);
        keeping = true;
        friendsWorld = false;
        Debug.Log("SAVE loaded" + (said != null ? ": " + said : ""));
        StartCoroutine(Loading(save));
    }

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
        save.canoeLaid = canoe != null && !canoe.Stowed && !canoe.remote;
        if (save.canoeLaid)
        {
            save.canoeAt = canoe.Root.transform.position;
            save.canoeTurn = canoe.Root.transform.rotation;
        }
        save.lashings.Clear();
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || b.LashedTo != null) continue;
            foreach (var l in b.Lashed) save.lashings.Add(new SaveGame.Lashing { keep = b.name, join = l.name, beams = b.BeamsTo(l) });
        }
    }

    static void LoadBoats(SaveGame save)
    {
        if (save.canoeLaid && CanoeYard.Instance != null && OwnRafts.Instance != null && CanoeYard.Instance.LaunchNow() is Boat canoe && !canoe.remote)
            OwnRafts.Instance.Lay(canoe.Root, save.canoeAt, save.canoeTurn);
        foreach (var l in save.lashings)
        {
            var keep = BoatOf(l.keep);
            var join = BoatOf(l.join);
            if (keep == null || join == null || keep.remote) continue;
            for (int n = keep.BeamsTo(join); n < l.beams; n++)
                if (!Boat.Lash(keep, join).done) break;
        }
    }

    static void BesideMe(NetSailor o)
    {
        var me = Sailor.Mine;
        if (me == null) return;
        if (me.boat != null) o.PutBack(me.boat, me.Feet + new Vector3(0.8f, 0f, 0f), me.Yaw);
        else o.PutBack(null, me.transform.position + me.transform.right * 1.2f, me.Yaw);
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft) return b;
        return null;
    }

    public const float OpenWaterUnder = 1f;

    public static (Vector3 at, Quaternion turned) OnTheSeaNow(Boat raft, Vector3 at, Quaternion turned)
    {
        var sea = Sea.Instance;
        var islands = Islands.Instance;
        if (sea == null) return (at, turned);
        float ground = islands != null ? islands.HeightAt(new Vector2(at.x, at.z)) : float.NegativeInfinity;
        if (ground > sea.HeightAt(at) - OpenWaterUnder) return (at, turned);
        var afloat = raft.Floating(sea, at);
        return (afloat, raft.Level(sea, afloat, turned));
    }

    void MakeTheSavedCityAhead()
    {
        var kept = SaveGame.Read(Store, SaveName, Format, out _);
        if (kept != null && kept.SeedKept && kept.cityLaid && CitiesInWorld.Instance != null) CitiesInWorld.Instance.Prepare(kept.islandsSeed, kept.standing);
    }

    public const float CityWaitedFor = 120f, ArrivingLifts = 1.5f, ArrivingQuiet = 0.3f;

    public static string Arriving { get; private set; }
    public static float ArrivingDark { get; private set; }
    static GUIStyle arrivingStyle;

    static IEnumerator AtTheCity(SaveGame save)
    {
        var cities = CitiesInWorld.Instance;
        if (!save.SeedKept || cities == null) yield break;
        double began = GameClock.WorkerSeconds;
        if (Islands.Instance != null && Islands.Instance.seed != save.islandsSeed) cities.PutOnSeed(save.islandsSeed);
        if (!save.cityLaid || !cities.enabled) yield break;
        Arriving = CitiesInWorld.CityNear(save.islandsSeed, save.standing, out int cityKey) ?? "";
        ArrivingDark = 1f;
        Quieten();
        var s = Sailor.Mine;
        float waited = 0f, raised = -1f;
        cities.Waited = true;
        while (!cities.LaidHere && waited < CityWaitedFor)
        {
            if (raised < 0f && cities.Laid != null) raised = waited;
            if (s != null) s.Strand(save.standing, save.yaw);
            waited += Time.unscaledDeltaTime;
            yield return null;
        }
        cities.Waited = false;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAVE at a city: {0} after {1:0.0} s, {2} posts; its island raised after {3:0.0} s, the city laid in {4:0.0} s; the screen dark with the name {5}; its island {6}", cities.LaidHere ? cities.Laid.Plan.name + " laid" : "no city laid", waited, cities.Posts, raised, raised >= 0f ? waited - raised : -1f, Arriving.Length > 0 ? Arriving : "(none found)", cities.IslandSaid(save.islandsSeed, cityKey, began)));
    }

    static IEnumerator Lifting()
    {
        float t = 0f;
        while (t < ArrivingLifts)
        {
            t += Time.unscaledDeltaTime;
            ArrivingDark = 1f - Mathf.Clamp01(t / ArrivingLifts);
            Quieten();
            yield return null;
        }
        ArrivingDark = 0f;
        Arriving = null;
        Quieten();
    }

    static void Quieten() => AudioListener.volume = Settings.Sound * Mathf.Lerp(1f, ArrivingQuiet, ArrivingDark);

    static void DrawArriving()
    {
        if (ArrivingDark <= 0f) return;
        GUI.color = new Color(0f, 0f, 0f, ArrivingDark);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        if (!string.IsNullOrEmpty(Arriving))
        {
            arrivingStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Normal };
            arrivingStyle.fontSize = Mathf.Max(24, Screen.height / 14);
            arrivingStyle.normal.textColor = new Color(0.86f, 0.83f, 0.74f);
            GUI.color = new Color(1f, 1f, 1f, ArrivingDark);
            GUI.Label(new Rect(0, Screen.height * 0.4f, Screen.width, Screen.height * 0.2f), Arriving, arrivingStyle);
        }
        GUI.color = Color.white;
    }

    IEnumerator Loading(SaveGame save)
    {
        loading = true;
        var cast = Castaway.Instance;
        // (A game saved from the wrecked beginning, loaded into one that began aboard: wrecked first.)
        if (cast != null && save.castaway != null && save.castaway.begun && !cast.Begun) cast.Begin();
        float waited = 0f;
        while (cast != null && cast.Begun && cast.Waiting && waited < 40f)
        {
            waited += Time.unscaledDeltaTime;
            yield return null;
        }
        yield return AtTheCity(save);
        if (ArrivingDark > 0f) StartCoroutine(Lifting());
        // The clock and the hour.
        var pace = PaceSettings.Of(save.pace, save.weather);
        if (pace.Given) Pace.Use(pace);
        GameClock.MoveWorldTo(save.world);
        if (Sky.Instance != null) Sky.Instance.HourShift = save.hourShift;
        if (save.ChartKept) CrewChart.Load(save.chart);
        // The raft's building, its parts and the storm; then the raft itself where it was.
        if (cast != null && cast.Begun && save.castaway != null && save.castaway.begun) cast.Load(save.castaway);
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
                if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(raftAt, raftTurn);
                raft.Body.linearVelocity = Vector3.zero;
                raft.Body.angularVelocity = Vector3.zero;
                raft.TakeInAnchors();
                raft.Jumped();
            }
            raft.ShowMast(save.mastBroken);
            raft.Fit((SailCloth)save.raftCloth);
            raft.Spare(!save.spareGone);
            if (raft.Sail != null) { raft.Sail.set = save.sailSet; raft.Sail.sheet = save.sheet; }
            if (raft.Rudder != null) raft.Rudder.set = raft.Rudder.angle = save.rudder;
            if (raft.Anchor != null && save.anchorOut > 0f) raft.Anchor.Restore(save.anchorStone, save.anchorOut, save.anchorOnBed);
            raft.Flood(save.raftWater);
            raft.ShowTie(Bollard.At(save.tiedTo), save.tieLength);
        }
        if (VillageMast.Instance != null) VillageMast.Instance.Load(save.newMastUsed, save.newMastMoved, save.newMastAt, save.newMastTurn);
        if (Sandcastles.Instance != null) Sandcastles.Instance.Clear();
        if (Loom.Instance != null) Loom.Instance.Load(save.loomSince, save.loomWoven);
        if (CanoeYard.Instance != null) CanoeYard.Instance.Load(save.canoeLogs, save.canoeLumps, save.canoeLogsAt < 0.0 ? double.NaN : save.canoeLogsAt, save.canoeLumpsAt < 0.0 ? double.NaN : save.canoeLumpsAt);
        if (OwnRafts.Instance != null) OwnRafts.Instance.Load(save.ownRafts, save.BoatsSaved);
        if (OwnRafts.Instance != null) OwnRafts.Instance.LoadShip(save);
        LoadBoats(save);
        if (LooseThings.Instance != null) LooseThings.Instance.Load(save.loose, save.pulls, raft != null && !raft.Stowed ? raft : null, save.TorchesSaved, save.MouldsSaved, save.TimberSaved, BoatOf);
        yield return null;
        // You.

        var s = Sailor.Mine;
        if (s != null)
        {
            var own = OwnRafts.Instance != null ? OwnRafts.Instance.Laid(save.aboardOwn) : null;
            var ship = OwnRafts.Instance != null && save.aboardShip && OwnRafts.Instance.ship != null && !OwnRafts.Instance.ship.Stowed ? OwnRafts.Instance.ship : null;
            if (ship != null) { s.Strand(ship.transform.position, save.yaw); s.Board(ship, ship.transform.TransformPoint(save.feet)); }
            else if (own != null) { s.Strand(own.transform.position, save.yaw); s.Board(own, own.transform.TransformPoint(save.feet)); }
            else if (save.aboard && raft != null && !raft.Stowed) { s.Strand(raft.transform.position, save.yaw); s.Board(raft, raft.transform.TransformPoint(save.feet)); }
            else if (BoatOf(save.aboardBoat) is Boat other) { s.Strand(other.transform.position, save.yaw); s.Board(other, other.transform.TransformPoint(save.feet)); }
            else s.Strand(save.standing, save.yaw);
        }
        // The crew, each told where to be (after their machines have followed the raft's jump, which would
        // otherwise put them aboard it); one not in the save stays where the jump put them, by the host.
        var net = Unity.Netcode.NetworkManager.Singleton;
        if (net != null && net.IsServer && save.crew.Count > 0)
        {
            yield return new WaitForSecondsRealtime(1.5f);
            foreach (var o in NetSailor.All)
            {
                if (o == null || o.IsOwner) continue;
                var at = save.crew.Find(c => c.id == CrewId(o));
                if (at == null)
                {
                    BesideMe(o);
                    continue;
                }
                var on = at.onShip && OwnRafts.Instance != null && OwnRafts.Instance.ship != null && !OwnRafts.Instance.ship.Stowed ? OwnRafts.Instance.ship : at.ownRaft >= 0 && OwnRafts.Instance != null ? OwnRafts.Instance.Laid(at.ownRaft) : BoatOf(at.boat) ?? raft;
                o.PutBack(at.aboard ? on : null, at.aboard ? at.feet : at.standing, at.yaw);
            }
        }
        loading = false;
    }
}
