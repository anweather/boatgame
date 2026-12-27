using UnityEngine;
using static CapKit;

// Where the cap town works and stores (CapKit): the root slip, the spore mill, the dye house, the lantern works, the spore store, the fish landing.
public static class CapWorkBuildings
{
    const float Inset = 0.4f;

    internal static void RootSlip(KitRecipe r)
    {
        var need = ShipBerth.Needs;
        float w = r.frontage, d = r.depth, cx = w * 0.5f, half = need.x * 0.5f, keel = 0.9f;
        float z0 = d - need.z - 1.5f, z1 = d - 1.5f, top = keel + need.y;
        KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(cx - 2.6f, 0f, 1.2f), new Vector3(cx + 2.6f, 0.2f, d - 0.05f));
        foreach (float s in new[] { -1.4f, 1.4f }) KitParts.Plank(r, Shelf, new Vector3(cx + s - 0.15f, 0.2f, 1.4f), new Vector3(cx + s + 0.15f, 0.32f, d - 0.1f));
        for (float z = z0 + 1f; z < z1 - 0.5f; z += 3f)
            KitBuildings.Slab(r, KitPart.Footing, Tuff, new Vector3(cx - 0.55f, 0.32f, z), new Vector3(cx + 0.55f, keel, z + 0.6f));
        for (int i = 0; i < 5; i++)
        {
            float z = z0 + 3f + i * (need.z - 6f) / 4f;
            foreach (float s in new[] { -1f, 1f })
                KitParts.Beam(r, Shelf, new Vector3(cx + s * (half + 2.3f), 0.1f, z), new Vector3(cx + s * (half + 0.35f), keel + 2.6f, z), 0.16f);
        }
        float legs = half + 1.3f, zl = z0 + 5f, legHigh = top + 2.6f;
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Post(r, Flesh, new Vector3(cx + s * legs, 0f, zl), legHigh, 0.45f);
            KitParts.Lashing(r, new Vector3(cx + s * legs, legHigh - 0.4f, zl), 0.45f);
        }
        KitParts.Beam(r, Shelf, new Vector3(cx - legs, legHigh - 0.4f, zl), new Vector3(cx + legs, legHigh - 0.4f, zl), 0.25f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, legHigh - 0.55f, zl), new Vector3(cx, top + 0.3f, zl), 0.04f);
        float shed = z0 - 0.4f, posts = 3.4f;
        foreach (float x in new[] { 0.5f, w - 0.5f })
            foreach (float z in new[] { 1.6f, shed - 0.4f })
                KitParts.Post(r, Flesh, new Vector3(x, 0f, z), posts, 0.35f);
        KitParts.Tower(r, Flesh, SkinOf(r), new Vector3(cx, posts, (shed + 0.6f) * 0.5f), w - 0.4f, shed - 0.6f, 2.2f, TowerHead.Dome, 2.2f);
        float stack = cx - 3.2f;
        for (int k = 0; k < 4; k++)
            KitParts.Plank(r, Shelf, new Vector3(0.9f, 0.1f + k * 0.22f, 3.2f), new Vector3(stack, 0.28f + k * 0.22f, shed - 1.2f));
        KitBuildings.Slab(r, KitPart.Plank, Flesh, new Vector3(w - stack + 0.4f, 0f, shed - 3.6f), new Vector3(w - 0.9f, 1.1f, shed - 1.2f));
        KitParts.Tub(r, CityLooks.Rope, new Vector3(w - 1.6f, 0f, 2.6f), 0.9f, 0.5f);
        KitParts.Wall(r, Tuff, null, null, new Vector3(w - stack + 0.2f, 0f, 3.4f), true, stack - 1.1f, 2.2f, 0.35f, 0f);
        r.Place(CapKit.Piece("tuff stove"), w - stack * 0.5f - 0.2f, 4.6f, 180f);
        KitParts.Arch(r, Flesh, Tuff, 0.6f, w - 0.6f, 0.45f, 0.5f, 0f, 1f, (w - 1.2f) * 0.35f, 0.5f);
        r.Door(cx, 3f, 3f, 0.2f);
        r.ShipOn(new Vector3(cx - half, keel, z0), new Vector3(cx + half, top, z1));
        r.Block(SolidShape.Box, Tuff, new Vector3(cx - 2.6f, 0f, 1.2f), new Vector3(cx + 2.6f, keel, d - 0.05f));
        r.Block(SolidShape.Dome, SkinOf(r), new Vector3(0.2f, posts, 0.6f), new Vector3(w - 0.2f, posts + 2.2f, shed));
        r.Block(SolidShape.Box, Flesh, new Vector3(cx - legs - 0.2f, 0f, zl - 0.2f), new Vector3(cx + legs + 0.2f, legHigh, zl + 0.2f));
    }

    internal static void SporeMill(KitRecipe r)
    {
        float x0 = Inset, z0 = Inset, w = r.frontage - 2.4f, d = r.depth * 0.5f, high = 2.6f;
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.45f, 0.4f, KitBuildings.Front(r, w, w * 0.5f, 2, 0.9f));
        r.Door(x0 + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        KitParts.FlatRoof(r, Shelf, Shelf, new Vector3(x0 - 0.2f, high, z0 - 0.2f), w + 0.4f, d + 0.2f, 0.18f, 0.25f, 0.15f);
        float tz = z0 + d + (r.depth - z0 - d - Inset) * 0.5f, tw = Mathf.Min(r.frontage * 0.55f, (r.depth - z0 - d - Inset) / 1.2f);
        KitParts.Tower(r, Tuff, SkinOf(r), new Vector3(r.frontage * 0.4f, 0f, tz), tw, tw, 7.6f, TowerHead.Cap, 1.8f, 1.15f);
        KitParts.Beam(r, Shelf, new Vector3(r.frontage * 0.4f, 5.4f, tz - tw * 0.5f), new Vector3(r.frontage * 0.4f, 5.4f, tz - tw * 0.5f - 1.2f), 0.14f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(r.frontage * 0.4f, 5.3f, tz - tw * 0.5f - 1.1f), new Vector3(r.frontage * 0.4f, high + 0.6f, tz - tw * 0.5f - 1.1f), 0.03f);
        KitParts.Screen(r, Shelf, Dye, new Vector3(r.frontage - 1.9f, 0f, z0 + 0.6f), false, d - 0.8f, 2.2f, 3, 2, 0.12f);
        r.Place(CapKit.Piece("quern"), r.frontage - 0.9f, z0 + 0.4f + 0.6f, 0f);
        r.Place(CapKit.Piece("spore sieve"), r.frontage - 0.75f, z0 + d + 1f, 90f);
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high + 0.4f, z0 + d));
        r.Block(SolidShape.Box, Tuff, new Vector3(r.frontage * 0.4f - tw * 0.5f, 0f, tz - tw * 0.5f), new Vector3(r.frontage * 0.4f + tw * 0.5f, 5.8f, tz + tw * 0.5f));
        r.Block(SolidShape.Pyramid, SkinOf(r), new Vector3(r.frontage * 0.4f - tw * 0.58f, 5.8f, tz - tw * 0.58f), new Vector3(r.frontage * 0.4f + tw * 0.58f, 7.6f, tz + tw * 0.58f));
    }

    internal static void DyeHouse(KitRecipe r)
    {
        float x0 = Inset, z0 = Inset, w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, yard = d * 0.58f, gate = 1.6f;
        KitParts.Wall(r, Tuff, null, null, new Vector3(x0, 0f, z0), true, w, 1.1f, 0.35f, 0f, new KitOpening(w * 0.5f - gate * 0.5f, gate, 1.1f));
        KitParts.Wall(r, Tuff, null, null, new Vector3(x0, 0f, z0 + 0.35f), false, yard - 0.35f, 1.1f, 0.35f, 0f);
        KitParts.Wall(r, Tuff, null, null, new Vector3(x0 + w - 0.35f, 0f, z0 + 0.35f), false, yard - 0.35f, 1.1f, 0.35f, 0f);
        r.Door(x0 + w * 0.5f, gate, 2.2f, z0);
        foreach (float fx in new[] { 0.22f, 0.78f })
        {
            KitParts.Tub(r, Tuff, new Vector3(x0 + w * fx, 0f, z0 + yard * 0.62f), 1.3f, 0.8f);
            KitParts.Tub(r, Dye, new Vector3(x0 + w * fx, 0.6f, z0 + yard * 0.62f), 1.05f, 0.22f);
        }
        float line = z0 + yard * 0.3f, pole = 4.2f;
        foreach (float px in new[] { x0 + 0.6f, x0 + w - 0.6f }) KitParts.Post(r, Shelf, new Vector3(px, 0f, line), pole, 0.16f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(x0 + 0.6f, pole - 0.15f, line), new Vector3(x0 + w - 0.6f, pole - 0.15f, line), 0.03f);
        KitParts.Panel(r, Dye, new Vector3(x0 + 0.9f, 2.4f, line - 0.02f), new Vector3(x0 + w * 0.5f - 0.2f, pole - 0.15f, line + 0.02f));
        KitParts.Panel(r, CityLooks.Cloth, new Vector3(x0 + w * 0.5f + 0.2f, 2.6f, line - 0.02f), new Vector3(x0 + w - 0.9f, pole - 0.15f, line + 0.02f));
        float back = z0 + yard, bd = d - yard;
        KitBuildings.Shell(r, Tuff, null, null, x0, back, w, bd, 2.4f, 0.4f, 0f, new[] { new KitOpening(w * 0.5f - 1.2f, 2.4f, 2f) });
        KitParts.Tower(r, Flesh, SkinOf(r), new Vector3(x0 + w * 0.5f, 2.4f, back + bd * 0.5f), w + 0.4f, bd + 0.4f, 1.3f, TowerHead.Dome, 1.3f);
        KitParts.Tower(r, Tuff, null, new Vector3(x0 + w - 0.7f, 0f, back + bd - 0.7f), 0.8f, 0.8f, 5.6f, TowerHead.None, 0f);
        r.Block(SolidShape.Box, Tuff, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 1.1f, back));
        r.Block(SolidShape.Dome, SkinOf(r), new Vector3(x0 - 0.2f, 0f, back - 0.2f), new Vector3(x0 + w + 0.2f, 3.7f, back + bd + 0.2f));
        r.Block(SolidShape.Box, Tuff, new Vector3(x0 + w - 1.1f, 0f, back + bd - 1.1f), new Vector3(x0 + w - 0.3f, 5.6f, back + bd - 0.3f));
    }

    internal static void LanternWorks(KitRecipe r)
    {
        float x0 = Inset, z0 = 1.4f, w = r.frontage - Inset * 2f, d = r.depth - z0 - Inset, high = 2.4f, door = w * 0.62f;
        var front = new[] { new KitOpening(door - 0.55f, 1.1f, 2.1f) };
        KitBuildings.Shell(r, Flesh, Tuff, Tuff, x0, z0, w, d, high, 0.45f, 0.3f, front);
        r.Door(x0 + door, 1.1f, 2.1f, z0);
        KitParts.Screen(r, Shelf, Glow, new Vector3(x0, 0.9f, z0), false, d * 0.7f, 1f, 3, 1, 0.1f);
        KitParts.Screen(r, Shelf, Glow, new Vector3(x0 + w - 0.1f, 0.9f, z0), false, d * 0.7f, 1f, 3, 1, 0.1f);
        KitParts.FlatRoof(r, Shelf, Shelf, new Vector3(x0, high, z0), w, d, 0.15f, 0f, 0f);
        float roof = high + 0.15f;
        var caps = new[] { (0.3f, 0.3f, 1.6f), (0.7f, 0.45f, 1.1f), (0.35f, 0.75f, 2f), (0.72f, 0.85f, 0.8f) };
        foreach (var (fx, fz, h) in caps)
            KitParts.Tower(r, Shelf, Lantern, new Vector3(x0 + w * fx, roof, z0 + d * fz), 0.18f, 0.18f, h, TowerHead.Dome, 0.5f, 6f);
        float rx0 = x0 + 0.2f, rx1 = x0 + door - 0.8f;
        foreach (float px in new[] { rx0, rx1 }) KitParts.Post(r, Shelf, new Vector3(px, 0f, 0.6f), 2.2f, 0.1f);
        KitParts.Beam(r, Shelf, new Vector3(rx0, 2.1f, 0.6f), new Vector3(rx1, 2.1f, 0.6f), 0.08f);
        for (int i = 0; i < 3; i++)
        {
            float x = rx0 + (rx1 - rx0) * (i + 0.5f) / 3f;
            KitParts.Beam(r, CityLooks.Rope, new Vector3(x, 2.06f, 0.6f), new Vector3(x, 1.7f, 0.6f), 0.015f);
            r.Begin(KitPart.Panel, Lantern);
            r.Add(SolidShape.Dome, Lantern, new Vector3(x, 1.62f, 0.6f), new Vector3(0.32f, 0.16f, 0.32f), Quaternion.identity);
        }
        r.Block(SolidShape.Box, Flesh, new Vector3(x0, 0f, z0), new Vector3(x0 + w, roof, z0 + d));
        r.Block(SolidShape.Box, Lantern, new Vector3(x0 + w * 0.2f, roof, z0 + d * 0.25f), new Vector3(x0 + w * 0.8f, roof + 1.6f, z0 + d * 0.9f));
    }

    internal static void SporeStore(KitRecipe r)
    {
        float x0 = 0.5f, z0 = 0.6f, w = r.frontage - 1f, d = r.depth - 1.2f, high = 3.4f, rise = w * 0.36f, cx = x0 + w * 0.5f, door = 2.2f;
        KitBuildings.Shell(r, Tuff, Tuff, null, x0, z0, w, d, high, 0.6f, 0f, new[] { new KitOpening(w * 0.5f - door * 0.5f, door, 2.6f) });
        KitParts.Arch(r, Tuff, Tuff, cx - door * 0.5f - 0.3f, cx + door * 0.5f + 0.3f, z0 - 0.15f, 0.3f, 0f, 2.2f, door * 0.5f + 0.3f, 0.3f);
        r.Door(cx, door, 2.6f, z0);
        r.Begin(KitPart.Arch, Tuff);
        r.Add(SolidShape.Dome, Tuff, new Vector3(cx, high + rise * 0.5f, z0 + d * 0.5f), new Vector3(w, rise, d), Quaternion.identity);
        foreach (float fz in new[] { 0.25f, 0.5f, 0.75f })
            KitParts.Arch(r, Tuff, null, x0 - 0.05f, x0 + w + 0.05f, z0 + d * fz, 0.4f, high - 0.6f, 0f, rise + 0.6f, 0.35f);
        KitParts.Panel(r, Shelf, new Vector3(cx - 0.6f, high + 0.3f, z0 - 0.05f), new Vector3(cx + 0.6f, high + 1.4f, z0));
        KitParts.Beam(r, Shelf, new Vector3(cx, high + 1.8f, z0), new Vector3(cx, high + 1.8f, 0.1f), 0.14f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, high + 1.75f, 0.15f), new Vector3(cx, 3f, 0.15f), 0.03f);
        foreach (float fx in new[] { 0.12f, 0.2f })
            KitParts.Tub(r, Puff, new Vector3(x0 + w * fx, 0f, 0.3f), 0.55f, 0.7f);
        r.Block(SolidShape.Box, Tuff, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Tuff, new Vector3(x0, high, z0), new Vector3(x0 + w, high + rise, z0 + d));
    }

    internal static void FishLanding(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, deck = 0.6f, jw = Mathf.Min(3f, w - 1f), shelter = Mathf.Min(3.4f, d * 0.3f);
        for (float z = shelter + 0.4f; z < d - 0.2f; z += 2.2f)
            foreach (float s in new[] { -1f, 1f })
                KitParts.Post(r, Tuff, new Vector3(cx + s * (jw * 0.5f - 0.15f), 0f, z), deck + 0.4f, 0.26f);
        KitParts.Decking(r, Shelf, new Vector3(cx - jw * 0.5f, deck - 0.08f, shelter), jw, d - shelter - 0.05f, 0.08f, 0.4f, true);
        foreach (float x in new[] { 0.4f, w - 0.4f }) KitParts.Post(r, Flesh, new Vector3(x, 0f, shelter - 0.3f), 2.6f, 0.25f);
        r.Begin(KitPart.Plank, Shelf);
        r.Add(SolidShape.Box, Shelf, new Vector3(cx, 2.4f, shelter * 0.5f), new Vector3(w - 0.2f, 0.1f, shelter - 0.1f), Quaternion.Euler(-8f, 0f, 0f));
        KitParts.Plank(r, Shelf, new Vector3(0.3f, 0.8f, shelter - 0.9f), new Vector3(cx - 0.9f, 0.88f, shelter - 0.3f));
        KitBuildings.Legs(r, Tuff, 0.45f, shelter - 0.8f, cx - 1.05f, shelter - 0.4f, 0.8f, 0.14f, false);
        foreach (float fz in new[] { 0.3f, 0.65f })
            KitParts.Tub(r, CityLooks.Rope, new Vector3(w - 0.75f, 0f, shelter * fz + 0.2f), 0.7f, 0.6f);
        r.Door(cx, 1.6f, 2.2f, 0.2f);
        r.Block(SolidShape.Box, Shelf, new Vector3(cx - jw * 0.5f, 0f, shelter), new Vector3(cx + jw * 0.5f, deck, d));
        r.Block(SolidShape.Box, Shelf, new Vector3(0.2f, 0f, 0.1f), new Vector3(w - 0.2f, 2.6f, shelter));
    }
}
