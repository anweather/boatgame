using UnityEngine;

// What the crowd's shader does to one point, in C#, so it can be tested and pictured without Unity: the point moved for sitting, put through its two bones at two rows mixed, then mixed with the act before; the head turned to whoever is looked at about the neck; a bare head's hat shrunk to nothing. Its colour is a square of the person's own row of a small picture (PeopleRows.Squares).
public struct CrowdOne
{
    public CrowdBake.Rows now, was;
    public float share, seatUp, headTurn;
    public bool hat;
}

public static class CrowdDrawn
{
    static void Laid(CrowdMesh m, CrowdBake b, int row, int v, float headTurn, out Vector3 at, out Vector3 normal)
    {
        at = normal = Vector3.zero;
        for (int k = 0; k < 2; k++)
        {
            int bone = k == 0 ? m.first[v] : m.second[v];
            float w = k == 0 ? m.share[v] : 1f - m.share[v];
            if (w <= 0f) continue;
            var (turn, place, seated) = b.Bone(row, bone);
            Vector3 p = turn * (m.points[v] + m.seated[v] * seated) + place, n = turn * m.normals[v];
            if (bone is PersonBones.Head or PersonBones.Neck && headTurn != 0f)
            {
                var (nt, np, _) = b.Bone(row, PersonBones.Neck);
                var about = nt * b.frame.joints[PersonBones.Neck] + np;
                var by = PersonTurns.About(Vector3.up, bone == PersonBones.Head ? headTurn : headTurn * 0.4f);
                p = about + by * (p - about);
                n = by * n;
            }
            at += p * w;
            normal += n * w;
        }
    }

    static void Mixed(CrowdMesh m, CrowdBake b, CrowdBake.Rows r, int v, float headTurn, out Vector3 at, out Vector3 normal)
    {
        Laid(m, b, r.from, v, headTurn, out var p0, out var n0);
        Laid(m, b, r.to, v, headTurn, out var p1, out var n1);
        at = Vector3.Lerp(p0, p1, r.share);
        normal = Vector3.Lerp(n0, n1, r.share);
    }

    public static void Point(CrowdMesh m, CrowdBake b, CrowdOne one, int v, out Vector3 at, out Vector3 normal)
    {
        if (!one.hat && m.parts[v] is PersonPiece.Hat or PersonPiece.Band)
        {
            at = Vector3.zero;
            normal = Vector3.up;
            return;
        }
        Mixed(m, b, one.now, v, one.headTurn, out at, out normal);
        if (one.share < 1f)
        {
            Mixed(m, b, one.was, v, one.headTurn, out var p, out var n);
            at = Vector3.Lerp(p, at, one.share);
            normal = Vector3.Lerp(n, normal, one.share);
        }
        at.y += one.seatUp;
        normal = normal.normalized;
    }

    public static CrowdOne Of(CrowdBake b, LiveNow n, Vector3 eyes, bool hat)
    {
        var one = new CrowdOne { now = b.At(n.act, n.actTime), share = n.was == null ? 1f : PersonTurns.Soft(n.share), hat = hat, seatUp = n.act.Seated ? n.seat - PersonActing.SeatHigh : 0f };
        one.was = n.was == null ? one.now : b.At(n.was, n.wasTime);
        if (n.looks is { } to)
        {
            var d = Quaternion.Inverse(n.Turned) * (to - (n.Tipped ? n.at + n.tipped * eyes : eyes));
            one.headTurn = Mathf.Clamp(Mathf.Atan2(d.x, d.z), -PersonLife.MostWay, PersonLife.MostWay) * PersonLife.HeadShare;
        }
        return one;
    }
}
