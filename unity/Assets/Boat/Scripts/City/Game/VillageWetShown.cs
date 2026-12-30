using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// A village drawn wet (-village-weather; with -towns-in-the-rain its thatch, boards and leaves, with -trodden-ground its worn ground): while this eye is near, how wet it is (VillageWet) walked on a worker each ten seconds and handed to the ground (TroddenLook.Wet) and the kit (TownRain): where its ground holds water (WetGround), its lamps, and what lies open to the rain, by a depth picture taken once from the rain's own side.
public sealed class VillageWetShown : MonoBehaviour
{
    public const float Cell = 0.2f, Every = 2f, Within = 260f, Wide = 128f, High = 60f, FallSpeed = 8.5f, LampsWithin = 60f, LampBright = 1.6f;
    public const int Size = 640, RoofSize = 2048;

    public System.Func<float, float, float> height;
    public Vector2 middle;
    public int seed;
    public readonly List<(Vector3 at, float size)> lamps = new();

    VillageWet wet;
    Task<WetWeather> asking;
    Task<float[]> puddling;
    Texture2D water;
    RenderTexture roof;
    Vector2 from;
    float next;
    Matrix4x4 into;
    bool laid, shown;
    static VillageWetShown here;

    public static VillageWetShown Begin(Transform root, int seed, Vector2 middle, System.Func<float, float, float> height, IEnumerable<(Vector3 at, float size)> lamps)
    {
        var shown = root.gameObject.AddComponent<VillageWetShown>();
        (shown.seed, shown.middle, shown.height) = (seed, middle, height);
        shown.lamps.AddRange(lamps);
        return shown;
    }

    void OnDestroy()
    {
        if (water != null) Destroy(water);
        if (roof != null) Destroy(roof);
        Dry();
    }

    int readying = LooksCompiled.ReadyFrames;

    void Dry()
    {
        if (here != this) return;
        here = null;
        shown = laid = false;
        TroddenLook.Wet = Vector3.zero;
        if (!RainyTowns.On) return;
        TownRain.Hide();
        LooksCompiled.Wet(false);
    }

    void Update()
    {
        using var cost = Cost.Of("VillageWetShown.Update");
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position;
        if (new Vector2(eye.x - middle.x, eye.z - middle.y).sqrMagnitude > Within * Within)
        {
            Dry();
            return;
        }
        here = here != null && here != this && here.shown ? here : this;
        if (here != this) return;
        float shift = SkyInScene.Handed.HourShift;
        if (wet == null || wet.hourShift != shift) wet = new VillageWet(seed, World.Of(middle), Pace.Settings, shift);
        if (asking == null && GameClock.Reached(next))
        {
            next = GameClock.Next(Every);
            double world = GameClock.World;
            var walked = wet;
            asking = LowWork.Run(() => walked.At(world));
        }
        if (asking is not { IsCompleted: true }) return;
        if (asking.Exception != null)
        {
            Debug.LogException(asking.Exception);
            enabled = false;
            return;
        }
        var now = asking.Result;
        asking = null;
        shown = true;
        TroddenLook.Wet = VillageWet.Ground(now);
        if (!RainyTowns.On) return;
        LooksCompiled.Wet(!now.Dry || readying-- > 0);
        if (now.Dry && !laid) return;
        if (!Laid()) return;
        Lamps(eye);
        TownRain.Now(now, GameClock.Now, Village.Instance != null && Village.Instance.Lit ? LampBright : 0f, RenderSettings.ambientSkyColor.linear, RenderSettings.ambientEquatorColor.linear, RenderSettings.ambientGroundColor.linear, 0f);
    }

    bool Laid()
    {
        if (laid) return true;
        if (water != null) return LaidOut();
        if (puddling == null)
        {
            var (of, round) = (height, middle);
            puddling = LowWork.Run(() =>
            {
                var g = WetGround.Of(of, round, Cell, Size, 0f);
                from = g.from;
                return g.Picture();
            });
            return false;
        }
        if (!puddling.IsCompleted) return false;
        if (puddling.Exception != null)
        {
            Debug.LogException(puddling.Exception);
            enabled = false;
            return false;
        }
        water = TownRain.Picture(puddling.Result, Size);
        RoofSeen();
        return LaidOut();
    }

    bool LaidOut()
    {
        TownRain.Lay(water, from, Cell * Size, roof, into, Vector3.down * FallSpeed);
        return laid = true;
    }

    void RoofSeen()
    {
        roof = new RenderTexture(RoofSize, RoofSize, 32, RenderTextureFormat.Depth) { name = "The village from the rain's side", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        var go = new GameObject("The rain's side") { hideFlags = HideFlags.DontSave };
        var cam = go.AddComponent<Camera>();
        cam.enabled = false;
        cam.orthographic = true;
        cam.orthographicSize = Wide * 0.5f;
        cam.aspect = 1f;
        cam.nearClipPlane = 1f;
        cam.farClipPlane = High * 2f;
        cam.clearFlags = CameraClearFlags.Depth;
        cam.targetTexture = roof;
        cam.transform.SetPositionAndRotation(new Vector3(middle.x, height(middle.x, middle.y) + High, middle.y), Quaternion.Euler(90f, 0f, 0f));
        cam.Render();
        var project = cam.projectionMatrix;
        if (SystemInfo.usesReversedZBuffer) project.SetRow(2, -project.GetRow(2));
        var half = Matrix4x4.TRS(Vector3.one * 0.5f, Quaternion.identity, Vector3.one * 0.5f);
        into = half * project * cam.worldToCameraMatrix;
        cam.targetTexture = null;
        Destroy(go);
    }

    readonly List<(Vector3 at, float size, Color light)> near = new();

    void Lamps(Vector3 eye)
    {
        near.Clear();
        foreach (var (at, size) in lamps)
            if ((at - eye).sqrMagnitude < LampsWithin * LampsWithin) near.Add((at, size, new Color(1f, 0.62f, 0.3f)));
        near.Sort((a, b) => (a.at - eye).sqrMagnitude.CompareTo((b.at - eye).sqrMagnitude));
        TownRain.Lamps(near);
    }
}
