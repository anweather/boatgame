using System.Linq;
using UnityEngine;

// The wings of the city above the clouds as a crew has them (brief 412), plain, kept by the machine that keeps the world and told to the others as one line of text: two on their rack by the Lip, lent; whoever takes one first has it, one each; carried, aloft, lying whole where somebody landed, drifting after a splash or broken in the trees. In a storm they are lashed to the rack and nobody gets one. What is lost is made anew by the second morning after. Whoever goes away, and whoever is saved, with a wing on their back or in the air has it hang on the rack again: nobody is ever kept in mid air.
public enum WingLies { OnTheRack, Carried, Aloft, Whole, Afloat, Broken }

public sealed class KeptWing
{
    public WingLies lies;
    public int who = WingKeeping.Nobody;
    public Vector3 at;
    public float yaw;
    public int day;
}

public sealed class WingKeeping
{
    public const int Wings = 2, Nobody = -1, MadeAnewAfter = 2;
    public const float LashedFrom = 0.35f;

    public readonly KeptWing[] wings = Enumerable.Range(0, Wings).Select(_ => new KeptWing()).ToArray();

    public static bool Lashed(float storm) => storm >= LashedFrom;

    public int Of(int who) => System.Array.FindIndex(wings, w => w.who == who && (w.lies is WingLies.Carried or WingLies.Aloft));

    public bool Take(int wing, int who, float storm)
    {
        if (wing < 0 || wing >= Wings || who == Nobody || Of(who) >= 0) return false;
        var w = wings[wing];
        if (w.lies is not (WingLies.OnTheRack or WingLies.Whole) || w.lies == WingLies.OnTheRack && Lashed(storm)) return false;
        (w.lies, w.who) = (WingLies.Carried, who);
        return true;
    }

    public bool Leaps(int who)
    {
        int i = Of(who);
        if (i < 0) return false;
        wings[i].lies = WingLies.Aloft;
        return true;
    }

    public bool PutBack(int who) => Lays(who, WingLies.OnTheRack, default, 0f, 0);

    public bool LaysDown(int who, Vector3 at, float yaw, int day) => Lays(who, WingLies.Whole, at, yaw, day);

    public bool ComesDown(int who, WingComesDown how, Vector3 at, float yaw, int day)
    {
        if (how == WingComesDown.Flies) return false;
        if (how != WingComesDown.OnItsFeet)
            return Lays(who, how switch { WingComesDown.InTheNets => WingLies.OnTheRack, WingComesDown.InTheTrees => WingLies.Broken, _ => WingLies.Afloat }, at, yaw, day);
        int i = Of(who);
        if (i >= 0) wings[i].lies = WingLies.Carried;
        return i >= 0;
    }

    bool Lays(int who, WingLies lies, Vector3 at, float yaw, int day)
    {
        int i = Of(who);
        if (i < 0) return false;
        var w = wings[i];
        (w.lies, w.who, w.at, w.yaw, w.day) = (lies, Nobody, lies == WingLies.OnTheRack ? default : at, lies == WingLies.OnTheRack ? 0f : yaw, lies == WingLies.OnTheRack ? 0 : day);
        return true;
    }

    public bool Goes(int who) => PutBack(who);

    public void Becomes(int was, int now)
    {
        foreach (var w in wings)
            if (w.who != Nobody && w.who != was) Goes(w.who);
        foreach (var w in wings)
            if (w.who == was) w.who = now;
    }

    public bool Morning(int day)
    {
        bool any = false;
        foreach (var w in wings)
        {
            if (w.lies is WingLies.OnTheRack or WingLies.Carried or WingLies.Aloft || day < w.day + MadeAnewAfter) continue;
            (w.lies, w.at, w.yaw, w.day) = (WingLies.OnTheRack, default, 0f, 0);
            any = true;
        }
        return any;
    }

    public string Text => string.Join("|", wings.Select(WingText.Said));

    public string Saved
    {
        get
        {
            var kept = new WingKeeping();
            kept.Hears(Text);
            foreach (var w in kept.wings)
                if (w.lies is WingLies.Carried or WingLies.Aloft) (w.lies, w.who) = (WingLies.OnTheRack, Nobody);
            return kept.wings.All(w => w.lies == WingLies.OnTheRack) ? "" : kept.Text;
        }
    }

    public void Hears(string text)
    {
        var said = string.IsNullOrEmpty(text) ? System.Array.Empty<string>() : text.Split('|');
        for (int i = 0; i < Wings; i++) WingText.Read(wings[i], i < said.Length ? said[i].Split(' ') : System.Array.Empty<string>());
    }
}
