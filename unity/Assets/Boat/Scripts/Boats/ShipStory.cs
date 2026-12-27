using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What has become of the crew's own ship (ShipMade), kept in the save and shared with everyone aboard: her name, the keepsakes of the cities she has called at, whether it is the night before the last voyage, and, once she has been launched from the slip (-ship-on-the-slip), when, where she came to rest and whether the wright's wedge has been taken (from it every machine works out the same launch). What is paid for of her is not here but in the crew's book (CrewBook); a line of the first version, which counted it too, is still read, but for the count. From it comes her dress (ShipDress): new until she has called at a city, lived in from then on, with that city's keepsake at its place. As text it is one short line (Text, Parse); a line it cannot read is a new ship's.
public enum StoryDeed { Wedge, LastNight }

public sealed class ShipStory
{
    public const string FirstName = "GREYLAG";
    public const int Version = 2, NameMost = 12;

    readonly List<string> gifts = new();

    public string Name { get; private set; } = FirstName;
    public bool LastNight { get; private set; }
    public double LaunchedAt { get; private set; }
    public Vector3 RestsAt { get; private set; }
    public float RestsTurn { get; private set; }
    public bool Wedge { get; private set; }

    public bool Launched => LaunchedAt > 0.0;

    public bool GoesDown(double now) => Launched && now >= LaunchedAt && now - LaunchedAt < SlipLaunch.Lasts;

    string text;

    public event Action Changed;

    void Moved()
    {
        text = null;
        Changed?.Invoke();
    }

    public IReadOnlyList<string> Gifts => gifts;

    public ShipAge Age => LastNight ? ShipAge.LastNight : gifts.Count > 0 ? ShipAge.LivedIn : ShipAge.New;

    public ShipDress Dress() => new() { age = Age, name = Name, keepsakes = gifts.ToArray(), sailsSet = false, oarsDrawn = false, played = true, wedge = Wedge };

    public static ShipStage StageOf(int paid) => (ShipStage)Math.Clamp(paid - 1, 0, (int)ShipStage.SailsAndName);

    public ShipDress SlipDress(int paid) => new() { age = ShipAge.New, name = Name, keepsakes = Array.Empty<string>(), stage = StageOf(paid), sailsSet = StageOf(paid) == ShipStage.SailsAndName, oarsDrawn = false, played = true };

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

    public bool Launch(double now, Vector3 rests, float turn)
    {
        if (Launched || now <= 0.0) return false;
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

    public bool Do(StoryDeed deed)
    {
        if (deed == StoryDeed.Wedge) return TakeTheWedge();
        if (LastNight) return false;
        BeforeTheLastVoyage(true);
        return true;
    }

    static string Letters(string name)
    {
        var kept = new System.Text.StringBuilder();
        foreach (char c in (name ?? "").ToUpperInvariant())
            if (kept.Length < NameMost && (c is >= 'A' and <= 'Z' || c == ' ')) kept.Append(c);
        return kept.ToString().Trim();
    }

    public string Text => text ??= string.Join(";", Version.ToString(), Name, string.Join(",", gifts), LastNight ? "1" : "0") + (Launched ? string.Join(";", "", Kept(LaunchedAt), string.Join(",", Kept(RestsAt.x), Kept(RestsAt.y), Kept(RestsAt.z), Kept(RestsTurn)), Wedge ? "1" : "0") : "");

    static string Kept(double n) => n.ToString("0.##", CultureInfo.InvariantCulture);

    static double Read(string s) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double n) && !double.IsNaN(n) && !double.IsInfinity(n) ? n : 0.0;

    public void Take(string text)
    {
        string before = Text;
        this.text = null;
        var parts = (text ?? "").Split(';');
        bool read = parts.Length >= 4 && (parts[0] == Version.ToString() || Before(parts));
        string name = read ? Letters(parts[1]) : "";
        Name = name.Length > 0 ? name : FirstName;
        gifts.Clear();
        if (read)
            foreach (string g in parts[2].Split(','))
                if (Known(g) && !gifts.Contains(g)) gifts.Add(g);
        LastNight = read && parts[3] == "1";
        var rests = read && !Before(parts) && parts.Length >= 7 ? parts[5].Split(',') : Array.Empty<string>();
        LaunchedAt = rests.Length == 4 ? Math.Max(0.0, Read(parts[4])) : 0.0;
        RestsAt = Launched ? new Vector3((float)Read(rests[0]), (float)Read(rests[1]), (float)Read(rests[2])) : Vector3.zero;
        RestsTurn = Launched ? (float)Read(rests[3]) : 0f;
        Wedge = Launched && parts[6] == "1";
        if (Text != before) Moved();
    }

    static bool Before(string[] parts) => parts.Length >= 6 && parts[0] == "1";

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
