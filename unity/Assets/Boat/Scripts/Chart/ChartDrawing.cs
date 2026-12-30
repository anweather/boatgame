using System.Collections.Generic;
using UnityEngine;

// The chart drawn (H10, H12), in ink on a wide (4 by 3) bark cloth, a layer over the one before: the cloth and the sea sailed over (ChartCloth), each island as it was charted (ChartIslands), the world's icy edges (ChartRim), each boat's way (ChartLines), the settlements and the names learned (ChartLettering), the marks handed in to be drawn on it in red (ChartAsked), then the border, the wind rose and the knotted cord (ChartRim), all on one ChartCanvas. Rows run from the top (north) down; Unity's texture rows run up.
public sealed class ChartPicture
{
    public int width, height;
    public byte[] rgb;
    public float metresAPixel, spanWidth, centreX, centreY;
    public int cordKnots;
    public float cordMetres, knotMetres, cordPixels, leastIslandPixels;
}

public static class ChartDrawing
{
    public static ChartPicture Draw(Chart chart, string arrowOf = null, bool afoot = false, ChartMark mark = null, ChartRoom room = null, IReadOnlyList<AskedMark> asked = null)
    {
        room ??= new ChartRoom();
        var s = chart.settings;
        var look = s.look;
        chart.span.yardstick = chart.Yardstick;
        chart.span.Drawn(s, out float spanW, out float cx, out float cy);
        int w = look.width, h = Mathf.RoundToInt(w / s.aspect);
        float mpp = spanW / w;
        float x0 = cx - spanW * 0.5f, y1 = cy + h * mpp * 0.5f;
        var cv = new ChartCanvas { w = w, h = h, c = ChartRoom.Sized(ref room.pixels, w * h * 3), look = look, room = room };
        float WX(float px) => x0 + (px + 0.5f) * mpp;
        float WY(float py) => y1 - (py + 0.5f) * mpp;
        float PX(float x) => (chart.span.joined ? World.Near(x, cx) - x0 : x - x0) / mpp - 0.5f;
        float PY(float y) => (y1 - y) / mpp - 0.5f;

        ChartCloth.Cloth(cv);
        var known = ChartCloth.SeaKnown(chart, cv, mpp, WX, WY);
        ChartCloth.Sea(cv, known);
        var drawnBoxes = new List<SheetBox>();
        var grown = ChartIslands.Growth(chart, mpp, w);
        ChartIslands.Islands(chart, cv, mpp, PX, PY, drawnBoxes, grown);
        ChartRim.Edges(chart, cv, PY);
        ChartLines.Tracks(chart, cv, mpp, PX, PY, drawnBoxes, arrowOf != null ? chart.TrackOf(arrowOf, afoot) : null, mark);
        if (mark != null && mark.found != 0L) ChartLostMarks.KnownAgain(chart, cv, mpp, PX, PY, grown, mark.found);
        ChartLettering.Places(chart, cv, PX, PY, drawnBoxes);
        ChartFarSigns.Draw(chart, cv, PX, PY);
        ChartLeads.Draw(chart.leads, cv, mpp, PX, PY);
        ChartLettering.Names(chart, cv, mpp, PX, PY, grown);
        if (asked != null) ChartAsked.Draw(chart, cv, mpp, PX, PY, grown, asked);
        ChartRim.Border(cv);
        ChartRim.Rose(cv);
        var picture = new ChartPicture { width = w, height = h, metresAPixel = mpp, spanWidth = spanW, centreX = cx, centreY = cy, leastIslandPixels = look.leastIslandShare * w };
        ChartRim.Cord(chart, cv, mpp, picture);
        if (chart.span.joined) ChartRim.Joins(cv);
        picture.rgb = ChartRoom.Sized(ref room.rgb, w * h * 3);
        for (int k = 0; k < picture.rgb.Length; k++) picture.rgb[k] = (byte)Mathf.Clamp(Mathf.RoundToInt(cv.c[k] * 255f), 0, 255);
        return picture;
    }

    internal static float Noise(float x, float y) => IslandPlan.Noise(new Vector2(x, y));

    internal static float Grain(int x, int y) => Seeded.Grain(97, x, y);
}
