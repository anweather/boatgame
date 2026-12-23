using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// A boat sailed on a made sea (R27): in a scene with no sea (its body stepped in a physics scene of its own, so no project setting is touched), the raft is handed a flat sea of its own at 12 m with a steady wind, and floats on it and sails before that wind, so the boat reads the sea only through what it is handed.
public class MadeSeaTests
{
    sealed class MadeSea : ISea
    {
        public float level = 12f;
        public SeaWeather weather = new() { windStrength = 2f, windToward = new Vector2(1f, 0f) };
        public int asked;

        public bool Here => true;
        public float Level => level;
        public int Seed => 1;
        public SeaWeather Weather => weather;
        public Sea InScene => null;
        public float HeightAt(Vector3 at) => level;
        public (float height, Vector3 velocity) Sample(Vector3 at) => (level, Vector3.zero);
        public Vector3 WindAt(Vector3 at) => weather.Wind;
        public float Gust(Vector3 at) => 1f;
        public Vector3 SteadyFlow(Vector3 at) => Vector3.zero;
        public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
        {
            asked++;
            for (int i = 0; i < n; i++)
            {
                height[i] = level;
                velocity[i] = Vector3.zero;
            }
        }
        public bool Breaks => false;
        public float Reach => 0f;
        public float Inflow => 0f;
        public float Surge => 0f;
        public float Square => 0f;
        public float BreakingAt(Vector3 at) => 0f;
        public void BreakingMany(Vector3[] at, int n, float[] into)
        {
            for (int i = 0; i < n; i++) into[i] = 0f;
        }
        public Vector3 CrestVelocity => Vector3.zero;
    }

    const BindingFlags Own = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    static void Call(object on, string method) => on.GetType().GetMethod(method, Own).Invoke(on, null);

    [Test]
    public void ARaftFloatsAndSailsOnAMadeSeaWithNoSeaInTheScene()
    {
        string scene = SceneManager.GetActiveScene().path;
        GameObject go = null;
        Scene own = default;
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Assert.False(SeaInScene.Handed.Here, "a sea in the scene");
            own = EditorSceneManager.NewPreviewScene();
            var physics = own.GetPhysicsScene();

            var sea = new MadeSea();
            go = new GameObject("raft on a made sea");
            go.SetActive(false);
            SceneManager.MoveGameObjectToScene(go, own);
            go.transform.position = new Vector3(0f, sea.level, 0f);
            go.AddComponent<Rigidbody>();
            var hull = go.AddComponent<Hull>();
            var boat = go.AddComponent<Boat>();
            boat.design = BoatDesign.Raft;
            hull.theSea = sea;
            boat.theSea = sea;
            go.SetActive(true);
            Call(hull, "Awake");
            Call(boat, "Awake");
            boat.Crew.Add(new CrewStub { Place = new Vector3(0f, boat.design.depth, 0f) });
            boat.Step.Orders.Set(SailOrder.Full);

            float dt = GameClock.PhysicsStep;
            int steps = Mathf.RoundToInt(30f / dt);
            var from = go.transform.position;
            for (int i = 0; i < steps; i++)
            {
                Call(hull, "FixedUpdate");
                Call(boat, "FixedUpdate");
                physics.Simulate(dt);
            }
            var to = go.transform.position;
            string said = $"made sea asked {sea.asked} times; from {from} to {to}";
            TestContext.Out?.WriteLine(said);

            Assert.Greater(sea.asked, 0, "the hull never asked the made sea");
            Assert.That(to.y, Is.InRange(sea.level - 1f, sea.level + 0.5f), "not afloat on the made sea: " + said);
            Assert.Greater(to.x - from.x, 30f, "not sailing before the made sea's wind: " + said);
            Call(hull, "OnDestroy");
        }
        finally
        {
            if (go != null) Object.DestroyImmediate(go);
            if (own.IsValid()) EditorSceneManager.ClosePreviewScene(own);
            if (!string.IsNullOrEmpty(scene)) EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
        }
    }
}
