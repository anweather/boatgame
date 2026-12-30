using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// A great city's people in their own clothes (-city-clothes, #562): the city's wardrobe read and packed on a worker (CityWardrobe, CityPacked) and handed to the card a piece a frame, then each frame everybody the city shows (CityPeople) at their act (CityFolk) as one of four figures by how near they are, one draw an outfit and figure however many wear it (Boat/Crowd Person), and what they hold one draw a kind of thing. Whoever comes, goes or changes to the farthest figure is drawn in a part of the screen's dither, in a look of its own that nobody else pays for (Resources/Crowd person fading). The nearest throw the shade of the figure after theirs, and their faces blink and talk in a look of their own (Crowd person talking, FolkFace). A cloak is a mesh of its own over whoever has put one on, made when the first drop falls; what is worked at stands before whoever works (WorkStands). Whoever knows where everybody stands through a day has no two of one cut side by side (Cut, FolkCut). A city with no wardrobe is drawn as before.
public sealed class CityFolkDrawn
{
    public const string Look = "Crowd person", Fading = "Crowd person fading", Talking = "Crowd person talking";
    public const float Over = 0.015f, ThingsTo = 45f;
    const int Bands = CityPeople.FadeSteps + 1;

    static readonly int nowId = Shader.PropertyToID("_CrowdNow"), wasId = Shader.PropertyToID("_CrowdWas"), whoId = Shader.PropertyToID("_CrowdWho"), faceId = Shader.PropertyToID("_CrowdFace");

    sealed class Batch
    {
        public readonly List<Matrix4x4> at = new();
        public readonly List<Vector4> now = new(), was = new(), who = new(), face = new();
        public readonly MaterialPropertyBlock block = new();

        public void Clear()
        {
            at.Clear();
            now.Clear();
            was.Clear();
            who.Clear();
            face.Clear();
        }
    }

    sealed class Outfit
    {
        public CityPacked.Outfit packed;
        public readonly Mesh[] meshes = new Mesh[CityWardrobe.Levels];
        public Mesh cloak;
        public Material look, fading, talking, cloakLook, cloakFading;
        public Texture2D colours, frames, cloakColours;
        public bool ready;
        public readonly Batch cloaks = new(), cloaksFading = new();
        public readonly Batch[] seen = Batches(), fades = Batches(), shades = Batches();

        static Batch[] Batches()
        {
            var all = new Batch[CityWardrobe.Levels];
            for (int i = 0; i < all.Length; i++) all[i] = new Batch();
            return all;
        }
    }

    readonly System.Func<CityPacked> make;
    readonly TriedAgain again = new();
    Task<CityPacked> making;
    readonly Dictionary<(PersonThing thing, bool far), (Mesh mesh, List<Matrix4x4> at)> things = new();
    readonly Dictionary<WorkStand, (Mesh mesh, List<Matrix4x4> at)> stands = new();
    readonly Dictionary<int, FolkFace> faces = new();
    readonly List<int> gone = new();
    Task<Dictionary<int, FolkCut>> cutting;
    Dictionary<int, FolkCut> cuts;
    int cutFor = int.MinValue;
    public FolkWeather weather;
    public bool shades = true;
    readonly List<FolkAsked> asked = new();
    readonly List<FolkNow> now = new();
    readonly List<(float shown, float whole, float metres)> bands = new();
    readonly Dictionary<int, FolkLevel> levels = new(), before = new();
    Outfit[] outfits;
    CityFolk folk;
    Material thingLook;
    Texture2D thingColours;
    int handed;

    public int near, middle, less, far, draws, triangles;

    public static CityFolkDrawn Of(string theme) => CityWardrobe.On && CityWardrobe.Of(theme) is { } city ? Kept(city, false) : null;

    public static CityFolkDrawn Kept(string city, bool towns)
    {
        var kept = Resources.Load<TextAsset>(CityWardrobe.Folder + "/" + city);
        return kept == null ? null : new CityFolkDrawn(kept.bytes, towns);
    }

    CityFolkDrawn(byte[] kept, bool towns)
    {
        make = () => new CityPacked(new CityWardrobe(kept), towns);
        making = Task.Run(make);
    }

    public void Cut(int day, System.Func<IEnumerable<IReadOnlyList<FolkAsked>>> moments)
    {
        if (cutFor == day || cutting is { IsCompleted: false }) return;
        cutFor = day;
        cutting = Task.Run(() => FolkCut.Handed(making.Result.wardrobe, moments()));
    }

    bool HandedOut()
    {
        if (cutting is not { IsCompleted: true } done) return cuts != null || cutFor == int.MinValue;
        if (done.Exception != null) Debug.LogError("CITY CLOTHES no two alike failed: " + done.Exception.InnerException);
        cuts = done.Exception == null ? done.Result : cuts ?? new Dictionary<int, FolkCut>();
        cutting = null;
        return true;
    }

    public void Begin()
    {
        asked.Clear();
        bands.Clear();
    }

    public void Ask(in FolkAsked one, float shown, float whole, float metres)
    {
        var own = one;
        if (cuts != null && cuts.TryGetValue(one.who, out var cut)) own.cut = cut;
        asked.Add(own);
        bands.Add((shown, whole, metres));
    }

    bool Handed()
    {
        if (outfits == null)
        {
            if (!making.IsCompleted) return false;
            if (making.Exception != null)
            {
                bool due = again.Due(GameClock.RealSeconds, out bool says);
                if (says) Debug.LogError("CITY CLOTHES failed: " + making.Exception.InnerException);
                if (due) making = Task.Run(make);
                return false;
            }
            var packed = making.Result;
            outfits = System.Array.ConvertAll(packed.outfits, o => new Outfit { packed = o });
            folk = new CityFolk(packed.wardrobe);
            thingLook = StandInLooks.Paletted(KitDrawn.Paint(KitLook.Cloth), thingColours = Pictured("The colours of things", PersonThings.Colours, PersonThings.Colours.Length, 1), "What the city's people hold");
            thingLook.enableInstancing = true;
            thingLook.SetFloat("_Smoothness", PersonPart.VillagersGloss);
            handed = 0;
            return true;
        }
        if (handed < outfits.Length) Hand(outfits[handed++]);
        return true;
    }

    static void Hand(Outfit o)
    {
        var p = o.packed;
        for (int l = 0; l < o.meshes.Length; l++)
        {
            var m = o.meshes[l] = Meshed(p.build.name + " " + (FolkLevel)l, p.meshes[l], p.painted[l], p.bones[l], p.seated[l]);
            for (int k = 0; l == (int)FolkLevel.Near && k < p.faces.Length; k++) m.SetUVs(5 + k, p.faces[k]);
            m.UploadMeshData(true);
        }
        o.frames = new Texture2D(p.bake.Width, p.bake.rows, TextureFormat.RGBAHalf, false, true) { name = p.build.name + " acts", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        o.frames.SetPixelData(p.bake.halves, 0);
        o.frames.Apply(false, true);
        o.colours = Pictured(p.build.name + " colours", p.colours, p.wide, CityWardrobe.Looks);
        o.look = Wears(Look, o, o.colours);
        o.talking = Wears(Talking, o, o.colours);
        o.fading = Faded(o, o.colours);
        o.ready = true;
    }

    static Mesh Meshed(string name, CrowdMesh from, Vector2[] painted, Vector4[] bones, Vector4[] seated)
    {
        var m = new Mesh { name = name, vertices = from.points, normals = from.normals, uv = painted };
        m.SetUVs(3, bones);
        m.SetUVs(4, seated);
        m.triangles = from.triangles;
        m.bounds = new Bounds(Vector3.up, Vector3.one * 3f);
        return m;
    }

    static Material Faded(Outfit o, Texture2D colours)
    {
        var m = Wears(Fading, o, colours);
        foreach (string pass in new[] { "DepthOnly", "DepthNormals" }) m.SetShaderPassEnabled(pass, false);
        return m;
    }

    static Material Wears(string look, Outfit o, Texture2D colours)
    {
        var m = new Material(Resources.Load<Material>(look)) { name = o.packed.build.name, enableInstancing = true };
        m.SetTexture("_BaseMap", colours);
        m.SetTexture("_CrowdBones", o.frames);
        m.SetVector("_CrowdNeck", o.packed.bake.frame.joints[PersonBones.Neck]);
        m.SetFloat("_Smoothness", PersonPart.VillagersGloss);
        return m;
    }

    static Texture2D Pictured(string name, Color32[] colours, int wide, int high)
    {
        var t = new Texture2D(wide, high, TextureFormat.RGBA32, false) { name = name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        t.SetPixels32(colours);
        t.Apply(false, true);
        return t;
    }

    public void Draw(double world, Vector3 eye, int layer, LampsCarried lamps)
    {
        if (!Handed() || !HandedOut()) return;
        folk.weather = weather;
        near = middle = less = far = draws = triangles = 0;
        foreach (var o in outfits)
            for (int l = 0; l < CityWardrobe.Levels; l++)
            {
                o.seen[l].Clear();
                o.fades[l].Clear();
                o.shades[l].Clear();
            }
        foreach (var o in outfits)
        {
            o.cloaks.Clear();
            o.cloaksFading.Clear();
        }
        foreach (var t in things.Values) t.at.Clear();
        foreach (var t in stands.Values) t.at.Clear();
        folk.Now(asked, world, eye, now);
        before.Clear();
        foreach (var (who, level) in levels) before[who] = level;
        levels.Clear();
        for (int i = 0; i < now.Count; i++) Put(now[i], bands[i], lamps, world);
        gone.Clear();
        foreach (int who in faces.Keys)
            if (!levels.TryGetValue(who, out var level) || level != FolkLevel.Near) gone.Add(who);
        foreach (int who in gone) faces.Remove(who);
        foreach (var o in outfits)
            for (int l = 0; l < CityWardrobe.Levels; l++)
            {
                Many(o, o.meshes[l], o.seen[l], l == (int)FolkLevel.Near ? o.talking : o.look, l is (int)FolkLevel.Middle or (int)FolkLevel.Less or (int)FolkLevel.Cloaked ? ShadowCastingMode.On : ShadowCastingMode.Off, layer);
                Many(o, o.meshes[l], o.fades[l], o.fading, ShadowCastingMode.Off, layer);
                Many(o, o.meshes[l], o.shades[l], o.look, ShadowCastingMode.ShadowsOnly, layer);
            }
        foreach (var o in outfits)
        {
            Many(o, o.cloak, o.cloaks, o.cloakLook, ShadowCastingMode.On, layer);
            Many(o, o.cloak, o.cloaksFading, o.cloakFading, ShadowCastingMode.Off, layer);
        }
        foreach (var (mesh, at) in things.Values) Many(mesh, at, ShadowCastingMode.Off, layer);
        foreach (var (mesh, at) in stands.Values) Many(mesh, at, ShadowCastingMode.On, layer);
    }

    void Count(Mesh mesh, int many)
    {
        draws++;
        triangles += (int)mesh.GetIndexCount(0) / 3 * many;
    }

    void Many(Mesh mesh, List<Matrix4x4> at, ShadowCastingMode shadows, int layer)
    {
        if (!shades) shadows = ShadowCastingMode.Off;
        if (at.Count == 0) return;
        Graphics.RenderMeshInstanced(new RenderParams(thingLook) { layer = layer, receiveShadows = true, shadowCastingMode = shadows }, mesh, 0, at);
        Count(mesh, at.Count);
    }

    void Many(Outfit o, Mesh mesh, Batch all, Material look, ShadowCastingMode shadows, int layer)
    {
        if (all.at.Count == 0 || shadows == ShadowCastingMode.ShadowsOnly && !shades) return;
        if (!shades) shadows = ShadowCastingMode.Off;
        all.block.SetVectorArray(nowId, Room(all.now));
        all.block.SetVectorArray(wasId, Room(all.was));
        all.block.SetVectorArray(whoId, Room(all.who));
        if (look == o.talking) all.block.SetVectorArray(faceId, Room(all.face));
        Graphics.RenderMeshInstanced(new RenderParams(look) { layer = layer, receiveShadows = true, shadowCastingMode = shadows, matProps = all.block }, mesh, 0, all.at);
        if (shadows != ShadowCastingMode.ShadowsOnly) Count(mesh, all.at.Count);
    }

    static List<Vector4> Room(List<Vector4> of)
    {
        int most = Mathf.Max(CityPeople.MostByDefault, of.Count);
        while (of.Count < most) of.Add(Vector4.zero);
        return of;
    }

    void Put(in FolkNow f, (float shown, float whole, float metres) band, LampsCarried lamps, double world)
    {
        var o = outfits[f.build];
        if (!o.ready) return;
        var level = CityFolk.LevelOf(band.metres, near, before.TryGetValue(f.who, out var was) ? was : null);
        levels[f.who] = level;
        if (level == FolkLevel.Near) near++;
        else if (level == FolkLevel.Middle) middle++;
        else if (level == FolkLevel.Less) less++;
        else far++;
        int whole = CityPeople.Band(SmallLevels.Whole(band.shown, band.whole)), plain = CityPeople.Band(SmallLevels.Plain(band.shown, band.whole));
        var close = level == FolkLevel.Far ? FolkLevel.Less : level;
        var face = Vector3.zero;
        if (level == FolkLevel.Near)
        {
            if (!faces.TryGetValue(f.who, out var own)) faces[f.who] = own = new FolkFace(f.who);
            face = own.Step(world, f.now.act.speaks, f.now.act.look == FaceShape.Blink);
        }
        if (CityPeople.Drawn(whole)) Lay(o, f, (int)f.Drawn(close, o.packed.build), whole, face);
        if (CityPeople.Drawn(whole) && f.cloaked && close != FolkLevel.Less) Cloak(o, f, whole);
        if (CityPeople.Drawn(plain)) Lay(o, f, (int)FolkLevel.Far, plain);
        if (!CityPeople.Drawn(whole) || band.metres > ThingsTo) return;
        if (f.stand != WorkStand.None) Stand(o, f);
        for (int other = 0; other < 2; other++) Hold(o, f, other, close == FolkLevel.Less, lamps, band.metres);
    }

    static void Lay(Outfit o, in FolkNow f, int level, int band, Vector3 face = default)
    {
        Lay(o, band == CityPeople.Full ? o.seen[level] : o.fades[level], f, band, f.Top((FolkLevel)level, o.packed.build), face);
        if (level == (int)FolkLevel.Near && band == CityPeople.Full) Lay(o, o.shades[(int)FolkLevel.Middle], f, band, f.hat);
    }

    static void Lay(Outfit o, Batch to, in FolkNow f, int band, bool top, Vector3 face = default)
    {
        var one = CrowdDrawn.Of(o.packed.bake, f.now, Vector3.up * o.packed.build.frame.EyeHeight, top);
        to.at.Add(Matrix4x4.TRS(f.now.at, f.now.Turned, Vector3.one * f.size));
        to.now.Add(new Vector4(one.now.from, one.now.to, one.now.share, one.share));
        to.was.Add(new Vector4(one.was.from, one.was.to, one.was.share, one.seatUp));
        to.who.Add(new Vector4(CityPacked.RowOf(f.look), one.headTurn, one.hat ? 1f : 0f, band));
        to.face.Add(face);
    }

    static void Cloak(Outfit o, in FolkNow f, int band)
    {
        if (o.cloak == null) Cut(o);
        Lay(o, band == CityPeople.Full ? o.cloaks : o.cloaksFading, f, band, f.hooded);
    }

    static void Cut(Outfit o)
    {
        var p = o.packed;
        o.cloak = Meshed(p.build.name + " cloak", p.cloak, p.cloakPainted, p.cloakBones, p.cloakSeated);
        o.cloak.UploadMeshData(true);
        o.cloakColours = Pictured(p.build.name + " cloak's colours", p.cloakColours, p.CloakWide, CityWardrobe.Looks);
        o.cloakLook = Wears(Look, o, o.cloakColours);
        o.cloakFading = Faded(o, o.cloakColours);
    }

    void Stand(Outfit o, in FolkNow f)
    {
        if (!stands.TryGetValue(f.stand, out var held)) stands[f.stand] = held = (Meshed(WorkStands.Shape(f.stand, making.Result.wardrobe.cloaks), f.stand.ToString()), new List<Matrix4x4>());
        held.at.Add(Matrix4x4.TRS(f.now.at - Vector3.up * (o.packed.build.sole * f.size), f.now.Turned, Vector3.one * (o.packed.build.frame.share * f.size)));
    }

    void Hold(Outfit o, in FolkNow f, int other, bool afar, LampsCarried lamps, float metres)
    {
        var act = f.now.act;
        if (f.now.share < 0.5f || !o.packed.things.Has(act, other)) return;
        var thing = ThingsBaked.Thing(act, other);
        var (on, turn) = o.packed.things.At(act, other, f.now.actTime);
        if (act.Seated) on += Vector3.up * (f.now.seat - PersonActing.SeatHigh);
        var by = f.now.Turned;
        var at = f.now.at + by * on * f.size;
        if (!things.TryGetValue((thing, afar), out var held)) things[(thing, afar)] = held = (Meshed(afar ? ThingsInTown.Far(thing) : PersonThings.Of(thing), thing.ToString()), new List<Matrix4x4>());
        held.at.Add(Matrix4x4.TRS(at, by * turn, Vector3.one * (o.packed.build.frame.share * f.size)));
        if (thing == PersonThing.HandLamp) lamps?.Put(at + Vector3.down * (0.2f * f.size), metres);
    }

    static Mesh Meshed(HeldShape s, string name)
    {
        var uvs = new Vector2[s.points.Count];
        var triangles = new int[s.points.Count];
        for (int i = 0; i < uvs.Length; i++)
        {
            uvs[i] = new Vector2((System.Array.IndexOf(PersonThings.Colours, s.colours[i]) + 0.5f) / PersonThings.Colours.Length, 0.5f);
            triangles[i] = i;
        }
        var m = new Mesh { name = name, vertices = s.points.ToArray(), normals = s.normals.ToArray(), uv = uvs, triangles = triangles };
        m.RecalculateBounds();
        m.UploadMeshData(true);
        return m;
    }

    public void Dispose()
    {
        foreach (var (mesh, _) in things.Values) Object.Destroy(mesh);
        things.Clear();
        foreach (var (mesh, _) in stands.Values) Object.Destroy(mesh);
        stands.Clear();
        if (thingLook != null) Object.Destroy(thingLook);
        if (thingColours != null) Object.Destroy(thingColours);
        if (outfits == null) return;
        foreach (var o in outfits)
        {
            if (!o.ready) continue;
            foreach (var m in o.meshes) Object.Destroy(m);
            foreach (var x in new Object[] { o.look, o.fading, o.talking, o.colours, o.frames, o.cloak, o.cloakLook, o.cloakFading, o.cloakColours })
                if (x != null) Object.Destroy(x);
        }
        outfits = null;
    }
}
