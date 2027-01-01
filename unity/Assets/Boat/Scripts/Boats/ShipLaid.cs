using System.Collections.Generic;
using UnityEngine;

// The ship made as a home laid out for the game to draw (ShipMade): every piece of a dress as skins by the thing it moves with (her hull, the wheel, a mast, its yards, its pennant, a stay that goes when its mast falls), what is within her parted by room (ShipRooms), the dark that stands in a room's ways while it is not drawn, what is outside her twice, whole and as she is from further off (ShipLight), and her lamps with where each hangs. Plain sums, so all of it is worked out on a worker while she is still drawn as she was; ShipMadeShown makes the meshes.
public sealed class ShipLaid
{
    public sealed class Part
    {
        public string name;
        public int mast = -1, room = ShipRooms.None;
        public bool turns, sail, flies, wheel, shut, far;
        public int[] heldBy;
        public readonly List<KitMesh.Skin> skins = new();

        public int Triangles
        {
            get
            {
                int n = 0;
                foreach (var k in skins) n += k.Triangles;
                return n;
            }
        }

        public void LetGo()
        {
            skins.Clear();
            skins.TrimExcess();
        }

        public KitMesh.Skin Of(string look)
        {
            foreach (var k in skins) if (k.look == look) return k;
            var made = new KitMesh.Skin(look);
            skins.Add(made);
            return made;
        }
    }

    public readonly struct Lamp
    {
        public readonly Vector3 at;
        public readonly float size;
        public readonly string look;
        public readonly int room, mast;

        public Lamp(Vector3 at, float size, string look, int room, int mast)
        {
            this.at = at;
            this.size = size;
            this.look = look;
            this.room = room;
            this.mast = mast;
        }
    }

    public const float PaneOut = 0.12f, PaneWide = 0.42f;

    public readonly List<Part> parts = new();
    public readonly List<Lamp> lamps = new();

    public static ShipLaid Of(ShipDress d)
    {
        var laid = new ShipLaid();
        foreach (var p in ShipMade.Pieces(d))
        {
            bool rooms = p.name == ShipMade.RoomsPiece;
            if (rooms) laid.Rooms(p);
            else laid.Outside(p);
            foreach (var g in p.recipe.glows) laid.lamps.Add(new Lamp(g.at, g.size.x, g.look, rooms ? ShipRooms.RoomOf(g.at) : ShipRooms.None, p.mast));
        }
        foreach (var o in ShipPlan.SternWindows) laid.lamps.Add(new Lamp(o.middle + Vector3.back * PaneOut, PaneWide, CityLooks.WarmPane, ShipRooms.None, -1));
        return laid;
    }

    void Outside(ShipMadePiece p)
    {
        Part Made(bool far) => new() { name = p.name, mast = p.mast, turns = p.turns, sail = p.sail, flies = p.flies, wheel = p.name == ShipMade.WheelPiece, heldBy = p.heldBy, far = far };
        Part near = Made(false), light = Made(true);
        foreach (var g in p.recipe.grown)
        {
            var laid = new Dictionary<int, int>();
            for (int t = 0; t < g.triangles.Count; t += 3) Take(near.Of(g.look), g, t, laid);
        }
        foreach (var k in near.skins)
        {
            var l = ShipLight.Of(k);
            if (!k.Painted) l.uvs.Clear();
            if (l.triangles.Count > 0) light.skins.Add(l);
        }
        parts.Add(near);
        if (light.skins.Count > 0) parts.Add(light);
    }

    void Rooms(ShipMadePiece p)
    {
        var rooms = new Part[ShipRooms.Count];
        for (int r = 0; r < rooms.Length; r++)
        {
            parts.Add(rooms[r] = new Part { name = ShipRooms.Names[r], room = r });
            var dark = new Part { name = ShipRooms.Names[r] + ", its ways dark", room = r, shut = true };
            foreach (var g in ShipRooms.Shut(r).grown)
            {
                var corners = new Dictionary<int, int>();
                for (int t = 0; t < g.triangles.Count; t += 3) Take(dark.Of(g.look), g, t, corners);
            }
            parts.Add(dark);
        }
        foreach (var g in p.recipe.grown)
        {
            var laid = new Dictionary<int, int>[ShipRooms.Count];
            for (int r = 0; r < laid.Length; r++) laid[r] = new Dictionary<int, int>();
            for (int t = 0; t < g.triangles.Count; t += 3)
            {
                int r = ShipRooms.RoomOf((g.vertices[g.triangles[t]] + g.vertices[g.triangles[t + 1]] + g.vertices[g.triangles[t + 2]]) / 3f);
                Take(rooms[r].Of(g.look), g, t, laid[r]);
            }
        }
    }

    static void Take(KitMesh.Skin k, GrownSkin g, int t, Dictionary<int, int> laid)
    {
        for (int c = 0; c < 3; c++)
        {
            int v = g.triangles[t + c];
            if (!laid.TryGetValue(v, out int at))
            {
                at = k.vertices.Count;
                laid[v] = at;
                k.vertices.Add(g.vertices[v]);
                k.normals.Add(g.normals[v]);
                if (g.uvs.Count > 0) GrownSkin.Lay(k.uvs, at, g.UvOf(v));
            }
            k.triangles.Add(at);
        }
    }

    public int Triangles(System.Predicate<Part> which)
    {
        int n = 0;
        foreach (var p in parts) if (which(p)) n += p.Triangles;
        return n;
    }

    public int Draws(System.Predicate<Part> which)
    {
        int n = 0;
        foreach (var p in parts) if (which(p)) n += p.skins.Count;
        return n;
    }
}
