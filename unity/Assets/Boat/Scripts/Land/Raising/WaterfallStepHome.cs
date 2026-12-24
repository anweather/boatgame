using UnityEngine;

// Home's waterfall made again in Unity (#1709, -home-fall; its shape HomeFallShape.cs): the wall of wet rock, the water and its spray, each a mesh made once and moved by its shader on the world's clock, thinner when it has not rained there; past HomeWallTo the wall's plainer shape, past HomeWaterTo no streams, and where the island itself gives way to its far shape the falling thread alone. Its looks are asked for (Resources/HomeFall) only when the switch is on.
public sealed partial class WaterfallStep
{
    public sealed partial class Made
    {
        internal Mesh wall, wallFar, green, steps, bed;
    }

    public const float HomeWallTo = 260f, HomeStepsTo = 160f, HomeBedTo = 170f, HomeWaterTo = 1400f, HomeSprayTo = 1800f, HomeThreadTo = 6500f, FlowASecond = 1f / 240f;

    static readonly int FlowId = Shader.PropertyToID("_FallFlow");

    Material homeFalls, homeWater, homeSpray, homeRock, homeBed;
    float flow = -1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AsTheDetailAllows() => HomeFall.On = HomeFall.Chosen(HomeFall.On, Settings.DetailAsked(CommandLine.Given).detail);

    static Material Look(string name)
    {
        var from = Resources.Load<Material>("HomeFall/" + name);
        return from != null ? new Material(from) { hideFlags = HideFlags.DontSave } : null;
    }

    static void RaiseHome(Made g)
    {
        g.sheet = g.home.sheet.ToMesh("Home's fall", 24f);
        g.stream = g.home.stream.ToMesh("Home's streams", 1f);
        g.mist = g.home.mist.ToMesh("Home's spray", 24f);
        g.wall = g.home.wall.ToMesh("Home's fall's rock", 1f);
        g.wallFar = g.home.wallFar.ToMesh("Home's fall's rock, far", 1f);
        g.green = Ferns(g.home.green);
        g.bed = g.home.bed.ToMesh("Home's stream's bed", 1f);
        g.steps = g.home.steps.ToMesh("Home's stepping stones", 1f);
    }

    static Mesh Ferns(CutPieces of)
    {
        if (of.triangles.Count == 0) return null;
        var mesh = new Mesh { name = "Home's fall's ferns", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(of.at);
        mesh.SetNormals(of.normals);
        mesh.SetUVs(0, of.cut);
        mesh.SetTriangles(of.triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    void DrawHome(RaisedIsland island, Made g, Camera eye)
    {
        if (homeFalls == null)
        {
            (homeFalls, homeWater, homeSpray, homeRock) = (Look("Falls"), Look("Water"), Look("Spray"), Look("Rock"));
            if (homeFalls == null || homeWater == null || homeSpray == null || homeRock == null) return;
            homeBed = new Material(homeRock) { hideFlags = HideFlags.DontSave };
            homeBed.EnableKeyword("_BED");
        }
        var root = island.root.transform;
        var foot = root.TransformPoint(g.home.foot);
        var off = eye.transform.position - foot;
        float away = new Vector2(off.x, off.z).magnitude;
        if (away > HomeThreadTo) return;
        Flows(foot);
        var m = root.localToWorldMatrix;
        Graphics.DrawMesh(g.sheet, m, homeFalls, 0, eye, 0, null, false, true);
        if (!island.shown) return;
        Graphics.DrawMesh(away < HomeWallTo ? g.wall : g.wallFar, m, homeRock, 0, eye, 0, null, false, true);
        if (g.green != null && away < HomeWallTo && CutLeavesDrawn.Laid(CityLooks.CutGreen) is { } leaves) Graphics.DrawMesh(g.green, m, leaves, 0, eye, 0, null, true, true);
        if (away < HomeSprayTo) Graphics.DrawMesh(g.mist, m, homeSpray, 0, eye, 0, null, false, false);
        if (away > HomeWaterTo) return;
        if (BesideTheStream(g.home, root.InverseTransformPoint(eye.transform.position))) Graphics.DrawMesh(g.bed, m, homeBed, 0, eye, 0, null, false, true);
        if ((eye.transform.position - root.TransformPoint(g.home.stepsAt)).magnitude < HomeStepsTo) Graphics.DrawMesh(g.steps, m, homeRock, 0, eye, 0, null, false, true);
        homeWater.SetVector(FootId, new Vector4(foot.x, foot.z, 0f, foot.y));
        Graphics.DrawMesh(g.stream, m, homeWater, 0, eye, 0, null, false, true);
    }

    static bool BesideTheStream(HomeFallShape of, Vector3 eye)
    {
        foreach (var at in of.along)
            if ((at - eye).sqrMagnitude < HomeBedTo * HomeBedTo) return true;
        return false;
    }

    void Flows(Vector3 foot)
    {
        float asked = 1f;
        if (SkyInScene.Handed is { Here: true } sky)
        {
            var weather = sky.WeatherAt(World.Of(new Vector2(foot.x, foot.z)));
            asked = HomeFallShape.Flow(weather.humidity, weather.Rain);
        }
        flow = flow < 0f ? asked : Mathf.MoveTowards(flow, asked, GameClock.Step * FlowASecond);
        homeFalls.SetFloat(FlowId, flow);
        homeSpray.SetFloat(FlowId, flow);
        homeRock.SetFloat(FlowId, flow);
    }
}

public static class HomeFallMeshes
{
    public static Mesh ToMesh(this HomeFallShape.Piece piece, string name, float room)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(piece.at);
        mesh.SetNormals(piece.normal);
        mesh.SetColors(piece.tint);
        mesh.SetUVs(0, piece.uv);
        mesh.SetUVs(1, piece.more);
        mesh.SetTriangles(piece.tris, 0);
        mesh.RecalculateBounds();
        var b = mesh.bounds;
        b.Expand(room);
        mesh.bounds = b;
        return mesh;
    }
}
