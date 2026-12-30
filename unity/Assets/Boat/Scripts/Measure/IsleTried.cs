using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

// A scripted player on any island (-home-try <file>.isle.txt): ScriptedPlayer's lines in the island's own metres from its middle, and fair (the weather held), isle <name> <x> <z> [<east> <up> <north>] (which island, waited for from there till it stands near, and how long that took), see <name> <eye> <toward> <degrees> <hour> (a picture and the frame's time) and foot (down to walk). The same file run with a switch and without it gives pairs from the same eyes.
[DefaultExecutionOrder(32000)]
public sealed class IsleTried : ScriptedPlayer
{
    public const string Named = ".isle.txt";
    public const float WaitsFor = 150f, Settles = 7f;

    Vector3 corner, at;
    float fov;
    bool holds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (SwitchValue.After(HomeTried.AtHome) is { } file && Follows(file)) new GameObject("Isles tried").AddComponent<IsleTried>().file = file;
    }

    public static bool Follows(string file) => file.EndsWith(Named, System.StringComparison.Ordinal);

    protected override Vector3 Corner => corner;

    protected override bool Ready => Sailor.Mine != null && Islands.Instance != null;

    RaisedIsland Here
    {
        get
        {
            foreach (var r in Islands.Instance.Raised)
                if ((r.Centre - corner).sqrMagnitude < 1e4f) return r;
            return null;
        }
    }

    bool Near => Here is { Stands: true } r && Islands.Instance.ShowsNear(r.plan);

    static Vector3 Three(string[] w, int from) => new(N(w[from]), N(w[from + 1]), N(w[from + 2]));

    protected override IEnumerator Done(string line, string[] w)
    {
        var s = Sailor.Mine;
        switch (w[0])
        {
            case "fair":
                CityAbove.HoldFair(SkyInScene.Handed.InScene);
                return Nothing();
            case "foot":
                holds = false;
                fov = 0f;
                s.TestLook(null);
                s.Fly(false);
                return Nothing();
            case "isle":
                return Isle(s, w);
            case "see":
                return See(s, w[1], Three(w, 2), Three(w, 5), N(w[8]), N(w[9]));
            default:
                return base.Done(line, w);
        }
    }

    static IEnumerator Nothing()
    {
        yield break;
    }

    void Hold(Sailor s, Vector3 eye, Vector3 toward)
    {
        at = eye;
        holds = true;
        s.Fly(true);
        s.TestLook(() => toward);
    }

    IEnumerator Isle(Sailor s, string[] w)
    {
        QualitySettings.vSyncCount = 0;
        corner = new Vector3(N(w[2]), 0f, N(w[3]));
        Hold(s, corner + (w.Length > 6 ? Three(w, 4) : new Vector3(0f, 200f, 0f)), corner);
        float began = GameClock.RealSeconds, worst = 0f;
        while (!Near && GameClock.RealSeconds - began < WaitsFor)
        {
            yield return null;
            worst = Mathf.Max(worst, GameClock.FrameTookSeconds);
        }
        Say(string.Format(CultureInfo.InvariantCulture, "ISLE {0} {1} after {2:0.0} s, the worst frame {3:0} ms", w[1], Near ? "stands near" : "does NOT stand near", GameClock.RealSeconds - began, worst * 1000f));
        yield return GameClock.WaitReal(Settles);
    }

    IEnumerator See(Sailor s, string name, Vector3 eye, Vector3 toward, float wide, float hour)
    {
        fov = wide;
        Hold(s, corner + eye, corner + toward);
        theSky.ShiftHour(Mathf.Repeat(hour - theSky.Hour, 24f));
        yield return GameClock.WaitReal(Settles);
        theSky.ShiftHour(Mathf.Repeat(hour - theSky.Hour, 24f));
        yield return GameClock.WaitReal(2f);
        yield return base.Done("fps", new[] { "fps", name, "4" });
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(file), name + ".png"));
        Say("SEEN " + name + (Near ? " near" : " far"));
        yield return GameClock.WaitReal(0.6f);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("IsleTried.LateUpdate");
        var s = Sailor.Mine;
        if (s == null) return;
        if (holds) s.Strand(at - Vector3.up * s.standHeight, s.Yaw);
        if (fov > 0f) s.view.fieldOfView = fov;
    }
}
