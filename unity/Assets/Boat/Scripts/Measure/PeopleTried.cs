using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// A crowd judged on the card from one place (#607, tools/people-draws/pc.mjs): -people-try <folder>@<where>:<x,y,z>:<the way it looks, x,y,z>, the eye's place counted from what stands there (town: the kept town of -town; castle: the middle of the castle town's isle; city: the great city of -city; world: the world's own). Once it stands and has settled the player is held there, the frame's time is written down for Seconds with Unity's own counts, then what it draws by kind and a picture; then it leaves the game.
public sealed class PeopleTried : MonoBehaviour
{
    public const string Flag = "-people-try";
    public const float Settles = 40f, Seconds = 15f, EyeHigh = 1.62f, WaitsMost = 240f;

    string folder, where;
    Vector3 eye, way;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!(SwitchValue.After(Flag) is { } told) || told.LastIndexOf('@') is not (> 0 and var cut) || told.Substring(cut + 1).Split(':') is not { Length: 3 } asked) return;
        var one = new GameObject("People tried").AddComponent<PeopleTried>();
        DontDestroyOnLoad(one.gameObject);
        (one.folder, one.where, one.eye, one.way) = (told.Substring(0, cut), asked[0], Read(asked[1]), Read(asked[2]));
    }

    static Vector3 Read(string three)
    {
        var n = three.Split(',').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray();
        return new Vector3(n[0], n[1], n[2]);
    }

    Vector3? Stands()
    {
        switch (where)
        {
            case "town": return TownInWorld.Instance is { Laid: true, Arriving: false } town ? town.Corner + eye : null;
            case "castle": return CastleHanded.Current?.Of(SkyInScene.Handed.Here ? SkyInScene.Handed.Seed : 1) is { } isle ? new Vector3(isle.centre.x, 0f, isle.centre.y) + eye : null;
            case "city": return CityScene.Instance is { Plan: not null } city ? city.World(eye) : null;
            default: return eye;
        }
    }

    void Hold(Vector3 at)
    {
        if (Sailor.Mine is { } me)
        {
            me.Strand(at - Vector3.up * EyeHigh, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
            me.TestLook(() => me.view.transform.position + way.normalized * 20f);
        }
        else if (Camera.main is { } cam) cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(way));
    }

    IEnumerator Start()
    {
        Directory.CreateDirectory(folder);
        string said = Path.Combine(folder, "said.txt");
        float began = GameClock.RealSeconds;
        while (Stands() == null && GameClock.RealSeconds - began < WaitsMost) yield return null;
        if (Stands() is not { } at)
        {
            File.WriteAllText(said, "nothing stands there: " + where + "\n");
            Application.Quit();
            yield break;
        }
        for (float until = GameClock.RealSeconds + Settles; GameClock.RealSeconds < until;)
        {
            Hold(at);
            yield return GameClock.WaitReal(1f);
        }
        var counts = new RenderCounts();
        var tally = new System.Collections.Generic.List<float>();
        counts.Begin();
        for (float until = GameClock.RealSeconds + Seconds; GameClock.RealSeconds < until;)
        {
            yield return null;
            tally.Add(GameClock.FrameTookSeconds * 1000f);
            counts.Frame();
        }
        tally.Sort();
        File.WriteAllText(said, string.Format(CultureInfo.InvariantCulture, "{0} frames, middle {1:0.00} ms, one in a hundred over {2:0.00} ms, the worst {3:0.00} ms\n{4}\n{5}\n", tally.Count, tally[tally.Count / 2], tally[tally.Count * 99 / 100], tally[^1], RenderCounts.Heading, counts.Said(where)));
        yield return DrawsInPlay.On(gameObject).Written(said, where);
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, "seen.png"));
        yield return GameClock.WaitReal(1f);
        Application.Quit();
    }
}
