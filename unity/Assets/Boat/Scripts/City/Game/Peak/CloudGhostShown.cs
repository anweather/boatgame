using UnityEngine;

// One's own shadow on the cloud, drawn (CloudGhost, WayUpAir.Ghost): one square a few metres from the eye on the side away from the sun, made the first time it is wanted and drawn only while it is there. Each player sees their own, as in the world.
public sealed class CloudGhostShown
{
    public const string Kept = "Cloud ghost";
    const int Side = 256;
    static readonly int TextureId = Shader.PropertyToID("_GhostTex"), MuchId = Shader.PropertyToID("_Much");

    Material material;
    Texture2D picture;
    Mesh square;

    public void Show(float much, Camera eye, int layer)
    {
        var sun = RenderSettings.sun;
        if (much <= 0.002f || eye == null || sun == null) return;
        if (material == null) Make();
        if (material == null) return;
        var toward = CloudGhost.Toward(-sun.transform.forward);
        material.SetFloat(MuchId, much);
        Graphics.DrawMesh(square, Matrix4x4.TRS(eye.transform.position + toward * CloudGhost.Off, Quaternion.LookRotation(toward, Vector3.up), Vector3.one * CloudGhost.Across), material, layer, eye);
    }

    void Make()
    {
        var kept = Resources.Load<Material>(Kept);
        if (kept == null) return;
        picture = new Texture2D(Side, Side, TextureFormat.RGBAHalf, true, true) { name = "The shadow on the cloud", wrapMode = TextureWrapMode.Clamp };
        var dots = new Color[Side * Side];
        for (int i = 0; i < dots.Length; i++) dots[i] = CloudGhost.At((i % Side + 0.5f) / Side * 2f - 1f, (i / Side + 0.5f) / Side * 2f - 1f);
        picture.SetPixels(dots);
        picture.Apply(true, true);
        material = new Material(kept) { name = "The shadow on the cloud" };
        material.SetTexture(TextureId, picture);
        square = new Mesh { name = "The shadow on the cloud" };
        square.SetVertices(new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, 0.5f) });
        square.SetUVs(0, new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one });
        square.SetTriangles(new[] { 0, 2, 1, 1, 2, 3 }, 0);
    }

    public void Forget()
    {
        foreach (var o in new Object[] { material, picture, square })
            if (o != null) Object.Destroy(o);
    }
}
