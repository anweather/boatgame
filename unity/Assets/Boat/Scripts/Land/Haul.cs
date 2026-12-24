using System.Collections.Generic;
using UnityEngine;

// Timber and resin from the forest island (B152), as numbers: where each timber log lies (beside its windfall on the logs' slope above the cove), how fast its holders go (one drags it slowly, two lift it, swimming with it), where it sits between their hands or trails behind one, the line it is towed astern on, the resin a resin tree gives (counted on the flax's list of pulls), and the village's shore it is brought to. Plain arithmetic for the core; LooseThings and Tow use it in play.
public static class Haul
{
    public const int FirstTimber = 70, MostTimber = ForestTrees.MostLogs, ResinFirst = 1000, ResinLumps = 3, NutFirst = 20000;
    public const float TimberLength = 6f, TimberRadius = 0.3f, TimberMass = 240f, ResinMass = 0.4f, ResinSize = 0.14f;
    public const float FishLength = 0.48f, FishThick = 0.12f, FishMass = 1.3f, NutMass = 1.5f;
    public const float Dragged = 0.3f, Lifted = 0.75f, SwumWith = 0.6f, ApartMost = 3f, TakeReach = 1.6f;
    public const float TowLine = 5f, TiesWithin = 3f, LineStiff = 3000f, LineDamp = 900f, LineFar = 30f;
    public const int Samples = 8;
    public const float StillBelow = 0.1f, StillFor = 2f;
    public const float Beside = 0.5f, VillageShore = 90f, Ashore = 0.2f, ResinHeight = 1.4f, ResinReach = 1.5f;

    public struct Lying
    {
        public Vector3 middle, along;
    }

    public static float Pace(int holders, bool swimming)
    {
        if (holders <= 0) return 1f;
        if (swimming) return SwumWith;
        return holders >= 2 ? Lifted : Dragged;
    }

    public static bool IsResin(int stand) => stand >= ResinFirst && stand < NutFirst;

    public static bool IsNut(int stand) => stand >= NutFirst && stand < FoundThings.FirstPlace;

    public static int ResinStand(int tree) => ResinFirst + tree;

    public static int Lumps(int stand, int bundles) => IsNut(stand) || FoundThings.Kept(stand) ? 1 : IsResin(stand) ? ResinLumps : bundles;

    public static List<Lying> Timber(IslandPlan plan, List<ForestTrees.Tree> windfalls)
    {
        var lying = new List<Lying>();
        if (plan == null || windfalls == null) return lying;
        int n = plan.GridPoints(out float step);
        var drawn = new Dictionary<int, float>();
        foreach (var w in windfalls)
        {
            if (w.kind != ForestTrees.Kind.Windfall || lying.Count >= MostTimber) continue;
            var a = new Vector2(w.foot.x, w.foot.z) + plan.centre;
            var b = new Vector2(w.tip.x, w.tip.z) + plan.centre;
            var low = w.foot.y <= w.tip.y ? a : b;
            var high = low == a ? b : a;
            var along = (high - low).normalized;
            var across = new Vector2(-along.y, along.x);
            float off = w.Across * 0.5f + TimberRadius + Beside;
            float room = Mathf.Max(0.5f, w.height - TimberLength - 0.5f);
            Lying best = default;
            float bestHover = float.MaxValue;
            for (int side = -1; side <= 1; side += 2)
                for (float start = 0.5f; start <= room; start += 1.5f)
                {
                    var from = low + along * start + across * (off * side);
                    var lay = Laid(plan, from, from + along * TimberLength, n, step, drawn, out float hover);
                    if (hover >= bestHover) continue;
                    bestHover = hover;
                    best = lay;
                }
            lying.Add(best);
        }
        return lying;
    }

    static Lying Laid(IslandPlan plan, Vector2 from, Vector2 to, int n, float step, Dictionary<int, float> drawn, out float hover)
    {
        var lay = LaidOnce(plan, from, to, n, step, drawn, out hover);
        float flat = new Vector2(lay.along.x, lay.along.z).magnitude;
        return LaidOnce(plan, from, from + (to - from).normalized * (TimberLength * flat), n, step, drawn, out hover);
    }

    static Lying LaidOnce(IslandPlan plan, Vector2 from, Vector2 to, int n, float step, Dictionary<int, float> drawn, out float hover)
    {
        var ground = new float[Samples + 1];
        for (int k = 0; k <= Samples; k++) ground[k] = plan.DrawnAt(Vector2.Lerp(from, to, k / (float)Samples), n, step, drawn) + TimberRadius;
        float hf = ground[0], ht = ground[Samples], lift = 0f;
        for (int k = 1; k < Samples; k++) lift = Mathf.Max(lift, ground[k] - Mathf.Lerp(hf, ht, k / (float)Samples));
        hover = 0f;
        for (int k = 0; k <= Samples; k++) hover = Mathf.Max(hover, Mathf.Lerp(hf, ht, k / (float)Samples) + lift - ground[k]);
        var p = new Vector3(from.x, hf + lift, from.y);
        var q = new Vector3(to.x, ht + lift, to.y);
        var dir = (q - p).normalized;
        return new Lying { middle = p + dir * (TimberLength * 0.5f), along = dir };
    }

    public static Vector3 Hands(Vector3 eyes, float yaw, bool swimming)
    {
        float r = yaw * Mathf.Deg2Rad;
        var flat = new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
        var right = new Vector3(flat.z, 0f, -flat.x);
        return eyes + right * 0.35f + flat * 0.15f - Vector3.up * (swimming ? 0.3f : 0.75f);
    }

    public static Vector3 Trail(Vector3 hands, Vector3 farWas, float length)
    {
        var to = farWas - hands;
        if (to.sqrMagnitude < 1e-6f) to = Vector3.back;
        return hands + to.normalized * length;
    }

    public static void Between(Vector3 held, Vector3 other, float length, out Vector3 middle, out Vector3 along)
    {
        along = other - held;
        if (along.sqrMagnitude < 1e-6f) along = Vector3.forward;
        along.Normalize();
        middle = held + along * (length * 0.5f);
    }

    public static bool TooFar(Vector3 a, Vector3 b) => (a - b).magnitude > TimberLength + ApartMost;

    public static float Waits(float apart, bool otherBehind)
    {
        if (!otherBehind) return 1f;
        return Mathf.Lerp(1f, 0.2f, Mathf.Clamp01((apart - TimberLength) / ApartMost));
    }

    public static (bool log, bool boat) TowPulls(bool keeper, bool runsBoat) => (keeper, runsBoat);

    public static float LinePull(float apart, float closing)
    {
        float stretch = apart - TowLine;
        if (stretch <= 0f) return 0f;
        return Mathf.Max(0f, stretch * LineStiff + closing * LineDamp);
    }

    public static bool AtTheVillage(Vector3 at, Vector3 hearth, float sea) => at.y > sea + Ashore && new Vector2(at.x - hearth.x, at.z - hearth.z).magnitude < VillageShore;
}
