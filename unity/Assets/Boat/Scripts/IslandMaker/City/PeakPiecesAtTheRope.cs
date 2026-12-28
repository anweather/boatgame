using UnityEngine;

// What stands where one holds the rope at the edge (Assets/Boat/Scripts/IslandMaker/City/Villages/PeakHanging.cs has its places): the beam with its bindings, its post and its hook, the short gutter that swings, the mast that holds the spout, and the nets hung on one line below.
public sealed partial class PeakPieces
{
    void Strung(Vector3 a, Vector3 b, float drop)
    {
        PeakParts.Line(g, a, b, 0.12f, 0.03f);
        PeakParts.Line(g, a - Vector3.up * drop, b - Vector3.up * drop, 0.2f, 0.024f);
        foreach (var p in new[] { a, b }) PeakParts.Pole(g, p - Vector3.up * (drop + 0.2f), p + Vector3.up * 0.15f, 0.045f);
        if (a.x > 95f) PeakParts.Line(g, a, new Vector3(95.6f, 22.9f, 65f), 0.02f, 0.03f);
        if (b.x < 70f) PeakParts.Line(g, b, new Vector3(63.4f, 33.5f, 71.6f), 0.3f, 0.03f);
    }

    void Beam()
    {
        Vector3 edge = PeakHanging.RopeEdge, post = PeakHanging.RopePost, hook = PeakHanging.RopeHook, swings = PeakHanging.RopeSwings, head = PeakHanging.RopeHead, spout = PeakHanging.RopeSpout;
        const float Top = PeakHanging.RopeBeamTop, Tip = PeakHanging.RopeBeamEnds;
        foreach (float s in new[] { -0.095f, 0.095f }) PeakParts.Beam(r, new Vector3(edge.x + s, Top - 0.1f, edge.z + 0.32f), new Vector3(edge.x + s * 1.06f, Top - 0.1f, Tip + (s > 0f ? 0.12f : 0f)), 0.18f, 0.2f, s > 0f ? PeakParts.Pale : PeakParts.Timber);
        void Bound(float z, float down)
        {
            for (int k = 0; k < 4; k++)
            {
                float at = z + 0.032f * (k - 1.5f), wide = 0.212f, low = Top - 0.212f - down, high = Top + 0.012f;
                g.Tube(new[] { new Vector3(edge.x - wide, high, at), new Vector3(edge.x + wide, high, at + 0.008f), new Vector3(edge.x + wide, low, at + 0.016f), new Vector3(edge.x - wide, low, at + 0.024f), new Vector3(edge.x - wide, high, at + 0.032f) }, _ => 0.0155f, 5, (_, _) => PeakParts.Rope);
            }
        }
        foreach (float z in new[] { 90.7f, 88.9f, 87.3f }) Bound(z, 0f);
        Bound(edge.z + 0.16f, 0.1f);
        PeakParts.Beam(r, new Vector3(edge.x, Top - 0.19f, edge.z + 0.16f), new Vector3(edge.x, 11.7f, edge.z + 0.16f), 0.3f, 0.24f);
        PeakParts.Strut(r, g, new Vector3(edge.x, Top - 0.26f, 87.6f), Vector3.forward, 1.05f, 0.18f);
        PeakParts.Strut(r, g, new Vector3(edge.x, Top - 0.26f, 89.4f), Vector3.forward, 1.3f, 0.18f);
        foreach (var (from, to) in new[] { (-1.7f, -0.22f), (0.22f, 1.7f) }) PeakParts.Beam(r, edge + new Vector3(from, 0.05f, 0.02f), edge + new Vector3(to, 0.05f, 0.02f), 0.14f, 0.2f, PeakParts.Dark);
        PeakParts.Pole(g, new Vector3(post.x, 11.5f, post.z), post + Vector3.up * 1.1f, 0.095f, PeakParts.Timber, 9);
        foreach (float up in new[] { 0.5f, 0.56f, 0.62f }) PeakParts.Lashed(g, post + Vector3.up * up, 0.112f, 0.05f);
        var stands = new Vector3(hook.x - 0.13f, Top - 0.2f, Tip + 0.12f);
        PeakParts.Pole(g, stands, new Vector3(stands.x, hook.y + 0.35f, stands.z), 0.06f, PeakParts.Timber, 7);
        PeakParts.Pole(g, new Vector3(stands.x - 0.05f, hook.y - 0.12f, stands.z), hook + new Vector3(0.28f, -0.12f, 0f), 0.035f, PeakParts.Timber, 6);
        PeakParts.Pole(g, hook + new Vector3(0.26f, -0.14f, 0f), hook + new Vector3(0.3f, 0.12f, 0f), 0.025f, PeakParts.Timber, 5);
        PeakParts.Line(g, new Vector3(stands.x, hook.y + 0.3f, stands.z), new Vector3(116.4f, 23.9f, 91.6f), 0.05f, 0.028f);
        PeakParts.Pole(g, new Vector3(swings.x + 0.12f, 11.6f, swings.z), swings + new Vector3(0.12f, 0.2f, 0f), 0.06f, PeakParts.Timber, 7);
        PeakParts.Pole(g, swings + new Vector3(-0.16f, -0.14f, 0f), swings + new Vector3(0.2f, -0.14f, 0f), 0.03f, PeakParts.Timber, 5);
        PeakParts.Pole(g, new Vector3(head.x + 0.14f, 11.6f, head.z), head + new Vector3(0.14f, 0.2f, 0f), 0.06f, PeakParts.Timber, 7);
        Gutter(new PeakRunnel(0.085f, swings + new Vector3(0f, -0.02f, 0.05f), head));
        var mast = new Vector3(118.5f, 24f, 91.75f);
        PeakParts.Pole(g, mast - Vector3.up * 0.3f, mast + Vector3.up * 4.6f, 0.065f, PeakParts.Timber, 7);
        PeakParts.Line(g, mast + Vector3.up * 4.5f, spout + new Vector3(0f, 0.12f, 0.4f), 0.04f, 0.024f);
        PeakParts.Line(g, mast + Vector3.up * 4.5f, Vector3.Lerp(spout, new Vector3(118.4f, 26.4f, 89f), 1f), 0.04f, 0.024f);
        PeakParts.Line(g, mast + Vector3.up * 4.5f, new Vector3(120.6f, 29.8f, 98.4f), 0.04f, 0.024f);
    }
}
