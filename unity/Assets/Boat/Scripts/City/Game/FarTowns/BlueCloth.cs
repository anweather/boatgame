using System.Threading.Tasks;
using UnityEngine;

// The long blue cloth on the mountain's Lip, moving (D67): the wind that blows there now is asked on a worker once in AsksEvery seconds, ClothHung says how the cloth lies in it, and its one mesh is laid anew each frame while the eye is within NearTo and FarEvery seconds apart beyond, for it is seen from the sea. Its hem is torn by the gales it hung through, which the book counts; the rule is ClothHung's.
public sealed class BlueCloth
{
    public const float AsksEvery = 2f, NearTo = 500f, FarEvery = 0.25f, TurnsIn = 1.5f;

    readonly Vector3[] at = new Vector3[ClothHung.Rows * ClothHung.Columns], corners = new Vector3[ClothHung.Rows * ClothHung.Columns * 2];
    readonly WeatherCells.Systems cells = new();
    readonly Mesh mesh = new() { name = "The blue cloth" };
    readonly GameObject drawn = new("The blue cloth");
    Task<TomorrowsKite.Air> asking;
    TomorrowsKite.Air air;
    Vector2 wind;
    float next, nextLaid;
    bool told;

    public BlueCloth(Transform root, Vector3 hangs, Quaternion turn)
    {
        drawn.transform.SetParent(root, false);
        drawn.transform.SetPositionAndRotation(hangs, turn);
        mesh.MarkDynamic();
        mesh.SetVertices(corners);
        mesh.SetTriangles(ClothHung.Faces(), 0);
        mesh.bounds = new Bounds(Vector3.down * (BroughtThings.ClothLong * 0.5f), Vector3.one * (BroughtThings.ClothLong * 2f + 2f));
        drawn.AddComponent<MeshFilter>().sharedMesh = mesh;
        drawn.AddComponent<MeshRenderer>().sharedMaterial = KitDrawn.Material(CityLooks.Indigo);
    }

    public bool InAGale => told && air.speed >= ClothHung.TearsFrom;

    public void Step(Vector3 eye, int seed, int tears, float dt)
    {
        Asks(seed);
        if (!told) return;
        var own = Quaternion.Inverse(drawn.transform.rotation) * new Vector3(air.toward.x, 0f, air.toward.y) * air.speed;
        wind = Vector2.Lerp(wind, new Vector2(own.x, own.z), 1f - Mathf.Exp(-dt / TurnsIn));
        bool near = (drawn.transform.position - eye).sqrMagnitude < NearTo * NearTo;
        if (!near && !GameClock.Reached(nextLaid)) return;
        nextLaid = GameClock.Next(FarEvery);
        ClothHung.Lay(at, BroughtThings.ClothWide, BroughtThings.ClothLong, wind, air.gusts, GameClock.Time, tears);
        at.CopyTo(corners, 0);
        at.CopyTo(corners, at.Length);
        mesh.SetVertices(corners);
        mesh.RecalculateNormals();
    }

    void Asks(int seed)
    {
        if (asking is { IsCompleted: true })
        {
            if (asking.IsFaulted) Debug.LogException(asking.Exception);
            else (air, told) = (asking.Result, true);
            asking = null;
        }
        if (asking != null || !GameClock.Reached(next)) return;
        next = GameClock.Next(AsksEvery);
        var place = new Vector2(drawn.transform.position.x, drawn.transform.position.z);
        double world = GameClock.World;
        var (pace, shift) = (Pace.Settings, SkyInScene.Handed.HourShift);
        asking = LowWork.OutOfSight(() => TomorrowsKite.Now(seed, place, world, pace, cells, shift));
    }

    public void Fall()
    {
        Object.Destroy(mesh);
        Object.Destroy(drawn);
    }
}
