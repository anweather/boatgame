using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The water of the city under the sea as the game draws it (brief 361): what the deep's shaders are told each frame (DeepLights), the veil the water lays between the eye and everything (Shaders/DeepVeil.shader), a soft glow at each lamp, and the game's own ball of water put away while the veil stands in for it (Underwater.Veiled).
public sealed class DeepWaterShown : MonoBehaviour
{
    public const string Look = "Deep/Veil";
    public const float SheetPast = 1.4f, SheetWider = 1.2f, Steps = 14f;

    static readonly int GainId = Shader.PropertyToID("_DeepGain"), FedId = Shader.PropertyToID("_DeepFed"), PlaceId = Shader.PropertyToID("_DeepPlace"), AirId = Shader.PropertyToID("_DeepAir"), AirLoId = Shader.PropertyToID("_DeepAirLo"),
        AirSizeId = Shader.PropertyToID("_DeepAirSize"), PocketId = Shader.PropertyToID("_DeepAirPocket"), StepsId = Shader.PropertyToID("_DeepSteps");

    readonly Vector3[] upward = { Vector3.up };
    readonly Color[] sky = new Color[1];
    DeepKept kept;
    DeepSwum body;
    Material veil, halo;
    Mesh halos;
    Texture3D air;
    Transform sheet;
    float opened;

    public void Begin(DeepKept kept, DeepSwum body)
    {
        (this.kept, this.body) = (kept, body);
        air = new Texture3D(kept.airs[0], kept.airs[1], kept.airs[2], TextureFormat.RGBA32, false) { name = "The deep's water", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        air.SetPixelData(kept.air, 0);
        air.Apply(false, true);
        var look = Resources.Load<Material>(Look);
        (veil, halo) = (new Material(look), new Material(look));
        veil.SetShaderPassEnabled("SRPDefaultUnlit", false);
        halo.SetShaderPassEnabled("UniversalForward", false);
        veil.SetTexture(AirId, air);
        veil.SetFloat(StepsId, Steps);
        halo.renderQueue = veil.renderQueue + 1;
        sheet = Quad("The veil of the deep", Resources.GetBuiltinResource<Mesh>("Quad.fbx"), veil);
        halos = Lamps(kept.lamps);
        var lamps = Quad("The lamps' glow", halos, halo);
        lamps.SetParent(transform, false);
        lamps.gameObject.SetActive(true);
    }

    static Transform Quad(string name, Mesh mesh, Material look)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = look;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        go.SetActive(false);
        return go.transform;
    }

    static Mesh Lamps((Vector3 at, Vector3 light)[] lamps)
    {
        var at = new List<Vector3>();
        var colours = new List<Color>();
        var corners = new List<Vector2>();
        var faces = new List<int>();
        foreach (var (p, l) in lamps)
        {
            int f = at.Count;
            for (int i = 0; i < 4; i++)
            {
                at.Add(p);
                colours.Add(new Color(l.x, l.y, l.z, 1f));
                corners.Add(new Vector2((i & 1) * 2 - 1, (i & 2) - 1));
            }
            faces.AddRange(new[] { f, f + 1, f + 2, f + 1, f + 3, f + 2 });
        }
        var m = new Mesh { name = "The lamps' glow" };
        m.SetVertices(at);
        m.SetColors(colours);
        m.SetUVs(0, corners);
        m.SetTriangles(faces, 0);
        m.bounds = new Bounds((DeepRock.Lo + DeepRock.Hi) * 0.5f, DeepRock.Hi - DeepRock.Lo);
        return m;
    }

    public void Shows(Camera cam, float hour)
    {
        var world = cam.transform.position;
        var eye = world - transform.position;
        bool under = SwumPlace.Now != null && SwumPlace.Now.Holds(world);
        Underwater.Veiled = under;
        sheet.gameObject.SetActive(under);
        if (!under) return;
        RenderSettings.ambientProbe.Evaluate(upward, sky);
        var sun = RenderSettings.sun;
        float wants = DeepLights.Opens(kept, eye, cam.transform.forward, sky[0], sun != null ? sun.color.linear * sun.intensity : Color.black, body.Dry, out var whites);
        opened = opened == 0f ? wants : DeepEye.Followed(opened, wants, GameClock.FrameTookSeconds);
        var told = DeepLights.Of(opened, whites, hour, body.Dry, transform.position.y + body.Air.at.y);
        Shader.SetGlobalVector(GainId, told.gain);
        Shader.SetGlobalVector(FedId, told.fed);
        Shader.SetGlobalVector(PlaceId, transform.position);
        veil.SetVector(AirLoId, transform.position + kept.sightLo);
        veil.SetVector(AirSizeId, new Vector3(kept.airs[0], kept.airs[1], kept.airs[2]) * DeepMade.Big);
        veil.SetVector(PocketId, told.pocket);
        Lays(cam);
    }

    void Lays(Camera cam)
    {
        float off = cam.nearClipPlane * SheetPast, high = 2f * off * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * SheetWider;
        sheet.SetPositionAndRotation(cam.transform.position + cam.transform.forward * off, cam.transform.rotation);
        sheet.localScale = new Vector3(high * cam.aspect, high, 1f);
    }

    void OnDestroy()
    {
        Underwater.Veiled = false;
        foreach (Object o in new Object[] { veil, halo, air, halos, sheet != null ? sheet.gameObject : null }) if (o != null) Destroy(o);
    }
}
