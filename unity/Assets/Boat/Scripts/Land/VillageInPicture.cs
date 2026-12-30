using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The merged village's meshes left out of a picture none of their houses are in (#1647, SquaresBoxed), asked for each camera right before it looks, by where it then stands. Of a mesh that is in it only the stretch of its list with something in the picture is handed over (602, SquaresBoxed.Ring), once its list is written in that order and where this card takes a mesh's window moved without a copy (TrisOnTheCard). Only a mesh that throws no shadow itself is left out (VillageShade throws them all once it is made), for a house behind the eye still shades what is before it. Once read here and by the shade they keep no copy in main memory. From close by all that is solid of them is laid first as depth alone (DepthFirst), so that no wall behind a wall is worked out; not while a mesh of them is put away, for what is not painted may hide nothing.
public sealed class VillageInPicture : MonoBehaviour
{
    readonly Plane[] planes = new Plane[6];
    readonly BoxesSeen looked = new();
    Renderer[] drawn;
    (int from, int count)[] inPicture, handed;
    bool ringed;
    SquaresBoxed boxed;
    System.Func<bool> readByOthers;
    readonly List<MeshRenderer> first = new();
    readonly List<Renderer> hiding = new();
    Bounds near;
    bool laid;

    public const float FirstWithin = 40f;
    public const string WholeFlag = "-village-whole";
    static readonly bool Whole = CommandLine.Has(WholeFlag);

    public static VillageInPicture Make(GameObject village, IReadOnlyList<Renderer> whole, System.Func<bool> readByOthers)
    {
        var made = village.AddComponent<VillageInPicture>();
        made.drawn = new List<Renderer>(whole).ToArray();
        made.inPicture = new (int, int)[whole.Count];
        made.handed = new (int, int)[whole.Count];
        made.readByOthers = readByOthers;
        made.StartCoroutine(made.Boxed());
        return made;
    }

    IEnumerator Boxed()
    {
        var meshes = new List<(Vector3[], int[])>();
        foreach (var r in drawn)
        {
            var mesh = r.GetComponent<MeshFilter>().sharedMesh;
            meshes.Add((mesh.vertices, mesh.triangles));
            if (near.size == Vector3.zero) near = mesh.bounds;
            near.Encapsulate(mesh.bounds);
            yield return null;
        }
        var making = LowWork.Run(() => new SquaresBoxed(meshes, near.center));
        while (!making.IsCompleted) yield return null;
        if (making.IsFaulted) Debug.LogException(making.Exception);
        else boxed = making.Result;
        while (!readByOthers()) yield return null;
        foreach (var r in drawn)
        {
            if (r != null) InARing(r.GetComponent<MeshFilter>().sharedMesh, System.Array.IndexOf(drawn, r));
            yield return null;
        }
        ringed = !Whole && boxed != null && TrisOnTheCard.Works;
        if (!DepthFirst.Pays) yield break;
        List<(IReadOnlyList<Vector3>, IReadOnlyList<int>)> once = new(), both = new();
        for (int k = 0; k < drawn.Length; k++)
        {
            if (drawn[k] == null || !DepthFirst.Hides(drawn[k].sharedMaterial)) continue;
            (DepthFirst.BothSides(drawn[k].sharedMaterial) ? both : once).Add(meshes[k]);
            hiding.Add(drawn[k]);
        }
        var laying = LowWork.Run(() => new[] { new SolidSquares(once), new SolidSquares(both) });
        while (!laying.IsCompleted) yield return null;
        if (laying.IsFaulted)
        {
            Debug.LogException(laying.Exception);
            yield break;
        }
        for (int side = 0; side < 2; side++)
            foreach (var square in laying.Result[side].squares)
            {
                if (DepthFirst.Hung(transform, square, side == 1) is { } r)
                {
                    r.forceRenderingOff = true;
                    first.Add(r);
                }
                yield return null;
            }
        laid = true;
    }

    void InARing(Mesh mesh, int k)
    {
        if (boxed != null && TrisOnTheCard.Works && boxed.Whole(k) > 0)
        {
            var ring = boxed.Ring(k);
            mesh.SetIndexBufferParams(ring.Length, IndexFormat.UInt32);
            mesh.SetIndexBufferData(ring, 0, 0, ring.Length, TrisOnTheCard.Quick);
            mesh.subMeshCount = 1;
            Window(mesh, handed[k] = (0, boxed.Whole(k)));
        }
        boxed?.LetGo(k);
        MeshCopies.LetGo(mesh);
    }

    static void Window(Mesh mesh, (int from, int count) of) => mesh.SetSubMesh(0, new SubMeshDescriptor(of.from, of.count) { bounds = mesh.bounds, vertexCount = mesh.vertexCount }, TrisOnTheCard.Quick);

    void Hand(int k, (int from, int count) of)
    {
        if (handed[k] == of) return;
        handed[k] = of;
        Window(drawn[k].GetComponent<MeshFilter>().sharedMesh, of);
    }

    void OnDestroy() => DepthFirst.Drop(first);

    bool AllPainted()
    {
        foreach (var r in hiding)
            if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) return false;
        return true;
    }

    void LayFirst(Vector3 eye)
    {
        if (!laid) return;
        bool off = near.SqrDistance(eye) > FirstWithin * FirstWithin || !AllPainted();
        foreach (var r in first)
            if (r.forceRenderingOff != off) r.forceRenderingOff = off;
    }

    void OnEnable() => RenderPipelineManager.beginCameraRendering += Look;

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= Look;
        if (drawn == null) return;
        for (int k = 0; k < drawn.Length; k++)
        {
            if (drawn[k] == null) continue;
            drawn[k].forceRenderingOff = false;
            if (ringed && boxed.Whole(k) > 0) Hand(k, (0, boxed.Whole(k)));
        }
        foreach (var r in first)
            if (r != null) r.forceRenderingOff = true;
    }

    void Look(ScriptableRenderContext context, Camera cam)
    {
        if (boxed == null) return;
        GeometryUtility.CalculateFrustumPlanes(cam.cullingMatrix * transform.localToWorldMatrix, planes);
        for (int k = 0; k < planes.Length; k++) looked.Plane(k, planes[k].normal, planes[k].distance);
        var eye = transform.InverseTransformPoint(cam.transform.position);
        LayFirst(eye);
        boxed.Look(looked, eye, inPicture);
        for (int k = 0; k < drawn.Length; k++)
        {
            var r = drawn[k];
            if (r == null) continue;
            bool shades = r.shadowCastingMode != ShadowCastingMode.Off, leftOut = inPicture[k].count == 0 && !shades;
            if (r.forceRenderingOff != leftOut) r.forceRenderingOff = leftOut;
            if (ringed && !leftOut && boxed.Whole(k) > 0) Hand(k, shades ? (0, boxed.Whole(k)) : inPicture[k]);
        }
    }
}
