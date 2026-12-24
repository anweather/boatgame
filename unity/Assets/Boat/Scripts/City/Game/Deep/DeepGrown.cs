using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What grows and lies in the city under the sea, drawn many at a time (brief 361): each frame the boxes in sight are gone through, each thing taken near, far or as a speck by its size and distance (DeepPicked), and every shape's lot handed over in handfuls with its colours, leans and lights.
public sealed class DeepGrown
{
    public const string Look = "Deep/Growth";
    const int Most = 340;
    const float BoxWider = 1.5f, KelpOver = 7f;

    static readonly int KindId = Shader.PropertyToID("_DeepKind"), FormId = Shader.PropertyToID("_DeepForm"), ColourId = Shader.PropertyToID("_DeepColour"), LightId = Shader.PropertyToID("_DeepLight"), LeanId = Shader.PropertyToID("_DeepLean");

    sealed class Handful
    {
        public readonly Matrix4x4[] at = new Matrix4x4[Most];
        public readonly Vector4[] colour = new Vector4[Most], light = new Vector4[Most], lean = new Vector4[Most];
        public readonly MaterialPropertyBlock block = new();
        public Mesh mesh;
        public DeepWithin within;
        public float round;
        public int many;
    }

    sealed class Lot
    {
        public DeepThings things;
        public Matrix4x4[] stood;
        public bool kelp;
        public float big;
        public readonly Handful[] levels = { new(), new(), new() };
    }

    readonly DeepKept kept;
    readonly List<Lot> lots = new();
    readonly Dictionary<string, Lot> lotOf = new();
    readonly List<Mesh> made = new();
    readonly Plane[] sides = new Plane[6];
    Matrix4x4 place;
    bool low;
    RenderParams near, far;

    public int Drawn { get; private set; }

    public DeepGrown(DeepKept kept) => this.kept = kept;

    public IEnumerable<int> Laying(DeepOpened opened, Transform on, int layer)
    {
        place = on.localToWorldMatrix;
        var look = Resources.Load<Material>(Look);
        near = new RenderParams(look) { layer = layer, receiveShadows = true, shadowCastingMode = ShadowCastingMode.On };
        far = new RenderParams(look) { layer = layer, receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off };
        foreach (var (name, fine, plain, speck) in opened.shapes)
        {
            int i = System.Array.FindIndex(kept.things, s => s.shape == name);
            var t = i < 0 ? new DeepThings { shape = name } : kept.things[i];
            var lot = new Lot { things = t, stood = i < 0 ? null : opened.stood[i], kelp = DeepPicked.Kelp(t.shape), big = DeepPicked.Big(t.shape) };
            for (int k = 0; k < 3; k++)
            {
                var shape = k == 0 ? fine : k == 1 ? plain : speck;
                lot.levels[k].mesh = Meshed(shape);
                lot.levels[k].round = DeepPicked.Round(shape.at);
                lot.levels[k].block.SetFloat(KindId, DeepPicked.Kind(t.shape));
                lot.levels[k].block.SetFloat(FormId, DeepPicked.Form(t.shape));
            }
            lots.Add(lot);
            lotOf[name] = lot;
            yield return i;
        }
    }

    Mesh Meshed(DeepShape s)
    {
        var m = new Mesh { name = "Deep, small" };
        m.SetVertices(s.at);
        m.SetNormals(s.out_);
        m.SetColors(s.tint);
        m.SetTriangles(s.faces, 0);
        m.UploadMeshData(true);
        made.Add(m);
        return m;
    }

    public void Draw(Camera cam, Vector3 eye, List<DeepExtra> held)
    {
        GeometryUtility.CalculateFrustumPlanes(cam, sides);
        int box = kept.BoxOf(eye);
        Drawn = 0;
        low = Settings.LowDetail;
        foreach (var e in held)
        {
            var lot = lotOf[e.shape];
            bool near = !DeepPicked.Swims(e.shape) || Vector3.Distance(e.one.at, eye) < StandIns.To(DeepPicked.Thing, low);
            Puts(lot, near ? DeepPicked.Near : DeepPicked.Farther, place * e.stood, e.one);
        }
        foreach (var lot in lots)
        {
            for (int b = 0; b < lot.things.boxes.Length; b++)
                if (InSight(box, lot.things.boxes[b], lot, eye)) Picks(lot, b, eye);
            for (int k = 0; k < 3; k++) Hands(lot, k);
        }
    }

    bool InSight(int box, int other, Lot lot, Vector3 eye)
    {
        if (!kept.Sees(box, other)) return false;
        var lo = kept.sightLo + new Vector3(other % kept.sx, other / kept.sx % kept.sy, other / kept.sx / kept.sy) * DeepSight.Box - Vector3.one * BoxWider;
        var hi = lo + Vector3.one * (DeepSight.Box + 2f * BoxWider) + (lot.kelp ? Vector3.up * KelpOver : Vector3.zero);
        if (DeepPicked.Off(eye, lo, hi) > DeepPicked.BoxTo(lot.big)) return false;
        Vector3 a = place.MultiplyPoint3x4(lo), b = place.MultiplyPoint3x4(hi);
        var bounds = new Bounds();
        bounds.SetMinMax(Vector3.Min(a, b), Vector3.Max(a, b));
        return GeometryUtility.TestPlanesAABB(sides, bounds);
    }

    void Picks(Lot lot, int b, Vector3 eye)
    {
        var ones = lot.things.ones;
        for (int i = lot.things.firsts[b]; i < lot.things.firsts[b + 1]; i++)
        {
            ref var o = ref ones[i];
            int level = DeepPicked.Level(new Vector3(o.at.x - eye.x, o.at.y - eye.y, o.at.z - eye.z), o.at.w, i, lot.kelp, lot.big, low);
            if (level == DeepPicked.Not) continue;
            Puts(lot, level, place * lot.stood[i], o);
        }
    }

    void Puts(Lot lot, int level, Matrix4x4 stood, in DeepOne o)
    {
        var to = lot.levels[level];
        Vector3 at = stood.GetColumn(3);
        if (lot.kelp && to.within.Apart(at, DeepPicked.KelpApart)) Hands(lot, level);
        to.within.Take(at, DeepPicked.Reaches(to.round, o.at.w, lot.kelp));
        to.at[to.many] = stood;
        to.colour[to.many] = o.colour;
        to.light[to.many] = o.light;
        to.lean[to.many] = o.lean;
        if (++to.many == Most) Hands(lot, level);
    }

    void Hands(Lot lot, int level)
    {
        var h = lot.levels[level];
        if (h.many == 0) return;
        h.block.SetVectorArray(ColourId, h.colour);
        h.block.SetVectorArray(LightId, h.light);
        h.block.SetVectorArray(LeanId, h.lean);
        var how = level == DeepPicked.Near || lot.kelp ? near : far;
        how.matProps = h.block;
        how.worldBounds = new Bounds(h.within.Middle, h.within.Size);
        DrawsTold.Tell("the deep's growth", how, h.mesh, 0, h.many);
        Graphics.RenderMeshInstanced(how, h.mesh, 0, h.at, h.many);
        Drawn += h.many;
        h.many = 0;
        h.within.Clear();
    }

    public void Gone()
    {
        foreach (var m in made) if (m != null) Object.Destroy(m);
    }
}
