using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The crew's wall through the great storm and to the new home, in play (-our-shelf; ShelfStorm, ShelfKeeps, ShelfRules): from the second the storm takes it (Down) its wreck stands in its place and what was on it lies where the storm laid it, once, by the machine that keeps the world; home's people take two or three out of the wreck by the hour (TheySave) and lay them on their mat; when they have come to the new island and their things are stacked by the camp's fire, the mat and what lies on it is there; and once the new home has its own wall, built in steps, that is the crew's wall (Now) and what was brought is hung on it. Where nobody of a crew is by, what they would have done is done. The wall, the wreck and the mats are worked out by every machine from the storm and the deeds; only where a thing lies is told, as of every loose thing.
public sealed partial class OurShelfInPlay
{
    public const float SeenFrom = 70f, HangsUnseenAfter = 0.3f, OnTheMat = 1.6f, DownFor = 30f, SeenAtTheNew = 130f;

    sealed class Wreck
    {
        public StormOverHome of;
        public ShelfStorm storm;
        public ShelfKeeps.Mat mat;
        public KitMesh wreck, limb, woven;
        public Vector3 limbAt;
        public List<PlaceSolids.Box> solids;
    }

    Task<Wreck> breaking;
    Wreck broken;
    readonly List<Transform> ofTheWreck = new();
    Transform homeMat, campMat, newWall;
    int newStep;
    Task<(int step, KitMesh mesh, List<PlaceSolids.Box> solids)> building;
    ShelfAtHome.Place? newPlace;
    ShelfKeeps.Mat atTheCamp;

    static StormOverHome Storm => HomeStormInPlay.Instance != null ? HomeStormInPlay.Instance.Storm : null;

    static float Since => RuiningStorm.Since(Pace.Settings, GameClock.World);

    static bool Down => Storm is { } storm && Since >= ShelfStorm.BreaksAt(storm.ruin);

    static NewHomeInPlay NewHome => NewHomeInPlay.Instance;

    bool AtTheNew => newPlace != null && newStep == ShelfKeeps.Whole && NewHomeInPlay.AllHaveLeft;

    ShelfAtHome.Place? Now => laid == null ? null : AtTheNew ? newPlace : Down ? null : laid.at;

    (LiveVillage alive, float t) Living => AtTheNew ? NewHomePeople.Shown != null ? NewHomePeople.Shown.Here : default : VillagePeople.Home;

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    Wreck Breaks(StormOverHome of)
    {
        var storm = new ShelfStorm(of.plan, of.morning, laid.at);
        var (limb, foot, _) = storm.Limb();
        var mat = ShelfKeeps.AtHome(of.plan, p => of.morning.Walkable(p, 0.25f), Flat(laid.at.foot));
        return new Wreck { of = of, storm = storm, mat = mat, wreck = KitMesh.Of(storm.Wreck()), limb = KitMesh.Of(limb), limbAt = foot, solids = storm.Solids(), woven = KitMesh.Of(ShelfKeeps.Of(mat, of.plan.Ground)) };
    }

    void Moves()
    {
        var storm = Storm;
        if (broken != null && broken.of != storm) Forgets();
        if (storm != null && broken == null)
        {
            breaking ??= LowWork.OutOfSight(() => Breaks(storm));
            if (breaking.IsCompleted)
            {
                if (breaking.IsFaulted) Debug.LogException(breaking.Exception);
                else if (breaking.Result.of == storm) broken = breaking.Result;
                breaking = null;
            }
        }
        bool down = Down && broken != null;
        if (stands != null && stands.gameObject.activeSelf == down) stands.gameObject.SetActive(!down);
        if (down && ofTheWreck.Count == 0)
        {
            ofTheWreck.Add(Stood(ShelfStorm.Name, laid.at, broken.wreck, broken.solids));
            ofTheWreck.Add(Stood("A limb of the flame tree, broken down", new ShelfAtHome.Place(broken.limbAt, 0f), broken.limb, new List<PlaceSolids.Box>()));
            Debug.Log("WALL the great storm has the crew's wall down");
        }
        foreach (var t in ofTheWreck)
            if (t.gameObject.activeSelf != down) t.gameObject.SetActive(down);
        AtTheNewHome();
        ShelfKept.Now.wall = Now is { } at ? (at.foot, at.Turn) : null;
        Mats();
    }

    void Forgets()
    {
        foreach (var t in ofTheWreck) Destroy(t.gameObject);
        ofTheWreck.Clear();
        if (homeMat != null) Destroy(homeMat.gameObject);
        (homeMat, broken) = (null, null);
    }

    void AtTheNewHome()
    {
        var rising = NewHome != null && NewHome.Laid != null ? NewHome.Rising : null;
        if (rising == null)
        {
            if (newWall != null) Destroy(newWall.gameObject);
            (newWall, newStep, newPlace) = (null, 0, null);
            return;
        }
        int step = ShelfKeeps.StepOf(rising);
        if (building == null && step != newStep)
        {
            var home = NewHome.Laid.Plan;
            building = LowWork.OutOfSight(() =>
            {
                if (step == 0 || ShelfKeeps.OfTheNew(home) is not { } own) return (step, null, null);
                return (step, KitMesh.Of(ShelfAtHome.Of(home.village, own, step)), ShelfAtHome.Solids(ShelfKeeps.InTheWorld(own, EveningDoorPlace.Centre)));
            });
        }
        if (building is { IsCompleted: true })
        {
            if (newWall != null) Destroy(newWall.gameObject);
            newWall = null;
            if (building.IsFaulted) Debug.LogException(building.Exception);
            else
            {
                var (made, mesh, solids) = building.Result;
                newStep = made;
                newPlace = mesh != null && ShelfKeeps.OfTheNew(NewHome.Laid.Plan) is { } own ? ShelfKeeps.InTheWorld(own, EveningDoorPlace.Centre) : null;
                if (newPlace is { } at) newWall = Stood(ShelfAtHome.Name + " at the new home", at, mesh, solids);
                if (made == ShelfKeeps.Whole && newPlace is { } whole) Debug.Log($"WALL the new home has a wall for the crew at ({whole.foot.x:0.0}, {whole.foot.z:0.0})");
            }
            building = null;
        }
        bool raised = NewHome.Shown != null;
        if (newWall != null && newWall.gameObject.activeSelf != raised) newWall.gameObject.SetActive(raised);
        atTheCamp ??= ShelfKeeps.AtTheCamp(NewHome.Laid.Plan, EveningDoorPlace.Centre);
    }

    void Mats()
    {
        bool home = broken != null && Down && !NewHomeInPlay.AllHaveLeft && LiesOn(broken.mat);
        if (home && homeMat == null) homeMat = Stood("The mat with the crew's things", new ShelfAtHome.Place(broken.mat.at, broken.mat.turn), broken.woven, new List<PlaceSolids.Box>());
        if (homeMat != null && homeMat.gameObject.activeSelf != home) homeMat.gameObject.SetActive(home);
        bool camp = atTheCamp != null && NewHome != null && NewHome.Shown != null && LiesOn(atTheCamp);
        if (camp && campMat == null) campMat = Stood("The mat with the crew's things, at the camp", new ShelfAtHome.Place(atTheCamp.at, atTheCamp.turn), KitMesh.Of(ShelfKeeps.Of(atTheCamp, p => NewHome.Laid.Plan.village.Ground(p - EveningDoorPlace.Centre))), new List<PlaceSolids.Box>());
        if (campMat != null && campMat.gameObject.activeSelf != camp) campMat.gameObject.SetActive(camp);
    }

    bool LiesOn(ShelfKeeps.Mat mat)
    {
        foreach (var x in things.All)
            if (x != null && x.State == LooseState.Stood && x.Slot == WallRests.Saved && (LooseThings.RestsAt(x).at - mat.at).sqrMagnitude < OnTheMat * OnTheMat) return true;
        return false;
    }

    bool Seen(Vector2 at, float from)
    {
        foreach (var c in crew)
            if ((c - at).magnitude < from) return true;
        return false;
    }

    void TheStormTakes()
    {
        if (broken == null || !Down) return;
        var falls = new List<(int id, LooseKind kind)>();
        foreach (var x in things.All)
            if (x != null && x.Slot == WallRests.Slot && x.OnTheWall is { } on && (on.at - laid.at.foot).magnitude < LooseThings.WallHolds) falls.Add((x.Id, x.Kind));
        if (falls.Count == 0) return;
        falls.Sort((a, b) => a.id.CompareTo(b.id));
        rules.book.held.Clear();
        rules.book.errands.Clear();
        foreach (var f in broken.storm.Falls(falls))
        {
            if (things.Find(f.id) is not { } x) continue;
            x.Pinned = false;
            things.Stand(x, WallRests.Lies, f.at, f.turn);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "WALL the storm laid thing {0} ({1}) at ({2:0.0}, {3:0.0}): {4}", x.Id, x.Kind, f.at.x, f.at.z, f.fell));
        }
        there.Clear();
    }

    void TheySave(LiveVillage alive, float t)
    {
        if (Now is { } wall)
        {
            if (rules.HangsAgain(alive, wall, t, saved, there, id => broughtBy.TryGetValue(id, out int who) ? who : -1)) Goes("goes to hang up what they brought", alive);
            return;
        }
        if (!Down || broken == null || Since < broken.of.Down + DownFor || NewHome != null && NewHome.Rising != null) return;
        if (rules.Saves(alive, t, lies, saved, broken.mat.spots, Flat(laid.at.foot))) Goes("goes to take a thing of the crew's out of the wreck", alive);
    }

    void TheyMove()
    {
        if (NewHome == null || NewHome.Rising is not { } rising || atTheCamp == null) return;
        if (!AtTheNew)
        {
            if (rising.Stacked(SavedThing.Food)) ToTheCamp();
            return;
        }
        if (Now is not { } wall || saved.Count == 0 || Seen(Flat(wall.foot), SeenAtTheNew) || ShelfKeeps.WornFor(rising) < HangsUnseenAfter) return;
        foreach (var x in saved)
        {
            if (rules.book.HeldOf(x.id) != null || ShelfRules.AgainAt(NewHomeLaid.Seed, x, there) is not { } rest) continue;
            things.Stand(things.Find(x.id), WallRests.Slot, wall.World(rest.at), wall.Turn * rest.turn);
            there.Add(new ShelfRules.Thing { id = x.id, kind = x.kind, rest = rest, from = x.from });
        }
    }

    void ToTheCamp()
    {
        int many = ShelfRules.SavesOf(laid.plan.site.seed);
        if (rules.book.brought < many && !Seen(Flat(laid.at.foot), SeenFrom))
        {
            var left = new List<ShelfRules.Thing>(lies);
            foreach (var x in things.All)
                if (x != null && x.Slot == WallRests.Slot && x.OnTheWall is { } on && (on.at - laid.at.foot).magnitude < LooseThings.WallHolds) left.Add(ThingOf(x, new ShelfRest(x.Kind, on.at, on.turn)));
            foreach (var x in ShelfRules.Left(left, Flat(laid.at.foot), many - rules.book.brought))
            {
                saved.Add(x);
                rules.book.brought++;
            }
            rules.book.brought = many;
        }
        foreach (var x in saved)
        {
            if (rules.book.HeldOf(x.id) != null || (x.rest.at - atTheCamp.at).magnitude < OnTheMat || Seen(Flat(x.rest.at), SeenFrom * 0.5f) || things.Find(x.id) is not { } thing) continue;
            foreach (var spot in atTheCamp.spots)
            {
                var (at, turn) = ShelfRules.KeptBy(spot, x.kind);
                if (things.All.Exists(o => o != null && o != thing && (o.transform.position - spot.at).magnitude < ShelfKeeps.Apart * 0.6f)) continue;
                things.Stand(thing, WallRests.Saved, at, turn);
                Debug.Log($"WALL {x.kind} {x.id} came with home's people to their camp");
                break;
            }
        }
    }

    public const float BesideThem = 0.62f;

    readonly Queue<(int who, Vector2 from)> cameHome = new();
    readonly Dictionary<int, int> broughtBy = new();

    void TheyBring()
    {
        if (cameHome.Count == 0 || Down || Living is not { alive: { } alive, t: var t }) return;
        var (who, from) = cameHome.Peek();
        if (alive.life.people[who].StayAt(t) is not { Walks: false } s || s.post.abed) return;
        cameHome.Dequeue();
        var foot = HomeVillageAlive.Foot(s.post);
        var beside = foot + new Vector2(s.post.heading.y, -s.post.heading.x).normalized * BesideThem;
        var far = ShelfFindsInPlay.Of(seed, from);
        var x = things.MakeNew(far == FarFind.None ? LooseKind.ShoreStone : HomeFinds.KindOf(far), new Vector3(beside.x, s.post.at.y, beside.y), Quaternion.identity);
        if (far == FarFind.None) LooseThings.LooksLike(x, HomeFinds.MarkOf(HomeFinds.StoneOf(seed, from)));
        x.From = rules.book.Took(from, "shore", (int)TalkSettings.Default.Day(GameClock.World, World.HomeCentre), TakenUpAt.OneOfHome).Text;
        things.Stand(x, WallRests.Saved, new Vector3(beside.x, s.post.at.y + WallRests.SizeOf(x.Kind).y * 0.5f + 0.01f, beside.y), Quaternion.Euler(0f, 50f, 0f));
        broughtBy[x.Id] = who;
        Debug.Log($"WALL {alive.life.people[who].name} is back from a voyage with {x.Kind} {x.Id}");
    }
}
