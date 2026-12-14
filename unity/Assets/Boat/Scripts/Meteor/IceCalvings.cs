using System.Collections.Generic;
using UnityEngine;

// The ice wall's calvings in play (W05, Far/IceCalving): on every machine alike, as the seed and the world's clock say, the calvings within Reach of the eye along the wall are heard and seen: cracks (Ice: crack) coming faster for 90 s while a dark crack opens round the slab on the face (IceWallDrawn.Calving), then ice trickling down its face with spray at its foot (Ice: trickle, MeteorLooks.Chips) for 25 s; then the slab, a piece of the face's own shape and paint cut out and backed in fresh blue, tips out and falls (Ice: roar), throws up a cloud of spray and powder where it meets the sea and sinks, and its ring wave goes into the sea (RingInSea), as high as its bulk, for a boat near the foot to ride; the face behind it fresh blue, fading over Fresh seconds. ICE lines in the log.
public class IceCalvings : MonoBehaviour
{
    public const float Reach = 6000f, Seen = 15000f, LookEvery = 1f, Fresh = 1800f, Step = 2.5f, Proud = 0.3f, Levels = 8;
    public const float CrackNear = 80f, CrackFar = 7000f;

    sealed class Shown
    {
        public IceCalving.Calving plan;
        public readonly List<double> cracks = new();
        public readonly List<double> trickles = new();
        public int crack, trickle;
        public float x0, x1, low, top, face, falls, drop;
        public bool fell, landed, ringed;
        public GameObject slab;
        public Vector3 pivot;
    }

    readonly List<IceCalving.Calving> near = new();
    readonly Dictionary<long, Shown> shown = new();
    readonly List<long> gone = new();
    float nextLook;
    double lookedAt = double.NaN;
    Material slabMaterial;

    public int Heard { get; private set; }

    public int Fallen { get; private set; }

    public IceCalving.Calving? Nearest { get; private set; }

    static long KeyOf(in IceCalving.Calving c) => ((long)c.stretch << 32) ^ c.k;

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
            return;
        }
        int seed = FarFaces.Islands.Seed;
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
            Nearest = null;
            return;
        }
        Nearest = best.plan;
        float open = IceCalving.CrackOpen(best.plan, now);
        float since = (float)(now - best.plan.at);
        float fresh = since >= 0f ? Mathf.Clamp01(since / 1.5f) * (1f - Mathf.Clamp01(since / Fresh)) : 0f;
        IceWallDrawn.Calving(best.x0, best.x1, best.low, best.top, open, fresh);
    }

    void Look(int seed, float x, double now)
    {
        IceCalving.Near(seed, x, Reach, now - IceCalving.Lasts, now + IceCalving.CracksFor + 2.0, near);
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
            if (shown[k].slab != null) Destroy(shown[k].slab);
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
        IceCalving.Cracks(seed, c, s.cracks);
        IceCalving.Trickles(seed, c, s.trickles);
        while (s.crack < s.cracks.Count && s.cracks[s.crack] < now - 0.5) s.crack++;
        while (s.trickle < s.trickles.Count && s.trickles[s.trickle] < now - 0.5) s.trickle++;
        s.x0 = Mathf.Round((c.x - c.width * 0.5f) / Step) * Step;
        s.x1 = Mathf.Max(s.x0 + 2f * Step, Mathf.Round((c.x + c.width * 0.5f) / Step) * Step);
        var outward = new float[IceWall.Rows];
        var up = new float[IceWall.Rows];
        var set = new float[IceWall.Rows];
        float top = float.MaxValue;
        for (float x = s.x0; x <= s.x1 + 0.01f; x += Step)
        {
            IceWall.ColumnAt(seed, x, outward, up, set);
            top = Mathf.Min(top, up[IceWall.FaceRowsTop]);
        }
        s.top = top;
        s.low = Mathf.Max(c.low * top, 1.5f);
        s.face = IceWall.FaceZ(seed, c.x);
        s.drop = s.low + 0.5f * (top - s.low);
        s.falls = IceCalving.FallsFor(s.drop);
        s.fell = now > c.at + 0.5;
        s.landed = now > c.at + s.falls;
        s.ringed = now > c.at;
        return s;
    }

    void Play(int seed, Shown s, double now, Vector3 eye)
    {
        var c = s.plan;
        var high = new Vector3(c.x, Mathf.Lerp(s.low, s.top, 0.7f), s.face - 10f);
        var foot = new Vector3(c.x, 0f, s.face - Mathf.Max(8f, c.thick));
        while (s.crack < s.cracks.Count && s.cracks[s.crack] <= now)
        {
            float share = (float)s.crack / s.cracks.Count;
            Sounds.Once("Ice: crack", high, 0.55f + 0.45f * share, 0.8f + 0.4f * Seeded.Unit(seed, c.stretch, s.crack, 7590), CrackNear, CrackFar);
            Heard++;
            if (s.crack == 0) Debug.Log($"ICE calving at ({c.x:0}, {s.face:0}) of {c.width:0} m by {s.top - s.low:0} m: the first crack at {now:0.0}, it falls at {c.at:0.0}");
            s.crack++;
        }
        while (s.trickle < s.trickles.Count && s.trickles[s.trickle] <= now)
        {
            float along = Mathf.Lerp(s.x0, s.x1, Seeded.Unit(seed, c.stretch, s.trickle, 7591));
            float share = 1f - (float)(c.at - s.trickles[s.trickle]) / IceCalving.TricklesFor;
            Sounds.Once("Ice: trickle", new Vector3(along, s.low, s.face - 6f), 0.4f + 0.5f * share, 0.9f + 0.3f * Seeded.Unit(seed, c.stretch, s.trickle, 7592), CrackNear, 2500f);
            if (World.Distance(new Vector2(eye.x, eye.z), new Vector2(along, s.face)) < 4000f)
            {
                MeteorLooks.Chips(new Vector3(along, Mathf.Lerp(s.low, s.top, 0.9f), s.face - 3f), 2f + 6f * share, 1.2f + share);
                MeteorLooks.Splash(new Vector3(along, 0f, s.face - 4f), 1.5f + 2f * share, 3f + 6f * share, 2f);
            }
            s.trickle++;
        }
        double since = now - c.at;
        if (since >= 0 && !s.ringed)
        {
            s.ringed = true;
            Ring(c, s, foot);
        }
        if (since >= 0 && !s.fell)
        {
            s.fell = true;
            s.slab = Slab(seed, s);
            Sounds.Once("Ice: roar", high, 1f, 0.85f, 150f, 9000f);
            Fallen++;
            Debug.Log($"ICE calving at ({c.x:0}, {s.face:0}) falls at {now:0.0}: {c.width:0} m wide, {s.top - s.low:0} m high, {c.thick:0} m thick");
        }
        if (s.slab != null)
        {
            float t = (float)since;
            float tip = IceCalving.Tipped(t, s.falls);
            float sinking = Mathf.Max(0f, t - s.falls) * 6f;
            s.slab.transform.SetPositionAndRotation(s.pivot + Vector3.down * (s.drop * tip + sinking), Quaternion.Euler(-100f * tip, 0f, 0f));
            if (t > s.falls * 0.8f && !s.landed)
            {
                s.landed = true;
                float h = s.top - s.low;
                MeteorLooks.Splash(foot, c.width * 0.5f, Mathf.Min(60f, 0.3f * h + 10f), 5f);
                MeteorLooks.IceCloud(foot + Vector3.up * 2f, c.width, Mathf.Min(70f, 0.35f * h + 12f), 3.5f);
            }
            if (t > s.falls + 12f)
            {
                Destroy(s.slab);
                s.slab = null;
            }
        }
    }

    void Ring(IceCalving.Calving c, Shown s, Vector3 foot)
    {
        if (!Application.isPlaying) return;
        var meteors = Meteors.Here;
        if (meteors == null || meteors.Play == null) return;
        var r = meteors.Play.Rules;
        int tps = meteors.TicksPerSecond;
        float wave = IceCalving.WaveOf(c.width, s.top - s.low, c.thick);
        long tick = (long)((c.at + s.falls * 0.8) * tps);
        var group = new WaveGroup(foot.x, foot.z, tick, tps, wave, IceCalving.WaveLength(wave), c.width * 0.4, r.WaveRingLengths, r.WaveFadeSeconds, r.WaveEndsBelow);
        SeaHeightSources.Add(new RingInSea(new RingRise(group), r.WaveShallowShare));
        Debug.Log($"ICE calving at ({c.x:0}, {s.face:0}) throws a ring {wave:0.0} m high, {IceCalving.WaveLength(wave):0} m long, at tick {tick}");
    }

    GameObject Slab(int seed, Shown s)
    {
        if (slabMaterial == null)
        {
            var wall = GetComponent<IceWallDrawn>();
            var shader = wall != null && wall.shader != null ? wall.shader : Shader.Find("Boat/IceWall");
            slabMaterial = new Material(shader) { name = "Calving slab" };
        }
        var c = s.plan;
        var outward = new float[IceWall.Rows];
        var up = new float[IceWall.Rows];
        var set = new float[IceWall.Rows];
        int n = (int)Levels, columns = Mathf.RoundToInt((s.x1 - s.x0) / Step) + 1;
        var front = new Vector3[columns, n];
        var back = new Vector3[columns, n];
        var shades = new float[columns];
        float frontZ = 0f;
        for (int i = 0; i < columns; i++)
        {
            float x = s.x0 + i * Step;
            float face = IceWall.FaceZ(seed, x);
            shades[i] = IceWall.ColumnAt(seed, x, outward, up, set);
            for (int j = 0; j < n; j++)
            {
                float y = Mathf.Lerp(s.low, s.top, (float)j / (n - 1));
                float o = OutwardAt(outward, up, y);
                front[i, j] = new Vector3(x, y, face - o - Proud);
                back[i, j] = new Vector3(x, y, face - o + c.thick);
            }
            frontZ += front[i, 0].z / columns;
        }
        s.pivot = new Vector3(c.x, s.low, frontZ);
        var points = new List<Vector3>();
        var uv = new List<Vector2>();
        var look = new List<Vector2>();
        var tris = new List<int>();
        void Band(System.Func<int, int, Vector3> at, int count, System.Func<int, float> row, float deep)
        {
            int start = points.Count;
            for (int i = 0; i < columns; i++)
                for (int j = 0; j < count; j++)
                {
                    var p = at(i, j);
                    points.Add(p - s.pivot);
                    uv.Add(new Vector2(p.x, row(j)));
                    look.Add(new Vector2(deep, shades[i]));
                }
            for (int i = 1; i < columns; i++)
                for (int j = 0; j + 1 < count; j++)
                {
                    int a0 = start + (i - 1) * count + j, b0 = start + i * count + j;
                    tris.Add(a0); tris.Add(a0 + 1); tris.Add(b0);
                    tris.Add(b0); tris.Add(a0 + 1); tris.Add(b0 + 1);
                }
        }
        Band((i, j) => front[i, j], n, j => Mathf.Lerp(5f, 14f, (float)j / (n - 1)), 0f);
        Band((i, j) => j == 0 ? front[i, n - 1] : back[i, n - 1], 2, j => IceWall.SnowRow + 1f, 0f);
        Band((i, j) => back[i, n - 1 - j], n, j => 8f, 24f);
        Band((i, j) => j == 0 ? back[i, 0] : front[i, 0], 2, j => 6f, 24f);
        for (int side = 0; side < 2; side++)
        {
            int i = side == 0 ? 0 : columns - 1, start = points.Count;
            for (int j = 0; j < n; j++) { points.Add(front[i, j] - s.pivot); uv.Add(new Vector2(front[i, j].x, 8f)); look.Add(new Vector2(24f, shades[i])); }
            for (int j = n - 1; j >= 0; j--) { points.Add(back[i, j] - s.pivot); uv.Add(new Vector2(back[i, j].x, 8f)); look.Add(new Vector2(24f, shades[i])); }
            for (int k = 1; k + 1 < 2 * n; k++)
            {
                if (side == 0) { tris.Add(start); tris.Add(start + k + 1); tris.Add(start + k); }
                else { tris.Add(start); tris.Add(start + k); tris.Add(start + k + 1); }
            }
        }
        var mesh = new Mesh { name = "Calving slab" };
        mesh.SetVertices(points);
        mesh.SetUVs(0, uv);
        mesh.SetUVs(1, look);
        var none = new List<Vector3>(points.Count);
        for (int i = 0; i < points.Count; i++) none.Add(Vector3.zero);
        mesh.SetUVs(2, none);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        var go = new GameObject("Calving slab");
        go.transform.SetPositionAndRotation(s.pivot, Quaternion.identity);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = slabMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }

    static float OutwardAt(float[] outward, float[] up, float y)
    {
        int top = IceWall.FaceRowsTop;
        for (int row = 2; row < top; row++)
            if (y <= up[row + 1]) return Mathf.Lerp(outward[row], outward[row + 1], Mathf.InverseLerp(up[row], up[row + 1], y));
        return outward[top];
    }

    void Clear()
    {
        foreach (var s in shown.Values)
            if (s.slab != null) Destroy(s.slab);
        shown.Clear();
        Nearest = null;
    }
}
