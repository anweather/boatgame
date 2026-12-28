using System.Collections.Generic;
using UnityEngine;

// A stretch of a cut in the hill held with posts and boards (#1790, brief 503), for a town that builds in wood (EarthworkLooks.boarded): boards standing side by side and leaning back with the bank, each of its own height and tone, a rail across them, posts driven before them, and the hill's turf over their heads. EarthworkFace asks for it where the town is of earth.
public static class EarthworkFaceBoarded
{
    public const float Board = 0.27f, Thick = 0.05f, Before = 0.2f, PostEvery = 1.5f, PostThick = 0.17f, Over = 0.12f, Foot = 0.3f, RailAt = 0.68f;

    static float U(int seed, int k) => Seeded.Unit(seed, 49700 + k);

    public static KitRecipe Make(string kit, EarthworkLooks looks, float length, IReadOnlyList<float> heights, float from, EarthworkWear wear, int seed, Vector2 ends)
    {
        float highest = 0f;
        foreach (float h in heights) highest = Mathf.Max(highest, h);
        var r = new KitRecipe(kit, EarthworkFace.Name, BuildingRole.Street, true, length, highest * SquareShelf.Lean + EarthworkFace.LipBack, seed) { Bones = BoneForm.Plain };
        r.Begin(KitPart.Wall, looks.old);
        var skins = new Dictionary<(string, GrownShown), GrownSkin>();
        GrownSkin Skin(string look, GrownShown shown = GrownShown.Whole)
        {
            if (skins.TryGetValue((look, shown), out var g)) return g;
            r.grown.Add(g = new GrownSkin(look, shown, false));
            return skins[(look, shown)] = g;
        }
        Vector3 On(float x, float y, float proud) => new(x, y, y * SquareShelf.Lean - EarthworkFace.Proud - Before - proud);
        int boards = Mathf.Max(2, Mathf.RoundToInt(length / Board));
        for (int k = 0; k < boards; k++)
        {
            float x0 = length * k / boards, x1 = length * (k + 1) / boards - 0.012f, top = EarthworkWall.At(heights, (x0 + x1) * 0.5f, length) + Over * (0.3f + U(seed, k)), proud = 0.02f * U(seed, 40 + k), tone = U(seed, 80 + k);
            var g = Skin(tone < 0.45f ? looks.old : tone < 0.45f + 0.3f * (1f - wear.upkeep) + 0.12f ? looks.mossed : looks.stone);
            EarthworkFace.Quad(g, On(x0, -Foot, Thick + proud), On(x0, top, Thick + proud), On(x1, top, Thick + proud), On(x1, -Foot, Thick + proud));
            EarthworkFace.Quad(g, On(x0, top, Thick + proud), On(x0, top, 0f), On(x1, top, 0f), On(x1, top, Thick + proud));
            EarthworkFace.Quad(g, On(x0, -Foot, 0f), On(x0, top, 0f), On(x0, top, Thick + proud), On(x0, -Foot, Thick + proud));
            EarthworkFace.Quad(g, On(x1, -Foot, Thick + proud), On(x1, top, Thick + proud), On(x1, top, 0f), On(x1, -Foot, 0f));
        }
        EarthworkFace.Lip(Skin(looks.turf), length, heights, from);
        float h0 = heights[0], h1 = heights[heights.Count - 1];
        EarthworkFace.Quad(Skin(looks.old, GrownShown.Plain), On(0f, -Foot, Thick), On(0f, h0 + Over * 0.5f, Thick), On(length, h1 + Over * 0.5f, Thick), On(length, -Foot, Thick));
        Posts(r, looks, length, heights, seed);
        EarthworkFace.Mitre(r, length, 0f, ends);
        r.block.Add(new KitSolid(SolidShape.Box, looks.old, -1, new Vector3(length * 0.5f, highest * 0.5f, highest * SquareShelf.Lean * 0.5f), new Vector3(length, highest, 0.6f), Quaternion.Euler(Mathf.Atan(SquareShelf.Lean) * Mathf.Rad2Deg, 0f, 0f), 0, 0f, BoneForm.Plain));
        r.Shut("boards and posts holding the hill: not entered");
        return r;
    }

    static void Posts(KitRecipe r, EarthworkLooks looks, float length, IReadOnlyList<float> heights, int seed)
    {
        r.Begin(KitPart.Post, looks.boarded);
        float lean = Mathf.Atan(SquareShelf.Lean) * Mathf.Rad2Deg, slant = Mathf.Sqrt(1f + SquareShelf.Lean * SquareShelf.Lean), proud = EarthworkFace.Proud + Before + Thick + PostThick * 0.5f;
        int bays = Mathf.Max(1, Mathf.RoundToInt(length / PostEvery));
        for (int k = 0; k < bays; k++)
        {
            float x = length * (k + 0.5f) / bays, high = EarthworkWall.At(heights, x, length) + 0.2f + 0.2f * U(seed, 120 + k), mid = (high - Foot) * 0.5f;
            r.Add(SolidShape.Round, looks.boarded, new Vector3(x, mid, mid * SquareShelf.Lean - proud), new Vector3(PostThick, (high + Foot) * slant, PostThick), Quaternion.Euler(lean, 0f, 0f));
        }
        Vector3 a = Rail(heights[0], 0f, proud), b = Rail(heights[heights.Count - 1], length, proud), way = b - a;
        r.Add(SolidShape.Round, looks.boarded, (a + b) * 0.5f, new Vector3(0.11f, way.magnitude, 0.11f), Quaternion.FromToRotation(Vector3.up, way.normalized));
    }

    static Vector3 Rail(float high, float x, float proud) => new(x, high * RailAt, high * RailAt * SquareShelf.Lean - proud + PostThick * 0.35f);
}
