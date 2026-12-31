using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The blue kites drawn over their reels wherever they lie or are held (D67): each asks tomorrow's air at its own place on a worker, once in AsksEvery seconds (TomorrowsKite.Tomorrow, with weather cells of its own), and KiteFlown says where it stands; under water it does not fly. The string is one line. Which way it points is the whole of its use, and nobody says so.
public sealed class BlueKites
{
    public const float AsksEvery = 2f, SeenTo = 400f, Tail = 1.3f;

    sealed class Kite
    {
        public Loose thing;
        public readonly KiteFlown flown = new();
        public readonly WeatherCells.Systems cells = new();
        public Transform drawn;
        public LineRenderer line;
        public Task<TomorrowsKite.Air> asking;
        public TomorrowsKite.Air air;
        public bool told;
        public float next;
    }

    readonly Transform root;
    readonly Dictionary<int, Kite> kites = new();
    readonly List<int> gone = new();

    public BlueKites(Transform root) => this.root = root;

    public void Step(Vector3 eye, int seed, float dt)
    {
        var things = LooseThings.Instance;
        if (things == null) return;
        gone.Clear();
        foreach (var k in kites)
            if (k.Value.thing == null) gone.Add(k.Key);
        foreach (int id in gone) Fall(id);
        foreach (var x in things.All)
            if (x != null && x.IsBlueKite && !kites.ContainsKey(x.Id)) kites[x.Id] = Made(x);
        foreach (var k in kites.Values) Flies(k, eye, seed, dt);
    }

    Kite Made(Loose x)
    {
        var recipe = TradeThings.New("the blue kite");
        BroughtThings.Kite(recipe, Tail);
        var mesh = KitMesh.Made();
        mesh.Add(recipe, Vector3.zero, Quaternion.identity);
        var line = new GameObject("The kite's string").AddComponent<LineRenderer>();
        line.transform.SetParent(root, false);
        line.positionCount = 9;
        line.widthMultiplier = 0.012f;
        line.sharedMaterial = KitDrawn.Material(CityLooks.Linen);
        return new Kite { thing = x, drawn = KitDrawn.Draw(root, "The blue kite", mesh, false), line = line };
    }

    static void Flies(Kite k, Vector3 eye, int seed, float dt)
    {
        var from = k.thing.transform.position;
        bool near = (from - eye).sqrMagnitude < SeenTo * SeenTo;
        k.drawn.gameObject.SetActive(near);
        k.line.gameObject.SetActive(near);
        if (!near) return;
        if (k.asking is { IsCompleted: true })
        {
            if (k.asking.IsFaulted) Debug.LogException(k.asking.Exception);
            else (k.air, k.told) = (k.asking.Result, true);
            k.asking = null;
        }
        if (k.asking == null && GameClock.Reached(k.next))
        {
            k.next = GameClock.Next(AsksEvery);
            var at = new Vector2(from.x, from.z);
            double world = GameClock.World;
            var (pace, cells, shift) = (Pace.Settings, k.cells, SkyInScene.Handed.HourShift);
            k.asking = LowWork.OutOfSight(() => TomorrowsKite.Tomorrow(seed, at, world, pace, cells, shift));
        }
        if (!k.told) return;
        var sea = SeaInScene.Handed;
        k.flown.Step(k.air, sea.Here && from.y < sea.HeightAt(from) + KiteFlown.Wet, dt);
        var kite = k.flown.At(from, k.air.gusts);
        k.drawn.SetPositionAndRotation(kite, k.flown.Turn(k.air.gusts));
        int many = k.line.positionCount;
        float sags = 0.14f * (kite - from).magnitude;
        for (int i = 0; i < many; i++)
        {
            float t = (float)i / (many - 1);
            k.line.SetPosition(i, Vector3.Lerp(from, kite, t) + Vector3.down * (sags * t * (1f - t)));
        }
    }

    void Fall(int id)
    {
        var k = kites[id];
        foreach (var f in k.drawn.GetComponentsInChildren<MeshFilter>(true)) Object.Destroy(f.sharedMesh);
        Object.Destroy(k.drawn.gameObject);
        Object.Destroy(k.line.gameObject);
        kites.Remove(id);
    }
}
