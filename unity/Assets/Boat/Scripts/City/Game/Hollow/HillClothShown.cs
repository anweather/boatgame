using System.Threading.Tasks;
using UnityEngine;

// The cloth of cloud on the greatest sleeping hill in the played world (brief 407, -sleeping-hill; without it nothing makes this): TableCloth asked for the hill's own place a quarter of an hour at a time, on the world's clock, and drawn by the peaks' own cloud (PeakCap.shader) over the hill's heights, which a worker works out once when somebody first comes within sight of a laid cloth. A weather held by the command line has no hard wind to come, so then none is laid.
public sealed class HillClothShown : MonoBehaviour
{
    public const float SeenTo = 60000f, Least = 0.01f;

    static readonly int CapId = PeakCloudShown.CapId, AtId = PeakCloudShown.AtId, WayId = PeakCloudShown.WayId, ReachId = PeakCloudShown.ReachId, GroundId = ForestBeacon.GroundId, GroundAtId = ForestBeacon.GroundAtId;

    public Vector2 centre;
    public SleepingHill hill;

    TableCloth cloth;
    TableCloth.Lying now, next;
    (long from, TableCloth.Lying now, TableCloth.Lying next) ahead = (long.MinValue, default, default);
    Task<(long from, TableCloth.Lying now, TableCloth.Lying next)> looking;
    long quarter = long.MinValue;
    int asked;
    Task<Vector2[]> heights;
    Texture2D ground;
    Material look;
    MaterialPropertyBlock block;
    Mesh box;

    public TableCloth.Lying Lies { get; private set; }

    void OnDestroy()
    {
        foreach (var made in new Object[] { ground, look, box }) if (made != null) Destroy(made);
    }

    void Update()
    {
        using var cost = Cost.Of("HillClothShown.Update");
        var eye = Camera.main;
        var sky = SkyInScene.Handed?.InScene;
        if (eye == null || sky == null || sky.force != null || ShutIn.Now) return;
        var place = World.Of(eye.transform.position);
        if (World.Distance(new Vector2(place.x, place.z), centre) > SeenTo) return;
        Lies = Asked(sky);
        if (Lies.amount > Least && Ready()) Draw(eye.transform.position, World.Near(centre.x + hill.middle.x, place.x));
    }

    TableCloth.Lying Asked(Sky sky)
    {
        if (cloth == null || asked != sky.seed)
        {
            cloth = new TableCloth(sky.seed, centre, Pace.Settings, 0f, Warmth.Latitude(centre.y));
            asked = sky.seed;
            quarter = long.MinValue;
            ahead.from = long.MinValue;
            looking?.Wait();
            looking = null;
        }
        double at = GameClock.World / cloth.QuarterSeconds;
        long here = (long)System.Math.Floor(at);
        if (looking is { IsCompleted: true })
        {
            if (looking.IsFaulted) Debug.LogException(looking.Exception);
            else ahead = looking.Result;
            looking = null;
        }
        if (here != quarter && ahead.from == here) (now, next, quarter) = (ahead.now, ahead.next, here);
        long wanted = here == quarter ? here + 1 : here;
        if (looking == null && ahead.from != wanted)
        {
            var asks = cloth;
            looking = LowWork.Run(() => (wanted, asks.Quarter(wanted), asks.Quarter(wanted + 1)));
            if (GameClock.Scripted) looking.Wait();
        }
        if (here != quarter) return Lies;
        return TableCloth.Between(now, next, (float)(at - here));
    }

    bool Ready()
    {
        if (ground != null) return look != null;
        var (over, shape) = (hill.middle, hill);
        heights ??= LowWork.OutOfSight(() => TableCloth.Ground(shape.Height, over, shape.reach));
        if (!heights.IsCompleted) return false;
        ground = new Texture2D(TableCloth.GroundTexels, TableCloth.GroundTexels, TextureFormat.RGFloat, false, true) { name = "The ground under the hill's cloth", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        ground.SetPixelData(heights.Result, 0);
        ground.Apply(false, true);
        heights = null;
        look = ForestBeacon.Made(ForestBeacon.SoftShader);
        box = ForestBeacon.Box();
        block = new MaterialPropertyBlock();
        return look != null;
    }

    void Draw(Vector3 eye, float nearX)
    {
        var over = World.InScene(new Vector2(nearX, centre.y + hill.middle.y));
        var laid = new ForestCap.Soft(Lies, over, hill.reach, hill.peak, hill.peak, (float)(GameClock.Now % 4000.0));
        block.SetVector(CapId, laid.cap);
        block.SetVector(AtId, laid.at);
        block.SetVector(WayId, laid.way);
        block.SetVector(ReachId, laid.reach);
        block.SetVector(GroundAtId, new Vector4(over.x, over.y, hill.reach, 0f));
        block.SetTexture(GroundId, ground);
        Vector3 size = laid.Size, middle = laid.Middle;
        var rp = new RenderParams(look) { worldBounds = FarShapes.Bounds(eye, middle - Vector3.up * size.y, size.magnitude, size.y * 2f), matProps = block, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
        Graphics.RenderMesh(rp, box, 0, Matrix4x4.TRS(middle, Quaternion.LookRotation(new Vector3(laid.way.x, 0f, laid.way.y)), size));
    }
}
