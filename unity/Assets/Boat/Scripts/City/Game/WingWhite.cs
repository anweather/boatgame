using UnityEngine;

// The white of a cloud round whoever flies within it under a wing of sailcloth (brief 412): a round of a few metres about the eyes, drawn over everything beyond it, so that the wing, the hands and the drops stay and nothing else does. Outside a cloud it is not there at all; while it hides everything it is drawn before the sky and hides that from the card too, and the sky's own clouds are not traced (Sky.eyeInTheWhite).
[DefaultExecutionOrder(210)]
public sealed class WingWhite : MonoBehaviour
{
    public const float Round = 9f, From = 0.02f, Hides = 0.97f;
    public const int Before = 2499, After = 3100;
    const string Look = "Wing white";
    static readonly int DeepId = Shader.PropertyToID("_Deep"), WritesId = Shader.PropertyToID("_ZWrite");

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    Transform about;
    MeshRenderer drawn;
    Mesh round;
    Material look;
    bool hides;

    public void At(float within)
    {
        bool on = within > From;
        if (about == null && !on) return;
        if (about == null) Makes();
        Tells(within >= Hides);
        if (drawn.enabled != on) drawn.enabled = enabled = on;
        if (!on) return;
        look.SetFloat(DeepId, within);
    }

    void Tells(bool hidden)
    {
        if (theSky.InScene is { } sky) sky.eyeInTheWhite = hidden;
        if (look == null || hidden == hides) return;
        hides = hidden;
        look.SetFloat(WritesId, hidden ? 1f : 0f);
        look.renderQueue = hidden ? Before : After;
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
        drawn.sharedMaterial = look = new Material(Resources.Load<Material>(Look)) { hideFlags = HideFlags.DontSave };
        drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        drawn.receiveShadows = false;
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
        if (look != null) Destroy(look);
    }
}
