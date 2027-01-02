using System.Collections.Generic;
using UnityEngine;

// The game filling the city's faces (T114): before the first scene loads, CityFaces' sea (the Sea's level), islands (the island maker installed as the islands' plan with only the city's island, MadeIslands.Only and IslandPlan.SourceAlone, the world's seeds set to the city's, its plan from MadeIslands.SitesOf once made, its ground IslandPlan.Height and MadeGround's shape, raised when Islands holds it made and ready), crew (Crews.Here stood or boarded on the raft), boats (CityBoats), people (CityPeopleFace, C57) and nights (C111: the catalog's CityKinds.NightOf, the city's night's look with its people's day's hours); and once the city is laid its doors and furnished rooms (CityIndoorsShown, C64). The city's scene names none of these classes; only this file and CityBoats, in the game's assembly, cross to them.
public static class CityFacesFilled
{
    static readonly ISky theSky = SkyInScene.Handed;

    static readonly ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Fill()
    {
        CityFaces.Sea = new SeaFace();
        CityFaces.Islands = new IslandsFace();
        CityFaces.Crew = new CrewFace();
        CityFaces.Boats = new BoatsFace();
        CityFaces.People = new CityPeopleFace();
        CityFaces.Nights = new NightsFace();
        MadeIslands.TownStands = CityStands.Of;
        CityScene.Ready -= CityIndoorsShown.Begin;
        CityScene.Ready += CityIndoorsShown.Begin;
        CityScene.Ready -= StreetWeedsShown.Begin;
        CityScene.Ready += StreetWeedsShown.Begin;
    }

    public static (Color worn, Color lush) GroundOf(IMadeGround made)
    {
        var ground = made != null ? GroundPalette.Of(made) : GroundPalette.Home;
        return (ground.worn, ground.lush);
    }

    sealed class NightsFace : ICityNights
    {
        public CityNight Of(CityTheme theme) => CityKinds.NightOf(theme != null ? CityKinds.Find(theme.id) : null);
    }

    sealed class SeaFace : ICitySea
    {
        public float Level => theSea.Level;
    }

    sealed class IslandsFace : ICityIslands
    {
        MadeIslands made;
        PlacedIsland placed;
        IslandPlan island;
        int seed;
        bool installed;

        public bool Begin(int seed, string theme, out Vector2 centre, out float reach)
        {
            this.seed = seed;
            centre = default;
            reach = 0f;
            var islands = global::Islands.Instance != null ? global::Islands.Instance : Object.FindFirstObjectByType<global::Islands>();
            if (islands != null) islands.seed = seed;
            installed = !(IslandPlan.Source is MadeIslands);
            var sky = theSky.Here ? theSky.InScene : Object.FindFirstObjectByType<Sky>();
            if (sky != null) sky.seed = seed;
            made = IslandPlan.Source as MadeIslands ?? MadeIslands.Use(true);
            placed = made.CityOf(seed, theme);
            if (placed == null) return false;
            made.Only = placed.key;
            IslandPlan.SourceAlone = true;
            IslandPlan.Changed();
            centre = placed.centre;
            reach = placed.recipe.Reach;
            return true;
        }

        public void End()
        {
            if (made != null) made.Only = -1;
            IslandPlan.SourceAlone = false;
            if (installed) MadeIslands.Stop();
            IslandPlan.Changed();
        }

        void Find()
        {
            var near = new List<IslandPlan>();
            var at = World.InScene(placed.centre);
            IslandPlan.Near(seed, at, 1f, near);
            island = near.Find(p => (p.centre - at).sqrMagnitude < 1f && p.made != null);
        }

        public CityPlan PlanOf()
        {
            if (placed == null) return null;
            Find();
            var sites = made.SitesOf(seed, placed.key);
            return sites != null ? sites.city : null;
        }

        public bool Made
        {
            get
            {
                if (placed == null) return false;
                if (island == null || island.made == null) Find();
                return island != null && island.made != null;
            }
        }

        public bool Raised
        {
            get
            {
                var isles = global::Islands.Instance;
                if (isles == null || placed == null) return false;
                var at = World.InScene(placed.centre);
                foreach (var b in isles.Raised)
                    if ((b.plan.centre - at).sqrMagnitude < 1f && b.plan.made != null) return b.Stands;
                return false;
            }
        }

        public float Height(Vector2 world) => island != null ? island.Height(world) : 0f;

        public IslandShape Shape => island != null && island.made is MadeGround m ? m.shape : null;
        public (Color worn, Color lush) Ground => GroundOf(island?.made);

        public int Key => placed != null ? placed.key : -1;
    }

    sealed class CrewFace : ICityCrew
    {
        public void Stand(Vector3 feet, float yaw) => Crews.Here?.Strand(feet, yaw);

        public void Aboard()
        {
            var raft = CityBoats.Raft;
            if (Crews.Here != null && raft != null) Crews.Here.BoardAt(raft, raft.transform.position);
        }
    }

    sealed class BoatsFace : ICityBoats
    {
        public void LayRaft(Vector3 at, Quaternion turn) => CityBoats.LayRaft(at, turn);

        public string LeaveOut() => CityBoats.LeaveOut();

        public string Stepping() => CityBoats.HullsStepping();
    }
}
