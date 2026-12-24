using UnityEngine;

// The sailing test's readout: one debug panel in a corner (F2 hides it), not the game's UI. The game
// itself puts no words on the screen (the user, 2026-11-15: "minimal with no text"): what a crew
// needs to know they see and hear (the wind's lines, the pennant, the sea, the boat). All there is
// besides the panel is a soft ring on a thing a hand can take hold of (nothing when there is nothing to take).
// In the panel: the boat, its speed and heading, the wind and the point of sail, the sail's trim,
// heel and leeway, the hands, the strains, what just happened, and the keys (H). The words are
// the glossary's (docs/design/GLOSSARY.md).
public class HelmHud : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Helm helm;
    [Tooltip("The debug panel: shut until F2 opens it (the game itself shows nothing but the ring).")]
    public bool show = false, showKeys = true;

    void Awake() => useGUILayout = false;

    GUIStyle style;

    void Update()
    {
        using var cost = Cost.Of("HelmHud.Update");
        Learn();
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null) return;
        if (kb.hKey.wasPressedThisFrame) showKeys = !showKeys;
        if (kb.f2Key.wasPressedThisFrame) show = !show;
        if (kb.f10Key.wasPressedThisFrame) Note();
    }

    readonly bool[] full = new bool[2];

    void Learn()
    {
        var s = helm != null && helm.aboard ? helm.sailor : null;
        full[0] = full[1] = false;
        if (s == null) return;
        var things = LooseThings.Instance;
        for (int h = 0; h < 2; h++) full[h] = s.Holding[h] != null || s.Carrying != 0 || things != null && things.InHand(h) != null;
        HandsLearnt.Mine.Step(full[0] && s.Down(0), full[1] && s.Down(1), s.transform.position);
    }

    public static string NotesFolder => System.IO.Path.Combine(GameFolder.Path, "notes");
    float noted = -10f;

    void Note()
    {
        try
        {
            System.IO.Directory.CreateDirectory(NotesFolder);
            string name = GameClock.WallNow.ToString("yyyyMMdd-HHmmss");
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(NotesFolder, name + ".png"));
            var s = Sailor.Mine;
            var sea = theSea.InScene;
            var cam = Camera.main;
            var cast = Castaway.Instance;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            string doing = s == null ? "no player" : s.Aboard ? "aboard the " + s.boat.design.name + (s.Sliding ? ", sliding" : "")
                : s.HangingOn != null ? "hanging on to the " + s.HangingOn.design.name : s.Diving ? "diving" : s.Swimming ? (s.Under > 0.05f ? "under water " + s.Under.ToString("0.0", inv) + " m" : "swimming") : s.InAir ? "in the air" : "on the ground";
            string holding = s == null ? "" : string.Join(" / ", System.Array.ConvertAll(s.Holding, h => h != null ? h.Label : "empty")) + (s.Carrying == 1 ? ", carrying a log" : s.Carrying == 2 ? ", carrying the mast" : "") + (s.Laden[0] || s.Laden[1] ? ", flax in " + (s.Laden[0] && s.Laden[1] ? "both hands" : s.Laden[0] ? "the left hand" : "the right hand") : "");
            string line = string.Format(inv, "{0} | build {1} | clock {2:0} s, hour {3:0.0}, time x{4:0} | at ({5:0.0}, {6:0.0}, {7:0.0}) looking yaw {8:0} pitch {9:0} | {10} | hands: {11} | wind {12:0.0} m/s strength {13:0.0}, waves {14:0.0} m | {15} | {16:0} fps",
                name, Application.version, GameClock.World, theSky.Here ? theSky.Hour : 0f, GameClock.Speed,
                cam != null ? cam.transform.position.x : 0f, cam != null ? cam.transform.position.y : 0f, cam != null ? cam.transform.position.z : 0f,
                cam != null ? cam.transform.eulerAngles.y : 0f, cam != null ? Mathf.DeltaAngle(0f, cam.transform.eulerAngles.x) : 0f,
                doing, holding, sea != null ? sea.weather.WindSpeed : 0f, sea != null ? sea.weather.windStrength : 0f, sea != null ? sea.Waves.SignificantHeight : 0f,
                cast == null || !cast.Begun ? "begun aboard" : cast.Storming ? "the storm" : cast.Done ? "raft built, " + cast.Jumps + " jumps" : "building the raft: " + cast.LogsPlaced + " logs laid",
                1f / Mathf.Max(GameClock.FrameTookSeconds, 1e-4f));
            System.IO.File.AppendAllText(System.IO.Path.Combine(NotesFolder, "notes.txt"), line + "\n");
            noted = GameClock.Time;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("No note: " + e.Message);
        }
    }

    void OnGUI()
    {
        using var cost = Cost.Of("HelmHud.OnGUI");
        if (Castaway.Instance != null && Castaway.Instance.Waiting)
        {
            BeingMade(Castaway.Instance.Hold);
            return;
        }
        var boat = helm != null ? helm.Boat : null;
        var sea = theSea.InScene;
        if (boat == null || sea == null || boat.Sail == null) return;
        style ??= new GUIStyle(GUI.skin.label) { fontSize = 12, richText = true, wordWrap = true };
        float since = GameClock.Time - noted;
        if (since > 0.25f && since < 1.2f)
        {
            GUI.color = new Color(1f, 0.94f, 0.78f, 0.8f * (1.2f - since));
            GUI.DrawTexture(new Rect(Screen.width - 26, 14, 12, 12), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        if (helm.aboard && helm.sailor != null) Dot(helm.sailor);
        if (WashUp.Instance != null) WashUp.Instance.Draw();
        if (!show) return;

        var v = boat.Body.linearVelocity;
        var flat = new Vector3(v.x, 0f, v.z);
        var fwd = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up).normalized;
        float knots = flat.magnitude * 1.94384f;
        float heading = (Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg + 360f) % 360f;
        float leeway = flat.magnitude > 0.3f ? Vector3.SignedAngle(fwd, flat, Vector3.up) : 0f;
        float heel = Vector3.SignedAngle(Vector3.ProjectOnPlane(Vector3.up, boat.transform.forward), boat.transform.up, boat.transform.forward);

        var wind = sea.weather.Wind;
        var from = -new Vector3(wind.x, 0f, wind.z).normalized;
        float offWind = Vector3.Angle(fwd, from);
        string point = HelmWords.PointOfSail(offWind, boat.design.squareSail);
        var sail = boat.Sail;
        string trim = HelmWords.Trim(sail.set < 0.01f, sail.Luffing, sail.AngleOfAttack > 35f);
        string set = sail.set > 0.99f ? "full" : sail.set > 0.01f ? "reefed" : "furled";

        var text =
            $"<b>{boat.design.name}</b>   {knots:0.0} kn{(boat.Root.Afloat.Aground ? "  <color=#ff6655><b>aground</b></color>" : "")}   heading {heading:000}\n" +
            $"Wind {sea.weather.Name} ({sea.weather.WindSpeed:0} m/s, now {sea.WindAt(boat.transform.position).magnitude:0}), {HelmWords.WindOffTheBow(offWind)}: <b>{point}</b>\n" +
            $"Sail {set}, sheet {sail.sheet:0}°, boom {sail.Boom:0}°, {trim}{(helm.autoTrim && !helm.aboard ? "  [trims by itself]" : "")}\n" +
            $"Heel {heel:0}°   {HelmWords.SidewaysDrift(leeway)}   oars {boat.Oars.port:0.0} / {boat.Oars.starboard:0.0}   rudder {boat.Rudder.angle:0}°\n" +
            $"Sea {sea.Waves.SignificantHeight:0.0} m   wetted {boat.Hull.WettedArea:0.0} m²   {(theSky.Here ? $"{(int)theSky.InScene.HourHere:00}:{(int)(theSky.InScene.HourHere % 1f * 60f):00}  " : "")}sky: {(theSky.Here ? theSky.InScene.Summary + (theSky.InScene.driveSea ? "" : " (wind by hand)") : "-")}\n" +
            Water(boat.Bilge);
        if (Birds.Instance != null) text += $"\nBirds: {Birds.Instance.Seen()}";
        if (Fish.Instance != null) text += $"\nFish: {Fish.Instance.Seen()}";
        if (helm.aboard && helm.sailor != null)
        {
            var hands = helm.sailor;
            string Held(int i) => hands.Holding[i] != null ? $"<b>{hands.Holding[i].Label}</b> ({hands.Holding[i].Use})" : "empty";
            if (!hands.Aboard) text += hands.Under > 0.05f ? $"\n<b>Under water</b> {hands.Under:0.0} m, breath {hands.Breath:P0}" : hands.Swimming ? hands.HangingOn != null ? $"\n<b>Hanging on</b> to the {hands.HangingOn.design.name}: both hands and W haul you aboard ({hands.Climb:P0})" : "\n<b>Swimming</b> (look down and swim to dive)" : "\n<b>Ashore</b>";
            if (hands.CouldBoard != null) text += $": take hold to climb aboard the {hands.CouldBoard.design.name}";
            text += $"\nLeft hand: {Held(0)}   Right hand: {Held(1)}";
            if (hands.LookingAt != null) text += $"\nLooking at: <b>{hands.LookingAt.Label}</b> ({hands.LookingAt.Use})";
        }
        text += "\n" + Strains(boat);
        if (GameClock.Multiplier != 1f) text += $"\n<color=#ffcc55><b>Game x{GameClock.Multiplier:0}</b> (all of it, the waves and the boats too)</color>";
        if (GameClock.Speed != 1f) text += $"\n<color=#ffcc55><b>Time x{GameClock.Speed:0}</b> (the day, the weather and the clouds; the waves keep their own speed)</color>";
        if (showKeys)
            text += "\n<color=#aaaaaa>" + (helm.aboard
                ? "WASD walk · mouse look · left / right mouse button: take hold with that hand · what you hold decides what WASD does · Space at the edge: over the side · C crouch, sit, lie back · take hold of a boat to climb aboard · Esc frees the mouse"
                : HelmWords.TestHelmKeys)
                + (helm.aboard ? "" : "\n" + HelmWords.TestHelmMore) +
                  "\n<b>F1</b> hands / helm keys   <b>F2</b> this panel   <b>F3</b> frame times" +
                  "\n<b>F4</b> time at normal speed   <b>F5</b> time faster (x2, 3, 6, 12, 30)   <b>Shift F5</b> the whole game faster (x2, 4, 8)   <b>H</b> hides the keys" +
                  "\n<b>Shift</b> run   <b>Space / X</b> jump   <b>Alt+Enter</b> window / full screen\n" + HelmWords.SkipPoints + "\n<b>F10</b> a note (a picture and where you are)   <b>M</b> mute your voice   <b>Esc</b> the menu (play together, save, load, leave)</color>";
        var net = Peers.Session;
        if (net != null) text += "\n<b>Together:</b> " + net.Status;
        if (net != null && net.Voice != null) text += "   <b>Voice:</b> " + net.Voice;
        const float wide = 470f;
        float tall = style.CalcHeight(new GUIContent(text), wide - 16f) + 12f;
        Box(new Rect(8, 8, wide, tall), text);
        var cast = Castaway.Instance;
        bool skips = cast != null && cast.CanSkip;
        float ownAt = 8 + tall + 4 + (skips ? 53 : 0);
        PaceRows(new Rect(8, ownAt, wide, 3f + 23f * (2 + KindRows())));
        if (skips)
        {
            var r = new Rect(8, 8 + tall + 4, wide, 49);
            GUI.color = new Color(0f, 0f, 0f, 0.45f);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(r.x + 6, r.y + 3, 76, 20), "<b>" + HelmWords.SkipTo + "</b>", style);
            if (!cast.Done && GUI.Button(new Rect(r.x + 80, r.y + 3, 92, 20), "raft built F6")) cast.SkipToRaft();
            if (GUI.Button(new Rect(r.x + 175, r.y + 3, 84, 20), "village F7")) cast.SkipToVillage();
            if (GUI.Button(new Rect(r.x + 262, r.y + 3, 84, 20), "storm F8")) cast.SkipToStorm();
            if (GUI.Button(new Rect(r.x + 349, r.y + 3, 60, 20), "sea F9")) cast.SkipToOpenSea();
            if (GUI.Button(new Rect(r.x + 412, r.y + 3, 52, 20), "flax F11")) cast.SkipToFlax();
            if (GUI.Button(new Rect(r.x + 80, r.y + 26, 200, 20), "glass sea, " + Castaway.GlassNames[cast.GlassNext] + " (Shift F9)")) cast.SkipToGlass();
            if (GUI.Button(new Rect(r.x + 283, r.y + 26, 140, 20), "forest island (Shift F7)")) cast.SkipToForest();
            if (GUI.Button(new Rect(r.x + 426, r.y + 26, 120, 20), "crossing (Shift F8)")) cast.SkipToCrossing();
        }
    }

    public static readonly float[] DayMinutes = { 5f, 10f, 20f, 30f, 48f, 60f, 90f, 120f, 240f }, WeatherPaces = { 0.25f, 0.5f, 1f, 2f, 4f, 8f };

    const int ShownInARow = 3;

    static int Shown(WeatherKind kind)
    {
        int n = 0;
        foreach (var s in kind.Settings) if (s.shown != null) n++;
        return n;
    }

    static int KindRows()
    {
        int rows = 0;
        foreach (var kind in WeatherKinds.All) rows += (Shown(kind) + ShownInARow - 1) / ShownInARow;
        return rows;
    }

    public static float Along(float[] steps, float now, int by)
    {
        int i = 0;
        for (int k = 0; k < steps.Length; k++) if (Mathf.Abs(steps[k] - now) < Mathf.Abs(steps[i] - now)) i = k;
        if (steps[i] == now || (by > 0) == (steps[i] < now)) i += by;
        return steps[Mathf.Clamp(i, 0, steps.Length - 1)];
    }

    void PaceRows(Rect r)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
        var p = Pace.Settings;
        bool mine = GameClock.SourceKind != GameClock.Kind.Host;
        float x = r.x + 6, y = r.y + 3;
        void Pair(string label, float width, System.Func<PaceSettings, PaceSettings> down, System.Func<PaceSettings, PaceSettings> up)
        {
            GUI.Label(new Rect(x, y, width, 20), label, style);
            x += width;
            if (mine && GUI.Button(new Rect(x, y, 20, 20), "-")) Pace.Change(down(Pace.Settings));
            if (mine && GUI.Button(new Rect(x + 21, y, 20, 20), "+")) Pace.Change(up(Pace.Settings));
            x += 46;
        }
        Pair($"<b>Pace:</b> day {p.dayMinutes:0.##} min", 128, q => { q.dayMinutes = Along(DayMinutes, q.dayMinutes, -1); return q; }, q => { q.dayMinutes = Along(DayMinutes, q.dayMinutes, 1); return q; });
        Pair($"begins {p.startHour:0.#} h", 70, q => { q.startHour -= 1f; return q; }, q => { q.startHour += 1f; return q; });
        Pair($"weather x{p.weatherPace:0.##}", 82, q => { q.weatherPace = Along(WeatherPaces, q.weatherPace, -1); return q; }, q => { q.weatherPace = Along(WeatherPaces, q.weatherPace, 1); return q; });
        x = r.x + 6;
        y += 23;
        Pair($"weather from {p.weatherStart / 60.0:0.#} min", 128, q => { q.weatherStart -= 600.0; return q; }, q => { q.weatherStart += 600.0; return q; });
        float below = y + 23;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        if (mine)
        {
            float keepX = x, keepY = y;
            y = below - 23;
            foreach (var kind in WeatherKinds.All)
            {
                int n = 0;
                foreach (var s in kind.Settings)
                {
                    if (s.shown == null) continue;
                    if (n++ % ShownInARow == 0)
                    {
                        x = r.x + 6;
                        y += 23;
                    }
                    var setting = s;
                    Pair(string.Format(inv, s.shown, p[s]), 108, q => { q[setting] = setting.Down(q[setting]); return q; }, q => { q[setting] = setting.Up(q[setting]); return q; });
                }
            }
            x = keepX;
            y = keepY;
        }
        else
        {
            var all = new System.Text.StringBuilder();
            foreach (var kind in WeatherKinds.All)
                foreach (var s in kind.Settings)
                    if (s.shown != null) all.Append(all.Length > 0 ? ", " : "").Append(string.Format(inv, s.shown, p[s]));
            GUI.Label(new Rect(r.x + 6, below, r.width - 12, r.yMax - below), all.ToString(), style);
        }
        if (!mine)
        {
            GUI.Label(new Rect(x, y, 200, 20), "(the host's)", style);
            return;
        }
        var cam = Camera.main;
        if (cam != null && theSky.Here && GUI.Button(new Rect(x, y, 104, 20), "storm in 10 min"))
            WeatherAhead.StormIn(theSky.Seed, World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z)), 600f);
        if (GUI.Button(new Rect(x + 108, y, 58, 20), "defaults")) Pace.Use(PaceSettings.Default);
        if (GUI.Button(new Rect(x + 170, y, 40, 20), "keep")) Pace.Keep();
    }

    GUIStyle low;

    void BeingMade(StartHold hold)
    {
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        if (hold.Line != null)
        {
            low ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerCenter, wordWrap = true };
            low.fontSize = Mathf.Max(12, Mathf.RoundToInt(Screen.height * 0.02f));
            float wide = Screen.width * 0.6f, foot = Screen.height * 0.93f, bar = Screen.height * 0.16f, thick = Mathf.Max(2f, Mathf.Round(Screen.height * 0.003f));
            GUI.color = new Color(1f, 0.94f, 0.78f, 0.75f);
            GUI.Label(new Rect((Screen.width - wide) * 0.5f, foot - Screen.height * 0.12f, wide, Screen.height * 0.12f), hold.Line, low);
            var line = new Rect((Screen.width - bar) * 0.5f, foot + thick * 3f, bar, thick);
            GUI.color = new Color(1f, 0.94f, 0.78f, 0.18f);
            GUI.DrawTexture(line, Texture2D.whiteTexture);
            GUI.color = new Color(1f, 0.94f, 0.78f, 0.75f);
            GUI.DrawTexture(new Rect(line.x, line.y, line.width * hold.Share, line.height), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
    }

    Texture2D ring, disc;
    float ringShown, ringFill;
    Vector2 ringAt;
    Mark ringMark, handMark, heldMark;
    float heldAt = -10f, stillFor;
    readonly HandTaught hand = CommandLine.Has(HandTaught.Flag) ? new HandTaught() : null;

    void Dot(Sailor s)
    {
        if (s.Breath < 0.6f)
        {
            GUI.color = new Color(0f, 0f, 0f, Mathf.Pow(1f - s.Breath / 0.6f, 1.6f) * 0.85f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        if (Event.current.type != EventType.Repaint) return;
        if (ring == null)
        {
            ring = Round(64, 0.74f, 0.92f);
            disc = Round(64, -1f, 0.6f);
        }
        var middle = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        Vector3? thing = s.TieAt ?? (s.LookingAt != null ? s.LookingAt.transform.position : s.CouldHelp != null ? s.CouldHelp.Eyes - Vector3.up * 0.15f : s.LooseAt);
        bool can = thing.HasValue || s.CouldBoard != null;
        if (can)
        {
            ringMark = Marks.For(s);
            handMark = Marks.Button(HandsLearnt.Mine.Shown(Marks.Takes(s), full[0], full[1]), PauseMenu.ByPad);
        }
        var oar = can ? null : OarWanted(s);
        if (hand != null && !hand.Knows)
        {
            hand.Step(s.CarriesLoose, s.transform.position);
            if (can && ringMark == Mark.None && handMark == Mark.None && s.LooseAt.HasValue) ringMark = Mark.Mouse;
        }
        var at = middle;
        var cam = Camera.main;
        if (cam != null && !thing.HasValue && ThirdPersonView.Draws(cam)) thing = cam.transform.position + cam.transform.forward * 2f;
        if (thing.HasValue && cam != null)
        {
            var seen = ThirdPersonView.Seen(cam, thing.Value);
            if (seen.z > 0f) at = new Vector2(seen.x, Screen.height - seen.y);
        }
        if (oar != null && cam != null)
        {
            can = true;
            ringMark = Mark.Rowing;
            at = HelmShown.Kept(ThirdPersonView.Seen(cam, oar.transform.position), Screen.width, Screen.height);
        }
        float effort = s.HangingOn != null ? s.Climb : s.Pulling != null ? s.PullShare : 0f;
        float dt = GameClock.Step;
        ringAt = ringShown < 0.02f ? at : Vector2.Lerp(ringAt, at, 1f - Mathf.Exp(-dt * 30f));
        ringShown = Mathf.MoveTowards(ringShown, can ? 1f : 0f, dt * (can ? 9f : 5f));
        ringFill = effort > ringFill ? effort : Mathf.MoveTowards(ringFill, effort, dt * 3f);
        Held(s, dt);
        EmptyPlaces(s, cam, dt);
        if (ringShown <= 0.01f) return;
        float size = Mathf.Round(Screen.height * 0.036f) * Mathf.Lerp(1.5f, 1f, ringShown);
        var tint = new Color(1f, 0.94f, 0.78f);
        Ring(ringAt, size, 0.8f * ringShown);
        var mark = Marks.Texture(ringMark);
        if (mark != null) GUI.DrawTexture(new Rect(ringAt.x - size * 0.5f, ringAt.y - size * 0.5f, size, size), mark);
        if (handMark != Mark.None)
        {
            float below = mark != null ? size * 1.05f : 0f;
            GUI.DrawTexture(new Rect(ringAt.x - size * 0.5f, ringAt.y - size * 0.5f + below, size, size), Marks.Texture(handMark));
        }
        if (ringFill > 0.01f)
        {
            float inner = size * Mathf.Sqrt(ringFill) * 1.25f;
            GUI.color = new Color(tint.r, tint.g, tint.b, 0.75f * ringShown);
            GUI.DrawTexture(new Rect(ringAt.x - inner * 0.5f, ringAt.y - inner * 0.5f, inner, inner), disc);
        }
        GUI.color = Color.white;
    }

    static readonly bool helmShown = CommandLine.Has(HelmShown.Flag);

    static Handle OarWanted(Sailor s)
    {
        if (!helmShown || s.boat == null || !s.boat.Rig.MastBroken || !s.HandsEmpty || s.AtTheOars) return null;
        Handle best = null;
        float least = float.PositiveInfinity;
        foreach (var h in s.boat.Handles)
        {
            float far = h.grip == Grip.Oar ? (h.transform.position - s.transform.position).sqrMagnitude : float.PositiveInfinity;
            if (far >= least) continue;
            least = far;
            best = h;
        }
        return best;
    }

    void Rail(Sailor s)
    {
        if (!helmShown || heldMark != Mark.Tiller || s.boat == null || s.boat.Rudder == null) return;
        float size = Mathf.Round(Screen.height * 0.05f), half = size * HelmShown.Rail, y = Screen.height * 0.86f + size * HelmShown.Under, x = Screen.width * 0.5f;
        float over = HelmShown.Over(s.boat.Rudder.angle, Rudder.Most), knob = size * 0.3f, thin = Mathf.Max(2f, size * 0.04f);
        GUI.color = new Color(1f, 0.94f, 0.78f, 0.55f);
        GUI.DrawTexture(new Rect(x - half, y - thin * 0.5f, half * 2f, thin), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x - thin * 0.5f, y - size * 0.14f, thin, size * 0.28f), Texture2D.whiteTexture);
        GUI.color = new Color(1f, 0.82f, 0.49f, 0.95f);
        GUI.DrawTexture(new Rect(x + over * half - knob * 0.5f, y - knob * 0.5f, knob, knob), disc);
        GUI.color = Color.white;
    }

    float placesShown;

    void EmptyPlaces(Sailor s, Camera cam, float dt)
    {
        var cast = Castaway.Instance;
        bool show = cast != null && cam != null && cast.ShowsEmptyPlaces(s);
        placesShown = Mathf.MoveTowards(placesShown, show ? 1f : 0f, dt * (show ? 4f : 6f));
        if (placesShown <= 0.01f || cast == null || cam == null) return;
        float size = Mathf.Round(Screen.height * 0.036f) * 0.7f;
        var carried = LooseThings.Instance != null ? LooseThings.Instance.HeldPart : null;
        for (int i = cast.LogsPlaced; i < Castaway.Logs; i++)
            for (int k = -2; k <= 2; k++)
            {
                var place = cast.LogPlace(i, k * 0.18f);
                if (s.LooseAt.HasValue && (s.LooseAt.Value - place).sqrMagnitude < 0.01f) continue;
                var seen = ThirdPersonView.Seen(cam, place);
                if (seen.z <= 0f || BehindCarried(cam.transform.position, place, carried)) continue;
                Ring(new Vector2(seen.x, Screen.height - seen.y), size, 0.65f * placesShown);
            }
        if (cast.LogsPlaced >= Castaway.Logs && !cast.MastPlaced && ThirdPersonView.Seen(cam, cast.Socket) is { z: > 0f } foot) Ring(new Vector2(foot.x, Screen.height - foot.y), size * 1.4f, 0.65f * placesShown);
        GUI.color = Color.white;
    }

    static bool BehindCarried(Vector3 eye, Vector3 place, Loose carried) =>
        carried != null && carried.Solid != null && carried.Solid.enabled && carried.Solid.Raycast(new Ray(eye, place - eye), out _, (place - eye).magnitude);

    void Ring(Vector2 at, float size, float alpha)
    {
        float under = size * 1.15f;
        GUI.color = new Color(0f, 0f, 0f, 0.3f * alpha);
        GUI.DrawTexture(new Rect(at.x - under * 0.5f, at.y - under * 0.5f, under, under), ring);
        GUI.color = new Color(1f, 0.94f, 0.78f, alpha);
        GUI.DrawTexture(new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size), ring);
    }

    void Held(Sailor s, float dt)
    {
        var now = Marks.Held(s);
        if (now != heldMark)
        {
            heldMark = now;
            heldAt = now != Mark.None ? GameClock.Time : -10f;
            stillFor = 0f;
        }
        if (heldMark == Mark.None) return;
        Rail(s);
        stillFor = s.Moving.magnitude < 0.1f ? stillFor + dt : 0f;
        if (stillFor >= 5f) { heldAt = GameClock.Time; stillFor = 0f; }
        float since = GameClock.Time - heldAt;
        float shown = since < 2f ? 1f : 1f - Mathf.Clamp01((since - 2f) / 0.6f);
        if (shown <= 0.01f) return;
        float size = Mathf.Round(Screen.height * 0.05f);
        var at = new Vector2(Screen.width * 0.5f, Screen.height * 0.86f);
        var tint = new Color(1f, 0.94f, 0.78f, 0.75f * shown);
        GUI.color = tint;
        GUI.DrawTexture(new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size), ring);
        GUI.DrawTexture(new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size), Marks.Texture(heldMark));
        int keys = Marks.Keys(heldMark, s.boat != null ? s.boat.design : null);
        float a = size * 0.38f, off = size * 0.72f;
        var arrow = Marks.Arrow();
        void Point(float angle, Vector2 by)
        {
            var c = at + by;
            var keep = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, c);
            GUI.DrawTexture(new Rect(c.x - a * 0.5f, c.y - a * 0.5f, a, a), arrow);
            GUI.matrix = keep;
        }
        if (keys == 1) { Point(0f, new Vector2(0f, -off)); Point(180f, new Vector2(0f, off)); }
        if (keys >= 2) { Point(-90f, new Vector2(-off, 0f)); Point(90f, new Vector2(off, 0f)); }
        if (keys == 3) { Point(0f, new Vector2(0f, -off)); Point(180f, new Vector2(0f, off)); }
        GUI.color = Color.white;
    }

    public static Texture2D Round(int n, float inner, float outer)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[n * n];
        float soft = 3f / n;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float r = new Vector2(x + 0.5f - n * 0.5f, y + 0.5f - n * 0.5f).magnitude / (n * 0.5f);
                float a = Mathf.Clamp01((outer - r) / soft) * (inner < 0f ? 1f : Mathf.Clamp01((r - inner) / soft));
                px[y * n + x] = new Color(1f, 1f, 1f, a);
            }
        t.SetPixels32(px);
        t.Apply(false, true);
        return t;
    }

    string Strains(Boat boat)
    {
        var root = boat.Root;
        string Strain(float s) => s > 0.8f ? $"<color=#ff6655><b>{s:P0}</b></color>" : s > 0.6f ? $"<color=#ffcc55>{s:P0}</color>" : $"{s:P0}";
        var text = boat.Rig.NeedsAMast ? "Mast <color=#ff6655><b>broken</b></color>" : $"Mast strain {Strain(boat.Rig.MastStrain)}";
        if (root.Lashing.Beams.Count > 0)
        {
            float worst = 0f;
            foreach (var b in root.Lashing.Beams) worst = Mathf.Max(worst, b.Strain);
            text += $"   {root.Lashing.Beams.Count} beam{(root.Lashing.Beams.Count == 1 ? "" : "s")}, strain {Strain(worst)}";
        }
        string news = null;
        if (GameClock.Time - root.NewsAt < 6f) news = root.News;
        foreach (var b in root.Craft) if (GameClock.Time - b.NewsAt < 6f) news = b.News;
        var s2 = helm.sailor;
        if (helm.aboard && s2 != null && GameClock.Time - s2.SaidAt < 6f && s2.SaidAt > root.NewsAt) news = s2.Said;
        if (!string.IsNullOrEmpty(news)) text += $"\n<color=#ffcc55>{news}</color>";
        return text;
    }

    static string Water(Bilge b)
    {
        if (b.Hold <= 0f) return "Water runs through or off (it never fills)";
        string holed = b.holed > 0.01f ? $"  <color=#ff6655>holed, {b.holed:0.0} L/s</color>" : "";
        string state = holed + (b.Swamped ? "<color=#ff6655><b>" + HelmWords.Full + "</b></color>" : b.Inflow > 0.001f ? "<color=#ffcc55>" + HelmWords.TakingOn + "</color>" : "");
        string bail = b.bailers > 0 ? $"  bailing {b.Outflow * 1000f:0} L/s" : "";
        return $"Water in the hull {b.Water * 1000f:0} L of {b.Hold * 1000f:0} ({b.Fill:P0}) {state}{bail}";
    }

    void Box(Rect r, string text)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(r.x + 8, r.y + 6, r.width - 16, r.height - 12), text, style);
    }
}
