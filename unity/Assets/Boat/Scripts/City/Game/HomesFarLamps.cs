using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The lamps of the ordinary islands' homes seen from another island or a deck after dark (D36, -trails-to-views): the landing's one lamp of every place within FarLampsLaid.Farthest, past where HomesInWorld draws its island's homes, all of them in one mesh and one draw with the far lights' own look (Boat/Far Lights), thinned by the air, sunk by the curve of the world and hidden by the far islands. Which islands have homes comes with their plans (IslandSmoke.lamps), gathered on a low worker; the mesh is laid again once a second, and by day nothing is drawn. Begun only where trails lead to a view and the homes are lived in.
public sealed class HomesFarLamps : MonoBehaviour
{
    public const float LaysEvery = 1f, GathersEvery = 3f, Pull = 0.004f;
    static readonly int LitId = Shader.PropertyToID("_Lit"), PullId = Shader.PropertyToID("_Pull"), LeastId = Shader.PropertyToID("_Least"), BrightId = Shader.PropertyToID("_Bright");

    Task<List<FarLampsLaid.Isle>> gathering;
    List<FarLampsLaid.Isle> isles = new();
    readonly List<Vector3> at = new();
    readonly List<Color> colours = new();
    readonly List<Vector2> corners = new(), hours = new();
    readonly List<int> triangles = new();
    Material look;
    Mesh mesh;
    float nextLay, nextGather;

    public int Drawn { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!TrailsToViews.On || !HomesLand.On) return;
        var go = new GameObject("Homes' lamps, far");
        DontDestroyOnLoad(go);
        go.AddComponent<HomesFarLamps>();
    }

    void Update()
    {
        using var cost = Cost.Of("HomesFarLamps.Update");
        var raised = Islands.Instance;
        var cam = Camera.main;
        if (raised == null || cam == null) return;
        var eye = new Vector2(cam.transform.position.x, cam.transform.position.z);
        Gather(raised.seed, eye);
        if (GameClock.Reached(nextLay))
        {
            nextLay = GameClock.Next(LaysEvery);
            Lay(eye);
        }
        if (Drawn == 0) return;
        Graphics.RenderMesh(new RenderParams(look) { worldBounds = new Bounds(cam.transform.position, Vector3.one * (FarLampsLaid.Farthest * 2.2f)), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false }, mesh, 0, Matrix4x4.identity);
    }

    void Gather(int seed, Vector2 eye)
    {
        if (gathering != null)
        {
            if (!gathering.IsCompleted) return;
            if (gathering.IsFaulted) Debug.LogException(gathering.Exception);
            else isles = gathering.Result;
            gathering = null;
        }
        if (!GameClock.Reached(nextGather)) return;
        nextGather = GameClock.Next(GathersEvery);
        gathering = LowWork.Run(() =>
        {
            var near = new List<IslandPlan>();
            IslandPlan.Near(seed, eye, FarLampsLaid.Farthest, near);
            var found = new List<FarLampsLaid.Isle>();
            foreach (var p in near)
                if (p.smoke.lamps is { Length: > 0 } lamps) found.Add(new FarLampsLaid.Isle { centre = p.centre, half = p.half, lamps = lamps });
            return found;
        });
    }

    void Lay(Vector2 eye)
    {
        Drawn = 0;
        var sky = SkyInScene.Handed;
        if (!sky.Here || isles.Count == 0) return;
        int laid = FarLampsLaid.Lay(isles, eye, HomesInWorld.From, HomesInWorld.FadesOver, place => sky.HourAt(GameClock.World, place), CityNights.WarmFlame, at, colours);
        if (laid == 0 || !Look()) return;
        corners.Clear();
        hours.Clear();
        triangles.Clear();
        for (int k = 0; k < laid; k++)
        {
            int first = k * 4;
            corners.AddRange(FarLampsLaid.Corners);
            for (int c = 0; c < 4; c++) hours.Add(Vector2.zero);
            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        mesh.Clear();
        mesh.SetVertices(at);
        mesh.SetColors(colours);
        mesh.SetUVs(0, corners);
        mesh.SetUVs(1, hours);
        mesh.SetTriangles(triangles, 0);
        Drawn = laid;
    }

    bool Look()
    {
        if (look != null) return true;
        var shader = Shader.Find("Boat/Far Lights");
        if (shader == null)
        {
            Debug.LogError("HomesFarLamps: no shader Boat/Far Lights in this build");
            enabled = false;
            return false;
        }
        look = new Material(shader) { name = "Homes' lamps, far", hideFlags = HideFlags.DontSave };
        look.SetFloat(LitId, 1f);
        look.SetFloat(PullId, Pull);
        look.SetFloat(LeastId, FarLampsLaid.LeastHalfDot);
        look.SetFloat(BrightId, FarLampsLaid.Bright);
        mesh = new Mesh { name = "Homes' lamps, far", hideFlags = HideFlags.DontSave };
        mesh.MarkDynamic();
        return true;
    }

    void OnDestroy()
    {
        if (look != null) Destroy(look);
        if (mesh != null) Destroy(mesh);
    }
}
