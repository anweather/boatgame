using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// A scripted player in the city under the sea (-the-deep -the-deep-try <folder>, brief 361): once it is laid the ten eyes of the builder's page (DeepEyes) are stood at in turn, each looked from for six seconds while the frame's time is written down, a picture taken of each; the numbers go to said.txt and the game shuts.
public sealed class DeepTried : MonoBehaviour
{
    public const string Flag = "-the-deep-try";
    public const float Looks = 6f, Settles = 2.5f;

    string folder;
    StreamWriter said;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!(SwitchValue.After(Flag) is { } folder) || !DeepInWorld.Asked) return;
        new GameObject("The deep tried").AddComponent<DeepTried>().folder = folder;
    }

    void Say(string words)
    {
        said.WriteLine(words);
        said.Flush();
    }

    IEnumerator Start()
    {
        Directory.CreateDirectory(folder);
        said = new StreamWriter(Path.Combine(folder, "said.txt"), false, new UTF8Encoding(false)) { NewLine = "\n" };
        while (DeepInWorld.Instance == null || !DeepInWorld.Instance.Laid) yield return null;
        DeepInWorld.Instance.Body.ride.Hangs();
        foreach (var e in DeepEyes.All) yield return Eye(e);
        said.Close();
        yield return GameClock.WaitReal(0.5f);
        Application.Quit();
    }

    IEnumerator Eye(DeepEyes.Eye e)
    {
        var s = Sailor.Mine;
        var deep = DeepInWorld.Instance;
        Vector3 eye = deep.Lies.World(e.from), look = deep.Lies.World(e.to);
        var took = new List<float>();
        float from = GameClock.RealFrameTime;
        s.TestLook(() => look);
        while (GameClock.RealFrameTime - from < Settles + Looks)
        {
            s.Strand(eye - Vector3.up * s.standHeight, s.Yaw);
            yield return null;
            if (GameClock.RealFrameTime - from > Settles) took.Add(GameClock.FrameTookSeconds * 1000f);
        }
        took.Sort();
        float sum = 0f;
        foreach (float t in took) sum += t;
        Say(string.Format(CultureInfo.InvariantCulture, "{0}: {1:0} frames a second, middle {2:0.0} ms, one in a hundred over {3:0.0} ms, the worst {4:0.0} ms", e.name, took.Count / (sum / 1000f), took[took.Count / 2], took[took.Count * 99 / 100], took[^1]));
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, e.name + ".png"));
        yield return GameClock.WaitReal(0.4f);
        s.TestLook(null);
    }
}
