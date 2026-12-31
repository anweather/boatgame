// The dark place nearest the eye handed to the shaders (-dark-places, DarkPlaces, Dark/Shaders/DarkPlaces.hlsl): its box of light as three small textures, sent when it is reached and when a group of its lamps is dimmed, its way into the world every frame, the sun's beam through its roof and the dust in it, the lamps in hands with their one shadow, and how far the eye has opened. Out of doors, with no such place near, the shaders are the ones without it and this asks one distance a place a frame.
using System.Collections.Generic;
using UnityEngine;

public class DarkPlacesShown : MonoBehaviour
{
    public const float DustThick = 0.0032f, DustDrifts = 0.5f, DriftRate = 0.02f, BeamLong = 220f, SumsApart = 0.2f, PushedBy = 0.8f;
    const string DustLook = "Dark beam";
    const int Around = 32, ReadyFrames = 3;

    static class Compiled
    {
        static readonly UnityEngine.Rendering.GlobalKeyword word = UnityEngine.Rendering.GlobalKeyword.Create("DARK_PLACES");

        public static void In(bool on) => Shader.SetKeyword(word, on);
    }

    static readonly int ToBoxId = Shader.PropertyToID("_DarkToBox"), CellId = Shader.PropertyToID("_DarkCell"), MomentsId = Shader.PropertyToID("_DarkMoments"), HazeId = Shader.PropertyToID("_DarkHaze"), EyeId = Shader.PropertyToID("_DarkEye"),
        MouthId = Shader.PropertyToID("_DarkMouth"), ToSunId = Shader.PropertyToID("_DarkToSun"), GroupsId = Shader.PropertyToID("_DarkGroups"), LightId = Shader.PropertyToID("_DarkLight"), WayId = Shader.PropertyToID("_DarkWay"), ThrownId = Shader.PropertyToID("_DarkThrown"),
        LampAtId = Shader.PropertyToID("_HandLampAt"), LampOfId = Shader.PropertyToID("_HandLampOf"), LampsId = Shader.PropertyToID("_HandLamps"), OpensId = Shader.PropertyToID("_EyeOpens"), BlackId = Shader.PropertyToID("_EyeBlackness"), DustId = Shader.PropertyToID("_BeamDust");

    readonly EyeOpens eye = new();
    readonly HandLamps hands = new();
    readonly List<HandLamps.Lamp> told = new();
    readonly Vector4[] groups = new Vector4[LaidCorner.Groups / 4];
    DarkPlace shown;
    Texture3D light, way, thrown;
    Mesh cylinder;
    Material dust;
    bool compiled;
    int summed, readying = ReadyFrames;
    float sumAgain, sunSet = -1f;
    Vector3 air;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!DarkPlaces.On) return;
        var go = new GameObject("Dark places") { hideFlags = HideFlags.DontSave };
        DontDestroyOnLoad(go);
        go.AddComponent<DarkPlacesShown>();
    }

    void OnDisable()
    {
        Compiled.In(compiled = false);
        DarkPlaces.Now.here = false;
        DarkPlaces.Now.shadowed = -1;
    }

    void OnDestroy()
    {
        Let();
        Destroy(cylinder);
    }

    void Let()
    {
        Destroy(light);
        Destroy(way);
        Destroy(thrown);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("DarkPlacesShown.LateUpdate");
        DarkPlaces.TakeHands(told);
        var cam = Camera.main;
        if (cam == null) return;
        var at = cam.transform.position;
        foreach (var laid in DarkPlaces.All)
            if (laid.LaysAgain(GameClock.RealSeconds) is { } why) Debug.LogException(why);
        var place = DarkPlaces.Nearest(at, shown);
        if (place != shown)
        {
            shown = place;
            if (place != null) Send(place);
        }
        float sky = 1f, lamps = 0f;
        if (shown != null)
        {
            Follow(shown);
            Beam(shown, cam);
            hands.Take(told, at);
            var box = shown.Box;
            var within = shown.into(at);
            if (box.Holds(within))
            {
                var here = box.At(within);
                sky = here.sky;
                if (shown.thrown?.Invoke() is { } falls) sky = Mathf.Max(sky, falls.Fills(within, within.y - SunThrown.EyeOver));
                lamps = LaidLight.Bright(here.Lamps) / 3f;
                for (int i = 0; i < hands.Count; i++) lamps += shown.handShare * HandLamps.Falls(((Vector3)hands.at[i] - at).sqrMagnitude, hands.at[i].w) * (hands.of[i].x + hands.of[i].y + hands.of[i].z) / 3f;
            }
        }
        else
        {
            told.Clear();
            hands.Take(told, at);
        }
        float most = shown?.opensTo ?? EyeOpens.Most;
        eye.Step(EyeOpens.Wanted(DarkPlaces.Now.outside, sky, lamps * (shown?.lampsWeigh ?? 1f), most), GameClock.Step);
        bool near = shown != null;
        DarkPlaces.Now.here = near;
        DarkPlaces.Now.shadowed = near ? hands.Shadowed : -1;
        DarkPlaces.Now.torch = hands.ShadowedAt;
        bool wanted = near || eye.Open || readying-- > 0;
        if (wanted != compiled) Compiled.In(compiled = wanted);
        Shader.SetGlobalFloat(OpensId, eye.Gain);
        Shader.SetGlobalFloat(BlackId, eye.Blackness(shown?.blackness ?? 0f, most));
        Shader.SetGlobalVector(EyeId, new Vector4(sky, 0f, 0f, 0f));
        Shader.SetGlobalVectorArray(LampAtId, hands.at);
        Shader.SetGlobalVectorArray(LampOfId, hands.of);
        Shader.SetGlobalFloat(LampsId, near ? hands.Count : 0);
        if (!near) Shader.SetGlobalVector(CellId, Vector4.zero);
    }

    static Texture3D Made(DarkBox box, string name) => new(box.across, box.up, box.deep, TextureFormat.RGBA32, false, true) { name = name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };

    void Send(DarkPlace place)
    {
        Let();
        var box = place.Box;
        (light, way, thrown) = (Made(box, "Dark light"), Made(box, "Dark way"), Made(box, "Dark thrown"));
        way.SetPixels32(box.way);
        way.Apply(false);
        thrown.SetPixels32(box.thrown);
        thrown.Apply(false);
        Shader.SetGlobalTexture(LightId, light);
        Shader.SetGlobalTexture(WayId, way);
        Shader.SetGlobalTexture(ThrownId, thrown);
        summed = place.Changed - 1;
        sumAgain = 0f;
    }

    void Follow(DarkPlace place)
    {
        var box = place.Box;
        sumAgain -= GameClock.Step;
        if (summed != place.Changed && sumAgain <= 0f)
        {
            summed = place.Changed;
            sumAgain = SumsApart;
            box.Sum(place.groups);
            light.SetPixels32(box.light);
            light.Apply(false);
            air = Vector3.zero;
            for (int i = 0; i < box.Count; i += 7) air += new Vector3(box.light[i].r * box.light[i].r, box.light[i].g * box.light[i].g, box.light[i].b * box.light[i].b);
            air *= LaidCorner.Brightest / 65025f * 7f / box.Count;
        }
        for (int g = 0; g < groups.Length; g++) groups[g] = new Vector4(place.groups[g * 4], place.groups[g * 4 + 1], place.groups[g * 4 + 2], place.groups[g * 4 + 3]);
        Vector3 from = place.into(Vector3.zero), x = place.into(Vector3.right) - from, y = place.into(Vector3.up) - from, z = place.into(Vector3.forward) - from;
        var to = Matrix4x4.identity;
        for (int row = 0; row < 3; row++) to.SetRow(row, new Vector4(x[row], y[row], z[row], from[row] - box.low[row]) / box.size[row]);
        Shader.SetGlobalMatrix(ToBoxId, to);
        Shader.SetGlobalVector(CellId, new Vector4(PushedBy * box.size.x / box.across, PushedBy * box.size.y / box.up, PushedBy * box.size.z / box.deep, 1f));
        Shader.SetGlobalVector(HazeId, air);
        Shader.SetGlobalVectorArray(GroupsId, groups);
    }

    void Beam(DarkPlace place, Camera cam)
    {
        var sun = RenderSettings.sun;
        if (place.beam == null || sun == null)
        {
            Shader.SetGlobalVector(MouthId, Vector4.zero);
            Shader.SetGlobalVector(ToSunId, Vector4.zero);
            return;
        }
        var falls = place.thrown?.Invoke() ?? place.beam.Now(-sun.transform.forward);
        var toSun = falls.toSun;
        float open = falls.open;
        if (place.thrown != null && place.Box.Holds(place.into(cam.transform.position))) Shines(sun, toSun, place.sunWeighs);
        var mouth = falls.mouth - place.into(Vector3.zero);
        Shader.SetGlobalVector(MouthId, new Vector4(mouth.x, mouth.y, mouth.z, falls.radius));
        Shader.SetGlobalVector(ToSunId, new Vector4(toSun.x, toSun.y, toSun.z, open));
        Shader.SetGlobalVector(MomentsId, place.beam.Weights(toSun));
        if (open <= 0f) return;
        if (cylinder == null) cylinder = Cylinder();
        if (dust == null) dust = Resources.Load<Material>(DustLook);
        if (dust == null) return;
        dust.SetVector(DustId, new Vector4(DustThick, BeamLong, (float)(GameClock.Now % 3600.0) * DriftRate, DustDrifts));
        Graphics.DrawMesh(cylinder, Matrix4x4.identity, dust, 0, cam, 0, null, false, false);
    }

    void Shines(Light sun, Vector3 toSun, float weighs)
    {
        sun.transform.rotation = Quaternion.LookRotation(-toSun);
        if (sun.intensity != sunSet) sun.intensity = sunSet = sun.intensity * weighs;
    }

    static Mesh Cylinder()
    {
        var at = new Vector3[Around * 2 + 2];
        var tris = new int[Around * 12];
        for (int k = 0; k < Around; k++)
        {
            float a = k * Mathf.PI * 2f / Around;
            at[k] = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            at[Around + k] = at[k] + Vector3.up;
            int b = (k + 1) % Around, t = k * 12;
            (tris[t], tris[t + 1], tris[t + 2]) = (k, b, Around + k);
            (tris[t + 3], tris[t + 4], tris[t + 5]) = (b, Around + b, Around + k);
            (tris[t + 6], tris[t + 7], tris[t + 8]) = (Around * 2, b, k);
            (tris[t + 9], tris[t + 10], tris[t + 11]) = (Around * 2 + 1, Around + k, Around + b);
        }
        at[Around * 2 + 1] = Vector3.up;
        return new Mesh { name = "Sunbeam", vertices = at, triangles = tris, bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f), hideFlags = HideFlags.DontSave };
    }
}
