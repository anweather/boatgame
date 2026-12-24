using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The home village as the great storm finds, breaks and leaves it, drawn (S10): from the day before, when the canoes are drawn up higher than ever, in place of the village's own merged homes; each house as a body of its own in its three states (as it was, in the eye, in the morning), changed at the second the ruin says it goes; what stands and lies between the houses in the same three; the dock's deck with its boards gone; the palms about it down. Every mesh is made on a worker and handed to the graphics card one a frame, before it is wanted. Posts, decks and trunks are walked against as they are drawn, and the old houses' unseen walls and floors are let go with the houses. From far off, blocks.
public sealed class HomeStormShown : MonoBehaviour
{
    public const float FarFrom = 0.035f, FellsEvery = 5f, FootprintPast = 0.75f, PalmFoot = 0.35f;
    static readonly HashSet<string> Hard = new() { CityLooks.Drift, CityLooks.DarkWood, CityLooks.TreeBark, CityLooks.WornPlank, CityLooks.HomeGrey };
    static readonly HashSet<string> Soft = new() { "straw and leaves", "petals", "the sea's highest line", "wall feet", "the hillside", "taro garden", "caught in the tree", "caught in the palms", "coral along the way" };

    sealed class Set
    {
        public KitMesh hard = KitMesh.Made(), soft = KitMesh.Made();
        public Transform root;
    }

    sealed class Hauled
    {
        public Set set;
        public Vector3 from;
    }

    StormOverHome storm;
    Village village;
    readonly Dictionary<(int house, int state), Set> houses = new();
    readonly Set[] between = new Set[3];
    readonly List<Hauled> canoes = new();
    KitMesh far;
    Transform fromAfar;
    readonly List<Collider> oldSolids = new();
    readonly List<(Collider solid, int house)> ofHouses = new();
    readonly List<Transform> gone = new();
    Transform lamps;
    Mesh deckWas, deckOpen;
    MeshFilter deck;
    HomeVillageLetGo letGo;
    bool drawn, instead;
    int lastBetween = -1;
    float nextFell;

    public static HomeStormShown Of(Village village, StormOverHome storm)
    {
        var go = new GameObject("Home village in the great storm");
        go.transform.SetParent(village.transform, false);
        var s = go.AddComponent<HomeStormShown>();
        s.storm = storm;
        s.village = village;
        s.letGo = go.AddComponent<HomeVillageLetGo>();
        s.StartCoroutine(s.Drawn());
        return s;
    }

    static bool Changes(StormOverHome storm, int house) => house < 0 || storm.ruin.buildings[house].left != HomeLeft.Whole;

    static void Add(Set to, KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored = false) => (recipe.type != null && Soft.Contains(recipe.type) || recipe.type != null && recipe.type.StartsWith("torn from ") ? to.soft : to.hard).Add(recipe, corner, turn, mirrored);

    void Make()
    {
        var plan = storm.plan;
        far = new KitMesh();
        foreach (var b in HomeVillageMade.Settlement(plan).buildings)
        {
            var at = CottageDress.Corner(b);
            var corner = new Vector3(at.x, b.floor, at.y);
            var way = Quaternion.Euler(0f, b.Turn, 0f);
            for (int state = 0; state < (Changes(storm, b.seed) ? 3 : 1); state++)
            {
                var recipe = state == 0 ? HomeVillageKit.Make(b, plan, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z))), null) : (state == 1 ? storm.eye : storm.morning).stood.Find(s => s.building.seed == b.seed).recipe;
                var set = houses[(b.seed, state)] = new Set();
                Add(set, recipe, corner, way, b.mirrored);
                if (state == (Changes(storm, b.seed) ? 2 : 0)) far.AddBlock(recipe, corner, way, b.mirrored);
            }
        }
        var up = StormOverHome.HauledUp(plan);
        between[0] = new Set();
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan, HomeStorm.Calm, up))
        {
            if (HomeVillageMadeShown.KeptByTheVillage.Contains(recipe.type)) continue;
            var way = Quaternion.Euler(0f, turn, 0f);
            int n = up.FindIndex(s => s.name == recipe.type && s.kind == HomeShoreKind.Canoe);
            if (n < 0 || (up[n].at - plan.shore[n].at).sqrMagnitude < 0.01f)
            {
                Add(between[0], recipe, corner, way);
                continue;
            }
            var set = new Set();
            Add(set, recipe, corner, way);
            Vector2 was = plan.shore[n].at, now = up[n].at;
            canoes.Add(new Hauled { set = set, from = new Vector3(was.x - now.x, plan.Ground(was) - plan.Ground(now), was.y - now.y) });
        }
        for (int k = 1; k < 3; k++)
        {
            between[k] = new Set();
            foreach (var (recipe, corner, turn) in (k == 1 ? storm.eye : storm.morning).Between)
                if (!HomeVillageMadeShown.KeptByTheVillage.Contains(recipe.type)) Add(between[k], recipe, corner, Quaternion.Euler(0f, turn, 0f));
            if (k == 2)
                foreach (var (recipe, corner, turn) in storm.morning.Between)
                    if (recipe.block.Count > 0) far.AddBlock(recipe, corner, Quaternion.Euler(0f, turn, 0f));
        }
    }

    IEnumerable<(Set set, string name)> Sets()
    {
        foreach (var kv in houses) yield return (kv.Value, $"House {kv.Key.house}, {(kv.Key.state == 0 ? "as it was" : kv.Key.state == 1 ? "in the eye" : "in the morning")}");
        for (int k = 0; k < 3; k++) yield return (between[k], k == 0 ? "Between the homes, before" : k == 1 ? "Between the homes, in the eye" : "Between the homes, in the morning");
        foreach (var c in canoes) yield return (c.set, "A canoe drawn up");
    }

    IEnumerator Drawn()
    {
        var making = Task.Run(() => HomeVillageMade.In(HomeStorm.Calm, () =>
        {
            Make();
            return true;
        }));
        while (!making.IsCompleted) yield return null;
        if (making.IsFaulted)
        {
            Debug.LogException(making.Exception);
            yield break;
        }
        foreach (var (set, name) in Sets().ToList())
        {
            set.root = KitDrawn.Root(transform, name);
            set.root.gameObject.SetActive(false);
            foreach (var skin in set.hard.skins)
            {
                KitDrawn.Skin(set.root, name, skin, Hard.Contains(KitMesh.Outdoors(skin.look)));
                yield return null;
            }
            foreach (var skin in set.soft.skins)
            {
                KitDrawn.Skin(set.root, name, skin, false);
                yield return null;
            }
            letGo.Keep(set.root);
            set.hard = set.soft = null;
        }
        var blocks = KitDrawn.Root(transform, "From far off");
        foreach (var skin in far.skins) KitDrawn.Skin(blocks, "From far off", skin, false);
        letGo.Keep(blocks);
        far = null;
        Levels(blocks);
        Found();
        drawn = true;
        Debug.Log($"STORM the village drawn in its three states: {letGo.Kept} meshes");
    }

    void Levels(Transform blocks)
    {
        var group = gameObject.AddComponent<LODGroup>();
        var whole = GetComponentsInChildren<Renderer>(true).Where(r => !r.transform.IsChildOf(blocks)).ToArray();
        group.SetLODs(new[] { new LOD(FarFrom, whole), new LOD(0.004f, blocks.GetComponentsInChildren<Renderer>(true)) });
        var at = storm.plan.site.middle;
        group.localReferencePoint = new Vector3(at.x, storm.plan.site.level, at.y);
        group.size = 60f;
        blocks.gameObject.SetActive(false);
        fromAfar = blocks;
    }

    void Found()
    {
        foreach (string name in new[] { "Homes made again", "Between the homes", "The tree, the gate, the sail walk and the sail house" })
            if (village.transform.Find("Home village/" + name) is { } t) gone.Add(t);
        lamps = village.transform.Find("Home village/Lamps");
        foreach (var solid in village.GetComponentsInChildren<Collider>(true))
        {
            if (solid.transform.IsChildOf(transform) || gone.Exists(g => solid.transform.IsChildOf(g))) continue;
            var middle = solid.bounds.center;
            var at = new Vector2(village.transform.InverseTransformPoint(middle).x, village.transform.InverseTransformPoint(middle).z);
            foreach (var h in storm.plan.huts)
                if (Changes(storm, h.index) && h.Outside(at) < FootprintPast && solid.bounds.size.x < 14f && solid.bounds.size.z < 14f) ofHouses.Add((solid, h.index));
        }
        if (village.transform.Find("Dock/Planks") is { } planks && planks.TryGetComponent(out deck))
        {
            deckWas = deck.sharedMesh;
            var s = DockDeck.Build(village.dockWidth, storm.plan.site.dockLength, OwnRaftPlan.HeadHalfWidth * 2f, Village.HeadDepth, village.seed, HomeVillageAfter.Open);
            deckOpen = new Mesh { name = "Planks, some gone" };
            deckOpen.SetVertices(s.verts);
            deckOpen.SetNormals(s.normals);
            deckOpen.SetUVs(0, s.uvs);
            deckOpen.SetTriangles(s.tris, 0);
            deckOpen.RecalculateBounds();
        }
    }

    public void At(float since, float daySeconds)
    {
        float hauls = -StormOverHome.HauledBefore * daySeconds;
        if (!drawn || since < hauls) return;
        if (!instead)
        {
            instead = true;
            fromAfar.gameObject.SetActive(true);
            WeathersAside(true);
            village.Without(gone, transform);
        }
        float share = 1f - Mathf.Clamp01((since - hauls) / HomeStormLife.HaulsFor);
        int now = since < storm.ruin.storm.shape.PushFrom(1) ? 0 : since < storm.ruin.storm.shape.EyeTo + 60f ? 1 : 2;
        foreach (var c in canoes)
        {
            Active(c.set.root, now == 0);
            c.set.root.localPosition = c.from * share;
        }
        foreach (var kv in houses)
        {
            int state = !Changes(storm, kv.Key.house) ? 0 : kv.Key.house < 0 ? now : storm.ShownOf(kv.Key.house, since);
            Active(kv.Value.root, kv.Key.state == state);
        }
        for (int k = 0; k < 3; k++) Active(between[k].root, k == now);
        if (lamps != null) Active(lamps, since < storm.LeavesFrom);
        foreach (var (solid, house) in ofHouses)
            if (solid != null && solid.enabled != (storm.ShownOf(house, since) == 0)) solid.enabled = !solid.enabled;
        if (now != lastBetween && deck != null)
        {
            deck.sharedMesh = now == 0 ? deckWas : deckOpen;
            village.MergedAgain(transform);
        }
        lastBetween = now;
        if (now == 0 || !GameClock.Reached(nextFell)) return;
        nextFell = GameClock.Next(FellsEvery);
        Fell(since);
    }

    void WeathersAside(bool on)
    {
        if (village.GetComponentInChildren<HomeVillageWeatherShown>(true) is { } usual) usual.StandsAside(on);
    }

    static void Active(Transform t, bool on)
    {
        if (t != null && t.gameObject.activeSelf != on) t.gameObject.SetActive(on);
    }

    void Fell(float since)
    {
        var down = storm.ruin.palms.FindAll(p => lastBetween == 2 || !p.second).ConvertAll(p => p.foot);
        var middle = storm.plan.site.middle;
        bool Falls(Vector2 foot)
        {
            if ((foot - middle).sqrMagnitude > HomeVillageRuin.PalmsWithin * HomeVillageRuin.PalmsWithin) return false;
            foreach (var p in down)
                if ((p - foot).sqrMagnitude < PalmFoot * PalmFoot) return true;
            return false;
        }
        foreach (var stand in PalmStand.Live) stand.Fell(Falls);
        SolidTrunks.Fell("Palm", Falls);
        _ = since;
    }

    public void GoneAgain()
    {
        foreach (var stand in PalmStand.Live) stand.Fell(null);
        foreach (var (solid, _) in ofHouses)
            if (solid != null) solid.enabled = true;
        if (deck != null && deckWas != null) deck.sharedMesh = deckWas;
        foreach (var t in gone) Active(t, true);
        if (village != null) WeathersAside(false);
        if (lamps != null) Active(lamps, true);
        if (instead && village != null) village.MergedAgain(transform);
        if (deckOpen != null) Destroy(deckOpen);
        Destroy(gameObject);
    }
}
