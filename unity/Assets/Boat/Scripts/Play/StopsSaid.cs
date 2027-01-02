using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Each stop of the game over a tenth of a second written in the log as it happens, with what was new in it (StopLines): the shaders and keywords on what the eye saw for the first time, and in a development build what Unity handed to the driver, with its milliseconds. An ordinary frame costs nothing here: LongestFrameSaid asks only after a stop, and the looking is done in the frame after one.
public sealed class StopsSaid : System.IDisposable
{
    readonly StopLines lines = new();
    readonly HashSet<int> known = new();
    readonly List<Material> worn = new();
    readonly List<HeardForm> heard = new();
    readonly FormsHeard forms = new();

    public StopsSaid() => lines.New(Drawn());

    public void Dispose() => forms.Dispose();

    public void Say(double ms, float now, PictureHeld.Counts held)
    {
        if (!lines.Tells) return;
        var fresh = lines.Looks(now) ? lines.New(Drawn()) : null;
        forms.Take(heard);
        Debug.Log(lines.Told(ms, now, Place(), FramePhases.Now.Said + FramePhases.Now.Marked, fresh) + PictureHeld.Said(held) + Handed());
        heard.Clear();
    }

    string Handed()
    {
        if (heard.Count == 0) return "";
        FormsHeard.DearestFirst(heard);
        double all = 0.0;
        foreach (var h in heard) all += FormsHeard.Ms(h);
        var few = heard.GetRange(0, Mathf.Min(heard.Count, StopLines.MostNamed)).ConvertAll(h => $"{h.took} ms {h.form.name} ({h.stage})");
        return string.Format(CultureInfo.InvariantCulture, "; {0} handed to the driver since the stop before, {1:0} ms: {2}", heard.Count, all, string.Join("; ", few));
    }

    static string Place()
    {
        var eye = Camera.main;
        if (eye == null) return "nowhere";
        var at = eye.transform.position;
        return string.Format(CultureInfo.InvariantCulture, "at ({0:0}, {1:0}, {2:0}) at hour {3:0.0}", at.x, at.y, at.z, SkyInScene.Handed.Hour);
    }

    List<string> Drawn()
    {
        var drawn = new List<string>();
        foreach (var on in Shader.enabledGlobalKeywords) drawn.Add("everywhere " + on.name);
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (!r.isVisible) continue;
            r.GetSharedMaterials(worn);
            foreach (var m in worn)
            {
                if (m == null || !known.Add(m.GetInstanceID())) continue;
                drawn.Add(m.shader.name + " " + string.Join(" ", m.shaderKeywords));
            }
        }
        return drawn;
    }
}
