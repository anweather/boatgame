using System.Collections.Generic;
using UnityEngine;

// One of the village's people near enough to be met, as a whole body (#149, LiveBody, PersonWhole): a head with the face's shapes, the rest and a hat, all in one look painted by the person's own small picture; its bones side by side under one object, each laid by its turn and place from the arms-out stance; no shadow of its own (the crowd casts it).
public sealed class VillagerShown
{
    static readonly Dictionary<string, Mesh[]> meshes = new();

    readonly GameObject body;
    readonly Transform[] bones = new Transform[PersonBones.Count];
    readonly SkinnedMeshRenderer[] pieces = new SkinnedMeshRenderer[3];
    readonly int[] shapes = new int[PersonFace.Count];
    readonly LiveBody live;
    readonly Material look;
    readonly Texture2D colours, wetColours;
    bool wet;
    readonly int seated;
    bool headless;

    public const float EyeIn = 0.35f, EyeOut = 0.39f;

    public LiveNow Now => live.Now;
    public PersonPose Pose => live.pose;

    public VillagerShown(Transform under, LivePerson who, PersonShape shape, PeopleRows rows, PersonActing acting, Material wholeLook, int seed, bool makesWay = false, bool getsWet = false)
    {
        live = new LiveBody(who, acting, seed) { makesWay = makesWay };
        body = new GameObject(who.name);
        body.transform.SetParent(under, false);
        for (int b = 0; b < bones.Length; b++)
        {
            bones[b] = new GameObject(PersonBones.Names[b]).transform;
            bones[b].SetParent(body.transform, false);
        }
        colours = new Texture2D(shape.painted.Count, 1, TextureFormat.RGBA32, false) { name = who.name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        colours.SetPixels32(rows.Squares(who.row, shape));
        colours.Apply(false, true);
        if (getsWet)
        {
            wetColours = new Texture2D(shape.painted.Count, 1, TextureFormat.RGBA32, false) { name = who.name + ", wet", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            wetColours.SetPixels32(rows.Wet(who.row, shape));
            wetColours.Apply(false, true);
        }
        look = new Material(wholeLook) { name = "Villager " + who.name };
        look.SetTexture("_BaseMap", colours);
        look.SetFloat("_Cull", 0f);
        look.SetFloat("_Smoothness", PersonPart.VillagersGloss);
        var made = MeshesOf(shape, who.frame);
        for (int k = 0; k < pieces.Length; k++)
        {
            var piece = new GameObject(((PersonWhole.Piece)k).ToString()).AddComponent<SkinnedMeshRenderer>();
            piece.transform.SetParent(body.transform, false);
            piece.sharedMesh = made[k];
            piece.bones = bones;
            piece.rootBone = bones[PersonBones.Hips];
            piece.sharedMaterial = look;
            piece.quality = SkinQuality.Bone4;
            piece.updateWhenOffscreen = false;
            piece.localBounds = new Bounds(Vector3.zero, Vector3.one * 2.4f);
            piece.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            pieces[k] = piece;
        }
        for (int i = 0; i < shapes.Length; i++) shapes[i] = made[0].GetBlendShapeIndex(PersonFace.Names[i]);
        seated = made[1].GetBlendShapeIndex(PersonShape.Seated);
        for (int i = 0; i < PeopleRows.FaceNumbers.Length; i++)
            for (int k = 0; k < pieces.Length; k += 2)
            {
                int at = made[k].GetBlendShapeIndex(PeopleRows.FaceNumbers[i]);
                if (at >= 0) pieces[k].SetBlendShapeWeight(at, rows.FaceMoved(who.row, i) * 100f);
            }
    }

    static Mesh[] MeshesOf(PersonShape shape, PersonFrame frame)
    {
        if (meshes.TryGetValue(shape.name, out var made) && made[0] != null) return made;
        var whole = new PersonWhole(shape);
        var stance = new Matrix4x4[PersonBones.Count];
        for (int b = 0; b < stance.Length; b++) stance[b] = Matrix4x4.Translate(-frame.joints[b]);
        made = new Mesh[whole.parts.Length];
        for (int k = 0; k < made.Length; k++)
        {
            var p = whole.parts[k];
            var m = new Mesh { name = shape.name + " " + (PersonWhole.Piece)k };
            var uvs = new Vector2[p.points.Length];
            var weights = new BoneWeight[p.points.Length];
            for (int v = 0; v < uvs.Length; v++)
            {
                uvs[v] = new Vector2((p.squares[v] + 0.5f) / shape.painted.Count, 0.5f);
                weights[v] = new BoneWeight
                {
                    boneIndex0 = p.bones[v * 4], boneIndex1 = p.bones[v * 4 + 1], boneIndex2 = p.bones[v * 4 + 2], boneIndex3 = p.bones[v * 4 + 3],
                    weight0 = p.weights[v * 4] / 255f, weight1 = p.weights[v * 4 + 1] / 255f, weight2 = p.weights[v * 4 + 2] / 255f, weight3 = p.weights[v * 4 + 3] / 255f,
                };
            }
            m.vertices = p.points;
            m.normals = p.normals;
            m.uv = uvs;
            m.triangles = p.triangles;
            m.boneWeights = weights;
            m.bindposes = stance;
            foreach (var s in p.shapes) m.AddBlendShapeFrame(s.Key, 100f, s.Value, null, null);
            m.RecalculateBounds();
            made[k] = m;
        }
        return meshes[shape.name] = made;
    }

    public void Show(bool on)
    {
        if (body.activeSelf != on) body.SetActive(on);
    }

    public Vector3 Mouth => body.transform.position + body.transform.rotation * live.pose.EyesAt;

    public (Vector3 at, Vector3 up, Vector3 ahead) Palm
    {
        get
        {
            var hand = live.pose.whole[PersonBones.Hand(1)];
            var turn = body.transform.rotation;
            return (body.transform.position + turn * live.pose.PalmAt(1), turn * (hand * live.pose.frame.faces[1]), turn * (hand * live.pose.frame.points[1]));
        }
    }

    public void Step(LiveNow now, float t, float dt, Vector3 player, bool hat, float? voice = null, WayAside aside = default, Vector3? child = null)
    {
        if (!live.Step(now, t, dt, player, voice, aside, child)) return;
        if (wetColours != null && wet != now.wet)
        {
            wet = now.wet;
            look.SetTexture("_BaseMap", wet ? wetColours : colours);
        }
        body.transform.SetPositionAndRotation(live.Now.at, live.Now.Turned);
        for (int b = 0; b < bones.Length; b++)
        {
            bones[b].localPosition = live.pose.at[b];
            bones[b].localRotation = live.pose.whole[b];
        }
        for (int i = 0; i < shapes.Length; i++)
            if (shapes[i] >= 0) pieces[0].SetBlendShapeWeight(shapes[i], live.face[i] * 100f);
        if (seated >= 0) pieces[1].SetBlendShapeWeight(seated, PersonShape.SeatedShare(live.pose) * 100f);
        int under = pieces[0].sharedMesh.GetBlendShapeIndex(PersonShape.UnderHat);
        if (under >= 0) pieces[0].SetBlendShapeWeight(under, hat ? 100f : 0f);
        bool inside = (Mouth - player).sqrMagnitude < (headless ? EyeOut * EyeOut : EyeIn * EyeIn);
        if (inside != headless) pieces[0].enabled = !(headless = inside);
        pieces[2].enabled = hat && !inside;
    }

    public void Dispose()
    {
        Object.Destroy(body);
        Object.Destroy(look);
        Object.Destroy(colours);
        if (wetColours != null) Object.Destroy(wetColours);
    }
}
