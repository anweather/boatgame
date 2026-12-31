using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The city's people drawn in its scene (C57, from K33's crowd through CityFaces.People): once the city is laid its crowd is made on a worker; each frame the nearest out of doors within Reach of the view (SmallLevels.PeopleShownTo, F51) (at most Most, the Debug page's "People drawn" row, kept between starts) are drawn instanced from PeopleShapes, each at its place on the ground turned to its heading, sized to its person (a child small, the old stooped and white-haired), posed by what it is doing (a stride's frame by the metres walked, at work its trade's motion, sitting on a bench or the ground, a child at play hopping), its carried thing at its hand, its skin one of two and its clothes one of its kit's own (C111: KitPeople.clothes, each a look and a shade, data and never named here; C109: a city whose kit has no people's looks, or a look that is the missing one, draws them as magenta figures, the material library's missing look, never in another kit's); the far shape past PeopleShapes.FarFrom, each figure's two shapes dither cross-faded across it over SmallLevels.FadeSeconds (F51: the whole keeps the start of the figure's dither band, the far shape the rest, a band in sixteenths of PersonFade's pattern); a figure within Clear of the player steps aside, so none stands in the player's way (none is solid). Nothing is sent: each machine draws the same from the seed and the game's time. Every SaysEvery it logs one person's place at a fixed instant (CITY CROWD), for two machines to be compared. With -city-clothes everybody is drawn in their city's own clothes instead (CityFolkDrawn). Destroyed with its city (C68: let go with its island in the sailing world), it destroys its meshes and materials and lets the crowd go.
public class CityPeople : MonoBehaviour
{
    public const float Reach = SmallLevels.PeopleShownTo, Clear = 0.9f, SaysEvery = 10f, Over = 0.04f, HopHigh = 0.12f, Stride = 1.35f, FadeSeconds = 0.5f, JumpSeconds = 5f;
    public const int FadeSteps = 16, Full = FadeSteps;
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
    CityFolkDrawn dressed;
    readonly StallClothsDrawn goods = new();
    HeightsKept ground;
    readonly List<CityFigure> figures = new();
    readonly Dictionary<int, CityFigure> last = new();
    public IReadOnlyList<CityFigure> Figures => figures;
    Mesh farMesh;
    readonly Dictionary<(PeopleShapes.Frame, int, bool), Mesh> meshes = new();
    readonly Dictionary<PeopleShapes.Thing, Mesh> things = new();
    Material[][] skins;
    Material[] cloths;
    KitPeople worn;
    const int ClothSalt = 5021;
    Material dark, bone, darkOld;
    readonly Dictionary<(Mesh, int, int), List<Matrix4x4>> batches = new();
    readonly Dictionary<(Material, int), Material> fades = new();
    readonly Dictionary<int, float> whole = new();
    readonly Dictionary<int, float> since = new();
    readonly Dictionary<int, (CityFigure figure, float gone)> going = new();
    readonly HashSet<int> present = new();
    readonly List<int> drop = new();
    double lastWorld = double.NaN;
    public int fading;
    readonly Matrix4x4[] block = new Matrix4x4[1023];
    float nextSay;

    void OnEnable()
    {
        MenuRows.Debug.Remove(Row);
        MenuRows.Debug.Add(Row);
    }

    void OnDisable() => MenuRows.Debug.Remove(Row);

    void OnDestroy()
    {
        dressed?.Dispose();
        goods.Dispose();
        var made = new HashSet<Object>();
        if (farMesh != null) made.Add(farMesh);
        foreach (var m in meshes.Values) made.Add(m);
        foreach (var m in things.Values) made.Add(m);
        foreach (var m in fades.Values) made.Add(m);
        if (skins != null)
            foreach (var row in skins)
                foreach (var m in row) made.Add(m);
        if (cloths != null)
            foreach (var m in cloths) made.Add(m);
        made.Add(dark);
        made.Add(bone);
        foreach (var o in made)
            if (o != null) Destroy(o);
        meshes.Clear();
        things.Clear();
        fades.Clear();
        CityFaces.People?.End();
    }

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
        ground = null;
        var plan = city.Plan;
        above = AboveFigures.Of(plan);
        CityFaces.People?.Prepare(plan, city.seed, city.Isles != null ? city.Isles.Key : 0, city.Blocks?.stallsDrawn, city.Blocks?.floors, city.Isles?.Shape, city.Centre, city.Squares?.known);
        if (CityWardrobe.On && city.Blocks != null) CityFaces.People?.Covers(kept =>
        {
            var found = new RainFound(RainCover.Of(city.Blocks, city.Furniture?.tiles.Values, city.Squares, city.GroundLocal, kept));
            city.HasRead(CityScene.Reads.Rain);
            return found;
        });
        Materials(KitBuildings.People(plan?.theme?.kit));
        if (lamps == null && city.glow != null) lamps = new LampsCarried(transform, city.glow, city.Night.look.light);
        farMesh = PeopleShapes.Far("Person far");
        dressed = CityFolkDrawn.Of(plan?.theme?.kit);
    }

    static Material Plain(string look, Color colour)
    {
        if (look == CityLooks.Missing) return Textured(look);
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

    void Materials(KitPeople looks)
    {
        worn = looks;
        if (looks == null)
        {
            skins = null;
            cloths = null;
            return;
        }
        skins = new[] { new[] { Plain(looks.skin, Swatches.Of(Substance.Skin).colour) }, new[] { Plain(looks.skin, Swatches.Of(SubstanceKind.DarkSkin).colour) } };
        cloths = new Material[looks.clothes.Count];
        for (int i = 0; i < cloths.Length; i++) cloths[i] = Clothed(looks.clothes[i]);
        if (cloths.Length == 0) cloths = new[] { Textured(CityLooks.Missing) };
        dark = Plain(looks.dark, Swatches.Of(Substance.Hair).colour);
        bone = Plain(looks.pale, Swatches.Of(Substance.Bone).colour);
        darkOld = dark;
    }

    static Material Clothed(KitCloth cloth)
    {
        if (cloth.dyed is { } colour) return Plain(cloth.look, colour);
        var m = Textured(cloth.look);
        if (m != null && cloth.shade != 1f) m.SetColor("_BaseColor", m.GetColor("_BaseColor") * cloth.shade);
        return m;
    }

    Mesh MeshOf(PeopleShapes.Frame frame, int step, bool stooped)
    {
        var key = (frame, step, stooped);
        if (meshes.TryGetValue(key, out var m)) return m;
        int steps = PeopleShapes.StepsOf(frame);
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
            var w = scene.World(new Vector3(f.at.x, (f.up > 0f ? f.up : GroundAt(f.at)) + f.tall * 0.6f, f.at.y));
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
        if (scene == null || people == null || !people.Ready || skins == null && dressed == null) return;
        var cam = Camera.main;
        if (cam == null) return;
        var eye3 = cam.transform.position - scene.World(Vector3.zero);
        var eye = new Vector2(eye3.x, eye3.z);
        var player = eye;
        people.Seen(eye, Reach, Most, figures);
        above?.Into(figures, eye3, Reach, CityFaces.Hour, people.World);
        Say(people);
        foreach (var l in batches.Values) l.Clear();
        shown = figures.Count;
        near = far = fading = 0;
        float time = GameClock.Time;
        double world = people.World;
        bool jumped = double.IsNaN(lastWorld) || System.Math.Abs(world - lastWorld) > JumpSeconds;
        lastWorld = world;
        Fades(time, jumped);
        lamps?.Begin();
        if (dressed != null)
        {
            var (rain, wind, degrees) = people.Weather;
            dressed.weather = new FolkWeather { rain = rain, wind = FolkWeather.Blows(wind), cold = FolkWeather.Chills(degrees) };
            dressed.wind = FolkWeather.OnCloth(people.Wind);
            int day = people.Day;
            dressed.Cut(day, () => Stood(people.StandingThrough(day)));
            dressed.Begin();
        }
        foreach (var f in figures) Place(f, Mathf.Clamp01((time - since[f.who]) / FadeSeconds), eye, player, time);
        foreach (var g in going.Values)
        {
            float gone = (time - g.gone) / FadeSeconds;
            var f = g.figure;
            if (f.pose == CityPose.Walking || f.pose == CityPose.Carrying) f.at += f.heading.normalized * (f.pace * (time - g.gone));
            Place(f, 1f - gone, eye, player, time);
        }
        dressed?.Draw(world, cam, gameObject.layer, lamps);
        goods.Draw(people, scene.World(Vector3.zero), eye, gameObject.layer);
        lamps?.End();
        LetGoWhole();
        Draw();
    }

    void Fades(float time, bool jumped)
    {
        present.Clear();
        foreach (var f in figures)
        {
            present.Add(f.who);
            if (!since.ContainsKey(f.who)) since[f.who] = jumped ? time - FadeSeconds : time;
            going.Remove(f.who);
        }
        drop.Clear();
        foreach (var kv in since)
            if (!present.Contains(kv.Key)) drop.Add(kv.Key);
        foreach (var who in drop)
        {
            since.Remove(who);
            if (!jumped && last.TryGetValue(who, out var was)) going[who] = (was, time);
        }
        drop.Clear();
        foreach (var kv in going)
            if (jumped || time - kv.Value.gone >= FadeSeconds) drop.Add(kv.Key);
        foreach (var who in drop) going.Remove(who);
        last.Clear();
        foreach (var f in figures) last[f.who] = f;
    }

    void LetGoWhole()
    {
        drop.Clear();
        foreach (var who in whole.Keys)
            if (!present.Contains(who) && !going.ContainsKey(who)) drop.Add(who);
        foreach (var who in drop) whole.Remove(who);
        drop.Clear();
    }

    float WholeOf(int who, float dist)
    {
        bool near = dist <= PeopleShapes.FarFrom;
        float w = whole.TryGetValue(who, out var was) ? SmallLevels.Toward(was, near, GameClock.Step) : near ? 1f : 0f;
        whole[who] = w;
        return w;
    }

    public static int Band(Vector2 band)
    {
        var steps = SmallLevels.Steps(band, FadeSteps);
        return steps.x * (FadeSteps + 1) + steps.y;
    }

    public static bool Drawn(int band) => band % (FadeSteps + 1) > band / (FadeSteps + 1);

    LampsCarried lamps;
    AboveFigures above;

    const int WorkSalt = 5047;

    static (PeopleShapes.Frame, PeopleShapes.Thing) WorksWith(int who) => Seeded.Unit(who, WorkSalt) switch
    {
        < 0.35f => (PeopleShapes.Frame.Sweep, PeopleShapes.Thing.Rake),
        < 0.6f => (PeopleShapes.Frame.Lean, PeopleShapes.Thing.Staff),
        < 0.85f => (PeopleShapes.Frame.Hold, PeopleShapes.Thing.Tub),
        _ => (PeopleShapes.Frame.Stand, PeopleShapes.Thing.None),
    };

    static IEnumerable<IReadOnlyList<FolkAsked>> Stood(IEnumerable<List<CityFigure>> moments)
    {
        foreach (var all in moments) yield return all.ConvertAll(f => Asked(f, new Vector3(f.at.x, 0f, f.at.y)));
    }

    static FolkAsked Asked(CityFigure f, Vector3 at) => new() { who = f.who, at = at, heading = f.heading, pace = f.pace, tall = f.tall, age = f.age switch { CityAge.Child => PersonAge.Child, CityAge.Old => PersonAge.Old, _ => PersonAge.Grown }, stance = (CityStance)(int)f.pose, trade = f.trade, thing = f.thing, bench = f.onBench, poor = f.poor, cramped = f.cramped, under = f.under, dashes = f.dashes, keeps = f.covers, act = f.covers ? ActsInRain.On(RainDeed.Spreads) : null };

    void Place(CityFigure f, float shownBy, Vector2 eye, Vector2 player, float now)
    {
        bool up = f.up > 0f;
        var at = up ? f.at : Aside(f.at, player);
        float y = (up ? f.up : FootAt(at)) + Over;
        float dist = (at - eye).magnitude;
        float w = WholeOf(f.who, dist);
        int near = Band(SmallLevels.Whole(shownBy, w)), plain = Band(SmallLevels.Plain(shownBy, w));
        if (near != Full && plain != Full) fading++;
        if (dressed != null)
        {
            dressed.Ask(Asked(f, scene.World(new Vector3(at.x, y - Over + CityFolkDrawn.Over, at.y))), shownBy, w, dist);
            return;
        }
        var heading = f.heading.sqrMagnitude > 1e-6f ? f.heading : Vector2.up;
        var turn = Quaternion.LookRotation(new Vector3(heading.x, 0f, heading.y));
        bool old = f.age == CityAge.Old;
        var frame = PeopleShapes.Frame.Stand;
        int step = 0;
        float hop = 0f;
        var held = PeopleShapes.Thing.None;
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
                (frame, held) = WorksWith(f.who);
                int turns = PeopleShapes.StepsOf(frame);
                step = Mathf.FloorToInt(Mathf.Repeat(now * 0.7f + f.phase, 1f) * turns) % turns;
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
            case CityPose.Standing:
                if (PeopleShapes.ThingOf(f.thing) == PeopleShapes.Thing.Cup) frame = PeopleShapes.Frame.Buy;
                break;
        }
        float s = f.tall;
        var where = scene.World(new Vector3(at.x, y + hop, at.y));
        var m = Matrix4x4.TRS(where, turn, new Vector3(s * f.broad, s, s * f.broad));
        int variant = (worn != null && worn.everyday < worn.clothes.Count ? worn.ClothOf(Seeded.Unit(f.who, ClothSalt)) : f.cloth) * 4 + f.skin * 2 + (old ? 1 : 0);
        if (Drawn(plain))
        {
            Add(farMesh, variant, plain, m);
            if (!Drawn(near)) this.far++;
        }
        if (!Drawn(near)) return;
        this.near++;
        Add(MeshOf(frame, step, old), variant, near, m);
        var thing = f.pose == CityPose.Carrying || frame == PeopleShapes.Frame.Buy && f.pose == CityPose.Standing ? PeopleShapes.ThingOf(f.thing) : held;
        if (thing != PeopleShapes.Thing.None)
        {
            var hand = PeopleShapes.HandOf(frame, (float)step / PeopleShapes.StepsOf(frame), old);
            Add(ThingOf(thing), variant, near, m * Matrix4x4.Translate(hand));
            if (thing == PeopleShapes.Thing.Lamp) lamps?.Put(m.MultiplyPoint3x4(hand + PeopleShapes.LampFlame), dist);
        }
    }

    float GroundAt(Vector2 at)
    {
        if (scene.Isles == null || !scene.Isles.Made) return scene.GroundLocal(at);
        float bare = (ground ??= new HeightsKept(scene.GroundLocal)).At(at);
        return scene.Underfoot != null ? scene.Underfoot.Feet(at, bare, CityFaces.SeaLevel) : bare;
    }

    float FootAt(Vector2 at)
    {
        float foot = GroundAt(at);
        if (scene.Plan.ships != null) return foot;
        var (from, to) = CityPaving.QuayLine(scene.Plan);
        var along = to - from;
        float t = Vector2.Dot(at - from, along) / Mathf.Max(1e-4f, along.sqrMagnitude);
        if (t < 0f || t > 1f || (from + along * t - at).sqrMagnitude > CityPaving.QuayWide * CityPaving.QuayWide * 0.25f) return foot;
        return Mathf.Max(foot, CityPaving.QuayDeck(CityFaces.SeaLevel));
    }

    void Add(Mesh mesh, int variant, int band, Matrix4x4 m)
    {
        if (!batches.TryGetValue((mesh, variant, band), out var l)) batches[(mesh, variant, band)] = l = new List<Matrix4x4>();
        l.Add(m);
    }

    Material Faded(Material full, int band)
    {
        if (band == Full || full == null || scene.fade == null) return full;
        if (fades.TryGetValue((full, band), out var m)) return m;
        int from = band / (FadeSteps + 1), to = band % (FadeSteps + 1);
        m = new Material(scene.fade) { name = full.name + " fading " + from + " to " + to, enableInstancing = true };
        m.SetColor("_BaseColor", full.GetColor("_BaseColor"));
        var look = full.GetTexture("_BaseMap");
        if (look != null) m.SetTexture("_BaseMap", look);
        m.SetFloat("_FadeFrom", (float)from / FadeSteps);
        m.SetFloat("_Fade", (float)to / FadeSteps);
        fades[(full, band)] = m;
        return m;
    }

    Material MaterialOf(int part, int variant)
    {
        bool old = (variant & 1) == 1;
        int skin = (variant >> 1) & 1, cloth = variant >> 2;
        return part switch
        {
            PeopleShapes.Skin => skins[skin][0],
            PeopleShapes.Cloth => cloths[cloth % cloths.Length],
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
            var (mesh, variant, band) = kv.Key;
            for (int part = 0; part < PeopleShapes.Parts; part++)
            {
                if (mesh.GetIndexCount(part) == 0) continue;
                var mat = Faded(MaterialOf(part, variant), band);
                if (mat == null) continue;
                var rp = new RenderParams(mat) { shadowCastingMode = mesh == farMesh || band != Full ? ShadowCastingMode.Off : ShadowCastingMode.On, receiveShadows = true, layer = gameObject.layer };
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
