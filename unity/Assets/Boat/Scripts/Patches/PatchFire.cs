using System.Collections.Generic;
using UnityEngine;

// What starts a fire on a thing's patches and what puts it out (X14, D38; the user's four): a torch or lantern held to a patch heats it slowly (HoldFlame, torchHeat a second: a dry plank in seconds, a damp one only after its damp is driven off, a soaked one never); a lantern dropped heats where it breaks at once and its oil burns there a while (DropLantern); a strike heats the masthead (Strike: B290 calls it where the bolt lands), and a bolt down a mast (Bolt, X24) breaks each patch on its path, three patches wide on the side toward where it was aimed, from the head down to the deck, that is damp or wetter, warms each dry or pitched one (pitch catches from it), breaks the top metre all round when the head is soaked (the masthead blown off) and heats the head; the cooking fire is safe on its hearth until the boat rolls past spillRoll, and then its embers spill (CookingFire); a pitch or oil pot spilt coats the patches round it (SpillPitch: pitch burns on a soaked patch and one bucket does not put it out), alight or not. Put out by water: a bucket (PatchWeather.Bucket), a crest aboard (PatchWeather.Crest), rain by its rate on a burning patch open to the sky (rainDouses seconds of full rain). The signs a fire gives before it spreads, smoke, glow, flame and steam, are SignOf. No new button: what a hand holds decides (D7), Unity's half. Every number is the file's (PatchRules). Plain C#, built in the core.
public sealed class PatchFire
{
    public enum Sign : byte { None, Smoke, Glow, Flame, Steam }

    struct Pool
    {
        public int[] patches;
        public float perSecond;
        public int stepsLeft;
    }

    public sealed class Hearth
    {
        public readonly Vector3 at;
        public bool Lit { get; internal set; }
        public bool Spilt { get; internal set; }
        public float SpiltAtRoll { get; internal set; } = float.NaN;

        internal Hearth(Vector3 at) => this.at = at;
    }

    public readonly Patches set;
    public readonly PatchWeather weather;
    readonly List<Pool> pools = new();
    readonly List<Hearth> hearths = new();
    readonly int[] rainOn;

    public PatchFire(PatchWeather weather)
    {
        this.weather = weather;
        set = weather.set;
        rainOn = new int[set.Count];
    }

    PatchRules R => set.Rules;

    public List<int> Within(Vector3 at, float reach)
    {
        var found = new List<int>();
        float reach2 = reach * reach;
        for (int i = 0; i < set.Count; i++)
            if ((set.PlaceOf(i) - at).sqrMagnitude <= reach2) found.Add(i);
        return found;
    }

    void Burn(List<int> patches, float atOnce, float perSecond, float seconds)
    {
        foreach (int i in patches) set.Heat(i, atOnce);
        int steps = Mathf.RoundToInt(seconds / set.StepSeconds);
        if (steps > 0 && perSecond > 0f && patches.Count > 0) pools.Add(new Pool { patches = patches.ToArray(), perSecond = perSecond, stepsLeft = steps });
    }

    public void HoldFlame(int i) => set.Heat(i, R[PatchRule.TorchHeat] * set.StepSeconds);

    public int DropLantern(Vector3 at)
    {
        var hit = Within(at, R[PatchRule.LanternReach]);
        Burn(hit, R[PatchRule.LanternHeat], R[PatchRule.LanternPool], R[PatchRule.LanternBurns]);
        return hit.Count;
    }

    public int Strike(Vector3 at)
    {
        var hit = Within(at, R[PatchRule.StrikeReach]);
        Burn(hit, R[PatchRule.StrikeHeat], 0f, 0f);
        return hit.Count;
    }

    public readonly struct BoltMark
    {
        public readonly int broken, warmed, topBroken, heated;
        public readonly bool soaked;

        public BoltMark(int broken, int warmed, int topBroken, int heated, bool soaked)
        {
            this.broken = broken;
            this.warmed = warmed;
            this.topBroken = topBroken;
            this.heated = heated;
            this.soaked = soaked;
        }
    }

    public BoltMark Bolt(Patches.Skin mast, Vector3 head, Vector3 toward, float downTo = float.NegativeInfinity)
    {
        int cols = mast.cols, width = Mathf.Clamp(Mathf.RoundToInt(R[PatchRule.PathWidth]), 1, cols), middle = Facing(mast, toward);
        var burstsFrom = (Wetness)Mathf.Clamp(Mathf.RoundToInt(R[PatchRule.BurstsFrom]), (int)Wetness.Damp, (int)Wetness.Soaked);
        int truck = mast.At(middle, mast.rows - 1);
        bool soaked = truck >= 0 && set.WetnessOf(truck) == Wetness.Soaked;
        int broken = 0, warmed = 0, top = 0;
        for (int row = mast.rows - 1; row >= 0; row--)
            for (int k = 0; k < width; k++)
            {
                int c = middle + k - width / 2;
                c = mast.wraps ? (c % cols + cols) % cols : Mathf.Clamp(c, 0, cols - 1);
                int i = mast.At(c, row);
                if (i < 0 || set.Broken(i) || set.PlaceOf(i).y < downTo) continue;
                bool bursts = set.WetnessOf(i) >= burstsFrom && !set.Pitched(i);
                if (bursts && set.Break(i)) broken++;
                else if (!bursts)
                {
                    set.Heat(i, R[PatchRule.PathHeat]);
                    warmed++;
                }
            }
        if (soaked)
        {
            int rows = Mathf.Clamp(Mathf.RoundToInt(R[PatchRule.TopBursts] / Mathf.Max(1e-3f, set.SizeOf(mast.first))), 0, mast.rows);
            for (int row = mast.rows - rows; row < mast.rows; row++)
                for (int c = 0; c < cols; c++)
                {
                    int i = mast.At(c, row);
                    if (i >= 0 && set.Break(i)) top++;
                }
        }
        return new BoltMark(broken + top, warmed, top, Strike(head), soaked);
    }

    int Facing(Patches.Skin mast, Vector3 toward)
    {
        if (mast.cols <= 1 || mast.Count == 0) return 0;
        var axis = Vector3.zero;
        int n = 0;
        for (int c = 0; c < mast.cols; c++)
        {
            int i = mast.At(c, 0);
            if (i < 0) continue;
            axis += set.PlaceOf(i);
            n++;
        }
        axis /= Mathf.Max(1, n);
        var way = new Vector3(toward.x, 0f, toward.z);
        int best = 0;
        float most = float.MinValue;
        for (int c = 0; c < mast.cols; c++)
        {
            int i = mast.At(c, 0);
            if (i < 0) continue;
            var off = set.PlaceOf(i) - axis;
            float d = off.x * way.x + off.z * way.z;
            if (d <= most) continue;
            most = d;
            best = c;
        }
        return best;
    }

    public int SpillPitch(Vector3 at, bool alight)
    {
        var hit = Within(at, R[PatchRule.PitchReach]);
        foreach (int i in hit) set.Pitch(i);
        if (alight) Burn(hit, R[PatchRule.LanternHeat], R[PatchRule.LanternPool], R[PatchRule.LanternBurns]);
        return hit.Count;
    }

    public Hearth LightCookingFire(Vector3 at)
    {
        var h = new Hearth(at) { Lit = true };
        hearths.Add(h);
        return h;
    }

    public void PutOut(Hearth h) => h.Lit = false;

    public bool Roll(float rollDegrees)
    {
        bool any = false;
        foreach (var h in hearths)
        {
            if (!h.Lit || h.Spilt || Mathf.Abs(rollDegrees) <= R[PatchRule.SpillRoll]) continue;
            h.Spilt = true;
            h.Lit = false;
            h.SpiltAtRoll = Mathf.Abs(rollDegrees);
            Burn(Within(h.at, R[PatchRule.CookReach]), R[PatchRule.CookHeat], R[PatchRule.CookPool], R[PatchRule.CookBurns]);
            any = true;
        }
        return any;
    }

    public void Step(in PatchAir air)
    {
        float rain = air.rain;
        for (int k = pools.Count - 1; k >= 0; k--)
        {
            var p = pools[k];
            float each = p.perSecond * set.StepSeconds;
            foreach (int i in p.patches) set.Heat(i, each);
            if (--p.stepsLeft <= 0) pools.RemoveAt(k);
            else pools[k] = p;
        }
        if (rain > 0f)
        {
            weather.Reshelter();
            int add = Mathf.Max(1, Mathf.RoundToInt(Mathf.Clamp01(rain) * set.StepSeconds * 1000f)), outAt = Mathf.RoundToInt(R[PatchRule.RainDouses] * 1000f);
            for (int i = 0; i < set.Count; i++)
            {
                if (!set.Burning(i) || !weather.OpenToRain(i))
                {
                    rainOn[i] = 0;
                    continue;
                }
                if ((rainOn[i] += add) < outAt) continue;
                set.Douse(i);
                rainOn[i] = 0;
            }
        }
        weather.Step(air);
    }

    public int Pools => pools.Count;

    public Sign SignOf(int i) =>
        set.Burning(i) ? Sign.Flame
        : set.Steams(i) ? Sign.Steam
        : set.BurntThrough(i) ? Sign.None
        : set.Glows(i) ? Sign.Glow
        : set.Smokes(i) ? Sign.Smoke
        : Sign.None;
}
