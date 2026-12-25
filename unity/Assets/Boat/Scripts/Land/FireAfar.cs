using UnityEngine;

// A village's light seen from far off on a dark night (-dark-nights), where it had none at a distance: the near village's gathering fire (NearVillageShown) and the great lamp hung over the crown of home's flame tree, higher than every wood round it (HomeVillageLamps): one round glow facing the eye by the home village's own sums (VillageLights), sunk by the world's curve and hidden by the seas before it, so that it dips and comes again. Nothing is made without the switch, and nothing drawn while the fire is out or near.
public sealed class FireAfar : MonoBehaviour
{
    const float SeenFrom = 2700f;

    static readonly int TintId = Shader.PropertyToID("_Tint"), RoundId = Shader.PropertyToID("_Round");

    MeshRenderer drawn;
    Material look;
    MaterialPropertyBlock tint;

    public static FireAfar Hang(Transform under, Vector3 fire, Material flame)
    {
        var go = new GameObject("Fire, afar");
        go.transform.SetParent(under, false);
        go.transform.position = fire;
        var made = go.AddComponent<FireAfar>();
        made.look = new Material(flame) { name = "A fire afar", hideFlags = HideFlags.DontSave };
        made.look.SetFloat(RoundId, 1f);
        made.tint = new MaterialPropertyBlock();
        go.AddComponent<MeshFilter>().sharedMesh = Quad();
        made.drawn = go.AddComponent<MeshRenderer>();
        made.drawn.sharedMaterial = made.look;
        made.drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        made.drawn.enabled = false;
        return made;
    }

    static Mesh Quad()
    {
        var mesh = new Mesh { name = "Fire, afar", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f) });
        mesh.SetUVs(0, new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) });
        mesh.SetColors(new[] { Color.white, Color.white, Color.white, Color.white });
        mesh.SetTriangles(new[] { 0, 2, 1, 1, 2, 3 }, 0);
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100f);
        return mesh;
    }

    public void Show(bool lit, Vector3 fire, Transform eye, Sky sky, float t)
    {
        float far = (eye.position - fire).magnitude, shows = VillageLights.ClearGlow(lit, VillageLights.SeenFrom(SeenFrom, true), far) * sky.ShapeThrough(far) * LightsOverSea.Seen(eye.position, fire);
        drawn.enabled = shows > 0.001f;
        if (!drawn.enabled) return;
        VillageLights.Glow(shows, 0f, 0f, 0f, far, out float up, out float size);
        transform.SetPositionAndRotation(fire + Vector3.up * up, eye.rotation);
        transform.localScale = Vector3.one * VillageLights.Wide(size, far, true);
        tint.SetColor(TintId, VillageLights.GlowColor(shows, t));
        drawn.SetPropertyBlock(tint);
    }

    void OnDestroy()
    {
        if (look != null) Destroy(look);
        if (GetComponent<MeshFilter>() is { sharedMesh: { } mesh }) Destroy(mesh);
    }
}
