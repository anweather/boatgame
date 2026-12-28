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
public partial class RobotBody : MonoBehaviour
{
    readonly Vector3[] stoodAt = new Vector3[2];

    public const float EyeHeight = 1.62f;

    Animator animator;
    PlayableGraph graph;
    AnimationMixerPlayable mixer;
    AnimationClipPlayable idle, walk, run;
    Transform hips, spine, head, chest, neck;
    readonly Transform[] shoulder = new Transform[2];
    bool swims;
    float moving, phase, tilt;

    readonly Transform[] upperArm = new Transform[2], lowerArm = new Transform[2], hand = new Transform[2];
    readonly Transform[] middle = new Transform[2], index = new Transform[2], little = new Transform[2];
    readonly Transform[] upperLeg = new Transform[2], lowerLeg = new Transform[2], foot = new Transform[2];
    float pace, stride, back, rows;
    bool mine, steppedToAGrip;

    public static RobotBody Make(string name, bool own, int which = 0)
    {
        var kit = RobotKit.Instance;
        if (kit == null || !kit.Whole) return null;
        var row = PlayerFigures.On ? kit.PersonOf(which) : null;
        var person = kit.ModelOf(row);
        var go = Instantiate(person != null ? person : kit.figure);
        go.name = name;
        var body = go.AddComponent<RobotBody>();
        body.Set(kit, own);
        if (person != null)
        {
            body.Become(kit, own, which, row);
            return body;
        }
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
        if (own && head != null) head.localScale = Vector3.one * 0.001f;
        if (own) ownHead = head;
        mine = own;
        back = BodyPose.Behind(own, 0f);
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
        if (ownNeck != null) ownNeck.localScale = ownHead.localScale;
        if (shadowHat != null) shadowHat.enabled = !on;
        if (seenHat != null) seenHat.enabled = on;
        if (seenBand != null) seenBand.enabled = on;
    }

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
        if (dyeLook != null) PeopleLooks.Dye(dyeLook, which);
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

    MeshRenderer NeckOfTheShadow()
    {
        var (top, way, high) = ShadowNeck.Between(neck.position, head.position);
        var made = Wear("Neck of the shadow", Tube(ShadowNeck.Round, ShadowNeck.Round, high), looks[0], Color.white, neck.parent, top, Quaternion.FromToRotation(Vector3.up, way));
        made.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        return made;
    }

    static Mesh Tube(float top, float foot, float high, bool inside = true)
    {
        BodyPose.Tube(top, foot, high, inside, out var verts, out var normals, out var uvs, out var tris);
        var mesh = new Mesh { name = "Tube", hideFlags = HideFlags.DontSave, vertices = verts, normals = normals, uv = uvs, triangles = tris };
        mesh.RecalculateBounds();
        return mesh;
    }

    void OnFootstep(AnimationEvent e) { }
    void OnLand(AnimationEvent e) { }

    void OnDestroy()
    {
        if (graph.IsValid()) graph.Destroy();
        if (standInMesh != null) Destroy(standInMesh);
        if (standInCloth != null) Destroy(standInCloth);
        OnePersonLess();
    }

    public void Pose(Vector3 eyes, float yaw, float speed, float crouch, bool swimming, float pitch, Vector3? left, Vector3? right, Vector3? headFirst = null, Rest.Pose rest = Rest.Pose.Up, bool edge = false, bool flying = false)
    {
        resting = swimming || headFirst.HasValue ? Rest.Pose.Up : rest;
        onEdge = edge;
        if (Rest.Seated(resting)) speed = 0f;
        float dt = GameClock.Step;
        pace = BodyPose.Paced(pace, speed, dt);
        BodyPose.Blend(pace, swimming, out float w, out float r);
        mixer.SetInputWeight(0, 1f - w - r);
        mixer.SetInputWeight(1, w);
        mixer.SetInputWeight(2, r);
        float shows = Rest.Seated(resting) ? Hurry.BodyPace(GameClock.Multiplier) : 1f;
        idle.SetSpeed(shows);
        run.SetSpeed(shows);
        walk.SetSpeed(BodyPose.WalkSpeed(pace, shows));

        rows = BodyPose.ToTheOars(rows, steppedToAGrip, dt);
        steppedToAGrip = false;
        back = BodyPose.Behind(mine, rows);
        var facing = Quaternion.Euler(0f, yaw, 0f);
        transform.SetPositionAndRotation(BodyPose.Stood(eyes, swimming ? Tall : EyeHeight, swimming, crouch, facing, Behind(r)), facing);
        if (Rest.Seated(resting)) KeepOnDeck();
        swims = swimming && !headFirst.HasValue;
        if (headFirst.HasValue)
        {
            var laidOut = BodyPose.LaidOut(headFirst.Value, facing, out var along, out var chestTo);
            transform.SetPositionAndRotation(BodyPose.LaidOutAt(eyes, laidOut, Tall), laidOut);
            BodyPose.HeadFirstHands(eyes, along, chestTo, flying, out var leftHand, out var rightHand);
            left = flying && left.HasValue ? left : leftHand;
            right = flying && right.HasValue ? right : rightHand;
        }
        moving = BodyPose.Moving(moving, swims, pace, dt);
        tilt = BodyPose.Tilt(swimming, pitch);
        stride = crouch;
        if (resting == Rest.Pose.Lying)
        {
            var along = facing * Vector3.forward;
            transform.SetPositionAndRotation(BodyPose.LyingAt(eyes, along, Tall, LieHead, Rest.LieEyes, Rest.Lies), Quaternion.LookRotation(Vector3.up, -along));
            stride = 0f;
        }
        hands[0] = left;
        hands[1] = right;
        for (int i = 0; i < 2; i++) (palmUp[i], palmAsked[i]) = (hands[i].HasValue ? palmAsked[i] : null, null);
        for (int i = 0; i < 2; i++) (grasped[i], asked[i]) = (hands[i].HasValue ? asked[i] : default, default);
        GesturesSettled();
        if (AsPerson) Settled();
        posedEyes = eyes;
        posedPitch = pitch;
        headFirstNow = headFirst.HasValue;
        posedFacing = Quaternion.Euler(0f, yaw, 0f);
        laid = false;
    }

    readonly Vector3?[] hands = new Vector3?[2], palmUp = new Vector3?[2], palmAsked = new Vector3?[2];
    readonly Quaternion[] palmBody = new Quaternion[2];

    public void OpensPalm(int i, Vector3 up, Quaternion body) => (palmAsked[i], palmBody[i]) = (up, body);

    bool LaysPalm(int i)
    {
        if (palmUp[i] is not { } up || middle[i] == null || index[i] == null || little[i] == null) return false;
        var along = middle[i].position - hand[i].position;
        var facing = BodyPose.PalmFacing(i, along, index[i].position - little[i].position);
        hand[i].rotation = OpenPalm.Turned(along, facing, OpenPalm.Fingers(i, palmBody[i], up), up) * hand[i].rotation;
        return true;
    }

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

    public Vector3 HipsAt => hips != null ? hips.position : transform.position;

    public Vector3 HandAt(int i) => hand[i] != null ? hand[i].position : transform.position;

    public Vector3 UpperArmAt(int i) => upperArm[i] != null ? upperArm[i].position : transform.position;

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
        facing = BodyPose.PalmFacing(i, along, across);
        return wrist + along * PalmAlong;
    }

    public const float PalmAlong = 0.55f;
    bool laid = true, onEdge;
    Rest.Pose resting;

    public const float LieHead = 0.29f, ShinDown = 0.4f, ThighOut = 0.42f;

    void LateUpdate()
    {
        using var cost = Cost.Of("RobotBody.LateUpdate");
        if (laid || hips == null) return;
        laid = true;
        HeadLeanedBy = Vector3.zero;
        ShouldersBack();
        if (swims && chest != null)
        {
            Swim();
            return;
        }
        if (resting == Rest.Pose.Sitting)
        {
            float down = HipsDown(stride, SeatLowest);
            hips.position += Vector3.down * down;
            Sit();
            LeanOver(stride - down, ReachedOver());
        }
        else if (resting == Rest.Pose.Lying)
        {
            if (onEdge) Sit();
        }
        else if (stride > 0.01f)
        {
            var stood = stoodAt;
            for (int i = 0; i < 2; i++) stood[i] = OverBeams(foot[i].position);
            float down = HipsDown(stride, CrouchedHipsLowest);
            hips.position += Vector3.down * down - transform.forward * (down * 0.25f);
            for (int i = 0; i < 2; i++) Reach(upperLeg[i], lowerLeg[i], foot[i], stood[i], transform.forward + transform.right * (i == 0 ? -0.2f : 0.2f));
            LeanOver(stride - down);
            if (AsPerson) GetDown();
        }
        KeepShoulders();
        if (!mine && rows > 0f) SlideToTheOars();
        for (int i = 0; i < 2; i++)
        {
            var to = Eased(i) ?? OnTheKnee(i) ?? (resting == Rest.Pose.Sitting && lowerLeg[i] != null ? lowerLeg[i].position + Vector3.up * 0.1f + transform.right * (i == 0 ? -0.04f : 0.04f) : (Vector3?)null);
            if (!to.HasValue) continue;
            float side = i == 0 ? -1f : 1f;
            var bend = -transform.up + transform.right * (0.6f * side) - transform.forward * 0.3f;
            if (HoldsBar(i, to.Value, bend, side))
            {
                ShoulderGives(i, to.Value, bend, side);
                continue;
            }
            Reach(upperArm[i], lowerArm[i], hand[i], to.Value, bend);
            LaysGesture(i);
            if (LaysPalm(i)) continue;
            if (Deck != null && lowerArm[i] != null && Deck.Look.CrossBeamTopOver(lowerArm[i].position) + ElbowRound > lowerArm[i].position.y)
                Reach(upperArm[i], lowerArm[i], hand[i], to.Value, transform.right * side + transform.up * 0.3f - transform.forward * 0.3f);
        }
        if (AsPerson) CloseFingers();
        if (!mine && rows > 0f) LayAtTheOars();
        else LayPerson();
    }

    readonly Vector3[] laidOn = new Vector3[2];

    void LayAtTheOars()
    {
        Vector3 left = UpperArmAt(0), right = UpperArmAt(1);
        LayPerson();
        var back = Quaternion.Inverse(posedFacing);
        for (int i = 0; i < 2; i++) laidOn[i] = back * (UpperArmAt(i) - (i == 0 ? left : right) + GripAt(i) - HandAt(i));
    }

    void SlideToTheOars()
    {
        if (upperArm[0] == null || upperArm[1] == null || foot[0] == null || foot[1] == null) return;
        var slid = BodyPose.SlidToReach(upperArm[0].position + posedFacing * laidOn[0], hands[0], ArmLength(0) * ReachUsed, upperArm[1].position + posedFacing * laidOn[1], hands[1], ArmLength(1) * ReachUsed) * rows;
        if (slid.sqrMagnitude < 1e-8f) return;
        var stood = stoodAt;
        for (int i = 0; i < 2; i++) stood[i] = foot[i].position;
        hips.position += slid;
        for (int i = 0; i < 2; i++) Reach(upperLeg[i], lowerLeg[i], foot[i], stood[i], lowerLeg[i].position - upperLeg[i].position);
    }

    void Swim()
    {
        phase = BodyPose.SwimPhase(phase, GameClock.Step, moving);
        hips.SetPositionAndRotation(hips.position + Vector3.up * BodyPose.HipsLift(moving), Quaternion.AngleAxis(BodyPose.HipsLean(moving, tilt), transform.right) * hips.rotation);
        for (int i = 0; i < 2; i++)
        {
            float sign = i == 0 ? -1f : 1f;
            var bend = -transform.up + transform.right * (sign * 0.6f);
            if (!hands[i].HasValue) SwimArm(i, sign);
            else if (!HoldsBar(i, hands[i].Value, bend, sign)) Reach(upperArm[i], lowerArm[i], hand[i], hands[i].Value, bend);
            SwimLeg(i, sign);
        }
        if (AsPerson) CloseFingers();
        KeepShoulders();
        LayPerson();
    }

    public Boat Deck { get; set; }
    Transform DeckUnder => Deck != null ? Deck.transform : null;
    public float DeckFloor { get; set; }

    void KeepOnDeck()
    {
        if (Deck == null) return;
        var p = Deck.transform.InverseTransformPoint(transform.position);
        if (p.y < DeckFloor) transform.position = Deck.transform.TransformPoint(new Vector3(p.x, DeckFloor, p.z));
    }

    float DeckAhead(Vector3 from, int down)
    {
        if (Deck == null) return float.PositiveInfinity;
        var foot = DeckUnder.InverseTransformPoint(from + posedFacing * Vector3.right * (down == 0 ? LowGrip.FootAside : -LowGrip.FootAside));
        return AboardSums.DeckAhead(foot, DeckUnder.InverseTransformDirection(posedFacing * Vector3.forward), Deck.design.beam * 0.5f, Deck.Look.EndsAt(foot.x));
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
        float top = Deck.Look.CrossBeamTopOver(at, ShinRound) + SoleUnder;
        return BodyPose.Onto(at, top);
    }

    public const float CrouchedHipsLowest = 0.32f, SeatedHipsLowest = 0.2f, MostLeanOver = 75f;

    float HipsDown(float wanted, float lowest) => BodyPose.HipsDown(hips.position.y, transform.position.y, wanted, lowest);

    float ReachedOver()
    {
        float over = 0f;
        for (int i = 0; i < 2; i++)
        {
            if (!hands[i].HasValue || upperArm[i] == null) continue;
            var to = hands[i].Value - upperArm[i].position;
            over = BodyPose.ReachedOver(over, to, transform.forward, ArmLength(i), ReachUsed);
        }
        return over;
    }

    const float ReachUsed = BodyPose.ReachUsed;

    void LeanOver(float drop, float reachOver = 0f)
    {
        if (drop <= 0.001f && reachOver <= 0.001f || spine == null || neck == null) return;
        float tall = BodyPose.Tall(neck.position.y, spine.position.y);
        float angle = BodyPose.LeanAngle(drop, reachOver, tall, MostLeanOver);
        var headAt = head != null ? head.position : neck.position;
        var chestAt = chest != null ? chest.position : neck.position;
        while (angle > 0f && Deck != null && !(Clear(angle, headAt, HeadRound) && Clear(angle, chestAt, ChestRound) && ShouldersClear(angle)))
            angle -= 5f;
        if (angle <= 0f) return;
        var turn = Quaternion.AngleAxis(angle, transform.right);
        HeadLeanedBy = BodyPose.Turned(spine.position, turn, headAt) - headAt;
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
        var at = BodyPose.Turned(spine.position, Quaternion.AngleAxis(angle, transform.right), part);
        return Deck.Rig.IntoMast(at, round) <= 0f && Deck.Look.CrossBeamTopOver(at, round) <= at.y;
    }

    void Sit()
    {
        var ahead = BodyPose.SitAhead(resting == Rest.Pose.Lying, transform.up, transform.forward);
        var right = Vector3.Cross(Vector3.up, ahead);
        float seat = hips.position.y - transform.position.y;
        for (int i = 0; i < 2; i++)
        {
            if (upperLeg[i] == null) continue;
            float sign = i == 0 ? -1f : 1f;
            var hip = upperLeg[i].position;
            if (onEdge) Reach(upperLeg[i], lowerLeg[i], foot[i], BodyPose.EdgeFoot(hip, ahead, right, sign, ThighOut, ShinDown), BodyPose.EdgeKnee(ahead));
            else Reach(upperLeg[i], lowerLeg[i], foot[i], OntoBeams(BodyPose.SeatFoot(hips.position, ahead, right, sign, seat, SoleUnder)), BodyPose.SeatKnee(right, sign, ahead));
        }
    }

    void SwimArm(int i, float sign)
    {
        var up = chest.up;
        var right = transform.right * sign;
        var front = Vector3.Cross(transform.right, up);
        Reach(upperArm[i], lowerArm[i], hand[i], BodyPose.SwimArmTo(upperArm[i].position, up, right, front, phase, moving), BodyPose.SwimElbow(right, up, front));
    }

    void SwimLeg(int i, float sign)
    {
        var down = -hips.up;
        var right = transform.right * sign;
        var front = Vector3.Cross(transform.right, hips.up);
        float length = BodyPose.LegLength(upperLeg[i].position, lowerLeg[i].position, foot[i].position);
        var target = BodyPose.SwimLegTo(upperLeg[i].position, down, right, front, length, phase, moving);
        Reach(upperLeg[i], lowerLeg[i], foot[i], target, BodyPose.SwimKnee(down, right, front));
    }

    static void Reach(Transform upper, Transform lower, Transform end, Vector3 to, Vector3 bend)
    {
        if (upper == null || lower == null || end == null) return;
        if (!Finite(to) || !Finite(bend) || !Finite(upper.position) || !Finite(lower.position) || !Finite(end.position))
        {
            Debug.LogError($"REACH not finite: {upper.name} to {to:F3} bending {bend:F3}, from {upper.position:F3} {lower.position:F3} {end.position:F3}");
            return;
        }
        float a = (lower.position - upper.position).magnitude, b = (end.position - lower.position).magnitude;
        var joint = ArmsAndLegs.Joint(upper.position, to, bend, a, b);
        upper.rotation = Quaternion.FromToRotation(lower.position - upper.position, joint - upper.position) * upper.rotation;
        lower.rotation = Quaternion.FromToRotation(end.position - lower.position, to - lower.position) * lower.rotation;
    }

    static bool Finite(Vector3 v) => BodyPose.Finite(v);
}
