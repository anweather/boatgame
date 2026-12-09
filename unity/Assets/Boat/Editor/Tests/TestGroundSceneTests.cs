// The test ground's scene against the core (C143): its built scene opened, the ground's collider read straight down at its grid's points and between them, every height the core's TestGround.Height within a centimetre on the points in the square and as its triangles lie between them and past it (where its grid widens), a cliff's points (the valley's crags) allowed 0.3 m more for each metre it rises in one; its water at the core's level, its figure 1.8 m standing on the ground; the sailing test opened again after.
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public class TestGroundSceneTests
{
    [Test]
    public void TheScenesGroundReadsTheCoresHeights()
    {
        try
        {
            EditorSceneManager.OpenScene(ModuleScenes.Named(ModuleScenes.TestGroundScene).Path, OpenSceneMode.Single);
            var ground = GameObject.Find(TestGroundPart.GroundName);
            Assert.IsNotNull(ground, "the ground in the scene");
            var collider = ground.GetComponent<MeshCollider>();
            Assert.IsNotNull(collider.sharedMesh, "the ground drawn when the scene opens");
            Physics.SyncTransforms();
            int read = 0;
            float worstOn = 0f, worstBetween = 0f;
            for (float x = -20f; x <= TestGround.Size + 20f; x += 10f)
                for (float z = -20f; z <= TestGround.Size + 20f; z += 10f)
                {
                    bool inside = x >= 0f && z >= 0f && x <= TestGround.Size && z <= TestGround.Size;
                    float off = Mathf.Abs(Read(collider, x, z) - TestGround.Height(x, z));
                    if (inside) worstOn = Mathf.Max(worstOn, off);
                    else worstBetween = Mathf.Max(worstBetween, off);
                    worstBetween = Mathf.Max(worstBetween, Mathf.Abs(Read(collider, x + 0.9f, z + 1.3f) - TestGround.Height(x + 0.9f, z + 1.3f)) - Steep * Steepness(x + 0.9f, z + 1.3f));
                    read++;
                }
            Assert.Greater(read, 1800);
            Assert.Less(worstOn, 0.01f, "on the grid's points");
            Assert.Less(worstBetween, 0.3f, "between them, as its triangles lie");
            Assert.AreEqual(TestGround.Water, GameObject.Find(TestGroundPart.WaterName).transform.position.y, 1e-4f, "the water at its level");
            var figure = GameObject.Find(TestGroundPart.FigureName).GetComponent<Renderer>().bounds;
            Assert.AreEqual(TestGroundPart.FigureHigh, figure.size.y, 0.01f, "the figure's height");
            Assert.AreEqual(TestGround.Height(TestGroundPart.FigureAt.x, TestGroundPart.FigureAt.y), figure.min.y, 0.01f, "the figure stands on the ground");
        }
        finally
        {
            EditorSceneManager.OpenScene(SailingTestBuilder.ScenePath, OpenSceneMode.Single);
        }
    }

    const float Steep = 0.3f;

    static float Steepness(float x, float z) => Mathf.Max(Mathf.Abs(TestGround.Height(x + 1f, z) - TestGround.Height(x - 1f, z)), Mathf.Abs(TestGround.Height(x, z + 1f) - TestGround.Height(x, z - 1f))) * 0.5f;

    static float Read(MeshCollider ground, float x, float z)
    {
        Assert.IsTrue(ground.Raycast(new Ray(new Vector3(x, 500f, z), Vector3.down), out var hit, 1000f), $"the ground under {x}, {z}");
        return hit.point.y;
    }
}
