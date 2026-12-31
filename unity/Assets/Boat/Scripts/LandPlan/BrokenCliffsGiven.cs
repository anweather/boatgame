// The squares an island's broken cliffs give back to its ground (brief 694): one beside a brook under whose turf the rock is whole and has kept its old height everywhere needs no rock drawn in it, so the ground's own fine skin, which has the brook's bed in it, has it for itself.
using System.Collections.Generic;
using UnityEngine;

public interface IGivesBack
{
    bool WholeUnder(int i, int j);
    void GiveBack(IReadOnlyCollection<(int i, int j)> squares);
}

public sealed partial class BrokenCliffs
{
    const int GivenLooks = 6;
    static readonly float[] GivenDepths = { 0.5f, 1f, 1.7f, 2.6f, 3.8f, 5.2f, 7f, 9f, 12f };

    public bool WholeUnder(int i, int j)
    {
        var seen = MySeen();
        for (int k = 0; k <= GivenLooks * GivenLooks + 2 * GivenLooks; k++)
        {
            float x = (i + k % (GivenLooks + 1) / (float)GivenLooks) * step - half, z = (j + k / (GivenLooks + 1) / (float)GivenLooks) * step - half, ground = Drawn(x, z);
            if (InHole(x, z) && Mathf.Abs(Top(x, z, seen) - ground) > ChangedBy) return false;
            foreach (float deep in GivenDepths)
                if (At(new Vector3(x, ground - deep, z), seen, out _) == RockSide.Air) return false;
        }
        return true;
    }

    public void GiveBack(IReadOnlyCollection<(int i, int j)> squares)
    {
        foreach (var (i, j) in squares)
        {
            int k = j * (n - 1) + i;
            if (hole[k]) holes--;
            hole[k] = false;
        }
    }
}
