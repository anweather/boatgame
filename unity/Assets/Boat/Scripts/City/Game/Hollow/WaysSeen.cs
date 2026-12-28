using System.Collections.Generic;
using UnityEngine;

// Which cubes of the ways' rock can be seen from where (-hollow-ways): places a few metres apart all along them, each with the cubes that met a look sent out from it on every side, worked out when their file is made; an eye is shown what every place near it sees, and nothing of the city unless one of those sees out into its hall. So a passage costs what is in it and not what lies behind its rock.
public sealed class WaysSeen
{
    public const float Near = 4.5f, Lost = 14f;
    public const int Least = 3;

    public readonly Vector3[] at;
    public readonly int[][] pieces;
    public readonly bool[] city;

    public WaysSeen(Vector3[] at, int[][] pieces, bool[] city) => (this.at, this.pieces, this.city) = (at, pieces, city);

    readonly List<(float far, int place)> near = new();

    public bool From(Vector3 eye, bool[] shown)
    {
        System.Array.Clear(shown, 0, shown.Length);
        near.Clear();
        for (int i = 0; i < at.Length; i++)
        {
            float far = (at[i] - eye).sqrMagnitude;
            if (far < Lost * Lost) near.Add((far, i));
        }
        near.Sort((a, b) => a.far.CompareTo(b.far));
        if (near.Count == 0)
        {
            for (int i = 0; i < at.Length; i++)
                if (city[i]) Show(i, shown);
            return true;
        }
        bool out_ = false;
        for (int n = 0; n < near.Count && (n < Least || near[n].far < Near * Near); n++)
        {
            Show(near[n].place, shown);
            out_ |= city[near[n].place];
        }
        return out_;
    }

    void Show(int place, bool[] shown)
    {
        foreach (int p in pieces[place]) shown[p] = true;
    }
}
