using System;
using System.Collections.Generic;
using UnityEngine;

// The faces of one square of the castle town, or of one of its rooms, as they are kept while the town stands (582, 660): every corner, every way and every look once, however many faces share it, and a face as the numbers of its own, one way for a flat face and a way a corner for a round one; from these the square is cut at the fineness that is to be shown, when it is to be shown. To the bit what was put in, but for the step of the town's growing it came with, which only the page asks.
public sealed class CastleFacesKept
{
    struct Rest
    {
        public Color32 tint;
        public byte wa, wb, wc, wd, room, bits;
        public CastleStuff stuff;
        public CastleSeen seen;
    }

    sealed class Shared<T>
    {
        readonly Dictionary<(int, int, int), int> known = new();
        readonly List<T> once = new();
        readonly List<int> numbers = new();

        public void Add((int, int, int) bits, T one)
        {
            if (!known.TryGetValue(bits, out int number))
            {
                known[bits] = number = once.Count;
                once.Add(one);
            }
            numbers.Add(number);
        }

        public (T[] once, Numbers numbers) Kept() => (once.ToArray(), new Numbers(numbers, once.Count));
    }

    readonly struct Numbers
    {
        readonly ushort[] few;
        readonly int[] many;

        public Numbers(List<int> of, int below)
        {
            (few, many) = (null, null);
            if (below > ushort.MaxValue + 1)
            {
                many = of.ToArray();
                return;
            }
            few = new ushort[of.Count];
            for (int k = 0; k < few.Length; k++) few[k] = (ushort)of[k];
        }

        public int this[int k] => few != null ? few[k] : many[k];

        public int Count => few != null ? few.Length : many.Length;

        public long Bytes => few != null ? few.Length * 2L : many.Length * 4L;
    }

    const byte Solid = 1, Indoors = 2, Triangle = 4, Round = 8;
    readonly Vector3[] at, ways;
    readonly Rest[] rest;
    readonly Numbers corners, turned, looks;

    public int Count => looks.Count;
    public long Bytes => (at.Length + ways.Length + rest.Length) * 12L + corners.Bytes + turned.Bytes + looks.Bytes;

    public CastleFacesKept(IReadOnlyList<CastleFace> faces, IReadOnlyList<int> its)
    {
        Shared<Vector3> places = new(), directions = new();
        var kinds = new Shared<Rest>();
        void At(Vector3 p) => places.Add(BitsOf(p), p);
        void Way(Vector3 p) => directions.Add(BitsOf(p), p);
        foreach (int i in its)
        {
            var f = faces[i];
            bool round = IsRound(f);
            byte bits = (byte)((f.solid ? Solid : 0) | (f.indoors ? Indoors : 0) | (f.triangle ? Triangle : 0) | (round ? Round : 0));
            kinds.Add((Four(f.tint.r, f.tint.g, f.tint.b, f.tint.a), Four(f.wa, f.wb, f.wc, f.wd), Four(f.room, bits, (byte)f.stuff, (byte)f.seen)), new Rest { tint = f.tint, wa = f.wa, wb = f.wb, wc = f.wc, wd = f.wd, room = f.room, stuff = f.stuff, seen = f.seen, bits = bits });
            At(f.a);
            At(f.b);
            At(f.c);
            At(f.d);
            Way(f.normal);
            if (!round) continue;
            Way(f.na);
            Way(f.nb);
            Way(f.nc);
            Way(f.nd);
        }
        (at, corners) = places.Kept();
        (ways, turned) = directions.Kept();
        (rest, looks) = kinds.Kept();
    }

    static (int, int, int) BitsOf(Vector3 p) => (BitConverter.SingleToInt32Bits(p.x), BitConverter.SingleToInt32Bits(p.y), BitConverter.SingleToInt32Bits(p.z));

    static int Four(byte a, byte b, byte c, byte d) => a | b << 8 | c << 16 | d << 24;

    static bool Same(Vector3 a, Vector3 b) => a.x == b.x && a.y == b.y && a.z == b.z;

    static bool IsRound(in CastleFace f) => !(Same(f.na, f.normal) && Same(f.nb, f.normal) && Same(f.nc, f.normal) && Same(f.nd, f.normal));

    public IEnumerable<CastleFace> All()
    {
        int corner = 0, way = 0, many = looks.Count;
        for (int k = 0; k < many; k++)
        {
            var r = rest[looks[k]];
            var f = new CastleFace { tint = r.tint, wa = r.wa, wb = r.wb, wc = r.wc, wd = r.wd, room = r.room, stuff = r.stuff, seen = r.seen, solid = (r.bits & Solid) != 0, indoors = (r.bits & Indoors) != 0, triangle = (r.bits & Triangle) != 0 };
            (f.a, f.b, f.c, f.d) = (at[corners[corner++]], at[corners[corner++]], at[corners[corner++]], at[corners[corner++]]);
            f.normal = f.na = f.nb = f.nc = f.nd = ways[turned[way++]];
            if ((r.bits & Round) != 0) (f.na, f.nb, f.nc, f.nd) = (ways[turned[way++]], ways[turned[way++]], ways[turned[way++]], ways[turned[way++]]);
            yield return f;
        }
    }
}
