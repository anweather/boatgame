using UnityEngine;

// The white of a cloud round whoever flies within it under a wing of sailcloth (brief 412): a round of a few metres about the eyes, drawn over everything beyond it, so that the wing, the hands and the drops stay and nothing else does. Outside a cloud it is not there at all; while it hides everything the sky's own clouds are not traced (Sky.eyeInTheWhite).
[DefaultExecutionOrder(210)]
public sealed class WingWhite : MonoBehaviour
{
    public const float Round = 9f, From = 0.02f, Hides = 0.97f;
    const string Look = "Wing white";
    static readonly int DeepId = Shader.PropertyToID("_Deep");

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    Transform about;
    MeshRenderer drawn;
    Mesh round;
    MaterialPropertyBlock block;

    public void At(float within)
    {
        bool on = within > From;
        Tells(within >= Hides);
        if (about == null && !on) return;
        if (about == null) Makes();
        if (drawn.enabled != on) drawn.enabled = enabled = on;
        if (!on) return;
        block.SetFloat(DeepId, within);
        drawn.SetPropertyBlock(block);
    }

    void Tells(bool hidden)
    {
        if (theSky.InScene is { } sky) sky.eyeInTheWhite = hidden;
    }

    void Makes()
    {
        about = new GameObject("The white of the cloud").transform;
        about.SetParent(transform, false);
        round = new Mesh { name = "The white of the cloud" };
        WingRound.Laid(out var at, out var triangles);
        round.vertices = at;
        round.triangles = triangles;
        round.bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
        about.gameObject.AddComponent<MeshFilter>().sharedMesh = round;
        drawn = about.gameObject.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = Resources.Load<Material>(Look);
        drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        drawn.receiveShadows = false;
        block = new MaterialPropertyBlock();
        about.localScale = Vector3.one * Round;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("WingWhite.LateUpdate");
        if (about != null && Camera.main is { } eye) about.position = eye.transform.position;
    }

    void OnDestroy()
    {
        Tells(false);
        if (round != null) Destroy(round);
    }
}
