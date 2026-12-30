using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The people of a kept town at one hour drawn (TownFolkMade): those who stand, sit and work as one mesh, and each who walks (TownStroll) as twelve steps of one stride, the step shown by how far they have gone; everybody of one dress shares its twelve meshes. All in one material, coloured from the hour's own small palette. Whoever stands is met by a body, and a walker waits for the one player in their way. Where people talk (Talks), whoever is spoken with is lifted out of the one mesh and drawn alone, turned to who they speak with and, if asked, with a hand held out, and laid back into it afterwards; one who walks stands still meanwhile. Where a place says who may throw a shade (shades), nobody does until Shade has asked it. In a town with a wardrobe (TownFolkMade.dressed) nothing is drawn here: everybody is handed each frame to TownDressed, at their own act and in their own clothes, and whoever is spoken with turns and talks; when they come, go and run from the rain is TownMoment's to say.
public sealed class TownFolkShown : MonoBehaviour
{
    sealed class Walker
    {
        public TownStroll stroll;
        public Transform at;
        public MeshFilter shown;
        public Mesh[] steps;
        public float waited;
        public Vector3 heads;
        public float? turned;
        public float gone;
    }

    sealed class Standing
    {
        public float turn;
        public float? wants;
        public bool gives;
    }

    sealed class Lifted
    {
        public Transform at;
        public MeshFilter shown;
        public Mesh own, handOut;
        public PlacePerson who;
        public float turn;
        public float? wants;
        public bool gives;
    }

    const float TurnRate = 190f, Together = 0.25f;

    const float Round = 0.2f, Sitting = 1.15f;

    readonly List<Walker> walkers = new();
    readonly List<Object> made = new();
    readonly Dictionary<int, Lifted> lifted = new();
    readonly List<int> laidBack = new();
    readonly List<MeshRenderer> bodies = new();
    readonly Dictionary<int, Standing> turning = new();
    TownFolkMade folk;
    TownDressed dressed;
    System.Func<PlacePerson, bool, int> ids;
    Mesh all;
    FolkSolid solid;
    Material cloth;

    public System.Func<Bounds, bool> shades;

    public void Feet(List<Vector3> into, List<Vector3> heading)
    {
        foreach (var w in walkers)
        {
            into.Add(w.at.position);
            heading.Add(w.heads);
        }
    }

    public void Stands(TownStoodOne[] into)
    {
        if (folk == null || !gameObject.activeInHierarchy) return;
        for (int i = 0; i < folk.standing.Length; i++)
            if (folk.standing[i] is var p && ids(p, false) is var id && id >= 0 && id < into.Length)
            {
                if (dressed != null && i < moments.Count && moments[i].stage != TownStage.There)
                {
                    var m = moments[i];
                    into[id] = new TownStoodOne { here = m.shown > 0.5f && m.stage == TownStage.Waits, at = transform.TransformPoint(m.at), turn = m.turn, pose = PlacePose.Stand, tall = p.tall };
                    continue;
                }
                into[id] = new TownStoodOne { here = true, at = transform.TransformPoint(p.at), turn = lifted.TryGetValue(id, out var one) ? one.turn : turning.TryGetValue(id, out var own) ? own.turn : p.turn, pose = p.pose, tall = p.tall };
            }
        foreach (var w in walkers)
            if (w.stroll.person.who is var p && ids(p, true) is var id && id >= 0 && id < into.Length) into[id] = new TownStoodOne { here = true, at = w.at.position, turn = w.at.localEulerAngles.y, pose = p.pose, tall = p.tall, walks = true };
    }

    public void Turns(int id, float? toward, bool handOut)
    {
        foreach (var w in walkers)
            if (ids != null && ids(w.stroll.person.who, true) == id) w.turned = toward;
        if (dressed != null)
        {
            TurnsDressed(id, toward, handOut);
            return;
        }
        if (!lifted.TryGetValue(id, out var one))
        {
            if (toward == null || folk == null) return;
            int k = folk.from.FindIndex(f => ids(f.who, false) == id);
            if (k < 0 || !TownFolkMade.Upright(folk.from[k].who)) return;
            one = new Lifted { who = folk.from[k].who, own = Meshed(folk.Own(k)), handOut = folk.handsOut.TryGetValue(folk.from[k].who.number, out var hand) ? Meshed(hand) : null };
            one.turn = one.who.turn;
            one.at = Stood("Somebody spoken with", out one.shown);
            one.at.localPosition = one.who.at;
            lifted[id] = one;
            all.SetTriangles(Left(), 0, false);
        }
        (one.wants, one.gives) = (toward, handOut && toward != null);
    }

    void TurnsDressed(int id, float? toward, bool handOut)
    {
        if (!turning.TryGetValue(id, out var own))
        {
            int k = toward == null ? -1 : System.Array.FindIndex(folk.standing, p => ids(p, false) == id);
            if (k < 0 || !TownFolkMade.Upright(folk.standing[k])) return;
            turning[id] = own = new Standing { turn = folk.standing[k].turn };
        }
        (own.wants, own.gives) = (toward, handOut && toward != null);
    }

    void AskDressed()
    {
        double world = GameClock.World;
        var middle = transform.TransformPoint(folk.middle);
        Vector3? near = Crews.Here is { } here ? here.transform.position : null;
        var air = TownDressed.Weather;
        var rain = air.rains?.Invoke(middle) ?? RainOver.None;
        float hour = air.hour?.Invoke(middle) ?? 12f, now = Seconds(hour);
        moments.Clear();
        for (int i = 0; i < folk.those.Length; i++)
        {
            var stood = folk.those[i];
            var p = stood.who;
            var m = TownMoment.Of(stood, world, now, Seconds, rain);
            moments.Add(m);
            if (Blocks(i) is { } block && block.enabled != (m.stage == TownStage.There)) block.enabled = m.stage == TownStage.There;
            if (m.shown <= 0f) continue;
            solid.Body(transform.TransformPoint(m.at), near, m.stage == TownStage.There && TownFolkMade.Low(p) ? Sitting * p.tall / PlacePerson.Grown : p.tall, p.Young);
            var one = TownDress.At(TownDress.Asked(p, TownFolkMade.Wears(folk.place, stood), false, TownDress.Who(p, false)), m, stood, world, hour);
            if (m.stage != TownStage.There)
            {
                Asks(one, transform.TransformPoint(m.at), m.turn, m.shown);
                continue;
            }
            float turn = p.turn;
            if (turning.Count > 0 && ids(p, false) is var id && turning.TryGetValue(id, out var own))
            {
                turn = own.turn = Mathf.MoveTowardsAngle(own.turn, own.wants ?? p.turn, TurnRate * GameClock.Step);
                if (own.wants != null) one.act = TownDress.Spoken(own.gives);
                else if (Mathf.Abs(Mathf.DeltaAngle(turn, p.turn)) < 0.5f) turning.Remove(id);
            }
            Asks(one, transform.TransformPoint(one.at), turn, m.shown);
        }
        foreach (var w in walkers)
        {
            var p = w.stroll.person.who;
            float shown = TownMoment.Of(w.stroll.person, world, now, Seconds, RainOver.None).shown;
            if (shown <= 0f) continue;
            var one = TownDress.Asked(p, TownFolkMade.Wears(folk.place, w.stroll.person), true, TownDress.Who(p, true));
            if (w.turned != null) (one.pace, one.act) = (0f, TownDress.Spoken(false));
            one.gone = w.gone;
            Asks(one, w.at.position, w.at.localEulerAngles.y, shown);
        }
    }

    static float Seconds(float hour) => TownDressed.Weather.seconds?.Invoke(hour) ?? hour * (float)(GameDay.Seconds / 24.0);

    readonly List<CapsuleCollider> blocks = new();
    readonly List<TownMoment> moments = new();

    CapsuleCollider Blocks(int i) => i < blocks.Count ? blocks[i] : null;

    void Asks(FolkAsked one, Vector3 at, float turn, float shown)
    {
        float a = (turn + transform.eulerAngles.y) * Mathf.Deg2Rad;
        (one.at, one.heading) = (at, new Vector2(Mathf.Sin(a), Mathf.Cos(a)));
        dressed.Ask(one, shades, shown);
    }

    List<int> Left()
    {
        var out_ = new HashSet<int>();
        foreach (var one in lifted.Values) out_.Add(one.who.number);
        return folk.Without(out_);
    }

    void Turned(float dt)
    {
        laidBack.Clear();
        foreach (var (number, one) in lifted)
        {
            float want = one.wants ?? one.who.turn;
            one.turn = Mathf.MoveTowardsAngle(one.turn, want, TurnRate * dt);
            one.at.localRotation = Quaternion.Euler(0f, one.turn, 0f);
            one.shown.sharedMesh = one.gives && one.handOut != null ? one.handOut : one.own;
            if (one.wants == null && Mathf.Abs(Mathf.DeltaAngle(one.turn, want)) < 0.5f) laidBack.Add(number);
        }
        LayBack();
    }

    void LayBack()
    {
        if (laidBack.Count == 0) return;
        foreach (int number in laidBack)
        {
            var one = lifted[number];
            lifted.Remove(number);
            foreach (var m in new[] { one.own, one.handOut })
                if (m != null && made.Remove(m)) Destroy(m);
            bodies.Remove(one.at.GetComponent<MeshRenderer>());
            Destroy(one.at.gameObject);
        }
        all.SetTriangles(Left(), 0, false);
    }

    public IEnumerable<int> Laying(TownFolkMade folk, System.Func<PlacePerson, bool, int> ids = null)
    {
        bool talks = ids != null;
        this.ids = ids ?? ((p, _) => p.number);
        this.folk = folk;
        if (folk.dressed)
        {
            var stands = new List<FolkAsked>();
            if (folk.standing.Length > 0) Solids(folk, new GameObject("Those who stand").transform);
            foreach (var p in folk.those) stands.Add(TownDress.Asked(p.who, TownFolkMade.Wears(folk.place, p), false, TownDress.Who(p.who, false)));
            foreach (var stroll in folk.strolls)
            {
                var at = new GameObject(stroll.person.who.Young ? "A child walking" : "Somebody walking").transform;
                at.SetParent(transform, false);
                walkers.Add(new Walker { stroll = stroll, at = at });
            }
            dressed = TownDressed.For(TownDress.Of(folk.place.key), this, stands);
            Step((float)GameClock.Now, null);
            yield return walkers.Count;
            yield break;
        }
        var palette = new Texture2D(Mathf.Max(1, folk.palette.Count), 1, TextureFormat.RGBA32, false) { name = "The folk's colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        for (int i = 0; i < folk.palette.Count; i++) palette.SetPixel(i, 0, folk.palette[i]);
        palette.Apply(false);
        made.Add(palette);
        cloth = StandInLooks.Paletted(KitDrawn.Paint(KitLook.Cloth), palette, "Folk");
        made.Add(cloth);
        if (folk.still.triangles.Count > 0)
        {
            Stood("Those who stand", out var all);
            all.sharedMesh = this.all = Meshed(folk.still, talks);
            Solids(folk, all.transform);
        }
        yield return 0;
        var strides = new Dictionary<TownFolkMade.Shape[], Mesh[]>();
        foreach (var (stroll, steps) in folk.walkers)
        {
            if (!strides.TryGetValue(steps, out var meshes))
            {
                strides[steps] = meshes = new Mesh[steps.Length];
                for (int k = 0; k < meshes.Length; k++) meshes[k] = Meshed(steps[k]);
            }
            walkers.Add(new Walker { stroll = stroll, at = Stood(stroll.person.who.Young ? "A child walking" : "Somebody walking", out var filter), shown = filter, steps = meshes });
            yield return walkers.Count;
        }
        Step((float)GameClock.Now, null);
    }

    void Solids(TownFolkMade folk, Transform on)
    {
        if (on.parent != transform) on.SetParent(transform, false);
        foreach (var p in folk.standing)
        {
            var c = on.gameObject.AddComponent<CapsuleCollider>();
            blocks.Add(c);
            c.radius = Round;
            c.height = TownFolkMade.Low(p) ? Sitting * p.tall / PlacePerson.Grown : p.tall;
            c.center = p.at + Vector3.up * (c.height * 0.5f);
            if (!folk.dressed) (solid ??= new FolkSolid(this)).Stands(p.at, c.height, p.tall < PlacePerson.Grown * 0.85f);
        }
    }

    Transform Stood(string name, out MeshFilter filter)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        var body = go.GetComponent<MeshRenderer>();
        body.sharedMaterial = cloth;
        if (shades != null) body.shadowCastingMode = ShadowCastingMode.Off;
        bodies.Add(body);
        filter = go.GetComponent<MeshFilter>();
        return go.transform;
    }

    public void Shade()
    {
        foreach (var body in bodies)
        {
            var mode = shades(body.bounds) ? ShadowCastingMode.On : ShadowCastingMode.Off;
            if (body.shadowCastingMode != mode) body.shadowCastingMode = mode;
        }
    }

    Mesh Meshed(TownFolkMade.Shape shape, bool changes = false)
    {
        var m = new Mesh { name = "Folk", indexFormat = shape.vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        m.SetVertices(shape.vertices);
        m.SetNormals(shape.normals);
        m.SetUVs(0, shape.uvs);
        m.SetTriangles(shape.triangles, 0);
        m.RecalculateBounds();
        m.UploadMeshData(!changes);
        made.Add(m);
        return m;
    }

    void Step(float seconds, Vector3? past)
    {
        foreach (var w in walkers)
        {
            if (w.turned is { } toward)
            {
                w.waited += GameClock.Step;
                w.at.localRotation = Quaternion.Euler(0f, Mathf.MoveTowardsAngle(w.at.localEulerAngles.y, toward, TurnRate * GameClock.Step), 0f);
                if (w.steps != null) w.shown.sharedMesh = w.steps[Mathf.RoundToInt(Together * w.steps.Length) % w.steps.Length];
                continue;
            }
            if (past is { } by) w.waited += GameClock.Step * (1f - FolkManners.GoesOn(w.at.localPosition, new Vector2(w.heads.x, w.heads.z), 1f, by));
            var (at, turn, step) = w.stroll.At(seconds - w.waited);
            w.heads = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            w.at.localPosition = at;
            w.at.localRotation = Quaternion.Euler(0f, turn, 0f);
            w.gone = step / (2f * Mathf.PI) * w.stroll.cycle;
            if (w.steps != null) w.shown.sharedMesh = w.steps[Mathf.FloorToInt(Mathf.Repeat(step / (2f * Mathf.PI), 1f) * w.steps.Length) % w.steps.Length];
        }
    }

    void Update()
    {
        using var cost = Cost.Of("TownFolkShown.Update");
        Vector3? past = Crews.Here is { } here ? transform.InverseTransformPoint(here.transform.position) : null;
        Step((float)GameClock.Now, past);
        if (lifted.Count > 0) Turned(GameClock.Step);
        solid ??= new FolkSolid(this);
        solid.Begin(transform, past);
        foreach (var w in walkers) solid.Walks(w.at, past, w.stroll.person.who.Young ? 1.3f : PlacePerson.Grown, w.stroll.person.who.Young);
        if (dressed != null) AskDressed();
        solid.End();
    }

    void OnDisable()
    {
        solid?.Gone();
        foreach (var w in walkers) w.turned = null;
        turning.Clear();
        laidBack.Clear();
        laidBack.AddRange(lifted.Keys);
        LayBack();
    }

    void OnDestroy() => Gone();

    public void Gone()
    {
        if (dressed != null) dressed.Leaves(this);
        dressed = null;
        foreach (var o in made) if (o != null) Destroy(o);
        made.Clear();
    }
}
