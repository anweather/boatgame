using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The water of the city under the sea as the game draws it (brief 361): what the deep's shaders are told each frame (DeepLights), the veil the water lays between the eye and everything (Shaders/DeepVeil.shader), a soft glow at each lamp, and the game's own ball of water put away while the veil stands in for it (Underwater.Veiled).
public sealed class DeepWaterShown : MonoBehaviour
{
    public const string Look = "Deep/Veil", BellLook = "Deep/Bell";
    const int Sides = 40;
    const float LampOver = 1.2f;
    public const float SheetPast = 1.4f, SheetWider = 1.2f;

    static readonly int GainId = Shader.PropertyToID("_DeepGain"), FedId = Shader.PropertyToID("_DeepFed"), PlaceId = Shader.PropertyToID("_DeepPlace"), AirId = Shader.PropertyToID("_DeepAir"), AirLoId = Shader.PropertyToID("_DeepAirLo"),
        AirSizeId = Shader.PropertyToID("_DeepAirSize"), PocketId = Shader.PropertyToID("_DeepAirPocket"), StepsId = Shader.PropertyToID("_DeepSteps"), LampId = Shader.PropertyToID("_DeepLampHere"), SkyId = Shader.PropertyToID("_DeepSkyHere");

    readonly Vector3[] upward = { Vector3.up };
    readonly Color[] sky = new Color[1];
    DeepKept kept;
    DeepSwum body;
    Material veil, halo;
    Mesh halos, disc;
    Texture3D air;
    Transform sheet, risen;
    DeepSunShown reach;
    float opened;

    public void Begin(DeepKept kept, DeepSwum body)
    {
        (this.kept, this.body) = (kept, body);
        reach = new DeepSunShown(kept.solid);
        air = new Texture3D(kept.airs[0], kept.airs[1], kept.airs[2], TextureFormat.RGBA32, false) { name = "The deep's water", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        air.SetPixelData(kept.air, 0);
        air.Apply(false, true);
        var look = Resources.Load<Material>(Look);
        (veil, halo) = (new Material(look), new Material(look));
        veil.SetShaderPassEnabled("SRPDefaultUnlit", false);
        halo.SetShaderPassEnabled("UniversalForward", false);
        Shader.SetGlobalTexture(AirId, air);
        Shader.SetGlobalVector(AirLoId, kept.sightLo);
        Shader.SetGlobalVector(AirSizeId, new Vector3(kept.airs[0], kept.airs[1], kept.airs[2]) * DeepMade.Big);
        halo.renderQueue = veil.renderQueue + 1;
        sheet = Quad("The veil of the deep", Resources.GetBuiltinResource<Mesh>("Quad.fbx"), veil);
        halos = Lamps(kept.lamps);
        var lamps = Quad("The lamps' glow", halos, halo);
        lamps.SetParent(transform, false);
        lamps.gameObject.SetActive(true);
        disc = Disc();
        foreach (var b in kept.solid.bells) risen = Floor(b);
    }

    Transform Floor(DeepAir bell)
    {
        var t = Quad("A bell's water", disc, Resources.Load<Material>(BellLook));
        t.SetParent(transform, false);
        t.localPosition = bell.at;
        t.localScale = Vector3.one * bell.wide;
        var here = kept.AirAt(bell.at + Vector3.up * LampOver);
        var block = new MaterialPropertyBlock();
        block.SetVector(LampId, new Vector4(here.x, here.y, here.z, 0f));
        block.SetFloat(SkyId, kept.AirAt(bell.at + Vector3.down * LampOver * 2f).w);
        t.GetComponent<MeshRenderer>().SetPropertyBlock(block);
        t.gameObject.SetActive(true);
        return t;
    }

    static Mesh Disc()
    {
        var at = new List<Vector3> { Vector3.zero };
        var round = new List<Vector2> { Vector2.zero };
        var faces = new List<int>();
        for (int i = 0; i < Sides; i++)
        {
            float a = i * 2f * Mathf.PI / Sides;
            at.Add(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)));
            round.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
            faces.AddRange(new[] { 0, i + 1, (i + 1) % Sides + 1 });
        }
        var m = new Mesh { name = "A bell's water" };
        m.SetVertices(at);
        m.SetUVs(0, round);
        m.SetTriangles(faces, 0);
        return m;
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
        var lies = new DeepTurned(transform.position);
        var eye = lies.Own(world);
        bool under = SwumPlace.Now != null && SwumPlace.Now.Holds(world);
        Veils(under);
        risen.localPosition = body.ride.Air.at;
        risen.localScale = Vector3.one * body.ride.Air.wide;
        sheet.gameObject.SetActive(under);
        if (!under) return;
        RenderSettings.ambientProbe.Evaluate(upward, sky);
        var sun = RenderSettings.sun;
        if (sun != null) reach.Follows(-sun.transform.forward);
        float wants = DeepLights.Opens(kept, eye, DeepTurned.Way(cam.transform.forward), sky[0], sun != null ? sun.color.linear * sun.intensity : Color.black, body.Dry, out var whites);
        opened = opened == 0f ? wants : DeepEye.Followed(opened, wants, GameClock.FrameTookSeconds);
        var told = DeepLights.Of(opened, whites, hour, body.Dry, transform.position.y + body.Air.at.y);
        Shader.SetGlobalVector(GainId, told.gain);
        Shader.SetGlobalVector(FedId, told.fed);
        Shader.SetGlobalVector(PlaceId, new Vector4(lies.corner.x, lies.corner.y, lies.corner.z, -1f));
        veil.SetVector(PocketId, told.pocket);
        veil.SetFloat(StepsId, Settings.LowDetail ? DeepPicked.LowSteps : DeepPicked.Steps);
        Lays(cam);
    }

    static void Veils(bool under)
    {
        if (Underwater.Instance != null) Underwater.Instance.veiled = under;
    }

    void Lays(Camera cam)
    {
        float off = cam.nearClipPlane * SheetPast, high = 2f * off * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * SheetWider;
        sheet.SetPositionAndRotation(cam.transform.position + cam.transform.forward * off, cam.transform.rotation);
        sheet.localScale = new Vector3(high * cam.aspect, high, 1f);
    }

    void OnDestroy()
    {
        Veils(false);
        reach?.Gone();
        foreach (Object o in new Object[] { veil, halo, air, halos, disc, sheet != null ? sheet.gameObject : null }) if (o != null) Destroy(o);
    }
}
