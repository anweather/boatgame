using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The city's people drawn in its scene (C57, from K33's crowd through CityFaces.People): once the city is laid its crowd is made on a worker; each frame the nearest out of doors within Reach of the view (at most Most, the Debug page's "People drawn" row, kept between starts) are drawn instanced from PeopleShapes, each at its place on the ground turned to its heading, sized to its person (a child small, the old stooped and white-haired), posed by what it is doing (a stride's frame by the metres walked, at work its trade's motion, sitting on a bench or the ground, a child at play hopping), its carried thing at its hand, its skin and kelp cloth one of two each; the far shape past PeopleShapes.FarFrom; a figure within Clear of the player steps aside, so none stands in the player's way (none is solid). Nothing is sent: each machine draws the same from the seed and the game's time. Every SaysEvery it logs one person's place at a fixed instant (CITY CROWD), for two machines to be compared.
public class CityPeople : MonoBehaviour
{
    public const float Reach = 150f, Clear = 0.9f, SaysEvery = 10f, Over = 0.04f, HopHigh = 0.12f, Stride = 1.35f;
    public const string MostKey = "city.people.most";
    public static readonly int[] Steps = { 0, 40, 80, 120, 200, 300 };
    public const int MostByDefault = 120;

    public static int Most
    {
        get => PlayerPrefs.GetInt(MostKey, MostByDefault);
        set => PlayerPrefs.SetInt(MostKey, value);
    }

    public int shown, near, far;
    public string lastSaid = "";

    CityScene scene;
    readonly List<CityFigure> figures = new();
    public IReadOnlyList<CityFigure> Figures => figures;
    Mesh farMesh;
    readonly Dictionary<(PeopleShapes.Frame, int, bool), Mesh> meshes = new();
    readonly Dictionary<PeopleShapes.Thing, Mesh> things = new();
    Material[][] skins, cloths;
    Material dark, bone, darkOld;
    readonly Dictionary<(Mesh, int), List<Matrix4x4>> batches = new();
    readonly Matrix4x4[] block = new Matrix4x4[1023];
    float nextSay;

    void OnEnable()
    {
        MenuRows.Debug.Remove(Row);
        MenuRows.Debug.Add(Row);
    }

    void OnDisable() => MenuRows.Debug.Remove(Row);

    static (string, System.Action) Row()
    {
        int most = Most, next = Steps[0];
        for (int i = 0; i < Steps.Length; i++)
            if (Steps[i] > most) { next = Steps[i]; break; }
        return ("People drawn in the city: " + most + " (press for " + next + ")", () => Most = next);
    }

    public void Begin(CityScene city)
    {
        scene = city;
        var plan = city.Plan;
        CityFaces.People?.Prepare(plan, city.seed, CityFaces.Islands != null ? CityFaces.Islands.Key : 0);
        Materials();
        farMesh = PeopleShapes.Far("Person far");
    }

    static Material Plain(string look, Color colour)
    {
        var from = KitDrawn.Material(look);
        if (from == null) return null;
        var m = new Material(from) { name = "Person " + look, enableInstancing = true };
        m.SetTexture("_BaseMap", null);
        m.SetColor("_BaseColor", colour);
        return m;
    }

    static Material Textured(string look)
    {
        var from = KitDrawn.Material(look);
        if (from == null) return null;
        return new Material(from) { name = "Person " + look, enableInstancing = true };
    }

    void Materials()
    {
        skins = new[] { new[] { Plain("bone.vertebra", new Color(0.55f, 0.38f, 0.26f)) }, new[] { Plain("bone.vertebra", new Color(0.36f, 0.24f, 0.16f)) } };
        var kelp = Textured("bone.kelp");
        var deep = Textured("bone.kelp");
        if (deep != null) deep.SetColor("_BaseColor", deep.GetColor("_BaseColor") * 0.7f);
        cloths = new[] { new[] { kelp }, new[] { deep } };
        dark = Plain("bone.baleen", new Color(0.09f, 0.08f, 0.075f));
        bone = Plain("bone.vertebra", new Color(0.86f, 0.84f, 0.76f));
        darkOld = dark;
    }

    Mesh MeshOf(PeopleShapes.Frame frame, int step, bool stooped)
    {
        var key = (frame, step, stooped);
        if (meshes.TryGetValue(key, out var m)) return m;
        int steps = frame == PeopleShapes.Frame.Walk || frame == PeopleShapes.Frame.Carry ? PeopleShapes.WalkFrames : frame == PeopleShapes.Frame.Play ? PeopleShapes.PlayFrames : frame == PeopleShapes.Frame.Work ? PeopleShapes.WorkFrames * 2 : 1;
        m = PeopleShapes.Figure(frame, (float)step / steps, stooped, "Person " + frame + " " + step + (stooped ? " old" : ""));
        meshes[key] = m;
        return m;
    }

    Mesh ThingOf(PeopleShapes.Thing t)
    {
        if (!things.TryGetValue(t, out var m)) things[t] = m = PeopleShapes.ThingMesh(t);
        return m;
    }

    public int InView(Camera cam)
    {
        if (cam == null || scene == null) return 0;
        int n = 0;
        foreach (var f in figures)
        {
            var w = scene.World(new Vector3(f.at.x, scene.GroundLocal(f.at) + f.tall * 0.6f, f.at.y));
            var v = cam.WorldToViewportPoint(w);
            if (v.z > 0f && v.x >= 0f && v.x <= 1f && v.y >= 0f && v.y <= 1f) n++;
        }
        return n;
    }

    public static Vector2 Aside(Vector2 at, Vector2 player)
    {
        var d = at - player;
        float m = d.magnitude;
        if (m >= Clear) return at;
        var away = m > 1e-3f ? d / m : Vector2.right;
        return player + away * Clear;
    }

    void Update()
    {
        using var cost = Cost.Of("CityPeople.Update");
        var people = CityFaces.People;
        if (scene == null || people == null || !people.Ready || skins == null) return;
        var cam = Camera.main;
        if (cam == null) return;
        var eye3 = cam.transform.position - scene.World(Vector3.zero);
        var eye = new Vector2(eye3.x, eye3.z);
        var player = eye;
        people.Seen(eye, Reach, Most, figures);
        Say(people);
        foreach (var l in batches.Values) l.Clear();
        shown = figures.Count;
        near = far = 0;
        float now = GameClock.Time;
        foreach (var f in figures)
        {
            var at = Aside(f.at, player);
            float y = scene.GroundLocal(at) + Over;
            float dist = (at - eye).magnitude;
            var heading = f.heading.sqrMagnitude > 1e-6f ? f.heading : Vector2.up;
            var turn = Quaternion.LookRotation(new Vector3(heading.x, 0f, heading.y));
            bool old = f.age == CityAge.Old;
            var frame = PeopleShapes.Frame.Stand;
            int step = 0;
            float hop = 0f;
            switch (f.pose)
            {
                case CityPose.Walking:
                case CityPose.Carrying:
                    if (f.pace > 0.05f)
                    {
                        frame = f.pose == CityPose.Carrying ? PeopleShapes.Frame.Carry : PeopleShapes.Frame.Walk;
                        step = Mathf.FloorToInt(Mathf.Repeat(now * f.pace / (Stride * f.tall) + f.phase, 1f) * PeopleShapes.WalkFrames) % PeopleShapes.WalkFrames;
                    }
                    break;
                case CityPose.AtWork:
                    frame = PeopleShapes.Frame.Work;
                    step = Mathf.FloorToInt(Mathf.Repeat(now * 0.7f + f.phase, 1f) * PeopleShapes.WorkFrames * 2) % (PeopleShapes.WorkFrames * 2);
                    break;
                case CityPose.Sitting:
                    frame = f.onBench ? PeopleShapes.Frame.SitBench : PeopleShapes.Frame.SitGround;
                    break;
                case CityPose.Playing:
                    frame = PeopleShapes.Frame.Play;
                    float cyc = Mathf.Repeat(now * 1.6f + f.phase, 1f);
                    step = Mathf.FloorToInt(cyc * PeopleShapes.PlayFrames) % PeopleShapes.PlayFrames;
                    hop = Mathf.Abs(Mathf.Sin(cyc * Mathf.PI * 2f)) * HopHigh;
                    break;
                case CityPose.Buying:
                    frame = PeopleShapes.Frame.Buy;
                    break;
                case CityPose.Keeping:
                    frame = PeopleShapes.Frame.Keep;
                    break;
            }
            float s = f.tall;
            var where = scene.World(new Vector3(at.x, y + hop, at.y));
            var m = Matrix4x4.TRS(where, turn, new Vector3(s * f.broad, s, s * f.broad));
            int variant = f.skin * 2 + f.cloth + (old ? 4 : 0);
            if (dist > PeopleShapes.FarFrom)
            {
                Add(farMesh, variant, m);
                far++;
                continue;
            }
            near++;
            Add(MeshOf(frame, step, old), variant, m);
            var thing = f.pose == CityPose.Carrying ? PeopleShapes.ThingOf(f.thing) : PeopleShapes.Thing.None;
            if (thing != PeopleShapes.Thing.None)
            {
                var hand = PeopleShapes.HandOf(frame, (float)step / PeopleShapes.WalkFrames, old);
                Add(ThingOf(thing), variant, m * Matrix4x4.Translate(hand));
            }
        }
        Draw();
    }

    void Add(Mesh mesh, int variant, Matrix4x4 m)
    {
        if (!batches.TryGetValue((mesh, variant), out var l)) batches[(mesh, variant)] = l = new List<Matrix4x4>();
        l.Add(m);
    }

    Material MaterialOf(int part, int variant)
    {
        bool old = variant >= 4;
        int skin = (variant & 3) / 2, cloth = variant & 1;
        return part switch
        {
            PeopleShapes.Skin => skins[skin][0],
            PeopleShapes.Cloth => cloths[cloth][0],
            PeopleShapes.Dark => old ? darkOld : dark,
            _ => bone,
        };
    }

    void Draw()
    {
        foreach (var kv in batches)
        {
            var list = kv.Value;
            if (list.Count == 0) continue;
            var (mesh, variant) = kv.Key;
            for (int part = 0; part < PeopleShapes.Parts; part++)
            {
                if (mesh.GetIndexCount(part) == 0) continue;
                var mat = MaterialOf(part, variant);
                if (mat == null) continue;
                var rp = new RenderParams(mat) { shadowCastingMode = mesh == farMesh ? ShadowCastingMode.Off : ShadowCastingMode.On, receiveShadows = true, layer = gameObject.layer };
                for (int from = 0; from < list.Count; from += block.Length)
                {
                    int n = Mathf.Min(block.Length, list.Count - from);
                    list.CopyTo(from, block, 0, n);
                    Graphics.RenderMeshInstanced(rp, mesh, part, block, n);
                }
            }
        }
    }

    void Say(ICityPeople people)
    {
        if (GameClock.Time < nextSay) return;
        nextSay = GameClock.Time + SaysEvery;
        double world = people.World, instant = System.Math.Floor(world / SaysEvery) * SaysEvery;
        int who = -1;
        float best = float.MaxValue;
        foreach (var f in figures)
        {
            if (f.pace < 0.05f) continue;
            float d = (f.at - scene.Plan.market).sqrMagnitude;
            if (d < best) { best = d; who = f.who; }
        }
        if (who < 0 && figures.Count > 0) who = figures[0].who;
        if (who < 0 || !people.Of(who, instant, out var at)) return;
        lastSaid = string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY CROWD person {0} at {1:0.000} s: ({2:0.000}, {3:0.000}) {4}; {5} shown ({6} near, {7} far), at most {8}; {9}", who, instant, at.at.x, at.at.y, at.pose, shown, near, far, Most, people.Said);
        Debug.Log(lastSaid);
    }
}
