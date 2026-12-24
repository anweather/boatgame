using UnityEngine;
using Hole = SaltParts.Hole;
using HoleKind = SaltParts.HoleKind;
using static SaltFloors;

// Where the white salt city works and stores: the raker's vault, the salting house, the boiling house, the glass works and the barn with its wound wall.
public static class SaltWorkhouses
{
    public static float VaultDoor(int seed, float wide) => wide * 0.5f + (U(seed, 2, 8233) < 0.5f ? -0.62f : 0.62f);

    public static void RakersVault(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, porch = 1.45f, t = 0.34f, low = -Under, spring = 1.05f, crown = 4.55f + 0.35f * U(seed, 1, 8231), x0 = t + 0.02f, x1 = w - t - 0.02f, mid = w * 0.5f, z0 = porch, z1 = d;
        foreach (int side in new[] { 0, 1 })
        {
            var f = Form(seed + side, t);
            f.batter = 0f;
            f.capped = false;
            f.stain = 0.55f;
            f.crust = 0.3f;
            SaltWalls.Wall(r, V(side == 0 ? 0.02f : w - 0.02f, 0f, z0), V(side == 0 ? 0.02f : w - 0.02f, 0f, z1), low, spring + 0.04f, side == 0 ? Vector3.left : Vector3.right, f);
        }
        SaltWalls.Vault(r, x0, x1, z0 + 0.02f, z1 - 0.02f, spring, crown, t, Block, Block, seed);
        float door = VaultDoor(seed, w), other = 2f * mid - door;
        SaltWalls.EndWall(r, x0 - 0.01f, x1 + 0.01f, z0 + 0.12f, 0.3f, spring, crown, true, Block, Block, low, new Hole(door, 0f, 0.96f, 2.2f, 1.75f), new Hole(other, 1.0f, 0.62f, 0.9f, 0.5f, HoleKind.Pane), new Hole(mid, 2.9f, 0.5f, 0.75f, 0.35f, HoleKind.Pane));
        SaltWalls.EndWall(r, x0 - 0.01f, x1 + 0.01f, z1 - 0.42f, 0.3f, spring, crown, false, Rose, Block, low, new Hole(mid, 2.55f, 0.66f, 0.95f, 0.5f, HoleKind.Pane));
        Slab(r, 0.05f, 0f, w - 0.05f, d - 0.05f, low, 0f, Sand);
        r.Begin(KitPart.Stair, Old);
        r.Box(Old, V(0.1f, low - 0.1f, -0.35f), V(w - 0.1f, -0.03f, 0.02f));
        r.Begin(KitPart.Post, Grey);
        foreach (float x in new[] { 0.28f, w - 0.28f }) SaltParts.Bar(r, Grey, V(x, 0f, 0.16f), V(x, 2.32f, 0.16f), 0.1f);
        SaltParts.Bar(r, Grey, V(0f, 2.3f, 0.16f), V(w, 2.3f, 0.16f), 0.08f);
        SaltParts.Bar(r, Grey, V(0.1f, 2.62f, porch + 0.1f), V(w - 0.1f, 2.62f, porch + 0.1f), 0.08f);
        SaltParts.Matting(r, V(0.05f, 2.5f, 0f), w - 0.1f, porch, true, seed, U(seed, 3, 8235) < 0.5f ? Bush : Frond, 0.06f);
        float bx = other < mid ? 0.62f : w - 0.62f;
        r.Box(Old, V(bx - 0.5f, 0f, porch - 0.38f), V(bx + 0.5f, 0.42f, porch + 0.1f));
        r.Box(Pink, V(bx - 0.42f, 0.42f, porch - 0.34f), V(bx + 0.1f, 0.47f, porch));
        SaltParts.Jar(r, V(door < mid ? 0.42f : w - 0.42f, 0f, porch - 0.28f), 0.42f, 0.58f, Rose, 10, Blue, true);
        Leaf(r, door, 0.96f, 1.72f, z0 + 0.42f);
        r.Door(door, 0.96f, 1.95f, z0 + 0.12f, 0f);
        r.Threshold(V(door - 0.38f, 0f, z0 + 0.1f), V(door + 0.38f, 1.95f, z0 + 0.95f), z0 + 0.12f);
        SaltRooms.Raker(r, h, x0, x1, z0 + 0.42f, z1 - 0.42f, spring, crown, door);
        SaltParts.Lantern(r, V(door + (door < mid ? 0.72f : -0.72f), 1.95f, z0 - 0.12f), 0.28f, true);
        if (U(seed, 4, 8237) < 0.7f) SaltParts.Washing(r, V(0.2f, 2.1f, 0.3f), V(w - 0.2f, 2.1f, 0.24f), seed, CityLooks.Linen, Pink, Bush);
        r.Block(SolidShape.Box, Block, V(0f, 0f, z0), V(w, 2.6f, z1));
    }

    static void Heaped(KitRecipe r, float x, float z, int seed, string look = Pillar, float reach = 0.8f, float high = 0.75f) => SaltParts.Heap(r, V(x, 0f, z), reach, high, look, seed);

    static void Fish(KitRecipe r, Vector3 at, float size, Quaternion turn, string look)
    {
        r.Add(SolidShape.Dome, look, at, new Vector3(size * 0.3f, size, size * 0.1f), turn);
        r.Add(SolidShape.Prism, look, at + turn * V(0f, -size * 0.62f, 0f), new Vector3(size * 0.3f, size * 0.26f, size * 0.05f), turn);
    }

    public static void SaltingHouse(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, t = 0.55f, spring = 2.5f, crown = 6.4f, x0 = t, x1 = w - t, low = -Under;
        int bays = Mathf.RoundToInt(d / 4.6f);
        foreach (int side in new[] { 0, 1 })
        {
            float x = side == 0 ? 0f : w;
            var o = side == 0 ? Vector3.left : Vector3.right;
            var f = Form(seed + side, t + 0.02f);
            f.stain = 0.9f;
            f.capped = false;
            for (int k = 0; k < bays; k++) f.With(new Hole(d * (k + 0.5f) / bays, side == 0 || k % 2 == 1 ? 0f : 1f, 2.3f, side == 0 || k % 2 == 1 ? 2.4f : 1.3f, 0.95f));
            SaltWalls.Wall(r, V(x, 0f, 0f), V(x, 0f, d), low, spring + 0.05f, o, f);
            r.Begin(KitPart.Wall, Pillar);
            for (int k = 0; k <= bays; k++)
            {
                float z = Mathf.Clamp(d * k / bays, 0.4f, d - 0.4f);
                r.Add(SolidShape.Box, k % 3 == 1 ? Old : Block, V(x + o.x * 0.32f, 1.4f, z), new Vector3(0.75f, 3.1f, 0.8f), Quaternion.Euler(0f, 0f, o.x * 7f));
            }
        }
        SaltWalls.Vault(r, x0, x1, 0.02f, d - 0.02f, spring, crown, t, Block, Block, seed);
        SaltWalls.EndWall(r, x0 - 0.01f, x1 + 0.01f, 0.3f, 0.45f, spring, crown, true, Block, Block, low, new Hole(w * 0.5f, 0f, 3f, 3.6f, 1.7f), new Hole(w * 0.5f, 4.3f, 0.9f, 1.1f, 0.4f));
        SaltWalls.EndWall(r, x0 - 0.01f, x1 + 0.01f, d - 0.75f, 0.45f, spring, crown, false, Block, Block, low, new Hole(w * 0.5f, 0f, 2.4f, 3.1f, 1.5f), new Hole(w * 0.5f, 4.1f, 1.1f, 1.3f, 0.5f));
        Slab(r, 0.05f, 0f, w - 0.05f, d, low, 0f, Sand);
        Paved(r, 0.6f, 0.4f, w - 0.6f, d - 0.4f, 0f, seed, Old, Rose, 1.1f);
        r.Within = true;
        for (int k = 0; k < bays; k++)
        {
            float z = d * (k + 0.5f) / bays, x = w * 0.36f;
            if (k == 0 || k == bays - 1) continue;
            r.Begin(KitPart.Plank, Palm);
            r.Box(Palm, V(x - 0.55f, 0.82f, z - 1.5f), V(x + 0.55f, 0.9f, z + 1.5f));
            foreach (float zz in new[] { z - 1.2f, z + 1.2f }) r.Box(Block, V(x - 0.4f, 0f, zz - 0.16f), V(x + 0.4f, 0.82f, zz + 0.16f));
            SaltParts.Heap(r, V(x - 0.18f, 0.9f, z + 0.9f), 0.42f, 0.3f, Pillar, seed + k, true, 9);
            for (int i = 0; i < 6; i++) Fish(r, V(x + 0.12f - 0.05f * (i % 2), 0.95f, z - 1.25f + 0.32f * i), 0.44f, Quaternion.Euler(90f, 70f + 14f * U(seed, i + k, 8241), 0f), i % 3 == 0 ? CityLooks.Stockfish : SaltParts.Gypsum);
            for (int i = 0; i < 5; i++) SaltParts.Barrel(r, V(w - t - 0.5f - 0.66f * (i % 2), i == 4 ? 0.82f : 0f, z - 0.7f + 0.68f * (i / 2) + (i == 4 ? -0.68f : 0f)), 0.6f, 0.8f, (i + k) % 3 == 0);
            r.Begin(KitPart.Beam, Grey);
            SaltParts.Bar(r, Grey, V(x0 + 0.3f, 3.05f, z), V(x1 - 0.3f, 3.05f, z), 0.13f);
            for (int i = 0; i < 15; i++)
            {
                float fx = x0 + 0.9f + i * (x1 - x0 - 1.8f) / 14f;
                if (Mathf.Abs(fx - w * 0.55f) < 0.6f) continue;
                Fish(r, V(fx, 2.5f, z), 0.72f, Quaternion.Euler(0f, 25f * U(seed, i, 8243), 0f), i % 2 == 0 ? CityLooks.Stockfish : Rose);
            }
        }
        r.Begin(KitPart.Plank, Palm);
        r.Box(Block, V(1f, 0f, 1.6f), V(2.9f, 0.86f, 2.3f));
        r.Box(Palm, V(0.9f, 0.86f, 1.5f), V(3f, 0.94f, 2.4f));
        r.Within = false;
        Heaped(r, w - 1.6f, 2.1f, seed + 4, Pillar, 0.95f, 0.9f);
        for (int k = 1; k < bays; k += 2) SaltParts.Lantern(r, V(w * 0.55f, 3.6f, d * k / bays), 0.42f, true);
        r.Door(w * 0.5f, 3f, 3f, 0.3f, 0f);
        r.Threshold(V(w * 0.5f - 0.6f, 0f, 0f), V(w * 0.5f + 0.6f, 2.2f, 1.2f), 0.3f);
        r.Room(V(w * 0.5f + 0.02f, 0f, 1.1f), V(w * 0.5f + 0.62f, 2f, d - 1.1f), false);
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(w, 4.8f, d));
    }

    public static void BoilingHouse(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, t = 0.5f, spring = 1.9f, crown = 5.2f, low = -Under;
        foreach (int side in new[] { 0, 1 })
        {
            var f = Form(seed + side, t);
            f.capped = false;
            f.stain = 0.8f;
            for (int k = 0; k < 3; k++) f.With(new Hole(d * (k + 0.5f) / 3f, k == 1 ? 0f : 0.8f, 1.9f, k == 1 ? 2f : 1.05f, 0.7f));
            SaltWalls.Wall(r, V(side == 0 ? 0f : w, 0f, 0f), V(side == 0 ? 0f : w, 0f, d), low, spring + 0.05f, side == 0 ? Vector3.left : Vector3.right, f);
        }
        float gap0 = d * 0.36f, gap1 = d * 0.6f;
        SaltWalls.Vault(r, t, w - t, 0.02f, gap0, spring, crown, t, Old, CityLooks.Smoked, seed);
        SaltWalls.Vault(r, t, w - t, gap1, d - 0.02f, spring, crown, t, Old, CityLooks.Smoked, seed + 1);
        r.Begin(KitPart.Beam, Grey);
        for (int k = 0; k < 7; k++) SaltParts.Bar(r, Grey, V(Mathf.Lerp(t, w - t, k / 6f), SaltWalls.VaultHigh(Mathf.Lerp(t, w - t, k / 6f), t, w - t, spring, crown) + 0.3f, gap0 - 0.2f), V(Mathf.Lerp(t, w - t, k / 6f), SaltWalls.VaultHigh(Mathf.Lerp(t, w - t, k / 6f), t, w - t, spring, crown) + 0.3f, gap1 + 0.2f), 0.13f);
        SaltWalls.EndWall(r, t - 0.01f, w - t + 0.01f, 0.2f, 0.4f, spring, crown, true, Block, CityLooks.Smoked, low, new Hole(w * 0.5f, 0f, 2.4f, 3f, 1.5f));
        SaltWalls.EndWall(r, t - 0.01f, w - t + 0.01f, d - 0.6f, 0.4f, spring, crown, false, Block, CityLooks.Smoked, low, new Hole(w * 0.5f, 2.2f, 0.9f, 1.1f, 0.5f));
        Slab(r, 0.05f, 0f, w - 0.05f, d, low, 0f, Sand);
        float x0 = w * 0.5f - 1.75f, x1 = w * 0.5f + 1.75f, z0 = d * 0.5f - 1.6f, z1 = d * 0.5f + 1.7f;
        r.Begin(KitPart.Tub, Old);
        foreach (var (a, b, c, e) in new[] { (x0, z0, x0 + 0.4f, z1), (x1 - 0.4f, z0, x1, z1), (x0 + 0.4f, z1 - 0.4f, x1 - 0.4f, z1), (x0 + 1.5f, z0, x0 + 2f, z1 - 0.4f) }) r.Box(Old, V(a, 0f, b), V(c, 0.85f, e));
        r.Box(CityLooks.Tarred, V(x0 - 0.12f, 0.85f, z0 - 0.12f), V(x1 + 0.12f, 0.93f, z1 + 0.12f));
        foreach (var (a, b, c, e) in new[] { (x0 - 0.12f, z0 - 0.12f, x1 + 0.12f, z0 - 0.04f), (x0 - 0.12f, z1 + 0.04f, x1 + 0.12f, z1 + 0.12f), (x0 - 0.12f, z0, x0 - 0.04f, z1), (x1 + 0.04f, z0, x1 + 0.12f, z1) }) r.Box(CityLooks.Tarred, V(a, 0.93f, b), V(c, 1.12f, e));
        r.Box(SaltParts.Pans[1], V(x0, 0.93f, z0), V(x1, 1.03f, z1));
        SaltParts.Heap(r, V(x1 - 0.7f, 1f, z1 - 0.6f), 0.7f, 0.32f, Pillar, seed, true, 10);
        foreach (float x in new[] { x0 + 0.95f, x1 - 0.95f })
        {
            r.Add(SolidShape.Dome, CityLooks.Ember, V(x, 0.12f, z0 + 0.5f), new Vector3(0.9f, 0.26f, 1.2f), Quaternion.identity);
            for (int k = 0; k < 4; k++) SaltParts.Bar(r, k % 2 == 0 ? CityLooks.Tarred : Grey, V(x - 0.3f + 0.2f * k, 0.09f, z0 - 0.45f), V(x - 0.2f + 0.14f * k, 0.22f, z0 + 0.6f), 0.09f);
            r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, V(x, 0.42f, z0 + 0.05f), new Vector3(0.62f, 0.4f, 0.4f), Quaternion.identity);
        }
        for (int k = 0; k < 2; k++)
        {
            float x = k == 0 ? 0.95f : w - 0.95f, z = d - 1.9f;
            r.Begin(KitPart.Plank, Palm);
            for (int row = 0; row < 3; row++)
            {
                r.Box(Grey, V(x - 0.38f, 0.35f + 0.6f * row, z - 1f), V(x + 0.38f, 0.4f + 0.6f * row, z + 1f));
                for (int i = 0; i < 5; i++) SaltParts.Cone(r, V(x, 0.4f + 0.6f * row, z - 0.8f + 0.4f * i), 0.32f, 0.42f);
            }
            foreach (float zz in new[] { z - 0.98f, z + 0.98f }) SaltParts.Bar(r, Palm, V(x, 0f, zz), V(x, 1.75f, zz), 0.08f);
        }
        for (int k = 0; k < 3; k++) SaltParts.Basket(r, V(0.95f, 0f, 1.5f + 0.8f * k), 0.66f, 0.42f, k == 1 ? null : Pillar, seed + k);
        r.Begin(KitPart.Beam, Grey);
        for (int k = 0; k < 14; k++) SaltParts.Bar(r, k % 3 == 0 ? Palm : Grey, V(w - 1.25f + 0.2f * (k % 4), 0.1f + 0.19f * (k / 4), 1.1f), V(w - 1.25f + 0.2f * (k % 4), 0.1f + 0.19f * (k / 4), 3f), 0.18f);
        r.Door(w * 0.5f, 2.4f, 2.8f, 0.2f, 0f);
        r.Threshold(V(w * 0.5f - 0.6f, 0f, 0f), V(w * 0.5f + 0.6f, 2f, 1.1f), 0.2f);
        r.Room(V(w * 0.5f - 1f, 0f, 1f), V(w * 0.5f + 1f, 2f, z0 - 0.9f), false);
        r.Block(SolidShape.Box, Old, V(0f, 0f, 0f), V(w, 3.6f, d));
    }

    public static void GlassWorks(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, reach = w * 0.5f - 0.1f;
        var c = V(w * 0.5f, 0f, h.deep * 0.5f);
        SaltParts.Drum(r, c, reach, -Under, 2.6f, 0.5f, Old, CityLooks.Smoked, 12, (0f, 2.2f, 2.5f, 1.3f, Under), (180f, 1.3f, 2.3f, 1.3f, Under), (90f, 1.3f, 1.2f, 0.6f, 1.1f), (270f, 1.3f, 1.2f, 0.6f, 1.1f));
        SaltParts.Domed(r, c + Vector3.up * 2.6f, reach, 4.2f, Block, CityLooks.Smoked, 24, 0.16f, 0.4f, (i, j) => (i * 5 + j * 3) % 11 == 0 ? Old : j > 6 ? CityLooks.Smoked : Block);
        r.Begin(KitPart.Tub, Old);
        r.Add(SolidShape.Smooth, Old, c + Vector3.up * -0.08f, new Vector3(w - 0.4f, 0.16f, w - 0.4f), Quaternion.identity);
        var f = c + V(0.9f, 0f, 0.9f);
        var g = new Grown(r);
        float[] y = { 0f, 0.5f, 1.15f, 1.6f, 2.3f, 6.9f }, o = { 1.2f, 1.25f, 1.1f, 0.62f, 0.42f, 0.34f };
        g.Sheet(16, 5, (i, j) => f + V(Mathf.Cos(0.3926991f * i) * o[j], y[j], Mathf.Sin(0.3926991f * i) * o[j]), (i, j) => j > 2 ? CityLooks.Smoked : (i + j) % 4 == 0 ? Rose : Old, true);
        foreach (float a in new[] { 205f, 250f })
        {
            var way = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            r.Add(SolidShape.Round, CityLooks.Ember, f + way * 1.12f + Vector3.up * 0.95f, new Vector3(0.44f, 0.32f, 0.44f), Quaternion.FromToRotation(Vector3.up, way));
            r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, f + way * 1.34f + Vector3.up * 0.95f, Vector3.one * 0.34f, Quaternion.identity);
        }
        SaltThings.Put(r, "glass on its shelf", c.x - reach + 1f, 0.95f, c.z + 1.2f, 90f + 25f, SaltThings.Shelf(seed, Glass, Pink, Glass, SaltParts.Gypsum));
        SaltThings.Put(r, "blower's bench", c.x - 1.3f, 0f, c.z - 1.5f, 200f, SaltThings.Bench(1.6f, Glass, seed));
        r.Begin(KitPart.Beam, CityLooks.Tarred);
        for (int k = 0; k < 5; k++) SaltParts.Bar(r, CityLooks.Tarred, c + V(2.1f + 0.13f * k, 0f, -2.0f + 0.25f * k), c + V(2.45f + 0.13f * k, 1.6f, -2.3f + 0.25f * k), 0.035f);
        r.Add(SolidShape.Dome, CityLooks.Ember, c + V(-0.7f, 1.12f, -1.05f), Vector3.one * 0.22f, Quaternion.identity);
        SaltParts.Bar(r, CityLooks.Tarred, c + V(-0.7f, 1.06f, -1.05f), c + V(-1.5f, 0.92f, -1.4f), 0.03f);
        SaltParts.Heap(r, c + V(-2f, 0f, 2.2f), 0.7f, 0.5f, Sand, seed, true, 10);
        SaltParts.Heap(r, c + V(-0.6f, 0f, 2.9f), 0.55f, 0.36f, CityLooks.Smoked, seed + 1, true, 10);
        r.Door(w * 0.5f, 2.2f, 2.3f, 0.1f, 0f);
        r.Threshold(V(w * 0.5f - 0.5f, 0f, 0f), V(w * 0.5f + 0.5f, 2f, 1.3f), 0.1f);
        r.Room(c + V(-0.6f, 0f, -3f), c + V(0.6f, 2f, -1.8f), false);
        r.Block(SolidShape.Dome, Old, c + V(-reach, 0f, -reach), c + V(reach, 6.4f, reach));
    }

    public static void BarnOf(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, t = 0.6f, floor = 3.4f, top = 7.1f, low = -Under;
        for (int side = 0; side < 4; side++)
        {
            bool along = side < 2;
            var a = side switch { 0 => V(0f, 0f, 0f), 1 => V(0f, 0f, d), 2 => V(0f, 0f, 0f), _ => V(w, 0f, 0f) };
            var b = side switch { 0 => V(w, 0f, 0f), 1 => V(w, 0f, d), 2 => V(0f, 0f, d), _ => V(w, 0f, d) };
            var o = side switch { 0 => Vector3.back, 1 => Vector3.forward, 2 => Vector3.left, _ => Vector3.right };
            var f = Form(seed + side, t);
            f.batter = 0.05f;
            f.stain = 0.7f;
            if (side == 0) f.With(new Hole(w * 0.5f, 0f, 2.8f, 2.9f, 1.4f), new Hole(w * 0.5f, floor + 0.25f, 1.9f, 2.3f, 1.2f));
            else
                for (int k = 0; k < (along ? 2 : 4); k++) f.With(new Hole((along ? w : d) * (k + 0.5f) / (along ? 2f : 4f), floor + 1.3f, 0.6f, 1.1f, 0.6f, HoleKind.Pane));
            SaltWalls.Wall(r, a, b, low, top, o, f);
            r.Begin(KitPart.Wall, Block);
            float length = along ? w : d;
            int ribs = along ? 3 : 5;
            for (int k = 0; k < ribs; k++)
            {
                float u = Mathf.Lerp(0.45f, length - 0.45f, k / (ribs - 1f));
                if (side == 0 && k == 1) continue;
                var p = a + (b - a).normalized * u;
                r.Add(SolidShape.Box, k % 2 == 0 ? Block : Old, p + o * 0.18f + Vector3.up * 2.5f, along ? new Vector3(0.8f, 5.4f, 0.8f) : new Vector3(0.8f, 5.4f, 0.8f), Quaternion.AngleAxis(5f, Vector3.Cross(Vector3.up, -o)));
            }
        }
        Slab(r, 0.1f, 0f, w - 0.1f, d - 0.1f, low, 0f, Sand);
        var gap = (w - t - 1.15f, d - t - 5.2f, w - t, d - t - 0.9f);
        Slab(r, t - 0.05f, t - 0.05f, w - t + 0.05f, d - t + 0.05f, floor - 0.18f, floor, CityLooks.OldPlank, gap);
        Slab(r, t - 0.05f, t - 0.05f, w - t + 0.05f, d - t + 0.05f, top - 0.95f, top - 0.6f, Sand);
        Joists(r, t, w - t, t, d - t, top - 0.95f, false, seed);
        r.Within = true;
        r.Begin(KitPart.Beam, Palm);
        for (int k = 0; k < 3; k++)
            for (int j = 0; j < 4; j++) SaltParts.Bar(r, Palm, V(w * (0.25f + 0.25f * k), 0f, d * (0.2f + 0.2f * j)), V(w * (0.25f + 0.25f * k), floor - 0.2f, d * (0.2f + 0.2f * j)), k == 1 ? 0.001f : 0.24f);
        for (int j = 0; j < 4; j++) SaltParts.Bar(r, Grey, V(t, floor - 0.3f, d * (0.2f + 0.2f * j)), V(j > 1 ? gap.Item1 - 0.05f : w - t, floor - 0.3f, d * (0.2f + 0.2f * j)), 0.22f);
        for (int k = 0; k < 16; k++)
        {
            float x = k < 10 ? t + 0.45f + 0.72f * (k % 2) : w - t - 1.75f, z = k < 10 ? 2.2f + 1.05f * (k / 2) : 1.8f + 0.8f * (k - 10);
            if (k < 10) SaltParts.Barrel(r, V(x, 0f, z), 0.66f, 0.9f, false);
            else if (z < d - t - 5.8f) r.Add(SolidShape.Smooth, CityLooks.OldPlait, V(x + 0.6f, 0.34f, z), new Vector3(0.62f, 0.68f, 0.62f), Quaternion.identity);
        }
        for (int k = 0; k < 6; k++) SaltParts.Heap(r, V(t + 1.1f + 1.6f * (k % 2), floor, 3.4f + 2.6f * (k / 2)), 0.85f, 0.75f, k % 2 == 0 ? Pillar : Block, seed + k, true, 10);
        r.Within = false;
        SaltParts.Stairs(r, V((gap.Item1 + gap.Item3) * 0.5f, 0f, gap.Item2 - 0.1f), Vector3.forward, 1.05f, floor, gap.Item4 - gap.Item2 + 0.1f, Block, false);
        r.Begin(KitPart.Beam, Grey);
        SaltParts.Bar(r, Grey, V(w * 0.5f, top - 0.5f, 0.9f), V(w * 0.5f, top - 0.3f, -1.5f), 0.22f);
        SaltParts.Bar(r, CityLooks.Rope, V(w * 0.5f, top - 0.4f, -1.35f), V(w * 0.5f, 1.55f, -1.35f), 0.04f);
        SaltParts.Basket(r, V(w * 0.5f, 0.95f, -1.35f), 0.8f, 0.6f, Pillar, seed);
        SaltParts.Lantern(r, V(w * 0.5f - 1.8f, 2.6f, -0.4f), 0.4f, true);
        r.Glow(SolidShape.Round, CityLooks.Glow, V(w * 0.5f, 2.5f, d * 0.45f), Vector3.one * 0.2f, Quaternion.identity);
        r.Door(w * 0.5f, 2.8f, 2.6f, 0f, 0f);
        r.Threshold(V(w * 0.5f - 0.6f, 0f, 0f), V(w * 0.5f + 0.6f, 2f, 1.2f), 0f);
        r.Room(V(w * 0.5f - 0.7f, 0f, 1.1f), V(w * 0.5f + 0.7f, 2f, d - 1.2f));
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(w, top, d));
    }

    public static void Wound(KitRecipe r, float x0, float z0, float size, float wide, float y0, float y1, string look, bool core)
    {
        float run = size - 2f * wide, y = y0;
        int n = Mathf.RoundToInt(run / 0.27f), flight = 0;
        float tread = run / n;
        float each = (y1 - y0) / Mathf.Max(1, Mathf.CeilToInt((y1 - y0) / (0.195f * n)));
        r.Begin(KitPart.Stair, look);
        while (y < y1 - 0.02f)
        {
            float rise = Mathf.Min(each, y1 - y);
            int steps = Mathf.Max(1, Mathf.CeilToInt(rise / 0.2f - 0.01f));
            for (int k = 0; k < n; k++)
            {
                float top = y + rise * Mathf.Min(1f, (k + 1f) / steps), a = wide + tread * k, b = a + tread + 0.005f, low = Mathf.Max(y0, top - 0.32f);
                var (p, q) = (flight % 4) switch
                {
                    0 => (V(x0 + a, low, z0), V(x0 + b, top, z0 + wide)),
                    1 => (V(x0 + size - wide, low, z0 + a), V(x0 + size, top, z0 + b)),
                    2 => (V(x0 + size - b, low, z0 + size - wide), V(x0 + size - a, top, z0 + size)),
                    _ => (V(x0, low, z0 + size - b), V(x0 + wide, top, z0 + size - a)),
                };
                r.Box(k % 4 == 2 ? Old : look, p, q);
                if (core) continue;
                const float th = 0.09f;
                var (u, v) = (flight % 4) switch
                {
                    0 => (V(p.x, low, z0 + wide - th), V(q.x, top + 0.85f, z0 + wide)),
                    1 => (V(x0 + size - wide, low, p.z), V(x0 + size - wide + th, top + 0.85f, q.z)),
                    2 => (V(p.x, low, z0 + size - wide), V(q.x, top + 0.85f, z0 + size - wide + th)),
                    _ => (V(x0 + wide - th, low, p.z), V(x0 + wide, top + 0.85f, q.z)),
                };
                r.Box(Pillar, u, v);
            }
            y += rise;
            var corner = (flight % 4) switch { 0 => V(x0 + size - wide, 0f, z0), 1 => V(x0 + size - wide, 0f, z0 + size - wide), 2 => V(x0, 0f, z0 + size - wide), _ => V(x0, 0f, z0) };
            r.Box(Old, corner + Vector3.up * (y - 0.3f), corner + V(wide, y, wide));
            flight++;
        }
        if (core) r.Box(Block, V(x0 + wide, y0, z0 + wide), V(x0 + size - wide, y1 + 0.9f, z0 + size - wide));
    }
}
