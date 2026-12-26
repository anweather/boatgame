using System;
using UnityEngine;

// How the wind that blows most (PrevailingWind) has shaped what grows (#1745, -true-size; GLOSSARY: wind-pruned), one rule for every island and seed. Blown is the one number, 0 to 1: nothing where land to windward stands a tree's height over the place (LidWhole, the crest's cover sinking a little with every metre behind it), so a small dip helps a small tree and a hollow a tall one, or where a wood stands to windward (wood, WindGrown.Behind), more the higher the place is over the sea, the nearer open water lies to windward and the steeper the ground falls to windward (the rim). From it come how high a tree may grow (Most: about 4 m in the full wind, no limit in the lee), how far it leans, always away from the wind, and its crown: as wide for its height as its trunk is thick, so a pruned tree is a table, and rising to leeward (Rises). Low growth is pressed to cushions, as wide as it was. Shelter is the plants' own, older question, how sheltered the ground itself lies, and decides where a thing grows; it looks upwind at the same distances. Under Unfelt nothing changes at all, so a sheltered wood stays as it is.
public static class WindPruned
{
    public const int Looks = 6, LooksOfATree = 8;
    public const float Unfelt = 0.12f, FullHigh = 90f, LowShare = 0.3f, SeaNear = 40f, SeaFar = 240f, OffTheRim = 0.62f, LidWhole = 18f, LidSinks = 0.08f;
    public const float InFullWind = 4f, Eases = 1.7f, OwnLeast = 0.8f, OwnMost = 1.75f, CushionLeast = 0.45f;
    public const float MostLean = 26f, OwnLeanLeft = 0.25f, Rises = 0.34f;

    public static bool On => TrueSize.On;

    public static float LookAt(int k) => 9f * k * (1f + 0.25f * k);

    public static float Shelter(Func<Vector2, float> height, Vector2 p, float h, Vector2 from)
    {
        float most = -1f;
        for (int k = 1; k <= Looks; k++)
        {
            float d = LookAt(k);
            most = Mathf.Max(most, (height(p + from * d) - h) / d);
        }
        return most;
    }

    public static float Sheltered(float shelter) => PlantFields.Step(0.02f, 0.2f, shelter);

    public static float Blown(Func<Vector2, float> height, Vector2 p, Vector2 wind, float wood = 0f)
    {
        float steady = wind.magnitude;
        if (steady < 1e-3f) return 0f;
        var from = wind / steady;
        float h = Mathf.Max(height(p), 0f), lid = wood, sea = SeaFar, falls = 0f;
        for (int k = 1; k <= LooksOfATree; k++)
        {
            float d = LookAt(k), there = height(p + from * d);
            lid = Mathf.Max(lid, there - h - d * LidSinks);
            if (k <= 4) falls = Mathf.Max(falls, (h - there) / d);
            if (there < 0.3f) sea = Mathf.Min(sea, d);
        }
        float open = 1f - PlantFields.Step(0f, LidWhole, lid), high = Mathf.Lerp(LowShare, 1f, PlantFields.Step(0f, FullHigh, h)), near = 1f - PlantFields.Step(SeaNear, SeaFar, sea), rim = PlantFields.Step(0.15f, 0.9f, falls);
        float strong = 1f - (1f - high) * (1f - 0.75f * near);
        return Mathf.Clamp01(steady * open * strong * Mathf.Lerp(OffTheRim, 1f, rim));
    }

    public static float Most(float blown, float own) => InFullWind * Mathf.Lerp(OwnLeast, OwnMost, own * own) * Mathf.Pow(Mathf.Max(blown, 1e-3f), -Eases);

    public static float Kept(float tall, float blown, float own)
    {
        if (blown <= Unfelt || tall <= 0f) return 1f;
        float share = tall / Most(blown, own), s2 = share * share;
        return Mathf.Pow(1f + s2 * s2, -0.25f);
    }

    public static float Cushioned(float blown) => blown <= Unfelt ? 1f : Mathf.Lerp(1f, CushionLeast, (blown - Unfelt) / (1f - Unfelt));

    public static Vector3 Leaned(Vector3 along, float blown, Vector2 wind)
    {
        if (blown <= Unfelt) return along;
        var toward = -wind.normalized;
        float lean = Mathf.Tan(MostLean * Mathf.Deg2Rad * blown), left = Mathf.Lerp(1f, OwnLeanLeft, blown), up = Mathf.Max(along.y, 0.2f);
        return new Vector3(along.x / up * left + toward.x * lean, 1f, along.z / up * left + toward.y * lean).normalized;
    }

    public static Vector2 TopOver(PlantedPiece p, float high) => p.blown > 0f ? p.Local + new Vector2(p.up.x, p.up.z) * (high - p.sunk) : p.Local;

    public static Vector3 Sunk(Vector3 foot, Vector3 along, float sunk) => foot - along * (sunk / Mathf.Max(along.y, 0.2f));

    public static Matrix4x4 Placed(Vector3 at, float turn, Vector3 along, float wide, float high, float blown, Vector2 tilt = default)
    {
        var level = new Vector2(along.x, along.z);
        var toward = level.sqrMagnitude > 1e-8f ? level.normalized : Vector2.zero;
        float a = turn * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a), rises = tilt == default ? Rises * blown : 0f;
        Vector3 Across(float x, float z) => new Vector3(x, x * (rises * toward.x + tilt.x) + z * (rises * toward.y + tilt.y), z) * wide;
        var right = Across(c, -s);
        var ahead = Across(s, c);
        var up = along * high;
        var m = Matrix4x4.identity;
        (m.m00, m.m10, m.m20) = (right.x, right.y, right.z);
        (m.m01, m.m11, m.m21) = (up.x, up.y, up.z);
        (m.m02, m.m12, m.m22) = (ahead.x, ahead.y, ahead.z);
        (m.m03, m.m13, m.m23) = (at.x, at.y, at.z);
        return m;
    }

    public static ForestTrees.Tree Of(ForestTrees.Tree t, float blown, Vector2 wind, float own)
    {
        if (blown <= Unfelt || t.kind == ForestTrees.Kind.Windfall) return t;
        float kept = ForestTrees.Low(t.kind) ? Cushioned(blown) : Kept(t.height, blown, own);
        var along = Leaned((t.tip - t.foot).normalized, blown, wind);
        t.height *= kept;
        t.tip = t.foot + along * t.height;
        t.lean = Mathf.Acos(Mathf.Clamp(along.y, -1f, 1f)) * Mathf.Rad2Deg;
        t.leanTurn = Mathf.Repeat(Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg, 360f);
        t.blown = blown;
        t.kept = kept;
        return t;
    }
}
