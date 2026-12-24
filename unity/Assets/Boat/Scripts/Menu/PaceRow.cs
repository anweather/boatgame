using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// One setting of the pace as a row of the debug panel (F2, DebugPanel) and of the Debug page (DebugMenu): what each calls it, and a step of it down or up. The weather's own kinds give their rows themselves (WeatherKind.Settings), made the first time a kind is asked and kept: a kind's settings never change.
public sealed class PaceRow
{
    static readonly float[] DayMinutes = { 5f, 10f, 20f, 30f, 48f, 60f, 90f, 120f, 240f }, WeatherPaces = { 0.25f, 0.5f, 1f, 2f, 4f, 8f };

    const double WeatherStartsBy = 600.0;

    readonly System.Func<PaceSettings, string> panel, page;
    readonly System.Func<PaceSettings, int, PaceSettings> stepped;

    public readonly float wide;

    PaceRow(float wide, System.Func<PaceSettings, string> panel, System.Func<PaceSettings, string> page, System.Func<PaceSettings, int, PaceSettings> stepped)
    {
        this.wide = wide;
        this.panel = panel;
        this.page = page;
        this.stepped = stepped;
    }

    public static readonly PaceRow Day = new(128f, p => $"<b>Pace:</b> day {p.dayMinutes:0.##} min", p => Said("A day {0:0.##} min", p.dayMinutes),
        (q, way) => { q.dayMinutes = Along(DayMinutes, q.dayMinutes, way); return q; });

    public static readonly PaceRow Begins = new(70f, p => $"begins {p.startHour:0.#} h", p => Said("The day begins {0:0.#} h", p.startHour),
        (q, way) => { q.startHour += way; return q; });

    public static readonly PaceRow Weather = new(82f, p => $"weather x{p.weatherPace:0.##}", p => Said("Weather x{0:0.##}", p.weatherPace),
        (q, way) => { q.weatherPace = Along(WeatherPaces, q.weatherPace, way); return q; });

    public static readonly PaceRow WeatherFrom = new(128f, p => $"weather from {p.weatherStart / 60.0:0.#} min", p => Said("Weather from {0:0.#} min", p.weatherStart / 60.0),
        (q, way) => { q.weatherStart += way * WeatherStartsBy; return q; });

    public static readonly PaceRow[] Own = { Day, Begins, Weather, WeatherFrom };

    static readonly Dictionary<WeatherKind, PaceRow[]> ofKinds = new();

    public static PaceRow[] Of(WeatherKind kind)
    {
        if (!ofKinds.TryGetValue(kind, out var rows)) ofKinds[kind] = rows = Made(kind);
        return rows;
    }

    static PaceRow[] Made(WeatherKind kind)
    {
        var rows = new List<PaceRow>();
        foreach (var s in kind.Settings)
        {
            if (s.shown == null) continue;
            string Shown(PaceSettings p) => Said(s.shown, p[s]);
            rows.Add(new PaceRow(108f, Shown, Shown, (q, way) => { q[s] = way > 0 ? s.Up(q[s]) : s.Down(q[s]); return q; }));
        }
        return rows.ToArray();
    }

    static string Said(string format, object value) => string.Format(CultureInfo.InvariantCulture, format, value);

    public string OnPanel(PaceSettings p) => panel(p);

    public string OnPage(PaceSettings p) => page(p);

    public void Step(int way) => Pace.Change(stepped(Pace.Settings, way > 0 ? 1 : -1));

    static float Along(float[] steps, float now, int by)
    {
        int i = 0;
        for (int k = 0; k < steps.Length; k++) if (Mathf.Abs(steps[k] - now) < Mathf.Abs(steps[i] - now)) i = k;
        if (steps[i] == now || (by > 0) == (steps[i] < now)) i += by;
        return steps[Mathf.Clamp(i, 0, steps.Length - 1)];
    }
}
