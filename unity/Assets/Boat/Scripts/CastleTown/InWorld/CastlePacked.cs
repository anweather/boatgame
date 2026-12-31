using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

// A piece of the castle town made ready for the graphics card on a worker (691): all looks of one or more squares at one fineness in one mesh, a part a look and tone, what is drawn from the same sides side by side so that its depth and its shade are one draw (ShadeRuns), a pane of glass last, for it throws none. The corners in the order Unity lays them: place, way, then where it lies on its picture.
public sealed class CastlePacked
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Corner
    {
        public Vector3 at, way;
        public Vector2 uv;
    }

    public readonly struct Part
    {
        public readonly string look;
        public readonly int tone, from, count;

        public Part(string look, int tone, int from, int count) => (this.look, this.tone, this.from, this.count) = (look, tone, from, count);
    }

    public const int MostOfFew = 65000;

    public Corner[] corners = Array.Empty<Corner>();
    public ushort[] few = Array.Empty<ushort>();
    public int[] many;
    public Part[] parts = Array.Empty<Part>();
    public Vector3 low, high;

    public bool Any => parts.Length > 0;
    public int Indices => many != null ? many.Length : few.Length;

    public int At(int index) => many != null ? many[index] : few[index];

    public static bool Shades(string look) => look != CityLooks.LeadedPane;

    static int Order(string look) => look == null ? 0 : Shades(look) ? ShadeRuns.Order(look) : 3;

    static int ToneOf(CastlePieces.Skin skin) => CastleLooks.AtEveryDistance(skin.look) ? 0 : skin.tone;

    public static CastlePacked Of(IEnumerable<CastlePieces.Skin> skins)
    {
        var by = new Dictionary<(string, int), int>();
        var looks = new List<List<CastlePieces.Skin>>();
        int corners = 0, indices = 0;
        foreach (var skin in skins)
        {
            if (skin.tris.Count == 0) continue;
            var key = (skin.look ?? "", ToneOf(skin));
            if (!by.TryGetValue(key, out int k))
            {
                by[key] = k = looks.Count;
                looks.Add(new List<CastlePieces.Skin>());
            }
            looks[k].Add(skin);
            corners += skin.at.Count;
            indices += skin.tris.Count;
        }
        var made = new CastlePacked();
        if (corners == 0) return made;
        looks.Sort(static (a, b) => Order(a[0].look) != Order(b[0].look) ? Order(a[0].look).CompareTo(Order(b[0].look)) : string.CompareOrdinal(a[0].look, b[0].look) is var c && c != 0 ? c : a[0].tone.CompareTo(b[0].tone));
        made.corners = new Corner[corners];
        made.parts = new Part[looks.Count];
        if (corners > MostOfFew) made.many = new int[indices];
        else made.few = new ushort[indices];
        (made.low, made.high) = (Vector3.one * float.MaxValue, Vector3.one * float.MinValue);
        int at = 0, index = 0;
        for (int k = 0; k < looks.Count; k++)
        {
            int from = index;
            foreach (var skin in looks[k]) made.Put(skin, ref at, ref index);
            made.parts[k] = new Part(looks[k][0].look, ToneOf(looks[k][0]), from, index - from);
        }
        return made;
    }

    void Put(CastlePieces.Skin skin, ref int at, ref int index)
    {
        foreach (int t in skin.tris)
        {
            if (many != null) many[index++] = at + t;
            else few[index++] = (ushort)(at + t);
        }
        for (int k = 0; k < skin.at.Count; k++)
        {
            corners[at++] = new Corner { at = skin.at[k], way = skin.ways[k], uv = skin.uvs[k] };
            (low, high) = (Vector3.Min(low, skin.at[k]), Vector3.Max(high, skin.at[k]));
        }
    }
}
