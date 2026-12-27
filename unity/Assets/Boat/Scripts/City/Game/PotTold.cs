using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What is told, saved and read back of the village's fire in its pot on the way over the sea (#1744, behind -fire-in-a-pot, off): whose hands it is in, how its embers live, where it stands, who comes to look into it and what was last said about it and when; and the words themselves, one short line each. What the crew does with it, as the machine that decides sees it, a PotHand a player. PotAboard decides.
public struct PotHand
{
    public int id;
    public Vector3 at;
    public bool aboard, both, close, sheltered, inTheSea, atTheHearth;
    public float moves, turns;
}

public sealed class PotSeen
{
    public double world;
    public float seconds, hour, rain, spray;
    public bool over;
    public readonly List<PotHand> crew = new();
}

public enum PotSays { Nothing, Offers, Child, Asks, Glows, WentOut, Landed, Grey }

public class PotTold
{
    public static readonly int[] Curious = { HomeCast.Pogok, HomeCast.Vikir, HomeCast.Kemu };

    public PotEmbers embers = PotEmbers.Fresh;
    public int crew = -1, offeredTo = -1, curious = -1, askedOn = -1, spoke = -1, says, looks;
    public bool stands;
    public Vector3 at, looksFrom;
    public double offeredAt = -1e6, looksAt = -1e6, saidAt = -1e6, stoodAt = -1e6, letGoAt = -1e6;

    public bool WithTheCrew => crew >= 0;

    public PotSays Says => (PotSays)says;

    static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public string Text => string.Join(",", new[] { N(crew), stands ? "1" : "0", Kept(embers.life), EmberPot.Flare(embers) > 0.5f ? "1" : "0", N(at.x), N(at.y), N(at.z), N(offeredTo), N(offeredAt), N(curious), N(looks), N(looksAt), N(looksFrom.x), N(looksFrom.y), N(looksFrom.z), N(askedOn), N(says), N(saidAt), N(stoodAt), N(letGoAt), N(spoke) });

    static string Kept(float life) => life <= 0f ? "0" : Mathf.Max(0.02f, Mathf.Round(life * 50f) / 50f).ToString("0.##", CultureInfo.InvariantCulture);

    protected bool Read(string text)
    {
        var p = text.Split(',');
        var v = new double[21];
        if (p.Length != v.Length) return false;
        for (int i = 0; i < v.Length; i++)
            if (!double.TryParse(p[i], NumberStyles.Float, CultureInfo.InvariantCulture, out v[i]) || double.IsNaN(v[i]) || double.IsInfinity(v[i])) return false;
        if (v[9] < -1 || v[9] >= HomeCast.Count || v[20] < -1 || v[20] >= HomeCast.Count || v[2] < 0 || v[2] > 1 || v[16] < 0 || v[16] > (int)PotSays.Grey) return false;
        crew = (int)v[0];
        stands = v[1] > 0.0;
        embers = new PotEmbers { life = (float)v[2], sinceBreath = v[3] > 0.0 ? 0f : 100f };
        at = new Vector3((float)v[4], (float)v[5], (float)v[6]);
        offeredTo = (int)v[7];
        offeredAt = v[8];
        curious = (int)v[9];
        looks = (int)v[10];
        looksAt = v[11];
        looksFrom = new Vector3((float)v[12], (float)v[13], (float)v[14]);
        askedOn = (int)v[15];
        says = (int)v[16];
        saidAt = v[17];
        stoodAt = v[18];
        letGoAt = v[19];
        spoke = (int)v[20];
        return true;
    }

    protected void Says_(PotSays what, double world) => (says, saidAt) = ((int)what, world);

    public static string Words(PotSays what) => what switch
    {
        PotSays.Offers => "Hold it a while? It wants a breath, now and then.",
        PotSays.Child => "Can I look in?",
        PotSays.Asks => "Does it still glow?",
        PotSays.Glows => "It glows.",
        PotSays.WentOut => "Then we ask the wood for another.",
        PotSays.Landed => "Bring it here. Slowly.",
        PotSays.Grey => "It is going grey. Breathe on it.",
        _ => "",
    };

    public const float Reach = 1.5f, HearthWaits = 240f;

    protected static PotHand? Of(PotSeen s, int id)
    {
        foreach (var h in s.crew)
            if (h.id == id) return h;
        return null;
    }

    protected static int Taker(PotSeen s, Vector3 from, int but)
    {
        int best = -1;
        float least = Reach;
        foreach (var h in s.crew)
            if (h.id != but && h.both && !h.inTheSea && (h.at - from).magnitude is var off && off < least) (least, best) = (off, h.id);
        return best;
    }

    public (double at, FireBy by)? Kindles(double landed, FireBy by, double fireAt, PeopleCarried c, PotSeen s)
    {
        if (double.IsInfinity(landed) || by is FireBy.Embers or FireBy.Sticks) return null;
        double planned = landed + RisingSettings.Default.fireHours * RisingSettings.Default.daySeconds / 24.0;
        if (embers.Out) return (System.Math.Max(s.world, planned), FireBy.Sticks);
        if (WithTheCrew && Of(s, crew) is { atTheHearth: true, close: true }) return (s.world, FireBy.Embers);
        if (!WithTheCrew && !stands) return (System.Math.Max(by == FireBy.Awaited ? s.world + WalksUp : 0.0, planned), FireBy.Embers);
        if (by == FireBy.Awaited) return s.world >= fireAt ? (s.world, FireBy.Sticks) : null;
        Says_(PotSays.Landed, s.world);
        return (landed + HearthWaits, FireBy.Awaited);
    }

    public const double WalksUp = 8.0;
}
