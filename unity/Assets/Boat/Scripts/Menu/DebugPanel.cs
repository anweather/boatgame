using System.Text;
using UnityEngine;

// The debug panel in a corner (F2, HelmHud), not the game's UI: the sailing test's readout (DebugReadout), under it the tester's skips (SkipRow) and the pace's settings to step (PaceRow), or, in a crew, the host's.
public sealed class DebugPanel
{
    const float Edge = 8f, Wide = 470f, Gap = 4f, LineHigh = 23f, ButtonHigh = 20f, SkipsHigh = 49f, StormIn = 600f;
    const int RowsAlong = 3;

    readonly GUIStyle style = new(GUI.skin.label) { fontSize = 12, richText = true, wordWrap = true };

    public void Draw(string text)
    {
        float tall = style.CalcHeight(new GUIContent(text), Wide - 16f) + 12f;
        Box(new Rect(Edge, Edge, Wide, tall), text);
        var cast = Castaway.Instance;
        bool skips = cast != null && cast.CanSkip;
        float under = Edge + tall + Gap;
        DrawPace(new Rect(Edge, under + (skips ? SkipsHigh + Gap : 0f), Wide, 3f + LineHigh * (2 + KindLines())));
        if (skips) DrawSkips(new Rect(Edge, under, Wide, SkipsHigh), cast);
    }

    static void Back(Rect r)
    {
        ScreenMarks.Fill(r, ScreenMarks.Shade);
        GUI.color = Color.white;
    }

    void Box(Rect r, string text)
    {
        Back(r);
        GUI.Label(new Rect(r.x + 8, r.y + 6, r.width - 16, r.height - 12), text, style);
    }

    void DrawSkips(Rect r, Castaway cast)
    {
        Back(r);
        GUI.Label(new Rect(r.x + 6, r.y + 3, 76, ButtonHigh), "<b>" + HelmWords.SkipTo + "</b>", style);
        foreach (var skip in SkipRow.All)
        {
            var b = skip.button;
            if (skip.HasButton && skip.here(cast) && GUI.Button(new Rect(r.x + b.x, r.y + b.y, b.width, b.height), skip.OnPanel(cast))) skip.go(cast);
        }
    }

    static int Shown(WeatherKind kind)
    {
        int n = 0;
        foreach (var s in kind.Settings) if (s.shown != null) n++;
        return n;
    }

    static int KindLines()
    {
        int lines = 0;
        foreach (var kind in WeatherKinds.All) lines += (Shown(kind) + RowsAlong - 1) / RowsAlong;
        return lines;
    }

    void DrawPace(Rect r)
    {
        Back(r);
        var p = Pace.Settings;
        bool mine = GameClock.SourceKind != GameClock.Kind.Host;
        float left = r.x + 6, x = left, y = r.y + 3;
        void Draw(PaceRow row)
        {
            GUI.Label(new Rect(x, y, row.wide, ButtonHigh), row.OnPanel(p), style);
            x += row.wide;
            if (mine && GUI.Button(new Rect(x, y, 20, ButtonHigh), "-")) row.Step(-1);
            if (mine && GUI.Button(new Rect(x + 21, y, 20, ButtonHigh), "+")) row.Step(1);
            x += 46;
        }
        Draw(PaceRow.Day);
        Draw(PaceRow.Begins);
        Draw(PaceRow.Weather);
        x = left;
        y += LineHigh;
        Draw(PaceRow.WeatherFrom);
        float after = x, second = y;
        if (!mine)
        {
            GUI.Label(new Rect(left, second + LineHigh, r.width - 12, r.yMax - second - LineHigh), KindsSaid(p), style);
            GUI.Label(new Rect(after, second, 200, ButtonHigh), "(the host's)", style);
            return;
        }
        foreach (var kind in WeatherKinds.All)
        {
            int n = 0;
            foreach (var row in PaceRow.Of(kind))
            {
                if (n++ % RowsAlong == 0)
                {
                    x = left;
                    y += LineHigh;
                }
                Draw(row);
            }
        }
        DrawDeeds(after, second);
    }

    static string KindsSaid(PaceSettings p)
    {
        var all = new StringBuilder();
        foreach (var kind in WeatherKinds.All)
            foreach (var row in PaceRow.Of(kind)) all.Append(all.Length > 0 ? ", " : "").Append(row.OnPanel(p));
        return all.ToString();
    }

    static void DrawDeeds(float x, float y)
    {
        var cam = Camera.main;
        var sky = SkyInScene.Handed;
        if (cam != null && sky.Here && GUI.Button(new Rect(x, y, 104, ButtonHigh), "storm in 10 min"))
            WeatherAhead.StormIn(sky.Seed, World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z)), StormIn);
        if (GUI.Button(new Rect(x + 108, y, 58, ButtonHigh), "defaults")) Pace.Use(PaceSettings.Default);
        if (GUI.Button(new Rect(x + 170, y, 40, ButtonHigh), "keep")) Pace.Keep();
    }
}
