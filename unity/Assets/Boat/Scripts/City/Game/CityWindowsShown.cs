using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A great city's lit windows in play (F53; the user, 2026-11-30: "Lamps and lit windows"): once its doors and rooms are made (CityIndoorsShown), every window part of its buildings (KitRecipe.windows) is one mesh of panes (Boat/City Windows, faded out from PanesFadeFrom to PanesGoneBy) and every building with one a point of light at its front window (Boat/Far Lights, fading in over the same distances), so a house's light reads from the street and from the sea alike; each building's light is its people's (CityWindows.Near: who is in, by its first doorway's state and its hearth, CityIndoorsShown.Burning; a building with no doorway the far rule, CityWindows.Far), read again every StepEvery of the game clock, and the colours sent only when one changed. -no-windows leaves the layer out, near and on the skyline (before and after).
public class CityWindowsShown : MonoBehaviour
{
    public const string OffFlag = "-no-windows";
    public const float StepEvery = 0.5f, PanesFadeFrom = 300f, PanesGoneBy = 500f;

    static readonly int LitId = Shader.PropertyToID("_Lit"), NearFromId = Shader.PropertyToID("_NearFrom"), NearToId = Shader.PropertyToID("_NearTo"), FadeId = Shader.PropertyToID("_Fade");

    public static bool Off => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), OffFlag) >= 0;

    public static CityWindowsShown Instance { get; private set; }

    sealed class Lit
    {
        public int seed, doorway = -1, paneFrom, paneTo, point = -1;
        public float now = -1f;
    }

    readonly List<Lit> lit = new();
    CityIndoorsShown indoors;
    Mesh panes, points;
    Material paneMaterial, pointMaterial;
    Color[] paneColours, pointColours;
    float nextStep;

    public int Buildings => lit.Count;
    public int Panes { get; private set; }
    public int LitNow { get; private set; }
    public string Said { get; private set; } = "not made";

    public static void Begin(CityIndoorsShown indoors, CityScene city)
    {
        if (Off || indoors == null || indoors.Indoors == null || city == null || city.windows == null) return;
        var go = new GameObject("Lit windows");
        go.transform.SetParent(city.transform, false);
        go.transform.position = new Vector3(city.Centre.x, 0f, city.Centre.y);
        var w = go.AddComponent<CityWindowsShown>();
        w.indoors = indoors;
        w.Make(city);
    }

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (paneMaterial != null) Destroy(paneMaterial);
        if (pointMaterial != null) Destroy(pointMaterial);
        if (panes != null) Destroy(panes);
        if (points != null) Destroy(points);
    }

    void Make(CityScene city)
    {
        var made = indoors.Indoors;
        var mesh = new KitMesh { plainBones = true };
        var pane = mesh.Of(CityLooks.Window);
        var at = new List<Vector3>();
        var corners = new List<Vector2>();
        var tris = new List<int>();
        var firstDoorway = new Dictionary<int, int>();
        foreach (var d in made.doorways)
            if (!firstDoorway.ContainsKey(d.kit)) firstDoorway[d.kit] = d.index;
        for (int k = 0; k < made.kits.Count; k++)
        {
            var kit = made.kits[k];
            if (kit.recipe.windows.Count == 0) continue;
            var l = new Lit { paneFrom = pane.vertices.Count, seed = CityWindows.SeedOf(new Vector2(kit.corner.x, kit.corner.z)) };
            float mirror = kit.mirrored ? kit.recipe.frontage : float.NaN;
            var front = kit.recipe.windows[0];
            foreach (var w in kit.recipe.windows)
            {
                mesh.Add(w, kit.corner, kit.turn, mirror);
                if (w.at.z < front.at.z) front = w;
            }
            l.paneTo = pane.vertices.Count;
            var local = front.at - Vector3.forward * (front.size.z * 0.5f + CityWindows.PointOut);
            if (kit.mirrored) local.x = kit.recipe.frontage - local.x;
            l.point = at.Count;
            int first = at.Count;
            foreach (var c in new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) })
            {
                at.Add(kit.corner + kit.turn * local);
                corners.Add(c);
            }
            tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            if (firstDoorway.TryGetValue(k, out int dw)) l.doorway = dw;
            lit.Add(l);
        }
        Panes = pane.Triangles / 12;
        paneColours = new Color[pane.vertices.Count];
        pointColours = new Color[at.Count];
        panes = new Mesh { name = "City windows, panes", hideFlags = HideFlags.DontSave, indexFormat = pane.vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        panes.SetVertices(pane.vertices);
        panes.SetNormals(pane.normals);
        panes.SetColors(paneColours);
        panes.SetTriangles(pane.triangles, 0);
        points = new Mesh { name = "City windows, points", hideFlags = HideFlags.DontSave };
        points.SetVertices(at);
        points.SetColors(pointColours);
        points.SetUVs(0, corners);
        points.SetTriangles(tris, 0);
        paneMaterial = new Material(city.windows) { name = "City windows", hideFlags = HideFlags.DontSave };
        paneMaterial.SetVector(FadeId, new Vector4(PanesFadeFrom, PanesGoneBy, 0f, 0f));
        Drawn("Panes", panes, paneMaterial);
        if (city.farLights != null)
        {
            pointMaterial = new Material(city.farLights) { name = "City windows, far", hideFlags = HideFlags.DontSave };
            pointMaterial.SetFloat(LitId, 1f);
            pointMaterial.SetFloat(NearFromId, PanesFadeFrom);
            pointMaterial.SetFloat(NearToId, PanesGoneBy);
            Drawn("Points", points, pointMaterial);
        }
        Said = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} buildings with window parts, {1} panes, {2} triangles, {3} with a doorway's people", lit.Count, Panes, pane.Triangles + tris.Count / 3, lit.FindAll(x => x.doorway >= 0).Count);
        Debug.Log("CITY WINDOWS " + Said);
    }

    void Drawn(string name, Mesh mesh, Material material)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.lightProbeUsage = LightProbeUsage.Off;
        r.reflectionProbeUsage = ReflectionProbeUsage.Off;
    }

    static WindowIn WhoIs((float fire, float lamp) burning) =>
        burning.lamp >= CityIndoorsShown.LampNight || burning.fire >= CityIndoorsShown.FireEvening ? WindowIn.Awake
        : burning.lamp > 0f || burning.fire >= CityIndoorsShown.FireAsleep ? WindowIn.Asleep
        : WindowIn.Nobody;

    void Update()
    {
        using var cost = Cost.Of("CityWindowsShown.Update");
        if (!GameClock.Reached(nextStep) || panes == null) return;
        nextStep = GameClock.Next(StepEvery);
        float hour = CityFaces.Hour;
        var made = indoors != null ? indoors.Indoors : null;
        if (made == null) return;
        var face = CityFaces.People as CityPeopleFace;
        int day = face != null ? face.DayNow : 0;
        bool changed = false;
        int on = 0;
        foreach (var l in lit)
        {
            float now;
            if (l.doorway < 0) now = CityWindows.Far(l.seed, hour);
            else
            {
                var d = made.doorways[l.doorway];
                now = CityWindows.Near(l.seed, hour, WhoIs(CityIndoorsShown.Burning(made.Under(d, day, hour), true, hour, made.EmptyInn(d, day, hour))));
            }
            if (now > 0f) on++;
            if (Mathf.Approximately(now, l.now)) continue;
            l.now = now;
            changed = true;
            var c = CityWindows.Warm * now;
            c.a = 1f;
            for (int i = l.paneFrom; i < l.paneTo; i++) paneColours[i] = c;
            for (int i = l.point; i < l.point + 4; i++) pointColours[i] = c;
        }
        LitNow = on;
        if (!changed) return;
        panes.SetColors(paneColours);
        points.SetColors(pointColours);
    }
}
