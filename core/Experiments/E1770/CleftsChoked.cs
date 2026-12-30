// The clefts of the valley isle's mountains a player could drop into and not get out of (#1770), found every half metre as ValleyLifeTests finds them, and the fallen rock that fills each to where one steps out, written as MadeIslands/ValleyChokes.cs (with the word flows after it, ValleyChokesOfFlows.cs, for -valley-rock-flows); filled, looked for again and filled again until none is left. dotnet run --project core/Experiments/E1770 -c Release -- worn-chokes unity/Assets
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class CleftsChoked
{
    const float From = -440f, To = 440f, Every = 0.5f, Jump = 1f, Leaves = 0.6f, Apart = 1f, Round = 0.7f;
    const int Rounds = 12;

    public static void Write(string assets, ValleyRock rock)
    {
        var all = new List<Vector4>();
        for (int round = 0; round < Rounds; round++)
        {
            var (cliffs, _, plan) = WornValleyTried.Rock(Path.Combine(assets, "StreamingAssets/ValleyIsle"), all.ToArray(), rock);
            var more = Found(cliffs, plan, out int cells);
            Console.WriteLine($"{all.Count} filled: {cells} places of half a metre hold one fast, {more.Count} more to fill");
            if (more.Count == 0) break;
            all.AddRange(more.Select(c => new Vector4(c.x, c.y + 0.12f * round, c.z, c.w)));
        }
        var told = new StringBuilder();
        for (int k = 0; k < all.Count; k++) told.Append(k % 8 == 0 ? "\n        " : " ").Append(string.Join(", ", new[] { all[k].x, all[k].y, all[k].z, all[k].w }.Select(v => v.ToString("0.##", CultureInfo.InvariantCulture) + "f"))).Append(',');
        string file = Path.Combine(assets, "Boat/Scripts/MadeIslands", rock == ValleyRock.Flows ? "ValleyChokesOfFlows.cs" : "ValleyChokes.cs"), was = File.ReadAllText(file);
        int from = was.IndexOf('{', was.IndexOf("All =", StringComparison.Ordinal)) + 1, to = was.IndexOf("};", from, StringComparison.Ordinal);
        File.WriteAllText(file, was.Substring(0, from) + told + "\n    " + was.Substring(to));
    }

    static List<Vector4> Found(BrokenCliffs cliffs, IslandPlan plan, out int cells)
    {
        int wide = (int)((To - From) / Every) + 1;
        var high = new float[wide * wide];
        GridRows.Each(wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                float x = From + i * Every, z = From + j * Every;
                high[j * wide + i] = cliffs.InHole(x, z) ? cliffs.TopAt(x, z) : plan.made.Shape(new Vector2(x, z), out _, out _, out _);
            }
        });
        var out_ = WaysOut(wide, high);
        var fills = new List<Vector4>();
        cells = 0;
        var seen = new bool[high.Length];
        for (int k = 0; k < high.Length - wide - 1; k++)
        {
            if (out_[k] || out_[k + 1] || out_[k + wide] || out_[k + wide + 1] || seen[k]) continue;
            var all = Together(wide, k, out_, seen);
            cells += all.Count;
            float over = all.SelectMany(o => Beside(wide, high.Length, o)).Where(o => out_[o]).Min(o => high[o]) - Leaves;
            foreach (var some in all.Where(o => high[o] < over).GroupBy(o => (Mathf.FloorToInt(o % wide * Every / Apart), Mathf.FloorToInt(o / wide * Every / Apart))))
                fills.Add(new Vector4(From + (float)some.Average(o => o % wide) * Every, over, From + (float)some.Average(o => o / wide) * Every, Round));
        }
        return fills;
    }

    static List<int> Together(int wide, int from, bool[] out_, bool[] seen)
    {
        var all = new List<int> { from };
        seen[from] = true;
        for (int at = 0; at < all.Count; at++)
            foreach (int o in Beside(wide, seen.Length, all[at]))
                if (!out_[o] && !seen[o])
                {
                    seen[o] = true;
                    all.Add(o);
                }
        return all;
    }

    static IEnumerable<int> Beside(int wide, int many, int k)
    {
        for (int c = 0; c < 9; c++)
        {
            int i = k % wide + c % 3 - 1, o = k + (c / 3 - 1) * wide + c % 3 - 1;
            if (c != 4 && i >= 0 && i < wide && o >= 0 && o < many) yield return o;
        }
    }

    static bool[] WaysOut(int wide, float[] high)
    {
        var leaves = new bool[high.Length];
        var next = new Queue<int>();
        for (int k = 0; k < high.Length; k++)
        {
            if (k % wide != 0 && k % wide != wide - 1 && k >= wide && k < high.Length - wide) continue;
            leaves[k] = true;
            next.Enqueue(k);
        }
        while (next.TryDequeue(out int k))
            foreach (int o in Beside(wide, high.Length, k))
                if (!leaves[o] && high[k] - high[o] <= Jump)
                {
                    leaves[o] = true;
                    next.Enqueue(o);
                }
        return leaves;
    }
}
