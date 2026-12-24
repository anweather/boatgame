using System.Collections.Generic;
using UnityEngine;
using static SaltCityParts;

// What stands along the white grid's dikes and in its market (docs/design/cities/salt/furniture.md): the kit's own pink stall, well sweep, brine trough and low palm tray named for the street, and what the kit had none of, of salt and date palm in four variations: a post carrying a little gypsum-paned lantern, a salt-block ledge with the city's cushions on it, a stump cut from a salt pillar to moor to, and a mat with cushions to sit on at a tray a hand high.
public static class SaltStreetKit
{
    const string Post = "gypsum post", Ledge = "salt ledge", Stump = "salt stump", Mat = "cushion mat";

    static readonly KitType[] Pieces =
    {
        KitType.Street(Post, 0.6f, 0.6f, GypsumPost, "a palm post on a salt foot carrying a little lantern, gypsum at its sides and open to the street", "along the great dikes"),
        KitType.Street(Ledge, 1.7f, 0.8f, SaltLedge, "a ledge of salt block against a low wall, pink cushions on it; sit", "along the great dikes"),
        KitType.Street(Stump, 0.5f, 0.5f, SaltStump, "a stump cut from a salt pillar, palm rope round its waist", "along the quay"),
        KitType.Street(Mat, 1.4f, 0.5f, CushionMat, "a saltbush mat with pink cushions, sat on cross-legged; sit", "either side of the inn's trays"),
    };

    static readonly Dictionary<string, string> Named = new()
    {
        ["lamp post"] = Post, ["inn lamp"] = Post, ["bench"] = Ledge, ["bollard"] = Stump, ["stall"] = "pink stall", ["trough"] = "brine trough", ["well-head"] = "well sweep", ["inn table"] = "palm table", ["inn bench"] = Mat,
    };

    static readonly Dictionary<string, Vector3> Flames = new() { [Post] = new Vector3(0.3f, 1.72f, 0.3f), ["palm table"] = new Vector3(0.5f, 0.43f, 0.5f) };

    public static KitCity Filled(KitCity c)
    {
        c.stair = KitStair.Stone(Block, Pillar, Pillar);
        return c.InTheStreet(Pieces, Named, Flames);
    }

    static void GypsumPost(KitRecipe r)
    {
        int n = r.variant.age;
        const float c = 0.3f, foot = 1.56f, head = 1.92f, half = 0.13f;
        KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(0.08f, 0f, 0.08f), new Vector3(0.52f, n == 1 ? 0.45f : 0.25f, 0.52f));
        if (n == 2) KitBuildings.Slab(r, KitPart.Footing, Pillar, new Vector3(0.15f, 0.25f, 0.15f), new Vector3(0.45f, 0.48f, 0.45f));
        KitParts.Post(r, Palm, new Vector3(c, 0.2f, c), foot - 0.2f, 0.11f);
        KitParts.Plank(r, Palm, new Vector3(c - half - 0.03f, foot - 0.04f, c - half - 0.03f), new Vector3(c + half + 0.03f, foot, c + half + 0.03f));
        foreach (float a in new[] { -half, half })
        {
            foreach (float b in new[] { -half, half })
                KitParts.Beam(r, Palm, new Vector3(c + a, foot, c + b), new Vector3(c + a, head, c + b), 0.03f, false);
            KitParts.Panel(r, Gypsum, new Vector3(c + a - 0.008f, foot, c - half), new Vector3(c + a + 0.008f, head, c + half));
        }
        KitBuildings.Slab(r, KitPart.FlatRoof, Pillar, new Vector3(c - half - 0.05f, head, c - half - 0.05f), new Vector3(c + half + 0.05f, head + 0.05f, c + half + 0.05f));
        r.Begin(KitPart.Pitch, Pillar);
        r.Add(SolidShape.Pyramid, Pillar, new Vector3(c, head + 0.11f, c), new Vector3(0.28f, 0.12f, 0.28f), Quaternion.identity);
        if (n == 3)
        {
            KitParts.Lashing(r, new Vector3(c, 1.1f, c), 0.12f);
            KitParts.Panel(r, Pink, new Vector3(c - 0.09f, 0.72f, c - 0.075f), new Vector3(c + 0.09f, 1.1f, c - 0.06f));
        }
    }

    static void SaltLedge(KitRecipe r)
    {
        int n = r.variant.age;
        KitBuildings.Slab(r, KitPart.Wall, Block, new Vector3(0f, 0f, 0.05f), new Vector3(1.7f, 0.4f, 0.6f));
        KitBuildings.Slab(r, KitPart.Wall, Block, new Vector3(0f, 0f, 0.6f), new Vector3(1.7f, n == 1 ? 0.75f : 1.05f, 0.8f));
        KitBuildings.Slab(r, KitPart.Wall, Pillar, new Vector3(0f, n == 1 ? 0.75f : 1.05f, 0.58f), new Vector3(1.7f, n == 1 ? 0.81f : 1.11f, 0.8f));
        if (n == 2) KitBuildings.Slab(r, KitPart.Wall, Pillar, new Vector3(0f, 0.4f, 0.05f), new Vector3(0.18f, 0.62f, 0.6f));
        foreach (float x in n == 2 ? new[] { 0.32f, 1f } : n == 3 ? new[] { 0.1f, 0.62f, 1.14f } : new[] { 0.16f, 0.94f })
            KitBuildings.Slab(r, KitPart.Panel, Pink, new Vector3(x, 0.4f, 0.1f), new Vector3(x + (n == 3 ? 0.46f : 0.6f), 0.48f, 0.56f));
        r.Rest(new Vector3(0.88f, 0.48f, 0.3f), 180f, false, 2);
    }

    static void SaltStump(KitRecipe r)
    {
        int n = r.variant.age;
        float high = n == 1 ? 0.68f : 0.8f;
        KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(0.02f, 0f, 0.02f), new Vector3(0.48f, 0.1f, 0.48f));
        KitParts.Post(r, Pillar, new Vector3(0.25f, 0.1f, 0.25f), high - 0.1f, 0.3f);
        if (n == 2) KitBuildings.Slab(r, KitPart.Post, Pillar, new Vector3(0.06f, high - 0.14f, 0.06f), new Vector3(0.44f, high, 0.44f));
        else
        {
            r.Begin(KitPart.Post, Pillar);
            r.Add(SolidShape.Dome, Pillar, new Vector3(0.25f, high + 0.04f, 0.25f), new Vector3(0.38f, 0.1f, 0.38f), Quaternion.identity);
        }
        for (int k = 0; k < (n == 3 ? 4 : 2); k++) KitParts.Lashing(r, new Vector3(0.25f, 0.34f + k * 0.07f, 0.25f), 0.31f);
    }

    static void CushionMat(KitRecipe r)
    {
        int n = r.variant.age;
        KitBuildings.Slab(r, KitPart.Floor, Bush, new Vector3(0f, 0f, 0f), new Vector3(1.4f, 0.03f, 0.5f));
        foreach (float x in n == 1 ? new[] { 0.4f } : new[] { 0.1f, 0.78f })
            KitBuildings.Slab(r, KitPart.Panel, Pink, new Vector3(x, 0.03f, 0.05f), new Vector3(x + (n == 1 ? 0.62f : 0.5f), n == 2 ? 0.17f : 0.13f, 0.44f));
        r.Rest(new Vector3(0.7f, 0.13f, 0.22f), 180f, RestPose.Floor, 2);
        if (n != 3) return;
        r.Begin(KitPart.Panel, Pink);
        r.Add(SolidShape.Round, Pink, new Vector3(0.69f, 0.19f, 0.25f), new Vector3(0.1f, 0.42f, 0.1f), Quaternion.Euler(90f, 0f, 0f));
    }
}
