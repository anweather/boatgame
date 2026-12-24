using System.Collections.Generic;
using UnityEngine;

// What the ship's plan is told in (ShipPlan): a level, a box on a floor, a room with what stands in it and where one may stand, a stair, a door, a mast with its yards, a rope ladder, an opening in her side, and a part of her weight.
public static partial class ShipPlan
{
    public readonly struct Box
    {
        public readonly float xMin, zMin, xMax, zMax;

        public Box(float xMin, float zMin, float xMax, float zMax)
        {
            this.xMin = xMin;
            this.zMin = zMin;
            this.xMax = xMax;
            this.zMax = zMax;
        }

        public float MiddleX => (xMin + xMax) * 0.5f;
        public float MiddleZ => (zMin + zMax) * 0.5f;
        public float Narrow => Mathf.Min(xMax - xMin, zMax - zMin);
        public bool Holds(float x, float z) => x >= xMin && x <= xMax && z >= zMin && z <= zMax;
    }

    public sealed class Room
    {
        public string name;
        public ShipPlan.Deck deck;
        public float floor, ceiling, aft, fore;
        public bool Open => float.IsPositiveInfinity(ceiling);
        public float Clear => ceiling - floor;
        public readonly List<Box> blocks = new List<Box>();
        public readonly List<Vector3> rounds = new List<Vector3>();
        public readonly List<(string name, Vector3 at)> places = new List<(string, Vector3)>();
    }

    public readonly struct Stair
    {
        public readonly string name;
        public readonly Room below, above;
        public readonly Vector3 foot, head;
        public readonly int risers;
        public readonly float width;

        public Stair(string name, Room below, Room above, Vector3 foot, Vector3 head, int risers, float width = StairWidth)
        {
            this.name = name;
            this.below = below;
            this.above = above;
            this.foot = foot;
            this.head = head;
            this.risers = risers;
            this.width = width;
        }

        public float Rise => (head.y - foot.y) / risers;
        public float Run => Flat(head - foot).magnitude;
        public float Going => Run / (risers - 1);
        public float Pitch => Mathf.Atan2(Rise, Going) * Mathf.Rad2Deg;
        public Vector3 Way => Flat(head - foot).normalized;
        public Vector3 Below => foot - Way * 0.5f;
        public Vector3 Above => head + Way * 0.5f;
        public Vector3 Tread(int k) => foot + Way * (Going * k) + Vector3.up * (Rise * (k + 1));
        public Box Footprint
        {
            get
            {
                var side = new Vector3(Way.z, 0f, -Way.x) * (width * 0.5f);
                var a = foot + side; var b = foot - side; var c = head + side; var d = head - side;
                return new Box(Mathf.Min(Mathf.Min(a.x, b.x), Mathf.Min(c.x, d.x)), Mathf.Min(Mathf.Min(a.z, b.z), Mathf.Min(c.z, d.z)),
                    Mathf.Max(Mathf.Max(a.x, b.x), Mathf.Max(c.x, d.x)), Mathf.Max(Mathf.Max(a.z, b.z), Mathf.Max(c.z, d.z)));
            }
        }
    }

    public readonly struct Door
    {
        public readonly string name;
        public readonly Room one, other;
        public readonly float x, z, width, high;

        public Door(string name, Room one, Room other, float x, float z, float width, float high)
        {
            this.name = name;
            this.one = one;
            this.other = other;
            this.x = x;
            this.z = z;
            this.width = width;
            this.high = high;
        }

        public Vector3 Side(Room r) => new Vector3(x, r.floor, z + (r.aft >= z - 0.01f ? 0.5f : -0.5f));
    }

    public sealed class Mast
    {
        public string name;
        public int index;
        public float z, diameter, truck, shrouds, bracedShort;
        public float Foot => HullPlan.BottomAt(Lines, z) + 0.3f;
        public (float high, float length)[] yards;
        public float Deck => MainDeck;
        public float Height => truck - MainDeck;
        public float Cap => yards[1].high + CapOverYard;
        public float TopZ => z - diameter * TopSet;
        public float TopDiameter => diameter * TopSet;

        public bool RoundAt(float y, out float at, out float across)
        {
            bool low = y < Cap;
            at = low ? z : TopZ;
            across = low ? diameter : TopDiameter;
            return y < truck;
        }
    }

    public readonly struct Ladder
    {
        public readonly Mast mast;
        public readonly float side;
        public readonly Vector3 foot, head, stand;

        public Ladder(Mast mast, float side, Vector3 foot, Vector3 head, Vector3 stand)
        {
            this.mast = mast;
            this.side = side;
            this.foot = foot;
            this.head = head;
            this.stand = stand;
        }

        public float Lean => Vector3.Angle(head - foot, Vector3.up);
    }

    public readonly struct Opening
    {
        public readonly string name;
        public readonly Vector3 middle;
        public readonly float wide, high;
        public readonly bool round;

        public Opening(string name, Vector3 middle, float wide, float high, bool round)
        {
            this.name = name;
            this.middle = middle;
            this.wide = wide;
            this.high = high;
            this.round = round;
        }

        public float Sill => middle.y - high * 0.5f;
    }

    public readonly struct Part
    {
        public readonly string name;
        public readonly float mass, high;

        public Part(string name, float mass, float high)
        {
            this.name = name;
            this.mass = mass;
            this.high = high;
        }
    }
}
