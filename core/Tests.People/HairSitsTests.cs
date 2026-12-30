// A person's hair sits on their head in every figure the game ships, near and far (PersonShape): a knot is sunk into the hair and touches it at more than a point, a braid is bound to the head at its root and to the chest at its tip, so that it does not hang from the chin when the head is raised, and in the far figures it lies on the chest and not before it.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class HairSitsTests
{
    const int Knot = 20, FarMost = 2500;

    static IEnumerable<string> Files()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        string assets = Path.Combine(d.FullName, "unity", "Assets");
        foreach (string folder in new[] { "Boat/People/Crowd", "Boat/People/Whole", "Boat/People/Cities", "Resources/HollowFolk", "Resources/PeakFolk", "Resources/CastleFolk" })
            foreach (string f in Directory.GetFiles(Path.Combine(assets, folder), "*.bytes", SearchOption.AllDirectories).OrderBy(f => f))
                if (Encoding.ASCII.GetString(File.ReadAllBytes(f), 0, 4) == PersonShape.Stamp) yield return f;
    }

    static int[] Pieces(PersonShape s)
    {
        var at = new Dictionary<(int, int, int), int>();
        var over = new List<int>();
        int Top(int a)
        {
            while (over[a] != a) a = over[a] = over[over[a]];
            return a;
        }
        var of = s.points.Select(p =>
        {
            var key = (Mathf.RoundToInt(p.x * 4000f), Mathf.RoundToInt(p.y * 4000f), Mathf.RoundToInt(p.z * 4000f));
            if (at.TryGetValue(key, out int i)) return i;
            over.Add(at[key] = over.Count);
            return over.Count - 1;
        }).ToArray();
        for (int c = 0; c < s.corners.Length; c++) over[Top(of[s.corners[c]])] = Top(of[s.corners[c - c % 3]]);
        return Enumerable.Range(0, s.Triangles).Select(f => Top(of[s.corners[f * 3]])).ToArray();
    }

    static float Bound(PersonShape s, int v, int bone) => Enumerable.Range(v * 4, 4).Where(i => s.bones[i] == bone).Sum(i => s.weights[i]) / 255f;

    static List<int[]> Hairs(PersonShape s)
    {
        var piece = Pieces(s);
        return Enumerable.Range(0, s.Triangles).GroupBy(f => piece[f]).Where(g => g.All(f => s.parts[f] is PersonPiece.Hair or PersonPiece.Dye)).Select(g => g.ToArray()).ToList();
    }

    static IEnumerable<Vector3> Corners(PersonShape s, IEnumerable<int> faces) => faces.SelectMany(f => Enumerable.Range(f * 3, 3)).Select(c => s.points[s.corners[c]]);

    [Test]
    public void EveryKnotOfAFarHeadIsSunkIntoTheHair()
    {
        int knots = 0;
        var loose = new List<string>();
        foreach (string file in Files())
        {
            var s = new PersonShape(Path.GetFileNameWithoutExtension(file), File.ReadAllBytes(file));
            if (s.Triangles > FarMost) continue;
            var hairs = Hairs(s);
            var whole = hairs.OrderByDescending(h => h.Length).FirstOrDefault();
            foreach (var h in hairs.Where(h => h.Length == Knot && h != whole))
            {
                var at = Corners(s, h).ToList();
                Vector3 lo = at.Aggregate(Vector3.Min), hi = at.Aggregate(Vector3.Max), middle = (lo + hi) * 0.5f, size = hi - lo;
                if (middle.z > 0f || Mathf.Max(size.x, size.y, size.z) > 0.13f) continue;
                float round = (size.x + size.y + size.z) / 6f, nearest = float.PositiveInfinity;
                foreach (int f in whole)
                {
                    var (a, b, c) = (s.points[s.corners[f * 3]], s.points[s.corners[f * 3 + 1]], s.points[s.corners[f * 3 + 2]]);
                    for (int i = 0; i <= 4; i++)
                        for (int j = 0; j <= 4 - i; j++) nearest = Mathf.Min(nearest, ((a * i + b * j + c * (4 - i - j)) * 0.25f - middle).magnitude);
                }
                knots++;
                if (nearest > round * 0.62f) loose.Add($"{s.name}: a knot at {middle}, {nearest / round:0.00} of its half off the hair");
            }
        }
        Assert.Greater(knots, 15);
        Assert.IsEmpty(loose);
    }

    [Test]
    public void EveryBraidHangsFromTheHeadAndLiesOnTheChest()
    {
        int braids = 0;
        var wrong = new List<string>();
        foreach (string file in Files())
        {
            var s = new PersonShape(Path.GetFileNameWithoutExtension(file), File.ReadAllBytes(file));
            var hairs = Hairs(s).Select(h => h.SelectMany(f => Enumerable.Range(f * 3, 3)).Select(c => s.corners[c]).Distinct().ToArray());
            var bound = hairs.Where(h => h.All(v => Bound(s, v, PersonBones.Head) + Bound(s, v, PersonBones.UpperChest) > 0.98f)).SelectMany(h => h).ToList();
            var chest = bound.Where(v => Bound(s, v, PersonBones.UpperChest) > 0.5f).ToList();
            if (chest.Count < 3) continue;
            braids++;
            float low = bound.Min(v => s.points[v].y), top = bound.Max(v => s.points[v].y);
            if (bound.Where(v => s.points[v].y < low + 0.05f).Any(v => Bound(s, v, PersonBones.Head) > 0.1f)) wrong.Add($"{s.name}: its tip goes with the head");
            if (chest.Max(v => s.points[v].y) > top - 0.1f) wrong.Add($"{s.name}: its root goes with the chest");
        }
        Assert.Greater(braids, 12);
        Assert.IsEmpty(wrong);
    }
}
