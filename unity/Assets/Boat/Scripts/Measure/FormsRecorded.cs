using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

// The recording of the shaders' forms the game draws with (-record-forms <folder>, tools/measure/play/forms.mjs): in a development build, from before the scene to the end, a file a chapter (FormChapters) of the forms and their pipeline states as Unity traces them, and beside each a list in plain names. With the bench it goes through the chapters' views, those named after the folder or all; without it whatever is played is one chapter, the one named. The weather's chapter and the cities' are made larger by the weather's words over them and the chapters before (FormsCrossed). What Unity says it gave the driver and did not trace (on Metal the passes of depth alone, UUM-145635) is named in the list as heard; where there are no states to trace (Direct3D 11) it is put in the file by its name. With -forms-tour and a first place's name it is the tour's (FormsTour): a chapter a place, begun by its name, and where there are no states to trace a FormList and nothing else, with what each form took the driver. A file is read back before it is listed, for listing a collection that has just traced has crashed Unity (IN-87175).
public sealed class FormsRecorded : MonoBehaviour
{
    public const string Flag = "-record-forms";

    static string Chapters
    {
        get
        {
            int at = System.Array.IndexOf(CommandLine.Given, Flag) + 2;
            return at < CommandLine.Given.Length && !CommandLine.Given[at].StartsWith("-") ? CommandLine.Given[at] : null;
        }
    }

    public const string Tour = "-forms-tour";

    readonly List<HeardForm> heard = new();
    readonly FormsHere here = new();
    GraphicsStateCollection tracing;
    string place;
    int places;
    FormsHeard said;
    string folder;
    int chapter;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        if (!(SwitchValue.After(Flag) is { } asked)) return;
        if (!FormsHeard.Can)
        {
            Debug.Log("FORMS not recorded: Unity traces and says them in a development build alone (node tools/make/build.mjs --development)");
            return;
        }
        var go = new GameObject("The forms recorded");
        DontDestroyOnLoad(go);
        if (SwitchValue.After(Tour) is { } first)
        {
            go.AddComponent<FormsRecorded>().Tours(asked, first);
        }
        else go.AddComponent<FormsRecorded>().From(asked, CommandLine.Has("-bench") ? FormChapters.Of(FormChapters.Views(Chapters)[0]) : FormChapters.Named(Chapters));
    }

    void From(string asked, int first)
    {
        folder = asked;
        chapter = first;
        Directory.CreateDirectory(folder);
        said = new FormsHeard();
        Trace();
        Application.quitting += End;
    }

    void OnDestroy() => Application.quitting -= End;

    void Tours(string asked, string first)
    {
        folder = asked;
        place = first;
        Directory.CreateDirectory(folder);
        said = new FormsHeard();
        Application.quitting += End;
        Debug.Log($"FORMS tour, from {first}");
    }

    public static void At(string place)
    {
        var tour = Object.FindFirstObjectByType<FormsRecorded>();
        if (tour == null || tour.place == null || tour.folder == null || tour.place == place) return;
        tour.Listed();
        tour.place = place;
    }

    void Listed()
    {
        heard.Clear();
        said.Take(heard);
        var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        var list = new FormList($"{++places:00}-{place}") { kind = WarmAhead.Kind, card = SystemInfo.graphicsDeviceName + ", " + SystemInfo.graphicsDeviceVersion, game = Application.version + " " + Application.buildGUID, placed = Camera.main != null, world = Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed, x = eye.x, z = eye.z };
        int strange = 0;
        double all = 0.0;
        foreach (var f in ListedForm.Of(heard, FormsHeard.Ms))
        {
            all += f.ms;
            if (here.Has(f.form)) list.forms.Add(f);
            else strange++;
        }
        File.WriteAllText(Path.Combine(folder, list.name + ".forms.txt"), list.Text());
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "FORMS {0}: {1} forms not drawn before, {2:0} ms of the driver's, {3} not to be asked for by name", list.name, list.forms.Count, all, strange));
    }

    void Trace()
    {
        tracing = new GraphicsStateCollection();
        bool traces = tracing.BeginTrace();
        Debug.Log($"FORMS {FormChapters.FileOf(chapter)}: {(traces ? "tracing" : "NOT traced, by what Unity says alone")}, {(WarmAhead.InStates ? "with" : "without")} pipeline states");
    }

    public void Turn(string view)
    {
        int next = FormChapters.Of(view);
        if (place != null && next >= 0) At(FormChapters.All[next].name);
        if (folder == null || place != null || next == chapter || next < 0) return;
        Close();
        chapter = next;
        Trace();
    }

    public void End()
    {
        if (folder == null) return;
        if (place != null) Listed();
        else Close();
        folder = null;
        said.Dispose();
        Debug.Log("FORMS recorded");
    }

    void Close()
    {
        if (tracing.isTracing) tracing.EndTrace();
        string file = Path.Combine(folder, FormChapters.FileOf(chapter) + ".graphicsstate");
        bool saved = tracing.SaveToFile(file);
        var kept = new GraphicsStateCollection();
        if (saved) saved = kept.LoadFromFile(file);
        var held = saved ? FormsHeard.Held(kept) : new List<ShaderForm>();
        heard.Clear();
        said.Take(heard);
        var missing = HeardForm.NotIn(held, heard);
        int put = 0;
        if (saved && !WarmAhead.InStates)
        {
            for (int i = missing.Count - 1; i >= 0; i--)
            {
                if (!here.Add(kept, missing[i].form)) continue;
                held.Add(missing[i].form);
                missing.RemoveAt(i);
                put++;
            }
            if (put > 0) saved = kept.SaveToFile(file);
        }
        if (saved && chapter >= 0 && FormChapters.All[chapter].name is FormChapters.Weather or FormChapters.Cities) saved = Crosses(kept, file, ref held);
        List(held, missing);
        Debug.Log($"FORMS {FormChapters.FileOf(chapter)}: {(saved ? "kept" : "NOT KEPT, the file would not save or read back")}, {held.Count} forms ({put} by their names), {kept.totalGraphicsStateCount} states, {missing.Count} heard and not kept");
    }

    bool Crosses(GraphicsStateCollection kept, string file, ref List<ShaderForm> held)
    {
        var home = new List<GraphicsStateCollection> { kept };
        for (int i = 0; i < chapter; i++)
        {
            string before = Path.Combine(folder, FormChapters.FileOf(i) + ".graphicsstate");
            var c = new GraphicsStateCollection();
            if (File.Exists(before) && c.LoadFromFile(before)) home.Add(c);
        }
        int made = FormsCrossed.Into(kept, home);
        bool saved = kept.SaveToFile(file);
        held = FormsHeard.Held(kept);
        Debug.Log($"FORMS {FormChapters.FileOf(chapter)}: {made} more by the weather's words over {home.Count - 1} chapters before it");
        return saved;
    }

    void List(List<ShaderForm> held, List<HeardForm> missing)
    {
        var lines = new List<string>();
        foreach (var f in held) lines.Add(f.name + " | kept");
        foreach (var h in missing) lines.Add(h.form.name + " | heard");
        lines.Sort(System.StringComparer.Ordinal);
        var dear = new List<HeardForm>(heard);
        FormsHeard.DearestFirst(dear);
        var text = new List<string> { $"# {WarmAhead.Kind}, {FormChapters.FileOf(chapter)}: shader | pass | keywords | kept in the file, or heard and not kept" };
        foreach (var h in dear.GetRange(0, Mathf.Min(10, dear.Count))) text.Add($"# {h.took} ms {h.form.name} ({h.stage})");
        text.AddRange(lines);
        File.WriteAllText(Path.Combine(folder, FormChapters.FileOf(chapter) + ".forms.txt"), string.Join("\n", text) + "\n");
    }

    static bool CityAt(string view, out float metres, out float hour)
    {
        metres = hour = 0f;
        var said = System.Text.RegularExpressions.Regex.Match(view, @"^city-([\d.]+)km-h([\d.]+)$");
        if (!said.Success) return false;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        metres = float.Parse(said.Groups[1].Value, inv) * 1000f;
        hour = float.Parse(said.Groups[2].Value, inv);
        return true;
    }

    public static List<BenchView> Views()
    {
        var views = new List<BenchView>();
        foreach (string name in FormChapters.Views(Chapters))
        {
            if (FormChapters.InWeather(name, out string place, out string weather, out float then))
            {
                var v = System.Array.Find(BenchViews.All, b => b.name == place);
                (v.name, v.weather, v.hour, v.ownSky) = (name, WeathersNamed.All[weather], then, false);
                views.Add(v);
                continue;
            }
            int at = System.Array.FindIndex(BenchViews.All, v => v.name == name);
            if (at >= 0) views.Add(BenchViews.All[at]);
            else if (CityAt(name, out float off, out float hour)) views.Add(BenchViews.CityView(name, off, hour));
            else if (BenchViews.NearIsleView(name, SkyInScene.Handed.Seed) is { } isle) views.Add(isle);
            else Debug.LogError($"FORMS no view is named {name}");
        }
        return views;
    }
}
