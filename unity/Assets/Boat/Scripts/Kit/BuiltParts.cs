using System.Collections.Generic;
using UnityEngine;

// The building kit's parts as plain data (B268, D18; R41 moved them down from the boats): a part's kind, its look, its shape, its place, size and turn in its thing's frame and its owner, what each shape costs in triangles (Cost), and a rope's turns round a log or a beam (Turns). The ship, the boats, the raft, the wreck and the carried things are lists of them; PartsMesh draws them.
public static class BuiltParts
{
    public enum Kind
    {
        Keel, Stem, Sternpost, Strake, Wale, CastleSide, Transom, Board, Waterway, Collar, Beam, Tread, Stringer, HandRail, Coaming,
        Post, Rail, Cap, Wall, DoorFrame, Door, Window, WindowFrame, Porthole, PortholeFrame, OarPort, OarPortFrame,
        Mast, Yard, FurledSail, NestFloor, NestRim, Bowsprit, LadderRope, Rung, WheelStand, Wheel, Spoke, Flag, Oar, Blade,
        BedFrame, Mattress, Blanket, Pillow, Lantern,
        Chest, Cask, Hoop, Table, Bench, Coil, Sack, Hammock, Deadeye, Lanyard, Block, Lashing, Ceiling, Frame, Strap,
    }

    public enum Shape { Box, Round, Turned, Ring, Cloth, Tapered, Pointed, Band, Hewn, Torus, Blade, Cask }

    public readonly struct Part
    {
        public readonly Kind kind;
        public readonly KitLook look;
        public readonly Shape shape;
        public readonly Vector3 at, size;
        public readonly Quaternion turn;
        public readonly string owner;
        readonly Vector3[] cut;
        public readonly bool backButted, foreButted;

        public Part(Kind kind, KitLook look, Shape shape, Vector3 at, Vector3 size, Quaternion turn, string owner, Vector3[] cut = null, bool backButted = false, bool foreButted = false)
        {
            this.cut = cut;
            this.backButted = backButted;
            this.foreButted = foreButted;
            this.kind = kind;
            this.look = look;
            this.shape = shape;
            this.at = at;
            this.size = size;
            this.turn = turn;
            this.owner = owner;
        }

        public Vector3 Right => turn * Vector3.right;
        public Vector3 Up => turn * Vector3.up;
        public Vector3 Forward => turn * Vector3.forward;

        public int Triangles => Cost(shape);

        public bool Cut => cut != null;

        public Part Butted(bool back, bool fore) => new Part(kind, look, shape, at, size, turn, owner, cut, backButted || back, foreButted || fore);

        public Vector3[] Corners()
        {
            if (cut != null) return (Vector3[])cut.Clone();
            var c = new Vector3[8];
            var r = Right * (size.x * 0.5f);
            var u = Up * (size.y * 0.5f);
            var f = Forward * (size.z * 0.5f);
            for (int i = 0; i < 8; i++) c[i] = at + ((i & 1) == 0 ? -r : r) + ((i & 2) == 0 ? -u : u) + ((i & 4) == 0 ? -f : f);
            return c;
        }
    }

    public static int Cost(Shape s) => s switch
    {
        Shape.Box => 12,
        Shape.Round => 28,
        Shape.Turned => 44,
        Shape.Ring => 128,
        Shape.Cloth => 16,
        Shape.Tapered => 92,
        Shape.Pointed => 76,
        Shape.Band => 32,
        Shape.Hewn => 176,
        Shape.Torus => 120,
        Shape.Blade => 92,
        Shape.Cask => 72,
        _ => 12,
    };

    public const float Rope = 0.022f;
    public const int BeamTurns = 4, LogTurns = 3;

    static Part P(Kind kind, KitLook look, Shape shape, Vector3 at, Vector3 size, Quaternion turn) => new(kind, look, shape, at, size, turn, "the raft");

    public static void Turns(List<Part> list, Vector3 at, Quaternion turn, float round, int count)
    {
        var along = turn * Vector3.forward;
        for (int k = 0; k < count; k++)
            list.Add(P(Kind.Collar, KitLook.Rope, Shape.Torus, at + along * ((k - (count - 1) * 0.5f) * Rope * 1.05f), new Vector3(round + 2f * Rope, round + 2f * Rope, Rope), turn));
    }
}
