using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The raft's rail and the peg set in it (#129, behind -find-the-way), as plain sums in her own frame: a low pole all round her with a cut every five centimetres, raised over a side that carries the rack or the shelter; which cut lies under what one looks at from where one stands, so that a star or the low sun stands over the peg while the bow is right; and the pegs of all boats as one line for the save. On the port rail a stick holds a shell on a cord, which hangs plumb while the deck tips under it, so the long slow swing of the swell is seen on board. Cut 0 is no cut: the peg hangs in its loop by the helm or is in a hand.
public static class RailPegPlan
{
    public const string Flag = "-find-the-way";
    public static readonly bool On = CommandLine.Has(Flag);

    public const float Half = 1.12f, Bow = 1.465f, Stern = -1.88f, Low = 0.26f, Raised = 0.92f, RaisedTo = -0.34f, Apart = 0.05f, Thick = 0.042f;
    public const float PegLong = 0.34f, PegThick = 0.024f, PegOver = 0.09f, Under = 14f, Within = 3.7f;
    public const int InTheLoop = 0;

    public const float CordLong = 0.55f, CordHigh = 1.02f, CordStick = 0.028f;
    public static readonly Vector3 CordFoot = new(-Half, Low, 0.62f), CordHook = new(-Half - 0.1f, CordHigh, 0.7f);

    const float Side = Bow - Stern, End = 2f * Half, Round = 2f * (Side + End);

    public static readonly int Cuts = Mathf.FloorToInt(Round / Apart);
    public static readonly Vector3 Loop = new(0.5f, 0.2f, Stern - 0.035f);

    public static bool Laid(BoatDesign d) => On && Fits(d);

    public static bool Fits(BoatDesign d) => d.awash && !d.carved && d.sailArea > 0f;

    public static bool IsCut(int cut) => cut > InTheLoop && cut <= Cuts;

    public static Vector3 At(int cut, bool portRaised = false, bool starboardRaised = false)
    {
        float along = (cut - 0.5f) * Round / Cuts;
        Vector3 at;
        if (along < Side) at = new Vector3(-Half, Low, Stern + along);
        else if (along < Side + End) at = new Vector3(-Half + along - Side, Low, Bow);
        else if (along < 2f * Side + End) at = new Vector3(Half, Low, Bow - (along - Side - End));
        else at = new Vector3(Half - (along - 2f * Side - End), Low, Stern);
        if (Mathf.Abs(at.x) >= Half && at.z < RaisedTo && (at.x < 0f ? portRaised : starboardRaised)) at.y = Raised;
        return at;
    }

    public static Vector3 PegAt(int cut, bool portRaised, bool starboardRaised) =>
        IsCut(cut) ? At(cut, portRaised, starboardRaised) + Vector3.up * (PegOver - PegLong * 0.5f) : Loop;

    static float Way(Vector3 to, Vector3 up)
    {
        var ahead = Vector3.ProjectOnPlane(Vector3.forward, up);
        return Vector3.SignedAngle(ahead, Vector3.ProjectOnPlane(to, up), up);
    }

    public static float Bearing(Vector3 eye, int cut, Vector3 up) => Way(At(cut) - eye, up);

    public static int UnderTheLook(Vector3 eye, Vector3 look, Vector3 up, bool portRaised = false, bool starboardRaised = false)
    {
        if (Vector3.ProjectOnPlane(look, up).sqrMagnitude < 1e-3f * look.sqrMagnitude) return InTheLoop;
        float way = Way(look, up), best = Under;
        int found = InTheLoop;
        for (int cut = 1; cut <= Cuts; cut++)
        {
            if ((At(cut, portRaised, starboardRaised) - eye).magnitude > Within) continue;
            float off = Mathf.Abs(Mathf.DeltaAngle(way, Bearing(eye, cut, up)));
            if (off >= best) continue;
            best = off;
            found = cut;
        }
        return found;
    }

    public static List<(Vector3 a, Vector3 b)> Poles(bool portRaised, bool starboardRaised)
    {
        var poles = new List<(Vector3, Vector3)>();
        var across = Vector3.right * (Half + 0.06f);
        poles.Add((new Vector3(0f, Low, Bow) - across, new Vector3(0f, Low, Bow) + across));
        poles.Add((new Vector3(0f, Low, Stern) - across, new Vector3(0f, Low, Stern) + across));
        foreach (int side in new[] { -1, 1 })
        {
            bool up = side < 0 ? portRaised : starboardRaised;
            float x = side * Half;
            poles.Add((new Vector3(x, Low, up ? RaisedTo : Stern - 0.06f), new Vector3(x, Low, Bow + 0.06f)));
            if (up) poles.Add((new Vector3(x, Raised, Stern - 0.06f), new Vector3(x, Raised, RaisedTo + 0.06f)));
        }
        return poles;
    }

    public static List<(Vector3 foot, float high)> Posts(bool portRaised, bool starboardRaised)
    {
        var posts = new List<(Vector3, float)>();
        foreach (int side in new[] { -1, 1 })
        {
            float back = (side < 0 ? portRaised : starboardRaised) ? Raised : Low, x = side * Half;
            posts.Add((new Vector3(x, 0f, Stern), back));
            posts.Add((new Vector3(x, 0f, RaisedTo), back));
            posts.Add((new Vector3(x, 0f, 0.62f), Low));
            posts.Add((new Vector3(x, 0f, Bow), Low));
        }
        return posts;
    }

    public static string Text(IEnumerable<(string boat, int cut)> pegs)
    {
        var said = new List<string>();
        foreach (var (boat, cut) in pegs)
            if (IsCut(cut) && !string.IsNullOrEmpty(boat)) said.Add(cut.ToString(CultureInfo.InvariantCulture) + " " + boat.Replace('\n', ' '));
        return string.Join("\n", said);
    }

    public static int CutOf(string text, string boat)
    {
        foreach (string line in (text ?? "").Split('\n'))
        {
            int gap = line.IndexOf(' ');
            if (gap is < 1 or > 3 || line.Substring(gap + 1) != boat) continue;
            int cut = 0;
            for (int i = 0; i < gap; i++) cut = line[i] is >= '0' and <= '9' && cut >= 0 ? cut * 10 + line[i] - '0' : -1;
            return IsCut(cut) ? cut : InTheLoop;
        }
        return InTheLoop;
    }
}
