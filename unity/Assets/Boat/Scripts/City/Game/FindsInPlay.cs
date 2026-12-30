using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The finds in play (Finds, -trails-to-views): how one looks is handed to the land (always, for a save may hold one), the far view is asked for the smoke of homes, and what one a hand has just taken tells is worked out on a low worker by the machine that keeps the world and written on the crew's chart, which every machine has (FindsKnown, PlacesTold).
public sealed class FindsInPlay : MonoBehaviour
{
    readonly List<Task<FindsKnown.Told>> asked = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void Fill()
    {
        if (TrailsToViews.On && !FarSights.On) FarSights.Shown = FarSightsShown.Smoke;
        IslandPlan.AsksWhoSmokes |= TrailsToViews.On;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (ThreeHours.On && TrailsToViews.On) KnownHere.Two.Found = Finds.AtHome;
        var go = new GameObject("Finds");
        DontDestroyOnLoad(go);
        go.AddComponent<FindsInPlay>();
    }

    static void Draws(Transform root, Find find) => KitDrawn.Draw(root, "Found", KitMesh.Of(FindPieces.Of(find)), false).localPosition = Vector3.down * FindPieces.Over;

    void Hand()
    {
        if (FindsLying.Here is not { draws: null } finds) return;
        finds.draws = Draws;
        finds.took = Took;
    }

    void Took(long island, Find find, Vector3 scene)
    {
        if (Finds.Of(find) is not { sort: FindSort.Know } || Islands.Instance == null) return;
        int seed = Islands.Instance.seed;
        var here = World.Wrap(World.Of(new Vector2(scene.x, scene.z)));
        var charted = PlacesTold.Chart?.charted() ?? (_ => false);
        var named = PlacesTold.Chart?.nameKnown;
        asked.Add(LowWork.Run(() => Told(seed, find, here, charted, named)));
    }

    static FindsKnown.Told Told(int seed, Find find, Vector2 here, System.Func<Vector2, bool> charted, System.Func<Vector2, bool> named)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        PlacedIsland own = null;
        foreach (var p in placed)
            if (own == null || World.Distance(p.centre, here) < World.Distance(own.centre, here)) own = p;
        if (own == null) return default;
        var near = placed.FindAll(p => p != own && World.Distance(p.centre, own.centre) < FindsKnown.ShoresTo);
        var whirls = new List<Whirlpool>();
        if (find == Find.WarningStick) Whirlpools.Near(seed, own.centre, FindsKnown.WhirlsTo, whirls);
        return FindsKnown.Of(find, own.centre, near.ConvertAll(p => p.centre), at => Lived(seed, near.Find(p => p.centre == at), sites), whirls.ConvertAll(w => World.Wrap(w.centre)), charted, at => named != null && named(at));
    }

    static bool Lived(int seed, PlacedIsland p, WorldSites sites)
    {
        if (sites.GrantOf(p) == SiteGrant.City) return true;
        if (!HomesLand.On) return false;
        var (shape, on) = IslandHomes.Settled(seed, p, sites);
        return LitHomes.Of(seed, p, sites, shape, on) != null;
    }

    void Update()
    {
        using var cost = Cost.Of("FindsInPlay.Update");
        Hand();
        for (int k = asked.Count - 1; k >= 0; k--)
        {
            if (!asked[k].IsCompleted) continue;
            var done = asked[k];
            asked.RemoveAt(k);
            if (done.IsFaulted) Debug.LogException(done.Exception);
            else if (done.Result.any) Write(done.Result);
        }
    }

    static void Write(FindsKnown.Told told)
    {
        if (told.name) PlacesTold.Named?.Invoke(told.at, PlacesTold.NameOf?.Invoke(told.at));
        else PlacesTold.Chart?.seen(told.at, told.what);
        Debug.Log($"FOUND it tells of {(told.name ? "this island's name" : told.what.ToString())} at {told.at}");
    }
}
