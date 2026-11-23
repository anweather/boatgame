// The debug panel's rows and the screen's few marks, registered by the module that owns each (R03, D22), so HelmHud draws what is registered and names no module's things: lines of the readout in the order of their places; blocks under it (the skip points, the pace) each with its height; whether the panel can be drawn at all and what covers the screen; marks drawn with the hands' ring (the raft's empty places); and the parts of a playtest note's line (F10). A module adds a row with a static Register run at load (RuntimeInitializeOnLoadMethod).
using System;
using System.Collections.Generic;
using UnityEngine;

public static class PanelRows
{
    public readonly struct Block
    {
        public readonly Func<Helm, bool> shown;
        public readonly Func<Helm, float> height;
        public readonly Action<Helm, Rect> draw;

        public Block(Func<Helm, bool> shown, Func<Helm, float> height, Action<Helm, Rect> draw)
        {
            this.shown = shown;
            this.height = height;
            this.draw = draw;
        }
    }

    static readonly SortedDictionary<int, Func<Helm, string>> lines = new();
    static readonly SortedDictionary<int, Block> blocks = new();
    static readonly SortedDictionary<int, Func<Helm, bool>> ready = new(), covers = new();
    static readonly SortedDictionary<int, Action<Sailor, Camera, float>> marks = new();
    static readonly SortedDictionary<int, Action<Helm>> overlays = new();
    static readonly SortedDictionary<int, Func<string>> noteParts = new();

    public static GUIStyle Style;
    static Texture2D ring;

    public static Texture2D RingTexture => ring != null ? ring : ring = Round(64, 0.74f, 0.92f);

    public static readonly float[] DayMinutes = { 5f, 10f, 20f, 30f, 48f, 60f, 90f, 120f, 240f }, WeatherPaces = { 0.25f, 0.5f, 1f, 2f, 4f, 8f };

    public static float Along(float[] steps, float now, int by)
    {
        int i = 0;
        for (int k = 0; k < steps.Length; k++) if (Mathf.Abs(steps[k] - now) < Mathf.Abs(steps[i] - now)) i = k;
        if (steps[i] == now || (by > 0) == (steps[i] < now)) i += by;
        return steps[Mathf.Clamp(i, 0, steps.Length - 1)];
    }

    public static Texture2D Round(int n, float inner, float outer)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[n * n];
        float soft = 3f / n;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float r = new Vector2(x + 0.5f - n * 0.5f, y + 0.5f - n * 0.5f).magnitude / (n * 0.5f);
                float a = Mathf.Clamp01((outer - r) / soft) * (inner < 0f ? 1f : Mathf.Clamp01((r - inner) / soft));
                px[y * n + x] = new Color(1f, 1f, 1f, a);
            }
        t.SetPixels32(px);
        t.Apply(false, true);
        return t;
    }

    public static void Ring(Vector2 at, float size, float alpha)
    {
        float under = size * 1.15f;
        GUI.color = new Color(0f, 0f, 0f, 0.3f * alpha);
        GUI.DrawTexture(new Rect(at.x - under * 0.5f, at.y - under * 0.5f, under, under), RingTexture);
        GUI.color = new Color(1f, 0.94f, 0.78f, alpha);
        GUI.DrawTexture(new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size), RingTexture);
    }

    public static void Line(int place, Func<Helm, string> text) => lines[place] = text;

    public static void Under(int place, Block block) => blocks[place] = block;

    public static void Needs(int place, Func<Helm, bool> drawn) => ready[place] = drawn;

    public static void Covers(int place, Func<Helm, bool> covered) => covers[place] = covered;

    public static void Mark(int place, Action<Sailor, Camera, float> draw) => marks[place] = draw;

    public static void Overlay(int place, Action<Helm> draw) => overlays[place] = draw;

    public static void NotePart(int place, Func<string> part) => noteParts[place] = part;

    public static bool Ready(Helm helm)
    {
        foreach (var r in ready.Values) if (!r(helm)) return false;
        return true;
    }

    public static bool Covered(Helm helm)
    {
        foreach (var c in covers.Values) if (c(helm)) return true;
        return false;
    }

    public static string Text(Helm helm)
    {
        var text = new System.Text.StringBuilder();
        foreach (var line in lines.Values) text.Append(line(helm));
        return text.ToString();
    }

    public static void DrawBlocks(Helm helm, float x, float y, float wide)
    {
        foreach (var b in blocks.Values)
        {
            if (!b.shown(helm)) continue;
            float h = b.height(helm);
            b.draw(helm, new Rect(x, y, wide, h));
            y += h + 4f;
        }
    }

    public static void DrawMarks(Sailor s, Camera cam, float dt)
    {
        foreach (var m in marks.Values) m(s, cam, dt);
    }

    public static void DrawOverlays(Helm helm)
    {
        foreach (var o in overlays.Values) o(helm);
    }

    public static string Note(int place) => noteParts.TryGetValue(place, out var part) ? part() : "";
}
