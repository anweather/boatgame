using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The merged village's meshes left out of a picture none of their houses are in (#1647, SquaresBoxed), asked for each camera right before it looks, by where it then stands. Only a mesh that throws no shadow itself is left out (VillageShade throws them all once it is made), for a house behind the eye still shades what is before it. Once read here and by the shade they keep no copy in main memory. From close by all that is solid of them is laid first as depth alone (DepthFirst), so that no wall behind a wall is worked out; not while a mesh of them is put away, for what is not painted may hide nothing.
public sealed class VillageInPicture : MonoBehaviour
{
    readonly Plane[] planes = new Plane[6];
    readonly BoxesSeen looked = new();
    Renderer[] drawn;
    bool[] inPicture;
    SquaresBoxed boxed;
    System.Func<bool> readByOthers;
    readonly List<MeshRenderer> first = new();
    readonly List<Renderer> hiding = new();
    Bounds near;
    bool laid;

    public const float FirstWithin = 40f;

    public static VillageInPicture Make(GameObject village, IReadOnlyList<Renderer> whole, System.Func<bool> readByOthers)
    {
        var made = village.AddComponent<VillageInPicture>();
        made.drawn = new List<Renderer>(whole).ToArray();
        made.inPicture = new bool[whole.Count];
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
        var making = LowWork.Run(() => new SquaresBoxed(meshes));
        while (!making.IsCompleted) yield return null;
        if (making.IsFaulted) Debug.LogException(making.Exception);
        else boxed = making.Result;
        while (!readByOthers()) yield return null;
        foreach (var r in drawn)
        {
            if (r != null) MeshCopies.LetGo(r.GetComponent<MeshFilter>().sharedMesh);
            yield return null;
        }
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
        foreach (var r in drawn)
            if (r != null) r.forceRenderingOff = false;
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
            bool leftOut = !inPicture[k] && r.shadowCastingMode == ShadowCastingMode.Off;
            if (r.forceRenderingOff != leftOut) r.forceRenderingOff = leftOut;
        }
    }
}
