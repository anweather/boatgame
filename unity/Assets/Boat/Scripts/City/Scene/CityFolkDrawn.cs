using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// A great city's people in their own clothes (-city-clothes, #562): the city's wardrobe read and packed on a worker (CityWardrobe, CityPacked) and handed to the card a piece a frame, then each frame everybody the city shows (CityPeople) at their act (CityFolk) as one of four figures by how near they are, one draw an outfit and figure however many wear it (Boat/Crowd Person), and what they hold one draw a kind of thing. Whoever comes, goes or changes to the farthest figure is drawn in a part of the screen's dither, in a look of its own that nobody else pays for (Resources/Crowd person fading). The nearest throw the shade of the figure after theirs. A city with no wardrobe is drawn as before.
public sealed class CityFolkDrawn
{
    public const string Look = "Crowd person", Fading = "Crowd person fading";
    public const float Over = 0.015f, ThingsTo = 45f;
    const int Bands = CityPeople.FadeSteps + 1;

    static readonly int nowId = Shader.PropertyToID("_CrowdNow"), wasId = Shader.PropertyToID("_CrowdWas"), whoId = Shader.PropertyToID("_CrowdWho");

    sealed class Batch
    {
        public readonly List<Matrix4x4> at = new();
        public readonly List<Vector4> now = new(), was = new(), who = new();
        public readonly MaterialPropertyBlock block = new();

        public void Clear()
        {
            at.Clear();
            now.Clear();
            was.Clear();
            who.Clear();
        }
    }

    sealed class Outfit
    {
        public CityPacked.Outfit packed;
        public readonly Mesh[] meshes = new Mesh[CityWardrobe.Levels];
        public Material look, fading;
        public Texture2D colours, frames;
        public bool ready;
        public readonly Batch[] seen = Batches(), fades = Batches(), shades = Batches();

        static Batch[] Batches()
        {
            var all = new Batch[CityWardrobe.Levels];
            for (int i = 0; i < all.Length; i++) all[i] = new Batch();
            return all;
        }
    }

    readonly Task<CityPacked> making;
    readonly Dictionary<(PersonThing thing, bool far), (Mesh mesh, List<Matrix4x4> at)> things = new();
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

    public static CityFolkDrawn Of(string theme)
    {
        if (!CityWardrobe.On || CityWardrobe.Of(theme) is not { } city) return null;
        var kept = Resources.Load<TextAsset>(CityWardrobe.Folder + "/" + city);
        return kept == null ? null : new CityFolkDrawn(kept.bytes);
    }

    CityFolkDrawn(byte[] kept) => making = Task.Run(() => new CityPacked(new CityWardrobe(kept)));

    public void Begin()
    {
        asked.Clear();
        bands.Clear();
    }

    public void Ask(in FolkAsked one, float shown, float whole, float metres)
    {
        asked.Add(one);
        bands.Add((shown, whole, metres));
    }

    bool Handed()
    {
        if (outfits == null)
        {
            if (!making.IsCompleted) return false;
            if (making.Exception != null)
            {
                if (handed++ == 0) Debug.LogError("CITY CLOTHES failed: " + making.Exception.InnerException);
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
            var m = o.meshes[l] = new Mesh { name = p.build.name + " " + (FolkLevel)l, vertices = p.meshes[l].points, normals = p.meshes[l].normals, uv = p.painted[l] };
            m.SetUVs(3, p.bones[l]);
            m.SetUVs(4, p.seated[l]);
            m.triangles = p.meshes[l].triangles;
            m.bounds = new Bounds(Vector3.up, Vector3.one * 3f);
            m.UploadMeshData(true);
        }
        o.frames = new Texture2D(p.bake.Width, p.bake.rows, TextureFormat.RGBAHalf, false, true) { name = p.build.name + " acts", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        o.frames.SetPixelData(p.bake.halves, 0);
        o.frames.Apply(false, true);
        o.colours = Pictured(p.build.name + " colours", p.colours, p.wide, CityWardrobe.Looks);
        o.look = Wears(Look, o);
        o.fading = Wears(Fading, o);
        foreach (string pass in new[] { "DepthOnly", "DepthNormals" }) o.fading.SetShaderPassEnabled(pass, false);
        o.ready = true;
    }

    static Material Wears(string look, Outfit o)
    {
        var m = new Material(Resources.Load<Material>(look)) { name = o.packed.build.name, enableInstancing = true };
        m.SetTexture("_BaseMap", o.colours);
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
        if (!Handed()) return;
        near = middle = less = far = draws = triangles = 0;
        foreach (var o in outfits)
            for (int l = 0; l < CityWardrobe.Levels; l++)
            {
                o.seen[l].Clear();
                o.fades[l].Clear();
                o.shades[l].Clear();
            }
        foreach (var t in things.Values) t.at.Clear();
        folk.Now(asked, world, eye, now);
        before.Clear();
        foreach (var (who, level) in levels) before[who] = level;
        levels.Clear();
        for (int i = 0; i < now.Count; i++) Put(now[i], bands[i], lamps);
        foreach (var o in outfits)
            for (int l = 0; l < CityWardrobe.Levels; l++)
            {
                Many(o, l, o.seen[l], o.look, l == (int)FolkLevel.Middle || l == (int)FolkLevel.Less ? ShadowCastingMode.On : ShadowCastingMode.Off, layer);
                Many(o, l, o.fades[l], o.fading, ShadowCastingMode.Off, layer);
                Many(o, l, o.shades[l], o.look, ShadowCastingMode.ShadowsOnly, layer);
            }
        foreach (var (mesh, at) in things.Values)
        {
            if (at.Count == 0) continue;
            Graphics.RenderMeshInstanced(new RenderParams(thingLook) { layer = layer, receiveShadows = true, shadowCastingMode = ShadowCastingMode.Off }, mesh, 0, at);
            Count(mesh, at.Count);
        }
    }

    void Count(Mesh mesh, int many)
    {
        draws++;
        triangles += (int)mesh.GetIndexCount(0) / 3 * many;
    }

    void Many(Outfit o, int level, Batch all, Material look, ShadowCastingMode shadows, int layer)
    {
        if (all.at.Count == 0) return;
        all.block.SetVectorArray(nowId, Room(all.now));
        all.block.SetVectorArray(wasId, Room(all.was));
        all.block.SetVectorArray(whoId, Room(all.who));
        Graphics.RenderMeshInstanced(new RenderParams(look) { layer = layer, receiveShadows = true, shadowCastingMode = shadows, matProps = all.block }, o.meshes[level], 0, all.at);
        if (shadows != ShadowCastingMode.ShadowsOnly) Count(o.meshes[level], all.at.Count);
    }

    static List<Vector4> Room(List<Vector4> of)
    {
        int most = Mathf.Max(CityPeople.MostByDefault, of.Count);
        while (of.Count < most) of.Add(Vector4.zero);
        return of;
    }

    void Put(in FolkNow f, (float shown, float whole, float metres) band, LampsCarried lamps)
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
        if (CityPeople.Drawn(whole)) Lay(o, f, (int)close, whole);
        if (CityPeople.Drawn(plain)) Lay(o, f, (int)FolkLevel.Far, plain);
        if (!CityPeople.Drawn(whole) || band.metres > ThingsTo) return;
        for (int other = 0; other < 2; other++) Hold(o, f, other, close == FolkLevel.Less, lamps, band.metres);
    }

    static void Lay(Outfit o, in FolkNow f, int level, int band)
    {
        Lay(o, band == CityPeople.Full ? o.seen[level] : o.fades[level], f, band);
        if (level == (int)FolkLevel.Near && band == CityPeople.Full) Lay(o, o.shades[(int)FolkLevel.Middle], f, band);
    }

    static void Lay(Outfit o, Batch to, in FolkNow f, int band)
    {
        var one = CrowdDrawn.Of(o.packed.bake, f.now, Vector3.up * o.packed.build.frame.EyeHeight, CityActs.HasHat(o.packed.build, f.now.act));
        to.at.Add(Matrix4x4.TRS(f.now.at, f.now.Turned, Vector3.one * f.size));
        to.now.Add(new Vector4(one.now.from, one.now.to, one.now.share, one.share));
        to.was.Add(new Vector4(one.was.from, one.was.to, one.was.share, one.seatUp));
        to.who.Add(new Vector4(CityPacked.RowOf(f.look), one.headTurn, one.hat ? 1f : 0f, band));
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
        if (thingLook != null) Object.Destroy(thingLook);
        if (thingColours != null) Object.Destroy(thingColours);
        if (outfits == null) return;
        foreach (var o in outfits)
        {
            if (!o.ready) continue;
            foreach (var m in o.meshes) Object.Destroy(m);
            foreach (var x in new Object[] { o.look, o.fading, o.colours, o.frames }) Object.Destroy(x);
        }
        outfits = null;
    }
}
