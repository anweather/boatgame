using System.Collections.Generic;
using UnityEngine;

// The smoke and the birds of the far islands drawn (#1672, -far-sights, off): FarSights' specks of each island that has a sight, worked out again EverySeconds and handed to one mesh a sight, a quad a speck, turned to the eye, aired, bent and cut off behind the sea by FarSpecks.shader. The smoke stays to the shore, for nothing near draws it; the birds fade across the island's hand-over, where its own birds fly. FarShapes calls it, and holds the shapes the sights stand on.
public sealed class FarSightsDrawn
{
    public const string SpecksShader = "Boat/Far Specks";
    public const float EverySeconds = 0.1f;
    static readonly int LeftId = Shader.PropertyToID("_Left"), GlowId = Shader.PropertyToID("_Glow");

    sealed class Shown
    {
        public Mesh mesh;
        public Vector3[] at;
        public Vector4[] look;
        public Color[] colours;
        public float next = float.MinValue, byStorm = 1f;
        public MaterialPropertyBlock block;
        public int seen;
    }

    readonly Dictionary<(long, FarSightKind), Shown> shown = new();
    readonly List<FarSpeck> specks = new();
    readonly List<(long, FarSightKind)> gone = new();
    Material material;
    bool noShader;
    int round;

    public int Drawn { get; private set; }

    public void Begin()
    {
        Drawn = 0;
        round++;
        if (material != null || noShader) return;
        var shader = Shader.Find(SpecksShader);
        noShader = shader == null;
        if (noShader)
        {
            Debug.LogError($"FarSightsDrawn: no shader {SpecksShader} in this build");
            return;
        }
        material = new Material(shader) { name = SpecksShader, hideFlags = HideFlags.DontSave };
        material.SetColor(GlowId, FarSights.Fire);
    }

    public void Draw(long island, FarSight sight, Vector2 centre, Vector3 eye, Air air, float left)
    {
        if (material == null || sight.kind == FarSightKind.None) return;
        if (sight.kind == FarSightKind.Smoke) left = 1f;
        float day = FarSights.DayAt(FarFaces.HourAt?.Invoke(centre) ?? 12f);
        if (FarSights.Idle(sight, day)) return;
        if (left <= 0f) return;
        var key = (island, sight.kind);
        var wind = WindOverLand.Now;
        float away = (centre - new Vector2(eye.x, eye.z)).magnitude, half = FarSights.Reaches(sight, wind) + new Vector2(sight.at.x, sight.at.z).magnitude, top = FarSights.Top(sight);
        if (away - half > Mathf.Min(Reach.OverHorizon(eye.y, top), Reach.AirSeenTo(LowHaze.Toward(air, eye.y, top)))) return;
        if (!shown.TryGetValue(key, out var s)) shown[key] = s = Made(FarSights.Most(sight));
        s.seen = round;
        if (GameClock.Reached(s.next) || s.next > GameClock.Time + EverySeconds * 2f)
        {
            s.next = GameClock.Time + EverySeconds;
            s.byStorm = FarFaces.StormAt != null ? FarSights.LeftByStorm(sight, FarFaces.StormAt(centre)) : 1f;
            if (s.byStorm > 0f) FarSights.At(sight, GameClock.World, wind, day, specks, (centre + new Vector2(sight.at.x, sight.at.z) - new Vector2(eye.x, eye.z)).magnitude);
            if (s.byStorm > 0f) Hand(s);
        }
        left *= s.byStorm;
        if (left <= 0f) return;
        s.block.SetFloat(LeftId, left);
        var at = new Vector3(centre.x, 0f, centre.y);
        SmokeLaid.Lay(s.block, new Vector4(sight.crown.x + centre.x, sight.crown.y + centre.y, sight.crown.z, sight.crown.w), at + sight.at, false);
        Graphics.RenderMesh(new RenderParams(material) { worldBounds = FarShapes.Bounds(eye, at, half, top), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, matProps = s.block }, s.mesh, 0, Matrix4x4.Translate(at));
        Drawn++;
    }

    public void End()
    {
        gone.Clear();
        foreach (var pair in shown)
            if (pair.Value.seen != round) gone.Add(pair.Key);
        foreach (var key in gone)
        {
            Free(shown[key].mesh);
            shown.Remove(key);
        }
    }

    public void Clear()
    {
        foreach (var s in shown.Values) Free(s.mesh);
        shown.Clear();
        Free(material);
        material = null;
        noShader = false;
    }

    static void Free(Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Object.Destroy(o);
        else Object.DestroyImmediate(o);
    }

    static Shown Made(int most)
    {
        var s = new Shown { mesh = new Mesh { name = "Far sight", hideFlags = HideFlags.DontSave }, at = new Vector3[most * 4], look = new Vector4[most * 4], colours = new Color[most * 4], block = new MaterialPropertyBlock() };
        var corners = new Vector2[most * 4];
        var tris = new int[most * 6];
        for (int k = 0; k < most; k++)
        {
            corners[k * 4] = new Vector2(-1f, -1f);
            corners[k * 4 + 1] = new Vector2(-1f, 1f);
            corners[k * 4 + 2] = new Vector2(1f, 1f);
            corners[k * 4 + 3] = new Vector2(1f, -1f);
            tris[k * 6] = k * 4;
            tris[k * 6 + 1] = k * 4 + 1;
            tris[k * 6 + 2] = k * 4 + 2;
            tris[k * 6 + 3] = k * 4;
            tris[k * 6 + 4] = k * 4 + 2;
            tris[k * 6 + 5] = k * 4 + 3;
        }
        s.mesh.MarkDynamic();
        s.mesh.vertices = s.at;
        s.mesh.SetUVs(0, corners);
        s.mesh.triangles = tris;
        return s;
    }

    void Hand(Shown s)
    {
        for (int k = 0; k < s.at.Length; k++)
        {
            int n = k / 4;
            bool any = n < specks.Count;
            var p = any ? specks[n] : default;
            s.at[k] = p.at;
            s.look[k] = new Vector4(p.radius, p.opacity, p.glow, p.frays);
            s.colours[k] = p.colour;
        }
        s.mesh.SetVertices(s.at);
        s.mesh.SetUVs(1, s.look);
        s.mesh.SetColors(s.colours);
    }
}
