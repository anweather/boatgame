using System;
using System.Collections.Generic;
using UnityEngine;

// One parting played out (#1662): a sailor goes under, comes to on the beach the game's rule gives, and the crew looks for them, in steps of two seconds of the world's clock at the boats' fair-weather pace; who sees or hears whom is by size on the screen, the air, the dark, the fog and the land between; the hurry is the game's own rule for its top and its stops.
public struct Way
{
    public string name;
    public bool fire, torch, horn, answered, nearer, hurry, mark, straight, quick, sits, staysUp;
    public float againstTheWind, wrongGuess;
}

public enum Light { Day, Night, Fog }

public struct Outcome
{
    public float minutes, nothing, sailed;
    public bool met;
}

public sealed class Parting
{
    public int seed, n;
    public Vector2 lostAt, sailedOn;
    public List<Coast> coasts;
    public Coast on;
    public int at;

    public float Unit(int salt) => Seeded.Unit(seed, 1662, n, salt);
}

public static class Searching
{
    public const int LooksEvery = 5;
    public const float OffShore = 100f, Evening = 60f, Step = 2f, Pixel = BeachFire.Pixel, PixelsSeen = 3f;
    public const float Sailor = 1.8f, SeenPerMetreByNight = 44f, VoiceHeard = 20f, HornHeard = 170f, Together = 26f, Runs = 5.6f;
    public const float Lost = WashUpPlan.LostAfter + WashUpPlan.DarkFor + WashUpPlan.LightFor, LooksInTheWater = 120f, FireMade = 150f, FogClears = Fog.Clears, FogSees = 40f;
    public const float SitsAgain = 5f + SittingAsks.StillFor, Eases = (Hurry.Rises + Hurry.Falls) * 0.5f;
    public const float DaySeconds = GameDay.Minutes * 60f, HourSeconds = DaySeconds / 24f, DarkFrom = 18.5f, DarkTo = 5.5f;

    public static readonly Air Clear = Air.Of(Air.Clear, 0f, 0f, 0.5f, 0f, 0f, 0f, 0f, Color.white);

    public static float High(AskBoat boat) => boat == AskBoat.Raft ? 4.5f : ShipPlan.MainMast.truck - ShipPlan.Waterline;

    public static float Eye(AskBoat boat) => boat == AskBoat.Raft ? 2f : ShipPlan.WheelDeck + ShipPlan.Eye - ShipPlan.Waterline;

    public static bool Dark(float hour) => hour < DarkTo || hour > DarkFrom;

    public static float Seen(float size, bool dark, bool fog)
    {
        float day = size / (PixelsSeen * Pixel);
        float r = dark ? size * SeenPerMetreByNight : day;
        return fog ? Mathf.Min(r, FogSees) : r;
    }

    public static float TorchSeen(bool dark, bool fog)
    {
        float r = dark ? BeachFire.VillageSeen * Torches.Size / BeachFire.VillageWide : 0f;
        return fog ? Mathf.Min(r, FogSees * BeachFire.FogGlowReach) : r;
    }

    public static float FireSeen(bool dark, bool fog, bool weed) =>
        fog ? (dark ? BeachFire.GlowSeenInFog(1f, FogSees) : FogSees) : dark ? BeachFire.GlowSeen(1f, true) : BeachFire.SmokeSeen(1f, weed, false, Clear);

    public static Outcome Play(Parting p, AskBoat boat, Light light, Way way, List<Vector2> trackOf = null)
    {
        float pace = BoatPace.MetresASecond(boat), made = way.againstTheWind > 0f ? way.againstTheWind : pace;
        float hour = light == Light.Night ? Mathf.Repeat(DarkFrom + p.Unit(1) * (24f - DarkFrom + DarkTo), 24f) : DarkTo + p.Unit(1) * (DarkFrom - DarkTo);
        float fogFor = light == Light.Fog ? Mathf.Lerp(Fog.FogLeast.byDefault, Fog.FogMost.byDefault, p.Unit(2)) * 60f + FogClears : 0f;
        var boatAt = p.sailedOn + Compass(p.Unit(3) * 360f) * (pace * Lost);
        var coast = p.on;
        int at = p.at;
        if (way.nearer) (coast, at) = NearestBeach(p.coasts, boatAt);
        var from = way.nearer || way.straight ? boatAt : p.lostAt;
        float landNear = 0f, world = Lost, real = Lost, nothing = Lost, sailed = 0f, waited = 0f;
        var castaway = coast.shore[at];
        float walked = at;
        float error = (light == Light.Day ? 5f : light == Light.Night ? 10f : 15f) * (p.Unit(4) * 2f - 1f);
        var guesses = Guesses(p, from, way.wrongGuess > 0f ? way.wrongGuess : 0.25f);
        int guess = 0, stage = way.straight ? 1 : 0, coasting = -1, gone = 0, turn = p.Unit(5) < 0.5f ? 1 : -1;
        Vector2 aim = from;
        float aimHeld = 0f;
        bool aimed = false, seen = false, clear = false;
        int step = 0;
        bool landTold = false;
        float standsUntil = Lost + FireMade + SitsAgain + Eases;
        while (real < Evening * 60f)
        {
            float hourNow = Mathf.Repeat(hour + world / HourSeconds, 24f);
            bool dark = Dark(hourNow), fog = world < fogFor;
            var gap = castaway - boatAt;
            float far = gap.magnitude;
            bool lit = way.fire && world > Lost + FireMade;
            float byCrew = Seen(Sailor, dark, fog);
            if (way.torch) byCrew = Mathf.Max(byCrew, TorchSeen(dark, fog));
            float bySign = lit ? FireSeen(dark, fog, true) : 0f;
            float byCastaway = Seen(High(boat), dark, fog);
            if ((way.horn || way.answered) && stage > 0) byCastaway = Mathf.Max(byCastaway, HornHeard);
            float most = Mathf.Max(Mathf.Max(byCrew, bySign), byCastaway);
            if (far >= most) clear = false;
            else if (step % LooksEvery == 0) clear = Coast.Clear(p.coasts, boatAt, Eye(boat), castaway, bySign >= far ? 8f : 2.6f);
            step++;
            bool sight = far <= Together || clear;
            bool crewKnows = sight && far <= Mathf.Max(byCrew, bySign) || far <= VoiceHeard || way.answered && stage > 0 && far <= HornHeard;
            bool castawayKnows = sight && far <= byCastaway;
            if (crewKnows) seen = true;
            if (far <= Together) return new Outcome { met = true, minutes = real / 60f, nothing = nothing / 60f, sailed = sailed };
            float times = 1f;
            if (way.hurry && stage < 2 && (waited <= 0f || stage == 1) && far > Hurry.Ahead(pace))
            {
                if (step % LooksEvery == 1 || landNear < 2f * Hurry.Ahead(pace)) landNear = LandNear(p.coasts, boatAt);
                if (way.sits)
                {
                    if (landNear > SitTogether.LandLeft) landTold = false;
                    if (!landTold && landNear <= SitTogether.Landfall)
                    {
                        if (real >= standsUntil) standsUntil = way.staysUp ? float.PositiveInfinity : real + SitsAgain + Eases;
                        landTold = true;
                    }
                }
                if (landNear > Hurry.Ahead(pace) && !(way.sits && real < standsUntil)) times = HurryAshore.TopFor(way.quick, 1, landNear, float.PositiveInfinity, pace);
            }
            float dt = Step * times;
            if (!crewKnows && !castawayKnows && !seen) nothing += Step;
            if (castawayKnows && !lit || way.mark && !castawayKnows)
            {
                int to = castawayKnows ? coast.Nearest(boatAt) : coast.underTheTop;
                int k = Mathf.RoundToInt(walked) % Coast.Ways;
                if (k != to)
                {
                    int s = coast.Steps(k, to);
                    float leg = Mathf.Max((coast.shore[(k + s + Coast.Ways) % Coast.Ways] - coast.shore[k]).magnitude, 0.5f);
                    walked = Mathf.Repeat(walked + s * Mathf.Min(Runs * dt / leg, Coast.Ways / 2f), Coast.Ways);
                    castaway = coast.shore[Mathf.RoundToInt(walked) % Coast.Ways];
                }
            }
            Vector2 toward;
            if (crewKnows) toward = castaway;
            else if (stage == 0)
            {
                toward = p.lostAt;
                if ((boatAt - p.lostAt).magnitude < pace * dt * 1.5f)
                {
                    waited += dt;
                    toward = boatAt;
                    if (waited >= LooksInTheWater) stage = 1;
                }
            }
            else
            {
                if (guess >= guesses.Count) break;
                var island = guesses[guess];
                if (stage == 1)
                {
                    if (!aimed)
                    {
                        int k = way.mark ? island.underTheTop : island.Nearest(from);
                        var line = island.off[k] - boatAt;
                        aim = boatAt + Turned(line, error);
                        coasting = Nearest(island.off, aim);
                        aim = island.off[coasting];
                        aimed = true;
                        aimHeld = 0f;
                    }
                    toward = aim;
                    if ((aim - boatAt).magnitude < pace * dt * 1.5f)
                    {
                        aimHeld += dt;
                        if (!way.mark || aimHeld > 120f) { stage = 2; gone = 0; }
                    }
                }
                else
                {
                    toward = island.off[coasting];
                    if ((toward - boatAt).magnitude < pace * dt * 1.5f)
                    {
                        coasting = (coasting + turn + Coast.Ways) % Coast.Ways;
                        if (++gone > Coast.Ways) { guess++; stage = 1; aimed = false; }
                    }
                }
            }
            var line2 = toward - boatAt;
            float go = Mathf.Min(made * dt, line2.magnitude);
            if (go > 0f) boatAt += line2.normalized * go;
            sailed += go;
            trackOf?.Add(boatAt);
            world += dt;
            real += Step;
        }
        return new Outcome { met = false, minutes = Evening, nothing = nothing / 60f, sailed = sailed };
    }

    static float LandNear(List<Coast> coasts, Vector2 at)
    {
        float near = float.MaxValue;
        foreach (var c in coasts)
            if ((c.plan.Anchor - at).magnitude - c.widest < near) near = Mathf.Min(near, c.Away(at));
        return near;
    }

    static List<Coast> Guesses(Parting p, Vector2 from, float off)
    {
        var all = new List<(float, Coast)>();
        for (int i = 0; i < p.coasts.Count; i++) all.Add((p.coasts[i].Away(from) * (1f + off * (p.Unit(20 + i) * 2f - 1f)), p.coasts[i]));
        all.Sort((a, b) => a.Item1.CompareTo(b.Item1));
        return all.ConvertAll(a => a.Item2);
    }

    public static (Coast, int) NearestBeach(List<Coast> coasts, Vector2 from)
    {
        Coast best = null;
        foreach (var c in coasts) if (best == null || c.Away(from) < best.Away(from)) best = c;
        return (best, best.Nearest(from));
    }

    static int Nearest(Vector2[] points, Vector2 to)
    {
        int best = 0;
        for (int k = 1; k < points.Length; k++) if ((points[k] - to).sqrMagnitude < (points[best] - to).sqrMagnitude) best = k;
        return best;
    }

    public static Vector2 Compass(float degrees) => new(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

    public static Vector2 Turned(Vector2 v, float degrees)
    {
        float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad);
        return new Vector2(v.x * c + v.y * s, v.y * c - v.x * s);
    }
}
