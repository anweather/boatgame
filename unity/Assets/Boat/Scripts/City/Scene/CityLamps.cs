using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The inn's light at dusk (C61, K36's Unity half): each inn lamp or inn fire the plan lays by an inn's door (CityPlan.furniture, as CityFurniture placed it) gets a warm point light and a small glowing flame at its cup, lit while its city's night says its lamps are (C111: CityNight.LampsLit, the hours of its people's day, in its night's colours, Lay's night) by the sky's hour of the game's world time (CityFaces.Hour), the same on every machine, flickering a little by the game's clock; a fire stands lower and burns brighter than a lamp; and a small lamp on each inn table within TableFrom of an inn's light (C64: the tables sat outside the door's lamp's light, their sitters dark figures). The lamp posts (F55; the user, 2026-11-30: the near city lights its lamp posts, so the skyline's lights hand over to real ones): every lamp post the plan lays has its flame drawn in one mesh (Boat/City Windows, added warm, faded out from FadesFrom to GoneBy as the lit windows are) and every lamp post, inn lamp and inn fire a point of light where the skyline puts it (Boat/Far Lights, CitySkyline.LightOver over the ground, its colour, fading in over the same distances), both lit by LitBy (the skyline's hours, coming on over ComesOnOver); only the PostLights nearest the eye within PostLightWithin have a real light. NightShown off (-no-night-lights, or set for a picture) leaves the posts dark and the near city's glows out (CityWindowsShown).
public class CityLamps : MonoBehaviour
{
    public const float LampHigh = 0.92f, FireHigh = 0.5f, LampRange = 12f, FireRange = 16f, LampBright = 2.6f, FireBright = 4f, FlameSize = 0.11f, TableFrom = 14f, TableHigh = 0.86f, TableRange = 5f, TableBright = 1.4f;
    public const string NightOffFlag = "-no-night-lights", LampPost = CityFurniture.LampPost;
    public const float ComesOnOver = PostFlame.ComesOnOver, FadesFrom = 300f, GoneBy = 500f, PostHigh = CityFurniture.PostHigh, PostBright = PostFlame.Bright, PostRange = PostFlame.LightReach, PostLightBright = PostFlame.LightBright, PostLightWithin = PostFlame.LightWithin, PostsEvery = 0.25f;
    public const int PostLights = PostFlame.Lights;

    public static readonly bool NightShown = !CommandLine.Has(NightOffFlag);

    static readonly int BrightId = Shader.PropertyToID("_Bright"), FadeId = Shader.PropertyToID("_Fade"), LitId = Shader.PropertyToID("_Lit"), NearFromId = Shader.PropertyToID("_NearFrom"), NearToId = Shader.PropertyToID("_NearTo");

    readonly List<(Light light, GameObject flame, float bright)> lamps = new();
    readonly List<Vector3> posts = new();
    readonly Light[] postLights = new Light[PostLights];
    readonly List<(float far, int post)> nearest = new();
    Transform postsRoot;
    Mesh flames, points;
    Material flameMaterial, pointMaterial;
    MeshRenderer flamesDrawn, pointsDrawn;
    float nextPosts, litNow = -1f;
    bool shownNow = true;
    public System.Action<float> burns;
    public int PostsLit { get; private set; }
    public int PostLightsOn { get; private set; }
    public bool Lit { get; private set; }
    public CityNight Night { get; private set; } = CityNights.Unlit;

    public void LayPosts(Transform root, IEnumerable<CityFurniture.Placed> placed, System.Func<Vector2, float> ground, Shader windows, Shader farLights, float paving)
    {
        if (windows == null) return;
        postsRoot = new GameObject("Lamp posts lit").transform;
        postsRoot.SetParent(root, false);
        var mesh = new KitMesh { plainBones = true };
        var skin = mesh.Of(CityLooks.Window);
        var flameColours = new List<Color>();
        var at = new List<Vector3>();
        var colours = new List<Color>();
        var corners = new List<Vector2>();
        var tris = new List<int>();
        float headHigh = PostHigh;
        foreach (var p in placed)
        {
            bool post = p.kind == LampPost;
            if (!post && p.kind != CitySkyline.InnLamp && p.kind != CitySkyline.InnFire) continue;
            float y = ground(p.at);
            if (post)
            {
                var head = new Vector3(p.at.x, y, p.at.y) + (p.flame ?? Vector3.up * PostHigh);
                posts.Add(head);
                headHigh = head.y - y;
                mesh.Add(PostFlame.Shape(head), Vector3.zero, Quaternion.identity);
                for (int i = flameColours.Count; i < skin.vertices.Count; i++) flameColours.Add(PostFlame.At(Night.look.flame, PostFlame.Up(head, skin.vertices[i])));
            }
            int first = at.Count;
            foreach (var c in new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) })
            {
                at.Add(new Vector3(p.at.x, y + (p.flame is { } hung && hung.y > ShipsLaid.HighLamp ? hung.y : CitySkyline.LightOver), p.at.y));
                colours.Add(p.kind == CitySkyline.InnFire ? Night.look.farFire : Night.look.farLamp);
                corners.Add(c);
            }
            tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        flames = new Mesh { name = "Lamp posts' flames", hideFlags = HideFlags.DontSave };
        flames.SetVertices(skin.vertices);
        flames.SetNormals(skin.normals);
        flames.SetColors(flameColours);
        flames.SetTriangles(skin.triangles, 0);
        flameMaterial = new Material(windows) { name = "Lamp posts' flames", hideFlags = HideFlags.DontSave };
        flameMaterial.SetVector(FadeId, new Vector4(FadesFrom, GoneBy, 0f, 0f));
        flameMaterial.SetFloat(BrightId, 0f);
        flamesDrawn = Drawn("Flames", flames, flameMaterial);
        if (farLights != null && at.Count > 0)
        {
            points = new Mesh { name = "City lamps, far", hideFlags = HideFlags.DontSave };
            points.SetVertices(at);
            points.SetColors(colours);
            points.SetUVs(0, corners);
            points.SetTriangles(tris, 0);
            pointMaterial = new Material(farLights) { name = "City lamps, far", hideFlags = HideFlags.DontSave };
            pointMaterial.SetFloat(LitId, 0f);
            pointMaterial.SetFloat(NearFromId, FadesFrom);
            pointMaterial.SetFloat(NearToId, GoneBy);
            pointsDrawn = Drawn("Points", points, pointMaterial);
        }
        var fit = GroundLamps.FittedTo(headHigh, PostRange, PostLightBright, paving);
        for (int i = 0; i < PostLights; i++)
        {
            var go = new GameObject("Lamp post's light");
            go.transform.SetParent(postsRoot, false);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = Night.look.light;
            light.range = PostRange;
            light.intensity = PostLightBright;
            light.shadows = LightShadows.None;
            light.enabled = false;
            GroundLampsLit.Hang(light, fit);
            postLights[i] = light;
        }
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY lamp posts: {0} lit at night ({1} flame triangles, {2} far points with the inns' lamps and fires), {3} real lights at most", posts.Count, skin.Triangles, at.Count / 4, PostLights));
    }

    MeshRenderer Drawn(string name, Mesh mesh, Material material)
    {
        var go = new GameObject(name);
        go.transform.SetParent(postsRoot, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.lightProbeUsage = LightProbeUsage.Off;
        r.reflectionProbeUsage = ReflectionProbeUsage.Off;
        return r;
    }

    void OnDestroy()
    {
        if (flameMaterial != null) Destroy(flameMaterial);
        if (pointMaterial != null) Destroy(pointMaterial);
        if (flames != null) Destroy(flames);
        if (points != null) Destroy(points);
    }

    void LightPosts(float hour)
    {
        if (postsRoot == null) return;
        float lit = NightShown ? Night.LitBy(hour, ComesOnOver) : 0f;
        if (!Mathf.Approximately(lit, litNow) || shownNow != NightShown)
        {
            litNow = lit;
            shownNow = NightShown;
            flameMaterial.SetFloat(BrightId, PostBright * lit);
            burns?.Invoke(PostBright * lit);
            if (pointMaterial != null) pointMaterial.SetFloat(LitId, lit);
            flamesDrawn.enabled = lit > 0f;
            if (pointsDrawn != null) pointsDrawn.enabled = lit > 0f;
        }
        PostsLit = lit > 0f ? posts.Count : 0;
        if (!GameClock.Reached(nextPosts)) return;
        nextPosts = GameClock.Next(PostsEvery);
        var cam = Camera.main;
        nearest.Clear();
        if (lit > 0f && cam != null)
        {
            var eye = postsRoot.InverseTransformPoint(cam.transform.position);
            for (int i = 0; i < posts.Count; i++)
            {
                float far = (posts[i] - eye).sqrMagnitude;
                if (far < PostLightWithin * PostLightWithin) nearest.Add((far, i));
            }
            nearest.Sort((a, b) => a.far.CompareTo(b.far));
        }
        int on = 0;
        for (int i = 0; i < PostLights; i++)
        {
            var light = postLights[i];
            bool use = i < nearest.Count;
            if (use)
            {
                light.transform.localPosition = posts[nearest[i].post];
                light.intensity = PostLightBright * lit;
                on++;
            }
            if (light.enabled != use) light.enabled = use;
        }
        PostLightsOn = on;
    }

    public void Lay(Transform root, IEnumerable<CityFurniture.Placed> placed, System.Func<Vector2, float> ground, Material glow, CityNight night, float paving)
    {
        Night = night ?? CityNights.Unlit;
        var lit = new List<Vector2>();
        var fits = new Dictionary<(float high, float range, float bright), LampFit>();
        foreach (var p in placed)
            if (p.kind == "inn fire" || p.kind == "inn lamp") lit.Add(p.at);
        foreach (var p in placed)
        {
            bool fire = p.kind == "inn fire", table = p.kind == "inn table" && lit.Exists(a => (a - p.at).sqrMagnitude < TableFrom * TableFrom);
            if (!fire && !table && p.kind != "inn lamp") continue;
            var go = new GameObject(fire ? "Inn fire" : table ? "Inn table's lamp" : "Inn lamp");
            go.transform.SetParent(root, false);
            go.transform.localPosition = new Vector3(p.at.x, ground(p.at), p.at.y) + (p.flame ?? Vector3.up * (fire ? FireHigh : table ? TableHigh : LampHigh));
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = Night.look.light;
            light.range = fire ? FireRange : table ? TableRange : LampRange;
            light.shadows = LightShadows.None;
            light.enabled = false;
            var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(flame.GetComponent<Collider>());
            flame.name = "Flame";
            flame.transform.SetParent(go.transform, false);
            flame.transform.localScale = new Vector3(FlameSize, FlameSize * 1.6f, FlameSize) * (fire ? 2.5f : table ? 0.7f : 1f);
            var r = flame.GetComponent<MeshRenderer>();
            r.sharedMaterial = glow;
            r.shadowCastingMode = ShadowCastingMode.Off;
            flame.SetActive(false);
            float bright = fire ? FireBright : table ? TableBright : LampBright;
            float high = Mathf.Round((go.transform.localPosition.y - ground(p.at)) * 100f) * 0.01f;
            if (!fits.TryGetValue((high, light.range, bright), out var fit)) fits[(high, light.range, bright)] = fit = GroundLamps.FittedTo(high, light.range, bright, paving);
            GroundLampsLit.Hang(light, fit);
            lamps.Add((light, flame, bright));
        }
        Debug.Log("CITY inn lights: " + lamps.Count);
    }

    void Update()
    {
        using var cost = Cost.Of("CityLamps.Update");
        LightPosts(CityFaces.Hour);
        bool lit = Night.LampsLit(CityFaces.Hour);
        Lit = lit;
        float t = (float)(GameClock.Now % 1000.0);
        for (int i = 0; i < lamps.Count; i++)
        {
            var (light, flame, bright) = lamps[i];
            if (light.enabled != lit)
            {
                light.enabled = lit;
                flame.SetActive(lit);
            }
            if (!lit) continue;
            light.intensity = bright * (0.88f + 0.08f * Mathf.Sin(t * 9f + i * 2f) + 0.04f * Mathf.Sin(t * 21.3f + i));
        }
    }
}
