// The rain cloak of one build of the great cities' people as it hangs from somebody standing at ease (#566, #578): the cloth as the game's own sum lays it round this very figure (CloakLaid), each point on the bones it goes with, for the figure of whoever is farther off (Over); and a hood round the head, a piece of its own (PersonPiece.Hat) that comes to a soft point behind, up in the rain and gone where a hat stays on.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PersonCloak
{
    const int HoodRound = 10;
    const float HoodGap = 0.02f, Bulges = 1.05f, NeckRound = 0.09f, ArmsLift = 0.55f, FaceHalf = 0.92f, Peak = 0.045f, HoodMost = 0.165f;

    public static PersonShape Of(PersonShape body, PersonFrame frame, PersonMoves moves)
    {
        var pose = new PersonPose(frame);
        var acting = new PersonActing(moves);
        Vector3[] cloth = null;
        new CloakLaid(frame, body).Lay(pose, acting, PersonActs.Of("listening, standing"), 1f, 2, true, PersonActing.SeatHigh, (_, at) => cloth = (Vector3[])at.Clone());
        acting.Lay(pose, PersonActs.Of("listening, standing"), 0f);
        var laid = body.Laid(pose, body.points);
        var on = body.points.Select((_, i) => Enumerable.Range(i * 4, 4).OrderByDescending(k => body.weights[k]).Select(k => (int)body.bones[k]).First()).ToArray();
        var hats = new bool[laid.Length];
        for (int f = 0; f < body.Triangles; f++)
            if (body.parts[f] is PersonPiece.Hat or PersonPiece.Band)
                for (int k = 0; k < 3; k++) hats[body.corners[f * 3 + k]] = true;
        var points = new List<Vector3>();
        var bones = new List<byte>();
        var weights = new List<byte>();
        var corners = new List<int>();
        var planes = new List<int>();
        var parts = new List<PersonPiece>();
        void Point(Vector3 at, int bone, int other, float share)
        {
            points.Add(Back(pose, at, bone, other, share));
            byte b = (byte)Mathf.RoundToInt(share * 255f);
            bones.AddRange(new byte[] { (byte)bone, (byte)other, 0, 0 });
            weights.AddRange(new byte[] { (byte)(255 - b), b, 0, 0 });
        }
        int plane = 0;
        void Face(int a, int b, int c, int d, PersonPiece part)
        {
            corners.AddRange(new[] { a, c, b, a, d, c });
            planes.AddRange(new[] { plane, plane + 1 });
            plane += 2;
            parts.AddRange(new[] { part, part });
        }
        Vector3 neck = pose.at[PersonBones.Neck], hip = pose.at[PersonBones.Hips];
        float top = neck.y + 0.035f * frame.share;
        for (int n = 0; n < cloth.Length; n++)
        {
            int side = cloth[n].x < neck.x ? 0 : 1;
            float aside = Mathf.Clamp01(Mathf.Abs(cloth[n].x - neck.x) / (0.2f * frame.share)), under = Mathf.Clamp01((neck.y - 0.1f - cloth[n].y) / 0.3f);
            if (cloth[n].y < hip.y) Point(cloth[n], PersonBones.Hips, PersonBones.Thigh(side), 0.7f * Mathf.Clamp01((hip.y - cloth[n].y) / 0.35f) * aside);
            else Point(cloth[n], PersonBones.UpperChest, PersonBones.UpperArm(side), ArmsLift * Mathf.Pow(aside, 2f) * under);
        }
        var sheet = CloakLaid.Faces(1);
        for (int f = 0; f < sheet.Length; f += 3)
        {
            corners.AddRange(sheet.Skip(f).Take(3));
            planes.Add(plane++);
            parts.Add(Mathf.Max(sheet[f], Mathf.Max(sheet[f + 1], sheet[f + 2])) / CloakLaid.Columns == CloakLaid.Down - 1 ? PersonPiece.Lower : PersonPiece.Rest);
        }
        Hood();
        var c = parts.Select(p => p == PersonPiece.Lower ? new Color32(60, 60, 60, 255) : new Color32(90, 90, 90, 255)).ToArray();
        return new PersonShape(body.name + " cloak", points.ToArray(), bones.ToArray(), weights.ToArray(), corners.ToArray(), planes.ToArray(), c, parts.ToArray(), new Vector3[points.Count]);

        void Hood()
        {
            var head = Enumerable.Range(0, laid.Length).Where(i => !hats[i] && on[i] == PersonBones.Head).Select(i => laid[i]).ToArray();
            float crown = head.Max(p => p.y), chin = pose.at[PersonBones.Head].y;
            var core = new Vector3((head.Max(p => p.x) + head.Min(p => p.x)) * 0.5f, Mathf.Lerp(chin, crown, 0.55f), (head.Max(p => p.z) + head.Min(p => p.z)) * 0.5f);
            var ups = new[] { -1.3f, -0.95f, -0.35f, 0.25f, 0.78f, 1.18f };
            int first = points.Count;
            float Reach(Vector3 way)
            {
                float most = 0.06f;
                foreach (var p in head)
                {
                    var d = p - core;
                    float near = Vector3.Dot(d.normalized, way);
                    if (near > 0.86f) most = Mathf.Max(most, d.magnitude * near);
                }
                return Mathf.Min(most * Bulges + HoodGap, HoodMost * frame.share * (1f + 0.12f * Mathf.Max(0f, way.y)));
            }
            foreach (float up in ups)
                for (int i = 0; i <= HoodRound; i++)
                {
                    float half = Mathf.Lerp(FaceHalf, 0.35f, Mathf.Clamp01((up - 0.3f) / 0.8f)), a = Mathf.Lerp(half, 2f * Mathf.PI - half, (float)i / HoodRound);
                    var way = new Vector3(Mathf.Sin(a) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Cos(a) * Mathf.Cos(up));
                    var at = core + way * Reach(way);
                    float back = Mathf.Max(0f, -Mathf.Cos(a)), low = Mathf.Clamp01((-0.35f - up) / 0.95f), brow = i is 0 or HoodRound ? 1f : 0f;
                    at += new Vector3(0f, -0.4f * back * Mathf.Max(0f, up), -back) * (Peak * frame.share * Mathf.Clamp01(1f - Mathf.Abs(up - 0.45f)));
                    at = Vector3.Lerp(at, new Vector3(neck.x + Mathf.Sin(a) * NeckRound * (up < -1.2f ? 1.5f : 0.95f) * frame.share, top - (up < -1.2f ? 0.055f : 0.005f) * frame.share, neck.z - 0.012f * frame.share + Mathf.Cos(a) * NeckRound * (up < -1.2f ? 1.35f : 0.9f) * frame.share), up < -0.9f ? up < -1.2f ? 1f : 0.72f : 0.12f * low);
                    at += new Vector3(0f, 0.004f, 0.035f) * (brow * (1f - low));
                    if (i % 2 == 1 && brow == 0f) at += way * (0.012f * frame.share * low);
                    Point(at, PersonBones.Head, PersonBones.UpperChest, up < -1.2f ? 1f : up < -0.9f ? 0.7f : 0f);
                }
            Point(core + Vector3.up * Reach(Vector3.up) + Vector3.back * (Peak * 0.5f * frame.share), PersonBones.Head, PersonBones.Head, 0f);
            int peak = points.Count - 1;
            for (int j = 0; j + 1 < ups.Length; j++)
                for (int i = 0; i < HoodRound; i++)
                {
                    int a = first + j * (HoodRound + 1) + i;
                    Face(a, a + HoodRound + 1, a + HoodRound + 2, a + 1, PersonPiece.Hat);
                }
            for (int i = 0; i <= HoodRound; i++)
            {
                int a = first + (ups.Length - 1) * (HoodRound + 1) + i, b = i == HoodRound ? first + (ups.Length - 1) * (HoodRound + 1) : a + 1;
                corners.AddRange(new[] { a, b, peak });
                planes.Add(plane++);
                parts.Add(PersonPiece.Hat);
            }
        }
    }

    public static PersonShape Over(PersonShape body, PersonShape cloak, bool loaded, CityCloaks stuffs, int build)
    {
        bool broad = !loaded && CityWardrobe.Broad(body);
        bool Kept(int f)
        {
            if (body.parts[f] is PersonPiece.Hat or PersonPiece.Band) return broad;
            var way = Vector3.Cross(body.points[body.corners[f * 3 + 1]] - body.points[body.corners[f * 3]], body.points[body.corners[f * 3 + 2]] - body.points[body.corners[f * 3]]).normalized;
            return way.z > 0.35f || Enumerable.Range(f * 3, 3).Any(k => body.bones[body.corners[k] * 4] is not (>= PersonBones.Chest and <= PersonBones.UpperChest or 13 or 14 or 15 or 18));
        }
        var mine = Enumerable.Range(0, body.Triangles).Where(Kept).ToArray();
        var over = Enumerable.Range(0, cloak.Triangles).Where(f => !broad || cloak.parts[f] != PersonPiece.Hat).ToArray();
        int points = body.points.Length, planes = body.planes.Max() + 1;
        var seated = new Vector3[points + cloak.points.Length];
        body.Moved(seated, PersonShape.Seated, 1f);
        return new PersonShape(body.name, body.points.Concat(cloak.points).ToArray(), body.bones.Concat(cloak.bones).ToArray(), body.weights.Concat(cloak.weights).ToArray(),
            mine.SelectMany(f => Enumerable.Range(f * 3, 3).Select(k => body.corners[k])).Concat(over.SelectMany(f => Enumerable.Range(f * 3, 3).Select(k => cloak.corners[k] + points))).ToArray(),
            mine.Select(f => body.planes[f]).Concat(over.Select(f => cloak.planes[f] + planes)).ToArray(),
            mine.Select(f => body.colours[f]).Concat(over.Select(f => stuffs.Of(build, 0, cloak.parts[f] == PersonPiece.Lower))).ToArray(),
            mine.Select(f => body.parts[f]).Concat(over.Select(f => cloak.parts[f] == PersonPiece.Hat ? PersonPiece.Hat : PersonPiece.Rest)).ToArray(), seated);
    }

    static Vector3 Back(PersonPose pose, Vector3 at, int bone, int other, float share)
    {
        var p = at;
        for (int k = 0; k < 40; k++)
        {
            Vector3 Through(int b) => pose.at[b] + pose.whole[b] * (p - pose.frame.joints[b]);
            var now = Vector3.Lerp(Through(bone), Through(other), share);
            var miss = at - now;
            if (miss.sqrMagnitude < 1e-9f) break;
            p += Quaternion.Slerp(Quaternion.Inverse(pose.whole[bone]), Quaternion.Inverse(pose.whole[other]), share) * miss;
        }
        return p;
    }
}
