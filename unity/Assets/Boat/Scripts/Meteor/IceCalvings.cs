using System.Collections.Generic;
using UnityEngine;

// The ice wall's calvings in play (W05, Ice/IceCalving): on every machine alike, as the seed and the world's clock say, the calvings within Reach of the eye along the wall are heard and seen: cracks (Ice: crack) coming faster for 90 s while a dark crack opens round the slab on the face (IceWallDrawn.Calving), then ice trickling down its face with spray at its foot (Ice: trickle, MeteorLooks.Chips) for 25 s; then the slab, a piece of the face's own shape and paint cut out and backed in fresh blue (W27: its blocks broken at their rims and lumped, flat-faceted, the face's paint kept on them as they fall, in their fourth texture coordinates, the last -1 for a slab), leans out and breaks into blocks as it falls (W06, IceCalving.PoseOf), each block throwing up a white burst where it meets the sea, diving and coming up to float (Ice: roar); the first throws up a dome of churned water and a cloud of spray and powder, and the brash it breaks spreads from the spot behind a ring of foam (IceBrashDrawn.Calved); and its ring wave goes into the sea (RingInSea), as high as its bulk, for a boat near the foot to ride; the face behind it fresh blue, fading over Fresh seconds. A meteor's bite (W07, IceBreaks.Bites) is played the same from its fall on, with no cracks before it, its slab from BittenLow of the face's height up, and every slab is cut from the face as it stood before it, bites and all. ICE lines in the log.
public class IceCalvings : MonoBehaviour
{
    public const float Reach = CalvingSlab.Reach, Seen = 15000f, LookEvery = 1f, Fresh = CalvingSlab.Fresh, Step = CalvingSlab.Step, Proud = CalvingSlab.Proud, Levels = 8;
    public const float CrackNear = 80f, CrackFar = 7000f, ChipsSeen = 4000f, BittenLow = CalvingSlab.BittenLow;

    sealed class Shown : CalvingShown
    {
        public readonly List<GameObject> pieces = new();
    }

    readonly List<IceCalving.Calving> near = new();
    readonly Dictionary<long, Shown> shown = new();
    readonly List<long> gone = new();
    float nextLook;
    double lookedAt = double.NaN;
    Material slabMaterial;
    public Shader spray;

    public int Heard { get; private set; }

    public int Fallen { get; private set; }

    public IceCalving.Calving? Nearest { get; private set; }


    static long KeyOf(in IceCalving.Calving c) => CalvingSlab.KeyOf(c);

    void Awake() => MeteorLooks.SprayShader = spray;

    void Update()
    {
        using var cost = Cost.Of("IceCalvings.Update");
        var cam = Camera.main;
        if (cam == null || !FarFaces.Filled)
        {
            IceWallDrawn.NoCalving();
            return;
        }
        var eye = cam.transform.position;
        double now = GameClock.World;
        if (IceWall.Line - eye.z > Seen)
        {
            Clear();
            IceWallDrawn.NoCalving();
            IceBrashDrawn.NoneCalved();
            return;
        }
        int seed = FarFaces.Islands.Seed;
        if (!double.IsNaN(lookedAt) && now < lookedAt - 1.0) Clear();
        if (GameClock.Reached(nextLook) || double.IsNaN(lookedAt) || System.Math.Abs(now - lookedAt) > 5.0)
        {
            nextLook = GameClock.Time + LookEvery;
            lookedAt = now;
            Look(seed, eye.x, now);
        }
        Shown best = null;
        float bestAway = float.MaxValue;
        foreach (var s in shown.Values)
        {
            Play(seed, s, now, eye);
            float away = Mathf.Abs(World.Toward(eye.x, s.plan.x));
            var stage = IceCalving.StageAt(s.plan, now, s.falls);
            if (stage != IceCalving.Stage.Quiet && away < bestAway) { best = s; bestAway = away; }
        }
        if (best == null)
        {
            IceWallDrawn.NoCalving();
            IceBrashDrawn.NoneCalved();
            Nearest = null;
            return;
        }
        float landed = (float)(now - best.plan.at) - best.falls * 0.8f;
        if (landed >= 0f) IceBrashDrawn.Calved(new Vector2(best.plan.x, best.face - Mathf.Max(10f, best.plan.thick)), best.plan.width, landed);
        else IceBrashDrawn.NoneCalved();
        Nearest = best.plan;
        float open = IceCalving.CrackOpen(best.plan, now);
        float since = (float)(now - best.plan.at);
        float fresh = CalvingSlab.Freshness(since);
        IceWallDrawn.Calving(best.x0, best.x1, best.low, best.top, open, fresh);
    }

    void Look(int seed, float x, double now)
    {
        CalvingSlab.Near(seed, x, now, near);
        gone.Clear();
        foreach (var kv in shown)
        {
            bool still = false;
            foreach (var c in near)
                if (KeyOf(c) == kv.Key) { still = true; break; }
            if (!still) gone.Add(kv.Key);
        }
        foreach (var k in gone)
        {
            Drop(shown[k]);
            shown.Remove(k);
        }
        foreach (var c in near)
        {
            long key = KeyOf(c);
            if (shown.ContainsKey(key)) continue;
            shown[key] = Begin(seed, c, now);
        }
    }

    Shown Begin(int seed, IceCalving.Calving c, double now)
    {
        var s = new Shown { plan = c };
        CalvingSlab.Begin(s, seed, now);
        return s;
    }

    static bool Near(Vector3 eye, float x, float face) => World.Distance(new Vector2(eye.x, eye.z), new Vector2(x, face)) < ChipsSeen;

    void Play(int seed, Shown s, double now, Vector3 eye)
    {
        var c = s.plan;
        for (; s.crack < s.cracks.Count && s.cracks[s.crack] <= now; s.crack++) Crack(seed, s, now, eye);
        for (; s.trickle < s.trickles.Count && s.trickles[s.trickle] <= now; s.trickle++) Trickle(seed, s, eye);
        double since = now - c.at;
        if (since >= 0 && !s.ringed)
        {
            s.ringed = true;
            Ring(c, s, new Vector3(c.x, 0f, s.face - Mathf.Max(8f, c.thick)));
        }
        if (since >= 0 && !s.fell)
        {
            s.fell = true;
            Slab(seed, s);
            Sounds.Once("Ice: roar", High(s), 1f, 0.85f, 150f, 9000f);
            Fallen++;
            Debug.Log($"ICE calving at ({c.x:0}, {s.face:0}) falls at {now:0.0}: {c.width:0} m wide, {s.top - s.low:0} m high, {c.thick:0} m thick, in {s.blocks.Count} blocks");
        }
        if (s.pieces.Count == 0) return;
        for (int i = 0; i < s.pieces.Count; i++) Fall(seed, s, i, (float)since);
        if ((float)since > IceCalving.Lasts) Drop(s);
    }

    static Vector3 High(Shown s) => new Vector3(s.plan.x, Mathf.Lerp(s.low, s.top, 0.7f), s.face - 10f);

    void Crack(int seed, Shown s, double now, Vector3 eye)
    {
        var c = s.plan;
        float share = (float)s.crack / s.cracks.Count;
        Sounds.Once("Ice: crack", High(s), 0.55f + 0.45f * share, 0.8f + 0.4f * Seeded.Unit(seed, c.stretch, s.crack, 7590), CrackNear, CrackFar);
        Heard++;
        if (share > 0.3f && Near(eye, c.x, s.face))
        {
            float along = Mathf.Lerp(s.x0, s.x1, Seeded.Unit(seed, c.stretch, s.crack, 7594));
            MeteorLooks.Chips(new Vector3(along, Mathf.Lerp(s.low, s.top, 0.55f + 0.4f * Seeded.Unit(seed, c.stretch, s.crack, 7595)), s.face - 2f), 0.8f + 2.5f * share, 0.5f + share);
        }
        if (s.crack == 0) Debug.Log($"ICE calving at ({c.x:0}, {s.face:0}) of {c.width:0} m by {s.top - s.low:0} m: the first crack at {now:0.0}, it falls at {c.at:0.0}");
    }

    void Trickle(int seed, Shown s, Vector3 eye)
    {
        var c = s.plan;
        float along = Mathf.Lerp(s.x0, s.x1, Seeded.Unit(seed, c.stretch, s.trickle, 7591));
        float share = 1f - (float)(c.at - s.trickles[s.trickle]) / IceCalving.TricklesFor;
        Sounds.Once("Ice: trickle", new Vector3(along, s.low, s.face - 6f), 0.4f + 0.5f * share, 0.9f + 0.3f * Seeded.Unit(seed, c.stretch, s.trickle, 7592), CrackNear, 2500f);
        if (!Near(eye, along, s.face)) return;
        MeteorLooks.Chips(new Vector3(along, Mathf.Lerp(s.low, s.top, 0.9f), s.face - 3f), 2f + 6f * share, 1.2f + share);
        MeteorLooks.Splash(new Vector3(along, 0f, s.face - 4f), 1.5f + 2f * share, 3f + 6f * share, 2f);
        MeteorLooks.IceCloud(new Vector3(along, 1f, s.face - 4f), 3f + 6f * share, 6f + 10f * share, 1.5f, 160);
    }

    void Fall(int seed, Shown s, int i, float t)
    {
        float h = s.top - s.low;
        var b = s.blocks[i];
        var pose = IceCalving.PoseOf(seed, s.plan, i, b, s.low, t);
        s.pieces[i].transform.SetPositionAndRotation(s.pivot + pose.at, pose.turn);
        if (!pose.wet || s.splashed[i]) return;
        s.splashed[i] = true;
        var at = s.pivot + pose.at;
        var spot = new Vector3(at.x, 0f, at.z);
        float big = Mathf.Max(b.x1 - b.x0, b.y1 - b.y0);
        MeteorLooks.IceBurst(spot, big * 0.7f, CalvingSlab.BurstHigh(big, h), 5f);
        if (!s.landed) Land(s, h);
    }

    static void Land(Shown s, float h)
    {
        var c = s.plan;
        s.landed = true;
        MeteorLooks.Dome(new Vector3(c.x, 0f, s.face - Mathf.Max(10f, c.thick)), c.width * 0.6f, CalvingSlab.DomeHigh(h), 7f);
        MeteorLooks.IceCloud(new Vector3(c.x, 2f, s.face - Mathf.Max(8f, c.thick)), c.width * 1.2f, CalvingSlab.CloudHigh(h), 5f);
    }

    static void Drop(Shown s)
    {
        foreach (var go in s.pieces)
        {
            if (go == null) continue;
            Destroy(go.GetComponent<MeshFilter>().sharedMesh);
            Destroy(go);
        }
        s.pieces.Clear();
    }

    void Ring(IceCalving.Calving c, Shown s, Vector3 foot)
    {
        if (!Application.isPlaying) return;
        var meteors = Meteors.Here;
        if (meteors == null || meteors.Play == null) return;
        var r = meteors.Play.Rules;
        int tps = meteors.TicksPerSecond;
        float wave = IceCalving.WaveOf(c.width, s.top - s.low, c.thick);
        long tick = CalvingSlab.RingTick(s, tps);
        var group = new WaveGroup(foot.x, foot.z, tick, tps, wave, IceCalving.WaveLength(wave), c.width * 0.4, r.WaveRingLengths, r.WaveFadeSeconds, r.WaveEndsBelow);
        SeaHeightSources.Add(new RingInSea(new RingRise(group), r.WaveShallowShare));
        Debug.Log($"ICE calving at ({c.x:0}, {s.face:0}) throws a ring {wave:0.0} m high, {IceCalving.WaveLength(wave):0} m long, at tick {tick}");
    }

    void Slab(int seed, Shown s)
    {
        if (slabMaterial == null)
        {
            var wall = GetComponent<IceWallDrawn>();
            var shader = wall != null && wall.shader != null ? wall.shader : Shader.Find("Boat/IceWall");
            slabMaterial = new Material(shader) { name = "Calving slab" };
        }
        var outward = new float[IceWall.Rows];
        var up = new float[IceWall.Rows];
        var set = new float[IceWall.Rows];
        CalvingSlab.Lay(seed, s, outward, up, set);
        foreach (var b in s.blocks) s.pieces.Add(Piece(seed, s, b, outward, up, set));
    }

    GameObject Piece(int seed, Shown s, in IceCalving.Block b, float[] outward, float[] up, float[] set)
    {
        var f = CalvingSlab.Facets(seed, s, b, outward, up, set);
        var middle = f.middle;
        var fp = f.points;
        var fuv = f.uv;
        var flook = f.look;
        var fpaint = f.paint;
        var facets = f.facets;
        var mesh = new Mesh { name = "Calving block" };
        mesh.SetVertices(fp);
        mesh.SetUVs(0, fuv);
        mesh.SetUVs(1, flook);
        var none = new List<Vector3>(fp.Count);
        for (int i = 0; i < fp.Count; i++) none.Add(Vector3.zero);
        mesh.SetUVs(2, none);
        mesh.SetUVs(3, fpaint);
        mesh.SetTriangles(facets, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        var go = new GameObject("Calving block");
        go.transform.SetPositionAndRotation(middle, Quaternion.identity);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = slabMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }

    void Clear()
    {
        foreach (var s in shown.Values) Drop(s);
        shown.Clear();
        Nearest = null;
        lookedAt = double.NaN;
    }
}
