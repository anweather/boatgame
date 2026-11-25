using System.Collections.Generic;
using UnityEngine;

// The weather and the water on a thing's patches (X13, D38), run by the host a patches step at a time: rain wets the patches open to the sky (none of another skin above them but a sail), damp after rainDamps seconds of full rain and soaked after rainSoaks more; the sea soaks every patch under it and its spray damps those just over it (SoakUnder, with the sea's height in the thing's frame at each patch: the hull under the waterline, the deck where a wave comes over the side), the bilge soaks those under its level (SoakUnderLevel: the lower deck from the bottom up), a crest that comes aboard soaks where it lands (Crest; B286 calls it) and a bucket emptied soaks the patches it lands on (Bucket, bucketReach round it); sun and wind dry them a step at a time (Patches.Step with PatchRules.Drying), and nothing dries while it rains. Every number is the file's (PatchRules). Plain C#, built in the core.
public sealed class PatchWeather
{
    public const float ShelterAbove = 0.3f, ShelterCell = 0.3f;

    public readonly Patches set;
    readonly bool[] open;
    readonly int[] rainMs;
    readonly byte[] seen;
    bool anyRain;

    public PatchWeather(Patches set, System.Func<Patches.Skin, bool> shelters = null)
    {
        this.set = set;
        open = OpenToSky(set, shelters ?? (s => s.material.name != PatchMaterial.Canvas.name));
        rainMs = new int[set.Count];
        seen = new byte[set.Count];
    }

    static bool[] OpenToSky(Patches set, System.Func<Patches.Skin, bool> shelters)
    {
        var highest = new Dictionary<(int, int), List<int>>();
        (int, int) Cell(Vector3 p) => (Mathf.FloorToInt(p.x / ShelterCell), Mathf.FloorToInt(p.z / ShelterCell));
        for (int i = 0; i < set.Count; i++)
        {
            if (!shelters(set.SkinOf(i))) continue;
            var k = Cell(set.PlaceOf(i));
            if (!highest.TryGetValue(k, out var list)) highest[k] = list = new List<int>();
            list.Add(i);
        }
        var open = new bool[set.Count];
        for (int i = 0; i < set.Count; i++)
        {
            var p = set.PlaceOf(i);
            bool under = false;
            if (highest.TryGetValue(Cell(p), out var list))
                foreach (int j in list)
                    if (set.SkinOf(j) != set.SkinOf(i) && set.PlaceOf(j).y > p.y + ShelterAbove)
                    {
                        under = true;
                        break;
                    }
            open[i] = !under;
        }
        return open;
    }

    public bool OpenToRain(int i) => open[i];

    public void Step(float rain, float sun, float wind)
    {
        var r = set.Rules;
        if (rain > 0f)
        {
            int add = Mathf.Max(1, Mathf.RoundToInt(Mathf.Clamp01(rain) * set.StepSeconds * 1000f));
            int dampAt = Mathf.RoundToInt(r[PatchRule.RainDamps] * 1000f), soakAt = Mathf.RoundToInt(r[PatchRule.RainSoaks] * 1000f);
            for (int i = 0; i < set.Count; i++)
            {
                if (!open[i]) continue;
                var w = set.WetnessOf(i);
                if ((byte)w != seen[i])
                {
                    seen[i] = (byte)w;
                    rainMs[i] = 0;
                }
                if (w == Wetness.Soaked) continue;
                if ((rainMs[i] += add) < (w == Wetness.Dry ? dampAt : soakAt)) continue;
                set.Wet(i, w + 1);
                seen[i] = (byte)set.WetnessOf(i);
                rainMs[i] = 0;
            }
            anyRain = true;
        }
        else if (anyRain)
        {
            System.Array.Clear(rainMs, 0, rainMs.Length);
            anyRain = false;
        }
        set.Step(rain > 0f ? 0f : r.Drying(sun, wind));
    }

    public int SoakUnder(System.Func<Vector3, float> waterAt, float spray = -1f)
    {
        float band = spray < 0f ? set.Rules[PatchRule.SprayBand] : spray;
        int soaked = 0;
        for (int i = 0; i < set.Count; i++)
        {
            var p = set.PlaceOf(i);
            float over = p.y - waterAt(p);
            if (over <= 0f)
            {
                set.Wet(i, Wetness.Soaked);
                soaked++;
            }
            else if (over <= band) set.Wet(i, Wetness.Damp);
        }
        return soaked;
    }

    public int SoakUnderLevel(float level)
    {
        int soaked = 0;
        for (int i = 0; i < set.Count; i++)
            if (set.PlaceOf(i).y <= level)
            {
                set.Wet(i, Wetness.Soaked);
                soaked++;
            }
        return soaked;
    }

    public int SoakWithin(Vector3 at, float reach)
    {
        int soaked = 0;
        float reach2 = reach * reach;
        for (int i = 0; i < set.Count; i++)
            if ((set.PlaceOf(i) - at).sqrMagnitude <= reach2)
            {
                set.Wet(i, Wetness.Soaked);
                soaked++;
            }
        return soaked;
    }

    public int Crest(Vector3 at, float reach) => SoakWithin(at, reach);

    public int Bucket(Vector3 at) => SoakWithin(at, set.Rules[PatchRule.BucketReach]);

    public ulong Hash()
    {
        ulong h = set.Hash();
        for (int i = 0; i < rainMs.Length; i++)
        {
            h ^= (uint)rainMs[i];
            h *= 1099511628211UL;
        }
        return h;
    }
}
