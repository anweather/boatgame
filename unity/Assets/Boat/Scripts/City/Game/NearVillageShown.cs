using System.Collections.Generic;
using UnityEngine;

// The near village drawn and stood on where its isle is raised (#1571, D61; NearIsleMade): each cell of it at the level the light step gives the eye (TownSeen), whole near by in the looks' own paints, farther off one draw a cell in the looks' colours, and past the last line one block. A level's mesh is made the first time it is wanted, within the frame's one budget (FrameShare), and the picture changes at once when all that it wants is made, never with a hole in it; how far the lines are brought in is asked on a worker as the eye moves. Its solids are laid a few a frame, its lamps hung (HomeVillageLamps), its fire lit as the home village's is, its landing's two posts made to tie to, and the gleaners' raft put where they have poled it.
public sealed class NearVillageShown : MonoBehaviour
{
    public const float FireSize = 1.25f;
    public const int SolidsAFrame = 40, FirstPost = Bollard.FirstNumbered + 500;

    NearIsleMade made;
    TownPieces pieces;
    int laid;
    Transform drawn, solids, raft;
    readonly Dictionary<string, Transform> canoes = new();
    Light fireLight;
    ParticleSystem flames, licks;
    NearPeople people;
    Transform lid, flax, covers;
    float nextHiss;

    public bool Ready => made != null && pieces.Ready && laid >= made.solids.Count;

    public HomeVillagePlan Plan => made?.plan;

    public int Made => pieces == null ? 0 : pieces.Made;

    public int Shown => pieces == null ? 0 : pieces.Triangles;

    public void Begin(NearIsleMade village, VillagePeople bodies)
    {
        made = village;
        drawn = new GameObject("Near village, drawn").transform;
        drawn.SetParent(transform, false);
        solids = new GameObject("Near village, solid").transform;
        solids.SetParent(transform, false);
        SeatsLaid.Lay(this, made.rests, transform.localToWorldMatrix);
        pieces = new TownPieces(made.town, drawn, "NearVillageShown.Make", true);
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
        NearKeptShown.Begin(transform, made.plan, made.solids);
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
        pieces.Look(eye);
    }

    void Beached()
    {
        var at = made.plan.site.At(NearDays.Beached.x, NearDays.Beached.y);
        raft.localPosition = new Vector3(at.x, 0f, at.y);
        raft.localRotation = Quaternion.Euler(0f, made.plan.site.Facing, 0f);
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
        bool seen = drawn.gameObject.activeSelf, held = FireHeld.By(this, seen, Camera.main is { } eye ? (eye.transform.position - fireLight.transform.position).magnitude : 0f);
        if (!lit || !seen)
        {
            if (held) FireLights.Drop(FireLights.VillageFire);
            return;
        }
        var how = BonfireLight.WholeGathering;
        float glow = Mathf.Lerp(1f, Village.LidGlow, covered);
        fireLight.intensity = glow * FireSize * how.bright * VillageLights.Flicker((float)(GameClock.Now % 1000.0), 5);
        if (!held) return;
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
        bool near = drawn.gameObject.activeSelf && !pieces.Block;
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
        FireHeld.By(this, false);
        foreach (var f in GetComponentsInChildren<MeshFilter>(true))
            if (f.sharedMesh != null) Destroy(f.sharedMesh);
    }
}
