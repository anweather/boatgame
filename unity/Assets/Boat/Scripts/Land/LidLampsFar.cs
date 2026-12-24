using System.Collections.Generic;
using UnityEngine;

// The lidded lamps seen from afar (brief 331): each open one as a point of a few pixels or as nothing, by LampSeen from the air, the hour, the moon and one's own open lamp, all of them one small mesh in the far lights' own shader, which sinks them by the world's curve and hides them behind the sea and the hills. Nothing is drawn while none is seen.
public sealed class LidLampsFar : MonoBehaviour
{
    public const float From = 25f, BrightPoint = 3.2f, NoShrinking = 1e7f, Crest = 0f;

    static readonly Vector2[] Corners = { new(-1f, -1f), new(1f, -1f), new(1f, 1f), new(-1f, 1f) };
    readonly List<Vector3> at = new();
    readonly List<Color> colours = new();
    readonly List<Vector2> corners = new();
    readonly List<int> triangles = new();
    public static readonly List<FarFlame> Others = new();
    public System.Func<Material> FarLook { get; set; }

    Mesh mesh;
    Material look;

    void LateUpdate()
    {
        using var cost = Cost.Of("LidLampsFar.LateUpdate");
        var cam = Camera.main;
        var sky = SkyInScene.Handed;
        if (cam == null || !sky.Here) return;
        at.Clear();
        colours.Clear();
        corners.Clear();
        triangles.Clear();
        var eye = cam.transform.position;
        float level = SeaInScene.Handed.Here ? SkyFaces.SeaLevel : 0f, radius = WorldShapes.Now.Radius;
        float needs = LampSeen.Needs(Torches.Daylight(sky.Hour), MoonUp(sky.InScene), OwnOpen());
        var air = sky.InScene.AirHere;
        foreach (var lamp in LidLamp.All)
        {
            var flame = lamp.FlameAt;
            float metres = (flame - eye).magnitude, reaches = LampSeen.Reaches(LampSeen.Candles, metres, air);
            lamp.SeenFar = lamp.Shows && !air.under && LampSeen.Sees(lamp.SeenFar, reaches, needs) && LampSeen.Clear(eye.y - level, flame.y - level, metres, radius, Crest);
            if (lamp.SeenFar && metres > From) Point(flame, LampSeen.Pixels(reaches, needs) * Screen.height / 1080f, LampSeen.Bright(reaches, needs) / Mathf.Max(air.Seen(metres), 0.02f));
        }
        foreach (var other in Others)
        {
            float metres = (other.at - eye).magnitude, reaches = LampSeen.Reaches(other.candles, metres, air);
            bool sees = !air.under && metres < other.to && LampSeen.Sees(false, reaches, needs) && LampSeen.Clear(eye.y - level, other.at.y - level, metres, radius, Crest);
            if (sees && metres > other.from) Point(other.at, LampSeen.Pixels(reaches, needs) * Screen.height / 1080f, LampSeen.Bright(reaches, needs) / Mathf.Max(air.Seen(metres), 0.02f));
        }
        if (at.Count == 0) return;
        if (!Ready()) return;
        mesh.Clear();
        mesh.SetVertices(at);
        mesh.SetColors(colours);
        mesh.SetUVs(0, corners);
        mesh.SetTriangles(triangles, 0, false);
        mesh.bounds = new Bounds(eye, Vector3.one * (FarFlame.Farthest * 2f));
        Graphics.DrawMesh(mesh, Matrix4x4.identity, look, 0, null, 0, null, false, false);
    }

    static float MoonUp(Sky sky) => sky.MoonLit * Mathf.Clamp01(sky.MoonDirection.y * 4f);

    static bool OwnOpen()
    {
        foreach (var lamp in LidLamp.All)
            if (lamp.Mine && lamp.Shows && lamp.Thing != null && lamp.Thing.State == LooseState.Held) return true;
        return false;
    }

    void Point(Vector3 where, float pixels, float bright)
    {
        int first = at.Count;
        var c = LidLamp.Light;
        foreach (var corner in Corners)
        {
            at.Add(where);
            corners.Add(corner);
            colours.Add(new Color(c.r * bright, c.g * bright, c.b * bright, pixels));
        }
        foreach (int k in new[] { 0, 1, 2, 0, 2, 3 }) triangles.Add(first + k);
    }

    bool Ready()
    {
        if (look != null) return true;
        look = FarLook?.Invoke();
        if (look == null) return false;
        mesh = new Mesh { name = "Lidded lamps, far", hideFlags = HideFlags.DontSave };
        mesh.MarkDynamic();
        look.SetFloat("_Lit", 1f);
        look.SetFloat("_Size", 1f);
        look.SetFloat("_SizeTo", NoShrinking);
        look.SetFloat("_Least", 1f);
        look.SetFloat("_Bright", BrightPoint);
        return true;
    }

    void OnDestroy()
    {
        if (mesh != null) Destroy(mesh);
        if (look != null) Destroy(look);
    }
}
