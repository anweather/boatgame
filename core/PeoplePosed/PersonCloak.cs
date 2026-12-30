// The rain cloak of one build of the great cities' people (#566), made from the figure itself: short and open in front, laid round the body as it stands at ease with its arms down so that nothing comes through it, hung from the shoulders and lifted a little by the arms; and a hood round the head, a piece of its own (PersonPiece.Hat) that is up in the rain and gone where a hat stays on. Few faces, since a street of them is seen at once.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PersonCloak
{
    const int Round = 10, HoodRound = 8;
    const float Gap = 0.03f, HoodGap = 0.026f, Bulges = 1.09f, Easy = 0.86f, Hem = 0.93f, NeckRound = 0.085f, OpenTop = 0.12f, OpenHem = 0.8f, ArmsLift = 0.55f, FaceHalf = 0.95f;
    static readonly float[] downs = { 0f, 0.14f, 0.36f, 0.66f, 0.93f, 1f };

    static readonly (string act, float at)[] moved = { ("walking", 0f), ("walking", 0.25f), ("walking", 0.5f), ("walking", 0.75f), ("talking, standing", 0.3f), ("talking, standing", 0.7f), ("hands on the hips, standing", 0f), ("carrying a basket", 0.3f), ("nodding, standing", 0.5f), ("sweeping", 0.2f), ("sweeping", 0.7f) };

    public static PersonShape Of(PersonShape body, PersonFrame frame, PersonMoves moves)
    {
        var pose = new PersonPose(frame);
        new PersonActing(moves).Lay(pose, PersonActs.Of("listening, standing"), 0f);
        var laid = body.Laid(pose, body.points);
        var also = moved.Select(m =>
        {
            var other = new PersonPose(frame);
            var acting = new PersonActing(moves);
            acting.Lay(other, PersonActs.Of(m.act), acting.SecondsOf(PersonActs.Of(m.act)) * m.at);
            Quaternion back = pose.whole[PersonBones.UpperChest] * Quaternion.Inverse(other.whole[PersonBones.UpperChest]);
            return body.Laid(other, body.points).Select(p => pose.at[PersonBones.UpperChest] + back * (p - other.at[PersonBones.UpperChest])).ToArray();
        }).ToArray();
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
            corners.AddRange(new[] { a, b, c, a, c, d });
            planes.AddRange(new[] { plane, plane });
            plane++;
            parts.AddRange(new[] { part, part });
        }
        Vector3 neck = pose.at[PersonBones.Neck], hip = pose.at[PersonBones.Hips];
        float top = neck.y + 0.035f * frame.share, low = hip.y * Hem;
        var middle = new Vector3(neck.x, 0f, (neck.z + hip.z) * 0.5f);
        var cloth = Enumerable.Range(0, laid.Length).Where(i => !hats[i] && on[i] != PersonBones.Head && on[i] != PersonBones.Neck).ToArray();
        var upper = cloth.Where(i => on[i] is not (PersonBones.Hips or >= 2 and <= 9) && !Below(on[i])).ToArray();
        var under = cloth.Where(i => on[i] is not (17 or 20)).Select(i => laid[i]).ToArray();
        var moving = also.SelectMany(a => upper.Select(i => a[i])).ToArray();
        static bool Below(int bone) => bone is 16 or 17 or 19 or 20 or >= PersonBones.FirstFinger;
        var wide = new float[downs.Length, Round + 1];
        for (int j = 0; j < downs.Length; j++)
            for (int i = 0; i <= Round; i++)
            {
                float y = Mathf.Lerp(top, low, downs[j]), a = Way(i, downs[j]);
                float least = j == 0 ? NeckRound * frame.share : wide[j - 1, i] * 0.98f;
                for (int p = 0; j > 0 && p < under.Length + moving.Length; p++)
                {
                    var q = p < under.Length ? under[p] : moving[p - under.Length];
                    if (Mathf.Abs(q.y - y) > 0.075f * frame.share) continue;
                    Vector2 d = new(q.x - middle.x, q.z - middle.z);
                    float off = Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg));
                    if (off < 24f) least = Mathf.Max(least, d.magnitude * Mathf.Cos(off * Mathf.Deg2Rad) * (p < under.Length ? 1f : Easy) + Gap);
                }
                wide[j, i] = least;
            }
        for (int j = 1; j < downs.Length; j++)
            for (int i = 0; i <= Round; i++) wide[j, i] = Mathf.Max(wide[j, i], ((i > 0 ? wide[j, i - 1] : wide[j, i]) + (i < Round ? wide[j, i + 1] : wide[j, i])) * 0.5f * 0.96f);
        for (int j = 0; j < downs.Length; j++)
            for (int i = 0; i <= Round; i++)
            {
                float a = Way(i, downs[j]), side = Mathf.Sin(a);
                var at = middle + new Vector3(side * wide[j, i], Mathf.Lerp(top, low, downs[j]), Mathf.Cos(a) * wide[j, i]);
                Point(at, PersonBones.UpperChest, PersonBones.UpperArm(side < 0f ? 0 : 1), j == 0 ? 0f : ArmsLift * Mathf.Pow(Mathf.Abs(side), 3f) * Mathf.Min(1f, downs[j] * 3f));
            }
        for (int j = 0; j + 1 < downs.Length; j++)
            for (int i = 0; i < Round; i++)
            {
                int a = j * (Round + 1) + i;
                Face(a, a + 1, a + Round + 2, a + Round + 1, j == downs.Length - 2 ? PersonPiece.Band : PersonPiece.Rest);
            }
        for (int k = 0; k < parts.Count; k++)
            if (parts[k] == PersonPiece.Band) parts[k] = PersonPiece.Lower;
        Hood();
        var c = parts.Select(p => p == PersonPiece.Lower ? new Color32(60, 60, 60, 255) : new Color32(90, 90, 90, 255)).ToArray();
        return new PersonShape(body.name + " cloak", points.ToArray(), bones.ToArray(), weights.ToArray(), corners.ToArray(), planes.ToArray(), c, parts.ToArray(), new Vector3[points.Count]);

        void Hood()
        {
            var head = Enumerable.Range(0, laid.Length).Where(i => !hats[i] && on[i] == PersonBones.Head).Select(i => laid[i]).ToArray();
            float crown = head.Max(p => p.y), chin = pose.at[PersonBones.Head].y;
            var core = new Vector3((head.Max(p => p.x) + head.Min(p => p.x)) * 0.5f, Mathf.Lerp(chin, crown, 0.55f), (head.Max(p => p.z) + head.Min(p => p.z)) * 0.5f);
            var ups = new[] { -1.05f, -0.5f, 0.1f, 0.62f, 1.08f };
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
                return most * Bulges + HoodGap;
            }
            foreach (float up in ups)
                for (int i = 0; i <= HoodRound; i++)
                {
                    float half = Mathf.Lerp(FaceHalf, 0.35f, Mathf.Clamp01((up - 0.3f) / 0.8f)), a = Mathf.Lerp(half, 2f * Mathf.PI - half, (float)i / HoodRound);
                    var way = new Vector3(Mathf.Sin(a) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Cos(a) * Mathf.Cos(up));
                    var at = core + way * Reach(way);
                    if (up < -0.9f) at = Vector3.Lerp(at, new Vector3(neck.x + Mathf.Sin(a) * NeckRound * 1.25f * frame.share, top + 0.01f, middle.z + Mathf.Cos(a) * NeckRound * 1.25f * frame.share), 0.8f);
                    if (i is 0 or HoodRound && up > -0.2f) at += new Vector3(0f, 0.004f, 0.02f);
                    Point(at, up < -0.9f ? PersonBones.UpperChest : PersonBones.Head, PersonBones.Head, up < -0.9f ? 0.3f : 0f);
                }
            Point(core + Vector3.up * Reach(Vector3.up), PersonBones.Head, PersonBones.Head, 0f);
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
                corners.AddRange(new[] { a, peak, b });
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

    static float Way(int i, float down) => Mathf.Lerp(Mathf.Lerp(OpenTop, OpenHem, down), 2f * Mathf.PI - Mathf.Lerp(OpenTop, OpenHem, down), (float)i / Round);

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
