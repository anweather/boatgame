using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// A gamepad made by the Input System and held by a scripted player (HomeTried's pad words), so that the game is played by its own controls from the device inwards: the sticks, triggers and buttons are set a frame at a time by PadPilot's smooth hands, and the player's look, walk, flight, dive and helm do the rest.
[DefaultExecutionOrder(-200)]
public sealed class PlayedPad : MonoBehaviour
{
    readonly PadPilot pilot = new();
    readonly Dictionary<GamepadButton, float> pressed = new();
    Gamepad pad;
    Vector2 left, leftTo;
    float? lookYaw, course;
    float lookPitch, turnsMost = PadPilot.TurnsMost;
    bool lookByBoat, grips;
    PadWay way;

    string ways, folder;
    System.Action<string> says;

    public static PlayedPad Made(string file, System.Action<string> says)
    {
        var p = new GameObject("Played pad").AddComponent<PlayedPad>();
        (p.folder, p.ways, p.says) = (Path.GetDirectoryName(file), SwitchValue.After("-ways") ?? Path.GetDirectoryName(file), says);
        return p;
    }

    public IEnumerator Done(Sailor s, string[] w, Boat raft)
    {
        switch (w[1])
        {
            case "stick": leftTo = new Vector2(Number(w[2]), Number(w[3])); break;
            case "glance" or "aboard": Glance(Number(w[2]), Number(w[3]), w.Length > 4 ? Number(w[4]) : PadPilot.TurnsMost, w[1] == "aboard"); break;
            case "course": course = w[2] == "free" ? null : Number(w[2]); break;
            case "press": Press(w[2], w.Length > 3 ? Number(w[3]) : 0.12f); break;
            case "third": Settings.ThirdPerson = w[2] == "on"; break;
            case "tiller":
                LaidAt(raft, new Vector3(Number(w[2]), 0f, Number(w[3])), Number(w[4]));
                s.Board(raft);
                yield return GameClock.WaitReal(1f);
                grips = true;
                s.TestTake(Grip.Tiller, Vector2.zero);
                yield return null;
                yield return null;
                s.TestTake(null, Vector2.zero);
                yield return GameClock.WaitReal(0.3f);
                says(s.Holding[0] != null ? "holds " + s.Holding[0].Label : "holds nothing");
                break;
            case "record":
                if (SoundMeter.Instance != null) SoundMeter.Instance.Record(Path.Combine(folder, w[2] + ".wav"), Number(w[3]));
                says($"RECORD {w[2]} {w[3]}");
                break;
            case "way":
                Fly(Path.Combine(ways, w[2]));
                while (!way.Done) yield return null;
                says("flown " + w[2]);
                break;
        }
    }

    void Awake()
    {
        Application.runInBackground = true;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        pad = InputSystem.AddDevice<Gamepad>("Played pad");
    }

    void OnDestroy()
    {
        if (pad != null) InputSystem.RemoveDevice(pad);
    }

    static void LaidAt(Boat raft, Vector3 at, float heading)
    {
        var sea = SeaInScene.Handed;
        var turned = Quaternion.Euler(0f, heading, 0f);
        raft.Afloat.Stir();
        raft.Afloat.HeldBy = null;
        var floats = raft.Afloat.Floating(sea, at);
        Castaway.Instance.Place(raft, floats, raft.Afloat.Level(sea, floats, turned));
        raft.Afloat.LayOnSeaAgain();
    }

    void Glance(float yaw, float pitch, float most, bool byBoat)
    {
        (way, lookYaw, lookPitch, turnsMost, lookByBoat) = (null, yaw, pitch, most, byBoat);
        pilot.trigger = 0f;
    }

    void Press(string button, float seconds)
    {
        foreach (string one in button.Split('+')) pressed[(GamepadButton)System.Enum.Parse(typeof(GamepadButton), one)] = GameClock.RealSeconds + seconds;
    }

    void Fly(string file)
    {
        var points = new List<Vector3>();
        var speeds = new List<float>();
        foreach (string raw in File.ReadAllLines(file))
        {
            var w = raw.Split('#')[0].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (w.Length != 4) continue;
            points.Add(new Vector3(Number(w[0]), Number(w[1]), Number(w[2])));
            speeds.Add(Number(w[3]));
        }
        way = new PadWay(points, speeds);
        turnsMost = PadPilot.TurnsMost;
        leftTo = new Vector2(0f, 1f);
    }

    static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    void Update()
    {
        using var cost = Cost.Of("PlayedPad.Update");
        var s = Sailor.Mine;
        if (s == null || pad == null) return;
        float dt = GameClock.StepAtMost(0.05f);
        var eyes = s.view.transform;
        float yaw = eyes.eulerAngles.y, pitch = PadPilot.Off(0f, eyes.eulerAngles.x);
        var state = new GamepadState();
        if (way != null) Follow(s, eyes.position);
        if (lookYaw is { } to)
        {
            if (lookByBoat && s.boat != null) to += s.boat.transform.eulerAngles.y;
            state.rightStick = pilot.Look(yaw, pitch, to, lookPitch, s.padLook * Settings.Pad, turnsMost, dt);
        }
        if (grips && s.boat != null) state.leftTrigger = 1f;
        if (way != null)
        {
            float held = pilot.Trigger(s.FlightSpeed, wanted, dt);
            (state.rightTrigger, state.leftTrigger) = (Mathf.Max(held, 0f), Mathf.Max(-held, 0f));
        }
        if (course is { } heading && s.boat != null) leftTo.x = PadPilot.Steer(s.boat.transform.eulerAngles.y, heading, s.boat.Body.angularVelocity.y * Mathf.Rad2Deg);
        left = PadPilot.Eased(left, leftTo, dt);
        state.leftStick = PadPilot.Raw(left);
        foreach (var b in pressed)
            if (GameClock.RealSeconds < b.Value) state = state.WithButton(b.Key);
        InputSystem.QueueStateEvent(pad, state);
    }

    float wanted;

    void Follow(Sailor s, Vector3 eye)
    {
        var to = way.Ahead(eye, s.FlightSpeed, out wanted) - eye;
        lookByBoat = false;
        lookYaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
        lookPitch = -Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg;
    }
}
