// The fog bell at the end of a plank walk (703): pulled once it swings on, three strokes dying away, by the clock everybody shares, so that whoever pulls it and whoever steers by it hear the same strokes. It is told as a line of text with its place and its moment, so a boat far off hears it though no island is raised there. In fog it carries farther than in clear air, and either way much farther than its cliff is seen in fog.
using System.Globalization;
using UnityEngine;

public readonly struct PlankBell
{
    public const string Key = "plank bell ";
    public const int Strokes = 3;
    public const float Every = 2.7f, Rests = 1.8f, Dies = 0.72f, SoundGoes = 343f, Forgets = 14f;
    public const float ClearNear = 160f, ClearFar = 1800f, FogNear = 420f, FogFar = 2800f, FogFrom = 0.4f;

    public readonly Vector3 at;
    public readonly double pulled;

    public PlankBell(Vector3 at, double pulled) => (this.at, this.pulled) = (at, pulled);

    public string Said => string.Join(" ", at.x.ToString("0.0", CultureInfo.InvariantCulture), at.y.ToString("0.0", CultureInfo.InvariantCulture), at.z.ToString("0.0", CultureInfo.InvariantCulture), pulled.ToString("0.00", CultureInfo.InvariantCulture));

    public static bool Read(string said, out PlankBell bell)
    {
        bell = default;
        var words = said?.Split(' ');
        if (words == null || words.Length != 4) return false;
        var v = new double[4];
        for (int k = 0; k < 4; k++) if (!double.TryParse(words[k], NumberStyles.Float, CultureInfo.InvariantCulture, out v[k])) return false;
        bell = new PlankBell(new Vector3((float)v[0], (float)v[1], (float)v[2]), v[3]);
        return true;
    }

    public int Rung(double now) => now < pulled || now > pulled + Forgets ? 0 : Mathf.Min(Strokes, 1 + (int)((now - pulled) / Every));

    public bool MayPull(double now) => now > pulled + Rests || now < pulled;

    public static float Loud(int stroke) => Mathf.Pow(Dies, stroke);

    public static float Far(bool fog) => fog ? FogFar : ClearFar;

    public static float Near(bool fog) => fog ? FogNear : ClearNear;

    public static float Late(float away) => away / SoundGoes;
}
