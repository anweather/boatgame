using System.Collections.Generic;
using UnityEngine;

// The gulls that keep company with whatever floats or stands in the open sea (SeaBirds), drawn in one call: for what lies half way to a shore (HalfWayShown) and for what goes by itself to a far city (HeardBetween). With -sea-on-the-way they are the gulls one can look at close by (GullShape, Resources/Sea gull.mat), leaning into their turns, and some stand on the rock until a boat comes.
public sealed class SeaCompany
{
    readonly Matrix4x4[] matrices = new Matrix4x4[SeaBirds.TrulyWorkers];
    readonly Vector4[] beats = new Vector4[SeaBirds.TrulyWorkers];
    MaterialPropertyBlock block;
    Material gulls;
    Mesh gull;
    bool near;

    static Birds Flock => Birds.Instance;

    static readonly int WingsId = Shader.PropertyToID("_BirdWings"), TopId = Shader.PropertyToID("_Top"), UnderId = Shader.PropertyToID("_Under");

    public bool Ready()
    {
        if (gulls != null) return near || Flock != null;
        if (SeaOnTheWaySwitch.On && Resources.Load<Material>("Sea gull") is { } look) return Near(look);
        if (Flock == null || Flock.material == null) return false;
        block = new MaterialPropertyBlock();
        gull = BirdShape.Build(BirdKind.Booby);
        gulls = new Material(Flock.material) { hideFlags = HideFlags.DontSave, enableInstancing = true };
        gulls.SetColor(TopId, new Color(0.62f, 0.66f, 0.7f));
        gulls.SetColor(UnderId, new Color(0.97f, 0.98f, 1f));
        return true;
    }

    bool Near(Material look)
    {
        near = true;
        block = new MaterialPropertyBlock();
        var shape = new GullShape();
        gull = new Mesh { name = "A gull", hideFlags = HideFlags.DontSave };
        gull.SetVertices(shape.at);
        gull.SetNormals(shape.ways);
        gull.SetColors(shape.looks);
        gull.SetTriangles(shape.tris, 0);
        gull.bounds = new Bounds(Vector3.zero, Vector3.one * 1.4f);
        gulls = new Material(look) { hideFlags = HideFlags.DontSave, enableInstancing = true };
        return true;
    }

    public void Keep(int seed, Vector3 at, double now, float away, float over, IReadOnlyList<Vector3> perches, Quaternion turn, float boat)
    {
        if (away > SeaBirds.KeepsTo || !Ready()) return;
        int stand = near ? perches.Count : 0, all = Mathf.Min(matrices.Length, stand + SeaBirds.CompanyNow);
        for (int b = 0; b < all; b++) Winged(b, b < stand ? SeaBirds.Standing(seed, b, now, over, turn * perches[b], boat) : SeaBirds.Keeps(seed, b, now, over), at, now, away);
        Draw(all);
    }

    public void Keep(int seed, Vector3 at, double now, float away, float over)
    {
        if (away > SeaBirds.KeepsTo || !Ready()) return;
        for (int b = 0; b < SeaBirds.CompanyNow; b++) Winged(b, SeaBirds.Keeps(seed, b, now, over), at, now, away);
        Draw(SeaBirds.CompanyNow);
    }

    public void Winged(int b, SeaBirds.One one, Vector3 at, double now, float away)
    {
        float span = SpanAt(away);
        matrices[b] = Matrix4x4.TRS(at + one.at + Vector3.up * (one.stands * GullShape.LegsLong * span), Quaternion.LookRotation(one.going, near ? SeaBirds.Leans(one) : Vector3.up), Vector3.one * span);
        beats[b] = new Vector4((float)(now * 2.4 % 1.0) * Mathf.PI * 2f + b * 1.7f, one.beats, one.stands, 0f);
    }

    static float SpanAt(float away) => TrueSize.Gull * (Flock != null ? Flock.Scale : 1f) * SeaBirds.Larger(away);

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
