using UnityEngine;

// The gulls that keep company with whatever floats or stands in the open sea (SeaBirds), drawn in one call: for what lies half way to a shore (HalfWayShown) and for what goes by itself to a far city (HeardBetween).
public sealed class SeaCompany
{
    readonly Matrix4x4[] matrices = new Matrix4x4[SeaBirds.TrulyWorkers];
    readonly Vector4[] beats = new Vector4[SeaBirds.TrulyWorkers];
    MaterialPropertyBlock block;
    Material gulls;
    Mesh gull;

    static readonly int WingsId = Shader.PropertyToID("_BirdWings"), TopId = Shader.PropertyToID("_Top"), UnderId = Shader.PropertyToID("_Under");

    public bool Ready()
    {
        if (Birds.Instance == null || Birds.Instance.material == null) return false;
        if (gulls != null) return true;
        block = new MaterialPropertyBlock();
        gull = BirdShape.Build(BirdKind.Booby);
        gulls = new Material(Birds.Instance.material) { hideFlags = HideFlags.DontSave, enableInstancing = true };
        gulls.SetColor(TopId, new Color(0.62f, 0.66f, 0.7f));
        gulls.SetColor(UnderId, new Color(0.97f, 0.98f, 1f));
        return true;
    }

    public void Keep(int seed, Vector3 at, double now, float away, float over)
    {
        if (away > SeaBirds.KeepsTo || !Ready()) return;
        for (int b = 0; b < SeaBirds.CompanyNow; b++) Winged(b, SeaBirds.Keeps(seed, b, now, over), at, now, away);
        Draw(SeaBirds.CompanyNow);
    }

    public void Winged(int b, SeaBirds.One one, Vector3 at, double now, float away)
    {
        matrices[b] = Matrix4x4.TRS(at + one.at, Quaternion.LookRotation(one.going), Vector3.one * (TrueSize.Gull * Birds.Instance.Scale * SeaBirds.Larger(away)));
        beats[b] = new Vector4((float)(now * 2.4 % 1.0) * Mathf.PI * 2f + b * 1.7f, one.beats, 0f, 0f);
    }

    public void Draw(int count)
    {
        block.SetVectorArray(WingsId, beats);
        Graphics.DrawMeshInstanced(gull, 0, gulls, matrices, count, block, UnityEngine.Rendering.ShadowCastingMode.Off, false);
    }

    public void Done()
    {
        if (gulls != null) Object.Destroy(gulls);
        if (gull != null) Object.Destroy(gull);
    }
}
