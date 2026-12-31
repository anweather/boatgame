using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The huts' hearths drawn from one sum of the moment (#1709, -soft-flames; the gathering fire stays the game's own; World/HearthFlames): each frame the cards every burning fire is now, laid in one mesh a layer (smoke, bodies, tongues, sparks) and drawn with the game's own flame and smoke, in place of the particles, whose renderers are then off; and how bright the same cards are, for the fire's light. Far off the sparks and the smoke are left out. Without the switch none of this runs. Whoever burns a small fire elsewhere asks for the same looks (HearthLook, #595).
public partial class Village
{
    public const float SoftHearth = 0.42f, SoftFineWithin = 60f, SoftWind = 0.12f, SoftHot = 0.76f, SoftTear = 0.35f, SoftTongueTear = 0.7f, SoftDay = 0.86f, SoftToward = 0.3f, SoftMiddle = 1.5f, SoftReach = 10f;

    sealed class SoftLayer
    {
        public readonly List<Vector3> at = new();
        public readonly List<Color> colours = new();
        public readonly List<Vector4> uvs = new();
        public readonly List<int> triangles = new();
        public Mesh mesh;
        public Material look;
    }

    static readonly int DayCoolsId = Shader.PropertyToID("_DayCools"), DayTearId = Shader.PropertyToID("_DayTear"), ShimmerId = Shader.PropertyToID("_Shimmer"), OwnLightId = Shader.PropertyToID("_Glow"), FireHotId = Shader.PropertyToID("_FireHot"), TowardEyeId = Shader.PropertyToID("_TowardEye");
    static readonly Color SoftSmoke = new(0.16f, 0.1f, 0.06f, 0.42f), SoftSpark = new(1f, 0.62f, 0.24f);
    readonly SoftLayer[] soft = new SoftLayer[4];
    readonly Stack<List<HearthFlames.Card>> cardsSpare = new();
    readonly List<(Vector3 bed, List<HearthFlames.Card> cards, float size)> softFires = new();
    readonly Plane[] softPlanes = new Plane[6];
    readonly Dictionary<int, float> softGlows = new();
    const int SoftUnseenTurns = 4;
    int softLookedAt = -1;
    bool softLooks;
    static readonly HearthFlames.Kind[] softKinds = (HearthFlames.Kind[])System.Enum.GetValues(typeof(HearthFlames.Kind));
    Vector3 softEye;
    System.Comparison<HearthFlames.Card> farthestCard;
    System.Comparison<(Vector3 bed, List<HearthFlames.Card> cards, float size)> farthestFire;

    void Unseen(ParticleSystem ps)
    {
        if (HearthFlames.On && ps != null) ps.GetComponent<ParticleSystemRenderer>().enabled = false;
    }

    float SoftGlow(Vector3 bed, float size, int own, double now)
    {
        if (!HearthFlames.On) return 1f;
        bool seen = SoftInPicture(bed);
        if (!seen && !GameClock.Scripted && (GameClock.Frame + own) % SoftUnseenTurns != 0 && softGlows.TryGetValue(own, out float last)) return last;
        var cards = cardsSpare.Count > 0 ? cardsSpare.Pop() : new List<HearthFlames.Card>();
        HearthFlames.At(cards, bed, size, now, own, SoftWindAt(bed));
        if (seen) softFires.Add((bed, cards, size));
        else cardsSpare.Push(cards);
        return softGlows[own] = HearthFlames.Glow(cards, size);
    }

    bool SoftInPicture(Vector3 bed)
    {
        if (softLookedAt != GameClock.Frame)
        {
            softLookedAt = GameClock.Frame;
            var cam = Camera.main;
            softLooks = cam != null;
            if (softLooks) GeometryUtility.CalculateFrustumPlanes(cam, softPlanes);
        }
        return softLooks && GeometryUtility.TestPlanesAABB(softPlanes, new Bounds(bed + Vector3.up * SoftMiddle, Vector3.one * SoftReach));
    }

    Vector2 SoftWindAt(Vector3 at)
    {
        if (!theSea.Here) return Vector2.zero;
        var wind = Vector3.ClampMagnitude(theSea.WindAt(at) * SoftWind, 1f);
        return new Vector2(wind.x, wind.z);
    }

    void SoftFires(Camera cam)
    {
        if (softFires.Count == 0) return;
        if (cam == null)
        {
            foreach (var fire in softFires) cardsSpare.Push(fire.cards);
            softFires.Clear();
            return;
        }
        var eye = softEye = cam.transform.position;
        farthestFire ??= (a, b) => (b.bed - softEye).sqrMagnitude.CompareTo((a.bed - softEye).sqrMagnitude);
        farthestCard ??= (a, b) => (b.foot - softEye).sqrMagnitude.CompareTo((a.foot - softEye).sqrMagnitude);
        softFires.Sort(farthestFire);
        foreach (var kind in softKinds)
        {
            var layer = soft[(int)kind] ??= new SoftLayer { mesh = new Mesh { name = "Soft flames, " + kind, hideFlags = HideFlags.DontSave }, look = SoftLook(kind) };
            layer.at.Clear();
            layer.colours.Clear();
            layer.uvs.Clear();
            layer.triangles.Clear();
        }
        foreach (var (bed, cards, size) in softFires)
        {
            cardsSpare.Push(cards);
            bool fine = (bed - eye).sqrMagnitude < SoftFineWithin * SoftFineWithin;
            cards.Sort(farthestCard);
            foreach (var c in cards)
                if (c.bright > 0f && (fine || c.kind is HearthFlames.Kind.Body or HearthFlames.Kind.Tongue)) Lay(soft[(int)c.kind], c, eye);
        }
        softFires.Clear();
        foreach (var layer in soft)
        {
            layer.mesh.Clear();
            if (layer.at.Count == 0 || layer.look == null) continue;
            layer.mesh.SetVertices(layer.at);
            layer.mesh.SetColors(layer.colours);
            layer.mesh.SetUVs(0, layer.uvs);
            layer.mesh.SetTriangles(layer.triangles, 0);
            Graphics.RenderMesh(new RenderParams(layer.look) { worldBounds = layer.mesh.bounds, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false }, layer.mesh, 0, Matrix4x4.identity);
        }
    }

    static readonly int[] softCorners = { 0, 2, 1, 1, 2, 3 };

    static void Lay(SoftLayer into, HearthFlames.Card c, Vector3 eye)
    {
        HearthFlames.Corners(c, eye, out var side, out var up);
        var colour = c.kind == HearthFlames.Kind.Smoke ? SoftSmoke : c.kind == HearthFlames.Kind.Spark ? SoftSpark : Color.white;
        colour.a *= c.bright;
        int first = into.at.Count;
        for (int k = 0; k < 4; k++)
        {
            float u = k % 2, v = k / 2;
            into.at.Add(c.foot + side * ((u - 0.5f) * c.wide) + up * (v * c.high));
            into.colours.Add(colour);
            into.uvs.Add(new Vector4(u, v, c.seed, c.age));
        }
        foreach (int i in softCorners) into.triangles.Add(first + i);
    }

    public static Material HearthLook(HearthFlames.Kind kind) => Instance == null || Instance.flameMaterial == null ? null : Instance.SoftLook(kind);

    Material SoftLook(HearthFlames.Kind kind)
    {
        if (kind == HearthFlames.Kind.Smoke) return SoftSmokeLook();
        var m = kind == HearthFlames.Kind.Spark ? new Material(glowMaterial) : FireOption.CopyOf(flameMaterial, kind == HearthFlames.Kind.Body ? "bonfire" : "torch");
        m.hideFlags = HideFlags.DontSave;
        m.name = "Soft " + kind;
        m.renderQueue = FlamesQueue + (int)kind;
        m.SetFloat(DayCoolsId, SoftDay);
        m.SetFloat(TowardEyeId, SoftToward + 0.02f * (int)kind);
        m.SetFloat(DayTearId, kind == HearthFlames.Kind.Body ? SoftTear : SoftTongueTear);
        if (kind == HearthFlames.Kind.Body) m.SetFloat(FireHotId, SoftHot);
        else m.SetFloat(ShimmerId, 0f);
        return m;
    }

    Material SoftSmokeLook()
    {
        if (smoke == null) return null;
        var m = new Material(smoke) { hideFlags = HideFlags.DontSave, name = "Soft smoke", renderQueue = FlamesQueue - 1 };
        m.SetFloat(OwnLightId, 1f);
        return m;
    }
}
