using System.Collections.Generic;
using UnityEngine;

// A worn gorge's water and bridge in Unity (#203): the falls, the running water, the spray, and what people made there, each one mesh made once and moved by its shader; the rope bridge stepped on the world's clock from where everybody's feet are (RopeBridge, BridgeCrew), a few planks solid round one's own feet; and what the player asks of a gorge near by: its fresh water, and to be carried by the bridge one stands on.
public sealed partial class GorgeRaisingStep
{
    public sealed partial class Made
    {
        internal Mesh sheet, stream, mist, made;
        internal readonly BridgeCrew crew = new();
        internal BoxCollider[] planks;
        internal Vector3 deckWas;
        internal bool onDeck;
        internal float alongWas, sideWas;
    }

    public const float DrawnWithin = 2400f, StepsWithin = 260f, ThingsWithin = 420f;
    const int PlanksSolid = 9;

    static readonly int FootId = Shader.PropertyToID("_FallsFoot"), FromId = Shader.PropertyToID("_BridgeFrom"), WayId = Shader.PropertyToID("_BridgeWay"), GiveId = Shader.PropertyToID("_BridgeGive"), SwingId = Shader.PropertyToID("_BridgeSwing"), CaveId = Shader.PropertyToID("_CaveAt");

    static RaisedIsland near;
    readonly ISea theSea = SeaInScene.Handed;

    Material falls, water, mist, things;

    public override void Begin(Islands islands)
    {
        if (!GorgeSwitch.On || falls != null) return;
        falls = Look(islands.gorgeFalls, "Boat/Gorge Falls");
        water = Look(islands.gorgeWater, "Boat/Gorge Water");
        mist = Look(islands.fallsMist, "Boat/Falls Mist");
        things = Look(islands.gorgeThings, "Boat/Gorge Things");
    }

    static Material Look(Material given, string shader)
    {
        if (given != null) return new Material(given) { hideFlags = HideFlags.DontSave };
        var found = Shader.Find(shader);
        return found != null ? new Material(found) { hideFlags = HideFlags.DontSave } : null;
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.rock == null) return;
        g.sheet = g.water.sheet.ToMesh("Gorge falls");
        g.stream = g.water.stream.ToMesh("Gorge water");
        g.mist = g.water.mist.ToMesh("Gorge spray");
        g.made = g.things.shape.ToMesh("Gorge things");
        var rock = g.rock;
        DarkPlaces.Give(g, () => GorgeDark.Laid(rock), p => island.root != null ? p - island.root.transform.position : p);
    }

    public override void Collide(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.rock == null) return;
        var on = new GameObject("Rope bridge, solid") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        on.transform.SetParent(island.root.transform, false);
        g.planks = new BoxCollider[PlanksSolid];
        for (int k = 0; k < g.planks.Length; k++)
        {
            var plank = new GameObject("Plank") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            plank.transform.SetParent(on.transform, false);
            g.planks[k] = plank.AddComponent<BoxCollider>();
            g.planks[k].size = new Vector3(2f * RopeBridge.RailWide, 0.12f, RopeBridge.PlankEvery + 0.02f);
            g.planks[k].center = Vector3.down * 0.04f;
            g.planks[k].enabled = false;
        }
    }

    public override void EveryFrame(Islands islands)
    {
        if (!GorgeSwitch.On) return;
        using var cost = Cost.Of("GorgeRaisingStep.EveryFrame");
        near = null;
        if (Crews.Here is not { } me) return;
        foreach (var island in islands.Raised)
        {
            var g = island.Of<Made>();
            if (g.made == null || island.root == null) continue;
            var from = me.transform.position - island.root.transform.position;
            if ((from - g.things.bridge.a).magnitude > StepsWithin) continue;
            near = island;
            Hang(island, g, from);
            return;
        }
    }

    void Hang(RaisedIsland island, Made g, Vector3 feet)
    {
        var bridge = g.things.bridge;
        float dt = GameClock.StepAtMost(0.05f);
        g.crew.Begin();
        g.crew.Take(bridge, -1, feet, dt);
        foreach (var mate in Crews.Shared)
            if (Crews.Alive(mate) && mate.IsSpawned && !mate.IsOwner) g.crew.Take(bridge, mate.Who, mate.Feet - island.root.transform.position, dt);
        g.crew.End();
        bridge.Until(GameClock.Now, g.crew.loads, theSea.Here ? theSea.Weather.WindSpeed : 0f);
        if (g.planks == null) return;
        bool over = bridge.Over(feet, out float along, out _);
        int first = bridge.PlankAt(along) - PlanksSolid / 2;
        for (int k = 0; k < g.planks.Length; k++)
        {
            int plank = first + k;
            float at = (plank + 0.5f) * RopeBridge.PlankEvery;
            bool holds = over && plank >= 0 && plank < bridge.planks && bridge.Holds(at, 0f);
            g.planks[k].enabled = holds;
            if (!holds) continue;
            Vector3 middle = bridge.Place(at, 0f, 0f), ahead = bridge.Place(at + 0.1f, 0f, 0f) - middle, up = bridge.Place(at, 0f, 0.1f) - middle;
            g.planks[k].transform.localPosition = middle;
            g.planks[k].transform.localRotation = Quaternion.LookRotation(ahead, up);
        }
    }

    public static Vector3 Carried(Vector3 at)
    {
        if (near == null || near.root == null) return at;
        var g = near.Of<Made>();
        var root = near.root.transform.position;
        var bridge = g.things.bridge;
        bool was = g.onDeck;
        g.onDeck = bridge.Over(at - root, out float along, out float side) && bridge.Holds(along, side) && at.y - root.y - bridge.Place(along, side, 0f).y < BridgeCrew.On;
        if (!g.onDeck) return at;
        if (was)
        {
            var moved = bridge.Place(g.alongWas, g.sideWas, 0f) - g.deckWas;
            if (moved.magnitude < 0.3f) at += new Vector3(moved.x, 0f, moved.z);
            bridge.Over(at - root, out along, out side);
        }
        float kept = bridge.KeptBetweenTheRopes(side);
        at += new Vector3(bridge.across.x, 0f, bridge.across.y) * (kept - side);
        (g.alongWas, g.sideWas, g.deckWas) = (along, kept, bridge.Place(along, kept, 0f));
        return at;
    }

    public static bool Water(Vector3 at, out float level, out Vector3 flow)
    {
        level = -1000f;
        flow = Vector3.zero;
        if (near == null || near.root == null) return false;
        var root = near.root.transform.position;
        if (!GorgeWading.At(near.Of<Made>().rock, at - root, out level, out flow)) return false;
        level += root.y;
        return true;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (g.sheet == null || falls == null || !island.shown || island.root == null) return;
        float away = (eye.transform.position - island.root.transform.position - g.water.foot).magnitude;
        if (away > DrawnWithin) return;
        var m = island.root.transform.localToWorldMatrix;
        var root = island.root.transform.position;
        var foot = root + g.water.foot;
        water.SetVector(FootId, new Vector4(foot.x, foot.z, FallsShape.WhiteWater, foot.y));
        Graphics.DrawMesh(g.stream, m, water, 0, eye, 0, null, false, true);
        Graphics.DrawMesh(g.sheet, m, falls, 0, eye, 0, null, false, false);
        if (mist != null) Graphics.DrawMesh(g.mist, m, mist, 0, eye, 0, null, false, false);
        if (away > ThingsWithin) return;
        var b = g.things.bridge;
        var pose = b.Pose;
        things.SetVector(FromId, new Vector4(b.a.x + root.x, b.a.y + root.y, b.a.z + root.z, b.b.y + root.y));
        things.SetVector(WayId, new Vector4(b.way.x, RopeBridge.Sag, b.way.y, b.length));
        things.SetVector(GiveId, new Vector4(pose.give1, pose.give2, pose.give3, 0f));
        things.SetVector(SwingId, new Vector4(pose.swing1, pose.swing2, pose.twist, 0f));
        var cave = root + g.things.slab;
        things.SetVector(CaveId, new Vector4(cave.x, cave.y, cave.z, GorgeLine.CaveDeep - 2f));
        Graphics.DrawMesh(g.made, m, things, 0, eye, 0, null, true, true);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (near == island) near = null;
        GorgeHeard.Forget(KeyOf(island));
        DarkPlaces.Take(g);
        foreach (var mesh in new[] { g.sheet, g.stream, g.mist, g.made }) RaisedIsland.Destroy(mesh);
        g.sheet = g.stream = g.mist = g.made = null;
        g.planks = null;
    }
}

public partial class Islands
{
    public Material gorgeFalls, gorgeWater, gorgeThings;
}
