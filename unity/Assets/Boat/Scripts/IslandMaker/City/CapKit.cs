using UnityEngine;

// The town in the mushroom caps (C31; the fungus wood's great settlement in Sites, "rope bridges between the caps; glowing lanterns"): walls carved from giant cap flesh, light as cork, on footings of soft tuff, domed cap roofs overhanging like the caps themselves, shelf fungus for balconies and shelves, puffball for cushions, glow moss and lantern caps for light, lilac sand for floors and cloth dyed purple; the cap house, the queen cap hall, the spore market under a cap canopy, the dye works, the spore mill, the root cellar and the rope bridges; and its furniture, puffball pouffes, shelf benches grown on the wall, cap-flesh beds, mushroom tables of a stem and a cap, tuff niches, lantern caps and glow-moss jars, the tuff stove, stalls under a parasol cap, a glow-moss lamp post, a tuff basin, and its signs: a loaf of spore bread hung from a shelf-fungus bracket over a board whose letters are painted in glow moss, so they shine at night.
public static class CapKit
{
    const string Id = "cap";
    const string Flesh = "cap.capflesh", Shelf = "cap.shelf", Puff = "cap.puffball", Glow = "cap.glowmoss", Tuff = "cap.tuff", Lilac = "cap.lilac", Dye = "cap.dye", Lantern = "cap.lantern";
    const float Inset = 0.4f;

    public static readonly KitCity City = new KitCity(Id, "fungus", "capcity", "the town in the caps", "letters painted in glow moss on a shelf-fungus board, shining at night",
        new[]
        {
            new KitType("cap house", BuildingRole.House, false, 6f, 8f, House, "round-cornered walls of carved cap flesh on a tuff footing under a domed cap roof that overhangs like a mushroom's, a shelf-fungus balcony"),
            new KitType("queen cap hall", BuildingRole.Great, true, 20f, 20f, Hall, "the great building: a hall under one vast domed cap on a stem of tuff, glow moss up its walls"),
            new KitType("spore market", BuildingRole.Market, true, 16f, 16f, Market, "stalls round a ring under a canopy of caps on stalks"),
            new KitType("dye works", BuildingRole.Shop, true, 7f, 9f, DyeWorks, "vats of purple dye under a cap roof, cloth hung across the front"),
            new KitType("spore mill", BuildingRole.Shop, true, 7f, 8f, Mill, "where spore flour is ground between tuff stones and baked: the quern, the stove, the counter"),
            new KitType("root cellar", BuildingRole.Work, false, 5f, 6f, Cellar, "a tuff arch into the low roots, the store cool and dark"),
            new KitType("cap tower", BuildingRole.Work, false, 5f, 5f, CapTower, "a tall stem of tuff and flesh to a cap high in the canopy, where the bridges start"),
            new KitType("rope bridge", BuildingRole.Street, false, 14f, 2f, RopeBridge, "a rope bridge of shelf-fungus boards between two caps"),
        },
        new[]
        {
            new KitType("puffball pouffe", BuildingRole.Furniture, false, 0.6f, 0.6f, Pouffe, "a dried puffball, springy; sit"),
            new KitType("shelf bench", BuildingRole.Furniture, false, 1.6f, 0.6f, ShelfBench, "a shelf fungus grown out from a tuff block as a seat; sit"),
            new KitType("cap bed", BuildingRole.Furniture, false, 2f, 1.2f, Bed, "a hollow carved in a cap-flesh block, lined with puffball down, a dyed cover; lie"),
            new KitType("mushroom table", BuildingRole.Furniture, false, 1f, 1f, Table, "a stem with its cap, cut flat"),
            new KitType("tuff niche", BuildingRole.Furniture, false, 1f, 0.5f, Niche, "a tuff block hollowed into shelves: the store"),
            new KitType("lantern cap", BuildingRole.Furniture, false, 0.4f, 0.4f, LanternCap, "a glowing lantern cap hung from a shelf-fungus crook"),
            new KitType("tuff stove", BuildingRole.Furniture, false, 1.2f, 1f, Stove, "a tuff box stove with a flue, away from the flesh walls"),
            new KitType("parasol stall", BuildingRole.Furniture, false, 2f, 2.4f, Stall, "a counter of shelf fungus under a small cap on its stalk"),
            new KitType("glow post", BuildingRole.Furniture, false, 0.5f, 0.5f, GlowPost, "a stalk carrying a jar of glow moss: the street's lamp"),
            new KitType("tuff basin", BuildingRole.Furniture, false, 1f, 1f, Basin, "a basin cut in tuff where the drip from the caps is caught"),
            new KitType("quern", BuildingRole.Furniture, false, 0.8f, 0.8f, Quern, "two tuff stones on a stand for grinding spore flour"),
            new KitType("sign", BuildingRole.Furniture, false, 1.4f, 0.5f, SignPiece, "a loaf hung from a shelf-fungus bracket over a glow-lettered board"),
        });

    static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f - 0.8f, d = Mathf.Min(r.depth - Inset * 2f - 0.8f, 6f), x0 = Inset + 0.4f, z0 = Inset + 0.4f, high = v.tall == 1 ? 4.6f : 2.8f;
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(x0 - 0.1f, 0f, z0 - 0.1f), new Vector3(x0 + w + 0.1f, 0.4f, z0 + d + 0.1f));
        r.floor = 0.4f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        var front = new System.Collections.Generic.List<KitOpening>(KitBuildings.Front(r, w, door, 2, 0.8f));
        if (v.tall == 1) front.Add(new KitOpening(w * 0.5f - 0.4f, 0.8f, 1f, 3f));
        KitBuildings.Shell(r, Flesh, null, null, x0, z0, w, d, high, 0.45f, 0f, front.ToArray());
        r.Door(x0 + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        float capHigh = 1.4f + 0.2f * v.age;
        r.Begin(KitPart.Pitch, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(x0 + w * 0.5f, 0.4f + high + capHigh * 0.5f, z0 + d * 0.5f), new Vector3(w + 1.4f, capHigh, d + 1.4f), Quaternion.identity);
        if (v.extra == 1) KitParts.Plank(r, Shelf, new Vector3(x0 + w * 0.25f, 0.4f + high - 1.2f, z0 - 0.7f), new Vector3(x0 + w * 0.75f, 0.4f + high - 1.1f, z0));
        KitBuildings.Slab(r, KitPart.Panel, Glow, new Vector3(x0 + door - 0.7f, 0.4f, z0 - 0.04f), new Vector3(x0 + door - 0.6f, 1.4f, z0));
        r.floor = 0f;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.4f, z0 + d));
        r.Block(SolidShape.Dome, Flesh, new Vector3(x0 - 0.7f, high + 0.4f, z0 - 0.7f), new Vector3(x0 + w + 0.7f, high + 0.4f + capHigh, z0 + d + 0.7f));
    }

    static void Hall(KitRecipe r)
    {
        float w = r.frontage - 3f, d = r.depth - 3f, x0 = 1.5f, z0 = 1.5f, high = 5f;
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.5f, z0 + d));
        r.floor = 0.5f;
        var side = new[] { new KitOpening(2f, 1.2f, 2.4f, 1.2f), new KitOpening(d - 4f, 1.2f, 2.4f, 1.2f) };
        KitBuildings.Shell(r, Flesh, Tuff, null, x0, z0, w, d, high, 0.6f, 0f, new[] { new KitOpening(w * 0.5f - 1.5f, 3f, 3.2f) }, null, side, side);
        r.Door(x0 + w * 0.5f, 3f, 3.2f, z0);
        r.Begin(KitPart.Pitch, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(x0 + w * 0.5f, 0.5f + high + 2.5f, z0 + d * 0.5f), new Vector3(r.frontage - 0.2f, 5f, r.depth - 0.2f), Quaternion.identity);
        for (float x = x0 + 1f; x < x0 + w - 0.5f; x += 2.5f) KitBuildings.Slab(r, KitPart.Panel, Glow, new Vector3(x, 0.5f, z0 - 0.05f), new Vector3(x + 0.12f, 0.5f + high, z0));
        KitBuildings.Inner(r, Lilac, Glow, x0, z0, w, d, 0.6f, high);
        KitParts.Tower(r, Tuff, null, new Vector3(x0 + w * 0.5f, 0.5f, z0 + d * 0.6f), 1.4f, 1.4f, high, TowerHead.None, 0f);
        var pouffe = KitBuildings.Furniture(Id, "puffball pouffe");
        for (int i = 0; i < 8; i++)
        {
            float a = Mathf.PI * 2f * i / 8f;
            r.Place(pouffe, x0 + w * 0.5f + Mathf.Cos(a) * 3.2f, z0 + d * 0.6f + Mathf.Sin(a) * 3.2f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "shelf bench"), x0 + 1.4f, z0 + d * 0.5f, 90f);
        r.Place(KitBuildings.Furniture(Id, "shelf bench"), x0 + w - 1.4f, z0 + d * 0.5f, 270f);
        r.Place(KitBuildings.Furniture(Id, "tuff stove"), x0 + w * 0.5f, z0 + d - 1.3f, 180f);
        r.Place(KitBuildings.Furniture(Id, "lantern cap"), x0 + 1.4f, z0 + d - 1.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lantern cap"), x0 + w - 1.4f, z0 + d - 1.4f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.5f, z0 + d));
        r.Block(SolidShape.Dome, Flesh, new Vector3(0.1f, high + 0.5f, 0.1f), new Vector3(r.frontage - 0.1f, high + 5.5f, r.depth - 0.1f));
    }

    static void Market(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, cz = d * 0.5f;
        KitParts.Floor(r, Lilac, new Vector3(0.5f, 0f, 0.5f), new Vector3(w - 0.5f, 0.05f, d - 0.5f));
        r.floor = 0.05f;
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * 2f * i / 6f + 0.4f;
            var foot = new Vector3(cx + Mathf.Cos(a) * (w * 0.32f), 0.05f, cz + Mathf.Sin(a) * (d * 0.32f));
            KitParts.Tower(r, Flesh, Flesh, foot, 0.6f, 0.6f, 5.5f, TowerHead.Dome, 1.2f, 6f);
        }
        r.Begin(KitPart.Pitch, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(cx, 6.2f, cz), new Vector3(w * 0.5f, 1.6f, d * 0.5f), Quaternion.identity);
        KitParts.Post(r, Flesh, new Vector3(cx, 0.05f, cz), 5.4f, 0.7f);
        r.Door(cx, 4f, 4f, 0.5f);
        r.Inside = true;
        var stall = KitBuildings.Furniture(Id, "parasol stall");
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * 2f * i / 6f + 0.4f + Mathf.PI / 6f;
            if (Mathf.Sin(a) < -0.85f) continue;
            r.Place(stall, cx + Mathf.Cos(a) * (w * 0.3f), cz + Mathf.Sin(a) * (d * 0.3f), 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "tuff basin"), cx + 1.5f, cz, 0f);
        r.Place(KitBuildings.Furniture(Id, "glow post"), cx - 1.2f, cz, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Dome, Flesh, new Vector3(1.5f, 4.5f, 1.5f), new Vector3(w - 1.5f, 7f, d - 1.5f));
    }

    static void DyeWorks(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f - 0.8f, x0 = Inset, z0 = Inset + 0.8f, high = 3f;
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.45f, 0.4f, new[] { new KitOpening(w * 0.5f - 1f, 2f, 2.3f) });
        r.Door(x0 + w * 0.5f, 2f, 2.3f, z0);
        r.Begin(KitPart.Pitch, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(x0 + w * 0.5f, high + 0.8f, z0 + d * 0.5f), new Vector3(w + 0.6f, 1.6f, d + 0.6f), Quaternion.identity);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(x0, 2.3f, Inset + 0.2f), new Vector3(x0 + w, 2.3f, Inset + 0.2f), 0.02f);
        KitParts.Panel(r, Dye, new Vector3(x0 + 0.3f, 1.1f, Inset + 0.19f), new Vector3(x0 + 1.6f, 2.3f, Inset + 0.21f));
        KitParts.Panel(r, Dye, new Vector3(x0 + w - 1.6f, 1.1f, Inset + 0.19f), new Vector3(x0 + w - 0.3f, 2.3f, Inset + 0.21f));
        KitBuildings.Sign(r, Shelf, Shelf, Dye, new Vector3(x0 + 0.1f, 2.8f, Inset + 0.5f), 1f, SolidShape.Box, new Vector3(0.4f, 0.6f, 0.03f));
        r.sign = "a hank of purple cloth";
        KitBuildings.Inner(r, Lilac, null, x0, z0, w, d, 0.45f, 0f);
        r.Inside = true;
        KitParts.Tub(r, Tuff, new Vector3(x0 + 1.4f, 0f, z0 + d - 1.4f), 1.2f, 0.8f);
        KitParts.Tub(r, Tuff, new Vector3(x0 + w - 1.4f, 0f, z0 + d - 1.4f), 1.2f, 0.8f);
        r.Place(KitBuildings.Furniture(Id, "tuff niche"), x0 + w * 0.5f, z0 + d - 0.7f, 180f);
        r.Place(KitBuildings.Furniture(Id, "puffball pouffe"), x0 + 1f, z0 + d * 0.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Flesh, new Vector3(x0 - 0.3f, high, z0 - 0.3f), new Vector3(x0 + w + 0.3f, high + 1.6f, z0 + d + 0.3f));
    }

    static void Mill(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f - 0.6f, x0 = Inset, z0 = Inset + 0.6f, high = 3f;
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.45f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 2, 0.9f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        r.Begin(KitPart.Pitch, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(x0 + w * 0.5f, high + 0.8f, z0 + d * 0.5f), new Vector3(w + 0.6f, 1.6f, d + 0.6f), Quaternion.identity);
        KitBuildings.Sign(r, Shelf, Shelf, Puff, new Vector3(x0 + 0.1f, 2.8f, Inset + 0.3f), 1f, SolidShape.Dome, new Vector3(0.45f, 0.25f, 0.3f));
        r.sign = "a loaf of spore bread";
        KitBuildings.Inner(r, Lilac, null, x0, z0, w, d, 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "quern"), x0 + 1.2f, z0 + d - 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "tuff stove"), x0 + w - 1.2f, z0 + d - 1.1f, 180f);
        r.Place(KitBuildings.Furniture(Id, "mushroom table"), x0 + w * 0.5f, z0 + 2.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "tuff niche"), x0 + 0.75f, z0 + d * 0.45f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Flesh, new Vector3(x0 - 0.3f, high, z0 - 0.3f), new Vector3(x0 + w + 0.3f, high + 1.6f, z0 + d + 0.3f));
    }

    static void Cellar(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f;
        KitBuildings.Slab(r, KitPart.Wall, Tuff, new Vector3(Inset, 0f, Inset + 0.6f), new Vector3(Inset + w, 2.6f, Inset + d));
        KitParts.Arch(r, Tuff, Tuff, Inset + 1f, Inset + w - 1f, Inset + 0.3f, 0.6f, 0f, 1.4f, (w - 2f) * 0.5f, 0.45f);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(Inset + 1.3f, 0f, Inset + 0.55f), new Vector3(Inset + w - 1.3f, 1.4f + (w - 2f) * 0.4f, Inset + 0.62f));
        r.Door(Inset + w * 0.5f, w - 2.6f, 1.9f, Inset);
        r.Block(SolidShape.Box, Tuff, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, 2.6f, Inset + d));
    }

    static void CapTower(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(c - 1.2f, 0f, c - 1.2f), new Vector3(c + 1.2f, 0.8f, c + 1.2f));
        KitParts.Tower(r, Flesh, Flesh, new Vector3(c, 0.8f, c), 1.6f, 1.6f, 12f, TowerHead.Dome, 1.6f, 2.8f);
        KitParts.Stair(r, Shelf, null, new Vector3(c + 0.8f, 0f, 0.2f), 0.8f, 3.6f, 0f, 2.4f, true);
        r.Door(c + 1.2f, 0.8f, 2f, 0.2f);
        r.Block(SolidShape.Box, Flesh, new Vector3(c - 0.8f, 0f, c - 0.8f), new Vector3(c + 0.8f, 11.2f, c + 0.8f));
        r.Block(SolidShape.Dome, Flesh, new Vector3(0.2f, 11.2f, 0.2f), new Vector3(r.frontage - 0.2f, 12.8f, r.depth - 0.2f));
    }

    static void RopeBridge(KitRecipe r)
    {
        KitParts.Bridge(r, Shelf, CityLooks.Rope, Flesh, 0.2f, r.frontage - 0.2f, 0.3f, r.depth - 0.6f, 6f, 0.8f, 0.05f);
        r.Block(SolidShape.Box, Shelf, new Vector3(0.2f, 5f, 0.3f), new Vector3(r.frontage - 0.2f, 6f, r.depth - 0.3f));
    }

    static void Pouffe(KitRecipe r)
    {
        r.Begin(KitPart.Floor, Puff);
        r.Add(SolidShape.Dome, Puff, new Vector3(0.3f, 0.21f, 0.3f), new Vector3(0.58f, 0.42f, 0.58f), Quaternion.identity);
        r.Rest(new Vector3(0.3f, 0.42f, 0.3f), 180f, false);
    }

    static void ShelfBench(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Tuff, new Vector3(0f, 0f, 0.3f), new Vector3(1.6f, 1f, 0.5f));
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Dome, Shelf, new Vector3(0.8f, 0.42f, 0.3f), new Vector3(1.5f, 0.12f, 0.6f), Quaternion.identity);
        r.Rest(new Vector3(0.8f, 0.48f, 0.2f), 180f, false, 2);
    }

    static void Bed(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Wall, Flesh, new Vector3(0f, 0f, 0f), new Vector3(2f, 0.45f, 1.2f));
        KitBuildings.Slab(r, KitPart.Floor, Puff, new Vector3(0.1f, 0.45f, 0.1f), new Vector3(1.9f, 0.55f, 1.1f));
        KitParts.Panel(r, Dye, new Vector3(0.6f, 0.55f, 0.05f), new Vector3(1.95f, 0.58f, 1.15f));
        r.Rest(new Vector3(1f, 0.58f, 0.6f), 90f, true);
    }

    static void Table(KitRecipe r)
    {
        KitParts.Post(r, Flesh, new Vector3(0.5f, 0f, 0.5f), 0.66f, 0.25f);
        r.Begin(KitPart.Plank, Flesh);
        r.Add(SolidShape.Dome, Flesh, new Vector3(0.5f, 0.74f, 0.5f), new Vector3(1f, 0.16f, 1f), Quaternion.identity);
    }

    static void Niche(KitRecipe r)
    {
        KitParts.Wall(r, Tuff, null, null, new Vector3(0f, 0f, 0f), true, 1f, 1.6f, 0.5f, 0f, new KitOpening(0.15f, 0.7f, 0.45f, 0.2f), new KitOpening(0.15f, 0.7f, 0.45f, 0.9f));
        KitBuildings.Slab(r, KitPart.Tub, Lantern, new Vector3(0.3f, 0.9f, 0.1f), new Vector3(0.5f, 1.05f, 0.3f));
    }

    static void LanternCap(KitRecipe r)
    {
        KitParts.Post(r, Shelf, new Vector3(0.1f, 0f, 0.2f), 1.6f, 0.06f);
        KitParts.Beam(r, Shelf, new Vector3(0.1f, 1.55f, 0.2f), new Vector3(0.3f, 1.55f, 0.2f), 0.04f);
        r.Begin(KitPart.Tub, Lantern);
        r.Add(SolidShape.Dome, Lantern, new Vector3(0.3f, 1.35f, 0.2f), new Vector3(0.18f, 0.16f, 0.18f), Quaternion.identity);
    }

    static void Stove(KitRecipe r)
    {
        KitParts.Wall(r, Tuff, null, null, new Vector3(0f, 0f, 0f), true, 1.2f, 0.8f, 0.9f, 0f, new KitOpening(0.35f, 0.5f, 0.35f, 0.15f));
        KitParts.Tower(r, Tuff, null, new Vector3(0.6f, 0.8f, 0.7f), 0.3f, 0.3f, 1.6f, TowerHead.None, 0f);
    }

    static void Stall(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.2f, 0f, 0.3f), new Vector3(0.5f, 0.8f, 0.9f));
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(1.5f, 0f, 0.3f), new Vector3(1.8f, 0.8f, 0.9f));
        KitParts.Plank(r, Shelf, new Vector3(0.1f, 0.8f, 0.2f), new Vector3(1.9f, 0.86f, 1f));
        KitParts.Tower(r, Flesh, Flesh, new Vector3(1f, 0f, 1.4f), 0.14f, 0.14f, 2.6f, TowerHead.Dome, 0.5f, 13f);
    }

    static void GlowPost(KitRecipe r)
    {
        KitParts.Post(r, Flesh, new Vector3(0.25f, 0f, 0.25f), 2.2f, 0.12f);
        KitParts.Tub(r, Glow, new Vector3(0.25f, 2.2f, 0.25f), 0.3f, 0.3f);
    }

    static void Basin(KitRecipe r) => KitParts.Tub(r, Tuff, new Vector3(0.5f, 0f, 0.5f), 0.9f, 0.6f);

    static void Quern(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(0.1f, 0f, 0.1f), new Vector3(0.7f, 0.5f, 0.7f));
        KitParts.Tub(r, Tuff, new Vector3(0.4f, 0.5f, 0.4f), 0.55f, 0.15f);
        KitParts.Post(r, Shelf, new Vector3(0.6f, 0.65f, 0.4f), 0.3f, 0.04f);
    }

    static void SignPiece(KitRecipe r) => KitBuildings.Sign(r, Shelf, Shelf, Puff, new Vector3(0.1f, 1.2f, 0.15f), 1f, SolidShape.Dome, new Vector3(0.45f, 0.25f, 0.3f));
}
