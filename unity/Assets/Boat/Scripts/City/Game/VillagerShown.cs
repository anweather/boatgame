using UnityEngine;

// One of the village's people near enough to be met, as a whole body (#149, LiveBody, PersonWhole): head, body and hat one mesh in one look painted by the person's own small picture, another put in its place when the hat comes off or the eye is inside the head (PersonWhole.Shown); its bones side by side under one object, each laid by its turn and place from the arms-out stance; no shadow of its own (the crowd casts it).
public sealed class VillagerShown
{
    readonly GameObject body;
    readonly Transform[] bones = new Transform[PersonBones.Count];
    readonly SkinnedMeshRenderer skin;
    readonly Mesh[] meshes;
    readonly PeopleRows rows;
    readonly PersonRow row;
    readonly int[] shapes = new int[PersonFace.Count];
    readonly PersonShape shape;
    readonly string name;
    readonly bool makesWay;
    LiveBody live;
    readonly Material look;
    readonly Texture2D colours, wetColours;
    bool wet;
    int seated, under;
    bool headless;
    float stepped = float.NegativeInfinity;

    public const float EyeIn = 0.35f, EyeOut = 0.39f;

    public LiveNow Now => live.Now;
    public PersonPose Pose => live.pose;

    public VillagerShown(Transform under, LivePerson who, PersonShape shape, PeopleRows rows, PersonActing acting, Material wholeLook, int seed, bool makesWay = false, bool getsWet = false)
    {
        (this.shape, name, this.makesWay) = (shape, who.name, makesWay);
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
        (meshes, this.rows, row) = (VillagerMeshes.Of(shape.name), rows, who.row);
        skin = new GameObject("Whole").AddComponent<SkinnedMeshRenderer>();
        skin.transform.SetParent(body.transform, false);
        skin.bones = bones;
        skin.rootBone = bones[PersonBones.Hips];
        skin.sharedMaterial = look;
        skin.quality = SkinQuality.Bone4;
        skin.updateWhenOffscreen = false;
        skin.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        Put(PersonWhole.Shown.Bare);
    }

    public bool Becomes(LivePerson who, PeopleRows rows, PersonActing acting, int seed)
    {
        if (who.row != row || rows != this.rows || who.name != name || who.row.model != shape.name) return false;
        live = new LiveBody(who, acting, seed) { makesWay = makesWay };
        stepped = float.NegativeInfinity;
        return true;
    }

    void Put(PersonWhole.Shown how)
    {
        var mesh = meshes[(int)how];
        if (skin.sharedMesh == mesh) return;
        for (int k = 0; skin.sharedMesh != null && k < skin.sharedMesh.blendShapeCount; k++) skin.SetBlendShapeWeight(k, 0f);
        skin.sharedMesh = mesh;
        skin.localBounds = new Bounds(Vector3.zero, Vector3.one * 2.4f);
        for (int i = 0; i < shapes.Length; i++) shapes[i] = mesh.GetBlendShapeIndex(PersonFace.Names[i]);
        seated = mesh.GetBlendShapeIndex(PersonShape.Seated);
        under = mesh.GetBlendShapeIndex(PersonShape.UnderHat);
        for (int i = 0; i < PeopleRows.FaceNumbers.Length; i++) Weigh(mesh.GetBlendShapeIndex(PeopleRows.FaceNumbers[i]), rows.FaceMoved(row, i));
    }

    void Weigh(int shape, float share)
    {
        if (shape >= 0) skin.SetBlendShapeWeight(shape, share * 100f);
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
        if (now.Abed && now.share >= 1f && live.Now.Abed && t - stepped is >= 0f and < CrowdCost.AbedSteps) return;
        stepped = t;
        if (live.Step(now, t, dt, player, voice, aside, child)) Lies(live, Vector3.zero, player, hat);
    }

    public void Lies(LiveBody live, Vector3 from, Vector3 player, bool hat)
    {
        var now = live.Now;
        if (wetColours != null && wet != now.wet)
        {
            wet = now.wet;
            look.SetTexture("_BaseMap", wet ? wetColours : colours);
        }
        body.transform.SetPositionAndRotation(from + now.at, now.Turned);
        for (int b = 0; b < bones.Length; b++)
        {
            bones[b].localPosition = live.pose.at[b];
            bones[b].localRotation = live.pose.whole[b];
        }
        headless = (Mouth - player).sqrMagnitude < (headless ? EyeOut * EyeOut : EyeIn * EyeIn);
        Put(headless ? PersonWhole.Shown.Headless : hat ? PersonWhole.Shown.Hatted : PersonWhole.Shown.Bare);
        for (int i = 0; i < shapes.Length; i++) Weigh(shapes[i], live.face[i]);
        Weigh(seated, PersonShape.SeatedShare(live.pose));
        Weigh(under, hat ? 1f : 0f);
    }

    public void Dispose()
    {
        Object.Destroy(body);
        Object.Destroy(look);
        Object.Destroy(colours);
        if (wetColours != null) Object.Destroy(wetColours);
    }
}
