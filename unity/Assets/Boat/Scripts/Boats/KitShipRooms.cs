using UnityEngine;
using static BuiltParts;
using static ShipParts;

// The ship's rooms in kit parts (ShipParts lays them in order): the walls and doors of the stern room, the cabin and the lower deck, the oar ports and portholes, the beds, and the lanterns on their hooks.
public static class KitShipRooms
{
    const float WallBoard = 0.25f, WallThick = 0.05f, DoorThick = 0.05f, JambSunk = 0.006f;
    const float BedBoard = 0.05f, BedSide = 0.04f, BedSideHigh = 0.16f, BedPost = 0.08f, MattressThick = 0.12f, BedPostProud = 0.03f, BedPostOut = 0.01f, BlanketShare = 0.62f;
    const int BlanketFolds = 4;
    const float LanternWide = 0.16f;

    public static void Lay(KitShipLaid laid)
    {
        RoomWalls(laid);
        Ports(laid);
        Beds(laid);
        LanternsHung(laid);
    }

    static void Bulkhead(KitShipLaid laid, string name, float z, float bottom, float top, ShipPlan.Door? door, float face)
    {
        float lowest = float.MaxValue;
        for (float y = bottom; y <= top; y += 0.1f) lowest = Mathf.Min(lowest, y >= HullPlan.TopAt(ShipPlan.Lines, z) ? Half(z) - ShipPlan.Wall : ShipPlan.Inside(z, y));
        float half = lowest;
        float doorFrom = door is { } d0 ? d0.x - d0.width * 0.5f : 0f, doorTo = door is { } d1 ? d1.x + d1.width * 0.5f : 0f, doorTop = door is { } d2 ? bottom + d2.high : 0f;
        int n = Mathf.CeilToInt(half * 2f / WallBoard);
        float w = half * 2f / n;
        for (int i = 0; i < n; i++)
        {
            float x0 = -half + i * w, x1 = x0 + w, xm = (x0 + x1) * 0.5f;
            if (door != null && x1 > doorFrom + 1e-3f && x0 < doorTo - 1e-3f)
            {
                float l = Mathf.Max(x0, doorFrom), r = Mathf.Min(x1, doorTo);
                if (l - x0 - FrameThick > 0.01f) laid.Add(Kind.Wall, KitLook.WornPlank, Shape.Box, new Vector3((x0 + l) * 0.5f - FrameThick * 0.5f, (bottom + top) * 0.5f, z + face * WallThick * 0.5f), new Vector3(l - x0 - FrameThick, top - bottom, WallThick), Quaternion.identity, name);
                if (x1 - r - FrameThick > 0.01f) laid.Add(Kind.Wall, KitLook.WornPlank, Shape.Box, new Vector3((r + x1) * 0.5f + FrameThick * 0.5f, (bottom + top) * 0.5f, z + face * WallThick * 0.5f), new Vector3(x1 - r - FrameThick, top - bottom, WallThick), Quaternion.identity, name);
                if (top - doorTop - FrameThick > 0.01f) laid.Add(Kind.Wall, KitLook.WornPlank, Shape.Box, new Vector3((l + r) * 0.5f, (doorTop + FrameThick + top) * 0.5f, z + face * WallThick * 0.5f), new Vector3(r - l, top - doorTop - FrameThick, WallThick), Quaternion.identity, name);
                continue;
            }
            laid.Add(Kind.Wall, KitLook.WornPlank, Shape.Box, new Vector3(xm, (bottom + top) * 0.5f, z + face * WallThick * 0.5f), new Vector3(w - 0.005f, top - bottom, WallThick), Quaternion.identity, name);
        }
        if (door is { } d)
        {
            laid.walls.Add(new Wall(name, new Vector2(-half, z), new Vector2(doorFrom, z), bottom, top, false));
            laid.walls.Add(new Wall(name, new Vector2(doorTo, z), new Vector2(half, z), bottom, top, false));
            laid.walls.Add(new Wall(name, new Vector2(doorFrom, z), new Vector2(doorTo, z), doorTop, top, false));
            float jz = z + face * WallThick * 0.5f;
            laid.Add(Kind.DoorFrame, KitLook.Sealed, Shape.Box, new Vector3(doorFrom - FrameThick * 0.5f, bottom + (d.high - JambSunk) * 0.5f, jz), new Vector3(FrameThick, d.high + JambSunk, FrameThick * 1.5f), Quaternion.identity, d.name);
            laid.Add(Kind.DoorFrame, KitLook.Sealed, Shape.Box, new Vector3(doorTo + FrameThick * 0.5f, bottom + (d.high - JambSunk) * 0.5f, jz), new Vector3(FrameThick, d.high + JambSunk, FrameThick * 1.5f), Quaternion.identity, d.name);
            laid.Add(Kind.DoorFrame, KitLook.Sealed, Shape.Box, new Vector3(d.x, doorTop + FrameThick * 0.5f, jz), new Vector3(d.width + FrameThick * 2f, FrameThick, FrameThick * 1.5f), Quaternion.identity, d.name);
            float leafZ = z - face * (DoorThick * 0.5f + 0.02f);
            laid.Add(Kind.Door, KitLook.Sealed, Shape.Box, new Vector3(doorTo + FrameThick + d.width * 0.5f, bottom + d.high * 0.5f, leafZ), new Vector3(d.width, d.high - 0.02f, DoorThick), Quaternion.identity, d.name);
            laid.openings.Add(new Opening(d.name, OpeningKind.Door, new Vector3(d.x, bottom + d.high * 0.5f, z), d.width, d.high));
        }
        else laid.walls.Add(new Wall(name, new Vector2(-half, z), new Vector2(half, z), bottom, top, false));
    }

    static void RoomWalls(KitShipLaid laid)
    {
        float under = ShipPlan.DeckThick;
        Bulkhead(laid, "the stern room's wall", ShipPlan.Break, ShipPlan.MainDeck, ShipPlan.WheelDeck - under, ShipPlan.Doors[0], 1f);
        Bulkhead(laid, "the cabin's wall", ShipPlan.Forecastle, ShipPlan.MainDeck, ShipPlan.ForeDeck - under, ShipPlan.Doors[1], -1f);
        Bulkhead(laid, "the cabin's fore wall", ShipPlan.CabinEnd, ShipPlan.MainDeck, ShipPlan.ForeDeck - under, null, 1f);
        Bulkhead(laid, "the lower deck's aft wall", ShipPlan.LowerAft, ShipPlan.LowerDeck, ShipPlan.MainDeck - under, null, 1f);
        Bulkhead(laid, "the lower deck's fore wall", ShipPlan.LowerFore, ShipPlan.LowerDeck, ShipPlan.MainDeck - under, null, -1f);
        laid.walls.Add(new Wall("the flat stern", new Vector2(-Half(ShipPlan.Stern), ShipPlan.Stern + ShipPlan.Wall), new Vector2(Half(ShipPlan.Stern), ShipPlan.Stern + ShipPlan.Wall), ShipPlan.MainDeck, ShipPlan.WheelDeck - under, false));
        foreach (var r in ShipPlan.Rooms)
        {
            if (r.Open) continue;
            foreach (float side in new[] { -1f, 1f })
                foreach (var (z0, z1) in KitShipLaid.Steps(r.aft, r.fore, 0.5f))
                {
                    float y = r.floor + 0.5f;
                    float x0 = y >= HullPlan.TopAt(ShipPlan.Lines, z0) ? Half(z0) - ShipPlan.Wall : ShipPlan.Inside(z0, y);
                    float x1 = y >= HullPlan.TopAt(ShipPlan.Lines, z1) ? Half(z1) - ShipPlan.Wall : ShipPlan.Inside(z1, y);
                    laid.walls.Add(new Wall($"the {r.name}'s side", new Vector2(side * x0, z0), new Vector2(side * x1, z1), r.floor, r.ceiling, false));
                }
        }
    }

    static void Ports(KitShipLaid laid)
    {
        foreach (var p in ShipPlan.OarPorts())
        {
            float side = Mathf.Sign(p.x);
            var turn = Quaternion.LookRotation(Vector3.right * side, Vector3.up);
            var at = p + Vector3.right * (side * 0.03f);
            laid.Add(Kind.OarPort, KitLook.Opening, Shape.Box, at, new Vector3(ShipPlan.PortWide, ShipPlan.PortHigh, 0.02f), turn, "an oar port");
            laid.Add(Kind.OarPortFrame, KitLook.FreshPlank, Shape.Box, at + Vector3.up * (ShipPlan.PortHigh * 0.5f + 0.03f), new Vector3(ShipPlan.PortWide + 0.14f, 0.06f, 0.05f), turn, "an oar port");
            laid.Add(Kind.OarPortFrame, KitLook.FreshPlank, Shape.Box, at - Vector3.up * (ShipPlan.PortHigh * 0.5f + 0.03f), new Vector3(ShipPlan.PortWide + 0.14f, 0.06f, 0.05f), turn, "an oar port");
            laid.openings.Add(new Opening("an oar port", OpeningKind.OarPort, p, ShipPlan.PortWide, ShipPlan.PortHigh));
        }
        foreach (var o in ShipPlan.Portholes)
        {
            float side = Mathf.Sign(o.middle.x);
            var turn = Quaternion.LookRotation(Vector3.right * side, Vector3.up);
            var at = o.middle + Vector3.right * (side * 0.02f);
            laid.Add(Kind.Porthole, KitLook.Sealed, Shape.Ring, o.middle - Vector3.right * (side * 0.06f), new Vector3(o.wide + 0.06f, o.wide + 0.06f, 0.26f), turn, o.name);
            laid.Add(Kind.PortholeFrame, KitLook.FreshPlank, Shape.Ring, at + Vector3.right * (side * 0.03f), new Vector3(o.wide + 0.12f, o.wide + 0.12f, 0.06f), turn, o.name);
            laid.openings.Add(new Opening(o.name, OpeningKind.Porthole, o.middle, o.wide, o.wide));
        }
    }

    static void Beds(KitShipLaid laid)
    {
        float y = ShipPlan.MainDeck + ShipPlan.BedLow;
        foreach (var b in ShipPlan.Beds)
        {
            float side = Mathf.Sign(b.MiddleX), inner = side > 0f ? b.xMin : b.xMax, wide = b.xMax - b.xMin, longer = b.zMax - b.zMin;
            const string owner = "a bed";
            laid.Add(Kind.BedFrame, KitLook.WornPlank, Shape.Box, new Vector3(b.MiddleX + side * BedPostOut, y - BedBoard * 0.5f, b.MiddleZ), new Vector3(wide - 2f * BedPostOut, BedBoard, longer - BedSide), Quaternion.identity, owner);
            laid.Add(Kind.BedFrame, KitLook.WornPlank, Shape.Box, new Vector3(inner + side * BedSide * 0.5f, y - BedBoard + BedSideHigh * 0.5f, b.MiddleZ), new Vector3(BedSide, BedSideHigh, longer - 2f * BedSide), Quaternion.identity, owner);
            foreach (float z in new[] { b.zMin, b.zMax })
            {
                float zi = z + (z < b.MiddleZ ? 1f : -1f) * BedSide * 0.5f;
                laid.Add(Kind.BedFrame, KitLook.WornPlank, Shape.Box, new Vector3(b.MiddleX - side * BedPostOut, y - BedBoard + BedSideHigh * 0.75f, zi), new Vector3(wide - 2f * BedPostOut, BedSideHigh * 1.5f, BedSide), Quaternion.identity, owner);
                float top = y - BedBoard + BedSideHigh * 1.5f + BedPostProud, foot = ShipPlan.MainDeck;
                laid.Add(Kind.BedFrame, KitLook.WornPlank, Shape.Box, new Vector3(inner + side * (BedPost * 0.5f - BedPostOut), (top + foot) * 0.5f, z + (z < b.MiddleZ ? 1f : -1f) * (BedPost * 0.5f - BedPostOut)), new Vector3(BedPost, top - foot, BedPost), Quaternion.identity, owner);
            }
            float mw = wide - 0.1f, ml = longer - 0.1f, mx = b.MiddleX - side * 0.01f;
            laid.Add(Kind.Mattress, KitLook.Cloth, Shape.Box, new Vector3(mx, y + MattressThick * 0.5f, b.MiddleZ), new Vector3(mw, MattressThick, ml), Quaternion.identity, owner);
            float bl = ml * BlanketShare;
            float blanketFoot = b.zMin + 0.07f, strip = (mw + 0.03f) / BlanketFolds;
            for (int f = 0; f < BlanketFolds; f++)
            {
                float x = mx - side * 0.02f - (mw + 0.03f) * 0.5f + strip * (f + 0.5f), lift = 0.012f + 0.018f * Mathf.Abs(Mathf.Sin(f * 2.3f + side));
                laid.Add(Kind.Blanket, KitLook.Mat, Shape.Box, new Vector3(x, y + MattressThick + lift, blanketFoot + bl * 0.5f), new Vector3(strip + 0.02f, 0.03f, bl - f * 0.03f), Quaternion.Euler(f * 0.8f - 1.5f, 0f, side * (f % 2 == 0 ? 4f : -3f)), owner);
            }
            laid.Add(Kind.Blanket, KitLook.Cloth, Shape.Round, new Vector3(mx - side * 0.02f, y + MattressThick + 0.03f, blanketFoot + bl), new Vector3(0.07f, 0.06f, mw + 0.02f), Quaternion.Euler(0f, 90f, 0f), owner);
            laid.Add(Kind.Blanket, KitLook.Mat, Shape.Box, new Vector3(inner + side * 0.035f, y + MattressThick * 0.4f, blanketFoot + bl * 0.5f), new Vector3(0.025f, MattressThick * 0.9f + 0.05f, bl), Quaternion.Euler(0f, 0f, side * -4f), owner);
            laid.Add(Kind.Pillow, KitLook.Cloth, Shape.Round, new Vector3(mx, y + MattressThick + 0.05f, b.zMax - 0.25f), new Vector3(0.3f, 0.1f, mw * 0.7f), Quaternion.Euler(0f, 90f, 0f), owner);
        }
    }

    static void LanternsHung(KitShipLaid laid)
    {
        const string owner = "a lantern";
        foreach (var hook in Lanterns)
        {
            var body = LanternGlow(hook);
            laid.Add(Kind.Lantern, KitLook.Rope, Shape.Round, hook - Vector3.up * (LanternDrop * 0.5f), new Vector3(0.015f, 0.015f, LanternDrop), Quaternion.Euler(90f, 0f, 0f), owner);
            laid.Add(Kind.Lantern, KitLook.Resin, Shape.Round, body, new Vector3(LanternWide * 0.8f, LanternWide * 0.8f, LanternHigh * 0.8f), Quaternion.Euler(90f, 0f, 0f), owner);
            foreach (float y in new[] { -1f, 1f })
                laid.Add(Kind.Lantern, KitLook.Sealed, Shape.Box, body + Vector3.up * (y * LanternHigh * 0.5f), new Vector3(LanternWide, 0.03f, LanternWide), Quaternion.identity, owner);
            for (int k = 0; k < 4; k++)
            {
                var off = Quaternion.Euler(0f, 45f + 90f * k, 0f) * Vector3.forward * (LanternWide * 0.48f);
                laid.Add(Kind.Lantern, KitLook.Sealed, Shape.Box, body + off, new Vector3(0.02f, LanternHigh, 0.02f), Quaternion.identity, owner);
            }
            laid.Add(Kind.Lantern, KitLook.Sealed, Shape.Ring, body + Vector3.up * (LanternHigh * 0.5f + 0.05f), new Vector3(0.08f, 0.08f, 0.015f), Quaternion.identity, owner);
        }
    }
}
