using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The menu's Settings page, its rows: sound, voices, the mouse and the stick, the screen, detail, the picture's size, edge smoothing, the view and the words people say (PauseMenu).
public partial class PauseMenu
{
    sealed class Row
    {
        public string key, name;
        public System.Func<float, string> value;
        public System.Func<string> about;
        public System.Func<float> get;
        public System.Action<float> set;
        public float min, max, step;
        public bool toggle;
    }
    readonly List<Row> rows = new();
    Resolution[] sizes;

    int SizeIndex()
    {
        if (sizes == null || sizes.Length == 0) return 0;
        int w = Settings.Width > 0 ? Settings.Width : Display.main.systemWidth, h = Settings.Height > 0 ? Settings.Height : Display.main.systemHeight;
        int best = 0;
        for (int i = 0; i < sizes.Length; i++)
            if (Mathf.Abs(sizes[i].width - w) + Mathf.Abs(sizes[i].height - h) < Mathf.Abs(sizes[best].width - w) + Mathf.Abs(sizes[best].height - h)) best = i;
        return best;
    }

    void SetSize(float index)
    {
        if (sizes == null || sizes.Length == 0) return;
        var r = sizes[Mathf.Clamp(Mathf.RoundToInt(index), 0, sizes.Length - 1)];
        Settings.Width = r.width;
        Settings.Height = r.height;
    }

    void MakeRows()
    {
        if (rows.Count > 0) return;
        var seen = new List<Resolution>();
        foreach (var r in Screen.resolutions)
            if (!seen.Exists(o => o.width == r.width && o.height == r.height)) seen.Add(r);
        sizes = seen.ToArray();
        rows.Add(new Row { key = "Sound", name = "Sound", value = MenuWords.Percent, get = () => Settings.Sound, set = v => Settings.Sound = v, min = 0f, max = 1f, step = 0.1f });
        rows.Add(new Row { key = "Voices", name = "Friends' voices", value = MenuWords.Percent, get = () => Settings.Voices, set = v => Settings.Voices = v, min = 0f, max = 1f, step = 0.1f });
        rows.Add(new Row { key = "Mouse", name = "Mouse speed", value = MenuWords.Times, get = () => Settings.Mouse, set = v => Settings.Mouse = v, min = 0.25f, max = 3f, step = 0.25f });
        rows.Add(new Row { key = "Pad", name = "Stick speed", value = MenuWords.Times, get = () => Settings.Pad, set = v => Settings.Pad = v, min = 0.25f, max = 3f, step = 0.25f });
        rows.Add(new Row { key = "Invert", name = "Invert looking up and down", get = () => Settings.InvertY ? 1f : 0f, set = v => Settings.InvertY = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
        rows.Add(new Row { key = "Full screen", name = "Full screen", get = () => Settings.FullScreen ? 1f : 0f, set = v => Settings.FullScreen = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
        rows.Add(new Row { key = "Size", name = "Screen size", value = SizeShown, get = () => SizeIndex(), set = SetSize, min = 0f, max = Mathf.Max(0, sizes.Length - 1), step = 1f });
        rows.Add(new Row { key = "Detail", name = "Detail", value = MenuWords.Detail, get = () => Settings.Detail, set = v => { Settings.Detail = Mathf.RoundToInt(v); Settings.CloudsSlowThisSession = false; Settings.PictureRung = Settings.RungThisSession = PictureRungs.Unknown; PictureAimed.Now.size = PictureSizes.Whole; }, min = 0f, max = 2f, step = 1f });
        rows.Add(new Row { key = "Picture size", name = "Picture size", value = v => MenuWords.PictureSize(PictureSizes.AtMenuPlace(Mathf.RoundToInt(v))), get = () => PictureSizes.MenuPlace(Settings.PictureSize), set = v => Settings.PictureSize = PictureSizes.AtMenuPlace(Mathf.RoundToInt(v)), min = 0f, max = PictureSizes.Steps.Length, step = 1f });
        rows.Add(new Row { key = "Pictures", name = "Pictures a second", value = v => MenuWords.PicturesASecond(PicturePace.AtMenuPlace(Mathf.RoundToInt(v))), about = () => MenuWords.PicturesAbout(Settings.Pictures), get = () => PicturePace.MenuPlace(Settings.Pictures), set = v => Settings.Pictures = PicturePace.AtMenuPlace(Mathf.RoundToInt(v)), min = 0f, max = PicturePace.LastMenuPlace, step = 1f });
        rows.Add(new Row { key = "Smoothing", name = "Edge smoothing", value = v => MenuWords.Edges(EdgeSmoothing.AtMenuPlace(Mathf.RoundToInt(v)), SettingsApplied.PictureNow.filter), about = () => MenuWords.EdgesAbout(Settings.Smoothing, SettingsApplied.PictureNow.filter), get = () => EdgeSmoothing.MenuPlace(Settings.Smoothing), set = v => Settings.Smoothing = EdgeSmoothing.AtMenuPlace(Mathf.RoundToInt(v)), min = 0f, max = EdgeSmoothing.LastMenuPlace, step = 1f });
        rows.Add(new Row { key = "View", name = "Field of view", value = MenuWords.Degrees, get = () => Settings.Fov, set = v => Settings.Fov = Mathf.Round(v), min = 60f, max = 100f, step = 5f });
        rows.Add(new Row { key = "Third person", name = "Third person", get = () => Settings.ThirdPerson ? 1f : 0f, set = v => Settings.ThirdPerson = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
        WordRows();
    }

    void WordRows()
    {
        rows.Add(new Row { key = "Words", name = "Size of words", value = MenuWords.WordsSize, get = () => Settings.WordsSize, set = v => Settings.WordsSize = Mathf.RoundToInt(v), min = 0f, max = 3f, step = 1f });
        rows.Add(new Row { key = "Glow", name = "Glow behind words", value = MenuWords.WordsGlow, get = () => Settings.WordsGlow, set = v => Settings.WordsGlow = Mathf.RoundToInt(v), min = 0f, max = 2f, step = 1f });
        rows.Add(new Row { key = "Words under", name = "Words under the picture", get = () => Settings.WordsUnder ? 1f : 0f, set = v => Settings.WordsUnder = v > 0.5f, min = 0f, max = 1f, step = 1f, toggle = true });
    }

    string SizeShown(float index)
    {
        if (sizes == null || sizes.Length == 0) return "";
        var r = sizes[Mathf.Clamp(Mathf.RoundToInt(index), 0, sizes.Length - 1)];
        return MenuWords.ScreenSize(r.width, r.height);
    }

    public void SetRow(string name, float value)
    {
        MakeRows();
        var row = rows.Find(r => r.key == name || r.name == name);
        if (row == null) return;
        row.set(Mathf.Clamp(value, row.min, row.max));
        Settings.Save();
        SettingsApplied.Apply();
    }

    void Nudge(Row row, int dir)
    {
        float v = row.toggle ? (row.get() > 0.5f ? 0f : 1f) : row.get() + dir * row.step;
        SetRow(row.key, v);
    }
}
