using UnityEngine;

// The light that hangs round a lamp in rain and cloud on the way up (WayUpInPlay): one soft round of warm light for every lamp of the place one is in, turned to the eye, wider the farther off, so that the next lamp is a spot in the grey and has no edge. One mesh a place, made when one comes into it and drawn only while there is grey to hang in (WayUpAir.Soft).
public sealed class LampsInTheGrey
{
    public const string Kept = "Lamp in the grey";
    static readonly int MuchId = Shader.PropertyToID("_Much");

    Material material;
    Mesh rounds;
    TownLamps of;

    public void Show(TownLamps lamps, Vector3 place, Camera eye, float much, int layer)
    {
        if (much < 0.02f || lamps == null || eye == null) return;
        if (of != lamps) Make(lamps);
        if (material == null || rounds == null) return;
        material.SetFloat(MuchId, much);
        Graphics.DrawMesh(rounds, Matrix4x4.Translate(place), material, layer, eye);
    }

    void Make(TownLamps lamps)
    {
        of = lamps;
        if (material == null && Resources.Load<Material>(Kept) is { } kept) material = new Material(kept) { name = Kept };
        if (rounds != null) Object.Destroy(rounds);
        rounds = null;
        var (vertices, corners, colours, triangles) = LampRounds.Of(lamps.lamps);
        if (vertices.Length == 0) return;
        rounds = new Mesh { name = Kept };
        rounds.SetVertices(vertices);
        rounds.SetUVs(0, corners);
        rounds.SetColors(colours);
        rounds.SetTriangles(triangles, 0);
        var bounds = rounds.bounds;
        bounds.Expand(LampRounds.Widest * 2f);
        rounds.bounds = bounds;
    }

    public void Forget()
    {
        if (material != null) Object.Destroy(material);
        if (rounds != null) Object.Destroy(rounds);
        (material, rounds, of) = (null, null, null);
    }
}
