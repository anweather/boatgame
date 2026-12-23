// The towns painted, not built (docs/design/studies/city-from-ground/painted/): in every town that took paintings, each corner and its place on its painting is a number and nothing painted is left without its places; what feet meet of it (TownFooting) is light round a player, its hand rails stop a body crossing them, and leaves stop nobody; and all its paintings go on one sheet no taller than a small machine takes.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture("stilt-quarter")]
[TestFixture("fjord-town")]
[TestFixture("cap-landing")]
[TestFixture("giant-landing")]
[TestFixture("rookery-landing")]
public class PaintedTownsTests
{
    readonly string key;
    List<(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored, string part)> things;

    public PaintedTownsTests(string key) => this.key = key;

    [OneTimeSetUp]
    public void Gather() => things = KitMesh.Gathered(() => QuarterPieces.Village(TestGroundVillages.Plan(key), TestGrounds.Of(key).Height)).gathered;

    [OneTimeTearDown]
    public void LetGo() => things = null;

    [Test]
    public void EveryPaintedCornerHasItsPlaceAndItIsANumber()
    {
        var off = things.SelectMany(t => t.recipe.grown.Where(g => g.vertices.Concat(g.normals).Any(v => !float.IsFinite(v.sqrMagnitude)) || g.uvs.Any(u => !float.IsFinite(u.sqrMagnitude)) || g.uvs.Count > g.vertices.Count || KitPaintings.Of(g.look) != null && g.vertices.Count > 0 && g.uvs.Count == 0).Select(g => $"{t.recipe.type}: {g.look}")).Distinct().ToList();
        Assert.IsEmpty(off, string.Join("; ", off));
        Assert.Greater(things.Sum(t => t.recipe.grown.Count(g => KitPaintings.Of(g.look) != null) + t.recipe.near.Count(s => KitPaintings.Of(s.look) != null)), 20, "it has its paintings");
    }

    [Test]
    public void ItsPaintingsGoOnOneSheet()
    {
        var looks = things.SelectMany(t => t.recipe.grown.Select(g => g.look).Concat(t.recipe.near.Select(s => s.look))).Distinct();
        var sheet = new KitSheet(looks);
        TestContext.Out?.WriteLine($"{key}: {KitSheet.Width} by {sheet.height}, {sheet.bands.Count} paintings, {sheet.plain.Count} plain looks");
        Assert.LessOrEqual(sheet.height, 8192);
    }

    [Test]
    public void ThinnedAPaintingLaidByTheMetreStaysInMetres()
    {
        float all = 0f, smeared = 0f;
        var by = new Dictionary<string, float>();
        foreach (var r in things.Select(t => t.recipe).Distinct())
            foreach (var (_, _, _, skins) in new KitThin(r, false).At(TownLight.Middle, new KitShapes()).outside)
                foreach (var k in skins.all)
                {
                    if (KitPaintings.Of(k.look) is not { laying: { ByTheMetre: true } laying } || k.uvs.Count == 0) continue;
                    for (int f = 0; f < k.triangles.Count; f += 3)
                    {
                        int a = k.triangles[f], b = k.triangles[f + 1], c = k.triangles[f + 2];
                        float area = Vector3.Cross(k.vertices[b] - k.vertices[a], k.vertices[c] - k.vertices[a]).magnitude * 0.5f;
                        Vector2 ab = Vector2.Scale(k.uvs[b] - k.uvs[a], new Vector2(laying.across, laying.up)), ac = Vector2.Scale(k.uvs[c] - k.uvs[a], new Vector2(laying.across, laying.up));
                        float laid = Mathf.Abs(ab.x * ac.y - ab.y * ac.x) * 0.5f;
                        all += area;
                        if (laid > area * 0.5f && laid < area * 2f) continue;
                        smeared += area;
                        by[$"{r.type}: {k.look}"] = by.GetValueOrDefault($"{r.type}: {k.look}") + area;
                    }
                }
        TestContext.Out?.WriteLine($"{key}: {smeared:n0} of {all:n0} m2 smeared");
        Assert.Less(smeared, 0.05f * all + 1f, string.Join("; ", by.OrderByDescending(b => b.Value).Take(5)));
    }

    static bool Met(KitMesh.Skin k, Vector3 from, Vector3 way, float reach)
    {
        for (int f = 0; f < k.triangles.Count; f += 3)
        {
            Vector3 a = k.vertices[k.triangles[f]], ab = k.vertices[k.triangles[f + 1]] - a, ac = k.vertices[k.triangles[f + 2]] - a, p = Vector3.Cross(way, ac), t = from - a, q = Vector3.Cross(t, ab);
            float det = Vector3.Dot(ab, p);
            if (Mathf.Abs(det) < 1e-9f) continue;
            float u = Vector3.Dot(t, p) / det, v = Vector3.Dot(way, q) / det, far = Vector3.Dot(ac, q) / det;
            if (u >= -1e-4f && v >= -1e-4f && u + v <= 1.0001f && far > 0f && far <= reach) return true;
        }
        return false;
    }

    [Test]
    public void AHandRailStopsABodyAndTheWholeIsLightRoundAPlayer()
    {
        var plan = TestGroundVillages.Plan(key);
        var feet = new TownFooting(plan, TestGrounds.Of(key).Height);
        int most = plan.buildings.Max(b => feet.Within(new Vector3(b.at.x, 0f, b.at.y), 60f)), all = feet.cells.Values.Sum(k => k.Triangles);
        TestContext.Out?.WriteLine($"{key}: {all:n0} for feet, {most:n0} within 60 m at most");
        Assert.Less(most, 150000);
        var rails = new List<(Vector3 on, Vector3 across)>();
        foreach (var (r, corner, turn, mirrored, _) in things)
            foreach (var (from, to, high) in r.rails)
            {
                Vector3 World(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
                Vector3 a = World(from), b = World(to), way = new(b.x - a.x, 0f, b.z - a.z);
                if (way.magnitude > 0.3f) rails.Add(((a + b) * 0.5f + Vector3.up * high * 0.6f, Vector3.Cross(Vector3.up, way.normalized)));
            }
        Assert.IsNotEmpty(rails, "it has hand rails");
        var past = rails.Where((_, i) => i % 5 == 0).AsParallel().Where(r =>
        {
            var near = feet.cells.Where(c => Mathf.Abs((c.Key.x + 0.5f) * TownFooting.Cell - r.on.x) < TownFooting.Cell * 1.5f && Mathf.Abs((c.Key.y + 0.5f) * TownFooting.Cell - r.on.z) < TownFooting.Cell * 1.5f).Select(c => c.Value).ToList();
            return !near.Exists(k => Met(k, r.on - r.across * 0.3f, r.across, 0.6f)) || !near.Exists(k => Met(k, r.on + r.across * 0.3f, -r.across, 0.6f));
        }).ToList();
        Assert.IsEmpty(past, string.Join("; ", past.Take(5).Select(r => r.on)));
        Assert.IsNull(TownFooting.As(CityLooks.Leaf));
    }
}
