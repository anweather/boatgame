// The guards' watch in a build (T44, tools/guards/moored.mjs): with -guard-watch <file> the game writes, every frame, where it draws each boat lying at the village's dock with nobody aboard (within 60 m of the dock's head), against the dock's head, so a flicker between two places shows as a jump in its line; nothing is made without the argument.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public class GuardWatch : MonoBehaviour
{
    public const float Near = 60f;

    string file;
    readonly StringBuilder rows = new();
    readonly List<Boat> boats = new();
    float flushAt, lookAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Arm()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-guard-watch");
        if (i < 0 || i + 1 >= args.Length) return;
        var go = new GameObject("Guard watch");
        DontDestroyOnLoad(go);
        go.AddComponent<GuardWatch>().file = args[i + 1];
        File.WriteAllText(args[i + 1], "frame,clock,raft,x,y,z,yaw,owned,crew\n");
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("GuardWatch.LateUpdate");
        var village = Village.Instance;
        if (village == null) return;
        if (GameClock.Time >= lookAt)
        {
            lookAt = GameClock.Time + 2f;
            boats.Clear();
            boats.AddRange(FindObjectsByType<Boat>(FindObjectsSortMode.InstanceID));
        }
        var inv = CultureInfo.InvariantCulture;
        var head = village.DockHead;
        for (int i = 0; i < boats.Count; i++)
        {
            var b = boats[i];
            if (b == null || b.Stowed || b.Crew.Count > 0) continue;
            var look = b.transform.Find("Look");
            var drawn = look != null ? look : b.transform;
            var p = drawn.position - head;
            if (new Vector2(p.x, p.z).magnitude > Near) continue;
            rows.AppendLine(string.Format(inv, "{0},{1:0.000},{2},{3:0.0000},{4:0.0000},{5:0.0000},{6:0.00},{7},{8}",
                GameClock.Frame, GameClock.Now, b.GetInstanceID(), p.x, p.y, p.z, drawn.eulerAngles.y, 0, 0));
        }
        if (GameClock.Time < flushAt) return;
        flushAt = GameClock.Time + 1f;
        File.AppendAllText(file, rows.ToString());
        rows.Clear();
    }

    void OnApplicationQuit()
    {
        if (rows.Length > 0) File.AppendAllText(file, rows.ToString());
    }
}
