// The weather's part of the debug panel (R03, PanelRows): under the skip points, the pace's rows (a day's minutes, the hour it begins, the weather's pace and where it begins, and each weather kind's settings, three a row, changed with - and +; a joiner sees the host's), a storm in 10 minutes, the defaults and keep; and the sky's and the sea's parts of a playtest note (the hour; the wind and the waves).
using System.Globalization;
using UnityEngine;

public static class PacePanel
{
    const int ShownInARow = 3;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        PanelRows.Under(200, new PanelRows.Block(_ => true, _ => 3f + 23f * (2 + KindRows()), (_, r) => PaceRows(r)));
        PanelRows.NotePart(100, () => (Sky.Instance != null ? Sky.Instance.hour : 0f).ToString("0.0", CultureInfo.InvariantCulture));
        PanelRows.NotePart(200, () =>
        {
            var sea = Sea.Instance;
            return string.Format(CultureInfo.InvariantCulture, "wind {0:0.0} m/s strength {1:0.0}, waves {2:0.0} m", sea != null ? sea.weather.WindSpeed : 0f, sea != null ? sea.weather.windStrength : 0f, sea != null ? sea.Waves.SignificantHeight : 0f);
        });
    }

    static int Shown(WeatherKind kind)
    {
        int n = 0;
        foreach (var s in kind.Settings) if (s.shown != null) n++;
        return n;
    }

    static int KindRows()
    {
        int rows = 0;
        foreach (var kind in WeatherKinds.All) rows += (Shown(kind) + ShownInARow - 1) / ShownInARow;
        return rows;
    }

    static void PaceRows(Rect r)
    {
        var style = PanelRows.Style;
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
        var p = Pace.Settings;
        bool mine = GameClock.SourceKind != GameClock.Kind.Host;
        float x = r.x + 6, y = r.y + 3;
        void Pair(string label, float width, System.Func<PaceSettings, PaceSettings> down, System.Func<PaceSettings, PaceSettings> up)
        {
            GUI.Label(new Rect(x, y, width, 20), label, style);
            x += width;
            if (mine && GUI.Button(new Rect(x, y, 20, 20), "-")) Pace.Change(down(Pace.Settings));
            if (mine && GUI.Button(new Rect(x + 21, y, 20, 20), "+")) Pace.Change(up(Pace.Settings));
            x += 46;
        }
        Pair($"<b>Pace:</b> day {p.dayMinutes:0.##} min", 128, q => { q.dayMinutes = PanelRows.Along(PanelRows.DayMinutes, q.dayMinutes, -1); return q; }, q => { q.dayMinutes = PanelRows.Along(PanelRows.DayMinutes, q.dayMinutes, 1); return q; });
        Pair($"begins {p.startHour:0.#} h", 70, q => { q.startHour -= 1f; return q; }, q => { q.startHour += 1f; return q; });
        Pair($"weather x{p.weatherPace:0.##}", 82, q => { q.weatherPace = PanelRows.Along(PanelRows.WeatherPaces, q.weatherPace, -1); return q; }, q => { q.weatherPace = PanelRows.Along(PanelRows.WeatherPaces, q.weatherPace, 1); return q; });
        x = r.x + 6;
        y += 23;
        Pair($"weather from {p.weatherStart / 60.0:0.#} min", 128, q => { q.weatherStart -= 600.0; return q; }, q => { q.weatherStart += 600.0; return q; });
        float below = y + 23;
        var inv = CultureInfo.InvariantCulture;
        if (mine)
        {
            float keepX = x, keepY = y;
            y = below - 23;
            foreach (var kind in WeatherKinds.All)
            {
                int n = 0;
                foreach (var s in kind.Settings)
                {
                    if (s.shown == null) continue;
                    if (n++ % ShownInARow == 0)
                    {
                        x = r.x + 6;
                        y += 23;
                    }
                    var setting = s;
                    Pair(string.Format(inv, s.shown, p[s]), 108, q => { q[setting] = setting.Down(q[setting]); return q; }, q => { q[setting] = setting.Up(q[setting]); return q; });
                }
            }
            x = keepX;
            y = keepY;
        }
        else
        {
            var all = new System.Text.StringBuilder();
            foreach (var kind in WeatherKinds.All)
                foreach (var s in kind.Settings)
                    if (s.shown != null) all.Append(all.Length > 0 ? ", " : "").Append(string.Format(inv, s.shown, p[s]));
            GUI.Label(new Rect(r.x + 6, below, r.width - 12, r.yMax - below), all.ToString(), style);
        }
        if (!mine)
        {
            GUI.Label(new Rect(x, y, 200, 20), "(the host's)", style);
            return;
        }
        var cam = Camera.main;
        if (cam != null && Sky.Instance != null && GUI.Button(new Rect(x, y, 104, 20), "storm in 10 min"))
            WeatherAhead.StormIn(Sky.Instance.seed, new Vector2(cam.transform.position.x, cam.transform.position.z), 600f);
        if (GUI.Button(new Rect(x + 108, y, 58, 20), "defaults")) Pace.Use(PaceSettings.Default);
        if (GUI.Button(new Rect(x + 170, y, 40, 20), "keep")) Pace.Keep();
    }
}
