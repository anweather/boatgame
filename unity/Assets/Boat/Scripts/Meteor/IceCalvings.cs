using System.Collections.Generic;
using UnityEngine;

// The ice wall's calvings in play (W05, Far/IceCalving): on every machine alike, as the seed and the world's clock say, the calvings within Reach of the eye along the wall are heard and seen: cracks (Ice: crack) coming faster for 90 s while a dark crack opens round the slab on the face (IceWallDrawn.Calving), then ice trickling down its face with spray at its foot (Ice: trickle, MeteorLooks.Chips) for 25 s; then the slab, a piece of the face's own shape and paint cut out and backed in fresh blue (W27: its blocks broken at their rims and lumped, flat-faceted, the face's paint kept on them as they fall, _IceSlab), leans out and breaks into blocks as it falls (W06, IceCalving.PoseOf), each block throwing up a white burst where it meets the sea, diving and coming up to float (Ice: roar); the first throws up a dome of churned water and a cloud of spray and powder, and the brash it breaks spreads from the spot behind a ring of foam (IceBrashDrawn.Calved); and its ring wave goes into the sea (RingInSea), as high as its bulk, for a boat near the foot to ride; the face behind it fresh blue, fading over Fresh seconds. A meteor's bite (W07, IceBreaks.Bites) is played the same from its fall on, with no cracks before it, its slab from BittenLow of the face's height up, and every slab is cut from the face as it stood before it, bites and all. ICE lines in the log.
public class IceCalvings : MonoBehaviour
{
    public const float Reach = 6000f, Seen = 15000f, LookEvery = 1f, Fresh = 1800f, Step = 2.5f, Proud = 0.3f, Levels = 8;
    public const float CrackNear = 80f, CrackFar = 7000f, BittenLow = 0.2f;

    sealed class Shown
    {
        public IceCalving.Calving plan;
        public readonly List<double> cracks = new();
        public readonly List<double> trickles = new();
        public int crack, trickle;
        public float x0, x1, low, top, face, falls, drop;
        public bool fell, landed, ringed;
        public readonly List<IceCalving.Block> blocks = new();
        public readonly List<GameObject> pieces = new();
        public bool[] splashed;
        public Vector3 pivot;
        public readonly List<IceBreaks.Bite> before = new();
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

    static readonly int SlabId = Shader.PropertyToID("_IceSlab");

    static long KeyOf(in IceCalving.Calving c) => ((long)c.stretch << 32) ^ c.k;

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
        float fresh = since >= 0f ? Mathf.Clamp01(since / 1.5f) * (1f - Mathf.Clamp01(since / Fresh)) : 0f;
        IceWallDrawn.Calving(best.x0, best.x1, best.low, best.top, open, fresh);
    }

    void Look(int seed, float x, double now)
    {
        IceCalving.Near(seed, x, Reach, now - IceCalving.Lasts, now + IceCalving.CracksFor + 2.0, near);
        foreach (var b in IceBreaks.Bites)
        {
            if (b.at < now - IceCalving.Lasts || b.at > now + 2.0) continue;
            float bx = World.Near(b.x, x);
            if (Mathf.Abs(bx - x) > Reach) continue;
            near.Add(new IceCalving.Calving { stretch = -1, k = b.id, at = b.at, x = bx, width = b.width, low = BittenLow, thick = b.depth });
        }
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
        IceBreaks.Active(seed, c.x, c.width + IceBreaks.MostWide, c.at - 0.01, s.before);
        s.face = IceBreaks.Face(seed, c.x, c.at - 0.01, s.before);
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
            if (share > 0.3f && World.Distance(new Vector2(eye.x, eye.z), new Vector2(c.x, s.face)) < 4000f)
            {
                float along = Mathf.Lerp(s.x0, s.x1, Seeded.Unit(seed, c.stretch, s.crack, 7594));
                MeteorLooks.Chips(new Vector3(along, Mathf.Lerp(s.low, s.top, 0.55f + 0.4f * Seeded.Unit(seed, c.stretch, s.crack, 7595)), s.face - 2f), 0.8f + 2.5f * share, 0.5f + share);
            }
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
                MeteorLooks.IceCloud(new Vector3(along, 1f, s.face - 4f), 3f + 6f * share, 6f + 10f * share, 1.5f, 160);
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
            Slab(seed, s);
            Sounds.Once("Ice: roar", high, 1f, 0.85f, 150f, 9000f);
            Fallen++;
            Debug.Log($"ICE calving at ({c.x:0}, {s.face:0}) falls at {now:0.0}: {c.width:0} m wide, {s.top - s.low:0} m high, {c.thick:0} m thick, in {s.blocks.Count} blocks");
        }
        if (s.pieces.Count > 0)
        {
            float t = (float)since;
            float h = s.top - s.low;
            for (int i = 0; i < s.pieces.Count; i++)
            {
                var b = s.blocks[i];
                var pose = IceCalving.PoseOf(seed, c, i, b, s.low, t);
                s.pieces[i].transform.SetPositionAndRotation(s.pivot + pose.at, pose.turn);
                if (!pose.wet || s.splashed[i]) continue;
                s.splashed[i] = true;
                var at = s.pivot + pose.at;
                var spot = new Vector3(at.x, 0f, at.z);
                float big = Mathf.Max(b.x1 - b.x0, b.y1 - b.y0);
                MeteorLooks.IceBurst(spot, big * 0.7f, Mathf.Min(70f, 0.6f * big + 0.45f * h + 8f), 5f);
                if (!s.landed)
                {
                    s.landed = true;
                    MeteorLooks.Dome(new Vector3(c.x, 0f, s.face - Mathf.Max(10f, c.thick)), c.width * 0.6f, Mathf.Min(45f, 0.4f * h + 10f), 7f);
                    MeteorLooks.IceCloud(new Vector3(c.x, 2f, s.face - Mathf.Max(8f, c.thick)), c.width * 1.2f, Mathf.Min(90f, 0.6f * h + 15f), 5f);
                }
            }
            if (t > IceCalving.Lasts) Drop(s);
        }
    }

    static void Drop(Shown s)
    {
        foreach (var go in s.pieces) if (go != null) Destroy(go);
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
        long tick = (long)((c.at + s.falls * 0.8) * tps);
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
            slabMaterial.SetFloat(SlabId, 1f);
        }
        var c = s.plan;
        var outward = new float[IceWall.Rows];
        var up = new float[IceWall.Rows];
        var set = new float[IceWall.Rows];
        float frontZ = 0f;
        int n = 0;
        for (float x = s.x0; x <= s.x1 + 0.01f; x += Step, n++)
        {
            IceWall.ColumnAt(seed, x, outward, up, set);
            frontZ += IceBreaks.Face(seed, x, c.at - 0.01, s.before) - OutwardAt(outward, up, s.low) - Proud;
        }
        frontZ /= Mathf.Max(n, 1);
        s.pivot = new Vector3(c.x, s.low, frontZ);
        IceCalving.Blocks(seed, c, s.x0, s.x1, s.low, s.top, c.thick, s.blocks);
        s.splashed = new bool[s.blocks.Count];
        foreach (var b in s.blocks) s.pieces.Add(Piece(seed, s, b, outward, up, set));
    }

    GameObject Piece(int seed, Shown s, in IceCalving.Block b, float[] outward, float[] up, float[] set)
    {
        var c = s.plan;
        int n = Mathf.Max(3, Mathf.RoundToInt((b.y1 - b.y0) / 5f) + 1), columns = Mathf.Max(2, Mathf.RoundToInt((b.x1 - b.x0) / Step) + 1);
        var front = new Vector3[columns, n];
        var back = new Vector3[columns, n];
        var shades = new float[columns];
        var middle = s.pivot + b.middle;
        for (int i = 0; i < columns; i++)
        {
            float x = Mathf.Lerp(b.x0, b.x1, (float)i / (columns - 1));
            float face = IceBreaks.Face(seed, x, c.at - 0.01, s.before);
            shades[i] = IceWall.ColumnAt(seed, x, outward, up, set);
            for (int j = 0; j < n; j++)
            {
                float y = Mathf.Lerp(b.y0, b.y1, (float)j / (n - 1));
                float o = OutwardAt(outward, up, y);
                float broken = (j == 0 && b.y0 > s.low + 0.1f) || (j == n - 1 && b.y1 < s.top - 0.1f) ? 1.2f * (Seeded.Unit(seed, i, j, 7593) - 0.5f) : 0f;
                front[i, j] = new Vector3(x, y + broken, face - o - Proud);
                back[i, j] = new Vector3(x, y + broken, face - o + c.thick);
            }
        }
        int key = Mathf.RoundToInt(b.x0 * 4f) ^ (Mathf.RoundToInt(b.y0 * 4f) << 12);
        float Jag(int i, int j, int salt) => Seeded.Unit(seed, key + i * 977, j, salt) - 0.5f;
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < n; j++)
            {
                bool endI = i == 0 || i == columns - 1, endJ = j == 0 || j == n - 1;
                var rim = new Vector3(endI ? Jag(i, j, 7597) * 1.8f : 0f, endJ ? Jag(i, j, 7598) * 1.6f : 0f, 0f);
                if (endI && endJ) rim += new Vector3(i == 0 ? 0.9f : -0.9f, j == 0 ? 0.8f : -0.8f, 0f);
                front[i, j] += rim + new Vector3(0f, 0f, -Jag(i, j, 7599) * (endI || endJ ? 0.9f : 0.45f));
                back[i, j] += rim + new Vector3(Jag(i, j, 7600) * 0.8f, Jag(i, j, 7601) * 0.8f, Jag(i, j, 7602) * 0.45f * c.thick);
            }
        var points = new List<Vector3>();
        var paint = new List<Vector3>();
        var uv = new List<Vector2>();
        var look = new List<Vector2>();
        var tris = new List<int>();
        float rowOf(float y) => Mathf.Lerp(5f, 14f, Mathf.InverseLerp(s.low, s.top, y));
        void Band(System.Func<int, int, Vector3> at, int count, System.Func<int, int, float> row, float deep)
        {
            int start = points.Count;
            for (int i = 0; i < columns; i++)
                for (int j = 0; j < count; j++)
                {
                    var p = at(i, j);
                    points.Add(p - middle);
                    paint.Add(p);
                    uv.Add(new Vector2(p.x, row(i, j)));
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
        bool topOfSlab = b.y1 >= s.top - 0.1f;
        Band((i, j) => front[i, j], n, (i, j) => rowOf(front[i, j].y), 0f);
        Band((i, j) => j == 0 ? front[i, n - 1] : back[i, n - 1], 2, (i, j) => topOfSlab ? IceWall.SnowRow + 1f : 8f, topOfSlab ? 0f : 12f);
        Band((i, j) => back[i, n - 1 - j], n, (i, j) => 8f, 12f);
        Band((i, j) => j == 0 ? back[i, 0] : front[i, 0], 2, (i, j) => 6f, 12f);
        for (int side = 0; side < 2; side++)
        {
            int i = side == 0 ? 0 : columns - 1, start = points.Count;
            for (int j = 0; j < n; j++) { points.Add(front[i, j] - middle); paint.Add(front[i, j]); uv.Add(new Vector2(front[i, j].x, 8f)); look.Add(new Vector2(12f, shades[i])); }
            for (int j = n - 1; j >= 0; j--) { points.Add(back[i, j] - middle); paint.Add(back[i, j]); uv.Add(new Vector2(back[i, j].x, 8f)); look.Add(new Vector2(12f, shades[i])); }
            for (int k = 1; k + 1 < 2 * n; k++)
            {
                if (side == 0) { tris.Add(start); tris.Add(start + k + 1); tris.Add(start + k); }
                else { tris.Add(start); tris.Add(start + k); tris.Add(start + k + 1); }
            }
        }
        var facets = new List<int>(tris.Count);
        var fp = new List<Vector3>(tris.Count);
        var fpaint = new List<Vector3>(tris.Count);
        var fuv = new List<Vector2>(tris.Count);
        var flook = new List<Vector2>(tris.Count);
        foreach (int t in tris)
        {
            facets.Add(fp.Count);
            fp.Add(points[t]);
            fpaint.Add(paint[t]);
            fuv.Add(uv[t]);
            flook.Add(look[t]);
        }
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

    static float OutwardAt(float[] outward, float[] up, float y)
    {
        int top = IceWall.FaceRowsTop;
        for (int row = 2; row < top; row++)
            if (y <= up[row + 1]) return Mathf.Lerp(outward[row], outward[row + 1], Mathf.InverseLerp(up[row], up[row + 1], y));
        return outward[top];
    }

    void Clear()
    {
        foreach (var s in shown.Values) Drop(s);
        shown.Clear();
        Nearest = null;
        lookedAt = double.NaN;
    }
}
