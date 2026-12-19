using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The white poles of a view (F08, "with poles"): a white pole of the building kit's material and beside it a block of the island's own ground at 10 m, 100 m, 1 km and 5 km off the eye (with poles-far, F27: at 1, 3 and 6 km, where the world's bend shows), each as wide and as tall to the eye, fanned across the view and standing on the sea; each one's box in the picture said, so tools/views/pole_haze.py can set the haze on a pole against the haze on the land at its distance, and tools/views/pole_bend.py the pole's top against the land's.
public static class ViewPoles
{
    public static readonly float[] Distances = { 10f, 100f, 1000f, 5000f };
    static readonly float[] Bearings = { -22f, -9f, 3f, 14f };
    public static readonly float[] FarDistances = { 1000f, 3000f, 6000f };
    static readonly float[] FarBearings = { -14f, -2f, 10f };
    const float Wide = 0.012f, Tall = 0.05f, Apart = 3f, Rise = 4f, Paint = 0.7f;

    public static GameObject Stand(Transform eye, bool far = false)
    {
        var distances = far ? FarDistances : Distances;
        var bearings = far ? FarBearings : Bearings;
        var all = new GameObject("View poles");
        var white = MaterialFaces.Materials.Coloured(KitLook.Cloth, new Color(Paint, Paint, Paint), false, "View pole white");
        var ground = Islands.Instance != null ? Islands.Instance.material : null;
        var f = eye.forward;
        f.y = 0f;
        f.Normalize();
        for (int i = 0; i < distances.Length; i++)
        {
            float d = distances[i];
            var way = Quaternion.AngleAxis(bearings[i], Vector3.up) * f;
            var side = new Vector3(way.z, 0f, -way.x);
            float wide = Mathf.Max(0.12f, d * Wide), tall = d * Tall + Rise;
            var foot = new Vector3(eye.position.x, 0f, eye.position.z) + way * d;
            Block(all, $"pole {d:0}", white, foot - side * wide * Apart * 0.5f, way, wide, tall);
            if (ground != null) Block(all, $"land {d:0}", ground, foot + side * wide * Apart * 0.5f, way, wide, tall);
        }
        return all;
    }

    static void Block(GameObject all, string name, Material m, Vector3 foot, Vector3 way, float wide, float tall)
    {
        var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = name;
        Object.Destroy(b.GetComponent<Collider>());
        b.transform.SetParent(all.transform, false);
        b.transform.SetPositionAndRotation(foot + Vector3.up * tall * 0.5f, Quaternion.LookRotation(way));
        b.transform.localScale = new Vector3(wide, tall, wide);
        var drawn = b.GetComponent<MeshRenderer>();
        drawn.sharedMaterial = m;
        drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        drawn.receiveShadows = false;
    }

    public static IEnumerable<string> Boxes(GameObject all, Camera cam)
    {
        var inv = CultureInfo.InvariantCulture;
        foreach (Transform b in all.transform)
        {
            var bounds = b.GetComponent<Renderer>().bounds;
            float x0 = 1f, y0 = 1f, x1 = 0f, y1 = 0f;
            for (int c = 0; c < 8; c++)
            {
                var corner = bounds.center + Vector3.Scale(bounds.extents, new Vector3((c & 1) == 0 ? -1f : 1f, (c & 2) == 0 ? -1f : 1f, (c & 4) == 0 ? -1f : 1f));
                var s = cam.WorldToViewportPoint(corner);
                x0 = Mathf.Min(x0, s.x);
                x1 = Mathf.Max(x1, s.x);
                y0 = Mathf.Min(y0, 1f - s.y);
                y1 = Mathf.Max(y1, 1f - s.y);
            }
            float d = Vector3.Distance(cam.transform.position, bounds.center);
            yield return string.Format(inv, "POLE {0} at {1:0} m box {2:0.0000},{3:0.0000},{4:0.0000},{5:0.0000}", b.name, d, x0, y0, x1, y1);
        }
    }
}
