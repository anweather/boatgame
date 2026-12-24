using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// The sun's farthest ring of shadow left out of a picture that holds nothing so far off (#1647, PictureEnds): of the four, each a square of 2048 dots with all that throws a shadow into it, the last is not drawn while all that is seen lies within the third. The three left keep their places to the metre and the dots they had, so no shadow seen changes. The pipeline's asset is asked for fewer right before the camera is drawn and given its own back right after, so whoever else reads or sets it (ShadeByDetail) finds what it left.
public sealed class ShadeRings
{
    public const int Whole = 4, Fewer = 3;
    public const float Short = 0.02f;

    readonly PictureEnds seen = new();
    UniversalRenderPipelineAsset asked;
    (int count, float reach, Vector2 three) own;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Listen()
    {
        var rings = new ShadeRings();
        RenderPipelineManager.beginCameraRendering += rings.Begins;
        RenderPipelineManager.endCameraRendering += rings.Ended;
        Application.quitting += rings.Quits;
    }

    void Quits()
    {
        RenderPipelineManager.beginCameraRendering -= Begins;
        RenderPipelineManager.endCameraRendering -= Ended;
        Application.quitting -= Quits;
        GiveBack();
    }

    void Begins(ScriptableRenderContext context, Camera camera)
    {
        GiveBack();
        if (!Application.isPlaying || camera.orthographic || GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset urp || urp.shadowCascadeCount != Whole) return;
        var stands = camera.transform;
        float tall = Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad), third = urp.cascade4Split.z;
        seen.Look(stands.right, stands.up, stands.forward, new Vector2(tall * camera.aspect, tall));
        if (!LandShownStep.Within(seen, stands.position, urp.shadowDistance * third * (1f - urp.cascadeBorder - Short))) return;
        asked = urp;
        own = (urp.shadowCascadeCount, urp.shadowDistance, urp.cascade3Split);
        urp.cascade3Split = new Vector2(urp.cascade4Split.x, urp.cascade4Split.y) / third;
        urp.shadowDistance *= third;
        urp.shadowCascadeCount = Fewer;
    }

    void Ended(ScriptableRenderContext context, Camera camera) => GiveBack();

    void GiveBack()
    {
        if (asked != null) (asked.shadowCascadeCount, asked.shadowDistance, asked.cascade3Split) = own;
        asked = null;
    }
}
