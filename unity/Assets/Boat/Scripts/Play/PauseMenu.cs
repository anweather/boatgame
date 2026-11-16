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
// A save is one file: the world's clock and hour, where the raft is and how it is rigged, how far the
// raft's building has got and where each loose part lies, the storm if it was called up, and where you
// are. In a session it is the host's to save and load; its crew is taken along.
public class PauseMenu : MonoBehaviour
{
    /// <summary>The menu is open (a player's hands and feet are still while it is).</summary>
    public static bool Open { get; private set; }

    public static string SaveFile => Path.Combine(Application.persistentDataPath, "save.json");

    [System.Serializable]
    public class Save
    {
        public int version = 1;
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
    }

    enum Page { Main, Together, Keys, Code }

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

    void Update()
    {
        var kb = Keyboard.current;
        var pad = Gamepad.current;
        bool toggle = kb != null && kb.escapeKey.wasPressedThisFrame || pad != null && pad.startButton.wasPressedThisFrame;
        if (toggle)
        {
            if (Open && page != Page.Main) page = Page.Main;
            else Show(!Open);
            chosen = 0;
        }
        if (!Open) return;
        if (pad != null && pad.buttonEast.wasPressedThisFrame) Back();
        if (page == Page.Code)
        {
            CodeInput(kb, pad);
            return;
        }
        // Up and down, and the chosen one taken.
        int step = 0;
        if (kb != null && (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame && GUI.GetNameOfFocusedControl() != "code")) step = 1;
        if (kb != null && (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame && GUI.GetNameOfFocusedControl() != "code")) step = -1;
        if (pad != null && (pad.dpad.down.wasPressedThisFrame || pad.leftStick.down.wasPressedThisFrame)) step = 1;
        if (pad != null && (pad.dpad.up.wasPressedThisFrame || pad.leftStick.up.wasPressedThisFrame)) step = -1;
        if (items.Count > 0) chosen = (chosen + step + items.Count) % items.Count;
        bool take = kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) || pad != null && pad.buttonSouth.wasPressedThisFrame;
        if (take && chosen < items.Count) items[chosen].act();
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
        Time.timeScale = open && alone ? 0f : 1f;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }

    void OnDisable()
    {
        if (Open) Show(false);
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
        GUILayout.Label(page == Page.Main ? "Boat" : page == Page.Keys ? "Keys" : "Play together", title);
        GUILayout.Space(14f);

        if (page == Page.Main)
        {
            items.Add(("Resume", () => Show(false)));
            items.Add(("Play together", () => { page = Page.Together; chosen = 0; }));
            if (!crew) items.Add(("Save", SaveNow));
            if (!crew && File.Exists(SaveFile)) items.Add(("Load", LoadNow));
            items.Add(("Keys", () => { page = Page.Keys; chosen = 0; }));
            items.Add((Screen.fullScreen ? "Window" : "Full screen", () => Screen.fullScreenMode = Screen.fullScreen ? FullScreenMode.Windowed : FullScreenMode.FullScreenWindow));
            items.Add(("Quit", Application.Quit));
        }
        else if (page == Page.Keys)
        {
            GUILayout.Label("Move  <b>WASD</b>      Run  <b>Shift</b>      Jump  <b>Space</b>\n" +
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
            items.Add(("Back", () => { page = Page.Main; chosen = 0; }));
        }
        for (int i = 0; i < items.Count; i++)
            if (GUILayout.Button(items[i].label, i == chosen ? itemOn : item))
            {
                chosen = i;
                items[i].act();
                break;
            }
        if (page == Page.Together && net != null && !together)
        {
            GUILayout.Space(12f);
            GUILayout.Label("Address", note);
            GUI.SetNextControlName("code");
            joinCode = GUILayout.TextField(joinCode, 40, field);
            if (GUILayout.Button("Join", item) && joinCode.Trim().Length > 0)
            {
                string to = joinCode.Trim();
                if (to.Contains(".") || to == "localhost") net.Join(to);
                else { joinCode = to.ToUpperInvariant(); _ = net.JoinOnline(joinCode); }
            }
        }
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
                when = System.DateTime.Now.ToString("s"), world = SeaClock.World, hourShift = sky != null ? sky.HourShift : 0f,
                raftThere = raft != null && !raft.Stowed,
                castaway = cast != null ? cast.Save() : null,
            };
            if (raft != null)
            {
                save.raftAt = raft.transform.position;
                save.raftTurn = raft.transform.rotation;
                if (raft.Sail != null) { save.sailSet = raft.Sail.set; save.sheet = raft.Sail.sheet; }
            }
            if (s != null)
            {
                save.aboard = s.Aboard && s.boat == raft;
                save.feet = s.Feet;
                save.standing = s.transform.position;
                save.yaw = s.Yaw;
            }
            File.WriteAllText(SaveFile, JsonUtility.ToJson(save, true));
            Say("Saved");
        }
        catch (System.Exception e)
        {
            Say("Not saved: " + e.Message);
        }
    }

    public void LoadNow()
    {
        if (loading) return;
        Save save;
        try
        {
            save = JsonUtility.FromJson<Save>(File.ReadAllText(SaveFile));
        }
        catch (System.Exception e)
        {
            Say("Not loaded: " + e.Message);
            return;
        }
        if (save == null) { Say("Nothing saved"); return; }
        Show(false);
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
        SeaClock.Ahead += save.world - SeaClock.World;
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
            if (raft.Sail != null) { raft.Sail.set = save.sailSet; raft.Sail.sheet = save.sheet; }
        }
        yield return null;
        // You.
        var s = Sailor.Mine;
        if (s != null)
        {
            if (save.aboard && raft != null && !raft.Stowed) { s.Strand(raft.transform.position, save.yaw); s.Board(raft, raft.transform.TransformPoint(save.feet)); }
            else s.Strand(save.standing, save.yaw);
        }
        loading = false;
    }
}
