using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// The city under the sea's rock, houses and cloths on the card (brief 361): handed over a part a frame, the nearest first, each piece a renderer of its own; as the eye moves, what no line reaches is not drawn and the rest at the fineness its distance asks (DeepPicked), the far shapes throwing the shade for the near ones as well.
public sealed class DeepShown : MonoBehaviour
{
    public const string RockLook = "Deep/Rock", HouseLook = "Deep/House", ClothLook = "Deep/Cloth";
    public const float PicksPast = 0.4f;

    static readonly VertexAttributeDescriptor[] RockLayout =
    {
        new(VertexAttribute.Position), new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4),
        new(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm8, 4),
    };

    static readonly VertexAttributeDescriptor[] HouseLayout =
    {
        new(VertexAttribute.Position), new(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4),
    };

    sealed class Shown
    {
        public DeepPiece piece;
        public MeshRenderer renderer;
        public Vector3 lo, hi;
    }

    readonly List<Shown> all = new(), rides = new();
    readonly List<Mesh> made = new();
    DeepKept kept;
    Material rock, house, cloth;
    Vector3 picked = Vector3.one * 1e6f;
    int box = -1, laid;
    bool plainer;

    public bool Done { get; private set; }

    public IEnumerable<int> Laying(DeepOpened opened, Vector3 bell, Vector3 ship)
    {
        kept = opened.kept;
        (rock, house, cloth) = (Resources.Load<Material>(RockLook), Resources.Load<Material>(HouseLook), Resources.Load<Material>(ClothLook));
        var near = new List<DeepReady>(opened.pieces);
        near.Sort((a, b) => (a.piece.Middle - bell).sqrMagnitude.CompareTo((b.piece.Middle - bell).sqrMagnitude));
        yield return 0;
        foreach (var p in near)
        {
            var foot = p.piece.part == DeepPart.Bell ? bell : p.piece.part == DeepPart.Ship ? ship : Vector3.zero;
            foreach (int _ in Piece(p, foot)) yield return all.Count;
        }
        Done = true;
    }

    IEnumerable<int> Piece(DeepReady p, Vector3 foot)
    {
        var mesh = new Mesh { name = "Deep, " + p.piece.part };
        made.Add(mesh);
        if (p.rock != null)
        {
            mesh.SetVertexBufferParams(p.Corners, RockLayout);
            foreach (int _ in Corners(mesh, p.rock)) yield return _;
        }
        else
        {
            mesh.SetVertexBufferParams(p.Corners, HouseLayout);
            foreach (int _ in Corners(mesh, p.house)) yield return _;
        }
        int faces = p.few?.Length ?? p.many.Length;
        mesh.SetIndexBufferParams(faces, p.few != null ? IndexFormat.UInt16 : IndexFormat.UInt32);
        if (p.few != null) foreach (int _ in Faces(mesh, p.few)) yield return _;
        else foreach (int _ in Faces(mesh, p.many)) yield return _;
        var bounds = new Bounds();
        bounds.SetMinMax(p.piece.lo, p.piece.hi);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, faces) { bounds = bounds, vertexCount = p.Corners }, InParts.Quick);
        mesh.bounds = bounds;
        mesh.UploadMeshData(true);
        Stands(p.piece, mesh, foot);
        p.rock = null;
        p.house = null;
        p.few = null;
        p.many = null;
        yield return 0;
    }

    static IEnumerable<int> Corners<T>(Mesh mesh, T[] corners) where T : struct
    {
        foreach (var (from, count) in HandedOver.Slices(corners.Length, 28))
        {
            mesh.SetVertexBufferData(corners, from, from, count, 0, InParts.Quick);
            yield return 0;
        }
    }

    static IEnumerable<int> Faces<T>(Mesh mesh, T[] faces) where T : struct
    {
        foreach (var (from, count) in HandedOver.Slices(faces.Length, 4))
        {
            mesh.SetIndexBufferData(faces, from, from, count, InParts.Quick);
            yield return 0;
        }
    }

    void Stands(DeepPiece piece, Mesh mesh, Vector3 foot)
    {
        var go = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        go.transform.localPosition = foot;
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = DeepReady.IsRock(piece.part) ? rock : piece.part == DeepPart.Cloth ? cloth : house;
        r.enabled = false;
        var one = new Shown { piece = piece, renderer = r, lo = piece.lo + foot, hi = piece.hi + foot };
        all.Add(one);
        if (piece.part == DeepPart.Bell) rides.Add(one);
    }

    public void Rides(Vector3 at)
    {
        foreach (var s in rides)
        {
            s.renderer.transform.localPosition = at;
            (s.lo, s.hi) = (s.piece.lo + at, s.piece.hi + at);
        }
    }

    public void Picks(Vector3 eye)
    {
        int now = kept.BoxOf(eye);
        bool low = Settings.LowDetail;
        if (now == box && low == plainer && laid == all.Count && (eye - picked).sqrMagnitude < PicksPast * PicksPast) return;
        (box, laid, picked, plainer) = (now, all.Count, eye, low);
        foreach (var s in all)
        {
            float off = DeepPicked.Off(eye, s.lo, s.hi);
            bool drawn = DeepPicked.Drawn(s.piece.part, s.piece.alone, off, low) && kept.Sees(now, s.piece), shades = DeepPicked.Shades(s.piece.part, off, low);
            s.renderer.enabled = drawn || shades;
            s.renderer.shadowCastingMode = !shades ? ShadowCastingMode.Off : drawn ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly;
        }
    }

    void OnDestroy()
    {
        foreach (var m in made) if (m != null) Destroy(m);
    }
}
