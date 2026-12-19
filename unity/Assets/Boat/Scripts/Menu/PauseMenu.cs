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
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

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

    sealed class Row
    {
        public string key, name;
        public System.Func<float, string> value;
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

    string notice, updateLine;

    public string Notice => notice;

    public bool LoadingSave => loading;

    public string Said => said;

    IEnumerator Start()
    {
        var args = CommandLine.Given;
        var start = StartNotice.Of(Store, SaveName, Format, Application.version, args);
        notice = start.Text;
        updateLine = start.Update;
        if (!start.SaveRefused) MakeTheSavedCityAhead();
        if (start.SaveRefused) Debug.Log("SAVE refused at the start: " + start.Refused);
        if (start.Update != null) Debug.Log("UPDATE the launcher's line at the start: " + start.Update);
        if (System.Array.IndexOf(args, StartedNew) >= 0) keeping = true;
        if (!start.SaveRefused && ContinuesOnLaunch(args)) StartCoroutine(Continuing());
        if (start.OpensTheMenu(args))
        {
            float waited = 0f;
            while (waited < 60f && (waited < 6f || Islands.Instance != null && !Islands.Instance.Ready))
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
        var seen = new List<Resolution>();
        foreach (var r in Screen.resolutions)
            if (!seen.Exists(o => o.width == r.width && o.height == r.height)) seen.Add(r);
        sizes = seen.ToArray();
        rows.Add(new Row { key = "Sound", name = "Sound", value = MenuWords.Percent, get = () => Settings.Sound, set = v => Settings.Sound = v, min = 0f, max = 1f, step = 0.1f });
        rows.Add(new Row { key = "Voices", name = "Friends' voices", value = MenuWords.Percent, get = () => Settings.Voices, set = v => Settings.Voices = v, min = 0f, max = 1f, step = 0.1f });
        rows.Add(new Row { key = "Mouse", name = "Mouse speed", value = MenuWords.Times, get = () => Settings.Mouse, set = v => Settings.Mouse = v, min = 0.25f, max = 3f, step = 0.25f });
        rows.Add(new Row { key = "Pad", name = "Stick speed", value = MenuWords.Times, get = () => Settings.Pad, set = v => Settings.Pad = v, min = 0.25f, max = 3f, step = 0.25f });
        rows.Add(new Row { key = "Invert", name = "Invert looking up and down", get = () => Settings.InvertY ? 1f : 0f, set = v => Settings.InvertY = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
        rows.Add(new Row { key = "Full screen", name = "Full screen", get = () => Settings.FullScreen ? 1f : 0f, set = v => Settings.FullScreen = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
        rows.Add(new Row { key = "Size", name = "Screen size", value = SizeShown, get = () => SizeIndex(), set = SetSize, min = 0f, max = Mathf.Max(0, sizes.Length - 1), step = 1f });
        rows.Add(new Row { key = "Detail", name = "Detail", value = MenuWords.Detail, get = () => Settings.Detail, set = v => Settings.Detail = Mathf.RoundToInt(v), min = 0f, max = 2f, step = 1f });
        rows.Add(new Row { key = "View", name = "Field of view", value = MenuWords.Degrees, get = () => Settings.Fov, set = v => Settings.Fov = Mathf.Round(v), min = 60f, max = 100f, step = 5f });
        rows.Add(new Row { key = "Third person", name = "Third person", get = () => Settings.ThirdPerson ? 1f : 0f, set = v => Settings.ThirdPerson = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
    }

    string SizeShown(float index)
    {
        if (sizes == null || sizes.Length == 0) return "";
        var r = sizes[Mathf.Clamp(Mathf.RoundToInt(index), 0, sizes.Length - 1)];
        return MenuWords.ScreenSize(r.width, r.height);
    }

    public void SetRow(string name, float value)
    {
        MakeRows();
        var row = rows.Find(r => r.key == name || r.name == name);
        if (row == null) return;
        row.set(Mathf.Clamp(value, row.min, row.max));
        Settings.Save();
        SettingsApplied.Apply();
    }

    void Nudge(Row row, int dir)
    {
        float v = row.toggle ? (row.get() > 0.5f ? 0f : 1f) : row.get() + dir * row.step;
        SetRow(row.key, v);
    }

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

    void OnEnable() => Application.quitting += Leaving;

    void Leaving()
    {
        if (keeping && !Crew && !friendsWorld) SaveNow();
    }

    public const string FriendsWorldNotSaved = "Not saved: this world is your friend's. Your own save is kept as it was.";

    bool friendsWorld;

    public bool FriendsWorld => friendsWorld;

    static bool Crew => Peers.Session != null && Peers.Net.Together && !Peers.Net.Hosting;

    public const string NewGame = "-new-game", StartedNew = "-started-new";

    public const string StillLoading = "Not saved: your game is still loading.", NotSavedHere = "Not saved: this test scene keeps no save.";

    public static bool SavesHere => Castaway.Instance != null;

    bool ContinuesOnLaunch(string[] args) => !Application.isEditor && SavesHere && !Crew && System.Array.IndexOf(args, NewGame) < 0 && System.Array.IndexOf(args, StartedNew) < 0 && SaveGame.Saved(Store, SaveName);

    IEnumerator Continuing()
    {
        float waited = 0f;
        while (waited < 60f && (waited < 1f || Sailor.Mine == null || Islands.Instance != null && !Islands.Instance.Ready))
        {
            waited += GameClock.FrameTookSeconds;
            yield return null;
        }
        Debug.Log("SAVE continued on launch");
        LoadNow();
    }

    float newAsked = -10f;

    void AskNewGame()
    {
        if (!SaveGame.Saved(Store, SaveName) || GameClock.RealFrameTime - newAsked < 3f) StartNew();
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
        var args = new List<string>();
        var given = CommandLine.Given;
        for (int i = 1; i < given.Length; i++)
            if (given[i] != NewGame && given[i] != StartedNew) args.Add(given[i].Contains(" ") ? "\"" + given[i] + "\"" : given[i]);
        args.Add(StartedNew);
        Debug.Log("SAVE a new game asked: starting again over the saved one");
        System.Diagnostics.Process.Start(given[0], string.Join(" ", args));
        keeping = false;
        Application.Quit();
    }

    public void QuitNow()
    {
        if (!Crew && (keeping || !SaveGame.Saved(Store, SaveName))) SaveNow();
        keeping = false;
        Application.Quit();
    }

    int heldWay;
    float nextRepeat;
    bool byPad;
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

    void Update()
    {
        using var cost = Cost.Of("PauseMenu.Update");
        if (Crew) friendsWorld = true;
        var kb = Keyboard.current;
        var pad = Gamepad.current;
        var mouse = Mouse.current;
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

    public string Code => joinCode;

    public void CodeAim(int index) => aimed = index < 0 ? -1 : index % CodeLetters.Length;

    public void CodeTake()
    {
        if (aimed >= 0 && joinCode.Length < CodeLength) joinCode += CodeLetters[aimed];
        else if (aimed < 0 && joinCode.Length == CodeLength) CodeJoin();
    }

    public void CodeUndo()
    {
        if (joinCode.Length > 0) joinCode = joinCode.Substring(0, joinCode.Length - 1);
    }

    void CodeJoin()
    {
        var net = Peers.Session;
        if (net == null || joinCode.Length != CodeLength) return;
        net.JoinOnline(joinCode);
        page = Page.Together;
        chosen = 0;
    }

    void CodeInput(Keyboard kb, Gamepad pad)
    {
        if (pad != null)
        {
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
        if (e.type == EventType.KeyDown && e.character != 0)
        {
            char c = char.ToUpperInvariant(e.character);
            if (char.IsLetterOrDigit(c) && joinCode.Length < CodeLength) joinCode += c;
            e.Use();
        }
        if (e.type == EventType.MouseMove || e.type == EventType.MouseDown || e.type == EventType.Repaint && !padAimed && Mouse.current != null && Mouse.current.delta.ReadValue() != Vector2.zero)
        {
            var from = e.mousePosition - middle;
            aimed = from.magnitude > ring * 0.55f && from.magnitude < ring * 1.35f
                ? Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(from.x, -from.y) * Mathf.Rad2Deg, 360f) / (360f / CodeLetters.Length)) % CodeLetters.Length : -1;
        }
        if (e.type == EventType.MouseDown && e.button == 0) { CodeTake(); e.Use(); }
        if (e.type == EventType.MouseDown && e.button == 1) { CodeUndo(); e.Use(); }

        string shown = "";
        for (int i = 0; i < CodeLength; i++) shown += (i < joinCode.Length ? joinCode[i] : '_') + (i < CodeLength - 1 ? " " : "");
        GUI.Label(new Rect(0, middle.y - ring - 176f, Screen.width, 44f), MenuWords.CodeTitle, title);
        GUI.Label(new Rect(0, middle.y - ring - 120f, Screen.width, 56f), shown, slots);
        for (int i = 0; i < CodeLetters.Length; i++)
        {
            float a = i * (360f / CodeLetters.Length) * Mathf.Deg2Rad;
            var at = middle + new Vector2(Mathf.Sin(a), -Mathf.Cos(a)) * ring;
            GUI.Label(new Rect(at.x - 30f, at.y - 30f, 60f, 60f), CodeLetters[i].ToString(), i == aimed ? letterOn : letter);
        }
        bool whole = joinCode.Length == CodeLength;
        string will = MenuWords.CodeMiddle(joinCode, CodeLength, aimed >= 0 ? CodeLetters[aimed] : (char?)null);
        GUI.Label(new Rect(middle.x - 120f, middle.y - 40f, 240f, 80f), will, aimed < 0 && whole ? letterOn : whole || aimed >= 0 ? slots : note);
        GUI.Label(new Rect(Screen.width * 0.5f - 320f, middle.y + ring + 40f, 640f, 48f), MenuWords.CodeHint(byPad), note);
    }

    public void Show(bool open)
    {
        Open = open;
        useGUILayout = open;
        page = Page.Main;
        aimed = -1;
        bool alone = Peers.Session == null || !Peers.Net.Together;
        GameClock.Hold(open && alone);
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }

    void OnDisable()
    {
        Application.quitting -= Leaving;
        if (Open) Show(false);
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

    public void SaveNow()
    {
        if (friendsWorld || Crew)
        {
            Say(FriendsWorldNotSaved);
            Debug.Log("SAVE not written: the world came from a friend's game");
            return;
        }
        if (loading)
        {
            Say(StillLoading);
            Debug.Log("SAVE not written: a load is under way");
            return;
        }
        if (!SavesHere)
        {
            Say(NotSavedHere);
            Debug.Log("SAVE not written: a test scene");
            return;
        }
        try
        {
            var s = Sailor.Mine;
            var cast = Castaway.Instance;
            var sky = theSky.InScene;
            var raft = Raft();
            var save = new SaveGame
            {
                game = Application.version, when = GameClock.WallNow.ToString("s"), world = GameClock.World, hourShift = sky != null ? sky.HourShift : 0f, pace = Pace.Settings.Record, weather = Pace.Settings.Kept(),
                raftThere = raft != null && !raft.Stowed,
                castaway = cast != null ? cast.Save() : null,
                chart = CrewChart.SaveText(),
                islandsSeed = Islands.Instance != null ? Islands.Instance.seed : 0,
                cityLaid = CitiesInWorld.Instance != null && CitiesInWorld.Instance.LaidHere,
                homeGrown = IslandWorld.Current.Options.homeGrown,
                ice = IceBreaks.Text(),
                chance = ChancesInPlay.Saved,
                freakWaves = ChancesInPlay.Freaks.Saved(),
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
            if (Peers.Net.Hosting)
                foreach (var c in Crews.Shared)
                {
                    if (!Crews.Alive(c) || c is not IMate o || o.IsOwner) continue;
                    int own = o.InWater ? -1 : OwnRafts.Aboard(o.OnBoat);
                    bool onShip = !o.InWater && o.OnBoat != null && OwnRafts.Instance != null && o.OnBoat == OwnRafts.Instance.ship;
                    string other = !o.InWater && o.OnBoat != null ? BoatKey(o.OnBoat) : "";
                    bool aboard = (raft != null && o.OnBoat == raft || own >= 0 || onShip || other.Length > 0) && !o.InWater;
                    save.crew.Add(new SaveGame.CrewPlace { id = CrewId(o), aboard = aboard, feet = aboard ? o.Place : Vector3.zero, standing = aboard ? Vector3.zero : o.Feet, yaw = o.LookYaw, ownRaft = own, onShip = onShip, boat = other });
                }
            SaveBoats(save);
            foreach (var k in PatchThings.Kept()) save.patches.Add(new SaveGame.PatchesSaved { thing = k.thing, state = k.state, dials = k.dials });
            SaveGame.Write(Store, SaveName, save, Format);
            notice = updateLine;
            keeping = true;
            Say(SaveGame.SavedNow);
            Debug.Log("SAVE written, " + save.crew.Count + " of the crew");
        }
        catch (System.Exception e)
        {
            Say(SaveGame.NotSaved(e, GameFolder.Path));
            Debug.LogWarning("SAVE not written: " + e);
        }
    }

    static string CrewId(IMate o) => o.CrewId;

    void AskLoad()
    {
        if (GameClock.RealFrameTime - loadAsked < 3f) { loadAsked = -10f; LoadNow(); }
        else
        {
            loadAsked = GameClock.RealFrameTime;
            Say("Load: press again");
        }
    }

    public void LoadNow()
    {
        if (loading || !SavesHere) return;
        var save = SaveGame.Read(Store, SaveName, Format, out string said);
        if (save == null) { Say(said ?? SaveGame.NothingSaved); return; }
        Peers.Net.TakeBoatsBack();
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
        }
    }

    static void LetEveryLashingGo()
    {
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (!b.remote && b.Lashing.Lashed.Count > 0) b.Lashing.LetAllGo();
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

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft) return b;
        return null;
    }

    public const float OpenWaterUnder = 1f;

    public static (Vector3 at, Quaternion turned) OnTheSeaNow(Boat raft, Vector3 at, Quaternion turned)
    {
        var sea = SeaInScene.Handed;
        var islands = Islands.Instance;
        if (!sea.Here) return (at, turned);
        float ground = islands != null ? islands.HeightAt(new Vector2(at.x, at.z)) : float.NegativeInfinity;
        if (ground > sea.HeightAt(at) - OpenWaterUnder) return (at, turned);
        var afloat = raft.Afloat.Floating(sea, at);
        return (afloat, raft.Afloat.Level(sea, afloat, turned));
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
            waited += GameClock.FrameTookSeconds;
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
            t += GameClock.FrameTookSeconds;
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

    static void LiftOntoTheHome(SaveGame save)
    {
        if (Islands.Instance == null) return;
        var lift = HomeLift.For(Islands.Instance.seed, save.homeGrown, IslandWorld.Current);
        if (lift == null) return;
        int moved = save.Lifted(lift.Onto);
        Debug.Log("SAVE made on " + (save.homeGrown ? "the grown" : "today's") + " home island: " + moved + " places lifted onto the ground");
    }

    IEnumerator Loading(SaveGame save)
    {
        loading = true;
        var cast = Castaway.Instance;
        if (cast != null && save.castaway != null && save.castaway.begun && !cast.Begun) cast.Begin();
        float waited = 0f;
        while (cast != null && cast.Begun && cast.Waiting && waited < 40f)
        {
            waited += GameClock.FrameTookSeconds;
            yield return null;
        }
        yield return AtTheCity(save);
        if (ArrivingDark > 0f) StartCoroutine(Lifting());
        LiftOntoTheHome(save);
        var pace = PaceSettings.Of(save.pace, save.weather);
        if (pace.Given) Pace.Use(pace);
        var landing = new List<Vector2> { LeapPlanned.Flat(save.feet) };
        if (save.raftThere) landing.Add(LeapPlanned.Flat(save.raftAt));
        foreach (var c in save.crew) landing.Add(LeapPlanned.Flat(c.aboard ? c.feet : c.standing));
        yield return LeapPlanned.Until(LeapPlanned.Plan(save.world, landing, new[] { landing[0] }, save.hourShift), "loading a save");
        GameClock.MoveWorldTo(save.world);
        if (theSky.Here) theSky.InScene.HourShift = save.hourShift;
        if (save.ChartKept) CrewChart.Load(save.chart);
        ChancesInPlay.Load(save.chance, GameClock.World);
        ChancesInPlay.Freaks.Load(save.freakWaves);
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
                raft.Body.linearVelocity = Vector3.zero;
                raft.Body.angularVelocity = Vector3.zero;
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
        if (LooseThings.Instance != null) LooseThings.Instance.Load(save.loose, save.pulls, raft != null && !raft.Stowed ? raft : null, save.TorchesSaved, save.MouldsSaved, save.TimberSaved, BoatOf);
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
            else s.Strand(save.standing, save.yaw);
        }
        if (Peers.Net.Hosting && save.crew.Count > 0)
        {
            yield return GameClock.WaitReal(1.5f);
            foreach (var c in Crews.Shared)
            {
                if (!Crews.Alive(c) || c is not IMate o || o.IsOwner) continue;
                var at = save.crew.Find(c => o.IsCrewPlace(c.id));
                if (at == null)
                {
                    Debug.Log($"LOAD crew {o.CrewId}: no place saved for them (saved: {string.Join(", ", save.crew.ConvertAll(k => k.id))}), put beside the host");
                    BesideMe(o);
                    continue;
                }
                Debug.Log($"LOAD crew {o.CrewId}: put back where {at.id} was saved{(at.aboard ? at.onShip ? ", aboard the ship" : at.ownRaft >= 0 ? $", aboard own raft {at.ownRaft + 1}" : ", aboard" : ", ashore")}");
                var on = at.onShip && OwnRafts.Instance != null && OwnRafts.Instance.ship != null && !OwnRafts.Instance.ship.Stowed ? OwnRafts.Instance.ship : at.ownRaft >= 0 && OwnRafts.Instance != null ? OwnRafts.Instance.Laid(at.ownRaft) : BoatOf(at.boat) ?? raft;
                o.PutBack(at.aboard ? on : null, at.aboard ? at.feet : at.standing, at.yaw);
            }
        }
        loading = false;
    }
}
