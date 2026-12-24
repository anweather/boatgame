// The page that asks people (#1274): two rounds of twelve questions, the islands as they are and with a mark each, a near picture from 1 km and four far ones from 2.5, 5 or 10 km, twenty degrees round; the four are the island and the three of its seed nearest its width and height. Writes the pictures and page.json, which page.html is filled with.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Quiz
{
    static readonly float[] From = { 2500f, 5000f, 10000f };
    const int EachWay = 4, NearWide = 960, NearHigh = 260, FarWide = 480, FarHigh = 110;

    public static void Write(string folder)
    {
        string pictures = Path.Combine(folder, "pictures");
        if (Directory.Exists(pictures))
            foreach (var old in Directory.GetFiles(pictures, "*.png")) File.Delete(old);
        Directory.CreateDirectory(pictures);
        var worlds = new[] { World1.Of(3), World1.Of(4) };
        var noon = Lit.Noon();
        var said = new StringBuilder("[");
        for (int round = 0; round < 2; round++)
        {
            bool marked = round == 1;
            var isles = worlds.SelectMany(w => w.placed.Where(p => w.Given.ContainsKey(p.key) && (p.recipe.scale == IslandScale.Medium || p.recipe.scale == IslandScale.Large)).OrderBy(p => Seeded.Unit(w.seed, p.key, 55)).Take(36).Select(w.Isle)).ToList();
            Work.Each(isles, i => { if (marked) i.MakeMarked(); else i.Make(); });
            isles = isles.Where(i => !marked || i.mark != null).ToList();
            float Off(Isle a, Isle b) => Mathf.Abs(Mathf.Log(a.placed.recipe.radius * a.placed.recipe.stretch / (b.placed.recipe.radius * b.placed.recipe.stretch))) + Mathf.Abs(Mathf.Log(a.coarse.highest / b.coarse.highest));
            var questions = new List<string>();
            var taken = new HashSet<Isle>();
            for (int q = 0; q < From.Length * EachWay; q++)
            {
                float d = From[q % From.Length];
                bool Shows(Isle x) => Outline.Of(x.At(d), d, 20f).top >= 3f && x.coarse.highest >= 12f;
                var it = isles.Where(i => Seeded.Unit(9, i.placed.key) < 0.5f == (round == 0) && !taken.Contains(i) && Shows(i)).OrderByDescending(i => d >= 10000f ? i.coarse.highest : 0f).ThenBy(i => Seeded.Unit(q, i.placed.key, 56)).First();
                taken.Add(it);
                var four = new[] { it }.Concat(isles.Where(x => x != it && x.world == it.world && Shows(x)).OrderBy(x => Off(x, it)).Take(3)).OrderBy(x => Seeded.Unit(q + round * 100, x.placed.key, 57)).ToList();
                float widest = four.Max(x => (float)Outline.Of(x.At(d), d, 20f).Width);
                int zoom = Mathf.Clamp((int)(FarWide * 0.95f / widest), 1, 3);
                string near = $"{round}-{q:00}-near.png";
                Look.Draw(it.coarse, 1000f + it.placed.recipe.radius * 0.7f, 0f, noon, NearWide, NearHigh, 1, 0.86f).Save(Path.Combine(pictures, near));
                var far = new List<string>();
                for (int k = 0; k < four.Count; k++)
                {
                    string name = $"{round}-{q:00}-{(char)('a' + k)}.png";
                    Look.Draw(four[k].At(d), d, 20f, noon, FarWide, FarHigh, zoom, 0.84f).Save(Path.Combine(pictures, name));
                    far.Add($"\"{name}\"");
                }
                questions.Add($"{{\"km\":{(d / 1000f).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)},\"near\":\"{near}\",\"far\":[{string.Join(",", far)}],\"is\":{four.IndexOf(it)}}}");
            }
            said.Append(round == 0 ? "" : ",\n").Append('[').Append(string.Join(",\n", questions)).Append(']');
        }
        File.WriteAllText(Path.Combine(folder, "page.json"), said.Append(']').ToString());
    }
}
