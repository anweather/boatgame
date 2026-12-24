using System.Collections.Generic;
using UnityEngine;

// The shapes of a city's door leaves, their latch cords and bars and of its rooms' furniture (C64), all made on a worker with the plain rules of its doors (CityIndoors): each piece of furniture on the city's ground in its household's standing, darkened by how far from a door it stands; and the uses its furniture gives told to the people's ground.
public sealed class CityIndoorShapes
{
    public sealed class Piece
    {
        public KitMesh mesh;
        public Vector3 middle, top;
        public string piece;
    }

    public readonly CityIndoors indoors;
    public readonly List<(KitMesh leaf, KitMesh cord)> leaves = new();
    public readonly List<KitMesh> bars = new();
    public readonly List<List<Piece>> rooms = new();

    public CityIndoorShapes(List<CityIndoors.Kit> kits, Folk folk, TownGround ground)
    {
        indoors = new CityIndoors(kits, folk);
        Doors();
        foreach (var room in indoors.rooms)
        {
            rooms.Add(Furniture(room));
            if (ground != null) Uses(room, ground);
        }
    }

    void Doors()
    {
        foreach (var d in indoors.doorways)
        {
            var kit = indoors.kits[d.kit];
            float mf = kit.mirrored ? kit.recipe.frontage : float.NaN;
            foreach (var l in d.leaves)
            {
                var lm = new KitMesh();
                foreach (var s in l.At(0f, false)) lm.Add(s, Vector3.zero, Quaternion.identity, mf);
                var cm = new KitMesh();
                foreach (var s in l.cord) cm.Add(s, Vector3.zero, Quaternion.identity, mf);
                leaves.Add((lm, cm));
            }
            var bm = new KitMesh();
            foreach (var l in d.leaves)
                foreach (var s in l.bar) bm.Add(s, Vector3.zero, Quaternion.identity, mf);
            bars.Add(bm);
        }
    }

    List<Piece> Furniture(CityIndoors.Room room)
    {
        var kit = indoors.kits[room.kit];
        var doorsAt = KitMesh.DoorsOf(kit.recipe);
        var pieces = new List<Piece>();
        foreach (var placed in room.furnished.placed)
        {
            if (placed.recipe == null) continue;
            var by = Quaternion.Euler(0f, placed.turn, 0f);
            var to = placed.at - by * new Vector3(placed.recipe.frontage * 0.5f, 0f, placed.recipe.depth * 0.5f);
            var m = new KitMesh();
            float top = 0f;
            string shade = KitMesh.IndoorLook("", KitMesh.FromADoor(doorsAt, placed.at));
            foreach (var sd in placed.recipe.near)
            {
                sd.Bounds(out _, out var hi);
                top = Mathf.Max(top, hi.y);
                m.Add(sd.Moved(by, to, -1).Looked(ByStanding(KitMesh.Outdoors(sd.look), room.furnished.household.standing) + shade), kit.corner, kit.turn, kit.mirrored ? kit.recipe.frontage : float.NaN);
            }
            pieces.Add(new Piece { mesh = m, middle = placed.at + Vector3.up * (top * 0.5f), top = placed.at + Vector3.up * top, piece = placed.piece });
        }
        return pieces;
    }

    void Uses(CityIndoors.Room room, TownGround ground)
    {
        var kit = indoors.kits[room.kit];
        lock (ground.uses)
            foreach (var u in room.furnished.uses)
            {
                var at = kit.Placed(u.at.x, u.at.z);
                var ahead = kit.Placed(u.at.x + Mathf.Sin(u.facing * Mathf.Deg2Rad), u.at.z + Mathf.Cos(u.facing * Mathf.Deg2Rad)) - at;
                ground.uses.Add(new TalkThing { at = at, facing = ahead.sqrMagnitude > 1e-6f ? ahead.normalized : Vector2.up, what = u.piece + ", " + u.pose.ToString().ToLowerInvariant() });
            }
    }

    static string ByStanding(string look, Standing standing) => standing == Standing.Low ? look + KitMesh.Worn : standing == Standing.High ? look + KitMesh.Fine : look;
}
