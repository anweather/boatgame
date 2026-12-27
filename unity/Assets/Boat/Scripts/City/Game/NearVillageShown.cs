using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The near village drawn and stood on where its isle is raised (#1571, D61; NearIsleMade): each cell of it at the level the light step gives the eye (TownSeen), whole near by in the looks' own paints, farther off one draw a cell in the looks' colours, and past the last line one block. A level's mesh is made the first time it is wanted, within the frame's one budget (FrameShare), and the picture changes at once when all that it wants is made, never with a hole in it; how far the lines are brought in is asked on a worker as the eye moves. Its solids are laid a few a frame, its lamps hung (HomeVillageLamps), its fire lit as the home village's is, its landing's two posts made to tie to, and the gleaners' raft put where they have poled it.
public sealed class NearVillageShown : MonoBehaviour
{
    public const float AsksPast = 1.5f, FireSize = 1.25f, NoShadowFrom = 3;
    public const int SolidsAFrame = 40, FirstPost = Bollard.FirstNumbered + 500;

    sealed class Piece
    {
        public string name;
        public List<KitMesh.Skin> skins;
        public bool painted, shadows, made;
        public Vector3 middle;
        public GameObject go;
    }

    NearIsleMade made;
    TownSeen seen;
    Piece[][] cells, wide;
    Piece[] rooms, shut;
    Piece block;
    readonly List<Piece> wanted = new(), shown = new(), toMake = new();
    readonly HashSet<Piece> wants = new();
    readonly Dictionary<Vector3Int, float> drawnIn = new();
    Task<float> asking;
    Vector3 askedAt = Vector3.positiveInfinity;
    float lines = 1f;
    bool pending;
    int laid;
    Transform drawn, solids, raft;
    readonly Dictionary<string, Transform> canoes = new();
    Light fireLight;
    ParticleSystem flames, licks;
    NearPeople people;
    Transform lid, flax, covers;
    float nextHiss;

    public bool Ready => made != null && !pending && seen.Any && laid >= made.solids.Count;

    public HomeVillagePlan Plan => made?.plan;

    public int Made { get; private set; }

    public int Shown => seen == null ? 0 : seen.Triangles();

    public void Begin(NearIsleMade village, VillagePeople bodies)
    {
        made = village;
        FrameShare.Now.Join("NearVillageShown.Make");
        seen = new TownSeen(made.town);
        drawn = new GameObject("Near village, drawn").transform;
        drawn.SetParent(transform, false);
        solids = new GameObject("Near village, solid").transform;
        solids.SetParent(transform, false);
        SeatsLaid.Lay(this, made.rests, transform.localToWorldMatrix);
        var town = made.town;
        cells = new Piece[town.groups.Count][];
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = new Piece[TownLight.To.Length];
            for (int l = 0; l < cells[i].Length; l++) cells[i][l] = new Piece { name = $"Cell {i}, level {l}", skins = town.groups[i].Laid(l), painted = l == 0, shadows = l < NoShadowFrom, middle = town.groups[i].middle };
        }
        wide = new Piece[town.wider.Count][];
        for (int i = 0; i < wide.Length; i++)
        {
            wide[i] = new Piece[TownLight.To.Length];
            for (int l = 0; l < wide[i].Length; l++) wide[i][l] = new Piece { name = $"Wide cell {i}, level {l}", skins = town.wider[i].levels[l], middle = town.wider[i].middle };
        }
        rooms = new Piece[town.homes.Count];
        shut = new Piece[town.homes.Count];
        for (int i = 0; i < rooms.Length; i++)
        {
            rooms[i] = new Piece { name = $"Rooms {i}", skins = town.homes[i].rooms, painted = true, middle = town.homes[i].Middle };
            shut[i] = new Piece { name = $"Shut doors {i}", skins = town.homes[i].shut, middle = town.homes[i].Middle };
        }
        block = new Piece { name = "Far block", skins = town.block, middle = (town.lo + town.hi) * 0.5f };
        var at = transform.position;
        var lamps = made.lamps.ConvertAll(l => (l.at + at, l.wide));
        HomeVillageLamps.Hang(drawn, lamps);
        WindowLamps.Hang(drawn, lamps, transform.TransformPoint(made.PostAt(0)), true);
        Posts();
        var mesh = new KitMesh();
        mesh.Add(made.raft, new Vector3(-NearIsleFinds.ReefRaft.x, 0f, -NearIsleFinds.ReefRaft.y), Quaternion.identity);
        raft = KitDrawn.Draw(transform, "The gleaners' raft", mesh, false);
        foreach (var (recipe, corner, turn) in made.canoes)
        {
            var own = new KitMesh();
            own.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
            canoes[recipe.type] = KitDrawn.Draw(transform, recipe.type, own, false);
        }
        BoatsAshoreShown.Begin(transform, made.plan, new Vector2(at.x, at.z), NearIsleMade.Canoes(made.plan), name => canoes.TryGetValue(name, out var c) ? c : null, solids, () => people != null && people.Now != null ? (people.Now, people.Time) : default, b => NearCast.GrownOf(b.house), () => false);
        if (TrailsToViews.On)
        {
            var (lies, turned) = NearIsleTrail.SailLies(made.plan);
            FindsLying.Here?.Lay(this, FoundThings.IslandKey(IslandPlan.NearIsleCentre), Find.MarusSail, TrailFinds.ByTrail, transform.position + lies, turned);
        }
        if (bodies == null) return;
        people = NearPeople.Begin(transform, made.plan, new Vector2(at.x, at.z), bodies);
        if (!VillageDay.On) return;
        var (plan, off) = (made.plan, people.at);
        VillageWetShown.Begin(transform, Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed, plan.site.middle + off, (x, z) => plan.Ground(new Vector2(x, z) - off), System.Array.Empty<(Vector3, float)>());
    }

    void Posts()
    {
        for (int i = 0; i < NearIsleMade.Posts.Length; i++)
        {
            var go = new GameObject("Landing post " + i);
            go.SetActive(false);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = made.PostAt(i);
            var post = go.AddComponent<Bollard>();
            post.numbered = FirstPost + i;
            post.above = NearIsleMade.PostHead;
            go.SetActive(true);
        }
    }

    public void ShowAll(bool show)
    {
        if (drawn != null && drawn.gameObject.activeSelf != show) drawn.gameObject.SetActive(show);
        if (raft != null && raft.gameObject.activeSelf != show) raft.gameObject.SetActive(show);
        foreach (var c in canoes.Values)
            if (c.gameObject.activeSelf != show) c.gameObject.SetActive(show);
    }

    void Update()
    {
        using var cost = Cost.Of("NearVillageShown.Update");
        if (made == null) return;
        LaySolids();
        Fire();
        InTheRain();
        if (people != null && people.Now != null)
        {
            var (at, turn) = people.Now.RaftAt(people.Time);
            raft.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
        }
        else Beached();
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position - transform.position;
        Lines(eye);
        if (!pending && seen.Look(eye, lines) > 0) Want(eye);
        if (pending) Make();
    }

    void Beached()
    {
        var at = made.plan.site.At(NearDays.Beached.x, NearDays.Beached.y);
        raft.localPosition = new Vector3(at.x, 0f, at.y);
        raft.localRotation = Quaternion.Euler(0f, made.plan.site.Facing, 0f);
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
        var town = made.town;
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
            if (!FrameShare.Now.Begin("NearVillageShown.Make", GameClock.Frame, GameClock.WorkerSeconds)) return;
            while (toMake.Count > 0 && FrameShare.Now.Left(GameClock.WorkerSeconds))
            {
                MakeOne(toMake[toMake.Count - 1]);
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
            KitDrawn.Skins(root, p.name, p.skins, false);
        else
        {
            var mesh = new KitMesh();
            mesh.skins.AddRange(p.skins);
            KitDrawn.Paletted(root, p.name, mesh);
        }
        foreach (var r in p.go.GetComponentsInChildren<MeshRenderer>(true))
            if (!p.shadows && !p.painted) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        foreach (var k in p.skins)
        {
            k.vertices.Clear();
            k.vertices.TrimExcess();
            k.normals.Clear();
            k.normals.TrimExcess();
        }
    }

    void LaySolids()
    {
        for (int n = 0; n < SolidsAFrame && laid < made.solids.Count; n++, laid++)
        {
            var b = made.solids[laid];
            var go = new GameObject(b.what);
            go.transform.SetParent(solids, false);
            go.transform.localPosition = b.middle;
            go.transform.localRotation = b.turn;
            go.AddComponent<BoxCollider>().size = b.size;
        }
    }

    void Fire()
    {
        var home = Village.Instance;
        if (home == null || home.FlameMaterial == null) return;
        if (fireLight == null) (fireLight, flames, licks) = home.GatheringFire(transform, transform.position + made.fire + Vector3.up * 0.25f, FireSize);
        float covered = people != null && people.Now?.weather is { } sky ? sky.Put(HomeStorm.Fire, people.Time) : 0f;
        Lid(covered);
        bool lit = home.Lit;
        fireLight.enabled = lit;
        Afar(home, lit);
        foreach (var ps in new[] { flames, licks })
        {
            bool open = lit && covered < 0.5f;
            if (ps == null || open == ps.isEmitting) continue;
            if (open) ps.Play();
            else ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        Village.FireHeldElsewhere = drawn.gameObject.activeSelf;
        if (!lit || !Village.FireHeldElsewhere)
        {
            if (Village.FireHeldElsewhere) FireLights.Drop(FireLights.VillageFire);
            return;
        }
        var how = BonfireLight.WholeGathering;
        float glow = Mathf.Lerp(1f, Village.LidGlow, covered);
        fireLight.intensity = glow * FireSize * how.bright * VillageLights.Flicker((float)(GameClock.Now % 1000.0), 5);
        FireLights.Hold(FireLights.VillageFire, fireLight.transform.position, how.reach * Mathf.Sqrt(FireSize), fireLight.color, glow * FireSize * how.bright, how.wide);
        FireLights.ShadowFrom(FireLights.VillageFire, fireLight);
    }

    FireAfar afar;

    void Afar(Village home, bool lit)
    {
        if (!DarkNights.Switched || Camera.main == null || SkyInScene.Handed.InScene is not { } sky) return;
        var fire = transform.position + made.fire;
        if (afar == null) afar = FireAfar.Hang(transform, fire, home.FlameMaterial);
        afar.Show(lit, fire, Camera.main.transform, sky, (float)(GameClock.Now % 1000.0));
    }

    void InTheRain()
    {
        if (made.hung == null || people == null || people.Now?.weather == null) return;
        bool near = drawn.gameObject.activeSelf && !seen.Block;
        Stand(ref flax, "The hung flax", made.hung.Value, near && people.Now.weather.Put(HomeStorm.FlaxHung, people.Time) < 0.5f);
        Stand(ref covers, "The white pans' covers", made.covers.Value, near && people.Now.PansCovered(people.Time) > 0.5f);
    }

    void Stand(ref Transform root, string name, (KitRecipe recipe, Vector3 corner, float turn) piece, bool stands)
    {
        if (root == null)
        {
            if (!stands) return;
            var mesh = KitMesh.Made();
            mesh.Add(piece.recipe, piece.corner, Quaternion.Euler(0f, piece.turn, 0f));
            root = KitDrawn.Draw(drawn, name, mesh, false);
        }
        if (root.gameObject.activeSelf != stands) root.gameObject.SetActive(stands);
    }

    void Lid(float covered)
    {
        if (covered <= 0.5f)
        {
            if (lid != null) lid.gameObject.SetActive(false);
            return;
        }
        if (lid == null)
        {
            var mesh = KitMesh.Made();
            mesh.Add(HomeVillageWorks.LidOver(made.fire), Vector3.zero, Quaternion.identity);
            lid = KitDrawn.Draw(drawn, "The fire's lid", mesh, false);
        }
        lid.gameObject.SetActive(true);
        if (!people.Now.weather.sky.Wet(people.Time) || !GameClock.Reached(nextHiss)) return;
        nextHiss = GameClock.Next(HomeVillageWeatherShown.HissEvery);
        Sounds.Once("Fire: hiss", transform.position + made.fire, 0.35f, 1f, 1.5f, 22f);
    }

    void OnDestroy()
    {
        SeatsLaid.Take(this);
        FindsLying.Here?.Take(this);
        Village.FireHeldElsewhere = false;
        foreach (var f in GetComponentsInChildren<MeshFilter>(true))
            if (f.sharedMesh != null) Destroy(f.sharedMesh);
    }
}
