using UnityEngine;
using UnityEngine.InputSystem;

// The local player at the helm of one boat (the sailing test, U1). Keys:
//   W / S       row ahead / back water (a boat with a motor: the motor)   A / D   steer to port / starboard
//   Q / E       haul the sheet in / let it out (the sail's trim)
//   R / F       raise the sail / reef it (F again furls it)
//   Tab         take the next boat's helm     Space   auto-trim on/off (on: the forgiving setting)
//   [ / ]       wind weaker / stronger        , / .   wind backs / veers (the test's own controls)
//   F5          time faster (2, 3, 6, 12, 30 times, then 1 again)        F4   time at its own speed
//   B (hold)    bail                          Backspace   put the boat back at its start, upright and still
// Gamepad: left stick rows and steers, shoulders trim, d-pad up/down raise/reef, A auto-trim, X bails.
//
// Aboard (the default) the player is a sailor on the deck with two hands (Sailor, D7) and these helm
// keys are off, and so are Tab, the pad's Y, Backspace and the weather keys (#1394: they threw the player onto
// another boat and undid a sinking in play); only F5 and F4 still work aboard. F1 switches between the two. Tab
// passes over a stowed boat.
public class Helm : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Boat[] boats;
    public int current;
    [Tooltip("The player aboard with two hands; when on, the helm keys are off.")]
    public Sailor sailor;
    public BoatCamera overview;
    public bool aboard = true;
    [Tooltip("The forgiving setting: the crew trims the sail for you (docs/design/IDEAS.md: sailing from forgiving to realistic).")]
    public bool autoTrim = true;

    public Boat Boat => boats != null && boats.Length > 0 ? boats[Mathf.Clamp(current, 0, boats.Length - 1)] : null;

    Vector3[] startAt;
    Quaternion[] startTurn;

    void Start()
    {
        startAt = new Vector3[boats.Length];
        startTurn = new Quaternion[boats.Length];
        for (int i = 0; i < boats.Length; i++)
        {
            startAt[i] = boats[i].transform.position;
            startTurn[i] = boats[i].transform.rotation;
        }
        Aboard(aboard);
    }

    public void Aboard(bool on)
    {
        aboard = on && sailor != null;
        var boat = Boat;
        if (boat != null) { boat.row = boat.throttle = boat.steer = 0f; boat.bailing = 0; }
        if (sailor != null)
        {
            sailor.enabled = aboard;
            if (aboard && boat != null && sailor.boat != boat) sailor.Board(boat);
        }
        if (overview != null) overview.enabled = !aboard;
    }

    void Update()
    {
        using var cost = Cost.Of("Helm.Update");
        var kb = MenuRows.Open ? null : Keyboard.current;
        var pad = MenuRows.Open ? null : Gamepad.current;
        var boat = Boat;
        if (boat == null) return;

        if (kb != null && kb.f1Key.wasPressedThisFrame) Aboard(!aboard);
        if (aboard)
        {
            if (kb != null) Hours(kb);
            return;
        }
        if (kb != null && kb.tabKey.wasPressedThisFrame || pad != null && pad.buttonNorth.wasPressedThisFrame)
        {
            boat.row = boat.throttle = boat.steer = 0f;
            boat.bailing = 0;
            current = NextUnstowed(current);
            boat = Boat;
        }

        if (boat.TryGetComponent(out Autopilot pilot) && pilot.enabled) return;
        float row = 0f, steer = 0f, trim = 0f;
        bool bail = kb != null && kb.bKey.isPressed || pad != null && pad.buttonWest.isPressed;
        if (kb != null)
        {
            row += (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
            steer += (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
            trim += (kb.eKey.isPressed ? 1f : 0f) - (kb.qKey.isPressed ? 1f : 0f);
            if (kb.rKey.wasPressedThisFrame) boat.SetSails(Mathf.Min(1f, boat.Sail.set < 0.01f ? 0.5f : 1f));
            if (kb.fKey.wasPressedThisFrame) boat.SetSails(boat.Sail.set > 0.75f ? 0.5f : 0f);
            if (kb.spaceKey.wasPressedThisFrame) autoTrim = !autoTrim;
            if (kb.backspaceKey.wasPressedThisFrame) Reset(current);
            Weather(kb);
        }
        if (pad != null)
        {
            var stick = pad.leftStick.ReadValue();
            row += stick.y;
            steer += stick.x;
            trim += (pad.rightShoulder.isPressed ? 1f : 0f) - (pad.leftShoulder.isPressed ? 1f : 0f);
            if (pad.dpad.up.wasPressedThisFrame) boat.SetSails(Mathf.Min(1f, boat.Sail.set < 0.01f ? 0.5f : 1f));
            if (pad.dpad.down.wasPressedThisFrame) boat.SetSails(boat.Sail.set > 0.75f ? 0.5f : 0f);
            if (pad.buttonSouth.wasPressedThisFrame) autoTrim = !autoTrim;
        }
        bool motor = boat.design.motorPush > 0f;
        boat.row = motor ? 0f : Mathf.Clamp(row, -1f, 1f);
        boat.throttle = motor ? Mathf.Clamp(row, -1f, 1f) : 0f;
        boat.steer = Mathf.Clamp(steer, -1f, 1f);
        boat.bailing = bail ? 1 : 0;

        for (int m = 0; m < boat.MastCount; m++)
        {
            var sail = boat.SailOf(m);
            if (autoTrim) sail.sheet = Mathf.MoveTowards(sail.sheet, BestSheet(sail), 40f * GameClock.Step);
            else sail.sheet = Mathf.Clamp(sail.sheet + trim * 30f * GameClock.Step, sail.minBoom, sail.maxBoom);
        }
    }

    public static float BestSheet(Sail sail) => sail.BestSheet();

    int NextUnstowed(int from)
    {
        for (int step = 1; step <= boats.Length; step++)
        {
            int i = (from + step) % boats.Length;
            if (!boats[i].Stowed) return i;
        }
        return from;
    }

    void Hours(Keyboard kb)
    {
        bool shift = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
        if (kb.f5Key.wasPressedThisFrame && !shift) GameClock.Faster();
        if (kb.f5Key.wasPressedThisFrame && shift && GameClock.SourceKind != GameClock.Kind.Host) GameClock.Quicker();
        if (kb.f4Key.wasPressedThisFrame)
        {
            GameClock.SpeedNormal();
            if (GameClock.SourceKind != GameClock.Kind.Host) GameClock.SetMultiplier(1f);
        }
    }

    void Weather(Keyboard kb)
    {
        Hours(kb);
        var sea = theSea;
        if (!sea.Here) return;
        var w = sea.Weather;
        bool byHand = kb.rightBracketKey.wasPressedThisFrame || kb.leftBracketKey.wasPressedThisFrame;
        if (kb.rightBracketKey.wasPressedThisFrame) w.windStrength = Mathf.Min(SeaWeather.MaxStrength, Mathf.Round(w.windStrength) + 1f);
        if (kb.leftBracketKey.wasPressedThisFrame) w.windStrength = Mathf.Max(0f, Mathf.Round(w.windStrength) - 1f);
        if (byHand && theSky.Here) theSky.InScene.driveSea = false;
        if (kb.backslashKey.wasPressedThisFrame && theSky.Here) theSky.InScene.driveSea = true;
        if (theSky.Here)
        {
            if (kb.digit9Key.wasPressedThisFrame) theSky.ShiftHour(-0.5f);
            if (kb.digit0Key.wasPressedThisFrame) theSky.ShiftHour(0.5f);
        }
        float turn = (kb.periodKey.isPressed ? 1f : 0f) - (kb.commaKey.isPressed ? 1f : 0f);
        if (turn != 0f)
        {
            float a = Mathf.Atan2(w.windToward.y, w.windToward.x) - turn * 30f * Mathf.Deg2Rad * GameClock.Step;
            w.windToward = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (theSky.Here) theSky.InScene.driveSea = false;
        }
        sea.InScene.weather = w;
    }

    void Reset(int i)
    {
        var b = boats[i];
        b.Body.linearVelocity = Vector3.zero;
        b.Body.angularVelocity = Vector3.zero;
        b.Body.position = startAt[i];
        b.Body.rotation = startTurn[i];
        b.transform.SetPositionAndRotation(startAt[i], startTurn[i]);
        b.Bilge.Empty();
        if (b.Rig.NeedsAMast) b.Rig.StepMast();
    }
}
