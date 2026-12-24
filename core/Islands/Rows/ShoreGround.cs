// A real island's ground from its shoreline (brief 339), for the game's chart to draw: high as it is far from the shore, up to forty metres, and as deep outside; nothing on it.
using System.Collections.Generic;
using UnityEngine;

public sealed class ShoreGround : IMadeGround
{
    const float Rise = 0.06f, Most = 40f;

    readonly Vector2[] shore;

    public ShoreGround(Vector2[] shore) => this.shore = shore;

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        coral = rock = 0f;
        bool inside = false;
        float least = float.MaxValue;
        for (int k = 0, b = shore.Length - 1; k < shore.Length; b = k++)
        {
            Vector2 p = shore[k], q = shore[b], way = q - p, off = local - p;
            if ((p.y > local.y) != (q.y > local.y) && local.x < (q.x - p.x) * (local.y - p.y) / (q.y - p.y) + p.x) inside = !inside;
            least = Mathf.Min(least, (off - way * Mathf.Clamp01(Vector2.Dot(off, way) / Mathf.Max(way.sqrMagnitude, 1e-6f))).sqrMagnitude);
        }
        ashore = Mathf.Sqrt(least) * (inside ? 1f : -1f);
        return Mathf.Clamp(ashore * Rise, -Most, Most);
    }

    public MadeLook UnderAt(Vector2 local, out float sand)
    {
        sand = 0f;
        return MadeLook.Low;
    }

    public Vector3 WayAt(Vector2 local) => Vector3.zero;

    public Color Look(MadeLook look) => Color.white;

    public Color Look(MadeLook look, Vector2 local) => Color.white;

    public Color LookAt(Vector2 local) => Color.white;

    public MadeLook GroundAt(Vector2 local) => MadeLook.Low;

    public Color Stone(IslandRocks.Kind kind) => Color.white;

    public float Peak => Most;

    public IReadOnlyList<WornPath> WornPaths(int seed) => System.Array.Empty<WornPath>();
}
