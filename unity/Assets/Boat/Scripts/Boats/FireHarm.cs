using System.Collections.Generic;
using UnityEngine;

// What a boat's burnt patches do to her, after their warning (X16, D24, D38): it watches when each patch first smokes, and a patch burnt through harms her only HarmAfter after that (a broken one at once): her hull's holes leak into the bilge while the sea is over them, a sail's burnt share is taken from its area, and a mast burnt through all round at any height falls. Run by BoatFire in the core and on her own patches in play (PatchesShown), every machine on its copy, the water let in by the machine that runs her (Seen, #1575, #1362). Plain C#, built in the core.
public sealed class FireHarm
{
    public readonly Patches set;
    public readonly Sail[] sails;

    readonly int[] hull;
    readonly int[][] sailPatches;
    readonly Patches.Skin[] masts;
    readonly float[] smokedAt;
    readonly PatchChanges changes;
    readonly List<int> changed = new();
    readonly bool[] down;
    readonly double[] fellAt;

    public double FirstSmoke { get; private set; } = -1.0;
    public int Holes { get; private set; }
    public int Leaks { get; private set; }
    public float HoleLitres { get; private set; }
    public float Seconds => (float)set.Seconds;
    public float HarmAfter => set.Rules[PatchRule.HarmAfter];
    public int MastCount => masts.Length;

    public FireHarm(Patches set, Sail[] sails, int mastCount = 0)
    {
        this.set = set;
        this.sails = sails ?? new Sail[0];
        smokedAt = new float[set.Count];
        System.Array.Fill(smokedAt, -1f);
        changes = set.Follow();
        int count = Mathf.Max(1, Mathf.Max(this.sails.Length, mastCount));
        var bySail = new List<int>[count];
        for (int m = 0; m < count; m++) bySail[m] = new List<int>();
        masts = new Patches.Skin[count];
        foreach (var skin in set.Skins)
        {
            var (part, mast) = BoatPatches.RoleOf(skin);
            if (part == BoatPatches.Part.Sail && mast < count)
                for (int i = skin.first; i < skin.End; i++) bySail[mast].Add(i);
            else if (part == BoatPatches.Part.Mast && mast < count) masts[mast] = skin;
        }
        hull = BoatFire.HullOf(set);
        sailPatches = new int[count][];
        for (int m = 0; m < count; m++) sailPatches[m] = bySail[m].ToArray();
        down = new bool[count];
        fellAt = new double[count];
        System.Array.Fill(fellAt, -1.0);
    }

    public void Watch()
    {
        float now = Seconds;
        foreach (int i in changes.Take(changed))
        {
            if (smokedAt[i] >= 0f || !set.Smokes(i) && !set.Caught(i)) continue;
            smokedAt[i] = now;
            if (FirstSmoke < 0.0) FirstSmoke = now;
        }
    }

    public float SmokedAt(int i) => smokedAt[i];

    public bool Harms(int i) => set.Broken(i) || set.BurntThrough(i) && smokedAt[i] >= 0f && Seconds - smokedAt[i] >= HarmAfter;

    public void Harm(Bilge bilge, System.Func<Vector3, float> seaAt) => Take(bilge, BoatFire.Leak(set, hull, Harms, seaAt));

    public void HarmUnder(Bilge bilge, SeaOverHoles sea) => Take(bilge, BoatFire.LeakUnder(set, sea.Holes, sea.Over));

    public void Seen(bool runsHer, Bilge bilge, SeaOverHoles sea)
    {
        if (runsHer) HarmUnder(bilge, sea);
        else Rig();
    }

    void Take(Bilge bilge, (int holes, int leaks, float litres) leak)
    {
        (Holes, Leaks, HoleLitres) = leak;
        BoatFire.Give(bilge, HoleLitres);
        Rig();
    }

    public void Rig()
    {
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
            fellAt[m] = set.Seconds;
            if (m < sails.Length && sails[m] != null) sails[m].SplitMast();
        }
    }

    public bool MastDown(int m) => m >= 0 && m < down.Length && down[m];

    public double MastFellAt(int m) => m >= 0 && m < fellAt.Length ? fellAt[m] : -1.0;

    public float SailBurnt(int m)
    {
        if (m < 0 || m >= sailPatches.Length || sailPatches[m].Length == 0) return 0f;
        int burnt = 0;
        foreach (int i in sailPatches[m])
            if (Harms(i)) burnt++;
        return burnt / (float)sailPatches[m].Length;
    }

    public float SailLost(int m) => m >= 0 && m < sails.Length && sails[m] != null ? sails[m].Burnt : 0f;

    public int HullBurnt
    {
        get
        {
            int c = 0;
            foreach (int i in hull)
                if (set.BurntThrough(i)) c++;
            return c;
        }
    }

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
}
