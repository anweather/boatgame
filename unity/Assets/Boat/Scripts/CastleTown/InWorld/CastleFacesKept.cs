using System.Collections.Generic;
using UnityEngine;

// The faces of one square of the castle town as they are kept while the town stands (582): each once, its corners as they are, one way for a flat face and a way a corner for a round one, and the rest in twelve bytes; from these the square is cut at the fineness that is to be shown, when it is to be shown. To the bit what was put in, but for the step of the town's growing it came with, which only the page asks.
public sealed class CastleFacesKept
{
    struct Rest
    {
        public Color32 tint;
        public byte wa, wb, wc, wd, room, bits;
        public CastleStuff stuff;
        public CastleSeen seen;
    }

    const byte Solid = 1, Indoors = 2, Triangle = 4, Round = 8;
    readonly Vector3[] at, ways;
    readonly Rest[] rest;

    public int Count => rest.Length;
    public long Bytes => (at.Length + ways.Length) * 12L + rest.Length * 12L;

    public CastleFacesKept(IReadOnlyList<CastleFace> faces, IReadOnlyList<int> its)
    {
        rest = new Rest[its.Count];
        int corners = 0, turned = 0;
        foreach (int i in its) turned += IsRound(faces[i]) ? 5 : 1;
        (at, ways) = (new Vector3[its.Count * 4], new Vector3[turned]);
        turned = 0;
        for (int k = 0; k < rest.Length; k++)
        {
            var f = faces[its[k]];
            bool round = IsRound(f);
            rest[k] = new Rest { tint = f.tint, wa = f.wa, wb = f.wb, wc = f.wc, wd = f.wd, room = f.room, stuff = f.stuff, seen = f.seen, bits = (byte)((f.solid ? Solid : 0) | (f.indoors ? Indoors : 0) | (f.triangle ? Triangle : 0) | (round ? Round : 0)) };
            (at[corners++], at[corners++], at[corners++], at[corners++]) = (f.a, f.b, f.c, f.d);
            ways[turned++] = f.normal;
            if (round) (ways[turned++], ways[turned++], ways[turned++], ways[turned++]) = (f.na, f.nb, f.nc, f.nd);
        }
    }

    static bool Same(Vector3 a, Vector3 b) => a.x == b.x && a.y == b.y && a.z == b.z;

    static bool IsRound(in CastleFace f) => !(Same(f.na, f.normal) && Same(f.nb, f.normal) && Same(f.nc, f.normal) && Same(f.nd, f.normal));

    public IEnumerable<CastleFace> All()
    {
        int corner = 0, way = 0;
        foreach (var r in rest)
        {
            var f = new CastleFace { tint = r.tint, wa = r.wa, wb = r.wb, wc = r.wc, wd = r.wd, room = r.room, stuff = r.stuff, seen = r.seen, solid = (r.bits & Solid) != 0, indoors = (r.bits & Indoors) != 0, triangle = (r.bits & Triangle) != 0 };
            (f.a, f.b, f.c, f.d) = (at[corner++], at[corner++], at[corner++], at[corner++]);
            f.normal = f.na = f.nb = f.nc = f.nd = ways[way++];
            if ((r.bits & Round) != 0) (f.na, f.nb, f.nc, f.nd) = (ways[way++], ways[way++], ways[way++], ways[way++]);
            yield return f;
        }
    }
}
