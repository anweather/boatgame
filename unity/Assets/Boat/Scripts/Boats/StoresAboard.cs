using System.Collections.Generic;
using UnityEngine;

// The ship's stores and gear, drawn as building-kit parts beside her hull (C178): sea chests, casks with their hoops, a table with its benches or stools in her cabin, her stern room and her lower deck, sacks, rope coils on her decks, rolled hammocks hung under her beams, and on her rigging the deadeyes and lanyards at each ladder's foot, a block under each yardarm and the lashing where each yard crosses its mast. Drawn only: none is a wall or a floor (ShipParts.Walls, Floors). StoresAboardTests (core) hold them inside her rooms and clear of her ways.
public static class StoresAboard
{
    public const float ChestLong = 0.85f, ChestDeep = 0.48f, ChestHigh = 0.46f, LidHigh = 0.07f;
    public const float CaskWide = 0.52f, CaskHigh = 0.78f, CaskSwell = PartsMesh.CaskSwell, HoopHigh = 0.035f;
    public const float TableHigh = 0.74f, TableTop = 0.05f, BenchHigh = 0.44f, BenchWide = 0.28f;
    public const float CoilWide = 0.5f, CoilRope = 0.05f, HammockWide = 0.26f;
    public const float DeadeyeWide = 0.2f, DeadeyeThick = 0.08f, DeadeyesApart = 0.42f, BlockLong = 0.26f, BlockWide = 0.16f;
    public const float StrapWide = 0.035f, BoardGap = 0.008f;
    public const int CoilTurns = 2, ChestBoards = 3, TableBoards = 3;

    static readonly List<BuiltParts.Part> parts = new List<BuiltParts.Part>();

    public static List<BuiltParts.Part> Parts()
    {
        if (ShipParts.All == null) return new List<BuiltParts.Part>();
        parts.Clear();
        Cabin();
        SternRoom();
        LowerDeck();
        MainDeck();
        Rigging();
        return new List<BuiltParts.Part>(parts);
    }

    static void Cabin()
    {
        float floor = ShipPlan.MainDeck;
        foreach (var b in ShipPlan.Beds)
        {
            float side = Mathf.Sign(b.MiddleX), z = b.zMin - ChestLong * 0.5f - 0.08f;
            Chest(new Vector3(side * (Wall(z, floor, ChestHigh) - ChestDeep * 0.5f - 0.05f), floor, z), true, "a sea chest");
        }
        float tz = (ShipPlan.BedFore + ShipPlan.CabinEnd) * 0.5f - 0.05f;
        Table(new Vector3(0f, floor, tz), 0.9f, 0.62f, "the cabin's table");
        Stool(new Vector3(0.72f, floor, tz + 0.05f), "a stool");
        Stool(new Vector3(-0.72f, floor, tz - 0.05f), "a stool");
        Coil(new Vector3(-(Wall(tz + 0.1f, floor, 0.1f) - 0.3f), floor, tz + 0.1f), 0.42f, "a rope's coil");
    }

    static void SternRoom()
    {
        float floor = ShipPlan.MainDeck, tz = -11.3f;
        Table(new Vector3(0f, floor, tz), 0.95f, 1.8f, "the stern room's table");
        foreach (float side in new[] { -1f, 1f })
        {
            Bench(new Vector3(side * 0.8f, floor, tz), 1.6f, "a bench");
            float cz = -12.9f;
            Chest(new Vector3(side * (Wall(cz, floor, ChestHigh) - ChestDeep * 0.5f - 0.05f), floor, cz), true, "a sea chest");
            float kz = -9.15f;
            Cask(new Vector3(side * (Wall(kz, floor, CaskHigh) - CaskWide * 0.6f - 0.05f), floor, kz), "a cask");
        }
    }

    static void LowerDeck()
    {
        float floor = ShipPlan.LowerDeck;
        foreach (float x in new[] { -1.55f, -0.9f, 0.9f, 1.55f }) Cask(new Vector3(x, floor, 7.75f), "a cask");
        foreach (float x in new[] { -1.25f, 1.25f }) Cask(new Vector3(x, floor + CaskHigh, 7.75f), "a cask");
        foreach (float x in new[] { -1.25f, 1.25f }) Cask(new Vector3(x, floor, 7.1f), "a cask");
        Sack(new Vector3(-0.35f, floor, 7.3f), 15f, "a sack");
        Sack(new Vector3(0.3f, floor, 7.45f), -20f, "a sack");
        Sack(new Vector3(-0.05f, floor + 0.3f, 7.4f), 80f, "a sack");
        float tz = -5.2f;
        Table(new Vector3(0f, floor, tz), 0.8f, 1.8f, "the mess table");
        foreach (float side in new[] { -1f, 1f }) Bench(new Vector3(side * 0.72f, floor, tz), 1.7f, "a bench");
        foreach (float side in new[] { -1f, 1f })
        {
            Coil(new Vector3(side * 1.15f, floor, -2.6f), CoilWide, "a rope's coil");
            Chest(new Vector3(side * 1.2f, floor, -3.55f), false, "a sea chest");
            Hammock(new Vector3(side * 1.35f, ShipPlan.MainDeck - ShipPlan.DeckThick, 0.6f), "a rolled hammock");
            Hammock(new Vector3(side * 0.95f, ShipPlan.MainDeck - ShipPlan.DeckThick, -0.2f), "a rolled hammock");
        }
    }

    static void MainDeck()
    {
        float floor = ShipPlan.MainDeck;
        foreach (float side in new[] { -1f, 1f })
        {
            float z = ShipPlan.Forecastle - CaskWide * 0.7f - 0.05f;
            Cask(new Vector3(side * 1.9f, floor, z), "a water cask");
            Cask(new Vector3(side * 1.9f - side * CaskWide * 1.15f, floor, z), "a water cask");
        }
        foreach (var m in new[] { ShipPlan.MainMast })
            foreach (float side in new[] { -1f, 1f })
                Coil(new Vector3(side * (m.diameter * 0.5f + 0.4f), floor, m.z + m.diameter * 0.5f + 0.3f), 0.4f, "a halyard's coil");
    }

    static void Rigging()
    {
        foreach (var l in ShipPlan.Ladders)
        {
            string owner = $"the {l.mast.name}'s rope ladder";
            var foot = new Vector3(l.foot.x, ShipParts.RailTop(l.foot.z), l.foot.z);
            var along = l.head - foot;
            var across = Vector3.Cross(along, Vector3.up).normalized;
            if (across.sqrMagnitude < 0.5f) across = Vector3.forward;
            var facing = Vector3.Cross(along, across).normalized;
            var up = along.normalized;
            foreach (float s in new[] { -1f, 1f })
            {
                var rope = foot + across * (ShipParts.LadderWide * 0.5f * s);
                var low = rope + up * 0.05f;
                var high = low + up * DeadeyesApart;
                foreach (var at in new[] { low, high })
                {
                    Add(BuiltParts.Kind.Deadeye, KitLook.Sealed, BuiltParts.Shape.Round, at, new Vector3(DeadeyeWide, DeadeyeWide, DeadeyeThick), Quaternion.LookRotation(facing, up), owner);
                }
                foreach (float k in new[] { -1f, 1f })
                {
                    var off = across * (k * DeadeyeWide * 0.2f);
                    Between(BuiltParts.Kind.Lanyard, KitLook.Rope, BuiltParts.Shape.Round, low + off, high + off, 0.018f, 0.018f, owner, facing);
                }
            }
        }
        foreach (var m in ShipPlan.Masts)
            foreach (var (high, length) in m.yards)
            {
                float d = m.diameter * 0.45f, z = m.z + m.diameter * 0.5f + d * 0.5f;
                foreach (float s in new[] { -1f, 1f })
                {
                    var end = new Vector3(s * (length * 0.5f - 0.25f), high, z);
                    Add(BuiltParts.Kind.Lashing, KitLook.Rope, BuiltParts.Shape.Round, end, new Vector3(d + 0.04f, d + 0.04f, 0.06f), Quaternion.LookRotation(Vector3.right, Vector3.up), m.name);
                    var block = end - Vector3.up * (d * 0.5f + BlockLong * 0.5f + 0.06f);
                    Add(BuiltParts.Kind.Block, KitLook.Sealed, BuiltParts.Shape.Round, block, new Vector3(BlockWide, BlockLong, 0.1f), Quaternion.LookRotation(Vector3.forward, Vector3.up), m.name);
                    Between(BuiltParts.Kind.Block, KitLook.Rope, BuiltParts.Shape.Round, end - Vector3.up * (d * 0.5f), block + Vector3.up * (BlockLong * 0.5f), 0.02f, 0.02f, m.name, Vector3.forward);
                    var sling = new Vector3(s * (m.diameter * 0.5f + 0.12f), high, z);
                    Add(BuiltParts.Kind.Lashing, KitLook.Rope, BuiltParts.Shape.Round, sling + Vector3.right * (s * 0.05f), new Vector3(d + 0.05f, d + 0.05f, 0.12f), Quaternion.LookRotation(Vector3.right, Vector3.up), m.name);
                }
            }
    }

    static float Wall(float z, float floor, float high)
    {
        float least = float.MaxValue;
        foreach (float dz in new[] { -0.5f, 0f, 0.5f })
            foreach (float dy in new[] { 0f, high })
                least = Mathf.Min(least, ShipPlan.Inside(z + dz, floor + dy));
        return least;
    }

    static void Chest(Vector3 foot, bool alongZ, string owner)
    {
        Vector3 Size(float x, float y, float z) => alongZ ? new Vector3(x, y, z) : new Vector3(z, y, x);
        Vector3 Off(float x, float y, float z) => alongZ ? new Vector3(x, y, z) : new Vector3(z, y, x);
        float body = ChestHigh - LidHigh, board = body / ChestBoards;
        for (int k = 0; k < ChestBoards; k++)
            Add(BuiltParts.Kind.Chest, KitLook.FreshPlank, BuiltParts.Shape.Box, foot + Vector3.up * (board * (k + 0.5f)), Size(ChestDeep - (k % 2) * 0.01f, board - BoardGap, ChestLong - (k % 2) * 0.01f), Quaternion.identity, owner);
        Add(BuiltParts.Kind.Chest, KitLook.Sealed, BuiltParts.Shape.Box, foot + Vector3.up * (body * 0.5f), Size(ChestDeep - 0.03f, body - 0.03f, ChestLong - 0.03f), Quaternion.identity, owner);
        Add(BuiltParts.Kind.Chest, KitLook.WornPlank, BuiltParts.Shape.Box, foot + Vector3.up * (body + LidHigh * 0.5f), Size(ChestDeep + 0.03f, LidHigh, ChestLong + 0.03f), Quaternion.identity, owner);
        foreach (float k in new[] { -0.3f, 0.3f })
        {
            Add(BuiltParts.Kind.Strap, KitLook.Opening, BuiltParts.Shape.Box, foot + Off(0f, (ChestHigh + 0.026f) * 0.5f, k * ChestLong), Size(ChestDeep + 0.045f, ChestHigh - 0.014f, StrapWide), Quaternion.identity, owner);
            Add(BuiltParts.Kind.Strap, KitLook.Opening, BuiltParts.Shape.Box, foot + Off(0f, ChestHigh + 0.008f, k * ChestLong), Size(ChestDeep + 0.055f, 0.016f, StrapWide + 0.01f), Quaternion.identity, owner);
        }
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f })
                Add(BuiltParts.Kind.Strap, KitLook.Opening, BuiltParts.Shape.Box, foot + Off(x * (ChestDeep * 0.5f - 0.02f), 0.06f, z * (ChestLong * 0.5f - 0.02f)), Size(0.06f, 0.12f, 0.06f), Quaternion.identity, owner);
        var front = Off(1f, 0f, 0f) * (ChestDeep * 0.5f + 0.018f);
        foreach (float sx in new[] { -1f, 1f })
        {
            var face = new Vector3(front.x * sx, 0f, front.z * sx);
            Add(BuiltParts.Kind.Strap, KitLook.Opening, BuiltParts.Shape.Box, foot + face + Vector3.up * (body - 0.03f), Size(0.012f, 0.1f, 0.05f), Quaternion.identity, owner);
        }
        foreach (float k in new[] { -1f, 1f })
            Between(BuiltParts.Kind.Chest, KitLook.Rope, BuiltParts.Shape.Round, foot + Off(-0.07f, body * 0.7f, k * (ChestLong * 0.5f + 0.03f)), foot + Off(0.07f, body * 0.7f, k * (ChestLong * 0.5f + 0.03f)), 0.03f, 0.03f, owner, Vector3.up);
    }

    static void Cask(Vector3 foot, string owner)
    {
        var up = Quaternion.Euler(90f, 0f, 0f);
        Add(BuiltParts.Kind.Cask, KitLook.FreshPlank, BuiltParts.Shape.Cask, foot + Vector3.up * (CaskHigh * 0.5f), new Vector3(CaskWide, CaskWide, CaskHigh), up, owner);
        foreach (float h in new[] { 0.12f, 0.88f })
        {
            float swell = 1f + (CaskSwell - 1f) * (1f - Mathf.Abs(h - 0.5f) * 2f);
            Add(BuiltParts.Kind.Hoop, KitLook.Opening, BuiltParts.Shape.Round, foot + Vector3.up * (CaskHigh * h), new Vector3(CaskWide * swell + 0.02f, CaskWide * swell + 0.02f, HoopHigh), up, owner);
        }
    }

    static void Table(Vector3 foot, float wide, float longer, string owner)
    {
        float board = wide / TableBoards;
        for (int k = 0; k < TableBoards; k++)
            Add(BuiltParts.Kind.Table, KitLook.WornPlank, BuiltParts.Shape.Box, foot + new Vector3(-wide * 0.5f + board * (k + 0.5f), TableHigh - TableTop * 0.5f - (k % 2) * 0.004f, 0f), new Vector3(board - BoardGap, TableTop, longer - (k % 2) * 0.02f), Quaternion.identity, owner);
        foreach (float sx in new[] { -1f, 1f })
            Add(BuiltParts.Kind.Table, KitLook.Sealed, BuiltParts.Shape.Box, foot + new Vector3(sx * (wide * 0.5f - 0.1f), TableHigh - TableTop - 0.03f, 0f), new Vector3(0.05f, 0.06f, longer - 0.1f), Quaternion.identity, owner);
        foreach (float sz in new[] { -1f, 1f })
        {
            var leg = foot + new Vector3(0f, (TableHigh - TableTop) * 0.5f, sz * (longer * 0.5f - 0.15f));
            Add(BuiltParts.Kind.Table, KitLook.FreshPlank, BuiltParts.Shape.Box, leg, new Vector3(wide * 0.6f, TableHigh - TableTop - 0.1f, 0.06f), Quaternion.identity, owner);
            Add(BuiltParts.Kind.Table, KitLook.Sealed, BuiltParts.Shape.Box, foot + new Vector3(0f, 0.04f, sz * (longer * 0.5f - 0.15f)), new Vector3(wide * 0.8f, 0.08f, 0.1f), Quaternion.identity, owner);
            Add(BuiltParts.Kind.Table, KitLook.Sealed, BuiltParts.Shape.Box, foot + new Vector3(0f, TableHigh - TableTop - 0.04f, sz * (longer * 0.5f - 0.15f)), new Vector3(wide * 0.85f, 0.07f, 0.08f), Quaternion.identity, owner);
        }
        Add(BuiltParts.Kind.Table, KitLook.FreshPlank, BuiltParts.Shape.Box, foot + new Vector3(0f, 0.18f, 0f), new Vector3(0.08f, 0.08f, longer - 0.3f), Quaternion.identity, owner);
    }

    static void Bench(Vector3 foot, float longer, string owner)
    {
        Add(BuiltParts.Kind.Bench, KitLook.WornPlank, BuiltParts.Shape.Box, foot + Vector3.up * (BenchHigh - 0.025f), new Vector3(BenchWide, 0.05f, longer), Quaternion.identity, owner);
        foreach (float sz in new[] { -1f, 1f })
        {
            Add(BuiltParts.Kind.Bench, KitLook.FreshPlank, BuiltParts.Shape.Box, foot + new Vector3(0f, (BenchHigh - 0.04f) * 0.5f, sz * (longer * 0.5f - 0.12f)), new Vector3(BenchWide - 0.04f, BenchHigh - 0.06f, 0.05f), Quaternion.identity, owner);
            Add(BuiltParts.Kind.Bench, KitLook.Sealed, BuiltParts.Shape.Box, foot + new Vector3(0f, 0.03f, sz * (longer * 0.5f - 0.12f)), new Vector3(BenchWide, 0.06f, 0.08f), Quaternion.identity, owner);
        }
        Add(BuiltParts.Kind.Bench, KitLook.Sealed, BuiltParts.Shape.Box, foot + new Vector3(0f, BenchHigh * 0.45f, 0f), new Vector3(0.05f, 0.05f, longer - 0.3f), Quaternion.identity, owner);
    }

    static void Stool(Vector3 foot, string owner)
    {
        var up = Quaternion.Euler(90f, 0f, 0f);
        Add(BuiltParts.Kind.Bench, KitLook.WornPlank, BuiltParts.Shape.Round, foot + Vector3.up * (BenchHigh - 0.025f), new Vector3(0.34f, 0.34f, 0.05f), up, owner);
        for (int k = 0; k < 3; k++)
        {
            var off = Quaternion.Euler(0f, 120f * k + 30f, 0f) * Vector3.forward * 0.11f;
            Between(BuiltParts.Kind.Bench, KitLook.FreshPlank, BuiltParts.Shape.Round, foot + off * 1.4f, foot + off + Vector3.up * (BenchHigh - 0.05f), 0.04f, 0.04f, owner, Vector3.forward);
        }
    }

    static void Coil(Vector3 foot, float wide, string owner)
    {
        var flat = Quaternion.Euler(90f, 0f, 0f);
        for (int t = 0; t < CoilTurns; t++)
        {
            float w = wide * (1f - t * 0.12f);
            Add(BuiltParts.Kind.Coil, KitLook.Rope, BuiltParts.Shape.Torus, foot + Vector3.up * (CoilRope * (0.5f + t * 0.85f)), new Vector3(w, w, CoilRope), flat, owner);
        }
    }

    static void Sack(Vector3 foot, float yaw, string owner)
    {
        var turn = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(90f, 0f, 0f);
        Add(BuiltParts.Kind.Sack, KitLook.Mat, BuiltParts.Shape.Round, foot + Vector3.up * 0.3f, new Vector3(0.42f, 0.36f, 0.6f), turn, owner);
        Add(BuiltParts.Kind.Sack, KitLook.Rope, BuiltParts.Shape.Round, foot + Vector3.up * 0.3f + turn * Vector3.forward * 0.25f, new Vector3(0.22f, 0.2f, 0.04f), turn, owner);
    }

    static void Hammock(Vector3 ceiling, string owner)
    {
        float y = ceiling.y - 0.12f - HammockWide * 0.5f;
        var at = new Vector3(ceiling.x, y, ceiling.z);
        Add(BuiltParts.Kind.Hammock, KitLook.Cloth, BuiltParts.Shape.Round, at, new Vector3(HammockWide, HammockWide * 0.85f, 1.5f), Quaternion.identity, owner);
        foreach (float k in new[] { -0.55f, 0f, 0.55f })
            Add(BuiltParts.Kind.Hammock, KitLook.Rope, BuiltParts.Shape.Round, at + Vector3.forward * k, new Vector3(HammockWide + 0.025f, HammockWide * 0.85f + 0.025f, 0.04f), Quaternion.identity, owner);
        foreach (float k in new[] { -0.75f, 0.75f })
            Between(BuiltParts.Kind.Hammock, KitLook.Rope, BuiltParts.Shape.Round, at + Vector3.forward * k, new Vector3(ceiling.x, ceiling.y, ceiling.z + k * 1.15f), 0.018f, 0.018f, owner, Vector3.forward);
    }

    static void Add(BuiltParts.Kind kind, KitLook look, BuiltParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn, string owner) =>
        parts.Add(new BuiltParts.Part(kind, look, shape, at, size, turn, owner));

    static void Between(BuiltParts.Kind kind, KitLook look, BuiltParts.Shape shape, Vector3 a, Vector3 b, float wide, float high, string owner, Vector3 up)
    {
        var along = b - a;
        if (along.sqrMagnitude < 1e-6f) return;
        var way = along.normalized;
        if (Mathf.Abs(Vector3.Dot(way, up.normalized)) > 0.99f) up = Mathf.Abs(way.z) < 0.9f ? Vector3.forward : Vector3.right;
        Add(kind, look, shape, (a + b) * 0.5f, new Vector3(wide, high, along.magnitude), Quaternion.LookRotation(way, up), owner);
    }
}
