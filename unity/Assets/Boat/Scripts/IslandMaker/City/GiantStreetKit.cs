using System.Collections.Generic;
using UnityEngine;
using static GiantCityParts;

// What stands along the girth ropes on the giant's back (docs/design/cities/giant/furniture.md): the kit's own pearl lamp, girth post, hung stall, water skin and hanging table named for the street, and what the kit had none of, on pads and hung like everything here, in four variations: the blowhole well's great skin under its tripod, and a board slung low between two lashed frames.
public static class GiantStreetKit
{
    const string Skin = "great skin", Board = "slung board";

    static readonly KitType[] Pieces =
    {
        KitType.Street(Skin, 2f, 2f, GreatSkin, "the blowhole well's water in a great weed skin hung from a tall tripod on pads, a scale dipper on a cord", "in the middle of the barnacle market"),
        KitType.Street(Board, 1.9f, 1f, SlungBoard, "a board slung low on cords between two lashed frames on pads, level whatever the back does; sit", "either side of the inn's tables"),
    };

    static readonly Dictionary<string, string> Named = new()
    {
        ["lamp post"] = "pearl lamp", ["inn lamp"] = "pearl lamp", ["bench"] = "girth post", ["bollard"] = "girth post", ["stall"] = "hung stall", ["trough"] = "water skin", ["well-head"] = Skin, ["inn table"] = "hanging table", ["inn bench"] = Board,
    };

    static readonly Dictionary<string, Vector3> Flames = new() { ["pearl lamp"] = new Vector3(0.4f, 1.05f, 0.32f), ["hanging table"] = new Vector3(0.7f, 0.84f, 0.4f) };

    public static KitCity Filled(KitCity c) => c.InTheStreet(Pieces, Named, Flames);

    static void GreatSkin(KitRecipe r)
    {
        int n = r.variant.age;
        var top = new Vector3(1f, n == 2 ? 2.6f : 2.4f, 1f);
        foreach (var f in new[] { new Vector3(0.36f, 0f, 0.36f), new Vector3(1.64f, 0f, 0.36f), new Vector3(1f, 0f, 1.62f) })
        {
            Pad(r, f);
            KitParts.Beam(r, Thicket, f + Vector3.up * 0.1f, top, 0.09f);
        }
        KitParts.Lashing(r, top - Vector3.up * 0.1f, 0.2f);
        foreach (float a in new[] { 20f, 140f, 260f })
            KitParts.Beam(r, Rope, top - Vector3.up * 0.15f, new Vector3(1f, 1.42f, 1f) + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, 0.36f), 0.025f, false);
        r.Begin(KitPart.Tub, Weed);
        r.Add(SolidShape.Dome, Weed, new Vector3(1f, 1.05f, 1f), new Vector3(0.92f, n == 1 ? 0.6f : 0.76f, 0.92f), Quaternion.Euler(180f, 0f, 0f));
        r.Begin(KitPart.Lashing, Thicket);
        foreach (float a in new[] { 0f, 45f, 90f, 135f })
            foreach (float side in new[] { -1f, 1f })
            {
                var way = Quaternion.Euler(0f, a, 0f);
                r.Add(SolidShape.Box, Thicket, new Vector3(1f, n == 1 ? 1.35f : 1.43f, 1f) + way * new Vector3(0f, 0f, side * 0.44f), new Vector3(0.38f, 0.05f, 0.05f), way);
            }
        r.Begin(KitPart.Floor, CityLooks.Opening);
        r.Add(SolidShape.Round, CityLooks.Opening, new Vector3(1f, n == 1 ? 1.35f : 1.43f, 1f), new Vector3(0.8f, 0.02f, 0.8f), Quaternion.identity);
        KitParts.Beam(r, Rope, new Vector3(0.6f, 1.5f, 0.66f), new Vector3(0.6f, 0.95f, 0.56f), 0.015f, false);
        r.Begin(KitPart.Tub, n == 3 ? Pearl : Scale);
        r.Add(SolidShape.Dome, n == 3 ? Pearl : Scale, new Vector3(0.6f, 0.9f, 0.55f), new Vector3(0.2f, 0.1f, 0.2f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void SlungBoard(KitRecipe r)
    {
        int n = r.variant.age;
        const float mid = 0.95f, z = 0.5f, apart = 0.6f, half = 0.53f;
        float peak = n == 2 ? 1f : 0.85f;
        foreach (float side in new[] { -1f, 1f })
        {
            float x = mid + side * apart;
            foreach (float foot in new[] { -0.16f, 0.16f })
            {
                Pad(r, new Vector3(x, 0f, z + foot));
                KitParts.Beam(r, Thicket, new Vector3(x, 0.06f, z + foot), new Vector3(x, peak, z), 0.05f);
                KitParts.Beam(r, Rope, new Vector3(x, peak - 0.05f, z), new Vector3(x - side * 0.14f, 0.42f, z + foot * 0.9f), 0.018f, false);
            }
            KitParts.Lashing(r, new Vector3(x, peak - 0.05f, z), 0.08f);
        }
        KitParts.Plank(r, Thicket, new Vector3(mid - half, 0.38f, z - 0.18f), new Vector3(mid + half, 0.42f, n == 1 ? z - 0.02f : z + 0.18f));
        if (n == 1) KitParts.Plank(r, Thicket, new Vector3(mid - half, 0.38f, z + 0.01f), new Vector3(mid + half, 0.42f, z + 0.18f));
        if (n == 3) KitParts.Panel(r, Weed, new Vector3(mid - 0.35f, 0.42f, z - 0.17f), new Vector3(mid + 0.35f, 0.46f, z + 0.17f));
        r.Rest(new Vector3(mid, n == 3 ? 0.46f : 0.42f, z - 0.02f), 180f, RestPose.Slung, 2);
    }
}
