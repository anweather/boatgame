using System;
using System.Collections.Generic;

// What has become of the crew's own ship (ShipMade), kept in the save and shared with everyone aboard: her name, the keepsakes of the cities she has called at, whether it is the night before the last voyage, and how many of her five pieces are paid for and at which city's yard she lies on the slip. From it comes her dress (ShipDress): new until she has called at a city, lived in from then on, with that city's keepsake at its place. As text it is one short line (Text, Parse); a line it cannot read is a new ship's.
public sealed class ShipStory
{
    public const string FirstName = "GREYLAG";
    public const int Version = 1, NameMost = 12, PiecesInAll = 5;

    readonly List<string> gifts = new();

    public string Name { get; private set; } = FirstName;
    public bool LastNight { get; private set; }
    public int Paid { get; private set; }
    public string Yard { get; private set; } = "";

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

    public ShipDress Dress() => new() { age = Age, name = Name, keepsakes = gifts.ToArray(), sailsSet = false, oarsDrawn = false, played = true };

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

    public bool PayAPiece(string yard)
    {
        if (string.IsNullOrEmpty(yard) || Paid >= PiecesInAll || Paid > 0 && Yard != yard || !Plain(yard)) return false;
        Yard = yard;
        Paid++;
        Moved();
        return true;
    }

    public void LeaveTheSlip()
    {
        if (Paid == 0) return;
        Paid = 0;
        Yard = "";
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

    public string Text => text ??= string.Join(";", Version.ToString(), Name, string.Join(",", gifts), LastNight ? "1" : "0", Paid.ToString(), Yard);

    public void Take(string text)
    {
        string before = Text;
        this.text = null;
        var parts = (text ?? "").Split(';');
        bool read = parts.Length >= 6 && parts[0] == Version.ToString();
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
