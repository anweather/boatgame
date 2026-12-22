using System.Collections.Generic;
using UnityEngine;

// The building kit's thatched roofs as plain lists (B223, F50, R47, from BuildingKit): where each roof of each kind stands, which lists changed since they were last handed to the drawing, the roofs taken off a hut whose thatch burnt through and put back, and the whole and plain bands the village's stand-ins draw them in.
public sealed class KitRoofs
{
    public const int Kinds = 3;
    public readonly List<Matrix4x4>[] roofs = { new(), new(), new() };
    public readonly bool[] changed = new bool[Kinds * 2];
    public readonly Vector2[] bands = { new Vector2(0f, 1f), Vector2.zero };
    public bool banded;
    readonly List<(int kind, Matrix4x4 at)> unroofed = new();

    public int Count => roofs[0].Count + roofs[1].Count + roofs[2].Count;

    public void Band(Vector2 whole, Vector2 plain)
    {
        if (banded && whole == bands[0] && plain == bands[1]) return;
        banded = true;
        for (int k = 0; k < Kinds; k++)
        {
            if (whole != bands[0]) changed[k] = true;
            if (plain != bands[1]) changed[Kinds + k] = true;
        }
        bands[0] = whole;
        bands[1] = plain;
    }

    public void Unband()
    {
        banded = false;
        bands[0] = new Vector2(0f, 1f);
        bands[1] = Vector2.zero;
        for (int i = 0; i < changed.Length; i++) changed[i] = true;
    }

    public static List<Matrix4x4> Banded(List<Matrix4x4> list, Vector2 band)
    {
        var banded = new List<Matrix4x4>(list.Count);
        foreach (var m in list) banded.Add(TreeLevels.Banded(m, band));
        return banded;
    }

    public void Add(int k, Matrix4x4 at)
    {
        roofs[k].Add(at);
        changed[k] = changed[k + Kinds] = true;
    }

    public bool Unroof(Vector3 at)
    {
        for (int k = 0; k < Kinds; k++)
        {
            var list = roofs[k];
            for (int i = 0; i < list.Count; i++)
            {
                var p = list[i].GetColumn(3);
                if ((new Vector3(p.x, p.y, p.z) - at).sqrMagnitude > 0.01f) continue;
                unroofed.Add((k, list[i]));
                list.RemoveAt(i);
                changed[k] = changed[k + Kinds] = true;
                return true;
            }
        }
        return false;
    }

    public bool Reroof(Vector3 at)
    {
        for (int i = 0; i < unroofed.Count; i++)
        {
            var (k, m) = unroofed[i];
            var p = m.GetColumn(3);
            if ((new Vector3(p.x, p.y, p.z) - at).sqrMagnitude > 0.01f) continue;
            unroofed.RemoveAt(i);
            roofs[k].Add(m);
            changed[k] = changed[k + Kinds] = true;
            return true;
        }
        return false;
    }
}
