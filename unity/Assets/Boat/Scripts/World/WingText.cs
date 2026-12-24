using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// One wing of sailcloth as a few numbers in a line of text, written and read back the same in every country (WingKeeping's, for the save and for the crew's other machines): how it lies, on whose back, where, which way it points and on which day it was left.
public static class WingText
{
    static string N(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public static string Said(KeptWing w) => $"{(int)w.lies} {w.who} {N(w.at.x)} {N(w.at.y)} {N(w.at.z)} {N(w.yaw)} {w.day}";

    public static void Read(KeptWing w, IReadOnlyList<string> s)
    {
        float F(int k) => float.Parse(s[k], CultureInfo.InvariantCulture);
        int I(int k) => int.Parse(s[k], CultureInfo.InvariantCulture);
        bool told = s.Count == 7;
        (w.lies, w.who, w.day) = told ? ((WingLies)I(0), I(1), I(6)) : (WingLies.OnTheRack, WingKeeping.Nobody, 0);
        (w.at, w.yaw) = told ? (new Vector3(F(2), F(3), F(4)), F(5)) : (default, 0f);
    }
}
