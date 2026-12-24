using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The ship at anchor off the home village, for the walk page's place `greylag`: the ship made as a home (Scripts/Boats/ShipMade) in her last night's dress, sails furled and hammocks slung, set in deep water with her stern to the village; her hull and rooms are one house with three rooms, her masts, yards and sails stand beside it; a raft lies alongside under a ladder of rope. Says too where one can climb (Ladders) and where the sea is kept out (Dry).
public static partial class Program
{
    const string Greylag = "greylag";
    static readonly Vector3 ShipAt = new(1398f, -ShipPlan.Waterline, 878f);
    static readonly Quaternion ShipTurn = Quaternion.Euler(0f, 96f, 0f);
    const float RaftX = -4.95f, RaftDeck = 0.34f;

    static readonly List<(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)> shipLit = new();

    static Vector3 Aboard(float x, float y, float z) => ShipAt + ShipTurn * new Vector3(x, y, z);

    static List<Part> ShipParts_()
    {
        var parts = new List<Part>();
        var d = new ShipDress { age = ShipAge.LastNight, sailsSet = false, hammocksSlung = true, braced = 12f };
        var pieces = ShipMade.Pieces(d);
        KitRecipe hull = pieces.First(p => p.name == "hull").recipe, rooms = pieces.First(p => p.name == "rooms").recipe;
        rooms.storeys.AddRange(Storeys(rooms.glows.Concat(hull.glows).ToList()));
        parts.Add(new Part { recipe = rooms, also = hull, corner = ShipAt, turn = ShipTurn, building = true, name = "the Greylag" });
        shipLit.Add((rooms, ShipAt, ShipTurn, false));
        void Stand(KitRecipe r, string name, Vector3 at, Quaternion turn)
        {
            parts.Add(new Part { recipe = r, corner = ShipAt + ShipTurn * at, turn = ShipTurn * turn, name = name });
            shipLit.Add((r, ShipAt + ShipTurn * at, ShipTurn * turn, false));
        }
        shipLit.Add((hull, ShipAt, ShipTurn, false));
        foreach (var p in pieces.Where(p => p.name is not ("hull" or "rooms")))
        {
            var foot = p.mast < 0 ? Vector3.zero : new Vector3(0f, 0f, ShipPlan.Masts[p.mast].z);
            var turn = p.turns ? Quaternion.Euler(0f, d.braced, 0f) : Quaternion.identity;
            Stand(p.recipe, p.name, foot - turn * foot, turn);
        }
        Stand(Raft(), "the raft alongside", new Vector3(RaftX, ShipPlan.Waterline, ShipPlan.GangwayPort), Quaternion.Euler(0f, 3f, 0f));
        Stand(RopeLadder(), "the ladder up her side", Vector3.zero, Quaternion.identity);
        return parts;
    }

    static void Roomed(Soup s)
    {
        for (int t = 0; t < s.Triangles; t++)
        {
            var m = (s.corners[s.triangles[t * 3]] + s.corners[s.triangles[t * 3 + 1]] + s.corners[s.triangles[t * 3 + 2]]) / 3f;
            foreach (var room in new[] { ShipPlan.LowerDeckRoom, ShipPlan.SternRoom, ShipPlan.Cabin })
                if (m.y > room.floor - 0.02f && m.y < room.ceiling && m.z > room.aft && m.z < room.fore && Mathf.Abs(m.x) < ShipPlan.Inside(m.z, m.y) - 0.04f) s.kinds[t] |= Soup.Indoors;
        }
    }

    static IEnumerable<KitStorey> Storeys(List<KitSolid> glows)
    {
        foreach (var room in new[] { ShipPlan.LowerDeckRoom, ShipPlan.SternRoom, ShipPlan.Cabin })
        {
            float half = 0.35f + Enumerable.Range(0, 9).Max(k => ShipPlan.Inside(Mathf.Lerp(room.aft, room.fore, k / 8f), room.ceiling - 0.1f));
            var s = new KitStorey { lo = new Vector3(-half, room.floor, room.aft), hi = new Vector3(half, room.ceiling, room.fore) };
            if (room == ShipPlan.LowerDeckRoom)
            {
                s.doors.Add(new Vector3(0f, ShipPlan.MainDeck - 0.3f, (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f));
                s.fire = ShipMadeRooms.Galley + Vector3.up * 0.75f + Vector3.left * 0.35f;
                s.fireMost = 3.4f;
            }
            else s.doors.Add(new Vector3(0f, ShipPlan.MainDeck + 1f, room == ShipPlan.SternRoom ? ShipPlan.Break : ShipPlan.Forecastle));
            if (room == ShipPlan.SternRoom) foreach (var w in ShipPlan.SternWindows) s.windows.Add((w.middle, 0.6f, null));
            foreach (var g in glows.Where(g => s.Holds(g.at, 0.05f))) s.small.Add((g.at, Mathf.Max(g.size.x, g.size.z), g.look));
            yield return s;
        }
    }

    static KitRecipe Raft()
    {
        var w = new ShipWright("the raft alongside");
        for (int k = 0; k < 6; k++) w.Spar(CityLooks.OldLog, new Vector3(-0.95f + 0.38f * k, 0.05f, -1.9f - 0.15f * (k % 3)), new Vector3(-0.95f + 0.38f * k, 0.05f, 1.9f + 0.2f * (k % 2)), 0.38f, 0.35f, 9);
        foreach (float z in new[] { -1.3f, 0f, 1.3f })
        {
            w.Spar(CityLooks.Log, new Vector3(-1.2f, 0.27f, z), new Vector3(1.2f, 0.27f, z), 0.14f, 0.13f, 7);
            for (int k = 0; k < 6; k++) RigShapes.Fender(w.g, new Vector3(-0.95f + 0.38f * k, 0.24f, z), Vector3.right, 0.09f, 0.022f, k);
        }
        w.Spar(CityLooks.Pole, new Vector3(-1.0f, 0.4f, -1.7f), new Vector3(-0.75f, 0.34f, 1.5f), 0.06f, 0.05f, 6);
        ShipMadeThings.Bundle(w, new Vector3(-0.55f, 0.22f, -1.2f), 0.4f, CityLooks.TanSail, 20f);
        RigShapes.Coil(w.g, new Vector3(0.4f, 0.22f, -1.3f), 0.22f, 3, 0.05f);
        return w.r;
    }

    static Part RaftAshore(ITestGround ground)
    {
        var at = new Vector2(1331.6f, 867.4f);
        float High(float x, float z) => ground.Height(at.x + x, at.y + z);
        var m = new KitMesh();
        m.Add(Raft(), Vector3.zero, Quaternion.identity, false);
        var up = new Vector3(High(-1f, 0f) - High(1f, 0f), 2f, High(0f, -1f) - High(0f, 1f)).normalized;
        return new Part { corner = new Vector3(at.x, High(0f, 0f) + 0.1f, at.y), turn = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, 70f, 0f), name = "the raft on the sand", levels = Levels(SoupOf(m)) };
    }

    static readonly Vector3 LadderFoot = new(-3.98f, ShipPlan.Waterline + 0.3f, ShipPlan.GangwayPort), LadderHead = new(-3.56f, ShipPlan.MainDeck + 0.12f, ShipPlan.GangwayPort);

    static KitRecipe RopeLadder()
    {
        var w = new ShipWright("the ladder up her side");
        Vector3 out_ = Vector3.left * 0.03f;
        const int rungs = 9;
        foreach (float s in new[] { -0.24f, 0.24f }) w.Rope(LadderHead + Vector3.up * 0.95f + Vector3.forward * s + Vector3.right * 0.1f, LadderFoot + out_ + Vector3.forward * s, 0f, 0.045f, 2);
        for (int k = 0; k <= rungs; k++)
        {
            var at = Vector3.Lerp(LadderFoot, LadderHead, k / (float)rungs) + out_;
            w.Spar(CityLooks.ShipOakPale, at + Vector3.back * 0.3f, at + Vector3.forward * 0.3f, 0.055f, 0.055f, 6);
        }
        foreach (float z in new[] { 1.1f, 3.9f }) w.Rope(new Vector3(-3.3f, ShipPlan.MainDeck + 0.95f, z), new Vector3(RaftX + 0.3f, ShipPlan.Waterline + 0.25f, z), 0.15f, 0.04f, 7);
        w.Rope(new Vector3(0.5f, ShipPlan.MainDeck + 0.6f, ShipPlan.Bow - 0.5f), new Vector3(0.9f, ShipPlan.Waterline - 1.4f, ShipPlan.Bow + 9f), 0.5f, 0.13f, 12);
        return w.r;
    }

    static object[] Ladders()
    {
        object One(string name, Vector3 stand, Vector3 foot, Vector3 head, Vector3 top) => new { name, stand = A(Aboard(stand.x, stand.y, stand.z)), foot = A(Aboard(foot.x, foot.y, foot.z)), head = A(Aboard(head.x, head.y, head.z)), top = A(Aboard(top.x, top.y, top.z)) };
        var all = new List<object> { One("the rope ladder", new Vector3(LadderFoot.x - 0.85f, LadderFoot.y + 0.05f, LadderFoot.z), LadderFoot + Vector3.left * 0.3f, LadderHead + Vector3.left * 0.3f, new Vector3(-2.7f, ShipPlan.MainDeck, LadderFoot.z)) };
        foreach (var l in ShipPlan.Ladders.Where(l => l.mast == ShipPlan.MainMast))
        {
            var way = new Vector3(l.head.x, 0f, l.head.z - ShipPlan.MainMast.z).normalized;
            all.Add(One("the way up to the nest", l.stand, l.foot + new Vector3(-l.side * 0.15f, 0f, 0f), new Vector3(l.head.x, ShipPlan.NestFloor + 0.2f, l.head.z), new Vector3(0f, ShipPlan.NestFloor, ShipPlan.MainMast.z) + way * 0.75f));
        }
        return all.ToArray();
    }

    static object Dry()
    {
        const int n = 32;
        var way = ShipTurn * Vector3.forward;
        return new { at = new[] { R(ShipAt.x), R(ShipAt.z) }, way = new[] { way.x, way.z }, from = ShipPlan.Stern, to = ShipPlan.Bow, half = Enumerable.Range(0, n + 1).Select(k => R(Mathf.Max(0f, HullPlan.HalfWidthAt(ShipPlan.Lines, Mathf.Lerp(ShipPlan.Stern, ShipPlan.Bow, k / (float)n), ShipPlan.Waterline) - 0.1f))).ToArray() };
    }
}
