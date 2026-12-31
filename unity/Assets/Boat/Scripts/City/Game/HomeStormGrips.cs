using System.Collections.Generic;
using UnityEngine;

// Where a crew ashore can lend a hand before a storm (-village-weather): at each canoe being hauled, the rope between its bow and whoever pulls, and its two sides at the stern beside whoever pushes; which one a closed hand takes, and when it has slipped it (the boat goes on at its people's pace whether anybody helps or not, so every machine sees the same haul). Plain.
public static class HomeStormGrips
{
    public const float RopeHigh = 1.05f, SideHigh = 0.75f, SideOut = 0.55f, Reach = 1.5f, Round = 0.4f, Slips = 2.1f, Held = 4f;

    public struct Grip
    {
        public int boat, who;
        public bool rope;
        public Vector3 at;

        public int Key => boat * 4 + (rope ? 0 : 1);
    }

    public static List<Grip> Of(HomeVillagePlan plan, HomeStorm state)
    {
        var all = new List<Grip>();
        Of(plan, state, all);
        return all;
    }

    public static void Of(HomeVillagePlan plan, HomeStorm state, List<Grip> all)
    {
        all.Clear();
        if (!state.Any || state.Blows) return;
        var boats = HomeStormBoats.Of(plan);
        for (int k = 0; k < boats.Ways.Count; k++)
        {
            var now = boats.At(state, k);
            if (!now.moves || now.roll > 0f) continue;
            float lng = boats.Ways[k].lng, a = now.turn * Mathf.Deg2Rad;
            Vector2 bow = new(Mathf.Sin(a), Mathf.Cos(a)), side = new(bow.y, -bow.x), lead = boats.Lead(k, now);
            var ahead = Vector2.Dot(bow, lead - now.at) < 0f ? -bow : bow;
            var tip = now.at + ahead * (lng * 0.5f);
            all.Add(At(plan, k, Who(k, true, now.back), true, Vector2.Lerp(tip, lead, 0.45f), RopeHigh));
            for (float s = -1f; s < 2f; s += 2f) all.Add(At(plan, k, Who(k, false, now.back), false, now.at - ahead * (lng * 0.36f) + side * (s * SideOut), SideHigh));
        }
    }

    static Grip At(HomeVillagePlan plan, int boat, int who, bool rope, Vector2 local, float high)
    {
        var p = plan.site.At(local.x, local.y);
        return new Grip { boat = boat, who = who, rope = rope, at = new Vector3(p.x, Mathf.Max(-0.4f, HomeVillageAlive.Ground(plan, p)) + high, p.y) };
    }

    static int Who(int boat, bool leads, bool back)
    {
        for (int k = 0; k < HomeStormDeeds.All.Count; k++)
            if (HomeStormDeeds.All[k] is var d && d.boat == boat && d.leads == leads && d.after == back) return d.who;
        return -1;
    }

    public static Grip? Taken(IReadOnlyList<Grip> all, Vector3 eye, Vector3 looks, float arms)
    {
        Grip? best = null;
        float least = float.MaxValue;
        foreach (var g in all)
        {
            var to = g.at - eye;
            float along = Vector3.Dot(to, looks), off = (to - looks * along).magnitude;
            if (along <= 0f || to.magnitude > arms + Reach || off > Round + 0.12f * along || off + 0.2f * along >= least) continue;
            (best, least) = (g, off + 0.2f * along);
        }
        return best;
    }
}
