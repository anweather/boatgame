using System.Collections.Generic;
using UnityEngine;

// The village's fire in its pot in the sailing world (#1744, -fire-in-a-pot with -everybody-aboard, off: nothing here is made). What the machine that decides sees of the crew for PotAboard: who holds both arms out, how near to their eyes, how still on her deck, under which roof, over which water, by which hearth, and the rain and the sea there. And what every machine draws of it: the clay pot between a player's two hands or on the planks, its coals and a small light that comes up with a breath, a villager's pot lit the same, and the few words somebody says about it, once each. Compiled, never seen in Unity.
public sealed class PotInPlay : MonoBehaviour
{
    public const float Ahead = 0.46f, Below = 0.16f, CloseTo = 0.42f, HearthWithin = 1.4f, SeenTo = 45f, HeardTo = 7f, LivelySpray = 0.35f, SeaOverAt = 19f, Reach = 3.4f, Bright = 1.5f, OnDeck = 0.12f, RainEvery = 1f, HaloWide = 0.42f, CoalsUp = 0.095f;

    static PotInPlay instance;
    readonly Dictionary<int, (Vector3 at, float yaw, double when)> were = new();
    float rain, nextRain, own;

    Transform pot;
    MeshRenderer coals;
    Light glow;
    SmallGlow halo;
    TalkShown.Spoken said;
    WordsShown words;
    double saidOf = double.NegativeInfinity;
    float flare;
    static readonly Color Halo = new(1f, 0.5f, 0.16f, 0.6f);

    static IEnumerable<(int id, Vector3 eyes, Vector3 looks, float yaw, bool both, bool aboard)> Crew()
    {
        var me = Crews.Here;
        var cam = Camera.main;
        if (me != null && cam != null) yield return (Shared.Me, cam.transform.position, cam.transform.forward, cam.transform.eulerAngles.y, me.BothHeldOut && !me.Swimming && !me.Diving, me.Aboard);
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || !c.IsSpawned || c.IsOwner) continue;
            var middle = (c.Palm(0, out _) + c.Palm(1, out _)) * 0.5f;
            yield return (c.Who, c.Eyes, (middle - c.Eyes).normalized, c.LookYaw, c.BothHeldOut && !c.InWater, c.Deck != null);
        }
    }

    void Update()
    {
        using var cost = Cost.Of("PotInPlay.Update");
        own += GameClock.Step / Mathf.Max(1f, GameClock.Multiplier);
    }

    static Vector3 Held(Vector3 eyes, Vector3 looks) => eyes + looks * Ahead + Vector3.down * Below;

    public static PotSeen Seen(double world, float hour, ShipNow ship, DeckFelt felt) => Begun().Sees(world, hour, ship, felt);

    static PotInPlay Begun()
    {
        if (instance != null) return instance;
        var go = new GameObject("The fire in its pot");
        DontDestroyOnLoad(go);
        return instance = go.AddComponent<PotInPlay>();
    }

    PotSeen Sees(double world, float hour, ShipNow ship, DeckFelt felt)
    {
        var s = new PotSeen { world = world, seconds = Mathf.Min(own, 1f), hour = hour };
        var sky = SkyInScene.Handed;
        if (GameClock.Reached(nextRain) && sky.Here && ship.there)
        {
            nextRain = GameClock.Next(RainEvery);
            var here = sky.WeatherAt(new Vector2(ship.at.x, ship.at.z));
            rain = Mathf.Max(here.Rain, here.rainSheet);
        }
        s.spray = felt.Heavy ? 1f : felt.Lively ? LivelySpray : 0f;
        s.over = ship.there && felt.Heavy && Mathf.Abs(DeckSway.Lean(ship.turn).y) * Mathf.Rad2Deg > SeaOverAt;
        s.rain = rain;
        var sea = SeaInScene.Handed;
        Vector3? hearth = NewHomeInPlay.Instance != null && !double.IsInfinity(NewHomeInPlay.FirstLanding) ? NewHomeInPlay.Instance.Hearth : null;
        foreach (var c in Crew())
        {
            var at = Held(c.eyes, c.looks);
            bool aboard = c.aboard && ship.there;
            var local = aboard ? ship.Local(at) : at;
            float yaw = c.yaw - (aboard ? ship.Heading : 0f), moves = 0f, turns = 0f;
            if (were.TryGetValue(c.id, out var was) && world > was.when)
            {
                float dt = Mathf.Clamp(own, 0.01f, 1f);
                (moves, turns) = ((local - was.at).magnitude / dt, Mathf.Abs(Mathf.DeltaAngle(was.yaw, yaw)) / dt);
            }
            were[c.id] = (local, yaw, world);
            s.crew.Add(new PotHand
            {
                id = c.id, at = aboard ? new Vector3(local.x, ShipWalk.FloorUnder(local, local.y), local.z) : at, aboard = aboard, both = c.both, close = c.eyes.y - at.y < CloseTo, moves = moves, turns = turns,
                sheltered = aboard && PotAboard.Sheltered(local), inTheSea = sea.Here && Torches.Drowned(at.y, sea.HeightAt(at)), atTheHearth = hearth is { } fire && (new Vector2(fire.x, fire.z) - new Vector2(at.x, at.z)).magnitude < HearthWithin,
            });
        }
        own = 0f;
        return s;
    }

    public static void ShowsWhatIsTold(PeopleCarried told)
    {
        if (EmberPot.On) Begun().Shows(told);
    }

    void Shows(PeopleCarried told)
    {
        var p = told.pot;
        var cam = Camera.main;
        var ship = AboardInPlay.Lies();
        Vector3? at = null;
        bool ours = p != null && told.begun && (p.WithTheCrew || p.stands);
        if (ours && p.WithTheCrew)
            foreach (var c in Crew())
                if (c.id == p.crew) at = Held(c.eyes, c.looks);
        if (ours && p.stands) at = (told.InTheShip(CarryPlan.BringsTheFire) && ship.there ? ship.World(p.at) : p.at) + Vector3.up * OnDeck;
        if (p != null && told.begun && !ours && told.fire >= 0 && !p.embers.Out && AboardInPlay.Instance.Stand is { } stand) at = stand[told.fire] + Vector3.up * AboardAlive.PotOver;
        if (at is not { } here || cam == null || (here - cam.transform.position).magnitude > SeenTo)
        {
            if (pot != null && pot.gameObject.activeSelf) pot.gameObject.SetActive(false);
            if (glow != null) glow.enabled = false;
            halo?.Shows(default, HaloWide, Halo, 0f, SeenTo);
        }
        else Draw(p, here, ours, cam.transform);
        if (p != null) Says(told, p);
    }

    void Draw(PotAboard p, Vector3 at, bool ours, Transform eye)
    {
        if (pot == null) Make();
        if (pot.gameObject.activeSelf != ours) pot.gameObject.SetActive(ours);
        pot.SetPositionAndRotation(at, Quaternion.Euler(0f, eye.eulerAngles.y, 0f));
        float wants = p.embers.sinceBreath < 1f && !p.embers.Out ? 1f : 0f;
        flare = Mathf.MoveTowards(flare, wants, GameClock.Step / (wants > flare ? FirstFire.FlareUp : FirstFire.FlareGone));
        var shown = p.embers;
        (shown.held, shown.sinceBreath) = (0f, (1f - flare) * FirstFire.FlareGone);
        var colour = EmberPot.Colour(shown);
        float bright = EmberPot.Glow(shown);
        glow.enabled = bright > 0.01f;
        glow.transform.position = at + Vector3.up * 0.12f;
        glow.color = colour;
        glow.intensity = Bright * bright;
        halo.Shows(at + Vector3.up * CoalsUp, HaloWide, Halo, ours ? bright * SmallGlow.InTheHour() : 0f, SeenTo);
        if (ours) KitGlows.Give(coals, colour, 2.2f * bright);
    }

    void Make()
    {
        var r = KitRecipe.Made("plain", "the fire's pot", 0.4f, 0.4f);
        r.Add(SolidShape.Smooth, CityLooks.Clay, Vector3.zero, new Vector3(0.27f, 0.2f, 0.27f), Quaternion.identity);
        r.Add(SolidShape.Round, CityLooks.Soot, new Vector3(0f, 0.085f, 0f), new Vector3(0.2f, 0.03f, 0.2f), Quaternion.identity);
        var mesh = new KitMesh();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        pot = KitDrawn.Draw(transform, "The pot", mesh, false);
        var bed = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bed.name = "Its coals";
        Destroy(bed.GetComponent<Collider>());
        bed.transform.SetParent(pot, false);
        bed.transform.localPosition = Vector3.up * CoalsUp;
        bed.transform.localScale = new Vector3(0.15f, 0.045f, 0.15f);
        coals = bed.GetComponent<MeshRenderer>();
        coals.sharedMaterial = KitDrawn.Material(CityLooks.LampGlass);
        coals.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        halo = new SmallGlow(transform);
        glow = new GameObject("Its light").AddComponent<Light>();
        glow.transform.SetParent(transform, false);
        glow.type = LightType.Point;
        glow.range = Reach;
        glow.shadows = LightShadows.None;
    }

    void Says(PeopleCarried told, PotAboard p)
    {
        var cam = Camera.main;
        if (p.saidAt != saidOf)
        {
            bool fresh = GameClock.World < p.saidAt + 5.0;
            saidOf = p.saidAt;
            int who = p.Speaker(told);
            string line = PotAboard.Words(p.Says);
            if (fresh && cam != null && WordsShown.Letters != null && line.Length > 0 && Mouth(who) is { } from && (from - cam.transform.position).magnitude < HeardTo)
            {
                var speaker = new Person { town = new TalkTown { seed = 0, place = 0, voice = "home" }, index = who, name = HomeCast.All[who].is_ };
                var said_ = new TalkLine { kind = TalkKind.Reason, who = speaker, words = line, moment = (long)p.saidAt };
                var beats = Murmur.Said(said_);
                said = new TalkShown.Spoken { person = who, to = Shared.Me, line = said_, beats = beats, mouth = new List<VoiceBeat>(), from = GameClock.Time, seconds = Murmur.Seconds(beats), read = true };
            }
        }
        if (said == null || cam == null) return;
        float shown = TalkShown.StillRead(said, GameClock.Time, false);
        if (shown <= 0f)
        {
            words?.Dispose();
            (said, words) = (null, null);
            return;
        }
        words ??= new WordsShown(WordsShown.Letters);
        words.Draw(new[] { (said, shown) }, GameClock.Time, Mouth, cam.transform.position, cam.transform.forward);
    }

    static Vector3? Mouth(int who) => who >= 0 && AboardInPlay.Instance != null && AboardInPlay.Instance.Stand is { } stand && who < stand.Length ? stand[who] + Vector3.up : null;

    void OnDestroy()
    {
        words?.Dispose();
        if (instance == this) instance = null;
    }
}
