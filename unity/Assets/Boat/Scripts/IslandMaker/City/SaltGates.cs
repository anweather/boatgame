using UnityEngine;
using Hole = SaltParts.Hole;
using HoleKind = SaltParts.HoleKind;
using static SaltFloors;
using static SaltWorkhouses;

// The white salt city's sea gate, land gate and cistern.
public static class SaltGates
{
    public const float GateRoom = 7.2f;

    public static void SeaGateOf(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, tower = 5f, low = -Under, room = GateRoom, top = 10.6f, t = 0.55f, mid = w * 0.5f, half = mid - tower;
        foreach (int side in new[] { 0, 1 })
        {
            float x0 = side == 0 ? 0f : w - tower, x1 = x0 + tower, inward = side == 0 ? x1 : x0;
            bool stair = side == 1;
            var front = Form(seed + side, t).With(new Hole(tower * 0.5f, 3.2f, 0.5f, 1.4f, 0.8f, HoleKind.Pane), new Hole(tower * 0.5f, room + 1f, 0.6f, 1.5f, 0.9f));
            front.batter = 0.04f;
            SaltWalls.Wall(r, V(x0, 0f, 0f), V(x1, 0f, 0f), low, top, Vector3.back, front);
            var back = Form(seed + 2 + side, t).With(new Hole(side == 0 ? tower * 0.5f : 1.1f, 0f, 1f, 2.3f, 1.5f), new Hole(tower * 0.5f, room + 1f, 0.6f, 1.5f, 0.9f));
            back.batter = 0.04f;
            SaltWalls.Wall(r, V(x0, 0f, d), V(x1, 0f, d), low, top, Vector3.forward, back);
            var outer = Form(seed + 4 + side, t).With(new Hole(d * 0.5f, room + 1f, 0.6f, 1.5f, 0.9f));
            outer.batter = 0.04f;
            SaltWalls.Wall(r, V(side == 0 ? x0 : x1, 0f, 0f), V(side == 0 ? x0 : x1, 0f, d), low, top, side == 0 ? Vector3.left : Vector3.right, outer);
            var inner = Form(seed + 6 + side, t).With(new Hole(d * 0.5f, room, 1f, 2.2f, 1.4f));
            inner.batter = 0f;
            SaltWalls.Wall(r, V(inward, 0f, 0f), V(inward, 0f, d), low, top, side == 0 ? Vector3.right : Vector3.left, inner);
            SaltWalls.WindTower(r, (x0 + x1) * 0.5f, d * 0.5f, tower - 1.1f, top - 0.35f, h.rise + (side == 0 ? 0f : -1.3f), seed + side, false);
            Slab(r, x0 + t - 0.02f, t - 0.02f, x1 - t + 0.02f, d - t + 0.02f, top - 0.6f, top - 0.3f, Sand);
            if (!stair)
            {
                Slab(r, x0 + t - 0.02f, t - 0.02f, x1 - t + 0.02f, d - t + 0.02f, room - 0.25f, room, Sand);
                Slab(r, x0 + t - 0.02f, t - 0.02f, x1 - t + 0.02f, d - t + 0.02f, 3f, 3.2f, Sand);
            }
            else
            {
                float size = tower - 2f * t, sx = x0 + t, sz = d * 0.5f - size * 0.5f;
                Wound(r, sx, sz, size, 1.05f, 0f, room, Block, false);
                Slab(r, sx - 0.02f, t - 0.02f, x1 - t + 0.02f, d - t + 0.02f, room - 0.25f, room, Sand, (sx, sz, sx + size, sz + size));
                r.Box(Sand, V(sx, room - 0.25f, sz + size - 1.05f), V(sx + size - 1.05f, room, sz + size));
                r.Box(Sand, V(sx, room - 0.25f, sz + 1.05f), V(sx + 1.05f, room, sz + size - 1.05f));
                r.Box(Pillar, V(sx + 1.05f, room - 0.25f, sz + size - 1.14f), V(sx + size - 1.05f, room + 0.9f, sz + size - 1.05f));
                r.Box(Pillar, V(sx + 0.96f, room - 0.25f, sz + 1.05f), V(sx + 1.05f, room + 0.9f, sz + size - 1.05f));
                r.Box(Pillar, V(sx, room - 0.25f, sz + 0.96f), V(sx + 1.05f, room + 0.9f, sz + 1.05f));
            }
        }
        var arch = Form(seed + 8, 1.3f).With(new Hole(half, low, 2f * half - 0.5f, 6.3f, 2.2f), new Hole(half - 1.2f, room + 0.8f, 0.7f, 1.5f, 0.9f), new Hole(half + 1.2f, room + 0.8f, 0.7f, 1.5f, 0.9f));
        arch.batter = 0f;
        arch.crust = 0f;
        SaltWalls.Wall(r, V(tower, 0f, 0.35f), V(w - tower, 0f, 0.35f), low, top - 0.5f, Vector3.back, arch);
        var rear = Form(seed + 9, 1.3f).With(new Hole(half, low, 2f * half - 0.5f, 6.3f, 2.2f), new Hole(half - 1.2f, room + 0.8f, 0.7f, 1.5f, 0.9f), new Hole(half + 1.2f, room + 0.8f, 0.7f, 1.5f, 0.9f));
        rear.batter = 0f;
        rear.crust = 0f;
        SaltWalls.Wall(r, V(tower, 0f, d - 0.35f), V(w - tower, 0f, d - 0.35f), low, top - 0.5f, Vector3.forward, rear);
        Slab(r, tower - t, 0.4f, w - tower + t, d - 0.4f, room - 0.35f, room, Sand);
        Slab(r, tower - 0.05f, 0.4f, w - tower + 0.05f, d - 0.4f, top - 1f, top - 0.7f, Sand);
        Slab(r, 0.1f, 0.1f, tower - 0.1f, d - 0.1f, low, 0f, Sand);
        Slab(r, w - tower + 0.1f, 0.1f, w - 0.1f, d - 0.1f, low, 0f, Sand);
        r.Begin(KitPart.Beam, Palm);
        SaltParts.Bar(r, Palm, V(mid - 1.4f, top - 1.35f, d * 0.5f), V(mid + 1.4f, top - 1.35f, d * 0.5f), 0.16f);
        r.Add(SolidShape.Smooth, CityLooks.OchreBoard, V(mid, top - 1.9f, d * 0.5f), new Vector3(0.7f, 0.7f, 0.7f), Quaternion.identity);
        r.Add(SolidShape.Cone, CityLooks.OchreBoard, V(mid, top - 1.45f, d * 0.5f), new Vector3(0.7f, 0.3f, 0.7f), Quaternion.identity);
        SaltThings.Put(r, "watcher's bench", mid - 1.6f, room, d - 1.7f, 180f, SaltThings.Cushions(Pink, Deep));
        SaltThings.Put(r, "water jar", mid + 1.8f, room, d - 1.66f, 180f, SaltThings.WaterJar(seed));
        SaltThings.Put(r, "gatekeeper's bed", 2.5f, 0f, t + 0.02f, 0f, SaltThings.StringBed(Pink));
        SaltThings.Put(r, "keys and ropes", 3.4f, 0f, d - t - 0.02f, 180f, SaltThings.Clothes(seed, Grey, Pink));
        GateRoomAndWay(r, h, w, d, tower, room, mid);
        r.Block(SolidShape.Box, Block, V(tower, 6.5f, 0f), V(w - tower, top, d));
    }

    static void GateRoomAndWay(KitRecipe r, SettlementBuilding h, float w, float d, float tower, float room, float mid)
    {
        foreach (float x in new[] { tower + 0.62f, w - tower - 0.62f }) SaltParts.Lantern(r, V(x, 3.3f, -0.12f), 0.5f, true);
        r.Glow(SolidShape.Round, CityLooks.Glow, V(mid, room + 2f, d * 0.5f), Vector3.one * 0.5f, Quaternion.identity);
        var s = new SaltParts.Shape(r);
        for (int k = -3; k <= 3; k++) s.Brick(Deep, V(mid + k * 0.46f, room - 0.14f, 0.3f), Vector3.right, Vector3.up, Vector3.back, k % 2 == 0 ? 0.3f : 0.12f, k % 2 == 0 ? 0.34f : 0.5f, 0.04f);
        r.Door(w - tower + 1.1f, 1f, 2.2f, d, 0f);
        r.Threshold(V(mid - 0.6f, 0f, 0f), V(mid + 0.6f, 2.2f, d), 0f);
        r.Room(V(mid - 0.6f, 0f, 0.3f), V(mid + 0.6f, 2f, d - 0.3f), false);
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(tower, h.rise, d));
        r.Block(SolidShape.Box, Block, V(w - tower, 0f, 0f), V(w, h.rise - 1f, d));
    }

    public static void LandGateOf(KitRecipe r, SettlementBuilding h)
    {
        float w = h.wide, d = h.deep, low = -Under, mid = w * 0.5f;
        var front = Form(h.seed, 0.7f).With(new Hole(mid, low, 3.4f, 4.6f, 2f));
        front.batter = 0.05f;
        SaltWalls.Wall(r, V(0f, 0f, 0f), V(w, 0f, 0f), low, 6.2f, Vector3.back, front);
        var back = Form(h.seed + 1, 0.7f).With(new Hole(mid, low, 3.4f, 4.6f, 2f));
        back.batter = 0.05f;
        SaltWalls.Wall(r, V(0f, 0f, d), V(w, 0f, d), low, 6.2f, Vector3.forward, back);
        foreach (int side in new[] { 0, 1 })
        {
            var f = Form(h.seed + 2 + side, 0.7f);
            f.batter = 0.05f;
            SaltWalls.Wall(r, V(side == 0 ? 0f : w, 0f, 0f), V(side == 0 ? 0f : w, 0f, d), low, 6.2f, side == 0 ? Vector3.left : Vector3.right, f);
            var g = new SaltWalling { seed = h.seed + 5, thick = 0.2f, batter = 0f, crust = 0f, capped = false };
            float x = mid + (side == 0 ? -1.7f : 1.7f);
            SaltWalls.Wall(r, V(x, 0f, 0.7f), V(x, 0f, d - 0.7f), low, 5f, side == 0 ? Vector3.right : Vector3.left, g);
        }
        Slab(r, 0.3f, 0.3f, w - 0.3f, d - 0.3f, 5f, 5.4f, Sand);
        SaltWalls.WindTower(r, 1.7f, d * 0.5f, 2.3f, 5.4f, h.rise, h.seed, false);
        foreach (float x in new[] { mid - 2.1f, mid + 2.1f }) SaltParts.Lantern(r, V(x, 2.9f, -0.3f), 0.4f, true);
        Slab(r, mid - 1.6f, 0f, mid + 1.6f, d, low, 0f, Sand);
        r.Door(mid, 3.4f, 4f, 0f, 0f);
        r.Threshold(V(mid - 0.6f, 0f, 0f), V(mid + 0.6f, 2.2f, d), 0f);
        r.Room(V(mid - 0.6f, 0f, 0.3f), V(mid + 0.6f, 2f, d - 0.3f), false);
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(mid - 1.7f, 6.2f, d));
        r.Block(SolidShape.Box, Block, V(mid + 1.7f, 0f, 0f), V(w, 6.2f, d));
    }

    public const float CisternPool = 2.5f;

    public static void CisternOf(KitRecipe r, SettlementBuilding h)
    {
        float w = h.wide, reach = w * 0.5f, t = 0.6f;
        var c = V(reach, 0f, reach);
        SaltParts.Drum(r, c, reach, -Under, 3.1f, t, Block, Pillar, 16, (0f, 2f, 2.65f, 1.4f, Under), (90f, 2f, 2.65f, 1.4f, Under), (180f, 2f, 2.65f, 1.4f, Under), (270f, 2f, 2.65f, 1.4f, Under));
        r.Begin(KitPart.Wall, Pillar);
        for (int k = 0; k < 24; k++)
        {
            float a = k * 15f;
            r.Add(SolidShape.Box, k % 2 == 0 ? Pillar : Blue, c + Quaternion.Euler(0f, a, 0f) * V(0f, 3.12f, -reach + 0.06f), new Vector3(0.62f, 0.34f, 0.2f), Quaternion.Euler(0f, a, 0f));
        }
        SaltParts.Domed(r, c + Vector3.up * 3.2f, reach - 0.1f, 5.1f, Blue, Pillar, 32, 0.13f, 0.35f, (i, j) => j == 0 ? Pillar : i % 8 == 0 ? Pillar : (i + j) % 9 == 4 ? SaltParts.Gypsum : Blue);
        r.Begin(KitPart.Tower, Pillar);
        for (int k = 0; k < 8; k++) SaltParts.Bar(r, Pillar, c + Quaternion.Euler(0f, 45f * k, 0f) * V(0f, 7.55f, 1.35f), c + Quaternion.Euler(0f, 45f * k, 0f) * V(0f, 8.7f, 1.2f), 0.16f);
        for (int k = 0; k < 32; k++)
        {
            var o = Quaternion.Euler(0f, 11.25f * k, 0f) * V(0f, 0f, reach - t - 0.015f);
            r.Add(SolidShape.Box, k % 2 == 0 ? Blue : Pillar, c + o + Vector3.up * 2.88f, new Vector3(0.7f, 0.3f, 0.04f), Quaternion.Euler(0f, 11.25f * k, 0f));
        }
        r.Add(SolidShape.Cone, Pillar, c + Vector3.up * 9.1f, new Vector3(3.1f, 0.9f, 3.1f), Quaternion.identity);
        r.Add(SolidShape.Round, Blue, c + Vector3.up * 9.75f, new Vector3(0.24f, 0.5f, 0.24f), Quaternion.identity);
        var s = new SaltParts.Shape(r);
        const int n = 32;
        void Ring(float a, float b, float y, string look, float drop, string riser)
        {
            for (int i = 0; i < n; i++)
            {
                Vector3 W(float at) => V(Mathf.Sin(at), 0f, Mathf.Cos(at));
                Vector3 p = W(2f * Mathf.PI * i / n), q = W(2f * Mathf.PI * (i + 1f) / n);
                s.Quad((i % 4) == 0 && look == Pillar ? Old : look, c + p * a + Vector3.up * y, c + q * a + Vector3.up * y, c + q * b + Vector3.up * y, c + p * b + Vector3.up * y, Vector3.up);
                if (drop > 0f) s.Quad(riser, c + p * a + Vector3.up * y, c + q * a + Vector3.up * y, c + q * a + Vector3.up * (y - drop), c + p * a + Vector3.up * (y - drop), -(p + q));
            }
        }
        Ring(CisternPool + 1.2f, reach + 0.1f, 0f, Pillar, 0.2f, Blue);
        Ring(CisternPool + 0.8f, CisternPool + 1.2f, -0.2f, Pillar, 0.2f, Blue);
        Ring(CisternPool + 0.4f, CisternPool + 0.8f, -0.4f, Pillar, 0.2f, Blue);
        Ring(CisternPool, CisternPool + 0.4f, -0.6f, Blue, 0.3f, Blue);
        for (int i = 0; i < n; i++)
        {
            float a = 2f * Mathf.PI * i / n, b = 2f * Mathf.PI * (i + 1f) / n;
            s.Face(SaltParts.Sweet, Vector3.up, c + Vector3.up * -0.7f, c + V(Mathf.Sin(a) * CisternPool, -0.7f, Mathf.Cos(a) * CisternPool), c + V(Mathf.Sin(b) * CisternPool, -0.7f, Mathf.Cos(b) * CisternPool));
        }
        for (int k = 0; k < 4; k++)
        {
            float a = 45f + 90f * k;
            var at = c + Quaternion.Euler(0f, a, 0f) * V(0f, 0f, reach - t - 0.42f);
            SaltParts.Jar(r, at, 0.62f, 0.85f, k % 2 == 0 ? Rose : Old, 12, Blue);
            SaltParts.Jar(r, at + Quaternion.Euler(0f, a, 0f) * V(0.62f, 0f, 0.02f), 0.42f, 0.55f, Rose, 10, Blue);
            SaltParts.Lantern(r, c + Quaternion.Euler(0f, a, 0f) * V(0f, 2.45f, reach - t - 0.25f), 0.34f, true);
        }
        r.Door(reach, 2f, 2.4f, 0.05f, 0f);
        r.Threshold(V(reach - 0.5f, 0f, 0f), V(reach + 0.5f, 2.2f, 1.3f), 0.05f);
        r.Room(V(reach - 0.6f, 0f, 0.95f), V(reach + 0.6f, 2f, 1.4f), false);
        r.Block(SolidShape.Round, Block, V(0f, 0f, 0f), V(w, 3.2f, w));
        r.Block(SolidShape.Dome, Blue, V(0f, 3.2f, 0f), V(w, 8.2f, w));
    }
}
