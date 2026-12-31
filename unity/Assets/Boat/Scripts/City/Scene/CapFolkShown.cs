using System.Collections.Generic;
using UnityEngine;

// The town in the caps' people drawn (CapTown.Folk, CapPerson): those who stand, sit and work as one mesh, and each of those who walk (CapStroll) as twelve steps of one stride, the step shown by how far they have gone; all in one material coloured from a small palette. In play it walks them by the game's clock, one who meets the player waits till they have passed, and those who stand cannot be walked through; a film asks for any moment by Step, and leaves out those who would come too near its eye. With -city-clothes none of these meshes is made: everybody is handed each frame to TownDressed, in the caps' own clothes.
public class CapFolkShown : MonoBehaviour
{
    static Material cloth;

    sealed class Walker
    {
        public CapStroll stroll;
        public Transform at;
        public MeshFilter shown;
        public Mesh[] steps;
        public float waited, gone;
        public Vector3 heads;
    }

    public const string Clothes = "cap";
    TownDressed dressed;

    const float Solid = 0.2f, Tall = 1.6f, Low = 1.15f, Small = 0.72f;

    readonly List<Walker> walkers = new();
    readonly List<(List<CapFolk> party, GameObject at)> parties = new();
    readonly List<Object> made = new();
    FolkSolid solid;

    public int Walking => walkers.Count;

    public static CapFolkShown Of(Transform parent, string name, IEnumerable<CapFolk> folk, IReadOnlyList<Vector4> eyes = null)
    {
        var shown = In(parent, name);
        foreach (var _ in shown.Laying(new CapFolkMade(folk, eyes))) { }
        return shown;
    }

    public static CapFolkShown In(Transform parent, string name)
    {
        var shown = new GameObject(name).AddComponent<CapFolkShown>();
        shown.transform.SetParent(parent, false);
        return shown;
    }

    public IEnumerable<int> Laying(CapFolkMade folk)
    {
        foreach (var (party, laid) in folk.parties)
        {
            var at = Stood("Those who stand", out var all);
            if (!CityWardrobe.On) all.sharedMesh = Meshed(laid);
            foreach (var f in party)
            {
                var c = all.gameObject.AddComponent<CapsuleCollider>();
                c.radius = Solid;
                c.height = High(f);
                c.center = f.at + Vector3.up * (c.height * 0.5f);
            }
            parties.Add((party, at.gameObject));
        }
        Stand();
        foreach (var f in folk.walkers)
        {
            var w = new Walker { stroll = f.stroll, at = Stood(f.stroll.folk.child ? "A child walking" : "Somebody walking", out var filter), shown = filter, steps = new Mesh[CapFolkMade.Phases] };
            for (int k = 0; k < w.steps.Length && !CityWardrobe.On; k++) w.steps[k] = Meshed(f.steps[k]);
            walkers.Add(w);
            yield return walkers.Count;
        }
        Step(0f);
        if (CityWardrobe.On) Dress();
    }

    void Dress()
    {
        var standing = new List<FolkAsked>();
        foreach (var (party, _) in parties)
            foreach (var f in party) standing.Add(Asked(f, false));
        dressed = TownDressed.For(Clothes, this, standing);
    }

    static PlacePerson Placed(CapFolk f) => new(f.at, f.turn, System.Enum.Parse<PlacePose>(f.pose.ToString()), f.number, TownDress.Tall(f.child, f.number));

    static FolkAsked Asked(CapFolk f, bool walks) => TownDress.Asked(Placed(f), wears: null, walks, f.number * 2 + (walks ? 1 : 0));

    void AskDressed()
    {
        foreach (var (party, at) in parties)
            if (at.activeSelf)
                foreach (var f in party) Ask(Asked(f, false), null);
        foreach (var w in walkers)
        {
            if (!w.at.gameObject.activeSelf) continue;
            var one = Asked(w.stroll.folk, true);
            one.gone = w.gone;
            Ask(one, w.at);
        }
    }

    void Ask(FolkAsked one, Transform on)
    {
        var ahead = on != null ? on.forward : transform.TransformDirection(new Vector3(one.heading.x, 0f, one.heading.y));
        (one.at, one.heading) = (on != null ? on.position : transform.TransformPoint(one.at), new Vector2(ahead.x, ahead.z));
        dressed.Ask(one, null);
    }

    static float High(CapFolk f) => (f.pose == CapPose.Sit ? Low : Tall) * (f.child ? Small : 1f);

    void Stand()
    {
        solid ??= new FolkSolid(this);
        solid.NobodyStands();
        foreach (var (party, at) in parties)
            if (at.activeSelf)
                foreach (var f in party) solid.Stands(f.at, High(f), f.child);
    }

    public void At(float hour, Transform eye, bool atOnce)
    {
        bool changed = false;
        Vector3 from = eye != null ? transform.InverseTransformPoint(eye.position) : Vector3.zero, looks = eye != null ? transform.InverseTransformDirection(eye.forward) : Vector3.forward;
        foreach (var (party, at) in parties)
        {
            bool out_ = CapNights.PartyOut(party, hour);
            if (out_ == at.activeSelf || !atOnce && eye != null && !party.TrueForAll(f => CapNights.MayChange(f.at, from, looks))) continue;
            at.SetActive(out_);
            changed = true;
        }
        foreach (var w in walkers)
        {
            bool out_ = CapNights.Out(w.stroll.folk, hour);
            if (out_ != w.at.gameObject.activeSelf && (atOnce || eye == null || CapNights.MayChange(w.at.localPosition, from, looks))) w.at.gameObject.SetActive(out_);
        }
        if (changed) Stand();
    }

    Transform Stood(string name, out MeshFilter filter)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        go.GetComponent<MeshRenderer>().sharedMaterial = Cloth();
        filter = go.GetComponent<MeshFilter>();
        return go.transform;
    }

    Mesh Meshed(CapFolkLaid laid)
    {
        var m = new Mesh { name = "Folk", indexFormat = laid.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        m.SetVertices(laid.vertices);
        m.SetNormals(laid.normals);
        m.SetUVs(0, laid.uvs);
        m.SetTriangles(laid.triangles, 0);
        m.RecalculateBounds();
        made.Add(m);
        return m;
    }

    public static Material Cloth()
    {
        if (cloth != null) return cloth;
        var palette = new Texture2D(CapFolkLaid.Looks.Length, 1, TextureFormat.RGBA32, false) { name = "The folk's colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        for (int i = 0; i < palette.width; i++) palette.SetPixel(i, 0, CapFolkLaid.ColourAt(i));
        palette.Apply(false);
        return cloth = StandInLooks.Paletted(KitDrawn.Paint(KitLook.Cloth), palette, "Folk");
    }

    public void Step(float seconds, Vector3? past = null)
    {
        foreach (var w in walkers)
        {
            if (!w.at.gameObject.activeSelf) continue;
            if (past is { } by) w.waited += GameClock.Step * (1f - FolkManners.GoesOn(w.at.localPosition, new Vector2(w.heads.x, w.heads.z), 1f, by));
            var (at, turn, step) = CapFolkAside.Of(w.stroll, seconds - w.waited);
            w.heads = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            w.at.localPosition = at;
            w.at.localRotation = Quaternion.Euler(0f, turn, 0f);
            w.gone = step / (2f * Mathf.PI) * 4f * CapPerson.Stride(w.stroll.folk);
            if (w.steps[0] != null) w.shown.sharedMesh = w.steps[Mathf.FloorToInt(Mathf.Repeat(step / (2f * Mathf.PI), 1f) * w.steps.Length) % w.steps.Length];
        }
    }

    void Update()
    {
        using var cost = Cost.Of("CapFolkShown.Update");
        Vector3? past = Crews.Here is { } here ? transform.InverseTransformPoint(here.transform.position) : null;
        Step(GameClock.Time, past);
        solid ??= new FolkSolid(this);
        solid.Begin(transform, past);
        foreach (var w in walkers)
            if (w.at.gameObject.activeSelf) solid.Walks(w.at, past, w.stroll.folk.child ? Tall * Small : Tall, w.stroll.folk.child);
        solid.End();
        if (dressed != null) AskDressed();
    }

    void OnDisable() => solid?.Gone();

    void OnDestroy()
    {
        foreach (var o in made) if (o != null) DestroyImmediate(o);
    }
}
