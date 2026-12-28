using UnityEngine;

// The mountain in the clouds, the sky's part: the weather at its place turned into what it wears (MountainCloud.Wears) with each bake, its ground laid into a small picture a few rows a frame, the numbers and the keyword handed to the clouds' shaders while it is near enough (CloudsBeforeLand), and the ceilings brought down under its lid.
public partial class Sky
{
    const int MountainRowsAFrame = 4;
    static readonly int MountainAtId = Shader.PropertyToID("_MountainAt"), MountainFormId = Shader.PropertyToID("_MountainForm"), MountainWindId = Shader.PropertyToID("_MountainWind"), MountainBeltId = Shader.PropertyToID("_MountainBelt"),
        MountainLidId = Shader.PropertyToID("_MountainLid"), MountainGroundAtId = Shader.PropertyToID("_MountainGroundAt"), MountainDayId = Shader.PropertyToID("_MountainDay"), MountainGroundId = Shader.PropertyToID("_MountainGround");
    [System.NonSerialized] MountainCloud mountainLaid;
    [System.NonSerialized] float[] mountainRows;
    [System.NonSerialized] int mountainRow;
    [System.NonSerialized] Texture2D mountainGround;
    MountainCloud.Worn mountainWears;

    public MountainCloud Mountain { get; private set; }

    public void Raise(MountainCloud mountain)
    {
        if (mountain != null && !CloudsBeforeLand.RaisedInThisBuild && !Application.isEditor) Debug.LogError("Sky: a mountain is raised in the clouds, and this build has no clouds to draw before it: build it with tools/make/build.mjs --mountain");
        Mountain = mountain;
    }

    public bool RoundAMountain { get; private set; }

    public float GreyAt(Vector3 at) => Mountain == null || !RoundAMountain ? 0f : Mountain.Grey(at.y - SkyFaces.SeaLevel, cloudBase, mountainWears.belt, WeatherAt(new Vector2(at.x, at.z)).storm);

    static Vector2 MountainNear(MountainCloud mountain, Vector2 at) => World.Near(mountain.at, at);

    void MountainWeather(Vector2 at)
    {
        var mountain = Mountain;
        if (mountain == null || !CloudsBeforeLand.LooksRound(mountain, cloudBase, at + mountain.at - MountainNear(mountain, at))) return;
        var top = MountainNear(mountain, at);
        var there = WeatherAt(World.InScene(top));
        mountainWears = MountainCloud.Wears(there.humidity, there.storm, there.rainSheet, force != null ? windHere : WeatherCells.Wind(seed, top, systems));
    }

    void MountainNow(Vector2 at)
    {
        var mountain = Mountain;
        bool round = false;
        if (mountain != null)
        {
            var moved = MountainNear(mountain, at) - mountain.at;
            round = CloudsBeforeLand.LooksRound(mountain, cloudBase, at - moved);
            if (round)
            {
                MountainGround(mountain);
                var shown = CloudsBeforeLand.For(mountain, mountainWears, cloudBase, moved - World.By, at - World.By, mountainRow >= MountainCloud.GroundTexels);
                SetV(MountainAtId, shown.at);
                SetV(MountainFormId, shown.form);
                SetV(MountainWindId, shown.wind);
                SetV(MountainBeltId, shown.belt);
                SetV(MountainLidId, shown.lid);
                SetV(MountainGroundAtId, shown.groundAt);
                SetV(MountainDayId, shown.day);
            }
        }
        if (round == RoundAMountain) return;
        RoundAMountain = round;
        if (round) Shader.EnableKeyword(CloudsBeforeLand.Keyword);
        else
        {
            Shader.DisableKeyword(CloudsBeforeLand.Keyword);
            SetV(MountainAtId, Vector4.zero);
        }
    }

    void MountainGround(MountainCloud mountain)
    {
        const int n = MountainCloud.GroundTexels;
        if (mountainLaid != mountain)
        {
            mountainLaid = mountain;
            mountainRow = 0;
        }
        if (mountainRow >= n) return;
        mountainRows ??= new float[n * n];
        for (int till = Mathf.Min(mountainRow + MountainRowsAFrame, n); mountainRow < till; mountainRow++) mountain.GroundRow(mountainRows, mountainRow);
        if (mountainRow < n) return;
        if (mountainGround == null) mountainGround = new Texture2D(n, n, TextureFormat.RHalf, false, true) { name = "The ground of the mountain in the clouds", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        var laid = new Unity.Collections.NativeArray<ushort>(n * n, Unity.Collections.Allocator.Temp);
        for (int k = 0; k < laid.Length; k++) laid[k] = Mathf.FloatToHalf(mountainRows[k]);
        mountainGround.SetPixelData(laid, 0);
        laid.Dispose();
        mountainGround.Apply(false);
        SetT(MountainGroundId, mountainGround);
    }

    float RoofOver(float roof) => RoundAMountain && Mountain != null ? Mathf.Max(roof, Mountain.HoldsTo) : roof;

    void MountainLid(float fairLeast)
    {
        if (!RoundAMountain || Mountain == null) return;
        var corner = new Vector2(bakeX0, bakeZ0);
        CloudLid.Ceilings(ceilingPx, fairLeast, corner, MapSize / CeilingCells, CeilingCells, MountainNear(Mountain, corner + new Vector2(MapSize, MapSize) * 0.5f), 1f, cloudBase, cloudTop);
    }

    void MountainGone()
    {
        if (RoundAMountain)
        {
            Shader.DisableKeyword(CloudsBeforeLand.Keyword);
            Shader.SetGlobalVector(MountainAtId, Vector4.zero);
        }
        RoundAMountain = false;
        mountainLaid = null;
        if (mountainGround != null) DestroyImmediate(mountainGround);
    }
}
