// The bell's rope as plain sums: the capstan on deck that hands walk round to heave, and hold back by standing at its bars; its brake that holds until a hand lifts it; and the rope's wear where it lies over the block at the yard's end. The deeper the bell the heavier she hangs, for the air in her is smaller; air sent down makes her lighter to heave. A rope that stands still wears in one place, faster in a swell: strands stand up, one cracks, then it parts; a metre heaved or let out lays a sound place over the block.
using UnityEngine;

public sealed class BellRope
{
    public const float Heavy = 2.6f, OutOfWater = 0.3f, HandHeaves = 1.75f, Walks = 0.6f, SpareTells = 2.2f, Fastest = 1.7f, RunsAt = 0.75f, HeldBack = 0.36f, Quickens = 2.2f;
    public const float Longest = 46f, WearEvery = 0.5f, WearsCalm = 0.0016f, WearsSwell = 0.013f, FraysAt = 0.4f, CracksAt = 0.75f;

    public float paid, going, load;
    public bool parted;
    public readonly float[] wear = new float[(int)(Longest / WearEvery) + 2];

    public static float Weight(float rim, float air, float goods)
    {
        float under = Mathf.Clamp01(rim / BellAir.High);
        return Heavy + goods + OutOfWater * (1f - under) - air * under;
    }

    int Place => Mathf.Clamp((int)(paid / WearEvery), 0, wear.Length - 1);

    public float Worn => wear[Place];

    public float WantsToGo(float weight, float hands, int back, bool lifted)
    {
        if (hands > 0f && !lifted) return -Walks * Mathf.Clamp(SpareTells * (1f - weight / (HandHeaves * hands)), 0f, Fastest);
        if (!lifted) return 0f;
        float free = RunsAt * Mathf.Max(0f, weight);
        if (hands > 0f) return free * Mathf.Clamp01(1f - hands * HandHeaves / Mathf.Max(0.1f, weight));
        return back > 0 ? Mathf.Min(free, HeldBack) : free;
    }

    public void Step(float dt, float weight, float hands, int back, bool lifted, float swell)
    {
        if (parted) return;
        float want = WantsToGo(weight, hands, back, lifted);
        going = Mathf.MoveTowards(going, want, (want == 0f || Mathf.Abs(want) < Mathf.Abs(going) ? 3f : 1f) * Quickens * dt * 0.5f);
        paid = Mathf.Clamp(paid + going * dt, 0f, Longest);
        if (paid <= 0f && going < 0f) going = 0f;
        load = weight;
        if (swell >= 0f) wear[Place] += (WearsCalm + WearsSwell * swell * swell) * Mathf.Max(0f, weight) * dt;
        if (Worn >= 1f) parted = true;
    }
}
