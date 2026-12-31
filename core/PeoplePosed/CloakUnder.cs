// What of a figure still shows under its cloak (#578), worked out once when a city's people are packed: at some of the acts one is seen at, a line goes from the middle of the body out through each face; a face the cloth lies over at all of them, or that would stick out through the cloth, is not drawn on whoever has a cloak on; down the middle in front, where a cloak stands open, only what sticks out goes. With the hood up most of the hair and the back of the head go too. Forearms and hands stay, since they come out of a cloak in front.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class CloakUnder
{
    const float Seldom = 0.12f, Pokes = 0.2f, OpenWide = 0.1f, OpenPokes = 0.25f, FaceBack = -0.015f, HairBack = 0.05f;

    static readonly (string act, float at)[] seen = { ("walking", 0.1f), ("walking", 0.4f), ("walking", 0.7f), ("listening, standing", 0.2f), ("talking, standing", 0.3f), ("hands on the hips, standing", 0.5f), ("carrying a basket", 0.3f), ("in town: Hand, Pail", 0.2f), ("sweeping", 0.2f), ("sweeping", 0.7f), ("in town: BeforeStanding, TownBasket", 0.3f), ("in town: Standing, Staff", 0.3f) };

    public static bool[] Hidden(CityWardrobe.Build b, PersonMoves moves, PersonShape s)
    {
        var bake = new CloakBake(b, moves);
        var acting = new PersonActing(moves);
        var pose = new PersonPose(b.frame);
        var sheet = CloakLaid.Faces(1);
        var on = Enumerable.Range(0, s.points.Length).Select(i => Enumerable.Range(i * 4, 4).OrderByDescending(k => s.weights[k]).Select(k => (int)s.bones[k]).First()).ToArray();
        bool May(int f) => s.parts[f] is not (PersonPiece.Hat or PersonPiece.Band) && Enumerable.Range(f * 3, 3).All(c => on[s.corners[c]] is PersonBones.Hips or 2 or 6 or 3 or 7 or >= PersonBones.Spine and <= 15 or 18);
        var may = Enumerable.Range(0, s.Triangles).Where(May).ToArray();
        int[] through = new int[s.Triangles], shows = new int[s.Triangles];
        foreach (var (name, at) in seen)
        {
            var act = PersonActs.Of(name);
            bake.Add(act);
            var clip = bake.At(act, at * acting.SecondsOf(act));
            float t = at * acting.SecondsOf(act);
            acting.Lay(pose, act, t);
            var laid = s.Laid(pose, s.points);
            var cloth = Enumerable.Range(0, CloakLaid.Points).Select(i => (Vector3)bake.Point(clip.from, i)).ToArray();
            Vector3 high = pose.at[PersonBones.UpperChest], low = pose.at[PersonBones.Hips];
            foreach (int f in may)
            {
                var p = (laid[s.corners[f * 3]] + laid[s.corners[f * 3 + 1]] + laid[s.corners[f * 3 + 2]]) / 3f;
                var axis = Vector3.Lerp(high, low, Mathf.Clamp01((high.y - p.y) / Mathf.Max(0.05f, high.y - low.y)));
                Vector3 from = new(axis.x, p.y, axis.z);
                float cloak = Meets(sheet, cloth, from, p - from);
                if (cloak < 1.02f) through[f]++;
                else if (float.IsPositiveInfinity(cloak)) shows[f]++;
            }
        }
        var hidden = new bool[s.Triangles];
        bool InTheOpening(int f)
        {
            var p = (s.points[s.corners[f * 3]] + s.points[s.corners[f * 3 + 1]] + s.points[s.corners[f * 3 + 2]]) / 3f;
            return Mathf.Abs(p.x) < OpenWide * b.frame.share && p.z > b.frame.joints[PersonBones.Neck].z && p.y > b.frame.joints[PersonBones.Hips].y;
        }
        foreach (int f in may) hidden[f] = InTheOpening(f) ? through[f] >= OpenPokes * seen.Length : shows[f] <= Seldom * seen.Length || through[f] >= Pokes * seen.Length || through[f] >= shows[f];
        return hidden;
    }

    static float Meets(int[] faces, Vector3[] at, Vector3 from, Vector3 ray)
    {
        float least = float.PositiveInfinity;
        for (int f = 0; f < faces.Length; f += 3)
        {
            Vector3 a = at[faces[f]], u = at[faces[f + 1]] - a, v = at[faces[f + 2]] - a, p = Vector3.Cross(ray, v);
            float det = Vector3.Dot(u, p);
            if (Mathf.Abs(det) < 1e-10f) continue;
            var s = from - a;
            float x = Vector3.Dot(s, p) / det;
            if (x < 0f || x > 1f) continue;
            var q = Vector3.Cross(s, u);
            float y = Vector3.Dot(ray, q) / det, t = Vector3.Dot(v, q) / det;
            if (y >= 0f && x + y <= 1f && t > 0f && t < least) least = t;
        }
        return least;
    }

    public static bool[] Hooded(CityWardrobe.Build b, PersonShape s, bool[] hidden)
    {
        float k = b.frame.share, middle = b.frame.joints[PersonBones.Head].z;
        return Enumerable.Range(0, s.Triangles).Select(f =>
        {
            if (hidden[f] || s.parts[f] is PersonPiece.Hat or PersonPiece.Band) return true;
            float z = (s.points[s.corners[f * 3]].z + s.points[s.corners[f * 3 + 1]].z + s.points[s.corners[f * 3 + 2]].z) / 3f;
            return s.parts[f] == PersonPiece.Hair ? z < middle + HairBack * k : s.bones[s.corners[f * 3] * 4] == PersonBones.Head && z < middle + FaceBack * k;
        }).ToArray();
    }

    public static byte[] Bits(IEnumerable<bool> all)
    {
        var a = all.ToArray();
        var bits = new byte[(a.Length + 7) / 8];
        for (int i = 0; i < a.Length; i++)
            if (a[i]) bits[i / 8] |= (byte)(1 << i % 8);
        return bits;
    }
}
