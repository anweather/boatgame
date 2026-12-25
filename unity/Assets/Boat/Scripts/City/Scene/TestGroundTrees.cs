using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The test ground's trees drawn (C143's overnight biomes): four meshes from the scatter's trees, the hedges (apart, so they are cut less than a crown), the needles (a spruce's or larch's whorls, apart so they are drawn solid), the bark (trunks flared at the foot and tapering, a broadleaf's limbs into its crown, a snag's broken top and stubs, logs and fallen branches lying along the ground) and the leaves (a spruce's or larch's many thin drooping whorls narrowing to its tip, each whorl's rim ragged; a broadleaf's, pine's or shrub's crown a cloud of lumps with smooth normals bent outward from the crown's middle; a mat (krummholz, juniper) low flattened lumps in a wedge rising to its lee end, all turned one way as the wind cut them; a hedge's shrub a dark body under many small lumps on its skin, all lit as the one mass, its top flattened, speckled dark where the light gets in; a crown's lumps small and many, round one large dark one; near the square a broadleaf's, pine's or shrub's crown and a hedge's lumps drawn smaller and darker under hundreds of leaf sprays on the crown's skin, each a ragged star of lobes facing out at its own tilt, lit as the crown's one mass, so the outline and face are leaves with sky through them, not polyhedra (out to SprayPast past it, fewer and larger sprays over the coarse lumps, so the square's edge does not show); a near spruce's or larch's whorls narrower and cut leafy like the crowns, with twelve narrow drooping sprays reaching past each whorl's rim, so it reads as branches, not stacked plates), coloured by species from a palette picture whose first row is bark and second leaves (gorse dark green going gold where it flowers); trees past the square drawn with fewer whorls and lumps.
public static class TestGroundTrees
{
    public const int Columns = 20;
    const int Snag = 16, Log = 17, Twig = 18;
    const float SprayPast = 160f;

    static readonly Color[] Bark =
    {
        new(0.17f, 0.13f, 0.1f), new(0.2f, 0.15f, 0.11f), new(0.24f, 0.15f, 0.1f), new(0.21f, 0.14f, 0.1f),
        new(0.22f, 0.15f, 0.11f), new(0.19f, 0.14f, 0.1f), new(0.16f, 0.15f, 0.13f), new(0.19f, 0.18f, 0.15f),
        new(0.26f, 0.26f, 0.25f), new(0.23f, 0.23f, 0.22f), new(0.62f, 0.6f, 0.56f), new(0.54f, 0.52f, 0.48f),
        new(0.14f, 0.12f, 0.1f), new(0.16f, 0.13f, 0.1f), new(0.25f, 0.24f, 0.2f), new(0.22f, 0.21f, 0.17f),
        new(0.34f, 0.32f, 0.29f), new(0.15f, 0.16f, 0.08f), new(0.22f, 0.17f, 0.12f), new(0.2f, 0.2f, 0.2f),
    };

    static readonly Color[] Leaves =
    {
        new(0.045f, 0.085f, 0.06f), new(0.055f, 0.095f, 0.07f), new(0.1f, 0.13f, 0.055f), new(0.12f, 0.14f, 0.065f),
        new(0.19f, 0.26f, 0.08f), new(0.23f, 0.29f, 0.1f), new(0.12f, 0.18f, 0.045f), new(0.145f, 0.2f, 0.055f),
        new(0.17f, 0.24f, 0.06f), new(0.2f, 0.25f, 0.07f), new(0.22f, 0.29f, 0.08f), new(0.26f, 0.31f, 0.1f),
        new(0.075f, 0.13f, 0.04f), new(0.095f, 0.145f, 0.05f), new(0.08f, 0.14f, 0.05f), new(0.11f, 0.17f, 0.06f),
        new(0.09f, 0.13f, 0.035f), new(0.22f, 0.2f, 0.025f), new(0.2f, 0.2f, 0.1f), new(0.2f, 0.2f, 0.1f),
    };

    public const int Rows = 4;

    public static Color Colour(int i, int j)
    {
        if (j == 0)
        {
            var b = Bark[i];
            b.a = 0f;
            return b;
        }
        var l = Leaves[i];
        float lit = j == 1 ? 0.5f : j == 2 ? 1f : 1.45f;
        return new Color(Mathf.Min(1f, l.r * lit * (j == 3 ? 1.12f : 1f)), Mathf.Min(1f, l.g * lit), Mathf.Min(1f, l.b * lit * (j == 3 ? 0.85f : 1f)), 1f);
    }

    public static (Mesh bark, Mesh leaves, Mesh needles, Mesh hedges) Make(List<TestTree> trees, System.Func<float, float, float> height, float size)
    {
        var bark = new TestGroundShape();
        var leaves = new TestGroundShape();
        var needles = new TestGroundShape();
        var hedges = new TestGroundShape();
        var coarse = TestGroundCrowns.Lump(false);
        var round = TestGroundCrowns.Lump(true);
        int salt = 0;
        foreach (var t in trees)
        {
            salt++;
            bool near = t.foot.x > -10f && t.foot.x < size + 10f && t.foot.z > -10f && t.foot.z < size + 10f;
            bool fringe = !near && t.foot.x > -SprayPast && t.foot.x < size + SprayPast && t.foot.z > -SprayPast && t.foot.z < size + SprayPast;
            int column = (int)t.species * 2 + (t.tone < 0.5f ? 0 : 1);
            var barkUv = Uv(t.kind == TestTreeKind.Snag ? Snag : t.kind == TestTreeKind.Log ? (t.girth < 0.08f ? Twig : Log) : column, 0);
            var leafUv = Uv(column, 1);
            switch (t.kind)
            {
                case TestTreeKind.Log:
                    Lying(bark, t, height, barkUv);
                    continue;
                case TestTreeKind.Snag:
                    Snagged(bark, t, salt, near, barkUv);
                    continue;
                case TestTreeKind.Shrub:
                    TestGroundCrowns.Cloud(leaves, near ? round : coarse, t.foot + Vector3.up * t.height * 0.45f, t.crown * (near ? 0.75f : 1f), t.height * (near ? 0.34f : 0.45f), near ? 10 : 5, salt, leafUv, 0.3f, near ? 0.15f : 0f);
                    if (near) TestGroundCrowns.Sprays(leaves, t.foot + Vector3.up * t.height * 0.45f, Quaternion.identity, new Vector3(t.crown, t.height * 0.45f, t.crown), (int)(220f * Mathf.Clamp(t.crown, 0.5f, 2.5f)), salt, leafUv, 0.3f, Mathf.Max(t.crown, t.height * 0.45f) * 0.8f);
                    continue;
                case TestTreeKind.Mat:
                    TestGroundCrowns.Matted(leaves, near ? round : coarse, t, near ? 9 : 3, salt, leafUv);
                    continue;
                case TestTreeKind.Hedge:
                    TestGroundCrowns.Hedged(hedges, near ? round : coarse, near ? round : coarse, t, near ? 18 : 6, salt, leafUv);
                    continue;
            }
            var turn = Quaternion.Euler(t.lean * 57f, t.turn, 0f);
            var up = turn * Vector3.up;
            bool whorled = t.kind == TestTreeKind.Conifer && t.species != TestSpecies.Pine;
            float trunkTop = whorled ? 0.97f : Mathf.Lerp(t.clear, 1f, 0.55f);
            int sides = near ? 7 : 5;
            if (t.height > 6f)
                Cone(bark, t.foot + Vector3.down * 0.3f, t.foot + up * Mathf.Min(0.9f, t.girth * 4f), t.girth * 1.45f, t.girth * 1.02f, sides, barkUv);
            Cone(bark, t.foot + Vector3.down * 0.3f, t.foot + up * (t.height * trunkTop), t.girth, t.girth * 0.25f, sides, barkUv);
            if (whorled) TestGroundCrowns.Whorls(near ? leaves : needles, leaves, t, up, salt, near, leafUv);
            else TestGroundCrowns.Crowned(bark, leaves, near ? round : coarse, t, up, salt, near, fringe, barkUv, leafUv);
        }
        return (bark.Drawn("Test ground bark"), leaves.Drawn("Test ground leaves"), needles.Drawn("Test ground needles"), hedges.Drawn("Test ground hedges"));
    }

    public static Vector2 Uv(int column, int row) => new((column + 0.5f) / Columns, row == 0 ? 0.5f / Rows : 0.75f);

    public static Vector2 Shaded(Vector2 leaf, float shade) => new(leaf.x, (1.5f + 2f * Mathf.Clamp01(shade)) / Rows);

    public static float H(int a, int b, int salt) => TestGround.Hash(a, b, salt);

    public static float U(int a, int b, int salt) => TestGround.Hash(a, b, salt) * 0.5f + 0.5f;

    static void Snagged(TestGroundShape into, TestTree t, int salt, bool near, Vector2 uv)
    {
        var up = Quaternion.Euler(t.lean * 57f, t.turn, 0f) * Vector3.up;
        Cone(into, t.foot + Vector3.down * 0.3f, t.foot + up * Mathf.Min(1f, t.girth * 5f), t.girth * 1.7f, t.girth, near ? 7 : 5, uv);
        Cone(into, t.foot + Vector3.down * 0.3f, t.foot + up * t.height + new Vector3(H(salt, 1, 851), 0f, H(salt, 2, 851)) * t.girth, t.girth, t.girth * 0.45f, near ? 7 : 5, uv);
        if (!near) return;
        int stubs = 2 + (int)(U(salt, 0, 852) * 4f);
        for (int k = 0; k < stubs; k++)
        {
            float a = U(salt, k, 853) * Mathf.PI * 2f;
            var start = t.foot + up * t.height * Mathf.Lerp(0.35f, 0.92f, U(salt, k, 854));
            var out_ = new Vector3(Mathf.Cos(a), 0.1f + 0.5f * U(salt, k, 855), Mathf.Sin(a));
            Cone(into, start, start + out_ * Mathf.Lerp(0.4f, 1.8f, U(salt, k, 856)), t.girth * 0.25f, t.girth * 0.06f, 4, uv);
        }
    }

    static void Lying(TestGroundShape into, TestTree t, System.Func<float, float, float> height, Vector2 uv)
    {
        var along = Quaternion.Euler(0f, t.turn, 0f) * Vector3.forward;
        float ex = t.foot.x + along.x * t.height, ez = t.foot.z + along.z * t.height;
        var start = t.foot + Vector3.up * t.girth * 0.55f;
        var end = new Vector3(ex, height(ex, ez) + t.girth * 0.35f, ez);
        Cone(into, start, end, t.girth, t.girth * 0.6f, t.girth < 0.08f ? 4 : 6, uv);
    }

    public static void Cone(TestGroundShape into, Vector3 foot, Vector3 top, float footRadius, float topRadius, int sides, Vector2 uv)
    {
        var up = (top - foot).normalized;
        var side = Vector3.Cross(up, Vector3.forward).sqrMagnitude > 1e-4f ? Vector3.Cross(up, Vector3.forward).normalized : Vector3.right;
        var other = Vector3.Cross(up, side);
        float length = (top - foot).magnitude;
        int i0 = into.v.Count;
        for (int s = 0; s < sides; s++)
        {
            float a = s * Mathf.PI * 2f / sides;
            var out_ = side * Mathf.Cos(a) + other * Mathf.Sin(a);
            var slope = (out_ * length + up * (footRadius - topRadius)).normalized;
            into.v.Add(foot + out_ * footRadius); into.v.Add(top + out_ * topRadius);
            into.n.Add(slope); into.n.Add(slope);
            into.uv.Add(uv); into.uv.Add(uv);
        }
        for (int s = 0; s < sides; s++)
        {
            int a = i0 + s * 2, b = i0 + (s + 1) % sides * 2;
            into.tri.Add(a); into.tri.Add(a + 1); into.tri.Add(b);
            into.tri.Add(b); into.tri.Add(a + 1); into.tri.Add(b + 1);
        }
    }

}
