using System.Collections.Generic;
using UnityEngine;
using static RookeryKit;

// What stands along the cliff city's galleries, stairs and quay (docs/design/cities/rookery/furniture.md): the kit's own oil bowl, ledge seat, egg stall, cistern, windlass, basalt table and hearth named for the street, and what the kit had none of, cut from the cliff's own black columns in four variations: a cluster of basalt columns to moor to, a trough and a low form to sit on.
public static class RookeryStreetKit
{
    const string Columns = "basalt columns", Trough = "basalt trough", Form = "basalt form";

    static readonly KitType[] Pieces =
    {
        KitType.Street(Columns, 0.7f, 0.7f, BasaltColumns, "a cluster of basalt columns broken off at uneven heights, a rope round the tallest", "along the quay"),
        KitType.Street(Trough, 1.5f, 0.6f, BasaltTrough, "a trough of basalt slabs on edge, caught rain in it, its lip whitened by the birds", "round the egg market"),
        KitType.Street(Form, 1.4f, 0.45f, BasaltForm, "a basalt slab on two stones with a tussock cushion; sit", "either side of the inn's tables"),
    };

    static readonly Dictionary<string, string> Named = new()
    {
        ["lamp post"] = "oil bowl", ["bench"] = "basalt seat", ["bollard"] = Columns, ["stall"] = "egg stall", ["trough"] = Trough, ["well-head"] = "cistern", ["rope lift"] = "windlass",
        ["inn table"] = "basalt table", ["inn bench"] = Form, ["inn fire"] = "basalt hearth",
    };

    static readonly Dictionary<string, Vector3> Flames = new()
    {
        ["oil bowl"] = new Vector3(0.2f, 1.14f, 0.2f), ["basalt table"] = new Vector3(0.65f, 0.83f, 0.4f), ["basalt hearth"] = new Vector3(0.7f, 0.2f, 0.38f),
    };

    public static KitCity Filled(KitCity c) => c.InTheStreet(Pieces, Named, Flames);

    static void Column(KitRecipe r, float x, float z, float wide, float high, float turn)
    {
        r.Begin(KitPart.Post, Basalt);
        foreach (float a in new[] { 0f, 60f, 120f })
            r.Add(SolidShape.Box, Basalt, new Vector3(x, high * 0.5f - a * 1e-4f, z), new Vector3(wide, high, wide * 0.577f), Quaternion.Euler(0f, turn + a, 0f));
    }

    static void BasaltColumns(KitRecipe r)
    {
        int n = r.variant.age;
        float tall = n == 1 ? 0.7f : n == 2 ? 0.95f : 0.82f;
        Column(r, 0.35f, 0.42f, 0.3f, tall, 0f);
        Column(r, 0.2f, 0.2f, 0.26f, tall * (n == 3 ? 0.75f : 0.5f), 0f);
        Column(r, 0.5f, 0.2f, 0.26f, tall * (n == 1 ? 0.62f : 0.34f), 0f);
        if (n == 2) Column(r, 0.56f, 0.5f, 0.2f, 0.2f, 0f);
        for (int k = 0; k < (n == 3 ? 3 : 2); k++) KitParts.Lashing(r, new Vector3(0.35f, tall - 0.16f - k * 0.07f, 0.42f), 0.32f);
        r.Begin(KitPart.Panel, Guano);
        r.Add(SolidShape.Dome, Guano, new Vector3(0.35f, tall, 0.42f), new Vector3(0.2f, 0.03f, 0.16f), Quaternion.identity);
    }

    static void BasaltTrough(KitRecipe r)
    {
        int n = r.variant.age;
        float high = n == 1 ? 0.42f : 0.5f;
        if (n == 2)
            foreach (float x in new[] { 0.1f, 1.1f })
                KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(x, 0f, 0.06f), new Vector3(x + 0.3f, 0.14f, 0.54f));
        StreetParts.Basin(r, Basalt, new Vector3(0.03f, n == 2 ? 0.14f : 0f, 0.05f), new Vector3(1.47f, high, 0.55f), 0.09f);
        KitParts.Panel(r, Guano, new Vector3(n == 3 ? 0.8f : 0.2f, high, 0.46f), new Vector3(n == 3 ? 1.4f : 0.7f, high + 0.012f, 0.55f));
        if (n == 1) KitParts.Tub(r, Scrub, new Vector3(1.28f, high, 0.12f), 0.2f, 0.16f);
    }

    static void BasaltForm(KitRecipe r)
    {
        int n = r.variant.age;
        foreach (float x in n == 2 ? new[] { 0.08f, 0.6f, 1.1f } : new[] { 0.14f, 1.02f })
            KitBuildings.Slab(r, KitPart.Footing, Basalt, new Vector3(x, 0f, 0.07f), new Vector3(x + 0.24f, 0.31f, 0.38f));
        KitBuildings.Slab(r, KitPart.Plank, Basalt, new Vector3(0f, 0.31f, 0.01f), new Vector3(n == 1 ? 1.32f : 1.4f, 0.41f, 0.44f));
        foreach (float x in n == 3 ? new[] { 0.08f, 0.74f } : new[] { 0.08f })
            KitParts.Panel(r, Tussock, new Vector3(x, 0.41f, 0.05f), new Vector3(x + (n == 3 ? 0.56f : 1.16f), 0.46f, 0.4f));
        r.Rest(new Vector3(0.68f, 0.46f, 0.2f), 180f, false, 2);
    }
}
