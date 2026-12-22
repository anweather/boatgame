using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// A game post's plain rules (G2, R47, from GamePost): an empty hand closed and opened on it within StrikeWithin a strike, held longer a hold stamped from when it closed (GamePostHand); and the post's state as the host sends it and every machine shows it, read from its text (the round's phase as a number, the phases and the count given by the caller), and where its ribbons and notches hang on the crossbar, with the knocks it makes heard (GamePostState).
public sealed class GamePostHand
{
    public const float StrikeWithin = 0.35f;
    public const int None = -1, Strike = 0, Hold = 1, Let = 2;

    bool wasClosed, holdingHere;
    double closedAt = double.NaN;

    public int Step(bool on, bool closed, double now, out double stamp)
    {
        int deed = None;
        stamp = 0.0;
        if (on && closed && !wasClosed) closedAt = now;
        if (closed && !double.IsNaN(closedAt) && !holdingHere && now - closedAt > StrikeWithin)
        {
            holdingHere = true;
            deed = Hold;
            stamp = closedAt;
        }
        if (!closed && wasClosed && !double.IsNaN(closedAt))
        {
            if (holdingHere)
            {
                deed = Let;
                stamp = now;
            }
            else if (now - closedAt <= StrikeWithin)
            {
                deed = Strike;
                stamp = closedAt;
            }
            holdingHere = false;
            closedAt = double.NaN;
        }
        if (!on && !closed) closedAt = double.NaN;
        wasClosed = closed;
        return deed;
    }
}

public sealed class GamePostState
{
    public const float RibbonLong = 0.38f, RibbonWide = 0.05f, RibbonsApart = 0.11f, NotchApart = 0.035f;
    public int Phase { get; private set; }
    public int Knock { get; private set; }
    public int FallingKnock { get; private set; }
    public double StartedAt { get; private set; }
    public readonly List<int> players = new(), holding = new(), winners = new();
    public readonly Dictionary<int, int> notches = new();
    string shown = "";

    public int Notches(int player) => notches.TryGetValue(player, out int n) ? n : 0;

    public List<int> Shown()
    {
        var ids = new List<int>(players);
        foreach (var n in notches) if (!ids.Contains(n.Key)) ids.Add(n.Key);
        return ids;
    }

    public static Vector3 Hang(Vector3 barFrom, Vector3 along, int k) => barFrom + along * (0.15f + k * RibbonsApart);

    public static Quaternion Facing(Vector3 along) => Quaternion.LookRotation(Vector3.Cross(along, Vector3.up), Vector3.up);

    public static Vector3 RibbonAt(Vector3 hang) => hang + Vector3.down * (RibbonLong * 0.5f + 0.04f);

    public static Vector3 NotchAt(Vector3 hang, Vector3 along, int n) => hang + Vector3.down * (0.07f + n * NotchApart) - Vector3.Cross(along, Vector3.up) * 0.06f;

    static List<int> Ints(string s)
    {
        var l = new List<int>();
        if (string.IsNullOrEmpty(s)) return l;
        foreach (var x in s.Split(',')) if (int.TryParse(x, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v)) l.Add(v);
        return l;
    }

    public bool Take(string state, System.Action<string, float> hear, int playing, int over, int countTo)
    {
        if (state == shown) return false;
        var f = state.Split(';');
        if (f.Length < 8) return false;
        var inv = CultureInfo.InvariantCulture;
        var phase = int.Parse(f[0], inv);
        int knock = int.Parse(f[1], inv), falling = int.Parse(f[2], inv);
        if (phase != Phase || knock != Knock || falling != FallingKnock)
        {
            if (knock > Knock || phase == playing && Phase != playing && knock == 0) hear("Game: knock", 1f);
            if (falling > FallingKnock) hear("Game: falling knock", 1f - 0.12f * falling);
            if (Phase == playing && phase == over && FallingKnock == countTo - 1) hear("Game: falling knock", 1f - 0.12f * countTo);
        }
        Phase = phase;
        Knock = knock;
        FallingKnock = falling;
        StartedAt = double.Parse(f[3], inv);
        players.Clear();
        players.AddRange(Ints(f[4]));
        holding.Clear();
        holding.AddRange(Ints(f[5]));
        notches.Clear();
        if (!string.IsNullOrEmpty(f[6]))
            foreach (var x in f[6].Split(','))
            {
                var pn = x.Split(':');
                if (pn.Length == 2) notches[int.Parse(pn[0], inv)] = int.Parse(pn[1], inv);
            }
        winners.Clear();
        winners.AddRange(Ints(f[7]));
        shown = state;
        return true;
    }
}
