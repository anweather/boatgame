using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The village's people past a few metres, and everybody's shadow (#149, CrowdMesh, CrowdBake, Boat/Crowd Person): one draw a build however many wear it, each person three rows of numbers and a row of their build's small picture of colours; the whole bodies near by lend it their shadows; past those a person's shade is thrown by a third of their triangles, the mesh's second part (602, CrowdMesh.shade). What hands hold is one draw a kind of thing. Past CityFolk.MiddleTo a build that has a lighter figure (CrowdPacked.lighter, LighterFolk) is drawn as that, and past CrowdCost.Baked as the lightest in its own clothes; one that has none, as the cities' own plain shape.
public sealed class VillageCrowd : System.IDisposable
{
    static readonly int nowId = Shader.PropertyToID("_CrowdNow"), wasId = Shader.PropertyToID("_CrowdWas"), whoId = Shader.PropertyToID("_CrowdWho");

    sealed class Build
    {
        public CrowdBake bake;
        public CrowdPacked packed;
        public Mesh mesh;
        public Material look;
        public Texture2D frames, colours;
        public int wear;
        public readonly Batch seen = new(), shadeless = new(), shadows = new(), farther = new(), less = new(), lessShadeless = new(), afar = new();
        public Mesh[] lighter = new Mesh[0];

        public void Clear()
        {
            seen.Clear();
            shadeless.Clear();
            shadows.Clear();
            farther.Clear();
            less.Clear();
            lessShadeless.Clear();
            afar.Clear();
        }

        public IEnumerable<Batch> All
        {
            get
            {
                yield return seen;
                yield return shadeless;
                yield return shadows;
                yield return farther;
                yield return less;
                yield return lessShadeless;
                yield return afar;
            }
        }
    }

    sealed class Batch
    {
        public readonly List<Matrix4x4> at = new();
        public readonly List<Vector4> now = new(), was = new(), who = new();
        public readonly MaterialPropertyBlock block = new();

        public void Clear()
        {
            at.Clear();
            now.Clear();
            was.Clear();
            who.Clear();
        }
    }

    readonly Dictionary<string, Build> builds = new();
    readonly List<LivePerson> people;
    readonly float[] rowOf;
    readonly bool wet;
    readonly Dictionary<PersonThing, (Mesh mesh, List<Matrix4x4> at)> things = new();
    readonly Material thingLook, plainSkin, plainCloth;
    readonly Mesh plain;
    readonly Texture2D thingColours, skinColour, clothColour;
    readonly List<Matrix4x4> plainAt = new(), stools = new();
    Mesh stool;

    public VillageCrowd(Shader look, Material things, IReadOnlyDictionary<string, CrowdPacked> packed, IReadOnlyDictionary<string, CrowdBake> bakes, List<LivePerson> people, bool wet = false)
    {
        this.wet = wet;
        this.people = people;
        rowOf = new float[people.Count];
        foreach (var kv in packed)
        {
            var b = builds[kv.Key] = new Build { bake = bakes[kv.Key], packed = kv.Value, wear = kv.Value.wearers.Length };
            for (int k = 0; k < b.wear; k++) rowOf[kv.Value.wearers[k]] = kv.Value.RowOf(k);
            turns.Put(kv.Key, new System.Action[] { () => Shaped(b), () => Framed(b, kv.Key), () => Coloured(b, kv.Key, look) });
        }
        thingLook = new Material(things) { name = "What villagers hold", enableInstancing = true };
        thingLook.SetTexture("_BaseMap", thingColours = Squares(PersonThings.Colours));
        plain = PeopleShapes.Far("Villager far");
        plainSkin = new Material(things) { name = "Villager far skin", enableInstancing = true };
        plainCloth = new Material(things) { name = "Villager far cloth", enableInstancing = true };
        plainSkin.SetTexture("_BaseMap", skinColour = Squares(new Color32[] { Swatches.Of(Substance.Skin).colour }));
        plainCloth.SetTexture("_BaseMap", clothColour = Squares(new Color32[] { Swatches.Of(Substance.Cloth).colour }));
        foreach (var m in new[] { thingLook, plainSkin, plainCloth }) m.SetFloat("_Smoothness", PersonPart.VillagersGloss);
    }

    readonly TurnsAhead turns = new();
    int shapedIn = -1;

    public bool Waits => turns.Waiting > 0;

    public void Step() => turns.Step();

    public bool Whole(int i) => turns.Done(people[i].row.model);

    bool MayShape()
    {
        if (GameClock.Scripted) return true;
        if (shapedIn == GameClock.Frame) return false;
        shapedIn = GameClock.Frame;
        return true;
    }

    static void Framed(Build b, string name)
    {
        b.frames = new Texture2D(b.bake.Width, b.bake.rows, TextureFormat.RGBAHalf, false, true) { name = name + " acts", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        b.frames.SetPixelData(b.bake.halves, 0);
        b.frames.Apply(false, true);
    }

    static void Coloured(Build b, string name, Shader look)
    {
        b.colours = new Texture2D(b.packed.wide, b.packed.high, TextureFormat.RGBA32, false) { name = name + " colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        b.colours.SetPixels32(b.packed.colours);
        b.colours.Apply(false, true);
        b.look = new Material(look) { name = "Crowd " + name, enableInstancing = true };
        b.look.SetTexture("_BaseMap", b.colours);
        b.look.SetTexture("_CrowdBones", b.frames);
        b.look.SetVector("_CrowdNeck", b.bake.frame.joints[PersonBones.Neck]);
        b.look.SetFloat("_Smoothness", PersonPart.VillagersGloss);
        b.packed = null;
    }

    static void Shaped(Build b)
    {
        var p = b.packed;
        b.mesh = Meshed(new CrowdPacked.Lighter { mesh = p.mesh, painted = p.painted, bones = p.bones, seated = p.seated });
        b.lighter = System.Array.ConvertAll(p.lighter, Meshed);
    }

    static Mesh Meshed(CrowdPacked.Lighter p)
    {
        var m = new Mesh { name = p.mesh.name + " in the crowd", vertices = p.mesh.points, normals = p.mesh.normals, uv = p.painted };
        m.SetUVs(3, p.bones);
        m.SetUVs(4, p.seated);
        m.subMeshCount = 2;
        m.SetTriangles(p.mesh.triangles, 0);
        m.SetTriangles(p.mesh.shade, 1);
        m.bounds = new Bounds(Vector3.up, Vector3.one * 3f);
        m.UploadMeshData(true);
        return m;
    }

    public void Stool(LivePost post)
    {
        if (stool == null && !MayShape()) return;
        stool ??= Meshed(PersonThings.StoolOf(post.seat), "Stool");
        stools.Add(Matrix4x4.TRS(post.at, Quaternion.identity, Vector3.one));
    }

    public void Begin()
    {
        foreach (var b in builds.Values)
        {
            b.Clear();
        }
        foreach (var t in things.Values) t.at.Clear();
        plainAt.Clear();
        stools.Clear();
    }

    readonly HashSet<int> lessens = new();

    bool Less(int i, Build b, float metres)
    {
        if (b.lighter.Length == 0 || metres < CityFolk.MiddleTo * (lessens.Contains(i) ? 1f - CityFolk.Slack : 1f + CityFolk.Slack))
        {
            lessens.Remove(i);
            return false;
        }
        lessens.Add(i);
        return true;
    }

    public void Person(int i, LiveNow n, bool hat, float metres, bool shades = true)
    {
        var b = builds[people[i].row.model];
        if (metres > CrowdCost.Baked && b.lighter.Length > 1) Put(i, n, hat, b.afar);
        else if (Less(i, b, metres)) Put(i, n, hat, shades ? b.less : b.lessShadeless);
        else Put(i, n, hat, !shades ? b.shadeless : metres < CrowdCost.Near ? b.seen : b.farther);
    }

    public void Shadow(int i, LiveNow n, bool hat) => Put(i, n, hat, builds[people[i].row.model].shadows);

    void Put(int i, LiveNow n, bool hat, Batch to)
    {
        if (!Whole(i)) return;
        var p = people[i];
        var one = CrowdDrawn.Of(builds[p.row.model].bake, n, Vector3.up * p.frame.EyeHeight, hat);
        to.at.Add(Matrix4x4.TRS(n.at, n.Turned, Vector3.one));
        to.now.Add(new Vector4(one.now.from, one.now.to, one.now.share, one.share));
        to.was.Add(new Vector4(one.was.from, one.was.to, one.was.share, one.seatUp));
        to.who.Add(new Vector4(rowOf[i] + (wet && n.wet ? 0.5f : 0f), one.headTurn, hat ? 1f : 0f, 0f));
    }

    public void Plain(int i, LiveNow n)
    {
        var b = builds[people[i].row.model];
        if (Whole(i) && b.lighter.Length > 1)
        {
            Put(i, n, true, b.afar);
            return;
        }
        float tall = people[i].frame.height * (n.act.Seated ? 0.8f : n.act.posture is Posture.Floor or Posture.KneesUp or Posture.Squat or Posture.Kneel or Posture.Curled or Posture.Back ? 0.55f : 1f);
        plainAt.Add(Matrix4x4.TRS(n.at, n.Turned, new Vector3(tall, tall, tall)));
    }

    public void Things(LiveNow n, PersonPose pose)
    {
        if (n.share < 0.5f && !n.KeepsHold) return;
        for (int k = 0; k < 2; k++)
        {
            var t = k == 1 ? n.act.other : n.act.thing;
            if (t == PersonThing.None) continue;
            bool net = t == PersonThing.Net;
            if (!things.TryGetValue(t, out var held) && !MayShape()) continue;
            if (held.mesh == null) things[t] = held = (Meshed(net ? PersonThings.NetOver(pose) : PersonThings.Of(t), t.ToString()), new List<Matrix4x4>());
            var by = n.Turned;
            if (net)
            {
                held.at.Add(Matrix4x4.TRS(n.at, by, Vector3.one));
                continue;
            }
            var (at, turn) = PersonThings.At(t, pose, n.act, k == 1);
            held.at.Add(Matrix4x4.TRS(n.at + by * at, by * turn, Vector3.one * pose.frame.share));
        }
    }

    public void Lies(PersonThing t, Vector3 at, Quaternion turn, float size = 1f)
    {
        if (!things.TryGetValue(t, out var held) && !MayShape()) return;
        if (held.mesh == null) things[t] = held = (Meshed(PersonThings.Of(t), t.ToString()), new List<Matrix4x4>());
        held.at.Add(Matrix4x4.TRS(at, turn, Vector3.one * size));
    }

    static Texture2D Squares(Color32[] colours)
    {
        var t = new Texture2D(colours.Length, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        t.SetPixels32(colours);
        t.Apply(false, true);
        return t;
    }

    static Mesh Meshed(HeldShape s, string name)
    {
        var m = new Mesh { name = name };
        m.SetVertices(s.points);
        m.SetNormals(s.normals);
        var uvs = new Vector2[s.points.Count];
        for (int i = 0; i < uvs.Length; i++) uvs[i] = new Vector2((System.Array.IndexOf(PersonThings.Colours, s.colours[i]) + 0.5f) / PersonThings.Colours.Length, 0.5f);
        m.uv = uvs;
        var triangles = new int[s.points.Count];
        for (int i = 0; i < triangles.Length; i++) triangles[i] = i;
        m.triangles = triangles;
        m.RecalculateBounds();
        return m;
    }

    public void Draw(int layer)
    {
        foreach (var b in builds.Values)
        {
            Draw(b, b.mesh, b.seen, layer, ShadowCastingMode.On);
            Draw(b, b.mesh, b.shadeless, layer, ShadowCastingMode.Off);
            Draw(b, b.mesh, b.shadows, layer, ShadowCastingMode.ShadowsOnly);
            Draw(b, b.mesh, b.farther, layer, ShadowCastingMode.Off);
            Draw(b, b.mesh, b.farther, layer, ShadowCastingMode.ShadowsOnly, 1);
            if (b.lighter.Length < 2) continue;
            Draw(b, b.lighter[0], b.less, layer, ShadowCastingMode.On);
            Draw(b, b.lighter[0], b.lessShadeless, layer, ShadowCastingMode.Off);
            Draw(b, b.lighter[1], b.afar, layer, ShadowCastingMode.Off);
        }
        foreach (var t in things.Values)
            Many("what villagers hold", new RenderParams(thingLook) { layer = layer, receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off }, t.mesh, 0, t.at);
        Many("what villagers hold", new RenderParams(thingLook) { layer = layer, receiveShadows = true }, stool, 0, stools);
        if (plainAt.Count == 0) return;
        for (int part = 0; part < PeopleShapes.Parts; part++)
            if (plain.GetIndexCount(part) > 0) Many("villagers afar", new RenderParams(part == PeopleShapes.Skin ? plainSkin : plainCloth) { layer = layer, receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off }, plain, part, plainAt);
    }

    static void Many(string kind, RenderParams rp, Mesh mesh, int part, List<Matrix4x4> at)
    {
        if (at.Count == 0) return;
        DrawsTold.Tell(kind, rp, mesh, part, at);
        Graphics.RenderMeshInstanced(rp, mesh, part, at);
    }

    static void Draw(Build b, Mesh mesh, Batch all, int layer, ShadowCastingMode shadows, int part = 0)
    {
        if (all.at.Count == 0) return;
        all.block.SetVectorArray(nowId, Room(all.now, b.wear));
        all.block.SetVectorArray(wasId, Room(all.was, b.wear));
        all.block.SetVectorArray(whoId, Room(all.who, b.wear));
        Many("villagers", new RenderParams(b.look) { layer = layer, receiveShadows = true, shadowCastingMode = shadows, matProps = all.block }, mesh, part, all.at);
    }

    static List<Vector4> Room(List<Vector4> of, int most)
    {
        while (of.Count < most) of.Add(Vector4.zero);
        return of;
    }

    public void Dispose()
    {
        foreach (var b in builds.Values)
        {
            Object.Destroy(b.mesh);
            foreach (var m in b.lighter) Object.Destroy(m);
            Object.Destroy(b.look);
            Object.Destroy(b.frames);
            Object.Destroy(b.colours);
        }
        foreach (var t in things.Values) Object.Destroy(t.mesh);
        Object.Destroy(stool);
        Object.Destroy(plain);
        Object.Destroy(plainSkin);
        Object.Destroy(thingColours);
        Object.Destroy(skinColour);
        Object.Destroy(clothColour);
        Object.Destroy(plainCloth);
        Object.Destroy(thingLook);
        builds.Clear();
    }
}
