using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The people of the walk page: ten builds of the game's own crowd (Scripts/People: CrowdMesh, PersonActing) with what they can be seen doing, as numbers the page lays out by itself. `folkmaker <the clone with the people> <folder>` writes folk.json (the builds, the acts with their rows, whose colours are whose) and folk.bin: for each build its points (near and plain), and for each row the turn of twenty-three bones from their parents and where the hips are. Swimming, climbing and leaping are not among the game's acts and are laid here.
public static class Program
{
    static readonly string[] Builds = { "man", "woman", "fisher", "cook", "weaver", "grower", "old-man", "old-woman", "boy", "girl" };

    static readonly string[] Acts =
    {
        "listening, standing", "walking", "chasing", "arms round the knees, knees up", "hands on the knees, on a seat", "hailing, standing",
        "a cup in the hand, standing", "a cup in the hand, on a seat", "hands on the hips, standing", "eating, standing", "eating, on a seat", "pointing the way, standing", "shading the eyes, standing",
        "drinking, standing", "drinking, on a seat", "chin in hand, on a seat", "elbows on the knees", "whittling, on a seat", "clapping, standing", "clapping, on a seat", "hands on the knees, on the heels",
        "digging, on the heels", "filling a gourd, on the heels", "rubbing the hands, on the heels", "beckoning, standing", "hopping", "cheering, standing", "talking, standing", "talking, on a seat", "talking, on the ground",
        "shrugging, standing", "shrugging, on a seat", "nodding, standing", "nodding, on a seat", "telling them no, standing", "telling them no, on a seat", "hands in the lap, on a seat", "hands in the lap, on the ground",
        "a jar on the head, going", "a jar on the head, standing", "carrying a basket", "sweeping", "hammering", "warming the hands, standing", "eating, on the ground", "drinking, on the ground", "running away",
    };

    static readonly PersonThing[] Things = { PersonThing.Cup, PersonThing.Plate, PersonThing.Knife, PersonThing.Stick, PersonThing.Gourd, PersonThing.Jar, PersonThing.FullBasket, PersonThing.Broom, PersonThing.Mallet };

    const float Grain = 4096f, SeatGrain = 1000f, Cluster = 0.1f;
    const int Bones = CrowdMesh.Bones;

    sealed class Points
    {
        public readonly List<Vector3> at = new(), normal = new(), seated = new();
        public readonly List<int> square = new(), first = new(), second = new(), share = new(), thing = new(), triangles = new();
    }

    static string root;

    static string Shipped(params string[] p) => Path.Combine(new[] { root, "unity", "Assets", "Boat", "People" }.Concat(p).ToArray());

    public static int Main(string[] args)
    {
        root = args[0];
        Directory.CreateDirectory(args[1]);
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(Shipped("Moves"), "*.bytes").OrderBy(f => f, StringComparer.Ordinal)) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        var acting = new PersonActing(moves);
        var frames = PersonFrame.Read(File.ReadAllText(Shipped("bodies.txt")));
        var rows = new PeopleRows(File.ReadAllText(Shipped("people.txt")), File.ReadAllText(Shipped("parts.txt")));
        using var bin = File.Create(Path.Combine(args[1], "folk.bin"));
        using var w = new BinaryWriter(bin);
        var builds = new List<object>();
        List<object> acts = null;
        int count = 0;
        foreach (var name in Builds)
        {
            var shape = new PersonShape(name, File.ReadAllBytes(Shipped("Crowd", name + ".bytes")));
            var frame = frames[name];
            var painted = shape.painted.Select(p => (p.colour, part: (int)p.part)).ToList();
            var near = Near(shape, acting, frame, painted);
            var plain = Plain(near);
            var laid = Laid(acting, frame, out var said);
            acts = said;
            count = laid.Count;
            var model = rows.Model(name);
            int from = (int)bin.Position;
            Write(w, near);
            Write(w, plain);
            for (int c = 0; c < Bones * 3 + 4; c++)
            {
                int was = 0;
                var v = laid.Select(l => (int)l[c]).ToArray();
                var off = v.Select(x => { int d = x - was; was = x; return (ushort)((d << 1) ^ (d >> 31)); }).ToArray();
                foreach (var o in off) w.Write((byte)o);
                foreach (var o in off) w.Write((byte)(o >> 8));
            }
            builds.Add(new
            {
                name, from, corners = near.at.Count, triangles = near.triangles.Count, plainCorners = plain.at.Count, plainTriangles = plain.triangles.Count, height = frame.height, share = frame.share, eye = frame.EyeHeight, child = frame.child,
                joints = Enumerable.Range(0, Bones).Select(b => A(frame.joints[b])).ToArray(), painted = painted.Select(p => new[] { p.colour.r, p.colour.g, p.colour.b, p.part }).ToArray(),
                wears = Worn(model),
            });
            Console.WriteLine($"folk: {name}: {near.triangles.Count / 3} triangles near, {plain.triangles.Count / 3} plain, {laid.Count} rows, {painted.Count} colours");
        }
        var looks = rows.All.Where(r => Builds.Contains(r.model)).Select(r => new { build = Array.IndexOf(Builds, r.model), child = r.Age == PersonAge.Child, wears = Worn(r) }).ToArray();
        File.WriteAllText(Path.Combine(args[1], "folk.json"), JsonSerializer.Serialize(new { bones = Bones, parents = PersonBones.Parents.Take(Bones), rows = count, grain = Grain, seatGrain = SeatGrain, things = Things.Select(t => t.ToString()), builds, acts, looks }));
        return 0;
    }

    static float[] A(Vector3 v) => new[] { MathF.Round(v.x, 4), MathF.Round(v.y, 4), MathF.Round(v.z, 4) };

    static int[][] Worn(PersonRow r)
    {
        int[] C(Color32? c) => c is { } k ? new int[] { k.r, k.g, k.b } : null;
        return new[] { C(r.skin), C(r.hair), C(r.upper), C(r.lower), C(r.iris), C(r.dye), C(r.crew) };
    }

    static Points Near(PersonShape shape, PersonActing acting, PersonFrame frame, List<(Color32 colour, int part)> painted)
    {
        var m = new CrowdMesh(shape);
        var p = new Points();
        var faces = new Dictionary<(int, int, int, int), Vector3>();
        (int, int, int, int) Key(int v) => (Mathf.RoundToInt(m.points[v].x * 2000f), Mathf.RoundToInt(m.points[v].y * 2000f), Mathf.RoundToInt(m.points[v].z * 2000f), (int)m.parts[v]);
        for (int t = 0; t < m.triangles.Length; t += 3)
        {
            Vector3 a = m.points[m.triangles[t]], n = Vector3.Cross(m.points[m.triangles[t + 1]] - a, m.points[m.triangles[t + 2]] - a);
            for (int k = 0; k < 3; k++) faces[Key(m.triangles[t + k])] = (faces.TryGetValue(Key(m.triangles[t + k]), out var was) ? was : Vector3.zero) + n;
        }
        for (int v = 0; v < m.Vertices; v++)
        {
            p.at.Add(m.points[v]);
            var soft = faces[Key(v)].normalized;
            p.normal.Add(Vector3.Dot(soft, m.normals[v]) > 0.35f ? soft : m.normals[v]);
            p.seated.Add(m.seated[v]);
            p.square.Add(m.squares[v]);
            p.first.Add(m.first[v]);
            p.second.Add(m.second[v]);
            p.share.Add(Mathf.RoundToInt(m.share[v] * 255f));
            p.thing.Add(m.parts[v] is PersonPiece.Hat or PersonPiece.Band ? 255 : 0);
        }
        p.triangles.AddRange(m.triangles);
        var pose = new PersonPose(frame);
        for (int i = 0; i < Things.Length; i++)
        {
            var act = Acts.Select(PersonActs.Of).First(a => a.thing == Things[i] || a.other == Things[i]);
            acting.Lay(pose, act, 0f);
            var (at, turn) = PersonThings.At(Things[i], pose, act, act.other == Things[i]);
            int bone = Things[i] switch { PersonThing.Jar => PersonBones.Head, PersonThing.FullBasket => PersonBones.UpperChest, PersonThing.Gourd => PersonBones.UpperChest, PersonThing.Plate => PersonBones.Hand(0), _ => PersonBones.Hand(act.other == Things[i] ? 0 : 1) };
            var back = Quaternion.Inverse(pose.whole[bone]);
            var held = PersonThings.Of(Things[i]);
            for (int v = 0; v < held.points.Count; v++)
            {
                var c = held.colours[v];
                int square = painted.FindIndex(q => q.part == 0 && q.colour.r == c.r && q.colour.g == c.g && q.colour.b == c.b);
                if (square < 0)
                {
                    square = painted.Count;
                    painted.Add((c, 0));
                }
                p.triangles.Add(p.at.Count);
                p.at.Add(back * (at + turn * held.points[v] * frame.share - pose.at[bone]) + frame.joints[bone]);
                p.normal.Add((back * (turn * held.normals[v])).normalized);
                p.seated.Add(Vector3.zero);
                p.square.Add(square);
                p.first.Add(bone);
                p.second.Add(bone);
                p.share.Add(255);
                p.thing.Add(i + 1);
            }
        }
        return p;
    }

    static Points Plain(Points near)
    {
        var p = new Points();
        var at = new Dictionary<(int, int, int, int, int, int), int>();
        var many = new List<int>();
        int Of(int v)
        {
            var key = (Mathf.RoundToInt(near.at[v].x / Cluster), Mathf.RoundToInt(near.at[v].y / Cluster), Mathf.RoundToInt(near.at[v].z / Cluster), near.first[v], near.thing[v], near.square[v]);
            if (!at.TryGetValue(key, out int i))
            {
                at[key] = i = p.at.Count;
                p.at.Add(Vector3.zero);
                p.normal.Add(Vector3.zero);
                p.seated.Add(near.seated[v]);
                p.square.Add(near.square[v]);
                p.first.Add(near.first[v]);
                p.second.Add(near.second[v]);
                p.share.Add(near.share[v]);
                p.thing.Add(near.thing[v]);
                many.Add(0);
            }
            return i;
        }
        var of = Enumerable.Range(0, near.at.Count).Select(Of).ToArray();
        for (int v = 0; v < of.Length; v++)
        {
            p.at[of[v]] += near.at[v];
            p.normal[of[v]] += near.normal[v];
            many[of[v]]++;
        }
        for (int i = 0; i < p.at.Count; i++)
        {
            p.at[i] /= many[i];
            p.normal[i] = p.normal[i].magnitude > 1e-4f ? p.normal[i].normalized : Vector3.up;
        }
        var seen = new HashSet<(int, int, int)>();
        for (int t = 0; t < near.triangles.Count; t += 3)
        {
            int a = of[near.triangles[t]], b = of[near.triangles[t + 1]], c = of[near.triangles[t + 2]];
            if (a == b || b == c || c == a) continue;
            var key = a < b && a < c ? (a, b, c) : b < c && b < a ? (b, c, a) : (c, a, b);
            if (!seen.Add(key)) continue;
            p.triangles.Add(a);
            p.triangles.Add(b);
            p.triangles.Add(c);
        }
        return p;
    }

    static void Write(BinaryWriter w, Points p)
    {
        void Shorts(IEnumerable<int> all)
        {
            var v = all.Select(x => (short)x).ToArray();
            foreach (var x in v) w.Write((byte)x);
            foreach (var x in v) w.Write((byte)(x >> 8));
        }
        for (int c = 0; c < 3; c++) Shorts(p.at.Select(v => Mathf.RoundToInt(v[c] * Grain)));
        for (int c = 0; c < 3; c++) foreach (var v in p.normal) w.Write((sbyte)Mathf.RoundToInt(v[c] * 127f));
        for (int c = 0; c < 3; c++) foreach (var v in p.seated) w.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(v[c] * SeatGrain), -127, 127));
        foreach (var l in new[] { p.first, p.second, p.share, p.thing }) foreach (int v in l) w.Write((byte)v);
        Shorts(p.square);
        int was = 0;
        Shorts(p.triangles.Select(t => { int d = t - was; was = t; return (d << 1) ^ (d >> 31); }));
    }

    static List<short[]> Laid(PersonActing acting, PersonFrame frame, out List<object> said)
    {
        var laid = new List<short[]>();
        said = new List<object>();
        var pose = new PersonPose(frame);
        void Row()
        {
            var v = new short[Bones * 3 + 4];
            for (int b = 0; b < Bones; b++)
            {
                var q = PersonTurns.Whole(pose.turned[b]);
                float sign = q.w < 0f ? -1f : 1f;
                for (int c = 0; c < 3; c++) v[b * 3 + c] = (short)Mathf.RoundToInt((c == 0 ? q.x : c == 1 ? q.y : q.z) * sign * 4095f);
            }
            for (int c = 0; c < 3; c++) v[Bones * 3 + c] = (short)Mathf.RoundToInt(pose.hips[c] * Grain);
            v[Bones * 3 + 3] = (short)Mathf.RoundToInt(PersonShape.SeatedShare(pose) * 255f);
            laid.Add(v);
        }
        foreach (var name in Acts)
        {
            var a = PersonActs.Of(name);
            float seconds = a.once ? acting.SecondsOf(a) + PersonActing.Eases : acting.SecondsOf(a), rate = a.posture == Posture.Go || seconds < 1.5f ? 20f : a.move == null && !a.atWork || name.StartsWith("listening") ? 4f : 9f;
            int n = Mathf.Max(2, Mathf.RoundToInt(seconds * rate) + (a.once ? 1 : 0)), row = laid.Count;
            for (int f = 0; f < n; f++)
            {
                acting.Lay(pose, a, a.once ? f * seconds / (n - 1) : f * seconds / n);
                Row();
            }
            said.Add(new { name, row, rows = n, loops = !a.once, seconds, seated = a.Seated, speaks = a.speaks, thing = 1 + Array.IndexOf(Things, a.thing), other = 1 + Array.IndexOf(Things, a.other), posture = a.posture.ToString() });
        }
        foreach (var (name, seconds, n) in new[] { ("swimming", 1.8f, 18), ("treading water", 2.4f, 18), ("climbing", 1.1f, 16), ("leaping", 1f, 2), ("standing easy", 5f, 10) })
        {
            int row = laid.Count;
            for (int f = 0; f < n; f++)
            {
                Own(acting, pose, name, f / (float)n);
                Row();
            }
            said.Add(new { name, row, rows = n, loops = true, seconds, seated = false, speaks = false, thing = 0, other = 0, posture = "Own" });
        }
        return laid;
    }

    static void Own(PersonActing acting, PersonPose p, string name, float u)
    {
        acting.Lay(p, PersonActs.Of("listening, standing"), 0f);
        float k = p.frame.share, w = 2f * Mathf.PI * u;
        Quaternion Pitch(float a) => Quaternion.Euler(a, 0f, 0f);
        if (name == "swimming")
        {
            p.turned[PersonBones.Hips] = Pitch(68f) * p.turned[PersonBones.Hips];
            p.turned[PersonBones.Head] = Pitch(-38f) * p.turned[PersonBones.Head];
            p.turned[PersonBones.Neck] = Pitch(-22f) * p.turned[PersonBones.Neck];
            p.Solve();
            float reach = 0.5f - 0.5f * Mathf.Cos(w), wide = Mathf.Max(0f, Mathf.Sin(w)), kick = Mathf.Max(0f, -Mathf.Sin(w));
            for (int s = 0; s < 2; s++)
            {
                float x = s == 0 ? -1f : 1f;
                var shoulder = p.at[PersonBones.UpperArm(s)];
                p.Arm(s, shoulder + new Vector3(x * (0.06f + 0.42f * wide), -0.12f - 0.1f * wide, 0.18f + 0.36f * reach) * k, new Vector3(x, -0.5f, -0.2f));
                var hip = p.at[PersonBones.Thigh(s)];
                p.Leg(s, hip + new Vector3(x * (0.04f + 0.24f * kick), -0.14f - 0.06f * kick, -0.8f + 0.32f * kick) * k, new Vector3(x * 0.8f, -0.4f, 0.5f), Pitch(118f));
            }
            return;
        }
        if (name == "treading water")
        {
            p.turned[PersonBones.Hips] = Pitch(12f) * p.turned[PersonBones.Hips];
            p.turned[PersonBones.Head] = Pitch(-8f) * p.turned[PersonBones.Head];
            p.Solve();
            for (int s = 0; s < 2; s++)
            {
                float x = s == 0 ? -1f : 1f, a = w + (s == 0 ? 0f : Mathf.PI);
                p.Arm(s, p.at[PersonBones.UpperArm(s)] + new Vector3(x * (0.3f + 0.1f * Mathf.Cos(w)), -0.12f + 0.03f * Mathf.Sin(w), 0.3f + 0.07f * Mathf.Sin(w)) * k, new Vector3(x, -0.7f, -0.3f));
                p.Leg(s, p.at[PersonBones.Thigh(s)] + new Vector3(x * 0.1f, -0.74f + 0.06f * Mathf.Cos(a), 0.05f + 0.16f * Mathf.Sin(a)) * k, new Vector3(x * 0.4f, 0f, 1f), Pitch(25f));
            }
            return;
        }
        if (name == "climbing")
        {
            p.turned[PersonBones.Spine] = Pitch(10f) * p.turned[PersonBones.Spine];
            p.turned[PersonBones.Head] = Pitch(-16f) * p.turned[PersonBones.Head];
            p.Solve();
            for (int s = 0; s < 2; s++)
            {
                float x = s == 0 ? -1f : 1f, up = Mathf.Sin(w + (s == 0 ? 0f : Mathf.PI)), step = Mathf.Sin(w + (s == 0 ? Mathf.PI : 0f));
                p.Arm(s, p.at[PersonBones.UpperArm(s)] + new Vector3(x * 0.04f, 0.2f + 0.2f * up, 0.34f) * k, new Vector3(x, -1f, 0f));
                p.Leg(s, new Vector3(x * 0.12f, 0.24f + 0.17f * step, 0.22f) * k, new Vector3(x * 0.5f, 0.3f, 1f), Pitch(-8f));
            }
            return;
        }
        if (name == "standing easy")
        {
            p.turned[PersonBones.Chest] = Pitch(0.8f * Mathf.Sin(w)) * p.turned[PersonBones.Chest];
            p.Solve();
            for (int s = 0; s < 2; s++)
            {
                float x = s == 0 ? -1f : 1f;
                p.Arm(s, p.at[PersonBones.UpperArm(s)] + new Vector3(x * 0.1f, -0.49f, 0.05f + 0.01f * Mathf.Sin(w + s)) * k, new Vector3(x * 0.5f, 0f, -1f), Quaternion.Euler(0f, 0f, -x * 82f));
            }
            return;
        }
        p.turned[PersonBones.Spine] = Pitch(8f) * p.turned[PersonBones.Spine];
        p.Solve();
        for (int s = 0; s < 2; s++)
        {
            float x = s == 0 ? -1f : 1f;
            p.Arm(s, p.at[PersonBones.UpperArm(s)] + new Vector3(x * 0.34f, -0.18f + 0.02f * u, 0.16f - 0.2f * x) * k, new Vector3(x, -0.6f, -0.6f));
            p.Leg(s, new Vector3(x * 0.1f, s == 0 ? 0.3f : 0.16f, s == 0 ? 0.2f : -0.16f) * k, new Vector3(x * 0.2f, 0.2f, 1f), Pitch(20f));
        }
    }
}
