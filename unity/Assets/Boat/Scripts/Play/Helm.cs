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
// keys are off; F1 switches between the two. Tab, Backspace and the weather keys work in both.
public class Helm : MonoBehaviour
{
    public Boat[] boats;
    public int current;
    [Tooltip("The player aboard with two hands; when on, the helm keys are off.")]
    public Sailor sailor;
    public BoatCamera overview;
    public bool aboard = true;
    [Tooltip("The forgiving setting: the crew trims the sail for you (docs/IDEAS.md: sailing from forgiving to realistic).")]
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

    /// <summary>Aboard with two hands, or the helm keys and the camera that follows the boat.</summary>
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
        var kb = Keyboard.current;
        var pad = Gamepad.current;
        var boat = Boat;
        if (boat == null) return;

        if (kb != null && kb.tabKey.wasPressedThisFrame || pad != null && pad.buttonNorth.wasPressedThisFrame)
        {
            boat.row = boat.throttle = boat.steer = 0f;
            boat.bailing = 0;
            current = (current + 1) % boats.Length;
            boat = Boat;
            if (aboard) sailor.Board(boat);
        }
        if (kb != null && kb.f1Key.wasPressedThisFrame) Aboard(!aboard);
        if (aboard)
        {
            // The hands do the work; only the test's own keys here.
            if (kb != null)
            {
                if (kb.backspaceKey.wasPressedThisFrame) Reset(current);
                Weather(kb);
            }
            return;
        }

        // (A boat on autopilot, a probe's or a test's, is left to it.)
        if (boat.TryGetComponent(out Autopilot pilot) && pilot.enabled) return;
        float row = 0f, steer = 0f, trim = 0f;
        bool bail = kb != null && kb.bKey.isPressed || pad != null && pad.buttonWest.isPressed;
        if (kb != null)
        {
            row += (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
            steer += (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
            trim += (kb.eKey.isPressed ? 1f : 0f) - (kb.qKey.isPressed ? 1f : 0f);
            if (kb.rKey.wasPressedThisFrame) boat.Sail.set = Mathf.Min(1f, boat.Sail.set < 0.01f ? 0.5f : 1f);
            if (kb.fKey.wasPressedThisFrame) boat.Sail.set = boat.Sail.set > 0.75f ? 0.5f : 0f;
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
            if (pad.dpad.up.wasPressedThisFrame) boat.Sail.set = Mathf.Min(1f, boat.Sail.set < 0.01f ? 0.5f : 1f);
            if (pad.dpad.down.wasPressedThisFrame) boat.Sail.set = boat.Sail.set > 0.75f ? 0.5f : 0f;
            if (pad.buttonSouth.wasPressedThisFrame) autoTrim = !autoTrim;
        }
        bool motor = boat.design.motorPush > 0f;
        boat.row = motor ? 0f : Mathf.Clamp(row, -1f, 1f);
        boat.throttle = motor ? Mathf.Clamp(row, -1f, 1f) : 0f;
        boat.steer = Mathf.Clamp(steer, -1f, 1f);
        boat.bailing = bail ? 1 : 0;

        var sail = boat.Sail;
        if (autoTrim) sail.sheet = Mathf.MoveTowards(sail.sheet, BestSheet(sail), 40f * GameClock.Step);
        else sail.sheet = Mathf.Clamp(sail.sheet + trim * 30f * GameClock.Step, sail.minBoom, sail.maxBoom);
    }

    // What a good crew would trim to: the sail about 20 degrees off the apparent wind.
    public static float BestSheet(Sail sail)
    {
        var w = sail.ApparentWind;
        if (w.sqrMagnitude < 0.01f) return sail.sheet;
        float free = Mathf.Abs(Mathf.Atan2(w.x, -w.z) * Mathf.Rad2Deg);
        return Mathf.Clamp(free - 20f, sail.minBoom, sail.maxBoom);
    }

    void Weather(Keyboard kb)
    {
        var sea = Sea.Instance;
        if (sea == null) return;
        var w = sea.weather;
        bool byHand = kb.rightBracketKey.wasPressedThisFrame || kb.leftBracketKey.wasPressedThisFrame;
        if (kb.rightBracketKey.wasPressedThisFrame) w.windStrength = Mathf.Min(SeaWeather.MaxStrength, Mathf.Round(w.windStrength) + 1f);
        if (kb.leftBracketKey.wasPressedThisFrame) w.windStrength = Mathf.Max(0f, Mathf.Round(w.windStrength) - 1f);
        // The wind keys take the wind from the weather; backslash gives it back.
        if (byHand && Sky.Instance != null) Sky.Instance.driveSea = false;
        if (kb.backslashKey.wasPressedThisFrame && Sky.Instance != null) Sky.Instance.driveSea = true;
        bool shift = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
        if (kb.f5Key.wasPressedThisFrame && !shift) GameClock.Faster();
        if (kb.f5Key.wasPressedThisFrame && shift && GameClock.SourceKind != GameClock.Kind.Host) GameClock.Quicker();
        if (kb.f4Key.wasPressedThisFrame)
        {
            GameClock.Speed = 1f;
            if (GameClock.SourceKind != GameClock.Kind.Host) GameClock.SetMultiplier(1f);
        }
        // The time of day: 9 earlier, 0 later, half an hour a press (the test's own keys).
        if (Sky.Instance != null)
        {
            if (kb.digit9Key.wasPressedThisFrame) Sky.Instance.ShiftHour(-0.5f);
            if (kb.digit0Key.wasPressedThisFrame) Sky.Instance.ShiftHour(0.5f);
        }
        float turn = (kb.periodKey.isPressed ? 1f : 0f) - (kb.commaKey.isPressed ? 1f : 0f);
        if (turn != 0f)
        {
            float a = Mathf.Atan2(w.windToward.y, w.windToward.x) - turn * 30f * Mathf.Deg2Rad * GameClock.Step;
            w.windToward = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (Sky.Instance != null) Sky.Instance.driveSea = false; // the weather turns it too: by hand now
        }
        sea.weather = w;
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
        if (b.MastBroken) b.StepMast();
    }
}
