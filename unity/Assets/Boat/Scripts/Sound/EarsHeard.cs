using System.Collections.Generic;
using UnityEngine;

// Where the ears are, asked of the scene (-ears): three rays a frame against what is solid, the ground a way off, the woods near; the place and the room they make (EarPlace, RoomMade), and from them what each voice is to give each ear (EarWants), one voice a frame looked at for walls and land between; a call that is answered by a cliff played again from it, late (EchoBack). On the listener, put there by SeaSound. Unity's thin side: the sums are in the plain files.
public class EarsHeard : MonoBehaviour
{
    public const float LandEvery = 0.5f, RoomEvery = 0.3f, HutThatch = 2.4f;

    public static EarsHeard Instance { get; private set; }

    public static EarPlace Now { get; private set; } = EarPlace.Outdoors;

    static void Roofed()
    {
        var under = Now;
        under.roofed = 1f;
        Now = under;
    }

    public static float Air { get; set; }

    TownHeard.Reaching reaches = TownHeard.Reaching.All;

    public static TownHeard.Reaching Reaches => Instance != null ? Instance.reaches : TownHeard.Reaching.All;

    public static bool On => Instance != null;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public readonly EarHit[] hits = new EarHit[EarRays.Count];
    public Vector2 WindFrom { get; private set; } = Vector2.up;
    public Vector2 Ahead { get; private set; } = Vector2.up;

    static readonly List<(float at, AudioClip clip, float volume, float pitch, EchoHeardBack echo)> coming = new();

    readonly Dictionary<int, Stuff> stuffs = new();
    RoomPlayed room;
    RoomMade played;
    PlacesSound places;
    int cast, looked, bearing;
    float nextLand, nextRoom, lee, sea = 1f, seaLooked, over;
    bool begun;

    void OnEnable()
    {
        Instance = this;
        Now = EarPlace.Outdoors;
        room = GetComponent<RoomPlayed>();
        if (room == null) room = gameObject.AddComponent<RoomPlayed>();
        places = GetComponent<PlacesSound>();
        if (places == null) places = gameObject.AddComponent<PlacesSound>();
        coming.Clear();
        begun = false;
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("EarsHeard.LateUpdate");
        var cam = Camera.main;
        var water = theSea.InScene;
        if (cam == null || water == null) return;
        var ear = cam.transform.position;
        var ahead = cam.transform.forward;
        ahead.y = 0f;
        if (ahead.sqrMagnitude < 0.01f) ahead = cam.transform.up * -Mathf.Sign(cam.transform.forward.y);
        ahead.y = 0f;
        Ahead = new Vector2(ahead.x, ahead.z).normalized;
        var wind = water.weather.Wind;
        if (wind.sqrMagnitude > 0.01f) WindFrom = new Vector2(-wind.x, -wind.z).normalized;
        reaches = TownHeard.Outside(ear);
        Look(ear, water.level);
        Voiced(ear);
        Answered();
    }

    void Look(Vector3 ear, float level)
    {
        var village = Village.Instance;
        bool hut = village != null && village.Indoors(ear);
        for (int k = 0, many = begun ? EarRays.AFrame : EarRays.Count; k < many; k++)
        {
            int i = EarRays.Next(cast++);
            hits[i] = EarRays.Leafed(i, Cast(ear, EarRays.Ways[i], level, hut), places.Leafy);
        }
        cast %= EarRays.Count;
        var isles = Islands.Instance;
        if (isles != null)
        {
            var flat = new Vector2(ear.x, ear.z);
            if (LooksAtTheLand) Bearing(flat, ear.y, level, isles);
            if (GameClock.Reached(nextLand))
            {
                nextLand = GameClock.Next(LandEvery);
                lee = LandRound.Lee(LandRound.Horizon(flat, ear.y, WindFrom, isles.HeightAt, level, out _, out _));
                over = LandRound.Over(flat, ear.y, isles.HeightAt, level);
            }
        }
        var now = EarPlace.Of(hits, WindFrom, places.Leafy, lee, over, sea);
        Now = begun ? EarPlace.Eased(Now, now, EarPlace.Share(GameClock.Step)) : now;
        begun = true;
        if (LandOverhead.Any && LandOverhead.Dry(ear, Vector3.down)) Roofed();
        if (!GameClock.Reached(nextRoom)) return;
        nextRoom = GameClock.Next(RoomEvery);
        var made = RoomMade.Of(hits).Turned(Ahead);
        if (made.Like(played)) return;
        room.Now(made);
        played = made;
    }

    static bool LooksAtTheLand => GameClock.Frame % 2 == 0;

    void Bearing(Vector2 flat, float high, float level, Islands isles)
    {
        float a = bearing * Mathf.PI * 2f / LandRound.Bearings;
        float horizon = LandRound.Horizon(flat, high, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), isles.HeightAt, level, out float shore, out _);
        seaLooked = Mathf.Max(seaLooked, LandRound.SeaOver(horizon, shore));
        if (++bearing < LandRound.Bearings) return;
        bearing = 0;
        sea = seaLooked;
        seaLooked = 0f;
    }

    EarHit Cast(Vector3 ear, Vector3 way, float level, bool hut)
    {
        bool struck = Physics.Raycast(ear, way, out var hit, EarRays.Reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        float water = way.y < -0.01f && ear.y > level ? (ear.y - level) / -way.y : float.MaxValue;
        if (water < (struck ? hit.distance : EarRays.Reach)) return new EarHit(water, Stuff.Water);
        if (hut && way.y > 0.2f && (!struck || hit.distance > 8f)) return new EarHit(HutThatch / way.y, Stuff.Thatch, true);
        return struck ? new EarHit(hit.distance, Of(hit, level), way.y > 0f && hit.normal.y < -0.15f) : default;
    }

    Stuff Of(RaycastHit hit, float level)
    {
        int id = hit.collider.GetInstanceID();
        if (!stuffs.TryGetValue(id, out var stuff))
        {
            if (stuffs.Count > 4096) stuffs.Clear();
            var isles = Islands.Instance;
            stuff = isles != null && isles.IsGround(hit.collider) ? Stuff.None : Named(hit.collider);
            stuffs[id] = stuff;
        }
        return stuff == Stuff.None ? Stuffs.Ground(hit.normal.y, hit.point.y - level) : stuff;
    }

    static Stuff Named(Collider collider)
    {
        var stuff = Stuff.None;
        if (collider.TryGetComponent<Renderer>(out var drawn) && drawn.sharedMaterial != null) stuff = Stuffs.Named(drawn.sharedMaterial.name, Stuff.None);
        for (var t = collider.transform; t != null && stuff == Stuff.None; t = t.parent) stuff = Stuffs.Named(t.name, Stuff.None);
        return stuff == Stuff.None ? Stuff.Wood : stuff;
    }

    void Voiced(Vector3 ear)
    {
        int many = Voices.Paths.Count;
        for (int i = many - 1; i >= 0; i--)
        {
            var p = Voices.Paths[i];
            if (p == null)
            {
                Voices.Paths.RemoveAt(i);
                continue;
            }
            if (!p.source.isPlaying) continue;
            p.longer = Mathf.Lerp(p.longer, p.longerWanted, EarPlace.Share(GameClock.Step));
            p.round = WayRound.Eased(p.round, p.roundWanted, GameClock.Step);
            p.Ask(p.source.volume > 1e-4f ? Want(p, ear) : EarWant.Off);
        }
        if (many == 0 || LooksAtTheLand) return;
        for (int k = 0; k < many; k++)
        {
            looked = (looked + 1) % Mathf.Max(Voices.Paths.Count, 1);
            if (looked >= Voices.Paths.Count) return;
            var p = Voices.Paths[looked];
            if (p == null || !p.source.isPlaying || p.far <= 0f || p.echoed) continue;
            Between(p, ear);
            return;
        }
    }

    public void Begins(EarPathPlayed p)
    {
        var cam = Camera.main;
        if (cam == null) return;
        var ear = cam.transform.position;
        if (p.far > 0f) Between(p, ear);
        p.longer = p.longerWanted;
        p.round = p.roundWanted;
        p.Ask(Want(p, ear));
    }

    static readonly System.Func<Vector2, float> high = HighAt;
    static readonly System.Func<Vector3, Vector3, bool> blocked = Blocked;

    static float HighAt(Vector2 xz) => Islands.Instance.HeightAt(xz);

    static bool Blocked(Vector3 from, Vector3 to) => Stands(from, to, Islands.Instance, out _);

    public static void Between(EarPathPlayed p, Vector3 ear)
    {
        var at = p.source.transform.position;
        var isles = Islands.Instance;
        p.longerWanted = isles != null ? Farness.Longer(ear, at, high) : 0f;
        p.roundWanted = !p.ofTheBoat && Stands(ear, at, isles, out var struck) ? WayRound.Metres(ear, at, struck, blocked) : 0f;
    }

    static bool Stands(Vector3 from, Vector3 to, Islands isles, out Vector3 struck)
    {
        bool hits = Physics.Linecast(from, to, out var hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        struck = hit.point;
        return hits && (struck - from).magnitude > 0.4f && (struck - to).magnitude > 0.6f && !(isles != null && isles.IsGround(hit.collider));
    }

    EarWant Want(EarPathPlayed p, Vector3 ear)
    {
        if (p.echoed) return p.echo;
        var bed = p.voice?.bed ?? p.bed;
        if (bed != AllRound.None) return EarWants.Of(bed, Now, Ahead, Air).Times(bed is AllRound.Sea or AllRound.Wind ? 1f : Reaches.sky);
        if (p.voice != null && p.voice.onThings) return EarWants.OnThings(p.voice.from, Ahead, 1f, RainOn.Around, p.voice.topHz);
        if (p.far <= 0f) return EarWants.Own(1f);
        var at = p.source.transform.position;
        if (p.voice is { workedOut: true }) return EarWant.From(EarWants.Turned(at - ear, Ahead), 1f, Farness.OpenHz, 0f, 1f);
        float distance = (at - ear).magnitude;
        float fall = p.voice?.fall != null ? p.voice.fall(distance) : Farness.Fall(p.near, p.far, distance, p.steep);
        return EarWants.Placed(Now, ear, Ahead, at, fall, p.longer, p.round);
    }

    public static void Called(string group, AudioClip clip, Vector3 from, float volume, float pitch, float late)
    {
        var cam = Camera.main;
        var isles = Islands.Instance;
        if (cam == null || isles == null || !EchoBack.Answers(group)) return;
        foreach (var echo in EchoBack.Of(from, cam.transform.position, (p, way) => Face(p, way, isles)))
        {
            if (coming.Count >= 32) return;
            OneShots.Keeps(clip, late + echo.late, pitch);
            coming.Add((GameClock.Time + late + echo.late, clip, EchoBack.Loud(echo, volume), pitch, echo));
        }
    }

    static EchoBack.Face Face(Vector3 from, Vector2 way, Islands isles)
    {
        var land = EchoBack.Look(from, way, isles.HeightAt);
        var level = new Vector3(way.x, 0f, way.y);
        if (!Physics.Raycast(from + level * 1.5f, level, out var hit, EchoBack.Within, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || isles.IsGround(hit.collider)) return land;
        var stuff = Named(hit.collider);
        return land.gives > 0f && land.far < hit.distance ? land : EchoBack.Wall(stuff, hit.distance + 1.5f, hit.collider.bounds.max.y - from.y, hit.point);
    }

    void Answered()
    {
        for (int i = coming.Count - 1; i >= 0; i--)
        {
            var c = coming[i];
            if (!GameClock.Reached(c.at)) continue;
            coming.RemoveAt(i);
            var cam = Camera.main;
            Voices.Echo(c.clip, c.volume, c.pitch, EarWants.Echo(c.echo, cam.transform.position, Ahead));
        }
    }
}
