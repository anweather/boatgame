using UnityEngine;
using static GiantCityParts;
using static GiantKit;

// Where the city on the giant's back works and sells: the scale smith, the scale, pearl and rope shops, the fishmonger, the store on its pontoon, the floating pontoon, the racks, the pen and the workshop.
public static class GiantCityWorks
{
    public static void ScaleSmith(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 2.2f, x0 = Inset, z0 = Inset;
        foreach (float x in new[] { x0, x0 + w })
            foreach (float z in new[] { z0, z0 + d })
                Pole(r, new Vector3(x, 0f, z), high);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.2f, z0 + d - 0.08f), new Vector3(x0 + w - 0.06f, high, z0 + d));
        KitParts.Panel(r, Weed, new Vector3(x0, 0.2f, z0 + 0.08f), new Vector3(x0 + 0.08f, high, z0 + d - 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.08f, 0.2f, z0 + 0.08f), new Vector3(x0 + w, high, z0 + d - 0.08f));
        KitParts.ShingleRoof(r, Scale, null, new Vector3(x0 - 0.1f, high, z0 - 0.1f), w + 0.2f, d + 0.2f, 1.3f, false, 1f, 3);
        r.Door(x0 + w * 0.5f, w - 0.4f, 2f, z0, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Scale, new Vector3(x0 + 0.15f, 2f, 0.1f), 1f, SolidShape.Dome, new Vector3(0.4f, 0.12f, 0.3f));
        r.sign = "a shed scale";
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "hanging table"), x0 + w * 0.5f, z0 + d * 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), x0 + w * 0.5f, z0 + d * 0.55f + 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), x0 + 0.9f, z0 + d - 0.8f, 0f);
        r.Place(KitBuildings.Furniture(Id, "pearl lamp"), x0 + w - 0.6f, z0 + d - 0.6f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Scale, new Vector3(x0 - 0.1f, high - 0.2f, z0 - 0.1f), new Vector3(x0 + w + 0.1f, high + 1.3f, z0 + d + 0.1f));
    }

    public static void ScaleSeller(KitRecipe r)
    {
        float w = r.frontage - 0.8f, x0 = 0.4f, z1 = r.depth * 0.5f, d = r.depth - z1 - 0.45f, high = 1.8f, c = x0 + w * 0.5f;
        foreach (float x in new[] { x0, x0 + w })
            foreach (float z in new[] { z1, z1 + d })
                Pole(r, new Vector3(x, 0f, z), high);
        KitParts.Panel(r, Weed, new Vector3(x0, 0.2f, z1 + 0.1f), new Vector3(x0 + 0.08f, high, z1 + d - 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.08f, 0.2f, z1 + 0.1f), new Vector3(x0 + w, high, z1 + d - 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, z1 + d - 0.08f), new Vector3(x0 + w - 0.08f, high, z1 + d));
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(x0 - 0.15f, high, z1 - 0.25f), w + 0.3f, d + 0.4f, 1.2f, false, 1f, 3);
        foreach (float xr in new[] { 0.6f, r.frontage - 0.6f })
        {
            float za = 0.45f, zb = z1 - 0.4f;
            foreach (float z in new[] { za, zb })
            {
                KitParts.Beam(r, Thicket, new Vector3(xr - 0.3f, 0f, z), new Vector3(xr, 1.5f, z), 0.05f);
                KitParts.Beam(r, Thicket, new Vector3(xr + 0.3f, 0f, z), new Vector3(xr, 1.5f, z), 0.05f);
            }
            KitParts.Beam(r, Thicket, new Vector3(xr, 1.5f, za - 0.05f), new Vector3(xr, 1.5f, zb + 0.05f), 0.05f);
            r.Begin(KitPart.Panel, Scale);
            for (float z = za + 0.25f; z < zb - 0.1f; z += 0.42f)
                foreach (float side in new[] { -1f, 1f })
                    r.Add(SolidShape.Dome, Scale, new Vector3(xr + side * 0.17f, 0.85f, z), new Vector3(0.36f, 0.08f, 0.32f), Quaternion.Euler(0f, 0f, side * -68f));
        }
        r.Door(c, 1.2f, 1.7f, 0.45f, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Scale, new Vector3(c - 0.6f, 2.2f, 0.2f), 1f, SolidShape.Dome, new Vector3(0.4f, 0.12f, 0.3f));
        KitParts.Post(r, Thicket, new Vector3(c - 0.6f, 1.75f, 0.2f), 0.5f, 0.06f);
        r.sign = "a scale";
        KitBuildings.Inner(r, Weed, null, x0, z1, w, d, 0.1f, high);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), c, z1 + 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), x0 + 0.85f, z1 + d - 0.8f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z1), new Vector3(x0 + w, high, z1 + d));
        r.Block(SolidShape.Prism, Scale, new Vector3(x0 - 0.15f, high, z1 - 0.25f), new Vector3(x0 + w + 0.15f, high + 1.2f, z1 + d + 0.15f));
        r.Block(SolidShape.Box, Scale, new Vector3(0.3f, 0f, 0.45f), new Vector3(r.frontage - 0.3f, 1.5f, z1 - 0.4f));
    }

    public static void PearlSeller(KitRecipe r)
    {
        float c = r.frontage * 0.5f, reach = Mathf.Min(c - 0.4f, 1.6f), cz = 0.4f + reach, high = 1.9f;
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * (0.5f + i / 3f) + Mathf.PI / 6f;
            var foot = new Vector3(c + Mathf.Cos(a) * reach, 0f, cz + Mathf.Sin(a) * reach);
            Pole(r, foot, high);
            if (i != 3 && i != 4) KitParts.Panel(r, Weed, foot + new Vector3(-0.05f, 0.2f, -0.05f), foot + new Vector3(0.05f, 0.9f, 0.05f));
        }
        r.Begin(KitPart.ShingleRoof, Scale);
        r.Add(SolidShape.Dome, Scale, new Vector3(c, high + 0.8f, cz), new Vector3(reach * 2f + 0.5f, 1.3f, reach * 2f + 0.5f), Quaternion.identity);
        r.Begin(KitPart.Tub, Pearl);
        r.Add(SolidShape.Round, Pearl, new Vector3(c, high + 1.35f, cz), new Vector3(0.3f, 0.3f, 0.3f), Quaternion.identity);
        foreach (float x in new[] { c - 0.75f, c - 0.45f, c + 0.45f, c + 0.75f })
        {
            KitParts.Beam(r, Rope, new Vector3(x, high - 0.05f, cz - reach * 0.85f), new Vector3(x, 1.4f, cz - reach * 0.85f), 0.015f);
            r.Begin(KitPart.Panel, Pearl);
            r.Add(SolidShape.Round, Pearl, new Vector3(x, 1.35f, cz - reach * 0.85f), new Vector3(0.09f, 0.09f, 0.09f), Quaternion.identity);
        }
        float back = cz + reach + 0.4f;
        Pole(r, new Vector3(c - 1.1f, 0f, back + 1.2f), 1.4f);
        Pole(r, new Vector3(c + 1.1f, 0f, back + 1.2f), 1.4f);
        KitParts.Beam(r, Thicket, new Vector3(c - 1.15f, 1.3f, back + 1.2f), new Vector3(c + 1.15f, 1.3f, back + 1.2f), 0.06f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), c, back + 0.4f, 0f);
        r.Door(c, 1.2f, 1.7f, cz - reach * 0.87f, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Pearl, new Vector3(c + reach * 0.5f, 1.85f, 0.15f), 1f, SolidShape.Round, new Vector3(0.25f, 0.25f, 0.25f));
        r.sign = "a pearl";
        r.Inside = true;
        KitParts.RoundFloor(r, Weed, new Vector3(c, 0f, cz), reach - 0.1f, 0.05f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), c, cz + reach * 0.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Round, Weed, new Vector3(c - reach, 0f, cz - reach), new Vector3(c + reach, high, cz + reach));
        r.Block(SolidShape.Dome, Scale, new Vector3(c - reach - 0.25f, high - 0.6f, cz - reach - 0.25f), new Vector3(c + reach + 0.25f, high + 0.7f, cz + reach + 0.25f));
    }

    public static void RopeMaker(KitRecipe r)
    {
        float w = r.frontage - 0.8f, x0 = 0.4f, z0 = 0.4f, c = x0 + w * 0.5f, shed = Mathf.Max(1.8f, r.depth * 0.3f), zs = r.depth - 0.4f - shed;
        for (float z = z0; z < zs - 0.5f; z += 1.4f)
        {
            Pole(r, new Vector3(x0, 0f, z), 1.1f);
            Pole(r, new Vector3(x0 + w, 0f, z), 1.1f);
        }
        KitParts.Screen(r, Thicket, Thicket, new Vector3(x0 + 0.2f, 0.4f, zs - 0.1f), true, w - 0.4f, 0.9f, 4, 1, 0.1f);
        foreach (float x in new[] { x0 + 0.5f, x0 + 0.75f, x0 + w - 0.75f, x0 + w - 0.5f })
            KitParts.Beam(r, Rope, new Vector3(x, 0.85f, z0 + 0.15f), new Vector3(x, 0.85f, zs - 0.12f), 0.04f);
        KitParts.Beam(r, Thicket, new Vector3(x0, 1.0f, z0), new Vector3(x0 + w * 0.3f, 1.0f, z0), 0.08f);
        KitParts.Beam(r, Thicket, new Vector3(x0 + w * 0.7f, 1.0f, z0), new Vector3(x0 + w, 1.0f, z0), 0.08f);
        foreach (float x in new[] { x0, x0 + w })
        {
            Pole(r, new Vector3(x, 0f, zs), 1.3f);
            Pole(r, new Vector3(x, 0f, r.depth - 0.4f), 0.8f);
        }
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, r.depth - 0.48f), new Vector3(x0 + w - 0.08f, 0.8f, r.depth - 0.4f));
        Slope(r, Weed, x0 - 0.1f, x0 + w + 0.1f, zs - 0.1f, 1.38f, r.depth - 0.4f, 0.86f, 0.08f);
        r.Begin(KitPart.Tub, Rope);
        r.Add(SolidShape.Round, Rope, new Vector3(x0 + w - 0.6f, 0.15f, r.depth - 1.1f), new Vector3(0.8f, 0.3f, 0.8f), Quaternion.identity);
        r.Add(SolidShape.Round, Rope, new Vector3(x0 + w - 0.6f, 0.4f, r.depth - 1.1f), new Vector3(0.6f, 0.2f, 0.6f), Quaternion.identity);
        r.Door(c, 1.2f, 1.6f, z0, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Rope, new Vector3(x0 + 0.05f, 1.5f, 0.15f), 1f, SolidShape.Round, new Vector3(0.3f, 0.3f, 0.12f));
        KitParts.Post(r, Thicket, new Vector3(x0 + 0.05f, 0.6f, 0.15f), 0.95f, 0.08f);
        r.sign = "a knot";
        KitBuildings.Inner(r, Weed, null, x0, z0, w, r.depth - z0 - 0.4f, 0.1f, 1f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), x0 + 0.9f, r.depth - 1.25f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Rope, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 1.1f, zs));
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, zs), new Vector3(x0 + w, 1.4f, r.depth - 0.4f));
    }

    public static void Fishmonger(KitRecipe r)
    {
        float w = r.frontage - 0.7f, x0 = 0.35f, z0 = 0.6f, d = Mathf.Min(r.depth - z0 - 0.9f, 4.6f), front = 2.9f, back = 2.4f, c = x0 + w * 0.5f;
        Pole(r, new Vector3(x0, 0f, z0), front);
        Pole(r, new Vector3(x0 + w, 0f, z0), front);
        Pole(r, new Vector3(x0, 0f, z0 + d), back);
        Pole(r, new Vector3(x0 + w, 0f, z0 + d), back);
        Slope(r, Weed, x0 - 0.2f, x0 + w + 0.2f, z0 - 0.4f, front + 0.12f, z0 + d + 0.3f, back - 0.02f, 0.08f);
        KitParts.Beam(r, Thicket, new Vector3(x0, 2.5f, z0 + 0.05f), new Vector3(x0 + w, 2.5f, z0 + 0.05f), 0.07f);
        for (float x = x0 + 0.35f; x < x0 + w - 0.2f; x += 0.45f)
        {
            if (Mathf.Abs(x - c) < 0.7f) continue;
            KitParts.Beam(r, Rope, new Vector3(x, 2.48f, z0 + 0.05f), new Vector3(x, 2.05f, z0 + 0.05f), 0.015f);
            r.Begin(KitPart.Panel, Scale);
            r.Add(SolidShape.Round, Scale, new Vector3(x, 1.75f, z0 + 0.05f), new Vector3(0.14f, 0.6f, 0.06f), Quaternion.identity);
        }
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, z0 + d - 0.07f), new Vector3(x0 + w - 0.08f, 1.1f, z0 + d));
        r.Place(KitBuildings.Furniture(Id, "water skin"), x0 + w - 0.5f, z0 + d + 0.45f, 0f);
        r.Door(c, 1.2f, 1.9f, z0, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Scale, new Vector3(x0 + 0.05f, 2.3f, 0.15f), 1f, SolidShape.Round, new Vector3(0.12f, 0.45f, 0.06f));
        r.sign = "a fish";
        KitBuildings.Inner(r, Weed, null, x0, z0, w, d, 0.1f, 1f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), x0 + 0.85f, z0 + 1.3f, 90f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), c, z0 + d - 1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0 - 0.2f, back - 0.2f, z0 - 0.4f), new Vector3(x0 + w + 0.2f, front + 0.15f, z0 + d + 0.3f));
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0 + d - 0.1f), new Vector3(x0 + w, 1.1f, z0 + d));
    }

    public static void PontoonStore(KitRecipe r)
    {
        float w = r.frontage - 1f, x0 = 0.5f, z0 = 2.2f, d = r.depth - z0 - 0.4f, eave = 0.5f, rise = 3.6f, c = x0 + w * 0.5f, top = eave + rise;
        int frames = Mathf.Max(3, Mathf.RoundToInt(d / 3f));
        for (int i = 0; i <= frames; i++)
        {
            float z = i == 0 ? z0 - 0.35f : z0 + d * i / frames;
            Pad(r, new Vector3(x0 + 0.3f, 0f, z));
            Pad(r, new Vector3(x0 + w - 0.3f, 0f, z));
            KitParts.Beam(r, Thicket, new Vector3(x0 + 0.3f, 0.12f, z), new Vector3(c, top, z), 0.12f);
            KitParts.Beam(r, Thicket, new Vector3(x0 + w - 0.3f, 0.12f, z), new Vector3(c, top, z), 0.12f);
            KitParts.Lashing(r, new Vector3(c, top - 0.1f, z), 0.14f, false);
        }
        KitParts.Beam(r, Thicket, new Vector3(c, top, z0 - 0.2f), new Vector3(c, top, z0 + d + 0.2f), 0.14f);
        KitParts.ShingleRoof(r, Weed, null, new Vector3(x0, eave, z0 - 0.15f), w, d + 0.3f, rise, true, 0f, 1);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.6f, 0.15f, z0 + d - 0.08f), new Vector3(x0 + w - 0.6f, 2.4f, z0 + d));
        float loft = 2.3f;
        KitParts.Decking(r, Thicket, new Vector3(c - 1.6f, loft, z0 + 2.5f), 3.2f, d - 3.5f, 0.08f, 0.5f, true);
        for (float z = z0 + 3f; z < z0 + d - 1f; z += 3f)
        {
            KitParts.Beam(r, Rope, new Vector3(c - 1.4f, loft + 0.08f, z), new Vector3(c - 0.1f, top - 0.1f, z), 0.03f);
            KitParts.Beam(r, Rope, new Vector3(c + 1.4f, loft + 0.08f, z), new Vector3(c + 0.1f, top - 0.1f, z), 0.03f);
        }
        r.Begin(KitPart.Panel, Rope);
        for (float z = z0 + 3f; z < z0 + d - 1.5f; z += 2.5f)
            r.Add(SolidShape.Dome, Rope, new Vector3(c, loft + 0.38f, z), new Vector3(1.6f, 0.6f, 1.4f), Quaternion.identity);
        var chest = KitBuildings.Furniture(Id, "lashed chest");
        for (float z = z0 + 1.2f; z < z0 + d - 1f; z += 3.4f)
        {
            r.Place(chest, x0 + 1.6f, z, 90f);
            r.Place(chest, x0 + w - 1.6f, z, 90f);
        }
        r.Place(KitBuildings.Furniture(Id, "lashing frame"), x0 + 1.6f, 1f, 0f);
        r.Door(c, 2f, 2.4f, z0, 0f);
        r.Block(SolidShape.Prism, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, top, z0 + d), 90f);
    }

    public static void FloatingPontoon(KitRecipe r)
    {
        float f = r.frontage, d = r.depth, c = f * 0.5f, half = ShipBerth.Needs.x * 0.5f + 0.2f, head = 4.2f, deck = 0.58f;
        float inner = c - half - 0.2f, outer = c + half + 0.2f, room = head + 0.2f;
        var lo = new Vector3(c - half, 0f, room);
        var hi = new Vector3(c + half, ShipBerth.Needs.y + 0.3f, d - 0.3f);
        r.ShipOn(lo, hi);
        foreach (var (a, b) in new[] { (0.3f, inner), (outer, f - 0.3f) })
        {
            for (float x = a + 0.25f; x < b - 0.1f; x += 0.9f)
                KitParts.Beam(r, Thicket, new Vector3(x, 0.25f, room), new Vector3(x, 0.25f, d - 0.2f), 0.45f);
            KitParts.Decking(r, Thicket, new Vector3(a, 0.5f, room), b - a, d - 0.2f - room, 0.08f, 0.6f, true);
            for (float z = room + 2f; z < d - 4f; z += 6f)
            {
                float edge = a < c ? b - 0.12f : a + 0.12f, post = a < c ? a + 0.3f : b - 0.3f;
                r.Begin(KitPart.Tub, Barnacle);
                r.Add(SolidShape.Round, Barnacle, new Vector3(edge, 0.35f, z), new Vector3(0.22f, 0.4f, 0.22f), Quaternion.identity);
                KitParts.Post(r, Thicket, new Vector3(post, deck, z + 3f), 0.8f, 0.16f);
                KitParts.Lashing(r, new Vector3(post, deck + 0.6f, z + 3f), 0.16f);
            }
        }
        for (float z = 0.45f; z < head; z += 0.9f)
            KitParts.Beam(r, Thicket, new Vector3(0.3f, 0.25f, z), new Vector3(f - 0.3f, 0.25f, z), 0.45f);
        KitParts.Decking(r, Thicket, new Vector3(0.3f, 0.5f, 0.2f), f - 0.6f, head - 0.2f, 0.08f, 0.6f, false);
        float lx = (0.3f + inner) * 0.5f, rx = (outer + f - 0.3f) * 0.5f, mid = (room + d) * 0.5f;
        r.Begin(KitPart.Beam, Thicket);
        for (int i = 0; i < 4; i++)
            r.Add(SolidShape.Round, Thicket, new Vector3(lx - 0.45f + 0.3f * i, deck + 0.12f + (i % 2) * 0.18f, room + 6f), new Vector3(0.22f, 9f, 0.22f), Quaternion.Euler(90f, 0f, 0f));
        foreach (float z in new[] { room + 3f, room + 6f, room + 9f })
            KitParts.Lashing(r, new Vector3(lx, deck + 0.25f, z), 0.7f, false);
        r.Begin(KitPart.Tub, CityLooks.Rope);
        foreach (float z in new[] { room + 13f, room + 14.3f })
            r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(lx, deck + 0.15f, z), new Vector3(1.1f, 0.3f, 1.1f), Quaternion.identity);
        var chest = KitBuildings.Furniture(Id, "lashed chest");
        r.Place(chest, rx, room + 4f, 90f, deck);
        r.Place(chest, rx, room + 6f, 90f, deck);
        for (int i = 0; i < 5; i++)
            ScaleOn(r, new Vector3(rx, deck + 0.08f + i * 0.09f, room + 10f), 0f, 1.1f - i * 0.12f);
        foreach (float z in new[] { room + 12.5f, room + 15f })
            KitParts.Post(r, Thicket, new Vector3(rx - 0.8f, deck, z), 1.6f, 0.1f);
        KitParts.Beam(r, Thicket, new Vector3(rx - 0.8f, deck + 1.5f, room + 12.4f), new Vector3(rx - 0.8f, deck + 1.5f, room + 15.1f), 0.06f);
        for (float z = room + 12.9f; z < room + 14.8f; z += 0.45f)
            ScaleOn(r, new Vector3(rx - 0.8f, deck + 1.1f, z), 90f, 0.4f);
        r.Place(KitBuildings.Furniture(Id, "lashing frame"), lx, 2.2f, 0f, deck);
        float gantry = hi.y + 1f;
        foreach (float x in new[] { inner - 0.5f, outer + 0.5f })
        {
            KitParts.Post(r, Thicket, new Vector3(x, deck, mid), gantry - deck + 0.1f, 0.24f);
            KitParts.Lashing(r, new Vector3(x, gantry, mid), 0.24f);
        }
        KitParts.Beam(r, Thicket, new Vector3(inner - 0.6f, gantry, mid), new Vector3(outer + 0.6f, gantry, mid), 0.22f);
        KitParts.Beam(r, Rope, new Vector3(c, gantry - 0.12f, mid), new Vector3(c, hi.y + 0.15f, mid), 0.04f);
        r.Door(c, 2.4f, 2.2f, 0.2f, deck);
        r.Block(SolidShape.Box, Thicket, new Vector3(0.3f, 0f, 0.2f), new Vector3(f - 0.3f, deck, head));
        r.Block(SolidShape.Box, Thicket, new Vector3(0.3f, 0f, room), new Vector3(inner, deck, d - 0.2f));
        r.Block(SolidShape.Box, Thicket, new Vector3(outer, 0f, room), new Vector3(f - 0.3f, deck, d - 0.2f));
    }

    public static void Racks(KitRecipe r)
    {
        float w = r.frontage, d = r.depth;
        for (float z = 0.4f; z < d; z += 2.4f)
        {
            Pole(r, new Vector3(0.4f, 0f, z), 2.2f);
            Pole(r, new Vector3(w - 0.4f, 0f, z), 2.2f);
            KitParts.Beam(r, Thicket, new Vector3(0.4f, 2.1f, z), new Vector3(w - 0.4f, 2.1f, z), 0.08f);
            for (float x = 0.9f; x < w - 0.7f; x += 0.5f)
            {
                r.Begin(KitPart.Panel, Scale);
                r.Add(SolidShape.Dome, Scale, new Vector3(x, 1.7f, z), new Vector3(0.35f, 0.1f, 0.3f), Quaternion.Euler(90f, 0f, 0f));
            }
        }
        r.Door(w * 0.5f, 1f, 1.5f, 0.4f);
        r.Block(SolidShape.Box, Scale, new Vector3(0.3f, 0f, 0.3f), new Vector3(w - 0.3f, 2.2f, d - 0.3f));
    }

    public static void Pen(KitRecipe r)
    {
        float w = r.frontage - 0.8f, d = r.depth - 0.8f, x0 = 0.4f, z0 = 0.4f;
        foreach (var (a, b) in new[] { (new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0f, z0)), (new Vector3(x0, 0f, z0 + d), new Vector3(x0 + w, 0f, z0 + d)), (new Vector3(x0, 0f, z0), new Vector3(x0, 0f, z0 + d)), (new Vector3(x0 + w, 0f, z0), new Vector3(x0 + w, 0f, z0 + d)) })
        {
            Pole(r, a, 1.1f);
            var lo = Vector3.Min(a, b) + new Vector3(0f, 0.25f, 0f);
            var hi = Vector3.Max(a, b) + new Vector3(0.06f, 1.05f, 0.06f);
            if (a.z == z0 && b.z == z0)
            {
                KitParts.Panel(r, Weed, lo, new Vector3(x0 + w * 0.5f - 0.6f, hi.y, hi.z));
                KitParts.Panel(r, Weed, new Vector3(x0 + w * 0.5f + 0.6f, lo.y, lo.z), hi);
            }
            else KitParts.Panel(r, Weed, lo, hi);
        }
        r.Door(x0 + w * 0.5f, 1f, 1f, z0, 0f);
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 1.1f, z0 + d));
    }

    public static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Weed, corner = null, plinth = null, roof = Scale, frame = Thicket, bench = Thicket, stock = Rope, trade = Pearl, kind = WorkshopRoof.Dome, lashed = true, high = 2.6f, awning = 1.2f, rise = 1.3f, tradeShape = SolidShape.Round, tradeSize = new Vector3(0.6f, 0.5f, 0.6f) });
}
