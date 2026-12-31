using System.Collections.Generic;
using UnityEngine;

// What was given back on the near isle, drawn by the doors of those it was for (-three-hours; NearKept): looked at now and then, and a board is drawn anew only when one more has been given.
public sealed class NearKeptShown : MonoBehaviour
{
    public const float LooksEvery = 1f;

    static readonly long Isle = FoundThings.IslandKey(IslandPlan.NearIsleCentre);

    readonly Dictionary<Find, (int many, Transform drawn)> shown = new();
    HomeVillagePlan plan;
    IReadOnlyList<NearSolids.Box> solids;
    float next;

    public static void Begin(Transform under, HomeVillagePlan plan, IReadOnlyList<NearSolids.Box> solids)
    {
        if (!ThreeHours.On || !TrailsToViews.On) return;
        var go = new GameObject("Given back on the near isle");
        go.transform.SetParent(under, false);
        var kept = go.AddComponent<NearKeptShown>();
        (kept.plan, kept.solids) = (plan, solids);
    }

    void Update()
    {
        using var cost = Cost.Of("NearKeptShown.Update");
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(LooksEvery);
        foreach (var find in NearKept.Given)
        {
            int many = Mathf.Min(Flax.Counted(Isle, FoundThings.Given(find)).times, NearKept.Most);
            shown.TryGetValue(find, out var had);
            if (many == had.many) continue;
            if (had.drawn != null) Destroy(had.drawn.gameObject);
            shown[find] = (many, many > 0 && NearKept.Beside(plan, solids, find) is { } place ? Draws(find, many, place) : null);
        }
    }

    Transform Draws(Find find, int many, (Vector3 at, float turn) place)
    {
        var drawn = KitDrawn.Draw(transform, "Given back: " + find, KitMesh.Of(NearKept.Of(find, many)), false);
        drawn.localPosition = place.at;
        drawn.localRotation = Quaternion.Euler(0f, place.turn, 0f);
        return drawn;
    }
}
