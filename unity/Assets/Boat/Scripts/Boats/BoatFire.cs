using System.Collections.Generic;
using UnityEngine;

// What fire does to a boat (X16, D24, D38; the user: real harm, after warning): her patches (BoatPatches) owned beside her step, stepped at the patches' own pace (PatchFire, PatchWeather), the sea soaking her hull under it and the bilge her lower deck; charring and smoke first, then each patch burnt through harms her no sooner than harmAfter (patches.json) after it first smoked: a hull patch at or under the sea is a hole the bilge takes water by (Bilge.holed, as a blow of HoleIsABlowOf holes: Bilge.HoledBy, times the share of the patch under the sea), one above it only while a crest or her heel puts it under; a sail's burnt patches take their share of its area (Sail.Burn); a mast burnt through all round at any height fails as the lightning's split mast does (Sail.SplitMast); a floor burnt through opens onto the deck below or her hold, never the sea (Beneath), and what is wider than its hole stays on it (Drops). A patch broken (a bolt through wet wood, X24) harms at once, as one burnt through does, its warning the spell's own. She is left crippled or sinking, awash when her bilge is full (Bilge.Swamped), never removed. Plain C#, built in the core.
public sealed class BoatFire
{
    public const float HoleIsABlowOf = 4f;

    public readonly BoatDesign design;
    public readonly Patches set;
    public readonly PatchWeather weather;
    readonly BoatSoak soak;
    public readonly PatchFire fire;
    public readonly Bilge bilge;
    public readonly Sail[] sails;

    public readonly FireHarm harm;
    readonly bool[] floors;

    public double FirstSmoke => harm.FirstSmoke;
    public int Holes => harm.Holes;
    public int Leaks => harm.Leaks;
    public float HoleLitres => harm.HoleLitres;
    public float Seconds => harm.Seconds;
    public float HarmAfter => harm.HarmAfter;

    public BoatFire(BoatDesign design, Patches set, Bilge bilge, Sail[] sails)
    {
        this.design = design;
        this.set = set;
        this.bilge = bilge;
        this.sails = sails ?? new Sail[0];
        weather = new PatchWeather(set);
        soak = new BoatSoak(weather, set, design == BoatDesign.Ship);
        fire = new PatchFire(weather);
        harm = new FireHarm(set, this.sails);
        floors = new bool[set.Skins.Count];
        foreach (var skin in set.Skins) floors[skin.index] = IsFloor(set, skin);
    }

    public static System.Func<Vector3, float> StillSea(float level, float heelDegrees) =>
        at => level + at.x * Mathf.Tan(heelDegrees * Mathf.Deg2Rad);

    public float BilgeLevel => BoatSoak.BilgeLevel(bilge);

    public void Step(float rain, float sun, float wind, float heelDegrees, System.Func<Vector3, float> seaAt, float spray = -1f)
    {
        fire.Roll(heelDegrees);
        soak.Soak(seaAt, BilgeLevel, spray);
        fire.Step(rain, sun, wind);
        harm.Watch();
        harm.Harm(bilge, seaAt);
    }

    public float SmokedAt(int i) => harm.SmokedAt(i);

    public bool Harms(int i) => harm.Harms(i);

    public void Harm(System.Func<Vector3, float> seaAt) => harm.Harm(bilge, seaAt);

    public static int[] HullOf(Patches set)
    {
        var hulls = new List<int>();
        foreach (var skin in set.Skins)
            if (BoatPatches.RoleOf(skin).part == BoatPatches.Part.Hull)
                for (int i = skin.first; i < skin.End; i++) hulls.Add(i);
        return hulls.ToArray();
    }

    public static (int holes, int leaks, float litres) Leak(Patches set, int[] hull, System.Func<int, bool> harms, System.Func<Vector3, float> seaAt) =>
        LeakUnder(set, System.Array.FindAll(hull, i => harms(i)), i => seaAt(set.PlaceOf(i)));

    public static (int holes, int leaks, float litres) LeakUnder(Patches set, IReadOnlyList<int> holes, System.Func<int, float> seaOver)
    {
        int leaks = 0;
        float under = 0f;
        for (int k = 0; k < holes.Count; k++)
        {
            int i = holes[k];
            float share = UnderShare(set.PlaceOf(i), set.SizeOf(i), seaOver(i));
            if (share <= 0f) continue;
            leaks++;
            under += share;
        }
        return (holes.Count, leaks, under * Bilge.HoledBy(HoleIsABlowOf));
    }

    public static void Give(Bilge bilge, float litres)
    {
        if (bilge == null || bilge.Hold <= 0f) return;
        bilge.holed = Mathf.Max(0f, bilge.holed - bilge.burnt + litres);
        bilge.burnt = litres;
    }

    public static float UnderShare(Vector3 at, float size, System.Func<Vector3, float> seaAt) => UnderShare(at, size, seaAt(at));

    public static float UnderShare(Vector3 at, float size, float sea) => Mathf.Clamp01((sea - (at.y - size * 0.5f)) / size);

    public const float ThroughReach = 0.3f;

    public static bool IsFloor(Patches set, Patches.Skin skin)
    {
        if (skin.Count == 0 || skin.cols < 2 || skin.rows < 2 || BoatPatches.RoleOf(skin).part != BoatPatches.Part.Other) return false;
        float y = set.PlaceOf(skin.first).y;
        for (int i = skin.first; i < skin.End; i++)
            if (Mathf.Abs(set.PlaceOf(i).y - y) > 1e-3f) return false;
        return true;
    }

    public bool IsFloor(int i) => floors[set.SkinOf(i).index];

    public int Beneath(int i)
    {
        var p = set.PlaceOf(i);
        var skin = set.SkinOf(i);
        float reach = Mathf.Max(ThroughReach, set.SizeOf(i) * 0.75f);
        int best = -1;
        float highest = float.NegativeInfinity;
        for (int j = 0; j < set.Count; j++)
        {
            var q = set.PlaceOf(j);
            if (set.SkinOf(j) == skin || q.y >= p.y - 0.05f || q.y <= highest) continue;
            var s = set.SkinOf(j);
            if (!floors[s.index] && BoatPatches.RoleOf(s).part != BoatPatches.Part.Hull) continue;
            if (new Vector2(q.x - p.x, q.z - p.z).sqrMagnitude > reach * reach) continue;
            highest = q.y;
            best = j;
        }
        return best;
    }

    public bool Drops(Vector3 at, float size)
    {
        float reach = Mathf.Max(size * 0.5f, 0.01f);
        int under = 0;
        for (int i = 0; i < set.Count; i++)
        {
            if (!IsFloor(i)) continue;
            var q = set.PlaceOf(i);
            if (Mathf.Abs(q.y - at.y) > 0.3f || new Vector2(q.x - at.x, q.z - at.z).magnitude > reach) continue;
            if (!Harms(i)) return false;
            under++;
        }
        return under > 0;
    }

    public bool MastDown(int m) => harm.MastDown(m);

    public float SailLost(int m) => harm.SailLost(m);

    public int HullBurnt => harm.HullBurnt;
}
