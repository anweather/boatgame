using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// An island being raised, the half made off the main thread from its plan alone: its grid of heights, vertices and colours, its layers, fine ground, palm shade and what stands on it, and each step's own made state (RaisingStep.Make); the half that holds what Unity raises is RaisedIsland.cs.
public sealed partial class RaisedIsland
{
    public readonly IslandPlan plan;
    public readonly int worldSeed;

    public int n;
    public float step;
    public float[] heights;
    public Vector3[] verts, normals;
    public Color[] colors;
    public Color32[] colorBytes;
    public Vector4[] looks, overs;
    public GroundLayers.Map layers;
    public FineGround fine;
    public PalmPlan.ShadeMap shade;
    public readonly List<Vector2> standing = new();

    public Task making, baking;
    public bool FaultSaid { get; set; }
    public double makingFrom, makingTo, raisingFrom;
    public readonly List<(string step, double seconds)> madeSteps = new();
    public int raisedSteps;

    readonly Dictionary<System.Type, object> state = new();
    LandKept kept;

    public LandKept Kept
    {
        get { lock (state) return kept ??= LandKept.Of(plan, worldSeed); }
    }

    public RaisedIsland(IslandPlan plan, int worldSeed)
    {
        this.plan = plan;
        this.worldSeed = worldSeed;
    }

    public T Of<T>() where T : class, new()
    {
        lock (state)
        {
            if (!state.TryGetValue(typeof(T), out var o)) state[typeof(T)] = o = new T();
            return (T)o;
        }
    }

    public Vector3 Centre => new(plan.centre.x, 0f, plan.centre.y);
}
