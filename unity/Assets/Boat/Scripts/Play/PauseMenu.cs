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
// A save is one file: the world's clock and hour, where the raft is and how it is rigged, its anchor, how
// far the raft's building has got and where each loose part lies, the storm if it was called up, where you
// are, and in a session where each of the crew is. It is the host's to save and load. It knows its version
// (a newer one is refused), it is written whole or not at all (to a new file, then put in place) with the
// last good one kept beside it (save.bak, loaded if the save will not read), and it is written on leaving
// once a save has been made or loaded (B16).
public class PauseMenu : MonoBehaviour
{
    /// <summary>The menu is open (a player's hands and feet are still while it is).</summary>
    public static bool Open { get; private set; }

    public static string SaveFile => Path.Combine(Application.persistentDataPath, "save.json");
    public const int SaveVersion = 12;

    [System.Serializable]
    public class Save : ISerializationCallbackReceiver
    {
        public int version = SaveVersion;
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
        public Castaway.Saved castaway;
        // (2) The anchor: line out (0 aboard), where the stone is, on the bed or not; and a session's crew.
        public float anchorOut;
        public Vector3 anchorStone;
        public bool anchorOnBed;
        public List<CrewPlace> crew = new();
        // (3) The post on the dock the raft's painter is on (-1: none), and the line's length.
        public int tiedTo = -1;
        public float tieLength;
        public PaceSettings pace;
        public List<PaceSettings.Named> weather = new();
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
        public double canoeLogsAt = -1.0, canoeLumpsAt = -1.0;

        public void OnBeforeSerialize() => weather = pace.Kept();

        public void OnAfterDeserialize() => pace = pace.WithKept(weather);
    }

    /// <summary>Where one of a session's crew was (by their sign-in id, else "client N"): aboard the raft at a
    /// place on its deck, or off it at a place in the world; and the way they faced.</summary>
    [System.Serializable]
    public class CrewPlace
    {
        public string id;
        public bool aboard;
        public Vector3 feet, standing;
        public float yaw;
    }

    public const string Newer = "Saved by a newer version";

    /// <summary>A save's text read: the save, or null and why not (it will not read; or it is from a newer
    /// version). An older one is taken, what it lacks left at its defaults.</summary>
    public static Save Parse(string json, out string problem)
    {
        problem = null;
        Save save;
        try { save = string.IsNullOrWhiteSpace(json) ? null : JsonUtility.FromJson<Save>(json); }
        catch (System.Exception) { save = null; }
        if (save == null || save.version <= 0) { problem = "The save will not read"; return null; }
        if (save.version > SaveVersion) { problem = Newer; return null; }
        save.crew ??= new List<CrewPlace>();
        save.loose ??= new List<LooseSaved>();
        save.pulls ??= new List<FlaxPull>();
        if (save.version < 7) save.loomSince = save.world;
        if (save.version < 8) save.pace = PaceSettings.FromJson(PaceSettings.Inside(json, "pace"), save.pace, out _, true);
        return save;
    }

    /// <summary>The last good save, kept beside it.</summary>
    public static string BackupOf(string path) => Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + ".bak");

    /// <summary>Writes a save whole or not at all: to a new file, then in place of the old, which (if it read) is kept as the backup.</summary>
    public static void Write(string path, Save save)
    {
        string tmp = path + ".tmp";
        File.WriteAllText(tmp, JsonUtility.ToJson(save, true));
        if (File.Exists(path))
        {
            if (Parse(File.ReadAllText(path), out _) != null) File.Copy(path, BackupOf(path), true);
            File.Delete(path);
        }
        File.Move(tmp, path);
    }

    /// <summary>The save at a path; if it will not read, the backup, and a word to say so. Null when neither will
    /// (or the save is from a newer version: then its backup is not used either).</summary>
    public static Save Read(string path, out string said)
    {
        said = null;
        var save = File.Exists(path) ? Parse(File.ReadAllText(path), out said) : null;
        if (save != null || said == Newer) return save;
        string bak = BackupOf(path);
        var before = File.Exists(bak) ? Parse(File.ReadAllText(bak), out _) : null;
        if (before != null) { said = "The save was broken: loaded the one before it"; return before; }
        said ??= "Nothing saved";
        return null;
    }

    enum Page { Main, Together, Keys, Code, Settings }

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
        Settings.Load();
        Settings.Apply();
    }

    IEnumerator Start()
    {
        // (In a build, what the screen came to, a little after: for a test.)
        if (Application.isEditor) yield break;
        yield return new WaitForSecondsRealtime(3f);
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
    }

    /// <summary>Changes a setting by its row (a test's or the keys'): the value, kept and applied.</summary>
    public void SetRow(string name, float value)
    {
        MakeRows();
        var row = rows.Find(r => r.name == name);
        if (row == null) return;
        row.set(Mathf.Clamp(value, row.min, row.max));
        Settings.Save();
        Settings.Apply();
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
        if (keeping && !Crew) SaveNow();
    }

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
    }

    void Update()
    {
        using var cost = Cost.Of("PauseMenu.Update");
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
        if (!Open) return;
        using var cost = Cost.Of("PauseMenu.OnGUI");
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
        GUILayout.Label(page == Page.Main ? "Boat" : page == Page.Keys ? "Keys" : page == Page.Settings ? "Settings" : "Play together", title);
        GUILayout.Space(14f);

        if (page == Page.Main)
        {
            items.Add(("Resume", () => Show(false)));
            items.Add(("Play together", () => { page = Page.Together; chosen = 0; }));
            if (!crew) items.Add(("Save", SaveNow));
            if (!crew && (File.Exists(SaveFile) || File.Exists(BackupOf(SaveFile)))) items.Add((Time.unscaledTime - loadAsked < 3f ? "Load: press again" : "Load", AskLoad));
            items.Add(("Settings", () => { page = Page.Settings; chosen = 0; }));
            items.Add(("Keys", () => { page = Page.Keys; chosen = 0; }));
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
        else if (page == Page.Keys)
        {
            GUILayout.Label("Move  <b>WASD</b>      Run  <b>Shift</b>      Jump  <b>Space</b>      Rest  <b>C</b>\n" +
                "Hands  <b>left and right mouse</b>: hold to take hold\n" +
                "What you hold decides what WASD does\n" +
                "Mute  <b>M</b>      Note a problem  <b>F10</b>      Debug  <b>F2</b>", note);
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

    // ---------- Saving and loading ----------

    public void SaveNow()
    {
        try
        {
            var s = Sailor.Mine;
            var cast = Castaway.Instance;
            var sky = Sky.Instance;
            var raft = Raft();
            var save = new Save
            {
                when = System.DateTime.Now.ToString("s"), world = GameClock.World, hourShift = sky != null ? sky.HourShift : 0f, pace = Pace.Settings,
                raftThere = raft != null && !raft.Stowed,
                castaway = cast != null ? cast.Save() : null,
            };
            if (raft != null)
            {
                save.raftAt = raft.transform.position;
                save.raftTurn = raft.transform.rotation;
                if (raft.Sail != null) { save.sailSet = raft.Sail.set; save.sheet = raft.Sail.sheet; }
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
                save.loose = LooseThings.Instance.Save(raft);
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
            if (raft != null)
            {
                save.tiedTo = raft.TiedTo != null ? raft.TiedTo.Index : -1;
                save.tieLength = raft.TieLength;
            }
            if (raft != null && raft.Anchor != null)
            {
                save.anchorOut = raft.Anchor.Out;
                save.anchorStone = raft.Anchor.Stone;
                save.anchorOnBed = raft.Anchor.OnBed;
            }
            if (s != null)
            {
                save.aboard = s.Aboard && s.boat == raft;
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
                    bool aboard = raft != null && o.OnBoat == raft && !o.InWater;
                    save.crew.Add(new CrewPlace { id = CrewId(o), aboard = aboard, feet = aboard ? o.Place : Vector3.zero, standing = aboard ? Vector3.zero : o.Feet, yaw = o.LookYaw });
                }
            Write(SaveFile, save);
            keeping = true;
            Say("Saved");
            Debug.Log("SAVE written, " + save.crew.Count + " of the crew");
        }
        catch (System.Exception e)
        {
            Say("Not saved: " + e.Message);
        }
    }

    static string CrewId(NetSailor o) => string.IsNullOrEmpty(o.SignInId) ? "client " + o.OwnerClientId : o.SignInId;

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
        var save = Read(SaveFile, out string said);
        if (save == null) { Say(said ?? "Nothing saved"); return; }
        Show(false);
        if (said != null) Say(said);
        keeping = true;
        Debug.Log("SAVE loaded" + (said != null ? ": " + said : ""));
        StartCoroutine(Loading(save));
    }

    static Boat Raft()
    {
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.design.awash) return b;
        return null;
    }

    IEnumerator Loading(Save save)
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
        // The clock and the hour.
        if (save.pace.Given) Pace.Use(save.pace);
        GameClock.Ahead += save.world - GameClock.World;
        if (Sky.Instance != null) Sky.Instance.HourShift = save.hourShift;
        // The raft's building, its parts and the storm; then the raft itself where it was.
        if (cast != null && cast.Begun && save.castaway != null && save.castaway.begun) cast.Load(save.castaway);
        var raft = Raft();
        if (raft != null && save.raftThere && !raft.Stowed && !raft.remote)
        {
            if (cast != null && cast.Begun) cast.Place(save.raftAt, save.raftTurn);
            else
            {
                raft.Body.position = save.raftAt;
                raft.Body.rotation = save.raftTurn;
                raft.transform.SetPositionAndRotation(save.raftAt, save.raftTurn);
                raft.Body.linearVelocity = Vector3.zero;
                raft.Body.angularVelocity = Vector3.zero;
            }
            raft.ShowMast(save.mastBroken);
            raft.Fit((SailCloth)save.raftCloth);
            raft.Spare(!save.spareGone);
            if (raft.Sail != null) { raft.Sail.set = save.sailSet; raft.Sail.sheet = save.sheet; }
            if (raft.Anchor != null && save.anchorOut > 0f) raft.Anchor.Restore(save.anchorStone, save.anchorOut, save.anchorOnBed);
            raft.ShowTie(Bollard.At(save.tiedTo), save.tieLength);
        }
        if (VillageMast.Instance != null) VillageMast.Instance.Load(save.newMastUsed, save.newMastMoved, save.newMastAt, save.newMastTurn);
        if (LooseThings.Instance != null) LooseThings.Instance.Load(save.loose, save.pulls, raft != null && !raft.Stowed ? raft : null, save.version >= 9, save.version >= 10, save.version >= 11);
        if (Sandcastles.Instance != null) Sandcastles.Instance.Clear();
        if (Loom.Instance != null) Loom.Instance.Load(save.loomSince, save.loomWoven);
        if (CanoeYard.Instance != null) CanoeYard.Instance.Load(save.canoeLogs, save.canoeLumps, save.canoeLogsAt < 0.0 ? double.NaN : save.canoeLogsAt, save.canoeLumpsAt < 0.0 ? double.NaN : save.canoeLumpsAt);
        yield return null;
        // You.

        var s = Sailor.Mine;
        if (s != null)
        {
            if (save.aboard && raft != null && !raft.Stowed) { s.Strand(raft.transform.position, save.yaw); s.Board(raft, raft.transform.TransformPoint(save.feet)); }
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
                if (at != null) o.PutBack(at.aboard ? raft : null, at.aboard ? at.feet : at.standing, at.yaw);
            }
        }
        loading = false;
    }
}
