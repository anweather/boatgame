// The squares an island's broken cliffs give back to its ground (brief 694): beside a brook the ground's own fine skin, which has the brook's bed in it, has a square for itself wherever the rock in it stands about where the old turf does (About) and the edge between it and the next square that stays the rock's is whole, on top but for what the skin can sink by there, and as deep as one could look in under it (WholeAlong). In the squares the rock keeps the brook has its bed cut into whatever lies on top (CutBed), turf or fallen stone, in every form fine enough to show it.
using System.Collections.Generic;
using UnityEngine;

public interface IGivesBack
{
    bool About(int i, int j, float within);
    bool WholeAlong(Vector2 from, Vector2 to);
    void CutBed(System.Func<Vector2, float, float> by);
    void GiveBack(IReadOnlyCollection<(int i, int j)> squares);
}

public sealed partial class BrokenCliffs
{
    System.Func<Vector2, float, float> notch;

    float Notched(float x, float z, float top) => notch == null || top <= NoHeap ? top : notch(new Vector2(x, z), top);

    public void CutBed(System.Func<Vector2, float, float> by)
    {
        notch = by;
        seenBy.Clear();
        last = null;
        cubes = new RockCubes(this);
    }

    const int GivenLooks = 6, GivenAlong = 12;
    const float SinksBy = 0.8f;
    static readonly float[] GivenDepths = { 0.5f, 1f, 1.7f, 2.6f, 3.8f, 5.2f, 7f, 9f, 12f };

    public bool About(int i, int j, float within)
    {
        var seen = MySeen();
        for (int k = 0; k < GivenLooks * GivenLooks; k++)
        {
            float x = (i + (k % GivenLooks + 0.5f) / GivenLooks) * step - half, z = (j + (k / GivenLooks + 0.5f) / GivenLooks) * step - half;
            if (Mathf.Abs(Top(x, z, seen) - Drawn(x, z)) >= within) return false;
        }
        return true;
    }

    public bool WholeAlong(Vector2 from, Vector2 to)
    {
        var seen = MySeen();
        for (int k = 0; k <= GivenAlong; k++)
        {
            var p = Vector2.Lerp(from, to, k / (float)GivenAlong);
            float ground = Drawn(p.x, p.y);
            float top = InHole(p.x, p.y) ? Top(p.x, p.y, seen) : ground;
            if (Mathf.Abs(top - ground) > SinksBy) return false;
            foreach (float deep in GivenDepths)
                if (At(new Vector3(p.x, Mathf.Min(top, ground) - deep, p.y), seen, out _) == RockSide.Air) return false;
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
