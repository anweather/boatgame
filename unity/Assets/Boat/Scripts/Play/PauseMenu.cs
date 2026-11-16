using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

// The menu (Esc, or a gamepad's Start): go on, play together (host, join, leave: what used to be
// under the debug panel), save, load, and leave the game. It is the one place the game puts words on
// the screen. Alone, the world stands still while it is open; in a session it goes on (it is everyone's).
// With a mouse, click; with keys or a pad, up and down and Enter or the south button.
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

    enum Page { Main, Together }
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

    public void Show(bool open)
    {
        Open = open;
        page = Page.Main;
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

        var net = NetSession.Instance;
        bool together = net != null && net.Together;
        bool crew = together && !Unity.Netcode.NetworkManager.Singleton.IsServer;
        items.Clear();
        const float wide = 420f;
        float x = (Screen.width - wide) * 0.5f, y = Mathf.Max(40f, Screen.height * 0.5f - 250f);
        GUILayout.BeginArea(new Rect(x, y, wide, Screen.height - y - 20f));
        GUILayout.Label(page == Page.Main ? "Boat" : "Play together", title);
        GUILayout.Space(14f);

        if (page == Page.Main)
        {
            items.Add(("Go on", () => Show(false)));
            items.Add((together ? "Play together  (in a session)" : "Play together", () => { page = Page.Together; chosen = 0; }));
            if (!crew) items.Add(("Save", SaveNow));
            if (!crew && File.Exists(SaveFile)) items.Add(("Load  (" + File.GetLastWriteTime(SaveFile).ToString("d MMM HH:mm") + ")", LoadNow));
            items.Add((Screen.fullScreen ? "In a window" : "Full screen", () => Screen.fullScreenMode = Screen.fullScreen ? FullScreenMode.Windowed : FullScreenMode.FullScreenWindow));
            items.Add(("Leave the game", Application.Quit));
        }
        else
        {
            GUILayout.Label(net != null ? net.Status : "no session here", note);
            if (NetVoice.Instance != null && together) GUILayout.Label("Voice: " + NetVoice.Instance.Status, note);
            GUILayout.Space(8f);
            if (net != null && together) items.Add(("Leave the session", net.Leave));
            else if (net != null)
            {
                items.Add(("Host online  (gives a join code)", () => _ = net.HostOnline()));
                items.Add(("Host on this network", net.Host));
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
            GUILayout.Label("To join: a friend's join code, or an address on this network", note);
            GUI.SetNextControlName("code");
            joinCode = GUILayout.TextField(joinCode, 40, field);
            if (GUILayout.Button("Join", item) && joinCode.Trim().Length > 0)
            {
                string to = joinCode.Trim();
                if (to.Contains(".") || to == "localhost") net.Join(to);
                else _ = net.JoinOnline(to.ToUpperInvariant());
            }
        }
        GUILayout.Space(16f);
        if (Time.unscaledTime - saidAt < 4f) GUILayout.Label("<b>" + said + "</b>", note);
        if (page == Page.Main)
            GUILayout.Label("WASD walk · Shift run · Space or X jump · mouse look\n" +
                "Left and right mouse buttons are your hands: hold one to take hold of what you look at\n" +
                "What you hold decides what WASD does (tiller, oar, halyard, anchor)\n" +
                "M mutes your voice · F2 the debug panel · F10 a note of something wrong", note);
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
