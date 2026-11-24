// What one's own eyes see of one's own body this frame (B84, in Play mode): rays through a grid over the view from the camera's near plane, each to the first face of one's own body or of a thing near the eyes (not a boat's: a sail is drawn from both sides). "into the wrap": the ray went down through the wrap's open top, or met its inner face or something inside it; "inside": the face it met faces away (the inside of a limb, an arm band drawn from both sides, or a thing, or the near plane cutting through it); "body": it met one's own body at all (arms and legs in view); "near": how close the nearest of those faces is to the eyes (m); "in something": a collider within 0.12 m of the eyes (as the scripted run's "view in something").
//   unity command eval --result-only -- "$(cat tools/measure/play/own-view.cs)"
var s = Sailor.Mine;
var cam = UnityEngine.Camera.main;
var inv = System.Globalization.CultureInfo.InvariantCulture;
if (s == null || cam == null || s.Robot == null || !s.Robot.gameObject.activeInHierarchy) return "no body";
const int across = 64, down = 36;
var eye = cam.transform.position;
var tris = new System.Collections.Generic.List<UnityEngine.Vector3>();
var owner = new System.Collections.Generic.List<int>();
var parts = new System.Collections.Generic.List<(UnityEngine.Transform at, bool body, bool wrap, float top, float foot, float high)>();
var oneSided = new System.Collections.Generic.HashSet<int>();
void AddMesh(UnityEngine.Mesh mesh, UnityEngine.Matrix4x4 m, int part, bool outwardOnly = false)
{
    var v = mesh.vertices;
    var t = mesh.triangles;
    var w = new UnityEngine.Vector3[v.Length];
    for (int i = 0; i < v.Length; i++) w[i] = m.MultiplyPoint3x4(v[i]);
    for (int i = 0; i < t.Length; i += 3) { if (outwardOnly && i / 3 % 4 >= 2) continue; tris.Add(w[t[i]]); tris.Add(w[t[i + 1]]); tris.Add(w[t[i + 2]]); owner.Add(part); }
}
bool Drawn(UnityEngine.Renderer r) => r.enabled && r.gameObject.activeInHierarchy && r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly && (cam.cullingMask & (1 << r.gameObject.layer)) != 0;
var baked = new UnityEngine.Mesh();
foreach (var r in s.Robot.GetComponentsInChildren<UnityEngine.Renderer>())
{
    if (!Drawn(r)) continue;
    if (r is UnityEngine.SkinnedMeshRenderer sk)
    {
        sk.BakeMesh(baked, true);
        parts.Add((sk.transform, true, false, 0f, 0f, 0f));
        AddMesh(baked, UnityEngine.Matrix4x4.TRS(sk.transform.position, sk.transform.rotation, UnityEngine.Vector3.one), parts.Count - 1);
    }
    else if (r is UnityEngine.MeshRenderer mr && mr.GetComponent<UnityEngine.MeshFilter>() is UnityEngine.MeshFilter f && f.sharedMesh != null && f.sharedMesh.isReadable)
    {
        bool tube = f.sharedMesh.name == "Tube";
        var mv = f.sharedMesh.vertices;
        parts.Add((r.transform, true, tube, tube ? new UnityEngine.Vector2(mv[0].x, mv[0].z).magnitude : 0f, tube ? new UnityEngine.Vector2(mv[1].x, mv[1].z).magnitude : 0f, tube ? -mv[1].y : 0f));
        if (tube && f.sharedMesh.triangles.Length / 3 == f.sharedMesh.vertexCount - 2) oneSided.Add(parts.Count - 1);
        AddMesh(f.sharedMesh, r.transform.localToWorldMatrix, parts.Count - 1, tube && !oneSided.Contains(parts.Count - 1));
    }
}
UnityEngine.Object.Destroy(baked);
foreach (var f in UnityEngine.Object.FindObjectsByType<UnityEngine.MeshFilter>(UnityEngine.FindObjectsSortMode.None))
{
    var r = f.GetComponent<UnityEngine.MeshRenderer>();
    if (r == null || !Drawn(r) || f.sharedMesh == null || !f.sharedMesh.isReadable || r.transform.IsChildOf(s.Robot.transform) || r.GetComponentInParent<Boat>() != null) continue;
    var b = r.bounds;
    if (b.size.magnitude > 8f || b.SqrDistance(eye) > 0.6f * 0.6f) continue;
    parts.Add((r.transform, false, false, 0f, 0f, 0f));
    AddMesh(f.sharedMesh, r.transform.localToWorldMatrix, parts.Count - 1);
}
int wrapPart = parts.FindIndex(p => p.at.name == "Wrap");
bool InWrap(UnityEngine.Vector3 p)
{
    if (wrapPart < 0) return false;
    var w = parts[wrapPart];
    var l = w.at.InverseTransformPoint(p);
    if (l.y > 0f || l.y < -w.high) return false;
    return new UnityEngine.Vector2(l.x, l.z).magnitude < UnityEngine.Mathf.Lerp(w.top, w.foot, -l.y / w.high) - 0.005f;
}
int into = 0, inside = 0, body = 0, things = 0, rays = across * down;
float nearest = float.MaxValue;
var why = new System.Collections.Generic.Dictionary<string, int>();
for (int j = 0; j < down; j++)
    for (int i = 0; i < across; i++)
    {
        var ray = cam.ViewportPointToRay(new UnityEngine.Vector3((i + 0.5f) / across, (j + 0.5f) / down, 0f));
        var o = ray.origin;
        var d = ray.direction;
        float best = float.MaxValue;
        int hit = -1;
        bool away = false;
        for (int k = 0, n = owner.Count; k < n; k++)
        {
            var a = tris[k * 3];
            var e1 = tris[k * 3 + 1] - a;
            var e2 = tris[k * 3 + 2] - a;
            var pv = UnityEngine.Vector3.Cross(d, e2);
            float det = UnityEngine.Vector3.Dot(e1, pv);
            if (det > -1e-9f && det < 1e-9f) continue;
            float inv1 = 1f / det;
            var tv = o - a;
            float u = UnityEngine.Vector3.Dot(tv, pv) * inv1;
            if (u < 0f || u > 1f) continue;
            var qv = UnityEngine.Vector3.Cross(tv, e1);
            float v = UnityEngine.Vector3.Dot(d, qv) * inv1;
            if (v < 0f || u + v > 1f) continue;
            float t = UnityEngine.Vector3.Dot(e2, qv) * inv1;
            if (t <= 0f) continue;
            bool facesAway = UnityEngine.Vector3.Dot(UnityEngine.Vector3.Cross(e1, e2), d) > 0f;
            if (facesAway && oneSided.Contains(owner[k])) continue;
            if (t < best - 1e-4f) { best = t; hit = k; away = facesAway; }
            else if (t < best + 1e-4f && !facesAway) away = false;
        }
        if (wrapPart >= 0)
        {
            var w = parts[wrapPart];
            var lo = w.at.InverseTransformPoint(o);
            var ld = w.at.InverseTransformVector(d);
            float tTop = ld.y < -1e-6f ? -lo.y / ld.y : -1f;
            var across0 = lo + ld * tTop;
            if (tTop > 0f && (hit < 0 || tTop < best - 1e-4f) && new UnityEngine.Vector2(across0.x, across0.z).magnitude < w.top - 0.005f)
            {
                into++;
                why["down the wrap's open top"] = why.TryGetValue("down the wrap's open top", out int c3) ? c3 + 1 : 1;
                if (hit >= 0 && parts[owner[hit]].body) body++;
                continue;
            }
        }
        if (hit < 0) continue;
        var part = parts[owner[hit]];
        var at = o + d * best;
        nearest = UnityEngine.Mathf.Min(nearest, (at - eye).magnitude);
        if (part.body) body++; else things++;
        string what = part.at.name;
        if (part.wrap && !oneSided.Contains(owner[hit]))
        {
            if (away)
            {
                if (what == "Wrap") into++; else inside++;
                why["inside " + what] = why.TryGetValue("inside " + what, out int c0) ? c0 + 1 : 1;
            }
        }
        else if (part.body && InWrap(at)) { into++; why["in the wrap: " + what] = why.TryGetValue("in the wrap: " + what, out int c1) ? c1 + 1 : 1; }
        else if (away) { inside++; why["inside " + what] = why.TryGetValue("inside " + what, out int c2) ? c2 + 1 : 1; }
    }
var worst = string.Join(", ", System.Linq.Enumerable.Select(System.Linq.Enumerable.Take(System.Linq.Enumerable.OrderByDescending(why, w => w.Value), 3), w => w.Key + " " + w.Value));
var solid = new UnityEngine.Collider[8];
int touching = UnityEngine.Physics.OverlapSphereNonAlloc(eye, 0.12f, solid, ~0, UnityEngine.QueryTriggerInteraction.Ignore);
return string.Format(inv, "into the wrap {0:0.00}% | inside {1:0.00}% | body {2:0.0}% | things {3:0.0}% | near {4:0.000} m | pitch {5:0} | in something {6} | {7}",
    100f * into / rays, 100f * inside / rays, 100f * body / rays, 100f * things / rays, nearest == float.MaxValue ? -1f : nearest, s.Pitch, touching > 0 ? solid[0].name : "no", worst == "" ? "clear" : worst);
