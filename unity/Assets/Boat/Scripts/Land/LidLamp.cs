using System.Collections.Generic;
using UnityEngine;

// A lamp with a lid as it stands in the game (brief 331, -a-lamp-with-a-lid): its clay, its horn and its lid drawn from LidLampShape, a light on what is near it while the lid is up, and what this machine knows of its lid: its own hand's (LampLid) or another machine's winks (WinkLine). LidLamps finds the hand and tells the winks, LidLampsFar draws it from afar; a loose thing wears one, and so may a window.
public sealed class LidLamp : MonoBehaviour
{
    public static readonly List<LidLamp> All = new();

    public const float Reach = 11f, Lamp = 1.5f, GroundReach = 5f, GroundBright = 1.8f, PaneGlows = 2.4f;
    public static readonly Color Light = new(1f, 0.6f, 0.27f);
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor"), BaseId = Shader.PropertyToID("_BaseColor");

    public Loose Thing { get; private set; }
    public float Flame { get; set; } = 1f;
    public bool Mine { get; private set; }
    public LampLid.State Lid { get; private set; } = LampLid.Begin(true);
    public WinkLine Line { get; } = new(true);
    public bool SeenFar { get; set; }
    public bool Gripped { get; set; }

    Transform hood;
    Light glow;
    MeshRenderer pane;
    MaterialPropertyBlock tint;
    float open = 1f, shown = -1f;
    bool rests = true;

    public Vector3 FlameAt => transform.TransformPoint(Vector3.up * LidLampShape.FlameAt);
    public Vector3 LidHandle => transform.TransformPoint(LidLampShape.LidAt(open) + LidLampShape.LidTurn(open) * LidLampShape.LidHeld);
    public bool LidUp => Mine ? Lid.Shows : Line.Open;
    public bool Shows => Flame > 0f && LidUp;
    public float Bright => Flame * open;
    public bool HandOnTheLid => Mine ? Lid.held : !Line.Quieted(GameClock.World);
    public float Told => Flame <= 0f ? 0f : rests ? 1f : 0.5f;

    public static LidLamp Make(GameObject go, Loose thing)
    {
        var lamp = go.AddComponent<LidLamp>();
        lamp.Thing = thing;
        var look = new GameObject("Look").transform;
        look.SetParent(go.transform, false);
        Drawn(look, "Clay", LidLampShape.Clay(), CityLooks.Clay);
        lamp.pane = Drawn(look, "Horn", LidLampShape.Pane(), CityLooks.LampGlass);
        lamp.hood = Drawn(look, "Lid", LidLampShape.Hood(), CityLooks.Clay).transform;
        lamp.glow = new GameObject("Flame").AddComponent<Light>();
        lamp.glow.transform.SetParent(go.transform, false);
        lamp.glow.transform.localPosition = Vector3.up * LidLampShape.FlameAt;
        lamp.glow.type = LightType.Point;
        lamp.glow.color = Light;
        lamp.glow.range = Reach;
        lamp.glow.shadows = LightShadows.None;
        lamp.tint = new MaterialPropertyBlock();
        return lamp;
    }

    public void Wears(Loose thing) => Thing = thing;

    static MeshRenderer Drawn(Transform look, string name, PartsMesh.Piece piece, string paint)
    {
        var mesh = new Mesh { name = "Lidded lamp, " + name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(piece.vertices);
        mesh.SetNormals(piece.normals);
        mesh.SetUVs(0, piece.uvs);
        mesh.SetTriangles(piece.triangles, 0);
        mesh.RecalculateBounds();
        var go = new GameObject(name);
        go.transform.SetParent(look, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = KitDrawn.Material(paint);
        drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return drawn;
    }

    void OnEnable() => All.Add(this);

    void OnDisable() => All.Remove(this);

    void OnDestroy()
    {
        foreach (var drawn in GetComponentsInChildren<MeshFilter>(true)) Destroy(drawn.sharedMesh);
    }

    public void Hand(bool hand, bool looksAtIt, float dt)
    {
        if (!Mine)
        {
            Mine = true;
            Lid = LampLid.Begin(Line.Open);
        }
        bool was = Lid.up;
        Lid = LampLid.Step(Lid, hand, looksAtIt, dt);
        rests = Lid.rests;
        if (Lid.up != was && Thing != null) Shared.Send.Wink(WinkLine.Packed(Thing.Id, GameClock.World, Lid.up));
    }

    public void Hear(double at, bool up)
    {
        if (Mine) Theirs();
        Line.Hear(at, up, GameClock.World);
    }

    public void Theirs()
    {
        if (!Mine) return;
        Line.Rests(Lid.rests, double.PositiveInfinity);
        Mine = false;
    }

    public void Rests(bool up)
    {
        if (Mine) Lid = Lid.held || Lid.rests == up ? Lid : LampLid.Begin(up);
        else Line.Rests(up, GameClock.World);
        rests = up;
    }

    public void Follow(float told)
    {
        Flame = told > 0f ? 1f : 0f;
        if (told > 0f && !Mine) Rests(told > 0.75f);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("LidLamp.LateUpdate");
        if (!Mine)
        {
            Line.Shown(GameClock.World);
            if (Line.Quieted(GameClock.World)) rests = Line.Open;
        }
        open = Mine ? Lid.open : Mathf.MoveTowards(open, Line.Open ? 1f : 0f, GameClock.Step / LampLid.Turns);
        float bright = Bright > 0f ? Bright * Torch.Flicker((float)(GameClock.Now % 1000.0), Thing != null ? Thing.Id : 7) : 0f;
        glow.enabled = bright > 0.01f;
        if (glow.enabled) glow.intensity = Lamp * bright;
        if (Mathf.Abs(open - shown) > 0.001f)
        {
            hood.localRotation = LidLampShape.LidTurn(open);
            hood.localPosition = LidLampShape.LidAt(open);
            shown = open;
        }
        tint.SetColor(EmissionId, Light * (PaneGlows * bright));
        tint.SetColor(BaseId, Color.Lerp(new Color(0.42f, 0.3f, 0.18f), new Color(1f, 0.86f, 0.6f) * PaneGlows, bright));
        pane.SetPropertyBlock(tint);
    }
}
