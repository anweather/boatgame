using System.Collections.Generic;
using UnityEngine;

// A city's furnished rooms in play (C64), drawn and solid: each room's furniture drawn a piece an object without shadows and its solid boxes in its building's frame; of it only what the eye sees within RoomReach is shown (Seen: all of it from inside its building, else through an open doorway); and where its light would come from (its box, its doors, its hearth and lamp), for CityRoomsLit.
public sealed class CityRoomsFurnished
{
    const float RoomReach = 40f, BoxOut = 0.7f, BoxHigh = 5f, DoorOut = 0.3f, FireOver = 0.2f, LampOver = 0.05f;

    public sealed class Shown
    {
        public int kit, doorway = -1;
        public Vector3 at;
        public Vector4 box, size, door, doorTwo, fire, lamp;
        public bool hasFire, hasLamp;
        public readonly List<(GameObject drawn, Vector3 middle, Vector3 top, long triangles)> pieces = new();
        public bool any;
    }

    public readonly List<Shown> rooms = new();
    readonly CityIndoors indoors;
    readonly Transform root;
    readonly System.Func<int, string, Transform> building;
    readonly System.Func<int, KitRoom, bool> openAt;

    public CityRoomsFurnished(CityIndoors indoors, Transform root, System.Func<int, string, Transform> building, System.Func<int, KitRoom, bool> openAt)
    {
        (this.indoors, this.root, this.building, this.openAt) = (indoors, root, building, openAt);
    }

    public void Furnish(CityIndoors.Room room, List<CityIndoorShapes.Piece> pieces)
    {
        var k = indoors.kits[room.kit];
        var holder = new GameObject("Furnished, " + k.recipe.type).transform;
        holder.SetParent(root, false);
        var shownRoom = new Shown { kit = room.kit };
        foreach (var pm in pieces)
        {
            var drawn = KitDrawn.Draw(holder, "Piece", pm.mesh, false);
            foreach (var r in drawn.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            drawn.gameObject.SetActive(false);
            long triangles = 0;
            foreach (var mf in drawn.GetComponentsInChildren<MeshFilter>(true)) triangles += (long)mf.sharedMesh.GetIndexCount(0) / 3;
            shownRoom.pieces.Add((drawn.gameObject, pm.middle, pm.top, triangles));
        }
        if (room.solid.Count > 0)
        {
            var b = building(room.kit, "Furniture, solid, " + k.recipe.type);
            foreach (var (lo, hi, _) in room.solid)
            {
                var c = b.gameObject.AddComponent<BoxCollider>();
                float x0 = k.mirrored ? k.recipe.frontage - hi.x : lo.x, x1 = k.mirrored ? k.recipe.frontage - lo.x : hi.x;
                c.center = new Vector3((x0 + x1) * 0.5f, (lo.y + hi.y) * 0.5f, (lo.z + hi.z) * 0.5f);
                c.size = new Vector3(x1 - x0, hi.y - lo.y, hi.z - lo.z);
            }
        }
        var f = room.furnished.room.rooms[0];
        var mid = k.Placed((f.lo.x + f.hi.x) * 0.5f, (f.lo.z + f.hi.z) * 0.5f);
        shownRoom.at = new Vector3(mid.x, k.corner.y, mid.y);
        Light(shownRoom, k, pieces);
        rooms.Add(shownRoom);
    }

    void Light(Shown r, CityIndoors.Kit k, List<CityIndoorShapes.Piece> pieces)
    {
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        foreach (var q in k.recipe.rooms)
            if (q.walled)
            {
                lo = Vector3.Min(lo, q.lo);
                hi = Vector3.Max(hi, q.hi);
            }
        foreach (var t in k.recipe.thresholds)
        {
            lo = Vector3.Min(lo, t.lo);
            hi = Vector3.Max(hi, t.hi);
        }
        if (lo.x > hi.x) return;
        var o = root.position;
        Vector3 World(Vector3 local)
        {
            var w = k.Placed(local.x, local.z);
            return new Vector3(w.x + o.x, k.corner.y + local.y, w.y + o.z);
        }
        var middle = World(new Vector3((lo.x + hi.x) * 0.5f, lo.y, (lo.z + hi.z) * 0.5f));
        var across = k.Placed(1f, 0f) - k.Placed(0f, 0f);
        r.box = new Vector4(middle.x, middle.y, middle.z, across.x);
        r.size = new Vector4((hi.x - lo.x) * 0.5f + BoxOut, BoxHigh, (hi.z - lo.z) * 0.5f + BoxOut, across.y);
        var doors = KitMesh.DoorsOf(k.recipe);
        if (doors.Count > 0)
        {
            var d = World(new Vector3(doors[0].x, doors[0].y, doors[0].z - DoorOut));
            r.door = new Vector4(d.x, d.y, d.z, 1f);
            r.doorway = indoors.DoorwayOf(r.kit, doors[0].x);
        }
        if (doors.Count > 1)
        {
            var d = World(new Vector3(doors[1].x, doors[1].y, doors[1].z - DoorOut));
            r.doorTwo = new Vector4(d.x, d.y, d.z, 1f);
        }
        foreach (var pm in pieces)
        {
            if (pm.piece == null) continue;
            if (!r.hasFire && pm.piece.StartsWith("hearth"))
            {
                var w = World(new Vector3(pm.middle.x, pm.middle.y * 2f - pm.top.y + FireOver, pm.middle.z));
                r.fire = new Vector4(w.x, w.y, w.z, 0f);
                r.hasFire = true;
            }
            else if (!r.hasLamp && pm.piece.StartsWith("lamp"))
            {
                var w = World(pm.top);
                r.lamp = new Vector4(w.x, w.y + LampOver, w.z, 0f);
                r.hasLamp = true;
            }
        }
    }

    readonly List<KitRoom> open = new();

    public (int rooms, int pieces, long triangles) Seen(Vector3 eye, bool show)
    {
        int roomsNow = 0, piecesNow = 0;
        long trianglesNow = 0;
        foreach (var r in rooms)
        {
            bool near = (r.at - eye).sqrMagnitude < RoomReach * RoomReach;
            if (!near && !(show && r.any)) continue;
            var k = indoors.kits[r.kit];
            var eyeL = k.Local(eye);
            bool inside = near && CityIndoors.InsideOf(k.recipe, eyeL);
            open.Clear();
            if (near && !inside)
                foreach (var t in k.recipe.thresholds)
                    if (openAt(r.kit, t)) open.Add(t);
            bool any = false;
            foreach (var (drawn, middle, top, triangles) in r.pieces)
            {
                bool seen = inside;
                for (int i = 0; !seen && i < open.Count; i++) seen = CityIndoors.SeenThrough(open[i], eyeL, middle) || CityIndoors.SeenThrough(open[i], eyeL, top);
                if (show && drawn.activeSelf != seen) drawn.SetActive(seen);
                if (!seen) continue;
                any = true;
                piecesNow++;
                trianglesNow += triangles;
            }
            if (show) r.any = any;
            if (any) roomsNow++;
        }
        return (roomsNow, piecesNow, trianglesNow);
    }
}
