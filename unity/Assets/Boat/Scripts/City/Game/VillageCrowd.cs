using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The village's people past a few metres, and everybody's shadow (#149, CrowdMesh, CrowdBake, Boat/Crowd Person): one draw a build however many wear it, each person three rows of numbers and a row of their build's small picture of colours; the whole bodies near by lend it their shadows. What hands hold is one draw a kind of thing. Past CrowdCost.Baked the cities' own plain shapes.
public sealed class VillageCrowd : System.IDisposable
{
    static readonly int nowId = Shader.PropertyToID("_CrowdNow"), wasId = Shader.PropertyToID("_CrowdWas"), whoId = Shader.PropertyToID("_CrowdWho");

    sealed class Build
    {
        public CrowdBake bake;
        public Mesh mesh;
        public Material look;
        public Texture2D frames, colours;
        public int wear;
        public readonly Batch seen = new(), shadows = new();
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

    public VillageCrowd(Shader look, Material things, IReadOnlyDictionary<string, PersonShape> far, IReadOnlyDictionary<string, CrowdBake> bakes, PeopleRows rows, List<LivePerson> people, bool wet = false)
    {
        this.wet = wet;
        this.people = people;
        rowOf = new float[people.Count];
        var wearers = new Dictionary<string, List<int>>();
        for (int i = 0; i < people.Count; i++)
        {
            if (!wearers.TryGetValue(people[i].row.model, out var l)) wearers[people[i].row.model] = l = new List<int>();
            l.Add(i);
        }
        foreach (var kv in wearers)
        {
            var shape = far[kv.Key];
            var b = builds[kv.Key] = new Build { bake = bakes[kv.Key], mesh = Meshed(new CrowdMesh(shape), shape.painted.Count), wear = kv.Value.Count };
            b.frames = new Texture2D(b.bake.Width, b.bake.rows, TextureFormat.RGBAHalf, false, true) { name = kv.Key + " acts", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            b.frames.SetPixelData(b.bake.halves, 0);
            b.frames.Apply(false, true);
            int rowsEach = wet ? 2 : 1;
            var painted = new Color32[shape.painted.Count * kv.Value.Count * rowsEach];
            for (int k = 0; k < kv.Value.Count; k++)
            {
                rows.Squares(people[kv.Value[k]].row, shape).CopyTo(painted, k * shape.painted.Count);
                if (wet) rows.Wet(people[kv.Value[k]].row, shape).CopyTo(painted, (kv.Value.Count + k) * shape.painted.Count);
                rowOf[kv.Value[k]] = (k + 0.5f) / (kv.Value.Count * rowsEach);
            }
            b.colours = new Texture2D(shape.painted.Count, kv.Value.Count * rowsEach, TextureFormat.RGBA32, false) { name = kv.Key + " colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            b.colours.SetPixels32(painted);
            b.colours.Apply(false, true);
            b.look = new Material(look) { name = "Crowd " + kv.Key, enableInstancing = true };
            b.look.SetTexture("_BaseMap", b.colours);
            b.look.SetTexture("_CrowdBones", b.frames);
            b.look.SetVector("_CrowdNeck", b.bake.frame.joints[PersonBones.Neck]);
            b.look.SetFloat("_Smoothness", PersonPart.VillagersGloss);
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

    static Mesh Meshed(CrowdMesh c, int squares)
    {
        var uvs = new Vector2[c.Vertices];
        var bones = new List<Vector4>(c.Vertices);
        var seated = new List<Vector4>(c.Vertices);
        for (int v = 0; v < uvs.Length; v++)
        {
            uvs[v] = new Vector2((c.squares[v] + 0.5f) / squares, c.parts[v] is PersonPiece.Hat or PersonPiece.Band ? 1f : 0f);
            bones.Add(new Vector4(c.first[v], c.second[v], c.share[v], 0f));
            seated.Add(c.seated[v]);
        }
        var m = new Mesh { name = c.name + " in the crowd", vertices = c.points, normals = c.normals, uv = uvs };
        m.SetUVs(3, bones);
        m.SetUVs(4, seated);
        m.triangles = c.triangles;
        m.bounds = new Bounds(Vector3.up, Vector3.one * 3f);
        m.UploadMeshData(true);
        return m;
    }

    public void Stool(LivePost post)
    {
        stool ??= Meshed(PersonThings.StoolOf(post.seat), "Stool");
        stools.Add(Matrix4x4.TRS(post.at, Quaternion.identity, Vector3.one));
    }

    public void Begin()
    {
        foreach (var b in builds.Values)
        {
            b.seen.Clear();
            b.shadows.Clear();
        }
        foreach (var t in things.Values) t.at.Clear();
        plainAt.Clear();
        stools.Clear();
    }

    public void Person(int i, LiveNow n, bool hat) => Put(i, n, hat, builds[people[i].row.model].seen);

    public void Shadow(int i, LiveNow n, bool hat) => Put(i, n, hat, builds[people[i].row.model].shadows);

    void Put(int i, LiveNow n, bool hat, Batch to)
    {
        var p = people[i];
        var one = CrowdDrawn.Of(builds[p.row.model].bake, n, Vector3.up * p.frame.EyeHeight, hat);
        to.at.Add(Matrix4x4.TRS(n.at, n.Turned, Vector3.one));
        to.now.Add(new Vector4(one.now.from, one.now.to, one.now.share, one.share));
        to.was.Add(new Vector4(one.was.from, one.was.to, one.was.share, one.seatUp));
        to.who.Add(new Vector4(rowOf[i] + (wet && n.wet ? 0.5f : 0f), one.headTurn, hat ? 1f : 0f, 0f));
    }

    public void Plain(int i, LiveNow n)
    {
        float tall = people[i].frame.height * (n.act.Seated ? 0.8f : n.act.posture is Posture.Floor or Posture.KneesUp or Posture.Squat or Posture.Kneel or Posture.Curled or Posture.Back ? 0.55f : 1f);
        plainAt.Add(Matrix4x4.TRS(n.at, n.Turned, new Vector3(tall, tall, tall)));
    }

    public void Things(LiveNow n, PersonPose pose)
    {
        if (n.share < 0.5f) return;
        for (int k = 0; k < 2; k++)
        {
            var t = k == 1 ? n.act.other : n.act.thing;
            if (t == PersonThing.None) continue;
            bool net = t == PersonThing.Net;
            if (!things.TryGetValue(t, out var held)) things[t] = held = (Meshed(net ? PersonThings.NetOver(pose) : PersonThings.Of(t), t.ToString()), new List<Matrix4x4>());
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
        if (!things.TryGetValue(t, out var held)) things[t] = held = (Meshed(PersonThings.Of(t), t.ToString()), new List<Matrix4x4>());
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
            Draw(b, b.seen, layer, ShadowCastingMode.On);
            Draw(b, b.shadows, layer, ShadowCastingMode.ShadowsOnly);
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

    static void Draw(Build b, Batch all, int layer, ShadowCastingMode shadows)
    {
        if (all.at.Count == 0) return;
        all.block.SetVectorArray(nowId, Room(all.now, b.wear));
        all.block.SetVectorArray(wasId, Room(all.was, b.wear));
        all.block.SetVectorArray(whoId, Room(all.who, b.wear));
        Many("villagers", new RenderParams(b.look) { layer = layer, receiveShadows = true, shadowCastingMode = shadows, matProps = all.block }, b.mesh, 0, all.at);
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
