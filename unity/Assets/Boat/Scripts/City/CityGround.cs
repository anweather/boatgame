using UnityEngine;

// The city's ground drawn (C38): each of CityPaving's skins made a mesh under the city's root in the building kit's look for its surface (paved streets and squares in stone, lanes in trodden earth), lying on the island's own ground and its collider, so no collider of its own; the quay a plank deck at the plan's freeboard over the sea, solid (a box collider), on piles to the bed.
public static class CityGround
{
    public static KitLook LookOf(CityPaving.Surface s) => s switch
    {
        CityPaving.Surface.Trodden => KitLook.Earth,
        CityPaving.Surface.Planked => KitLook.WornPlank,
        _ => KitLook.Stone,
    };

    static Material Material(KitLook look)
    {
        var kit = BuildingKit.Instance;
        return kit != null && kit.looks.Length > (int)look ? kit.looks[(int)look] : null;
    }

    public static Transform Draw(Transform root, CityPaving.Skin skin)
    {
        var go = new GameObject("City ground, " + skin.surface.ToString().ToLowerInvariant());
        go.transform.SetParent(root, false);
        var mesh = new Mesh { name = go.name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.SetVertices(skin.vertices);
        mesh.SetUVs(0, skin.uvs);
        mesh.SetTriangles(skin.triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = Material(LookOf(skin.surface));
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go.transform;
    }

    public static Transform Quay(Transform root, CityPlan plan, float seaLevel, System.Func<Vector2, float> ground)
    {
        var (from, to) = CityPaving.QuayLine(plan);
        var along = to - from;
        float len = along.magnitude;
        var dir = len > 1e-3f ? along / len : Vector2.up;
        float deck = CityPaving.QuayDeck(seaLevel);
        var quay = new GameObject("Quay").transform;
        quay.SetParent(root, false);
        var mid = (from + to) * 0.5f;
        quay.localPosition = new Vector3(mid.x, deck - CityPaving.QuayThick * 0.5f, mid.y);
        quay.localRotation = Quaternion.LookRotation(new Vector3(dir.x, 0f, dir.y));
        var top = GameObject.CreatePrimitive(PrimitiveType.Cube);
        top.name = "Quay deck";
        top.transform.SetParent(quay, false);
        top.transform.localScale = new Vector3(CityPaving.QuayWide, CityPaving.QuayThick, len);
        var r = top.GetComponent<MeshRenderer>();
        r.sharedMaterial = Material(KitLook.WornPlank);
        foreach (var p in CityPaving.Piles(plan))
        {
            float bed = Mathf.Min(ground(p), seaLevel - 0.5f);
            if (bed > deck - CityPaving.QuayThick - 0.2f) continue;
            var o = root.position;
            BuildingKit.Post(root, new Vector3(p.x + o.x, bed - 0.5f, p.y + o.z), new Vector3(p.x + o.x, deck - CityPaving.QuayThick, p.y + o.z), 0.35f, look: KitLook.Log);
        }
        return quay;
    }
}
