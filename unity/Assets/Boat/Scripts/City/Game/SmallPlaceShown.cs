using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A small place drawn and stood on where its island is raised (SmallPlace), whoever laid it: each cell of it at the level the light step gives the eye (TownSeen), whole near by in the looks' own paints, farther off one draw a cell in the looks' colours, and past the last line one block. A level's mesh is made the first time it is wanted, in its turn of the frame's one budget (FrameShare), and the picture changes at once when all that it wants is made, never with a hole in it; how far the lines are brought in is asked on a worker as the eye moves. Its solids are laid a few a frame, the upper floors told apart (HighFloors); its landing's lamp is lit from dusk to dawn however far off, those at the doors only within DoorsWithin and those in the rooms within RoomsWithin (HomeVillageLamps); its common fire is lit by the hour, as the home village's is; and its landing's lamp post can be tied to. Everything is let go with it.
public sealed class SmallPlaceShown : MonoBehaviour
{
    public const string Turn = "SmallPlaceShown.Make";
    public const float AsksPast = 1.5f, NoShadowFrom = 3, DoorsWithin = 300f, RoomsWithin = 45f, FireWithin = 260f, PostHead = 1.1f;
    public const int SolidsAFrame = 40, Post = Bollard.FirstNumbered + 700;

    sealed class Piece
    {
        public string name;
        public List<KitMesh.Skin> skins;
        public bool painted, shadows, made;
        public Vector3 middle;
        public GameObject go;
    }

    SmallPlace place;
    Func<float> hour;
    TownSeen seen;
    Piece[][] cells, wide;
    Piece[] rooms, shut;
    Piece block;
    readonly List<Piece> wanted = new(), shown = new(), toMake = new();
    readonly HashSet<Piece> wants = new();
    readonly List<Collider> upper = new();
    Task<float> asking;
    Vector3 askedAt = Vector3.positiveInfinity;
    float lines = 1f;
    bool pending, holdsFire;
    int laid;
    Transform drawn, solids;
    Light fireLight;
    ParticleSystem flames, licks;

    public SmallPlace Place => place;

    public bool Ready => place != null && !pending && seen.Any && laid >= place.solids.Count;

    public int Made { get; private set; }

    public int Triangles => seen == null ? 0 : seen.Triangles();

    public static bool Lit(float hour) => VillageLights.Lit(hour);

    public void Begin(SmallPlace small, Func<float> hourThere)
    {
        FrameShare.Now.Join(Turn);
        place = small;
        hour = hourThere;
        seen = new TownSeen(place.town);
        drawn = new GameObject("Drawn").transform;
        drawn.SetParent(transform, false);
        solids = new GameObject("Solid").transform;
        solids.SetParent(transform, false);
        var town = place.town;
        Piece[] Levels(string name, Func<int, List<KitMesh.Skin>> of, Vector3 middle, bool cell)
        {
            var all = new Piece[TownLight.To.Length];
            for (int l = 0; l < all.Length; l++) all[l] = new Piece { name = $"{name}, level {l}", skins = of(l), painted = cell && l == 0, shadows = cell && l < NoShadowFrom, middle = middle };
            return all;
        }
        cells = new Piece[town.groups.Count][];
        for (int i = 0; i < cells.Length; i++) cells[i] = Levels($"Cell {i}", town.groups[i].Laid, town.groups[i].middle, true);
        wide = new Piece[town.wider.Count][];
        for (int i = 0; i < wide.Length; i++)
        {
            var levels = town.wider[i].levels;
            wide[i] = Levels($"Wide cell {i}", l => levels[l], town.wider[i].middle, false);
        }
        rooms = new Piece[town.homes.Count];
        shut = new Piece[town.homes.Count];
        for (int i = 0; i < rooms.Length; i++)
        {
            rooms[i] = new Piece { name = $"Rooms {i}", skins = town.homes[i].rooms, painted = true, middle = town.homes[i].Middle };
            shut[i] = new Piece { name = $"Shut doors {i}", skins = town.homes[i].shut, middle = town.homes[i].Middle };
        }
        block = new Piece { name = "Far block", skins = town.block, middle = (town.lo + town.hi) * 0.5f };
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
        hung.lit = () => Lit(hour());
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
        Lines(eye);
        if (!pending && seen.Look(eye, lines) > 0) Want(eye);
        if (pending) Make();
    }

    void Lines(Vector3 eye)
    {
        if (asking != null)
        {
            if (!asking.IsCompleted) return;
            if (asking.IsFaulted) Debug.LogException(asking.Exception);
            else lines = asking.Result;
            asking = null;
        }
        if ((eye - askedAt).sqrMagnitude < AsksPast * AsksPast) return;
        askedAt = eye;
        var town = place.town;
        asking = LowWork.Run(() => town.AsBlock(eye) ? 1f : town.DrawnIn(eye));
    }

    void Want(Vector3 eye)
    {
        wanted.Clear();
        wants.Clear();
        void Take(Piece p)
        {
            wanted.Add(p);
            wants.Add(p);
        }
        if (seen.Block) Take(block);
        for (int i = 0; i < cells.Length; i++)
            if (seen.cells[i] != TownSeen.None) Take(cells[i][seen.cells[i]]);
        for (int i = 0; i < wide.Length; i++)
            if (seen.wide[i] != TownSeen.None) Take(wide[i][seen.wide[i]]);
        if (!seen.Block)
            for (int i = 0; i < rooms.Length; i++) Take(seen.rooms[i] ? rooms[i] : shut[i]);
        toMake.Clear();
        foreach (var p in wanted)
            if (!p.made) toMake.Add(p);
        toMake.Sort((a, b) => (b.middle - eye).sqrMagnitude.CompareTo((a.middle - eye).sqrMagnitude));
        pending = true;
    }

    void Make()
    {
        if (toMake.Count > 0)
        {
            if (!FrameShare.Now.Begin(Turn, GameClock.Frame, GameClock.WorkerSeconds)) return;
            while (toMake.Count > 0 && FrameShare.Now.Left(GameClock.WorkerSeconds))
            {
                MakeOne(toMake[^1]);
                toMake.RemoveAt(toMake.Count - 1);
            }
            FrameShare.Now.End(GameClock.WorkerSeconds);
            if (toMake.Count > 0) return;
        }
        foreach (var p in shown)
            if (!wants.Contains(p) && p.go != null) p.go.SetActive(false);
        foreach (var p in wanted)
            if (p.go != null && !p.go.activeSelf) p.go.SetActive(true);
        shown.Clear();
        shown.AddRange(wanted);
        pending = false;
    }

    void MakeOne(Piece p)
    {
        p.made = true;
        Made++;
        bool any = false;
        foreach (var k in p.skins) any |= k.vertices.Count > 0;
        if (!any) return;
        var root = KitDrawn.Root(drawn, p.name);
        p.go = root.gameObject;
        p.go.SetActive(false);
        if (p.painted)
            foreach (var k in p.skins) KitDrawn.Skin(root, p.name, k, false);
        else
        {
            var mesh = new KitMesh();
            mesh.skins.AddRange(p.skins);
            KitDrawn.Paletted(root, p.name, mesh);
        }
        if (p.shadows || p.painted) return;
        foreach (var r in p.go.GetComponentsInChildren<MeshRenderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void LaySolids()
    {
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
        if (fireLight == null) (fireLight, flames, licks) = home.GatheringFire(transform, transform.TransformPoint(place.fires[0]), SmallPlace.FireSize);
        float now = hour();
        bool near = drawn.gameObject.activeSelf && (eye - place.fires[0]).sqrMagnitude < FireWithin * FireWithin, lit = near && now is > HomesAlive.Dusks - 0.3f and < HomesFolk.Abed + 1f;
        fireLight.enabled = lit;
        foreach (var ps in new[] { flames, licks })
        {
            if (ps == null || lit == ps.isEmitting) continue;
            if (lit) ps.Play();
            else ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        if (!lit)
        {
            LetFireGo();
            return;
        }
        holdsFire = true;
        Village.FireHeldElsewhere = true;
        var how = BonfireLight.WholeGathering;
        fireLight.intensity = SmallPlace.FireSize * how.bright * VillageLights.Flicker((float)(GameClock.Now % 1000.0), 7);
        FireLights.Hold(FireLights.VillageFire, fireLight.transform.position, how.reach * Mathf.Sqrt(SmallPlace.FireSize), fireLight.color, SmallPlace.FireSize * how.bright, how.wide);
        FireLights.ShadowFrom(FireLights.VillageFire, fireLight);
    }

    void LetFireGo()
    {
        if (!holdsFire) return;
        holdsFire = false;
        Village.FireHeldElsewhere = false;
        FireLights.Drop(FireLights.VillageFire);
    }

    void OnDestroy()
    {
        SeatsLaid.Take(this);
        LetFireGo();
        foreach (var c in upper) HighFloors.Drop(c);
        foreach (var f in GetComponentsInChildren<MeshFilter>(true))
            if (f.sharedMesh != null) Destroy(f.sharedMesh);
    }
}
