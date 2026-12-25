using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The merged village's meshes left out of a picture none of their houses are in (#1647, SquaresBoxed), asked for each camera right before it looks, by where it then stands. Only a mesh that throws no shadow itself is left out (VillageShade throws them all once it is made), for a house behind the eye still shades what is before it.
public sealed class VillageInPicture : MonoBehaviour
{
    readonly Plane[] planes = new Plane[6];
    readonly BoxesSeen looked = new();
    Renderer[] drawn;
    bool[] inPicture;
    SquaresBoxed boxed;

    public static VillageInPicture Make(GameObject village, IReadOnlyList<Renderer> whole)
    {
        var made = village.AddComponent<VillageInPicture>();
        made.drawn = new List<Renderer>(whole).ToArray();
        made.inPicture = new bool[whole.Count];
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
            yield return null;
        }
        var making = LowWork.Run(() => new SquaresBoxed(meshes));
        while (!making.IsCompleted) yield return null;
        if (making.IsFaulted) Debug.LogException(making.Exception);
        else boxed = making.Result;
    }

    void OnEnable() => RenderPipelineManager.beginCameraRendering += Look;

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= Look;
        if (drawn == null) return;
        foreach (var r in drawn)
            if (r != null) r.forceRenderingOff = false;
    }

    void Look(ScriptableRenderContext context, Camera cam)
    {
        if (boxed == null) return;
        GeometryUtility.CalculateFrustumPlanes(cam.cullingMatrix * transform.localToWorldMatrix, planes);
        for (int k = 0; k < planes.Length; k++) looked.Plane(k, planes[k].normal, planes[k].distance);
        boxed.Look(looked, transform.InverseTransformPoint(cam.transform.position), inPicture);
        for (int k = 0; k < drawn.Length; k++)
        {
            var r = drawn[k];
            if (r == null) continue;
            bool leftOut = !inPicture[k] && r.shadowCastingMode == ShadowCastingMode.Off;
            if (r.forceRenderingOff != leftOut) r.forceRenderingOff = leftOut;
        }
    }
}
