using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The people of the city under the sea on the card (brief 361), as the towns' crowd is (VillageCrowd): each build one mesh a level and one picture of its acts, many people in a draw, each six rows of numbers (DeepFolkTold); nobody no line reaches is drawn. Boat/Deep Folk paints them.
public sealed class DeepFolkShown
{
    public const string Look = "Deep/Folk", Beats = "_DEEP_BEATS";
    const int Most = 64;
    const float High = 1.2f, Round = DeepPicked.FolkRound;

    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.SNorm16, 4), new(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.SNorm8, 4), new(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm8, 4),
    };

    static readonly int BonesId = Shader.PropertyToID("_FolkBones"), LooksId = Shader.PropertyToID("_FolkLooks"), NeckId = Shader.PropertyToID("_FolkNeck"), NowId = Shader.PropertyToID("_FolkNow"), WasId = Shader.PropertyToID("_FolkWas"),
        SaysId = Shader.PropertyToID("_FolkSays"), FeelsId = Shader.PropertyToID("_FolkFeels"), TurnsId = Shader.PropertyToID("_FolkTurns"), FlowId = Shader.PropertyToID("_FolkFlow"), BeatsId = Shader.PropertyToID("_FolkBeats");

    sealed class Batch
    {
        public readonly Matrix4x4[] at = new Matrix4x4[Most];
        public readonly Vector4[] now = new Vector4[Most], was = new Vector4[Most], says = new Vector4[Most], feels = new Vector4[Most], turns = new Vector4[Most], flow = new Vector4[Most], beats = new Vector4[Most];
        public readonly MaterialPropertyBlock block = new();
        public DeepWithin within;
        public int many;
    }

    sealed class Build
    {
        public Material look, beating;
        public readonly Mesh[] levels = new Mesh[DeepFolkKept.Levels];
        public readonly Batch[] batches = new Batch[DeepFolkKept.Levels * 4];
    }

    readonly DeepFolkKept folk;
    readonly DeepKept place;
    readonly List<Object> made = new();
    readonly Build[] builds;
    readonly Plane[] sides = new Plane[6];
    readonly int layer;
    readonly bool beats;
    Texture2D looks;
    bool low;

    public int Drawn { get; private set; }

    public DeepFolkShown(DeepFolkKept folk, DeepKept place, int layer, bool beats)
    {
        (this.folk, this.place, this.layer, this.beats) = (folk, place, layer, beats);
        builds = new Build[folk.builds.Length];
    }

    T Made<T>(T o) where T : Object
    {
        made.Add(o);
        return o;
    }

    public IEnumerable<int> Laying()
    {
        looks = Made(new Texture2D(folk.columns, folk.looks.Length / folk.columns / 4, TextureFormat.RGBAFloat, false, true) { name = "The deep's people, their looks", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp });
        looks.SetPixelData(folk.looks, 0);
        looks.Apply(false, true);
        var look = Resources.Load<Material>(Look);
        for (int i = 0; i < builds.Length; i++)
        {
            var from = folk.builds[i];
            var b = new Build { look = Made(new Material(look) { name = "Deep, " + from.name }) };
            for (int k = 0; k < b.batches.Length; k++) b.batches[k] = new Batch();
            var bones = Made(new Texture2D(folk.bones * DeepFolkKept.Texels, from.rows, TextureFormat.RGBAHalf, false, true) { name = from.name + " acts", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp });
            bones.SetPixelData(from.bones, 0);
            bones.Apply(false, true);
            b.look.SetTexture(BonesId, bones);
            b.look.SetTexture(LooksId, looks);
            b.look.SetVector(NeckId, from.neck);
            if (beats) (b.beating = Made(new Material(b.look))).EnableKeyword(Beats);
            yield return i;
            for (int k = 0; k < b.levels.Length; k++)
            {
                b.levels[k] = Meshed(from.name, from.levels[k]);
                yield return i;
            }
            builds[i] = b;
        }
    }

    Mesh Meshed(string name, DeepFolkKept.Level l)
    {
        var m = Made(new Mesh { name = "Deep, " + name });
        m.SetVertexBufferParams(l.corners, Layout);
        m.SetVertexBufferData(l.at, 0, 0, l.at.Length, 0, InParts.Quick);
        m.SetIndexBufferParams(l.ends, IndexFormat.UInt16);
        m.SetIndexBufferData(l.faces, 0, 0, l.faces.Length, InParts.Quick);
        m.subMeshCount = 2;
        var bounds = new Bounds(Vector3.up, Vector3.one * 4f);
        for (int s = 0; s < 2; s++) m.SetSubMesh(s, new SubMeshDescriptor(0, s == 0 ? l.body : l.ends) { bounds = bounds, vertexCount = l.corners }, InParts.Quick);
        m.bounds = bounds;
        m.UploadMeshData(true);
        return m;
    }

    public void Draw(Camera cam, Vector3 eye, DeepTurned lies, List<DeepPerson> about)
    {
        GeometryUtility.CalculateFrustumPlanes(cam, sides);
        int box = place.BoxOf(eye);
        Drawn = 0;
        low = Settings.LowDetail;
        foreach (var p in about)
        {
            var middle = p.now.at + DeepFolk.Turned(p.now) * Vector3.up * High * 0.7f;
            p.shown = p.far < DeepFolk.FolkTo && place.Sees(box, place.BoxOf(middle)) && GeometryUtility.TestPlanesAABB(sides, new Bounds(lies.World(middle), Vector3.one * 2f * Round));
            if (p.shown) Puts(p, lies, lies.World(middle));
        }
        for (int i = 0; i < builds.Length; i++) for (int k = 0; k < builds[i].batches.Length; k++) Hands(builds[i], k);
    }

    void Puts(DeepPerson p, DeepTurned lies, Vector3 middle)
    {
        var from = folk.builds[p.build];
        int k = DeepFolkTold.Level(from, p.far, low) * 2 + (DeepFolkTold.Holds(from, p) ? 1 : 0) + (beats && p.Beats ? DeepFolkKept.Levels * 2 : 0);
        var b = builds[p.build].batches[k];
        var t = DeepFolkTold.Of(from, p);
        var flow = DeepTurned.Way(t.flow);
        int n = b.many++;
        b.within.Take(middle, Round);
        b.at[n] = Matrix4x4.TRS(lies.World(p.now.at), Quaternion.AngleAxis(DeepTurned.Half, Vector3.up) * DeepFolk.Turned(p.now), Vector3.one);
        (b.now[n], b.was[n], b.says[n], b.feels[n], b.turns[n], b.flow[n], b.beats[n]) = (t.now, t.was, t.says, t.feels, t.turns, flow, t.beats);
        if (b.many == Most) Hands(builds[p.build], k);
    }

    void Hands(Build of, int k)
    {
        var b = of.batches[k];
        if (b.many == 0) return;
        b.block.SetVectorArray(NowId, b.now);
        b.block.SetVectorArray(WasId, b.was);
        b.block.SetVectorArray(SaysId, b.says);
        b.block.SetVectorArray(FeelsId, b.feels);
        b.block.SetVectorArray(TurnsId, b.turns);
        b.block.SetVectorArray(FlowId, b.flow);
        bool beating = k >= DeepFolkKept.Levels * 2;
        if (beating) b.block.SetVectorArray(BeatsId, b.beats);
        int level = k % (DeepFolkKept.Levels * 2);
        var how = new RenderParams(beating ? of.beating : of.look) { layer = layer, receiveShadows = true, shadowCastingMode = level < 4 ? ShadowCastingMode.On : ShadowCastingMode.Off, matProps = b.block, worldBounds = new Bounds(b.within.Middle, b.within.Size) };
        DrawsTold.Tell("the deep's people", how, of.levels[level / 2], level % 2, b.many);
        Graphics.RenderMeshInstanced(how, of.levels[level / 2], level % 2, b.at, b.many);
        Drawn += b.many;
        b.many = 0;
        b.within.Clear();
    }

    public void Gone()
    {
        foreach (var o in made) if (o != null) Object.Destroy(o);
    }
}
