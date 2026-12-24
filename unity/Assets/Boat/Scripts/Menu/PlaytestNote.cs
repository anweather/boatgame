using System.Globalization;
using System.IO;
using UnityEngine;

// A playtest note (F10): a picture and a line in notes.txt of where the player is, what they are doing and holding, the wind and the waves; a small light in the corner says it was taken.
public sealed class PlaytestNote
{
    const float ShownFrom = 0.25f, ShownTo = 1.2f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Folder => Path.Combine(GameFolder.Path, "notes");

    float taken = -10f;

    public void Take()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            string name = GameClock.WallNow.ToString("yyyyMMdd-HHmmss");
            ScreenCapture.CaptureScreenshot(Path.Combine(Folder, name + ".png"));
            File.AppendAllText(Path.Combine(Folder, "notes.txt"), Line(name) + "\n");
            taken = GameClock.Time;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("No note: " + e.Message);
        }
    }

    public void Draw()
    {
        float since = GameClock.Time - taken;
        if (since <= ShownFrom || since >= ShownTo) return;
        ScreenMarks.Fill(new Rect(Screen.width - 26, 14, 12, 12), ScreenMarks.Warm(0.8f * (ShownTo - since)));
        GUI.color = Color.white;
    }

    static string Line(string name)
    {
        var s = Sailor.Mine;
        var sky = SkyInScene.Handed;
        var sea = SeaInScene.Handed.InScene;
        var cam = Camera.main;
        var at = cam != null ? cam.transform.position : Vector3.zero;
        var looks = cam != null ? cam.transform.eulerAngles : Vector3.zero;
        return string.Format(Inv, "{0} | build {1} | clock {2:0} s, hour {3:0.0}, time x{4:0} | at ({5:0.0}, {6:0.0}, {7:0.0}) looking yaw {8:0} pitch {9:0} | {10} | hands: {11} | wind {12:0.0} m/s strength {13:0.0}, waves {14:0.0} m | {15} | {16:0} fps",
            name, Application.version, GameClock.World, sky.Here ? sky.Hour : 0f, GameClock.Speed,
            at.x, at.y, at.z, looks.y, cam != null ? Mathf.DeltaAngle(0f, looks.x) : 0f,
            s == null ? "no player" : Doing(s), s == null ? "" : Holding(s),
            sea != null ? sea.weather.WindSpeed : 0f, sea != null ? sea.weather.windStrength : 0f, sea != null ? sea.Waves.SignificantHeight : 0f,
            Start(Castaway.Instance), 1f / Mathf.Max(GameClock.FrameTookSeconds, 1e-4f));
    }

    static string Doing(Sailor s)
    {
        if (s.Aboard) return "aboard the " + s.boat.design.name + (s.Sliding ? ", sliding" : "");
        if (s.HangingOn != null) return "hanging on to the " + s.HangingOn.design.name;
        if (s.Diving) return "diving";
        if (s.Swimming) return s.Under > 0.05f ? "under water " + s.Under.ToString("0.0", Inv) + " m" : "swimming";
        return s.InAir ? "in the air" : "on the ground";
    }

    static string Holding(Sailor s)
    {
        string held = string.Join(" / ", System.Array.ConvertAll(s.Holding, h => h != null ? h.Label : "empty"));
        if (s.Carrying == 1) held += ", carrying a log";
        else if (s.Carrying == 2) held += ", carrying the mast";
        if (s.Laden[0] || s.Laden[1]) held += ", flax in " + (s.Laden[0] && s.Laden[1] ? "both hands" : s.Laden[0] ? "the left hand" : "the right hand");
        return held;
    }

    static string Start(Castaway cast)
    {
        if (cast == null || !cast.Begun) return "begun aboard";
        if (cast.Storming) return "the storm";
        return cast.Done ? "raft built, " + cast.Jumps + " jumps" : "building the raft: " + cast.LogsPlaced + " logs laid";
    }
}
