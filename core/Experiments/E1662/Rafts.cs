using System;
using UnityEngine;

// Two boats that lose each other 300 m apart (#1662): each sails on its own way until somebody looks round, then both turn for the place they last saw each other, or for a mark both know; met when one sees the other and they close. Open water: no land between.
public static class Rafts
{
    public const float Apart = 300f;

    static Vector2 Toward(Vector2 from, Vector2 to, float step)
    {
        var d = to - from;
        return d.magnitude <= step ? to : from + d.normalized * step;
    }

    public static Outcome Play(int seed, int n, AskBoat boat, bool fog, float sailedOnMinutes, bool torch, bool horn, bool stay)
    {
        float U(int salt) => Seeded.Unit(seed, 16620, n, salt);
        float pace = BoatPace.MetresASecond(boat);
        var a = Vector2.zero;
        var b = new Vector2(Apart, 0f);
        float way = U(1) * 360f, apart = (U(2) * 2f - 1f) * 60f;
        float hour = fog ? Searching.DarkTo + U(3) * (Searching.DarkFrom - Searching.DarkTo) : Mathf.Repeat(Searching.DarkFrom + U(3) * (24f - Searching.DarkFrom + Searching.DarkTo), 24f);
        float fogFor = fog ? Mathf.Lerp(Fog.FogLeast.byDefault, Fog.FogMost.byDefault, U(4)) * 60f + Searching.FogClears : 0f;
        var seenLast = 0.5f * (a + b);
        float offA = (U(5) * 2f - 1f) * 15f, offB = (U(6) * 2f - 1f) * 15f;
        float nothing = 0f;
        Vector2 homeA = default, homeB = default;
        bool turned = false;
        for (float t = 0f; t < Searching.Evening * 60f; t += Searching.Step)
        {
            bool dark = Searching.Dark(Mathf.Repeat(hour + t / Searching.HourSeconds, 24f)), foggy = t < fogFor;
            float sees = Searching.Seen(Searching.High(boat), dark, foggy);
            if (torch) sees = Mathf.Max(sees, Searching.TorchSeen(dark, foggy));
            if (horn) sees = Mathf.Max(sees, Searching.HornHeard);
            float gap = (a - b).magnitude, step = pace * Searching.Step;
            if (gap <= Searching.Together) return new Outcome { met = true, minutes = t / 60f, nothing = nothing / 60f };
            bool sight = gap <= sees && t > 0f;
            if (!sight) nothing += Searching.Step;
            bool sailsOn = t < sailedOnMinutes * 60f;
            if (sight) { a = Toward(a, b, step); b = Toward(b, a, step); }
            else if (sailsOn && !stay) { a += Searching.Compass(way) * step; b += Searching.Compass(way + apart) * step; }
            else if (!stay)
            {
                if (!turned) { homeA = a + Searching.Turned(seenLast - a, offA); homeB = b + Searching.Turned(seenLast - b, offB); turned = true; }
                a = Toward(a, homeA, step);
                b = Toward(b, homeB, step);
            }
        }
        return new Outcome { minutes = Searching.Evening, nothing = nothing / 60f };
    }
}
