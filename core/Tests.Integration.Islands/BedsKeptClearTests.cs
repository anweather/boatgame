using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Nothing lies on a bed or a mat somebody sleeps on, in any house of any village that has sleepers (459: in the fishers' long house a meal was laid out on a bed, the sleeper's head in the bowl): every shape of every house and of what stands between them is asked whether it is where a sleeper of two in the morning lies.
[NonParallelizable]
public class BedsKeptClearTests
{
    const float Hour = 200f, Feet = 0.85f, Head = -0.92f, Aside = 0.27f, Over = 0.07f, Under = 0.5f, Small = 1.3f, Least = 0.06f, SmallGrown = 0.8f, Middle = 0.05f;

    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static bool madeWas;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    [OneTimeSetUp]
    public void Made()
    {
        madeWas = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        rows = new PeopleRows(People("people.txt"), People("parts.txt"));
        frames = PersonFrame.Read(People("bodies.txt"));
    }

    [OneTimeTearDown]
    public void AsItWas() => HomeVillageLaid.Made = madeWas;

    static IEnumerable<(string of, string look, Vector3 at, float round)> Shapes(SettlementPlan s, System.Func<Vector2, float> ground)
    {
        var all = new List<(string of, KitRecipe r, System.Func<Vector3, Vector3> to)>();
        foreach (var b in s.buildings)
        {
            var r = SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => ground(new Vector2(x, z))));
            var (corner, turn) = MadePlace.Upright(b);
            all.Add((b.household.name, r, p => corner + turn * (b.mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p)));
        }
        foreach (var (r, corner, turn) in s.pieces) all.Add((r.type, r, p => corner + Quaternion.Euler(0f, turn, 0f) * p));
        foreach (var (of, r, to) in all)
        {
            foreach (var k in r.near.Concat(r.within).Concat(r.inside).Concat(r.glows))
                if (Mathf.Max(k.size.x, Mathf.Max(k.size.y, k.size.z)) < Small) yield return (of, k.look, to(k.at), Mathf.Max(k.size.x, k.size.z) * 0.4f);
            foreach (var g in r.grown)
                foreach (var at in Pieces(g)) yield return (of, g.look, to(at), 0f);
        }
    }

    static readonly HashSet<string> bedding = new() { CityLooks.Linen, CityLooks.Pandanus, "cap.shelf" };

    static IEnumerable<Vector3> Pieces(GrownSkin g)
    {
        var known = new Dictionary<(int, int, int), int>();
        var root = new List<int>();
        int Of(int i)
        {
            while (root[i] != i) i = root[i] = root[root[i]];
            return i;
        }
        var at = new int[g.vertices.Count];
        for (int i = 0; i < at.Length; i++)
        {
            var v = g.vertices[i];
            var key = (Mathf.RoundToInt(v.x * 500f), Mathf.RoundToInt(v.y * 500f), Mathf.RoundToInt(v.z * 500f));
            if (!known.TryGetValue(key, out at[i]))
            {
                known[key] = at[i] = root.Count;
                root.Add(at[i]);
            }
        }
        for (int t = 0; t < g.triangles.Count; t += 3)
        {
            root[Of(at[g.triangles[t]])] = Of(at[g.triangles[t + 1]]);
            root[Of(at[g.triangles[t + 1]])] = Of(at[g.triangles[t + 2]]);
        }
        foreach (var piece in Enumerable.Range(0, at.Length).GroupBy(i => Of(at[i])))
        {
            Vector3 least = Vector3.one * 1e9f, most = -least;
            foreach (int i in piece) (least, most) = (Vector3.Min(least, g.vertices[i]), Vector3.Max(most, g.vertices[i]));
            var size = most - least;
            float widest = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
            if (!(widest >= Least && widest <= SmallGrown)) continue;
            yield return (least + most) * 0.5f;
        }
    }

    static void Clear(LiveVillage v, SettlementPlan s, System.Func<Vector2, float> ground, Vector2 shift, int least)
    {
        var abed = v.life.people.ConvertAll(p => (p.name, now: v.life.Now(p, v.SecondsAt(2f)))).FindAll(n => n.now.Abed && n.now.act.posture == Posture.Lying);
        Assert.That(abed.Count, Is.GreaterThanOrEqualTo(least));
        var lies = new SortedDictionary<string, int>();
        foreach (var (of, look, at, round) in Shapes(s, ground))
            foreach (var (name, now) in abed)
            {
                var p = Quaternion.Inverse(now.Turned) * (at + new Vector3(shift.x, 0f, shift.y) - now.at);
                if (p.z < Head || p.z > Feet || Mathf.Abs(p.x) > Aside + round || bedding.Contains(look) || round == 0f && Mathf.Abs(p.x) < Middle || p.y < Over || p.y > Under) continue;
                string said = $"{name}: {look} of {of} ({p.x:0.0} {p.y:0.00} {p.z:0.0})";
                lies[said] = lies.TryGetValue(said, out int n) ? n + 1 : 1;
            }
        Assert.IsEmpty(lies, string.Join("\n", lies.Select(l => $"{l.Key}, {l.Value}")));
    }

    [Test]
    public void AtHome()
    {
        HomeIslandGround.Fill();
        var v = HomeVillageAlive.Of(IslandPlan.MakeHome(1), rows, frames, 3, null);
        v.NightLaid();
        Clear(v, HomeVillageMade.Settlement(HomeVillageMade.Plan), v.plan.Ground, Vector2.zero, 20);
    }

    [Test]
    public void InTheNearVillage()
    {
        NearIsleGround.Fill();
        var plan = NearVillageMade.Plan;
        var v = new NearVillageAlive(plan, Vector2.zero, rows, frames, Hour, 3);
        v.NightLaid();
        Clear(v, NearVillageMade.Settlement(plan), plan.Ground, Vector2.zero, 5);
    }

    [Test]
    public void InTheOrdinaryIslandsHomes([NUnit.Framework.Range(0, 10)] int which)
    {
        var laid = HomesLandTests.Made(which).land.places[0];
        var v = new HomesAlive(laid, Vector2.zero, rows, frames, Hour, null, 3);
        v.NightLaid();
        Clear(v, laid.Plan(), laid.level, Vector2.zero, 1);
    }
}
