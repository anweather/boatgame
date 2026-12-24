using System.Collections.Generic;
using UnityEngine;
using static StiltParts;

// What stands along the stilt city's boardwalks and in its water market (docs/design/cities/stilt/furniture.md): the kit's own canoe stall, mooring post, plank table and mud hearth named for the street, and what the kit had none of, each of the guide's own stuffs in four variations: a wax candle in a shell hung under a nipa hood from a mangrove post, a bench on prop roots, the rain cistern under its nipa roof, a trough hewn from a log, and a mat to sit on at a table a hand high.
public static class StiltStreetKit
{
    const string Post = "candle post", Bench = "root bench", Cistern = "rain cistern", Trough = "dugout trough", Mat = "deck mat";

    static readonly KitType[] Pieces =
    {
        KitType.Street(Post, 0.8f, 0.6f, CandlePost, "a wax candle in a white shell hung from a mangrove post's arm, a little nipa hood over it against the rain", "along the major boardwalks"),
        KitType.Street(Bench, 1.6f, 0.5f, RootBench, "a black mangrove board on arches of prop root; sit", "along the major boardwalks"),
        KitType.Street(Cistern, 1.8f, 1.6f, RainCistern, "a black mangrove box of rain water under a nipa roof that sheds into it, for the channels are brackish", "in the middle of the water market"),
        KitType.Street(Trough, 1.7f, 0.7f, DugoutTrough, "a mangrove log hewn hollow on two cross logs, rain water in it", "round the water market"),
        KitType.Street(Mat, 1.4f, 0.55f, DeckMat, "a nipa mat with a rolled edge to sit on at a low table; sit", "either side of the inn's tables"),
    };

    static readonly Dictionary<string, string> Named = new()
    {
        ["lamp post"] = Post, ["bench"] = Bench, ["bollard"] = "mooring post", ["mooring pile"] = "mooring post", ["raft stall"] = "canoe stall", ["stall"] = "canoe stall", ["trough"] = Trough,
        ["well-head"] = Cistern, ["inn table"] = "plank table", ["inn bench"] = Mat, ["inn fire"] = "mud hearth",
    };

    static readonly Dictionary<string, Vector3> Flames = new()
    {
        [Post] = new Vector3(0.58f, 1.72f, 0.3f), ["plank table"] = new Vector3(0.6f, 0.42f, 0.4f), ["mud hearth"] = new Vector3(0.46f, 0.66f, 0.46f),
    };

    public static KitCity Filled(KitCity c) => c.InTheStreet(Pieces, Named, Flames);

    static void CandlePost(KitRecipe r)
    {
        int n = r.variant.age;
        const float x = 0.16f, z = 0.3f, arm = 2.2f, hung = 0.58f;
        KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), n == 2 ? 2.5f : 2.3f, 0.12f);
        KitParts.Beam(r, Mangrove, new Vector3(x, arm, z), new Vector3(n == 1 ? 0.76f : 0.68f, arm, z), 0.06f);
        if (n != 3) KitParts.Beam(r, Mangrove, new Vector3(x, arm - 0.4f, z), new Vector3(x + 0.26f, arm, z), 0.045f);
        KitParts.Lashing(r, new Vector3(x, arm, z), 0.13f);
        foreach (float side in new[] { -0.1f, 0.1f })
            KitParts.Beam(r, CityLooks.Rope, new Vector3(hung, arm, z), new Vector3(hung + side, 1.56f, z), 0.015f, false);
        r.Begin(KitPart.Pitch, Nipa);
        r.Add(SolidShape.Cone, Nipa, new Vector3(hung, 2.06f, z), new Vector3(0.42f, 0.2f, 0.42f), Quaternion.identity);
        r.Begin(KitPart.Tub, Shell);
        r.Add(SolidShape.Dome, Shell, new Vector3(hung, 1.52f, z), new Vector3(0.28f, 0.12f, 0.28f), Quaternion.Euler(180f, 0f, 0f));
        KitParts.Post(r, Wax, new Vector3(hung, 1.5f, z), 0.13f, 0.06f);
        if (n == 1 || n == 2)
            foreach (float y in new[] { 0.9f, 1.02f })
                KitParts.Panel(r, Shell, new Vector3(x - 0.075f, y, z - 0.075f), new Vector3(x + 0.075f, y + 0.05f, z + 0.075f));
        if (n == 3)
            foreach (float side in new[] { -0.22f, 0.22f })
                KitParts.Beam(r, Mangrove, new Vector3(x - 0.08f, 0f, z + side), new Vector3(x, 0.55f, z), 0.05f);
    }

    static void RootBench(KitRecipe r)
    {
        int n = r.variant.age;
        foreach (float x in n == 2 ? new[] { 0.2f, 0.8f, 1.4f } : new[] { 0.25f, 1.35f })
            KitParts.Arch(r, Mangrove, null, 0.03f, 0.47f, x, 0.07f, 0f, 0f, 0.4f, 0.07f, false);
        if (n == 3) KitParts.Beam(r, Mangrove, new Vector3(0.25f, 0.36f, 0.25f), new Vector3(1.35f, 0.36f, 0.25f), 0.06f);
        KitParts.Plank(r, Black, new Vector3(0f, 0.4f, 0.05f), new Vector3(1.6f, 0.45f, 0.24f));
        KitParts.Plank(r, Black, new Vector3(n == 1 ? 0.06f : 0f, 0.4f, 0.26f), new Vector3(n == 3 ? 1.52f : 1.6f, 0.45f, 0.45f));
        if (n == 1) KitParts.Panel(r, Nipa, new Vector3(0.3f, 0.45f, 0.06f), new Vector3(1.3f, 0.48f, 0.44f));
        r.Rest(new Vector3(0.8f, n == 1 ? 0.48f : 0.45f, 0.25f), 180f, false, 2);
    }

    static void RainCistern(KitRecipe r)
    {
        int n = r.variant.age;
        StreetParts.Basin(r, Black, new Vector3(0.3f, 0f, 0.3f), new Vector3(1.5f, 0.8f, 1.3f), 0.08f);
        foreach (float x in new[] { 0.36f, 1.44f })
            foreach (float z in new[] { 0.24f, 1.36f })
                KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), 2f, 0.1f);
        KitParts.Pitch(r, Nipa, new Vector3(0.9f, 1.98f, 0.8f), 1.7f, 1.5f, n == 2 ? 0.8f : 0.6f, false);
        KitParts.Beam(r, Mangrove, new Vector3(0.3f, 1.9f, 0.8f), new Vector3(1.5f, 1.9f, 0.8f), 0.07f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.9f, 1.88f, 0.8f), new Vector3(0.9f, 1.2f, 0.8f), 0.015f, false);
        KitParts.Tub(r, Nipa, new Vector3(0.9f, 0.98f, 0.8f), 0.26f, 0.22f);
        KitParts.Plank(r, Black, new Vector3(0.3f, 0.8f, 0.24f), new Vector3(1.5f, 0.84f, 0.42f));
        if (n == 1 || n == 3) KitParts.Tub(r, Mangrove, new Vector3(n == 1 ? 0.6f : 1.2f, 0.84f, 0.34f), 0.16f, 0.12f);
    }

    static void DugoutTrough(KitRecipe r)
    {
        int n = r.variant.age;
        foreach (float x in new[] { 0.35f, 1.35f })
            KitParts.Beam(r, Mangrove, new Vector3(x, 0.08f, 0.04f), new Vector3(x, 0.08f, 0.66f), 0.14f);
        r.Begin(KitPart.Tub, Black);
        r.Add(SolidShape.Round, Black, new Vector3(0.85f, 0.36f, 0.35f), new Vector3(0.46f, n == 2 ? 1.4f : 1.64f, 0.5f), Quaternion.Euler(0f, 0f, 90f));
        KitBuildings.Slab(r, KitPart.Floor, CityLooks.Opening, new Vector3(0.24f, 0.56f, 0.24f), new Vector3(1.46f, 0.6f, 0.46f));
        foreach (float z in new[] { 0.19f, 0.46f })
            KitParts.Plank(r, Black, new Vector3(0.2f, 0.5f, z), new Vector3(1.5f, n == 1 ? 0.66f : 0.63f, z + 0.05f));
        if (n == 3) KitParts.Tub(r, Nipa, new Vector3(1.38f, 0.6f, 0.35f), 0.18f, 0.12f);
    }

    static void DeckMat(KitRecipe r)
    {
        int n = r.variant.age;
        KitBuildings.Slab(r, KitPart.Floor, n == 2 ? OldNipa : Nipa, new Vector3(0f, 0f, 0f), new Vector3(1.4f, 0.04f, 0.45f));
        r.Begin(KitPart.Panel, n == 1 ? Tannin : Nipa);
        r.Add(SolidShape.Round, n == 1 ? Tannin : Nipa, new Vector3(0.7f, 0.07f, 0.47f), new Vector3(0.13f, 1.36f, 0.13f), Quaternion.Euler(0f, 0f, 90f));
        if (n == 3) KitParts.Panel(r, Tannin, new Vector3(0.12f, 0.04f, 0.06f), new Vector3(0.62f, 0.1f, 0.4f));
        r.Rest(new Vector3(0.7f, 0.04f, 0.2f), 180f, RestPose.Floor, 2);
    }
}
