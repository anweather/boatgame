using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// A scripted player in any kept town (-town <place> -town-try <folder>): once the town is laid it is stood at each of the town's eight eyes in turn, turned slowly once about, the frame's time written down, a picture taken at the place's evening, and what is under its feet said, so a town that has just been turned on is judged in a minute; then it leaves the game. The longer scripted walks through the town in the caps are CapTownTried's.
public sealed class TownTried : MonoBehaviour
{
    public const string Flag = "-town-try";
    public const float Turns = 6f, EyeHigh = 1.62f;

    static string folder;
    StreamWriter said;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        var args = CommandLine.Given;
        int i = System.Array.IndexOf(args, Flag);
        if (i < 0 || i + 1 >= args.Length || TownInWorld.Asked == null) return;
        folder = args[i + 1];
        new GameObject("The town tried").AddComponent<TownTried>();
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
        while (TownInWorld.Instance == null || !TownInWorld.Instance.Laid || TownInWorld.Instance.Arriving) yield return null;
        yield return GameClock.WaitReal(2f);
        var town = TownInWorld.Instance;
        var eyes = town.Begins.eyes;
        for (int i = 0; i < eyes.Length; i++) yield return Eye(i, town.Corner + eyes[i] - Vector3.up * EyeHigh);
        said.Close();
        yield return GameClock.WaitReal(0.5f);
        Application.Quit();
    }

    IEnumerator Eye(int number, Vector3 foot)
    {
        var s = Sailor.Mine;
        s.Strand(foot + Vector3.up * 0.05f, 0f);
        yield return GameClock.WaitReal(1.5f);
        var took = new List<float>();
        float from = GameClock.RealFrameTime;
        while (GameClock.RealFrameTime - from < Turns)
        {
            float yaw = (GameClock.RealFrameTime - from) / Turns * 2f * Mathf.PI;
            var way = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)) * 20f;
            s.TestLook(() => s.view.transform.position + way);
            yield return null;
            took.Add(GameClock.FrameTookSeconds * 1000f);
        }
        s.TestLook(null);
        took.Sort();
        float sum = 0f;
        foreach (float t in took) sum += t;
        var at = s.transform.position;
        Say(string.Format(CultureInfo.InvariantCulture, "eye {0}: {1:0} frames a second, middle {2:0.0} ms, one in a hundred over {3:0.0} ms, the worst {4:0.0} ms; stood {5:0.00} m from where it was set down{6}", number + 1, took.Count * 1000f / sum, took[took.Count / 2], took[took.Count * 99 / 100], took[^1], (at - foot).magnitude, s.InAir ? ", in the air" : s.Swimming ? ", swimming" : ""));
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "eye-" + (number + 1) + ".png"));
        yield return GameClock.WaitReal(0.4f);
    }
}
