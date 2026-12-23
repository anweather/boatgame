using System.Collections.Generic;
using UnityEngine;

// What the singers brought, drawn where it stands in the home village (behind -song-in-pieces; GuestThings, HomeGuests): each thing made again when somebody comes, when the day turns and when the eggs have been gathered; the hens moved by the clock, each its own, the same on every machine; and in fog the bell rung every few seconds by whoever stands at it.
public sealed class GuestThingsShown
{
    public const float HensTo = 70f, BellLoud = 0.75f, BellPitch = 0.78f, BellNear = 12f, BellFar = 900f, PecksDown = 55f;

    readonly Transform root;
    readonly List<Transform> things = new(), hens = new();
    GuestPlace henPlace, bellPlace;
    LivePerson founder;
    string made;
    long rung;

    public GuestThingsShown(Transform under)
    {
        root = new GameObject("What the guests brought").transform;
        root.SetParent(under, false);
    }

    static float GroundAt(HomeVillagePlan plan, Vector2 at) => plan.Ground(at);

    public void Step(SingersAlive alive, SongTold told, int day, DaySky sky, float t, float hour, double world, Vector3 eye)
    {
        var plan = alive.home.plan;
        var came = SingersAlive.InOrder(told.story);
        int Days(int k) => Mathf.Max(0, day - told.story.HomeOn[came[k]]);
        string now = $"{day} {hour < GuestThings.EggsGone} {string.Join(" ", came)} {alive.Places.Count}";
        if (now != made && alive.Places.Count == came.Count)
        {
            made = now;
            Clear();
            for (int k = 0; k < came.Count; k++)
            {
                var g = alive.Places[k];
                things.Add(Drawn(Singers.Of(g.kind).thing, GuestThings.Of(g.brings, Days(k), hour), new Vector3(g.thing.x, GroundAt(plan, g.thing), g.thing.y), g.thingTurn));
                if (g.brings == SingersThing.Bell) (bellPlace, founder) = (g, alive.life.people[alive.IndexOf(came[k])]);
                if (g.brings != SingersThing.Hens) continue;
                henPlace = g;
                for (int h = 0; h < GuestThings.Hens; h++) hens.Add(Drawn("A hen", GuestThings.Hen(h), Vector3.zero, 0f));
            }
        }
        if (henPlace != null) Hens(plan, t, hour, eye);
        if (bellPlace == null || !GuestThings.FogRings(bellPlace, founder, sky, t, hour)) return;
        long ring = (long)(world / GuestThings.FogRingsEvery);
        if (ring == rung) return;
        rung = ring;
        Sounds.Once("Bell: rung", new Vector3(bellPlace.thing.x, GroundAt(plan, bellPlace.thing) + GuestThings.BellHigh, bellPlace.thing.y), BellLoud, BellPitch, BellNear, BellFar);
    }

    Transform Drawn(string name, KitRecipe recipe, Vector3 at, float turn)
    {
        var mesh = new KitMesh();
        mesh.Add(recipe, Vector3.zero, Quaternion.identity);
        var drawn = KitDrawn.Draw(root, name, mesh, false);
        drawn.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
        return drawn;
    }

    void Hens(HomeVillagePlan plan, float t, float hour, Vector3 eye)
    {
        bool near = (new Vector2(eye.x, eye.z) - henPlace.thing).magnitude < HensTo;
        for (int h = 0; h < hens.Count; h++)
        {
            if (hens[h].gameObject.activeSelf != near) hens[h].gameObject.SetActive(near);
            if (!near) continue;
            var (off, turn, pecks) = GuestThings.HenAt(h, t, hour);
            var at = henPlace.thing + off;
            hens[h].SetPositionAndRotation(new Vector3(at.x, GroundAt(plan, at), at.y), Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(PecksDown * pecks, 0f, 0f));
        }
    }

    void Clear()
    {
        foreach (var x in things) Let(x);
        foreach (var x in hens) Let(x);
        things.Clear();
        hens.Clear();
        (henPlace, bellPlace, founder) = (null, null, null);
    }

    static void Let(Transform x)
    {
        foreach (var f in x.GetComponentsInChildren<MeshFilter>(true))
            if (f.sharedMesh != null) Object.Destroy(f.sharedMesh);
        Object.Destroy(x.gameObject);
    }

    public void Dispose()
    {
        Clear();
        if (root != null) Object.Destroy(root.gameObject);
    }
}
