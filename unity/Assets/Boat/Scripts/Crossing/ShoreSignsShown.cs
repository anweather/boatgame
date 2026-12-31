using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// Each shore's sign seen from the sea (-somebody-knows; ShoreSigns, ShoreSignCards, ShoreSign.shader): of the islands within SeesFrom, the nearest Most that give a sign at this hour have it drawn over them, a mesh of cards each that never changes, moved by the world's clock alone; and to the nearest two whose sign is birds, lines of birds fly home (SeaBirds) past the boat. Smoke stands only where somebody lives, which is asked on a low worker, and only while the far view draws no smoke of its own over the village itself (FarSights). A made object of the scene's (CrossingPart), for its shader.
public sealed class ShoreSignsShown : MonoBehaviour
{
    public const float LooksEvery = 2f, SeesFrom = 17500f, WindOver = 6f;
    public const int Most = 7, BirdShores = 2, MostBirds = 1023;

    public Shader look;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly List<KnownIsles.Isle> near = new(), birds = new();
    readonly Dictionary<ShoreSign, Mesh> cards = new();
    readonly Dictionary<long, float> peaks = new();
    readonly List<SeaBirds.One> flying = new();
    readonly Matrix4x4[] matrices = new Matrix4x4[MostBirds];
    readonly Vector4[] beats = new Vector4[MostBirds];
    readonly List<ShoreSign> given = new();
    MaterialPropertyBlock block, winged;
    Material material, dark;
    Mesh bird;
    readonly BirdDots dots = new();
    readonly Dictionary<KnownIsles.Isle, ShoreSign> given_ = new();
    Task asking;
    float nextLook;

    static readonly Color Dusk = new(0.16f, 0.15f, 0.15f);
    static readonly int AtId = Shader.PropertyToID("_SignAt"), KindId = Shader.PropertyToID("_SignKind"), WindId = Shader.PropertyToID("_SignWind"), ColourId = Shader.PropertyToID("_SignColour"), ClockId = Shader.PropertyToID("_SignClock");
    static readonly int WingsId = Shader.PropertyToID("_BirdWings"), TopId = Shader.PropertyToID("_Top"), UnderId = Shader.PropertyToID("_Under");

    void OnEnable()
    {
        if (!SomebodyKnowsSwitch.On || look == null)
        {
            enabled = false;
            return;
        }
        material = new Material(look) { hideFlags = HideFlags.DontSave };
        block = new MaterialPropertyBlock();
        winged = new MaterialPropertyBlock();
    }

    void OnDisable()
    {
        foreach (var thing in new Object[] { material, dark, bird })
            if (thing != null) Destroy(thing);
        foreach (var m in cards.Values) Destroy(m);
        cards.Clear();
        dots.Clear();
    }

    Mesh Cards(ShoreSign sign)
    {
        if (cards.TryGetValue(sign, out var known)) return known;
        var (own, more, corner, tris) = ShoreSignCards.Cards(ShoreSignCards.Of(sign).cards);
        var mesh = new Mesh { name = "Sign: " + sign.sign, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(own);
        mesh.SetNormals(more);
        mesh.SetUVs(0, corner);
        mesh.SetTriangles(tris, 0);
        return cards[sign] = mesh;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("ShoreSignsShown.LateUpdate");
        var isles = SomebodyKnows.Instance != null ? SomebodyKnows.Instance.Isles : null;
        var cam = Camera.main;
        if (isles == null || cam == null) return;
        var eye = cam.transform.position;
        var here = World.Of(new Vector2(eye.x, eye.z));
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LooksEvery);
            Look(isles, here);
        }
        double now = GameClock.World;
        float pixel = 2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1, cam.pixelHeight);
        int drawn = 0;
        birds.Clear();
        given_.Clear();
        foreach (var isle in near)
        {
            if (drawn >= Most) break;
            float away = World.Distance(isle.centre, here), hour = HourAt(isle);
            given.Clear();
            given.AddRange(ShoreSigns.Given(isle.biome, isle.signs, isle.lived == true));
            foreach (var sign in given)
            {
                if (sign.look == ShoreLook.Birds && sign.Shows(hour) && birds.Count < BirdShores && !birds.Contains(isle))
                {
                    birds.Add(isle);
                    given_[isle] = sign;
                }
                if (!ShoreSignCards.Drawn(sign.look) || sign.look == ShoreLook.Smoke && FarSights.SmokeShown) continue;
                float share = ShoreSignCards.Share(sign, hour, away);
                if (share <= 0.01f) continue;
                Draw(isle, sign, share, eye, here, pixel, now);
                drawn++;
            }
        }
        if (birds.Count > 0) Fly(cam, eye, here, now);
    }

    float HourAt(KnownIsles.Isle isle) => theSky.Here ? theSky.HourAt(GameClock.World, World.InScene(isle.centre)) : 12f;

    void Look(KnownIsles isles, Vector2 here)
    {
        near.Clear();
        foreach (var i in isles.isles)
            if (World.Distance(i.centre, here) < SeesFrom) near.Add(i);
        near.Sort((a, b) => World.Distance(a.centre, here).CompareTo(World.Distance(b.centre, here)));
        if (asking is { IsCompleted: false }) return;
        var ask = near.Find(i => i.lived == null);
        if (ask != null) asking = LowWork.Run(() => isles.Lived(ask));
    }

    Task<(long isle, float peak)> measuring;

    float PeakOf(KnownIsles.Isle isle)
    {
        if (peaks.TryGetValue(isle.key, out float known)) return known;
        if (isle.placed == null) return peaks[isle.key] = 20f;
        if (measuring is { IsCompletedSuccessfully: true }) peaks[measuring.Result.isle] = measuring.Result.peak;
        if (measuring is not { IsCompleted: false }) measuring = peaks.ContainsKey(isle.key) ? null : LowWork.Run(() => (isle.key, MadeIslands.OutlinePeak(isle.placed.recipe)));
        return peaks.TryGetValue(isle.key, out known) ? known : float.NaN;
    }

    void Draw(KnownIsles.Isle isle, ShoreSign sign, float share, Vector3 eye, Vector2 here, float pixel, double now)
    {
        var scene = World.InScene(World.Near(isle.centre, here));
        float peak = PeakOf(isle), level = theSea.Here ? theSea.Level : 0f;
        if (float.IsNaN(peak)) return;
        var foot = new Vector3(scene.x, level + ShoreSignCards.FootUp(sign, peak), scene.y);
        var wind = theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(eye) / WindOver, 1.6f) : Vector3.zero;
        var look_ = ShoreSignCards.Of(sign);
        block.SetVector(AtId, new Vector4(foot.x, foot.y, foot.z, isle.half * 0.7f));
        block.SetVector(KindId, ShoreSignCards.Kind(sign, peak, isle.half, pixel));
        block.SetVector(WindId, new Vector4(wind.x, 0f, wind.z, share));
        block.SetVector(ColourId, new Vector4(look_.colour.r, look_.colour.g, look_.colour.b, look_.colour.a));
        block.SetVector(ClockId, ShoreSignCards.Clock(sign, isle.key, now));
        Graphics.RenderMesh(new RenderParams(material) { matProps = block, worldBounds = new Bounds(eye, Vector3.one * 60000f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, Cards(sign), 0, Matrix4x4.identity);
    }

    void Fly(Camera cam, Vector3 eye, Vector2 here, double now)
    {
        if (Birds.Instance == null || Birds.Instance.material == null) return;
        if (dark == null)
        {
            bird = BirdShape.Build(BirdKind.Tern);
            dark = new Material(Birds.Instance.material) { hideFlags = HideFlags.DontSave, enableInstancing = true };
            dark.SetColor(TopId, new Color(0.13f, 0.12f, 0.12f));
            dark.SetColor(UnderId, new Color(0.2f, 0.19f, 0.19f));
        }
        int n = 0;
        dots.Begin(cam);
        foreach (var isle in birds)
        {
            float span = SeaBirds.SpanOf(given_[isle]);
            var centre = World.Near(isle.centre, here);
            var scene = World.InScene(centre);
            flying.Clear();
            SeaBirds.Home(isle.key, here - centre, isle.half, now, flying, TrueSize.On ? span : 0f);
            for (int i = 0; i < flying.Count && n < MostBirds; i++)
            {
                var one = flying[i];
                if (dots.Takes(new Vector3(scene.x + one.at.x, one.at.y, scene.y + one.at.z), span, Dusk)) continue;
                matrices[n] = Matrix4x4.TRS(new Vector3(scene.x + one.at.x, one.at.y, scene.y + one.at.z), Quaternion.LookRotation(one.going), Vector3.one * (span * Birds.Instance.Scale * SeaBirds.Larger((new Vector2(one.at.x, one.at.z) - (here - centre)).magnitude)));
                beats[n++] = new Vector4((float)(now * 2.8 % 1.0) * Mathf.PI * 2f + i * 1.7f, 0.55f + 0.45f * one.beats, 0f, 0f);
            }
        }
        dots.Draw();
        if (n == 0) return;
        winged.SetVectorArray(WingsId, beats);
        Graphics.DrawMeshInstanced(bird, 0, dark, matrices, n, winged, UnityEngine.Rendering.ShadowCastingMode.Off, false);
    }
}
