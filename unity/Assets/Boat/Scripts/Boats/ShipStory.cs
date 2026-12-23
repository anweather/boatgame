using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What has become of the crew's own ship (ShipMade), kept in the save and shared with everyone aboard: her name, the keepsakes of the cities she has called at, whether it is the night before the last voyage, how many of her five pieces are paid for, when, and at which city's yard she lies on the slip, when she was launched and where she came to rest (Launch: from it every machine works out the same launch), and whether the wright's wedge has been taken. From it comes her dress (ShipDress): new until she has called at a city, lived in from then on, with that city's keepsake at its place. As text it is one short line (Text, Parse); a line it cannot read is a new ship's, and one of version 1, from before the launch, is read as it was.
public sealed class ShipStory
{
    public const string FirstName = "GREYLAG";
    public const int Version = 2, NameMost = 12, PiecesInAll = 5;

    readonly List<string> gifts = new();

    public string Name { get; private set; } = FirstName;
    public bool LastNight { get; private set; }
    public int Paid { get; private set; }
    public string Yard { get; private set; } = "";
    public double LaunchedAt { get; private set; }
    public Vector3 RestsAt { get; private set; }
    public float RestsTurn { get; private set; }
    public bool Wedge { get; private set; }

    public bool Launched => LaunchedAt > 0.0;

    readonly List<double> paidAt = new();

    public IReadOnlyList<double> PaidAt => paidAt;

    string text;

    public event Action Changed;

    void Moved()
    {
        text = null;
        Changed?.Invoke();
    }

    public IReadOnlyList<string> Gifts => gifts;

    public ShipAge Age => LastNight ? ShipAge.LastNight : gifts.Count > 0 ? ShipAge.LivedIn : ShipAge.New;

    public bool OnTheSlip => Paid > 0 && Yard.Length > 0;

    public ShipStage Stage => (ShipStage)Math.Clamp(Paid - 1, 0, PiecesInAll - 1);

    public ShipDress Dress() => new() { age = Age, name = Name, keepsakes = gifts.ToArray(), sailsSet = false, oarsDrawn = false, played = true, wedge = Wedge };

    public ShipDress SlipDress() => new() { age = ShipAge.New, name = Name, keepsakes = Array.Empty<string>(), stage = Stage, sailsSet = Stage == ShipStage.SailsAndName, oarsDrawn = false, played = true };

    public static bool Known(string gift) => Array.Exists(ShipMade.Keepsakes, k => k.gift == gift);

    public bool CallAt(string gift)
    {
        if (!Known(gift) || gifts.Contains(gift)) return false;
        gifts.Add(gift);
        Moved();
        return true;
    }

    public void BeforeTheLastVoyage(bool night)
    {
        if (LastNight == night) return;
        LastNight = night;
        Moved();
    }

    public void Call(string name)
    {
        string to = Letters(name);
        if (to.Length == 0 || to == Name) return;
        Name = to;
        Moved();
    }

    public bool PayAPiece(string yard, double now = 0.0)
    {
        if (string.IsNullOrEmpty(yard) || Paid >= PiecesInAll || Paid > 0 && Yard != yard || !Plain(yard)) return false;
        Yard = yard;
        Paid++;
        paidAt.Add(now);
        Moved();
        return true;
    }

    public void PaidFor(string yard, IReadOnlyList<double> at)
    {
        for (int k = Paid; k < at.Count; k++)
            if (!PayAPiece(yard, at[k])) return;
    }

    public bool Launch(double now, Vector3 rests, float turn)
    {
        if (Launched || Paid < PiecesInAll || now <= 0.0) return false;
        LaunchedAt = now;
        RestsAt = rests;
        RestsTurn = turn;
        Moved();
        return true;
    }

    public bool TakeTheWedge()
    {
        if (!Launched || Wedge) return false;
        Wedge = true;
        Moved();
        return true;
    }

    public void LeaveTheSlip()
    {
        if (Paid == 0) return;
        Paid = 0;
        Yard = "";
        paidAt.Clear();
        Moved();
    }

    static bool Plain(string s) => s.IndexOf(';') < 0 && s.IndexOf(',') < 0;

    static string Letters(string name)
    {
        var kept = new System.Text.StringBuilder();
        foreach (char c in (name ?? "").ToUpperInvariant())
            if (kept.Length < NameMost && (c is >= 'A' and <= 'Z' || c == ' ')) kept.Append(c);
        return kept.ToString().Trim();
    }

    public string Text => text ??= string.Join(";", Version.ToString(), Name, string.Join(",", gifts), LastNight ? "1" : "0", Paid.ToString(), Yard, string.Join(",", paidAt.ConvertAll(Kept)), Kept(LaunchedAt), string.Join(",", Kept(RestsAt.x), Kept(RestsAt.y), Kept(RestsAt.z), Kept(RestsTurn)), Wedge ? "1" : "0");

    static string Kept(float n) => n.ToString("0.##", CultureInfo.InvariantCulture);

    static string Kept(double n) => n.ToString("0.##", CultureInfo.InvariantCulture);

    static double Read(string s) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double n) && !double.IsNaN(n) && !double.IsInfinity(n) ? n : 0.0;

    public void Take(string text)
    {
        string before = Text;
        this.text = null;
        var parts = (text ?? "").Split(';');
        bool read = parts.Length >= 6 && parts[0] == "1" || parts.Length >= 10 && parts[0] == Version.ToString(), later = read && parts[0] != "1";
        string name = read ? Letters(parts[1]) : "";
        Name = name.Length > 0 ? name : FirstName;
        gifts.Clear();
        if (read)
            foreach (string g in parts[2].Split(','))
                if (Known(g) && !gifts.Contains(g)) gifts.Add(g);
        LastNight = read && parts[3] == "1";
        Paid = read && int.TryParse(parts[4], out int paid) ? Math.Clamp(paid, 0, PiecesInAll) : 0;
        Yard = Paid > 0 ? parts[5] : "";
        if (Yard.Length == 0) Paid = 0;
        paidAt.Clear();
        var times = later ? parts[6].Split(',') : Array.Empty<string>();
        for (int k = 0; k < Paid; k++) paidAt.Add(k < times.Length ? Read(times[k]) : 0.0);
        LaunchedAt = later ? Math.Max(0.0, Read(parts[7])) : 0.0;
        var rests = later ? parts[8].Split(',') : Array.Empty<string>();
        bool lies = LaunchedAt > 0.0 && rests.Length == 4;
        RestsAt = lies ? new Vector3((float)Read(rests[0]), (float)Read(rests[1]), (float)Read(rests[2])) : Vector3.zero;
        RestsTurn = lies ? (float)Read(rests[3]) : 0f;
        Wedge = LaunchedAt > 0.0 && parts[9] == "1";
        if (Text != before) Moved();
    }

    public const string LivedIn = "lived-in", TheLastNight = "last-night";

    public static ShipStory Asked(string[] args)
    {
        var s = new ShipStory();
        int i = Array.IndexOf(args, ShipMade.Flag);
        string how = i >= 0 && i + 1 < args.Length ? args[i + 1] : "";
        if (how is not (LivedIn or TheLastNight)) return s;
        foreach (var k in ShipMade.Keepsakes) s.CallAt(k.gift);
        s.BeforeTheLastVoyage(how == TheLastNight);
        return s;
    }

    public static ShipStory Parse(string text)
    {
        var s = new ShipStory();
        s.Take(text);
        return s;
    }
}
