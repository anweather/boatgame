using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// A great city's people in their own clothes (-city-clothes, #562): the city's wardrobe read and packed on a worker (CityWardrobe, CityPacked) and handed to the card a piece a frame, then each frame everybody the city shows (CityPeople) at their act (CityFolk), put into as few draws as they need by CityFolkLaid (#607): all outfits and figures one mesh, one look and one picture of colours, the acts of every outfit a page of one book (_CrowdBones), whoever comes, goes or changes to the farthest figure in a look of its own that dithers (Resources/Crowd person fading), the nearest few, whose faces blink and talk, in another (Crowd person talking), their cloaks in a third (CityCloaksDrawn.cs), and all that is held and worked at in one more mesh. Whoever knows where everybody stands through a day has no two of one cut side by side (Cut, FolkCut). A city with no wardrobe is drawn as before.
public sealed partial class CityFolkDrawn
{
    public const string Look = "Crowd person", Fading = "Crowd person fading", Talking = "Crowd person talking";
    public const float Over = 0.015f;

    static readonly int lightId = Shader.PropertyToID("_MainLightPosition");

    readonly Task<CityPacked> making;
    Task<Dictionary<int, FolkCut>> cutting;
    Dictionary<int, FolkCut> cuts;
    int cutFor = int.MinValue;
    public FolkWeather weather;
    public Vector3 wind;
    public bool shades = true;
    readonly List<FolkAsked> asked = new();
    readonly List<FolkNow> now = new();
    readonly List<(float shown, float whole, float metres)> bands = new();
    CityFolk folk;
    CityFolkLaid laid;
    CrowdTogetherDrawn people, nearest, cloaks;
    HeldTogetherDrawn things;
    Material look, fading, talking, thingLook;
    Texture2D colours, thingColours;
    Texture2DArray acts;
    int handed;
    bool failed;

    public int near, middle, less, far, draws, triangles;

    public static CityFolkDrawn Of(string theme) => CityWardrobe.On && CityWardrobe.Of(theme) is { } city ? Kept(city, false) : null;

    public static CityFolkDrawn Kept(string city, bool towns)
    {
        var kept = Resources.Load<TextAsset>(CityWardrobe.Folder + "/" + city);
        return kept == null ? null : new CityFolkDrawn(kept.bytes, towns);
    }

    CityFolkDrawn(byte[] kept, bool towns)
    {
        making = Task.Run(() => new CityPacked(new CityWardrobe(kept), towns));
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
        if (laid == null)
        {
            if (failed || !making.IsCompleted) return false;
            if (making.Exception != null)
            {
                failed = true;
                Debug.LogError("CITY CLOTHES failed: " + making.Exception.InnerException);
                return false;
            }
            Opened(making.Result);
            return true;
        }
        if (handed < making.Result.outfits.Length) Hand(handed++);
        return true;
    }

    void Opened(CityPacked packed)
    {
        folk = new CityFolk(packed.wardrobe) { cloakReady = Draped };
        laid = new CityFolkLaid(packed);
        string city = packed.wardrobe.city;
        people = new CrowdTogetherDrawn(laid.people, city + ": everybody", "people");
        nearest = new CrowdTogetherDrawn(laid.nearest, city + ": the nearest", "people whose faces move", true);
        cloaks = new CrowdTogetherDrawn(laid.cloaks, city + ": rain cloaks", "rain cloaks");
        things = new HeldTogetherDrawn(laid.things, city + ": what they hold", "what people hold");
        thingLook = StandInLooks.Paletted(KitDrawn.Paint(KitLook.Cloth), thingColours = Pictured("The colours of things", PersonThings.Colours, PersonThings.Colours.Length, 1), "What the city's people hold");
        thingLook.SetFloat("_Smoothness", PersonPart.VillagersGloss);
        colours = Pictured(city + "'s people's colours", packed.colours, packed.wide, packed.High);
        acts = new Texture2DArray(packed.outfits[0].bake.Width, packed.Rows, packed.outfits.Length, TextureFormat.RGBAHalf, false, true) { name = city + "'s people's acts", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        look = Wears(Look, colours);
        talking = Wears(Talking, colours);
        fading = Unseen(Wears(Fading, colours));
    }

    void Hand(int outfit)
    {
        var bake = making.Result.outfits[outfit].bake;
        Page(acts, outfit, bake.halves, bake.Width, bake.rows);
        laid.Ready(outfit);
    }

    public static void Page(Texture2DArray book, int page, ushort[] halves, int wide, int high)
    {
        var one = new Texture2D(wide, high, TextureFormat.RGBAHalf, false, true);
        one.SetPixelData(halves, 0);
        one.Apply(false, true);
        Graphics.CopyTexture(one, 0, 0, 0, 0, wide, high, book, page, 0, 0, 0);
        Object.Destroy(one);
    }

    static Material Unseen(Material m)
    {
        foreach (string pass in new[] { "DepthOnly", "DepthNormals" }) m.SetShaderPassEnabled(pass, false);
        return m;
    }

    Material Wears(string look, Texture2D colours)
    {
        var m = new Material(Resources.Load<Material>(look)) { name = look + ", " + making.Result.wardrobe.city };
        m.SetTexture("_BaseMap", colours);
        m.SetTexture("_CrowdBones", acts);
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

    public static CrowdSight Sight(Camera cam)
    {
        Vector3 light = Shader.GetGlobalVector(lightId);
        var at = cam.transform;
        return new CrowdSight(at.position, at.forward, at.up, cam.fieldOfView, cam.aspect, light.sqrMagnitude > 0.5f ? light.normalized : Vector3.up);
    }

    public void Draw(double world, Camera cam, int layer, LampsCarried lamps)
    {
        if (!Handed() || !HandedOut()) return;
        folk.weather = weather;
        var eye = cam.transform.position;
        if (weather.rain > 0f || weather.wind > FolkWeather.Wraps || weather.cold > FolkWeather.Wraps) Drapes();
        folk.Now(asked, world, eye, now);
        laid.Begin(world, eye, shades, Sight(cam));
        for (int i = 0; i < now.Count; i++)
        {
            var (shown, whole, metres) = bands[i];
            laid.Put(now[i], CityPeople.Band(SmallLevels.Whole(shown, whole)), CityPeople.Band(SmallLevels.Plain(shown, whole)), metres);
        }
        laid.End();
        if (lamps != null)
            foreach (var (at, metres) in laid.lamps) lamps.Put(at, metres);
        (near, middle, less, far) = (laid.near, laid.middle, laid.less, laid.far);
        people.Hand();
        people.Draw(CrowdSet.Picture, look, ShadowCastingMode.Off, layer);
        people.Draw(CrowdSet.Fading, fading, ShadowCastingMode.Off, layer);
        people.Draw(CrowdSet.ShadeNear, look, ShadowCastingMode.ShadowsOnly, layer);
        people.Draw(CrowdSet.ShadeFar, look, ShadowCastingMode.ShadowsOnly, layer);
        nearest.Hand();
        nearest.Draw(CrowdSet.Picture, talking, ShadowCastingMode.Off, layer);
        Cloaks(world, layer);
        things.Draw(thingLook, shades, layer);
        draws = people.draws + nearest.draws + cloaks.draws + things.draws;
        triangles = people.triangles + nearest.triangles + cloaks.triangles + things.triangles;
    }

    public static Mesh Meshed(HeldShape s, string name)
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
        people?.Dispose();
        nearest?.Dispose();
        cloaks?.Dispose();
        things?.Dispose();
        foreach (var o in new Object[] { look, fading, talking, thingLook, colours, thingColours, acts, cloakLook, cloakFading, cloakColours, cloakRows })
            if (o != null) Object.Destroy(o);
        gone = true;
        laid = null;
        failed = true;
    }
}
