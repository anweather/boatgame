using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A small place drawn and stood on where its island is raised (SmallPlace), whoever laid it: each cell of it at the level the light step gives the eye (TownSeen), whole near by in the looks' own paints, farther off one draw a cell in the looks' colours, and past the last line one block. A level's mesh is made the first time it is wanted, in its turn of the frame's one budget (FrameShare), and the picture changes at once when all that it wants is made, never with a hole in it; how far the lines are brought in is asked on a worker as the eye moves. Its solids are laid a few a frame, the upper floors told apart (HighFloors); its landing's lamp is lit from dusk to dawn however far off, those at the doors only within DoorsWithin and those in the rooms within RoomsWithin (HomeVillageLamps); its common fire is lit by the hour, as the home village's is; and its landing's lamp post can be tied to. Everything is let go with it.
public sealed class SmallPlaceShown : MonoBehaviour
{
    public const string Turn = "SmallPlaceShown.Make";
    public const float DoorsWithin = 300f, RoomsWithin = 45f, FireWithin = 260f, PostHead = 1.1f;
    public const int SolidsAFrame = 40, Post = Bollard.FirstNumbered + 700;

    SmallPlace place;
    Func<float> hour;
    TownPieces pieces;
    readonly List<Collider> upper = new();
    int laid;
    Transform drawn, solids;
    GatheringFire fire;

    public SmallPlace Place => place;

    public bool Ready => place != null && pieces.Ready && laid >= place.solids.Count && walled && !baking.HasValue;

    public int Made => pieces == null ? 0 : pieces.Made;

    public int Triangles => pieces == null ? 0 : pieces.Triangles;

    public static bool Lit(float hour) => VillageLights.Lit(hour);

    public void Begin(SmallPlace small, Func<float> hourThere)
    {
        place = small;
        hour = hourThere;
        drawn = new GameObject("Drawn").transform;
        drawn.SetParent(transform, false);
        solids = new GameObject("Solid").transform;
        solids.SetParent(transform, false);
        pieces = new TownPieces(place.town, drawn, Turn, false);
        Hang(place.landing, float.PositiveInfinity);
        Hang(place.doors, DoorsWithin);
        Hang(place.rooms, RoomsWithin);
        foreach (var lamp in place.landing) Tie(lamp.at);
        SeatsLaid.Lay(this, place.rests, transform.localToWorldMatrix);
    }

    void Hang(List<SmallPlace.Lamp> lamps, float within)
    {
        if (lamps.Count == 0) return;
        var hung = HomeVillageLamps.Hang(drawn, lamps.ConvertAll(l => (transform.TransformPoint(l.at), l.wide)));
        hung.within = within;
        hung.litBy = () => Lit(hour());
    }

    void Tie(Vector3 lamp)
    {
        var foot = PlaceFoot(lamp);
        var go = new GameObject("Landing post");
        go.SetActive(false);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = foot;
        var post = go.AddComponent<Bollard>();
        post.numbered = Post;
        post.above = PostHead;
        go.SetActive(true);
    }

    Vector3 PlaceFoot(Vector3 lamp)
    {
        foreach (var (recipe, corner, _) in place.plan.pieces)
            if (recipe.type == SmallPlace.LandingLamp) return corner;
        return new Vector3(lamp.x, 0f, lamp.z);
    }

    public void ShowAll(bool show)
    {
        if (drawn != null && drawn.gameObject.activeSelf != show) drawn.gameObject.SetActive(show);
    }

    void Update()
    {
        using var cost = Cost.Of("SmallPlaceShown.Update");
        if (place == null) return;
        LaySolids();
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position - transform.position;
        Fire(eye);
        if (!drawn.gameObject.activeSelf) return;
        pieces.Look(eye);
    }

    bool walled;
    Mesh walls;
    (Mesh mesh, Task baked)? baking;

    void LayWalls()
    {
        if (baking is { } b)
        {
            if (!b.baked.IsCompleted) return;
            solids.gameObject.AddComponent<MeshCollider>().sharedMesh = b.mesh;
            baking = null;
            return;
        }
        if (walled) return;
        walled = true;
        if (place.walls.triangles.Count == 0) return;
        walls = new Mesh { name = place.name + "'s walls", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        walls.SetVertices(place.walls.at);
        walls.SetTriangles(place.walls.triangles, 0);
        int id = walls.GetInstanceID();
        baking = (walls, LowWork.Run(() => Physics.BakeMesh(id, false)));
    }

    void LaySolids()
    {
        LayWalls();
        for (int n = 0; n < SolidsAFrame && laid < place.solids.Count; n++, laid++)
        {
            var b = place.solids[laid];
            var go = new GameObject(b.what);
            go.transform.SetParent(solids, false);
            go.transform.localPosition = b.middle;
            go.transform.localRotation = b.turn;
            var box = go.AddComponent<BoxCollider>();
            box.size = b.size;
            if (!b.overhead) continue;
            HighFloors.Add(box);
            upper.Add(box);
        }
    }

    void Fire(Vector3 eye)
    {
        var home = Village.Instance;
        if (place.fires.Count == 0 || home == null || home.FlameMaterial == null) return;
        fire ??= new GatheringFire(home, transform, transform.TransformPoint(place.fires[0]), SmallPlace.FireSize, 7);
        float now = hour();
        bool near = drawn.gameObject.activeSelf && (eye - place.fires[0]).sqrMagnitude < FireWithin * FireWithin, lit = near && now is > HomesAlive.Dusks - 0.3f and < HomesFolk.Abed + 1f;
        fire.Burns(lit, lit);
        if (lit) fire.Shines(true);
        else LetFireGo();
    }

    void LetFireGo()
    {
        if (fire != null && fire.LetsGo()) FireLights.Drop(FireLights.VillageFire);
    }

    void OnDestroy()
    {
        SeatsLaid.Take(this);
        LetFireGo();
        foreach (var c in upper) HighFloors.Drop(c);
        if (walls != null) Destroy(walls);
        foreach (var f in GetComponentsInChildren<MeshFilter>(true))
            if (f.sharedMesh != null) Destroy(f.sharedMesh);
    }
}
