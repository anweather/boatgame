using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// A player's body as a rigged figure (the user, 2026-11-15: use the robot the 5e game uses, not limbs
// posed by hand; a new look later is a new model on the same bones). The figure is a standard
// humanoid with its own standing, walking and running; what a sailor does that it has no motion for
// is made from those: aboard it crouches (its hips let down, its feet kept on the deck), and a hand
// on a tiller, an oar or a line is put there (a short reach from the shoulder, laid over whatever the
// arm was doing). Swimming is the 5e game's own (its SwimPose and SwimStyle: the figure has no swim
// of its own there either): still, it treads water upright, sculling; moving, it leans into a
// breaststroke, the arms reaching, sweeping out and pulling in, the legs drawing up and kicking out
// half a stroke behind.
//
// The pieces (the figure and its three motions) are the builder's to find (RobotKit, in the scene);
// where they are missing a plain body of limbs is drawn instead (Arms).
// Another player's body cross-fades to a plain figure (the city's people's far shape: its body and legs in the player's
// own dye, as the belt and bands are, so a player is told apart from afar, its head in the skin; Andrew, 2026-12-01) at
// SmallLevels.BodyWholeTo and out at BodyPlainTo (F51, SmallStandIns).
public class RobotBody : MonoBehaviour
{
    readonly Vector3[] stoodAt = new Vector3[2];

    /// <summary>The figure's eyes above its feet standing (m): the view is put here.</summary>
    public const float EyeHeight = 1.62f;

    Animator animator;
    PlayableGraph graph;
    AnimationMixerPlayable mixer;
    AnimationClipPlayable idle, walk, run;
    Transform hips, spine, head, chest, neck;
    readonly Transform[] shoulder = new Transform[2];
    bool swims;
    float moving, phase, tilt;

    // A breaststroke in water (the 5e game's SwimStyle.Water): seconds for a stroke and for a scull
    // treading, how far the hands reach and sweep (m), how far the feet draw up (m), how far the body
    // leans into a stroke (degrees), and how much higher it rides stroking (m).
    const float StrokeSeconds = 1.3f, TreadSeconds = 2.2f, ReachOut = 0.55f, Sweep = 0.45f, Kick = 0.4f, Lean = 58f, Lift = 0.3f;
    readonly Transform[] upperArm = new Transform[2], lowerArm = new Transform[2], hand = new Transform[2];
    readonly Transform[] middle = new Transform[2], index = new Transform[2], little = new Transform[2];
    readonly Transform[] upperLeg = new Transform[2], lowerLeg = new Transform[2], foot = new Transform[2];
    float pace, stride, back;

    /// <summary>Makes a body from the kit: one's own (no head in the way of the view), or another player's.</summary>
    public static RobotBody Make(string name, bool own, int which = 0)
    {
        var kit = RobotKit.Instance;
        if (kit == null || !kit.Whole) return null;
        var go = Instantiate(kit.figure);
        go.name = name;
        var body = go.AddComponent<RobotBody>();
        body.Set(kit, own);
        body.Dress(kit, own, which);
        if (!own) body.StandIn(which);
        return body;
    }

    public const float StandInTall = EyeHeight / 0.925f;

    Mesh standInMesh;
    Material standInCloth;

    public MeshRenderer Plain { get; private set; }

    void StandIn(int which)
    {
        var skinned = GetComponentInChildren<SkinnedMeshRenderer>();
        if (skinned == null || skinned.sharedMaterial == null) return;
        var whole = GetComponentsInChildren<Renderer>(true);
        var go = new GameObject("Stand-in");
        go.transform.SetParent(transform, false);
        go.transform.localScale = Vector3.one * StandInTall;
        standInMesh = PeopleShapes.Far("Body stand-in");
        go.AddComponent<MeshFilter>().sharedMesh = standInMesh;
        var r = go.AddComponent<MeshRenderer>();
        var skin = skinned.sharedMaterial;
        var looks = new Material[Mathf.Max(1, standInMesh.subMeshCount)];
        standInCloth = new Material(skin) { name = "Body stand-in cloth" };
        standInCloth.SetColor("_BaseColor", DyeOf(which));
        for (int i = 0; i < looks.Length; i++) looks[i] = i == PeopleShapes.Cloth ? standInCloth : skin;
        r.sharedMaterials = looks;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        Plain = r;
        SmallStandIns.Fade(gameObject, whole, SmallLevels.FigureSize, SmallLevels.BodyWholeTo, new Renderer[] { r }, SmallLevels.BodyPlainTo);
    }

    void Set(RobotKit kit, bool own)
    {
        animator = GetComponent<Animator>();
        if (animator == null) animator = gameObject.AddComponent<Animator>();
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        // Its three motions, mixed by how fast it goes.
        graph = PlayableGraph.Create(name);
        graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
        mixer = AnimationMixerPlayable.Create(graph, 3);
        idle = AnimationClipPlayable.Create(graph, kit.idle);
        walk = AnimationClipPlayable.Create(graph, kit.walk);
        run = AnimationClipPlayable.Create(graph, kit.run);
        graph.Connect(idle, 0, mixer, 0);
        graph.Connect(walk, 0, mixer, 1);
        graph.Connect(run, 0, mixer, 2);
        mixer.SetInputWeight(0, 1f);
        AnimationPlayableOutput.Create(graph, "Body", animator).SetSourcePlayable(mixer);
        graph.Play();

        hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        head = animator.GetBoneTransform(HumanBodyBones.Head);
        spine = animator.GetBoneTransform(HumanBodyBones.Spine);
        chest = animator.GetBoneTransform(HumanBodyBones.UpperChest);
        if (chest == null) chest = animator.GetBoneTransform(HumanBodyBones.Chest);
        neck = animator.GetBoneTransform(HumanBodyBones.Neck);
        for (int i = 0; i < 2; i++)
        {
            bool left = i == 0;
            shoulder[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder);
            upperArm[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
            lowerArm[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
            hand[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
            middle[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftMiddleProximal : HumanBodyBones.RightMiddleProximal);
            index[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftIndexProximal : HumanBodyBones.RightIndexProximal);
            little[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftLittleProximal : HumanBodyBones.RightLittleProximal);
            upperLeg[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg);
            lowerLeg[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg);
            foot[i] = animator.GetBoneTransform(left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot);
        }
        // One's own head would be in the way of one's own eyes: it is shrunk away (its shadow with it).
        if (own && head != null) head.localScale = Vector3.one * 0.001f;
        if (own) ownHead = head;
        back = own ? 0.26f : 0.1f; // (one's own chest stands back from one's own eyes, to see past it looking down)
        foreach (var r in GetComponentsInChildren<Renderer>())
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            if (r is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;
        }
    }

    void Dress(RobotKit kit, bool own, int which)
    {
        var skin = new Color(0.6f, 0.4f, 0.28f);
        foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            var mats = r.materials;
            foreach (var m in mats)
            {
                m.SetTexture("_BaseMap", null);
                m.SetTexture("_BumpMap", null);
                m.SetTexture("_MetallicGlossMap", null);
                m.DisableKeyword("_NORMALMAP");
                m.DisableKeyword("_METALLICSPECGLOSSMAP");
                m.SetFloat("_Metallic", 0f);
                m.SetFloat("_Smoothness", 0.22f);
                m.SetColor("_BaseColor", skin);
            }
            r.materials = mats;
        }
        if (kit.cloth == null || hips == null) return;
        var dye = KitPalette.Dye(which);
        var up = transform.up;
        float belt = own ? OwnBeltRound : BeltRound;
        dyed.Add(Wear("Belt", Tube(belt, belt + 0.008f, BeltHigh, false), kit.cloth, dye, hips, hips.position + up * BeltOver, transform.rotation));
        if (chest != null)
        {
            var band = Wear("Chest band", Tube(ChestBandRound, ChestBandRound + 0.01f, ChestBandHigh, false), kit.cloth, dye, chest, chest.position + up * ChestBandOver, transform.rotation);
            dyed.Add(band);
            if (own) { seenBand = band; band.enabled = false; }
        }
        for (int i = 0; i < 2; i++)
            if (upperArm[i] != null && lowerArm[i] != null)
            {
                var along = (lowerArm[i].position - upperArm[i].position).normalized;
                dyed.Add(Wear("Arm band", Tube(0.062f, 0.062f, 0.05f, !own), kit.cloth, dye, upperArm[i], upperArm[i].position + along * 0.12f, Quaternion.FromToRotation(Vector3.down, along)));
            }
        // The hat sits on the crown. One's own would be in one's eyes (and one's own head is shrunk away):
        // it rides on the chest's bone where the head would be, and is only its shadow.
        if (head != null && kit.straw != null)
        {
            var hat = Wear("Hat", Tube(0.03f, 0.28f, 0.13f), kit.straw, Color.white, own && chest != null ? chest : head, head.position + up * HatOver, transform.rotation);
            if (own)
            {
                hat.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                shadowHat = hat;
                var shrunk = head.localScale;
                head.localScale = Vector3.one;
                seenHat = Wear("Hat seen", Tube(0.03f, 0.28f, 0.13f), kit.straw, Color.white, head, head.position + up * HatOver, transform.rotation);
                head.localScale = shrunk;
                seenHat.enabled = false;
            }
        }
    }

    Transform ownHead;
    MeshRenderer shadowHat, seenHat, seenBand;

    public bool HeadShown { get; private set; }

    public void ShowsHead(bool on)
    {
        if (ownHead == null || on == HeadShown) return;
        HeadShown = on;
        ownHead.localScale = Vector3.one * (on ? 1f : 0.001f);
        if (shadowHat != null) shadowHat.enabled = !on;
        if (seenHat != null) seenHat.enabled = on;
        if (seenBand != null) seenBand.enabled = on;
    }

    /// <summary>The parts of the body that can come into its own eyes' view (both shoulders, both upper arms at
    /// their middles, the chest, the neck): where each is now, and how thick (m: 0.09 an arm, 0.16 the chest and
    /// shoulders, the neck as the chest). Fills the arrays (six long) and says how many it filled.</summary>
    public int ViewParts(Vector3[] at, float[] thick)
    {
        int n = 0;
        void Add(Vector3? p, float r) { if (p.HasValue && n < at.Length) { at[n] = p.Value; thick[n] = r; n++; } }
        for (int i = 0; i < 2; i++)
        {
            Add(shoulder[i] != null ? shoulder[i].position : (Vector3?)null, 0.16f);
            Add(upperArm[i] != null && lowerArm[i] != null ? (upperArm[i].position + lowerArm[i].position) * 0.5f : (Vector3?)null, 0.09f);
        }
        Add(chest != null ? chest.position : (Vector3?)null, 0.16f);
        Add(neck != null ? neck.position : (Vector3?)null, 0.16f);
        return n;
    }

    /// <summary>How far over the head's bone the hat's point is (m): the crown is some 0.19 over it.</summary>
    public const float HatOver = 0.215f;

    public const float BeltRound = 0.175f, OwnBeltRound = 0.21f, BeltHigh = 0.07f, BeltOver = 0.08f, ChestBandRound = 0.16f, ChestBandHigh = 0.06f, ChestBandOver = 0.05f;

    readonly System.Collections.Generic.List<MeshRenderer> dyed = new();

    public int DyedParts => dyed.Count;

    public Color DyeOf(int which) => KitPalette.Dye(which);

    public Color Dyed => dyed.Count > 0 && dyed[0] != null ? dyed[0].material.color : Color.clear;

    public void Dye(int which)
    {
        var dye = DyeOf(which);
        foreach (var r in dyed)
            if (r != null) r.material.color = dye;
        if (standInCloth != null) standInCloth.SetColor("_BaseColor", dye);
    }

    MeshRenderer Wear(string name, Mesh mesh, Material material, Color tint, Transform on, Vector3 at, Quaternion turn)
    {
        var go = new GameObject(name);
        go.transform.SetPositionAndRotation(at, turn);
        go.transform.SetParent(on, true);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        if (tint != Color.white) r.material.color = tint;
        return r;
    }

    // A tube that hangs down from its top: its radius at the top and at the foot, its height. Seen from inside too.
    static Mesh Tube(float top, float foot, float high, bool inside = true)
    {
        const int sides = 16;
        var verts = new Vector3[(sides + 1) * 2];
        var normals = new Vector3[verts.Length];
        var uvs = new Vector2[verts.Length];
        int each = inside ? 12 : 6;
        var tris = new int[sides * each];
        for (int i = 0; i <= sides; i++)
        {
            float a = i / (float)sides * Mathf.PI * 2f;
            var round = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            verts[i * 2] = round * top;
            verts[i * 2 + 1] = round * foot + Vector3.down * high;
            normals[i * 2] = normals[i * 2 + 1] = (round + Vector3.up * ((foot - top) / Mathf.Max(high, 0.01f))).normalized;
            uvs[i * 2] = new Vector2(i / (float)sides * 3f, 1f);
            uvs[i * 2 + 1] = new Vector2(i / (float)sides * 3f, 0f);
        }
        for (int i = 0; i < sides; i++)
        {
            int v = i * 2, t = i * each;
            tris[t] = v; tris[t + 1] = v + 2; tris[t + 2] = v + 1; tris[t + 3] = v + 1; tris[t + 4] = v + 2; tris[t + 5] = v + 3;
            if (!inside) continue;
            tris[t + 6] = v; tris[t + 7] = v + 1; tris[t + 8] = v + 2; tris[t + 9] = v + 1; tris[t + 10] = v + 3; tris[t + 11] = v + 2;
        }
        var mesh = new Mesh { name = "Tube", hideFlags = HideFlags.DontSave, vertices = verts, normals = normals, uv = uvs, triangles = tris };
        mesh.RecalculateBounds();
        return mesh;
    }

    // (The figure's motions call these as its feet come down: nothing to do yet. Footsteps' sound, later.)
    void OnFootstep(AnimationEvent e) { }
    void OnLand(AnimationEvent e) { }

    void OnDestroy()
    {
        if (graph.IsValid()) graph.Destroy();
        if (standInMesh != null) Destroy(standInMesh);
        if (standInCloth != null) Destroy(standInCloth);
    }

    // What the body is to do, set each frame before the bones are laid (LateUpdate order: whoever owns
    // the body calls Pose from its own LateUpdate, after the figure's motion has been worked out).
    /// <summary>Lays the body: its eyes at a place, facing a way; how fast it goes over the ground (m/s); how far
    /// it crouches (m, aboard); swimming (lying along the way it looks, by so many degrees of pitch); and
    /// where each hand is, if it holds something.</summary>
    /// <summary>... and, in the air on a dive, the way it is going: it flies head first along that, arms ahead.</summary>
    public void Pose(Vector3 eyes, float yaw, float speed, float crouch, bool swimming, float pitch, Vector3? left, Vector3? right, Vector3? headFirst = null, Rest.Pose rest = Rest.Pose.Up, bool edge = false, bool flying = false)
    {
        resting = swimming || headFirst.HasValue ? Rest.Pose.Up : rest;
        onEdge = edge;
        if (Rest.Seated(resting)) speed = 0f;
        float dt = GameClock.Step;
        pace = Mathf.Lerp(pace, speed, 1f - Mathf.Exp(-dt / 0.15f));
        // Standing to walking by 2 m/s, to running by 5; swimming, it only stands (the stroke is laid over that).
        float w = swimming ? 0f : Mathf.Clamp01(pace / 2f) * (1f - Mathf.Clamp01((pace - 2f) / 3f)), r = swimming ? 0f : Mathf.Clamp01((pace - 2f) / 3f);
        mixer.SetInputWeight(0, 1f - w - r);
        mixer.SetInputWeight(1, w);
        mixer.SetInputWeight(2, r);
        float shows = Rest.Seated(resting) ? Hurry.BodyPace(GameClock.Multiplier) : 1f;
        idle.SetSpeed(shows);
        run.SetSpeed(shows);
        walk.SetSpeed(Mathf.Clamp(pace / 1.6f, 0.6f, 1.6f) * shows);

        // The whole figure: its feet under its eyes, standing, crouched or hanging in the water.
        var facing = Quaternion.Euler(0f, yaw, 0f);
        transform.SetPositionAndRotation(eyes - Vector3.up * (EyeHeight - (swimming ? 0f : crouch)) - facing * new Vector3(0f, 0f, back), facing);
        if (Rest.Seated(resting)) KeepOnDeck();
        swims = swimming && !headFirst.HasValue;
        if (headFirst.HasValue)
        {
            // A dive: the body laid along the way it flies, head first, its chest to the water, arms out ahead.
            var along = headFirst.Value.normalized;
            var chestTo = Vector3.ProjectOnPlane(Vector3.down, along);
            if (chestTo.sqrMagnitude < 1e-3f) chestTo = facing * Vector3.back;
            var laidOut = Quaternion.LookRotation(chestTo.normalized, along);
            transform.SetPositionAndRotation(eyes - laidOut * new Vector3(0f, EyeHeight, 0f), laidOut);
            var across = Vector3.Cross(along, chestTo.normalized);
            left = flying ? eyes - along * 0.7f - across * 0.5f - chestTo * 0.06f : eyes + along * 0.72f - across * 0.07f;
            right = flying ? eyes - along * 0.7f + across * 0.5f - chestTo * 0.06f : eyes + along * 0.72f + across * 0.07f;
        }
        moving = Mathf.MoveTowards(moving, swims ? Mathf.Clamp01(pace / 1.2f) : 0f, dt * 2f);
        // (Under the water, looking down, it leans further: head first into a dive.)
        tilt = swimming ? Mathf.Clamp(pitch, 0f, 70f) * 0.55f : 0f;
        stride = crouch;
        if (resting == Rest.Pose.Lying)
        {
            var along = facing * Vector3.forward;
            transform.SetPositionAndRotation(eyes + along * (EyeHeight - LieHead) - Vector3.up * (Rest.LieEyes - Rest.Lies), Quaternion.LookRotation(Vector3.up, -along));
            stride = 0f;
        }
        hands[0] = left;
        hands[1] = right;
        posedEyes = eyes;
        posedFacing = Quaternion.Euler(0f, yaw, 0f);
        laid = false;
    }

    readonly Vector3?[] hands = new Vector3?[2];

    readonly Vector3[] shoulderFromEyes = { new(-0.18f, -0.2f, -0.26f), new(0.18f, -0.2f, -0.26f) };
    Vector3 posedEyes;
    Quaternion posedFacing = Quaternion.identity;

    public Vector3 Shoulder(int i, Vector3 eyes, Quaternion facing) => eyes + facing * shoulderFromEyes[i];

    void KeepShoulders()
    {
        var back = Quaternion.Inverse(posedFacing);
        for (int i = 0; i < 2; i++)
            if (upperArm[i] != null) shoulderFromEyes[i] = back * (upperArm[i].position - posedEyes);
    }

    public float ArmLength(int i) => upperArm[i] != null && lowerArm[i] != null && hand[i] != null
        ? (lowerArm[i].position - upperArm[i].position).magnitude + (hand[i].position - lowerArm[i].position).magnitude
        : Arms.UpperArm + Arms.Forearm;

    public Vector3 HandAt(int i) => hand[i] != null ? hand[i].position : transform.position;

    public Vector3 PalmAt(int i, out Vector3 facing)
    {
        var wrist = HandAt(i);
        if (middle[i] == null || index[i] == null || little[i] == null)
        {
            facing = -transform.up;
            return wrist;
        }
        var along = middle[i].position - wrist;
        var across = index[i].position - little[i].position;
        facing = (i == 0 ? -1f : 1f) * Vector3.Cross(along, across).normalized;
        return wrist + along * PalmAlong;
    }

    public const float PalmAlong = 0.55f;
    bool laid = true, onEdge;
    Rest.Pose resting;

    public const float LieHead = 0.29f, ShinDown = 0.4f, ThighOut = 0.42f;

    // After the figure's own motion each frame: the crouch and the hands, over it.
    void LateUpdate()
    {
        using var cost = Cost.Of("RobotBody.LateUpdate");
        if (laid || hips == null) return;
        laid = true;
        HeadLeanedBy = Vector3.zero;
        if (swims && chest != null)
        {
            phase = (phase + GameClock.Step / Mathf.Lerp(TreadSeconds, StrokeSeconds, moving)) % 1f;
            // Forward into the stroke from the hips, riding a little higher so the head stays out.
            hips.SetPositionAndRotation(hips.position + Vector3.up * (Lift * moving), Quaternion.AngleAxis(Mathf.Min(Lean * moving + tilt, 100f), transform.right) * hips.rotation);
            for (int i = 0; i < 2; i++)
            {
                float sign = i == 0 ? -1f : 1f;
                // (A hand that has hold of something, a boat's side or a crew mate's hand, stays on it.)
                if (hands[i].HasValue) Reach(upperArm[i], lowerArm[i], hand[i], hands[i].Value, -transform.up + transform.right * (sign * 0.6f));
                else SwimArm(i, sign);
                SwimLeg(i, sign);
            }
            KeepShoulders();
            return;
        }
        if (resting == Rest.Pose.Sitting)
        {
            float down = HipsDown(stride, SeatedHipsLowest);
            hips.position += Vector3.down * down;
            Sit();
            LeanOver(stride - down);
        }
        else if (resting == Rest.Pose.Lying)
        {
            if (onEdge) Sit();
        }
        else if (stride > 0.01f)
        {
            // Crouched: the hips come down and back, the feet stay where they stood.
            var stood = stoodAt;
            for (int i = 0; i < 2; i++) stood[i] = OverBeams(foot[i].position);
            float down = HipsDown(stride, CrouchedHipsLowest);
            hips.position += Vector3.down * down - transform.forward * (down * 0.25f);
            for (int i = 0; i < 2; i++) Reach(upperLeg[i], lowerLeg[i], foot[i], stood[i], transform.forward + transform.right * (i == 0 ? -0.2f : 0.2f));
            LeanOver(stride - down);
        }
        for (int i = 0; i < 2; i++)
        {
            var to = hands[i] ?? (resting == Rest.Pose.Sitting && lowerLeg[i] != null ? lowerLeg[i].position + Vector3.up * 0.1f + transform.right * (i == 0 ? -0.04f : 0.04f) : (Vector3?)null);
            if (!to.HasValue) continue;
            float side = i == 0 ? -1f : 1f;
            Reach(upperArm[i], lowerArm[i], hand[i], to.Value, -transform.up + transform.right * (0.6f * side) - transform.forward * 0.3f);
            if (Deck != null && lowerArm[i] != null && Deck.Look.CrossBeamTopOver(lowerArm[i].position) + ElbowRound > lowerArm[i].position.y)
                Reach(upperArm[i], lowerArm[i], hand[i], to.Value, transform.right * side + transform.up * 0.3f - transform.forward * 0.3f);
        }
        KeepShoulders();
    }

    public Boat Deck { get; set; }
    public float DeckFloor { get; set; }

    void KeepOnDeck()
    {
        if (Deck == null) return;
        var p = Deck.transform.InverseTransformPoint(transform.position);
        if (p.y < DeckFloor) transform.position = Deck.transform.TransformPoint(new Vector3(p.x, DeckFloor, p.z));
    }

    public const float FootOverSole = 0.11f, HeadRound = 0.12f, ChestRound = 0.14f, ShoulderRound = 0.08f, ElbowRound = 0.05f, ShinRound = 0.06f;

    Vector3 OverBeams(Vector3 at)
    {
        if (Deck == null) return at;
        return Deck.Look.OffCrossBeams(at, ShinRound, transform.forward);
    }

    Vector3 OntoBeams(Vector3 at)
    {
        if (Deck == null) return at;
        float top = Deck.Look.CrossBeamTopOver(at, ShinRound) + FootOverSole;
        return top > at.y ? new Vector3(at.x, top, at.z) : at;
    }

    public const float CrouchedHipsLowest = 0.32f, SeatedHipsLowest = 0.2f, MostLeanOver = 75f;

    float HipsDown(float wanted, float lowest) => Mathf.Clamp(hips.position.y - (transform.position.y + lowest), 0f, wanted);

    void LeanOver(float drop)
    {
        if (drop <= 0.001f || spine == null || neck == null) return;
        float tall = Mathf.Max(0.2f, neck.position.y - spine.position.y);
        float angle = Mathf.Min(Mathf.Acos(Mathf.Clamp(1f - drop / tall, -1f, 1f)) * Mathf.Rad2Deg, MostLeanOver);
        var headAt = head != null ? head.position : neck.position;
        var chestAt = chest != null ? chest.position : neck.position;
        while (angle > 0f && Deck != null && !(Clear(angle, headAt, HeadRound) && Clear(angle, chestAt, ChestRound) && ShouldersClear(angle)))
            angle -= 5f;
        if (angle <= 0f) return;
        var turn = Quaternion.AngleAxis(angle, transform.right);
        HeadLeanedBy = spine.position + turn * (headAt - spine.position) - headAt;
        spine.rotation = turn * spine.rotation;
    }

    public Vector3 HeadLeanedBy { get; private set; }

    bool ShouldersClear(float angle)
    {
        for (int i = 0; i < 2; i++)
            if (shoulder[i] != null && !Clear(angle, shoulder[i].position, ShoulderRound)) return false;
        return true;
    }

    bool Clear(float angle, Vector3 part, float round)
    {
        var at = spine.position + Quaternion.AngleAxis(angle, transform.right) * (part - spine.position);
        return Deck.Rig.IntoMast(at, round) <= 0f && Deck.Look.CrossBeamTopOver(at, round) <= at.y;
    }

    void Sit()
    {
        var ahead = resting == Rest.Pose.Lying ? -transform.up : transform.forward;
        ahead.y = 0f;
        ahead.Normalize();
        var right = Vector3.Cross(Vector3.up, ahead);
        float seat = hips.position.y - transform.position.y;
        for (int i = 0; i < 2; i++)
        {
            if (upperLeg[i] == null) continue;
            float sign = i == 0 ? -1f : 1f;
            var hip = upperLeg[i].position;
            if (onEdge) Reach(upperLeg[i], lowerLeg[i], foot[i], hip + ahead * ThighOut + Vector3.down * ShinDown + right * (sign * 0.03f), ahead + Vector3.up * 0.5f);
            else Reach(upperLeg[i], lowerLeg[i], foot[i], OntoBeams(hips.position + ahead * 0.3f - right * (sign * 0.1f) + Vector3.down * Mathf.Max(0f, seat - FootOverSole)), right * sign + Vector3.up * 0.8f + ahead * 0.2f);
        }
    }

    // Breaststroke while moving (reach forward, sweep out, pull in under the chin, back out); sculling
    // small circles at the sides while treading.
    void SwimArm(int i, float sign)
    {
        var up = chest.up;                                  // toward the head
        var right = transform.right * sign;
        var front = Vector3.Cross(transform.right, up);     // the chest's front: down when lying prone
        var shoulder = upperArm[i].position;
        float t = phase * Mathf.PI * 2f;
        var stroke = shoulder + up * (ReachOut * (0.45f + 0.55f * Mathf.Cos(t))) + right * (0.08f + Sweep * Mathf.Max(0f, Mathf.Sin(t))) + front * 0.22f;
        var tread = shoulder + front * (0.3f + 0.08f * Mathf.Sin(t)) + right * (0.3f + 0.1f * Mathf.Cos(t)) - up * 0.25f;
        Reach(upperArm[i], lowerArm[i], hand[i], Vector3.Lerp(tread, stroke, moving), right * 0.5f - up * 0.2f - front * 0.1f);
    }

    // A frog kick, half a stroke behind the arms: feet drawn up and out, then driven back together.
    // Treading: slow small kicks under the body.
    void SwimLeg(int i, float sign)
    {
        var down = -hips.up;
        var right = transform.right * sign;
        var front = Vector3.Cross(transform.right, hips.up);
        var hip = upperLeg[i].position;
        float drawn = 0.5f + 0.5f * Mathf.Sin((phase + 0.5f) * Mathf.PI * 2f);
        float length = Vector3.Distance(upperLeg[i].position, lowerLeg[i].position) + Vector3.Distance(lowerLeg[i].position, foot[i].position);
        var target = hip + down * (length * 0.97f - Kick * drawn * Mathf.Lerp(0.4f, 1f, moving)) + right * (0.1f + 0.22f * drawn * moving) - front * (0.12f * drawn);
        Reach(upperLeg[i], lowerLeg[i], foot[i], target, down * 0.4f + right * 0.3f + front * 0.3f);
    }

    // A limb of two bones turned so its end is at a place, its middle joint bent the way given.
    static void Reach(Transform upper, Transform lower, Transform end, Vector3 to, Vector3 bend)
    {
        if (upper == null || lower == null || end == null) return;
        if (!Finite(to) || !Finite(bend) || !Finite(upper.position) || !Finite(lower.position) || !Finite(end.position))
        {
            Debug.LogError($"REACH not finite: {upper.name} to {to:F3} bending {bend:F3}, from {upper.position:F3} {lower.position:F3} {end.position:F3}");
            return;
        }
        float a = (lower.position - upper.position).magnitude, b = (end.position - lower.position).magnitude;
        var joint = Arms.Joint(upper.position, to, bend, a, b);
        upper.rotation = Quaternion.FromToRotation(lower.position - upper.position, joint - upper.position) * upper.rotation;
        lower.rotation = Quaternion.FromToRotation(end.position - lower.position, to - lower.position) * lower.rotation;
    }

    static bool Finite(Vector3 v) => float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);
}
