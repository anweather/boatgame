using System;
using System.Collections.Generic;

// A freak wave at a boat in a great storm (B292, D23): the keeper begins the world's big-sea chance moment for a boat with crew aboard while the sea is a great storm's (its sign the sea's strength over a great storm's), never for a boat that met one within the hour; the book settles it on its ticks, and when it happens the wave is raised to peak where the boat will be (Meteors.Freak). Which boat met one when is saved with the game, so a reload brings no second one inside the hour.
public sealed class FreakWaves
{
    public const double Hour = 3600.0;
    public const float GreatFrom = 4.9f;
    public const float ReachTimes = 3f;

    [Serializable]
    public struct Met
    {
        public string boat;
        public double at;
    }

    readonly Dictionary<string, double> met = new();

    public static float Sign(float seaStrength) => seaStrength < GreatFrom ? 0f : seaStrength / GreatFrom;

    public static long PlaceOf(string boat)
    {
        ulong h = 1469598103934665603UL ^ 0xB292UL;
        foreach (char c in boat) h = (h ^ c) * 1099511628211UL;
        return unchecked((long)h);
    }

    public bool Due(string boat, double now) => !met.TryGetValue(boat, out var at) || now - at >= Hour || now < at;

    public static bool WaitingFor(ChanceBook book, string boat) => book.IsWaiting && book.Waiting.Kind == ChanceKind.BigSea && book.Waiting.place == PlaceOf(boat);

    public ChanceEnd Step(ChanceBook book, string boat, double now, float seaStrength)
    {
        float sign = Sign(seaStrength);
        if (WaitingFor(book, boat))
        {
            var end = book.Step(now, sign);
            if (end == ChanceEnd.Happened) met[boat] = book.Last.At;
            return end;
        }
        if (sign <= 0f || !Due(boat, now) || book.Follows) return ChanceEnd.None;
        return book.Begin(ChanceKind.BigSea, PlaceOf(boat), now, sign) ? ChanceEnd.Waiting : ChanceEnd.None;
    }

    public string Step(ChanceBook book, IReadOnlyList<string> boats, double now, float seaStrength)
    {
        var each = new float[boats.Count];
        for (int i = 0; i < each.Length; i++) each[i] = seaStrength;
        return Step(book, boats, each, now);
    }

    public string Step(ChanceBook book, IReadOnlyList<string> boats, IReadOnlyList<float> seaStrengths, double now)
    {
        if (book.IsWaiting && book.Waiting.Kind == ChanceKind.BigSea && !Aboard(book.Waiting.place, boats)) book.Step(now, 0f);
        for (int i = 0; i < boats.Count; i++)
            if (Step(book, boats[i], now, seaStrengths[i]) == ChanceEnd.Happened) return boats[i];
        return null;
    }

    static bool Aboard(long place, IReadOnlyList<string> boats)
    {
        foreach (var boat in boats) if (PlaceOf(boat) == place) return true;
        return false;
    }

    public double LastAt(string boat) => met.TryGetValue(boat, out var at) ? at : double.NegativeInfinity;

    public List<Met> Saved()
    {
        var all = new List<Met>();
        foreach (var kv in met) all.Add(new Met { boat = kv.Key, at = kv.Value });
        return all;
    }

    public void Load(List<Met> saved)
    {
        met.Clear();
        if (saved == null) return;
        foreach (var m in saved) if (!string.IsNullOrEmpty(m.boat)) met[m.boat] = m.at;
    }
}
