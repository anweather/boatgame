// What the crowd's shader makes of the crowd's one mesh (#607; CrowdPerson.hlsl, CrowdTogether), said again in C# so that it can be tested and pictured without Unity: only what the card is handed is read, the corners, the triangles of a set, everybody's rows, the pages of the acts and of the cloaks' folds and the picture of colours; each corner given its place in the world, its way out and its colour.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class CrowdRead
{
    readonly CrowdTogether crowd;
    readonly CrowdBake[] pages;
    readonly Color32[] colours;
    readonly int wide, high;
    readonly CloakBake[] drapes;
    public Vector3 wind;
    public float clock;

    public CrowdRead(CrowdTogether crowd, CrowdBake[] pages, Color32[] colours, int wide, CloakBake[] drapes = null) => (this.crowd, this.pages, this.colours, this.wide, high, this.drapes) = (crowd, pages, colours, wide, colours.Length / wide, drapes);

    static Vector3 Turned(Vector4 q, Vector3 v)
    {
        Vector3 u = q;
        return v + 2f * Vector3.Cross(u, Vector3.Cross(u, v) + q.w * v);
    }

    static Vector3 About(Vector3 v, float angle)
    {
        float s = Mathf.Sin(angle), c = Mathf.Cos(angle);
        return new Vector3(v.x * c + v.z * s, v.y, v.z * c - v.x * s);
    }

    static Vector4 Load(CrowdBake page, int across, int row)
    {
        int at = (row * page.Width + across) * 4;
        return new Vector4(CrowdBake.Whole(page.halves[at]), CrowdBake.Whole(page.halves[at + 1]), CrowdBake.Whole(page.halves[at + 2]), CrowdBake.Whole(page.halves[at + 3]));
    }

    (Vector3 at, Vector3 way) Bone(int row, int bone, in CrowdCorner a, float headTurn, Vector4 neck)
    {
        var page = pages[(int)(neck.w + 0.5f)];
        Vector4 turn = Load(page, bone * 2, row), place = Load(page, bone * 2 + 1, row);
        Vector3 at = Turned(turn, a.at + (Vector3)a.seated * place.w) + (Vector3)place, way = Turned(turn, a.way);
        if (bone < PersonBones.Neck || headTurn == 0f) return (at, way);
        var about = Turned(Load(page, PersonBones.Neck * 2, row), neck) + (Vector3)Load(page, PersonBones.Neck * 2 + 1, row);
        float by = bone == PersonBones.Head ? headTurn : headTurn * 0.4f;
        return (about + About(at - about, by), About(way, by));
    }

    (Vector3 at, Vector3 way) Mixed(Vector4 rows, in CrowdCorner a, float headTurn, Vector4 neck)
    {
        var o = new (Vector3 at, Vector3 way)[2];
        for (int k = 0; k < 2; k++)
        {
            int row = (int)((k == 0 ? rows.x : rows.y) + 0.5f);
            var (p0, n0) = Bone(row, (int)(a.bones.x + 0.5f), a, headTurn, neck);
            var (p1, n1) = Bone(row, (int)(a.bones.y + 0.5f), a, headTurn, neck);
            o[k] = (Vector3.Lerp(p1, p0, a.bones.z), Vector3.Lerp(n1, n0, a.bones.z));
        }
        return (Vector3.Lerp(o[0].at, o[1].at, rows.z), Vector3.Lerp(o[0].way, o[1].way, rows.z));
    }

    static Vector4 Mix(Vector4 a, Vector4 b, float u) => a + (b - a) * u;

    Vector3 Cloth(float corner, CloakBake b, Vector4 now, Vector4 was, float headTurn, Vector4 neck, Vector3 wind, float strong)
    {
        int at = (int)(corner + 0.5f);
        Vector4 Of(float row)
        {
            int k = ((int)(row + 0.5f) * b.Width + at) * 4;
            return new Vector4(CrowdBake.Whole(b.flat[k]), CrowdBake.Whole(b.flat[k + 1]), CrowdBake.Whole(b.flat[k + 2]), CrowdBake.Whole(b.flat[k + 3]));
        }
        Vector4 Rows(Vector4 r) => Mix(Of(r.x), Of(r.y), r.z);
        var p = Rows(now);
        if (now.w < 1f) p = Mix(Rows(was), p, now.w);
        Vector3 place = p;
        if (p.w < 0f) return (Vector3)neck + About(place - (Vector3)neck, headTurn * -p.w);
        if (strong <= 0f) return place;
        Vector3 way = wind / strong, outward = new Vector3(place.x, 0f, place.z) / Mathf.Max(1e-4f, new Vector2(place.x, place.z).magnitude);
        float lee = Mathf.Clamp01(0.35f + 0.65f * Vector3.Dot(outward, way)), ripple = Mathf.Sin(neck.w * (4f + 3f * strong) - place.y * 6f + place.x * 5f + place.z * 4f), hang = p.w * strong;
        place += way * (hang * lee * CloakDrawn.Takes) + (way * 0.6f + outward * 0.4f) * (ripple * hang * CloakDrawn.Flutters);
        place.y += hang * lee * CloakDrawn.Takes * 0.3f * strong;
        return place;
    }

    (Vector3 at, Vector3 way, Color32 colour) Stood(CrowdCorner a, CrowdFaceCorner[] faces, int v)
    {
        int row = (int)(a.bones.w + 0.5f) * CrowdRow.Texels;
        Vector4 R(int k) => crowd.rows[row + k];
        Vector4 place = R(0), turn = R(1), now = R(2), was = R(3), who = R(4), neck = R(5), face = R(6);
        var colour = colours[(int)(who.x * high) * wide + (int)(a.square.x * wide)];
        (Vector3, Vector3, Color32) Placed(Vector3 at, Vector3 way) => ((Vector3)place + Turned(turn, at * place.w), Turned(turn, way), colour);
        if (a.square.y > 0.5f && who.z < 0.5f) return Placed(Vector3.zero, Vector3.up);
        if (drapes != null)
        {
            float strong = wind.magnitude;
            var by = Turned(new Vector4(-turn.x, -turn.y, -turn.z, turn.w), wind);
            face.w += clock;
            var b = drapes[(int)(neck.w + 0.5f)];
            Vector3 own = Cloth(a.bones.x, b, now, was, who.y, face, by, strong), next = Cloth(a.bones.y, b, now, was, who.y, face, by, strong), last = Cloth(a.bones.z, b, now, was, who.y, face, by, strong);
            return Placed(own + Vector3.up * was.w, Vector3.Cross(next - own, last - own).normalized);
        }
        if (faces != null) a.at += (Vector3)faces[v].lids * face.x + (Vector3)faces[v].opens * face.y + (Vector3)faces[v].rounds * face.z;
        var (at, way) = Mixed(now, a, who.y, neck);
        if (now.w < 1f)
        {
            var (p, n) = Mixed(was, a, who.y, neck);
            (at, way) = (Vector3.Lerp(p, at, now.w), Vector3.Lerp(n, way, now.w));
        }
        at.y += was.w;
        return Placed(at, way.normalized);
    }

    public (CrowdCorner[] corners, CrowdFaceCorner[] faces) Handed(bool faces)
    {
        var corners = new CrowdCorner[crowd.Corners];
        var face = faces ? new CrowdFaceCorner[crowd.Corners] : null;
        for (int slot = 0; slot < crowd.Slots; slot++)
        {
            var (start, count) = crowd.Laid(slot);
            var some = new CrowdCorner[count];
            crowd.Corner(slot, some);
            Array.Copy(some, 0, corners, start, count);
            if (!faces) continue;
            var own = new CrowdFaceCorner[count];
            crowd.Face(slot, own);
            Array.Copy(own, 0, face, start, count);
        }
        return (corners, face);
    }

    public Dictionary<int, (Vector3 at, Vector3 way, Color32 colour)> Corners(CrowdSet set, bool faces = false)
    {
        var (corners, face) = Handed(faces);
        var (from, many) = crowd.Drawn(set);
        var known = new Dictionary<int, (Vector3, Vector3, Color32)>();
        for (int i = from; i < from + many; i++)
            if (!known.ContainsKey(crowd.triangles[i])) known[crowd.triangles[i]] = Stood(corners[crowd.triangles[i]], face, crowd.triangles[i]);
        return known;
    }

    public List<(Vector3 at, Vector3 way, Color32 colour)> Of(CrowdSet set, bool faces = false)
    {
        var known = Corners(set, faces);
        var (from, many) = crowd.Drawn(set);
        return Enumerable.Range(from, many).Select(i => known[crowd.triangles[i]]).ToList();
    }

    public static IEnumerable<(Vector3 at, Vector3 way, Color32 colour)> Of(HeldTogether things) => things.corners.Take(things.Count).Select(c => (c.at + things.Middle, c.way, PersonThings.Colours[(int)(c.square.x * PersonThings.Colours.Length)]));
}
