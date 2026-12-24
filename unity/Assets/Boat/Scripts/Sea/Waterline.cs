using UnityEngine;

// The waterline across the view (#1506): while the eye is within a hand or two of the surface a sheet just past the near plane cuts the view where the water stands (Shaders/Waterline.shader), the water's side drawn as the water and the air's side as the sky, so going under and coming up show both at once; a splash of drops flies up as the eye breaks the surface either way, and drops run down the view a moment after coming up; never while the player is dry aboard a boat, whose planks keep the sea out (#1578). The sums are WaterlinePlan's; where each drop starts is a fixed scatter (no dice, D2).
public class Waterline : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Shader shader, specks;

    public const int SplashDrops = 70;
    public const float SheetPast = 1.6f, SheetWider = 1.15f;

    Material material, speckMaterial;
    GameObject sheet;
    ParticleSystem splash;
    float was = float.NaN, sinceUp = WaterlinePlan.DropsFor;
    uint scatter = 2718281829u;
    UnderwaterClear.Crossing crossing;

    static readonly int LineId = Shader.PropertyToID("_Waterline"), LookId = Shader.PropertyToID("_WaterlineLook"), UnderLookId = Shader.PropertyToID("_UnderLineLook");

    void OnEnable()
    {
        if (shader == null) { enabled = false; return; }
        material = new Material(shader) { hideFlags = HideFlags.DontSave };
        sheet = GameObject.CreatePrimitive(PrimitiveType.Quad);
        sheet.name = "Waterline";
        sheet.hideFlags = HideFlags.DontSave;
        Destroy(sheet.GetComponent<Collider>());
        var r = sheet.GetComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        sheet.SetActive(false);
        if (specks != null)
        {
            speckMaterial = new Material(specks) { hideFlags = HideFlags.DontSave };
            var go = new GameObject("Splash") { hideFlags = HideFlags.DontSave };
            go.transform.SetParent(transform, false);
            splash = go.AddComponent<ParticleSystem>();
            splash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = splash.main;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = SplashDrops * 3;
            main.startSpeed = 0f;
            main.gravityModifier = 1f;
            var emission = splash.emission;
            emission.enabled = false;
            var shape = splash.shape;
            shape.enabled = false;
            var draw = go.GetComponent<ParticleSystemRenderer>();
            draw.sharedMaterial = speckMaterial;
            draw.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            draw.receiveShadows = false;
        }
    }

    void OnDisable()
    {
        if (sheet != null) Destroy(sheet);
        if (splash != null) Destroy(splash.gameObject);
        if (material != null) Destroy(material);
        if (speckMaterial != null) Destroy(speckMaterial);
    }

    float Next()
    {
        scatter ^= scatter << 13;
        scatter ^= scatter >> 17;
        scatter ^= scatter << 5;
        return (scatter >> 8) / 16777216f;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Waterline.LateUpdate");
        var cam = Camera.main;
        if (cam == null || !theSea.Here || SeaFaces.DrawsFromBehind(cam))
        {
            Hide();
            was = float.NaN;
            return;
        }
        if (UnderwaterClear.Shown > 0f)
        {
            Clear(cam);
            return;
        }
        var eye = cam.transform.position;
        bool dry = Underwater.DryAboard(eye, SeaFaces.Mine);
        float depth = WaterlinePlan.Depth(theSea.HeightAt(eye) - eye.y, dry), here = eye.y + depth;
        bool under = Underwater.Instance != null && Underwater.Instance.Showing;
        if (!float.IsNaN(was) && WaterlinePlan.Crossed(was, depth)) Splash(cam.transform, depth > 0f);
        sinceUp = depth > 0f ? WaterlinePlan.DropsFor : (!float.IsNaN(was) && was > 0f ? 0f : sinceUp + GameClock.StepAtMost(0.05f));
        was = depth;
        if (!WaterlinePlan.Shown(depth, sinceUp))
        {
            Hide();
            return;
        }
        var slope = dry ? Vector2.zero : WaterlinePlan.Slope(here, theSea.HeightAt(eye + Vector3.right * WaterlinePlan.Step), theSea.HeightAt(eye + Vector3.forward * WaterlinePlan.Step));
        Shader.SetGlobalVector(LineId, new Vector4(here, slope.x, slope.y, under ? 1f : 0f));
        Shader.SetGlobalVector(LookId, new Vector4(WaterlinePlan.Drops(sinceUp), sinceUp, 1f, 0f));
        Lay(cam);
    }

    void Clear(Camera cam)
    {
        var (water, line) = Underwater.LineFor(cam);
        int broke = crossing.Step(line.side, water.depth);
        if (broke != UnderwaterClear.Unbroken) Splash(cam.transform, broke == UnderwaterClear.WentUnder);
        sinceUp = water.depth > 0f ? WaterlinePlan.DropsFor : broke == UnderwaterClear.CameUp ? 0f : sinceUp + GameClock.StepAtMost(0.05f);
        if (line.side == UnderwaterClear.Under || line.side == UnderwaterClear.Over && sinceUp >= WaterlinePlan.DropsFor)
        {
            Hide();
            return;
        }
        Shader.SetGlobalVector(UnderLookId, new Vector4(WaterlinePlan.Drops(sinceUp), UnderwaterClear.Larger(line.overShare), sinceUp, cam.aspect));
        Lay(cam);
    }

    void Lay(Camera cam)
    {
        var eye = cam.transform.position;
        float past = cam.nearClipPlane * SheetPast, tall = 2f * past * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * SheetWider;
        sheet.transform.SetPositionAndRotation(eye + cam.transform.forward * past, cam.transform.rotation);
        sheet.transform.localScale = new Vector3(tall * cam.aspect, tall, 1f);
        if (!sheet.activeSelf) sheet.SetActive(true);
    }

    void Splash(Transform eye, bool goingUnder)
    {
        if (splash == null) return;
        for (int i = 0; i < SplashDrops; i++)
        {
            var at = eye.position + eye.forward * (0.35f + 0.9f * Next()) + eye.right * (Next() - 0.5f) * 1.4f + Vector3.up * (Next() - 0.4f) * 0.3f;
            var outward = (at - eye.position).normalized;
            var velocity = outward * (0.6f + 1.4f * Next()) + Vector3.up * (goingUnder ? 1.2f + 1.6f * Next() : 2f + 2.4f * Next());
            splash.Emit(new ParticleSystem.EmitParams { position = at, velocity = velocity, startLifetime = 0.6f + 0.6f * Next(), startSize = 0.008f + 0.03f * Next(), startColor = new Color(0.9f, 0.96f, 1f, 0.85f) }, 1);
        }
    }

    void Hide()
    {
        if (sheet != null && sheet.activeSelf) sheet.SetActive(false);
    }
}
