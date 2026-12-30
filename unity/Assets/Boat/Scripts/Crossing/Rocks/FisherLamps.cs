using UnityEngine;

// A fisher's lamp seen over the sea (-sea-on-the-way): a warm glow a few pixels wide by the shore signs' own shader and sums (HeardStar.Lamp), so far off it is a point of light that dips behind the seas and comes again.
public sealed class FisherLamps
{
    static readonly int AtId = Shader.PropertyToID("_SignAt"), KindId = Shader.PropertyToID("_SignKind"), WindId = Shader.PropertyToID("_SignWind"), ColourId = Shader.PropertyToID("_SignColour"), ClockId = Shader.PropertyToID("_SignClock");

    Material material;
    MaterialPropertyBlock block;
    Mesh cards;

    bool Ready()
    {
        if (material != null) return true;
        var look = Object.FindFirstObjectByType<ShoreSignsShown>() is { } signs ? signs.look : null;
        if (look == null) return false;
        material = new Material(look) { hideFlags = HideFlags.DontSave };
        block = new MaterialPropertyBlock();
        var (own, more, corner, tris) = ShoreSignCards.Cards(HeardStar.Cards);
        cards = new Mesh { name = "A fisher's lamp", hideFlags = HideFlags.DontSave };
        cards.SetVertices(own);
        cards.SetNormals(more);
        cards.SetUVs(0, corner);
        cards.SetTriangles(tris, 0);
        return true;
    }

    public void Draw(Vector3 lamp, Vector3 eye, float lit)
    {
        var cam = Camera.main;
        if (lit <= 0.01f || cam == null || !Ready()) return;
        float pixel = 2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1, cam.pixelHeight);
        var (at, kind, colour) = HeardStar.Lamp(lamp, (lamp - eye).magnitude, FisherAtNight.GlowWide((lamp - eye).magnitude), lit, pixel);
        block.SetVector(AtId, at);
        block.SetVector(KindId, kind);
        block.SetVector(WindId, new Vector4(0f, 0f, 0f, 1f));
        block.SetVector(ColourId, colour);
        block.SetVector(ClockId, new Vector4(0f, (float)(GameClock.World % 7200.0), 0f, 0f));
        Graphics.RenderMesh(new RenderParams(material) { matProps = block, worldBounds = new Bounds(eye, Vector3.one * 60000f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, cards, 0, Matrix4x4.identity);
    }

    public void Done()
    {
        if (material != null) Object.Destroy(material);
        if (cards != null) Object.Destroy(cards);
    }
}
