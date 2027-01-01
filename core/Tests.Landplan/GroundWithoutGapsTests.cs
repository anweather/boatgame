// The ground as it is drawn has no corner on another triangle's edge (#1804): such a corner fits in the island's own metres and gapes in rows of black dots a hundred kilometres from the world's middle, where places are rounded. The fine skin, a cave mouth's patch and the far ground are each joined with the grid round them, and every edge must have two sides but at the grid's rim and round a hole that is meant. The last two are banks of a stream, whose squares are split along the bank and not all one way: there the outline once left holes one fell through (671).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GroundWithoutGapsTests
{
    const int N = 41;
    const float GridStep = 4f, Half = 80f;
    static readonly Vector2 Centre = new(-102282.65f, 11169.12f);

    static float Hill(Vector2 local) => 12f + 7f * Mathf.Sin(local.x * 0.071f) + 5f * Mathf.Cos(local.y * 0.093f + local.x * 0.02f);

    static float[] Heights()
    {
        var h = new float[N * N];
        for (int k = 0; k < h.Length; k++) h[k] = Hill(new Vector2(-Half + k % N * GridStep, -Half + k / N * GridStep));
        return h;
    }

    static Vector3[] Points(float[] heights) => heights.Select((h, k) => new Vector3(-Half + k % N * GridStep, h, -Half + k / N * GridStep)).ToArray();

    static List<(Vector3 a, Vector3 b)> OneSided(params (Vector3[] verts, int[] tris)[] meshes)
    {
        var sides = new Dictionary<(Vector3, Vector3), int>();
        foreach (var (verts, tris) in meshes)
            for (int m = 0; m < tris.Length; m++)
            {
                Vector3 a = verts[tris[m]], b = verts[tris[m % 3 == 2 ? m - 2 : m + 1]];
                if (sides.TryGetValue((b, a), out int other) && other > 0) sides[(b, a)] = other - 1;
                else sides[(a, b)] = sides.TryGetValue((a, b), out int had) ? had + 1 : 1;
            }
        return sides.Where(s => s.Value > 0).Select(s => s.Key).Where(e => !AtTheRim(e.Item1, e.Item2)).ToList();
    }

    static bool AtTheRim(Vector3 a, Vector3 b) => Mathf.Abs(a.x) == Half && a.x == b.x || Mathf.Abs(a.z) == Half && a.z == b.z;

    static float Truth(Vector2 xz, out float coral, out float rock)
    {
        coral = rock = 0f;
        return Hill(xz - Centre) + 0.6f;
    }

    static FineGround Skin(float[] heights, params FineArea[] areas) => FineGround.Of(areas, heights, new Color[N * N], N, GridStep, Half, Centre, Truth);

    static readonly FineArea[][] Laid =
    {
        new[] { new FineArea(Centre + new Vector2(5f, -7f), 14f, 9f, 31f) },
        new[] { new FineArea(Centre + new Vector2(5f, -7f), 60f, 5f, 31f, true, 2) },
        new[] { new FineArea(Centre + new Vector2(5f, -7f), 60f, 24f, 31f, true, 2), new FineArea(Centre + new Vector2(9f, -3f), 12f, 8f, 70f, true) },
        new[] { new FineArea(Centre + new Vector2(5f, -7f), 60f, 24f, 31f, true, 8), new FineArea(Centre + new Vector2(9f, -3f), 12f, 8f, 70f, true), new FineArea(Centre + new Vector2(-20f, 3f), 12f, 8f, 70f, true, 2) },
        new[] { new FineArea(Centre + new Vector2(5f, -7f), 60f, 14f, 31f, false, 1, true) },
        new[] { new FineArea(Centre + new Vector2(5f, -7f), 60f, 24f, 31f, true, 2, true), new FineArea(Centre + new Vector2(9f, -3f), 12f, 8f, 70f, true, 1, true) },
        new[] { new FineArea(Centre + new Vector2(5f, -7f), 60f, 9f, 31f, false, 1, true) },
        new[] { new FineArea(Centre + new Vector2(5f, -7f), 60f, 24f, 31f, true, 2), new FineArea(Centre + new Vector2(9f, -3f), 40f, 6f, 70f, false, 1, true) },
    };

    [Test]
    public void TheFineSkinAndTheGridShareEveryCornerWhereTheyMeet([Values(0, 1, 2, 3, 4, 5)] int laid)
    {
        var heights = Heights();
        var skin = Skin(heights, Laid[laid]);
        Assert.That(skin.cells.Count, Is.GreaterThan(4));
        Assert.That(OneSided((Points(heights), GroundTiles.Grid(N, N, skin.Holds)), (skin.verts, skin.tris)), Is.Empty);
    }

    [Test]
    public void TheSkinCoversItsSquaresOnceAndNoFaceOfItIsTurnedOver([Values(0, 1, 2, 3, 4, 5)] int laid)
    {
        var skin = Skin(Heights(), Laid[laid]);
        double covered = 0.0;
        for (int m = 0; m < skin.tris.Length; m += 3)
        {
            Vector3 a = skin.verts[skin.tris[m]], b = skin.verts[skin.tris[m + 1]] - a, c = skin.verts[skin.tris[m + 2]] - a;
            float up = Vector3.Cross(b, c).y;
            Assert.That(up, Is.GreaterThan(0f), $"{a}, {a + b}, {a + c}");
            covered += up * 0.5;
        }
        Assert.That(covered, Is.EqualTo(skin.cells.Count * GridStep * GridStep).Within(0.01));
    }

    [Test]
    public void ACavesMouthPatchSharesTheGridsCornersAtItsEdge([Values(0.75f, 1.4f, 2f, 5f)] float fine)
    {
        var heights = Heights();
        var opening = new GroundOpening { at = new Vector2(3f, 6f), reach = 14f, fine = fine, height = xz => Hill(xz) + 1f, air = _ => -10f };
        var patch = GroundPatch.Of(opening, heights, N, GridStep, Half);
        Assert.That(OneSided((Points(heights), GroundTiles.Grid(N, N, patch.Holds)), (patch.verts, patch.tris)), Is.Empty);
        for (int m = 0; m < patch.tris.Length; m += 3) Assert.That(Vector3.Cross(patch.verts[patch.tris[m + 1]] - patch.verts[patch.tris[m]], patch.verts[patch.tris[m + 2]] - patch.verts[patch.tris[m]]).y, Is.GreaterThan(0f));
    }

    [Test]
    public void TheFarGroundGapesOnlyRoundTheRocksOwnHole()
    {
        var heights = Heights();
        bool Rock(int i, int j) => i is >= 13 and < 22 && j is >= 10 and < 15 || i == 25 && j == 25;
        var (verts, _, tris) = FarGround.Of(heights, N, GridStep, Half, Rock);
        foreach (var (a, b) in OneSided((verts, tris)))
        {
            var mid = (a + b) * 0.5f;
            var along = (b - a).normalized;
            var aside = new Vector3(-along.z, 0f, along.x) * GridStep * 0.5f;
            bool In(Vector3 p) => Rock(Mathf.FloorToInt((p.x + Half) / GridStep), Mathf.FloorToInt((p.z + Half) / GridStep));
            Assert.That(In(mid + aside) || In(mid - aside), $"{a} to {b}");
        }
        for (int m = 0; m < tris.Length; m += 3) Assert.That(Vector3.Cross(verts[tris[m + 1]] - verts[tris[m]], verts[tris[m + 2]] - verts[tris[m]]).y, Is.GreaterThan(0f));
    }
}
