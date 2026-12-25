using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The meteors and the rogue waves in play (D41, X23): made the first time one is cast (Meteors.Here), so nothing of it runs in a game where none is. A cast (Cast, or CastAtLook from the eyes, D7: where the look meets the sea or the ground) falls for the spell's fall (MeteorFall, seen: D24) and lands as MeteorPlay resolves it against what lies there now (MeteorTargets): into the sea a splash, steam and a ring wave the hulls ride (SeaHeightSources); onto a boat the blow on her hull at its point and a smaller ring; on land the burst alone, the chemistry cells' CellsCast waiting until the cells are in play. On the keeper the strike's harm goes to the struck boats' patches (StrikePatches over MeteorTargets.PatchesOf): it tears the deck where it lands and her side where it reaches over the rail, and its heat chars or lights the wood round it, by the patch rules; the patches' changes go to every peer as theirs do (X17), and a broken hull patch under the sea leaks (B373). Playing together (D19) a cast goes to every peer (Shared.Send.Charm) and each draws its fall; the keeper, the domain's wave master, alone resolves it and sends what it landed on and the boat's id, from which every other peer rebuilds the same strike (MeteorPlay.Rebuilt); the blow is the keeper's, who runs the boats. A rogue wave (CastWave, X23) is a wave group raised on the sea from the cast alone (RogueWave): every peer that hears the cast raises the same one, none raised with its focus on land, and puts it on the sea's list of dangers (SeaDangers, R46: its focus, as far as it rises beyond it and a wave's length more, until it is over) for a hurried passage to slow for; where its crest breaks at the ship's gunwale it throws spray up there on every peer (the rules' deckSpray, by how hard it breaks) and, on the keeper, comes aboard and soaks her patches round it, putting out what burns there (CrestAboard, PatchWeather.Crest). A meteor landing on the ice wall or a piece of drifting ice bites or shatters it on every peer alike (IceStrikes, W07). Playing together every charm's cast is one message, Shared.Send.Charm(kind, ...); a lightning charm's is Lightnings' (X24), an iceberg charm's Icebergs' (X25). METEOR and ROGUE lines in the log.
public class Meteors : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static Meteors Instance { get; private set; }

    public MeteorPlay Play { get; private set; }
    public StrikePatches Patches { get; private set; }
    public MeteorStrike LastStrike { get; private set; }
    public int Landed { get; private set; }
    public readonly List<MeteorStrike> Strikes = new();
    RoguesInPlay waves;
    public List<WaveGroup> Rogues => waves.Raised;
    public int CrestsAboard => waves.CrestsAboard;
    public int SoakedByCrests => waves.SoakedByCrests;
    public int FiresOutByCrests => waves.FiresOutByCrests;
    public int Sprays => waves.Sprays;
    public int Freaks => waves.Freaks;

    readonly Dictionary<MeteorFlight, GameObject> rocks = new();

    public static Meteors Here
    {
        get
        {
            if (Instance != null) return Instance;
            if (!Application.isPlaying) throw new System.InvalidOperationException("meteors are cast in Play mode only");
            var go = new GameObject("Meteors");
            return go.AddComponent<Meteors>();
        }
    }

    public static string RulesFolder => Path.Combine(Application.streamingAssetsPath, "Chemistry");

    static System.Threading.Tasks.Task<(StrikeSpell spell, StrikeRules rules)> readAhead;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ReadAhead()
    {
        string folder = RulesFolder;
        readAhead = System.Threading.Tasks.Task.Run(() =>
        {
            var read = Warmed(Read(folder));
            var (meteor, meteorLeft) = Compiled(typeof(Meteors).Assembly);
            var (strike, strikeLeft) = Compiled(typeof(WaveGroup).Assembly);
            Debug.Log($"METEOR rules read and {meteor + strike} methods of the casts compiled ahead, off the main thread ({meteorLeft + strikeLeft} left to compile at their first call)");
            return read;
        });
    }

    public static (int ready, int left) Compiled(System.Reflection.Assembly assembly) => MeteorRules.Compiled(assembly);

    public static (StrikeSpell spell, StrikeRules rules) Read(string folder) => MeteorRules.Read(folder);

    static (StrikeSpell spell, StrikeRules rules) Warmed((StrikeSpell spell, StrikeRules rules) read) => MeteorRules.Warmed(read);

    static (StrikeSpell spell, StrikeRules rules) RulesRead()
    {
        var ahead = readAhead;
        if (ahead != null && !ahead.IsFaulted && !ahead.IsCanceled) return ahead.Result;
        return Read(RulesFolder);
    }

    void Awake()
    {
        using var cost = Cost.Of("Meteors.Awake");
        Instance = this;
        var (spell, rules) = RulesRead();
        Patches = new StrikePatches(MeteorTargets.PatchesOf);
        Play = new MeteorPlay(spell, rules, Patches);
        waves = new RoguesInPlay(this);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        waves.Clear();
        SeaHeightSources.Clear();
        SeaFloods.Clear();
        Frights.Clear();
        SeaHeightSources.Draw(GameClock.World);
    }

    public const int CastSent = -1, GatherBegun = -20, GatherCast = -21, GatherCancelled = -22, StormRogueSent = -30, FreakSent = -31;

    public MeteorFlight Cast(Vector3 from, Vector3 aim, int charge = 1)
    {
        long tick = Play.TickAt(GameClock.World);
        if (Shared.Together)
        {
            Shared.Send.Charm((int)CharmKind.Meteor, from, aim, tick, CastSent, 0);
            Debug.Log($"METEOR cast at tick {tick} from ({from.x:0.0}, {from.z:0.0}) at ({aim.x:0.0}, {aim.z:0.0}): sent to every peer");
            return null;
        }
        return Fly(new MeteorCast(from.x, from.z, aim.x, aim.z, tick, charge));
    }

    MeteorFlight Fly(MeteorCast cast)
    {
        var flight = Play.Cast(cast, GroundYAt);
        Debug.Log($"METEOR cast at tick {cast.Tick} from ({cast.FromX:0.0}, {cast.FromZ:0.0}) at ({cast.AimX:0.0}, {cast.AimZ:0.0}): lands at ({flight.Fall.ToX:0.0}, {flight.Fall.ToZ:0.0}) at tick {flight.Fall.LandsAt}{(flight.Short ? ", short" : "")}");
        rocks[flight] = MeteorLooks.Rock(transform);
        Place(flight, Play.TickAt(GameClock.World));
        return flight;
    }

    public static void Heard(CharmKind kind, Vector3 from, Vector3 aim, long tick, int on, ulong boat)
    {
        if (!Application.isPlaying) return;
        if (on == GatherBegun || on == GatherCast || on == GatherCancelled)
        {
            CharmHands.HeardGather(kind, from, on, (int)boat);
            return;
        }
        var cast = new MeteorCast(from.x, from.z, aim.x, aim.z, tick);
        if (kind == CharmKind.Wave && (on == StormRogueSent || on == FreakSent))
        {
            Here.waves.RaiseStorm(from, aim, tick, on == FreakSent ? FreakFate.Unpacked(boat, tick / (double)Here.TicksPerSecond) : null);
            return;
        }
        if (kind == CharmKind.Wave)
        {
            Here.Heards++;
            Here.waves.Raise(cast);
            return;
        }
        if (kind == CharmKind.Lightning)
        {
            Lightnings.Heard(from, aim, tick, on, boat);
            return;
        }
        if (kind == CharmKind.Iceberg)
        {
            Icebergs.Heard(from, aim, tick, on, boat);
            return;
        }
        if (kind != CharmKind.Meteor) return;
        Here.Hear(cast, on, boat);
    }

    public bool CastWave(Vector3 from, Vector3 aim)
    {
        long tick = Play.TickAt(GameClock.World);
        if (Shared.Together)
        {
            Shared.Send.Charm((int)CharmKind.Wave, from, aim, tick, CastSent, 0);
            Debug.Log($"ROGUE cast at tick {tick} from ({from.x:0.0}, {from.z:0.0}) at ({aim.x:0.0}, {aim.z:0.0}): sent to every peer");
            return true;
        }
        return waves.Raise(new MeteorCast(from.x, from.z, aim.x, aim.z, tick)) != null;
    }

    public bool StormRogue(Vector3 focus, Vector2 wind, float hs, long risesAt, FreakFate? fate = null)
    {
        var from = new Vector3(focus.x, hs, focus.z);
        var way = new Vector3(wind.x, 0f, wind.y);
        bool freak = fate != null;
        if (Shared.Together)
        {
            Shared.Send.Charm((int)CharmKind.Wave, from, way, risesAt, freak ? FreakSent : StormRogueSent, fate?.Packed ?? 0UL);
            Debug.Log($"ROGUE storm{(freak ? " freak" : "")} at ({focus.x:0.0}, {focus.z:0.0}) rising at tick {risesAt}: sent to every peer");
            return true;
        }
        return waves.RaiseStorm(from, way, risesAt, fate) != null;
    }

    public long TickNow => Play.TickAt(GameClock.World);

    public int TicksPerSecond => Play.Spell.TicksPerSecond;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void RunningKeptInTheSave()
    {
        FreakWaves.Running = Running;
        FreakWaves.RaiseAgain = text => Debug.Log($"SAVE the rogue waves running read, {TakeRunning(text)} raised");
    }

    public static string Running() => Instance != null ? Instance.waves.Running(Instance.TickNow) : "";

    public static int TakeRunning(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        int raised = 0;
        foreach (var line in text.Split('\n'))
        {
            if (!MeteorRules.RunningOf(line, out var from, out var aim, out long tick, out int on, out ulong fate)) continue;
            if (Instance != null && Instance.waves.Runs(from, aim, tick, on)) continue;
            Heard(CharmKind.Wave, from, aim, tick, on, fate);
            raised++;
        }
        return raised;
    }

    public static float SeaAt(double x, double z) => MeteorGround.SeaAt(x, z);

    public static double GroundYAt(double x, double z) => MeteorGround.YAt(x, z);

    void Hear(MeteorCast cast, int on, ulong boat)
    {
        Heards++;
        if (on == CastSent)
        {
            Fly(cast);
            return;
        }
        if (Shared.Keeper) return;
        var targets = MeteorTargets.Now();
        var strike = Play.Rebuilt(cast, (StrikeOn)on, targets.IdOfShared(boat));
        Debug.Log($"METEOR heard from the keeper: landed on {strike.On} at tick {strike.LandsAt}");
        Show(strike, targets);
    }

    public int Heards { get; private set; }

    public MeteorFlight CastAtLook(Camera eyes)
    {
        if (eyes == null) return null;
        var from = eyes.transform.position;
        var look = eyes.transform.forward;
        double groundAlong = MeteorGround.Along(from, look);
        if (!MeteorAim.Point((from.x, from.y, from.z), (look.x, look.y, look.z), MeteorGround.SeaHeight, MeteorGround.SeasAlong, groundAlong, out var point, out _))
        {
            Debug.Log("METEOR the look meets neither the sea nor the ground: no cast");
            return null;
        }
        return Cast(from, new Vector3((float)point.x, (float)point.y, (float)point.z));
    }

    void Place(MeteorFlight flight, double tick)
    {
        if (!rocks.TryGetValue(flight, out var rock) || rock == null) return;
        var (x, y, z) = flight.Fall.At(tick);
        rock.transform.position = new Vector3((float)x, (float)y, (float)z);
    }

    void Update()
    {
        using var cost = Cost.Of("Meteors.Update");
        double world = GameClock.World;
        double tick = world * Play.Spell.TicksPerSecond;
        Looks();
        if (rocks.Count > Play.Flying.Count) DropRocks();
        using (Cost.Of("Meteors.Place"))
            foreach (var flight in Play.Flying) Place(flight, tick);
        if (Play.Flying.Count > 0 && Shared.Keeper && MeteorRules.Landings(Play, Play.TickAt(world), landings)) Land(world);
        waves.Step(world);
        SeaHeightSources.DropOver(world);
        SeaHeightSources.Draw(world);
        var eye = Camera.main;
        SeaFloodDrawn.Draw(world, eye != null ? new Vector2(eye.transform.position.x, eye.transform.position.z) : Vector2.zero);
    }

    void DropRocks()
    {
        using var cost = Cost.Of("Meteors.Rocks");
        foreach (var gone in new List<MeteorFlight>(rocks.Keys))
        {
            if (MeteorRules.Contains(Play.Flying, gone)) continue;
            if (rocks[gone] != null) Destroy(rocks[gone]);
            rocks.Remove(gone);
        }
    }

    void Land(double world)
    {
        var targets = MeteorTargets.Near(landings);
        List<MeteorStrike> landed;
        using (Cost.Of("Meteors.Land"))
            landed = Play.Land(Play.TickAt(world), targets);
        for (int i = 0; i < landed.Count; i++)
        {
            Show(landed[i], targets);
            if (Shared.Together) Tell(landed[i], Play.LandedCasts[i], targets);
        }
    }

    static void Tell(MeteorStrike strike, MeteorCast cast, MeteorTargets targets)
    {
        var struck = strike.On == StrikeOn.Boat ? targets.BoatOf(strike.Boat) : null;
        ulong id = struck != null && struck.Sharing.Shared != null ? struck.Sharing.Shared.Id : 0;
        Shared.Send.Charm((int)CharmKind.Meteor, new Vector3((float)cast.FromX, 0f, (float)cast.FromZ), new Vector3((float)cast.AimX, 0f, (float)cast.AimZ), cast.Tick, (int)strike.On, id);
    }

    readonly List<(double x, double z, double reach)> landings = new();

    readonly List<(MeteorStrike strike, Vector3 at)> unseen = new();

    void Looks()
    {
        if (unseen.Count == 0) return;
        using var cost = Cost.Of("Meteors.Looks");
        float tps = Play.Spell.TicksPerSecond;
        foreach (var (strike, at) in unseen)
            switch (strike.On)
            {
                case StrikeOn.Sea:
                    MeteorLooks.Splash(at, (float)strike.Splash.Radius, (float)strike.Splash.Height, strike.Splash.Ticks / tps);
                    MeteorLooks.Steam(at, (float)strike.Steam.Radius, strike.Steam.LifeTicks / tps);
                    break;
                case StrikeOn.Boat:
                    MeteorLooks.Burst(at, (float)strike.BurstRadius);
                    MeteorLooks.Splash(at, (float)strike.BurstRadius * 0.6f, (float)Play.Rules.SplashHeight * 0.4f, (float)Play.Rules.SplashSeconds);
                    break;
                case StrikeOn.Cells:
                    MeteorLooks.Burst(at, (float)strike.BurstRadius);
                    Debug.Log($"METEOR on the cells at ({strike.Cells.X}, {strike.Cells.Y}) tick {strike.Cells.Tick}: the CellsCast waits for the chemistry cells in play");
                    break;
            }
        unseen.Clear();
    }

    void Show(MeteorStrike strike, MeteorTargets targets)
    {
        using var cost = Cost.Of("Meteors.Show");
        Landed++;
        LastStrike = strike;
        Strikes.Add(strike);
        var at = new Vector3((float)strike.X, (float)GroundYAt(strike.X, strike.Z), (float)strike.Z);
        if (strike.On == StrikeOn.Boat)
        {
            var struck = targets.BoatOf(strike.Boat);
            if (struck != null) at = new Vector3(at.x, struck.transform.TransformPoint(new Vector3(0f, MastLightning.DeckOf(struck.design), 0f)).y, at.z);
        }
        unseen.Add((strike, at));
        if (strike.Wave != null)
        {
            var ring = new RingInSea(new RingRise(strike.Wave), Play.Rules.WaveShallowShare);
            SeaHeightSources.Add(ring);
            FloodInSea.Of(ring);
        }
        if (strike.On == StrikeOn.Sea) IceStrikes.Landed((float)strike.X, (float)strike.Z, (float)strike.BurstRadius, strike.LandsAt / Play.Spell.TicksPerSecond);
        foreach (var hit in strike.Boats)
        {
            var boat = targets.BoatOf(hit.Boat);
            if (boat == null || boat.Body == null) continue;
            var blow = new Vector3((float)hit.Blow.X, (float)hit.Blow.Y, (float)hit.Blow.Z);
            var blowAt = new Vector3((float)hit.Blow.AtX, (float)hit.Blow.AtY, (float)hit.Blow.AtZ);
            if (boat.remote && boat.Sharing.Shared is { IsSpawned: true } runner) runner.AskBlow(blow, blowAt);
            else boat.Body.AddForceAtPosition(blow, blowAt, ForceMode.Impulse);
            var set = MeteorTargets.PatchesOf(hit.Boat);
            Debug.Log($"METEOR blow on {boat.name}: {hit.Blow.Size:0} N s at ({hit.Blow.AtX:0.0}, {hit.Blow.AtY:0.0}, {hit.Blow.AtZ:0.0}), heat on {hit.Heat.Count} of her {(set != null ? "patches" : "points (no patches: counted, not spent)")}{(hit.Torn.Count > 0 ? $", {hit.Torn.Count} torn" : "")}");
        }
        Debug.Log($"METEOR landed on {strike.On} at ({strike.X:0.0}, {strike.Z:0.0}) tick {strike.LandsAt}{(strike.Wave != null ? $", a ring {strike.Wave.Height:0.00} m high, {strike.Wave.Length:0} m long, out to tick {strike.Wave.EndTick}" : "")}");
    }
}
