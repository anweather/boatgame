using UnityEngine;

// The great cities standing in the sailing world (C68, the study's way A, docs/design/studies/C65/): with the island maker's islands on (MadeIslandsInPlay.On) and outside the city's own scene, every LookEvery it looks among the islands raised (Islands.Raised) for a great city's island (MadeIslands.CityAt) and lays that city round it, a CityScene of its own laid in the world (InTheWorld: nothing seeded, installed, moved or left out, and the player never moved) with this object's letters, smoke, fading, doorways' dark and lamp glow, as the city's own scene does with its part's; once the island is dropped (no longer among the islands raised, Reach.DropBeyond off it) it lets the city go: its meshes destroyed (CityScene.LetGo) and its object with its people, doors and furnished rooms. One city at a time (the great cities lie 30 km apart and more, WorldSites.CitiesApartKm; an island is raised within Reach.BuildWithin). Off (or with -no-cities, the generated islands without their cities, for a measure before and after), it does nothing: a run a tool drives ignores the kept switch (MadeIslandsSwitch), so the scripted run, the bench and the views never lay a city.
public class CitiesInWorld : MonoBehaviour
{
    public const float LookEvery = 0.5f;
    public const string OffFlag = "-no-cities";

    public static CitiesInWorld Instance { get; private set; }

    public Material letters;
    public Shader smoke;
    public Shader fade;
    public Shader doorwayDark;
    public Material glow;

    public CityScene Laid { get; private set; }
    public int Lays { get; private set; }
    public int LetGoes { get; private set; }

    RaisedIsland raised;
    float nextLook;

    void Awake()
    {
        Instance = this;
        if (!MadeIslandsInPlay.On || CityStart.In || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), OffFlag) >= 0) enabled = false;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        using var cost = Cost.Of("CitiesInWorld.Update");
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LookEvery);
        var isles = Islands.Instance;
        if (Laid != null)
        {
            if (!StillRaised(isles)) LetGo();
            return;
        }
        var made = IslandPlan.Source as MadeIslands;
        if (isles == null || made == null) return;
        foreach (var b in isles.Raised)
        {
            if (b.root == null || !(b.plan.made is MadeGround)) continue;
            var placed = made.CityAt(isles.seed, b.plan.centre, out var theme);
            if (placed == null) continue;
            Lay(b, made, placed, theme, isles.seed);
            return;
        }
    }

    bool StillRaised(Islands isles)
    {
        if (isles == null || raised == null || raised.root == null) return false;
        foreach (var b in isles.Raised)
            if (b == raised) return true;
        return false;
    }

    void Lay(RaisedIsland b, MadeIslands made, PlacedIsland placed, string theme, int worldSeed)
    {
        raised = b;
        var go = new GameObject("City of " + theme + ", in the world");
        go.SetActive(false);
        go.transform.SetParent(transform, false);
        var city = go.AddComponent<CityScene>();
        city.theme = theme;
        city.seed = worldSeed;
        city.letters = letters;
        city.smoke = smoke;
        city.fade = fade;
        city.doorwayDark = doorwayDark;
        city.glow = glow;
        city.InTheWorld(new IslandFace(made, placed, b, worldSeed));
        Laid = city;
        Lays++;
        go.SetActive(true);
    }

    public void LetGo()
    {
        if (Laid == null) return;
        Laid.LetGo();
        Destroy(Laid.gameObject);
        Laid = null;
        raised = null;
        LetGoes++;
    }

    sealed class IslandFace : ICityIslands
    {
        readonly MadeIslands made;
        readonly PlacedIsland placed;
        readonly RaisedIsland island;
        readonly int worldSeed;

        public IslandFace(MadeIslands made, PlacedIsland placed, RaisedIsland island, int worldSeed)
        {
            this.made = made;
            this.placed = placed;
            this.island = island;
            this.worldSeed = worldSeed;
        }

        public bool Begin(int seed, string theme, out Vector2 centre, out float reach)
        {
            centre = island.plan.centre;
            reach = placed.recipe.Reach;
            return true;
        }

        public void End() { }

        public CityPlan PlanOf() => made.SitesOf(worldSeed, placed.key)?.city;

        public bool Made => island.plan.made != null;

        public bool Raised => island.root != null && island.raising == null && island.solid;

        public float Height(Vector2 world) => island.plan.Height(world);

        public IslandShape Shape => island.plan.made is MadeGround m ? m.shape : null;

        public int Key => placed.key;
    }
}
