using System.Collections.Generic;
using UnityEngine;

// The made starting cay's things raised and drawn (CayPlan, -cay-made): the wreck and her rag seen as far as the cay is, the camp, the shores and the strewn things near; the rag swings on its yard in the wind, the crab runs from whoever comes near it, and the terns rise from their nests and settle again (CayTerns).
public sealed partial class CayStep : RaisingStep
{
    public sealed partial class Made
    {
        public Transform part, swings, runs;
        public Transform[] birds;
        public float ranAt = -1f;
    }

    public const float AliveWithin = 160f, CrabSees = 1.7f, CrabRuns = 2.2f, TernsSeenTo = 320f;
    readonly List<RaisedIsland> cays = new();
    readonly List<Vector3> people = new();

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.wreck == null || island.root == null) return;
        g.part = KitDrawn.Root(island.root.transform, "The cay's things");
        SeatsLaid.Lay(g, g.seats, g.part.localToWorldMatrix);
        Transform Put(string name, KitMesh mesh, bool far, Transform under = null)
        {
            var root = KitDrawn.Draw(under != null ? under : g.part, name, mesh, false);
            foreach (var r in root.GetComponentsInChildren<Renderer>())
            {
                island.near.Add(r);
                if (far) island.far.Add(r);
            }
            return root;
        }
        Put("The wreck", g.wreck, true);
        g.swings = KitDrawn.Root(g.part, "The rag on its yard");
        g.swings.localPosition = g.ragAt;
        Put("The rag", g.rag, true, g.swings).localPosition = -g.ragAt;
        Put("Somebody's camp", g.camp, false);
        if (g.lampsStick != null) Put("The lamp's stick", g.lampsStick, false);
        Put("The shores", g.shore, false);
        Put("What the sea strewed", g.strewn, false);
        g.runs = Put("The crab", g.crab, false);
        g.runs.SetLocalPositionAndRotation(g.crabAt, Quaternion.Euler(0f, island.plan.cay.Bearing(150f), 0f));
        g.birds = new Transform[g.terns.Length];
        for (int k = 0; k < g.birds.Length; k++)
        {
            g.birds[k] = Put("Tern", g.tern, false);
            g.birds[k].SetLocalPositionAndRotation(g.terns[k].at, Quaternion.Euler(0f, g.terns[k].turn, 0f));
        }
        cays.Add(island);
    }

    public override void Collide(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.part == null) return;
        foreach (var s in g.solids)
        {
            var go = new GameObject(s.what) { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            go.transform.SetParent(g.part, false);
            go.transform.SetLocalPositionAndRotation(s.at, s.turn);
            go.AddComponent<BoxCollider>().size = s.size;
        }
    }

    public override void EveryFrame(Islands islands)
    {
        if (cays.Count == 0) return;
        people.Clear();
        if (LandCrew.Mine != null) people.Add(LandCrew.Mine.transform.position);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c)) people.Add(c.Feet);
        foreach (var island in cays)
            if (island.shown && island.root != null) Alive(island);
    }

    void Alive(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var root = island.root.transform.position;
        float nearest = float.MaxValue;
        for (int k = 0; k < people.Count; k++)
        {
            people[k] -= root;
            nearest = Mathf.Min(nearest, new Vector2(people[k].x, people[k].z).magnitude);
        }
        double now = GameClock.World;
        float swing = 7f * Mathf.Sin((float)(now % 1000.0) * 1.7f) + 3f * Mathf.Sin((float)(now % 1000.0) * 4.3f);
        g.swings.localRotation = Quaternion.AngleAxis(swing, g.ragAlong);
        Terns(g, root);
        if (nearest > AliveWithin) return;
        CayTerns.Step(g.terns, people, GameClock.Step);
        for (int k = 0; k < g.birds.Length; k++)
        {
            var (at, facing) = CayTerns.Where(g.terns[k], now);
            g.birds[k].SetLocalPositionAndRotation(at, facing);
        }
        Scuttle(island, g);
    }

    static void Terns(Made g, Vector3 root)
    {
        var eye = Camera.main;
        if (eye == null || g.birds.Length == 0) return;
        bool seen = StandIns.Seen((eye.transform.position - root).magnitude, Settings.LowDetail) < TernsSeenTo;
        if (g.birds[0].gameObject.activeSelf == seen) return;
        foreach (var bird in g.birds) bird.gameObject.SetActive(seen);
    }

    void Scuttle(RaisedIsland island, Made g)
    {
        if (g.ranAt < 0f)
        {
            foreach (var p in people)
                if (new Vector2(p.x - g.crabAt.x, p.z - g.crabAt.z).magnitude < CrabSees && !Asleep) g.ranAt = GameClock.Time;
            return;
        }
        float t = Mathf.Clamp01((GameClock.Time - g.ranAt) / CrabRuns);
        var (at, turn) = CayTerns.CrabRun(island.plan.cay, g.crabAt, t, l => BeachPlants.GroundAt(island.heights, island.n, island.step, island.plan.half, l));
        g.runs.SetLocalPositionAndRotation(at, turn);
        if (t >= 1f && g.runs.gameObject.activeSelf) g.runs.gameObject.SetActive(false);
    }

    static bool Asleep => LandCrew.Mine != null && LandCrew.Mine.Lies;

    public override void Drop(RaisedIsland island)
    {
        cays.Remove(island);
        var g = island.Of<Made>();
        if (g.part != null)
            foreach (var f in g.part.GetComponentsInChildren<MeshFilter>(true)) RaisedIsland.Destroy(f.sharedMesh);
        g.part = null;
        SeatsLaid.Take(g);
    }
}
