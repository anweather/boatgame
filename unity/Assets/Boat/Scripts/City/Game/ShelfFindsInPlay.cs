using System.Collections.Generic;
using UnityEngine;

// What lies about to be kept and nothing else (-our-shelf, HomeFinds): on each ordinary island that is raised one stone of its own look by its landing, which an empty hand takes as it takes a coconut, once for the whole crew; and in the sea between home and the near isle, a little beside the way, a straw hat, made by the machine that keeps the world as a crew first comes near, once in a world.
public sealed class ShelfFindsInPlay : MonoBehaviour
{
    public const float ShownTo = 45f, LooksEvery = 0.5f, Aim = 0.3f;

    sealed class Stone : IGathered
    {
        public Vector3 at;
        public int look;
        public GameObject drawn;

        public long Island { get; set; }
        public int Index => HomeFinds.StoneTaken + look - Haul.ResinFirst;
        public int Left => Flax.Left(Island, HomeFinds.StoneTaken + look);
    }

    readonly Dictionary<RaisedIsland, Stone> stones = new();
    readonly List<RaisedIsland> gone = new();
    float next;
    Vector2? hat;

    static long SeaKey => FoundThings.IslandKey(World.HomeCentre);

    void Update()
    {
        using var cost = Cost.Of("ShelfFindsInPlay.Update");
        if (LooseThings.OfHome is not { } home || Camera.main == null || !GameClock.Reached(next)) return;
        var (things, islands) = home;
        things.stonesLying ??= Looked;
        next = GameClock.Next(LooksEvery);
        var eye = Camera.main.transform.position;
        Stones(islands, eye);
        if (Shared.Keeper) Hat(things, islands.seed, eye);
    }

    void Stones(Islands islands, Vector3 eye)
    {
        gone.Clear();
        foreach (var b in stones.Keys)
            if (b.root == null || !Holds(islands, b)) gone.Add(b);
        foreach (var b in gone)
        {
            if (stones[b]?.drawn != null) Destroy(stones[b].drawn);
            stones.Remove(b);
        }
        foreach (var b in islands.Raised)
        {
            if (b.root == null || stones.ContainsKey(b)) continue;
            stones[b] = b.plan.villageRound <= 0f && b.plan.planted?.landing is { } landing ? StoneOf(islands.seed, b.plan, landing) : null;
        }
        foreach (var s in stones.Values)
        {
            if (s == null) continue;
            bool shown = (s.at - eye).sqrMagnitude < ShownTo * ShownTo && s.Left > 0;
            if (shown && s.drawn == null) Draw(s);
            if (s.drawn != null && s.drawn.activeSelf != shown) s.drawn.SetActive(shown);
        }
    }

    static bool Holds(Islands islands, RaisedIsland which)
    {
        foreach (var b in islands.Raised)
            if (b == which) return true;
        return false;
    }

    static Stone StoneOf(int seed, IslandPlan plan, Vector2 landing)
    {
        if (HomeFinds.StoneAt(seed, plan.centre + landing, plan.Height) is not { } at) return null;
        var world = World.Of(plan.centre);
        return new Stone { at = at, look = HomeFinds.StoneOf(seed, world), Island = FoundThings.IslandKey(world) };
    }

    void Draw(Stone s)
    {
        s.drawn = new GameObject("A stone of this shore");
        s.drawn.transform.SetPositionAndRotation(s.at, Quaternion.Euler(4f, s.at.x * 53f, 6f));
        var look = PartsDrawn.Draw(s.drawn.transform, "Stone", HomeFinds.ShoreStone(), BuildingKit.Of(KitLook.Stone));
        if (KitDrawn.Material(HomeFinds.LookOf(s.look)) is not { } paint) return;
        foreach (var r in look.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = paint;
    }

    (IGathered, Vector3)? Looked(Transform eye, float reach)
    {
        (IGathered, Vector3)? best = null;
        float least = Aim;
        foreach (var s in stones.Values)
        {
            if (s == null || s.drawn == null || !s.drawn.activeSelf || s.Left <= 0) continue;
            if (!LooseThings.Toward(eye, s.at + Vector3.left * 0.05f, s.at + Vector3.right * 0.05f, reach, out var point, out float off) || off >= least) continue;
            (least, best) = (off, (s, point));
        }
        return best;
    }

    void Hat(LooseThings things, int seed, Vector3 eye)
    {
        hat ??= HomeFinds.HatAt(seed, IslandPlan.Home(seed).DockHead, IslandPlan.NearIsleCentre);
        if (!Near(eye, hat.Value) || Flax.Left(SeaKey, HomeFinds.HatTaken) <= 0) return;
        var at = new Vector3(hat.Value.x, 0.2f, hat.Value.y);
        if (things.theSea.Here) at.y = things.theSea.HeightAt(at) + 0.1f;
        var x = things.TheHatAfloat(SeaKey, at, seed * 37f);
        Debug.Log($"WALL a hat floats at ({at.x:0}, {at.z:0}), thing {x.Id}");
    }

    static bool Near(Vector3 eye, Vector2 to)
    {
        if ((new Vector2(eye.x, eye.z) - to).magnitude < HomeFinds.HatWithin) return true;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && (new Vector2(c.Feet.x, c.Feet.z) - to).magnitude < HomeFinds.HatWithin) return true;
        return false;
    }
}
