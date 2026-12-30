using System.Collections.Generic;
using UnityEngine;

// Fire between things that move against each other (#1592): a raft's own dry parts, the things lying on her or in a hand, another boat drifted alongside. Each is a set of patches (D38) with the places its patches stand at now (Burning.Now). A burning patch warms the patches of another part within reach by its material's own heat, twice as much upward, half downward, more downwind and less upwind; between two things no patch is warmed faster than a torch held to it would warm it, so there is always smoke first. A torch warms what its flame reaches, the flame leaning downwind; water thrown lands on the nearest thing alight before whoever throws it. No roll; run by the machine that works the patches out. Plain C#, built in the core.
public abstract class BurningThing
{
    public readonly Patches set;
    public readonly PatchWeather weather;
    public readonly PatchFire fire;
    public readonly Vector3[] now;
    public Vector3 at;
    public Quaternion turn = Quaternion.identity;

    protected BurningThing(Patches set)
    {
        this.set = set;
        weather = new PatchWeather(set);
        fire = new PatchFire(weather);
        now = new Vector3[set.Count];
    }

    public abstract Vector3 LocalNow(int i);

    public virtual bool There(int i) => !set.Open(i);

    public virtual float Feels(int i, Vector3 way) => 1f;

    public void Place(Vector3 at, Quaternion turn)
    {
        this.at = at;
        this.turn = turn;
        for (int i = 0; i < now.Length; i++) now[i] = at + turn * LocalNow(i);
    }

    public bool Hot
    {
        get
        {
            if (set.BurningCount > 0) return true;
            for (int i = 0; i < set.Count; i++)
                if (set.Smokes(i)) return true;
            return false;
        }
    }

    public int Douse(Vector3 world, float wide)
    {
        int wet = 0;
        for (int i = 0; i < now.Length; i++)
        {
            if (!There(i) || (now[i] - world).sqrMagnitude > wide * wide) continue;
            set.Douse(i);
            wet++;
        }
        return wet;
    }

    public void DouseAll()
    {
        for (int i = 0; i < now.Length; i++)
            if (There(i)) set.Douse(i);
    }
}

public static class FireAcross
{
    public const float Within = 0.75f, Alongside = 1.6f, Share = 0.5f, Downwind = 3f, Upwind = 0.3f, FreshWind = 9f;
    public const float TorchReach = 0.6f, Lean = 0.12f, LeanMost = 0.8f;

    public static float ByWind(Vector3 way, Vector3 wind)
    {
        float speed = wind.magnitude, far = way.magnitude;
        if (speed < 1e-4f || far < 1e-4f) return 1f;
        float along = Vector3.Dot(way, wind) / (speed * far);
        return Mathf.Lerp(1f, along >= 0f ? Mathf.Lerp(1f, Downwind, along) : Mathf.Lerp(1f, Upwind, -along), Mathf.Clamp01(speed / FreshWind));
    }

    static float Upward(Vector3 way)
    {
        float up = way.y / Mathf.Max(way.magnitude, 1e-4f);
        return up > 0f ? 1f + up : 1f + 0.5f * up;
    }

    static bool Takes(BurningThing to, int j) => to.There(j) && !to.set.Burning(j);

    public static void AmongParts(BurningThing thing, Vector3 wind)
    {
        var set = thing.set;
        if (set.BurningCount == 0) return;
        for (int i = 0; i < set.Count; i++)
        {
            if (!set.Burning(i)) continue;
            var skin = set.SkinOf(i);
            float give = skin.material.heatOut * set.DialsOf(skin).spreads * set.StepSeconds * Share;
            for (int j = 0; j < set.Count; j++)
            {
                var way = thing.now[j] - thing.now[i];
                float far2 = way.sqrMagnitude;
                if (far2 >= Within * Within || set.SkinOf(j) == skin || !Takes(thing, j)) continue;
                set.Heat(j, give * (1f - Mathf.Sqrt(far2) / Within) * Upward(way) * ByWind(way, wind) * thing.Feels(j, way));
            }
        }
    }

    public static bool Warm(IReadOnlyList<Vector3> flames, float heatOut, BurningThing to, Vector3 wind, float reach = Alongside)
    {
        if (flames.Count == 0) return false;
        bool any = false;
        float step = to.set.StepSeconds, most = to.set.Rules[PatchRule.TorchHeat] * step, give = heatOut * step * Share;
        for (int j = 0; j < to.set.Count; j++)
        {
            if (!Takes(to, j)) continue;
            float sum = 0f;
            for (int f = 0; f < flames.Count && sum < most; f++)
            {
                var way = to.now[j] - flames[f];
                float far2 = way.sqrMagnitude;
                if (far2 < reach * reach) sum += give * (1f - Mathf.Sqrt(far2) / reach) * Upward(way) * ByWind(way, wind);
            }
            if (sum <= 0f) continue;
            to.set.Heat(j, Mathf.Min(sum, most));
            any = true;
        }
        return any;
    }

    public static void Flames(BurningThing thing, List<Vector3> into, out float heatOut)
    {
        into.Clear();
        heatOut = 0f;
        var set = thing.set;
        if (set.BurningCount == 0) return;
        for (int i = 0; i < set.Count; i++)
        {
            if (!set.Burning(i)) continue;
            into.Add(thing.now[i]);
            heatOut = Mathf.Max(heatOut, set.SkinOf(i).material.heatOut);
        }
    }

    public static void Flames(Patches set, System.Func<int, Vector3> at, List<Vector3> into, out float heatOut)
    {
        into.Clear();
        heatOut = 0f;
        if (set.BurningCount == 0) return;
        for (int i = 0; i < set.Count; i++)
        {
            if (!set.Burning(i)) continue;
            into.Add(at(i));
            heatOut = Mathf.Max(heatOut, set.SkinOf(i).material.heatOut);
        }
    }

    public static Vector3 Leaning(Vector3 wind) => Vector3.ClampMagnitude(new Vector3(wind.x, 0f, wind.z) * Lean, LeanMost);

    public static int HoldTorch(BurningThing to, Vector3 head, Vector3 wind)
    {
        int held = 0;
        var tip = head + Leaning(wind);
        for (int i = 0; i < to.now.Length; i++)
        {
            if (!Takes(to, i) || (Grips.Nearest(head, tip, to.now[i]) - to.now[i]).sqrMagnitude > TorchReach * TorchReach) continue;
            to.fire.HoldFlame(i);
            held++;
        }
        return held;
    }

    public const float ThrownFrom = 1.1f, HalfTurn = 75f;

    public static bool Aimed(IReadOnlyList<BurningThing> things, Vector3 feet, Vector3 look, float reach, out Vector3 on)
    {
        on = default;
        var from = feet + Vector3.up * ThrownFrom;
        look.y = 0f;
        float best = float.MaxValue;
        foreach (var t in things)
        {
            for (int i = 0; i < t.now.Length; i++)
            {
                bool burns = t.set.Burning(i);
                if (!burns && !t.set.Smokes(i)) continue;
                var way = t.now[i] - from;
                float far = way.magnitude;
                var flat = new Vector3(way.x, 0f, way.z);
                if (far > reach || flat.magnitude > 0.4f && Vector3.Angle(flat, look) > HalfTurn) continue;
                float rank = far + (burns ? 0f : reach);
                if (rank >= best) continue;
                best = rank;
                on = t.now[i];
            }
        }
        return best < float.MaxValue;
    }

    public static int Splash(IReadOnlyList<BurningThing> things, Vector3 on, float wide)
    {
        int wet = 0;
        foreach (var t in things) wet += t.Douse(on, wide);
        return wet;
    }
}
