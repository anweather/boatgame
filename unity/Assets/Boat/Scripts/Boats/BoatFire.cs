using System.Collections.Generic;
using UnityEngine;

// What fire does to a boat (X16, D24, D38; the user: real harm, after warning): her patches (BoatPatches) owned beside her step, stepped at the patches' own pace (PatchFire, PatchWeather), the sea soaking her hull under it and the bilge her lower deck; charring and smoke first, then each patch burnt through harms her no sooner than harmAfter (patches.json) after it first smoked: a hull patch at or under the sea is a hole the bilge takes water by (Bilge.holed, as a blow of HoleIsABlowOf holes: Bilge.HoledBy, times the share of the patch under the sea), one above it only while a crest or her heel puts it under; a sail's burnt patches take their share of its area (Sail.Burn); a mast burnt through all round at any height fails as the lightning's split mast does (Sail.SplitMast); a floor burnt through opens onto the deck below or her hold, never the sea (Beneath), and what is wider than its hole stays on it (Drops). A patch broken (a bolt through wet wood, X24) harms at once, as one burnt through does, its warning the spell's own. She is left crippled or sinking, awash when her bilge is full (Bilge.Swamped), never removed. Plain C#, built in the core.
public sealed class BoatFire
{
    public const float HoleIsABlowOf = 4f;

    public readonly BoatDesign design;
    public readonly Patches set;
    public readonly PatchWeather weather;
    public readonly PatchFire fire;
    public readonly Bilge bilge;
    public readonly Sail[] sails;

    readonly int[] hull;
    readonly int[][] sailPatches;
    readonly Patches.Skin[] masts;
    readonly float[] smokedAt;
    readonly bool[] down, floors;
    float given;

    public double FirstSmoke { get; private set; } = -1.0;
    public int Holes { get; private set; }
    public int Leaks { get; private set; }
    public float HoleLitres { get; private set; }
    public float Seconds => (float)set.Seconds;
    public float HarmAfter => set.Rules[PatchRule.HarmAfter];

    public BoatFire(BoatDesign design, Patches set, Bilge bilge, Sail[] sails)
    {
        this.design = design;
        this.set = set;
        this.bilge = bilge;
        this.sails = sails ?? new Sail[0];
        weather = new PatchWeather(set);
        fire = new PatchFire(weather);
        smokedAt = new float[set.Count];
        System.Array.Fill(smokedAt, -1f);
        var bySail = new List<int>[Mathf.Max(1, this.sails.Length)];
        for (int m = 0; m < bySail.Length; m++) bySail[m] = new List<int>();
        masts = new Patches.Skin[bySail.Length];
        foreach (var skin in set.Skins)
        {
            var (part, mast) = BoatPatches.RoleOf(skin);
            if (part == BoatPatches.Part.Sail && mast < bySail.Length)
                for (int i = skin.first; i < skin.End; i++) bySail[mast].Add(i);
            else if (part == BoatPatches.Part.Mast && mast < masts.Length) masts[mast] = skin;
        }
        hull = HullOf(set);
        sailPatches = new int[bySail.Length][];
        for (int m = 0; m < bySail.Length; m++) sailPatches[m] = bySail[m].ToArray();
        down = new bool[masts.Length];
        floors = new bool[set.Skins.Count];
        foreach (var skin in set.Skins) floors[skin.index] = IsFloor(set, skin);
    }

    public static System.Func<Vector3, float> StillSea(float level, float heelDegrees) =>
        at => level + at.x * Mathf.Tan(heelDegrees * Mathf.Deg2Rad);

    public float BilgeLevel => bilge == null || bilge.Water <= 1e-5f ? float.NegativeInfinity : bilge.Floored ? bilge.FloorY + bilge.Depth : bilge.Surface.height;

    public void Step(float rain, float sun, float wind, float heelDegrees, System.Func<Vector3, float> seaAt, float spray = -1f)
    {
        fire.Roll(heelDegrees);
        weather.SoakUnder(seaAt, spray);
        float level = BilgeLevel;
        if (!float.IsNegativeInfinity(level)) weather.SoakUnderLevel(level);
        fire.Step(rain, sun, wind);
        Watch();
        Harm(seaAt);
    }

    void Watch()
    {
        float now = Seconds;
        for (int i = 0; i < smokedAt.Length; i++)
        {
            if (smokedAt[i] >= 0f || !set.Smokes(i) && !set.Caught(i)) continue;
            smokedAt[i] = now;
            if (FirstSmoke < 0.0) FirstSmoke = now;
        }
    }

    public float SmokedAt(int i) => smokedAt[i];

    public bool Harms(int i) => set.Broken(i) || set.BurntThrough(i) && smokedAt[i] >= 0f && Seconds - smokedAt[i] >= HarmAfter;

    public void Harm(System.Func<Vector3, float> seaAt)
    {
        var (holes, leaks, litres) = Leak(set, hull, Harms, seaAt);
        Holes = holes;
        Leaks = leaks;
        HoleLitres = litres;
        given = Give(bilge, given, litres);
        for (int m = 0; m < sails.Length && m < sailPatches.Length; m++)
        {
            var list = sailPatches[m];
            if (list.Length == 0 || sails[m] == null) continue;
            int burnt = 0;
            foreach (int i in list)
                if (Harms(i)) burnt++;
            sails[m].Burn(burnt / (float)list.Length);
        }
        for (int m = 0; m < masts.Length; m++)
        {
            if (down[m] || masts[m] == null || !BurntRound(masts[m])) continue;
            down[m] = true;
            if (m < sails.Length && sails[m] != null) sails[m].SplitMast();
        }
    }

    public static int[] HullOf(Patches set)
    {
        var hulls = new List<int>();
        foreach (var skin in set.Skins)
            if (BoatPatches.RoleOf(skin).part == BoatPatches.Part.Hull)
                for (int i = skin.first; i < skin.End; i++) hulls.Add(i);
        return hulls.ToArray();
    }

    public static (int holes, int leaks, float litres) Leak(Patches set, int[] hull, System.Func<int, bool> harms, System.Func<Vector3, float> seaAt)
    {
        int holes = 0, leaks = 0;
        float under = 0f;
        foreach (int i in hull)
        {
            if (!harms(i)) continue;
            holes++;
            float share = UnderShare(set.PlaceOf(i), set.SizeOf(i), seaAt);
            if (share <= 0f) continue;
            leaks++;
            under += share;
        }
        return (holes, leaks, under * Bilge.HoledBy(HoleIsABlowOf));
    }

    public static float Give(Bilge bilge, float given, float litres)
    {
        if (bilge == null || bilge.Hold <= 0f) return given;
        bilge.holed = Mathf.Max(0f, bilge.holed - given + litres);
        return litres;
    }

    public static float UnderShare(Vector3 at, float size, System.Func<Vector3, float> seaAt) => Mathf.Clamp01((seaAt(at) - (at.y - size * 0.5f)) / size);

    bool BurntRound(Patches.Skin mast)
    {
        for (int r = 0; r < mast.rows; r++)
        {
            bool round = true;
            for (int c = 0; c < mast.cols && round; c++)
            {
                int i = mast.At(c, r);
                round = i >= 0 && Harms(i);
            }
            if (round) return true;
        }
        return false;
    }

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

    public bool MastDown(int m) => m >= 0 && m < down.Length && down[m];

    public float SailLost(int m) => m >= 0 && m < sails.Length && sails[m] != null ? sails[m].Burnt : 0f;

    public int HullBurnt => CountOf(hull, set.BurntThrough);

    static int CountOf(int[] list, System.Func<int, bool> which)
    {
        int c = 0;
        foreach (int i in list)
            if (which(i)) c++;
        return c;
    }
}
