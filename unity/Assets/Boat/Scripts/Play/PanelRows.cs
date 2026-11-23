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
