using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

// The near bodies' meshes, one set a build for every village (#149, PersonWhole.Shown: with the hat, without it, and without the head, each one mesh and so one draw), made before anybody stands near enough to be met (#1647): a worker works a build out whole (Pack), the frame hands the card a piece at a time (Turns). A build not whole yet is not shown near: its people stay the crowd's figures until it is.
public static class VillagerMeshes
{
    sealed class Packed
    {
        public PersonWhole.Part part;
        public Vector2[] uvs;
        public BoneWeight[] weights;
        public Matrix4x4[] stance;
        public string name;
    }

    static readonly ConcurrentDictionary<string, Packed[]> packed = new();
    static readonly Dictionary<string, Mesh[]> meshes = new();
    static readonly TurnsAhead turns = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget()
    {
        packed.Clear();
        meshes.Clear();
        turns.Clear();
    }

    public static bool Has(string build) => packed.ContainsKey(build);

    public static void Pack(PersonShape shape, PersonFrame frame)
    {
        if (Has(shape.name)) return;
        var whole = new PersonWhole(shape);
        var stance = new Matrix4x4[PersonBones.Count];
        for (int b = 0; b < stance.Length; b++) stance[b] = Matrix4x4.Translate(-frame.joints[b]);
        var all = new Packed[Enum.GetValues(typeof(PersonWhole.Shown)).Length];
        for (int k = 0; k < all.Length; k++) all[k] = Packing(whole.Of((PersonWhole.Shown)k), shape, stance, (PersonWhole.Shown)k);
        packed[shape.name] = all;
    }

    static Packed Packing(PersonWhole.Part p, PersonShape shape, Matrix4x4[] stance, PersonWhole.Shown how)
    {
        var o = new Packed { part = p, uvs = new Vector2[p.points.Length], weights = new BoneWeight[p.points.Length], stance = stance, name = shape.name + " " + how };
        for (int v = 0; v < o.uvs.Length; v++)
        {
            o.uvs[v] = new Vector2((p.squares[v] + 0.5f) / shape.painted.Count, 0.5f);
            o.weights[v] = new BoneWeight
            {
                boneIndex0 = p.bones[v * 4], boneIndex1 = p.bones[v * 4 + 1], boneIndex2 = p.bones[v * 4 + 2], boneIndex3 = p.bones[v * 4 + 3],
                weight0 = p.weights[v * 4] / 255f, weight1 = p.weights[v * 4 + 1] / 255f, weight2 = p.weights[v * 4 + 2] / 255f, weight3 = p.weights[v * 4 + 3] / 255f,
            };
        }
        return o;
    }

    public static void Ready(string build)
    {
        if (!turns.Knows(build) && packed.TryGetValue(build, out var parts)) Begins(build, parts);
    }

    static void Begins(string build, Packed[] parts)
    {
        var made = meshes[build] = new Mesh[parts.Length];
        var steps = new List<Action>();
        for (int k = 0; k < parts.Length; k++)
        {
            int piece = k;
            steps.Add(() => made[piece] = Bodied(parts[piece]));
            foreach (var shape in parts[piece].part.shapes) steps.Add(() => made[piece].AddBlendShapeFrame(shape.Key, 100f, shape.Value, null, null));
        }
        steps.Add(() => packed[build] = Array.Empty<Packed>());
        turns.Put(build, steps);
    }

    static Mesh Bodied(Packed p)
    {
        var m = new Mesh { name = p.name, vertices = p.part.points, normals = p.part.normals, uv = p.uvs, triangles = p.part.triangles, boneWeights = p.weights, bindposes = p.stance };
        m.RecalculateBounds();
        return m;
    }

    public static bool Waits => turns.Waiting > 0;

    public static void Step() => turns.Step();

    public static bool Wanted(string build, bool atOnce)
    {
        Ready(build);
        if (atOnce) turns.Whole(build);
        else turns.First(build);
        return turns.Done(build);
    }

    public static Mesh[] Of(string build) => meshes[build];
}
